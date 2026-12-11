using System;
using SYBO.Components.UI;
using UnityEngine;

namespace SYBO.Subway
{
	public class ChallengePopupSlice : Slice
	{
		[SerializeField]
		private ChallengeTab _genericChallengeTab;

		[SerializeField]
		private Camera _renderCamera;

		[SerializeField]
		private Transform _renderModelsRoot;

		private Action _onClose;

		public override void PrepareShow()
		{
		}

		public override void Hide()
		{
		}
	}
}
