//
// IPlaced : Interface for handling placed event
//

using OrderProcessorLib.Event;

namespace OrderProcessorLib.Interface
{
	public interface IPlaced
	{
		event PlacedEventHandler Placed;
	}
}
