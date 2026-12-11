using System.Collections;
using UnityEngine;

namespace SYBO.Common
{
	public class AudioFader : MonoBehaviour
	{
		[SerializeField]
		private AudioSource _source;

		[SerializeField]
		private float _minValue;

		[SerializeField]
		private float _maxValue;

		public void FadeIn(float duration)
		{
		}

		public void FadeOut(float duration)
		{
		}

		private IEnumerator DoFade(float duration, float targetVolume)
		{
			return null;
		}
	}
}
