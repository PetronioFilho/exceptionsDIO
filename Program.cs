using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        try
        {
            // Lê uma linha de entrada do usuário
            Console.WriteLine("Digite os nomes separados por vírgula:");
            string inputLine = Console.ReadLine();

            // Separa os nomes por vírgula, remove espaços e aspas extras
            var names = inputLine.Split(',')
                                 .Select(n => n.Trim().Trim('"'))
                                 .ToList();

            // Lista para armazenar nomes válidos
            var validNames = new List<string>();
            // Lista para armazenar mensagens de erro
            var errors = new List<string>();

            // Itera sobre cada nome processado
            foreach (var name in names)
            {
                try
                {
                    // TODO: Verifique se o nome é a string "null"
                    if (name == null)
                    {
                        errors.Add("Erro: nome nulo");
                    }
                    else if (name.Equals("null", StringComparison.OrdinalIgnoreCase))
                    {
                        errors.Add("Erro: nome nulo");
                    }
                    // TODO: Verifique se o nome está vazio ou contém apenas espaços
                    else if (string.IsNullOrWhiteSpace(name))
                    {
                        errors.Add("Erro: nome inválido");
                    }
                    else
                    {
                        validNames.Add(name);
                    }

                    // TODO: Se o nome passou pelas validações, adicione aos nomes válidos
                }
                catch (ArgumentNullException)
                {
                    errors.Add("Erro: nome nulo");
                }
                catch (ArgumentException)
                {
                    errors.Add("Erro: nome invalido");
                }
            }

            // Exibe a saída formatada
            // Se houver erros, mostra os nomes válidos e os erros
            if (errors.Any())
                Console.WriteLine($"{string.Join(", ", validNames)} / {string.Join(", ", errors)}");
            else
                // Caso contrário, mostra apenas os nomes válidos
                Console.WriteLine(string.Join(", ", validNames));
        }
        catch (Exception ex)
        {
            // Captura e exibe qualquer erro inesperado
            Console.WriteLine($"Erro inesperado: {ex.Message}");
        }
    }
}