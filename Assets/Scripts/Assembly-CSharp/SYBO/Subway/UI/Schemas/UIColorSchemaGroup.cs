using System;
using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway.UI.Schemas
{
	[Serializable]
	public abstract class UIColorSchemaGroup : ScriptableObject
	{
		public abstract Type GetSchemaType();

		public abstract Type GetGroupType();

		public abstract UIColorSchema GetSchema(string id);

		public abstract UIColorSchema GetDefaultSchema(string id);

		public abstract string[] GetAllSchemaIDs();

		public abstract void AddSchema(UIColorSchema schema, bool asDefault);
	}
	[Serializable]
	public abstract class UIColorSchemaGroup<T> : UIColorSchemaGroup where T : UIColorSchema
	{
		[SerializeField]
		private T[] _schemas;

		[SerializeField]
		[Space]
		private T[] _defaultSchemas;

		private Dictionary<string, T> _map;

		private Type _cachedSchemaType;

		private Type _cachedGroupType;

		public override string[] GetAllSchemaIDs()
		{
			return null;
		}

		public override UIColorSchema GetSchema(string id)
		{
			return null;
		}

		public override UIColorSchema GetDefaultSchema(string id)
		{
			return null;
		}

		public override void AddSchema(UIColorSchema schema, bool asDefault)
		{
		}

		public override Type GetSchemaType()
		{
			return null;
		}

		public override Type GetGroupType()
		{
			return null;
		}
	}
}
