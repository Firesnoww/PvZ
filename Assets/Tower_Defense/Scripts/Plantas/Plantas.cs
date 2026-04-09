using UnityEngine;

public class Plantas : MonoBehaviour
{
    public Sprite cartaAsignada;
    public int precioSoles;
    public int vida = 3;

    public void Morder()
    {
        vida--;

        if (vida <= 0)
            Destroy(gameObject);
    }
}