
using UnityEngine;

public interface IInteractable
{
    string GetInteractionText();
    void Interact();
}

public class PlayerInteraction : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float interactionDistance = 3f;

    private IInteractable currentTarget;

    public string CurrentPrompt
    {
        get
        {
            return currentTarget != null
                ? currentTarget.GetInteractionText()
                : "";
        }
    }

    private void Update()
    {
        Scan();
    }

    public void Scan()
    {
        currentTarget = null;

        if (playerCamera == null)
            return;

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            interactionDistance))
        {
            currentTarget =
                hit.collider.GetComponentInParent<IInteractable>();
        }
    }

    public void Interact()
    {
        Scan();

        if (currentTarget != null)
            currentTarget.Interact();
    }
}
