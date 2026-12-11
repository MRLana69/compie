using System;
using UnityEngine;

namespace SYBO.Subway
{
	[Serializable]
	internal class TopRunBracketConfig
	{
		[SerializeField]
		private string _bracketId;

		[SerializeField]
		private TopRunBracketWidget _bracketPrefab;

		[SerializeField]
		private Sprite _medalSprite;

		[SerializeField]
		private GameObject _medalModelPrefab;

		public string BracketId => null;

		public TopRunBracketWidget BracketPrefab => null;

		public Sprite MedalSprite => null;

		public GameObject MedalModelPrefab => null;
	}
}
