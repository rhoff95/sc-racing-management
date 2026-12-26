using Simulation.Races;
using UnityEngine;

namespace Visualization
{
    public class Track : MonoBehaviour
    {
        public LineRenderer lineRenderer;
        public TrackDefinition TrackDefinition;

        public Vector3 GetPositionOnTrack(float t)
        {
            t = Mathf.Clamp01(t);
            var count = lineRenderer.positionCount;

            if (count == 0)
            {
                return Vector3.zero;
            }

            if (count == 1)
            {
                return GetWorldPosition(lineRenderer, 0);
            }

            if (t <= 0f)
            {
                return GetWorldPosition(lineRenderer, 0);
            }

            if (t >= 1f)
            {
                return GetWorldPosition(lineRenderer, count - 1);
            }

            // 1. Store points and calculate total length
            var points = new Vector3[count];
            var cumulativeLengths = new float[count];
            var totalLength = 0f;

            points[0] = GetWorldPosition(lineRenderer, 0);
            cumulativeLengths[0] = 0f;

            for (var i = 1; i < count; i++)
            {
                points[i] = GetWorldPosition(lineRenderer, i);
                totalLength += Vector3.Distance(points[i - 1], points[i]);
                cumulativeLengths[i] = totalLength;
            }

            if (totalLength <= 0f) return points[0];

            // 2. Find the target distance and the segment it belongs to
            var targetDistance = t * totalLength;

            for (var i = 1; i < count; i++)
                if (cumulativeLengths[i] >= targetDistance)
                {
                    var segmentStartDist = cumulativeLengths[i - 1];
                    var segmentLength = cumulativeLengths[i] - segmentStartDist;

                    // Avoid division by zero if two consecutive points overlap
                    if (segmentLength <= 0f) return points[i];

                    // 3. Lerp between the two points of the active segment
                    var localT = (targetDistance - segmentStartDist) / segmentLength;
                    return Vector3.Lerp(points[i - 1], points[i], localT);
                }

            return points[count - 1];
        }

        // Ensures accurate world coordinates even if useWorldSpace is false
        private static Vector3 GetWorldPosition(LineRenderer line, int index)
        {
            var pos = line.GetPosition(index);
            return line.useWorldSpace ? pos : line.transform.TransformPoint(pos);
        }
    }
}