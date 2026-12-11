using UnityEngine;

namespace SYBO.Subway
{
	public class PropAnimationEventListener : MonoBehaviour, ICharacterAnimationProp, ICharacterAnimationEventListener
	{
		[SerializeField]
		private CharacterAnimationEventHandler[] _eventHandlers;

		private CharacterGraphics _characterGraphics;

		public void Initialize(CharacterGraphics characterGraphics)
		{
		}

		public void OnEventTriggered(CharacterAnimationEventType eventType)
		{
		}

		public void Cleanup()
		{
		}

		public void Refresh(CharacterGraphics characterGraphics)
		{
		}
	}
}
