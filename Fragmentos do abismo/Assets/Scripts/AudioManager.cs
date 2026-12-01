using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Fontes de áudio")]
    [SerializeField] private AudioSource musica;
    [SerializeField] private AudioSource backGround;
    [SerializeField] private AudioSource somJogador;
    [SerializeField] private AudioSource sfxJogador;
    [SerializeField] private AudioSource somInimigos;
    [SerializeField] private AudioSource somInterface;
    [SerializeField] private AudioSource somDoObjeto;
    [SerializeField] private AudioSource somBoss;

    [Header("Sons do jogador")]
    [SerializeField] private AudioClip somCorrida;
    [SerializeField] private AudioClip somPulo;
    [SerializeField] private AudioClip somPouso;
    [SerializeField] private AudioClip somHit;

    [Header("Sons do Background")]
    [SerializeField] private AudioClip somBackGround;

    [Header("Musicas")]
    [SerializeField] private AudioClip musicas;

    private AudioSource somArmadilha;
    private GameObject objetoSomArmadilha;


    private bool corridaBloqueada = false;

    private void Awake()
    {
        Instance = this;

        objetoSomArmadilha = new GameObject("SomArmadilha");
        somArmadilha = objetoSomArmadilha.AddComponent<AudioSource>();

        somArmadilha.spatialBlend = 1f;
        somArmadilha.rolloffMode = AudioRolloffMode.Linear;
        somArmadilha.dopplerLevel = 0f;
    }

    public void TocarSomSFXJogador(AudioClip som)
    {
        sfxJogador.PlayOneShot(som);
    }

    public void TocarSomInimigo(AudioClip som)
    {
        somInimigos.PlayOneShot(som);
    }

    public void TocarSomInterface(AudioClip som)
    {
        somInterface.PlayOneShot(som);
    }

    public void TocarSomBackGround(AudioClip som)
    {
        backGround.PlayOneShot(som);
    }
    public void TocarSomDoObjeto(AudioClip som)
    {
        somDoObjeto.PlayOneShot(som);
    }

    private void Start()
    {
        TocarBackGround();
        TocarMusica();
        
    }
    // =========================== Funções para controlar a música =======================

    public void TocarMusica()
    {
        if (musica == null || musica == null) 
            return;

        musica.clip = musicas;
        musica.loop = true;
        musica.Play();

        
    }
    
    // =========================== Funções para controlar o som do jogador =======================
    public void TocarCorrida()
    {
        if (!somJogador.isPlaying && somCorrida != null) 
        {
            somJogador.clip = somCorrida;
            somJogador.loop = true;
            somJogador.Play();
        }
    }

    public void PararCorrida()
    {
        if (somJogador.isPlaying)
        {
            somJogador.Stop();
            somJogador.loop = false;
        }
    }

    public void BloquearCorrida()
    {
        corridaBloqueada = true;
        PararCorrida();
    }

    public void LiberarCorrida()
    {
        corridaBloqueada = false;
    }

    public void TocarPulo()
     {
        if (somPulo != null)
            sfxJogador.PlayOneShot(somPulo);
    }

    public void TocarPouso()
    {
        if (somPouso != null)
            sfxJogador.PlayOneShot(somPouso);
    }
    
    public void TocarHit()
    {
        sfxJogador.PlayOneShot(somHit);
    }


// =========================== Função para tocar o som do Background =======================

    public void TocarBackGround()
    {
        if (somBackGround != null)
        {
            backGround.clip = somBackGround;
            backGround.loop = true;
            backGround.Play();
        }
    }

// =========================== Função para tocar o som das Armadilhas ==========================

    public void TocarSomArmadilha(AudioSource fonte, AudioClip som, float volume = 1f, float distanciaMinima = 10f, float distanciaMaxima = 20f)
    {
        if (fonte == null || som == null) return;

        fonte.spatialBlend = 1f;
        fonte.volume = volume;
        fonte.minDistance = distanciaMinima;
        fonte.maxDistance = distanciaMaxima;
        fonte.rolloffMode = AudioRolloffMode.Linear;
        fonte.dopplerLevel = 0f;

        fonte.PlayOneShot(som);
    }

    public void TocarSomArmadilhaContinua(AudioSource fonte, AudioClip som, float volume = 1f, float distanciaMinima = 10f, float distanciaMaxima = 20f)
    {
        if (fonte == null || som == null) return;

        fonte.clip = som;
        fonte.loop = true;
        fonte.playOnAwake = false;
        fonte.spatialBlend = 1f;
        fonte.volume = volume;
        fonte.minDistance = distanciaMinima;
        fonte.maxDistance = distanciaMaxima;
        fonte.rolloffMode = AudioRolloffMode.Linear;
        fonte.dopplerLevel = 0f;

        if (!fonte.isPlaying)
            fonte.Play();
    }

    public void PararSomArmadilha(AudioSource fonte)
    {
        if (fonte == null) return;

        fonte.Stop();
        fonte.loop = false;
    }

    // =========================== Função para tocar o som da UI (Interface) ==========================

    public void TocarCaixaTexto(AudioClip som)
    {
        somInterface.PlayOneShot(som);
    }

    // =========================== Função para pausar o som ==========================

    public void PausarSonsContinuos(bool pausar)
    {
        AudioSource[] sons = FindObjectsByType<AudioSource>();

        foreach (AudioSource som in sons)
        {
            if (som.loop)
            {
                if (pausar)
                    som.Pause();
                else
                    som.UnPause();
            }
        }
    }

    public void PararSonsDoJogo()
    {
        AudioSource[] sons = FindObjectsByType<AudioSource>();

        foreach (AudioSource som in sons)
        {
            if (som == musica || som == somInterface)
                continue;

            som.Stop();
        }
    }

    //========================== Função para tocar o som do Boss ==========================

    public void TocarMovimentoBoss(AudioClip som)
    {
        if (som == null || somBoss == null)
            return;

        if (somBoss.clip == som && somBoss.isPlaying)
            return;

        somBoss.Stop();
        somBoss.clip = som;
        somBoss.loop = true;
        somBoss.Play();   
    }

    public void PararMovimentoBoss()
    {
        if (somBoss != null)
            somBoss.Stop();
    }

    public void TocarSomBoss(AudioClip som)
    {
        if (som != null && somBoss != null)
            somBoss.PlayOneShot(som);
    }

    //========================== Função para tocar o som de objetos  ==========================

    public AudioSource TocarSomObjetos(AudioClip som, Transform posicao, float volume = 1f, float distanciaMinima = 10f, float distanciaMaxima = 20f)
    {

        GameObject objetoSom = new GameObject("SomContinuo");
        objetoSom.transform.position = posicao.position;
        objetoSom.transform.SetParent(posicao);
        AudioSource fonte = objetoSom.AddComponent<AudioSource>();

        fonte.clip = som;
        fonte.loop = true;
        fonte.playOnAwake = false;
        fonte.spatialBlend = 1f;
        fonte.volume = volume;
        fonte.minDistance = distanciaMinima;
        fonte.maxDistance = distanciaMaxima;
        fonte.rolloffMode = AudioRolloffMode.Linear;
        fonte.dopplerLevel = 0f;

        fonte.Play();

        return fonte;

    }

}