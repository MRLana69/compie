using System;
using System.Collections.Generic;

namespace SYBO.Common.StateSystem
{
	public class StateMachine
	{
		private class Trigger
		{
			public readonly int Id;

			public Action<Trigger> OnTriggered;

			public Trigger(int id)
			{
			}

			public void Set()
			{
			}
		}

		private class Transition
		{
			public readonly State From;

			public readonly State To;

			public readonly Trigger Trigger;

			public Transition(State from, State to, Trigger trigger)
			{
			}
		}

		private State _currentState;

		private bool _initialStateEntered;

		private Dictionary<int, State> _states;

		private List<Transition> _transitions;

		private Dictionary<int, Trigger> _triggers;

		public StateMachine(IScheduler scheduler)
		{
		}

		public void EnterInitialState(int id)
		{
		}

		public void AddState(State state)
		{
		}

		public T GetState<T>(int id) where T : State
		{
			return null;
		}

		public bool IsCurrentState<T>() where T : State
		{
			return false;
		}

		public T TryGetCurrentState<T>() where T : State
		{
			return null;
		}

		public void ActivateTrigger(int id)
		{
		}

		private Trigger GetOrAddTrigger(int id)
		{
			return null;
		}

		private void AddTransition(State from, State to, Trigger trigger)
		{
		}

		public void AddTransition(int fromId, int toId, int triggerId)
		{
		}

		private void Trigger_OnTriggered(Trigger trigger)
		{
		}

		private void OnUpdate()
		{
		}

		private void OnLateUpdate()
		{
		}
	}
}
