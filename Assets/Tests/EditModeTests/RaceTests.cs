using System.Collections.Generic;
using NUnit.Framework;
using Simulation.Races;
using Simulation.Vehicles;
using UnityEngine;

namespace Tests.EditModeTests
{
    public class RaceTests
    {
        private BoostDrive _boostDriveZero;
        private BoostDrive _boostDriveOne;
        private BoostDrive _boostDriveTwo;

        private VehicleStats _vehicleStatsZero;
        private VehicleStats _vehicleStatsOne;
        private VehicleStats _vehicleStatsTwo;
        private VehicleStats _vehicleStatsOneThree;
        private VehicleStats _vehicleStatsTwoFour;
        private VehicleStats _vehicleStatsTenOne;
        private VehicleStats _vehicleStatsOneTen;
        
        [SetUp]
        public void SetUp()
        {
            // Boost drives
            _boostDriveZero= ScriptableObject.CreateInstance<BoostDrive>();
            _boostDriveZero.performanceCurve = AnimationCurve.Linear(0f, 0f, 1f, 0f);
            _boostDriveZero.lifespan = 1f;
            
            _boostDriveOne= ScriptableObject.CreateInstance<BoostDrive>();
            _boostDriveOne.performanceCurve = AnimationCurve.Linear(0f, 1f, 1f, 1f);
            _boostDriveOne.lifespan = 1f;
            
            _boostDriveTwo= ScriptableObject.CreateInstance<BoostDrive>();
            _boostDriveTwo.performanceCurve = AnimationCurve.Linear(0f, 2f, 1f, 2f);
            _boostDriveTwo.lifespan = 1f;
            
            // Vehicle stats
            _vehicleStatsZero= ScriptableObject.CreateInstance<VehicleStats>();
            _vehicleStatsZero.straightSpeed = 0f;
            _vehicleStatsZero.curveSpeed = 0f;
            
            _vehicleStatsOne= ScriptableObject.CreateInstance<VehicleStats>();
            _vehicleStatsOne.straightSpeed = 1f;
            _vehicleStatsOne.curveSpeed = 1f;
            
            _vehicleStatsTwo= ScriptableObject.CreateInstance<VehicleStats>();
            _vehicleStatsTwo.straightSpeed = 2f;
            _vehicleStatsTwo.curveSpeed = 2f;
            
            _vehicleStatsOneThree= ScriptableObject.CreateInstance<VehicleStats>();
            _vehicleStatsOneThree.straightSpeed = 1f;
            _vehicleStatsOneThree.curveSpeed = 3f;
            
            _vehicleStatsTwoFour= ScriptableObject.CreateInstance<VehicleStats>();
            _vehicleStatsTwoFour.straightSpeed = 2f;
            _vehicleStatsTwoFour.curveSpeed = 4f;
            
            _vehicleStatsTenOne= ScriptableObject.CreateInstance<VehicleStats>();
            _vehicleStatsTenOne.straightSpeed = 10f;
            _vehicleStatsTenOne.curveSpeed = 1f;
            
            _vehicleStatsOneTen= ScriptableObject.CreateInstance<VehicleStats>();
            _vehicleStatsOneTen.straightSpeed = 1f;
            _vehicleStatsOneTen.curveSpeed = 10f;
        }

        [TearDown]

        public void TearDown()
        {
            Object.DestroyImmediate(_vehicleStatsOneTen);
            Object.DestroyImmediate(_vehicleStatsTenOne);
            Object.DestroyImmediate(_vehicleStatsTwoFour);
            Object.DestroyImmediate(_vehicleStatsOneThree);
            Object.DestroyImmediate(_boostDriveTwo);
            Object.DestroyImmediate(_vehicleStatsOne);
            Object.DestroyImmediate(_vehicleStatsZero);

            Object.DestroyImmediate(_boostDriveTwo);
            Object.DestroyImmediate(_boostDriveOne);
            Object.DestroyImmediate(_boostDriveZero);
        }
        
        [Test]
        public void AdvanceRace_DifferentVehicleSpeeds_AdvancesVehiclesBasedOnSpeed()
        {
            var track = new TrackDefinition(new List<TrackSegment>
            {
                new(TrackSegmentType.Straight, 1f)
            });

            var vehicleSlow =new VehicleState(_vehicleStatsOne, _boostDriveZero);
            var vehicleFast = new VehicleState(_vehicleStatsTwo, _boostDriveZero);

            var vehicles = new List<VehicleState> { vehicleSlow, vehicleFast };
            
            var race = new Race(track, vehicles);

            race.AdvanceRace(1f);

            Assert.That(vehicleSlow.position, Is.EqualTo(1f));
            Assert.That(vehicleFast.position, Is.EqualTo(2f));
        }

        [Test]
        public void AdvanceRace_DifferentBoostDrives_AdvancesVehiclesBasedOnBoostDrive()
        {
            var track = new TrackDefinition(new List<TrackSegment>
            {
                new(TrackSegmentType.Straight, 1f)
            });

            var vehicleSlow = new VehicleState(_vehicleStatsZero, _boostDriveOne);
            var vehicleFast =new VehicleState( _vehicleStatsZero,_boostDriveTwo);

            var race = new Race(track, new List<VehicleState> { vehicleSlow, vehicleFast });

            race.AdvanceRace(1f);

            Assert.That(vehicleSlow.position, Is.EqualTo(1f));
            Assert.That(vehicleFast.position, Is.EqualTo(2f));
        }

        [Test]
        public void AdvanceRace_DifferentBoostDrives_AdvancesVehiclesBasedOnBoostDriveUntilBroken()
        {
            var track = new TrackDefinition(new List<TrackSegment>
            {
                new(TrackSegmentType.Straight, 1f)
            });
            
            var boostDriveSlow = ScriptableObject.CreateInstance<BoostDrive>();
            boostDriveSlow.performanceCurve = AnimationCurve.Linear(0f, 1f, 1f, 1f);
            boostDriveSlow.lifespan = 1f;
            
            var boostDriveFast = ScriptableObject.CreateInstance<BoostDrive>();
            boostDriveFast.performanceCurve = AnimationCurve.Linear(0f, 2f, 1f, 2f);
            boostDriveFast.lifespan = 1f;
            
            var vehicleSlow = new VehicleState(_vehicleStatsZero, boostDriveSlow);
            var vehicleFast = new VehicleState(_vehicleStatsZero, boostDriveFast);
        
            var vehicles = new List<VehicleState> { vehicleSlow, vehicleFast };
            
            var race = new Race(track, vehicles);
        
            race.AdvanceRace(1f);
            race.AdvanceRace(1f);
        
            Assert.That(vehicleSlow.position, Is.EqualTo(1f));
            Assert.That(vehicleFast.position, Is.EqualTo(2f));
        }
        
        [Test]
        public void AdvanceRace_DifferentBoostDrives_AdvancesVehiclesBasedOnTrackSurface()
        {
            var track = new TrackDefinition(new List<TrackSegment>
            {
                new(TrackSegmentType.Straight, 1f)
            });
            
            var vehicleSlow = new VehicleState(_vehicleStatsOneThree, _boostDriveZero);
            var vehicleFast = new VehicleState(_vehicleStatsTwoFour, _boostDriveZero);
        
            var race = new Race(track, new List<VehicleState> { vehicleSlow, vehicleFast });
        
            race.AdvanceRace(1f);
        
            Assert.That(vehicleSlow.position, Is.EqualTo(1f));
            Assert.That(vehicleFast.position, Is.EqualTo(2f));
        }
        
        [Test]
        public void AdvanceRace_DifferentBoostDrives_AdvancesVehiclesBasedOnMultipleTrackSurfaces()
        {
            var track = new TrackDefinition(new List<TrackSegment>
            {
                new(TrackSegmentType.Straight, 10f),
                new(TrackSegmentType.Curve, 10f),
            });
            
            var vehicleSlow = new VehicleState(_vehicleStatsTenOne, _boostDriveZero);
            var vehicleFast = new VehicleState(_vehicleStatsOneTen, _boostDriveZero);
        
            var race = new Race(track, new List<VehicleState> { vehicleSlow, vehicleFast });
        
            race.AdvanceRace(1f);
            race.AdvanceRace(1f);
        
            Assert.That(vehicleSlow.position, Is.EqualTo(11f));
            Assert.That(vehicleFast.position, Is.EqualTo(2f));
        }
    }
}