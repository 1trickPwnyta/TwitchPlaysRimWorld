using System.Collections.Generic;
using System.Linq;
using Verse;

namespace TwitchPlaysRimWorld.Commands
{
    public abstract class CommandWorker
    {
        protected string Command => GetType().Name.Split('_').Last().ToLower();

        protected virtual IEnumerable<ICommandValidator> GetValidators(List<string> args)
        {
            yield break;
        }

        public AcceptanceReport Validate(List<string> args)
        {
            foreach (ICommandValidator validator in GetValidators(args))
            {
                AcceptanceReport report = validator.Validate();
                if (!report.Accepted)
                {
                    return report;
                }
            }
            return true;
        }

        public abstract void Start();
    }
}
