using System;
using Verse;

namespace TwitchPlaysRimWorld.Commands
{
    public class CommandArgValidator_Stuff : CommandArgValidator_Def<ThingDef>
    {
        public CommandArgValidator_Stuff(Func<string> argGetter) : base(argGetter)
        {
        }

        protected override AcceptanceReport ValidateArgument(string arg)
        {
            AcceptanceReport report = base.ValidateArgument(arg);
            if (!report.Accepted)
            {
                return report;
            }
            if (!Def.IsStuff)
            {
                return Def + " is not a valid stuff ThingDef.";
            }
            return true;
        }
    }
}
