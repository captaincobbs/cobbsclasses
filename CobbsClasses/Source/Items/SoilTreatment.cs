using System;
using System.Runtime.CompilerServices;
using System.Text;

using CobbsClasses.Source.API;

using HarmonyLib;

using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.Datastructures;
using Vintagestory.GameContent;

namespace CobbsClasses.Source.Items
{
    public sealed class SoilTreatment : Item
    {
        private const string MulchKey = "cobbsclasses:mulchApplied";
        private const string InsulationKey = "cobbsclasses:insulationApplied";
        private const double TreatmentDays = 4d;
        private static readonly ConditionalWeakTable<BlockEntityFarmland, Treatment> Treatments = [];

        private sealed class Treatment
        {
            public double MulchApplied = double.NegativeInfinity;
            public double InsulationApplied = double.NegativeInfinity;
        }

        public override void OnHeldInteractStart(ItemSlot slot, EntityAgent byEntity, BlockSelection blockSelection, EntitySelection entitySelection, bool firstEvent, ref EnumHandHandling handling)
        {
            ArgumentNullException.ThrowIfNull(slot);
            ArgumentNullException.ThrowIfNull(byEntity);
            if (!firstEvent || blockSelection?.Position is not { } position ||
                byEntity is not EntityPlayer { Player: { } player } ||
                !TraitMath.GetBoolean(byEntity.Stats, TraitAttributes.Crafting.CAN_TREAT_SOIL) ||
                byEntity.World.BlockAccessor.GetBlockEntity(position) is not BlockEntityFarmland farmland)
            {
                return;
            }

            handling = EnumHandHandling.PreventDefault;
            if (byEntity.World.Side != EnumAppSide.Server ||
                !byEntity.World.Claims.TryAccess(player, position, EnumBlockAccessFlags.Use))
            {
                return;
            }

            double now = byEntity.World.Calendar.TotalDays;
            Treatment treatment = Treatments.GetOrCreateValue(farmland);
            bool mulch = Variant["type"] == "mulch";
            double previous = mulch ? treatment.MulchApplied : treatment.InsulationApplied;
            if (IsActive(previous, now))
            {
                return;
            }

            if (player.WorldData.CurrentGameMode != EnumGameMode.Creative && slot.TakeOut(1) is null)
            {
                return;
            }

            if (mulch)
            {
                treatment.MulchApplied = now;
            }
            else
            {
                treatment.InsulationApplied = now;
            }

            slot.MarkDirty();
            farmland.MarkDirty(true);
        }

        internal static bool IsActive(double applied, double now) => now >= applied && now - applied < TreatmentDays;

        [HarmonyPatch(typeof(BlockEntityFarmland), nameof(BlockEntityFarmland.FromTreeAttributes))]
        internal static class LoadPatch
        {
            internal static void Postfix(BlockEntityFarmland __instance, ITreeAttribute __0)
            {
                if (!__0.HasAttribute(MulchKey) && !__0.HasAttribute(InsulationKey) && !Treatments.TryGetValue(__instance, out _))
                {
                    return;
                }

                Treatment treatment = Treatments.GetOrCreateValue(__instance);
                treatment.MulchApplied = __0.GetDouble(MulchKey, double.NegativeInfinity);
                treatment.InsulationApplied = __0.GetDouble(InsulationKey, double.NegativeInfinity);
            }
        }

        [HarmonyPatch(typeof(BlockEntityFarmland), nameof(BlockEntityFarmland.ToTreeAttributes))]
        internal static class SavePatch
        {
            internal static void Postfix(BlockEntityFarmland __instance, ITreeAttribute __0)
            {
                if (Treatments.TryGetValue(__instance, out Treatment? treatment))
                {
                    if (double.IsFinite(treatment.MulchApplied))
                    {
                        __0.SetDouble(MulchKey, treatment.MulchApplied);
                    }

                    if (double.IsFinite(treatment.InsulationApplied))
                    {
                        __0.SetDouble(InsulationKey, treatment.InsulationApplied);
                    }
                }
            }
        }

        [HarmonyPatch(typeof(BlockEntitySoilNutrition), "updateMoistureLevel", typeof(double), typeof(float), typeof(bool), typeof(ClimateCondition))]
        internal static class MoisturePatch
        {
            internal static void Prefix(BlockEntitySoilNutrition __instance, double __0, float ___moistureLevel, out float? __state)
            {
                __state = __instance is BlockEntityFarmland farmland && Treatments.TryGetValue(farmland, out Treatment? treatment)
                    && IsActive(treatment.MulchApplied, __0) ? ___moistureLevel : null;
            }

            internal static void Postfix(float? __state, ref float ___moistureLevel)
            {
                if (__state is float previous && ___moistureLevel < previous)
                {
                    ___moistureLevel += (previous - ___moistureLevel) * 0.25f;
                }
            }
        }

        [HarmonyPatch(typeof(BlockEntityFarmland), "updateCropDamage")]
        internal static class TemperaturePatch
        {
            internal static void Prefix(BlockEntityFarmland __instance, ref ClimateCondition __4)
            {
                if (__4 is not null && Treatments.TryGetValue(__instance, out Treatment? treatment) &&
                    IsActive(treatment.InsulationApplied, __instance.Api.World.Calendar.TotalDays))
                {
                    __4 = new ClimateCondition { Temperature = __4.Temperature + Math.Clamp(15f - __4.Temperature, -3f, 3f) };
                }
            }
        }

        [HarmonyPatch(typeof(BlockEntityFarmland), nameof(BlockEntityFarmland.GetBlockInfo))]
        internal static class InfoPatch
        {
            internal static void Postfix(BlockEntityFarmland __instance, StringBuilder __1)
            {
                if (Treatments.TryGetValue(__instance, out Treatment? treatment))
                {
                    double now = __instance.Api.World.Calendar.TotalDays;
                    if (IsActive(treatment.MulchApplied, now))
                    {
                        __1.AppendLine(Lang.Get("cobbsclasses:soil-mulched"));
                    }

                    if (IsActive(treatment.InsulationApplied, now))
                    {
                        __1.AppendLine(Lang.Get("cobbsclasses:soil-insulated"));
                    }
                }
            }
        }
    }
}
