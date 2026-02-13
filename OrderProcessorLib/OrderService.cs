using System;
using OrderProcessorLib.Interface;

//
// OrderService : Class provide implementation of IOrderService.
//

namespace OrderProcessorLib
{
	public class OrderService : IOrderService
	{
		public void Buy(string code, int quantity, decimal price)
		{
			Console.WriteLine($"Buying {quantity} of {code} @ {price}");
		}

		public void Sell(string code, int quantity, decimal price)
		{
			Console.WriteLine($"Selling {quantity} of {code} @ {price}");
		}
	}
}
