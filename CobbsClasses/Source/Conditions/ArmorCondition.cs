using System;

using Vintagestory.API.Common;
using Vintagestory.API.Config;

namespace CobbsClasses.Source.Conditions
{
    internal sealed class ArmorCondition : IConditionalTrait
    {
        private static readonly (string Input, string Output)[] Stats =
        [
            (TraitAttributes.Movement.MOVE_SPEED, TraitAttributes.Movement.WALK_SPEED),
            (TraitAttributes.Movement.SNEAK_SPEED, TraitAttributes.Movement.SNEAK_SPEED),
            (TraitAttributes.Survival.HEALTH_REGEN_RATE, TraitAttributes.Survival.HEALTH_REGEN_RATE),
            (TraitAttributes.Survival.HEALTH_REGEN_FLAT, TraitAttributes.Survival.HEALTH_REGEN_FLAT),
            (TraitAttributes.Gathering.ANIMAL_SEEKING_RANGE, TraitAttributes.Gathering.ANIMAL_SEEKING_RANGE),
            (TraitAttributes.Equipment.ARMOR_PROTECTION, TraitAttributes.Equipment.ARMOR_PROTECTION),
            (TraitAttributes.Equipment.ARMOR_FLAT_PROTECTION, TraitAttributes.Equipment.ARMOR_FLAT_PROTECTION),
            (TraitAttributes.Equipment.ARMOR_WALK_SPEED_AFFECTEDNESS, TraitAttributes.Equipment.ARMOR_WALK_SPEED_AFFECTEDNESS),
            (TraitAttributes.Equipment.ARMOR_HUNGER_AFFECTEDNESS, TraitAttributes.Equipment.ARMOR_HUNGER_AFFECTEDNESS),
            (TraitAttributes.Equipment.ARMOR_HEALING_AFFECTEDNESS, TraitAttributes.Equipment.ARMOR_HEALING_AFFECTEDNESS),
            (TraitAttributes.Equipment.ARMOR_RANGED_AFFECTEDNESS, TraitAttributes.Equipment.ARMOR_RANGED_AFFECTEDNESS),
            ("toolSpeed", TraitAttributes.Tools.TOOL_SPEED_MUL),
            (TraitAttributes.Combat.GLOBAL_DAMAGE, TraitAttributes.Combat.GLOBAL_DAMAGE),
            (TraitAttributes.Survival.HUNGER_RATE, TraitAttributes.Survival.HUNGER_RATE),
            (TraitAttributes.Movement.SWIM_SPEED, TraitAttributes.Movement.SWIM_SPEED)
        ];

        private static readonly ConditionRules Unarmored = ConditionRules.WithSuffix("Unarmored", Stats);
        private static readonly ConditionRules Light = ConditionRules.WithSuffix("LightArmor", Stats);
        private static readonly ConditionRules Heavy = ConditionRules.WithSuffix("HeavyArmor", Stats);

        public void Evaluate(in ConditionContext context, ConditionalModifiers modifiers)
        {
            EntityStats stats = context.Stats;
            if (!Unarmored.HasAny(stats) && !Light.HasAny(stats) && !Heavy.HasAny(stats))
            {
                return;
            }

            ConditionRules? selected = GetArmorRules(context.Player);
            selected?.Apply(stats, modifiers);
        }

        private static ConditionRules? GetArmorRules(IPlayer player)
        {
            IInventory? equipment = player.InventoryManager.GetOwnInventory(GlobalConstants.characterInvClassName);
            if (equipment is null)
            {
                return null;
            }

            bool hasArmor = false;
            float movementPenalty = 0f;
            foreach (ItemSlot slot in equipment)
            {
                if (slot.Itemstack?.Collectible.GetCollectibleInterface<IWearableStatsSupplier>() is not { } wearable || !wearable.IsArmorType(slot))
                {
                    continue;
                }

                hasArmor = true;
                movementPenalty += Math.Max(0f, -(wearable.GetStatModifiers(slot)?.walkSpeed ?? 0f));
            }

            if (!hasArmor)
            {
                return Unarmored;
            }

            return movementPenalty <= 0.10001f ? Light : Heavy;
        }
    }
}


