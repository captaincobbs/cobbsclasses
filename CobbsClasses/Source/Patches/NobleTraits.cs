using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;

using CobbsClasses.Source.API;
using CobbsClasses.Source.Conditions;

using HarmonyLib;

using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;
using Vintagestory.API.Server;
using Vintagestory.GameContent;

namespace CobbsClasses.Source.Patches
{
    public sealed class NobleTraits : ModSystem
    {
        private ICoreServerAPI? server;
        private TagSetFast monsters;
        private TagSetFast creatures;

        public override bool ShouldLoad(EnumAppSide side) => side == EnumAppSide.Server;

        public override void StartServerSide(ICoreServerAPI api)
        {
            ArgumentNullException.ThrowIfNull(api);
            server = api;
            monsters = api.EntityTagRegistry.CreateTagSet("rust-creature");
            creatures = api.EntityTagRegistry.CreateTagSet("rust-creature", "animal");
            api.Event.OnTrySpawnEntity += Ward;
        }

        public override void Dispose()
        {
            if (server is { } api)
            {
                api.Event.OnTrySpawnEntity -= Ward;
                server = null;
            }

            base.Dispose();
        }

        internal bool IsCreature(Entity entity) => entity.Tags.Overlaps(creatures);

        private bool Ward(IBlockAccessor blocks, ref EntityProperties properties, Vec3d position, long herdId)
        {
            if (server is not { } api || !properties.Tags.Overlaps(monsters))
            {
                return true;
            }

            foreach (IPlayer online in api.World.AllOnlinePlayers)
            {
                if (online is not IServerPlayer player || !ConditionContext.IsActive(player))
                {
                    continue;
                }

                EntityPos noblePosition = player.Entity.Pos;
                float radius = TraitMath.GetAdditive(player.Entity.Stats, TraitAttributes.Noble.MONSTER_WARD_RADIUS);
                if (radius > 0f && position.SquareDistanceTo(noblePosition.X, noblePosition.InternalY, noblePosition.Z) <= radius * radius)
                {
                    return false;
                }
            }

            return true;
        }

        [HarmonyPatch(typeof(EntityPlayer), nameof(EntityPlayer.LightHsv), MethodType.Getter)]
        internal static class HeldLight
        {
            internal static void Postfix(EntityPlayer __instance, ref byte[]? __result)
            {
                float bonus = TraitMath.GetAdditive(__instance.Stats, TraitAttributes.Noble.HELD_LIGHT_STRENGTH);
                if (bonus <= 0f || __result is not { Length: >= 3 } light || light[2] == 0)
                {
                    return;
                }

                int heldBrightness = GetHeldBrightness(__instance);
                if (heldBrightness == 0)
                {
                    return;
                }

                __result = (byte[])light.Clone();
                __result[2] = (byte)Math.Clamp(Math.Max(light[2], MathF.Round(heldBrightness * (1f + bonus))), 0f, 31f);
            }

            private static int GetHeldBrightness(EntityPlayer player)
            {
                int Brightness(ItemSlot? slot)
                {
                    byte[]? light = slot?.Itemstack is { } stack
                        ? stack.Collectible.GetLightHsv(player.World.BlockAccessor, player.Pos.AsBlockPos, stack) : null;
                    return light is { Length: >= 3 } ? light[2] : 0;
                }

                return Math.Max(Brightness(player.RightHandItemSlot), Brightness(player.LeftHandItemSlot));
            }
        }

        [HarmonyPatch(typeof(EntityBehaviorBodyTemperature), "updateBodyTemperature")]
        internal static class ClothingWarmth
        {
            internal static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
            {
                FieldInfo clothingBonus = AccessTools.Field(typeof(EntityBehaviorBodyTemperature), "clothingBonus");
                MethodInfo adjust = AccessTools.Method(typeof(ClothingWarmth), nameof(Adjust));
                foreach (CodeInstruction instruction in instructions)
                {
                    yield return instruction;
                    if (instruction.LoadsField(clothingBonus))
                    {
                        yield return new CodeInstruction(OpCodes.Ldarg_0);
                        yield return new CodeInstruction(OpCodes.Call, adjust);
                    }
                }
            }

            private static float Adjust(float warmth, EntityBehaviorBodyTemperature behavior) => warmth > 0f ? warmth * TraitMath.GetMultiplier(behavior.entity.Stats, TraitAttributes.Noble.CLOTHING_WARMTH) : warmth;
        }
    }
}
