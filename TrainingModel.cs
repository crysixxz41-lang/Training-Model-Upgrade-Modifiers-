using System;
using System.Linq;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.ScreenSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection.Party; 
using SandBox.GauntletUI;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.MountAndBlade;
using System.Text;

namespace Training_Model
{
    public class TrainingModel : MBSubModuleBase
    {
        #region Safety / MCM / Harmony

        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();
            try
            {
                Debug.Print("Debug TrainingModel | Initializing Harmony...");
                var harmony = new Harmony("TrainingModel.UpgradeModifiers");
                harmony.PatchAll();
                Debug.Print("Debug TrainingModel | ✅ Harmony patching SUCCESS");
            }
            catch (Exception ex)
            {
                Debug.Print("Debug TrainingModel | ❌ Harmony patching FAILED: " + ex);
                TrainingModelSafety.DisableMod("Harmony Patch Failure");
            }
        }

        #endregion

        // ============================================================
        // ✅ SAFETY SYSTEM
        // ============================================================
        public static class TrainingModelSafety
        {
            public static bool PatchingEnabled = true;

            public static void DisableMod(string reason)
            {
                if (!PatchingEnabled) return;

                PatchingEnabled = false;
                try
                {
                    InformationManager.DisplayMessage(new InformationMessage($"[Training Model] DISABLED: {reason}"));
                }
                catch { }
                Debug.Print("[Training Model] ❌ DISABLED: " + reason);
            }
        }


        // Patch the Upgrade button's Refresh so we can inject tooltip lines.
        [HarmonyPatch(typeof(UpgradeTargetVM), "Refresh")]
        public static class UpgradeButtonTooltipPatch
        {
            [HarmonyPrefix]
            public static void Prefix(ref string hint)
            {
                if (!TrainingModelSafety.PatchingEnabled) return;

                try
                {
                    var settings = TrainingModelSettings.Instance;
                    if (settings == null)
                    {
                        Debug.Print("Debug TrainingModel | Settings null (MCM not loaded?). Using defaults.");
                    }

                    Debug.Print("Debug TrainingModel | Tooltip Refresh Triggered");

                    if (!(ScreenManager.TopScreen is GauntletPartyScreen)) return;

                    CharacterObject selectedTroop = TroopUpgradeTooltipState.SelectedUpgradeTroop;
                    string cultureLabel = "";
                    if (selectedTroop?.Culture != null) cultureLabel = $"Culture: {selectedTroop.Culture.Name}\n";

                    string extra = TroopUpgradeTooltipState.LastTooltipReason;
                    if (!string.IsNullOrEmpty(extra))
                        hint += $"{cultureLabel}\n[Upgrade Modifiers]\n{extra}";
                    else if (!string.IsNullOrEmpty(cultureLabel))
                        hint += $"{cultureLabel}";
                }
                catch (Exception ex)
                {
                    Debug.Print("Debug TrainingModel | ❌ Tooltip Patch CRASH: " + ex);
                    TrainingModelSafety.DisableMod("Tooltip Patch Crash");
                }
            }
        }

        // ============================================================
        // ✅ TOOLTIP STATE
        // ============================================================
        public static class TroopUpgradeTooltipState
        {
            public static string LastTooltipReason = string.Empty;
            public static CharacterObject SelectedUpgradeTroop;
        }

   
        public class TooltipBuilder
        {
            private StringBuilder _sb;

            public TooltipBuilder()
            {
                try
                {
                    _sb = new StringBuilder();
                }
                catch
                {
                    _sb = null; // still safe; methods check for null
                }
            }

            public void Add(string key, string value)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(value) || !TrainingModelSettings.Instance.EnableModModifiersTooltip) return;
                    if (_sb == null) _sb = new StringBuilder();
                    _sb.AppendLine(value);
                }
                catch (Exception ex)
                {
                    Debug.Print("Debug TrainingModel | TooltipBuilder.Add crash: " + ex);
                }
            }

            public void Append(string key, string value)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(value)) return;
                    if (_sb == null) _sb = new StringBuilder();
                    _sb.Append(value);
                }
                catch (Exception ex)
                {
                    Debug.Print("Debug TrainingModel | TooltipBuilder.Append crash: " + ex);
                }
            }

            public string Build()
            {
                try
                {
                    return _sb?.ToString() ?? string.Empty;
                }
                catch (Exception ex)
                {
                    Debug.Print("Debug TrainingModel | TooltipBuilder.Build crash: " + ex);
                    return string.Empty;
                }
            }
        }

        // ============================================================
        // ✅ TROOP TYPE ENUM
        // ============================================================
        public enum TroopType
        {
            Infantry,
            Ranged,
            Cavalry,
            HorseArcher,
            Mercenary,
            Outlaw,
            Elite,
            Unknown
        }

        // ============================================================
        // ✅ CORE XP PATCH
        // ============================================================
        [HarmonyPatch(typeof(DefaultPartyTroopUpgradeModel))]
        public static class PartyTroopUpgradeModelPatch
        {
            [HarmonyPostfix]
            [HarmonyPatch(nameof(DefaultPartyTroopUpgradeModel.GetXpCostForUpgrade))]
            public static void Postfix(
                PartyBase party,
                CharacterObject characterObject,
                CharacterObject upgradeTarget,
                ref int __result)
            {
                if (!TrainingModelSafety.PatchingEnabled) return;

                var settings = TrainingModelSettings.Instance;
                if (settings == null) return;

                try
                {
                    // basic guard
                    if (__result <= 0 || party?.MobileParty == null || characterObject == null)
                        return;

                    int originalXPCost = __result;
                    float baseMultiplier = 1f;
                    float trainingModelMultiplier = 1f;
                    var tooltip = new TooltipBuilder();

                    // =======================================================
                    // LAYER 1: BASE, TIER, TROOP TYPE
                    // =======================================================

                    // PLAYER ONLY FILTER (BASE XP)
                    if (settings.OnlyAffectPlayerPartyBaseXP && !(party.MobileParty?.IsMainParty ?? false))
                        goto ApplyLayer2;

                    // BASE MULTIPLIER
                    baseMultiplier *= settings.GlobalBaseXpMultiplier;
                    tooltip.Add("base", $"Base XP: x{settings.GlobalBaseXpMultiplier:0.00}");

                    // TIER SCALING
                    if (settings.EnableTierScaling)
                    {
                        float tierMult = GetTierMultiplier(characterObject, settings);
                        baseMultiplier *= tierMult;
                        tooltip.Add("tier", $"Tier Multiplier: x{tierMult:0.00}");
                    }

                    // TROOP TYPE SCALING
                    if (settings.EnableTroopTypeScaling)
                    {
                        float typeMult = GetTroopTypeMultiplier(characterObject, settings);
                        baseMultiplier *= typeMult;
                        var type = GetTroopType(characterObject);
                        tooltip.Add("type", $"Troop Type({type}): x{typeMult:0.00}");
                    }

                    // apply layer 1
                    __result = Math.Max(1, (int)Math.Round(originalXPCost * baseMultiplier));
                    // set originalXPCost to the result after layer 1 so diff later shows layer2 effect only
                    originalXPCost = __result;

                ApplyLayer2:

                    // PLAYER ONLY FILTER (TRAINING MODEL)
                    if (settings.OnlyAffectPlayerPartyTraningModel && !(party.MobileParty?.IsMainParty ?? false))
                        goto FinalizeResult;

                    // CULTURE SYSTEM
                    if (settings.EnableCultureEffect)
                    {
                        float cultureMult = ApplyCulturalAffinity(party, characterObject, tooltip, settings);
                        trainingModelMultiplier *= cultureMult;
                    }

                    // DOCTRINE
                    if (settings.EnableDominantDoctrine)
                    {
                        float doctrineMult = ApplyDominantTypeBonus(party, characterObject, tooltip, settings);
                        trainingModelMultiplier *= doctrineMult;
                    }

                    // QUARTERMASTER
                    if (settings.EnableQuartermaster)
                    {
                        float qmMult = ApplyQuartermasterBonus(party, characterObject, tooltip, settings);
                        trainingModelMultiplier *= qmMult;
                    }

                    // apply layer 2
                    __result = Math.Max(1, (int)Math.Round(__result * trainingModelMultiplier));

                FinalizeResult:

                    int diff = __result - originalXPCost;
                    string sign = diff >= 0 ? "+" : "-";
                    tooltip.Add("total", $"Final Change: {sign}{Math.Abs(diff)} XP");

                    // safe assign
                    TroopUpgradeTooltipState.LastTooltipReason = tooltip?.Build() ?? string.Empty;
                    TroopUpgradeTooltipState.SelectedUpgradeTroop = characterObject;

                    if (settings.LogDebugMessages)
                        Debug.Print($"Debug TrainingModel | Final XP: {__result}");
                }
                catch (Exception ex)
                {
                    Debug.Print("Debug TrainingModel | ❌ XP Patch CRASH: " + ex);
                    TrainingModelSafety.DisableMod("XP Patch Crash");
                }
            }
        }

        // ============================================================
        // ✅ HELPERS
        // ============================================================
        private static float GetTierMultiplier(CharacterObject troop, TrainingModelSettings settings)
        {
            if (troop == null || settings == null) return 1f;

            
            return troop.Tier switch
            {
                1 => settings.Tier1Mult,
                2 => settings.Tier2Mult,
                3 => settings.Tier3Mult,
                4 => settings.Tier4Mult,
                5 => settings.Tier5Mult,
                 6 => settings.Tier6Mult,
                _ => 1f
            };
        }

        private static float GetTroopTypeMultiplier(CharacterObject troop, TrainingModelSettings settings)
        {
            if (troop == null || settings == null) return 1f;

            var type = GetTroopType(troop);

            return type switch
            {
                TroopType.Infantry => settings.InfantryXpMult,
                TroopType.Ranged => settings.RangedXpMult,
                TroopType.Cavalry => settings.CavalryXpMult,
                TroopType.HorseArcher => settings.HorseArchersXpMult,
                TroopType.Mercenary => settings.MercenaryXpMult,
                TroopType.Outlaw => settings.OutlawXpMult,
                TroopType.Elite => settings.EliteXpMult,
                _ => 1f
            };
        }

        private static TroopType GetTroopType(CharacterObject troop)
        {
            if (troop == null) return TroopType.Unknown;

            // Keep the common tests first
            if (troop.IsMounted && troop.IsRanged) return TroopType.HorseArcher;
            if (troop.IsMounted) return TroopType.Cavalry;
            if (troop.IsRanged) return TroopType.Ranged;
            if (troop.IsInfantry) return TroopType.Infantry;

            // Occupation based checks (mercenary/bandit)
            try
            {
                if (troop.Occupation == Occupation.Mercenary) return TroopType.Mercenary;
                if (troop.Occupation == Occupation.Bandit) return TroopType.Outlaw;
            }
            catch { /* ignore if Occupation not available */ }

            // Elite basic troop check 
            try
            {
                if (troop.Culture != null && troop.Culture.EliteBasicTroop == troop) return TroopType.Elite;
            }
            catch { }

            return TroopType.Unknown;
        }

        private static float ApplyCulturalAffinity(
            PartyBase party,
            CharacterObject troop,
            TooltipBuilder tooltip,
            TrainingModelSettings settings)
        {
            if (party == null || troop == null || settings == null)
                return 1f;

            const float SameCultureMultiplier = 1.0f;

            var leaderCulture = party.MobileParty?.LeaderHero?.Culture;
            var troopCulture = troop?.Culture;

            if (leaderCulture == null || troopCulture == null)
                return SameCultureMultiplier;

            // True match
            if (leaderCulture == troopCulture)
            {
                // no penalty
                tooltip?.Add("culture", "Culture: same (no penalty)");
                return SameCultureMultiplier;
            }

            // Linked cultures
            if (settings.EnableLinkedCultures && AreCulturesLinked(settings, leaderCulture, troopCulture))
            {
                tooltip?.Add("culture", "Culture: linked (no penalty)");
                return SameCultureMultiplier;
            }

            // Foreign penalty
            tooltip?.Add("culture", $"Foreign Culture Penalty: x{settings.ForeignCulturePenalty:0.00}");
            return settings.ForeignCulturePenalty;
        }

        private static bool AreCulturesLinked(TrainingModelSettings settings, CultureObject a, CultureObject b)
        {
            if (settings == null || !settings.EnableLinkedCultures) return false;
            if (a == null || b == null) return false;

            var raw = settings.LinkedCultureIDs;
            if (string.IsNullOrWhiteSpace(raw)) return false;

            // use pipe '|' as group separator (same as your code)
            var groups = raw.Split('|', (char)StringSplitOptions.RemoveEmptyEntries);

            foreach (var group in groups)
            {
                var list = group.Split(',')
                                .Select(x => x.Trim().Replace("[", "").Replace("]", ""))
                                .Where(x => !string.IsNullOrWhiteSpace(x))
                                .ToList();

                if (list.Contains(a.StringId) && list.Contains(b.StringId))
                    return true;
            }

            return false;
        }

        private static float ApplyDominantTypeBonus(
            PartyBase party,
            CharacterObject troop,
            TooltipBuilder tooltip,
            TrainingModelSettings settings)
        {
            if (party == null || troop == null || settings == null)
                return 1f;

            var dominantType = GetPartyDominantType(party);
            var troopType = GetTroopType(troop);

            if (dominantType == TroopType.Unknown)
            {
                tooltip?.Add("doctrine", "Doctrine: none");
                return 1f;
            }

            if (dominantType == troopType)
            {
                 // If the setting is e.g. 0.2, interpret it as "20% effect": convert to multiplier less than 1 for bonus
                float bonusMultiplier = 1f - (settings.DoctrineStrength); // e.g., 0.2 -> 0.8 multiplier (reduces XP cost)
                tooltip?.Add("doctrine", $"Dominant Type Bonus: -{(int)(settings.DoctrineStrength * 100)}% (x{bonusMultiplier:0.00})");
                return Math.Max(0.1f, bonusMultiplier);
            }
            else
            {
                // Minor penalty — half the strength  
                float penaltyStrength = settings.DoctrineStrength * 0.5f;
                float penaltyMultiplier = 1f + penaltyStrength; // e.g., 0.2 -> 1.1 multiplier (increased cost)
                tooltip?.Add("doctrine", $"Dominant Type Penalty: +{(int)(penaltyStrength * 100)}% (x{penaltyMultiplier:0.00})");
                return penaltyMultiplier;
            }
        }

        private static TroopType GetPartyDominantType(PartyBase party)
        {
            if (party == null) return TroopType.Unknown;
            var settings = TrainingModelSettings.Instance;
            if (settings == null) return TroopType.Unknown;

            int inf = 0, rng = 0, cav = 0, ha = 0, merc = 0, outlaw = 0, elite = 0;
            int total = 0;

            foreach (var stack in party.MemberRoster.GetTroopRoster())
            {
                var t = GetTroopType(stack.Character);
                int count = stack.Number;
                total += count;

                if (settings.OthersDominantArmyType)
                {
                    switch (t)
                    {
                        case TroopType.Infantry: inf += count; break;
                        case TroopType.Ranged: rng += count; break;
                        case TroopType.Cavalry: cav += count; break;
                        case TroopType.HorseArcher: ha += count; break;
                        case TroopType.Mercenary: merc += count; break;
                        case TroopType.Outlaw: outlaw += count; break;
                        case TroopType.Elite: elite += count; break;
                    }
                }
                else
                {
                    switch (t)
                    {
                        case TroopType.Infantry: inf += count; break;
                        case TroopType.Ranged: rng += count; break;
                        case TroopType.Cavalry: cav += count; break;
                        case TroopType.HorseArcher: ha += count; break;
                    }
                }
            }

            if (total == 0) return TroopType.Unknown;

            float threshold = settings.DominantThreshold;

            // find max
            int max = inf;
            TroopType dominant = TroopType.Infantry;

            if (rng > max) { max = rng; dominant = TroopType.Ranged; }
            if (cav > max) { max = cav; dominant = TroopType.Cavalry; }
            if (ha > max) { max = ha; dominant = TroopType.HorseArcher; }

            if (settings.OthersDominantArmyType)
            {
                if (merc > max) { max = merc; dominant = TroopType.Mercenary; }
                if (outlaw > max) { max = outlaw; dominant = TroopType.Outlaw; }
                if (elite > max) { max = elite; dominant = TroopType.Elite; }
            }

            float ratio = (float)max / total;
            if (ratio < threshold) return TroopType.Unknown;

            return dominant;
        }

        private static float ApplyQuartermasterBonus(
            PartyBase party,
            CharacterObject troop,
            TooltipBuilder tooltip,
            TrainingModelSettings settings)
        {
            if (party == null || troop == null || settings == null)
                return 1.0f;

            if (!settings.EnableQuartermaster)
                return 1.0f;

            var mobileParty = party.MobileParty;
            var qm = mobileParty?.EffectiveQuartermaster;

            if (qm == null || settings.QuartermasterMaxBonus <= 0f)
            {
                tooltip?.Add("qm", "Quartermaster: none");
                return 1.0f;
            }

            var qmCulture = qm.Culture;
            var troopCulture = troop?.Culture;

            int steward = qm.GetSkillValue(DefaultSkills.Steward);
            int leadership = qm.GetSkillValue(DefaultSkills.Leadership);

            float skillCap = Math.Max(1f, settings.QuartermasterSkillCap);
            float maxBonus = Math.Max(0f, settings.QuartermasterMaxBonus);

            float combinedSkill = steward + leadership;
            float maxEffectiveSkill = skillCap * 2f;
            float skillInfluence = Math.Min(1.0f, combinedSkill / maxEffectiveSkill);
            float trainingBonus = maxBonus * skillInfluence; // base bonus before culture

            // culture adjustments
            const float SAME_CULTURE_BONUS = 0.10f;
            const float LINKED_CULTURE_BONUS = 0.05f;
            const float FOREIGN_CULTURE_PENALTY = 0.10f;

            float cultureModifier = 1.0f;
            string cultureNote = "unknown";

            if (qmCulture != null && troopCulture != null)
            {
                if (qmCulture == troopCulture)
                {
                    cultureModifier += SAME_CULTURE_BONUS;
                    cultureNote = "same culture";
                }
                else if (settings.EnableLinkedCultures && AreCulturesLinked(settings, qmCulture, troopCulture))
                {
                    cultureModifier += LINKED_CULTURE_BONUS;
                    cultureNote = "linked culture";
                }
                else
                {
                    cultureModifier -= FOREIGN_CULTURE_PENALTY;
                    cultureNote = "foreign culture";
                }
            }

            trainingBonus *= cultureModifier;

            // clamp
            trainingBonus = Math.Max(0f, Math.Min(trainingBonus, 0.9f));
            float finalMultiplier = 1.0f - trainingBonus;

            int bonusPercent = (int)Math.Round(trainingBonus * 100f);
            tooltip?.Add("qm", $"Quartermaster: -{bonusPercent}% XP (x{finalMultiplier:0.00}) [{cultureNote}]");

            return finalMultiplier;
        }
    }
}
