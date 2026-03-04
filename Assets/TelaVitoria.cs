using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class TelaVitoria : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI textoPontuacao;
    public TextMeshProUGUI textoParabens;

    void Start()
    {
        int pontos = PlayerPrefs.GetInt("PontuacaoFinal", 0);

        if (textoPontuacao != null)
            textoPontuacao.text = "Pontuacao Final " + pontos;

        if (textoParabens != null)
        {
            if (pontos >= 2000)
                textoParabens.text = "Incrivel! Pontuacao perfeita!";
            else if (pontos >= 1000)
                textoParabens.text = "Muito bem! Voce e um campeao!";
            else
                textoParabens.text = "Parabens! Voce venceu o jogo!";
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return))
            JogarNovamente();
    }

    public void JogarNovamente()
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
