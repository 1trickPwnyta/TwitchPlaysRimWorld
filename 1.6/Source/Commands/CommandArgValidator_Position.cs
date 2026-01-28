using System;

namespace TwitchPlaysRimWorld.Commands
{
    public abstract class CommandArgValidator_Position : CommandArgValidator
    {
        protected readonly bool allowFogged;
        protected readonly bool allowOutOfBounds;
        protected readonly bool allowNoBuildEdgeArea;

        public CommandArgValidator_Position(Func<string> argGetter, bool allowFogged = false, bool allowOutOfBounds = false, bool allowNoBuildEdgeArea = false) : base(argGetter)
        {
            this.allowFogged = allowFogged;
            this.allowOutOfBounds = allowOutOfBounds;
            this.allowNoBuildEdgeArea = allowNoBuildEdgeArea;
        }
    }
}
