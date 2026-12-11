using System;
using SYBO.Subway.AssetManagement;

namespace SYBO.Components.UI
{
	public abstract class ViewConfigProvider
	{
		public RequestStatus Status { get; protected set; }

		public abstract void LoadView(string id, Action<ViewConfig> onDone);

		public abstract bool IsLoading();

		public abstract void UnloadView(string id);
	}
}
