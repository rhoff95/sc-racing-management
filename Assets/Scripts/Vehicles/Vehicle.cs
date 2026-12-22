using System;

namespace Vehicles
{
    public class Vehicle
    {
        public Guid Id { get; } = Guid.NewGuid();
        private readonly float _speed;
    
        public Vehicle(float speed)
        {
            _speed = speed;
        }

        public float GetSpeed()
        {
            return _speed;
        }
        
        public override string ToString()
        {
            return $"Vehicle{{Id={Id}, speed={_speed}}}";
        }
    }
}
