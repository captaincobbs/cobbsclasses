using System;

using CobbsClasses.Source.API;

using Vintagestory.API.Common;
using Vintagestory.API.Server;

namespace CobbsClasses.Source.Conditions
{
    internal sealed class CommanderCondition : IConditionalTrait
    {
        private const double RadiusSquared = 16d * 16d;
        internal const string CreatureProtection = "commanderCreatureProtection";

        public void Evaluate(in ConditionContext context, ConditionalModifiers modifiers)
        {
            float hunger = 0f;
            float speed = 0f;
            float protection = 0f;
            foreach (IPlayer online in context.OnlinePlayers)
            {
                if (online is not IServerPlayer ally || ally.PlayerUID == context.Player.PlayerUID || !ConditionContext.IsActive(ally) ||
                    ally.Entity.Pos.Dimension != context.Entity.Pos.Dimension || ally.Entity.Pos.SquareDistanceTo(context.Entity.Pos) > RadiusSquared)
                {
                    continue;
                }

                EntityStats stats = ally.Entity.Stats;
                hunger = Math.Max(hunger, TraitMath.GetAdditive(stats, TraitAttributes.Noble.ALLY_HUNGER_REDUCTION));
                speed = Math.Max(speed, TraitMath.GetAdditive(stats, TraitAttributes.Noble.ALLY_MOVE_SPEED));
                protection = Math.Max(protection, TraitMath.GetAdditive(stats, TraitAttributes.Noble.ALLY_CREATURE_PROTECTION));
            }

            modifiers.Add(TraitAttributes.Survival.HUNGER_RATE, -Math.Clamp(hunger, 0f, 1f));
            modifiers.Add(TraitAttributes.Movement.WALK_SPEED, speed);
            modifiers.Add(CreatureProtection, Math.Clamp(protection, 0f, 1f));
        }
    }
}
