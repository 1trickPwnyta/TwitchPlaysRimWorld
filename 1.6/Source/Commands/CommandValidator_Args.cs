using System;
using System.Collections.Generic;
using Verse;

namespace TwitchPlaysRimWorld.Commands
{
    public class CommandValidator_Args : CommandValidator
    {
        private readonly List<string> args;

        public CommandValidator_Args(List<string> args, int minimum, string message) : base(() => args.Count < minimum ? message : AcceptanceReport.WasAccepted)
        {
            this.args = args;
        }

        public Func<string> GetArg(int index) => () => args[index];
    }
}
