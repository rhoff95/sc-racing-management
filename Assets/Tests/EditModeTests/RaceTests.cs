using System.Collections.Generic;
using NUnit.Framework;
using Simulation.Races;
using Simulation.Vehicles;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;

namespace Tests.EditModeTests
{
    public class RaceTests
    {
        private GameObject _testObject;
        private Track _track;
        private SplineContainer _splineContainer;

        private BoostDrive _boostDriveZero;
        private BoostDrive _boostDriveOne;
        private BoostDrive _boostDriveTwo;

        private VehicleStats _vehicleStatsZero;
        private VehicleStats _vehicleStatsOne;
        private VehicleStats _vehicleStatsTwo;
        private VehicleStats _vehicleStatsOneThree;
        private VehicleStats _vehicleStatsTwoFour;
        private VehicleStats _vehicleStatsNineOne;
        private VehicleStats _vehicleStatsOneNine;

        [SetUp]
        public void SetUp()
        {
            _testObject = new GameObject("TestPlayer");
            _track = _testObject.AddComponent<Track>();
            _splineContainer = _testObject.AddComponent<SplineContainer>();
            _track.splineContainer = _splineContainer;

            // Boost drives
            _boostDriveZero = ScriptableObject.CreateInstance<BoostDrive>();
            _boostDriveZero.performanceCurve = AnimationCurve.Linear(0f, 0f, 1f, 0f);
            _boostDriveZero.lifespan = 1f;

            _boostDriveOne = ScriptableObject.CreateInstance<BoostDrive>();
            _boostDriveOne.performanceCurve = AnimationCurve.Linear(0f, 1f, 1f, 1f);
            _boostDriveOne.lifespan = 1f;

            _boostDriveTwo = ScriptableObject.CreateInstance<BoostDrive>();
            _boostDriveTwo.performanceCurve = AnimationCurve.Linear(0f, 2f, 1f, 2f);
            _boostDriveTwo.lifespan = 1f;

            // Vehicle stats
            _vehicleStatsZero = ScriptableObject.CreateInstance<VehicleStats>();
            _vehicleStatsZero.straightSpeed = 0f;
            _vehicleStatsZero.curveSpeed = 0f;

            _vehicleStatsOne = ScriptableObject.CreateInstance<VehicleStats>();
            _vehicleStatsOne.straightSpeed = 1f;
            _vehicleStatsOne.curveSpeed = 1f;

            _vehicleStatsTwo = ScriptableObject.CreateInstance<VehicleStats>();
            _vehicleStatsTwo.straightSpeed = 2f;
            _vehicleStatsTwo.curveSpeed = 2f;

            _vehicleStatsOneThree = ScriptableObject.CreateInstance<VehicleStats>();
            _vehicleStatsOneThree.straightSpeed = 1f;
            _vehicleStatsOneThree.curveSpeed = 3f;

            _vehicleStatsTwoFour = ScriptableObject.CreateInstance<VehicleStats>();
            _vehicleStatsTwoFour.straightSpeed = 2f;
            _vehicleStatsTwoFour.curveSpeed = 4f;

            _vehicleStatsNineOne = ScriptableObject.CreateInstance<VehicleStats>();
            _vehicleStatsNineOne.straightSpeed = 2f;
            _vehicleStatsNineOne.curveSpeed = 1f;

            _vehicleStatsOneNine = ScriptableObject.CreateInstance<VehicleStats>();
            _vehicleStatsOneNine.straightSpeed = 1f;
            _vehicleStatsOneNine.curveSpeed = 2f;
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_testObject);

            Object.DestroyImmediate(_vehicleStatsOneNine);
            Object.DestroyImmediate(_vehicleStatsNineOne);
            Object.DestroyImmediate(_vehicleStatsTwoFour);
            Object.DestroyImmediate(_vehicleStatsOneThree);
            Object.DestroyImmediate(_boostDriveTwo);
            Object.DestroyImmediate(_vehicleStatsOne);
            Object.DestroyImmediate(_vehicleStatsZero);

            Object.DestroyImmediate(_boostDriveTwo);
            Object.DestroyImmediate(_boostDriveOne);
            Object.DestroyImmediate(_boostDriveZero);
        }

        private void CreateStraightTrack()
        {
            var spline = _splineContainer.Spline;

            // Create two knots spaced 1 unit apart
            var startKnot = new BezierKnot(new float3(0f, 0f, 0f));
            var endKnot = new BezierKnot(new float3(0f, 0f, 1f));

            // Add knots with Linear tangent mode so there is no curve
            spline.Add(startKnot, TangentMode.Linear);
            spline.Add(endKnot, TangentMode.Linear);
        }

        private const float StraightLength = 2f;
        private const float TurnRadius = 2 / Mathf.PI;
        private const float CircleTangentFactor = 0.55228475f;

        private void CreateOvalTrack()
        {
            var spline = _splineContainer.Spline;
            spline.Clear();
            spline.Closed = true;

            var halfStraight = StraightLength * 0.5f;
            var tangentLen = TurnRadius * CircleTangentFactor;

            // 1. Bottom-Right (Exit of Turn 4 -> Start of Frontstretch)
            // Going counter-clockwise: moving left along the bottom straight
            var bottomRight = new BezierKnot(
                new float3(halfStraight, -TurnRadius, 0f),
                new float3(0f, -tangentLen, 0f), // Tangent In (coming from right turn)
                float3.zero // Tangent Out (straight line left)
            );

            // 2. Bottom-Left (End of Frontstretch -> Entry to Turn 1)
            var bottomLeft = new BezierKnot(
                new float3(-halfStraight, -TurnRadius, 0f),
                float3.zero, // Tangent In (straight line from right)
                new float3(0f, -tangentLen, 0f) // Tangent Out (curving up into left turn)
            );

            // 3. Top-Left (Exit of Turn 2 -> Start of Backstretch)
            var topLeft = new BezierKnot(
                new float3(-halfStraight, TurnRadius, 0f),
                new float3(0f, tangentLen, 0f), // Tangent In (coming from left turn)
                float3.zero // Tangent Out (straight line right)
            );

            // 4. Top-Right (End of Backstretch -> Entry to Turn 3)
            var topRight = new BezierKnot(
                new float3(halfStraight, TurnRadius, 0f),
                float3.zero, // Tangent In (straight line from left)
                new float3(0f, tangentLen, 0f) // Tangent Out (curving down into right turn)
            );

            // Add knots using Broken tangent mode so straight and curved tangents stay independent
            spline.Add(bottomRight, TangentMode.Broken);
            spline.Add(bottomLeft, TangentMode.Broken);
            spline.Add(topLeft, TangentMode.Broken);
            spline.Add(topRight, TangentMode.Broken);
            
            Debug.Log($"Spline: {spline.GetLength()}");
            
        }

        [Test]
        public void AdvanceRace_DifferentVehicleSpeeds_AdvancesVehiclesBasedOnSpeed()
        {
            CreateStraightTrack();

            var vehicleSlow = new VehicleState(_vehicleStatsOne, _boostDriveZero);
            var vehicleFast = new VehicleState(_vehicleStatsTwo, _boostDriveZero);

            var vehicles = new List<VehicleState>
            {
                vehicleSlow, vehicleFast
            };

            var race = new Race(_track, vehicles);

            race.AdvanceRace(0.1f);

            Assert.That(vehicleSlow.position, Is.EqualTo(0.1f));
            Assert.That(vehicleFast.position, Is.EqualTo(0.2f));
        }

        [Test]
        public void AdvanceRace_DifferentBoostDrives_AdvancesVehiclesBasedOnBoostDrive()
        {
            CreateStraightTrack();

            var vehicleSlow = new VehicleState(_vehicleStatsZero, _boostDriveOne);
            var vehicleFast = new VehicleState(_vehicleStatsZero, _boostDriveTwo);

            var race = new Race(_track, new List<VehicleState> { vehicleSlow, vehicleFast });

            race.AdvanceRace(0.1f);

            Assert.That(vehicleSlow.position, Is.EqualTo(0.1f));
            Assert.That(vehicleFast.position, Is.EqualTo(0.2f));
        }

        [Test]
        public void AdvanceRace_DifferentBoostDrives_AdvancesVehiclesBasedOnBoostDriveUntilBroken()
        {
            CreateStraightTrack();

            var boostDriveSlow = ScriptableObject.CreateInstance<BoostDrive>();
            boostDriveSlow.performanceCurve = AnimationCurve.Linear(0f, 1f, 1f, 1f);
            boostDriveSlow.lifespan = 1f;

            var boostDriveFast = ScriptableObject.CreateInstance<BoostDrive>();
            boostDriveFast.performanceCurve = AnimationCurve.Linear(0f, 2f, 1f, 2f);
            boostDriveFast.lifespan = 1f;

            var vehicleSlow = new VehicleState(_vehicleStatsZero, boostDriveSlow);
            var vehicleFast = new VehicleState(_vehicleStatsZero, boostDriveFast);

            var vehicles = new List<VehicleState> { vehicleSlow, vehicleFast };

            var race = new Race(_track, vehicles);

            race.AdvanceRace(0.1f);
            race.AdvanceRace(0.1f);

            Assert.That(vehicleSlow.position, Is.EqualTo(0.1f));
            Assert.That(vehicleFast.position, Is.EqualTo(0.2f));
        }

        [Test]
        public void AdvanceRace_DifferentBoostDrives_AdvancesVehiclesBasedOnTrackSurface()
        {
            CreateStraightTrack();

            var vehicleSlow = new VehicleState(_vehicleStatsOneThree, _boostDriveZero);
            var vehicleFast = new VehicleState(_vehicleStatsTwoFour, _boostDriveZero);

            var race = new Race(_track, new List<VehicleState> { vehicleSlow, vehicleFast });

            race.AdvanceRace(0.1f);

            Assert.That(vehicleSlow.position, Is.EqualTo(0.3f));
            Assert.That(vehicleFast.position, Is.EqualTo(0.4f));
        }

        [Test]
        public void AdvanceRace_DifferentBoostDrives_AdvancesVehiclesBasedOnMultipleTrackSurfaces()
        {
            CreateOvalTrack();

            var vehicleFastStraights = new VehicleState(_vehicleStatsNineOne, _boostDriveZero);
            var vehicleFastCorners = new VehicleState(_vehicleStatsOneNine, _boostDriveZero);

            var race = new Race(_track, new List<VehicleState>
            {
                vehicleFastStraights,
                vehicleFastCorners
            });

            race.AdvanceRace(0.1f);

            Assert.That(vehicleFastStraights.position, Is.EqualTo(0.1f));
            Assert.That(vehicleFastCorners.position, Is.EqualTo(0.2f));

            race.AdvanceRace(0.1f);

            Assert.That(vehicleFastStraights.position, Is.EqualTo(0.3f));
            Assert.That(vehicleFastCorners.position, Is.EqualTo(0.3f));
        }
    }
}