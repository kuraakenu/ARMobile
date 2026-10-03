using NUnit.Framework;
using UnityEngine;

public class LogicTests
{
    [Test]
    public void PinchFactorReturnsOneWhenPreviousFingersAreTooClose()
    {
        float result = GestureMath.PinchFactor(
            new Vector2(0f, 0f),
            new Vector2(0.5f, 0f),
            new Vector2(0f, 0f),
            new Vector2(2f, 0f));

        Assert.That(result, Is.EqualTo(1f));
    }

    [Test]
    public void PinchFactorReturnsDistanceRatio()
    {
        float result = GestureMath.PinchFactor(
            new Vector2(0f, 0f),
            new Vector2(2f, 0f),
            new Vector2(0f, 0f),
            new Vector2(3f, 0f));

        Assert.That(result, Is.EqualTo(1.5f).Within(0.0001f));
    }

    [Test]
    public void TwistAngleReturnsSignedRotation()
    {
        float result = GestureMath.TwistAngle(
            new Vector2(0f, 0f),
            new Vector2(1f, 0f),
            new Vector2(0f, 0f),
            new Vector2(0f, 1f));

        Assert.That(result, Is.EqualTo(90f).Within(0.0001f));
    }

    [Test]
    public void ClampScaleRestrictsBothBounds()
    {
        Assert.That(GestureMath.ClampScale(0.1f, 0.3f, 3f), Is.EqualTo(0.3f));
        Assert.That(GestureMath.ClampScale(4f, 0.3f, 3f), Is.EqualTo(3f));
        Assert.That(GestureMath.ClampScale(1f, 0.3f, 3f), Is.EqualTo(1f));
    }

    [Test]
    public void ClampScaleRejectsReversedBounds()
    {
        Assert.Throws<System.ArgumentException>(() => GestureMath.ClampScale(1f, 3f, 0.3f));
    }

    [TestCase(PlacementState.Scanning, "Arahkan kamera ke lantai atau meja...")]
    [TestCase(PlacementState.ReadyToPlace, "Tap pada grid untuk menaruh objek")]
    [TestCase(PlacementState.Placed, "Tap objek untuk memilih")]
    [TestCase(PlacementState.Editing, "Geser, putar, atau cubit untuk mengubah objek")]
    public void PlacementHintMatchesState(PlacementState state, string expectedHint)
    {
        Assert.That(PlacementLogic.HintFor(state), Is.EqualTo(expectedHint));
    }
}
