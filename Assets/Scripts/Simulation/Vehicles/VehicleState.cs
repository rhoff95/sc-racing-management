using Simulation.Races;

namespace Simulation.Vehicles
{
    public class VehicleState
    {
        public float position { get; set; }

        private VehicleStats vehicleStats { get; }
        private BoostDrive boostDrive { get; }


        public VehicleState(VehicleStats vehicleStats, BoostDrive boostDrive)
        {
            this.vehicleStats = vehicleStats;
            this.boostDrive = boostDrive;
            position = 0f;
        }

        public float GetSpeed(TrackSegmentType trackSegmentType, float time)
        {
            var surfaceSpeed = trackSegmentType == TrackSegmentType.Straight
                ? vehicleStats.straightSpeed
                : vehicleStats.curveSpeed;

            return surfaceSpeed + boostDrive.GetPerformance(time);
        }

        public override string ToString()
        {
            return $"VehicleState{{vehicleStats={vehicleStats}, boostDrive={boostDrive}, position={position}}}";
        }
    }
}