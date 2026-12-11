using System;
using System.Collections;
using JetBrains.Annotations;
using UnityEngine;

namespace Kiloo.Common.Utility
{
	public class Wait
	{
		public class Config
		{
			public struct TimeConfig
			{
				private readonly Config _config;

				public TimeConfig(Config wait)
				{
					_config = null;
				}

				public Config ScaledSeconds()
				{
					return null;
				}

				public Config UnscaledSeconds()
				{
					return null;
				}
			}

			private float _time;

			private TimeOption _timeOption;

			private Func<bool> _whileCondition;

			private Func<bool> _pauseWhileCondition;

			private Action _thenInvokeAction;

			private Action<Config> _thenInvokeActionWithConfig;

			public bool didTimeout { get; private set; }

			public bool isDone { get; private set; }

			public TimeConfig For(float time)
			{
				return default;
			}

			public Config While(Func<bool> condition)
			{
				return null;
			}

			public Config PauseWhile(Func<bool> condition)
			{
				return null;
			}

			public Config ThenInvoke(Action action)
			{
				return null;
			}

			public Config ThenInvoke(Action<Config> action)
			{
				return null;
			}

			public Coroutine StartCoroutine()
			{
				return null;
			}

			public Coroutine StartCoroutineOn([NotNull] MonoBehaviour proxy)
			{
				return null;
			}

			private IEnumerator WaitCoroutine()
			{
				return null;
			}
		}

		public static Config.TimeConfig For(float time)
		{
			return default;
		}

		public static Config While(Func<bool> condition)
		{
			return null;
		}

		private static void Log(string msg)
		{
		}
	}
}
