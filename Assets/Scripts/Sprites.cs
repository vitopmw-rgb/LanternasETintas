using UnityEngine;

public static class Sprites
{
    static Sprite circulo;

    public static Sprite Circulo()
    {
        if (circulo == null)
        {
            int tamanho = 128;
            float raio = tamanho / 2f;
            Texture2D tex = new Texture2D(tamanho, tamanho, TextureFormat.RGBA32, false);
            for (int x = 0; x < tamanho; x++)
            {
                for (int y = 0; y < tamanho; y++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(raio, raio));
                    float a = Mathf.Clamp01(raio - d);
                    tex.SetPixel(x, y, new Color(1, 1, 1, a));
                }
            }
            tex.Apply();
            circulo = Sprite.Create(tex, new Rect(0, 0, tamanho, tamanho), new Vector2(0.5f, 0.5f), tamanho);
        }
        return circulo;
    }

    public static GameObject Objeto(string nome, Color cor, float escala, int ordem, Transform pai = null)
    {
        GameObject go = new GameObject(nome);
        if (pai != null) go.transform.SetParent(pai, false);
        SpriteRenderer desenho = go.AddComponent<SpriteRenderer>();
        desenho.sprite = Circulo();
        desenho.color = cor;
        desenho.sortingOrder = ordem;
        go.transform.localScale = Vector3.one * escala;
        return go;
    }
}
