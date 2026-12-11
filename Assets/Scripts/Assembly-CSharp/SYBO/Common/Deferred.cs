using System;
using System.Collections.Generic;

namespace SYBO.Common
{
	public class Deferred : IPromise
	{
		private PromiseState _state;

		private List<Action<IPromise>> _handlers;

		public IPromise Promise => null;

		public PromiseState State => PromiseState.Pending;

		public bool Pending => false;

		public bool Rejected => false;

		public bool Resolved => false;

		public void Then(Action<IPromise> handler)
		{
		}

		public void Resolve()
		{
		}

		public void Reject()
		{
		}

		private void RunHandlers()
		{
		}
	}
	public class Deferred<V, E> : Promise<V, E>, IPromise
	{
		private PromiseState _state;

		private V _value;

		private E _error;

		private List<Action<Promise<V, E>>> _handlers;

		public Promise<V, E> Promise => null;

		public PromiseState State => PromiseState.Pending;

		public bool Pending => false;

		public bool Rejected => false;

		public bool Resolved => false;

		public V Value => default;

		public E Error => default;

		public void Then(Action<IPromise> handler)
		{
		}

		public void Then(Action<Promise<V, E>> handler)
		{
		}

		public void Resolve()
		{
		}

		public void Resolve(V v)
		{
		}

		public void Reject(E error)
		{
		}

		private void RunHandlers()
		{
		}
	}
}
