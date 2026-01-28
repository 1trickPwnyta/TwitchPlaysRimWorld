using RimWorld;
using System.Collections.Generic;
using System.Linq;
using Verse;

namespace TwitchPlaysRimWorld.Commands
{
    public class CommandWorkerDesignator_Cancel : CommandWorkerDesignator
    {
        protected override bool AllowFogged => true;

        protected override SoundDef SuccessSound => SoundDefOf.Designate_Cancel;

        protected override void DoDesignate(IEnumerable<IntVec3> cells)
        {
            foreach (IntVec3 cell in cells)
            {
                foreach (Designation designation in Find.CurrentMap.designationManager.AllDesignationsAt(cell).Where(d => d.def != DesignationDefOf.Plan))
                {
                    if (designation.def == DesignationDefOf.MineVein)
                    {
                        Designator_MineVein.RemoveContiguousDesignations(cell, Find.CurrentMap, cell.GetEdifice(Find.CurrentMap).def);
                    }
                    if (designation.def.designateCancelable)
                    {
                        Find.CurrentMap.designationManager.RemoveDesignation(designation);
                    }
                }
            }
        }
    }
}
