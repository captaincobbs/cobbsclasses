using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.MathTools;
using Vintagestory.ServerMods;

namespace CobbsClasses.Source.Conditions
{
    internal sealed class EnvironmentCondition : IConditionalTrait
    {
        private static readonly ConditionRules Outside = ConditionRules.WithSuffix("Outside");
        private static readonly ConditionRules Indoors = ConditionRules.WithSuffix("Indoors");
        private static readonly ConditionRules Underground = ConditionRules.WithSuffix("Underground");

        public void Evaluate(in ConditionContext context, ConditionalModifiers modifiers)
        {
            EntityStats stats = context.Stats;
            float surface = stats.GetBlended(TraitAttributes.Survival.SURFACE_STABILITY_LOSS) - 1f;
            float underground = stats.GetBlended(TraitAttributes.Survival.UNDERGROUND_STABILITY_RESISTANCE) - 1f;
            float darkvision = stats.GetBlended(TraitAttributes.Survival.DARKVISION_STRENGTH_UNDERGROUND) - 1f;
            if (surface == 0f && underground == 0f && darkvision == 0f && !Outside.HasAny(stats) && !Indoors.HasAny(stats) && !Underground.HasAny(stats))
            {
                return;
            }

            EntityPos position = context.Entity.Pos;
            BlockPos blockPosition = position.AsBlockPos;
            IBlockAccessor blocks = context.Entity.World.BlockAccessor;

            bool outside = position.Y + 1 >= blocks.GetRainMapHeightAt(blockPosition);
            (outside ? Outside : Indoors).Apply(stats, modifiers);

            if (IsUnderground(position.Y))
            {
                modifiers.Add(TraitAttributes.Survival.ENVIRONMENT_STABILITY_RESISTANCE, underground);
                modifiers.Add(TraitAttributes.Survival.DARKVISION_STRENGTH, darkvision);
                Underground.Apply(stats, modifiers);
            }
            else
            {
                modifiers.Add(TraitAttributes.Survival.EnvironmentStabilityChange, surface);
            }
        }

        internal static void EvaluateCreativeDarkvision(in ConditionContext context, ConditionalModifiers modifiers)
        {
            float darkvision = context.Stats.GetBlended(TraitAttributes.Survival.DARKVISION_STRENGTH_UNDERGROUND) - 1f;
            if (darkvision != 0f && IsUnderground(context.Entity.Pos.Y))
            {
                modifiers.Add(TraitAttributes.Survival.DARKVISION_STRENGTH, darkvision);
            }
        }

        private static bool IsUnderground(double height) => height < TerraGenConfig.seaLevel;
    }
}
