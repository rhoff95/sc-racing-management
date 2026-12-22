using System;

namespace Vehicles
{
    public class Vehicle
    {
        public Guid id { get; } = Guid.NewGuid();
        
        private readonly float _speed;
        private readonly BoostDrive _boostDrive;
    
        public Vehicle(float speed, BoostDrive boostDrive)
        {
            _speed = speed;
            _boostDrive = boostDrive;
        }

        public float GetSpeed(float time)
        {
            return _speed + _boostDrive.GetPerformance(time);
        }
        
        public override string ToString()
        {
            return $"Vehicle{{Id={id}, speed={_speed}}}";
        }
    }
}
