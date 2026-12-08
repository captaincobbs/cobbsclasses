using System;
using System.Runtime.CompilerServices;

using CobbsClasses.Source.API;

using Vintagestory.API.Common;
using Vintagestory.GameContent;

namespace CobbsClasses.Source.Conditions
{
    internal sealed class DebarkedCondition : IConditionalTrait
    {
        private const string DrySinceKey = "cobbsclasses:debarkedDrySince";
        private const double DaysToFullPenalty = 2d;
        private readonly ConditionalWeakTable<EntityPlayer, DryState> states = [];

        private sealed class DryState
        {
            public double? Since;
        }

        public void Evaluate(in ConditionContext context, ConditionalModifiers modifiers)
        {
            float penalty = TraitMath.GetAdditive(context.Stats, TraitAttributes.Survival.DEBARKED_SPEED_PENALTY);
            if (penalty >= 0f)
            {
                states.Remove(context.Entity);
                return;
            }

            double now = context.Entity.World.Calendar.TotalHours;
            bool onWater = context.Entity.MountedOn?.Entity is EntityBoat ||
                (context.Entity.FeetInLiquid && context.Entity.World.BlockAccessor
                    .GetBlock(context.Entity.Pos.AsBlockPos, BlockLayersAccess.Fluid).LiquidCode is "water" or "saltwater");
            if (!states.TryGetValue(context.Entity, out DryState? state))
            {
                state = new DryState { Since = TraitPersistence.ReadTimestamp(context.Player, DrySinceKey, now) };
                states.Add(context.Entity, state);
                if (!onWater)
                {
                    context.Player.SetModData(DrySinceKey, state.Since.Value);
                }
            }

            if (onWater)
            {
                if (state.Since is not null)
                {
                    state.Since = null;
                    context.Player.SetModData(DrySinceKey, double.NaN);
                }

                return;
            }

            if (state.Since is null || now < state.Since.Value)
            {
                state.Since = now;
                context.Player.SetModData(DrySinceKey, now);
            }

            modifiers.Add(TraitAttributes.Movement.WALK_SPEED,
                ScalePenalty(penalty, now - state.Since.Value, context.Entity.World.Calendar.HoursPerDay));
        }

        internal static float ScalePenalty(float maximumPenalty, double dryHours, double hoursPerDay)
            => maximumPenalty * (float)Math.Clamp(dryHours / (DaysToFullPenalty * hoursPerDay), 0d, 1d);
    }
}
