using UnityEngine;

public class WallsSetup : MonoBehaviour
{
    [Header("Arraste os objetos aqui")]
    public GameObject paredeCima;
    public GameObject paredeEsquerda;
    public GameObject paredeDireita;
    public GameObject morteZona;

    [Header("Espessura das paredes")]
    public float espessura = 1f;

    void Awake()
    {
        ConfigurarParedes();
    }

    void ConfigurarParedes()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        float alturaMetade = cam.orthographicSize;
        float larguraMetade = alturaMetade * cam.aspect;
        float borda = espessura / 2f;

        if (paredeCima != null)
        {
            paredeCima.transform.position = new Vector3(0f, alturaMetade + borda, 0f);
            paredeCima.transform.localScale = new Vector3(larguraMetade * 2f + espessura * 2f, espessura, 1f);
        }

        if (paredeEsquerda != null)
        {
            paredeEsquerda.transform.position = new Vector3(-(larguraMetade + borda), 0f, 0f);
            paredeEsquerda.transform.localScale = new Vector3(espessura, alturaMetade * 2f + espessura * 2f, 1f);
        }

        if (paredeDireita != null)
        {
            paredeDireita.transform.position = new Vector3(larguraMetade + borda, 0f, 0f);
            paredeDireita.transform.localScale = new Vector3(espessura, alturaMetade * 2f + espessura * 2f, 1f);
        }

        if (morteZona != null)
        {
            morteZona.transform.position = new Vector3(0f, -(alturaMetade + borda), 0f);
            morteZona.transform.localScale = new Vector3(larguraMetade * 2f + espessura * 2f, espessura, 1f);
        }

        PaddleController paddle = FindAnyObjectByType<PaddleController>();
        if (paddle != null)
        {
            float metadePaddle = paddle.transform.localScale.x / 2f;
            paddle.limiteEsquerda = -(larguraMetade - metadePaddle);
            paddle.limiteDireita  =  (larguraMetade - metadePaddle);
        }
    }
}
