using System;
using Verse;

namespace TwitchPlaysRimWorld.Commands
{
    public class CommandValidator : ICommandValidator
    {
        private readonly Func<AcceptanceReport> validator;

        public bool Accepted { get; private set; }

        public CommandValidator(Func<AcceptanceReport> validator)
        {
            this.validator = validator;
        }

        public AcceptanceReport Validate()
        {
            AcceptanceReport report = validator();
            if (report.Accepted)
            {
                Accepted = true;
            }
            return report;
        }
    }
}
