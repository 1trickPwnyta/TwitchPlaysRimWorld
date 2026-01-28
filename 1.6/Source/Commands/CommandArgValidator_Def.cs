using System;
using Verse;

namespace TwitchPlaysRimWorld.Commands
{
    public class CommandArgValidator_Def<T> : CommandArgValidator where T : Def
    {
        public T Def { get; private set; }

        public CommandArgValidator_Def(Func<string> argGetter) : base(argGetter)
        {
        }

        protected override AcceptanceReport ValidateArgument(string arg)
        {
            Def = DefDatabase<T>.GetNamedSilentFail(arg);
            if (Def == null)
            {
                return "No " + typeof(T).Name + " by the name of " + arg;
            }
            return true;
        }
    }
}
