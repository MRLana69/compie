using SYBO.Common;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway.Meta
{
	[EasyScriptableObject]
	public class MissionSystem : ScriptableObjectSystem
	{
		[SerializeField]
		private EventChannel _runStarted;

		[SerializeField]
		private EventChannel _playerQuitRun;

		[SerializeField]
		private EventChannel _characterDied;

		private float _runStartTime;

		private MissionTargetHelper _missionTargetHelper;

		private MissionConditionHelper _missionConditionHelper;

		public override void Initialize()
		{
		}

		public override void Cleanup()
		{
		}

		private void OnRunStarted()
		{
		}

		private void OnRunEnded()
		{
		}

		private void OnPlayerDied()
		{
		}

		private void OnPurchaseComplete(ProductData product)
		{
		}

		private void OnTargetUpdate(MissionTarget target, int amount)
		{
		}

		private void OnTargetReset(MissionTarget target)
		{
		}

		private void OnConditionReset(MissionCondition condition)
		{
		}
	}
}
