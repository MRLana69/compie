using System;
using System.Runtime.CompilerServices;

namespace SYBO.Subway.Meta
{
	public abstract class ModelBase
	{
		[CompilerGenerated]
		private Action<ModelBase> m_OnChanged;

		public DateTime LastSaved;

		public int Patch;

		[NonSerialized]
		public bool Dirty;

		private Type _cachedType;

		public abstract string Identifier { get; }

		public abstract string FileName { get; }

		public event Action<ModelBase> OnChanged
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

		public Type GetCachedType()
		{
			return null;
		}

		public void NotifyChanges()
		{
		}

		public void MarkAsDirty()
		{
		}
	}
}
