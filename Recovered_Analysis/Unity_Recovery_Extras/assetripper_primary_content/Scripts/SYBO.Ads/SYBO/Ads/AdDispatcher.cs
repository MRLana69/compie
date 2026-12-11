using System;

namespace SYBO.Ads;

public class AdDispatcher
{
	private static readonly ConcurrentRingBuffer<Action> _executionQueue;

	public void Update()
	{
	}

	public void Enqueue(Action action)
	{
	}
}
