using System;
using System.Collections.Generic;

class Program
{
    static Dictionary<string, DateTime> veiculos = new Dictionary<string, DateTime>();
    static decimal valorHora = 5.00m;
    static int toleranciaMinutos = 15;

    static void Main()
    {
        int opcao;

        do
        {
            Console.Clear();
            Console.WriteLine("=== SISTEMA DE ESTACIONAMENTO ===");
            Console.WriteLine("1 - Entrada de veículo");
            Console.WriteLine("2 - Saída de veículo");
            Console.WriteLine("3 - Consultar valores");
            Console.WriteLine("4 - Listar veículos");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha uma opção: ");

            if (!int.TryParse(Console.ReadLine(), out opcao))
            {
                Console.WriteLine("Opção inválida!");
                Pausa();
                continue;
            }

            switch (opcao)
            {
                case 1:
                    EntradaVeiculo();
                    break;

                case 2:
                    SaidaVeiculo();
                    break;

                case 3:
                    ConsultarValores();
                    break;

                case 4:
                    ListarVeiculos();
                    break;

                case 0:
                    Console.WriteLine("Encerrando sistema...");
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }

            if (opcao != 0)
                Pausa();

        } while (opcao != 0);
    }

    static void EntradaVeiculo()
    {
        Console.Write("Digite a placa do veículo: ");
        string placa = Console.ReadLine().ToUpper();

        if (string.IsNullOrWhiteSpace(placa))
        {
            Console.WriteLine("Placa inválida.");
            return;
        }

        if (veiculos.ContainsKey(placa))
        {
            Console.WriteLine("Este veículo já está estacionado.");
            return;
        }

        veiculos.Add(placa, DateTime.Now);
        Console.WriteLine("Veículo registrado com sucesso!");
    }

    static void SaidaVeiculo()
    {
        Console.Write("Digite a placa do veículo: ");
        string placa = Console.ReadLine().ToUpper();

        if (!veiculos.ContainsKey(placa))
        {
            Console.WriteLine("Veículo não encontrado.");
            return;
        }

        DateTime entrada = veiculos[placa];
        DateTime saida = DateTime.Now;

        TimeSpan tempo = saida - entrada;
        decimal valor = CalcularValor(tempo);

        veiculos.Remove(placa);

        Console.WriteLine($"Tempo estacionado: {tempo.TotalMinutes:F0} minutos");
        Console.WriteLine($"Valor a pagar: R$ {valor:F2}");
    }

    static decimal CalcularValor(TimeSpan tempo)
    {
        if (tempo.TotalMinutes <= toleranciaMinutos)
            return 0;

        int horas = (int)Math.Ceiling(tempo.TotalHours);
        return horas * valorHora;
    }

    static void ConsultarValores()
    {
        Console.WriteLine("=== TABELA DE PREÇOS ===");
        Console.WriteLine($"Valor por hora: R$ {valorHora:F2}");
        Console.WriteLine($"Tolerância: {toleranciaMinutos} minutos (gratuito)");
        Console.WriteLine("Cobrança por hora cheia após a tolerância.");
    }

    static void ListarVeiculos()
    {
        Console.WriteLine("=== VEÍCULOS ESTACIONADOS ===");

        if (veiculos.Count == 0)
        {
            Console.WriteLine("Nenhum veículo no estacionamento.");
            return;
        }

        foreach (var item in veiculos)
        {
            Console.WriteLine($"Placa: {item.Key} | Entrada: {item.Value}");
        }
    }

    static void Pausa()
    {
        Console.WriteLine("\nPressione qualquer tecla para continuar...");
        Console.ReadKey();
    }
}
