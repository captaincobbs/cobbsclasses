using AttributesLib.PlayerStats;

namespace CobbsClasses.Source
{
    internal static class TraitAttributes
    {
        public static class Combat
        {
            public const string WeaponDamage = PlayerStatCodes.WEAPON_DAMAGE;
            public const string WeaponDamageWhenSated = "weaponDamageWhenSated";
            public const string AcidResistance = PlayerStatCodes.ACID_RESISTANCE;
            public const string AnimalResistance = PlayerStatCodes.ANIMAL_RESISTANCE;
            public const string AnimalsDamage = PlayerStatCodes.ANIMALS_DAMAGE;
            public const string ArrowBreakChance = PlayerStatCodes.ARROW_BREAK_CHANCE;
            public const string BareHandDamage = PlayerStatCodes.BARE_HAND_DAMAGE;
            public const string BeeResistance = PlayerStatCodes.BEE_RESISTANCE;
            public const string BludgeoningResistance = PlayerStatCodes.BLUDGEONING_RESISTANCE;
            public const string BowDrawSpeed = PlayerStatCodes.BOW_DRAW_SPEED;
            public const string CrushingResistance = PlayerStatCodes.CRUSHING_RESISTANCE;
            public const string DamageReductionPostRevive = "damageReductionPostRevive";
            public const string DamageReductionReviveDuration = "damageReductionReviveDuration";
            public const string DamageReductionTemporalStorm = "damageReductionTemporalStorm";
            public const string DamageResistance = PlayerStatCodes.DAMAGE_RESISTANCE;
            public const string DamageToHostiles = "damageToHostiles";
            public const string DamageToHostilesDuration = "damageToHostilesDuration";
            public const string ElectricityResistance = PlayerStatCodes.ELECTRICITY_RESISTANCE;
            public const string FireResistance = PlayerStatCodes.FIRE_RESISTANCE;
            public const string FrostResistance = PlayerStatCodes.FROST_RESISTANCE;
            public const string GlobalDamage = PlayerStatCodes.GLOBAL_DAMAGE;
            public const string GlobalDamageWhenSated = "globalDamageWhenSated";
            public const string GravityResistance = PlayerStatCodes.GRAVITY_RESISTANCE;
            public const string FallDamageResistance = PlayerStatCodes.LANDING_DAMAGE_RESISTANCE;
            public const string FallingBlockResistance = PlayerStatCodes.FALLING_BLOCK_RESISTANCE;
            public const string HeatResistance = PlayerStatCodes.HEAT_RESISTANCE;
            public const string InjuryResistance = PlayerStatCodes.INJURY_RESISTANCE;
            public const string KnockbackReceived = PlayerStatCodes.KNOCKBACK_RECEIVED;
            public const string KnockbackWhileArmor = PlayerStatCodes.KNOCKBACK_WHILE_ARMOR;
            public const string KnockbackWhileBlocking = PlayerStatCodes.KNOCKBACK_WHILE_BLOCKING;
            public const string MechanicalResistance = PlayerStatCodes.MECHANICAL_RESISTANCE;
            public const string PiercingResistance = PlayerStatCodes.PIERCING_RESISTANCE;
            public const string PlayerResistance = PlayerStatCodes.PLAYER_RESISTANCE;
            public const string PlayersDamage = PlayerStatCodes.PLAYERS_DAMAGE;
            public const string PoisonResistance = PlayerStatCodes.POISON_RESISTANCE;
            public const string RangedWeaponsAcc = PlayerStatCodes.RANGED_WEAPONS_ACC;
            public const string RustedDamage = PlayerStatCodes.RUSTED_DAMAGE;
            public const string RustedPassive = PlayerStatCodes.RUSTED_PASSIVE;
            public const string RustedResistance = PlayerStatCodes.RUSTED_RESISTANCE;
            public const string SlashingResistance = PlayerStatCodes.SLASHING_RESISTANCE;
            public const string SuffocationResistance = PlayerStatCodes.SUFFOCATION_RESISTANCE;
        }

        public static class Crafting
        {
            public const string CuttingSpoilageRate = PlayerStatCodes.CUTTING_SPOILAGE_RATE;
            public const string FireclayBrickBloomeryBreakReduction = PlayerStatCodes.FIRECLAY_BRICK_BLOOMERY_BREAK_REDUCTION;
            public const string DismantleFurniture = PlayerStatCodes.DISMANTLE_FURNITURE;
            public const string SeasoningSlot = PlayerStatCodes.SEASONING_SLOT;
            public const string ButcherBonus = PlayerStatCodes.BUTCHER_BONUS;
            public const string ButcherSpeedMul = PlayerStatCodes.BUTCHER_SPEED_MUL;
            public const string SkinningBonus = PlayerStatCodes.SKINNING_BONUS;
            public const string SkinningSpeedMul = PlayerStatCodes.SKINNING_SPEED_MUL;
            public const string GlassworkingSpeedMul = PlayerStatCodes.GLASSWORKING_SPEED_MUL;
            public const string SpindleSpeedMul = PlayerStatCodes.SPINDLE_SPEED_MUL;
            public const string SpinningWheelSpeedMul = PlayerStatCodes.SPINNING_WHEEL_SPEED_MUL;
            public const string LoomSpeedMul = PlayerStatCodes.LOOM_SPEED_MUL;
            public const string BoardYieldMul = PlayerStatCodes.BOARD_YIELD_MUL;
            public const string DebarkingSpeedMul = PlayerStatCodes.DEBARKING_SPEED_MUL;
            public const string WoodChopSpeedMul = PlayerStatCodes.WOOD_CHOP_SPEED_MUL;
            public const string PlugWorkModifier = PlayerStatCodes.PLUG_WORK_MODIFIER;
            public const string BloomeryAmountMul = PlayerStatCodes.BLOOMERY_AMOUNT_MUL;
            public const string BloomeryFuelEfficiency = PlayerStatCodes.BLOOMERY_FUEL_EFFICIENCY;
            public const string BloomeryRecoveryAmount = PlayerStatCodes.BLOOMERY_RECOVERY_AMOUNT;
            public const string BloomerySpeedMul = PlayerStatCodes.BLOOMERY_SPEED_MUL;
            public const string CanCraftHotItems = PlayerStatCodes.CAN_CRAFT_HOT_ITEMS;
            public const string CanHoldHotItems = PlayerStatCodes.CAN_HOLD_HOT_ITEMS;
            public const string ChiselExtraVoxels = PlayerStatCodes.CHISEL_EXTRA_VOXELS;
            public const string ClayformingPoints = PlayerStatCodes.CLAYFORMING_POINTS;
            public const string ClayBrushSize = PlayerStatCodes.CLAY_BRUSH_SIZE;
            public const string ClayFormingSpeedMul = PlayerStatCodes.CLAY_FORMING_SPEED_MUL;
            public const string ClayRecovery = PlayerStatCodes.CLAY_RECOVERY;
            public const string LabelsFree = PlayerStatCodes.LABELS_FREE;
            public const string SewingDurabilityLoss = PlayerStatCodes.SEWING_DURABILITY_LOSS;
            public const string SewingThreadMul = PlayerStatCodes.SEWING_THREAD_MUL;
            public const string PotionBrewTime = PlayerStatCodes.POTION_BREW_TIME;
            public const string PotionDuration = PlayerStatCodes.POTION_DURATION;
            public const string PotionPenalty = PlayerStatCodes.POTION_PENALTY;
            public const string CoatingDuration = PlayerStatCodes.COATING_DURATION;
            public const string FishTrapSpeedMul = PlayerStatCodes.FISH_TRAP_SPEED_MUL;
            public const string FishingDurabilityLoss = PlayerStatCodes.FISHING_DURABILITY_LOSS;
            public const string MillingSpeedMul = PlayerStatCodes.MILLING_SPEED_MUL;
            public const string PigmentCostReduction = PlayerStatCodes.PIGMENT_COST_REDUCTION;
            public const string PotterySpeedMul = PlayerStatCodes.POTTERY_SPEED_MUL;
            public const string WorkItemCoolingReduction = PlayerStatCodes.WORK_ITEM_COOLING_REDUCTION;
        }

        public static class Equipment
        {
            public const string ArmorDurabilityLoss = PlayerStatCodes.ARMOR_DURABILITY_LOSS;
            public const string ArmorHungerAffectednessLightArmor = "armorHungerAffectednessLightArmor";
            public const string ArmorWalkSpeedAffectednessLightArmor = "armorWalkSpeedAffectednessLightArmor";
            public const string ClothesPaintMul = PlayerStatCodes.CLOTHES_PAINT_MUL;
            public const string ClothesProfessionBonus = PlayerStatCodes.CLOTHES_PROFESSION_BONUS;
            public const string ShieldDurabilityLoss = PlayerStatCodes.SHIELD_DURABILITY_LOSS;
            public const string ArmorFlatProtection = PlayerStatCodes.ARMOR_FLAT_PROTECTION;
            public const string ArmorHealingAffectedness = PlayerStatCodes.ARMOR_HEALING_AFFECTEDNESS;
            public const string ArmorHungerAffectedness = PlayerStatCodes.ARMOR_HUNGER_AFFECTEDNESS;
            public const string ArmorProtection = PlayerStatCodes.ARMOR_PROTECTION;
            public const string ArmorRangedAffectedness = PlayerStatCodes.ARMOR_RANGED_AFFECTEDNESS;
            public const string ArmorWalkSpeedAffectedness = PlayerStatCodes.ARMOR_WALK_SPEED_AFFECTEDNESS;
            public const string ClothingDurabilityLoss = PlayerStatCodes.CLOTHING_DURABILITY_LOSS;
            public const string ClothingRepairEfficiency = PlayerStatCodes.CLOTHING_REPAIR_EFFICIENCY;
            public const string ExtraTemperingDurability = PlayerStatCodes.EXTRA_TEMPERING_DURABILITY;
            public const string QuenchingShatterChance = PlayerStatCodes.QUENCHING_SHATTER_CHANCE;
            public const string RepairEfficiency = PlayerStatCodes.REPAIR_EFFICIENCY;
            public const string SharpeningDurabilityLoss = PlayerStatCodes.SHARPENING_DURABILITY_LOSS;
            public const string SharpeningMax = PlayerStatCodes.SHARPENING_MAX;
            public const string ShieldBlockChance = PlayerStatCodes.SHIELD_BLOCK_CHANCE;
            public const string ShieldProtection = PlayerStatCodes.SHIELD_PROTECTION;
        }

        public static class Food
        {
            public const string FoodBuffRate = PlayerStatCodes.FOOD_BUFF_RATE;
            public const string HideMealSafety = PlayerStatCodes.HIDE_MEAL_SAFETY;
            public const string HideNutritionInfo = PlayerStatCodes.HIDE_NUTRITION_INFO;
            public const string HideCraftingInfo = PlayerStatCodes.HIDE_CRAFTING_INFO;
            public const string BasicFoodSatiety = PlayerStatCodes.BASIC_FOOD_SATIETY;
            public const string CrockFreshness = PlayerStatCodes.CROCK_FRESHNESS;
            public const string FoodDecayRate = PlayerStatCodes.FOOD_DECAY_RATE;
            public const string FoodExtraServings = PlayerStatCodes.FOOD_EXTRA_SERVINGS;
            public const string NutritionDecayRate = PlayerStatCodes.NUTRITION_DECAY_RATE;
            public const string RawFoodSatiety = PlayerStatCodes.RAW_FOOD_SATIETY;
            public const string SpoiltFoodPenalty = PlayerStatCodes.SPOILT_FOOD_PENALTY;
        }

        public static class Gathering
        {
            public const string AnimalHarvestingTime = PlayerStatCodes.ANIMAL_HARVESTING_TIME;
            public const string CharcoalYieldMul = PlayerStatCodes.CHARCOAL_YIELD_MUL;
            public const string ClayYieldMul = PlayerStatCodes.CLAY_YIELD_MUL;
            public const string MushroomYieldMul = PlayerStatCodes.MUSHROOM_YIELD_MUL;
            public const string SaplingYieldMul = PlayerStatCodes.SAPLING_YIELD_MUL;
            public const string StickYieldMul = PlayerStatCodes.STICK_YIELD_MUL;
            public const string WildCropDropRate = PlayerStatCodes.WILD_CROP_DROP_RATE;
            public const string AnimalAllYieldMul = PlayerStatCodes.ANIMAL_ALL_YIELD_MUL;
            public const string AnimalBoneYieldMul = PlayerStatCodes.ANIMAL_BONE_YIELD_MUL;
            public const string AnimalFatYieldMul = PlayerStatCodes.ANIMAL_FAT_YIELD_MUL;
            public const string AnimalHideYieldMul = PlayerStatCodes.ANIMAL_HIDE_YIELD_MUL;
            public const string AnimalMeatYieldMul = PlayerStatCodes.ANIMAL_MEAT_YIELD_MUL;
            public const string AnimalSeekingRange = PlayerStatCodes.ANIMAL_SEEKING_RANGE;
            public const string BerryYieldMul = PlayerStatCodes.BERRY_YIELD_MUL;
            public const string CanSalvageMetal = PlayerStatCodes.CAN_SALVAGE_METAL;
            public const string CropDropRate = PlayerStatCodes.CROP_DROP_RATE;
            public const string CuttingGrowthRate = PlayerStatCodes.CUTTING_GROWTH_RATE;
            public const string CuttingYieldMul = PlayerStatCodes.CUTTING_YIELD_MUL;
            public const string DomesticatedAnimalNoFlee = PlayerStatCodes.DOMESTICATED_ANIMAL_NO_FLEE;
            public const string EggYieldMul = PlayerStatCodes.EGG_YIELD_MUL;
            public const string FertilizerEfficiency = PlayerStatCodes.FERTILIZER_EFFICIENCY;
            public const string FishMeatYieldMul = PlayerStatCodes.FISH_MEAT_YIELD_MUL;
            public const string FlowerYieldMul = PlayerStatCodes.FLOWER_YIELD_MUL;
            public const string FruitYieldMul = PlayerStatCodes.FRUIT_YIELD_MUL;
            public const string GrassYieldMul = PlayerStatCodes.GRASS_YIELD_MUL;
            public const string HarvestSpeedMul = PlayerStatCodes.HARVEST_SPEED_MUL;
            public const string HoneycombYieldMul = PlayerStatCodes.HONEYCOMB_YIELD_MUL;
            public const string LogYieldMul = PlayerStatCodes.LOG_YIELD_MUL;
            public const string MechanicalSalvageYieldMul = PlayerStatCodes.MECHANICAL_SALVAGE_YIELD_MUL;
            public const string MilkYieldMul = PlayerStatCodes.MILK_YIELD_MUL;
            public const string PanningLuck = PlayerStatCodes.PANNING_LUCK;
            public const string PanningSpeedMul = PlayerStatCodes.PANNING_SPEED_MUL;
            public const string PeatYieldMul = PlayerStatCodes.PEAT_YIELD_MUL;
            public const string ReedsYieldMul = PlayerStatCodes.REEDS_YIELD_MUL;
            public const string ResinYieldMul = PlayerStatCodes.RESIN_YIELD_MUL;
            public const string RustedSalvageYieldMul = PlayerStatCodes.RUSTED_SALVAGE_YIELD_MUL;
            public const string SeedYieldMul = PlayerStatCodes.SEED_YIELD_MUL;
            public const string StoneYieldMul = PlayerStatCodes.STONE_YIELD_MUL;
            public const string WateringConsumption = PlayerStatCodes.WATERING_CONSUMPTION;
            public const string WildAnimalNoFlee = PlayerStatCodes.WILD_ANIMAL_NO_FLEE;
            public const string WildAnimalPassive = PlayerStatCodes.WILD_ANIMAL_PASSIVE;
            public const string WormYieldMul = PlayerStatCodes.WORM_YIELD_MUL;
        }

        public static class Inventory
        {
            public const string StorageVesselExtraSlots = PlayerStatCodes.STORAGE_VESSEL_EXTRA_SLOTS;
            public const string PotteryFoodPreservation = PlayerStatCodes.POTTERY_FOOD_PRESERVATION;
            public const string PotteryHeatRate = PlayerStatCodes.POTTERY_HEAT_RATE;
            public const string AnimalInventoryMultiplier = PlayerStatCodes.ANIMAL_INVENTORY_MULTIPLIER;
            public const string BackpackInventoryMultiplier = PlayerStatCodes.BACKPACK_INVENTORY_MULTIPLIER;
            public const string VehicleInventoryMultiplier = PlayerStatCodes.VEHICLE_INVENTORY_MULTIPLIER;
        }

        public static class Movement
        {
            public const string BoatSpeed = PlayerStatCodes.BOAT_SPEED;
            public const string JumpHeightMul = PlayerStatCodes.JUMP_HEIGHT_MUL;
            public const string JumpHeightMulAlone = "jumpHeightMulAlone";
            public const string MountSpeed = PlayerStatCodes.MOUNT_SPEED;
            public const string MoveSpeed = PlayerStatCodes.MOVE_SPEED;
            public const string MoveSpeedAlone = "moveSpeedAlone";
            public const string MovespeedFromProtectionDuration = "movespeedFromProtectionDuration";
            public const string MovespeedFromProtector = "movespeedFromProtector";
            public const string MoveSpeedWhenSated = "moveSpeedWhenSated";
            public const string RoadSpeedBonus = PlayerStatCodes.ROAD_SPEED_BONUS;
            public const string SneakSpeed = PlayerStatCodes.SNEAK_SPEED;
            public const string SwimSpeed = PlayerStatCodes.SWIM_SPEED;
            public const string VehicleMovespeed = PlayerStatCodes.VEHICLE_MOVESPEED;
            public const string Walkspeed = PlayerStatCodes.WALK_SPEED;
        }

        public static class Survival
        {
            public const string HotTemperatureRange = PlayerStatCodes.HOT_TEMPERATURE_RANGE;
            public const string HungerrateOutside = "hungerrateOutside";
            public const string TemporalGearTLRepairCost = PlayerStatCodes.TEMPORAL_GEAR_TL_REPAIR_COST;
            public const string BreathCapacity = PlayerStatCodes.BREATH_CAPACITY;
            public const string ColdTemperatureRange = PlayerStatCodes.COLD_TEMPERATURE_RANGE;
            public const string DarkvisionStrength = PlayerStatCodes.DARKVISION_STRENGTH;
            public const string DarkvisionStrengthUnderground = "darkvisionStrengthUnderground";
            public const string DryingSpeedMul = PlayerStatCodes.DRYING_SPEED_MUL;
            public const string EnvironmentStabilityChange = PlayerStatCodes.ENVIRONMENT_STABILITY_CHANGE;
            public const string EnvironmentStabilityResistance = PlayerStatCodes.ENVIRONMENT_STABILITY_RESISTANCE;
            public const string HallucinationResistance = PlayerStatCodes.HALLUCINATION_RESISTANCE;
            public const string HallucinogenPenalty = PlayerStatCodes.HALLUCINOGEN_PENALTY;
            public const string HealingItemEffectiveness = PlayerStatCodes.HEALING_ITEM_EFFECTIVENESS;
            public const string HealingItemSpeedMul = PlayerStatCodes.HEALING_ITEM_SPEED_MUL;
            public const string HealthRegenFlat = PlayerStatCodes.HEALTH_REGEN_FLAT;
            public const string HealthDuringStorm = "healthDuringStorm";
            public const string HealthRegenRate = PlayerStatCodes.HEALTH_REGEN_RATE;
            public const string HealthRegenRateWhenSated = "healthRegenRateWhenSated";
            public const string HungerDamageResistance = PlayerStatCodes.HUNGER_DAMAGE_RESISTANCE;
            public const string UnrestedSpeedPenalty = "unrestedSpeedPenalty";
            public const string Hungerrate = PlayerStatCodes.HUNGER_RATE;
            public const string HungerrateAlone = "hungerrateAlone";
            public const string IntoxicationPenalty = PlayerStatCodes.INTOXICATION_PENALTY;
            public const string MaxHealthmul = PlayerStatCodes.MAX_HEALTHMUL;
            public const string MaxHungerMul = PlayerStatCodes.MAX_HUNGER_MUL;
            public const string SatedBonusFullMultiplier = "satedBonusFullMultiplier";
            public const string SprintHungerRate = PlayerStatCodes.SPRINT_HUNGER_RATE;
            public const string StabilityLossFromPlayers = "stabilityLossFromPlayers";
            public const string StabilityFromGears = PlayerStatCodes.STABILITY_FROM_GEARS;
            public const string StabilityHealthRegenRate = "stabilityHealthRegenRate";
            public const string StabilityLossResistance = PlayerStatCodes.STABILITY_LOSS_RESISTANCE;
            public const string StabilityMovementSpeedRate = "stabilityMovementSpeedRate";
            public const string StabilityPassiveRecovery = PlayerStatCodes.STABILITY_PASSIVE_RECOVERY;
            public const string StabilityResistDuringStorm = PlayerStatCodes.STABILITY_RESIST_DURING_STORM;
            public const string StabilityDamageResistance = PlayerStatCodes.STABILITY_DAMAGE_RESISTANCE;
            public const string StabilityWarpingResistance = PlayerStatCodes.STABILITY_WARPING_RESISTANCE;
            public const string StabilityToolSpeed = "stabilityToolSpeed";
            public const string SurfaceStabilityLoss = "surfaceStabilityLoss";
            public const string TargetedRegenDuration = "targetedRegenDuration";
            public const string TargetedRegenPerSecond = "targetedRegenPerSecond";
            public const string UndergroundStabilityResistance = "undergroundStabilityResistance";
            public const string WetResistance = PlayerStatCodes.WET_RESISTANCE;
        }

        public static class Tools
        {
            public const string AxeDurabilityLoss = PlayerStatCodes.AXE_DURABILITY_LOSS;
            public const string AxeReach = PlayerStatCodes.AXE_REACH;
            public const string AxeSpeedMul = PlayerStatCodes.AXE_SPEED_MUL;
            public const string BladeDamage = PlayerStatCodes.BLADE_DAMAGE;
            public const string BladeDurabilityLoss = PlayerStatCodes.BLADE_DURABILITY_LOSS;
            public const string BowDurabilityLoss = PlayerStatCodes.BOW_DURABILITY_LOSS;
            public const string ChiselDurabilityLoss = PlayerStatCodes.CHISEL_DURABILITY_LOSS;
            public const string ChiselReach = PlayerStatCodes.CHISEL_REACH;
            public const string ChiselSpeedMul = PlayerStatCodes.CHISEL_SPEED_MUL;
            public const string ClubDamage = PlayerStatCodes.CLUB_DAMAGE;
            public const string ClubDurabilityLoss = PlayerStatCodes.CLUB_DURABILITY_LOSS;
            public const string FishingReach = PlayerStatCodes.FISHING_REACH;
            public const string FishingSpeedMul = PlayerStatCodes.FISHING_SPEED_MUL;
            public const string HammerDurabilityLoss = PlayerStatCodes.HAMMER_DURABILITY_LOSS;
            public const string HammerReach = PlayerStatCodes.HAMMER_REACH;
            public const string HammerSpeedMul = PlayerStatCodes.HAMMER_SPEED_MUL;
            public const string HoeDurabilityLoss = PlayerStatCodes.HOE_DURABILITY_LOSS;
            public const string HoeReach = PlayerStatCodes.HOE_REACH;
            public const string HoeSpeedMul = PlayerStatCodes.HOE_SPEED_MUL;
            public const string InkDurabilityLoss = PlayerStatCodes.INK_DURABILITY_LOSS;
            public const string KnifeDamage = PlayerStatCodes.KNIFE_DAMAGE;
            public const string KnifeDurabilityLoss = PlayerStatCodes.KNIFE_DURABILITY_LOSS;
            public const string PickaxeDurabilityLoss = PlayerStatCodes.PICKAXE_DURABILITY_LOSS;
            public const string PickaxeReach = PlayerStatCodes.PICKAXE_REACH;
            public const string PickaxeSpeedMul = PlayerStatCodes.PICKAXE_SPEED_MUL;
            public const string SawDurabilityLoss = PlayerStatCodes.SAW_DURABILITY_LOSS;
            public const string SawReach = PlayerStatCodes.SAW_REACH;
            public const string SawSpeedMul = PlayerStatCodes.SAW_SPEED_MUL;
            public const string ScytheDurabilityLoss = PlayerStatCodes.SCYTHE_DURABILITY_LOSS;
            public const string ScytheReach = PlayerStatCodes.SCYTHE_REACH;
            public const string ScytheSpeedMul = PlayerStatCodes.SCYTHE_SPEED_MUL;
            public const string ShieldDamage = PlayerStatCodes.SHIELD_DAMAGE;
            public const string ShovelDurabilityLoss = PlayerStatCodes.SHOVEL_DURABILITY_LOSS;
            public const string ShovelReach = PlayerStatCodes.SHOVEL_REACH;
            public const string ShovelSpeedMul = PlayerStatCodes.SHOVEL_SPEED_MUL;
            public const string SpearDamage = PlayerStatCodes.SPEAR_DAMAGE;
            public const string SpearDurabilityLoss = PlayerStatCodes.SPEAR_DURABILITY_LOSS;
            public const string TongsDurabilityLoss = PlayerStatCodes.TONGS_DURABILITY_LOSS;
            public const string TongsReach = PlayerStatCodes.TONGS_REACH;
            public const string TongsSpeedMul = PlayerStatCodes.TONGS_SPEED_MUL;
            public const string ToolDamage = PlayerStatCodes.TOOL_DAMAGE;
            public const string ToolReach = PlayerStatCodes.TOOL_REACH;
            public const string ToolSpeedMulWhenSated = "toolSpeedMulWhenSated";
            public const string WormgrunterDurabilityLoss = PlayerStatCodes.WORMGRUNTER_DURABILITY_LOSS;
            public const string WormgrunterReach = PlayerStatCodes.WORMGRUNTER_REACH;
            public const string WormgrunterSpeedMul = PlayerStatCodes.WORMGRUNTER_SPEED_MUL;
            public const string WrenchDurabilityLoss = PlayerStatCodes.WRENCH_DURABILITY_LOSS;
            public const string WrenchReach = PlayerStatCodes.WRENCH_REACH;
            public const string WrenchSpeedMul = PlayerStatCodes.WRENCH_SPEED_MUL;
            public const string WritingDurabilityLoss = PlayerStatCodes.WRITING_DURABILITY_LOSS;
            public const string WritingReach = PlayerStatCodes.WRITING_REACH;
            public const string GlobalReach = PlayerStatCodes.GLOBAL_REACH;
            public const string GlobalDurabilityLoss = PlayerStatCodes.GLOBAL_DURABILITY_LOSS;
            public const string ToolDurabilityLoss = PlayerStatCodes.TOOL_DURABILITY_LOSS;
            public const string WeaponDurabilityLoss = PlayerStatCodes.WEAPON_DURABILITY_LOSS;
            public const string WorkInProgress = PlayerStatCodes.WORK_IN_PROGRESS;
            public const string GlobalSpeedMul = PlayerStatCodes.GLOBAL_SPEED_MUL;
            public const string GlobalSpeedMulWhenFull = "globalSpeedMulWhenFull";
            public const string GlobalSpeedMulWhenSated = "globalSpeedMulWhenSated";
            public const string MiningSpeedMul = PlayerStatCodes.MINING_SPEED;
            public const string ToolSpeedMul = PlayerStatCodes.TOOL_SPEED_MUL;
        }

        public static class Trading
        {
            public const string CanMerchantRelation = PlayerStatCodes.CAN_MERCHANT_RELATION;
            public const string MerchantBuyModifier = PlayerStatCodes.MERCHANT_BUY_MODIFIER;
            public const string MerchantSellModifier = PlayerStatCodes.MERCHANT_SELL_MODIFIER;
            public const string MerchantSpecialStock = "merchantSpecialStock";
        }

        public static class Vanilla
        {
            public const string AnimalLootDropRate = PlayerStatCodes.ANIMAL_LOOT_DROP_RATE;
            public const string BowDrawingStrength = PlayerStatCodes.BOW_DRAWING_STRENGTH;
            public const string MaxhealthExtraPoints = PlayerStatCodes.MAX_HEALTH_EXTRA_POINTS;
            public const string MechanicalsDamage = PlayerStatCodes.MECHANICALS_DAMAGE;
            public const string OreDropRate = PlayerStatCodes.ORE_DROP_RATE;
            public const string RangedWeaponsDamage = PlayerStatCodes.RANGED_WEAPONS_DAMAGE;
            public const string RangedWeaponsSpeed = PlayerStatCodes.RANGED_WEAPONS_SPEED;
            public const string RustyGearDropRate = PlayerStatCodes.RUSTY_GEAR_DROP_RATE;
            public const string VesselContentsDropRate = PlayerStatCodes.VESSEL_CONTENTS_DROP_RATE;
        }

        public static class ModIntegration
        {
            public const string CarcassDrainRate = PlayerStatCodes.CARCASS_DRAIN_RATE;
            public const string CoatRaw = PlayerStatCodes.COAT_RAW;
            public const string EatReagents = PlayerStatCodes.EAT_REAGENTS;
            public const string HeavyCarryMovespeedAffectedness = PlayerStatCodes.HEAVY_CARRY_MOVESPEED_AFFECTEDNESS;
            public const string PoisonPenalty = PlayerStatCodes.POISON_PENALTY;
            public const string RuinedCarcassPenalty = PlayerStatCodes.RUINED_CARCASS_PENALTY;
            public const string Trackdecay = PlayerStatCodes.TRACK_DECAY;
        }

    }
}
