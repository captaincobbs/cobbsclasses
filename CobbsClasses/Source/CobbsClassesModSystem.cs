using Vintagestory.API.Common;

namespace CobbsClasses.Source
{
    public class CobbsClassesModSystem : ModSystem
    {
        public API.CobbsClassesAPI ClassesAPI { get; } = new();

        public override double ExecuteOrder() => 0.6;
    }
}
