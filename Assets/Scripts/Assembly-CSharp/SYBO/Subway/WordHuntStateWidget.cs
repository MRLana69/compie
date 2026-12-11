using System;
using SYBO.Subway.Meta;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class WordHuntStateWidget : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProUGUI _frontWordText;

		[SerializeField]
		private TextMeshProUGUI _timeLeftText;

		[SerializeField]
		private Color _letterPickedColor;

		[SerializeField]
		private Color _letterMissingColor;

		[SerializeField]
		private RewardItemWidget _currentRewardWidget;

		[SerializeField]
		private bool _autoFetchState;

		private WordHuntModel _cachedState;

		private BaseWordHuntInstanceData _cachedInstance;

		private string _cachedWord;

		private TimeSpan _previousTimeLeft;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnLocalizationChanged()
		{
		}

		private void Start()
		{
		}

		private void Update()
		{
		}

		public void SetData(WordHuntModel wordHuntState, BaseWordHuntInstanceData instanceData)
		{
		}

		public void ShowWordProgress(string currentWord, int currentLetterIndex)
		{
		}

		private void UpdateTimer(WordHuntModel wordHuntState)
		{
		}
	}
}
