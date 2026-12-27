using System;

namespace TowerWar.Core
{
    /// <summary>
    /// Decides when a fired shot is over: either nothing has moved for a continuous
    /// rest period, or the time limit has been reached.
    /// </summary>
    public sealed class ShotSettlement
    {
        private readonly float _requiredRestTime;
        private readonly float _timeLimit;
        private float _restTime;
        private float _elapsedTime;

        public bool IsComplete { get; private set; }
        public bool TimedOut { get; private set; }

        public ShotSettlement(float requiredRestTime, float timeLimit)
        {
            if (requiredRestTime < 0f)
                throw new ArgumentOutOfRangeException(nameof(requiredRestTime));
            if (timeLimit <= 0f)
                throw new ArgumentOutOfRangeException(nameof(timeLimit));

            _requiredRestTime = requiredRestTime;
            _timeLimit = timeLimit;
        }

        /// <summary>Advances the clock and returns true once the turn may end.</summary>
        public bool Advance(float deltaTime, bool anythingMoving)
        {
            if (IsComplete)
                return true;

            _elapsedTime += deltaTime;
            _restTime = anythingMoving ? 0f : _restTime + deltaTime;

            if (!anythingMoving && _restTime >= _requiredRestTime)
                IsComplete = true;
            else if (_elapsedTime >= _timeLimit)
                IsComplete = TimedOut = true;

            return IsComplete;
        }
    }
}
