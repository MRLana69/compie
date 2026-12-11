using System.Collections;
using Info;
using JetBrains.Annotations;
using UnityEngine;

namespace LoadLevel
{
	public class LoadLevelCtrl : MonoBehaviour
	{
		private AsyncOperation _asyncMerge;

		[SerializeField]
		private UILabel _titleTipLabel;

		[SerializeField]
		private UILabel _tipLabel;

		[SerializeField]
		private UILabel _userNameLabel;

		[SerializeField]
		private UILabel _loadingLabel;

		[SerializeField]
		private UISlider _slider;

		[SerializeField]
		private GameObject _splashObject;

		[SerializeField]
		private UIWidget _background;

		[SerializeField]
		private UIRoot _uiRoot;

		private float _sliderSteps;

		private bool _sliderStepsIsSet;

		private const float CACHING_TIME_BUDGET = 0.1f;

		private readonly string[] _standardTipArray;

		private float _markedProgress;

		private float _currentProgress;

		private float _loadSteps;

		public static bool startupFinished { get; private set; }

		[UsedImplicitly]
		private void Awake()
		{
		}

		[UsedImplicitly]
		private void Update()
		{
		}

		private void SetLabels()
		{
		}

		private void SetColors()
		{
		}

		private void SetUserTip(string loadScreenTitle, UserTip[] userTips)
		{
		}

		private void SetDefaultTip()
		{
		}

		[UsedImplicitly]
		private IEnumerator Start()
		{
			return null;
		}

		private IEnumerator Progress()
		{
			return null;
		}

		private void PoolManager_onProgress(float balancingProgress)
		{
		}

		private void LoadBar()
		{
		}

		private float GetProgress()
		{
			return 0f;
		}

		private void SetCurrentProgress(float progress, float maxDeltaProgress = 1f)
		{
		}

		private void MarkProgress()
		{
		}

		private void UnloadAssets()
		{
		}
	}
}
