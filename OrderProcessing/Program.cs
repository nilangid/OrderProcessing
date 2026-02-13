using System;
using System.Threading;
using System.Threading.Tasks;

using OrderProcessorLib;
using OrderProcessorLib.Interface;

namespace OrderProcessing
{
	internal class Program
	{
		private const string _code = "AAPL";
		static void Main(string[] args)
		{
			var orderService = new OrderService();

			var order = new Order(_code, 51m, 50, orderService);

			order.Placed += e => Console.WriteLine($"Order Placed: {e.Code} @ {e.Price}");
			order.Errored += e => Console.WriteLine($"Order Errored: {e.Code} @ {e.Price}, {e.GetException().Message}");

			PlaceOrders(order);

			Console.WriteLine("Order processing complete.");
			Console.ReadLine();
		}

		static void PlaceOrders(IOrder order)
		{
			Task[] tasks = new Task[5];
			Random rnd = new Random();
			for (int i = 0; i < tasks.Length; i++)
			{
				tasks[i] = Task.Run(() =>
				{
					for (int j = 0; j < 3; j++)
					{
						decimal price = 50m + rnd.Next(-5, 5) ; 
						Console.WriteLine($"[Thread {Thread.CurrentThread.ManagedThreadId}] Tick: {_code} @ {price:F2}");
						order.RespondToTick(_code, price);
						Thread.Sleep(50); 
					}
				});
			}

			Task.WaitAll(tasks);
		}
	}
}
