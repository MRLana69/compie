using System;
using SYBO.Subway.UI.Schemas;
using UnityEngine;

namespace SYBO.Components.UI
{
	public class UIColorSchemaProvider : MonoBehaviour
	{
		private UIColorSchemaCollection _schemas;

		public void SetSchemas(UIColorSchemaCollection collection)
		{
		}

		public string[] GetAllSchemaIDs()
		{
			return null;
		}

		public string[] GetGroupSchemas<T>() where T : UIColorSchemaGroup
		{
			return null;
		}

		public T Get<T>(string id) where T : UIColorSchema
		{
			return null;
		}

		public UIColorSchema Get(string id, Type groupType)
		{
			return null;
		}
	}
}
