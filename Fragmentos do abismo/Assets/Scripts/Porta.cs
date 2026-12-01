using UnityEngine;
using UnityEngine.SceneManagement;

public class Porta : MonoBehaviour
{
    [Header("Próxima fase")]
    [SerializeField] private int check;
    [SerializeField] private string nomeProximaFase;

    [Header("Sprites da porta")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite portaFechada;
    [SerializeField] private Sprite portaAberta;

    [Header("Caixa de Texto")]
    [SerializeField] private DialogData dialogData;

    private bool estaAberta = false;
    private bool carregandoCena = false;

    private void Start()
    {
        spriteRenderer.sprite = portaFechada;
    }

    private void Update()
    {
        if (!estaAberta && GameController.instance.totalScore >= check)
        {
            AbrirPorta();
        }
    }

    private void AbrirPorta()
    {
        estaAberta = true;
        spriteRenderer.sprite = portaAberta;

        Debug.Log("Porta aberta!");
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (!collider.CompareTag("Player"))
            return;

        if (carregandoCena)
            return;

        if (estaAberta)
        {
            if (string.IsNullOrEmpty(nomeProximaFase))
            {
                Debug.LogError("Nome da próxima fase não foi configurado!");
                return;
            }

            carregandoCena = true;

            Debug.Log("Iniciando carregamento: " + nomeProximaFase);

            AsyncOperation operacao =
                SceneManager.LoadSceneAsync(nomeProximaFase);

            if (operacao == null)
            {
                carregandoCena = false;
                Debug.LogError("Não foi possível carregar a próxima fase!");
            }
        }
        else
        {
            SistemaDialog.Instance.StartDialog(dialogData);
        }
    }
}
