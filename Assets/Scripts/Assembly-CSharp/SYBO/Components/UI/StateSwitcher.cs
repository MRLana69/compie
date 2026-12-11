using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

namespace SYBO.Components.UI
{
	public class StateSwitcher : MonoBehaviour
	{
		[Serializable]
		public class State
		{
			[SerializeField]
			private string _stateName;

			[SerializeField]
			private string _stateID;

			public string StateName
			{
				get
				{
					return null;
				}
				set
				{
				}
			}

			public string StateID => null;
		}

		[Serializable]
		public class StateTarget
		{
			[SerializeField]
			private GameObject _target;

			[SerializeField]
			private List<BaseState> _states;

			public GameObject Target => null;

			public StateTarget(GameObject go)
			{
			}

			public void Save(string stateID)
			{
			}

			public void Apply(string stateID)
			{
			}

			public void RemoveState(string stateID)
			{
			}
		}

		[SerializeField]
		private List<State> _states;

		[SerializeField]
		private List<StateTarget> _targets;

		[SerializeField]
		private string _currentStateID;

		public ReadOnlyCollection<State> States => null;

		public ReadOnlyCollection<StateTarget> Targets => null;

		public string CurrentStateID => null;

		public void SwitchState(string stateName)
		{
		}

		public void SwitchStateUsingID(string stateID)
		{
		}

		public void SwitchState(State state)
		{
		}

		public void SaveState(State state)
		{
		}

		public void AddState(string stateName)
		{
		}

		public void DeleteState(State state)
		{
		}

		public void AddTarget(GameObject target)
		{
		}

		public void DeleteTarget(StateTarget target)
		{
		}

		public void ValidateTargets()
		{
		}
	}
}
