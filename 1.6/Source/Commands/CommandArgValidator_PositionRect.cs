using System;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using Verse;

namespace TwitchPlaysRimWorld.Commands
{
    public class CommandArgValidator_PositionRect : CommandArgValidator_PositionRange
    {
        public CommandArgValidator_PositionRect(Func<string> argGetter, bool allowFogged = false, bool allowOutOfBounds = false, bool allowNoBuildEdgeArea = false) : base(argGetter, allowFogged, allowOutOfBounds, allowNoBuildEdgeArea)
        {
        }

        protected override AcceptanceReport ValidateArgumentSub(string arg, out IntVec3[] position)
        {
            position = Array.Empty<IntVec3>();
            if (!Regex.IsMatch(arg, "^(\\d+(\\-\\d+)?,\\d+(\\-\\d+)?)|all$"))
            {
                return "Position must be specified in the format x,z or x1-x2,z or x,z1-z2 or x1-x2,z1-z2. For example: 105-110,77-79";
            }
            if (arg.EqualsIgnoreCase("all"))
            {
                position = Find.CurrentMap.AllCells.ToArray();
            }
            else
            {
                string[] argParts = arg.Split(',');
                string[] xParts = argParts[0].Split('-');
                string[] zParts = argParts[1].Split('-');
                if (xParts.Length > 1 && zParts.Length > 1)
                {
                    int x1 = int.Parse(xParts[0]);
                    int x2 = int.Parse(xParts[1]);
                    int z1 = int.Parse(zParts[0]);
                    int z2 = int.Parse(zParts[1]);
                    position = Enumerable.Range(Mathf.Min(x1, x2), Mathf.Abs(x2 - x1) + 1).SelectMany(i => Enumerable.Range(Mathf.Min(z1, z2), Mathf.Abs(z2 - z1) + 1).Select(j => new IntVec3(i, 0, j))).ToArray();
                }
                else if (xParts.Length > 1)
                {
                    int x1 = int.Parse(xParts[0]);
                    int x2 = int.Parse(xParts[1]);
                    position = Enumerable.Range(Mathf.Min(x1, x2), Mathf.Abs(x2 - x1) + 1).Select(i => new IntVec3(i, 0, int.Parse(zParts[0]))).ToArray();
                }
                else if (zParts.Length > 1)
                {
                    int z1 = int.Parse(zParts[0]);
                    int z2 = int.Parse(zParts[1]);
                    position = Enumerable.Range(Mathf.Min(z1, z2), Mathf.Abs(z2 - z1) + 1).Select(i => new IntVec3(int.Parse(xParts[0]), 0, i)).ToArray();
                }
                else
                {
                    position = new[] { new IntVec3(int.Parse(xParts[0]), 0, int.Parse(zParts[0])) };
                }
            }
            return true;
        }
    }
}
