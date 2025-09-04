using EventHandlerProject.Entities;
using EventHandlerProject.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventHandlerProject
{
	public interface IOrderManagementSystem<TCustomer>
	{
		void CreateOrder(TCustomer customer);
	}

	public class OrderManagementSystem<TCustomer> : IOrderManagementSystem<TCustomer>
		where TCustomer : ICustomer
	{
		public event EventHandler<OrderEventArgs<IOrder<TCustomer>>>? OrderHandler;
		public OrderManagementSystem() { }

		public void CreateOrder(TCustomer customer)
		{
			var order = new Order<TCustomer>(customer);
			var orderEventArgs = new OrderEventArgs<IOrder<TCustomer>>(order);
			OrderHandler?.Invoke(this, orderEventArgs);
		}
	}
}
