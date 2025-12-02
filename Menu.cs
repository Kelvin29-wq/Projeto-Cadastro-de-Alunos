using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CadastroAlunos
{
    public static class Menu //Public Class quer dizer que a Classe é pública, então pode ser usada em outro arquivo quando instanciada
    {
        public static void Exibir() //Exibir é o nosso MÉTODO
    {
        AlunoService service = new AlunoService(); //Instanciando a classe AlunoService
        string opcao = "";

        while (opcao != "4")
        {
            Console.Clear();
            Console.WriteLine("1 - Cadastrar Aluno");
            Console.WriteLine("2 - Listar Alunos");
            Console.WriteLine("3 - Remover Aluno");
            Console.WriteLine("4 - Sair");
            Console.Write("Digite a opção: ");

            opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    service.CadastrarAluno();
                    break;

                case "2":
                    service.ListarAlunos();
                    break;

                case "3":
                    service.RemoverAluno();
                    break;

                case "4":
                    Console.WriteLine("Saindo...");
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }

            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
    }
    }
}

public class AlunoService
{
    private List<string> cadastro = new List<string>();

    public void CadastrarAluno() //Método que será executado quando chamado
    {
        Console.WriteLine("Digite o nome do Aluno:");
        string nomeAluno = Console.ReadLine();
        cadastro.Add(nomeAluno);
    }

    public void ListarAlunos()  //Método que será executado quando chamado
    
    {
        Console.WriteLine("Listando os alunos da lista:");
        foreach (var aluno in cadastro)
        {
            Console.WriteLine(aluno);
        }
    }

    public void RemoverAluno()  //Método que será executado quando chamado
    {
        Console.WriteLine("Digite o nome do aluno que deseja remover:");
        string removerAluno = Console.ReadLine();

        if (cadastro.Contains(removerAluno))
        {
            cadastro.Remove(removerAluno);
            Console.WriteLine("Aluno removido com sucesso!");
        }
        else
        {
            Console.WriteLine("O nome digitado não está na lista.");
        }
    }
}

/*✔ public

todo mundo pode acessar

✔ private

só a classe pode acessar

✔ class

modelo/estrutura para criar objetos

✔ static

pertence à classe e não ao objeto

✔ void

não retorna valor
*/