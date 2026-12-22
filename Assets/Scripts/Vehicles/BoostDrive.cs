using UnityEngine;

namespace Vehicles
{
    public class BoostDrive
    {
        private readonly float _lifespan;
        private readonly AnimationCurve _performanceCurve;

        public BoostDrive(AnimationCurve performanceCurve, float lifespan)
        {
            this._performanceCurve = performanceCurve;
            this._performanceCurve.preWrapMode = WrapMode.Default;
            this._performanceCurve.postWrapMode = WrapMode.ClampForever;

            _lifespan = lifespan;
        }

        public float GetPerformance(float time)
        {
            if (time >= _lifespan)
            {
                return 0f;
            }
            
            return _performanceCurve.Evaluate(time);
        }
    }
}
