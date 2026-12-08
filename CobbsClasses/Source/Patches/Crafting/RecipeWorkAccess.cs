using HarmonyLib;

using Vintagestory.API.Common;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace CobbsClasses.Source.Patches
{
    internal static class RecipeWorkAccess
    {
        internal static bool CanWork(IRecipeBase? recipe, IPlayer? player, ICoreAPI? api)
        {
            if (string.IsNullOrEmpty(recipe?.RequiresTrait) ||
                api?.World.Config.GetBool("classExclusiveRecipes", true) == false)
            {
                return true;
            }

            return player is not null && api?.ModLoader.GetModSystem<CharacterSystem>()?.HasTrait(player, recipe.RequiresTrait) == true;
        }

        [HarmonyPatch(typeof(BlockEntityKnappingSurface), "OnUseOver",
            typeof(IPlayer), typeof(Vec3i), typeof(BlockFacing), typeof(bool))]
        internal static class KnappingWorkPatch
        {
            internal static bool Prefix(BlockEntityKnappingSurface __instance, IPlayer __0)
                => CanWork(__instance.SelectedRecipe, __0, __instance.Api);
        }
    }
}
