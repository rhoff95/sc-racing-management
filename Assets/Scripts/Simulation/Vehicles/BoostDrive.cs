using UnityEngine;

namespace Simulation.Vehicles
{
    [CreateAssetMenu(fileName = "Boost Drive")]
    public class BoostDrive : ScriptableObject
    {
        public float lifespan;
        public AnimationCurve performanceCurve;

        // private void OnEnable()
        // {
        //     performanceCurve.preWrapMode = WrapMode.Default;
        //     performanceCurve.postWrapMode = WrapMode.ClampForever;
        // }

        public float GetPerformance(float time)
        {
            if (time >= lifespan) return 0f;

            return performanceCurve.Evaluate(time);
        }

        public override string ToString()
        {
            return $"BoostDrive{{lifespan={lifespan}, boostDrive='?'}}";
        }
    }
}