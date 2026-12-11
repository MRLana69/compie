using System;
using System.Collections.Generic;
using SYBO.Components.UI;
using UnityEngine;

namespace SYBO.Subway
{
	public class BreadcrumbNavigation : AbstractNavigation
	{
		[Serializable]
		private class BreadcrumbNavigationTarget
		{
			public string PathFilter;

			public ViewConfigId ViewConfigId;
		}

		[SerializeField]
		private BreadcrumbNotificationNode _breadcrumbNode;

		[SerializeField]
		private BreadcrumbNotificationNodeMultiplePaths _breadcrumbMultiplePathsNode;

		[SerializeField]
		private BreadcrumbNavigationTarget[] _targets;

		private List<string> GetAllPaths()
		{
			return null;
		}

		public override void ExecuteNavigation()
		{
		}
	}
}
