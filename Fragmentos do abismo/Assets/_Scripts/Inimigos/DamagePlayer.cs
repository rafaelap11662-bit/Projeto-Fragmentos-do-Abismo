using UnityEngine;

public class DamagePlayer : MonoBehaviour
{
    [SerializeField] int dano;
    [SerializeField] private AudioClip somDoObjeto;

    void OnCollisionEnter2D(Collision2D collision)                              
    {
        if(collision.gameObject.tag =="Player")
    {
        jogador player = collision.gameObject.GetComponent<jogador>();

        
        if(player.isInvencivel)                                                   
            return;

        player.KBCount = player.KBTime;                                           

        if(collision.transform.position.x <= transform.position.x)                
        {
            player.isKnockRight = true;                                           
        }
        else
        {
            player.isKnockRight = false;                                          
        }

        player.receberDano(dano);                                                 

      

        if (player.coracao.vida <= 0) 
        {
            return;
        }

        player.anim.SetTrigger("TakeDamage");                                     

        StartCoroutine(player.Invencibilidade());                                 
    }
    }

    void OnTriggerEnter2D(Collider2D collision)                              
    {
        if(collision.gameObject.tag =="Player")
    {
        jogador player = collision.gameObject.GetComponent<jogador>();

        
        if(player.isInvencivel)                                                   
            return;

        player.KBCount = player.KBTime;                                           

        if(collision.transform.position.x <= transform.position.x)                
        {
            player.isKnockRight = true;                                           
        }
        else
        {
            player.isKnockRight = false;                                          
        }

        player.receberDano(dano);                                                 

        

        if (player.coracao.vida <= 0)
        {
            return;
        }
        
        player.anim.SetTrigger("TakeDamage");                                       

        StartCoroutine(player.Invencibilidade());                                 
    }
    }
}
