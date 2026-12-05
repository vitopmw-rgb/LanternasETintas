using UnityEngine;
using UnityEngine.InputSystem;

public class Jogador : MonoBehaviour
{
    public float velocidade = 5f;
    public float alcance = 1.1f;
    public int vida = 5;
    public Transform ponta;

    Vector2 ultimaDirecao = Vector2.down;
    SpriteRenderer desenho;
    Color corNormal;
    float proximoAtaque;
    float fimInvencivel;

    void Awake()
    {
        desenho = GetComponent<SpriteRenderer>();
        corNormal = desenho.color;
    }

    void Update()
    {
        Keyboard teclado = Keyboard.current;
        if (teclado == null) return;

        Vector2 direcao = Vector2.zero;
        if (teclado.aKey.isPressed || teclado.leftArrowKey.isPressed) direcao.x -= 1;
        if (teclado.dKey.isPressed || teclado.rightArrowKey.isPressed) direcao.x += 1;
        if (teclado.sKey.isPressed || teclado.downArrowKey.isPressed) direcao.y -= 1;
        if (teclado.wKey.isPressed || teclado.upArrowKey.isPressed) direcao.y += 1;
        direcao = direcao.normalized;
        if (direcao != Vector2.zero) ultimaDirecao = direcao;

        Vector3 posicao = transform.position + (Vector3)(direcao * velocidade * Time.deltaTime);
        posicao.x = Mathf.Clamp(posicao.x, -8.3f, 8.3f);
        posicao.y = Mathf.Clamp(posicao.y, -4.4f, 4.4f);
        transform.position = posicao;

        if (ponta != null) ponta.localPosition = ultimaDirecao * 0.55f;

        if (teclado.spaceKey.wasPressedThisFrame && Time.time >= proximoAtaque) Atacar();

        bool piscando = Time.time < fimInvencivel && (int)(Time.time * 10) % 2 == 0;
        desenho.color = piscando ? Color.red : corNormal;
    }

    void Atacar()
    {
        proximoAtaque = Time.time + 0.4f;
        Vector2 centro = (Vector2)transform.position + ultimaDirecao * 0.8f;
        Collider2D[] acertos = Physics2D.OverlapCircleAll(centro, alcance);
        foreach (Collider2D c in acertos)
        {
            Sombra sombra = c.GetComponent<Sombra>();
            if (sombra != null) sombra.LevarDano();
        }
        GameManager.instancia.EfeitoPincelada(centro);
    }

    public void LevarDano()
    {
        if (Time.time < fimInvencivel) return;
        vida--;
        fimInvencivel = Time.time + 1f;
        if (vida <= 0) GameManager.instancia.GameOver();
    }
}
