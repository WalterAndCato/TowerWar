using UnityEngine;

[CreateAssetMenu(fileName = "MatchConfiguration", menuName = "TowerWar/Match Configuration")]
public class MatchConfiguration : ScriptableObject
{
    [Header("Shot")]
    [Min(1f)] public float maximumShotForce = 10000f;
    [Range(0f, 1f)] public float minimumShotCharge = 0.2f;
    [Min(1f)] public float rotationSpeed = 90f;

    [Header("End of turn")]
    [Tooltip("How long everything must stay still before the turn changes.")]
    [Min(0f)] public float shotRestTime = 0.75f;
    [Tooltip("The turn changes after this many seconds even if something still moves.")]
    [Min(1f)] public float shotTimeLimit = 15f;
    [Tooltip("Speeds up to this value (units per second) count as still.")]
    [Min(0f)] public float restLinearSpeed = 0.1f;
    [Tooltip("Rotation up to this value (degrees per second) counts as still.")]
    [Min(0f)] public float restAngularSpeed = 5f;

    [Header("Computer player")]
    [Min(0f)] public float computerThinkTime = 0.8f;
    [Range(0f, 1f)] public float computerMinimumCharge = 0.55f;
    [Range(0f, 1f)] public float computerMaximumCharge = 0.9f;
    [Range(0f, 30f)] public float computerAimVariation = 8f;

    private void OnValidate()
    {
        computerMaximumCharge = Mathf.Max(computerMinimumCharge, computerMaximumCharge);
    }
}
