using UnityEngine;

namespace SYBO.Subway
{
	public class MenuHoverboardController : MonoBehaviour, ICharacterAnimationEventListener
	{
		[SerializeField]
		private CharacterAnimationEventHandler[] _eventHandlers;

		[SerializeField]
		private bool _showSneakers;

		[SerializeField]
		private GameObject[] _effects;

		[SerializeField]
		private MenuTeleportEffectController _teleportVFX;

		private MenuCharacter _character;

		private void OnDisable()
		{
		}

		public void OnEventTriggered(CharacterAnimationEventType eventType)
		{
		}

		public void Initialize(MenuCharacter character, bool showEffects = true)
		{
		}

		public void Initialize(bool showEffects)
		{
		}
	}
}
