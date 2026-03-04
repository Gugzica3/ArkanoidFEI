using UnityEngine;

public class BallController : MonoBehaviour
{
    [Header("Velocidade")]
    public float velocidadeInicial = 5f;
    public float velocidadeMaxima = 14f;
    public float incrementoVelocidade = 0.25f;

    [Header("Referencias")]
    public Transform paddle;
    public GameManager gameManager;

    private Rigidbody2D rb;
    private bool emMovimento = false;
    private float velocidadeAtual;
    private Vector3 offsetPaddle = new Vector3(0f, 0.6f, 0f);

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        velocidadeAtual = velocidadeInicial;

        if (gameManager == null)
            gameManager = FindAnyObjectByType<GameManager>();

        if (paddle == null)
        {
            var p = GameObject.FindGameObjectWithTag("Paddle");
            if (p != null) paddle = p.transform;
        }

        ReiniciarNoPaddle();
    }

    void Update()
    {
        if (!emMovimento)
        {
            if (paddle != null)
                transform.position = paddle.position + offsetPaddle;

            if (Input.GetKeyDown(KeyCode.Space))
                LancarBola();
        }
    }

    void FixedUpdate()
    {
        if (!emMovimento) return;

        float speed = rb.linearVelocity.magnitude;

        if (speed < 0.5f)
        {
            rb.linearVelocity = new Vector2(0.5f, 1f).normalized * velocidadeAtual;
            return;
        }

        float vyAbs = Mathf.Abs(rb.linearVelocity.y);
        if (vyAbs < velocidadeAtual * 0.15f)
        {
            Vector2 vel = rb.linearVelocity;
            float direcaoY = (vel.y >= 0f) ? 1f : -1f;
            vel.y = velocidadeAtual * 0.25f * direcaoY;
            rb.linearVelocity = vel.normalized * velocidadeAtual;
        }
    }

    void LancarBola()
    {
        emMovimento = true;
        rb.linearVelocity = new Vector2(1f, 1.4f).normalized * velocidadeAtual;
    }

    void OnCollisionEnter2D(Collision2D colisao)
    {
        if (colisao.gameObject.CompareTag("Brick"))
        {
            BrickHealth brick = colisao.gameObject.GetComponent<BrickHealth>();
            if (brick != null)
                brick.ReceberDano();
            else
            {
                if (gameManager != null) gameManager.AdicionarPontos(100);
                Destroy(colisao.gameObject);
                AudioManager.Instance?.TocarQuebraBloco();
            }

            velocidadeAtual = Mathf.Min(velocidadeAtual + incrementoVelocidade, velocidadeMaxima);
            Invoke(nameof(ReaplicarVelocidade), 0.02f);

            if (gameManager != null) gameManager.EsconderMensagem();
            return;
        }

        if (colisao.gameObject.CompareTag("Paddle"))
        {
            ReflexoPaddle(colisao.transform);
            AudioManager.Instance?.TocarBatePaddle();
            return;
        }

        AudioManager.Instance?.TocarBateParede();
    }

    void ReflexoPaddle(Transform paddleTransform)
    {
        float paddleLargura = paddleTransform.localScale.x;
        float distancia = transform.position.x - paddleTransform.position.x;
        float fatorNormalizado = Mathf.Clamp(distancia / (paddleLargura / 2f), -1f, 1f);

        float angulo = Mathf.Lerp(160f, 20f, (fatorNormalizado + 1f) / 2f);
        float anguloRad = angulo * Mathf.Deg2Rad;

        Vector2 novaDirecao = new Vector2(Mathf.Cos(anguloRad), Mathf.Sin(anguloRad));
        rb.linearVelocity = novaDirecao * velocidadeAtual;
    }

    void ReaplicarVelocidade()
    {
        if (!emMovimento) return;

        if (rb.linearVelocity.magnitude < 0.5f)
            rb.linearVelocity = new Vector2(0.5f, 1f).normalized * velocidadeAtual;
        else
            rb.linearVelocity = rb.linearVelocity.normalized * velocidadeAtual;
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.CompareTag("MorteZona"))
        {
            if (gameManager != null)
                gameManager.PerderVida();
            ReiniciarNoPaddle();
        }
    }

    void ReiniciarNoPaddle()
    {
        emMovimento = false;
        velocidadeAtual = velocidadeInicial;
        rb.linearVelocity = Vector2.zero;

        if (paddle != null)
            transform.position = paddle.position + offsetPaddle;
        else
            transform.position = new Vector3(0f, -5.4f, 0f);
    }

    public void AplicarBoost(float boost)
    {
        velocidadeAtual = Mathf.Min(velocidadeAtual + boost, velocidadeMaxima);
        if (emMovimento)
            rb.linearVelocity = rb.linearVelocity.normalized * velocidadeAtual;
    }
}
