using Simulation.Races;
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
            var position = _track.GetPositionOnTrack(vehicleState.position);

            var tangentOnTrack = _track.GetDirection(vehicleState.position);
            var angle = Mathf.Atan2(tangentOnTrack.y, tangentOnTrack.x) * Mathf.Rad2Deg;
            var rotation = Quaternion.Euler(0f, 0f, angle);

            transform.SetPositionAndRotation(position, rotation);
        }
    }
}