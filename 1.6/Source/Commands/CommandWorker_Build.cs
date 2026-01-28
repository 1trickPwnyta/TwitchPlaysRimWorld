using RimWorld;
using System.Collections.Generic;
using System.Linq;
using Verse;
using Verse.Sound;

namespace TwitchPlaysRimWorld.Commands
{
    public class CommandWorker_Build : CommandWorker
    {
        private CommandArgValidator_PositionCell cell;
        private CommandArgValidator_PositionLine line;
        private CommandArgValidator_Def<BuildableDef> buildableDef;
        private CommandArgValidator_Stuff stuff;

        protected override IEnumerable<ICommandValidator> GetValidators(List<string> args)
        {
            CommandValidator_Args validator = new CommandValidator_Args(args, 2, "Must specify the position for the blueprint and the BuildableDef to build. For example: build 105,77 SleepingSpot");
            buildableDef = new CommandArgValidator_Def<BuildableDef>(validator.GetArg(1));
            stuff = new CommandArgValidator_Stuff(validator.GetArg(2));
            yield return validator;
            yield return buildableDef;
            cell = new CommandArgValidator_PositionCell(validator.GetArg(0));
            line = new CommandArgValidator_PositionLine(validator.GetArg(0));
            yield return new CommandValidator_Conditional
            (
                () => buildableDef.Def is ThingDef def && def.building?.paintable == true, 
                () => new[] { line }, 
                () => new[] { cell }
            );
            yield return new CommandValidator_Conditional
            (
                () => buildableDef.Def.MadeFromStuff, 
                () => new ICommandValidator[]
                {
                    new CommandValidator_Args(args, 3, "Must specify the stuff to build with. For example: build 105,77 Wall WoodLog"),
                    stuff
                }
            );
            yield return new CommandValidator_Conditional
            (
                () => line.Accepted, 
                () => new[] { new CommandValidator_Any(null, line.Position.Select(p => new CommandValidator(() => GenConstruct.CanPlaceBlueprintAt(buildableDef.Def, p, buildableDef.Def.defaultPlacingRot, Find.CurrentMap))).ToArray()) },
                () => new[] { new CommandValidator(() => GenConstruct.CanPlaceBlueprintAt(buildableDef.Def, cell.Position, buildableDef.Def.defaultPlacingRot, Find.CurrentMap)) }
            );
        }

        public override void Start()
        {
            if (line.Accepted)
            {
                foreach (IntVec3 position in line.Position)
                {
                    if (GenConstruct.CanPlaceBlueprintAt(buildableDef.Def, position, buildableDef.Def.defaultPlacingRot, Find.CurrentMap))
                    {
                        PlaceBlueprint(position);
                    }
                }
            }
            else if (cell.Accepted)
            {
                PlaceBlueprint(cell.Position);
            }  
            SoundDefOf.Designate_PlaceBuilding.PlayOneShotOnCamera();
        }

        private void PlaceBlueprint(IntVec3 position)
        {
            if (buildableDef.Def.GetStatValueAbstract(StatDefOf.WorkToBuild, stuff.Def) == 0f)
            {
                Thing thing = ThingMaker.MakeThing(buildableDef.Def as ThingDef, stuff.Def);
                thing.SetFactionDirect(Faction.OfPlayer);
                GenSpawn.Spawn(thing, position, Find.CurrentMap, buildableDef.Def.defaultPlacingRot);
            }
            else
            {
                GenConstruct.PlaceBlueprintForBuild(buildableDef.Def, position, Find.CurrentMap, buildableDef.Def.defaultPlacingRot, Faction.OfPlayer, stuff.Def);
            } 
        }
    }
}
