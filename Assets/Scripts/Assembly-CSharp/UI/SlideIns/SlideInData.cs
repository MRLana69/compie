using System.Collections.Generic;
using UnityEngine;

namespace UI.SlideIns
{
	public class SlideInData : ScriptableObject
	{
		public enum SlideInType
		{
			TopRunTimer = 0,
			Mission = 1,
			MissionSet = 2,
			Letters = 3,
			LettersCompleteMysteryBox = 4,
			LettersCompleteCoins = 5,
			Unlock = 6,
			ErrorMessage = 7,
			WeeklyHunt = 8,
			OfferWall = 9,
			VideoPayout = 10,
			Brag = 11,
			Awards = 12,
			Facebook = 13,
			CharacterEventWord = 14,
			CharacterEventWordReward = 15,
			RemoveAds = 16,
			Gift = 17,
			FirstPurchaseBonus = 18,
			CloudSave = 19,
			CloudSaveMessage = 20,
			Text = 21
		}

		[SerializeField]
		private List<UISlideIn> _slideInPrefabs;

		[SerializeField]
		private AudioClipInfo _slideInSound;

		[SerializeField]
		private AudioClipInfo _slideInFanfare;

		private static SlideInData _instance;

		public static SlideInData instance => null;

		public T InstantiateSlideIn<T>(Transform parent) where T : UISlideIn
		{
			return null;
		}

		public AudioClipInfo GetSlideInSound(SlideIn slideIn)
		{
			return null;
		}

		private void OnValidate()
		{
		}

		private T GetPrefab<T>() where T : UISlideIn
		{
			return null;
		}
	}
}
