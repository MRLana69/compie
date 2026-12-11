using DG.Tweening;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class FadingText : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProUGUI _label;

		private Sequence _sequence;

		public void ShowText(string text, float fadeWait, float fadeTime, TweenCallback onFaded = null)
		{
		}

		public void ShowText(string text)
		{
		}

		public void HideText()
		{
		}

		public void FadeInText(string text, float fadeTime)
		{
		}

		public void FadeOutText(float fadeTime)
		{
		}

		private void FadeToAlpha(float fadeTime, float alpha)
		{
		}

		private void SetAlpha(float alpha)
		{
		}
	}
}
