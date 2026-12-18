using UnityEngine;
using UnityEngine.InputSystem;

public class Interactor : MonoBehaviour
{
    [SerializeField] private InputActionReference interactAction;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float interactDistance = 2.5f;
    [SerializeField] private float rayHeight = 1f;
    [SerializeField] private float maxRayLength = 10f;

    private IInteractable current;
    private Highlightable currentHighlight;

    private void OnEnable()
    {
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
        if(interactAction != null)
        {
            interactAction.action.Enable();
        }
    }

    private void OnDisable()
    {
        if(interactAction != null)
        {
            interactAction.action.Disable();
        }
    }

    private void Update()
    {

        IInteractable found = FindTarget(out Highlightable foundHighlight);

       

        if (cameraTransform == null)
        {
            return;
        }


        if (found != current)
        {
            SetTarget(found, foundHighlight);
        }

        if (current != null && interactAction != null && interactAction.action.WasPressedThisFrame())
        {
            current.Interact(gameObject);
            SetTarget(null, null);
        }

       

       
    }

    private IInteractable FindTarget(out Highlightable highlight)
    {
        highlight = null;

        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
        Debug.DrawRay(ray.origin, ray.direction * interactDistance, Color.cyan);

        RaycastHit[] hits = Physics.RaycastAll(ray, maxRayLength, ~0, QueryTriggerInteraction.Ignore);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        foreach (RaycastHit hit in hits)
{
    if (hit.transform.IsChildOf(transform)) continue;

    float dist = Vector3.Distance(transform.position, hit.point);
    Debug.Log($"Ray hit {hit.collider.name} at {dist:F1} m");

    if (dist > interactDistance) return null;

    IInteractable target = hit.collider.GetComponentInParent<IInteractable>();
   
    if (target != null)
    {
        highlight = hit.collider.GetComponentInParent<Highlightable>();
    }
    return target;
}

        return null;
    }

    private void SetTarget(IInteractable target, Highlightable highlight)
    {
        if (currentHighlight != null)
        {
            currentHighlight.SetHighlighted(false);
        }

        current = target;
        currentHighlight = highlight;

        if (currentHighlight != null)
        {
            currentHighlight.SetHighlighted(true);
        }

        if (Messages.Instance != null)
        {
            Messages.Instance.ShowPrompt(current != null ? current.Prompt : "");
        }
    }
}
