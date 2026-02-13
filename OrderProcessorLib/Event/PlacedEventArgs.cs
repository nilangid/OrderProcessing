//
// PlacedEventArgs : Class for handling order placed event args
//

namespace OrderProcessorLib.Event
{
	public delegate void PlacedEventHandler(PlacedEventArgs e);
	public class PlacedEventArgs
	{
		#region Ctor
		public PlacedEventArgs(string code, decimal price)
		{
			Code = code;
			Price = price;
		}
		#endregion

		#region Properties
		public string Code { get; }
		public decimal Price { get; }
		#endregion
	}
}
