using EventHandlerProject.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventHandlerProject.Events
{
	public interface INotification<TOrder>
	{
		void OrderNotificationHandler(object? sender, OrderEventArgs<TOrder> e);
	}

	public class OrderNotification<TOrder> : INotification<TOrder> where TOrder : IOrder<ICustomer>
	{

		public void OrderNotificationHandler(object? sender, OrderEventArgs<TOrder> e)
		{
			var customer = e.Order.Customer;
			var shoppingItems = e.Order.ShoppingCart.ItemsInCart;
			var totalPrice = shoppingItems.Sum(item => item.Price);

			Console.WriteLine(string.Format("Order created by {0} ({1} {2})", customer.Name, nameof(customer.Id), customer.Id));
			Console.WriteLine(string.Format("Total price: {0}", totalPrice));
			Console.WriteLine("List of ordered items: ");

			foreach (var item in shoppingItems)
			{
				Console.WriteLine(item.GetShopItemDescripton());
			}
		}
	}
}
