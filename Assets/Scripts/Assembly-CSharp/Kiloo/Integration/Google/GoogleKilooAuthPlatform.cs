using System.Collections;
using System.Collections.Generic;
using Kiloo.Common.Backend.Authentication;
using Kiloo.Google;
using UnityEngine;

namespace Kiloo.Integration.Google
{
	public class GoogleKilooAuthPlatform : IKilooAuthPlatform
	{
		public const string NAME = "Google";

		private IGoogleProfile _profile;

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
	}
}
