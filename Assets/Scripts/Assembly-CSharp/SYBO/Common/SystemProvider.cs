using System;
using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Common
{
	public class SystemProvider : MonoBehaviour
	{
		private static SystemProvider _instance;

		[SerializeField]
		private List<ScriptableObjectSystem> _systems;

		private Dictionary<Type, ScriptableObjectSystem> _systemDictionary;

		public static SystemProvider Instance => null;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public T GetSystem<T>() where T : ScriptableObjectSystem
		{
			return null;
		}
	}
}
