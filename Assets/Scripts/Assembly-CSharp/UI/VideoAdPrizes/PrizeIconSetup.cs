using System.Collections.Generic;
using UnityEngine;

namespace UI.VideoAdPrizes
{
	public abstract class PrizeIconSetup
	{
		private const string ICON_NAME_MYSTERY_BOX = "icon_MysteryBox_big";

		private const string ICON_NAME_MINI_MYSTERY_BOX = "icon_big_mini_mysteryBox";

		private const string ICON_NAME_SUPER_MYSTERY_BOX = "icon_bigSuperMysteryBox";

		private const string ICON_NAME_COINS = "Icon_coin_pouch_larger";

		private const string ICON_NAME_KEY = "icon_key_cloud";

		private const string ICON_NAME_KEY_OFFERSCREEN = "icon_keyPack_01";

		[SerializeField]
		protected VideoAdPrizeType _prizeType;

		[SerializeField]
		protected Vector3 _iconPosition;

		[SerializeField]
		protected Vector3 _iconRotation;

		[SerializeField]
		protected int _iconHeight;

		[SerializeField]
		protected Vector3 _starPosition;

		public VideoAdPrizeType prizeType => VideoAdPrizeType.NotSet;

		public Vector3 starPosition => default;

		public abstract UISprite iconSprite { get; set; }

		public void Setup(bool isOfferScreen = false)
		{
		}

		public void Deactivate()
		{
		}

		private void SetupIconSprite(bool isOfferScreen = false)
		{
		}

		private void DeactivateIconSprite()
		{
		}

		protected virtual void OnSetup()
		{
		}

		protected virtual void OnDeactivate()
		{
		}

		public static List<T> GetPrizeIconSetupsWithTypeAndDeactivateTheRest<T>(IEnumerable<T> prizeIconSetups, VideoAdPrizeType prizeType) where T : PrizeIconSetup
		{
			return null;
		}
	}
}
