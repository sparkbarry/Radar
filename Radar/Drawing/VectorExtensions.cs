using System;
using System.Numerics;

namespace Radar.Drawing;

internal static class VectorExtensions
{
    /// <summary>Drops the height: the game's ground plane is X and Z.</summary>
    public static Vector2 ToVector2(this Vector3 v) => new(v.X, v.Z);

    public static float Distance2D(this Vector3 v, Vector3 other) => Vector2.Distance(v.ToVector2(), other.ToVector2());

    /// <summary>Rotates counterclockwise on screen (Y points down), the direction that game rotations use.</summary>
    public static Vector2 Rotate(this Vector2 v, float radians) =>
        Vector2.Transform(v, Matrix3x2.CreateRotation(-radians));

    /// <summary>Gets the angle for <see cref="Rotate"/> that turns "down" (0, 1) to this direction.</summary>
    public static float ToAngle(this Vector2 direction) => MathF.Atan2(direction.X, direction.Y);
}
