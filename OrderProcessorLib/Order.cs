//
// Order : Class provide implementation of IOrder.
//

using OrderProcessorLib.Event;
using OrderProcessorLib.Interface;

namespace OrderProcessorLib
{
	public enum OrderStatus
	{
		NotPlaced,
		Placed,
		Errored
	}

	public class Order : IOrder
	{
		#region Private
		private IOrderService _orderService;
		private readonly object _locker = new object();
		#endregion

		#region Ctor
		public Order(string code, decimal limitPrice, int quantity, IOrderService orderService)
		{
			Code = code;
			LimitPrice = limitPrice;
			Quantity = quantity;
			_orderService = orderService;
			Status = OrderStatus.NotPlaced;
		}
		#endregion

		#region Properties
		public OrderStatus Status { get; private set; }	
		public decimal LimitPrice { get; private set; }
		public int Quantity { get; private set; }
		public string Code { get; private set; }
		public event PlacedEventHandler Placed;
		public event ErroredEventHandler Errored;
		#endregion

		#region Method
		public void RespondToTick(string code, decimal price)
		{
			lock (_locker)
			{
				if (string.Compare(code, Code) != 0 ||
					Status == OrderStatus.Placed ||
					Status == OrderStatus.Errored)
				{
					return;
				}
				if (price <= 0)
				{
					RaiseError(code, price, "Incoming price less than or equal to zero.");
					return;
				}
				if (LimitPrice <= 0)
				{
					RaiseError(code, LimitPrice, "Limit price less than or equal to zero.");
					return;
				}
				if (price < LimitPrice)
				{
					_orderService.Buy(code, Quantity, price);
					Status = OrderStatus.Placed;
					Placed?.Invoke(new PlacedEventArgs(code, price));
				}
			}
		}
		#endregion

		#region Private Method
		private void RaiseError(string code, decimal price, string errorMessage)
		{
			Status = OrderStatus.Errored;
			Errored?.Invoke(new ErroredEventArgs(code, price, new OrderExecuteException(errorMessage)));
		}
		#endregion
	}
}
