using UnityEngine;

[CreateAssetMenu]
public class EnemyAttributes : ScriptableObject
{
    [Header("Targeting")]
    public string TargetTag = "Player";
    public float ViewDistance = 10f;
    public float ViewHalfAngle = 30f;
    public AnimationCurve DetectionDistanceMultiplier = new AnimationCurve(new Keyframe[] { new Keyframe(0f, 0f), new Keyframe(1f, 1f) });

    [Header("Line of Sight")]
    
    public Vector3 LookOffset = new Vector3(0f, 1f, 0f);
    public LayerMask OcclusionMask;

    [Header("Idle")]
    public float DetectionTime = 1f;
    public float ReturnHomeDelay = 7f;

    [Header("Searching")]
    public float SearchSpeedMultiplier = 0.7f;
    public float SearchThreshold = 0.25f;
    public float SearchTime = 5f;

    [Header("Chasing")]
    public float ChaseSpeedMultiplier = 1f;
    public float ChaseTime = 10f;

    [Header("Attacking")]
    public float AttackRange = 2f;
    public float AttackTime = 1f;
    public float AttackCoolDown = 5f;
}
