using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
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
        Debug.Log("Mouse button pressed on " + gameObject.name);
        Destroy(gameObject);
        Debug.Log("GameObject " + gameObject.name + " has been destroyed.");
    }
}
