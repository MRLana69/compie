using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	public class CharacterAnimationProp : MonoBehaviour, ICharacterAnimationProp
	{
		[SerializeField]
		private ModelAttachPointType _attachPoint;

		[SerializeField]
		private Transform _root;

		private Transform _attachPointTransform;

		private Transform _originalParent;

		protected CharacterGraphics _characterGraphics;

		public void Initialize(CharacterGraphics characterGraphics)
		{
		}

		public void Refresh(CharacterGraphics characterGraphics)
		{
		}

		public void Cleanup()
		{
		}

		public void AttachTo(ModelAttachPointType attachPointType)
		{
		}

		public void AttachToAndKeepPosition(ModelAttachPointType attachPointType)
		{
		}

		public void AttachToAttachPoint()
		{
		}

		public void AttachToAttachPointAndReset()
		{
		}

		public void Detach()
		{
		}

		public void ResetTransform()
		{
		}

		private void AttachTo(CharacterGraphics characterGraphics, ModelAttachPointType attachPointType, bool worldPositionStays = false)
		{
		}
	}
}
