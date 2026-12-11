using System;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class ChallengePlayerWidget : MonoBehaviour
	{
		[SerializeField]
		private ProfileImageLoaderWidget _imageLoaderWidget;

		[SerializeField]
		private GameObject _tooltipRoot;

		[SerializeField]
		private GameObject _decorationRoot;

		[SerializeField]
		private ImageLoader _decorationImageLoader;

		private ChallengeMetaPlayer _player;

		private Action<ChallengeMetaPlayer, GameObject> OnToolTip;

		public void BuildWidget(ChallengeMetaPlayer metaPlayer, Action<ChallengeMetaPlayer, GameObject> ShowToolTip, string decorationImage = null)
		{
		}

		private void ShowDecoration(string decorationImage)
		{
		}

		private void ShowPlayer()
		{
		}

		private void OnEnable()
		{
		}

		public void ToggleTooltip()
		{
		}
	}
}
