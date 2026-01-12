using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Unity.Collections;

namespace UnityEngine.UIElements
{
	// Token: 0x02000253 RID: 595
	public class MeshWriteData : Object
	{
		// Token: 0x06001E6C RID: 7788 RVA: 0x0008F504 File Offset: 0x0008D704
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MeshWriteData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MeshWriteData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshWriteData.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700093F RID: 2367
		// (get) Token: 0x06001E6D RID: 7789 RVA: 0x0008F550 File Offset: 0x0008D750
		public unsafe int vertexCount
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 653732, RefRangeEnd = 653739, XrefRangeStart = 653729, XrefRangeEnd = 653732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshWriteData.NativeMethodInfoPtr_get_vertexCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000940 RID: 2368
		// (get) Token: 0x06001E6E RID: 7790 RVA: 0x0008F5A0 File Offset: 0x0008D7A0
		public unsafe int indexCount
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 653742, RefRangeEnd = 653749, XrefRangeStart = 653739, XrefRangeEnd = 653742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshWriteData.NativeMethodInfoPtr_get_indexCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000941 RID: 2369
		// (get) Token: 0x06001E6F RID: 7791 RVA: 0x0008F5F0 File Offset: 0x0008D7F0
		public unsafe Rect uvRegion
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 653749, RefRangeEnd = 653756, XrefRangeStart = 653749, XrefRangeEnd = 653749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshWriteData.NativeMethodInfoPtr_get_uvRegion_Public_get_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001E70 RID: 7792 RVA: 0x0008F640 File Offset: 0x0008D840
		[CallerCount(45)]
		[CachedScanResults(RefRangeStart = 653759, RefRangeEnd = 653804, XrefRangeStart = 653756, XrefRangeEnd = 653759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetNextVertex(Vertex vertex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref vertex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshWriteData.NativeMethodInfoPtr_SetNextVertex_Public_Void_Vertex_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001E71 RID: 7793 RVA: 0x0008F694 File Offset: 0x0008D894
		[CallerCount(61)]
		[CachedScanResults(RefRangeStart = 653807, RefRangeEnd = 653868, XrefRangeStart = 653804, XrefRangeEnd = 653807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetNextIndex(ushort index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshWriteData.NativeMethodInfoPtr_SetNextIndex_Public_Void_UInt16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001E72 RID: 7794 RVA: 0x0008F6E8 File Offset: 0x0008D8E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 653874, RefRangeEnd = 653875, XrefRangeStart = 653868, XrefRangeEnd = 653874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetAllVertices(Il2CppStructArray<Vertex> vertices)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(vertices);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshWriteData.NativeMethodInfoPtr_SetAllVertices_Public_Void_Il2CppStructArray_1_Vertex_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001E73 RID: 7795 RVA: 0x0008F744 File Offset: 0x0008D944
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 653881, RefRangeEnd = 653883, XrefRangeStart = 653875, XrefRangeEnd = 653881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetAllIndices(Il2CppStructArray<ushort> indices)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(indices);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshWriteData.NativeMethodInfoPtr_SetAllIndices_Public_Void_Il2CppStructArray_1_UInt16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001E74 RID: 7796 RVA: 0x0008F7A0 File Offset: 0x0008D9A0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 653884, RefRangeEnd = 653887, XrefRangeStart = 653883, XrefRangeEnd = 653884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset(NativeSlice<Vertex> vertices, NativeSlice<ushort> indices)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(vertices);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(indices);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshWriteData.NativeMethodInfoPtr_Reset_Internal_Void_NativeSlice_1_Vertex_NativeSlice_1_UInt16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E75 RID: 7797 RVA: 0x0008F814 File Offset: 0x0008DA14
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 653887, RefRangeEnd = 653889, XrefRangeStart = 653887, XrefRangeEnd = 653887, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset(NativeSlice<Vertex> vertices, NativeSlice<ushort> indices, Rect uvRegion)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(vertices);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(indices);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref uvRegion;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshWriteData.NativeMethodInfoPtr_Reset_Internal_Void_NativeSlice_1_Vertex_NativeSlice_1_UInt16_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E76 RID: 7798 RVA: 0x0008F898 File Offset: 0x0008DA98
		// Note: this type is marked as 'beforefieldinit'.
		static MeshWriteData()
		{
			Il2CppClassPointerStore<MeshWriteData>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "MeshWriteData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MeshWriteData>.NativeClassPtr);
			MeshWriteData.NativeFieldInfoPtr_m_Vertices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshWriteData>.NativeClassPtr, "m_Vertices");
			MeshWriteData.NativeFieldInfoPtr_m_Indices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshWriteData>.NativeClassPtr, "m_Indices");
			MeshWriteData.NativeFieldInfoPtr_m_UVRegion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshWriteData>.NativeClassPtr, "m_UVRegion");
			MeshWriteData.NativeFieldInfoPtr_currentIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshWriteData>.NativeClassPtr, "currentIndex");
			MeshWriteData.NativeFieldInfoPtr_currentVertex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshWriteData>.NativeClassPtr, "currentVertex");
			MeshWriteData.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshWriteData>.NativeClassPtr, 100666837);
			MeshWriteData.NativeMethodInfoPtr_get_vertexCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshWriteData>.NativeClassPtr, 100666838);
			MeshWriteData.NativeMethodInfoPtr_get_indexCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshWriteData>.NativeClassPtr, 100666839);
			MeshWriteData.NativeMethodInfoPtr_get_uvRegion_Public_get_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshWriteData>.NativeClassPtr, 100666840);
			MeshWriteData.NativeMethodInfoPtr_SetNextVertex_Public_Void_Vertex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshWriteData>.NativeClassPtr, 100666841);
			MeshWriteData.NativeMethodInfoPtr_SetNextIndex_Public_Void_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshWriteData>.NativeClassPtr, 100666842);
			MeshWriteData.NativeMethodInfoPtr_SetAllVertices_Public_Void_Il2CppStructArray_1_Vertex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshWriteData>.NativeClassPtr, 100666843);
			MeshWriteData.NativeMethodInfoPtr_SetAllIndices_Public_Void_Il2CppStructArray_1_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshWriteData>.NativeClassPtr, 100666844);
			MeshWriteData.NativeMethodInfoPtr_Reset_Internal_Void_NativeSlice_1_Vertex_NativeSlice_1_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshWriteData>.NativeClassPtr, 100666845);
			MeshWriteData.NativeMethodInfoPtr_Reset_Internal_Void_NativeSlice_1_Vertex_NativeSlice_1_UInt16_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshWriteData>.NativeClassPtr, 100666846);
		}

		// Token: 0x06001E77 RID: 7799 RVA: 0x000022B4 File Offset: 0x000004B4
		public MeshWriteData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700093A RID: 2362
		// (get) Token: 0x06001E78 RID: 7800 RVA: 0x0008F9F4 File Offset: 0x0008DBF4
		// (set) Token: 0x06001E79 RID: 7801 RVA: 0x0008FA28 File Offset: 0x0008DC28
		public unsafe NativeSlice<Vertex> m_Vertices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshWriteData.NativeFieldInfoPtr_m_Vertices);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeSlice<Vertex>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshWriteData.NativeFieldInfoPtr_m_Vertices), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700093B RID: 2363
		// (get) Token: 0x06001E7A RID: 7802 RVA: 0x0008FA50 File Offset: 0x0008DC50
		// (set) Token: 0x06001E7B RID: 7803 RVA: 0x0008FA84 File Offset: 0x0008DC84
		public unsafe NativeSlice<ushort> m_Indices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshWriteData.NativeFieldInfoPtr_m_Indices);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeSlice<ushort>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshWriteData.NativeFieldInfoPtr_m_Indices), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700093C RID: 2364
		// (get) Token: 0x06001E7C RID: 7804 RVA: 0x0008FAAC File Offset: 0x0008DCAC
		// (set) Token: 0x06001E7D RID: 7805 RVA: 0x0008FAD4 File Offset: 0x0008DCD4
		public unsafe Rect m_UVRegion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshWriteData.NativeFieldInfoPtr_m_UVRegion);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshWriteData.NativeFieldInfoPtr_m_UVRegion)) = value;
			}
		}

		// Token: 0x1700093D RID: 2365
		// (get) Token: 0x06001E7E RID: 7806 RVA: 0x0008FAF8 File Offset: 0x0008DCF8
		// (set) Token: 0x06001E7F RID: 7807 RVA: 0x0008FB20 File Offset: 0x0008DD20
		public unsafe int currentIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshWriteData.NativeFieldInfoPtr_currentIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshWriteData.NativeFieldInfoPtr_currentIndex)) = value;
			}
		}

		// Token: 0x1700093E RID: 2366
		// (get) Token: 0x06001E80 RID: 7808 RVA: 0x0008FB44 File Offset: 0x0008DD44
		// (set) Token: 0x06001E81 RID: 7809 RVA: 0x0008FB6C File Offset: 0x0008DD6C
		public unsafe int currentVertex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshWriteData.NativeFieldInfoPtr_currentVertex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshWriteData.NativeFieldInfoPtr_currentVertex)) = value;
			}
		}

		// Token: 0x06001E82 RID: 7810 RVA: 0x00003789 File Offset: 0x00001989
		public void SetAllVertices(NativeSlice<Vertex> vertices)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001E83 RID: 7811 RVA: 0x00003789 File Offset: 0x00001989
		public void SetAllIndices(NativeSlice<ushort> indices)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x040014EF RID: 5359
		private static readonly IntPtr NativeFieldInfoPtr_m_Vertices;

		// Token: 0x040014F0 RID: 5360
		private static readonly IntPtr NativeFieldInfoPtr_m_Indices;

		// Token: 0x040014F1 RID: 5361
		private static readonly IntPtr NativeFieldInfoPtr_m_UVRegion;

		// Token: 0x040014F2 RID: 5362
		private static readonly IntPtr NativeFieldInfoPtr_currentIndex;

		// Token: 0x040014F3 RID: 5363
		private static readonly IntPtr NativeFieldInfoPtr_currentVertex;

		// Token: 0x040014F4 RID: 5364
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x040014F5 RID: 5365
		private static readonly IntPtr NativeMethodInfoPtr_get_vertexCount_Public_get_Int32_0;

		// Token: 0x040014F6 RID: 5366
		private static readonly IntPtr NativeMethodInfoPtr_get_indexCount_Public_get_Int32_0;

		// Token: 0x040014F7 RID: 5367
		private static readonly IntPtr NativeMethodInfoPtr_get_uvRegion_Public_get_Rect_0;

		// Token: 0x040014F8 RID: 5368
		private static readonly IntPtr NativeMethodInfoPtr_SetNextVertex_Public_Void_Vertex_0;

		// Token: 0x040014F9 RID: 5369
		private static readonly IntPtr NativeMethodInfoPtr_SetNextIndex_Public_Void_UInt16_0;

		// Token: 0x040014FA RID: 5370
		private static readonly IntPtr NativeMethodInfoPtr_SetAllVertices_Public_Void_Il2CppStructArray_1_Vertex_0;

		// Token: 0x040014FB RID: 5371
		private static readonly IntPtr NativeMethodInfoPtr_SetAllIndices_Public_Void_Il2CppStructArray_1_UInt16_0;

		// Token: 0x040014FC RID: 5372
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Internal_Void_NativeSlice_1_Vertex_NativeSlice_1_UInt16_0;

		// Token: 0x040014FD RID: 5373
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Internal_Void_NativeSlice_1_Vertex_NativeSlice_1_UInt16_Rect_0;
	}
}
