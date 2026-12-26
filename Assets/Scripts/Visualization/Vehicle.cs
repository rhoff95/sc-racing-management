using Simulation.Vehicles;
using UnityEngine;

namespace Visualization
{
    public class Vehicle : MonoBehaviour
    {
        public VehicleStats vehicleStats;
        public BoostDrive boostDrive;

        public VehicleState vehicleState { get; private set; }

        private Track _track;

        private void Awake()
        {
            _track = FindAnyObjectByType<Track>();

            vehicleState = new VehicleState(vehicleStats, boostDrive);
        }

        private void Update()
        {
            var positionOnTrack = _track.GetPositionOnTrack(vehicleState.position);
            transform.position = positionOnTrack;
        }
    }
}