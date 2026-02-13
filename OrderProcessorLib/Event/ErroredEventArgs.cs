//
// ErroredEventArgs : Class for handling error event args
//

using System;
using System.IO;

namespace OrderProcessorLib.Event
{
	public delegate void ErroredEventHandler(ErroredEventArgs e);
	public class ErroredEventArgs : ErrorEventArgs
	{
		#region Ctor
		public ErroredEventArgs(string code, decimal price, Exception ex) : base(ex)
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

	public class OrderExecuteException : Exception
	{
		public OrderExecuteException(string errorMessage) : base(errorMessage) 
		{
			
		}
	}
}
