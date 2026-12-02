
using UnityEngine;

public class Lava : MonoBehaviour
{
    [Header("Sons da Lava")]
    [SerializeField] private AudioClip somAtivacao;
    [SerializeField] private AudioSource audioAtual;

    [Header("Configurações de áudio")]
    [SerializeField, Range(0f, 1f)] private float volume = 0.001f;
    [SerializeField] private float distanciaMinima = 5f;
    [SerializeField] private float distanciaMaxima = 15f;

    private void Awake()
    {
        if (audioAtual == null)
            audioAtual = GetComponent<AudioSource>();
    }

    private void Start()
    {
        if (somAtivacao != null && AudioManager.Instance != null)
        {
            AudioManager.Instance.TocarSomArmadilhaContinua(audioAtual,somAtivacao,volume,distanciaMinima,distanciaMaxima);
        }
    }
}

