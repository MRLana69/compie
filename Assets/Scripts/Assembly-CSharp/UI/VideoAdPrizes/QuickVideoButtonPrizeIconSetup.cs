using System;
using UnityEngine;

namespace UI.VideoAdPrizes
{
	[Serializable]
	public class QuickVideoButtonPrizeIconSetup : PrizeIconSetup
	{
		[SerializeField]
		private Texture2D _iconMask;

		[SerializeField]
		protected UISprite _iconSprite;

		[SerializeField]
		private UIPanel _maskPanel;

		[SerializeField]
		private Transform _unrotateGlint;

		public Texture2D iconMask
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public UIPanel maskPanel
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Transform unrotateGlint
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public override UISprite iconSprite
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		protected override void OnSetup()
		{
		}

		private void Enable()
		{
		}

		protected override void OnDeactivate()
		{
		}

		private void SetupMask()
		{
		}
	}
}
