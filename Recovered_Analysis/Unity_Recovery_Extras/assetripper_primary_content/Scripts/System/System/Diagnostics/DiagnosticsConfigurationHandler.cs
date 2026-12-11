using System.Configuration;
using System.Xml;

namespace System.Diagnostics;

[Obsolete]
public class DiagnosticsConfigurationHandler : IConfigurationSectionHandler
{
	public virtual object Create(object parent, object configContext, XmlNode section)
	{
		return null;
	}
}
