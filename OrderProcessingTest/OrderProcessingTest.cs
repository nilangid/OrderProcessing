using OrderProcessorLib;

namespace OrderProcessingTest
{
	[TestClass]
	public sealed class OrderProcessingTest
	{
		[TestMethod]
		public void TestBuyIsPlaced()
		{
			OrderService orderService = new OrderService();
			Order order = new Order("AAPL", 30.2m, 40, orderService);
			order.RespondToTick("AAPL", 28.4m);
			Assert.IsTrue(order.Status == OrderStatus.Placed);
		}

		[TestMethod]
		public void TestBuyIsNotPlaced()
		{
			OrderService orderService = new OrderService();
			Order order = new Order("AAPL", 30.2m, 40, orderService);
			order.RespondToTick("AAPL", 38.4m);
			Assert.IsTrue(order.Status == OrderStatus.NotPlaced);
		}

		[TestMethod]
		public void TestErrorIfPriceIsZero()
		{
			OrderService orderService = new OrderService();
			Order order = new Order("AAPL", 30.2m, 40, orderService);
			order.RespondToTick("AAPL", 0m);
			Assert.IsTrue(order.Status == OrderStatus.Errored);
		}

		[TestMethod]
		public void TestMulipleBuys()
		{
			OrderService orderService = new OrderService();
			Order order = new Order("AAPL", 30.2m, 40, orderService);
			int placedOrder = 0;
			order.Placed += (e) => placedOrder++;

			order.RespondToTick("AAPL", 34m);
			order.RespondToTick("AAPL", 31m);
			order.RespondToTick("AAPL", 25m);
			order.RespondToTick("AAPL", 24m);

			Assert.IsTrue(1 == placedOrder);
		}

		[TestMethod]
		public void TestMulipleBuysMultiThreaded()
		{
			OrderService orderService = new OrderService();
			Order order = new Order("AAPL", 30.2m, 40, orderService);
			int placedOrder = 0;
			order.Placed += (e) => placedOrder++;
			
			Parallel.For(1, 10, i =>
			{
				order.RespondToTick("AAPL", i);
			});

			Assert.IsTrue(1 == placedOrder);
		}
		[TestMethod]
		public void TestIfErrorHappensNoFurtherBuys()
		{
			OrderService orderService = new OrderService();
			Order order = new Order("AAPL", 30.2m, 40, orderService);
			
			int placedOrder = 0;
			bool errored = false;

			order.Placed += (e) => placedOrder++;
			order.Errored += (e) => errored = true;

			order.RespondToTick("AAPL", -23m);
			order.RespondToTick("AAPL", 23m);

			Assert.IsTrue(0 == placedOrder);
			Assert.IsTrue(errored);
		}
	}
}
