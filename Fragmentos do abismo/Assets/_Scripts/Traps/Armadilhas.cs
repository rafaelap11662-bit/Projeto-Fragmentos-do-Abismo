
using UnityEngine;

public class Armadilhas : MonoBehaviour
{
    [Header("Sons da armadilha")]
    [SerializeField] private AudioClip somAtivacao;
    [SerializeField] private bool iniciarSomAutomaticamente;
    [SerializeField] private AudioSource audioAtual;

    [Header("Configurações de áudio")]
    [SerializeField, Range(0f, 1f)] private float volume = 0.001f;
    [SerializeField] private float distanciaMinima = 10f;
    [SerializeField] private float distanciaMaxima = 20f;

    private void Awake()
    {
        if (audioAtual == null)
            audioAtual = GetComponent<AudioSource>();
    }

    private void Start()
    {
        if (iniciarSomAutomaticamente && somAtivacao != null)
        {
            IniciarSomContinuo();
        }
    }

    public void IniciarSomContinuo()
    {
        if (audioAtual == null || somAtivacao == null)
            return;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.TocarSomArmadilhaContinua( audioAtual, somAtivacao, volume, distanciaMinima, distanciaMaxima);
        }
    }

    public void PararSomContinuo()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PararSomArmadilha(audioAtual);
        }
    }

    public void TocarSomAtivacao()
    {
        if (audioAtual == null || somAtivacao == null)
            return;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.TocarSomArmadilha( audioAtual, somAtivacao, volume, distanciaMinima, distanciaMaxima);
        }
    }
}
