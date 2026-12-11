using UI.RenderTexture;
using UnityEngine;

namespace UI
{
	public class FirstPurchaseBonusCharacterHelper : MonoBehaviour
	{
		public class FirstPurchasePayload
		{
			public int width;

			public int height;
		}

		[SerializeField]
		private UILabel _title;

		[SerializeField]
		private UILabel _subTitle;

		[SerializeField]
		private GameObject _rootGo;

		[SerializeField]
		private FirstPurchaseBonusRenderTextureSetup _firstPurchaseBonusRenderTextureSetup;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnFirstPurchaseBonusBecameInactive()
		{
		}

		private void OnEnable()
		{
		}

		public void Setup(FirstPurchasePayload payload)
		{
		}

		public void Show()
		{
		}

		public void ActivateFirstPurchaseBonusBannerAnimation()
		{
		}

		private void SetupTexts()
		{
		}
	}
}
