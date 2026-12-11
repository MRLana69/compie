using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine.Bindings;
using UnityEngine.Internal;
using UnityEngine.Rendering;
using UnityEngine.Scripting;

namespace UnityEngine;

[UnityEngine.Scripting.RequiredByNativeCode]
public sealed class Mesh : Object
{
	public struct MeshData
	{
		[NativeDisableUnsafePtrRestriction]
		internal IntPtr m_Ptr;
	}

	[NativeContainerSupportsMinMaxWriteRestriction]
	[NativeContainer]
	public struct MeshDataArray : IDisposable
	{
		[NativeDisableUnsafePtrRestriction]
		private unsafe IntPtr* m_Ptrs = null;

		internal int m_Length = 0;

		public int Length => 0;

		private unsafe static void AcquireReadOnlyMeshData(Mesh mesh, IntPtr* datas)
		{
		}

		private unsafe static void AcquireReadOnlyMeshDatas(Mesh[] meshes, IntPtr* datas, int count)
		{
		}

		private unsafe static void ReleaseMeshDatas(IntPtr* datas, int count)
		{
		}

		private unsafe static void CreateNewMeshDatas(IntPtr* datas, int count)
		{
		}

		[UnityEngine.Bindings.NativeThrows]
		private unsafe static void ApplyToMeshesImpl(Mesh[] meshes, IntPtr* datas, int count, MeshUpdateFlags flags)
		{
		}

		[UnityEngine.Bindings.NativeThrows]
		private static void ApplyToMeshImpl(Mesh mesh, IntPtr data, MeshUpdateFlags flags)
		{
		}

		public void Dispose()
		{
		}

		internal void ApplyToMeshAndDispose(Mesh mesh, MeshUpdateFlags flags)
		{
		}

		internal void ApplyToMeshesAndDispose(Mesh[] meshes, MeshUpdateFlags flags)
		{
		}

		internal unsafe MeshDataArray(Mesh mesh, bool checkReadWrite = true)
		{
		}

		internal unsafe MeshDataArray(Mesh[] meshes, int meshesCount, bool checkReadWrite = true)
		{
		}

		internal unsafe MeshDataArray(int meshesCount)
		{
		}
	}

	public IndexFormat indexFormat
	{
		get
		{
			return IndexFormat.UInt16;
		}
		set
		{
		}
	}

	public int vertexBufferCount
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return 0;
		}
	}

	public int blendShapeCount
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return 0;
		}
	}

	public Matrix4x4[] bindposes
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool isReadable
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return false;
		}
	}

	internal bool canAccess
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return false;
		}
	}

	public int vertexCount
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return 0;
		}
	}

	public int subMeshCount
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return 0;
		}
		[UnityEngine.Bindings.FreeFunction]
		set
		{
		}
	}

	public Bounds bounds
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector3[] vertices
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Vector3[] normals
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Vector4[] tangents
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Vector2[] uv
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Vector2[] uv2
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Vector2[] uv3
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Vector2[] uv4
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Vector2[] uv5
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Vector2[] uv6
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Vector2[] uv7
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Vector2[] uv8
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Color[] colors
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Color32[] colors32
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public int vertexAttributeCount => 0;

	public int[] triangles
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public BoneWeight[] boneWeights
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void Internal_Create([UnityEngine.Writable] Mesh mono)
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	public Mesh()
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	internal static Mesh FromInstanceID(int id)
	{
		return null;
	}

	internal uint GetTotalIndexCount()
	{
		return 0u;
	}

	[UnityEngine.Bindings.FreeFunction]
	public void SetIndexBufferParams(int indexCount, IndexFormat format)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private void InternalSetIndexBufferData(IntPtr data, int dataStart, int meshBufferStart, int count, int elemSize, MeshUpdateFlags flags)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private void InternalSetIndexBufferDataFromArray(Array data, int dataStart, int meshBufferStart, int count, int elemSize, MeshUpdateFlags flags)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private void SetVertexBufferParamsFromPtr(int vertexCount, IntPtr attributesPtr, int attributesCount)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private void SetVertexBufferParamsFromArray(int vertexCount, params VertexAttributeDescriptor[] attributes)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private void InternalSetVertexBufferData(int stream, IntPtr data, int dataStart, int meshBufferStart, int count, int elemSize, MeshUpdateFlags flags)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private void InternalSetVertexBufferDataFromArray(int stream, Array data, int dataStart, int meshBufferStart, int count, int elemSize, MeshUpdateFlags flags)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private Array GetVertexAttributesAlloc()
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private int GetVertexAttributesArray(VertexAttributeDescriptor[] attributes)
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	private int GetVertexAttributesList(List<VertexAttributeDescriptor> attributes)
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	private int GetVertexAttributeCountImpl()
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	public VertexAttributeDescriptor GetVertexAttribute(int index)
	{
		return default;
	}

	[UnityEngine.Bindings.FreeFunction]
	private uint GetIndexStartImpl(int submesh)
	{
		return 0u;
	}

	[UnityEngine.Bindings.FreeFunction]
	private uint GetIndexCountImpl(int submesh)
	{
		return 0u;
	}

	[UnityEngine.Bindings.FreeFunction]
	private uint GetTrianglesCountImpl(int submesh)
	{
		return 0u;
	}

	[UnityEngine.Bindings.FreeFunction]
	private uint GetBaseVertexImpl(int submesh)
	{
		return 0u;
	}

	[UnityEngine.Bindings.FreeFunction]
	private int[] GetTrianglesImpl(int submesh, bool applyBaseVertex)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private int[] GetIndicesImpl(int submesh, bool applyBaseVertex)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private void SetIndicesImpl(int submesh, MeshTopology topology, IndexFormat indicesFormat, Array indices, int arrayStart, int arraySize, bool calculateBounds, int baseVertex)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private void SetIndicesNativeArrayImpl(int submesh, MeshTopology topology, IndexFormat indicesFormat, IntPtr indices, int arrayStart, int arraySize, bool calculateBounds, int baseVertex)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private void GetTrianglesNonAllocImpl([Out] int[] values, int submesh, bool applyBaseVertex)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private void GetTrianglesNonAllocImpl16([Out] ushort[] values, int submesh, bool applyBaseVertex)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private void GetIndicesNonAllocImpl([Out] int[] values, int submesh, bool applyBaseVertex)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private void GetIndicesNonAllocImpl16([Out] ushort[] values, int submesh, bool applyBaseVertex)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private void PrintErrorCantAccessChannel(VertexAttribute ch)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public bool HasVertexAttribute(VertexAttribute attr)
	{
		return false;
	}

	[UnityEngine.Bindings.FreeFunction]
	public int GetVertexAttributeDimension(VertexAttribute attr)
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	public VertexAttributeFormat GetVertexAttributeFormat(VertexAttribute attr)
	{
		return VertexAttributeFormat.Float32;
	}

	[UnityEngine.Bindings.FreeFunction]
	private void SetArrayForChannelImpl(VertexAttribute channel, VertexAttributeFormat format, int dim, Array values, int arraySize, int valuesStart, int valuesCount, MeshUpdateFlags flags)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private void SetNativeArrayForChannelImpl(VertexAttribute channel, VertexAttributeFormat format, int dim, IntPtr values, int arraySize, int valuesStart, int valuesCount, MeshUpdateFlags flags)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private Array GetAllocArrayFromChannelImpl(VertexAttribute channel, VertexAttributeFormat format, int dim)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private void GetArrayFromChannelImpl(VertexAttribute channel, VertexAttributeFormat format, int dim, Array values)
	{
	}

	[UnityEngine.Bindings.NativeThrows]
	[UnityEngine.Bindings.FreeFunction]
	public IntPtr GetNativeVertexBufferPtr(int index)
	{
		return (IntPtr)0;
	}

	[UnityEngine.Bindings.FreeFunction]
	public IntPtr GetNativeIndexBufferPtr()
	{
		return (IntPtr)0;
	}

	[UnityEngine.Bindings.FreeFunction]
	public void ClearBlendShapes()
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public string GetBlendShapeName(int shapeIndex)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	public int GetBlendShapeIndex(string blendShapeName)
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	public int GetBlendShapeFrameCount(int shapeIndex)
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	public float GetBlendShapeFrameWeight(int shapeIndex, int frameIndex)
	{
		return 0f;
	}

	[UnityEngine.Bindings.FreeFunction]
	public void GetBlendShapeFrameVertices(int shapeIndex, int frameIndex, Vector3[] deltaVertices, Vector3[] deltaNormals, Vector3[] deltaTangents)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public void AddBlendShapeFrame(string shapeName, float frameWeight, Vector3[] deltaVertices, Vector3[] deltaNormals, Vector3[] deltaTangents)
	{
	}

	[UnityEngine.Bindings.NativeMethod]
	private bool HasBoneWeights()
	{
		return false;
	}

	[UnityEngine.Bindings.FreeFunction]
	private BoneWeight[] GetBoneWeightsImpl()
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private void SetBoneWeightsImpl(BoneWeight[] weights)
	{
	}

	public void SetBoneWeights(NativeArray<byte> bonesPerVertex, NativeArray<BoneWeight1> weights)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private void InternalSetBoneWeights(IntPtr bonesPerVertex, int bonesPerVertexSize, IntPtr weights, int weightsSize)
	{
	}

	public NativeArray<BoneWeight1> GetAllBoneWeights()
	{
		return default;
	}

	public NativeArray<byte> GetBonesPerVertex()
	{
		return default;
	}

	[UnityEngine.Bindings.FreeFunction]
	private int GetAllBoneWeightsArraySize()
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	private IntPtr GetAllBoneWeightsArray()
	{
		return (IntPtr)0;
	}

	[UnityEngine.Bindings.FreeFunction]
	private IntPtr GetBonesPerVertexArray()
	{
		return (IntPtr)0;
	}

	private int GetBindposeCount()
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	private void GetBoneWeightsNonAllocImpl([Out] BoneWeight[] values)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private void GetBindposesNonAllocImpl([Out] Matrix4x4[] values)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public void SetSubMesh(int index, SubMeshDescriptor desc, MeshUpdateFlags flags = MeshUpdateFlags.Default)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public SubMeshDescriptor GetSubMesh(int index)
	{
		return default;
	}

	[UnityEngine.Bindings.FreeFunction]
	private void SetAllSubMeshesAtOnceFromArray(SubMeshDescriptor[] desc, int start, int count, MeshUpdateFlags flags = MeshUpdateFlags.Default)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private void SetAllSubMeshesAtOnceFromNativeArray(IntPtr desc, int start, int count, MeshUpdateFlags flags = MeshUpdateFlags.Default)
	{
	}

	[UnityEngine.Bindings.NativeMethod]
	private void ClearImpl(bool keepVertexLayout)
	{
	}

	[UnityEngine.Bindings.NativeMethod]
	private void RecalculateBoundsImpl(MeshUpdateFlags flags)
	{
	}

	[UnityEngine.Bindings.NativeMethod]
	private void RecalculateNormalsImpl(MeshUpdateFlags flags)
	{
	}

	[UnityEngine.Bindings.NativeMethod]
	private void RecalculateTangentsImpl(MeshUpdateFlags flags)
	{
	}

	[UnityEngine.Bindings.NativeMethod]
	private void MarkDynamicImpl()
	{
	}

	[UnityEngine.Bindings.NativeMethod]
	public void MarkModified()
	{
	}

	[UnityEngine.Bindings.NativeMethod]
	private void UploadMeshDataImpl(bool markNoLongerReadable)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private MeshTopology GetTopologyImpl(int submesh)
	{
		return MeshTopology.Triangles;
	}

	[UnityEngine.Bindings.NativeMethod]
	private void RecalculateUVDistributionMetricImpl(int uvSetIndex, float uvAreaThreshold)
	{
	}

	[UnityEngine.Bindings.NativeMethod]
	private void RecalculateUVDistributionMetricsImpl(float uvAreaThreshold)
	{
	}

	[UnityEngine.Bindings.NativeMethod]
	public float GetUVDistributionMetric(int uvSetIndex)
	{
		return 0f;
	}

	[UnityEngine.Bindings.NativeMethod]
	private void CombineMeshesImpl(CombineInstance[] combine, bool mergeSubMeshes, bool useMatrices, bool hasLightmapData)
	{
	}

	[UnityEngine.Bindings.NativeMethod]
	private void OptimizeImpl()
	{
	}

	[UnityEngine.Bindings.NativeMethod]
	private void OptimizeIndexBuffersImpl()
	{
	}

	[UnityEngine.Bindings.NativeMethod]
	private void OptimizeReorderVertexBufferImpl()
	{
	}

	internal static VertexAttribute GetUVChannel(int uvIndex)
	{
		return VertexAttribute.Position;
	}

	internal static int DefaultDimensionForChannel(VertexAttribute channel)
	{
		return 0;
	}

	private T[] GetAllocArrayFromChannel<T>(VertexAttribute channel, VertexAttributeFormat format, int dim)
	{
		return null;
	}

	private T[] GetAllocArrayFromChannel<T>(VertexAttribute channel)
	{
		return null;
	}

	private void SetSizedArrayForChannel(VertexAttribute channel, VertexAttributeFormat format, int dim, Array values, int valuesArrayLength, int valuesStart, int valuesCount, MeshUpdateFlags flags)
	{
	}

	private void SetSizedNativeArrayForChannel(VertexAttribute channel, VertexAttributeFormat format, int dim, IntPtr values, int valuesArrayLength, int valuesStart, int valuesCount, MeshUpdateFlags flags)
	{
	}

	private void SetArrayForChannel<T>(VertexAttribute channel, VertexAttributeFormat format, int dim, T[] values, MeshUpdateFlags flags = MeshUpdateFlags.Default)
	{
	}

	private void SetArrayForChannel<T>(VertexAttribute channel, T[] values, MeshUpdateFlags flags = MeshUpdateFlags.Default)
	{
	}

	private void SetListForChannel<T>(VertexAttribute channel, VertexAttributeFormat format, int dim, List<T> values, int start, int length, MeshUpdateFlags flags)
	{
	}

	private void SetListForChannel<T>(VertexAttribute channel, List<T> values, int start, int length, MeshUpdateFlags flags)
	{
	}

	private void GetListForChannel<T>(List<T> buffer, int capacity, VertexAttribute channel, int dim)
	{
	}

	private void GetListForChannel<T>(List<T> buffer, int capacity, VertexAttribute channel, int dim, VertexAttributeFormat channelType)
	{
	}

	public void GetVertices(List<Vector3> vertices)
	{
	}

	public void SetVertices(List<Vector3> inVertices)
	{
	}

	[ExcludeFromDocs]
	public void SetVertices(List<Vector3> inVertices, int start, int length)
	{
	}

	public void SetVertices(List<Vector3> inVertices, int start, int length, MeshUpdateFlags flags)
	{
	}

	public void SetVertices(Vector3[] inVertices)
	{
	}

	[ExcludeFromDocs]
	public void SetVertices(Vector3[] inVertices, int start, int length)
	{
	}

	public void SetVertices(Vector3[] inVertices, int start, int length, MeshUpdateFlags flags)
	{
	}

	public void SetVertices<T>(NativeArray<T> inVertices) where T : struct
	{
	}

	[ExcludeFromDocs]
	public void SetVertices<T>(NativeArray<T> inVertices, int start, int length) where T : struct
	{
	}

	public void SetVertices<T>(NativeArray<T> inVertices, int start, int length, MeshUpdateFlags flags) where T : struct
	{
	}

	public void GetNormals(List<Vector3> normals)
	{
	}

	public void SetNormals(List<Vector3> inNormals)
	{
	}

	[ExcludeFromDocs]
	public void SetNormals(List<Vector3> inNormals, int start, int length)
	{
	}

	public void SetNormals(List<Vector3> inNormals, int start, int length, MeshUpdateFlags flags)
	{
	}

	public void SetNormals(Vector3[] inNormals)
	{
	}

	[ExcludeFromDocs]
	public void SetNormals(Vector3[] inNormals, int start, int length)
	{
	}

	public void SetNormals(Vector3[] inNormals, int start, int length, MeshUpdateFlags flags)
	{
	}

	public void SetNormals<T>(NativeArray<T> inNormals) where T : struct
	{
	}

	[ExcludeFromDocs]
	public void SetNormals<T>(NativeArray<T> inNormals, int start, int length) where T : struct
	{
	}

	public void SetNormals<T>(NativeArray<T> inNormals, int start, int length, MeshUpdateFlags flags) where T : struct
	{
	}

	public void GetTangents(List<Vector4> tangents)
	{
	}

	public void SetTangents(List<Vector4> inTangents)
	{
	}

	[ExcludeFromDocs]
	public void SetTangents(List<Vector4> inTangents, int start, int length)
	{
	}

	public void SetTangents(List<Vector4> inTangents, int start, int length, MeshUpdateFlags flags)
	{
	}

	public void SetTangents(Vector4[] inTangents)
	{
	}

	[ExcludeFromDocs]
	public void SetTangents(Vector4[] inTangents, int start, int length)
	{
	}

	public void SetTangents(Vector4[] inTangents, int start, int length, MeshUpdateFlags flags)
	{
	}

	public void SetTangents<T>(NativeArray<T> inTangents) where T : struct
	{
	}

	[ExcludeFromDocs]
	public void SetTangents<T>(NativeArray<T> inTangents, int start, int length) where T : struct
	{
	}

	public void SetTangents<T>(NativeArray<T> inTangents, int start, int length, MeshUpdateFlags flags) where T : struct
	{
	}

	public void GetColors(List<Color> colors)
	{
	}

	public void SetColors(List<Color> inColors)
	{
	}

	[ExcludeFromDocs]
	public void SetColors(List<Color> inColors, int start, int length)
	{
	}

	public void SetColors(List<Color> inColors, int start, int length, MeshUpdateFlags flags)
	{
	}

	public void SetColors(Color[] inColors)
	{
	}

	[ExcludeFromDocs]
	public void SetColors(Color[] inColors, int start, int length)
	{
	}

	public void SetColors(Color[] inColors, int start, int length, MeshUpdateFlags flags)
	{
	}

	public void GetColors(List<Color32> colors)
	{
	}

	public void SetColors(List<Color32> inColors)
	{
	}

	[ExcludeFromDocs]
	public void SetColors(List<Color32> inColors, int start, int length)
	{
	}

	public void SetColors(List<Color32> inColors, int start, int length, MeshUpdateFlags flags)
	{
	}

	public void SetColors(Color32[] inColors)
	{
	}

	[ExcludeFromDocs]
	public void SetColors(Color32[] inColors, int start, int length)
	{
	}

	public void SetColors(Color32[] inColors, int start, int length, MeshUpdateFlags flags)
	{
	}

	public void SetColors<T>(NativeArray<T> inColors) where T : struct
	{
	}

	[ExcludeFromDocs]
	public void SetColors<T>(NativeArray<T> inColors, int start, int length) where T : struct
	{
	}

	public void SetColors<T>(NativeArray<T> inColors, int start, int length, MeshUpdateFlags flags) where T : struct
	{
	}

	private void SetUvsImpl<T>(int uvIndex, int dim, List<T> uvs, int start, int length, MeshUpdateFlags flags)
	{
	}

	public void SetUVs(int channel, List<Vector2> uvs)
	{
	}

	public void SetUVs(int channel, List<Vector3> uvs)
	{
	}

	public void SetUVs(int channel, List<Vector4> uvs)
	{
	}

	[ExcludeFromDocs]
	public void SetUVs(int channel, List<Vector2> uvs, int start, int length)
	{
	}

	public void SetUVs(int channel, List<Vector2> uvs, int start, int length, MeshUpdateFlags flags)
	{
	}

	[ExcludeFromDocs]
	public void SetUVs(int channel, List<Vector3> uvs, int start, int length)
	{
	}

	public void SetUVs(int channel, List<Vector3> uvs, int start, int length, MeshUpdateFlags flags)
	{
	}

	[ExcludeFromDocs]
	public void SetUVs(int channel, List<Vector4> uvs, int start, int length)
	{
	}

	public void SetUVs(int channel, List<Vector4> uvs, int start, int length, MeshUpdateFlags flags)
	{
	}

	private void SetUvsImpl(int uvIndex, int dim, Array uvs, int arrayStart, int arraySize, MeshUpdateFlags flags)
	{
	}

	public void SetUVs(int channel, Vector2[] uvs)
	{
	}

	public void SetUVs(int channel, Vector3[] uvs)
	{
	}

	public void SetUVs(int channel, Vector4[] uvs)
	{
	}

	[ExcludeFromDocs]
	public void SetUVs(int channel, Vector2[] uvs, int start, int length)
	{
	}

	public void SetUVs(int channel, Vector2[] uvs, int start, int length, MeshUpdateFlags flags)
	{
	}

	[ExcludeFromDocs]
	public void SetUVs(int channel, Vector3[] uvs, int start, int length)
	{
	}

	public void SetUVs(int channel, Vector3[] uvs, int start, int length, MeshUpdateFlags flags)
	{
	}

	[ExcludeFromDocs]
	public void SetUVs(int channel, Vector4[] uvs, int start, int length)
	{
	}

	public void SetUVs(int channel, Vector4[] uvs, int start, int length, MeshUpdateFlags flags)
	{
	}

	public void SetUVs<T>(int channel, NativeArray<T> uvs) where T : struct
	{
	}

	[ExcludeFromDocs]
	public void SetUVs<T>(int channel, NativeArray<T> uvs, int start, int length) where T : struct
	{
	}

	public void SetUVs<T>(int channel, NativeArray<T> uvs, int start, int length, MeshUpdateFlags flags) where T : struct
	{
	}

	private void GetUVsImpl<T>(int uvIndex, List<T> uvs, int dim)
	{
	}

	public void GetUVs(int channel, List<Vector2> uvs)
	{
	}

	public void GetUVs(int channel, List<Vector3> uvs)
	{
	}

	public void GetUVs(int channel, List<Vector4> uvs)
	{
	}

	public VertexAttributeDescriptor[] GetVertexAttributes()
	{
		return null;
	}

	public int GetVertexAttributes(VertexAttributeDescriptor[] attributes)
	{
		return 0;
	}

	public int GetVertexAttributes(List<VertexAttributeDescriptor> attributes)
	{
		return 0;
	}

	public void SetVertexBufferParams(int vertexCount, params VertexAttributeDescriptor[] attributes)
	{
	}

	public void SetVertexBufferParams(int vertexCount, NativeArray<VertexAttributeDescriptor> attributes)
	{
	}

	public void SetVertexBufferData<T>(NativeArray<T> data, int dataStart, int meshBufferStart, int count, int stream = 0, MeshUpdateFlags flags = MeshUpdateFlags.Default) where T : struct
	{
	}

	public void SetVertexBufferData<T>(T[] data, int dataStart, int meshBufferStart, int count, int stream = 0, MeshUpdateFlags flags = MeshUpdateFlags.Default) where T : struct
	{
	}

	public void SetVertexBufferData<T>(List<T> data, int dataStart, int meshBufferStart, int count, int stream = 0, MeshUpdateFlags flags = MeshUpdateFlags.Default) where T : struct
	{
	}

	public static MeshDataArray AcquireReadOnlyMeshData(Mesh mesh)
	{
		return default;
	}

	public static MeshDataArray AcquireReadOnlyMeshData(Mesh[] meshes)
	{
		return default;
	}

	public static MeshDataArray AcquireReadOnlyMeshData(List<Mesh> meshes)
	{
		return default;
	}

	public static MeshDataArray AllocateWritableMeshData(int meshCount)
	{
		return default;
	}

	public static void ApplyAndDisposeWritableMeshData(MeshDataArray data, Mesh mesh, MeshUpdateFlags flags = MeshUpdateFlags.Default)
	{
	}

	public static void ApplyAndDisposeWritableMeshData(MeshDataArray data, Mesh[] meshes, MeshUpdateFlags flags = MeshUpdateFlags.Default)
	{
	}

	public static void ApplyAndDisposeWritableMeshData(MeshDataArray data, List<Mesh> meshes, MeshUpdateFlags flags = MeshUpdateFlags.Default)
	{
	}

	private void PrintErrorCantAccessIndices()
	{
	}

	private bool CheckCanAccessSubmesh(int submesh, bool errorAboutTriangles)
	{
		return false;
	}

	private bool CheckCanAccessSubmeshTriangles(int submesh)
	{
		return false;
	}

	private bool CheckCanAccessSubmeshIndices(int submesh)
	{
		return false;
	}

	public int[] GetTriangles(int submesh)
	{
		return null;
	}

	public int[] GetTriangles(int submesh, bool applyBaseVertex)
	{
		return null;
	}

	public void GetTriangles(List<int> triangles, int submesh)
	{
	}

	public void GetTriangles(List<int> triangles, int submesh, bool applyBaseVertex)
	{
	}

	public void GetTriangles(List<ushort> triangles, int submesh, bool applyBaseVertex = true)
	{
	}

	[ExcludeFromDocs]
	public int[] GetIndices(int submesh)
	{
		return null;
	}

	public int[] GetIndices(int submesh, bool applyBaseVertex)
	{
		return null;
	}

	[ExcludeFromDocs]
	public void GetIndices(List<int> indices, int submesh)
	{
	}

	public void GetIndices(List<int> indices, int submesh, bool applyBaseVertex)
	{
	}

	public void GetIndices(List<ushort> indices, int submesh, bool applyBaseVertex = true)
	{
	}

	public void SetIndexBufferData<T>(NativeArray<T> data, int dataStart, int meshBufferStart, int count, MeshUpdateFlags flags = MeshUpdateFlags.Default) where T : struct
	{
	}

	public void SetIndexBufferData<T>(T[] data, int dataStart, int meshBufferStart, int count, MeshUpdateFlags flags = MeshUpdateFlags.Default) where T : struct
	{
	}

	public void SetIndexBufferData<T>(List<T> data, int dataStart, int meshBufferStart, int count, MeshUpdateFlags flags = MeshUpdateFlags.Default) where T : struct
	{
	}

	public uint GetIndexStart(int submesh)
	{
		return 0u;
	}

	public uint GetIndexCount(int submesh)
	{
		return 0u;
	}

	public uint GetBaseVertex(int submesh)
	{
		return 0u;
	}

	private void CheckIndicesArrayRange(int valuesLength, int start, int length)
	{
	}

	private void SetTrianglesImpl(int submesh, IndexFormat indicesFormat, Array triangles, int trianglesArrayLength, int start, int length, bool calculateBounds, int baseVertex)
	{
	}

	[ExcludeFromDocs]
	public void SetTriangles(int[] triangles, int submesh)
	{
	}

	[ExcludeFromDocs]
	public void SetTriangles(int[] triangles, int submesh, bool calculateBounds)
	{
	}

	public void SetTriangles(int[] triangles, int submesh, bool calculateBounds, int baseVertex)
	{
	}

	public void SetTriangles(int[] triangles, int trianglesStart, int trianglesLength, int submesh, bool calculateBounds = true, int baseVertex = 0)
	{
	}

	public void SetTriangles(ushort[] triangles, int submesh, bool calculateBounds = true, int baseVertex = 0)
	{
	}

	public void SetTriangles(ushort[] triangles, int trianglesStart, int trianglesLength, int submesh, bool calculateBounds = true, int baseVertex = 0)
	{
	}

	[ExcludeFromDocs]
	public void SetTriangles(List<int> triangles, int submesh)
	{
	}

	[ExcludeFromDocs]
	public void SetTriangles(List<int> triangles, int submesh, bool calculateBounds)
	{
	}

	public void SetTriangles(List<int> triangles, int submesh, bool calculateBounds, int baseVertex)
	{
	}

	public void SetTriangles(List<int> triangles, int trianglesStart, int trianglesLength, int submesh, bool calculateBounds = true, int baseVertex = 0)
	{
	}

	public void SetTriangles(List<ushort> triangles, int submesh, bool calculateBounds = true, int baseVertex = 0)
	{
	}

	public void SetTriangles(List<ushort> triangles, int trianglesStart, int trianglesLength, int submesh, bool calculateBounds = true, int baseVertex = 0)
	{
	}

	[ExcludeFromDocs]
	public void SetIndices(int[] indices, MeshTopology topology, int submesh)
	{
	}

	[ExcludeFromDocs]
	public void SetIndices(int[] indices, MeshTopology topology, int submesh, bool calculateBounds)
	{
	}

	public void SetIndices(int[] indices, MeshTopology topology, int submesh, bool calculateBounds, int baseVertex)
	{
	}

	public void SetIndices(int[] indices, int indicesStart, int indicesLength, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0)
	{
	}

	public void SetIndices(ushort[] indices, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0)
	{
	}

	public void SetIndices(ushort[] indices, int indicesStart, int indicesLength, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0)
	{
	}

	public void SetIndices<T>(NativeArray<T> indices, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0) where T : struct
	{
	}

	public void SetIndices<T>(NativeArray<T> indices, int indicesStart, int indicesLength, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0) where T : struct
	{
	}

	public void SetIndices(List<int> indices, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0)
	{
	}

	public void SetIndices(List<int> indices, int indicesStart, int indicesLength, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0)
	{
	}

	public void SetIndices(List<ushort> indices, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0)
	{
	}

	public void SetIndices(List<ushort> indices, int indicesStart, int indicesLength, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0)
	{
	}

	public void SetSubMeshes(SubMeshDescriptor[] desc, int start, int count, MeshUpdateFlags flags = MeshUpdateFlags.Default)
	{
	}

	public void SetSubMeshes(SubMeshDescriptor[] desc, MeshUpdateFlags flags = MeshUpdateFlags.Default)
	{
	}

	public void SetSubMeshes(List<SubMeshDescriptor> desc, int start, int count, MeshUpdateFlags flags = MeshUpdateFlags.Default)
	{
	}

	public void SetSubMeshes(List<SubMeshDescriptor> desc, MeshUpdateFlags flags = MeshUpdateFlags.Default)
	{
	}

	public void SetSubMeshes<T>(NativeArray<T> desc, int start, int count, MeshUpdateFlags flags = MeshUpdateFlags.Default) where T : struct
	{
	}

	public void SetSubMeshes<T>(NativeArray<T> desc, MeshUpdateFlags flags = MeshUpdateFlags.Default) where T : struct
	{
	}

	public void GetBindposes(List<Matrix4x4> bindposes)
	{
	}

	public void GetBoneWeights(List<BoneWeight> boneWeights)
	{
	}

	public void Clear(bool keepVertexLayout)
	{
	}

	[ExcludeFromDocs]
	public void Clear()
	{
	}

	[ExcludeFromDocs]
	public void RecalculateBounds()
	{
	}

	[ExcludeFromDocs]
	public void RecalculateNormals()
	{
	}

	[ExcludeFromDocs]
	public void RecalculateTangents()
	{
	}

	public void RecalculateBounds(MeshUpdateFlags flags)
	{
	}

	public void RecalculateNormals(MeshUpdateFlags flags)
	{
	}

	public void RecalculateTangents(MeshUpdateFlags flags)
	{
	}

	public void RecalculateUVDistributionMetric(int uvSetIndex, float uvAreaThreshold = 1E-09f)
	{
	}

	public void RecalculateUVDistributionMetrics(float uvAreaThreshold = 1E-09f)
	{
	}

	public void MarkDynamic()
	{
	}

	public void UploadMeshData(bool markNoLongerReadable)
	{
	}

	public void Optimize()
	{
	}

	public void OptimizeIndexBuffers()
	{
	}

	public void OptimizeReorderVertexBuffer()
	{
	}

	public MeshTopology GetTopology(int submesh)
	{
		return MeshTopology.Triangles;
	}

	public void CombineMeshes(CombineInstance[] combine, bool mergeSubMeshes, bool useMatrices, bool hasLightmapData)
	{
	}

	[ExcludeFromDocs]
	public void CombineMeshes(CombineInstance[] combine, bool mergeSubMeshes, bool useMatrices)
	{
	}

	[ExcludeFromDocs]
	public void CombineMeshes(CombineInstance[] combine, bool mergeSubMeshes)
	{
	}

	[ExcludeFromDocs]
	public void CombineMeshes(CombineInstance[] combine)
	{
	}

	private void GetVertexAttribute_Injected(int index, out VertexAttributeDescriptor ret)
	{
		ret = default;
	}

	private void SetSubMesh_Injected(int index, ref SubMeshDescriptor desc, MeshUpdateFlags flags = MeshUpdateFlags.Default)
	{
	}

	private void GetSubMesh_Injected(int index, out SubMeshDescriptor ret)
	{
		ret = default;
	}

	[SpecialName]
	private void get_bounds_Injected(out Bounds ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_bounds_Injected(ref Bounds value)
	{
	}
}
