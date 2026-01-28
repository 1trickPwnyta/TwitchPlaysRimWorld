using Verse;

namespace TwitchPlaysRimWorld.Commands
{
    public class CommandValidator_Any : CommandValidator
    {
        public CommandValidator_Any(string message, params ICommandValidator[] validators) : base(() => ValidateAny(validators, message))
        {
        }

        private static AcceptanceReport ValidateAny(ICommandValidator[] validators, string message)
        {
            AcceptanceReport report = AcceptanceReport.WasRejected;
            foreach (ICommandValidator validator in validators)
            {
                report = validator.Validate();
                if (report.Accepted)
                {
                    return report;
                }
            }
            return message ?? report;
        }
    }
}
