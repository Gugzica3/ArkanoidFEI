using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI")]
    public TextMeshProUGUI textoPontuacao;
    public TextMeshProUGUI textoVidas;
    public TextMeshProUGUI textoMensagem;

    [Header("Configuracoes")]
    public int vidasIniciais = 3;

    private int pontuacao = 0;
    private int vidas;
    private bool jogoTerminado = false;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        pontuacao = PlayerPrefs.GetInt("PontuacaoAtual", 0);
        vidas = PlayerPrefs.GetInt("VidasAtuais", vidasIniciais);
        AtualizarUI();
        MostrarMensagem("Pressione ESPACO para lancar!");
    }

    void Update()
    {
        if (!jogoTerminado)
            VerificarVitoria();
    }

    public void AdicionarPontos(int pontos)
    {
        pontuacao += pontos;
        PlayerPrefs.SetInt("PontuacaoAtual", pontuacao);
        AtualizarUI();
    }

    public void PerderVida()
    {
        vidas--;
        PlayerPrefs.SetInt("VidasAtuais", vidas);
        AtualizarUI();
        MostrarMensagem("Pressione ESPACO para lancar!");
        AudioManager.Instance?.TocarPerdeuVida();

        if (vidas <= 0)
        {
            jogoTerminado = true;
            IrParaDerrota();
        }
    }

    public void GanharVida()
    {
        vidas++;
        PlayerPrefs.SetInt("VidasAtuais", vidas);
        AtualizarUI();
    }

    void VerificarVitoria()
    {
        GameObject[] blocos = GameObject.FindGameObjectsWithTag("Brick");
        if (blocos.Length > 0) return;

        jogoTerminado = true;
        string cenaAtual = SceneManager.GetActiveScene().name;

        if (cenaAtual == "Cena_1")
        {
            PlayerPrefs.SetInt("PontuacaoAtual", pontuacao);
            PlayerPrefs.SetInt("VidasAtuais", vidas);
            SceneManager.LoadScene("Cena_2");
        }
        else if (cenaAtual == "Cena_2")
        {
            IrParaVitoria();
        }
    }

    void IrParaVitoria()
    {
        AudioManager.Instance?.TocarVitoria();
        PlayerPrefs.SetInt("PontuacaoFinal", pontuacao);
        PlayerPrefs.DeleteKey("PontuacaoAtual");
        PlayerPrefs.DeleteKey("VidasAtuais");
        SceneManager.LoadScene("Vitoria");
    }

    void IrParaDerrota()
    {
        AudioManager.Instance?.TocarDerrota();
        PlayerPrefs.SetInt("PontuacaoFinal", pontuacao);
        PlayerPrefs.DeleteKey("PontuacaoAtual");
        PlayerPrefs.DeleteKey("VidasAtuais");
        SceneManager.LoadScene("Derrota");
    }

    void AtualizarUI()
    {
        if (textoPontuacao != null)
            textoPontuacao.text = "Pontos " + pontuacao;

        if (textoVidas != null)
            textoVidas.text = "Vidas " + new string('v', vidas);
    }

    public void MostrarMensagem(string msg)
    {
        if (textoMensagem != null)
            textoMensagem.text = msg;
    }

    public void EsconderMensagem()
    {
        if (textoMensagem != null)
            textoMensagem.text = "";
    }

    public int GetPontuacao() => pontuacao;
    public int GetVidas() => vidas;
}
