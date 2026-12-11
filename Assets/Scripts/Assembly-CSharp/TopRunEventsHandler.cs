using System;
using System.Runtime.CompilerServices;
using TopRun;

public class TopRunEventsHandler
{
	private static TopRunEventsHandler _instance;

	[CompilerGenerated]
	private EventHandler<TournamentChangedEventArgs> m_OnTopRunChangedEvent;

	public static TopRunEventsHandler instance => null;

	public event EventHandler<TournamentChangedEventArgs> OnTopRunChangedEvent
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	private TopRunEventsHandler()
	{
	}

	public virtual void TriggerOnTopRunChanged(object o, TournamentChangedEventArgs eventArg = null)
	{
	}
}
