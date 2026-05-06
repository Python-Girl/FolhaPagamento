using System;
using System.Collections.Generic;

class Funcionario
{
    public string Nome;
    public int Idade;
    public double SalarioBruto;
    public int AnosEmpresa;
    public double SalarioLiquido;
}

class Program
{
    static void Main()
    {
        List<Funcionario> funcionarios = new List<Funcionario>();
        string continuar;

        do
        {
            Funcionario f = new Funcionario();

            try
            {
                Console.Write("\nNome: ");
                f.Nome = Console.ReadLine();

                Console.Write("Idade: ");
                f.Idade = int.Parse(Console.ReadLine());

                Console.Write("Salário bruto (R$): ");
                f.SalarioBruto = double.Parse(Console.ReadLine());

                Console.Write("Anos na empresa: ");
                f.AnosEmpresa = int.Parse(Console.ReadLine());

                // Desconto de 10%
                double desconto = f.SalarioBruto * 0.10;

                // Bônus
                double bonus = (f.AnosEmpresa > 5) ? 200 : 0;

                // Salário líquido
                f.SalarioLiquido = f.SalarioBruto - desconto + bonus;

                funcionarios.Add(f);
            }
            catch
            {
                Console.WriteLine("⚠️ Entrada inválida! Tente novamente.");
            }

            Console.Write("\nDeseja cadastrar outro funcionário? (s/n): ");
            continuar = Console.ReadLine().ToLower();

        } while (continuar == "s");

        // Exibir resultados
        Console.WriteLine("\n--- LISTA DE FUNCIONÁRIOS ---");

        foreach (var f in funcionarios)
        {
            Console.WriteLine($"\nNome: {f.Nome}");
            Console.WriteLine($"Idade: {f.Idade}");
            Console.WriteLine($"Salário Bruto: R$ {f.SalarioBruto:F2}");
            Console.WriteLine($"Salário Líquido: R$ {f.SalarioLiquido:F2}");
        }
    }
}