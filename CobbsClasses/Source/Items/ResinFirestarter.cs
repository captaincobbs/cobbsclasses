using Vintagestory.API.Common;
using Vintagestory.GameContent;

namespace CobbsClasses.Source.Items
{
    public sealed class ResinFirestarter : ItemFirestarter
    {
        private const float IgnitionSpeed = 4f;

        public override bool OnHeldInteractStep(float secondsUsed, ItemSlot slot, EntityAgent byEntity,
            BlockSelection blockSelection, EntitySelection entitySelection)
            => base.OnHeldInteractStep(secondsUsed * IgnitionSpeed, slot, byEntity, blockSelection, entitySelection);

        public override void OnHeldInteractStop(float secondsUsed, ItemSlot slot, EntityAgent byEntity,
            BlockSelection blockSelection, EntitySelection entitySelection)
            => base.OnHeldInteractStop(secondsUsed * IgnitionSpeed, slot, byEntity, blockSelection, entitySelection);
    }
}
