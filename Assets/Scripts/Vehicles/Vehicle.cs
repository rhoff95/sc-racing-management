using System;
using Races;

namespace Vehicles
{
    public class Vehicle
    {
        public Guid id { get; } = Guid.NewGuid();

        private readonly float _straightSpeed;
        private readonly float _curveSpeed;
        private readonly BoostDrive _boostDrive;

        public Vehicle(float straightSpeed, float curveSpeed, BoostDrive boostDrive)
        {
            _straightSpeed = straightSpeed;
            _curveSpeed = curveSpeed;
            _boostDrive = boostDrive;
        }

        public float GetSpeed(TrackSegmentType trackSegmentType, float time)
        {
            var surfaceSpeed = trackSegmentType == TrackSegmentType.Straight ? _straightSpeed : _curveSpeed;

            return surfaceSpeed + _boostDrive.GetPerformance(time);
        }

        public override string ToString()
        {
            return $"Vehicle{{Id={id}, _straightSpeed={_straightSpeed}, _curveSpeed={_curveSpeed}}}";
        }
    }
}