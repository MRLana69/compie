using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PackedPlayModeBuildLogs
{
	[Serializable]
	public struct RuntimeBuildLog(LogType type, string message)
	{
		public LogType Type = LogType.Error;

		public string Message = null;
	}

	[SerializeField]
	private List<RuntimeBuildLog> m_RuntimeBuildLogs;

	public List<RuntimeBuildLog> RuntimeBuildLogs
	{
		get
		{
			return null;
		}
		set
		{
		}
	}
}
