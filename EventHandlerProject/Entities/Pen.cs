
namespace EventHandlerProject.Entities
{
	public class Pen : ShopItem
	{
		public string Brand { get; }
		public string Color { get; }
		public Pen(string brand, string color, decimal price) : base(price)
		{
			Brand = brand;
			Color = color;
		}

		public override string GetShopItemDescripton()
		{
			return string.Format("{0}, {1}={2}, {3}={4}", base.GetShopItemDescripton(), nameof(Brand), Brand, nameof(Color), Color);
		}
	}
}
