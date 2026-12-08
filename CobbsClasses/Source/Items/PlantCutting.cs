using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using CobbsClasses.Source.API;

using HarmonyLib;

using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace CobbsClasses.Source.Items
{
    public sealed class PlantCutting : Item
    {
        private const string PlantKey = "cobbsclasses:plant";
        private const string ReadyKey = "cobbsclasses:cuttingReady";
        private const string HarvestsKey = "cobbsclasses:cuttingHarvests";

        private static string? RequiredTrait(Block plant)
        {
            if (plant.Code is { Domain: "game", Path: "flower-horsetail-free" })
            {
                return TraitAttributes.Gathering.CAN_HERB_CUTTING;
            }

            return plant is BlockMushroom && plant.Code is { Domain: "game", Path: var path } &&
                path.StartsWith("mushroom-", StringComparison.Ordinal) && path.EndsWith("-normal", StringComparison.Ordinal)
                ? TraitAttributes.Gathering.CAN_MUSHROOM_CUTTING : null;
        }

        [HarmonyPatch(typeof(ItemKnife), nameof(ItemKnife.OnHeldInteractStart))]
        internal static class HarvestPatch
        {
            internal static bool Prefix(ItemSlot __0, EntityAgent __1, BlockSelection? __2, bool __4, ref EnumHandHandling __5)
            {
                if (!__4 || __2?.Position is not { } position ||
                    __1 is not EntityPlayer { Controls.Sneak: true, Player: { } player })
                {
                    return true;
                }

                IWorldAccessor world = __1.World;
                Block plant = world.BlockAccessor.GetBlock(position);
                if (RequiredTrait(plant) is not { } trait || !TraitMath.GetBoolean(__1.Stats, trait))
                {
                    return true;
                }

                __5 = EnumHandHandling.PreventDefault;
                if (world.Side != EnumAppSide.Server || !world.Claims.TryAccess(player, position, EnumBlockAccessFlags.BuildOrBreak) ||
                    world.BlockAccessor.GetChunkAtBlockPos(position) is not { } chunk ||
                    world.GetItem(new AssetLocation("cobbsclasses", plant is BlockMushroom ? "plant-cutting-mushroom" : "plant-cutting-herb")) is not { } cutting)
                {
                    return false;
                }

                double now = world.Calendar.TotalDays;
                Dictionary<string, double> harvests = chunk.GetModdata(HarvestsKey, new Dictionary<string, double>());
                string key = $"{position.X}/{position.Y}/{position.Z}";
                if (harvests.TryGetValue(key, out double nextHarvest) && nextHarvest > now)
                {
                    return false;
                }

                foreach (string expired in harvests.Where(entry => entry.Value <= now).Select(entry => entry.Key).ToArray())
                {
                    harvests.Remove(expired);
                }

                harvests[key] = now + 4d;
                chunk.SetModdata(HarvestsKey, harvests);
                chunk.MarkModified();

                ItemStack stack = new(cutting);
                stack.Attributes.SetString(PlantKey, plant.Code.ToShortString());
                stack.Attributes.SetDouble(ReadyKey, Math.Ceiling(now) + (plant is BlockMushroom ? 2d : 1d));
                if (player.WorldData.CurrentGameMode != EnumGameMode.Creative)
                {
                    __0.Itemstack?.Collectible.DamageItem(world, __1, __0);
                }

                if (!player.InventoryManager.TryGiveItemstack(stack))
                {
                    world.SpawnItemEntity(stack, __1.Pos.XYZ);
                }

                return false;
            }
        }

        public override void OnHeldInteractStart(ItemSlot slot, EntityAgent byEntity, BlockSelection blockSelection,
            EntitySelection entitySelection, bool firstEvent, ref EnumHandHandling handling)
        {
            ArgumentNullException.ThrowIfNull(slot);
            ArgumentNullException.ThrowIfNull(byEntity);
            if (!firstEvent || blockSelection?.Position is not { } supportPosition || blockSelection.Face != BlockFacing.UP ||
                byEntity is not EntityPlayer { Player: { } player } || slot.Itemstack is not { } cutting ||
                cutting.Attributes.GetString(PlantKey) is not { } plantCode)
            {
                return;
            }

            IWorldAccessor world = byEntity.World;
            if (world.GetBlock(new AssetLocation(plantCode)) is not { } plant || RequiredTrait(plant) is null ||
                world.Calendar.TotalDays < cutting.Attributes.GetDouble(ReadyKey, double.PositiveInfinity))
            {
                return;
            }

            Block support = world.BlockAccessor.GetBlock(supportPosition);
            BlockPos target = supportPosition.UpCopy();
            if (support.BlockMaterial != EnumBlockMaterial.Soil || world.BlockAccessor.GetBlock(target).Id != 0 ||
                (plant is BlockMushroom && !HasRottenLogNearby(world.BlockAccessor, supportPosition)) ||
                world.BlockAccessor.GetBlock(target, BlockLayersAccess.Fluid).Id != 0)
            {
                return;
            }

            handling = EnumHandHandling.PreventDefault;
            if (world.Side != EnumAppSide.Server || !world.Claims.TryAccess(player, target, EnumBlockAccessFlags.BuildOrBreak) ||
                !world.Claims.TryAccess(player, supportPosition, EnumBlockAccessFlags.Use))
            {
                return;
            }

            string failure = "";
            if (!plant.TryPlaceBlock(world, player, new ItemStack(plant),
                new BlockSelection { Position = target, Face = BlockFacing.UP, DidOffset = true }, ref failure))
            {
                return;
            }

            if (player.WorldData.CurrentGameMode != EnumGameMode.Creative)
            {
                slot.TakeOut(1);
                slot.MarkDirty();
            }
        }

        private static bool HasRottenLogNearby(IBlockAccessor blocks, BlockPos soil)
        {
            foreach (BlockFacing facing in BlockFacing.HORIZONTALS)
            {
                if (IsRottenLog(blocks.GetBlock(soil.AddCopy(facing))) ||
                    IsRottenLog(blocks.GetBlock(soil.UpCopy().Add(facing))))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsRottenLog(Block block) => block.Code is { Domain: "game", Path: var path } &&
            path.StartsWith("rottenlog-", StringComparison.Ordinal);

        public override void GetHeldItemInfo(ItemSlot slot, StringBuilder description, IWorldAccessor world, bool withDebugInfo)
        {
            ArgumentNullException.ThrowIfNull(slot);
            ArgumentNullException.ThrowIfNull(description);
            ArgumentNullException.ThrowIfNull(world);
            base.GetHeldItemInfo(slot, description, world, withDebugInfo);
            if (slot.Itemstack?.Attributes.GetString(PlantKey) is { } plantCode && world.GetBlock(new AssetLocation(plantCode)) is { } plant)
            {
                description.AppendLine(plant.GetHeldItemName(new ItemStack(plant)));
                double remaining = slot.Itemstack.Attributes.GetDouble(ReadyKey) - world.Calendar.TotalDays;
                description.AppendLine(remaining > 0d
                    ? Lang.Get("cobbsclasses:cutting-matures", Math.Ceiling(remaining * world.Calendar.HoursPerDay))
                    : Lang.Get(plant is BlockMushroom ? "cobbsclasses:cutting-mushroom-ready" : "cobbsclasses:cutting-herb-ready"));
            }
        }
    }
}
