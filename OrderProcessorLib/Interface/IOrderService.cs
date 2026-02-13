//
// IOrderService : Interface for handling buy and sell
//

namespace OrderProcessorLib.Interface
{
	public interface IOrderService
	{
		void Buy(string code, int quantity, decimal price);

		void Sell(string code, int quantity, decimal price);
	}
}
