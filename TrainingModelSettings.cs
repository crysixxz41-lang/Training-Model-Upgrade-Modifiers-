using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Base.Global;

namespace Training_Model
{
    // MCM settings for Training Model mod.
    public class TrainingModelSettings : AttributeGlobalSettings<TrainingModelSettings>
    {
        // ===========================
        // 🔹 MCM CORE INFO
        // ==========================
        public override string Id => "TrainingModel";
        public override string DisplayName => "Training Model";
        public override string FolderName => "TrainingModel";
        public override string FormatType => "json";


   
        // ===========================
        // 🔹 BASE XP SYSTEM (LAYER 1)
        // ===========================
        [SettingPropertyFloatingInteger("Global Base XP Multiplier", 0.1f, 5f, "0.00", RequireRestart = false,
            HintText = "Global multiplier applied to all base XP upgrade costs before Training Model adjustments. 1.0 = default.")]
        [SettingPropertyGroup("Base XP", GroupOrder = 10)] 

        public float GlobalBaseXpMultiplier { get; set; } = 1.0f;

        [SettingPropertyBool("Enable Tier XP Scaling", RequireRestart = false,
            HintText = "When enabled, per-tier multipliers are applied to base XP costs.")]
        [SettingPropertyGroup("Tier XP", GroupOrder = 20)] 
        public bool EnableTierScaling { get; set; } = false;

        [SettingPropertyFloatingInteger("Tier 1 XP Multiplier", 0.1f, 5f, "0.00", RequireRestart = false,
            HintText = "Multiplier applied to base XP costs for Tier 1 troops.")]
        [SettingPropertyGroup("Tier XP", GroupOrder = 20)] 
        public float Tier1Mult { get; set; } = 1.0f;

        [SettingPropertyFloatingInteger("Tier 2 XP Multiplier", 0.1f, 5f, "0.00", RequireRestart = false,
            HintText = "Multiplier applied to base XP costs for Tier 2 troops.")]
        [SettingPropertyGroup("Tier XP", GroupOrder = 20)] 
        public float Tier2Mult { get; set; } = 1.0f;

        [SettingPropertyFloatingInteger("Tier 3 XP Multiplier", 0.1f, 5f, "0.00", RequireRestart = false,
            HintText = "Multiplier applied to base XP costs for Tier 3 troops.")]
        [SettingPropertyGroup("Tier XP", GroupOrder = 20)]  
        public float Tier3Mult { get; set; } = 1.0f;

        [SettingPropertyFloatingInteger("Tier 4 XP Multiplier", 0.1f, 5f, "0.00", RequireRestart = false,
            HintText = "Multiplier applied to base XP costs for Tier 4 troops.")]
        [SettingPropertyGroup("Tier XP", GroupOrder = 20)]  
        public float Tier4Mult { get; set; } = 1.0f;

        [SettingPropertyFloatingInteger("Tier 5 XP Multiplier", 0.1f, 5f, "0.00", RequireRestart = false,
            HintText = "Multiplier applied to base XP costs for Tier 5 troops.")]
        [SettingPropertyGroup("Tier XP", GroupOrder = 20)]  
        public float Tier5Mult { get; set; } = 1.0f;

        [SettingPropertyFloatingInteger("Tier 6 XP Multiplier", 0.1f, 5f, "0.00", RequireRestart = false,
            HintText = "Multiplier applied to base XP costs for Tier 6 (and higher) troops.")]
        [SettingPropertyGroup("Tier XP", GroupOrder = 20)]  
        public float Tier6Mult { get; set; } = 1.0f;
 
        // ===========================
        // 🔹 TRAINING MODEL SYSTEM (LAYER 2)
        // ===========================

        [SettingPropertyBool("Enable Culture System", RequireRestart = false,
            HintText = "Allow the Training Model to apply culture-based penalties/bonuses")]
        [SettingPropertyGroup("Training Model Systems", GroupOrder = 50)] 
        public bool EnableCultureEffect { get; set; } = true;

        [SettingPropertyBool("Enable Dominant Doctrine", RequireRestart = false,
            HintText = "Enable checks for a dominant troop type in the army; dominant type gets a bonus while others pay a penalty.")]
        [SettingPropertyGroup("Training Model Systems", GroupOrder = 50)] 
        public bool EnableDominantDoctrine { get; set; } = true;

        [SettingPropertyBool("Enable Quartermaster System", RequireRestart = false,
            HintText = "Allow quartermaster culture/skill to modify training efficiency.")]
        [SettingPropertyGroup("Training Model Systems", GroupOrder = 50)] 
        public bool EnableQuartermaster { get; set; } = true;


        [SettingPropertyBool("Enable Dominant Army Type of Elite/Outlaw/Mercenary", RequireRestart = false,
      HintText = "When enabled, the Dominant Doctrine will also take the Elite/Noble, Outlaw/Bandit and Mercenary troops to consideration.")]
        [SettingPropertyGroup("Training Model Systems", GroupOrder = 50)] 
        public bool OthersDominantArmyType { get; set; } = true;



        // ===================================
        // 🔹 LAYERED CULTURE TYING 
        // ===================================
        [SettingPropertyBool("Enable Linked Cultures", RequireRestart = false,
            HintText = "If enabled, cultures specified in the 'Linked Cultures' fields below are treated as 'Same Culture' for training modifiers.")]
        [SettingPropertyGroup("Layered Culture Tying", GroupOrder = 60)] 
        public bool EnableLinkedCultures { get; set; } = false;

        
        [SettingPropertyText("Linked Culture IDs (e.g. [empire,vlandia])", RequireRestart = false,
            HintText = "A list of culture IDs that should NOT count as 'Foreign Culture' to the party leader's culture. Can also tie more groups: [empire,vlandia]|[aserai,khuzait]")]
        [SettingPropertyGroup("Layered Culture Tying", GroupOrder = 60)]  
        public string LinkedCultureIDs { get; set; } = "";

        // ===========================
        // 🔹 BASE XP PER TROOP TYPE  
        // ===========================

        [SettingPropertyBool("Enable Troop Type XP Scaling", RequireRestart = false, Order = 1, 
            HintText = "When enabled, per-troop type multipliers are applied to base XP costs.")]
        [SettingPropertyGroup("Troop Type XP", GroupOrder = 30)]  
        public bool EnableTroopTypeScaling { get; set; } = false;

        [SettingPropertyFloatingInteger("Infantry XP Multiplier", 0.1f, 5f, "0.00", RequireRestart = false, Order = 10,  
            HintText = "Multiplier applied to base XP costs for Infantry troop types.")]
        [SettingPropertyGroup("Troop Type XP", GroupOrder = 30)]
        public float InfantryXpMult { get; set; } = 1.0f;

        [SettingPropertyFloatingInteger("Ranged XP Multiplier", 0.1f, 5f, "0.00", RequireRestart = false, Order = 20,  
            HintText = "Multiplier applied to base XP costs for Ranged troop types (Archers/Crossbowmen).")]
        [SettingPropertyGroup("Troop Type XP", GroupOrder = 30)]
        public float RangedXpMult { get; set; } = 1.0f;

        [SettingPropertyFloatingInteger("Cavalry XP Multiplier", 0.1f, 5f, "0.00", RequireRestart = false, Order = 30,  
            HintText = "Multiplier applied to base XP costs for Cavalry troop types.")]
        [SettingPropertyGroup("Troop Type XP", GroupOrder = 30)]
        public float CavalryXpMult { get; set; } = 1.0f;

        [SettingPropertyFloatingInteger("Horse Archers XP Multiplier", 0.1f, 5f, "0.00", RequireRestart = false, Order = 40,  
            HintText = "Multiplier applied to base XP costs for Horse Archer troop types.")]
        [SettingPropertyGroup("Troop Type XP", GroupOrder = 30)]
        public float HorseArchersXpMult { get; set; } = 1.0f;

        // --- MERCENARY, OUTLAW, ELITE ---

        [SettingPropertyFloatingInteger("Mercenary XP Multiplier", 0.1f, 5f, "0.00", RequireRestart = false, Order = 50, 
            HintText = "Multiplier applied to base XP costs for Mercenary troop types.")]
        [SettingPropertyGroup("Troop Type XP", GroupOrder = 30)]
        public float MercenaryXpMult { get; set; } = 1.0f;

        [SettingPropertyFloatingInteger("Outlaw XP Multiplier", 0.1f, 5f, "0.00", RequireRestart = false, Order = 60,  
            HintText = "Multiplier applied to base XP costs for Outlaw/Bandit troop types.")]
        [SettingPropertyGroup("Troop Type XP", GroupOrder = 30)]
        public float OutlawXpMult { get; set; } = 1.0f;

        [SettingPropertyFloatingInteger("Elite/Noble XP Multiplier", 0.1f, 5f, "0.00", RequireRestart = false, Order = 70,  
            HintText = "Multiplier applied to base XP costs for Elite/Noble troop types.")]
        [SettingPropertyGroup("Troop Type XP", GroupOrder = 30)]
        public float EliteXpMult { get; set; } = 1.0f;


        // ===========================
        // 🔹 TRAINING MODEL STRENGTH
        // ===========================
        [SettingPropertyFloatingInteger("Foreign Culture Penalty", 1.0f, 3.0f, "0.00", RequireRestart = false,
            HintText = "Multiplier applied by Training Model for foreign-culture troops (e.g. 1.2 => +20% XP).")]
        [SettingPropertyGroup("Training Model Strength", GroupOrder = 40)]  
        public float ForeignCulturePenalty { get; set; } = 1.20f;

        [SettingPropertyFloatingInteger("Doctrine Strength", 0f, 1f, "0.00", RequireRestart = false,
            HintText = "Base strength of the dominant-doctrine effect (0 = no effect, 0.2 = ~20% baseline).")]
        [SettingPropertyGroup("Training Model Strength", GroupOrder = 40)]  
        public float DoctrineStrength { get; set; } = 0.20f;

        [SettingPropertyFloatingInteger("Dominant Army Threshold", 0.5f, 1.0f, "0.00", RequireRestart = false,
            HintText = "Fraction of army that must be the same troop type to be considered the 'dominant' doctrine (0.7 = 70%).")]
        [SettingPropertyGroup("Training Model Strength", GroupOrder = 40)]  
        public float DominantThreshold { get; set; } = 0.70f;

        [SettingPropertyFloatingInteger("Quartermaster Max Bonus", 0f, 0.5f, "0.00", RequireRestart = false,
            HintText = "Maximum training bonus (as fraction) that a perfectly skilled quartermaster can provide for same-culture troops.")]
        [SettingPropertyGroup("Training Model Strength", GroupOrder = 40)]  
        public float QuartermasterMaxBonus { get; set; } = 0.15f;

        [SettingPropertyFloatingInteger("Quartermaster Skill Cap", 50f, 500f, "0", RequireRestart = false,
            HintText = "Skill cap used to scale quartermaster effectiveness. Higher = requires more skill for full bonus.")]
        [SettingPropertyGroup("Training Model Strength", GroupOrder = 40)] 
        public float QuartermasterSkillCap { get; set; } = 250f;

      

    
        // ===================================
        // 🔹 GLOBAL SCOPE & AFFECTED TARGETS
        // ===================================
        [SettingPropertyBool("Training Model Only Affect Player's Party", RequireRestart = false,
            HintText = "When enabled, the Training Model logic (XP modifiers) only applies to the player's direct party. AI parties are unaffected.")]
        [SettingPropertyGroup("Scope", GroupOrder = 90)]  
        public bool OnlyAffectPlayerPartyTraningModel { get; set; } = false;


        // ===================================
        // 🔹 GLOBAL SCOPE & AFFECTED TARGETS
        // ===================================
        [SettingPropertyBool("Base, Tier and Troop Type XP modifiers Only Affect Player's Party", RequireRestart = false,
            HintText = "When enabled, the Base, Tier and Troop Type XP modifiers only applies to the player's direct party. AI parties are unaffected.")]
        [SettingPropertyGroup("Scope", GroupOrder = 90)]  
        public bool OnlyAffectPlayerPartyBaseXP { get; set; } = false;

        // ===========================
        // 🔹 DEBUG
        // ===========================
        [SettingPropertyBool("Enable Debug Logging", RequireRestart = false,
            HintText = "When enabled, the mod will write debug lines (prefixed 'Debug TrainingModel | ...') to the game log.")]
        [SettingPropertyGroup("Debug", GroupOrder = 100)]  
        public bool LogDebugMessages { get; set; } = false;

        // ===========================
        // 🔹  Mod Modifiers Tooltip
        // ===========================
        [SettingPropertyBool("Enable Mod Modifiers Tooltip", RequireRestart = false,
            HintText = "When enabled, the troop upgrade button will show a tooltip extension of the mod XP modifiers.")]
        [SettingPropertyGroup("Debug", GroupOrder = 100)]  
        public bool EnableModModifiersTooltip { get; set; } = true;
    }
}
