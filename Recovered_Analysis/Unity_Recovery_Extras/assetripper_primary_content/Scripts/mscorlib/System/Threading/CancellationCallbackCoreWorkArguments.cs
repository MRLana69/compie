namespace System.Threading;

internal struct CancellationCallbackCoreWorkArguments(SparselyPopulatedArrayFragment<CancellationCallbackInfo> currArrayFragment, int currArrayIndex)
{
	internal SparselyPopulatedArrayFragment<CancellationCallbackInfo> m_currArrayFragment = null;

	internal int m_currArrayIndex = 0;
}
