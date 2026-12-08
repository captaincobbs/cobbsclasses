using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

using HarmonyLib;

using Newtonsoft.Json.Linq;

using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Server;
using Vintagestory.GameContent;

namespace CobbsClasses.Source.Compatibility.Requirements
{
    internal static class ClassMigration
    {
        private static readonly ConditionalWeakTable<ICoreAPI, Dictionary<string, string>> Mappings = [];
        private static readonly System.Func<GuiDialogCreateCharacter, bool> _allowsClassSelection =
            AccessTools.PropertyGetter(typeof(GuiDialogCreateCharacter), "AllowClassSelection")
                .CreateDelegate<System.Func<GuiDialogCreateCharacter, bool>>();

        internal static void Load(ICoreAPI api)
        {
            Dictionary<string, string> mappings = Mappings.GetOrCreateValue(api);
            mappings.Clear();
            IAsset? asset = api.Assets.TryGet(new AssetLocation("cobbsclasses:config/class-migrations.json"));
            if (asset is null)
            {
                return;
            }

            try
            {
                foreach (JProperty mapping in JObject.Parse(asset.ToText()).Properties())
                {
                    if (mapping.Value.Type == JTokenType.String && (string?)mapping.Value is string target)
                    {
                        mappings[mapping.Name] = target;
                    }
                }
            }
            catch (Exception exception)
            {
                api.Logger.Warning($"CobbsClasses could not read class migrations: {exception.Message}");
            }
        }

        internal static void BeforePlayerJoin(CharacterSystem __instance, IServerPlayer __0, ICoreAPI ___api, List<CharacterClass> ___characterClasses)
        {
            if (___api.Side != EnumAppSide.Server || __0?.Entity is not { Stats: not null } player || ___characterClasses is null)
            {
                return;
            }

            string? before = player.WatchedAttributes.GetString("characterClass");
            BeforeApplyTraits(player, ___api, ___characterClasses);
            string? current = player.WatchedAttributes.GetString("characterClass");
            // Vanilla keeps saved trait stats for returning players, so rebuild ours using the current class definitions.
            if (current is not null && (before != current || current.StartsWith("cobbs-", StringComparison.Ordinal)) &&
                ___characterClasses.Exists(characterClass => characterClass.Code == current))
            {
                AccessTools.Method(typeof(CharacterSystem), "applyTraitAttributes")?.Invoke(__instance, [player]);
            }
        }

        internal static void BeforeClassSelectionPreview(GuiDialogCreateCharacter __instance, ICoreClientAPI ___capi, CharacterSystem ___modSys)
        {
            if (!_allowsClassSelection(__instance) || ___capi.World.Player?.Entity is not { } player || ___modSys.characterClasses.Count == 0)
            {
                return;
            }

            string? current = player.WatchedAttributes.GetString("characterClass");
            if (current is null || ___modSys.characterClasses.Exists(characterClass => characterClass.Code == current))
            {
                return;
            }

            string target = ClassRosterPolicy.MigrationTarget(current,
                ___modSys.characterClasses.Select(characterClass => characterClass.Code), Mappings.GetOrCreateValue(___capi))
                ?? ___modSys.characterClasses[0].Code;
            player.WatchedAttributes.SetString("characterClass", target);
            ___capi.Logger.Notification($"CobbsClasses: previewing {target} because class {current} is unavailable.");
        }

        // USE THE ACTUAL LOADER, do not mess with class ids!
        internal static void BeforeApplyTraits(EntityPlayer __0, ICoreAPI ___api, List<CharacterClass> ___characterClasses)
        {
            if (___api.Side != EnumAppSide.Server || __0 is null || ___characterClasses is null)
            {
                return;
            }

            string? current = __0.WatchedAttributes.GetString("characterClass");
            string? target = ClassRosterPolicy.MigrationTarget(current,
                ___characterClasses.Select(characterClass => characterClass.Code), Mappings.GetOrCreateValue(___api));
            if (target is null)
            {
                return;
            }

            // Let vanilla applyTraitAttributes remove and rebuild the native trait source, do not call setCharacterClass with starting gear
            __0.WatchedAttributes.SetString("characterClass", target);
            __0.WatchedAttributes.MarkPathDirty("characterClass");
            ___api.Logger.Notification($"CobbsClasses migrated unavailable class {current} to {target} for player {__0.PlayerUID}.");
        }
    }

}
