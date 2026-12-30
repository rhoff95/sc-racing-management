using Simulation.Races;
using UnityEngine;
using UnityEngine.Splines;

namespace Visualization
{
    public class Track : MonoBehaviour
    {
        public SplineContainer splineContainer;
        public TrackDefinition TrackDefinition;

        public Vector3 GetPositionOnTrack(float t)
        {
            // 1. Evaluate local position on the primary spline
            var localPosition = SplineUtility.EvaluatePosition(splineContainer.Spline, t);

            // 2. Convert local position to world space
            return splineContainer.transform.TransformPoint(localPosition);
        }

        public Vector3 GetDirection(float t)
        {
           return splineContainer.EvaluateTangent(t);
        }
    }
}