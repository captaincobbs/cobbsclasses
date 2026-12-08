using System;

using Vintagestory.GameContent;

namespace CobbsClasses.Source.Conditions
{
    internal sealed class SatietyCondition(float satedThreshold, float fullThreshold) : IConditionalTrait
    {
        private static readonly ConditionRules Sated = new(
            (TraitAttributes.Combat.GLOBAL_DAMAGE_WHEN_SATED, TraitAttributes.Combat.GLOBAL_DAMAGE),
            (TraitAttributes.Combat.WEAPON_DAMAGE_WHEN_SATED, TraitAttributes.Combat.WEAPON_DAMAGE),
            (TraitAttributes.Tools.GLOBAL_SPEED_MUL_WHEN_SATED, TraitAttributes.Tools.GLOBAL_SPEED_MUL),
            (TraitAttributes.Tools.TOOL_SPEED_MUL_WHEN_SATED, TraitAttributes.Tools.TOOL_SPEED_MUL),
            (TraitAttributes.Movement.MOVE_SPEED_WHEN_SATED, TraitAttributes.Movement.WALK_SPEED),
            (TraitAttributes.Survival.HEALTH_REGEN_RATE_WHEN_SATED, TraitAttributes.Survival.HEALTH_REGEN_RATE));

        public void Evaluate(in ConditionContext context, ConditionalModifiers modifiers)
        {
            if (context.Entity.GetBehavior<EntityBehaviorHunger>() is not { } hunger || hunger.MaxSaturation <= 0f)
            {
                return;
            }

            float fullness = hunger.Saturation / hunger.MaxSaturation;
            if (fullness < satedThreshold)
            {
                return;
            }

            bool full = fullness >= fullThreshold;
            float multiplier = full ? Math.Max(0f, context.Stats.GetBlended(TraitAttributes.Survival.SATED_BONUS_FULL_MULTIPLIER)) : 1f;
            Sated.Apply(context.Stats, modifiers, multiplier);

            if (full)
            {
                modifiers.Add(TraitAttributes.Tools.GLOBAL_SPEED_MUL, context.Stats.GetBlended(TraitAttributes.Tools.GLOBAL_SPEED_MUL_WHEN_FULL) - 1f);
            }
        }
    }
}