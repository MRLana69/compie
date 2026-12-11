using System;

namespace SYBO.TouchConsolePro.CommandHandlerSystem;

public class CommandHandlerAttribute : Attribute
{
	public string Name { get; set; }

	public string Description { get; set; }
}
