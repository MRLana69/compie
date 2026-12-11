using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	public class PowerupModelView : MonoBehaviour
	{
		[SerializeField]
		private EventChannel _enableChannel;

		[SerializeField]
		private EventChannel _disableChannel;

		[SerializeField]
		private GameObject _powerupModelRoot;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void HandleEnable()
		{
		}

		private void HandleDisable()
		{
		}

		private void SetVisibilityStatus(bool status)
		{
		}
	}
}
