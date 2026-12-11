using UnityEngine;

namespace SYBO.Components.UI
{
	public abstract class Progress : MonoBehaviour
	{
		[SerializeField]
		protected bool _isInitializeOnAwake;

		[SerializeField]
		protected float _minimumValue;

		[SerializeField]
		protected float _maximumValue;

		[SerializeField]
		protected bool _isWholeNumbers;

		[SerializeField]
		protected bool _updateVisualsOnValueChanged;

		private float _value;

		protected bool _isInitialized;

		public float Value
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float ValueNormalized
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		private void Awake()
		{
		}

		public void SetValueNormalized(float value, bool updateImmediate = false)
		{
		}

		private void Set(float input, bool updateImmediate = false)
		{
		}

		public abstract void Initialize();

		public void UpdateVisuals(bool updateImmediate = false)
		{
		}

		protected abstract void UpdateVisualsImmediate();

		protected abstract void UpdateVisualsAnimated();
	}
}
