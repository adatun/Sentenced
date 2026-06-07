using UnityEngine;

public class LockedDoor : MonoBehaviour
{
    [Header("Kapı Animasyon Ayarları")]
    public Transform doorMesh;          
    public Vector3 openOffset = new Vector3(0, 4f, 0); 
    public float openSpeed = 3f;

    private bool isOpened = false;
    private Vector3 closedPosition;
    private Vector3 targetPosition;

    void Start()
    {
        if (doorMesh != null)
        {
            closedPosition = doorMesh.localPosition;
            targetPosition = closedPosition;
        }
    }

    void Update()
    {
        if (doorMesh != null)
        {
            doorMesh.localPosition = Vector3.Lerp(doorMesh.localPosition, targetPosition, Time.deltaTime * openSpeed);
        }
    }

    public void OpenTheDoor()
    {
        if (!isOpened)
        {
            isOpened = true;
            targetPosition = closedPosition + openOffset; 
        }
    }
}