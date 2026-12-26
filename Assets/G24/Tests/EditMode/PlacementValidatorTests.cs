using NUnit.Framework;
using UnityEngine;

namespace G24.Tests
{
    public class PlacementValidatorTests
    {
        [TestCase(-1.4f, true)]
        [TestCase(float.PositiveInfinity, false)]
        [TestCase(float.NegativeInfinity, false)]
        [TestCase(float.NaN, false)]
        public void ChecksPlaneHitWithoutAssumingOriginIsFloor(float y, bool valid)
        {
            Assert.AreEqual(valid, PlacementValidator.IsFiniteHit(new Vector3(0, y, 1)));
        }

        [TestCase(0f, true)]
        [TestCase(0.25f, true)]
        [TestCase(-0.01f, false)]
        public void ValidatesFloorHeight(float y, bool expected)
        {
            Assert.AreEqual(expected, PlacementValidator.IsValidPlacement(new Vector3(1f, y, 2f)));
        }

        [Test]
        public void RejectsNotANumber()
        {
            Assert.IsFalse(PlacementValidator.IsValidPlacement(new Vector3(float.NaN, 1f, 0f)));
        }

        [Test]
        public void ClampToFloorFixesBelowFloorPlacement()
        {
            var fixedPosition = PlacementValidator.ClampToFloor(new Vector3(1f, -2f, 3f));
            Assert.AreEqual(new Vector3(1f, 0f, 3f), fixedPosition);
            Assert.IsTrue(PlacementValidator.IsValidPlacement(fixedPosition));
        }
    }
}

