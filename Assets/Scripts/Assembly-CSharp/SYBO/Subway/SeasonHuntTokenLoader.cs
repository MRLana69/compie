using System;
using SYBO.Subway.AssetManagement;
using UnityEngine;

namespace SYBO.Subway
{
	public class SeasonHuntTokenLoader : AbstractAssetLoaderBehavior<GameObject>
	{
		[SerializeField]
		private bool _loadOnEnable;

		[SerializeField]
		private bool _setLayer;

		private GameObject _currentSeasonToken;

		public Action OnTokenLoaded { get; set; }

		protected override void OnInnerEnabled()
		{
		}

		protected override void OnInnerDisabled()
		{
		}

		protected override void OnRequestStarted()
		{
		}

		protected override void OnRequestStopped()
		{
		}

		protected override void OnRequestSuccess(GameObject token)
		{
		}

		protected override void OnRequestError()
		{
		}

		protected override void OnAwake()
		{
		}

		public void LoadToken()
		{
		}
	}
}
