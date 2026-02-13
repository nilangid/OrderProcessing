//
// IOrder : Interface for handling orders
//

namespace OrderProcessorLib.Interface
{
	public interface IOrder : IPlaced, IErrored
	{
		void RespondToTick(string code, decimal price);
	}
}
