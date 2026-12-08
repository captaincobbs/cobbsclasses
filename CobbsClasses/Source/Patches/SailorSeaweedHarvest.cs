using System;

using HarmonyLib;

using Vintagestory.API.Common;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace CobbsClasses.Source.Patches
{
    [HarmonyPatch(typeof(Block), nameof(Block.GetDrops),
        typeof(IWorldAccessor), typeof(BlockPos), typeof(IPlayer), typeof(float))]
    internal static class SailorSeaweedHarvest
    {
        internal static void Postfix(Block __instance, IWorldAccessor __0, IPlayer? __2, ref ItemStack[]? __result)
        {
            if (__0.Side != EnumAppSide.Server || __instance is not BlockSeaweed ||
                __instance.Code is not { Domain: "game", Path: "seaweed-top" } ||
                __2?.Entity is not { Swimming: true } sailor ||
                sailor.WatchedAttributes.GetString("characterClass") != "cobbs-sailor" ||
                __2.InventoryManager.ActiveHotbarSlot is not { Itemstack: { } knife } slot ||
                knife.Collectible.GetTool(slot) != EnumTool.Knife ||
                __0.GetItem(new AssetLocation("cobbsclasses:seaweed-frond-raw")) is not { } frond)
            {
                return;
            }

            __result = [.. (__result ?? Array.Empty<ItemStack>()), new ItemStack(frond)];
        }
    }
}
