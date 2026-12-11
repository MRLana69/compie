using System;
using System.Reflection;

namespace SYBO.TouchConsolePro.CommandHandlerSystem;

public class AutocompleteAttribute : Attribute
{
	public MethodInfo MethodInfo { get; }

	public AutocompleteAttribute(Type type, string methodName = "Autocomplete")
	{
	}
}
