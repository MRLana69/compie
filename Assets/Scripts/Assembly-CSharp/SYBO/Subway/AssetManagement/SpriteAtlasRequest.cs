using System;
using System.Collections.Generic;
using SYBO.Core.Logging;
using UnityEngine.U2D;

namespace SYBO.Subway.AssetManagement
{
	internal class SpriteAtlasRequest
	{
		private List<Action<SpriteAtlas>> _delayedCalls;

		private AbstractAssetLoader<SpriteAtlas> _loader;

		private SpriteAtlas _atlas;

		private Log _logger;

		private string _id;

		public SpriteAtlasRequest(string id, Log logger)
		{
		}

		private void OnAssetSuccess(SpriteAtlas atlas)
		{
		}

		private void OnAssetFailed()
		{
		}

		public void Register(Action<SpriteAtlas> action)
		{
		}
	}
}
