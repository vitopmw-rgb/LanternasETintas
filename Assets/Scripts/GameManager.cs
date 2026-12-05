using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public enum Estado { Menu, Jogando, Fim, GameOver }

public class GameManager : MonoBehaviour
{
    public static GameManager instancia { get; private set; }

    public Jogador jogador;
    public Estado estado = Estado.Menu;

    List<Fase> fases;
    int faseAtual;
    int gotas;
    bool farolAceso;
    Camera cam;
    GameObject cenario;
    Farol farol;
    Font fonte;

    GameObject modeloSombra;
    GameObject modeloGota;
    GameObject modeloMancha;
    GameObject modeloPincelada;

    Canvas canvas;
    GameObject painelMenu;
    GameObject painelHud;
    GameObject painelFim;
    GameObject painelGameOver;
    Text textoFase;
    Text textoGotas;
    Text textoVida;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Criar()
    {
        if (instancia == null) new GameObject("GameManager").AddComponent<GameManager>();
    }

    void Awake()
    {
        instancia = this;
        fonte = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        fases = new List<Fase>
        {
            new Fase { nome = "Tinta Vermelha", meta = 3, tinta = new Color(0.95f, 0.25f, 0.25f), fundo = new Color(0.14f, 0.09f, 0.14f) },
            new Fase { nome = "Tinta Azul", meta = 5, tinta = new Color(0.3f, 0.55f, 1f), fundo = new Color(0.08f, 0.12f, 0.2f) },
            new Fase { nome = "Tinta Amarela", meta = 7, tinta = new Color(1f, 0.85f, 0.2f), fundo = new Color(0.16f, 0.14f, 0.08f) }
        };

        ConfigurarCamera();
        CriarModelos();
        CriarInterface();
        MostrarMenu();
    }

    void ConfigurarCamera()
    {
        cam = Camera.main;
        if (cam == null)
        {
            GameObject go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            cam = go.AddComponent<Camera>();
        }
        cam.orthographic = true;
        cam.orthographicSize = 5f;
        cam.transform.position = new Vector3(0, 0, -10);
        cam.clearFlags = CameraClearFlags.SolidColor;
    }

    void CriarModelos()
    {
        modeloSombra = Sprites.Objeto("Sombra", new Color(0.18f, 0.08f, 0.3f), 0.9f, 3, transform);
        modeloSombra.SetActive(false);
        CircleCollider2D colisor = modeloSombra.AddComponent<CircleCollider2D>();
        colisor.isTrigger = true;
        colisor.radius = 0.5f;
        Sprites.Objeto("Olho", Color.white, 0.22f, 4, modeloSombra.transform).transform.localPosition = new Vector3(-0.18f, 0.1f, 0);
        Sprites.Objeto("Olho", Color.white, 0.22f, 4, modeloSombra.transform).transform.localPosition = new Vector3(0.18f, 0.1f, 0);
        modeloSombra.AddComponent<Sombra>();

        modeloGota = Sprites.Objeto("Gota", Color.white, 0.5f, 2, transform);
        modeloGota.SetActive(false);
        Sprites.Objeto("Brilho", new Color(1, 1, 1, 0.8f), 0.3f, 3, modeloGota.transform).transform.localPosition = new Vector3(-0.15f, 0.15f, 0);
        modeloGota.AddComponent<Gota>();

        modeloMancha = Sprites.Objeto("Mancha", Color.white, 1f, -5, transform);
        modeloMancha.SetActive(false);

        modeloPincelada = Sprites.Objeto("Pincelada", new Color(1f, 0.92f, 0.55f, 0.55f), 2.2f, 7, transform);
        modeloPincelada.SetActive(false);
    }

    void CriarInterface()
    {
        GameObject c = new GameObject("Interface", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas = c.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler escala = c.GetComponent<CanvasScaler>();
        escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escala.referenceResolution = new Vector2(1280, 720);

        if (FindFirstObjectByType<EventSystem>() == null)
        {
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        }

        Vector2 centro = new Vector2(0.5f, 0.5f);

        painelMenu = CriarPainel("Menu", new Color(0.04f, 0.04f, 0.09f, 0.92f));
        CriarTexto(painelMenu.transform, "LANTERNAS E TINTAS", 64, centro, new Vector2(0, 170), TextAnchor.MiddleCenter);
        CriarTexto(painelMenu.transform, "O mundo perdeu a cor. Recupere as tintas e acenda os faróis.", 28, centro, new Vector2(0, 100), TextAnchor.MiddleCenter);
        CriarTexto(painelMenu.transform, "WASD ou setas: mover     Espaço: pincelada de luz", 24, centro, new Vector2(0, 50), TextAnchor.MiddleCenter);
        CriarBotao(painelMenu.transform, "Jogar", new Vector2(0, -40), IniciarJogo);
        CriarBotao(painelMenu.transform, "Sair", new Vector2(0, -120), Sair);

        painelHud = CriarPainel("Hud", new Color(0, 0, 0, 0));
        textoFase = CriarTexto(painelHud.transform, "", 28, new Vector2(0, 1), new Vector2(20, -15), TextAnchor.UpperLeft);
        textoGotas = CriarTexto(painelHud.transform, "", 28, new Vector2(0, 1), new Vector2(20, -55), TextAnchor.UpperLeft);
        textoVida = CriarTexto(painelHud.transform, "", 28, new Vector2(1, 1), new Vector2(-20, -15), TextAnchor.UpperRight);

        painelFim = CriarPainel("Fim", new Color(0, 0, 0, 0.55f));
        CriarTexto(painelFim.transform, "O mundo recuperou as cores!", 56, centro, new Vector2(0, 100), TextAnchor.MiddleCenter);
        CriarBotao(painelFim.transform, "Jogar de novo", new Vector2(0, -20), IniciarJogo);
        CriarBotao(painelFim.transform, "Menu principal", new Vector2(0, -100), MostrarMenu);

        painelGameOver = CriarPainel("GameOver", new Color(0.1f, 0, 0, 0.8f));
        CriarTexto(painelGameOver.transform, "As sombras venceram...", 56, centro, new Vector2(0, 100), TextAnchor.MiddleCenter);
        CriarBotao(painelGameOver.transform, "Tentar de novo", new Vector2(0, -20), IniciarJogo);
        CriarBotao(painelGameOver.transform, "Menu principal", new Vector2(0, -100), MostrarMenu);
    }

    GameObject CriarPainel(string nome, Color cor)
    {
        GameObject p = new GameObject(nome, typeof(RectTransform), typeof(Image));
        p.transform.SetParent(canvas.transform, false);
        RectTransform rt = p.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        Image imagem = p.GetComponent<Image>();
        imagem.color = cor;
        imagem.raycastTarget = cor.a > 0;
        return p;
    }

    Text CriarTexto(Transform pai, string conteudo, int tamanho, Vector2 ancora, Vector2 posicao, TextAnchor alinhamento)
    {
        GameObject go = new GameObject("Texto", typeof(RectTransform), typeof(Text));
        go.transform.SetParent(pai, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = ancora;
        rt.anchorMax = ancora;
        rt.pivot = ancora;
        rt.anchoredPosition = posicao;
        rt.sizeDelta = new Vector2(1000, tamanho * 1.6f);
        Text texto = go.GetComponent<Text>();
        texto.font = fonte;
        texto.text = conteudo;
        texto.fontSize = tamanho;
        texto.alignment = alinhamento;
        texto.color = Color.white;
        texto.raycastTarget = false;
        return texto;
    }

    void CriarBotao(Transform pai, string rotulo, Vector2 posicao, UnityAction acao)
    {
        GameObject go = new GameObject("Botao", typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(pai, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = posicao;
        rt.sizeDelta = new Vector2(300, 60);
        Image imagem = go.GetComponent<Image>();
        imagem.color = new Color(0.95f, 0.8f, 0.3f);
        Button botao = go.GetComponent<Button>();
        botao.targetGraphic = imagem;
        botao.onClick.AddListener(acao);
        Text texto = CriarTexto(go.transform, rotulo, 28, new Vector2(0.5f, 0.5f), Vector2.zero, TextAnchor.MiddleCenter);
        texto.color = Color.black;
        texto.GetComponent<RectTransform>().sizeDelta = new Vector2(300, 60);
    }

    void MostrarPainel(GameObject painel)
    {
        painelMenu.SetActive(painel == painelMenu);
        painelHud.SetActive(painel == painelHud);
        painelFim.SetActive(painel == painelFim);
        painelGameOver.SetActive(painel == painelGameOver);
    }

    void LimparJogo()
    {
        if (cenario != null) Destroy(cenario);
        if (jogador != null) Destroy(jogador.gameObject);
    }

    public void MostrarMenu()
    {
        LimparJogo();
        estado = Estado.Menu;
        Time.timeScale = 0f;
        cam.backgroundColor = new Color(0.06f, 0.06f, 0.1f);
        MostrarPainel(painelMenu);
    }

    public void IniciarJogo()
    {
        LimparJogo();
        faseAtual = 0;
        jogador = CriarJogador();
        estado = Estado.Jogando;
        Time.timeScale = 1f;
        MostrarPainel(painelHud);
        CarregarFase();
    }

    public void Sair()
    {
        Application.Quit();
    }

    Jogador CriarJogador()
    {
        GameObject go = Sprites.Objeto("Jogador", new Color(0.4f, 0.75f, 1f), 0.8f, 5);
        Sprites.Objeto("Luz", new Color(1f, 0.95f, 0.6f, 0.2f), 4f, 4, go.transform);
        GameObject ponta = Sprites.Objeto("Lanterna", new Color(1f, 0.9f, 0.3f), 0.35f, 6, go.transform);
        Jogador j = go.AddComponent<Jogador>();
        j.ponta = ponta.transform;
        return j;
    }

    void CarregarFase()
    {
        if (cenario != null) Destroy(cenario);
        cenario = new GameObject("Fase");
        Fase fase = fases[faseAtual];
        gotas = 0;
        farolAceso = false;
        cam.backgroundColor = fase.fundo;
        jogador.transform.position = new Vector3(0, -3.5f, 0);

        Vector3 posicaoFarol = new Vector3(0, 3.6f, 0);
        GameObject farolObjeto = Sprites.Objeto("Farol", new Color(0.35f, 0.35f, 0.4f), 1.4f, 0, cenario.transform);
        farolObjeto.transform.position = posicaoFarol;
        Sprites.Objeto("Brilho", Color.white, 2.2f, -1, farolObjeto.transform);
        farol = farolObjeto.AddComponent<Farol>();

        int quantidade = fase.meta + 1;
        for (int i = 0; i < quantidade; i++)
        {
            Vector3 posicao;
            do
            {
                posicao = new Vector3(Random.Range(-7.5f, 7.5f), Random.Range(-3.5f, 3.5f), 0);
            }
            while (Vector2.Distance(posicao, jogador.transform.position) < 3.5f || Vector2.Distance(posicao, posicaoFarol) < 1.5f);

            GameObject sombra = Instantiate(modeloSombra, posicao, Quaternion.identity, cenario.transform);
            sombra.SetActive(true);
            sombra.GetComponent<Sombra>().velocidade = 1.4f + faseAtual * 0.4f;
        }
    }

    public void SoltarGota(Vector3 posicao)
    {
        GameObject gota = Instantiate(modeloGota, posicao, Quaternion.identity, cenario.transform);
        gota.GetComponent<SpriteRenderer>().color = fases[faseAtual].tinta;
        gota.SetActive(true);
    }

    public void ColetarGota(Vector3 posicao)
    {
        gotas++;
        Color tinta = fases[faseAtual].tinta;

        GameObject mancha = Instantiate(modeloMancha, posicao, Quaternion.identity, cenario.transform);
        mancha.GetComponent<SpriteRenderer>().color = new Color(tinta.r, tinta.g, tinta.b, 0.55f);
        mancha.transform.localScale = Vector3.one * Random.Range(0.7f, 1.4f);
        mancha.SetActive(true);

        if (gotas >= fases[faseAtual].meta && !farolAceso)
        {
            farolAceso = true;
            farol.Acender(tinta);
        }
    }

    public void EfeitoPincelada(Vector3 posicao)
    {
        GameObject pincelada = Instantiate(modeloPincelada, posicao, Quaternion.identity, cenario.transform);
        pincelada.SetActive(true);
        Destroy(pincelada, 0.15f);
    }

    public void ProximaFase()
    {
        faseAtual++;
        if (faseAtual >= fases.Count)
        {
            Fim();
        }
        else
        {
            CarregarFase();
        }
    }

    void Fim()
    {
        estado = Estado.Fim;
        Time.timeScale = 0f;
        cam.backgroundColor = new Color(0.95f, 0.9f, 0.75f);
        MostrarPainel(painelFim);
    }

    public void GameOver()
    {
        estado = Estado.GameOver;
        Time.timeScale = 0f;
        MostrarPainel(painelGameOver);
    }

    void Update()
    {
        if (estado != Estado.Jogando || jogador == null) return;
        Fase fase = fases[faseAtual];
        textoFase.text = "Fase " + (faseAtual + 1) + "/" + fases.Count + " - " + fase.nome;
        textoGotas.text = "Gotas: " + gotas + "/" + fase.meta + (farolAceso ? "  -  vá até o farol!" : "");
        textoVida.text = "Vida: " + jogador.vida;
    }
}
