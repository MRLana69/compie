using UnityEngine;

namespace UI.Generic
{
	public class ButtonText : MonoBehaviour
	{
		[SerializeField]
		private UILabel _label;

		[SerializeField]
		private Collider _collider;

		[SerializeField]
		private Color _activeColor;

		[SerializeField]
		private Color _activeEffectColor;

		[SerializeField]
		private Color _inactiveColor;

		[SerializeField]
		private Color _inactiveEffectColor;

		private void TakeActiveColorFromWidget()
		{
		}

		public void Refresh()
		{
		}
	}
}
