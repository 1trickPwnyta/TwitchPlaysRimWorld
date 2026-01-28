using System;
using System.Collections.Generic;
using Verse;

namespace TwitchPlaysRimWorld.Commands
{
    public class CommandValidator_Conditional : CommandValidator
    {
        public CommandValidator_Conditional(Func<bool> condition, Func<IEnumerable<ICommandValidator>> validators, Func<IEnumerable<ICommandValidator>> ifFalseValidators = null) : base(() => ValidateConditional(condition, validators, ifFalseValidators))
        {
        }

        private static AcceptanceReport ValidateConditional(Func<bool> condition, Func<IEnumerable<ICommandValidator>> validators, Func<IEnumerable<ICommandValidator>> ifFalseValidators)
        {
            if (condition())
            {
                foreach (ICommandValidator validator in validators())
                {
                    AcceptanceReport report = validator.Validate();
                    if (!report.Accepted)
                    {
                        return report;
                    }
                }
            }
            else if (ifFalseValidators != null)
            {
                foreach (ICommandValidator validator in ifFalseValidators())
                {
                    AcceptanceReport report = validator.Validate();
                    if (!report.Accepted)
                    {
                        return report;
                    }
                }
            }
            return true;
        }
    }
}
