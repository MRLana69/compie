using UnityEngine;

namespace SYBO.Subway
{
	public class AttachObjectToJoint : MonoBehaviour, ICharacterAnimationProp
	{
		[SerializeField]
		private JointMapping[] _mappings;

		[SerializeField]
		private GameObject[] _runActivatedInstances;

		public void Initialize(CharacterGraphics characterGraphics)
		{
		}

		private void EnableEffects()
		{
		}

		private void DisableEffects()
		{
		}

		public void Refresh(CharacterGraphics characterGraphics)
		{
		}

		public void Cleanup()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
