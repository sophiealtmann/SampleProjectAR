using UnityEngine;

public class DropObjectButton : MonoBehaviour
{
    [SerializeField] private GameObject objectToDrop;

    // This function will be called when the button is pressed
    public void EnableAndDropObject()
    {
        if (objectToDrop != null)
        {
            objectToDrop.SetActive(true);
        }
    }
}