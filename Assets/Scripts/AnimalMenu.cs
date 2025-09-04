using UnityEditor.EditorTools;
using UnityEngine;

[CreateAssetMenu(fileName = "Animal", menuName = "Apocalypse/Animal", order = 0)]
public class AnimalMenu : ScriptableObject
{
    public float maxHealth = 100f;
    public float accel = 5f;
    public float frict = 0.99f;
    public float jumpHeight = 6f;
    public float gravity = 9.81f;
    public bool canClimbWalls = false;
    [Tooltip("Will only affect if canClimbWalls is true")]
    public float climbSpeed = 4f;

    public void ApplyStats(PlayerController player)
    {
        player.maxHealth = maxHealth;
        player.health = maxHealth;
        player.accel = accel;
        player.frict = frict;
        player.jumpHeight = jumpHeight;
        player.gravity = gravity;
        player.canClimbWalls = canClimbWalls;
        player.climbSpeed = climbSpeed;
    }
}