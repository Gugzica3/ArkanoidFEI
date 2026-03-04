using UnityEngine;

public class PaddleController : MonoBehaviour
{
    [Header("Movimento")]
    public float velocidadeMaxima = 8f;
    public float aceleracao = 20f;
    public float desaceleracao = 15f;

    [Header("Limites da Tela")]
    public float limiteEsquerda = -11.5f;
    public float limiteDireita = 11.5f;

    private Rigidbody2D rb;
    private float velocidadeAtual = 0f;
    private Vector3 escalaOriginal;
    private Coroutine coroutinePaddle;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        escalaOriginal = transform.localScale;
    }

    void FixedUpdate()
    {
        float input = Input.GetAxisRaw("Horizontal");

        if (input != 0)
        {
            velocidadeAtual = Mathf.MoveTowards(velocidadeAtual, input * velocidadeMaxima, aceleracao * Time.fixedDeltaTime);
        }
        else
        {
            velocidadeAtual = Mathf.MoveTowards(velocidadeAtual, 0f, desaceleracao * Time.fixedDeltaTime);
        }

        Vector2 novaPosicao = rb.position + new Vector2(velocidadeAtual * Time.fixedDeltaTime, 0f);
        novaPosicao.x = Mathf.Clamp(novaPosicao.x, limiteEsquerda, limiteDireita);
        rb.MovePosition(novaPosicao);
    }

    public void AplicarAumento(float fator, float duracao)
    {
        if (coroutinePaddle != null)
            StopCoroutine(coroutinePaddle);
        coroutinePaddle = StartCoroutine(RotinaPaddleMaior(fator, duracao));
    }

    private System.Collections.IEnumerator RotinaPaddleMaior(float fator, float duracao)
    {
        transform.localScale = new Vector3(escalaOriginal.x * fator, escalaOriginal.y, escalaOriginal.z);
        yield return new WaitForSeconds(duracao);
        transform.localScale = escalaOriginal;
        coroutinePaddle = null;
    }
}
