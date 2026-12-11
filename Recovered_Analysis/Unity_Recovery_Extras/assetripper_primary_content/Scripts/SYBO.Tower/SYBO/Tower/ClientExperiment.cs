using System;
using System.Runtime.Serialization;

namespace SYBO.Tower;

[Serializable]
public class ClientExperiment : IEquatable<ClientExperiment>
{
	public static readonly ClientExperiment Default;

	[DataMember]
	public string Experiment;

	[DataMember]
	public string Variant;

	public ClientExperiment()
	{
	}

	public ClientExperiment(string experiment, string variant)
	{
	}

	public override string ToString()
	{
		return null;
	}

	public bool Equals(ClientExperiment other)
	{
		return false;
	}

	public static bool Equals(ClientExperiment a, ClientExperiment b)
	{
		return false;
	}
}
