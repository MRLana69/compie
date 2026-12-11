using System;
using System.Runtime.CompilerServices;

namespace UI.KScrollView
{
	public abstract class AbstractListAdapter
	{
		[CompilerGenerated]
		private Action<int> m_onNotifyDataSetChanged;

		public event Action<int> onNotifyDataSetChanged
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

		public abstract int GetDataEntryCount();

		public abstract Container GetContainer(Container container, int dataIndex, bool isMeasurePass = false);

		public virtual int GetModelType(int index)
		{
			return 0;
		}

		public void NotifyDataSetChanged(int selection = 0)
		{
		}
	}
}
