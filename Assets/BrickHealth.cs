using UnityEngine;

public class BrickHealth : MonoBehaviour
{
    [Header("Resistencia")]
    [Range(1, 5)]
    public int vidaMaxima = 1;

    [Header("Power-up")]
    public bool blocoEspecial = false;
    public GameObject[] prefabsPowerUp;

    [Header("Cores por vida restante")]
    public Color cor3 = new Color(0.2f, 0.8f, 0.2f);
    public Color cor2 = new Color(1f, 0.6f, 0f);
    public Color cor1 = new Color(0.9f, 0.1f, 0.1f);

    [Header("Pontuacao")]
    public int pontosPorDestruicao = 100;

    private int vidaAtual;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        vidaAtual = vidaMaxima;
        spriteRenderer = GetComponent<SpriteRenderer>();
        AtualizarCor();
    }

    public void ReceberDano()
    {
        vidaAtual--;

        if (vidaAtual <= 0)
        {
            GameManager gm = FindAnyObjectByType<GameManager>();
            if (gm != null)
                gm.AdicionarPontos(pontosPorDestruicao * vidaMaxima);

            AudioManager.Instance?.TocarQuebraBloco();

            if (blocoEspecial && prefabsPowerUp != null && prefabsPowerUp.Length > 0)
            {
                int indice = Random.Range(0, prefabsPowerUp.Length);
                Instantiate(prefabsPowerUp[indice], transform.position, Quaternion.identity);
            }

            Destroy(gameObject);
        }
        else
        {
            AtualizarCor();
        }
    }

    void AtualizarCor()
    {
        if (spriteRenderer == null) return;

        switch (vidaAtual)
        {
            case 3:  spriteRenderer.color = cor3; break;
            case 2:  spriteRenderer.color = cor2; break;
            case 1:  spriteRenderer.color = cor1; break;
            default:
                float t = (float)vidaAtual / vidaMaxima;
                spriteRenderer.color = Color.Lerp(cor1, cor3, t);
                break;
        }
    }
}
