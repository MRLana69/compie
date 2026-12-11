using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class WordHuntProgressDropdown : Dropdown
	{
		[SerializeField]
		private WordHuntStateWidget _wordHuntStateWidget;

		public void Initialize(WordHuntModel state, BaseWordHuntInstanceData instanceData)
		{
		}

		public void Initialize(string currentWord, int letterIndex)
		{
		}
	}
}
