using System.Text.RegularExpressions;

namespace TowerWar.Core
{
    /// <summary>
    /// Texts and values shown by the in-game HUD and the result screen.
    /// Kept free of scene objects so that the wording can be tested in edit mode.
    /// </summary>
    public static class MatchTexts
    {
        private static readonly Regex InstanceSuffix = new(@"\s*(\(Clone\)|\(\d+\))\s*$");
        private static readonly Regex VariantSuffix = new(@"-\d+$");

        public static string PlayerName(int playerIndex, MatchMode mode)
        {
            return IsComputer(playerIndex, mode) ? "Computer" : $"Player {playerIndex + 1}";
        }

        public static bool IsComputer(int playerIndex, MatchMode mode)
        {
            return mode == MatchMode.HumanVsComputer && playerIndex == 1;
        }

        public static string Turn(int playerIndex, MatchMode mode)
        {
            return $"{PlayerName(playerIndex, mode)}'s turn";
        }

        public static string Phase(MatchPhase phase, bool isComputer, bool isCharging)
        {
            switch (phase)
            {
                case MatchPhase.SelectingBlock:
                    return isComputer ? "Choosing a piece..." : "Choose a piece";
                case MatchPhase.Aiming when isComputer:
                    return "Aiming...";
                case MatchPhase.Aiming:
                    return isCharging ? "Charging - release to fire" : "Aim, then hold to charge";
                case MatchPhase.ProjectileInFlight:
                    return "Shot in flight";
                case MatchPhase.Finished:
                    return "Match over";
                default:
                    return string.Empty;
            }
        }

        /// <summary>
        /// Converts a world rotation into the elevation towards the opponent:
        /// 0 is horizontal for both players, positive is upwards.
        /// </summary>
        public static int Elevation(float rotationDegrees, int playerIndex)
        {
            var elevation = playerIndex == 0 ? rotationDegrees : 180f - rotationDegrees;
            var rounded = (int)System.Math.Round(elevation) % 360;

            if (rounded > 180)
                rounded -= 360;
            else if (rounded <= -180)
                rounded += 360;

            return rounded;
        }

        public static string Aim(float rotationDegrees, int playerIndex, float charge)
        {
            var percent = (int)System.Math.Round(charge * 100f);
            return $"Angle {Elevation(rotationDegrees, playerIndex)}°   Power {percent}%";
        }

        /// <summary>Turns the object name of a tower piece into a readable label.</summary>
        public static string Piece(string objectName)
        {
            if (string.IsNullOrEmpty(objectName))
                return string.Empty;

            var name = objectName;
            while (InstanceSuffix.IsMatch(name))
                name = InstanceSuffix.Replace(name, string.Empty);

            name = VariantSuffix.Replace(name.Trim(), string.Empty);
            return name
                .Replace("BlockWood", "Wood block")
                .Replace("BlockStone", "Stone block")
                .Replace("WoodBeam", "Wood beam");
        }

        public static string Winner(int winnerIndex, MatchMode mode)
        {
            return $"{PlayerName(winnerIndex, mode)} wins!";
        }

        public static string Loser(int winnerIndex, MatchMode mode)
        {
            return $"{PlayerName(winnerIndex == 0 ? 1 : 0, mode)} loses";
        }
    }
}
