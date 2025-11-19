using GerenciadorTarefas.Models;
using GerenciadorTarefas.Service;
using System.Linq.Expressions;

namespace GerenciadorTarefas
{
    class Program
    {
        private static GerenciadorTarefasService _service = new GerenciadorTarefasService();
        static void Main(string[] args)
        {
            bool continuar = true;
            while (continuar)
            {
                Console.Clear();
                Console.WriteLine("=== GERENCIADOR DE TAREFAS ===");
                Console.WriteLine("1. Adicionar Tarefa");
                Console.WriteLine("2. Listar Todas as Tarefas");
                Console.WriteLine("3. Listar Todas as Tarefas Pendentes");
                Console.WriteLine("4. Marcar Tarefa como Concluída");
                Console.WriteLine("5. Excluir Tarefa");
                Console.WriteLine("6. Editar Tarefa");
                Console.WriteLine("7. Sair");
                Console.Write("\nEscolha uma opção: ");
                string? resultado = Console.ReadLine();


                switch (resultado)
                {
                    case "1":
                        AdicionarTarefa();
                        break;

                    case "2":
                        ExibirTodasTarefas();
                        break;

                    case "3":
                        ExibirTarefasPendentes();
                        break;

                    case "4":
                        MarcarTarefaConcluida();
                        break;

                    case "5":
                        ExcluirTarefa();
                        break;

                    case "6":
                        EditarTarefa();
                        break;

                    case "7":
                        continuar = false;
                        Console.WriteLine("Saindo... Até logo!");
                        break;

                    default:
                        Console.WriteLine("Opção inválida! Pressione qualquer tecla...");
                        Console.ReadKey();
                        break;

                }
            }

            static void AdicionarTarefa()
            {
                Console.Clear();
                Console.WriteLine("=== ADICIONAR TAREFA ===");


                Console.Write("Titulo da Tarefa : ");
                string? titulo = Console.ReadLine();


                Console.Write("Descrição da Tarefa : ");
                string? descricao = Console.ReadLine();

                Console.WriteLine("\nPrioridades:");
                Console.WriteLine("1. Baixa");
                Console.WriteLine("2. Normal");
                Console.WriteLine("3. Alta");
                Console.Write("Escolha a prioridade (1-3): ");
                Console.Write("Prioridade da Tarefa : ");
                string? prioridadeResult = Console.ReadLine();

                Prioridade prioridade;

                switch (prioridadeResult)
                {
                    case "1":
                        prioridade = Prioridade.Baixa;
                        break;

                    case "2":
                        prioridade = Prioridade.Media;
                        break;

                    case "3":
                        prioridade = Prioridade.Alta;
                        break;

                    default:
                        prioridade = Prioridade.Media;
                        break;
                }

                _service.AdicionarTarefa(titulo, descricao, prioridade);

                Console.WriteLine("Tarefa adicionada com sucesso !!!");
            }

            static void ExibirTodasTarefas()
            {
                Console.Clear();
                Console.WriteLine("=== EXIBINDO TODAS AS TAREFAS ===");

                var todasTarefas = _service.ObterTodasTarefas();

                foreach (var item in todasTarefas)
                {
                    string status = item.Concluida ? "✅" : "⏳";
                    Console.WriteLine($"{item.Id}. {status} {item.Titulo} - {item.Descricao} - Prioridade : {item.Prioridade}");
                }
                Console.WriteLine("Pressione qualquer tecla...");
                Console.ReadKey();
            }

            static void ExibirTarefasPendentes()
            {
                Console.Clear();
                Console.WriteLine("=== EXIBINDO TODAS AS TAREFAS PENDENTES ===");

                var todasPendentes = _service.ObterTarefasPendentes();

                foreach (var item in todasPendentes)
                {
                    string status = item.Concluida ? "✅" : "⏳";
                    Console.WriteLine($"{item.Id}. {status} {item.Titulo} - {item.Descricao} - Prioridade : {item.Prioridade}");
                }
                Console.WriteLine("Pressione qualquer tecla...");
                Console.ReadKey();
            }

            static void MarcarTarefaConcluida()
            {
                Console.Clear();
                Console.WriteLine("=== MARCAR TAREFA COMO CONCLUÍDA ===");


                var todasPendentes = _service.ObterTarefasPendentes();

                if (todasPendentes.Count == 0)
                {
                    Console.WriteLine("Não há tarefas pendentes!");
                    Console.ReadKey();
                    return;
                }

                foreach (var item in todasPendentes)
                {
                    string status = item.Concluida ? "✅" : "⏳";
                    Console.WriteLine($"{item.Id}. {status} {item.Titulo} - {item.Descricao} - Prioridade : {item.Prioridade}");
                }


                Console.Write("Qual tarefa você concluiu (ID) : ");
                if (int.TryParse(Console.ReadLine(), out int resposta))
                {
                    bool sucesso = _service.MarcarTarefaComoConcluida(resposta);

                    if (sucesso)
                    {
                        Console.WriteLine($"Tarefa ID : {resposta} concluida");
                    }
                    else
                    {
                        Console.WriteLine($"Erro: Tarefa ID {resposta} não encontrada ou já concluída!");
                    }
                }
                else
                {
                    Console.WriteLine("Erro: ID inválido! Digite apenas números.");
                }

                Console.WriteLine("Pressione qualquer tecla para continuar...");
                Console.ReadKey();

            }

            static void ExcluirTarefa()
            {
                Console.Clear();
                Console.WriteLine("=== EXCLUIR TAREFA :  ===");

                var todasTarefas = _service.ObterTodasTarefas();

                foreach (var item in todasTarefas)
                {
                    string status = item.Concluida ? "✅" : "⏳";
                    Console.WriteLine($"{item.Id}. {status} {item.Titulo} - {item.Descricao} - Prioridade : {item.Prioridade}");
                }

                Console.Write("QUAL TAREFA DESEJA EXCLUIR (ID) : ");
                if (int.TryParse(Console.ReadLine(), out int resposta))
                {
                    bool resultado = _service.ExcluirTarefa(resposta);

                    if (resultado)
                    {
                        Console.WriteLine($"Tarefa ID {resposta} excluida");
                    }
                    else
                    {
                        Console.WriteLine($"Tarefa ID {resposta} não encontrada");
                    }
                }
                else
                {
                    Console.WriteLine("Erro: ID inválido! Digite apenas números.");
                }

                Console.WriteLine("Pressione qualquer tecla para continuar...");
                Console.ReadKey();

            }

            static void EditarTarefa()
            {
                Console.Clear();
                Console.WriteLine("=== EDITAR TAREFA :  ===");

                var todasTarefas = _service.ObterTodasTarefas();

                foreach (var item in todasTarefas)
                {
                    string status = item.Concluida ? "✅" : "⏳";
                    Console.WriteLine($"{item.Id}. {status} {item.Titulo} - {item.Descricao} - Prioridade : {item.Prioridade}");
                }

                Console.WriteLine("Qual tarefa deseja editar (ID) : ");
                if (int.TryParse(Console.ReadLine(), out int id))
                {
                    Console.Write("Novo título: ");
                    string? novoTitulo = Console.ReadLine();

                    Console.Write("Nova descrição: ");
                    string? novaDescricao = Console.ReadLine();

                    Console.WriteLine("Nova prioridade:");
                    Console.WriteLine("1. Baixa");
                    Console.WriteLine("2. Media");
                    Console.WriteLine("3. Alta");
                    Console.Write("Escolha (1-3): ");

                    string? prioridadeInput = Console.ReadLine();
                    Prioridade novaPrioridade = Prioridade.Media;

                    switch (prioridadeInput)
                    {
                        case "1": 
                            novaPrioridade = Prioridade.Baixa;
                            break;
                        case "2":
                            novaPrioridade = Prioridade.Media;
                            break;
                        case "3":
                            novaPrioridade = Prioridade.Alta;
                            break;
                    }

                    bool resultado = _service.EditarTarefa(id, novoTitulo, novaDescricao, novaPrioridade);

                    if (resultado)
                    {
                        Console.WriteLine("Tarefa atualizada com sucesso !");
                    }
                    else
                    {
                        Console.WriteLine("ID invalido");
                    }

                }
                else
                {
                    Console.WriteLine("Digite apenas números.");
                }
                Console.WriteLine("Pressione qualquer tecla para continuar...");
                Console.ReadKey();
            }
        }
    }
}
