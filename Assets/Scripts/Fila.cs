using UnityEngine;

public class Fila
{
    private string[] dados = new string[5000];
    private int inicio = 0;
    private int fim = 0;

    public void Enfileirar(string valor)
    {
        dados[fim] = valor;
        fim++;
    }

    public string Desenfileirar()
    {
        if (Vazia()) return null;

        string v = dados[inicio];
        inicio++;
        return v;
    }

    public bool Vazia()
    {
        return inicio == fim;
    }

    public void Limpar()
    {
        inicio = 0;
        fim = 0;
    }
}
