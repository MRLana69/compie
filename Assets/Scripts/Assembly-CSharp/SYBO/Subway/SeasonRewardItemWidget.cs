using System;
using System.Collections.Generic;
using SYBO.Subway.Meta.Data;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class SeasonRewardItemWidget : ModularRewardWidget
	{
		[Serializable]
		private class SpecialVisualElement
		{
			[SerializeField]
			private Transform _root;

			[SerializeField]
			private GameObject _prefab;

			public Transform Root => null;

			public GameObject Prefab => null;
		}

		[SerializeField]
		private GameObject _claimedRoot;

		[SerializeField]
		private GameObject _unclaimedRoot;

		[SerializeField]
		private Image _checkmark;

		[SerializeField]
		private SpecialVisualElement[] _specialVisualElements;

		private List<GameObject> _instantiatedSpecialVisuals;

		public void SetData(RewardItemData rewardItemData, bool claimed, bool showSpecialVisuals, Camera renderCamera, Transform modelRoot)
		{
		}

		public void SetData(RewardItemData rewardItemData, bool showSpecialVisuals, Camera renderCamera, Transform modelRoot)
		{
		}

		private void SetIcon(bool claimed)
		{
		}

		private void DestroyCurrentVisuals()
		{
		}

		private void ShowSpecialVisuals()
		{
		}
	}
}
