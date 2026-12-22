using System;
using System.Collections.Generic;
using System.Linq;

namespace Races
{
    public enum TrackSegmentType
    {
        Straight,
        Curve
    }

    public struct TrackSegment
    {
        public TrackSegmentType _trackSegmentType { get; }
        public float _length { get; }

        public TrackSegment(TrackSegmentType trackSegmentType, float length)
        {
            _trackSegmentType = trackSegmentType;
            _length = length;
        }
    }

    public class Track
    {
        private readonly List<TrackSegment> _segments;
        private readonly float _trackLength;
    
        public Track(List<TrackSegment> segments)
        {
            _segments = segments;

            _trackLength = _segments.Select(segment => segment._length).Sum();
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
                currentPosition += segment._length;
            
                if (position < currentPosition)
                {
                    return segment._trackSegmentType;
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