using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway
{
	public class CharacterAnimationPropSet : MonoBehaviour, ICharacterAnimationProp
	{
		private List<ICharacterAnimationProp> _props;

		public void Initialize(CharacterGraphics characterGraphics)
		{
		}

		public void Refresh(CharacterGraphics characterGraphics)
		{
		}

		public void Cleanup()
		{
		}
	}
}
