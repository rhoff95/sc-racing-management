using System.Collections.Generic;
using Simulation.Vehicles;

namespace Simulation.Races
{
    public class Race
    {
        private readonly TrackDefinition _trackDefinition;
        public List<VehicleState> vehicles { get; }

        private float _time;

        public Race(TrackDefinition trackDefinition, List<VehicleState> vehicles)
        {
            _trackDefinition = trackDefinition;
            this.vehicles = vehicles;
        }

        public void AdvanceRace(float deltaTime)
        {
            vehicles.ForEach(vehicleState =>
            {
                var position = vehicleState.position;

                var trackSegmentType = TrackSegmentType.Straight; // _trackDefinition.GetTrackSegmentType(position);

                vehicleState.position = position + deltaTime * vehicleState.GetSpeed(trackSegmentType, _time);

                vehicleState.position %= 1f;
            });

            _time += 1f;
        }
    }
}