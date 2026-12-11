using System.Collections.Generic;

namespace SYBO.Components.UI
{
	public class UISettings
	{
		public string ButtonTemplatePath;

		public string ToggleTemplatePath;

		public string ProgressBarTemplatePath;

		public string SliceTemplatePath;

		public string LibraryRootDirectory;

		public string LibraryItemPrefixes;

		public string SliceSearchQuery;

		public List<UIWidgetCategorySettings> Categories;

		public UIWidgetCategorySettings GetSettings(string categoryName)
		{
			return null;
		}
	}
}
