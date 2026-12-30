using System.Collections.Generic;
using Simulation.Vehicles;

namespace Simulation.Races
{
    public class Race
    {
        private readonly Track _track;
        private readonly List<VehicleState> _vehicles;

        private float _time;

        public Race(
            Track track,
            List<VehicleState> vehicles)
        {
            _track = track;
            _vehicles = vehicles;
        }

        public void AdvanceRace(float deltaTime)
        {
            _vehicles.ForEach(vehicleState =>
            {
                var position = vehicleState.position;

                var trackStraightValue = _track.GetTrackStraightValue(position);
                var speed = vehicleState.GetSpeed(trackStraightValue, _time);

                vehicleState.position = position + deltaTime * speed;
                vehicleState.position %= 1f;
            });

            _time += 1f;
        }
    }
}