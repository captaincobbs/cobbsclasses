using Vintagestory.API.Common;

namespace CobbsClasses.Source.Conditions
{
    // Precompute tag strings
    internal sealed class ConditionRules
    {
        private static readonly (string Input, string Output)[] StandardStats =
        [
            (TraitAttributes.Movement.MOVE_SPEED, TraitAttributes.Movement.WALK_SPEED),
            (TraitAttributes.Combat.GLOBAL_DAMAGE, TraitAttributes.Combat.GLOBAL_DAMAGE),
            (TraitAttributes.Tools.GLOBAL_SPEED_MUL, TraitAttributes.Tools.GLOBAL_SPEED_MUL),
            (TraitAttributes.Tools.MINING_SPEED_MUL, TraitAttributes.Tools.MINING_SPEED_MUL),
            (TraitAttributes.Survival.HEALTH_REGEN_RATE, TraitAttributes.Survival.HEALTH_REGEN_RATE),
            (TraitAttributes.Survival.HUNGER_RATE, TraitAttributes.Survival.HUNGER_RATE),
            (TraitAttributes.Combat.RANGED_WEAPONS_ACC, TraitAttributes.Combat.RANGED_WEAPONS_ACC),
            (TraitAttributes.Combat.DAMAGE_RESISTANCE, TraitAttributes.Combat.DAMAGE_RESISTANCE),
            (TraitAttributes.Survival.COLD_TEMPERATURE_RANGE, TraitAttributes.Survival.COLD_TEMPERATURE_RANGE),
            (TraitAttributes.Movement.SWIM_SPEED, TraitAttributes.Movement.SWIM_SPEED)
        ];

        private readonly (string Input, string Output)[] rules;

        public ConditionRules(params (string Input, string Output)[] rules)
        {
            this.rules = rules;
        }

        public static ConditionRules WithSuffix(string suffix) => WithSuffix(suffix, StandardStats);

        public static ConditionRules WithSuffix(string suffix, (string Input, string Output)[] stats)
        {
            (string Input, string Output)[] rules = new (string Input, string Output)[stats.Length];
            for (int index = 0; index < stats.Length; index++)
            {
                rules[index] = (stats[index].Input + suffix, stats[index].Output);
            }

            return new ConditionRules(rules);
        }

        public bool HasAny(EntityStats stats)
        {
            foreach ((string input, _) in rules)
            {
                if (stats.GetBlended(input) != 1f)
                {
                    return true;
                }
            }

            return false;
        }

        public void Apply(EntityStats stats, ConditionalModifiers modifiers, float multiplier = 1f)
        {
            foreach ((string input, string output) in rules)
            {
                modifiers.Add(output, (stats.GetBlended(input) - 1f) * multiplier);
            }
        }
    }
}