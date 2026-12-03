using AttributesLib.PlayerStats;

namespace CobbsClasses.Source
{
    internal static class TraitAttributes
    {
        public static class Combat
        {
            public const string WeaponDamage = PlayerStatCodes.WeaponDamage;
            public const string WeaponDamageWhenSated = "weaponDamageWhenSated";
            public const string AcidResistance = PlayerStatCodes.AcidResistance;
            public const string AnimalResistance = PlayerStatCodes.AnimalResistance;
            public const string AnimalsDamage = PlayerStatCodes.AnimalsDamage;
            public const string ArrowBreakChance = PlayerStatCodes.ArrowBreakChance;
            public const string BareHandDamage = PlayerStatCodes.BareHandDamage;
            public const string BeeResistance = PlayerStatCodes.BeeResistance;
            public const string BludgeoningResistance = PlayerStatCodes.BludgeoningResistance;
            public const string BowDrawSpeed = PlayerStatCodes.BowDrawSpeed;
            public const string CrushingResistance = PlayerStatCodes.CrushingResistance;
            public const string DamageReductionPostRevive = "damageReductionPostRevive";
            public const string DamageReductionReviveDuration = "damageReductionReviveDuration";
            public const string DamageReductionTemporalStorm = "damageReductionTemporalStorm";
            public const string DamageResistance = PlayerStatCodes.DamageResistance;
            public const string DamageToHostiles = "damageToHostiles";
            public const string DamageToHostilesDuration = "damageToHostilesDuration";
            public const string ElectricityResistance = PlayerStatCodes.ElectricityResistance;
            public const string FireResistance = PlayerStatCodes.FireResistance;
            public const string FrostResistance = PlayerStatCodes.FrostResistance;
            public const string GlobalDamage = PlayerStatCodes.GlobalDamage;
            public const string GlobalDamageWhenSated = "globalDamageWhenSated";
            public const string GravityResistance = PlayerStatCodes.GravityResistance;
            public const string FallDamageResistance = PlayerStatCodes.LandingDamageResistance;
            public const string FallingBlockResistance = PlayerStatCodes.FallingBlockResistance;
            public const string HeatResistance = PlayerStatCodes.HeatResistance;
            public const string InjuryResistance = PlayerStatCodes.InjuryResistance;
            public const string KnockbackReceived = PlayerStatCodes.KnockbackReceived;
            public const string KnockbackWhileArmor = PlayerStatCodes.KnockbackWhileArmor;
            public const string KnockbackWhileBlocking = PlayerStatCodes.KnockbackWhileBlocking;
            public const string MechanicalResistance = PlayerStatCodes.MechanicalResistance;
            public const string PiercingResistance = PlayerStatCodes.PiercingResistance;
            public const string PlayerResistance = PlayerStatCodes.PlayerResistance;
            public const string PlayersDamage = PlayerStatCodes.PlayersDamage;
            public const string PoisonResistance = PlayerStatCodes.PoisonResistance;
            public const string RangedWeaponsAcc = PlayerStatCodes.RangedWeaponsAcc;
            public const string RustedDamage = PlayerStatCodes.RustedDamage;
            public const string RustedResistance = PlayerStatCodes.RustedResistance;
            public const string SlashingResistance = PlayerStatCodes.SlashingResistance;
            public const string SuffocationResistance = PlayerStatCodes.SuffocationResistance;
        }

        public static class Crafting
        {
            public const string CuttingSpoilageRate = PlayerStatCodes.CuttingSpoilageRate;
            public const string DismantleFurniture = PlayerStatCodes.DismantleFurniture;
            public const string SeasoningSlot = PlayerStatCodes.SeasoningSlot;
            public const string ButcherBonus = PlayerStatCodes.ButcherBonus;
            public const string ButcherSpeedMul = PlayerStatCodes.ButcherSpeedMul;
            public const string SkinningBonus = PlayerStatCodes.SkinningBonus;
            public const string SkinningSpeedMul = PlayerStatCodes.SkinningSpeedMul;
            public const string GlassworkingSpeedMul = PlayerStatCodes.GlassworkingSpeedMul;
            public const string SpindleSpeedMul = PlayerStatCodes.SpindleSpeedMul;
            public const string SpinningWheelSpeedMul = PlayerStatCodes.SpinningWheelSpeedMul;
            public const string LoomSpeedMul = PlayerStatCodes.LoomSpeedMul;
            public const string BoardProductionMultiplier = PlayerStatCodes.BoardProductionMultiplier;
            public const string DebarkingSpeedMul = PlayerStatCodes.DebarkingSpeedMul;
            public const string WoodChopSpeedMul = PlayerStatCodes.WoodChopSpeedMul;
            public const string PlugWorkModifier = PlayerStatCodes.PlugWorkModifier;
            public const string BloomeryAmountMul = PlayerStatCodes.BloomeryAmountMul;
            public const string BloomeryFuelEfficiency = PlayerStatCodes.BloomeryFuelEfficiency;
            public const string BloomeryRecoveryAmount = PlayerStatCodes.BloomeryRecoveryAmount;
            public const string BloomerySpeedMul = PlayerStatCodes.BloomerySpeedMul;
            public const string CanCraftHotItems = PlayerStatCodes.CanCraftHotItems;
            public const string CanHoldHotItems = PlayerStatCodes.CanHoldHotItems;
            public const string ChiselExtraVoxels = PlayerStatCodes.ChiselExtraVoxels;
            public const string ClayformingPoints = PlayerStatCodes.ClayformingPoints;
            public const string ClayRecovery = PlayerStatCodes.ClayRecovery;
            public const string LabelsFree = PlayerStatCodes.LabelsFree;
            public const string SewingDurabilityLoss = PlayerStatCodes.SewingDurabilityLoss;
            public const string SewingThreadMul = PlayerStatCodes.SewingThreadMul;
            public const string PotionBrewTime = PlayerStatCodes.PotionBrewTime;
            public const string PotionDuration = PlayerStatCodes.PotionDuration;
            public const string PotionPenalty = PlayerStatCodes.PotionPenalty;
            public const string CoatingDuration = PlayerStatCodes.CoatingDuration;
            public const string FishTrapSpeedMul = PlayerStatCodes.FishTrapSpeedMul;
            public const string FishingDurabilityLoss = PlayerStatCodes.FishingDurabilityLoss;
            public const string MillingSpeedMul = PlayerStatCodes.MillingSpeedMul;
            public const string PigmentCostReduction = PlayerStatCodes.PigmentCostReduction;
            public const string PotterySpeedMul = PlayerStatCodes.PotterySpeedMul;
            public const string WorkItemCoolingReduction = PlayerStatCodes.WorkItemCoolingReduction;
        }

        public static class Equipment
        {
            public const string ArmorDurabilityLoss = PlayerStatCodes.ArmorDurabilityLoss;
            public const string ArmorHungerAffectednessLightArmor = "armorHungerAffectednessLightArmor";
            public const string ArmorWalkSpeedAffectednessLightArmor = "armorWalkSpeedAffectednessLightArmor";
            public const string ClothesPaintMul = PlayerStatCodes.ClothesPaintMul;
            public const string ClothesProfessionBonus = PlayerStatCodes.ClothesProfessionBonus;
            public const string ShieldDurabilityLoss = PlayerStatCodes.ShieldDurabilityLoss;
            public const string ArmorFlatProtection = PlayerStatCodes.ArmorFlatProtection;
            public const string ArmorHealingAffectedness = PlayerStatCodes.ArmorHealingAffectedness;
            public const string ArmorHungerAffectedness = PlayerStatCodes.ArmorHungerAffectedness;
            public const string ArmorProtection = PlayerStatCodes.ArmorProtection;
            public const string ArmorRangedAffectedness = PlayerStatCodes.ArmorRangedAffectedness;
            public const string ArmorWalkSpeedAffectedness = PlayerStatCodes.ArmorWalkSpeedAffectedness;
            public const string ClothingDurabilityLoss = PlayerStatCodes.ClothingDurabilityLoss;
            public const string ClothingRepairEfficiency = PlayerStatCodes.ClothingRepairEfficiency;
            public const string ExtraTemperingDurability = PlayerStatCodes.ExtraTemperingDurability;
            public const string QuenchingShatterChance = PlayerStatCodes.QuenchingShatterChance;
            public const string RepairEfficiency = PlayerStatCodes.RepairEfficiency;
            public const string SharpeningDurabilityLoss = PlayerStatCodes.SharpeningDurabilityLoss;
            public const string SharpeningMax = PlayerStatCodes.SharpeningMax;
            public const string ShieldBlockChance = PlayerStatCodes.ShieldBlockChance;
            public const string ShieldProtection = PlayerStatCodes.ShieldProtection;
        }

        public static class Food
        {
            public const string FoodBuffRate = PlayerStatCodes.FoodBuffRate;
            public const string HideMealSafety = PlayerStatCodes.HideMealSafety;
            public const string HideNutritionInfo = PlayerStatCodes.HideNutritionInfo;
            public const string HideCraftingInfo = PlayerStatCodes.HideCraftingInfo;
            public const string BasicFoodSatiety = PlayerStatCodes.BasicFoodSatiety;
            public const string CrockFreshness = PlayerStatCodes.CrockFreshness;
            public const string FoodDecayRate = PlayerStatCodes.FoodDecayRate;
            public const string FoodExtraServings = PlayerStatCodes.FoodExtraServings;
            public const string NutritionDecayRate = PlayerStatCodes.NutritionDecayRate;
            public const string RawFoodSatiety = PlayerStatCodes.RawFoodSatiety;
            public const string SpoiltFoodPenalty = PlayerStatCodes.SpoiltFoodPenalty;
        }

        public static class Gathering
        {
            public const string AnimalHarvestingTime = PlayerStatCodes.AnimalHarvestingTime;
            public const string CharcoalYieldMul = PlayerStatCodes.CharcoalYieldMul;
            public const string ClayYieldMul = PlayerStatCodes.ClayYieldMul;
            public const string MushroomYieldMul = PlayerStatCodes.MushroomYieldMul;
            public const string SaplingYieldMul = PlayerStatCodes.SaplingYieldMul;
            public const string StickYieldMul = PlayerStatCodes.StickYieldMul;
            public const string WildCropDropRate = PlayerStatCodes.WildCropDropRate;
            public const string AnimalAllYield = PlayerStatCodes.AnimalAllYield;
            public const string AnimalBoneYield = PlayerStatCodes.AnimalBoneYield;
            public const string AnimalFatYield = PlayerStatCodes.AnimalFatYield;
            public const string AnimalHideYield = PlayerStatCodes.AnimalHideYield;
            public const string AnimalMeatYield = PlayerStatCodes.AnimalMeatYield;
            public const string AnimalSeekingRange = PlayerStatCodes.AnimalSeekingRange;
            public const string BerryYieldMul = PlayerStatCodes.BerryYieldMul;
            public const string CanSalvageMetal = PlayerStatCodes.CanSalvageMetal;
            public const string CropDropRate = PlayerStatCodes.CropDropRate;
            public const string CuttingYieldMul = PlayerStatCodes.CuttingYieldMul;
            public const string DomesticatedAnimalNoFlee = PlayerStatCodes.DomesticatedAnimalNoFlee;
            public const string EggYieldMul = PlayerStatCodes.EggYieldMul;
            public const string FertilizerEfficiency = PlayerStatCodes.FertilizerEfficiency;
            public const string FishMeatYield = PlayerStatCodes.FishMeatYield;
            public const string FishmeatYieldMul = PlayerStatCodes.FishmeatYieldMul;
            public const string FlowerYieldMul = PlayerStatCodes.FlowerYieldMul;
            public const string FruitYieldMul = PlayerStatCodes.FruitYieldMul;
            public const string GrassYieldMul = PlayerStatCodes.GrassYieldMul;
            public const string HarvestSpeedMul = PlayerStatCodes.HarvestSpeedMul;
            public const string HoneycombYield = PlayerStatCodes.HoneycombYield;
            public const string LogYieldMul = PlayerStatCodes.LogYieldMul;
            public const string MechanicalHarvestRate = PlayerStatCodes.MechanicalHarvestRate;
            public const string MilkYieldMul = PlayerStatCodes.MilkYieldMul;
            public const string PanningLuck = PlayerStatCodes.PanningLuck;
            public const string PanningSpeedMul = PlayerStatCodes.PanningSpeedMul;
            public const string PeatYieldMul = PlayerStatCodes.PeatYieldMul;
            public const string ReedsYieldMul = PlayerStatCodes.ReedsYieldMul;
            public const string ResinYieldMul = PlayerStatCodes.ResinYieldMul;
            public const string RustedSalvageYield = PlayerStatCodes.RustedSalvageYield;
            public const string SeedYieldMul = PlayerStatCodes.SeedYieldMul;
            public const string StoneYieldMul = PlayerStatCodes.StoneYieldMul;
            public const string WateringConsumption = PlayerStatCodes.WateringConsumption;
            public const string WildAnimalNoFlee = PlayerStatCodes.WildAnimalNoFlee;
            public const string WildAnimalPassive = PlayerStatCodes.WildAnimalPassive;
            public const string WormYieldMul = PlayerStatCodes.WormYieldMul;
        }

        public static class Inventory
        {
            public const string AnimalInventoryMultiplier = PlayerStatCodes.AnimalInventoryMultiplier;
            public const string BackpackInventoryMultiplier = PlayerStatCodes.BackpackInventoryMultiplier;
            public const string VehicleInventoryMultiplier = PlayerStatCodes.VehicleInventoryMultiplier;
        }

        public static class Movement
        {
            public const string BoatSpeed = PlayerStatCodes.BoatSpeed;
            public const string JumpHeightMul = PlayerStatCodes.JumpHeightMul;
            public const string JumpHeightMulAlone = "jumpHeightMulAlone";
            public const string MountSpeed = PlayerStatCodes.MountSpeed;
            public const string MoveSpeed = PlayerStatCodes.MoveSpeed;
            public const string MoveSpeedAlone = "moveSpeedAlone";
            public const string MovespeedFromProtectionDuration = "movespeedFromProtectionDuration";
            public const string MovespeedFromProtector = "movespeedFromProtector";
            public const string MoveSpeedWhenSated = "moveSpeedWhenSated";
            public const string RoadSpeedBonus = PlayerStatCodes.RoadSpeedBonus;
            public const string SneakSpeed = PlayerStatCodes.SneakSpeed;
            public const string SwimSpeed = PlayerStatCodes.SwimSpeed;
            public const string VehicleMovespeed = PlayerStatCodes.VehicleMovespeed;
            public const string Walkspeed = PlayerStatCodes.WalkSpeed;
        }

        public static class Survival
        {
            public const string HotTemperatureRange = PlayerStatCodes.HotTemperatureRange;
            public const string HungerrateOutside = "hungerrateOutside";
            public const string TemporalGearTLRepairCost = PlayerStatCodes.TemporalGearTLRepairCost;
            public const string BreathCapacity = PlayerStatCodes.BreathCapacity;
            public const string ColdTemperatureRange = PlayerStatCodes.ColdTemperatureRange;
            public const string DarkvisionStrength = PlayerStatCodes.DarkvisionStrength;
            public const string DarkvisionStrengthUnderground = "darkvisionStrengthUnderground";
            public const string DryingSpeedMul = PlayerStatCodes.DryingSpeedMul;
            public const string EnvironmentStabilityChange = PlayerStatCodes.EnvironmentStabilityChange;
            public const string EnvironmentStabilityResistance = PlayerStatCodes.EnvironmentStabilityResistance;
            public const string HallucinationResistance = PlayerStatCodes.HallucinationResistance;
            public const string HallucinogenPenalty = PlayerStatCodes.HallucinogenPenalty;
            public const string HealingItemEffectiveness = PlayerStatCodes.HealingItemEffectiveness;
            public const string HealingItemSpeedMul = PlayerStatCodes.HealingItemSpeedMul;
            public const string HealthRegenFlat = PlayerStatCodes.HealthRegenFlat;
            public const string HealthRegenRate = PlayerStatCodes.HealthRegenRate;
            public const string HealthRegenRateWhenSated = "healthRegenRateWhenSated";
            public const string HungerDamageResistance = PlayerStatCodes.HungerDamageResistance;
            public const string UnrestedSpeedPenalty = "unrestedSpeedPenalty";
            public const string Hungerrate = PlayerStatCodes.HungerRate;
            public const string HungerrateAlone = "hungerrateAlone";
            public const string IntoxicationPenalty = PlayerStatCodes.IntoxicationPenalty;
            public const string MaxHealthmul = PlayerStatCodes.MaxHealthmul;
            public const string MaxHungerMul = PlayerStatCodes.MaxHungerMul;
            public const string SatedBonusFullMultiplier = "satedBonusFullMultiplier";
            public const string SprintHungerRate = PlayerStatCodes.SprintHungerRate;
            public const string StabilityLossFromPlayers = "stabilityLossFromPlayers";
            public const string StabilityLossResistance = PlayerStatCodes.StabilityLossResistance;
            public const string SurfaceStabilityLoss = "surfaceStabilityLoss";
            public const string TargetedRegenDuration = "targetedRegenDuration";
            public const string TargetedRegenPerSecond = "targetedRegenPerSecond";
            public const string UndergroundStabilityResistance = "undergroundStabilityResistance";
            public const string WetResistance = PlayerStatCodes.WetResistance;
        }

        public static class Tools
        {
            public const string AxeDurabilityLoss = PlayerStatCodes.AxeDurabilityLoss;
            public const string AxeReach = PlayerStatCodes.AxeReach;
            public const string AxeSpeedMul = PlayerStatCodes.AxeSpeedMul;
            public const string BladeDamage = PlayerStatCodes.BladeDamage;
            public const string BladeDurabilityLoss = PlayerStatCodes.BladeDurabilityLoss;
            public const string BowDurabilityLoss = PlayerStatCodes.BowDurabilityLoss;
            public const string ChiselDurabilityLoss = PlayerStatCodes.ChiselDurabilityLoss;
            public const string ChiselReach = PlayerStatCodes.ChiselReach;
            public const string ChiselSpeedMul = PlayerStatCodes.ChiselSpeedMul;
            public const string ClubDamage = PlayerStatCodes.ClubDamage;
            public const string ClubDurabilityLoss = PlayerStatCodes.ClubDurabilityLoss;
            public const string FishingReach = PlayerStatCodes.FishingReach;
            public const string FishingSpeedMul = PlayerStatCodes.FishingSpeedMul;
            public const string HammerDurabilityLoss = PlayerStatCodes.HammerDurabilityLoss;
            public const string HammerReach = PlayerStatCodes.HammerReach;
            public const string HammerSpeedMul = PlayerStatCodes.HammerSpeedMul;
            public const string HoeDurabilityLoss = PlayerStatCodes.HoeDurabilityLoss;
            public const string HoeReach = PlayerStatCodes.HoeReach;
            public const string HoeSpeedMul = PlayerStatCodes.HoeSpeedMul;
            public const string InkDurabilityLoss = PlayerStatCodes.InkDurabilityLoss;
            public const string KnifeDamage = PlayerStatCodes.KnifeDamage;
            public const string KnifeDurabilityLoss = PlayerStatCodes.KnifeDurabilityLoss;
            public const string PickaxeDurabilityLoss = PlayerStatCodes.PickaxeDurabilityLoss;
            public const string PickaxeReach = PlayerStatCodes.PickaxeReach;
            public const string PickaxeSpeedMul = PlayerStatCodes.PickaxeSpeedMul;
            public const string SawDurabilityLoss = PlayerStatCodes.SawDurabilityLoss;
            public const string SawReach = PlayerStatCodes.SawReach;
            public const string SawSpeedMul = PlayerStatCodes.SawSpeedMul;
            public const string ScytheDurabilityLoss = PlayerStatCodes.ScytheDurabilityLoss;
            public const string ScytheReach = PlayerStatCodes.ScytheReach;
            public const string ScytheSpeedMul = PlayerStatCodes.ScytheSpeedMul;
            public const string ShieldDamage = PlayerStatCodes.ShieldDamage;
            public const string ShovelDurabilityLoss = PlayerStatCodes.ShovelDurabilityLoss;
            public const string ShovelReach = PlayerStatCodes.ShovelReach;
            public const string ShovelSpeedMul = PlayerStatCodes.ShovelSpeedMul;
            public const string SpearDamage = PlayerStatCodes.SpearDamage;
            public const string SpearDurabilityLoss = PlayerStatCodes.SpearDurabilityLoss;
            public const string TongsDurabilityLoss = PlayerStatCodes.TongsDurabilityLoss;
            public const string TongsReach = PlayerStatCodes.TongsReach;
            public const string TongsSpeedMul = PlayerStatCodes.TongsSpeedMul;
            public const string ToolDamage = PlayerStatCodes.ToolDamage;
            public const string ToolReach = PlayerStatCodes.ToolReach;
            public const string ToolSpeedMulWhenSated = "toolSpeedMulWhenSated";
            public const string WormgrunterDurabilityLoss = PlayerStatCodes.WormgrunterDurabilityLoss;
            public const string WormgrunterReach = PlayerStatCodes.WormgrunterReach;
            public const string WormgrunterSpeedMul = PlayerStatCodes.WormgrunterSpeedMul;
            public const string WrenchDurabilityLoss = PlayerStatCodes.WrenchDurabilityLoss;
            public const string WrenchReach = PlayerStatCodes.WrenchReach;
            public const string WrenchSpeedMul = PlayerStatCodes.WrenchSpeedMul;
            public const string WritingDurabilityLoss = PlayerStatCodes.WritingDurabilityLoss;
            public const string WritingReach = PlayerStatCodes.WritingReach;
            public const string GlobalReach = PlayerStatCodes.GlobalReach;
            public const string GlobalDurabilityLoss = PlayerStatCodes.GlobalDurabilityLoss;
            public const string ToolDurabilityLoss = PlayerStatCodes.ToolDurabilityLoss;
            public const string WeaponDurabilityLoss = PlayerStatCodes.WeaponDurabilityLoss;
            public const string WorkInProgress = PlayerStatCodes.WorkInProgress;
            public const string GlobalSpeedMul = PlayerStatCodes.GlobalSpeedMul;
            public const string GlobalSpeedMulWhenFull = "globalSpeedMulWhenFull";
            public const string GlobalSpeedMulWhenSated = "globalSpeedMulWhenSated";
            public const string MiningSpeedMul = PlayerStatCodes.MiningSpeed;
            public const string ToolSpeed = PlayerStatCodes.ToolSpeed;
            public const string ToolSpeedMul = PlayerStatCodes.ToolSpeedMul;
        }

        public static class Trading
        {
            public const string CanMerchantRelation = PlayerStatCodes.CanMerchantRelation;
            public const string MerchantBuyModifier = PlayerStatCodes.MerchantBuyModifier;
            public const string MerchantSellModifier = PlayerStatCodes.MerchantSellModifier;
            public const string MerchantSpecialStock = "merchantSpecialStock";
        }

        public static class Vanilla
        {
            public const string AnimalLootDropRate = PlayerStatCodes.AnimalLootDropRate;
            public const string BowDrawingStrength = PlayerStatCodes.BowDrawingStrength;
            public const string MaxhealthExtraPoints = PlayerStatCodes.MaxhealthExtraPoints;
            public const string MechanicalsDamage = PlayerStatCodes.MechanicalsDamage;
            public const string OreDropRate = PlayerStatCodes.OreDropRate;
            public const string RangedWeaponsDamage = PlayerStatCodes.RangedWeaponsDamage;
            public const string RangedWeaponsSpeed = PlayerStatCodes.RangedWeaponsSpeed;
            public const string RustyGearDropRate = PlayerStatCodes.RustyGearDropRate;
            public const string VesselContentsDropRate = PlayerStatCodes.VesselContentsDropRate;
        }

        public static class ModIntegration
        {
            public const string CarcassDrainRate = PlayerStatCodes.CarcassDrainRate;
            public const string CoatRaw = PlayerStatCodes.CoatRaw;
            public const string EatReagents = PlayerStatCodes.EatReagents;
            public const string HeavyCarryMovespeedAffectedness = PlayerStatCodes.HeavyCarryMovespeedAffectedness;
            public const string PoisonPenalty = PlayerStatCodes.PoisonPenalty;
            public const string RuinedCarcassPenalty = PlayerStatCodes.RuinedCarcassPenalty;
            public const string Trackdecay = PlayerStatCodes.Trackdecay;
        }

    }
}
