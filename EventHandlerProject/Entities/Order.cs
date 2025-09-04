
using EventHandlerProject.Utils;

namespace EventHandlerProject.Entities
{
	public interface IOrder<TCustomer>
	{
		int Id { get; }
		TCustomer Customer { get; }
		IShoppingCart ShoppingCart { get; }
	}

	public class Order<TCustomer> : IOrder<TCustomer> where TCustomer : ICustomer
	{
		public int Id { get; }
		public TCustomer Customer { get; }
		public IShoppingCart ShoppingCart { get; }

		public Order(TCustomer customer)
		{	
			Id = IdGenerator.GenerateOrderId();
			Customer = customer;
			ShoppingCart = customer.GetShoppingCart();
		}
	}
}
