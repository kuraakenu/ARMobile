using System;
using UnityEngine;

/// <summary>
/// Pure calculations used by the touch gesture controller.
/// This class deliberately has no AR Foundation or scene dependencies.
/// </summary>
public static class GestureMath
{
    private const float MinimumPinchDistance = 1f;

    /// <summary>
    /// Returns the scale multiplier between two pinch samples.
    /// </summary>
    public static float PinchFactor(Vector2 previousA, Vector2 previousB, Vector2 currentA, Vector2 currentB)
    {
        float previousDistance = Vector2.Distance(previousA, previousB);
        if (previousDistance < MinimumPinchDistance)
        {
            return 1f;
        }

        return Vector2.Distance(currentA, currentB) / previousDistance;
    }

    /// <summary>
    /// Returns the signed angle, in degrees, from the previous finger vector
    /// to the current finger vector.
    /// </summary>
    public static float TwistAngle(Vector2 previousA, Vector2 previousB, Vector2 currentA, Vector2 currentB)
    {
        return Vector2.SignedAngle(
            previousB - previousA,
            currentB - currentA);
    }

    /// <summary>
    /// Clamps a uniform scale value to the configured bounds.
    /// </summary>
    public static float ClampScale(float scale, float minimum, float maximum)
    {
        if (minimum > maximum)
        {
            throw new ArgumentException("The minimum scale cannot be greater than the maximum scale.");
        }

        return Mathf.Clamp(scale, minimum, maximum);
    }
}
