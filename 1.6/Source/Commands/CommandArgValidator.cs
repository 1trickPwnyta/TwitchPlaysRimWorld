using System;
using Verse;

namespace TwitchPlaysRimWorld.Commands
{
    public abstract class CommandArgValidator : ICommandValidator
    {
        Func<string> argGetter;

        public bool Accepted { get; private set; }

        public CommandArgValidator(Func<string> argGetter)
        {
            this.argGetter = argGetter;
        }

        protected abstract AcceptanceReport ValidateArgument(string arg);

        public AcceptanceReport Validate()
        {
            AcceptanceReport report = ValidateArgument(argGetter());
            if (report.Accepted)
            {
                Accepted = true;
            }
            return report;
        }
    }
}
