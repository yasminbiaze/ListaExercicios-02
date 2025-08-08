internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("************************** Atividade 01 *************************");

        //Criando uma lista de strings
        List<string> tarefa = new List<string>();
        tarefa.Add("Estudar");
        tarefa.Add("Ler um livro");
        tarefa.Add("Fazer exercícios");
        tarefa.Add("Praticar programação");
        tarefa.Add("Cozinhar algo novo");

        tarefa.Insert(2, "Organizar a casa");

        tarefa[4] = "Cozinhar uma receita nova";

        bool achou = tarefa.Contains("Ler um livro");

        if (achou)
            Console.WriteLine("\nA tarefa existe");
        else
            Console.WriteLine("\nA tarefa não existe");

        tarefa.Remove("Fazer exercícios");

        foreach (string item in tarefa)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine("************************** Atividade 02 *************************");
        Dictionary<string, string> agenda = new Dictionary<string, string>();

        agenda.Add("Anna", "998478197");
        agenda.Add("Yas", "991050913");
        agenda.Add("Justen", "991030456");
        agenda.Add("Bia", "998026024");
        agenda.Add("Pedro", "996905957");

        Console.WriteLine("\nImprimindo os valores do 'Dictionary' na tela com KeyValuePair()");
        foreach (KeyValuePair<string, string> item in agenda)
        {
            // Imprimir chave e valor do dicionário
            Console.WriteLine($"Chave: {item.Key}, Valor: {item.Value}");
        }

        //Alterando o telefone de um contato
        Console.WriteLine("\nAlterando o contato do 'Dictionary'");
        agenda["Pedro"] = "998389024";
        foreach (var item in agenda)
        {
            // Imprimir chave e valor do dicionário
            Console.WriteLine($"Chave: {item.Key}, Valor: {item.Value}");
        }

        //Exiba um contato procuirado 
        foreach (var item in agenda)
        {
            Console.WriteLine($"\nContato procurado: Chave: {item.Key}, Valor: {item.Value}");

        }


        // Excluindo um contato pelo nome
        Console.WriteLine("\nExcluindo um conatto pelo nome yas");
        agenda.Remove("Yas");
        foreach (var item in agenda)
        {
            // Imprimir chave e valor do dicionário
            Console.WriteLine($"Chave: {item.Key}, Valor: {item.Value}");
        }


        Console.WriteLine("************************** Atividade 03 *************************");
        Queue<string> fila = new Queue<string>();

        fila.Enqueue("Lara");
        fila.Enqueue("Luis");
        fila.Enqueue("Rayane");
        fila.Enqueue("Gabi");
        fila.Enqueue("Gisele");

        foreach (var pessoa in fila)
        {
            // Imprimir chave e valor do dicionário
            Console.WriteLine(pessoa);
        }

        // Tirar os elementos da fila
        string primeiroFila = fila.Dequeue();
        Console.WriteLine($"\n{primeiroFila} é o primeiro,e saiu da fila\n");
        foreach (var pessoa in fila)
        {
            // Imprimir chave e valor do dicionário
            Console.WriteLine(pessoa);
        }

        // Procurar por um elemento na fila
        bool estaFila = fila.Contains("Luis");

        if (estaFila)
            Console.WriteLine("\nLuis está na fila na posição 2");



    }
}