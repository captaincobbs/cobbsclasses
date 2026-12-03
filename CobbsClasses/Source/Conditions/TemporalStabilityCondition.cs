using System;

using Vintagestory.GameContent;

namespace CobbsClasses.Source.Conditions
{
    internal sealed class TemporalStabilityCondition(SystemTemporalStability? temporalStability, bool stabilityEnabled) : IConditionalTrait
    {
        private static readonly ConditionRules StabilityScaled = new((TraitAttributes.Survival.StabilityMovementSpeedRate, TraitAttributes.Movement.Walkspeed), (TraitAttributes.Survival.StabilityHealthRegenRate, TraitAttributes.Survival.HealthRegenRate), (TraitAttributes.Survival.StabilityToolSpeed, TraitAttributes.Tools.ToolSpeedMul));

        private static readonly ConditionRules DuringStorm = new((TraitAttributes.Survival.HealthDuringStorm, TraitAttributes.Survival.MaxHealthmul));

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
