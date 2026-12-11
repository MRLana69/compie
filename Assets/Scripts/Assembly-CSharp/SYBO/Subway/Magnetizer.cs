using System.Collections.Generic;
using SYBO.Common;
using SYBO.RunnerCore.Character;
using UnityEngine;

namespace SYBO.Subway
{
	public class Magnetizer : MonoBehaviour
	{
		[SerializeField]
		private EventChannel _enableChannel;

		[SerializeField]
		private EventChannel _disableChannel;

		[SerializeField]
		private Collider _collider;

		[SerializeField]
		private ModelAttachPointType _magnetizerAttachPoint;

		[SerializeField]
		private float _speed;

		[SerializeField]
		private CharacterMotor _characterMotor;

		[SerializeField]
		private CharacterGraphicsController _characterGraphicsController;

		[SerializeField]
		private bool _isSneakersMagnet;

		private List<object> _magnetOwners;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void AddMagnetOwner(object owner)
		{
		}

		public void RemoveMagnetOwner(object owner)
		{
		}

		private void RefreshState()
		{
		}

		private void MagnetizerEnabled()
		{
		}

		private void MagnetizerDisabled()
		{
		}

		private void OnTriggerEnter(Collider collider)
		{
		}

		private void HandleMagnetizeCompleted(Magnetizable magnetizable)
		{
		}
	}
}
