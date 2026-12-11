using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class SpeedometerGear : MonoBehaviour
	{
		private enum GearState
		{
			Disabled = 0,
			Prepared = 1,
			Inactive = 2,
			Active = 3
		}

		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private Image _baseImage;

		[SerializeField]
		private Color _basePrepared;

		[SerializeField]
		private Color _baseInactive;

		[SerializeField]
		private Color _baseActive;

		[SerializeField]
		private TMP_Text _labelText;

		[SerializeField]
		private Color _labelInactive;

		[SerializeField]
		private Color _labelActive;

		private RectTransform _rectTransform;

		private GearState _state;

		public RectTransform RectTransform => null;

		private void OnEnable()
		{
		}

		public void Prepare()
		{
		}

		public void Enable()
		{
		}

		public void Activate(bool discrete)
		{
		}

		public void ActivateBase()
		{
		}
	}
}
