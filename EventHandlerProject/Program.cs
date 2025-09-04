using EventHandlerProject;
using EventHandlerProject.Entities;
using EventHandlerProject.Events;

public class Program
{
	public static void Main(string[] args)
	{
		var orderManagementSystem = new OrderManagementSystem<ICustomer>();
		var notifier = new OrderNotification<IOrder<ICustomer>>();

		orderManagementSystem.OrderHandler += notifier.OrderNotificationHandler;

		var book1 = new Book("Dark Light", "John S Price", 2012, 19.99m);
		var book2 = new Book("Crypto Life", "Sarah M Pierce", 2021, 23.99m);
		var pen1 = new Pen("Pinco", "blue", 0.98m);

		var customer1 = new Customer("John", 24);


		customer1.AddShoppingCartItem(book1);
		customer1.AddShoppingCartItem(book2);
		customer1.AddShoppingCartItem(pen1);

		orderManagementSystem.CreateOrder(customer1);
	}
}