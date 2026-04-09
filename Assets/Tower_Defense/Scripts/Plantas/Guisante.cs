using UnityEngine;

public class Guisante : MonoBehaviour
{
    public float velocidad = 10f;
    public int daño = 1;

    void Update()
    {
        transform.position += Vector3.right * velocidad * Time.deltaTime;
    }
}