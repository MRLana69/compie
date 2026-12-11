using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Rendering;
using UnityEngine.Scripting;

namespace UnityEngine;

public class Material : Object
{
	public Shader shader
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Color color
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Texture mainTexture
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Vector2 mainTextureOffset
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector2 mainTextureScale
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public int renderQueue
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	internal int rawRenderQueue => 0;

	public MaterialGlobalIlluminationFlags globalIlluminationFlags
	{
		get
		{
			return MaterialGlobalIlluminationFlags.None;
		}
		set
		{
		}
	}

	public bool doubleSidedGI
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeProperty]
	public bool enableInstancing
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int passCount => 0;

	public string[] shaderKeywords
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[Obsolete]
	public static Material Create(string scriptContents)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void CreateWithShader([UnityEngine.Writable] Material self, Shader shader)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void CreateWithMaterial([UnityEngine.Writable] Material self, Material source)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void CreateWithString([UnityEngine.Writable] Material self)
	{
	}

	public Material(Shader shader)
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	public Material(Material source)
	{
	}

	[Obsolete]
	public Material(string contents)
	{
	}

	internal static Material GetDefaultMaterial()
	{
		return null;
	}

	internal static Material GetDefaultParticleMaterial()
	{
		return null;
	}

	internal static Material GetDefaultLineMaterial()
	{
		return null;
	}

	private int GetFirstPropertyNameIdByAttribute(ShaderPropertyFlags attributeFlag)
	{
		return 0;
	}

	public bool HasProperty(int nameID)
	{
		return false;
	}

	public bool HasProperty(string name)
	{
		return false;
	}

	public void EnableKeyword(string keyword)
	{
	}

	public void DisableKeyword(string keyword)
	{
	}

	public bool IsKeywordEnabled(string keyword)
	{
		return false;
	}

	[UnityEngine.Bindings.FreeFunction]
	public void SetShaderPassEnabled(string passName, bool enabled)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public bool GetShaderPassEnabled(string passName)
	{
		return false;
	}

	public string GetPassName(int pass)
	{
		return null;
	}

	public int FindPass(string passName)
	{
		return 0;
	}

	public void SetOverrideTag(string tag, string val)
	{
	}

	private string GetTagImpl(string tag, bool currentSubShaderOnly, string defaultValue)
	{
		return null;
	}

	public string GetTag(string tag, bool searchFallbacks, string defaultValue)
	{
		return null;
	}

	public string GetTag(string tag, bool searchFallbacks)
	{
		return null;
	}

	[UnityEngine.Bindings.NativeThrows]
	[UnityEngine.Bindings.FreeFunction]
	public void Lerp(Material start, Material end, float t)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public bool SetPass(int pass)
	{
		return false;
	}

	[UnityEngine.Bindings.FreeFunction]
	public void CopyPropertiesFromMaterial(Material mat)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private string[] GetShaderKeywords()
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private void SetShaderKeywords(string[] names)
	{
	}

	public int ComputeCRC()
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	public string[] GetTexturePropertyNames()
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	public int[] GetTexturePropertyNameIDs()
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private void GetTexturePropertyNamesInternal(object outNames)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private void GetTexturePropertyNameIDsInternal(object outNames)
	{
	}

	public void GetTexturePropertyNames(List<string> outNames)
	{
	}

	public void GetTexturePropertyNameIDs(List<int> outNames)
	{
	}

	private void SetFloatImpl(int name, float value)
	{
	}

	private void SetColorImpl(int name, Color value)
	{
	}

	private void SetMatrixImpl(int name, Matrix4x4 value)
	{
	}

	private void SetTextureImpl(int name, Texture value)
	{
	}

	private void SetRenderTextureImpl(int name, RenderTexture value, RenderTextureSubElement element)
	{
	}

	private void SetBufferImpl(int name, ComputeBuffer value)
	{
	}

	private void SetGraphicsBufferImpl(int name, GraphicsBuffer value)
	{
	}

	private void SetConstantBufferImpl(int name, ComputeBuffer value, int offset, int size)
	{
	}

	private void SetConstantGraphicsBufferImpl(int name, GraphicsBuffer value, int offset, int size)
	{
	}

	private float GetFloatImpl(int name)
	{
		return 0f;
	}

	private Color GetColorImpl(int name)
	{
		return default;
	}

	private Matrix4x4 GetMatrixImpl(int name)
	{
		return default;
	}

	private Texture GetTextureImpl(int name)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private void SetFloatArrayImpl(int name, float[] values, int count)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private void SetVectorArrayImpl(int name, Vector4[] values, int count)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private void SetColorArrayImpl(int name, Color[] values, int count)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private void SetMatrixArrayImpl(int name, Matrix4x4[] values, int count)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private float[] GetFloatArrayImpl(int name)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private Vector4[] GetVectorArrayImpl(int name)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private Color[] GetColorArrayImpl(int name)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private Matrix4x4[] GetMatrixArrayImpl(int name)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private int GetFloatArrayCountImpl(int name)
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	private int GetVectorArrayCountImpl(int name)
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	private int GetColorArrayCountImpl(int name)
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	private int GetMatrixArrayCountImpl(int name)
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	private void ExtractFloatArrayImpl(int name, [Out] float[] val)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private void ExtractVectorArrayImpl(int name, [Out] Vector4[] val)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private void ExtractColorArrayImpl(int name, [Out] Color[] val)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private void ExtractMatrixArrayImpl(int name, [Out] Matrix4x4[] val)
	{
	}

	private Vector4 GetTextureScaleAndOffsetImpl(int name)
	{
		return default;
	}

	private void SetTextureOffsetImpl(int name, Vector2 offset)
	{
	}

	private void SetTextureScaleImpl(int name, Vector2 scale)
	{
	}

	private void SetFloatArray(int name, float[] values, int count)
	{
	}

	private void SetVectorArray(int name, Vector4[] values, int count)
	{
	}

	private void SetColorArray(int name, Color[] values, int count)
	{
	}

	private void SetMatrixArray(int name, Matrix4x4[] values, int count)
	{
	}

	private void ExtractFloatArray(int name, List<float> values)
	{
	}

	private void ExtractVectorArray(int name, List<Vector4> values)
	{
	}

	private void ExtractColorArray(int name, List<Color> values)
	{
	}

	private void ExtractMatrixArray(int name, List<Matrix4x4> values)
	{
	}

	public void SetFloat(string name, float value)
	{
	}

	public void SetFloat(int nameID, float value)
	{
	}

	public void SetInt(string name, int value)
	{
	}

	public void SetInt(int nameID, int value)
	{
	}

	public void SetColor(string name, Color value)
	{
	}

	public void SetColor(int nameID, Color value)
	{
	}

	public void SetVector(string name, Vector4 value)
	{
	}

	public void SetVector(int nameID, Vector4 value)
	{
	}

	public void SetMatrix(string name, Matrix4x4 value)
	{
	}

	public void SetMatrix(int nameID, Matrix4x4 value)
	{
	}

	public void SetTexture(string name, Texture value)
	{
	}

	public void SetTexture(int nameID, Texture value)
	{
	}

	public void SetTexture(string name, RenderTexture value, RenderTextureSubElement element)
	{
	}

	public void SetTexture(int nameID, RenderTexture value, RenderTextureSubElement element)
	{
	}

	public void SetBuffer(string name, ComputeBuffer value)
	{
	}

	public void SetBuffer(int nameID, ComputeBuffer value)
	{
	}

	public void SetBuffer(string name, GraphicsBuffer value)
	{
	}

	public void SetBuffer(int nameID, GraphicsBuffer value)
	{
	}

	public void SetConstantBuffer(string name, ComputeBuffer value, int offset, int size)
	{
	}

	public void SetConstantBuffer(int nameID, ComputeBuffer value, int offset, int size)
	{
	}

	public void SetConstantBuffer(string name, GraphicsBuffer value, int offset, int size)
	{
	}

	public void SetConstantBuffer(int nameID, GraphicsBuffer value, int offset, int size)
	{
	}

	public void SetFloatArray(string name, List<float> values)
	{
	}

	public void SetFloatArray(int nameID, List<float> values)
	{
	}

	public void SetFloatArray(string name, float[] values)
	{
	}

	public void SetFloatArray(int nameID, float[] values)
	{
	}

	public void SetColorArray(string name, List<Color> values)
	{
	}

	public void SetColorArray(int nameID, List<Color> values)
	{
	}

	public void SetColorArray(string name, Color[] values)
	{
	}

	public void SetColorArray(int nameID, Color[] values)
	{
	}

	public void SetVectorArray(string name, List<Vector4> values)
	{
	}

	public void SetVectorArray(int nameID, List<Vector4> values)
	{
	}

	public void SetVectorArray(string name, Vector4[] values)
	{
	}

	public void SetVectorArray(int nameID, Vector4[] values)
	{
	}

	public void SetMatrixArray(string name, List<Matrix4x4> values)
	{
	}

	public void SetMatrixArray(int nameID, List<Matrix4x4> values)
	{
	}

	public void SetMatrixArray(string name, Matrix4x4[] values)
	{
	}

	public void SetMatrixArray(int nameID, Matrix4x4[] values)
	{
	}

	public float GetFloat(string name)
	{
		return 0f;
	}

	public float GetFloat(int nameID)
	{
		return 0f;
	}

	public int GetInt(string name)
	{
		return 0;
	}

	public int GetInt(int nameID)
	{
		return 0;
	}

	public Color GetColor(string name)
	{
		return default;
	}

	public Color GetColor(int nameID)
	{
		return default;
	}

	public Vector4 GetVector(string name)
	{
		return default;
	}

	public Vector4 GetVector(int nameID)
	{
		return default;
	}

	public Matrix4x4 GetMatrix(string name)
	{
		return default;
	}

	public Matrix4x4 GetMatrix(int nameID)
	{
		return default;
	}

	public Texture GetTexture(string name)
	{
		return null;
	}

	public Texture GetTexture(int nameID)
	{
		return null;
	}

	public float[] GetFloatArray(string name)
	{
		return null;
	}

	public float[] GetFloatArray(int nameID)
	{
		return null;
	}

	public Color[] GetColorArray(string name)
	{
		return null;
	}

	public Color[] GetColorArray(int nameID)
	{
		return null;
	}

	public Vector4[] GetVectorArray(string name)
	{
		return null;
	}

	public Vector4[] GetVectorArray(int nameID)
	{
		return null;
	}

	public Matrix4x4[] GetMatrixArray(string name)
	{
		return null;
	}

	public Matrix4x4[] GetMatrixArray(int nameID)
	{
		return null;
	}

	public void GetFloatArray(string name, List<float> values)
	{
	}

	public void GetFloatArray(int nameID, List<float> values)
	{
	}

	public void GetColorArray(string name, List<Color> values)
	{
	}

	public void GetColorArray(int nameID, List<Color> values)
	{
	}

	public void GetVectorArray(string name, List<Vector4> values)
	{
	}

	public void GetVectorArray(int nameID, List<Vector4> values)
	{
	}

	public void GetMatrixArray(string name, List<Matrix4x4> values)
	{
	}

	public void GetMatrixArray(int nameID, List<Matrix4x4> values)
	{
	}

	public void SetTextureOffset(string name, Vector2 value)
	{
	}

	public void SetTextureOffset(int nameID, Vector2 value)
	{
	}

	public void SetTextureScale(string name, Vector2 value)
	{
	}

	public void SetTextureScale(int nameID, Vector2 value)
	{
	}

	public Vector2 GetTextureOffset(string name)
	{
		return default;
	}

	public Vector2 GetTextureOffset(int nameID)
	{
		return default;
	}

	public Vector2 GetTextureScale(string name)
	{
		return default;
	}

	public Vector2 GetTextureScale(int nameID)
	{
		return default;
	}

	private void SetColorImpl_Injected(int name, ref Color value)
	{
	}

	private void SetMatrixImpl_Injected(int name, ref Matrix4x4 value)
	{
	}

	private void GetColorImpl_Injected(int name, out Color ret)
	{
		ret = default;
	}

	private void GetMatrixImpl_Injected(int name, out Matrix4x4 ret)
	{
		ret = default;
	}

	private void GetTextureScaleAndOffsetImpl_Injected(int name, out Vector4 ret)
	{
		ret = default;
	}

	private void SetTextureOffsetImpl_Injected(int name, ref Vector2 offset)
	{
	}

	private void SetTextureScaleImpl_Injected(int name, ref Vector2 scale)
	{
	}
}
