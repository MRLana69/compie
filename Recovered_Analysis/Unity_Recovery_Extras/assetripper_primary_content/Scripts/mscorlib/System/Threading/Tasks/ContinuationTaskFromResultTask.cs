namespace System.Threading.Tasks;

internal sealed class ContinuationTaskFromResultTask<TAntecedentResult> : Task
{
	private Task<TAntecedentResult> m_antecedent;

	public ContinuationTaskFromResultTask(Task<TAntecedentResult> antecedent, Delegate action, object state, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, ref StackCrawlMark stackMark)
		: base(canceled: false, TaskCreationOptions.None, default)
	{
	}

	internal override void InnerInvoke()
	{
	}
}
