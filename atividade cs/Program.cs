using System;

class Program
{
    static void Main(string[] args)
    {
        Tarefa tarefa1 = new TarefaPessoal("Arrumar o quarto", "Casa");

        Tarefa tarefa2 = new TarefaEscolar(
            "Fazer atividade",
            "C#",
            new DateTime(2026, 12, 10)
        );

        tarefa1.ExibirDados();

        Console.WriteLine();

        tarefa2.ExibirDados();

        Console.WriteLine();

        tarefa1.MarcarComoConcluida();

        Console.WriteLine("Depois de concluir:");

        tarefa1.ExibirDados();

        Console.ReadKey();
    }
}