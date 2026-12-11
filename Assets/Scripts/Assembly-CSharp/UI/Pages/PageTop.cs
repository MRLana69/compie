using System;
using System.Collections;
using UnityEngine;

namespace UI.Pages
{
	public class PageTop : MonoBehaviour
	{
		public enum TopSplatType
		{
			Bubble = 0,
			Star = 1
		}

		public class EventsPageTopPayload
		{
			public string mainTitle;

			public string subTitle;

			public string multiplierText;

			public Color mainColor;

			public Color subTitleColor;

			public Color splatColor;

			public Color splatShadowColor;

			public TopSplatType topSplatType;
		}

		public class TopIconPayload
		{
			public GameObject iconPrefab;

			public Vector3 localPositionOffset;

			public Vector3 localRotationOffsetEuler;

			public Vector3 localScaleOffset;
		}

		[SerializeField]
		private UILabel _mainTitle;

		[SerializeField]
		private UILabel _subtitle;

		[SerializeField]
		private UIWidget _slotForItemLoad;

		[SerializeField]
		private UISprite _bubbleSplat;

		[SerializeField]
		private UISprite _bubbleSplatShadow;

		[SerializeField]
		private UISprite _starSplat;

		[SerializeField]
		private UISprite _starSplatShadow;

		[SerializeField]
		private UILabel _multiplierText;

		[SerializeField]
		private UILabel _shadowAnimText;

		[SerializeField]
		private UIWidget _iconGuideWidget;

		[SerializeField]
		private Transform _iconAnchor;

		[SerializeField]
		private AnimationCurve _iconScaleEffectCurve;

		[SerializeField]
		private float _iconScaleEffectDuration;

		[SerializeField]
		private Vector3 _iconScaleEffectAmount;

		[SerializeField]
		private float _iconScaleEffectDelay;

		[SerializeField]
		private AnimationCurve _shadowAlphaEffectCurve;

		[SerializeField]
		private float _shadowAlphaEffectDuration;

		[SerializeField]
		private float _shadowAlphaEffectAmount;

		[SerializeField]
		private float _shadowAlphaEffectDelay;

		[SerializeField]
		private AnimationCurve _shadowExpansionEffectCurve;

		[SerializeField]
		private float _shadowExpansionEffectDuration;

		[SerializeField]
		private Vector3 _shadowExpansionEffectAmount;

		[SerializeField]
		private float _shadowExpansionEffectDelay;

		[SerializeField]
		private ParticleSystem _starBurstVFX;

		[SerializeField]
		private float _blinkEffectDuration;

		private Transform _icon;

		private UILabel _blinkImage;

		public void Setup(EventsPageTopPayload payload)
		{
		}

		public GameObject MakeSlotItem(Func<UIWidget, GameObject> maker)
		{
			return null;
		}

		public void MakeIcon(TopIconPayload payload)
		{
		}

		private void AdjustIcon(Vector3 localPositionOffset, Vector3 localRotationOffsetEuler, Vector3 localScaleOffset)
		{
		}

		public void UpdateMultiplierText(string newText, bool useEffect = false)
		{
		}

		public void PlayMultiplierAnimations()
		{
		}

		private void Delay(float delay, Action action)
		{
		}

		private IEnumerator DelayCoroutine(float delay, Action action)
		{
			return null;
		}

		public float GetMultiplierAnimationDuration()
		{
			return 0f;
		}

		private IEnumerator FadeOutBlinkImage()
		{
			return null;
		}

		private IEnumerator AnimateIconScale()
		{
			return null;
		}

		private IEnumerator AnimateShadowAlpha()
		{
			return null;
		}

		private IEnumerator AnimateShadowExpansion()
		{
			return null;
		}

		private void ResetAnimations()
		{
		}
	}
}
