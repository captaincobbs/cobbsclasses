using AttributesLib.PlayerStats;

namespace CobbsClasses.Source
{
    internal static class TraitAttributes
    {
        public static class Combat
        {
            public const string WEAPON_DAMAGE = PlayerStatCodes.WEAPON_DAMAGE;
            public const string WEAPON_DAMAGE_WHEN_SATED = "weaponDamageWhenSated";
            public const string ACID_RESISTANCE = PlayerStatCodes.ACID_RESISTANCE;
            public const string ANIMAL_RESISTANCE = PlayerStatCodes.ANIMAL_RESISTANCE;
            public const string ANIMALS_DAMAGE = PlayerStatCodes.ANIMALS_DAMAGE;
            public const string ARROW_BREAK_CHANCE = PlayerStatCodes.ARROW_BREAK_CHANCE;
            public const string BARE_HAND_DAMAGE = PlayerStatCodes.BARE_HAND_DAMAGE;
            public const string BEE_RESISTANCE = PlayerStatCodes.BEE_RESISTANCE;
            public const string BLUDGEONING_RESISTANCE = PlayerStatCodes.BLUDGEONING_RESISTANCE;
            public const string BOW_DRAW_SPEED = PlayerStatCodes.BOW_DRAW_SPEED;
            public const string CRUSHING_RESISTANCE = PlayerStatCodes.CRUSHING_RESISTANCE;
            public const string DAMAGE_REDUCTION_POST_REVIVE = "damageReductionPostRevive";
            public const string DAMAGE_REDUCTION_REVIVE_DURATION = "damageReductionReviveDuration";
            public const string DAMAGE_REDUCTION_TEMPORAL_STORM = "damageReductionTemporalStorm";
            public const string DAMAGE_RESISTANCE = PlayerStatCodes.DAMAGE_RESISTANCE;
            public const string DAMAGE_TO_HOSTILES = "damageToHostiles";
            public const string DAMAGE_TO_HOSTILES_DURATION = "damageToHostilesDuration";
            public const string ELECTRICITY_RESISTANCE = PlayerStatCodes.ELECTRICITY_RESISTANCE;
            public const string FIRE_RESISTANCE = PlayerStatCodes.FIRE_RESISTANCE;
            public const string FROST_RESISTANCE = PlayerStatCodes.FROST_RESISTANCE;
            public const string GLOBAL_DAMAGE = PlayerStatCodes.GLOBAL_DAMAGE;
            public const string GLOBAL_DAMAGE_DURING_STORM = "globalDamageDuringStorm";
            public const string GLOBAL_DAMAGE_WHEN_SATED = "globalDamageWhenSated";
            public const string GRAVITY_RESISTANCE = PlayerStatCodes.GRAVITY_RESISTANCE;
            public const string FALL_DAMAGE_RESISTANCE = PlayerStatCodes.LANDING_DAMAGE_RESISTANCE;
            public const string FALLING_BLOCK_RESISTANCE = PlayerStatCodes.FALLING_BLOCK_RESISTANCE;
            public const string HEAT_RESISTANCE = PlayerStatCodes.HEAT_RESISTANCE;
            public const string INJURY_RESISTANCE = PlayerStatCodes.INJURY_RESISTANCE;
            public const string KNOCKBACK_RECEIVED = PlayerStatCodes.KNOCKBACK_RECEIVED;
            public const string KNOCKBACK_WHILE_ARMOR = PlayerStatCodes.KNOCKBACK_WHILE_ARMOR;
            public const string KNOCKBACK_WHILE_BLOCKING = PlayerStatCodes.KNOCKBACK_WHILE_BLOCKING;
            public const string MECHANICAL_RESISTANCE = PlayerStatCodes.MECHANICAL_RESISTANCE;
            public const string PIERCING_RESISTANCE = PlayerStatCodes.PIERCING_RESISTANCE;
            public const string PLAYER_RESISTANCE = PlayerStatCodes.PLAYER_RESISTANCE;
            public const string PLAYERS_DAMAGE = PlayerStatCodes.PLAYERS_DAMAGE;
            public const string POISON_RESISTANCE = PlayerStatCodes.POISON_RESISTANCE;
            public const string RANGED_WEAPONS_ACC = PlayerStatCodes.RANGED_WEAPONS_ACC;
            public const string RUSTED_DAMAGE = PlayerStatCodes.RUSTED_DAMAGE;
            public const string RUSTED_PASSIVE = PlayerStatCodes.RUSTED_PASSIVE;
            public const string RUSTED_RESISTANCE = PlayerStatCodes.RUSTED_RESISTANCE;
            public const string SLASHING_RESISTANCE = PlayerStatCodes.SLASHING_RESISTANCE;
            public const string SUFFOCATION_RESISTANCE = PlayerStatCodes.SUFFOCATION_RESISTANCE;
        }

        public static class Crafting
        {
            public const string CUTTING_SPOILAGE_RATE = PlayerStatCodes.CUTTING_SPOILAGE_RATE;
            public const string FIRECLAY_BRICK_BLOOMERY_BREAK_REDUCTION = PlayerStatCodes.FIRECLAY_BRICK_BLOOMERY_BREAK_REDUCTION;
            public const string DISMANTLE_FURNITURE = PlayerStatCodes.DISMANTLE_FURNITURE;
            public const string SEASONING_SLOT = PlayerStatCodes.SEASONING_SLOT;
            public const string BUTCHER_BONUS = PlayerStatCodes.BUTCHER_BONUS;
            public const string BUTCHER_SPEED_MUL = PlayerStatCodes.BUTCHER_SPEED_MUL;
            public const string SKINNING_BONUS = PlayerStatCodes.SKINNING_BONUS;
            public const string SKINNING_SPEED_MUL = PlayerStatCodes.SKINNING_SPEED_MUL;
            public const string GLASSWORKING_SPEED_MUL = PlayerStatCodes.GLASSWORKING_SPEED_MUL;
            public const string SPINDLE_SPEED_MUL = PlayerStatCodes.SPINDLE_SPEED_MUL;
            public const string SPINNING_WHEEL_SPEED_MUL = PlayerStatCodes.SPINNING_WHEEL_SPEED_MUL;
            public const string LOOM_SPEED_MUL = PlayerStatCodes.LOOM_SPEED_MUL;
            public const string BOARD_YIELD_MUL = PlayerStatCodes.BOARD_YIELD_MUL;
            public const string DEBARKING_SPEED_MUL = PlayerStatCodes.DEBARKING_SPEED_MUL;
            public const string WOOD_CHOP_SPEED_MUL = PlayerStatCodes.WOOD_CHOP_SPEED_MUL;
            public const string PLUG_WORK_MODIFIER = PlayerStatCodes.PLUG_WORK_MODIFIER;
            public const string BLOOMERY_AMOUNT_MUL = PlayerStatCodes.BLOOMERY_AMOUNT_MUL;
            public const string WORKMAN_NAIL_RECIPES = "workmanNailRecipes";
            public const string CAN_TREAT_SOIL = "canTreatSoil";
            public const string BLOOMERY_FUEL_EFFICIENCY = PlayerStatCodes.BLOOMERY_FUEL_EFFICIENCY;
            public const string BLOOMERY_RECOVERY_AMOUNT = PlayerStatCodes.BLOOMERY_RECOVERY_AMOUNT;
            public const string BLOOMERY_SPEED_MUL = PlayerStatCodes.BLOOMERY_SPEED_MUL;
            public const string CAN_CRAFT_HOT_ITEMS = PlayerStatCodes.CAN_CRAFT_HOT_ITEMS;
            public const string CAN_HOLD_HOT_ITEMS = PlayerStatCodes.CAN_HOLD_HOT_ITEMS;
            public const string CHISEL_EXTRA_VOXELS = PlayerStatCodes.CHISEL_EXTRA_VOXELS;
            public const string CLAYFORMING_POINTS = PlayerStatCodes.CLAYFORMING_POINTS;
            public const string CLAY_BRUSH_SIZE = PlayerStatCodes.CLAY_BRUSH_SIZE;
            public const string CLAY_FORMING_SPEED_MUL = PlayerStatCodes.CLAY_FORMING_SPEED_MUL;
            public const string CLAY_RECOVERY = PlayerStatCodes.CLAY_RECOVERY;
            public const string LABELS_FREE = PlayerStatCodes.LABELS_FREE;
            public const string SEWING_DURABILITY_LOSS = PlayerStatCodes.SEWING_DURABILITY_LOSS;
            public const string SEWING_THREAD_MUL = PlayerStatCodes.SEWING_THREAD_MUL;
            public const string POTION_BREW_TIME = PlayerStatCodes.POTION_BREW_TIME;
            public const string POTION_DURATION = PlayerStatCodes.POTION_DURATION;
            public const string POTION_PENALTY = PlayerStatCodes.POTION_PENALTY;
            public const string COATING_DURATION = PlayerStatCodes.COATING_DURATION;
            public const string FISH_TRAP_SPEED_MUL = PlayerStatCodes.FISH_TRAP_SPEED_MUL;
            public const string FISHING_DURABILITY_LOSS = PlayerStatCodes.FISHING_DURABILITY_LOSS;
            public const string MILLING_SPEED_MUL = PlayerStatCodes.MILLING_SPEED_MUL;
            public const string PIGMENT_COST_REDUCTION = PlayerStatCodes.PIGMENT_COST_REDUCTION;
            public const string POTTERY_SPEED_MUL = PlayerStatCodes.POTTERY_SPEED_MUL;
            public const string WORK_ITEM_COOLING_REDUCTION = PlayerStatCodes.WORK_ITEM_COOLING_REDUCTION;
        }

        public static class Equipment
        {
            public const string ARMOR_DURABILITY_LOSS = PlayerStatCodes.ARMOR_DURABILITY_LOSS;
            public const string ARMOR_HUNGER_AFFECTEDNESS_LIGHT_ARMOR = "armorHungerAffectednessLightArmor";
            public const string ARMOR_WALK_SPEED_AFFECTEDNESS_LIGHT_ARMOR = "armorWalkSpeedAffectednessLightArmor";
            public const string CLOTHES_PAINT_MUL = PlayerStatCodes.CLOTHES_PAINT_MUL;
            public const string JEWELRY_EFFECT_BONUS = "jewelryEffectBonus";
            public const string CLOTHES_PROFESSION_BONUS = PlayerStatCodes.CLOTHES_PROFESSION_BONUS;
            public const string SHIELD_DURABILITY_LOSS = PlayerStatCodes.SHIELD_DURABILITY_LOSS;
            public const string ARMOR_FLAT_PROTECTION = PlayerStatCodes.ARMOR_FLAT_PROTECTION;
            public const string ARMOR_HEALING_AFFECTEDNESS = PlayerStatCodes.ARMOR_HEALING_AFFECTEDNESS;
            public const string ARMOR_HUNGER_AFFECTEDNESS = PlayerStatCodes.ARMOR_HUNGER_AFFECTEDNESS;
            public const string ARMOR_PROTECTION = PlayerStatCodes.ARMOR_PROTECTION;
            public const string ARMOR_RANGED_AFFECTEDNESS = PlayerStatCodes.ARMOR_RANGED_AFFECTEDNESS;
            public const string ARMOR_WALK_SPEED_AFFECTEDNESS = PlayerStatCodes.ARMOR_WALK_SPEED_AFFECTEDNESS;
            public const string CLOTHING_DURABILITY_LOSS = PlayerStatCodes.CLOTHING_DURABILITY_LOSS;
            public const string CLOTHING_REPAIR_EFFICIENCY = PlayerStatCodes.CLOTHING_REPAIR_EFFICIENCY;
            public const string EXTRA_TEMPERING_DURABILITY = PlayerStatCodes.EXTRA_TEMPERING_DURABILITY;
            public const string QUENCHING_SHATTER_CHANCE = PlayerStatCodes.QUENCHING_SHATTER_CHANCE;
            public const string REPAIR_EFFICIENCY = PlayerStatCodes.REPAIR_EFFICIENCY;
            public const string SHARPENING_DURABILITY_LOSS = PlayerStatCodes.SHARPENING_DURABILITY_LOSS;
            public const string SHARPENING_MAX = PlayerStatCodes.SHARPENING_MAX;
            public const string SHIELD_BLOCK_CHANCE = PlayerStatCodes.SHIELD_BLOCK_CHANCE;
            public const string SHIELD_PROTECTION = PlayerStatCodes.SHIELD_PROTECTION;
        }

        public static class Food
        {
            public const string FOOD_BUFF_RATE = PlayerStatCodes.FOOD_BUFF_RATE;
            public const string HIDE_MEAL_SAFETY = PlayerStatCodes.HIDE_MEAL_SAFETY;
            public const string HIDE_NUTRITION_INFO = PlayerStatCodes.HIDE_NUTRITION_INFO;
            public const string HIDE_CRAFTING_INFO = PlayerStatCodes.HIDE_CRAFTING_INFO;
            public const string BASIC_FOOD_SATIETY = PlayerStatCodes.BASIC_FOOD_SATIETY;
            public const string CROCK_FRESHNESS = PlayerStatCodes.CROCK_FRESHNESS;
            public const string FOOD_DECAY_RATE = PlayerStatCodes.FOOD_DECAY_RATE;
            public const string FOOD_EXTRA_SERVINGS = PlayerStatCodes.FOOD_EXTRA_SERVINGS;
            public const string NUTRITION_DECAY_RATE = PlayerStatCodes.NUTRITION_DECAY_RATE;
            public const string RAW_FOOD_SATIETY = PlayerStatCodes.RAW_FOOD_SATIETY;
            public const string SPOILT_FOOD_PENALTY = PlayerStatCodes.SPOILT_FOOD_PENALTY;
        }

        public static class Gathering
        {
            public const string ANIMAL_HARVESTING_TIME = PlayerStatCodes.ANIMAL_HARVESTING_TIME;
            public const string CAN_TEND_LIVESTOCK = "canTendLivestock";
            public const string CAN_MUSHROOM_CUTTING = "canMushroomCutting";
            public const string CAN_HERB_CUTTING = "canHerbCutting";
            public const string CHARCOAL_YIELD_MUL = PlayerStatCodes.CHARCOAL_YIELD_MUL;
            public const string CLAY_YIELD_MUL = PlayerStatCodes.CLAY_YIELD_MUL;
            public const string MUSHROOM_YIELD_MUL = PlayerStatCodes.MUSHROOM_YIELD_MUL;
            public const string SAPLING_YIELD_MUL = PlayerStatCodes.SAPLING_YIELD_MUL;
            public const string STICK_YIELD_MUL = PlayerStatCodes.STICK_YIELD_MUL;
            public const string WILD_CROP_DROP_RATE = PlayerStatCodes.WILD_CROP_DROP_RATE;
            public const string ANIMAL_ALL_YIELD_MUL = PlayerStatCodes.ANIMAL_ALL_YIELD_MUL;
            public const string ANIMAL_BONE_YIELD_MUL = PlayerStatCodes.ANIMAL_BONE_YIELD_MUL;
            public const string ANIMAL_FAT_YIELD_MUL = PlayerStatCodes.ANIMAL_FAT_YIELD_MUL;
            public const string ANIMAL_HIDE_YIELD_MUL = PlayerStatCodes.ANIMAL_HIDE_YIELD_MUL;
            public const string ANIMAL_MEAT_YIELD_MUL = PlayerStatCodes.ANIMAL_MEAT_YIELD_MUL;
            public const string ANIMAL_SEEKING_RANGE = PlayerStatCodes.ANIMAL_SEEKING_RANGE;
            public const string BERRY_YIELD_MUL = PlayerStatCodes.BERRY_YIELD_MUL;
            public const string CAN_SALVAGE_METAL = PlayerStatCodes.CAN_SALVAGE_METAL;
            public const string CROP_DROP_RATE = PlayerStatCodes.CROP_DROP_RATE;
            public const string CUTTING_GROWTH_RATE = PlayerStatCodes.CUTTING_GROWTH_RATE;
            public const string CUTTING_YIELD_MUL = PlayerStatCodes.CUTTING_YIELD_MUL;
            public const string DOMESTICATED_ANIMAL_NO_FLEE = PlayerStatCodes.DOMESTICATED_ANIMAL_NO_FLEE;
            public const string EGG_YIELD_MUL = PlayerStatCodes.EGG_YIELD_MUL;
            public const string FERTILIZER_EFFICIENCY = PlayerStatCodes.FERTILIZER_EFFICIENCY;
            public const string FISH_MEAT_YIELD_MUL = PlayerStatCodes.FISH_MEAT_YIELD_MUL;
            public const string FLOWER_YIELD_MUL = PlayerStatCodes.FLOWER_YIELD_MUL;
            public const string FRUIT_YIELD_MUL = PlayerStatCodes.FRUIT_YIELD_MUL;
            public const string GRASS_YIELD_MUL = PlayerStatCodes.GRASS_YIELD_MUL;
            public const string HARVEST_SPEED_MUL = PlayerStatCodes.HARVEST_SPEED_MUL;
            public const string HONEYCOMB_YIELD_MUL = PlayerStatCodes.HONEYCOMB_YIELD_MUL;
            public const string LOG_YIELD_MUL = PlayerStatCodes.LOG_YIELD_MUL;
            public const string MECHANICAL_SALVAGE_YIELD_MUL = PlayerStatCodes.MECHANICAL_SALVAGE_YIELD_MUL;
            public const string MILK_YIELD_MUL = PlayerStatCodes.MILK_YIELD_MUL;
            public const string PANNING_LUCK = PlayerStatCodes.PANNING_LUCK;
            public const string PANNING_SPEED_MUL = PlayerStatCodes.PANNING_SPEED_MUL;
            public const string PEAT_YIELD_MUL = PlayerStatCodes.PEAT_YIELD_MUL;
            public const string REEDS_YIELD_MUL = PlayerStatCodes.REEDS_YIELD_MUL;
            public const string RESIN_YIELD_MUL = PlayerStatCodes.RESIN_YIELD_MUL;
            public const string RUSTED_SALVAGE_YIELD_MUL = PlayerStatCodes.RUSTED_SALVAGE_YIELD_MUL;
            public const string SEED_YIELD_MUL = PlayerStatCodes.SEED_YIELD_MUL;
            public const string STONE_YIELD_MUL = PlayerStatCodes.STONE_YIELD_MUL;
            public const string WATERING_CONSUMPTION = PlayerStatCodes.WATERING_CONSUMPTION;
            public const string WILD_ANIMAL_NO_FLEE = PlayerStatCodes.WILD_ANIMAL_NO_FLEE;
            public const string WILD_ANIMAL_PASSIVE = PlayerStatCodes.WILD_ANIMAL_PASSIVE;
            public const string WORM_YIELD_MUL = PlayerStatCodes.WORM_YIELD_MUL;
        }

        public static class Inventory
        {
            public const string STORAGE_VESSEL_EXTRA_SLOTS = PlayerStatCodes.STORAGE_VESSEL_EXTRA_SLOTS;
            public const string POTTERY_FOOD_PRESERVATION = PlayerStatCodes.POTTERY_FOOD_PRESERVATION;
            public const string POTTERY_HEAT_RATE = PlayerStatCodes.POTTERY_HEAT_RATE;
            public const string ANIMAL_INVENTORY_MULTIPLIER = PlayerStatCodes.ANIMAL_INVENTORY_MULTIPLIER;
            public const string BACKPACK_INVENTORY_MULTIPLIER = PlayerStatCodes.BACKPACK_INVENTORY_MULTIPLIER;
            public const string VEHICLE_INVENTORY_MULTIPLIER = PlayerStatCodes.VEHICLE_INVENTORY_MULTIPLIER;
        }

        public static class Movement
        {
            public const string BOAT_SPEED = PlayerStatCodes.BOAT_SPEED;
            public const string JUMP_HEIGHT_MUL = PlayerStatCodes.JUMP_HEIGHT_MUL;
            public const string JUMP_HEIGHT_MUL_ALONE = "jumpHeightMulAlone";
            public const string MOUNT_SPEED = PlayerStatCodes.MOUNT_SPEED;
            public const string MOVE_SPEED = PlayerStatCodes.MOVE_SPEED;
            public const string MOVE_SPEED_ALONE = "moveSpeedAlone";
            public const string MOVE_SPEED_FROM_PROTECTION_DURATION = "movespeedFromProtectionDuration";
            public const string MOVE_SPEED_FROM_PROTECTOR = "movespeedFromProtector";
            public const string MOVE_SPEED_WHEN_SATED = "moveSpeedWhenSated";
            public const string ROAD_SPEED_BONUS = PlayerStatCodes.ROAD_SPEED_BONUS;
            public const string SNEAK_SPEED = PlayerStatCodes.SNEAK_SPEED;
            public const string SWIM_SPEED = PlayerStatCodes.SWIM_SPEED;
            public const string VEHICLE_MOVESPEED = PlayerStatCodes.VEHICLE_MOVESPEED;
            public const string WALK_SPEED = PlayerStatCodes.WALK_SPEED;
        }

        public static class Survival
        {
            public const string HOT_TEMPERATURE_RANGE = PlayerStatCodes.HOT_TEMPERATURE_RANGE;
            public const string HUNGERRATE_OUTSIDE = "hungerrateOutside";
            public const string TEMPORAL_GEAR_TL_REPAIR_COST = PlayerStatCodes.TEMPORAL_GEAR_TL_REPAIR_COST;
            public const string BREATH_CAPACITY = PlayerStatCodes.BREATH_CAPACITY;
            public const string COLD_TEMPERATURE_RANGE = PlayerStatCodes.COLD_TEMPERATURE_RANGE;
            public const string DARKVISION_STRENGTH = PlayerStatCodes.DARKVISION_STRENGTH;
            public const string DARKVISION_STRENGTH_UNDERGROUND = "darkvisionStrengthUnderground";
            public const string DARKVISION_STRENGTH_TWILIGHT = "darkvisionStrengthTwilight";
            public const string HUNGERRATE_LOW_NATURAL_LIGHT = "hungerrateLowNaturalLight";
            public const string DEBARKED_SPEED_PENALTY = "debarkedSpeedPenalty";
            public const string STABILITY_RESISTANCE_CHOPPING = "stabilityResistanceChopping";
            public const string DRYING_SPEED_MUL = PlayerStatCodes.DRYING_SPEED_MUL;
            public const string ENVIRONMENT_STABILITY_CHANGE = PlayerStatCodes.ENVIRONMENT_STABILITY_CHANGE;
            public const string ENVIRONMENT_STABILITY_RESISTANCE = PlayerStatCodes.ENVIRONMENT_STABILITY_RESISTANCE;
            public const string HALLUCINATION_RESISTANCE = PlayerStatCodes.HALLUCINATION_RESISTANCE;
            public const string HALLUCINOGEN_PENALTY = PlayerStatCodes.HALLUCINOGEN_PENALTY;
            public const string HEALING_ITEM_EFFECTIVENESS = PlayerStatCodes.HEALING_ITEM_EFFECTIVENESS;
            public const string HEALING_ITEM_SPEED_MUL = PlayerStatCodes.HEALING_ITEM_SPEED_MUL;
            public const string HEALTH_REGEN_FLAT = PlayerStatCodes.HEALTH_REGEN_FLAT;
            public const string HEALTH_DURING_STORM = "healthDuringStorm";
            public const string HEALTH_REGEN_RATE = PlayerStatCodes.HEALTH_REGEN_RATE;
            public const string HEALTH_REGEN_RATE_WHEN_SATED = "healthRegenRateWhenSated";
            public const string HUNGER_DAMAGE_RESISTANCE = PlayerStatCodes.HUNGER_DAMAGE_RESISTANCE;
            public const string UNRESTED_SPEED_PENALTY = "unrestedSpeedPenalty";
            public const string HUNGER_RATE = PlayerStatCodes.HUNGER_RATE;
            public const string HUNGERRATE_ALONE = "hungerrateAlone";
            public const string INTOXICATION_PENALTY = PlayerStatCodes.INTOXICATION_PENALTY;
            public const string MAX_HEALTHMUL = PlayerStatCodes.MAX_HEALTHMUL;
            public const string MAX_HUNGER_MUL = PlayerStatCodes.MAX_HUNGER_MUL;
            public const string SATED_BONUS_FULL_MULTIPLIER = "satedBonusFullMultiplier";
            public const string SPRINT_HUNGER_RATE = PlayerStatCodes.SPRINT_HUNGER_RATE;
            public const string STABILITY_LOSS_FROM_PLAYERS = "stabilityLossFromPlayers";
            public const string STABILITY_FROM_GEARS = PlayerStatCodes.STABILITY_FROM_GEARS;
            public const string STABILITY_HEALTH_REGEN_RATE = "stabilityHealthRegenRate";
            public const string STABILITY_LOSS_RESISTANCE = PlayerStatCodes.STABILITY_LOSS_RESISTANCE;
            public const string STABILITY_MOVEMENT_SPEED_RATE = "stabilityMovementSpeedRate";
            public const string STABILITY_PASSIVE_RECOVERY = PlayerStatCodes.STABILITY_PASSIVE_RECOVERY;
            public const string STABILITY_RESIST_DURING_STORM = PlayerStatCodes.STABILITY_RESIST_DURING_STORM;
            public const string STABILITY_DAMAGE_RESISTANCE = PlayerStatCodes.STABILITY_DAMAGE_RESISTANCE;
            public const string STABILITY_WARPING_RESISTANCE = PlayerStatCodes.STABILITY_WARPING_RESISTANCE;
            public const string STABILITY_TOOL_SPEED = "stabilityToolSpeed";
            public const string SURFACE_STABILITY_LOSS = "surfaceStabilityLoss";
            public const string TARGETED_REGEN_DURATION = "targetedRegenDuration";
            public const string TARGETED_REGEN_PER_SECOND = "targetedRegenPerSecond";
            public const string UNDERGROUND_STABILITY_RESISTANCE = "undergroundStabilityResistance";
            public const string WET_RESISTANCE = PlayerStatCodes.WET_RESISTANCE;
        }

        public static class Tools
        {
            public const string AXE_DURABILITY_LOSS = PlayerStatCodes.AXE_DURABILITY_LOSS;
            public const string AXE_REACH = PlayerStatCodes.AXE_REACH;
            public const string AXE_SPEED_MUL = PlayerStatCodes.AXE_SPEED_MUL;
            public const string BLADE_DAMAGE = PlayerStatCodes.BLADE_DAMAGE;
            public const string BLADE_DURABILITY_LOSS = PlayerStatCodes.BLADE_DURABILITY_LOSS;
            public const string BOW_DURABILITY_LOSS = PlayerStatCodes.BOW_DURABILITY_LOSS;
            public const string CHISEL_DURABILITY_LOSS = PlayerStatCodes.CHISEL_DURABILITY_LOSS;
            public const string CHISEL_REACH = PlayerStatCodes.CHISEL_REACH;
            public const string CHISEL_SPEED_MUL = PlayerStatCodes.CHISEL_SPEED_MUL;
            public const string CLUB_DAMAGE = PlayerStatCodes.CLUB_DAMAGE;
            public const string CLUB_DURABILITY_LOSS = PlayerStatCodes.CLUB_DURABILITY_LOSS;
            public const string FISHING_REACH = PlayerStatCodes.FISHING_REACH;
            public const string FISHING_SPEED_MUL = PlayerStatCodes.FISHING_SPEED_MUL;
            public const string HAMMER_DURABILITY_LOSS = PlayerStatCodes.HAMMER_DURABILITY_LOSS;
            public const string HAMMER_REACH = PlayerStatCodes.HAMMER_REACH;
            public const string HAMMER_SPEED_MUL = PlayerStatCodes.HAMMER_SPEED_MUL;
            public const string HOE_DURABILITY_LOSS = PlayerStatCodes.HOE_DURABILITY_LOSS;
            public const string HOE_REACH = PlayerStatCodes.HOE_REACH;
            public const string HOE_SPEED_MUL = PlayerStatCodes.HOE_SPEED_MUL;
            public const string INK_DURABILITY_LOSS = PlayerStatCodes.INK_DURABILITY_LOSS;
            public const string KNIFE_DAMAGE = PlayerStatCodes.KNIFE_DAMAGE;
            public const string KNIFE_DURABILITY_LOSS = PlayerStatCodes.KNIFE_DURABILITY_LOSS;
            public const string PICKAXE_DURABILITY_LOSS = PlayerStatCodes.PICKAXE_DURABILITY_LOSS;
            public const string PICKAXE_REACH = PlayerStatCodes.PICKAXE_REACH;
            public const string PICKAXE_SPEED_MUL = PlayerStatCodes.PICKAXE_SPEED_MUL;
            public const string SAW_DURABILITY_LOSS = PlayerStatCodes.SAW_DURABILITY_LOSS;
            public const string SAW_REACH = PlayerStatCodes.SAW_REACH;
            public const string SAW_SPEED_MUL = PlayerStatCodes.SAW_SPEED_MUL;
            public const string SCYTHE_DURABILITY_LOSS = PlayerStatCodes.SCYTHE_DURABILITY_LOSS;
            public const string SCYTHE_REACH = PlayerStatCodes.SCYTHE_REACH;
            public const string SCYTHE_SPEED_MUL = PlayerStatCodes.SCYTHE_SPEED_MUL;
            public const string SHIELD_DAMAGE = PlayerStatCodes.SHIELD_DAMAGE;
            public const string SHOVEL_DURABILITY_LOSS = PlayerStatCodes.SHOVEL_DURABILITY_LOSS;
            public const string SHOVEL_REACH = PlayerStatCodes.SHOVEL_REACH;
            public const string SHOVEL_SPEED_MUL = PlayerStatCodes.SHOVEL_SPEED_MUL;
            public const string SPEAR_DAMAGE = PlayerStatCodes.SPEAR_DAMAGE;
            public const string SPEAR_DURABILITY_LOSS = PlayerStatCodes.SPEAR_DURABILITY_LOSS;
            public const string TONGS_DURABILITY_LOSS = PlayerStatCodes.TONGS_DURABILITY_LOSS;
            public const string TONGS_REACH = PlayerStatCodes.TONGS_REACH;
            public const string TONGS_SPEED_MUL = PlayerStatCodes.TONGS_SPEED_MUL;
            public const string TOOL_DAMAGE = PlayerStatCodes.TOOL_DAMAGE;
            public const string TOOL_REACH = PlayerStatCodes.TOOL_REACH;
            public const string TOOL_SPEED_MUL_WHEN_SATED = "toolSpeedMulWhenSated";
            public const string WORMGRUNTER_DURABILITY_LOSS = PlayerStatCodes.WORMGRUNTER_DURABILITY_LOSS;
            public const string WORMGRUNTER_REACH = PlayerStatCodes.WORMGRUNTER_REACH;
            public const string WORMGRUNTER_SPEED_MUL = PlayerStatCodes.WORMGRUNTER_SPEED_MUL;
            public const string WRENCH_DURABILITY_LOSS = PlayerStatCodes.WRENCH_DURABILITY_LOSS;
            public const string WRENCH_REACH = PlayerStatCodes.WRENCH_REACH;
            public const string WRENCH_SPEED_MUL = PlayerStatCodes.WRENCH_SPEED_MUL;
            public const string WRITING_DURABILITY_LOSS = PlayerStatCodes.WRITING_DURABILITY_LOSS;
            public const string WRITING_REACH = PlayerStatCodes.WRITING_REACH;
            public const string GLOBAL_REACH = PlayerStatCodes.GLOBAL_REACH;
            public const string GLOBAL_DURABILITY_LOSS = PlayerStatCodes.GLOBAL_DURABILITY_LOSS;
            public const string TOOL_DURABILITY_LOSS = PlayerStatCodes.TOOL_DURABILITY_LOSS;
            public const string WEAPON_DURABILITY_LOSS = PlayerStatCodes.WEAPON_DURABILITY_LOSS;
            public const string WORK_IN_PROGRESS = PlayerStatCodes.WORK_IN_PROGRESS;
            public const string GLOBAL_SPEED_MUL = PlayerStatCodes.GLOBAL_SPEED_MUL;
            public const string GLOBAL_SPEED_MUL_WHEN_FULL = "globalSpeedMulWhenFull";
            public const string GLOBAL_SPEED_MUL_WHEN_SATED = "globalSpeedMulWhenSated";
            public const string MINING_SPEED_MUL = PlayerStatCodes.MINING_SPEED;
            public const string TOOL_SPEED_MUL = PlayerStatCodes.TOOL_SPEED_MUL;
        }

        public static class Noble
        {
            public const string HELD_LIGHT_STRENGTH = "heldLightStrength";
            public const string CLOTHING_WARMTH = "nobleClothingWarmth";
            public const string MONSTER_WARD_RADIUS = "monsterWardRadius";
            public const string ALLY_HUNGER_REDUCTION = "allyHungerReduction";
            public const string ALLY_MOVE_SPEED = "allyMoveSpeed";
            public const string ALLY_CREATURE_PROTECTION = "allyCreatureProtection";
        }

        public static class Trading
        {
            public const string CAN_MERCHANT_RELATION = PlayerStatCodes.CAN_MERCHANT_RELATION;
            public const string MERCHANT_BUY_MODIFIER = PlayerStatCodes.MERCHANT_BUY_MODIFIER;
            public const string MERCHANT_SELL_MODIFIER = PlayerStatCodes.MERCHANT_SELL_MODIFIER;
            public const string MERCHANT_SPECIAL_STOCK = "merchantSpecialStock";
        }

        public static class Vanilla
        {
            public const string ANIMAL_LOOT_DROP_RATE = PlayerStatCodes.ANIMAL_LOOT_DROP_RATE;
            public const string BOW_DRAWING_STRENGTH = PlayerStatCodes.BOW_DRAWING_STRENGTH;
            public const string MAXHEALTH_EXTRA_POINTS = PlayerStatCodes.MAX_HEALTH_EXTRA_POINTS;
            public const string MECHANICALS_DAMAGE = PlayerStatCodes.MECHANICALS_DAMAGE;
            public const string ORE_DROP_RATE = PlayerStatCodes.ORE_DROP_RATE;
            public const string RANGED_WEAPONS_DAMAGE = PlayerStatCodes.RANGED_WEAPONS_DAMAGE;
            public const string RANGED_WEAPONS_SPEED = PlayerStatCodes.RANGED_WEAPONS_SPEED;
            public const string RUSTY_GEAR_DROP_RATE = PlayerStatCodes.RUSTY_GEAR_DROP_RATE;
            public const string VESSEL_CONTENTS_DROP_RATE = PlayerStatCodes.VESSEL_CONTENTS_DROP_RATE;
            public const string WHOLE_VESSEL_LOOT_CHANCE = "wholeVesselLootChance";
        }

        public static class ModIntegration
        {
            public const string CARCASS_DRAIN_RATE = PlayerStatCodes.CARCASS_DRAIN_RATE;
            public const string COAT_RAW = PlayerStatCodes.COAT_RAW;
            public const string EAT_REAGENTS = PlayerStatCodes.EAT_REAGENTS;
            public const string HEAVY_CARRY_MOVESPEED_AFFECTEDNESS = PlayerStatCodes.HEAVY_CARRY_MOVESPEED_AFFECTEDNESS;
            public const string POISON_PENALTY = PlayerStatCodes.POISON_PENALTY;
            public const string RUINED_CARCASS_PENALTY = PlayerStatCodes.RUINED_CARCASS_PENALTY;
            public const string TRACK_DECAY = PlayerStatCodes.TRACK_DECAY;
        }

    }
}
