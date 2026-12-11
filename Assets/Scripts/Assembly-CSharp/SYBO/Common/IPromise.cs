using System;

namespace SYBO.Common
{
	public interface IPromise
	{
		PromiseState State { get; }

		bool Pending { get; }

		bool Rejected { get; }

		bool Resolved { get; }

		void Then(Action<IPromise> handler);
	}
}
