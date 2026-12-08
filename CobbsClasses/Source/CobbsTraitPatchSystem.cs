using System;
using System.Threading;

using CobbsClasses.Source.Patches;
using CobbsClasses.Source.Items;

using HarmonyLib;

using Vintagestory.API.Common;

namespace CobbsClasses.Source
{
    public sealed class CobbsTraitPatchSystem : ModSystem
    {
        private const string HarmonyOwner = "cobbsclasses.player-traits";
        private static readonly Lock PatchLock = new();
        private static int users;
        private bool registered;

        private static readonly ITraitPatch[] TraitPatches =
        [
            new RegisteredPatch(nameof(MerchantSpecialStockPatch), MerchantSpecialStockPatch.Register),
            new RegisteredPatch(nameof(SupportTraitSystem), SupportTraitSystem.Register),
            new AttributedPatch(typeof(NobleTraits.HeldLight)),
            new AttributedPatch(typeof(NobleTraits.ClothingWarmth)),
            new AttributedPatch(typeof(SoilTreatment.LoadPatch)),
            new AttributedPatch(typeof(SoilTreatment.SavePatch)),
            new AttributedPatch(typeof(SoilTreatment.MoisturePatch)),
            new AttributedPatch(typeof(SoilTreatment.TemperaturePatch)),
            new AttributedPatch(typeof(SoilTreatment.InfoPatch)),
            new AttributedPatch(typeof(PlantCutting.HarvestPatch)),
            new AttributedPatch(typeof(PotterBrickRecipes.MenuPatch)),
            new AttributedPatch(typeof(PotterBrickRecipes.SelectionPatch)),
            new AttributedPatch(typeof(PotterBrickRecipes.WorkPatch)),
            new AttributedPatch(typeof(RecipeWorkAccess.KnappingWorkPatch)),
            new AttributedPatch(typeof(WaterproofTorch.HeldPatch)),
            new AttributedPatch(typeof(WaterproofTorch.TooltipPatch)),
            new AttributedPatch(typeof(SailorSeaweedHarvest)),
            new AttributedPatch(typeof(ButcherAnimalTending)),
            new AttributedPatch(typeof(WorkmanSmithingRecipes.MenuPatch)),
            new AttributedPatch(typeof(WorkmanSmithingRecipes.PlateMatchingPatch)),
            new AttributedPatch(typeof(WorkmanSmithingRecipes.PlatePlacementPatch)),
            new AttributedPatch(typeof(WorkmanSmithingRecipes.WorkItemMatchingPatch)),
            new AttributedPatch(typeof(WorkmanSmithingRecipes.WorkPatch)),
            new AttributedPatch(typeof(WorkmanSmithingRecipes.AddMaterialPatch)),
            new AttributedPatch(typeof(WorkmanSmithingRecipes.HelvePatch)),
        ];


        public override void Start(ICoreAPI api)
        {
            ArgumentNullException.ThrowIfNull(api, nameof(api));

            lock (PatchLock)
            {
                if (registered)
                {
                    return;
                }

                if (users == 0)
                {
                    Harmony owner = new(HarmonyOwner);
                    foreach (ITraitPatch patch in TraitPatches)
                    {
                        Apply(patch.Name, () => patch.Register(owner), api.Logger);
                    }
                }

                users++;
                registered = true;
            }
        }

        private static void Apply(string feature, Action install, ILogger logger)
        {
            try
            {
                install();
            }
            catch (Exception exception)
            {
                logger.Warning($"CobbsClasses could not fully install {feature}. Other features will still load. {exception}");
            }
        }

        public override void Dispose()
        {
            lock (PatchLock)
            {
                if (registered)
                {
                    registered = false;
                    if (--users == 0)
                    {
                        new Harmony(HarmonyOwner).UnpatchAll(HarmonyOwner);
                    }
                }
            }
            base.Dispose();
        }
    }
}
