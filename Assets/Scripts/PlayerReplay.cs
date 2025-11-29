using UnityEngine;
public class PlayerReplay : MonoBehaviour
{
    [SerializeField] public float velocidade = 5f;
    [SerializeField] public float velocidadeReplay = 6f;
    Vector3 posicaoInicial;
    Fila fila = new Fila();
    bool reproduzindo = false;
    bool primeiroMovimento = true;
    [SerializeField] float delay = 0.05f;
    float contador = 0f;

    public void Cima(float velocidade)
    {
        transform.position += new Vector3(0, velocidade * Time.deltaTime, 0);
    }
    public void Baixo(float velocidade)
    {
        transform.position -= new Vector3(0, velocidade * Time.deltaTime, 0);
    }
    public void Direita(float velocidade)
    {
        transform.position += new Vector3(velocidade * Time.deltaTime, 0, 0);
    }
    public void Esquerda(float velocidade)
    {
        transform.position -= new Vector3(velocidade * Time.deltaTime, 0, 0);
    }
    void start()
    {
        posicaoInicial = transform.position;
    }

    void Update()
    {
        if (primeiroMovimento && !reproduzindo)
        {
            posicaoInicial = transform.position;
            primeiroMovimento = false;
        }
        if(!reproduzindo)
        {
            if (Input.GetKey(KeyCode.W))
            {
                Cima(velocidade);
                fila.Enfileirar("W");
            }
            if (Input.GetKey(KeyCode.S))
            {
                Baixo(velocidade);
                fila.Enfileirar("S");
            }
            if (Input.GetKey(KeyCode.A))
            {
                Esquerda(velocidade);
                fila.Enfileirar("A");
            }  
            if (Input.GetKey(KeyCode.D))
            {
                Direita(velocidade);
                fila.Enfileirar("D");
            }

            if (Input.GetKeyDown(KeyCode.E))
            {
                transform.position = posicaoInicial;
                reproduzindo = true;
                contador = 0;
            }
        }
        else if(reproduzindo)
        {
            contador += Time.deltaTime;

            if (contador >= delay)
            {
                contador = 0f;

                if (fila.Vazia())
                {
                    primeiroMovimento = true;
                    reproduzindo = false;
                    fila.Limpar();
                }

                string acao = fila.Desenfileirar();

                if (acao == "W") Cima(velocidadeReplay);
                if (acao == "S") Baixo(velocidadeReplay);
                if (acao == "A") Esquerda(velocidadeReplay);
                if (acao == "D") Direita(velocidadeReplay);
            }
        }
    }
}