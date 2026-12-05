using UnityEngine;

public class Sombra : MonoBehaviour
{
    public float velocidade = 1.5f;
    public float raioVisao = 4f;

    int vida = 3;
    Vector2 destino;
    Jogador alvo;
    SpriteRenderer desenho;
    Color corOriginal;
    float fimDano;

    void Start()
    {
        desenho = GetComponent<SpriteRenderer>();
        corOriginal = desenho.color;
        alvo = GameManager.instancia.jogador;
        NovoDestino();
    }

    void Update()
    {
        if (alvo == null) return;

        float distancia = Vector2.Distance(transform.position, alvo.transform.position);
        bool perseguindo = distancia < raioVisao;
        Vector2 ponto = perseguindo ? (Vector2)alvo.transform.position : destino;
        float passo = (perseguindo ? velocidade * 1.4f : velocidade) * Time.deltaTime;
        transform.position = Vector2.MoveTowards(transform.position, ponto, passo);

        if (!perseguindo && Vector2.Distance(transform.position, destino) < 0.1f) NovoDestino();
        if (distancia < 0.75f) alvo.LevarDano();

        desenho.color = Time.time < fimDano ? Color.red : corOriginal;
    }

    void NovoDestino()
    {
        destino = new Vector2(Random.Range(-7.5f, 7.5f), Random.Range(-4f, 4f));
    }

    public void LevarDano()
    {
        vida--;
        fimDano = Time.time + 0.2f;
        if (vida <= 0)
        {
            GameManager.instancia.SoltarGota(transform.position);
            Destroy(gameObject);
        }
    }
}
