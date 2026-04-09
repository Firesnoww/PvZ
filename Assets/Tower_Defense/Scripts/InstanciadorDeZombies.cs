using UnityEngine;

public class InstanciadorDeZombies : MonoBehaviour
{
    public int[] tiempos;
    public GameObject zombie;

    void Start()
    {
        for (int i = 0; i < tiempos.Length; i++)
        {
            Invoke(nameof(InstanciarZombie), tiempos[i]);
        }
    }

    void InstanciarZombie()
    {
        Instantiate(zombie, transform.position, Quaternion.identity);
    }
}