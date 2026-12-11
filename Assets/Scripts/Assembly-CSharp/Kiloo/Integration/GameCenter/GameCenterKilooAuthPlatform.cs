using System.Collections;
using System.Collections.Generic;
using Kiloo.Common.Backend.Authentication;
using UnityEngine;

namespace Kiloo.Integration.GameCenter
{
	public class GameCenterKilooAuthPlatform : IKilooAuthPlatform
	{
		public const string NAME = "GameCenter";

		private bool _updated;

		private Dictionary<string, string> _value;

		private string _signature;

		public string name => null;

		public IDictionary<string, string> value => null;

		public string signature => null;

		public Coroutine UpdateAsync()
		{
			return null;
		}

		private IEnumerator UpdateAsyncCoroutine()
		{
			return null;
		}

		private void IsUpdatedOrThrow()
		{
		}

		private static void LogError(string msg)
		{
		}
	}
}
