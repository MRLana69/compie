using System;
using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	[Serializable]
	public class CameraConfigEventWrapper : CameraConfigWrapper
	{
		[SerializeField]
		private EventChannel _onEvent;

		[SerializeField]
		private EventChannel _offEvent;

		public override void Initialize()
		{
		}

		public override void Uninitialize()
		{
		}

		private void HandleOnEvent()
		{
		}

		private void HandleOffEvent()
		{
		}
	}
}
