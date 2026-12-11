using System;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using UnityEngine;

namespace Kiloo.Common.Utility
{
	public class StaticUpdater : MonoBehaviour
	{
		private static StaticUpdater _instance;

		[CompilerGenerated]
		private Action<float> m_onUpdate;

		[CompilerGenerated]
		private Action<float> m_onLateUpdate;

		public static StaticUpdater instance => null;

		public event Action<float> onUpdate
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action<float> onLateUpdate
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		[UsedImplicitly]
		private void Update()
		{
		}

		private void LateUpdate()
		{
		}

		private void Debug()
		{
		}
	}
}
