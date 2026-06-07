using UnityEngine;

public class CardReader : MonoBehaviour
{
    [Header("Gereksinimler")]
    public string requiredColor = "Blue"; 
    public LockedDoor connectedDoor;       
    
    public void TryOpenWithCard(PlayerInventory playerInventory)
    {
        bool hasRightCard = false;

        
        if (requiredColor == "Blue" && playerInventory.hasBlueKeycard) hasRightCard = true;
        if (requiredColor == "Red" && playerInventory.hasRedKeycard) hasRightCard = true;

        if (hasRightCard)
        {
            if (connectedDoor != null)
            {
                connectedDoor.OpenTheDoor(); 
                Debug.Log(requiredColor + " Panel onaylandı! Kapı açılıyor.");
            }
            else
            {
                Debug.LogError("bu panele hiyerarşiden bir kapı bağlamayı unuttun!");
            }
        }
        else
        {
            Debug.LogWarning("Bip Bip! " + requiredColor + " kartın yok , panel açılmıyor!");
        }
    }
}