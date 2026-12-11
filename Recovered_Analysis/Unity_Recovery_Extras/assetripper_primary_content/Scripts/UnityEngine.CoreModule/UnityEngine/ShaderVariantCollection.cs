using UnityEngine.Rendering;

namespace UnityEngine;

public sealed class ShaderVariantCollection : Object
{
	public struct ShaderVariant
	{
		public Shader shader;

		public PassType passType;

		public string[] keywords;
	}

	public int shaderCount => 0;

	public int variantCount => 0;

	public bool isWarmedUp => false;

	private bool AddVariant(Shader shader, PassType passType, string[] keywords)
	{
		return false;
	}

	private bool RemoveVariant(Shader shader, PassType passType, string[] keywords)
	{
		return false;
	}

	private bool ContainsVariant(Shader shader, PassType passType, string[] keywords)
	{
		return false;
	}

	public void Clear()
	{
	}

	public void WarmUp()
	{
	}

	private static void Internal_Create([UnityEngine.Writable] ShaderVariantCollection svc)
	{
	}

	public bool Add(ShaderVariant variant)
	{
		return false;
	}

	public bool Remove(ShaderVariant variant)
	{
		return false;
	}

	public bool Contains(ShaderVariant variant)
	{
		return false;
	}
}
