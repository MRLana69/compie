using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SYBO.Subway.Routes.Builders
{
	[Serializable]
	public abstract class ConstrainingRouteBuilder : RouteBuilder, IConstrainingRouteBuilder
	{
		public const int MinConstraintLength = 180;

		private List<RouteBuilder> _constrainedRouteBuilders;

		[CompilerGenerated]
		private EventHandler m_OnReachedLengthVisibleFromEntry;

		public bool HasReachedLengthVisibleFromEntry => false;

		public int ConstraintStartZ => 0;

		public int ConstraintEndZ => 0;

		public ICollection<RouteBuilder> ConstrainedBuilders => null;

		public abstract ICollection<RouteType> ConstrainedRouteTypes { get; }

		public event EventHandler OnReachedLengthVisibleFromEntry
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

		public abstract RouteConstraint GetConstraint(RouteType routeType);

		public override void UpdateBuilder(float characterWorldZ)
		{
		}

		public void CollectConstrained()
		{
		}

		private void AddFromListIfConstrained(ICollection<RouteBuilder> builders)
		{
		}

		private void AddIfConstrained(RouteBuilder builder)
		{
		}

		public override void ConnectBuilder(RouteBuilder builderToConnect)
		{
		}

		public override void DisconnectBuilder(RouteBuilder builderToDisconnect)
		{
		}

		public bool IsConstrainingStartAt(int rangeStartZ)
		{
			return false;
		}

		public bool IsConstrainingEndAt(int rangeEndZ)
		{
			return false;
		}

		public bool IsConstrainingRange(int startZ, int endZ)
		{
			return false;
		}

		private void OnDrawGizmos()
		{
		}
	}
}
