using System.Collections;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace System.Data;

public abstract class DataRelationCollection : InternalDataCollectionBase
{
	internal sealed class DataTableRelationCollection : DataRelationCollection
	{
		private readonly DataTable _table;

		private readonly ArrayList _relations;

		private readonly bool _fParentCollection;

		[CompilerGenerated]
		private CollectionChangeEventHandler m_RelationPropertyChanged;

		protected override ArrayList List => null;

		// C# has no syntax for parameterized property 'Item'.
		public override DataRelation get_Item(int index)
		{
			return null;
		}

		// C# has no syntax for parameterized property 'Item'.
		public override DataRelation get_Item(string name)
		{
			return null;
		}

		internal event CollectionChangeEventHandler RelationPropertyChanged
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

		internal DataTableRelationCollection(DataTable table, bool fParentCollection)
		{
		}

		private void EnsureDataSet()
		{
		}

		protected override DataSet GetDataSet()
		{
			return null;
		}

		private void AddCache(DataRelation relation)
		{
		}

		protected override void AddCore(DataRelation relation)
		{
		}

		private void RemoveCache(DataRelation relation)
		{
		}

		protected override void RemoveCore(DataRelation relation)
		{
		}
	}

	internal sealed class DataSetRelationCollection : DataRelationCollection
	{
		private readonly DataSet _dataSet;

		private readonly ArrayList _relations;

		private DataRelation[] _delayLoadingRelations;

		protected override ArrayList List => null;

		// C# has no syntax for parameterized property 'Item'.
		public override DataRelation get_Item(int index)
		{
			return null;
		}

		// C# has no syntax for parameterized property 'Item'.
		public override DataRelation get_Item(string name)
		{
			return null;
		}

		internal DataSetRelationCollection(DataSet dataSet)
		{
		}

		public override void Clear()
		{
		}

		protected override DataSet GetDataSet()
		{
			return null;
		}

		protected override void AddCore(DataRelation relation)
		{
		}

		protected override void RemoveCore(DataRelation relation)
		{
		}
	}

	private DataRelation _inTransition;

	private int _defaultNameIndex;

	private CollectionChangeEventHandler _onCollectionChangedDelegate;

	private CollectionChangeEventHandler _onCollectionChangingDelegate;

	private static int s_objectTypeCount;

	private readonly int _objectID;

	internal int ObjectID => 0;

	// C# has no syntax for parameterized property 'Item'.
	public abstract DataRelation get_Item(int index);

	// C# has no syntax for parameterized property 'Item'.
	public abstract DataRelation get_Item(string name);

	public event CollectionChangeEventHandler CollectionChanged
	{
		add
		{
		}
		remove
		{
		}
	}

	public void Add(DataRelation relation)
	{
	}

	protected virtual void AddCore(DataRelation relation)
	{
	}

	internal string AssignName()
	{
		return null;
	}

	public virtual void Clear()
	{
	}

	public virtual bool Contains(string name)
	{
		return false;
	}

	internal int InternalIndexOf(string name)
	{
		return 0;
	}

	protected abstract DataSet GetDataSet();

	private string MakeName(int index)
	{
		return null;
	}

	protected virtual void OnCollectionChanged(CollectionChangeEventArgs ccevent)
	{
	}

	protected virtual void OnCollectionChanging(CollectionChangeEventArgs ccevent)
	{
	}

	internal void RegisterName(string name)
	{
	}

	public void Remove(DataRelation relation)
	{
	}

	public void RemoveAt(int index)
	{
	}

	protected virtual void RemoveCore(DataRelation relation)
	{
	}

	internal void UnregisterName(string name)
	{
	}
}
