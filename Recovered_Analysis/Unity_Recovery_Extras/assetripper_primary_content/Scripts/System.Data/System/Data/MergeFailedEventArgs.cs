namespace System.Data;

public class MergeFailedEventArgs : EventArgs
{
	private readonly DataTable Table;

	public string Conflict { get; }

	public MergeFailedEventArgs(DataTable table, string conflict)
	{
	}
}
