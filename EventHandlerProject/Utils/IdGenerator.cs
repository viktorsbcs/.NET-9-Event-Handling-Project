using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventHandlerProject.Utils
{
	public static class IdGenerator
	{
		private static int CustomerId = 0;
		private static int OrderId = 1000;
		private static int ItemId = 100;

		public static int GenerateCustomerId() => ++CustomerId;
		public static int GenerateOrderId() => ++OrderId;
		public static int GetItemId() => ++ItemId;
	}
}
