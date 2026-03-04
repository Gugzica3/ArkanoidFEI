using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class TelaDerrota : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI textoPontuacao;
    public TextMeshProUGUI textoMensagem;

    private string[] mensagens = new string[]
    {
        "Nao desista! Tente novamente!",
        "Quase la! Voce consegue!",
        "A pratica leva a perfeicao!",
        "Da proxima vez vai ser diferente!"
    };

    void Start()
    {
        int pontos = PlayerPrefs.GetInt("PontuacaoFinal", 0);

        if (textoPontuacao != null)
            textoPontuacao.text = "Pontuacao " + pontos;

        if (textoMensagem != null)
            textoMensagem.text = mensagens[Random.Range(0, mensagens.Length)];
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.R))
            TentarNovamente();
    }

    public void TentarNovamente()
    {
        PlayerPrefs.DeleteKey("PontuacaoFinal");
        PlayerPrefs.DeleteKey("PontuacaoAtual");
        PlayerPrefs.DeleteKey("VidasAtuais");
        SceneManager.LoadScene("Apresentacao");
    }

    public void Sair()
    {
        Application.Quit();
    }
}
