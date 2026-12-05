using UnityEngine;

public class Farol : MonoBehaviour
{
    public bool aceso;

    SpriteRenderer desenho;
    SpriteRenderer brilho;

    void Awake()
    {
        desenho = GetComponent<SpriteRenderer>();
        brilho = transform.GetChild(0).GetComponent<SpriteRenderer>();
        brilho.enabled = false;
    }

    public void Acender(Color cor)
    {
        aceso = true;
        desenho.color = cor;
        brilho.color = new Color(cor.r, cor.g, cor.b, 0.35f);
        brilho.enabled = true;
    }

    void Update()
    {
        if (!aceso) return;
        Jogador jogador = GameManager.instancia.jogador;
        if (jogador == null) return;

        if (Vector2.Distance(transform.position, jogador.transform.position) < 1f)
        {
            aceso = false;
            GameManager.instancia.ProximaFase();
        }
    }
}
