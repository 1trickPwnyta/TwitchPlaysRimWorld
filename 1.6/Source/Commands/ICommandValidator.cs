using Verse;

namespace TwitchPlaysRimWorld.Commands
{
    public interface ICommandValidator
    {
        bool Accepted { get; }

        AcceptanceReport Validate();
    }
}
