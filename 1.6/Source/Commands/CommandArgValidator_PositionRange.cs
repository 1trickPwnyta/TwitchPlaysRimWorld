using System;
using System.Linq;
using Verse;

namespace TwitchPlaysRimWorld.Commands
{
    public abstract class CommandArgValidator_PositionRange : CommandArgValidator_Position
    {
        public IntVec3[] Position { get; private set; }

        public CommandArgValidator_PositionRange(Func<string> argGetter, bool allowFogged = false, bool allowOutOfBounds = false, bool allowNoBuildEdgeArea = false) : base(argGetter, allowFogged, allowOutOfBounds, allowNoBuildEdgeArea)
        {
        }

        protected abstract AcceptanceReport ValidateArgumentSub(string arg, out IntVec3[] position);

        protected override AcceptanceReport ValidateArgument(string arg)
        {
            AcceptanceReport report = ValidateArgumentSub(arg, out IntVec3[] position);
            if (!report.Accepted)
            {
                return report;
            }
            Position = position;
            if (!allowFogged)
            {
                Position = Position.Where(p => !p.Fogged(Find.CurrentMap)).ToArray();
                if (Position.NullOrEmpty())
                {
                    return "Position " + arg + " is shrouded in mystery.";
                }
            }
            if (!allowOutOfBounds)
            {
                Position = Position.Where(p => p.InBounds(Find.CurrentMap)).ToArray();
                if (Position.NullOrEmpty())
                {
                    return "Position " + arg + " is out of bounds. Current map size: " + Find.CurrentMap.Size.ToVector2();
                }
            }
            if (!allowNoBuildEdgeArea)
            {
                Position = Position.Where(p => !p.InNoBuildEdgeArea(Find.CurrentMap)).ToArray();
                if (Position.NullOrEmpty())
                {
                    return "Position " + arg + " is too close to the map edge. Current map size: " + Find.CurrentMap.Size.ToVector2();
                }
            }
            return true;
        }
    }
}
