using System;

using HarmonyLib;

using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.Server;
using Vintagestory.GameContent;

namespace CobbsClasses.Source.Patches
{
    [HarmonyPatch(typeof(EntityAgent), nameof(EntityAgent.OnInteract))]
    internal static class ButcherAnimalTending
    {
        private const string LastTended = "cobbsclasses:lastTendedHour";

        internal static bool Prefix(EntityAgent __instance, EntityAgent __0, ItemSlot __1, EnumInteractMode __3)
        {
            if (__instance.World.Side != EnumAppSide.Server || __3 != EnumInteractMode.Interact ||
                __0 is not EntityPlayer { Player: IServerPlayer player, Controls.Sneak: true } butcher ||
                butcher.Stats.GetBlended(TraitAttributes.Gathering.CAN_TEND_LIVESTOCK) <= 1f ||
                !__instance.Alive || __instance.WatchedAttributes.GetInt("generation") < 1 ||
                __instance.Code?.Domain != "game" ||
                __instance.GetBehavior<EntityBehaviorGrow>() is not { HoursToGrow: > 0 } growth ||
                __instance.WatchedAttributes.GetTreeAttribute("grow") is not { } progress ||
                __1.Itemstack is not { StackSize: > 0 } feed ||
                !__instance.World.Claims.TryAccess(player, __instance.Pos.AsBlockPos, EnumBlockAccessFlags.Use))
            {
                return true;
            }

            CreatureDiet? diet = __instance.Properties.Attributes?["creatureDiet"].AsObject<CreatureDiet>();
            if (diet?.Matches(feed, false, 0f) != true)
            {
                return true;
            }

            double now = __instance.World.Calendar.TotalHours;
            double last = __instance.WatchedAttributes.GetDouble(LastTended, double.NegativeInfinity);
            if (last <= now && now - last < __instance.World.Calendar.HoursPerDay)
            {
                return true;
            }

            double ageStart = progress.GetDouble("timeSpawned", now);
            double remaining = growth.HoursToGrow - (now - ageStart);
            if (remaining <= 0d || __1.TakeOut(1) is null)
            {
                return true;
            }

            double credit = Math.Min(remaining, Math.Min(4d, growth.HoursToGrow * 0.1d));
            progress.SetDouble("timeSpawned", ageStart - credit);
            __instance.WatchedAttributes.MarkPathDirty("grow");
            __instance.WatchedAttributes.SetDouble(LastTended, now);
            __1.MarkDirty();
            player.SendMessage(GlobalConstants.InfoLogChatGroup, Lang.Get("cobbsclasses:livestock-tended"), EnumChatType.Notification);
            return false;
        }
    }
}
