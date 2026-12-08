using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Server;

namespace CobbsClasses.Source.Conditions
{
    internal sealed class ProximityCondition(double radius) : IConditionalTrait
    {
        private const string Malefactor = "cobbs-malefactor";
        private readonly double radiusSquared = radius * radius;
        private static readonly ConditionRules Alone = new(
            (TraitAttributes.Movement.MOVE_SPEED_ALONE, TraitAttributes.Movement.WALK_SPEED),
            (TraitAttributes.Movement.JUMP_HEIGHT_MUL_ALONE, TraitAttributes.Movement.JUMP_HEIGHT_MUL),
            (TraitAttributes.Survival.HUNGERRATE_ALONE, TraitAttributes.Survival.HUNGER_RATE));

        public void Evaluate(in ConditionContext context, ConditionalModifiers modifiers)
        {
            bool hasAloneBonus = Alone.HasAny(context.Stats);
            float nearbyLoss = context.Stats.GetBlended(TraitAttributes.Survival.STABILITY_LOSS_FROM_PLAYERS) - 1f;
            if (!hasAloneBonus && nearbyLoss == 0f)
            {
                return;
            }

            bool hasNearbyPlayer = false;
            string? characterClass = context.Entity.WatchedAttributes.GetString("characterClass");
            foreach (IPlayer onlinePlayer in context.OnlinePlayers)
            {
                if (onlinePlayer is not IServerPlayer other || other.PlayerUID == context.Player.PlayerUID || !ConditionContext.IsActive(other) || !IsNearby(context.Entity.Pos, other.Entity.Pos))
                {
                    continue;
                }

                string? otherClass = other.Entity.WatchedAttributes.GetString("characterClass");
                if (SharesMalefactorCompany(characterClass, otherClass))
                {
                    continue;
                }

                hasNearbyPlayer = true;
                if (nearbyLoss != 0f && other.Entity.Stats.GetBlended(TraitAttributes.Survival.STABILITY_LOSS_FROM_PLAYERS) == 1f)
                {
                    modifiers.Add(TraitAttributes.Survival.ENVIRONMENT_STABILITY_CHANGE, nearbyLoss);
                    break;
                }

                if (nearbyLoss == 0f)
                {
                    break;
                }
            }

            if (hasAloneBonus && !hasNearbyPlayer)
            {
                Alone.Apply(context.Stats, modifiers);
            }
        }

        internal static bool SharesMalefactorCompany(string? characterClass, string? otherClass) => characterClass == Malefactor && otherClass == Malefactor;

        private bool IsNearby(EntityPos first, EntityPos second)
        {
            if (first.Dimension != second.Dimension)
            {
                return false;
            }

            double x = first.X - second.X;
            double y = first.Y - second.Y;
            double z = first.Z - second.Z;
            return x * x + y * y + z * z <= radiusSquared;
        }
    }
}
