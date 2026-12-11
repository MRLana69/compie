using SYBO.Subway.Level;

namespace SYBO.Subway.Routes
{
	public struct RouteConstraint
	{
		public readonly EnvironmentKind[] AllowedEnvironmentKinds;

		public static RouteConstraint None;

		public RouteConstraint(EnvironmentKind[] allowedEnvironmentKinds)
		{
			AllowedEnvironmentKinds = null;
		}
	}
}
