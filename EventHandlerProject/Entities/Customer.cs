using EventHandlerProject.Utils;
using System;
using System.Collections.Generic;

namespace EventHandlerProject.Entities
{
	public interface ICustomer
	{
		public int Id { get; }
		public string? Name { get; }
		public int Age { get; }
		IShoppingCart GetShoppingCart();
		void AddShoppingCartItem(ShopItem orderItem);
		void RemoveShoppingCartItem(ShopItem orderItem);
		void EmptyShoppingCart();

	}

	public class Customer : ICustomer
	{
		private IShoppingCart ShoppingCart { get; set; }
		public int Id { get; }
		public string Name { get; }
		public int Age { get; }

		public Customer(string name, int age)
		{
			Id = IdGenerator.GenerateCustomerId();
			Name = name;
			Age = age;
			ShoppingCart = new ShoppingCart();
		}

		public void AddShoppingCartItem(ShopItem orderItem) => ShoppingCart.ItemsInCart.Add(orderItem);
		public void RemoveShoppingCartItem(ShopItem orderItem) => ShoppingCart.ItemsInCart.Remove(orderItem);
		public IShoppingCart GetShoppingCart() => ShoppingCart;
		public void EmptyShoppingCart() => ShoppingCart.ItemsInCart.Clear();

	}
}
