using UnityEngine;

public class Player : MonoBehaviour
{
    public GameObject WinText; // Reference to the winText object
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnMouseDown()
    {
        WinText.SetActive(true); // Activate the winText object
        Debug.Log("Mouse button pressed on " + gameObject.name);
        Destroy(gameObject);
        Debug.Log("GameObject " + gameObject.name + " has been destroyed.");
    }
}
