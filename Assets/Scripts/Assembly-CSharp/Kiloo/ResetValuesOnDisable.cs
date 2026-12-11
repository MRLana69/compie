using UnityEngine;

namespace Kiloo
{
	public class ResetValuesOnDisable : MonoBehaviour
	{
		[SerializeField]
		private SpaceType _positionSpaceType;

		[SerializeField]
		private SpaceType _rotationSpaceType;

		private IValueResetter<Transform>[] _valueResetters;

		private void Start()
		{
		}

		private void InitValueResetters()
		{
		}

		private void CreateValueResetters()
		{
		}

		private void OnDisable()
		{
		}

		private void ResetValues()
		{
		}
	}
}
