using System.Collections.Generic;
using System.Linq;
using Vehicles;

namespace Races
{
    public class VehicleRaceState
    {
        public Vehicle vehicle { get; }
        public float position { get; set; }

        public VehicleRaceState(Vehicle vehicle)
        {
            this.vehicle = vehicle;
            this.position = 0f;
        }

        public override string ToString()
        {
            return $"RaceState{{vehicle={vehicle}, position={position}}}";
        }
    }

    public class Race
    {
        public List<VehicleRaceState> vehicles { get; }

        private float _time;

        public Race(List<Vehicle> vehicles)
        {
            this.vehicles = vehicles.Select(v => new VehicleRaceState(v)).ToList();
        }

        public void AdvanceRace()
        {
            vehicles.ForEach(vrs =>
            {
                var vehicle = vrs.vehicle;
                var position = vrs.position;
                vrs.position = position + 1f * vehicle.GetSpeed(_time);
            });
            
            _time += 1f;
        }
    }
}