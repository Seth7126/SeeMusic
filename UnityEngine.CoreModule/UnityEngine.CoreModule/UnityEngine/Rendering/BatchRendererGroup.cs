using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Unity.Collections;
using Unity.Jobs;

namespace UnityEngine.Rendering
{
	// Token: 0x020008B4 RID: 2228
	public class BatchRendererGroup : Object
	{
		// Token: 0x06002D9E RID: 11678 RVA: 0x00091EE4 File Offset: 0x000900E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843092, XrefRangeEnd = 843106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InvokeOnPerformCulling(BatchRendererGroup group, ref BatchRendererCullingOutput context, ref LODParameters lodParameters)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(group);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &context;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lodParameters;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BatchRendererGroup.NativeMethodInfoPtr_InvokeOnPerformCulling_Private_Static_Void_BatchRendererGroup_byref_BatchRendererCullingOutput_byref_LODParameters_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D9F RID: 11679 RVA: 0x00091F58 File Offset: 0x00090158
		// Note: this type is marked as 'beforefieldinit'.
		static BatchRendererGroup()
		{
			Il2CppClassPointerStore<BatchRendererGroup>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "BatchRendererGroup");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BatchRendererGroup>.NativeClassPtr);
			BatchRendererGroup.NativeFieldInfoPtr_m_GroupHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BatchRendererGroup>.NativeClassPtr, "m_GroupHandle");
			BatchRendererGroup.NativeFieldInfoPtr_m_PerformCulling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BatchRendererGroup>.NativeClassPtr, "m_PerformCulling");
			BatchRendererGroup.NativeMethodInfoPtr_InvokeOnPerformCulling_Private_Static_Void_BatchRendererGroup_byref_BatchRendererCullingOutput_byref_LODParameters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BatchRendererGroup>.NativeClassPtr, 100666592);
			BatchRendererGroup.SetBatchFlagsDelegateField = IL2CPP.ResolveICall<BatchRendererGroup.SetBatchFlagsDelegate>("UnityEngine.Rendering.BatchRendererGroup::SetBatchFlags");
			BatchRendererGroup.InternalSetBatchPropertyMetadataDelegateField = IL2CPP.ResolveICall<BatchRendererGroup.InternalSetBatchPropertyMetadataDelegate>("UnityEngine.Rendering.BatchRendererGroup::InternalSetBatchPropertyMetadata");
			BatchRendererGroup.SetInstancingDataDelegateField = IL2CPP.ResolveICall<BatchRendererGroup.SetInstancingDataDelegate>("UnityEngine.Rendering.BatchRendererGroup::SetInstancingData");
			BatchRendererGroup.GetNumBatchesDelegateField = IL2CPP.ResolveICall<BatchRendererGroup.GetNumBatchesDelegate>("UnityEngine.Rendering.BatchRendererGroup::GetNumBatches");
			BatchRendererGroup.RemoveBatchDelegateField = IL2CPP.ResolveICall<BatchRendererGroup.RemoveBatchDelegate>("UnityEngine.Rendering.BatchRendererGroup::RemoveBatch");
			BatchRendererGroup.GetBatchMatricesDelegateField = IL2CPP.ResolveICall<BatchRendererGroup.GetBatchMatricesDelegate>("UnityEngine.Rendering.BatchRendererGroup::GetBatchMatrices");
			BatchRendererGroup.GetBatchScalarArrayDelegateField = IL2CPP.ResolveICall<BatchRendererGroup.GetBatchScalarArrayDelegate>("UnityEngine.Rendering.BatchRendererGroup::GetBatchScalarArray");
			BatchRendererGroup.GetBatchVectorArrayDelegateField = IL2CPP.ResolveICall<BatchRendererGroup.GetBatchVectorArrayDelegate>("UnityEngine.Rendering.BatchRendererGroup::GetBatchVectorArray");
			BatchRendererGroup.GetBatchMatrixArrayDelegateField = IL2CPP.ResolveICall<BatchRendererGroup.GetBatchMatrixArrayDelegate>("UnityEngine.Rendering.BatchRendererGroup::GetBatchMatrixArray");
			BatchRendererGroup.GetBatchScalarArray_InternalDelegateField = IL2CPP.ResolveICall<BatchRendererGroup.GetBatchScalarArray_InternalDelegate>("UnityEngine.Rendering.BatchRendererGroup::GetBatchScalarArray_Internal");
			BatchRendererGroup.GetBatchVectorArray_InternalDelegateField = IL2CPP.ResolveICall<BatchRendererGroup.GetBatchVectorArray_InternalDelegate>("UnityEngine.Rendering.BatchRendererGroup::GetBatchVectorArray_Internal");
			BatchRendererGroup.GetBatchMatrixArray_InternalDelegateField = IL2CPP.ResolveICall<BatchRendererGroup.GetBatchMatrixArray_InternalDelegate>("UnityEngine.Rendering.BatchRendererGroup::GetBatchMatrixArray_Internal");
			BatchRendererGroup.EnableVisibleIndicesYArrayDelegateField = IL2CPP.ResolveICall<BatchRendererGroup.EnableVisibleIndicesYArrayDelegate>("UnityEngine.Rendering.BatchRendererGroup::EnableVisibleIndicesYArray");
			BatchRendererGroup.CreateDelegateField = IL2CPP.ResolveICall<BatchRendererGroup.CreateDelegate>("UnityEngine.Rendering.BatchRendererGroup::Create");
			BatchRendererGroup.DestroyDelegateField = IL2CPP.ResolveICall<BatchRendererGroup.DestroyDelegate>("UnityEngine.Rendering.BatchRendererGroup::Destroy");
			BatchRendererGroup.AddBatch_InjectedDelegateField = IL2CPP.ResolveICall<BatchRendererGroup.AddBatch_InjectedDelegate>("UnityEngine.Rendering.BatchRendererGroup::AddBatch_Injected");
			BatchRendererGroup.SetBatchBounds_InjectedDelegateField = IL2CPP.ResolveICall<BatchRendererGroup.SetBatchBounds_InjectedDelegate>("UnityEngine.Rendering.BatchRendererGroup::SetBatchBounds_Injected");
		}

		// Token: 0x06002DA0 RID: 11680 RVA: 0x000039F2 File Offset: 0x00001BF2
		public BatchRendererGroup(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x06002DA1 RID: 11681 RVA: 0x000920C4 File Offset: 0x000902C4
		// (set) Token: 0x06002DA2 RID: 11682 RVA: 0x000920EC File Offset: 0x000902EC
		public unsafe IntPtr m_GroupHandle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BatchRendererGroup.NativeFieldInfoPtr_m_GroupHandle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BatchRendererGroup.NativeFieldInfoPtr_m_GroupHandle)) = value;
			}
		}

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x06002DA3 RID: 11683 RVA: 0x00092110 File Offset: 0x00090310
		// (set) Token: 0x06002DA4 RID: 11684 RVA: 0x00092144 File Offset: 0x00090344
		public unsafe BatchRendererGroup.OnPerformCulling m_PerformCulling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BatchRendererGroup.NativeFieldInfoPtr_m_PerformCulling);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BatchRendererGroup.OnPerformCulling>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BatchRendererGroup.NativeFieldInfoPtr_m_PerformCulling), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06002DA5 RID: 11685 RVA: 0x00092169 File Offset: 0x00090369
		public void Dispose()
		{
			BatchRendererGroup.Destroy(this.m_GroupHandle);
			this.m_GroupHandle = IntPtr.Zero;
		}

		// Token: 0x06002DA6 RID: 11686 RVA: 0x00092184 File Offset: 0x00090384
		public int AddBatch(Mesh mesh, int subMeshIndex, Material material, int layer, ShadowCastingMode castShadows, bool receiveShadows, bool invertCulling, Bounds bounds, int instanceCount, MaterialPropertyBlock customProps, GameObject associatedSceneObject, [Optional] ulong sceneCullingMask, [Optional] uint renderingLayerMask)
		{
			return this.AddBatch_Injected(mesh, subMeshIndex, material, layer, castShadows, receiveShadows, invertCulling, ref bounds, instanceCount, customProps, associatedSceneObject, sceneCullingMask, renderingLayerMask);
		}

		// Token: 0x06002DA7 RID: 11687 RVA: 0x000921AE File Offset: 0x000903AE
		public void SetBatchFlags(int batchIndex, ulong flags)
		{
			BatchRendererGroup.SetBatchFlagsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), batchIndex, flags);
		}

		// Token: 0x06002DA8 RID: 11688 RVA: 0x0000386C File Offset: 0x00001A6C
		public void SetBatchPropertyMetadata(int batchIndex, Unity.Collections.NativeArray<int> cbufferLengths, Unity.Collections.NativeArray<int> cbufferMetadata)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002DA9 RID: 11689 RVA: 0x000921C8 File Offset: 0x000903C8
		public void InternalSetBatchPropertyMetadata(int batchIndex, IntPtr cbufferLengths, int cbufferLengthsCount, IntPtr cbufferMetadata, int cbufferMetadataCount)
		{
			BatchRendererGroup.InternalSetBatchPropertyMetadataDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), batchIndex, cbufferLengths, cbufferLengthsCount, cbufferMetadata, cbufferMetadataCount);
		}

		// Token: 0x06002DAA RID: 11690 RVA: 0x000921EE File Offset: 0x000903EE
		public void SetInstancingData(int batchIndex, int instanceCount, MaterialPropertyBlock customProps)
		{
			BatchRendererGroup.SetInstancingDataDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), batchIndex, instanceCount, IL2CPP.Il2CppObjectBaseToPtr(customProps));
		}

		// Token: 0x06002DAB RID: 11691 RVA: 0x0000386C File Offset: 0x00001A6C
		public Unity.Collections.NativeArray<Matrix4x4> GetBatchMatrices(int batchIndex)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002DAC RID: 11692 RVA: 0x0000386C File Offset: 0x00001A6C
		public Unity.Collections.NativeArray<int> GetBatchScalarArrayInt(int batchIndex, string propertyName)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002DAD RID: 11693 RVA: 0x0000386C File Offset: 0x00001A6C
		public Unity.Collections.NativeArray<float> GetBatchScalarArray(int batchIndex, string propertyName)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002DAE RID: 11694 RVA: 0x0000386C File Offset: 0x00001A6C
		public Unity.Collections.NativeArray<int> GetBatchVectorArrayInt(int batchIndex, string propertyName)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002DAF RID: 11695 RVA: 0x0000386C File Offset: 0x00001A6C
		public Unity.Collections.NativeArray<Vector4> GetBatchVectorArray(int batchIndex, string propertyName)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002DB0 RID: 11696 RVA: 0x0000386C File Offset: 0x00001A6C
		public Unity.Collections.NativeArray<Matrix4x4> GetBatchMatrixArray(int batchIndex, string propertyName)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002DB1 RID: 11697 RVA: 0x0000386C File Offset: 0x00001A6C
		public Unity.Collections.NativeArray<int> GetBatchScalarArrayInt(int batchIndex, int propertyName)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002DB2 RID: 11698 RVA: 0x0000386C File Offset: 0x00001A6C
		public Unity.Collections.NativeArray<float> GetBatchScalarArray(int batchIndex, int propertyName)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002DB3 RID: 11699 RVA: 0x0000386C File Offset: 0x00001A6C
		public Unity.Collections.NativeArray<int> GetBatchVectorArrayInt(int batchIndex, int propertyName)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002DB4 RID: 11700 RVA: 0x0000386C File Offset: 0x00001A6C
		public Unity.Collections.NativeArray<Vector4> GetBatchVectorArray(int batchIndex, int propertyName)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002DB5 RID: 11701 RVA: 0x0000386C File Offset: 0x00001A6C
		public Unity.Collections.NativeArray<Matrix4x4> GetBatchMatrixArray(int batchIndex, int propertyName)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002DB6 RID: 11702 RVA: 0x00092211 File Offset: 0x00090411
		public void SetBatchBounds(int batchIndex, Bounds bounds)
		{
			this.SetBatchBounds_Injected(batchIndex, ref bounds);
		}

		// Token: 0x06002DB7 RID: 11703 RVA: 0x0009221C File Offset: 0x0009041C
		public int GetNumBatches()
		{
			return BatchRendererGroup.GetNumBatchesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06002DB8 RID: 11704 RVA: 0x0009222E File Offset: 0x0009042E
		public void RemoveBatch(int index)
		{
			BatchRendererGroup.RemoveBatchDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index);
		}

		// Token: 0x06002DB9 RID: 11705 RVA: 0x00092244 File Offset: 0x00090444
		public unsafe void* GetBatchMatrices(int batchIndex, out int matrixCount)
		{
			IntPtr intPtr = BatchRendererGroup.GetBatchMatricesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), batchIndex, out matrixCount);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<void*>(intPtr2) : null;
		}

		// Token: 0x06002DBA RID: 11706 RVA: 0x00092284 File Offset: 0x00090484
		public unsafe void* GetBatchScalarArray(int batchIndex, string propertyName, out int elementCount)
		{
			IntPtr intPtr = BatchRendererGroup.GetBatchScalarArrayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), batchIndex, IL2CPP.ManagedStringToIl2Cpp(propertyName), out elementCount);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<void*>(intPtr2) : null;
		}

		// Token: 0x06002DBB RID: 11707 RVA: 0x000922CC File Offset: 0x000904CC
		public unsafe void* GetBatchVectorArray(int batchIndex, string propertyName, out int elementCount)
		{
			IntPtr intPtr = BatchRendererGroup.GetBatchVectorArrayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), batchIndex, IL2CPP.ManagedStringToIl2Cpp(propertyName), out elementCount);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<void*>(intPtr2) : null;
		}

		// Token: 0x06002DBC RID: 11708 RVA: 0x00092314 File Offset: 0x00090514
		public unsafe void* GetBatchMatrixArray(int batchIndex, string propertyName, out int elementCount)
		{
			IntPtr intPtr = BatchRendererGroup.GetBatchMatrixArrayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), batchIndex, IL2CPP.ManagedStringToIl2Cpp(propertyName), out elementCount);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<void*>(intPtr2) : null;
		}

		// Token: 0x06002DBD RID: 11709 RVA: 0x0009235C File Offset: 0x0009055C
		public unsafe void* GetBatchScalarArray_Internal(int batchIndex, int propertyName, out int elementCount)
		{
			IntPtr intPtr = BatchRendererGroup.GetBatchScalarArray_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), batchIndex, propertyName, out elementCount);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<void*>(intPtr2) : null;
		}

		// Token: 0x06002DBE RID: 11710 RVA: 0x000923A0 File Offset: 0x000905A0
		public unsafe void* GetBatchVectorArray_Internal(int batchIndex, int propertyName, out int elementCount)
		{
			IntPtr intPtr = BatchRendererGroup.GetBatchVectorArray_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), batchIndex, propertyName, out elementCount);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<void*>(intPtr2) : null;
		}

		// Token: 0x06002DBF RID: 11711 RVA: 0x000923E4 File Offset: 0x000905E4
		public unsafe void* GetBatchMatrixArray_Internal(int batchIndex, int propertyName, out int elementCount)
		{
			IntPtr intPtr = BatchRendererGroup.GetBatchMatrixArray_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), batchIndex, propertyName, out elementCount);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<void*>(intPtr2) : null;
		}

		// Token: 0x06002DC0 RID: 11712 RVA: 0x00092425 File Offset: 0x00090625
		public void EnableVisibleIndicesYArray(bool enabled)
		{
			BatchRendererGroup.EnableVisibleIndicesYArrayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), enabled);
		}

		// Token: 0x06002DC1 RID: 11713 RVA: 0x0009243B File Offset: 0x0009063B
		public static IntPtr Create(BatchRendererGroup group)
		{
			return BatchRendererGroup.CreateDelegateField(IL2CPP.Il2CppObjectBaseToPtr(group));
		}

		// Token: 0x06002DC2 RID: 11714 RVA: 0x00092450 File Offset: 0x00090650
		public static void Destroy(IntPtr groupHandle)
		{
			BatchRendererGroup.DestroyDelegateField(groupHandle);
		}

		// Token: 0x06002DC3 RID: 11715 RVA: 0x00092460 File Offset: 0x00090660
		public int AddBatch_Injected(Mesh mesh, int subMeshIndex, Material material, int layer, ShadowCastingMode castShadows, bool receiveShadows, bool invertCulling, ref Bounds bounds, int instanceCount, MaterialPropertyBlock customProps, GameObject associatedSceneObject, [Optional] ulong sceneCullingMask, [Optional] uint renderingLayerMask)
		{
			return BatchRendererGroup.AddBatch_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(mesh), subMeshIndex, IL2CPP.Il2CppObjectBaseToPtr(material), layer, castShadows, receiveShadows, invertCulling, ref bounds, instanceCount, IL2CPP.Il2CppObjectBaseToPtr(customProps), IL2CPP.Il2CppObjectBaseToPtr(associatedSceneObject), sceneCullingMask, renderingLayerMask);
		}

		// Token: 0x06002DC4 RID: 11716 RVA: 0x000924C5 File Offset: 0x000906C5
		public void SetBatchBounds_Injected(int batchIndex, ref Bounds bounds)
		{
			BatchRendererGroup.SetBatchBounds_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), batchIndex, ref bounds);
		}

		// Token: 0x04001BD9 RID: 7129
		private static readonly IntPtr NativeFieldInfoPtr_m_GroupHandle;

		// Token: 0x04001BDA RID: 7130
		private static readonly IntPtr NativeFieldInfoPtr_m_PerformCulling;

		// Token: 0x04001BDB RID: 7131
		private static readonly IntPtr NativeMethodInfoPtr_InvokeOnPerformCulling_Private_Static_Void_BatchRendererGroup_byref_BatchRendererCullingOutput_byref_LODParameters_0;

		// Token: 0x04001BDC RID: 7132
		private static readonly BatchRendererGroup.SetBatchFlagsDelegate SetBatchFlagsDelegateField;

		// Token: 0x04001BDD RID: 7133
		private static readonly BatchRendererGroup.InternalSetBatchPropertyMetadataDelegate InternalSetBatchPropertyMetadataDelegateField;

		// Token: 0x04001BDE RID: 7134
		private static readonly BatchRendererGroup.SetInstancingDataDelegate SetInstancingDataDelegateField;

		// Token: 0x04001BDF RID: 7135
		private static readonly BatchRendererGroup.GetNumBatchesDelegate GetNumBatchesDelegateField;

		// Token: 0x04001BE0 RID: 7136
		private static readonly BatchRendererGroup.RemoveBatchDelegate RemoveBatchDelegateField;

		// Token: 0x04001BE1 RID: 7137
		private static readonly BatchRendererGroup.GetBatchMatricesDelegate GetBatchMatricesDelegateField;

		// Token: 0x04001BE2 RID: 7138
		private static readonly BatchRendererGroup.GetBatchScalarArrayDelegate GetBatchScalarArrayDelegateField;

		// Token: 0x04001BE3 RID: 7139
		private static readonly BatchRendererGroup.GetBatchVectorArrayDelegate GetBatchVectorArrayDelegateField;

		// Token: 0x04001BE4 RID: 7140
		private static readonly BatchRendererGroup.GetBatchMatrixArrayDelegate GetBatchMatrixArrayDelegateField;

		// Token: 0x04001BE5 RID: 7141
		private static readonly BatchRendererGroup.GetBatchScalarArray_InternalDelegate GetBatchScalarArray_InternalDelegateField;

		// Token: 0x04001BE6 RID: 7142
		private static readonly BatchRendererGroup.GetBatchVectorArray_InternalDelegate GetBatchVectorArray_InternalDelegateField;

		// Token: 0x04001BE7 RID: 7143
		private static readonly BatchRendererGroup.GetBatchMatrixArray_InternalDelegate GetBatchMatrixArray_InternalDelegateField;

		// Token: 0x04001BE8 RID: 7144
		private static readonly BatchRendererGroup.EnableVisibleIndicesYArrayDelegate EnableVisibleIndicesYArrayDelegateField;

		// Token: 0x04001BE9 RID: 7145
		private static readonly BatchRendererGroup.CreateDelegate CreateDelegateField;

		// Token: 0x04001BEA RID: 7146
		private static readonly BatchRendererGroup.DestroyDelegate DestroyDelegateField;

		// Token: 0x04001BEB RID: 7147
		private static readonly BatchRendererGroup.AddBatch_InjectedDelegate AddBatch_InjectedDelegateField;

		// Token: 0x04001BEC RID: 7148
		private static readonly BatchRendererGroup.SetBatchBounds_InjectedDelegate SetBatchBounds_InjectedDelegateField;

		// Token: 0x020008B5 RID: 2229
		public sealed class OnPerformCulling : MulticastDelegate
		{
			// Token: 0x06002DC5 RID: 11717 RVA: 0x000924E0 File Offset: 0x000906E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843080, XrefRangeEnd = 843092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnPerformCulling(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BatchRendererGroup.OnPerformCulling>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BatchRendererGroup.OnPerformCulling.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002DC6 RID: 11718 RVA: 0x00092558 File Offset: 0x00090758
			[CallerCount(0)]
			public unsafe Unity.Jobs.JobHandle Invoke(BatchRendererGroup rendererGroup, BatchCullingContext cullingContext)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(rendererGroup);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cullingContext));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BatchRendererGroup.OnPerformCulling.NativeMethodInfoPtr_Invoke_Public_Virtual_New_JobHandle_BatchRendererGroup_BatchCullingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06002DC7 RID: 11719 RVA: 0x000925DC File Offset: 0x000907DC
			// Note: this type is marked as 'beforefieldinit'.
			static OnPerformCulling()
			{
				Il2CppClassPointerStore<BatchRendererGroup.OnPerformCulling>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BatchRendererGroup>.NativeClassPtr, "OnPerformCulling");
				BatchRendererGroup.OnPerformCulling.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BatchRendererGroup.OnPerformCulling>.NativeClassPtr, 100666593);
				BatchRendererGroup.OnPerformCulling.NativeMethodInfoPtr_Invoke_Public_Virtual_New_JobHandle_BatchRendererGroup_BatchCullingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BatchRendererGroup.OnPerformCulling>.NativeClassPtr, 100666594);
			}

			// Token: 0x06002DC8 RID: 11720 RVA: 0x00004D24 File Offset: 0x00002F24
			public OnPerformCulling(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06002DC9 RID: 11721 RVA: 0x0009261A File Offset: 0x0009081A
			public static implicit operator BatchRendererGroup.OnPerformCulling(Func<BatchRendererGroup, BatchCullingContext, Unity.Jobs.JobHandle> A_0)
			{
				return DelegateSupport.ConvertDelegate<BatchRendererGroup.OnPerformCulling>(A_0);
			}

			// Token: 0x06002DCA RID: 11722 RVA: 0x00092622 File Offset: 0x00090822
			public static BatchRendererGroup.OnPerformCulling operator +(BatchRendererGroup.OnPerformCulling A_0, BatchRendererGroup.OnPerformCulling A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<BatchRendererGroup.OnPerformCulling>();
			}

			// Token: 0x06002DCB RID: 11723 RVA: 0x00092630 File Offset: 0x00090830
			public static BatchRendererGroup.OnPerformCulling operator -(BatchRendererGroup.OnPerformCulling A_0, BatchRendererGroup.OnPerformCulling A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<BatchRendererGroup.OnPerformCulling>();
				}
				return delegate2;
			}

			// Token: 0x04001BED RID: 7149
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04001BEE RID: 7150
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_JobHandle_BatchRendererGroup_BatchCullingContext_0;
		}

		// Token: 0x020008B6 RID: 2230
		// (Invoke) Token: 0x06002DCD RID: 11725
		private delegate void SetBatchFlagsDelegate(IntPtr @this, int batchIndex, ulong flags);

		// Token: 0x020008B7 RID: 2231
		// (Invoke) Token: 0x06002DCF RID: 11727
		private delegate void InternalSetBatchPropertyMetadataDelegate(IntPtr @this, int batchIndex, IntPtr cbufferLengths, int cbufferLengthsCount, IntPtr cbufferMetadata, int cbufferMetadataCount);

		// Token: 0x020008B8 RID: 2232
		// (Invoke) Token: 0x06002DD1 RID: 11729
		private delegate void SetInstancingDataDelegate(IntPtr @this, int batchIndex, int instanceCount, IntPtr customProps);

		// Token: 0x020008B9 RID: 2233
		// (Invoke) Token: 0x06002DD3 RID: 11731
		private delegate int GetNumBatchesDelegate(IntPtr @this);

		// Token: 0x020008BA RID: 2234
		// (Invoke) Token: 0x06002DD5 RID: 11733
		private delegate void RemoveBatchDelegate(IntPtr @this, int index);

		// Token: 0x020008BB RID: 2235
		// (Invoke) Token: 0x06002DD7 RID: 11735
		private delegate IntPtr GetBatchMatricesDelegate(IntPtr @this, int batchIndex, [Out] IntPtr matrixCount);

		// Token: 0x020008BC RID: 2236
		// (Invoke) Token: 0x06002DD9 RID: 11737
		private delegate IntPtr GetBatchScalarArrayDelegate(IntPtr @this, int batchIndex, IntPtr propertyName, [Out] IntPtr elementCount);

		// Token: 0x020008BD RID: 2237
		// (Invoke) Token: 0x06002DDB RID: 11739
		private delegate IntPtr GetBatchVectorArrayDelegate(IntPtr @this, int batchIndex, IntPtr propertyName, [Out] IntPtr elementCount);

		// Token: 0x020008BE RID: 2238
		// (Invoke) Token: 0x06002DDD RID: 11741
		private delegate IntPtr GetBatchMatrixArrayDelegate(IntPtr @this, int batchIndex, IntPtr propertyName, [Out] IntPtr elementCount);

		// Token: 0x020008BF RID: 2239
		// (Invoke) Token: 0x06002DDF RID: 11743
		private delegate IntPtr GetBatchScalarArray_InternalDelegate(IntPtr @this, int batchIndex, int propertyName, [Out] IntPtr elementCount);

		// Token: 0x020008C0 RID: 2240
		// (Invoke) Token: 0x06002DE1 RID: 11745
		private delegate IntPtr GetBatchVectorArray_InternalDelegate(IntPtr @this, int batchIndex, int propertyName, [Out] IntPtr elementCount);

		// Token: 0x020008C1 RID: 2241
		// (Invoke) Token: 0x06002DE3 RID: 11747
		private delegate IntPtr GetBatchMatrixArray_InternalDelegate(IntPtr @this, int batchIndex, int propertyName, [Out] IntPtr elementCount);

		// Token: 0x020008C2 RID: 2242
		// (Invoke) Token: 0x06002DE5 RID: 11749
		private delegate void EnableVisibleIndicesYArrayDelegate(IntPtr @this, bool enabled);

		// Token: 0x020008C3 RID: 2243
		// (Invoke) Token: 0x06002DE7 RID: 11751
		private delegate IntPtr CreateDelegate(IntPtr group);

		// Token: 0x020008C4 RID: 2244
		// (Invoke) Token: 0x06002DE9 RID: 11753
		private delegate void DestroyDelegate(IntPtr groupHandle);

		// Token: 0x020008C5 RID: 2245
		// (Invoke) Token: 0x06002DEB RID: 11755
		private delegate int AddBatch_InjectedDelegate(IntPtr @this, IntPtr mesh, int subMeshIndex, IntPtr material, int layer, ShadowCastingMode castShadows, bool receiveShadows, bool invertCulling, IntPtr bounds, int instanceCount, IntPtr customProps, IntPtr associatedSceneObject, ulong sceneCullingMask, uint renderingLayerMask);

		// Token: 0x020008C6 RID: 2246
		// (Invoke) Token: 0x06002DED RID: 11757
		private delegate void SetBatchBounds_InjectedDelegate(IntPtr @this, int batchIndex, IntPtr bounds);
	}
}
