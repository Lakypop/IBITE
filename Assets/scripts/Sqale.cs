using UnityEngine;

public class Sqale : MonoBehaviour
{
    public void ChangeScale()
    {
        float randomScale = Random.Range(0.5f, 2f);
        transform.localScale = Vector3.one * randomScale;
    }
}