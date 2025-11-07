using BankHSE.Application.Commands;
using BankHSE.Application.UI;
using BankHSE.Infrastructure.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace BankHSE;

/// <summary>
/// Главный класс приложения. Точка входа в программу.
/// </summary>
class Program
{
    /// <summary>
    /// Точка входа в приложение.
    /// </summary>
    /// <param name="args">Аргументы командной строки</param>
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        
        var host = Host.CreateDefaultBuilder(args)
            .ConfigureServices(services =>
            {
                services.AddBankHSE();
            })
            .Build();

        var serviceProvider = host.Services;
        var commandProcessor = serviceProvider.GetRequiredService<CommandProcessor>();
        var menuUI = new MenuUI();

        RunApplication(commandProcessor, menuUI);
    }

    private static void RunApplication(CommandProcessor commandProcessor, MenuUI menuUI)
    {
        while (true)
        {
            menuUI.ClearScreen();
            menuUI.ShowHeader();
            menuUI.ShowMenu();

            Console.Write("\nВаш выбор: ");
            var choice = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(choice))
            {
                Console.WriteLine("❌ Ошибка: Введите число.");
                menuUI.WaitForUser();
                continue;
            }

            if (choice.Trim() == "0")
            {
                Console.WriteLine("\n👋 До свидания!");
                break;
            }

            commandProcessor.Process(choice.Trim());
            menuUI.WaitForUser();
        }
    }
}