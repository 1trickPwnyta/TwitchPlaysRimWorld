using RimWorld;
using System.Collections.Generic;
using Verse;

namespace TwitchPlaysRimWorld.Commands
{
    public abstract class CommandWorkerDesignator_AllowForbid : CommandWorkerDesignator
    {
        protected abstract bool Forbid { get; }

        protected override void DoDesignate(IEnumerable<IntVec3> cells)
        {
            foreach (IntVec3 cell in cells)
            {
                foreach (Thing thing in cell.GetThingList(Find.CurrentMap))
                {
                    if (thing.HasComp<CompForbiddable>())
                    {
                        thing.SetForbidden(Forbid);
                    }
                }
            }
        }
    }

    public class CommandWorkerDesignator_Allow : CommandWorkerDesignator_AllowForbid
    {
        protected override bool Forbid => false;

        protected override SoundDef SuccessSound => SoundDefOf.Checkbox_TurnedOn;
    }

    public class CommandWorkerDesignator_Forbid : CommandWorkerDesignator_AllowForbid
    {
        protected override bool Forbid => true;

        protected override SoundDef SuccessSound => SoundDefOf.Checkbox_TurnedOff;
    }
}
