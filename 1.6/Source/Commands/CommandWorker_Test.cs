using RimWorld;
using Verse;

namespace TwitchPlaysRimWorld.Commands
{
    public class CommandWorker_Test : CommandWorker
    {
        public override void Start()
        {
            Messages.Message("Twitch Plays RimWorld test command executed successfully.", MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
