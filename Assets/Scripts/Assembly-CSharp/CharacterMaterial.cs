using System;
using System.Collections.Generic;
using UnityEngine;

public class CharacterMaterial : MonoBehaviour
{
	public enum CharacterMaterialShaderType
	{
		Default = 0,
		Additive = 1,
		Shine = 2
	}

	private class CharacterMaterialPathInfo
	{
		public CharacterMaterialShaderType ShaderType;

		public DeviceInfo.PerformanceLevel PerformanceLevel;

		public string MaterialPath;

		public CharacterMaterialPathInfo(CharacterMaterialShaderType shaderType, DeviceInfo.PerformanceLevel performanceLevel, string materialPath)
		{
		}
	}

	private static List<CharacterMaterialPathInfo> _materialPaths;

	public static void Request(string textureName, CharacterMaterialShaderType shaderType, bool forcePerformanceLevel, DeviceInfo.PerformanceLevel forcedLevel, bool asynchronous, Action<Material> onSucces)
	{
	}

	private static string GetMaterialPath(CharacterMaterialShaderType shaderType, DeviceInfo.PerformanceLevel performanceLevel)
	{
		return null;
	}

	private static void RequestMaterial(string textureName, string materialPath, bool asynchronous, Action<Material> onSucces)
	{
	}

	private static void SetTexture(Material mat, string textureName, bool asynchronous, Action<Material> onSucces)
	{
	}
}
