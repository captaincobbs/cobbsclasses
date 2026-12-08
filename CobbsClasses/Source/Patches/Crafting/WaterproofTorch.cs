using System.Text;

using HarmonyLib;

using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.GameContent;

namespace CobbsClasses.Source.Patches
{
    internal static class WaterproofTorch
    {
        private const string WaterproofKey = "cobbsclasses:waterproofTorch";

        [HarmonyPatch(typeof(BlockTorch), nameof(BlockTorch.OnHeldIdle))]
        internal static class HeldPatch
        {
            internal static bool Prefix(ItemSlot __0)
                => __0.Itemstack?.Attributes.GetBool(WaterproofKey) != true;
        }

        [HarmonyPatch(typeof(BlockTorch), nameof(BlockTorch.GetHeldItemInfo))]
        internal static class TooltipPatch
        {
            internal static void Postfix(ItemSlot __0, StringBuilder __1)
            {
                if (__0.Itemstack?.Attributes.GetBool(WaterproofKey) == true)
                {
                    __1.AppendLine(Lang.Get("cobbsclasses:waterproof-torch-tooltip"));
                }
            }
        }
    }
}
