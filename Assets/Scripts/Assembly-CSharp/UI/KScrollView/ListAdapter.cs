using System.Collections.Generic;

namespace UI.KScrollView
{
	public class ListAdapter<T> : AbstractListAdapter
	{
		public List<T> dataList { get; protected set; }

		protected ListAdapter(List<T> list)
		{
		}

		protected T GetDataItem(int index)
		{
			return default;
		}

		public override int GetDataEntryCount()
		{
			return 0;
		}

		public override Container GetContainer(Container container, int dataIndex, bool isMeasurePass = false)
		{
			return null;
		}
	}
}
