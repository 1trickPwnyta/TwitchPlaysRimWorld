using System;
using System.Text.RegularExpressions;
using Verse;

namespace TwitchPlaysRimWorld.Commands
{
    public class CommandArgValidator_PositionCell : CommandArgValidator_Position
    {
        public IntVec3 Position { get; private set; }

        public CommandArgValidator_PositionCell(Func<string> argGetter, bool allowFogged = false, bool allowOutOfBounds = false, bool allowNoBuildEdgeArea = false) : base(argGetter, allowFogged, allowOutOfBounds, allowNoBuildEdgeArea)
        {
        }

        protected override AcceptanceReport ValidateArgument(string arg)
        {
            if (!Regex.IsMatch(arg, "^\\d+,\\d+$"))
            {
                return "Position must be specified in the format x,z. For example: 105,77";
            }
            string[] argParts = arg.Split(',');
            Position = new IntVec3(int.Parse(argParts[0]), 0, int.Parse(argParts[1]));
            if (!allowFogged && Position.Fogged(Find.CurrentMap))
            {
                return "Position " + arg + " is shrouded in mystery.";
            }
            if (!allowOutOfBounds && !Position.InBounds(Find.CurrentMap))
            {
                return "Position " + arg + " is out of bounds. Current map size: " + Find.CurrentMap.Size.ToVector2();
            }
            if (!allowNoBuildEdgeArea && Position.InNoBuildEdgeArea(Find.CurrentMap))
            {
                return "Position " + arg + " is too close to the map edge. Current map size: " + Find.CurrentMap.Size.ToVector2();
            }
            return true;
        }
    }
}
