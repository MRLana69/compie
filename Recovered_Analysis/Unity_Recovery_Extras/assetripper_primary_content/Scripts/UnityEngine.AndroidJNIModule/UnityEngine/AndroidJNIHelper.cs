using System;
using UnityEngine.Scripting;

namespace UnityEngine;

[UnityEngine.Scripting.UsedByNativeCode]
public static class AndroidJNIHelper
{
	public static bool debug
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public static IntPtr GetConstructorID(IntPtr javaClass)
	{
		return (IntPtr)0;
	}

	public static IntPtr GetConstructorID(IntPtr javaClass, string signature)
	{
		return (IntPtr)0;
	}

	public static IntPtr GetMethodID(IntPtr javaClass, string methodName)
	{
		return (IntPtr)0;
	}

	public static IntPtr GetMethodID(IntPtr javaClass, string methodName, string signature)
	{
		return (IntPtr)0;
	}

	public static IntPtr GetMethodID(IntPtr javaClass, string methodName, string signature, bool isStatic)
	{
		return (IntPtr)0;
	}

	public static IntPtr GetFieldID(IntPtr javaClass, string fieldName)
	{
		return (IntPtr)0;
	}

	public static IntPtr GetFieldID(IntPtr javaClass, string fieldName, string signature)
	{
		return (IntPtr)0;
	}

	public static IntPtr GetFieldID(IntPtr javaClass, string fieldName, string signature, bool isStatic)
	{
		return (IntPtr)0;
	}

	public static IntPtr CreateJavaRunnable(AndroidJavaRunnable jrunnable)
	{
		return (IntPtr)0;
	}

	public static IntPtr CreateJavaProxy(AndroidJavaProxy proxy)
	{
		return (IntPtr)0;
	}

	public static IntPtr ConvertToJNIArray(Array array)
	{
		return (IntPtr)0;
	}

	public static jvalue[] CreateJNIArgArray(object[] args)
	{
		return null;
	}

	public static void DeleteJNIArgArray(object[] args, jvalue[] jniArgs)
	{
	}

	public static IntPtr GetConstructorID(IntPtr jclass, object[] args)
	{
		return (IntPtr)0;
	}

	public static IntPtr GetMethodID(IntPtr jclass, string methodName, object[] args, bool isStatic)
	{
		return (IntPtr)0;
	}

	public static string GetSignature(object obj)
	{
		return null;
	}

	public static string GetSignature(object[] args)
	{
		return null;
	}

	public static ArrayType ConvertFromJNIArray<ArrayType>(IntPtr array)
	{
		return default;
	}

	public static IntPtr GetMethodID<ReturnType>(IntPtr jclass, string methodName, object[] args, bool isStatic)
	{
		return (IntPtr)0;
	}

	public static IntPtr GetFieldID<FieldType>(IntPtr jclass, string fieldName, bool isStatic)
	{
		return (IntPtr)0;
	}

	public static string GetSignature<ReturnType>(object[] args)
	{
		return null;
	}
}
