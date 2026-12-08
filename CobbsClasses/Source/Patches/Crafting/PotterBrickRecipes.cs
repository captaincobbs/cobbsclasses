using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;

using HarmonyLib;

using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace CobbsClasses.Source.Patches
{
    internal static class PotterBrickRecipes
    {
        internal static bool CanSelect(IRecipeBase? recipe, IPlayer? player, IWorldAccessor? world)
        {
            return recipe?.Name is not { Domain: "cobbsclasses", Path: "rawbrick-batch" or "rawbrick-batch-24" or "rawbrick-single" } ||
                world?.Config?.GetBool("classExclusiveRecipes", true) == false ||
                player?.Entity?.WatchedAttributes.GetString("characterClass") == "cobbs-potter";
        }

        // Both the client interaction and the server packet reach this overload.
        [HarmonyPatch(typeof(BlockEntityClayForm), nameof(BlockEntityClayForm.OnUseOver),
            typeof(IPlayer), typeof(Vec3i), typeof(BlockFacing), typeof(bool))]
        internal static class WorkPatch
        {
            internal static bool Prefix(BlockEntityClayForm __instance, IPlayer __0) => RecipeWorkAccess.CanWork(__instance.SelectedRecipe, __0, __instance.Api)
                && CanSelect(__instance.SelectedRecipe, __0, __instance.Api?.World);
        }

        [HarmonyPatch(typeof(BlockEntityClayForm), "CanDoRecipe")]
        internal static class MenuPatch
        {
            internal static void Postfix(IClientWorldAccessor __0, IRecipeBase __1, ref bool __result) => __result = __result && CanSelect(__1, __0.Player, __0);
        }

        [HarmonyPatch(typeof(BlockEntityClayForm), nameof(BlockEntityClayForm.OnReceivedClientPacket))]
        internal static class SelectionPatch
        {
            internal static List<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
            {
                List<CodeInstruction> body = [.. instructions];
                int lookup = body.FindIndex(IsRecipeLookup);
                if (lookup < 0 || body.FindLastIndex(IsRecipeLookup) != lookup || lookup + 1 >= body.Count)
                {
                    throw new InvalidOperationException("Could not identify the clayforming recipe selection.");
                }

                // Check the resolved recipe after vanilla's interaction permission check.
                Label allowed = generator.DefineLabel();
                body[lookup + 1].labels.Add(allowed);
                body.InsertRange(lookup + 1,
                [
                    new(OpCodes.Dup),
                    new(OpCodes.Ldarg_1),
                    new(OpCodes.Ldarg_0),
                    new(OpCodes.Call, AccessTools.Method(typeof(SelectionPatch), nameof(CanSelectOnServer))),
                    new(OpCodes.Brtrue, allowed),
                    new(OpCodes.Pop),
                    new(OpCodes.Ret)
                ]);
                return body;
            }

            private static bool IsRecipeLookup(CodeInstruction instruction)
                => instruction.opcode == OpCodes.Call && instruction.operand is MethodInfo method &&
                    method.DeclaringType == typeof(Enumerable) && method.Name == nameof(Enumerable.FirstOrDefault) &&
                    method.ReturnType == typeof(ClayFormingRecipe);

            private static bool CanSelectOnServer(ClayFormingRecipe? recipe, IPlayer? player, BlockEntityClayForm form)
                => CanSelect(recipe, player, form.Api?.World);
        }
    }
}
