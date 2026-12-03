using UnityEngine;

public class AtackPlayer : MonoBehaviour
{
    private jogador jogador;
    public Animator animator;
    public Transform ataquePoint;                               
    public float ataqueRanger = 0.5f;                          
    public LayerMask inimigoLayers;                             

    private int combo;                                          
    private float comboTime;                                   
    public float startComboTime = 1.5f;                        
    private bool podeAtacar = true;                             

    [Header ("Sons dos ataques")]
    [SerializeField] private AudioClip somAtaque1;
    [SerializeField] private AudioClip somAtaque2;
    [SerializeField] private AudioClip somAtaque3;
    
    

    void Start()
    {
        jogador = GetComponent<jogador>();
    }

    void Update()
    {
        if(comboTime > 0)                                       
        {
            comboTime -= Time.deltaTime;                       
        }
        else
        {
            combo = 0;                                         
        }

        if((Input.GetKeyDown(KeyCode.K) || Input.GetKeyDown(KeyCode.JoystickButton2)) && podeAtacar)                         
        {
            Ataque();                                           
        }
    }

    
    void Ataque() 
    {
        podeAtacar = false;                                   
        jogador.atacando = true;
        combo++;

        comboTime = startComboTime;                             

        if(combo > 3)                                       
        {
            combo = 1;                                          
        }

        if(combo == 1)                                          
        {   
            animator.SetTrigger("Atack01");                     
            AudioManager.Instance.TocarSomSFXJogador(somAtaque1);
        }

        if(combo == 2)                                         
        {
            animator.SetTrigger("Atack02");                     
            AudioManager.Instance.TocarSomSFXJogador(somAtaque2);
        }

        if(combo == 3)                                         
        {
            animator.SetTrigger("Atack03");                     
            AudioManager.Instance.TocarSomSFXJogador(somAtaque3);
        }



        
        Collider2D[] hitInimigos = Physics2D.OverlapCircleAll(ataquePoint.position, ataqueRanger, inimigoLayers);

        
        foreach(Collider2D inimigo in hitInimigos)                      
        {

            Boss boss = inimigo.GetComponent<Boss>();

            if (boss != null)
            {
                boss.ReceberDano(1);
            }
            else
            {
                MorteInimigo morte = inimigo.GetComponent<MorteInimigo>();

                if (morte == null)
                    continue;

                bool recebeuDano = morte.danoInimigo(1);

                if (!recebeuDano)
                    continue;
                }

                Vector2 direcaoKnockback = (inimigo.transform.position - transform.position).normalized;

                KBInimigo knockback = inimigo.GetComponent<KBInimigo>();

                if(knockback != null)
                {
                    knockback.AplicarKnockback(direcaoKnockback);
                }
        }

        Invoke(nameof(liberarAtaque), 0.4f);                           
    }

    private void liberarAtaque()
    {
        podeAtacar = true;
        jogador.atacando = false;
    }

    
    /*private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(ataquePoint.position, ataqueRanger);
    }*/
}
