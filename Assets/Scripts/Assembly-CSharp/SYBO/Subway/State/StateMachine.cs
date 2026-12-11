using System;
using System.Collections.Generic;
using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway.State
{
	public abstract class StateMachine<TType> : MonoBehaviour where TType : Enum
	{
		[SerializeField]
		private TType _startState;

		[SerializeField]
		private TType _noChangeState;

		[SerializeField]
		protected StateMachineEventContainer _eventContainer;

		[SerializeField]
		protected StateMachineVariablesContainer _variablesContainer;

		private BaseStateMachineState _currentState;

		private TType _currentStateType;

		private Dictionary<TType, BaseStateMachineState> _stateMap;

		private Dictionary<TType, List<StateMachineConnection<TType>>> _connections;

		private void Awake()
		{
		}

		private void Start()
		{
		}

		protected abstract void AddStates();

		protected void AddState<T>(TType state) where T : BaseStateMachineState, new()
		{
		}

		protected void AddConnection(EventChannel channel, TType from, TType to)
		{
		}

		private void Update()
		{
		}

		private TType GetNextRequestedType()
		{
			return default;
		}
	}
}
