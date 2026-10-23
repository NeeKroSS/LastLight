
using UnityEngine;

public class DoorController : MonoBehaviour
{
    private bool isOpen = false;

    public void Open()
    {
        if (isOpen) return;

        isOpen = true;

        Debug.Log("Door opened!");

        gameObject.SetActive(false);
    }
}
