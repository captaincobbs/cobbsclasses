using System;

using Vintagestory.API.Common;
using Vintagestory.API.Server;

namespace CobbsClasses.Source.Conditions
{
    public readonly record struct ConditionContext(IServerPlayer Player, EntityPlayer Entity, IPlayer[] OnlinePlayers)
    {
        public EntityStats Stats => Entity.Stats;

        public static bool IsActive(IServerPlayer player)
        {
            ArgumentNullException.ThrowIfNull(player, nameof(player));
            return IsActive(player, EnumGameMode.Survival);
        }

        internal static bool IsActive(IServerPlayer player, EnumGameMode gameMode) => player.ConnectionState == EnumClientState.Playing && player.Entity is { Alive: true } && player.WorldData.CurrentGameMode == gameMode;
    }
}