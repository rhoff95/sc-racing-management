using System.Collections.Generic;
using System.Linq;
using Simulation.Races;
using UnityEngine;

namespace Visualization
{
    public class RaceManager : MonoBehaviour
    {
        public Track track;
        public List<Vehicle> vehicles;
        [Range(0f, 1f)] public float raceSpeed = 1f;

        private Race _race;

        private void Start()
        {
            _race = new Race(
                track.TrackDefinition,
                vehicles.Select(v => v.vehicleState).ToList());
        }

        private void Update()
        {
            _race.AdvanceRace(Time.deltaTime * raceSpeed);
        }
    }
}