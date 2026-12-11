using UnityEngine;

namespace UI.Helpers
{
	public class HoverboardClickingAnimationHelper : MonoBehaviour
	{
		[SerializeField]
		private Animation _hoverboardClickAnimation;

		[SerializeField]
		private AnimationClip _hoverboardClickAnimationClip;

		private void Awake()
		{
		}

		public void PlayAnimationAndDeactivate()
		{
		}

		private void OnCharacterModifierCollectionChanged(object sender, CharacterModifierCollectionChangedEventArgs e)
		{
		}

		private void OnPlayerDied(bool wasAutoRevived)
		{
		}

		private void Activate()
		{
		}

		private void Deactivate()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
