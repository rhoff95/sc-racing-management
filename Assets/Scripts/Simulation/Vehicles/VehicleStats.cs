using UnityEngine;

namespace Simulation.Vehicles
{
    [CreateAssetMenu(fileName = "Vehicle Stats")]
    public class VehicleStats : ScriptableObject
    {
        public float straightSpeed;
        public float curveSpeed;

        public override string ToString()
        {
            return $"VehicleStats{{_straightSpeed={straightSpeed}, _curveSpeed={curveSpeed}}}";
        }
    }
}