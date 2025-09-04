
using EventHandlerProject.Utils;

namespace EventHandlerProject.Entities
{
	public abstract class ShopItem
	{
		public int Id { get; init; }
		public decimal Price { get; init; }

		public ShopItem(decimal price)
		{
			Id = IdGenerator.GetItemId();
			Price = price;
		}

		public virtual string GetShopItemDescripton()
		{
			return string.Format("{0}: {1}={2}, {3}={4}", this.GetType().Name, nameof(Id), Id, nameof(Price), Price);
		}
	}
}
