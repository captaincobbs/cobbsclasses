using System.Collections.Generic;

using HarmonyLib;

using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace CobbsClasses.Source.Patches
{
    internal static class WorkmanSmithingRecipes
    {
        private const string PlateRecipe = "workman-plate-nails";
        private const string StartingPlateKey = "cobbsclasses:startingSmithingPlate";

        internal static bool CanWork(IRecipeBase? recipe, IPlayer? player, IWorldAccessor? world)
            => recipe?.Name is not { Domain: "cobbsclasses", Path: "workman-nails" or PlateRecipe } ||
                world?.Config?.GetBool("classExclusiveRecipes", true) == false ||
                player?.Entity?.WatchedAttributes.GetString("characterClass") == "cobbs-workman";

        private static void AddPlateRecipe(ICoreAPI api, ItemStack plate, List<SmithingRecipe> recipes)
        {
            foreach (SmithingRecipe recipe in api.GetSmithingRecipes())
            {
                if (recipe.Name is { Domain: "cobbsclasses", Path: PlateRecipe } &&
                    recipe.Ingredient?.SatisfiesAsIngredient(plate, true) == true && !recipes.Contains(recipe))
                {
                    recipes.Add(recipe);
                }
            }
        }

        // Vanilla looks up plate recipes using an ingot of the same metal.
        [HarmonyPatch(typeof(ItemMetalPlate), nameof(ItemMetalPlate.GetMatchingRecipes))]
        internal static class PlateMatchingPatch
        {
            internal static void Postfix(ItemStack __0, ICoreAPI ___api, List<SmithingRecipe> __result)
                => AddPlateRecipe(___api, __0, __result);
        }

        [HarmonyPatch(typeof(ItemMetalPlate), nameof(ItemMetalPlate.TryPlaceOn))]
        internal static class PlatePlacementPatch
        {
            internal static void Prefix(BlockEntityAnvil __1, out bool __state)
                => __state = __1.WorkItemStack is null;

            internal static void Postfix(ItemStack __0, bool __state, ItemStack? __result)
            {
                if (__state && __result is not null)
                {
                    __result.Attributes.SetString(StartingPlateKey, __0.Collectible.Code.ToString());
                }
            }
        }

        // The anvil validates the selection against the work item on the server.
        [HarmonyPatch(typeof(ItemWorkItem), nameof(ItemWorkItem.GetMatchingRecipes))]
        internal static class WorkItemMatchingPatch
        {
            internal static void Postfix(ItemStack __0, ICoreAPI ___api, List<SmithingRecipe> __result)
            {
                string? code = __0.Attributes.GetString(StartingPlateKey);
                if (code is not null && ___api.World.GetItem(new AssetLocation(code)) is ItemMetalPlate plate &&
                    plate.Variant["metal"] == __0.Collectible.Variant["metal"])
                {
                    AddPlateRecipe(___api, new ItemStack(plate), __result);
                }
            }
        }

        [HarmonyPatch(typeof(BlockEntityAnvil), "CanDoRecipe")]
        internal static class MenuPatch
        {
            internal static void Postfix(IClientWorldAccessor __0, IRecipeBase __1, ref bool __result)
            {
                __result = __result && CanWork(__1, __0.Player, __0);
            }
        }

        [HarmonyPatch(typeof(BlockEntityAnvil), "OnUseOver",
            typeof(IPlayer), typeof(Vec3i), typeof(BlockSelection))]
        internal static class WorkPatch
        {
            internal static bool Prefix(BlockEntityAnvil __instance, IPlayer __0) => RecipeWorkAccess.CanWork(__instance.SelectedRecipe, __0, __instance.Api)
                && CanWork(__instance.SelectedRecipe, __0, __instance.Api?.World);
        }

        // A work item can still be placed on an empty anvil and taken back off it.
        [HarmonyPatch(typeof(BlockEntityAnvil), "TryPut")]
        internal static class AddMaterialPatch
        {
            internal static bool Prefix(BlockEntityAnvil __instance, IPlayer __1) => __instance.WorkItemStack is null || CanWork(__instance.SelectedRecipe, __1, __instance.Api?.World);
        }

        [HarmonyPatch(typeof(BlockEntityAnvil), nameof(BlockEntityAnvil.OnHelveHammerHit))]
        internal static class HelvePatch
        {
            internal static bool Prefix(BlockEntityAnvil __instance)
                => CanWork(__instance.SelectedRecipe, null, __instance.Api?.World);
        }
    }
}
