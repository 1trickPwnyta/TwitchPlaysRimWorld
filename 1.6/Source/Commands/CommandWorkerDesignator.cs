using System.Collections.Generic;
using Verse;
using Verse.Sound;

namespace TwitchPlaysRimWorld.Commands
{
    public abstract class CommandWorkerDesignator : CommandWorker
    {
        private CommandArgValidator_PositionRect position;

        protected virtual string ArgCountFailMessage => "Must specify the position to designate. For example: " + Command + " 55,120";

        protected virtual bool AllowFogged => false;

        protected virtual bool AllowNoBuildEdgeArea => true;

        protected abstract SoundDef SuccessSound { get; }

        protected abstract void DoDesignate(IEnumerable<IntVec3> cells);

        protected override IEnumerable<ICommandValidator> GetValidators(List<string> args)
        {
            CommandValidator_Args validArgs = new CommandValidator_Args(args, 1, ArgCountFailMessage);
            position = new CommandArgValidator_PositionRect(validArgs.GetArg(0), allowFogged: AllowFogged, allowNoBuildEdgeArea: AllowNoBuildEdgeArea);
            yield return validArgs;
            yield return position;
            foreach (ICommandValidator validator in GetValidatorsSub(args))
            {
                yield return validator;
            }
        }

        protected virtual IEnumerable<ICommandValidator> GetValidatorsSub(List<string> args)
        {
            yield break;
        }

        public override sealed void Start()
        {
            DoDesignate(position.Position);
            SuccessSound.PlayOneShotOnCamera();
        }
    }
}
