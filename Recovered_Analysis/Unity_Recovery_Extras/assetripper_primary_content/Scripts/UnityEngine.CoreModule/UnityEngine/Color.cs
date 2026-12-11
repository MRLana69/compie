using System;
using UnityEngine.Scripting;

namespace UnityEngine;

[UnityEngine.Scripting.RequiredByNativeCode]
public struct Color : IEquatable<Color>, IFormattable
{
	public float r = 0f;

	public float g = 0f;

	public float b = 0f;

	public float a = 0f;

	public static Color red => default;

	public static Color green => default;

	public static Color blue => default;

	public static Color white => default;

	public static Color black => default;

	public static Color yellow => default;

	public static Color cyan => default;

	public static Color magenta => default;

	public static Color gray => default;

	public static Color clear => default;

	public Color linear => default;

	public Color gamma => default;

	public float maxColorComponent => 0f;

	public Color(float r, float g, float b, float a)
	{
	}

	public Color(float r, float g, float b)
	{
	}

	public override string ToString()
	{
		return null;
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		return null;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object other)
	{
		return false;
	}

	public bool Equals(Color other)
	{
		return false;
	}

	public static Color operator +(Color a, Color b)
	{
		return default;
	}

	public static Color operator -(Color a, Color b)
	{
		return default;
	}

	public static Color operator *(Color a, Color b)
	{
		return default;
	}

	public static Color operator *(Color a, float b)
	{
		return default;
	}

	public static bool operator ==(Color lhs, Color rhs)
	{
		return false;
	}

	public static bool operator !=(Color lhs, Color rhs)
	{
		return false;
	}

	public static Color Lerp(Color a, Color b, float t)
	{
		return default;
	}

	internal Color RGBMultiplied(float multiplier)
	{
		return default;
	}

	public static implicit operator Vector4(Color c)
	{
		return default;
	}

	public static implicit operator Color(Vector4 v)
	{
		return default;
	}
}
