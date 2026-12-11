using System.Collections;

namespace System.Data;

public class DataViewSettingCollection
{
	private readonly DataViewManager _dataViewManager;

	private readonly Hashtable _list;

	// C# has no syntax for parameterized property 'Item'.
	public virtual DataViewSetting get_Item(DataTable table)
	{
		return null;
	}

	public virtual void set_Item(DataTable table, DataViewSetting value)
	{
	}

	internal void Remove(DataTable table)
	{
	}
}
