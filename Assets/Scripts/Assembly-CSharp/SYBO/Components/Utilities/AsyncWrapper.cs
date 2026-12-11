using System;

namespace SYBO.Components.Utilities
{
	public abstract class AsyncWrapper
	{
		protected IAsyncResult _asyncResult;

		protected Action _asyncMethod;

		protected Exception Error;

		public void EndInvoke()
		{
		}
	}
	public class AsyncWrapper<T> : AsyncWrapper
	{
		private Action<T> _method;

		private T _argument;

		public AsyncWrapper(Action<T> method)
		{
		}

		public void ThreadCatchingWrapper()
		{
		}

		public void BeginInvoke(T argument, AsyncCallback callback)
		{
		}
	}
	public class AsyncWrapper<T1, T2> : AsyncWrapper
	{
		private Action<T1, T2> _method;

		private T1 _argument1;

		private T2 _argument2;

		public AsyncWrapper(Action<T1, T2> method)
		{
		}

		public void ThreadCatchingWrapper()
		{
		}

		public void BeginInvoke(T1 argument1, T2 argument2, AsyncCallback callback)
		{
		}
	}
}
