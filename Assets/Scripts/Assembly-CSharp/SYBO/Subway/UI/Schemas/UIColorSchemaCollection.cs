using System;
using System.Collections.Generic;
using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway.UI.Schemas
{
	[Serializable]
	[EasyScriptableObject]
	public class UIColorSchemaCollection : ScriptableObject
	{
		[SerializeField]
		private List<UIColorSchemaGroup> _groups;

		private Dictionary<Type, UIColorSchemaGroup> _map;

		public string[] GetAllSchemaIDs()
		{
			return null;
		}

		public T GetGroup<T>() where T : UIColorSchemaGroup
		{
			return null;
		}

		public string[] GetGroupSchemas<T>() where T : UIColorSchemaGroup
		{
			return null;
		}

		public string[] GetGroupSchemas(Type type)
		{
			return null;
		}

		public T Get<T>(string id) where T : UIColorSchema
		{
			return null;
		}

		public UIColorSchema Get(string id, Type type)
		{
			return null;
		}
	}
}
