using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using Races;
using UnityEngine;
using UnityEngine.TestTools;
using Vehicles;

namespace Tests.EditModeTests
{
    public class RaceTests
    {
        [Test]
        public void AdvanceRace_DifferentVehicleSpeeds_AdvancesVehiclesBasedOnSpeed()
        {
            var boostDrive = new BoostDrive(AnimationCurve.Linear(0f, 0f, 1f, 0f), 1f);
            
            var vehicleSlow = new Vehicle(1f, boostDrive);
            var vehicleFast = new Vehicle(2f, boostDrive);

            var race = new Race(new List<Vehicle> { vehicleSlow, vehicleFast });

            race.AdvanceRace();

            var vehicleSlowRaceState = race.vehicles.Find(v => v.vehicle.Equals(vehicleSlow));

            Assert.That(vehicleSlowRaceState, Is.Not.Null);
            Assert.That(vehicleSlowRaceState.position, Is.EqualTo(1f));

            var vehicleFastRaceState = race.vehicles.Find(v => v.vehicle.id.Equals(vehicleFast.id));

            Assert.That(vehicleFastRaceState, Is.Not.Null);
            Assert.That(vehicleFastRaceState.position, Is.EqualTo(2f));
        }
        
        [Test]
        public void AdvanceRace_DifferentBoostDrives_AdvancesVehiclesBasedOnBoostDrive()
        {
            var boostDriveSlow = new BoostDrive(AnimationCurve.Linear(0f, 1f, 1f,1f), 1f);
            var boostDriveFast = new BoostDrive(AnimationCurve.Linear(0f, 2f, 1f, 2f), 1f);

            var vehicleSlow = new Vehicle(0f, boostDriveSlow);
            var vehicleFast = new Vehicle(0f, boostDriveFast);

            var race = new Race(new List<Vehicle> { vehicleSlow, vehicleFast });

            race.AdvanceRace();

            var vehicleSlowRaceState = race.vehicles.Find(v => v.vehicle.Equals(vehicleSlow));

            Assert.That(vehicleSlowRaceState, Is.Not.Null);
            Assert.That(vehicleSlowRaceState.position, Is.EqualTo(1f));

            var vehicleFastRaceState = race.vehicles.Find(v => v.vehicle.id.Equals(vehicleFast.id));

            Assert.That(vehicleFastRaceState, Is.Not.Null);
            Assert.That(vehicleFastRaceState.position, Is.EqualTo(2f));
        }
        
        [Test]
        public void AdvanceRace_DifferentBoostDrives_AdvancesVehiclesBasedOnBoostDriveUntilBroken()
        {
            var boostDriveSlow = new BoostDrive(AnimationCurve.Linear(0f, 1f, 1f,1f), 1f);
            var boostDriveFast = new BoostDrive(AnimationCurve.Linear(0f, 2f, 1f, 2f), 1f);

            var vehicleSlow = new Vehicle(0f, boostDriveSlow);
            var vehicleFast = new Vehicle(0f, boostDriveFast);

            var race = new Race(new List<Vehicle> { vehicleSlow, vehicleFast });

            race.AdvanceRace();
            race.AdvanceRace();

            var vehicleSlowRaceState = race.vehicles.Find(v => v.vehicle.Equals(vehicleSlow));

            Assert.That(vehicleSlowRaceState, Is.Not.Null);
            Assert.That(vehicleSlowRaceState.position, Is.EqualTo(1f));

            var vehicleFastRaceState = race.vehicles.Find(v => v.vehicle.id.Equals(vehicleFast.id));

            Assert.That(vehicleFastRaceState, Is.Not.Null);
            Assert.That(vehicleFastRaceState.position, Is.EqualTo(2f));
        }
    }
}