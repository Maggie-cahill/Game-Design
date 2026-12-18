using UnityEngine;

public class Collectible : MonoBehaviour, IInteractable
{
    [SerializeField] private string itemName = "Book";

    [Header("Note (optional)")]
    [SerializeField] private bool openNote = false;
   

    public string Prompt => "Press E to pick up " + itemName;

    public void Interact(GameObject player)
    {
        Inventory inventory = player.GetComponent<Inventory>();

        if (inventory == null)
        {
            Debug.LogWarning("Player has no inventory component");
            return;
        }

        inventory.Add(itemName);

        if (openNote && GameManager.Instance != null)
        {
            GameManager.Instance.OpenNote(itemName);
        } else if (Messages.Instance != null)
        {
            Messages.Instance.ShowMessage(itemName + " collected!");
        }

        Destroy(gameObject);
    }
}
