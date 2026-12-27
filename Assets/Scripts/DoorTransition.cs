using Unity.Cinemachine;
using UnityEngine;

public class DoorTransition : MonoBehaviour
{
    public Transform destination;
    public PolygonCollider2D newBoundary;
    public CinemachineConfiner2D confiner;
    public CinemachineCamera vcam;       
    public float newOrthoSize = 2.0f;    
    public bool enterOnTouch = true;
    private bool playerInRange;
    private Transform player;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            player = other.transform;

            if (enterOnTouch)
                TeleportPlayer();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerInRange = false;
    }

    public void TryEnter()
    {
        if (playerInRange && player != null)
            TeleportPlayer();
    }

    private void TeleportPlayer()
    {
        player.position = destination.position;

        if (vcam != null)
        {
            var lens = vcam.Lens;
            lens.OrthographicSize = newOrthoSize;
            vcam.Lens = lens;
        }

        if (confiner != null && newBoundary != null)
        {
            confiner.BoundingShape2D = newBoundary;
            confiner.InvalidateBoundingShapeCache(); // Recalculate for the new zoom
        }
    }
}