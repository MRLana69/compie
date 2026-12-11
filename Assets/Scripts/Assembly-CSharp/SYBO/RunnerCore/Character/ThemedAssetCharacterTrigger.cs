using UnityEngine;

namespace SYBO.RunnerCore.Character
{
	public class ThemedAssetCharacterTrigger : TriggerBase
	{
		[SerializeField]
		private ThemedAsset _asset;

		private TriggerBase _trigger;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void Asset_OnAssetSpawned()
		{
		}

		private void Asset_OnAssetDespawned()
		{
		}

		private void Trigger_OnCharacterEnter(CharacterMotor motor)
		{
		}

		private static T GetComponentInAllParents<T>(Transform t) where T : Component
		{
			return null;
		}
	}
}
