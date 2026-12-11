using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Rendering;

namespace UnityEngine;

public sealed class Shader : Object
{
	[Obsolete]
	public static ShaderHardwareTier globalShaderHardwareTier
	{
		get
		{
			return ShaderHardwareTier.Tier1;
		}
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeProperty]
	public int maximumLOD
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeProperty]
	public static int globalMaximumLOD
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public bool isSupported
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return false;
		}
	}

	public static string globalRenderPipeline
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public int renderQueue
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return 0;
		}
	}

	internal DisableBatchingType disableBatching
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return DisableBatchingType.False;
		}
	}

	public int passCount
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return 0;
		}
	}

	public static Shader Find(string name)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	internal static Shader FindBuiltin(string name)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	public static void EnableKeyword(string keyword)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public static void DisableKeyword(string keyword)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public static bool IsKeywordEnabled(string keyword)
	{
		return false;
	}

	[UnityEngine.Bindings.FreeFunction]
	public static void WarmupAllShaders()
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	internal static int TagToID(string name)
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	internal static string IDToTag(int name)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	public static int PropertyToID(string name)
	{
		return 0;
	}

	public Shader GetDependency(string name)
	{
		return null;
	}

	public ShaderTagId FindPassTagValue(int passIndex, ShaderTagId tagName)
	{
		return default;
	}

	[UnityEngine.Bindings.FreeFunction]
	private int Internal_FindPassTagValue(int passIndex, int tagName)
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void SetGlobalFloatImpl(int name, float value)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void SetGlobalVectorImpl(int name, Vector4 value)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void SetGlobalMatrixImpl(int name, Matrix4x4 value)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void SetGlobalTextureImpl(int name, Texture value)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void SetGlobalRenderTextureImpl(int name, RenderTexture value, RenderTextureSubElement element)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void SetGlobalBufferImpl(int name, ComputeBuffer value)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void SetGlobalGraphicsBufferImpl(int name, GraphicsBuffer value)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void SetGlobalConstantBufferImpl(int name, ComputeBuffer value, int offset, int size)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void SetGlobalConstantGraphicsBufferImpl(int name, GraphicsBuffer value, int offset, int size)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private static float GetGlobalFloatImpl(int name)
	{
		return 0f;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static Vector4 GetGlobalVectorImpl(int name)
	{
		return default;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static Matrix4x4 GetGlobalMatrixImpl(int name)
	{
		return default;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static Texture GetGlobalTextureImpl(int name)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void SetGlobalFloatArrayImpl(int name, float[] values, int count)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void SetGlobalVectorArrayImpl(int name, Vector4[] values, int count)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void SetGlobalMatrixArrayImpl(int name, Matrix4x4[] values, int count)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private static float[] GetGlobalFloatArrayImpl(int name)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static Vector4[] GetGlobalVectorArrayImpl(int name)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static Matrix4x4[] GetGlobalMatrixArrayImpl(int name)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static int GetGlobalFloatArrayCountImpl(int name)
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static int GetGlobalVectorArrayCountImpl(int name)
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static int GetGlobalMatrixArrayCountImpl(int name)
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void ExtractGlobalFloatArrayImpl(int name, [Out] float[] val)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void ExtractGlobalVectorArrayImpl(int name, [Out] Vector4[] val)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void ExtractGlobalMatrixArrayImpl(int name, [Out] Matrix4x4[] val)
	{
	}

	private static void SetGlobalFloatArray(int name, float[] values, int count)
	{
	}

	private static void SetGlobalVectorArray(int name, Vector4[] values, int count)
	{
	}

	private static void SetGlobalMatrixArray(int name, Matrix4x4[] values, int count)
	{
	}

	private static void ExtractGlobalFloatArray(int name, List<float> values)
	{
	}

	private static void ExtractGlobalVectorArray(int name, List<Vector4> values)
	{
	}

	private static void ExtractGlobalMatrixArray(int name, List<Matrix4x4> values)
	{
	}

	public static void SetGlobalFloat(string name, float value)
	{
	}

	public static void SetGlobalFloat(int nameID, float value)
	{
	}

	public static void SetGlobalInt(string name, int value)
	{
	}

	public static void SetGlobalInt(int nameID, int value)
	{
	}

	public static void SetGlobalVector(string name, Vector4 value)
	{
	}

	public static void SetGlobalVector(int nameID, Vector4 value)
	{
	}

	public static void SetGlobalColor(string name, Color value)
	{
	}

	public static void SetGlobalColor(int nameID, Color value)
	{
	}

	public static void SetGlobalMatrix(string name, Matrix4x4 value)
	{
	}

	public static void SetGlobalMatrix(int nameID, Matrix4x4 value)
	{
	}

	public static void SetGlobalTexture(string name, Texture value)
	{
	}

	public static void SetGlobalTexture(int nameID, Texture value)
	{
	}

	public static void SetGlobalTexture(string name, RenderTexture value, RenderTextureSubElement element)
	{
	}

	public static void SetGlobalTexture(int nameID, RenderTexture value, RenderTextureSubElement element)
	{
	}

	public static void SetGlobalBuffer(string name, ComputeBuffer value)
	{
	}

	public static void SetGlobalBuffer(int nameID, ComputeBuffer value)
	{
	}

	public static void SetGlobalBuffer(string name, GraphicsBuffer value)
	{
	}

	public static void SetGlobalBuffer(int nameID, GraphicsBuffer value)
	{
	}

	public static void SetGlobalConstantBuffer(string name, ComputeBuffer value, int offset, int size)
	{
	}

	public static void SetGlobalConstantBuffer(int nameID, ComputeBuffer value, int offset, int size)
	{
	}

	public static void SetGlobalConstantBuffer(string name, GraphicsBuffer value, int offset, int size)
	{
	}

	public static void SetGlobalConstantBuffer(int nameID, GraphicsBuffer value, int offset, int size)
	{
	}

	public static void SetGlobalFloatArray(string name, List<float> values)
	{
	}

	public static void SetGlobalFloatArray(int nameID, List<float> values)
	{
	}

	public static void SetGlobalFloatArray(string name, float[] values)
	{
	}

	public static void SetGlobalFloatArray(int nameID, float[] values)
	{
	}

	public static void SetGlobalVectorArray(string name, List<Vector4> values)
	{
	}

	public static void SetGlobalVectorArray(int nameID, List<Vector4> values)
	{
	}

	public static void SetGlobalVectorArray(string name, Vector4[] values)
	{
	}

	public static void SetGlobalVectorArray(int nameID, Vector4[] values)
	{
	}

	public static void SetGlobalMatrixArray(string name, List<Matrix4x4> values)
	{
	}

	public static void SetGlobalMatrixArray(int nameID, List<Matrix4x4> values)
	{
	}

	public static void SetGlobalMatrixArray(string name, Matrix4x4[] values)
	{
	}

	public static void SetGlobalMatrixArray(int nameID, Matrix4x4[] values)
	{
	}

	public static float GetGlobalFloat(string name)
	{
		return 0f;
	}

	public static float GetGlobalFloat(int nameID)
	{
		return 0f;
	}

	public static int GetGlobalInt(string name)
	{
		return 0;
	}

	public static int GetGlobalInt(int nameID)
	{
		return 0;
	}

	public static Vector4 GetGlobalVector(string name)
	{
		return default;
	}

	public static Vector4 GetGlobalVector(int nameID)
	{
		return default;
	}

	public static Color GetGlobalColor(string name)
	{
		return default;
	}

	public static Color GetGlobalColor(int nameID)
	{
		return default;
	}

	public static Matrix4x4 GetGlobalMatrix(string name)
	{
		return default;
	}

	public static Matrix4x4 GetGlobalMatrix(int nameID)
	{
		return default;
	}

	public static Texture GetGlobalTexture(string name)
	{
		return null;
	}

	public static Texture GetGlobalTexture(int nameID)
	{
		return null;
	}

	public static float[] GetGlobalFloatArray(string name)
	{
		return null;
	}

	public static float[] GetGlobalFloatArray(int nameID)
	{
		return null;
	}

	public static Vector4[] GetGlobalVectorArray(string name)
	{
		return null;
	}

	public static Vector4[] GetGlobalVectorArray(int nameID)
	{
		return null;
	}

	public static Matrix4x4[] GetGlobalMatrixArray(string name)
	{
		return null;
	}

	public static Matrix4x4[] GetGlobalMatrixArray(int nameID)
	{
		return null;
	}

	public static void GetGlobalFloatArray(string name, List<float> values)
	{
	}

	public static void GetGlobalFloatArray(int nameID, List<float> values)
	{
	}

	public static void GetGlobalVectorArray(string name, List<Vector4> values)
	{
	}

	public static void GetGlobalVectorArray(int nameID, List<Vector4> values)
	{
	}

	public static void GetGlobalMatrixArray(string name, List<Matrix4x4> values)
	{
	}

	public static void GetGlobalMatrixArray(int nameID, List<Matrix4x4> values)
	{
	}

	private Shader()
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private static string GetPropertyName(Shader shader, int propertyIndex)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static int GetPropertyNameId(Shader shader, int propertyIndex)
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static ShaderPropertyType GetPropertyType(Shader shader, int propertyIndex)
	{
		return ShaderPropertyType.Color;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static string GetPropertyDescription(Shader shader, int propertyIndex)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static ShaderPropertyFlags GetPropertyFlags(Shader shader, int propertyIndex)
	{
		return ShaderPropertyFlags.None;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static string[] GetPropertyAttributes(Shader shader, int propertyIndex)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static Vector4 GetPropertyDefaultValue(Shader shader, int propertyIndex)
	{
		return default;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static TextureDimension GetPropertyTextureDimension(Shader shader, int propertyIndex)
	{
		return TextureDimension.None;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static string GetPropertyTextureDefaultName(Shader shader, int propertyIndex)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static bool FindTextureStackImpl(Shader s, int propertyIdx, out string stackName, out int layerIndex)
	{
		stackName = null;
		layerIndex = default;
		return false;
	}

	private static void CheckPropertyIndex(Shader s, int propertyIndex)
	{
	}

	public int GetPropertyCount()
	{
		return 0;
	}

	public int FindPropertyIndex(string propertyName)
	{
		return 0;
	}

	public string GetPropertyName(int propertyIndex)
	{
		return null;
	}

	public int GetPropertyNameId(int propertyIndex)
	{
		return 0;
	}

	public ShaderPropertyType GetPropertyType(int propertyIndex)
	{
		return ShaderPropertyType.Color;
	}

	public string GetPropertyDescription(int propertyIndex)
	{
		return null;
	}

	public ShaderPropertyFlags GetPropertyFlags(int propertyIndex)
	{
		return ShaderPropertyFlags.None;
	}

	public string[] GetPropertyAttributes(int propertyIndex)
	{
		return null;
	}

	public float GetPropertyDefaultFloatValue(int propertyIndex)
	{
		return 0f;
	}

	public Vector4 GetPropertyDefaultVectorValue(int propertyIndex)
	{
		return default;
	}

	public Vector2 GetPropertyRangeLimits(int propertyIndex)
	{
		return default;
	}

	public TextureDimension GetPropertyTextureDimension(int propertyIndex)
	{
		return TextureDimension.None;
	}

	public string GetPropertyTextureDefaultName(int propertyIndex)
	{
		return null;
	}

	public bool FindTextureStack(int propertyIndex, out string stackName, out int layerIndex)
	{
		stackName = null;
		layerIndex = default;
		return false;
	}

	private static void SetGlobalVectorImpl_Injected(int name, ref Vector4 value)
	{
	}

	private static void SetGlobalMatrixImpl_Injected(int name, ref Matrix4x4 value)
	{
	}

	private static void GetGlobalVectorImpl_Injected(int name, out Vector4 ret)
	{
		ret = default;
	}

	private static void GetGlobalMatrixImpl_Injected(int name, out Matrix4x4 ret)
	{
		ret = default;
	}

	private static void GetPropertyDefaultValue_Injected(Shader shader, int propertyIndex, out Vector4 ret)
	{
		ret = default;
	}
}
