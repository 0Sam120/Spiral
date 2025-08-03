using UnityEngine;

public class TeleportTrigger : MonoBehaviour
{
    [SerializeField] private Transform teleportTarget; // Where to send the player
    [SerializeField] private string playerTag = "Player"; // Tag of the player object

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Teleporting player to " + teleportTarget.position);
        if (other.CompareTag(playerTag))
        {
            Debug.Log("Teleporting player to " + teleportTarget.position);
            var controller = other.GetComponent<CharacterController>();
            controller.enabled = false; // Disable the controller to prevent physics issues during teleport
            other.transform.position = teleportTarget.position;
            controller.enabled = true; // Re-enable the controller after teleporting
        }
    }
}
