using System;

using Vintagestory.API.Common;

namespace CobbsClasses.Source
{
    public class CobbsClassesModSystem : ModSystem
    {
        public API.CobbsClassesAPI ClassesAPI { get; } = new();

        public override void Start(ICoreAPI api)
        {
            ArgumentNullException.ThrowIfNull(api);
            api.RegisterItemClass("CobbsResinFirestarter", typeof(Items.ResinFirestarter));
            api.RegisterItemClass("CobbsSoilTreatment", typeof(Items.SoilTreatment));
            api.RegisterItemClass("CobbsPlantCutting", typeof(Items.PlantCutting));
        }

        public override double ExecuteOrder() => 0.6;
    }
}
