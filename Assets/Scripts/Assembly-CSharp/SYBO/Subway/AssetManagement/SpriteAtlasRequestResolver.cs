using System;
using System.Collections.Generic;
using SYBO.Core.Logging;
using UnityEngine.U2D;

namespace SYBO.Subway.AssetManagement
{
	public class SpriteAtlasRequestResolver
	{
		private Dictionary<string, SpriteAtlasRequest> _requests;

		private Log _logger;

		public SpriteAtlasRequestResolver(Log logger)
		{
		}

		public void Load(string key)
		{
		}

		private void OnSpriteAtlasRequested(string tag, Action<SpriteAtlas> action)
		{
		}
	}
}
