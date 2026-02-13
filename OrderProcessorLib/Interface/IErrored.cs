//
// IErrored : Interface for handling errors
//

using OrderProcessorLib.Event;

namespace OrderProcessorLib.Interface
{
	public interface IErrored
	{
		event ErroredEventHandler Errored;
	}
}
