using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Reports whether any brick or catapult that can still influence the match is moving.
/// Bricks are only destroyed, never created, during a shot, so one snapshot per shot is enough.
/// </summary>
public class ShotMotionTracker
{
    // Matches the height at which Brick leaves its tower. Bricks floating in the water
    // keep bobbing and must not delay the next turn.
    private const float BrickOutOfPlayHeight = -14f;
    private const float BrickOutOfPlayDistance = 50f;

    private readonly List<Rigidbody2D> _bricks = new();
    private readonly List<Rigidbody2D> _catapults = new();
    private readonly float _linearThreshold;
    private readonly float _angularThreshold;

    public ShotMotionTracker(float linearThreshold, float angularThreshold, params Player[] players)
    {
        _linearThreshold = linearThreshold;
        _angularThreshold = angularThreshold;

        foreach (var brick in Object.FindObjectsByType<Brick>(FindObjectsSortMode.None))
        {
            if (brick.TryGetComponent<Rigidbody2D>(out var body))
                _bricks.Add(body);
        }

        foreach (var player in players)
        {
            if (player && player.TryGetComponent<Rigidbody2D>(out var body))
                _catapults.Add(body);
        }
    }

    public bool IsAnythingMoving()
    {
        // A falling catapult always counts, so its defeat is decided before the turn changes.
        foreach (var catapult in _catapults)
        {
            if (IsMoving(catapult))
                return true;
        }

        foreach (var brick in _bricks)
        {
            if (IsMoving(brick) && IsInPlay(brick.position))
                return true;
        }

        return false;
    }

    private bool IsMoving(Rigidbody2D body)
    {
        return body
               && body.IsAwake()
               && (body.linearVelocity.sqrMagnitude > _linearThreshold * _linearThreshold
                   || Mathf.Abs(body.angularVelocity) > _angularThreshold);
    }

    private static bool IsInPlay(Vector2 position)
    {
        return position.y >= BrickOutOfPlayHeight && Mathf.Abs(position.x) <= BrickOutOfPlayDistance;
    }
}
