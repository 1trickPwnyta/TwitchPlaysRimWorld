using System;
using System.Collections.Generic;
using System.Linq;
using Verse;

namespace TwitchPlaysRimWorld.Commands
{
    public class TwitchCommand
    {
        public string sender;
        public string command;
        public List<string> arguments;

        public void Execute()
        {
            Type t = typeof(CommandWorker).AllLeafSubclasses().FirstOrDefault(c => c.Name.EndsWith("_" + command.ToLower().CapitalizeFirst()));
            if (t != null)
            {
                CommandWorker w = Activator.CreateInstance(t) as CommandWorker;
                try
                {
                    AcceptanceReport report = w.Validate(arguments);
                    if (report.Accepted)
                    {
                        w.Start();
                    }
                    else
                    {
                        GameComponent_TwitchPlaysRimWorld.QueueMessage(new Message(sender, report.Reason));
                    }
                }
                catch (Exception e)
                {
                    Log.Error(e);
                }
            }
            else
            {
                Log.Error("No worker type found for command " + command);
            }
        }
    }
}
