using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Etkileşim Ayarları")]
    public float interactionRange = 3f; 
    public LayerMask interactableLayer; 
    
    [Header("UI Bağlantısı")]
    public GameObject interactionUI;   
    private Camera playerCam;

    void Start()
    {
        playerCam = GetComponentInChildren<Camera>();
    }

    void Update()
    {
        Ray ray = new Ray(playerCam.transform.position, playerCam.transform.forward);
        RaycastHit hit;
        
        if (Physics.Raycast(ray, out hit, interactionRange, interactableLayer))
        {
            if (interactionUI != null) interactionUI.SetActive(true);
            
            if (Input.GetKeyDown(KeyCode.E))
            {
                Keycard_Item card = hit.transform.GetComponent<Keycard_Item>();
                if (card != null)
                {
                    PlayerInventory inventory = GetComponent<PlayerInventory>();
                    if (inventory != null)
                    {
                        inventory.PickUpKeycard(card.keycardColor);
                        if (interactionUI != null) interactionUI.SetActive(false);
                        Destroy(hit.transform.gameObject);
                    }
                }
                
                CardReader reader = hit.transform.GetComponent<CardReader>();
                if (reader != null)
                {
                    PlayerInventory inventory = GetComponent<PlayerInventory>();
                    if (inventory != null)
                    {
                        reader.TryOpenWithCard(inventory);
                    }
                }
            }
        }
        else
        {
            if (interactionUI != null) interactionUI.SetActive(false);
        }
    }
}