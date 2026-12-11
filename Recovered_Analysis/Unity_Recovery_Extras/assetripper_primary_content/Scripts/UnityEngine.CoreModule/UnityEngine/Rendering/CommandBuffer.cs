using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering;

[UnityEngine.Bindings.NativeType]
[UnityEngine.Scripting.UsedByNativeCode]
public class CommandBuffer : IDisposable
{
	internal IntPtr m_Ptr;

	[UnityEngine.Bindings.FreeFunction]
	private static IntPtr InitBuffer()
	{
		return (IntPtr)0;
	}

	[UnityEngine.Bindings.FreeFunction]
	private void ReleaseBuffer()
	{
	}

	[UnityEngine.Bindings.NativeMethod]
	public void Clear()
	{
	}

	[UnityEngine.Bindings.NativeMethod]
	private void Internal_DrawRenderer(Renderer renderer, Material material, int submeshIndex, int shaderPass)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public void ClearRenderTarget(bool clearDepth, bool clearColor, Color backgroundColor, float depth)
	{
	}

	public void ClearRenderTarget(bool clearDepth, bool clearColor, Color backgroundColor)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public void SetProjectionMatrix(Matrix4x4 proj)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private bool ValidateAgainstExecutionFlags(CommandBufferExecutionFlags requiredFlags, CommandBufferExecutionFlags invalidFlags)
	{
		return false;
	}

	public void SetRenderTarget(RenderTargetIdentifier rt)
	{
	}

	private void SetRenderTargetSingle_Internal(RenderTargetIdentifier rt, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction)
	{
	}

	~CommandBuffer()
	{
	}

	public void Dispose()
	{
	}

	private void Dispose(bool disposing)
	{
	}

	public void DrawRenderer(Renderer renderer, Material material, int submeshIndex, int shaderPass)
	{
	}

	private void ClearRenderTarget_Injected(bool clearDepth, bool clearColor, ref Color backgroundColor, float depth)
	{
	}

	private void SetProjectionMatrix_Injected(ref Matrix4x4 proj)
	{
	}

	private void SetRenderTargetSingle_Internal_Injected(ref RenderTargetIdentifier rt, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction)
	{
	}
}
