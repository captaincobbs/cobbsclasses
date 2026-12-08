using System;

using Vintagestory.GameContent;

namespace CobbsClasses.Source.Conditions
{
    internal sealed class TemporalStabilityCondition(SystemTemporalStability? temporalStability, bool stabilityEnabled) : IConditionalTrait
    {
        private static readonly ConditionRules StabilityScaled = new((TraitAttributes.Survival.STABILITY_MOVEMENT_SPEED_RATE, TraitAttributes.Movement.WALK_SPEED), (TraitAttributes.Survival.STABILITY_HEALTH_REGEN_RATE, TraitAttributes.Survival.HEALTH_REGEN_RATE), (TraitAttributes.Survival.STABILITY_TOOL_SPEED, TraitAttributes.Tools.TOOL_SPEED_MUL));

        private static readonly ConditionRules DuringStorm = new(
            (TraitAttributes.Survival.HEALTH_DURING_STORM, TraitAttributes.Survival.MAX_HEALTHMUL),
            (TraitAttributes.Combat.GLOBAL_DAMAGE_DURING_STORM, TraitAttributes.Combat.GLOBAL_DAMAGE));

        public void Evaluate(in ConditionContext context, ConditionalModifiers modifiers)
        {
            if (stabilityEnabled && StabilityScaled.HasAny(context.Stats) &&
                context.Entity.GetBehavior<EntityBehaviorTemporalStabilityAffected>() is { } behavior)
            {
                double stability = behavior.OwnStability;
                if (double.IsFinite(stability) && stability > 0d)
                {
                    StabilityScaled.Apply(context.Stats, modifiers, (float)Math.Min(stability, 1d));
                }
            }

            if (temporalStability?.StormData?.nowStormActive == true)
            {
                DuringStorm.Apply(context.Stats, modifiers);
            }
        }
    }
}
