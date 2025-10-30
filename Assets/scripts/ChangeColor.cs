using UnityEngine;

public class ColorChanger : MonoBehaviour
{
    private Renderer objectRenderer;

    void Start()
    {
        objectRenderer = GetComponent<Renderer>();
    }

    public void ChangeColor()
    {
        objectRenderer.material.color = new Color(
            Random.value, 
            Random.value, 
            Random.value
        );
    }
}