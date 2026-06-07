using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [Header("Kart Envanter Durumu")]
    public bool hasBlueKeycard = false;  
    public bool hasRedKeycard = false; 

    public void PickUpKeycard(string cardColor)
    {
        if (cardColor == "Blue")
        {
            hasBlueKeycard = true;
            Debug.Log("Mavi Kart Envantere Eklendi!");
        }
        else if (cardColor == "Red")
        {
            hasRedKeycard = true;
            Debug.Log("Kırmızı Kart Envantere Eklendi!");
        }
    }
}