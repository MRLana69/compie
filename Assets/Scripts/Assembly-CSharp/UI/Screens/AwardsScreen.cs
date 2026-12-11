using System;
using System.Collections.Generic;
using UI.KScrollView;
using UnityEngine;

namespace UI.Screens
{
	public class AwardsScreen : UIScreen
	{
		private class AwardListAdapter : ListAdapter<AwardCell>
		{
			public class AwardListAdapterPayload
			{
				public List<AwardCell> awardList;

				public GameObject awardPrefab;

				public GameObject finishedAwardPrefab;

				public GameObject titlePrefab;

				public AwardsScreen screenReference;

				public GameObject spacerPrefab;
			}

			public GameObject finishedAwardPrefab;

			public GameObject awardPrefab;

			public GameObject titlePrefab;

			public AwardsScreen screenReference;

			public GameObject spacerPrefab;

			private const int AWARD_TITLE_PREFAB = 0;

			private const int AWARD_CELL_PREFAB = 1;

			private const int AWARD_FINISHED_CELL_PREFAB = 2;

			private const int AWARD_SPACER_PREFAB = 3;

			public AwardListAdapter(AwardListAdapterPayload payload)
				: base((List<AwardCell>)null)
			{
			}

			public override int GetModelType(int index)
			{
				return 0;
			}

			public override Container GetContainer(Container container, int dataIndex, bool isMeasurePass)
			{
				return null;
			}
		}

		[SerializeField]
		private GameObject _awardPrefab;

		[SerializeField]
		private GameObject _finishedAwardPrefab;

		[SerializeField]
		private GameObject _titlePrefab;

		[SerializeField]
		private GameObject _spacerPrefab;

		[SerializeField]
		private ScrollView _awardListView;

		[SerializeField]
		private UIPanel _scrollPanel;

		private int _indexOnHide;

		private AwardListAdapter _adapter;

		private List<AwardCell> _contentList;

		private bool _containsCollectableAward;

		private bool _facebookLoginRunning;

		private bool _hasSetSafeAreaOffsetsIfNecessary;

		protected override void Init()
		{
		}

		private void RefreshAwards()
		{
		}

		protected override void Show()
		{
		}

		public override void GainFocus()
		{
		}

		protected override void Hide()
		{
		}

		private void UpdateAnchors()
		{
		}

		public void FacebookLoginClicked()
		{
		}

		public void OnFacebookLoginResult(bool loggedIn)
		{
		}

		private void OnFailSlideInFinish()
		{
		}

		private void QueueFacebookFailSlideIn(Action onFinishCallback)
		{
		}

		private void FacebookStatusChanged(bool success)
		{
		}

		private bool SetListContent()
		{
			return false;
		}
	}
}
