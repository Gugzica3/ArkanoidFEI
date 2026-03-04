using UnityEngine;
using UnityEngine.SceneManagement;

public class Apresentacao : MonoBehaviour
{
    void Start()
    {
        PlayerPrefs.DeleteKey("PontuacaoAtual");
        PlayerPrefs.DeleteKey("VidasAtuais");
        PlayerPrefs.DeleteKey("PontuacaoFinal");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
            IniciarJogo();
    }

    public void IniciarJogo()
    {
        SceneManager.LoadScene("Cena_1");
    }

    public void Sair()
    {
        Application.Quit();
    }
}
