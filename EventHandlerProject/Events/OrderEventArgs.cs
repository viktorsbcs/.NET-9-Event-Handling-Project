
namespace EventHandlerProject.Events
{
	public class OrderEventArgs<TOrder> : EventArgs
	{
		public TOrder Order { get; }
		public OrderEventArgs(TOrder order)
		{
			Order = order;
		}
	}

}
