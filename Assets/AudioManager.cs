using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Sons e Volumes Individuais")]
    public AudioClip somBatePaddle;
    [Range(0f, 1f)] public float volumeBatePaddle = 1f;

    public AudioClip somBateParede;
    [Range(0f, 1f)] public float volumeBateParede = 1f;

    public AudioClip somQuebraBloco;
    [Range(0f, 1f)] public float volumeQuebraBloco = 1f;

    public AudioClip somPowerUp;
    [Range(0f, 1f)] public float volumePowerUp = 1f;

    public AudioClip somPerdeuVida;
    [Range(0f, 1f)] public float volumePerdeuVida = 1f;

    public AudioClip somVitoria;
    [Range(0f, 1f)] public float volumeVitoria = 1f;

    public AudioClip somDerrota;
    [Range(0f, 1f)] public float volumeDerrota = 1f;

    private AudioSource audioSource;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    public void TocarBatePaddle()  { if (somBatePaddle  != null) audioSource.PlayOneShot(somBatePaddle,  volumeBatePaddle);  }
    public void TocarBateParede()  { if (somBateParede  != null) audioSource.PlayOneShot(somBateParede,  volumeBateParede);  }
    public void TocarQuebraBloco() { if (somQuebraBloco != null) audioSource.PlayOneShot(somQuebraBloco, volumeQuebraBloco); }
    public void TocarPowerUp()     { if (somPowerUp     != null) audioSource.PlayOneShot(somPowerUp,     volumePowerUp);     }
    public void TocarPerdeuVida()  { if (somPerdeuVida  != null) audioSource.PlayOneShot(somPerdeuVida,  volumePerdeuVida);  }
    public void TocarVitoria()     { if (somVitoria     != null) audioSource.PlayOneShot(somVitoria,     volumeVitoria);     }
    public void TocarDerrota()     { if (somDerrota     != null) audioSource.PlayOneShot(somDerrota,     volumeDerrota);     }
}
