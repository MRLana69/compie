using System;

namespace SYBO.Tower;

[Serializable]
public enum ManifestLifecycle
{
	unknown = 0,
	planned = 1,
	testing = 2,
	development = 3,
	qa = 4,
	production = 5,
	deprecated = 6,
	canceled = 7,
	retired = 8
}
