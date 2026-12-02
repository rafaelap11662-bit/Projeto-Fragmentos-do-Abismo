using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameController : MonoBehaviour
{
    public int totalScore;
    public TextMeshProUGUI scoreText;
    public Transform checkpointAtual;
    public Transform checkpointInicial;

    public GameObject painelGameOver;
    public GameObject painelPauseMenu;
    public GameObject painelHUD;

    private bool pause = false;

    public bool temChave = false;

    public static GameController instance;

    public TextMeshProUGUI mortesText;
    public int mortes = 0;

    public BossArena bossArenaAtiva;

    [Header("Sons da Interface")]
    [SerializeField] private  AudioClip somBotao;
    [SerializeField] private  AudioClip somGameOver;

    
    void Start()
    {
        instance = this;

        checkpointAtual = checkpointInicial;
        UpdateMortesText();

        //ResetarSave();
        SalvarJogo(SceneManager.GetActiveScene().name);
    }
    
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) || (Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame))
        {
            AlternarPause();
        }
    }

    
    public void UpdateScoreText()
    {
        scoreText.text = totalScore.ToString();
    }


    public void UpdateMortesText()
    {
        mortesText.text = mortes + "/5";
    }


    public void SalvarJogo(string nomeFase)
    {
        int faseAtual = int.Parse(nomeFase.Replace("fase", ""));
        string faseSalva = PlayerPrefs.GetString("FaseSalva", "fase1"); 
        int progressoSalvo = int.Parse(faseSalva.Replace("fase", ""));

        if(faseAtual > progressoSalvo)
        {
            PlayerPrefs.SetString("FaseSalva", nomeFase);
            PlayerPrefs.Save();
        }
        Debug.Log("Jogo salvo! Fase atual: " + nomeFase);
    }


    public void ResetarSave()
    {
        PlayerPrefs.DeleteKey("FaseSalva");
        PlayerPrefs.Save();
    }


    public void RespawnPlayer(SistemaCoracao coracao) 
    {
        jogador jogador = coracao.GetComponent<jogador>();
        Rigidbody2D rb = coracao.GetComponent<Rigidbody2D>(); 
        AtackPlayer ataque = coracao.GetComponent<AtackPlayer>();
        
        coracao.vida = coracao.vidaMaxima; 
        coracao.transform.position = checkpointAtual.position;
 
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        
        jogador.KBCount = -1f;  
        jogador.isKnockRight = false;

        jogador.anim.SetBool("IsDead", false);
        jogador.anim.ResetTrigger("TakeDamage");
        jogador.enabled = true; 
        ataque.enabled = true;
        coracao.isDead = false;
    }


     public void registrarMorte() 
    {
        
        mortes++;
        UpdateMortesText();

        if (mortes >= 5)
        {
            if (bossArenaAtiva != null)
            {
                checkpointAtual = bossArenaAtiva.GetCheckpointBoss();
            }
        }
    }

    public void BotaoReiniciar() //Botao reiniciar do painel GameOver
    {
        Time.timeScale = 1f;

        if(bossArenaAtiva != null)
        {
            painelGameOver.SetActive(false);

            mortes = 0;
            UpdateMortesText();

            SistemaCoracao coracao = FindAnyObjectByType<SistemaCoracao>();

            if (coracao != null)
            {
                RespawnPlayer(coracao);
            }
            
            AudioManager.Instance.TocarMusica();
            AudioManager.Instance.TocarSomInterface(somBotao);

            bossArenaAtiva.ReiniciarBatalha();
            return;
        }
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); 

        if (AudioManager.Instance != null)
        AudioManager.Instance.TocarSomInterface(somBotao);
            
    }
    

    public void MostrarPainelGameOver()
    {
        painelGameOver.SetActive(true);
        painelPauseMenu.SetActive(false);

        Time.timeScale = 0f;

        if (AudioManager.Instance != null)
        AudioManager.Instance.TocarSomInterface(somGameOver);

        bool pausado = Time.timeScale == 0;
        AudioManager.Instance.PausarSonsContinuos(pausado);
    }


    public void AlternarPause() //botao Continuar do pause
    {
        pause = !pause;

        painelPauseMenu.SetActive(pause);
        painelHUD.SetActive(!pause);

        Time.timeScale = pause ? 0f : 1f; 

        if (Time.timeScale == 1f)
        {
            FindAnyObjectByType<jogador>().BloquearPulo(0.2f);
        }

        if (AudioManager.Instance != null)
        AudioManager.Instance.TocarSomInterface(somBotao);
        
        bool pausado = Time.timeScale == 0;
        AudioManager.Instance.PausarSonsContinuos(pausado);
    }

    
    public void BotaoMenu() //botao MENU do pause
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuPrincipal");

        if (AudioManager.Instance != null)
        AudioManager.Instance.TocarSomInterface(somBotao);
    }
}
