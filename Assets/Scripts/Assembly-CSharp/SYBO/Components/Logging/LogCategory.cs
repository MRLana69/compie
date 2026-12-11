using System;
using System.Diagnostics;
using UnityEngine;

namespace SYBO.Components.Logging
{
	public abstract class LogCategory : IWriteLog
	{
		public readonly int CategoryId;

		public string CategoryText;

		public string MessagePrefix;

		public int Level;

		public int HideStackLevel;

		protected static readonly object[] _zeroArgs;

		[ThreadStatic]
		protected static object[] _singleArgThreadStatic;

		[ThreadStatic]
		protected static object[] _twoArgsThreadStatic;

		[ThreadStatic]
		protected static object[] _threeArgsThreadStatic;

		public static ILogPlatform LogEngine { get; set; }

		protected static object[] _singleArg => null;

		protected static object[] _twoArgs => null;

		protected static object[] _threeArgs => null;

		public LogCategory(int categoryId)
		{
		}

		public virtual string[] GetCallstackPrefixes()
		{
			return null;
		}

		public bool ApplySetting(LogCategorySettings setting)
		{
			return false;
		}

		[DebuggerHidden]
		public void LogFormat(string format)
		{
		}

		[DebuggerHidden]
		public void LogFormat(string format, object arg1)
		{
		}

		[DebuggerHidden]
		public void LogFormat(string format, object arg1, object arg2)
		{
		}

		[DebuggerHidden]
		public void LogFormat(string format, object arg1, object arg2, object arg3)
		{
		}

		[DebuggerHidden]
		public void LogFormat(string format, params object[] args)
		{
		}

		public void LogFormat(int level, string format)
		{
		}

		public void LogFormat(int level, string format, object arg1)
		{
		}

		public void LogFormat(int level, string format, object arg1, object arg2)
		{
		}

		public void LogFormat(int level, string format, object arg1, object arg2, object arg3)
		{
		}

		public void LogFormat(int level, string format, params object[] args)
		{
		}

		public void LogFormat(Enum level, string format)
		{
		}

		public void LogFormat(Enum level, string format, object arg1)
		{
		}

		public void LogFormat(Enum level, string format, object arg1, object arg2)
		{
		}

		public void LogFormat(Enum level, string format, object arg1, object arg2, object arg3)
		{
		}

		public void LogFormat(Enum level, string format, params object[] args)
		{
		}

		public void LogLongString(int level, string data)
		{
		}

		public void LogLongString(Enum level, string data)
		{
		}

		public void LogWarningFormat(string format)
		{
		}

		public void LogWarningFormat(string format, object arg1)
		{
		}

		public void LogWarningFormat(string format, object arg1, object arg2)
		{
		}

		public void LogWarningFormat(string format, object arg1, object arg2, object arg3)
		{
		}

		public void LogWarningFormat(string format, params object[] args)
		{
		}

		public void LogWarningFormat(int level, string format)
		{
		}

		public void LogWarningFormat(int level, string format, object arg1)
		{
		}

		public void LogWarningFormat(int level, string format, object arg1, object arg2)
		{
		}

		public void LogWarningFormat(int level, string format, object arg1, object arg2, object arg3)
		{
		}

		public void LogWarningFormat(int level, string format, params object[] args)
		{
		}

		public void LogWarningFormat(Enum level, string format)
		{
		}

		public void LogWarningFormat(Enum level, string format, object arg1)
		{
		}

		public void LogWarningFormat(Enum level, string format, object arg1, object arg2)
		{
		}

		public void LogWarningFormat(Enum level, string format, object arg1, object arg2, object arg3)
		{
		}

		public void LogWarningFormat(Enum level, string format, params object[] args)
		{
		}

		public void LogErrorFormat(string format)
		{
		}

		public void LogErrorFormat(string format, object arg1)
		{
		}

		public void LogErrorFormat(string format, object arg1, object arg2)
		{
		}

		public void LogErrorFormat(string format, object arg1, object arg2, object arg3)
		{
		}

		public void LogErrorFormat(string format, params object[] args)
		{
		}

		public void LogErrorFormat(int level, string format)
		{
		}

		public void LogErrorFormat(int level, string format, object arg1)
		{
		}

		public void LogErrorFormat(int level, string format, object arg1, object arg2)
		{
		}

		public void LogErrorFormat(int level, string format, object arg1, object arg2, object arg3)
		{
		}

		public void LogErrorFormat(int level, string format, params object[] args)
		{
		}

		public void LogErrorFormat(Enum level, string format)
		{
		}

		public void LogErrorFormat(Enum level, string format, object arg1)
		{
		}

		public void LogErrorFormat(Enum level, string format, object arg1, object arg2)
		{
		}

		public void LogErrorFormat(Enum level, string format, object arg1, object arg2, object arg3)
		{
		}

		public void LogErrorFormat(Enum level, string format, params object[] args)
		{
		}

		public void LogException(Exception exception)
		{
		}

		public void LogException(int level, Exception exception)
		{
		}

		public void LogException(Enum level, Exception exception)
		{
		}

		[DebuggerHidden]
		public void LogFormat(UnityEngine.Object context, string format)
		{
		}

		[DebuggerHidden]
		public void LogFormat(UnityEngine.Object context, string format, object arg1)
		{
		}

		[DebuggerHidden]
		public void LogFormat(UnityEngine.Object context, string format, object arg1, object arg2)
		{
		}

		[DebuggerHidden]
		public void LogFormat(UnityEngine.Object context, string format, object arg1, object arg2, object arg3)
		{
		}

		[DebuggerHidden]
		public void LogFormat(UnityEngine.Object context, string format, params object[] args)
		{
		}

		public void LogFormat(UnityEngine.Object context, int level, string format)
		{
		}

		public void LogFormat(UnityEngine.Object context, int level, string format, object arg1)
		{
		}

		public void LogFormat(UnityEngine.Object context, int level, string format, object arg1, object arg2)
		{
		}

		public void LogFormat(UnityEngine.Object context, int level, string format, object arg1, object arg2, object arg3)
		{
		}

		public void LogFormat(UnityEngine.Object context, int level, string format, params object[] args)
		{
		}

		public void LogFormat(UnityEngine.Object context, Enum level, string format)
		{
		}

		public void LogFormat(UnityEngine.Object context, Enum level, string format, object arg1)
		{
		}

		public void LogFormat(UnityEngine.Object context, Enum level, string format, object arg1, object arg2)
		{
		}

		public void LogFormat(UnityEngine.Object context, Enum level, string format, object arg1, object arg2, object arg3)
		{
		}

		public void LogFormat(UnityEngine.Object context, Enum level, string format, params object[] args)
		{
		}

		public void LogWarningFormat(UnityEngine.Object context, string format)
		{
		}

		public void LogWarningFormat(UnityEngine.Object context, string format, object arg1)
		{
		}

		public void LogWarningFormat(UnityEngine.Object context, string format, object arg1, object arg2)
		{
		}

		public void LogWarningFormat(UnityEngine.Object context, string format, object arg1, object arg2, object arg3)
		{
		}

		public void LogWarningFormat(UnityEngine.Object context, string format, params object[] args)
		{
		}

		public void LogWarningFormat(UnityEngine.Object context, int level, string format)
		{
		}

		public void LogWarningFormat(UnityEngine.Object context, int level, string format, object arg1)
		{
		}

		public void LogWarningFormat(UnityEngine.Object context, int level, string format, object arg1, object arg2)
		{
		}

		public void LogWarningFormat(UnityEngine.Object context, int level, string format, object arg1, object arg2, object arg3)
		{
		}

		public void LogWarningFormat(UnityEngine.Object context, int level, string format, params object[] args)
		{
		}

		public void LogWarningFormat(UnityEngine.Object context, Enum level, string format)
		{
		}

		public void LogWarningFormat(UnityEngine.Object context, Enum level, string format, object arg1)
		{
		}

		public void LogWarningFormat(UnityEngine.Object context, Enum level, string format, object arg1, object arg2)
		{
		}

		public void LogWarningFormat(UnityEngine.Object context, Enum level, string format, object arg1, object arg2, object arg3)
		{
		}

		public void LogWarningFormat(UnityEngine.Object context, Enum level, string format, params object[] args)
		{
		}

		public void LogErrorFormat(UnityEngine.Object context, string format)
		{
		}

		public void LogErrorFormat(UnityEngine.Object context, string format, object arg1)
		{
		}

		public void LogErrorFormat(UnityEngine.Object context, string format, object arg1, object arg2)
		{
		}

		public void LogErrorFormat(UnityEngine.Object context, string format, object arg1, object arg2, object arg3)
		{
		}

		public void LogErrorFormat(UnityEngine.Object context, string format, params object[] args)
		{
		}

		public void LogErrorFormat(UnityEngine.Object context, int level, string format)
		{
		}

		public void LogErrorFormat(UnityEngine.Object context, int level, string format, object arg1)
		{
		}

		public void LogErrorFormat(UnityEngine.Object context, int level, string format, object arg1, object arg2)
		{
		}

		public void LogErrorFormat(UnityEngine.Object context, int level, string format, object arg1, object arg2, object arg3)
		{
		}

		public void LogErrorFormat(UnityEngine.Object context, int level, string format, params object[] args)
		{
		}

		public void LogErrorFormat(UnityEngine.Object context, Enum level, string format)
		{
		}

		public void LogErrorFormat(UnityEngine.Object context, Enum level, string format, object arg1)
		{
		}

		public void LogErrorFormat(UnityEngine.Object context, Enum level, string format, object arg1, object arg2)
		{
		}

		public void LogErrorFormat(UnityEngine.Object context, Enum level, string format, object arg1, object arg2, object arg3)
		{
		}

		public void LogErrorFormat(UnityEngine.Object context, Enum level, string format, params object[] args)
		{
		}

		void IWriteLog.LogFormat(int level, string format)
		{
		}

		void IWriteLog.LogFormat(int level, string format, object arg1)
		{
		}

		void IWriteLog.LogFormat(int level, string format, object arg1, object arg2)
		{
		}

		void IWriteLog.LogFormat(int level, string format, object arg1, object arg2, object arg3)
		{
		}

		void IWriteLog.LogFormat(int level, string format, params object[] args)
		{
		}

		void IWriteLog.LogLongString(int level, string data)
		{
		}

		void IWriteLog.LogWarningFormat(int level, string format)
		{
		}

		void IWriteLog.LogWarningFormat(int level, string format, object arg1)
		{
		}

		void IWriteLog.LogWarningFormat(int level, string format, object arg1, object arg2)
		{
		}

		void IWriteLog.LogWarningFormat(int level, string format, object arg1, object arg2, object arg3)
		{
		}

		void IWriteLog.LogWarningFormat(int level, string format, params object[] args)
		{
		}

		void IWriteLog.LogFormat(UnityEngine.Object context, int level, string format)
		{
		}

		void IWriteLog.LogFormat(UnityEngine.Object context, int level, string format, object arg1)
		{
		}

		void IWriteLog.LogFormat(UnityEngine.Object context, int level, string format, object arg1, object arg2)
		{
		}

		void IWriteLog.LogFormat(UnityEngine.Object context, int level, string format, object arg1, object arg2, object arg3)
		{
		}

		void IWriteLog.LogFormat(UnityEngine.Object context, int level, string format, params object[] args)
		{
		}

		void IWriteLog.LogWarningFormat(UnityEngine.Object context, int level, string format)
		{
		}

		void IWriteLog.LogWarningFormat(UnityEngine.Object context, int level, string format, object arg1)
		{
		}

		void IWriteLog.LogWarningFormat(UnityEngine.Object context, int level, string format, object arg1, object arg2)
		{
		}

		void IWriteLog.LogWarningFormat(UnityEngine.Object context, int level, string format, object arg1, object arg2, object arg3)
		{
		}

		void IWriteLog.LogWarningFormat(UnityEngine.Object context, int level, string format, params object[] args)
		{
		}
	}
}
