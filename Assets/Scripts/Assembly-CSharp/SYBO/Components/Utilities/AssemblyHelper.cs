using System;
using System.Collections.Generic;
using System.Reflection;

namespace SYBO.Components.Utilities
{
	public class AssemblyHelper
	{
		private static AssemblyHelper _instance;

		private readonly Dictionary<string, Assembly> _assemblyMap;

		private readonly Dictionary<string, Type> _typeMap;

		protected AssemblyHelper()
		{
		}

		public static Type GetTypeOrNull(string typeName, string assemblyNameHint)
		{
			return null;
		}
	}
}
