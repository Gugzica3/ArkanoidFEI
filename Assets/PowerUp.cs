using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public enum TipoPowerUp { VidaExtra, PaddleMaior, BolaRapida }

    [Header("Configuracao")]
    public TipoPowerUp tipo = TipoPowerUp.VidaExtra;
    public float velocidadeQueda = 3f;
    public float duracaoPaddleMaior = 8f;
    public float fatorAumentoPaddle = 1.6f;
    public float boostVelocidadeBola = 1.5f;

    [Header("Cores")]
    public Color corVidaExtra   = new Color(0.1f, 1f, 0.3f);
    public Color corPaddleMaior = new Color(0.1f, 0.6f, 1f);
    public Color corBolaRapida  = new Color(1f, 0.4f, 0f);

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = tipo switch
            {
                TipoPowerUp.VidaExtra    => corVidaExtra,
                TipoPowerUp.PaddleMaior  => corPaddleMaior,
                TipoPowerUp.BolaRapida   => corBolaRapida,
                _                        => Color.white
            };
        }

        if (rb != null)
            rb.linearVelocity = new Vector2(0f, -velocidadeQueda);
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.CompareTag("Paddle"))
        {
            AudioManager.Instance?.TocarPowerUp();
            AplicarEfeito(outro.gameObject);
            Destroy(gameObject);
        }

        if (outro.CompareTag("MorteZona"))
            Destroy(gameObject);
    }

    void AplicarEfeito(GameObject paddleObj)
    {
        switch (tipo)
        {
            case TipoPowerUp.VidaExtra:
                GameManager gm = FindAnyObjectByType<GameManager>();
                if (gm != null) gm.GanharVida();
                break;

            case TipoPowerUp.PaddleMaior:
                PaddleController pc = paddleObj.GetComponent<PaddleController>();
                if (pc != null) pc.AplicarAumento(fatorAumentoPaddle, duracaoPaddleMaior);
                break;

            case TipoPowerUp.BolaRapida:
                BallController bc = FindAnyObjectByType<BallController>();
                if (bc != null) bc.AplicarBoost(boostVelocidadeBola);
                break;
        }
    }
}
