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
        public void RaceAdvanceRaceAdvancesStates()
        {
            var vehicleSlow = new Vehicle(1f);
            var vehicleFast = new Vehicle(2f);

            var race = new Race(new List<Vehicle> { vehicleSlow, vehicleFast });

            race.AdvanceRace();

            var vehicleSlowRaceState = race.vehicles.Find(v => v.vehicle.Equals(vehicleSlow));

            Assert.That(vehicleSlowRaceState, Is.Not.Null);
            Assert.That(vehicleSlowRaceState.position, Is.EqualTo(1f));

            var vehicleFastRaceState = race.vehicles.Find(v => v.vehicle.Id.Equals(vehicleFast.Id));

            Assert.That(vehicleFastRaceState, Is.Not.Null);
            Assert.That(vehicleFastRaceState.position, Is.EqualTo(2f));
        }
    }
}