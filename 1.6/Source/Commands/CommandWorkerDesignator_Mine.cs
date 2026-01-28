using RimWorld;
using System.Collections.Generic;
using System.Linq;
using Verse;

namespace TwitchPlaysRimWorld.Commands
{
    public class CommandWorkerDesignator_Mine : CommandWorkerDesignator
    {
        protected override bool AllowFogged => true;

        protected override SoundDef SuccessSound => SoundDefOf.Designate_Mine;

        protected override void DoDesignate(IEnumerable<IntVec3> cells)
        {
            foreach (IntVec3 cell in cells)
            {
                if (cell.Fogged(Find.CurrentMap) || cell.GetThingList(Find.CurrentMap).Any(t => t.def.mineable))
                {
                    if (Find.CurrentMap.designationManager.DesignationAt(cell, DesignationDefOf.Mine) == null)
                    {
                        Find.CurrentMap.designationManager.AddDesignation(new Designation(cell, DesignationDefOf.Mine));
                        Find.CurrentMap.designationManager.TryRemoveDesignation(cell, DesignationDefOf.SmoothWall);
                    }
                }
            }
        }
    }
}
