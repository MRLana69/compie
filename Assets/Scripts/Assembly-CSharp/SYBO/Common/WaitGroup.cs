using System;
using System.Runtime.InteropServices;

namespace SYBO.Common
{
	public class WaitGroup<E> : Promise<WaitGroup<E>.Empty, E>, IPromise
	{
		[StructLayout((LayoutKind)0, Size = 1)]
		public struct Empty
		{
		}

		private Deferred<Empty, E> _deferred;

		private bool _staged;

		private int _pending;

		public Empty Value => default;

		public E Error => default;

		public PromiseState State => PromiseState.Pending;

		public bool Pending => false;

		public bool Rejected => false;

		public bool Resolved => false;

		public void Add<PV>(Promise<PV, E> promise)
		{
		}

		public void Then(Action<IPromise> handler)
		{
		}

		public void Then(Action<Promise<Empty, E>> handler)
		{
		}
	}
}
