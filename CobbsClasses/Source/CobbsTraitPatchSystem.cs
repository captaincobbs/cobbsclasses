using System;
using System.Threading;

using CobbsClasses.Source.Patches;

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
            new AttributedPatch(typeof(PotterBrickRecipes.MenuPatch)),
            new AttributedPatch(typeof(PotterBrickRecipes.SelectionPatch)),
        ];


        public override void Start(ICoreAPI api)
        {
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
