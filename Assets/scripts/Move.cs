using UnityEngine;

public class Move : MonoBehaviour
{
    public void MoveRandomly()
    {
        transform.position = new Vector3(
            Random.Range(-3f, 3f),
            Random.Range(-3f, 3f),
            Random.Range(-3f, 3f)
        );
    }
}