using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;

namespace Simulation.Races
{
    public class Track : MonoBehaviour
    {
        public SplineContainer splineContainer;

        [Header("Lookahead Settings")]
        [Range(0.01f, 0.2f)]
        public float lookaheadDistance = 0.05f; // Normalized spline distance (5% ahead)

        [Range(0.8f, 0.999f)]
        public float straightThreshold = 0.985f; // Dot product threshold for straights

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

        public float GetTrackStraightValue(float t)
        {
            // 1. Sample current forward direction and upcoming forward direction
            var currentTangent = math.normalize(splineContainer.EvaluateTangent(t));
            var lookaheadT = (t + lookaheadDistance) % 1f;
            var futureTangent = math.normalize(splineContainer.EvaluateTangent(lookaheadT));

            // 2. Compare directions using Dot Product (1 = straight, < 1 = curve)
            var alignment = math.dot(currentTangent, futureTangent);

            if (alignment >= straightThreshold)
            {
                return 1f;
            }
            else
            {
                return 0f;
            }
        }
    }
}