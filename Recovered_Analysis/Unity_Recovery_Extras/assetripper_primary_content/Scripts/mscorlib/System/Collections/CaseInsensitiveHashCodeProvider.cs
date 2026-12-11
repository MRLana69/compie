using System.Globalization;

namespace System.Collections;

[Serializable]
[Obsolete]
public class CaseInsensitiveHashCodeProvider : IHashCodeProvider
{
	private TextInfo m_text;

	public static CaseInsensitiveHashCodeProvider Default => null;

	public CaseInsensitiveHashCodeProvider()
	{
	}

	public CaseInsensitiveHashCodeProvider(CultureInfo culture)
	{
	}

	public int GetHashCode(object obj)
	{
		return 0;
	}
}
