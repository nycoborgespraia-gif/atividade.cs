using System;

public class TarefaEscolar : Tarefa
{
    public string Materia { get; set; }
    public DateTime DataEntrega { get; set; }

    public TarefaEscolar(string descricao, string materia, DateTime data)
        : base(descricao)
    {
        Materia = materia;
        DataEntrega = data;
    }

    public override void ExibirDados()
    {
        base.ExibirDados();
        Console.WriteLine("Materia: " + Materia);
        Console.WriteLine("Data: " + DataEntrega.ToShortDateString());
    }
}