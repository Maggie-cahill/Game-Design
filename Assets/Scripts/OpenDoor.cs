using UnityEngine;

public class OpenDoor : MonoBehaviour, IInteractable
{
   [SerializeField] private Transform exitPoint;
   [SerializeField] private string prompt = "Press E to enter";
   [SerializeField] private bool isLocked = true;
   [SerializeField] private string requiredItem = "Keycard";



   public string Prompt => prompt;

   

   public void Interact(GameObject player)
    {
        


        if (isLocked == true)
        {
            Inventory inventory = player.GetComponent<Inventory>();

            if (requiredItem == "Note")
            {
                if (inventory != null && inventory.Has(requiredItem))
                {
                    isLocked = false;
                    Messages.Instance.ShowMessage("Room unlocked", 3f);
                } else
                {
                    Messages.Instance.ShowMessage("The room is locked, you must find the note from your ally", 3f);
                    return;
                }
            }
            else if (requiredItem == "Keycard")
            {
                if (inventory != null && inventory.Has(requiredItem))
                {
                    isLocked = false;
                    Messages.Instance.ShowMessage("Gate unlocked", 3f);
                } else
                {
                    Messages.Instance.ShowMessage("The gate is locked, you must find the keycard", 3f);
                    return;
                }
            } else if (requiredItem == "Helicopter Keys")
            {
                if (inventory != null && inventory.Has(requiredItem))
                {
                    isLocked = false;
                    GameManager.Instance.Win();
                } else
                {
                    Messages.Instance.ShowMessage("The helicopter is locked, you must find the helicopter keys to escape", 3f);
                    return;
                }
            }
            
        } 


        CharacterController controller = player.GetComponent<CharacterController>();
        controller.enabled = false;
        player.transform.SetPositionAndRotation(exitPoint.position, exitPoint.rotation);
        controller.enabled = true;
        
    }
}
