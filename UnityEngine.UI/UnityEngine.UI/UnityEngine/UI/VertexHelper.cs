using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UI
{
	// Token: 0x02000083 RID: 131
	public class VertexHelper : Object
	{
		// Token: 0x0600094C RID: 2380 RVA: 0x00030148 File Offset: 0x0002E348
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VertexHelper()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VertexHelper>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VertexHelper.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x00030194 File Offset: 0x0002E394
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1003787, RefRangeEnd = 1003788, XrefRangeStart = 1003747, XrefRangeEnd = 1003787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VertexHelper(Mesh m)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VertexHelper>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VertexHelper.NativeMethodInfoPtr__ctor_Public_Void_Mesh_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x000301F8 File Offset: 0x0002E3F8
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1003831, RefRangeEnd = 1003843, XrefRangeStart = 1003788, XrefRangeEnd = 1003831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitializeListIfRequired()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VertexHelper.NativeMethodInfoPtr_InitializeListIfRequired_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x0003023C File Offset: 0x0002E43C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1003843, XrefRangeEnd = 1003886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VertexHelper.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x00030280 File Offset: 0x0002E480
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 1003890, RefRangeEnd = 1003911, XrefRangeStart = 1003886, XrefRangeEnd = 1003890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VertexHelper.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06000951 RID: 2385 RVA: 0x000302C4 File Offset: 0x0002E4C4
		public unsafe int currentVertCount
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 1003912, RefRangeEnd = 1003923, XrefRangeStart = 1003911, XrefRangeEnd = 1003912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VertexHelper.NativeMethodInfoPtr_get_currentVertCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000952 RID: 2386 RVA: 0x00030314 File Offset: 0x0002E514
		public unsafe int currentIndexCount
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1003923, XrefRangeEnd = 1003924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VertexHelper.NativeMethodInfoPtr_get_currentIndexCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x00030364 File Offset: 0x0002E564
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1003944, RefRangeEnd = 1003949, XrefRangeStart = 1003924, XrefRangeEnd = 1003944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PopulateUIVertex(ref UIVertex vertex, int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &vertex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VertexHelper.NativeMethodInfoPtr_PopulateUIVertex_Public_Void_byref_UIVertex_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x000303CC File Offset: 0x0002E5CC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1003969, RefRangeEnd = 1003974, XrefRangeStart = 1003949, XrefRangeEnd = 1003969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetUIVertex(UIVertex vertex, int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref vertex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VertexHelper.NativeMethodInfoPtr_SetUIVertex_Public_Void_UIVertex_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000955 RID: 2389 RVA: 0x00030434 File Offset: 0x0002E634
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1003995, RefRangeEnd = 1004002, XrefRangeStart = 1003974, XrefRangeEnd = 1003995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FillMesh(Mesh mesh)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mesh);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VertexHelper.NativeMethodInfoPtr_FillMesh_Public_Void_Mesh_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000956 RID: 2390 RVA: 0x00030490 File Offset: 0x0002E690
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1004021, RefRangeEnd = 1004025, XrefRangeStart = 1004002, XrefRangeEnd = 1004021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddVert(Vector3 position, Color32 color, Vector4 uv0, Vector4 uv1, Vector4 uv2, Vector4 uv3, Vector3 normal, Vector4 tangent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref color;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref uv0;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref uv1;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref uv2;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref uv3;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref normal;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tangent;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VertexHelper.NativeMethodInfoPtr_AddVert_Public_Void_Vector3_Color32_Vector4_Vector4_Vector4_Vector4_Vector3_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000957 RID: 2391 RVA: 0x0003056C File Offset: 0x0002E76C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1004025, XrefRangeEnd = 1004030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddVert(Vector3 position, Color32 color, Vector4 uv0, Vector4 uv1, Vector3 normal, Vector4 tangent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref color;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref uv0;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref uv1;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref normal;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tangent;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VertexHelper.NativeMethodInfoPtr_AddVert_Public_Void_Vector3_Color32_Vector4_Vector4_Vector3_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000958 RID: 2392 RVA: 0x00030620 File Offset: 0x0002E820
		[CallerCount(50)]
		[CachedScanResults(RefRangeStart = 1004041, RefRangeEnd = 1004091, XrefRangeStart = 1004030, XrefRangeEnd = 1004041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddVert(Vector3 position, Color32 color, Vector4 uv0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref color;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref uv0;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VertexHelper.NativeMethodInfoPtr_AddVert_Public_Void_Vector3_Color32_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x0003069C File Offset: 0x0002E89C
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1004092, RefRangeEnd = 1004104, XrefRangeStart = 1004091, XrefRangeEnd = 1004092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddVert(UIVertex v)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VertexHelper.NativeMethodInfoPtr_AddVert_Public_Void_UIVertex_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x000306F0 File Offset: 0x0002E8F0
		[CallerCount(38)]
		[CachedScanResults(RefRangeStart = 1004111, RefRangeEnd = 1004149, XrefRangeStart = 1004104, XrefRangeEnd = 1004111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddTriangle(int idx0, int idx1, int idx2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref idx0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref idx1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref idx2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VertexHelper.NativeMethodInfoPtr_AddTriangle_Public_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x0003076C File Offset: 0x0002E96C
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1004158, RefRangeEnd = 1004168, XrefRangeStart = 1004149, XrefRangeEnd = 1004158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddUIVertexQuad(Il2CppStructArray<UIVertex> verts)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(verts);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VertexHelper.NativeMethodInfoPtr_AddUIVertexQuad_Public_Void_Il2CppStructArray_1_UIVertex_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600095C RID: 2396 RVA: 0x000307C8 File Offset: 0x0002E9C8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1004173, RefRangeEnd = 1004175, XrefRangeStart = 1004168, XrefRangeEnd = 1004173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddUIVertexStream(List<UIVertex> verts, List<int> indices)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(verts);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(indices);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VertexHelper.NativeMethodInfoPtr_AddUIVertexStream_Public_Void_List_1_UIVertex_List_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600095D RID: 2397 RVA: 0x0003083C File Offset: 0x0002EA3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1004177, RefRangeEnd = 1004178, XrefRangeStart = 1004175, XrefRangeEnd = 1004177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddUIVertexTriangleStream(List<UIVertex> verts)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(verts);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VertexHelper.NativeMethodInfoPtr_AddUIVertexTriangleStream_Public_Void_List_1_UIVertex_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600095E RID: 2398 RVA: 0x00030898 File Offset: 0x0002EA98
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1004180, RefRangeEnd = 1004182, XrefRangeStart = 1004178, XrefRangeEnd = 1004180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetUIVertexStream(List<UIVertex> stream)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VertexHelper.NativeMethodInfoPtr_GetUIVertexStream_Public_Void_List_1_UIVertex_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600095F RID: 2399 RVA: 0x000308F4 File Offset: 0x0002EAF4
		// Note: this type is marked as 'beforefieldinit'.
		static VertexHelper()
		{
			Il2CppClassPointerStore<VertexHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.UI", "VertexHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VertexHelper>.NativeClassPtr);
			VertexHelper.NativeFieldInfoPtr_m_Positions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VertexHelper>.NativeClassPtr, "m_Positions");
			VertexHelper.NativeFieldInfoPtr_m_Colors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VertexHelper>.NativeClassPtr, "m_Colors");
			VertexHelper.NativeFieldInfoPtr_m_Uv0S = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VertexHelper>.NativeClassPtr, "m_Uv0S");
			VertexHelper.NativeFieldInfoPtr_m_Uv1S = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VertexHelper>.NativeClassPtr, "m_Uv1S");
			VertexHelper.NativeFieldInfoPtr_m_Uv2S = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VertexHelper>.NativeClassPtr, "m_Uv2S");
			VertexHelper.NativeFieldInfoPtr_m_Uv3S = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VertexHelper>.NativeClassPtr, "m_Uv3S");
			VertexHelper.NativeFieldInfoPtr_m_Normals = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VertexHelper>.NativeClassPtr, "m_Normals");
			VertexHelper.NativeFieldInfoPtr_m_Tangents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VertexHelper>.NativeClassPtr, "m_Tangents");
			VertexHelper.NativeFieldInfoPtr_m_Indices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VertexHelper>.NativeClassPtr, "m_Indices");
			VertexHelper.NativeFieldInfoPtr_s_DefaultTangent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VertexHelper>.NativeClassPtr, "s_DefaultTangent");
			VertexHelper.NativeFieldInfoPtr_s_DefaultNormal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VertexHelper>.NativeClassPtr, "s_DefaultNormal");
			VertexHelper.NativeFieldInfoPtr_m_ListsInitalized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VertexHelper>.NativeClassPtr, "m_ListsInitalized");
			VertexHelper.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VertexHelper>.NativeClassPtr, 100664590);
			VertexHelper.NativeMethodInfoPtr__ctor_Public_Void_Mesh_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VertexHelper>.NativeClassPtr, 100664591);
			VertexHelper.NativeMethodInfoPtr_InitializeListIfRequired_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VertexHelper>.NativeClassPtr, 100664592);
			VertexHelper.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VertexHelper>.NativeClassPtr, 100664593);
			VertexHelper.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VertexHelper>.NativeClassPtr, 100664594);
			VertexHelper.NativeMethodInfoPtr_get_currentVertCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VertexHelper>.NativeClassPtr, 100664595);
			VertexHelper.NativeMethodInfoPtr_get_currentIndexCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VertexHelper>.NativeClassPtr, 100664596);
			VertexHelper.NativeMethodInfoPtr_PopulateUIVertex_Public_Void_byref_UIVertex_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VertexHelper>.NativeClassPtr, 100664597);
			VertexHelper.NativeMethodInfoPtr_SetUIVertex_Public_Void_UIVertex_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VertexHelper>.NativeClassPtr, 100664598);
			VertexHelper.NativeMethodInfoPtr_FillMesh_Public_Void_Mesh_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VertexHelper>.NativeClassPtr, 100664599);
			VertexHelper.NativeMethodInfoPtr_AddVert_Public_Void_Vector3_Color32_Vector4_Vector4_Vector4_Vector4_Vector3_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VertexHelper>.NativeClassPtr, 100664600);
			VertexHelper.NativeMethodInfoPtr_AddVert_Public_Void_Vector3_Color32_Vector4_Vector4_Vector3_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VertexHelper>.NativeClassPtr, 100664601);
			VertexHelper.NativeMethodInfoPtr_AddVert_Public_Void_Vector3_Color32_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VertexHelper>.NativeClassPtr, 100664602);
			VertexHelper.NativeMethodInfoPtr_AddVert_Public_Void_UIVertex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VertexHelper>.NativeClassPtr, 100664603);
			VertexHelper.NativeMethodInfoPtr_AddTriangle_Public_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VertexHelper>.NativeClassPtr, 100664604);
			VertexHelper.NativeMethodInfoPtr_AddUIVertexQuad_Public_Void_Il2CppStructArray_1_UIVertex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VertexHelper>.NativeClassPtr, 100664605);
			VertexHelper.NativeMethodInfoPtr_AddUIVertexStream_Public_Void_List_1_UIVertex_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VertexHelper>.NativeClassPtr, 100664606);
			VertexHelper.NativeMethodInfoPtr_AddUIVertexTriangleStream_Public_Void_List_1_UIVertex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VertexHelper>.NativeClassPtr, 100664607);
			VertexHelper.NativeMethodInfoPtr_GetUIVertexStream_Public_Void_List_1_UIVertex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VertexHelper>.NativeClassPtr, 100664608);
		}

		// Token: 0x06000960 RID: 2400 RVA: 0x000025B8 File Offset: 0x000007B8
		public VertexHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000961 RID: 2401 RVA: 0x00030B90 File Offset: 0x0002ED90
		// (set) Token: 0x06000962 RID: 2402 RVA: 0x00030BC4 File Offset: 0x0002EDC4
		public unsafe List<Vector3> m_Positions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VertexHelper.NativeFieldInfoPtr_m_Positions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Vector3>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VertexHelper.NativeFieldInfoPtr_m_Positions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000963 RID: 2403 RVA: 0x00030BEC File Offset: 0x0002EDEC
		// (set) Token: 0x06000964 RID: 2404 RVA: 0x00030C20 File Offset: 0x0002EE20
		public unsafe List<Color32> m_Colors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VertexHelper.NativeFieldInfoPtr_m_Colors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Color32>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VertexHelper.NativeFieldInfoPtr_m_Colors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000965 RID: 2405 RVA: 0x00030C48 File Offset: 0x0002EE48
		// (set) Token: 0x06000966 RID: 2406 RVA: 0x00030C7C File Offset: 0x0002EE7C
		public unsafe List<Vector4> m_Uv0S
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VertexHelper.NativeFieldInfoPtr_m_Uv0S);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Vector4>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VertexHelper.NativeFieldInfoPtr_m_Uv0S), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000967 RID: 2407 RVA: 0x00030CA4 File Offset: 0x0002EEA4
		// (set) Token: 0x06000968 RID: 2408 RVA: 0x00030CD8 File Offset: 0x0002EED8
		public unsafe List<Vector4> m_Uv1S
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VertexHelper.NativeFieldInfoPtr_m_Uv1S);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Vector4>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VertexHelper.NativeFieldInfoPtr_m_Uv1S), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000969 RID: 2409 RVA: 0x00030D00 File Offset: 0x0002EF00
		// (set) Token: 0x0600096A RID: 2410 RVA: 0x00030D34 File Offset: 0x0002EF34
		public unsafe List<Vector4> m_Uv2S
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VertexHelper.NativeFieldInfoPtr_m_Uv2S);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Vector4>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VertexHelper.NativeFieldInfoPtr_m_Uv2S), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x0600096B RID: 2411 RVA: 0x00030D5C File Offset: 0x0002EF5C
		// (set) Token: 0x0600096C RID: 2412 RVA: 0x00030D90 File Offset: 0x0002EF90
		public unsafe List<Vector4> m_Uv3S
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VertexHelper.NativeFieldInfoPtr_m_Uv3S);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Vector4>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VertexHelper.NativeFieldInfoPtr_m_Uv3S), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x0600096D RID: 2413 RVA: 0x00030DB8 File Offset: 0x0002EFB8
		// (set) Token: 0x0600096E RID: 2414 RVA: 0x00030DEC File Offset: 0x0002EFEC
		public unsafe List<Vector3> m_Normals
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VertexHelper.NativeFieldInfoPtr_m_Normals);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Vector3>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VertexHelper.NativeFieldInfoPtr_m_Normals), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x0600096F RID: 2415 RVA: 0x00030E14 File Offset: 0x0002F014
		// (set) Token: 0x06000970 RID: 2416 RVA: 0x00030E48 File Offset: 0x0002F048
		public unsafe List<Vector4> m_Tangents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VertexHelper.NativeFieldInfoPtr_m_Tangents);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Vector4>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VertexHelper.NativeFieldInfoPtr_m_Tangents), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06000971 RID: 2417 RVA: 0x00030E70 File Offset: 0x0002F070
		// (set) Token: 0x06000972 RID: 2418 RVA: 0x00030EA4 File Offset: 0x0002F0A4
		public unsafe List<int> m_Indices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VertexHelper.NativeFieldInfoPtr_m_Indices);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VertexHelper.NativeFieldInfoPtr_m_Indices), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06000973 RID: 2419 RVA: 0x00030ECC File Offset: 0x0002F0CC
		// (set) Token: 0x06000974 RID: 2420 RVA: 0x00030EEA File Offset: 0x0002F0EA
		public unsafe static Vector4 s_DefaultTangent
		{
			get
			{
				Vector4 vector;
				IL2CPP.il2cpp_field_static_get_value(VertexHelper.NativeFieldInfoPtr_s_DefaultTangent, (void*)(&vector));
				return vector;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VertexHelper.NativeFieldInfoPtr_s_DefaultTangent, (void*)(&value));
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06000975 RID: 2421 RVA: 0x00030EFC File Offset: 0x0002F0FC
		// (set) Token: 0x06000976 RID: 2422 RVA: 0x00030F1A File Offset: 0x0002F11A
		public unsafe static Vector3 s_DefaultNormal
		{
			get
			{
				Vector3 vector;
				IL2CPP.il2cpp_field_static_get_value(VertexHelper.NativeFieldInfoPtr_s_DefaultNormal, (void*)(&vector));
				return vector;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VertexHelper.NativeFieldInfoPtr_s_DefaultNormal, (void*)(&value));
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06000977 RID: 2423 RVA: 0x00030F2C File Offset: 0x0002F12C
		// (set) Token: 0x06000978 RID: 2424 RVA: 0x00030F54 File Offset: 0x0002F154
		public unsafe bool m_ListsInitalized
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VertexHelper.NativeFieldInfoPtr_m_ListsInitalized);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VertexHelper.NativeFieldInfoPtr_m_ListsInitalized)) = value;
			}
		}

		// Token: 0x04000763 RID: 1891
		private static readonly IntPtr NativeFieldInfoPtr_m_Positions;

		// Token: 0x04000764 RID: 1892
		private static readonly IntPtr NativeFieldInfoPtr_m_Colors;

		// Token: 0x04000765 RID: 1893
		private static readonly IntPtr NativeFieldInfoPtr_m_Uv0S;

		// Token: 0x04000766 RID: 1894
		private static readonly IntPtr NativeFieldInfoPtr_m_Uv1S;

		// Token: 0x04000767 RID: 1895
		private static readonly IntPtr NativeFieldInfoPtr_m_Uv2S;

		// Token: 0x04000768 RID: 1896
		private static readonly IntPtr NativeFieldInfoPtr_m_Uv3S;

		// Token: 0x04000769 RID: 1897
		private static readonly IntPtr NativeFieldInfoPtr_m_Normals;

		// Token: 0x0400076A RID: 1898
		private static readonly IntPtr NativeFieldInfoPtr_m_Tangents;

		// Token: 0x0400076B RID: 1899
		private static readonly IntPtr NativeFieldInfoPtr_m_Indices;

		// Token: 0x0400076C RID: 1900
		private static readonly IntPtr NativeFieldInfoPtr_s_DefaultTangent;

		// Token: 0x0400076D RID: 1901
		private static readonly IntPtr NativeFieldInfoPtr_s_DefaultNormal;

		// Token: 0x0400076E RID: 1902
		private static readonly IntPtr NativeFieldInfoPtr_m_ListsInitalized;

		// Token: 0x0400076F RID: 1903
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000770 RID: 1904
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Mesh_0;

		// Token: 0x04000771 RID: 1905
		private static readonly IntPtr NativeMethodInfoPtr_InitializeListIfRequired_Private_Void_0;

		// Token: 0x04000772 RID: 1906
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000773 RID: 1907
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x04000774 RID: 1908
		private static readonly IntPtr NativeMethodInfoPtr_get_currentVertCount_Public_get_Int32_0;

		// Token: 0x04000775 RID: 1909
		private static readonly IntPtr NativeMethodInfoPtr_get_currentIndexCount_Public_get_Int32_0;

		// Token: 0x04000776 RID: 1910
		private static readonly IntPtr NativeMethodInfoPtr_PopulateUIVertex_Public_Void_byref_UIVertex_Int32_0;

		// Token: 0x04000777 RID: 1911
		private static readonly IntPtr NativeMethodInfoPtr_SetUIVertex_Public_Void_UIVertex_Int32_0;

		// Token: 0x04000778 RID: 1912
		private static readonly IntPtr NativeMethodInfoPtr_FillMesh_Public_Void_Mesh_0;

		// Token: 0x04000779 RID: 1913
		private static readonly IntPtr NativeMethodInfoPtr_AddVert_Public_Void_Vector3_Color32_Vector4_Vector4_Vector4_Vector4_Vector3_Vector4_0;

		// Token: 0x0400077A RID: 1914
		private static readonly IntPtr NativeMethodInfoPtr_AddVert_Public_Void_Vector3_Color32_Vector4_Vector4_Vector3_Vector4_0;

		// Token: 0x0400077B RID: 1915
		private static readonly IntPtr NativeMethodInfoPtr_AddVert_Public_Void_Vector3_Color32_Vector4_0;

		// Token: 0x0400077C RID: 1916
		private static readonly IntPtr NativeMethodInfoPtr_AddVert_Public_Void_UIVertex_0;

		// Token: 0x0400077D RID: 1917
		private static readonly IntPtr NativeMethodInfoPtr_AddTriangle_Public_Void_Int32_Int32_Int32_0;

		// Token: 0x0400077E RID: 1918
		private static readonly IntPtr NativeMethodInfoPtr_AddUIVertexQuad_Public_Void_Il2CppStructArray_1_UIVertex_0;

		// Token: 0x0400077F RID: 1919
		private static readonly IntPtr NativeMethodInfoPtr_AddUIVertexStream_Public_Void_List_1_UIVertex_List_1_Int32_0;

		// Token: 0x04000780 RID: 1920
		private static readonly IntPtr NativeMethodInfoPtr_AddUIVertexTriangleStream_Public_Void_List_1_UIVertex_0;

		// Token: 0x04000781 RID: 1921
		private static readonly IntPtr NativeMethodInfoPtr_GetUIVertexStream_Public_Void_List_1_UIVertex_0;
	}
}
