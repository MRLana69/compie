using UnityEngine;
using UnityEngine.Events;

namespace SYBO.Common
{
	public class DetectClickWidget : MonoBehaviour
	{
		[SerializeField]
		private Camera _referenceCamera;

		[SerializeField]
		private bool _useNegativeAreaCheck;

		[SerializeField]
		private bool _getCameraFromCanvas;

		[SerializeField]
		private bool _activateOnTouchDown;

		[SerializeField]
		private RectTransform _noClickArea;

		[SerializeField]
		private UnityEvent _onClick;

		private bool _isClicking;

		private void Start()
		{
		}

		private void OnEnable()
		{
		}

		private void FindCamera()
		{
		}

		public void AddClickListener(UnityAction action)
		{
		}

		public void RemoveClickListener(UnityAction action)
		{
		}

		private void Update()
		{
		}

		private bool IsOutsideArea()
		{
			return false;
		}
	}
}
