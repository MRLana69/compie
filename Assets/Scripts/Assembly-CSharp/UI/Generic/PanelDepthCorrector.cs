using JetBrains.Annotations;
using UnityEngine;

namespace UI.Generic
{
	public class PanelDepthCorrector : MonoBehaviour
	{
		private enum Execute
		{
			Off = 0,
			OnEnable = 1,
			OnStart = 2,
			OnUpdate = 3,
			OnFixedUpdate = 4,
			OnLateUpdate = 5
		}

		[SerializeField]
		private UIPanel _targetPanel;

		[SerializeField]
		private Execute _execute;

		[UsedImplicitly]
		private void OnEnable()
		{
		}

		[UsedImplicitly]
		private void Start()
		{
		}

		[UsedImplicitly]
		private void Update()
		{
		}

		[UsedImplicitly]
		private void FixedUpdate()
		{
		}

		[UsedImplicitly]
		private void LateUpdate()
		{
		}

		public void CorrectNow()
		{
		}
	}
}
