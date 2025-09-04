
namespace EventHandlerProject.Entities
{
	public interface IShoppingCart
	{
		List<ShopItem> ItemsInCart { get; }
	}

	public class ShoppingCart : IShoppingCart
	{
		public List<ShopItem> ItemsInCart { get; }

		public ShoppingCart()
		{
			ItemsInCart = new List<ShopItem>();
		}
	}
}
