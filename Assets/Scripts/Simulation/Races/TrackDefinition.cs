using System;
using System.Collections.Generic;
using System.Linq;

namespace Simulation.Races
{
    public enum TrackSegmentType
    {
        Straight,
        Curve
    }

    public struct TrackSegment
    {
        public TrackSegmentType trackSegmentType { get; }
        public float length { get; }

        public TrackSegment(TrackSegmentType trackSegmentType, float length)
        {
            this.trackSegmentType = trackSegmentType;
            this.length = length;
        }
    }

    public class TrackDefinition
    {
        private readonly List<TrackSegment> _segments;
        private readonly float _trackLength;

        public TrackDefinition(List<TrackSegment> segments)
        {
            _segments = segments;

            _trackLength = _segments.Select(segment => segment.length).Sum();
        }

        public TrackSegmentType GetTrackSegmentType(float position)
        {
            while (position >= _trackLength)
            {
                position -= _trackLength;
            }

            var currentPosition = 0f;

            foreach (var segment in _segments)
            {
                currentPosition += segment.length;

                if (position < currentPosition)
                {
                    return segment.trackSegmentType;
                }
            }

            throw new Exception("Unable to determine track type");
        }

        public float GetTrackLength()
        {
            return _trackLength;
        }
    }
}