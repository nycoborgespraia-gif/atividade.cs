using System;

public abstract class Tarefa
{
    public string Descricao { get; set; }
    public bool Concluida { get; set; }

    public Tarefa(string descricao)
    {
        Descricao = descricao;
        Concluida = false;
    }

    public void MarcarComoConcluida()
    {
        Concluida = true;
    }

    public virtual void ExibirDados()
    {
        Console.WriteLine("Descricao: " + Descricao);
        Console.WriteLine("Concluida: " + Concluida);
    }
}