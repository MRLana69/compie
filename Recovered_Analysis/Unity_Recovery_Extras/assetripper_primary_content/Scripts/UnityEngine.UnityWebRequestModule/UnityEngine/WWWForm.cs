using System.Collections.Generic;
using System.Text;

namespace UnityEngine;

public class WWWForm
{
	private List<byte[]> formData;

	private List<string> fieldNames;

	private List<string> fileNames;

	private List<string> types;

	private byte[] boundary;

	private bool containsFiles;

	internal static Encoding DefaultEncoding => null;

	public Dictionary<string, string> headers => null;

	public byte[] data => null;

	public void AddField(string fieldName, string value)
	{
	}

	public void AddField(string fieldName, string value, Encoding e)
	{
	}
}
