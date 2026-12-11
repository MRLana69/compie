using System.Collections.Generic;
using System.Threading.Tasks;
using SYBO.Common;
using SYBO.Core.Logging;
using UnityEngine;

namespace SYBO.Subway.Bootstraps
{
	[EasyScriptableObject]
	public class SubwayBootstrapItemAsyncComposite : BootstrapItemAsync
	{
		private const string MenuName = "BootstrapItemAsyncComposite";

		[SerializeField]
		private List<BootstrapItemAsync> _bootstrapItems;

		public override void Initialize(Log logger)
		{
		}

		protected override Task RefreshImplementation()
		{
			return null;
		}

		public override T GetAs<T>()
		{
			return null;
		}
	}
}
