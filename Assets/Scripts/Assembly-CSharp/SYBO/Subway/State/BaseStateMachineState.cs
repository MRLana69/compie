using SYBO.Common;

namespace SYBO.Subway.State
{
	public abstract class BaseStateMachineState
	{
		protected StateMachineEventContainer _events;

		protected StateMachineVariablesContainer _variables;

		private SystemProvider _systemProvider;

		public void InternalSetup(StateMachineEventContainer events, StateMachineVariablesContainer variables)
		{
		}

		protected virtual void SetupVariables()
		{
		}

		public void EnterState()
		{
		}

		public void StateUpdate()
		{
		}

		protected T GetSystem<T>() where T : ScriptableObjectSystem
		{
			return null;
		}

		protected virtual void OnStateUpdate()
		{
		}

		public virtual void ExitState()
		{
		}

		protected virtual void OnInitSystems()
		{
		}

		protected virtual void OnEnterState()
		{
		}
	}
}
