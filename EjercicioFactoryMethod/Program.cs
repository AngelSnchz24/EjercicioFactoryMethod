using System;
using EjercicioFactoryMethod.Fabricas;
using EjercicioFactoryMethod.Interfaces;

namespace EjercicioFactoryMethod
{
	class Program
	{
		static void Main(string[] args)
		{
			Console.WriteLine("====== BIENVENIDO AL SISTEMA DE MONEDAS EN UN FACTORY METHOD ======");
			Console.WriteLine("Monedas validas en el sistema: USD, EUR y BTC");
			Console.WriteLine("===================================================================");

			string[] solicitudes = { "USD", "EUR", "BTC", "MXN" };

			foreach (var solicitud in solicitudes)
			{
				Console.WriteLine($"\n>> Solicitando la creacion de la moneda: {solicitud}");

				try
				{
					IMoneda miMoneda = MonedaFactory.CrearMoneda(solicitud);
					miMoneda.MostrarDetalles();
				}
				catch (ArgumentException ex)
				{
					Console.ForegroundColor = ConsoleColor.Red;
					Console.WriteLine($"Error: {ex.Message}");
					Console.ResetColor();
				}
			}
			Console.WriteLine("Presione cualquier tecla para salir...");
			Console.ReadKey();
		}
	}
}