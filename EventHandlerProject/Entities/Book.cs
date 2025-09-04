
namespace EventHandlerProject.Entities
{
	public class Book : ShopItem
	{
		public string Title { get; }
		public string Author { get; }
		public int PublishingYear { get; }

		public Book(string title, string author, int publishingYear, decimal price) : base(price)
		{
			Title = title;
			Author = author;
			PublishingYear = publishingYear;
		}

		public override string GetShopItemDescripton()
		{
			return string.Format("{0}, {1}={2}, {3}={4}, {5}={6}", base.GetShopItemDescripton(), nameof(Title), Title, nameof(Author), Author, nameof(PublishingYear), PublishingYear);
		}
	}

}
