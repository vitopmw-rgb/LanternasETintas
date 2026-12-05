using UnityEngine;

public class Gota : MonoBehaviour
{
    void Update()
    {
        Jogador jogador = GameManager.instancia.jogador;
        if (jogador == null) return;

        if (Vector2.Distance(transform.position, jogador.transform.position) < 0.7f)
        {
            GameManager.instancia.ColetarGota(transform.position);
            Destroy(gameObject);
        }
    }
}
