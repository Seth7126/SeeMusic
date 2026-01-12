using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000074 RID: 116
	public sealed class TMP_MeshInfo : ValueType
	{
		// Token: 0x06000906 RID: 2310 RVA: 0x0002AC20 File Offset: 0x00028E20
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 914102, RefRangeEnd = 914106, XrefRangeStart = 914044, XrefRangeEnd = 914102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TMP_MeshInfo(Mesh mesh, int size)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_MeshInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MeshInfo.NativeMethodInfoPtr__ctor_Public_Void_Mesh_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x0002AC9C File Offset: 0x00028E9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 914106, XrefRangeEnd = 914164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TMP_MeshInfo(Mesh mesh, int size, bool isVolumetric)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_MeshInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isVolumetric;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MeshInfo.NativeMethodInfoPtr__ctor_Public_Void_Mesh_Int32_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x0002AD2C File Offset: 0x00028F2C
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 914198, RefRangeEnd = 914207, XrefRangeStart = 914164, XrefRangeEnd = 914198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResizeMeshInfo(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MeshInfo.NativeMethodInfoPtr_ResizeMeshInfo_Public_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x0002AD88 File Offset: 0x00028F88
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 914251, RefRangeEnd = 914252, XrefRangeStart = 914207, XrefRangeEnd = 914251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResizeMeshInfo(int size, bool isVolumetric)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isVolumetric;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MeshInfo.NativeMethodInfoPtr_ResizeMeshInfo_Public_Void_Int32_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x0002ADF4 File Offset: 0x00028FF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 914252, XrefRangeEnd = 914258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MeshInfo.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x0002AE3C File Offset: 0x0002903C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 914272, RefRangeEnd = 914276, XrefRangeStart = 914258, XrefRangeEnd = 914272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear(bool uploadChanges)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref uploadChanges;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MeshInfo.NativeMethodInfoPtr_Clear_Public_Void_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x0002AE98 File Offset: 0x00029098
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 914277, RefRangeEnd = 914281, XrefRangeStart = 914276, XrefRangeEnd = 914277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearUnusedVertices()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MeshInfo.NativeMethodInfoPtr_ClearUnusedVertices_Public_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600090D RID: 2317 RVA: 0x0002AEE0 File Offset: 0x000290E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 914281, XrefRangeEnd = 914282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearUnusedVertices(int startIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref startIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MeshInfo.NativeMethodInfoPtr_ClearUnusedVertices_Public_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600090E RID: 2318 RVA: 0x0002AF3C File Offset: 0x0002913C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 914288, RefRangeEnd = 914289, XrefRangeStart = 914282, XrefRangeEnd = 914288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearUnusedVertices(int startIndex, bool updateMesh)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref startIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref updateMesh;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MeshInfo.NativeMethodInfoPtr_ClearUnusedVertices_Public_Void_Int32_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600090F RID: 2319 RVA: 0x0002AFA8 File Offset: 0x000291A8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 914293, RefRangeEnd = 914297, XrefRangeStart = 914289, XrefRangeEnd = 914293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SortGeometry(VertexSortingOrder order)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref order;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MeshInfo.NativeMethodInfoPtr_SortGeometry_Public_Void_VertexSortingOrder_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000910 RID: 2320 RVA: 0x0002B004 File Offset: 0x00029204
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 914297, XrefRangeEnd = 914309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SortGeometry(IList<int> sortingOrder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sortingOrder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MeshInfo.NativeMethodInfoPtr_SortGeometry_Public_Void_IList_1_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000911 RID: 2321 RVA: 0x0002B064 File Offset: 0x00029264
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 914309, RefRangeEnd = 914311, XrefRangeStart = 914309, XrefRangeEnd = 914309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SwapVertexData(int src, int dst)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref src;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dst;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MeshInfo.NativeMethodInfoPtr_SwapVertexData_Public_Void_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000912 RID: 2322 RVA: 0x0002B0D0 File Offset: 0x000292D0
		// Note: this type is marked as 'beforefieldinit'.
		static TMP_MeshInfo()
		{
			Il2CppClassPointerStore<TMP_MeshInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "TMP_MeshInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_MeshInfo>.NativeClassPtr);
			TMP_MeshInfo.NativeFieldInfoPtr_s_DefaultColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_MeshInfo>.NativeClassPtr, "s_DefaultColor");
			TMP_MeshInfo.NativeFieldInfoPtr_s_DefaultNormal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_MeshInfo>.NativeClassPtr, "s_DefaultNormal");
			TMP_MeshInfo.NativeFieldInfoPtr_s_DefaultTangent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_MeshInfo>.NativeClassPtr, "s_DefaultTangent");
			TMP_MeshInfo.NativeFieldInfoPtr_s_DefaultBounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_MeshInfo>.NativeClassPtr, "s_DefaultBounds");
			TMP_MeshInfo.NativeFieldInfoPtr_mesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_MeshInfo>.NativeClassPtr, "mesh");
			TMP_MeshInfo.NativeFieldInfoPtr_vertexCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_MeshInfo>.NativeClassPtr, "vertexCount");
			TMP_MeshInfo.NativeFieldInfoPtr_vertices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_MeshInfo>.NativeClassPtr, "vertices");
			TMP_MeshInfo.NativeFieldInfoPtr_normals = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_MeshInfo>.NativeClassPtr, "normals");
			TMP_MeshInfo.NativeFieldInfoPtr_tangents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_MeshInfo>.NativeClassPtr, "tangents");
			TMP_MeshInfo.NativeFieldInfoPtr_uvs0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_MeshInfo>.NativeClassPtr, "uvs0");
			TMP_MeshInfo.NativeFieldInfoPtr_uvs2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_MeshInfo>.NativeClassPtr, "uvs2");
			TMP_MeshInfo.NativeFieldInfoPtr_colors32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_MeshInfo>.NativeClassPtr, "colors32");
			TMP_MeshInfo.NativeFieldInfoPtr_triangles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_MeshInfo>.NativeClassPtr, "triangles");
			TMP_MeshInfo.NativeFieldInfoPtr_material = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_MeshInfo>.NativeClassPtr, "material");
			TMP_MeshInfo.NativeMethodInfoPtr__ctor_Public_Void_Mesh_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MeshInfo>.NativeClassPtr, 100664234);
			TMP_MeshInfo.NativeMethodInfoPtr__ctor_Public_Void_Mesh_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MeshInfo>.NativeClassPtr, 100664235);
			TMP_MeshInfo.NativeMethodInfoPtr_ResizeMeshInfo_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MeshInfo>.NativeClassPtr, 100664236);
			TMP_MeshInfo.NativeMethodInfoPtr_ResizeMeshInfo_Public_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MeshInfo>.NativeClassPtr, 100664237);
			TMP_MeshInfo.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MeshInfo>.NativeClassPtr, 100664238);
			TMP_MeshInfo.NativeMethodInfoPtr_Clear_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MeshInfo>.NativeClassPtr, 100664239);
			TMP_MeshInfo.NativeMethodInfoPtr_ClearUnusedVertices_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MeshInfo>.NativeClassPtr, 100664240);
			TMP_MeshInfo.NativeMethodInfoPtr_ClearUnusedVertices_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MeshInfo>.NativeClassPtr, 100664241);
			TMP_MeshInfo.NativeMethodInfoPtr_ClearUnusedVertices_Public_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MeshInfo>.NativeClassPtr, 100664242);
			TMP_MeshInfo.NativeMethodInfoPtr_SortGeometry_Public_Void_VertexSortingOrder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MeshInfo>.NativeClassPtr, 100664243);
			TMP_MeshInfo.NativeMethodInfoPtr_SortGeometry_Public_Void_IList_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MeshInfo>.NativeClassPtr, 100664244);
			TMP_MeshInfo.NativeMethodInfoPtr_SwapVertexData_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MeshInfo>.NativeClassPtr, 100664245);
		}

		// Token: 0x06000913 RID: 2323 RVA: 0x00003C5C File Offset: 0x00001E5C
		public TMP_MeshInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x0002B308 File Offset: 0x00029508
		public TMP_MeshInfo()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_MeshInfo>.NativeClassPtr))
		{
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000915 RID: 2325 RVA: 0x0002B31C File Offset: 0x0002951C
		// (set) Token: 0x06000916 RID: 2326 RVA: 0x0002B33A File Offset: 0x0002953A
		public unsafe static Color32 s_DefaultColor
		{
			get
			{
				Color32 color;
				IL2CPP.il2cpp_field_static_get_value(TMP_MeshInfo.NativeFieldInfoPtr_s_DefaultColor, (void*)(&color));
				return color;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_MeshInfo.NativeFieldInfoPtr_s_DefaultColor, (void*)(&value));
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000917 RID: 2327 RVA: 0x0002B34C File Offset: 0x0002954C
		// (set) Token: 0x06000918 RID: 2328 RVA: 0x0002B36A File Offset: 0x0002956A
		public unsafe static Vector3 s_DefaultNormal
		{
			get
			{
				Vector3 vector;
				IL2CPP.il2cpp_field_static_get_value(TMP_MeshInfo.NativeFieldInfoPtr_s_DefaultNormal, (void*)(&vector));
				return vector;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_MeshInfo.NativeFieldInfoPtr_s_DefaultNormal, (void*)(&value));
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000919 RID: 2329 RVA: 0x0002B37C File Offset: 0x0002957C
		// (set) Token: 0x0600091A RID: 2330 RVA: 0x0002B39A File Offset: 0x0002959A
		public unsafe static Vector4 s_DefaultTangent
		{
			get
			{
				Vector4 vector;
				IL2CPP.il2cpp_field_static_get_value(TMP_MeshInfo.NativeFieldInfoPtr_s_DefaultTangent, (void*)(&vector));
				return vector;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_MeshInfo.NativeFieldInfoPtr_s_DefaultTangent, (void*)(&value));
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x0600091B RID: 2331 RVA: 0x0002B3AC File Offset: 0x000295AC
		// (set) Token: 0x0600091C RID: 2332 RVA: 0x0002B3CA File Offset: 0x000295CA
		public unsafe static Bounds s_DefaultBounds
		{
			get
			{
				Bounds bounds;
				IL2CPP.il2cpp_field_static_get_value(TMP_MeshInfo.NativeFieldInfoPtr_s_DefaultBounds, (void*)(&bounds));
				return bounds;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_MeshInfo.NativeFieldInfoPtr_s_DefaultBounds, (void*)(&value));
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x0600091D RID: 2333 RVA: 0x0002B3DC File Offset: 0x000295DC
		// (set) Token: 0x0600091E RID: 2334 RVA: 0x0002B410 File Offset: 0x00029610
		public unsafe Mesh mesh
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MeshInfo.NativeFieldInfoPtr_mesh);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MeshInfo.NativeFieldInfoPtr_mesh), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x0600091F RID: 2335 RVA: 0x0002B438 File Offset: 0x00029638
		// (set) Token: 0x06000920 RID: 2336 RVA: 0x0002B460 File Offset: 0x00029660
		public unsafe int vertexCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MeshInfo.NativeFieldInfoPtr_vertexCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MeshInfo.NativeFieldInfoPtr_vertexCount)) = value;
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000921 RID: 2337 RVA: 0x0002B484 File Offset: 0x00029684
		// (set) Token: 0x06000922 RID: 2338 RVA: 0x0002B4B8 File Offset: 0x000296B8
		public unsafe Il2CppStructArray<Vector3> vertices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MeshInfo.NativeFieldInfoPtr_vertices);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MeshInfo.NativeFieldInfoPtr_vertices), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000923 RID: 2339 RVA: 0x0002B4E0 File Offset: 0x000296E0
		// (set) Token: 0x06000924 RID: 2340 RVA: 0x0002B514 File Offset: 0x00029714
		public unsafe Il2CppStructArray<Vector3> normals
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MeshInfo.NativeFieldInfoPtr_normals);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MeshInfo.NativeFieldInfoPtr_normals), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000925 RID: 2341 RVA: 0x0002B53C File Offset: 0x0002973C
		// (set) Token: 0x06000926 RID: 2342 RVA: 0x0002B570 File Offset: 0x00029770
		public unsafe Il2CppStructArray<Vector4> tangents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MeshInfo.NativeFieldInfoPtr_tangents);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector4>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MeshInfo.NativeFieldInfoPtr_tangents), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000927 RID: 2343 RVA: 0x0002B598 File Offset: 0x00029798
		// (set) Token: 0x06000928 RID: 2344 RVA: 0x0002B5CC File Offset: 0x000297CC
		public unsafe Il2CppStructArray<Vector2> uvs0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MeshInfo.NativeFieldInfoPtr_uvs0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MeshInfo.NativeFieldInfoPtr_uvs0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000929 RID: 2345 RVA: 0x0002B5F4 File Offset: 0x000297F4
		// (set) Token: 0x0600092A RID: 2346 RVA: 0x0002B628 File Offset: 0x00029828
		public unsafe Il2CppStructArray<Vector2> uvs2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MeshInfo.NativeFieldInfoPtr_uvs2);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MeshInfo.NativeFieldInfoPtr_uvs2), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x0600092B RID: 2347 RVA: 0x0002B650 File Offset: 0x00029850
		// (set) Token: 0x0600092C RID: 2348 RVA: 0x0002B684 File Offset: 0x00029884
		public unsafe Il2CppStructArray<Color32> colors32
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MeshInfo.NativeFieldInfoPtr_colors32);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Color32>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MeshInfo.NativeFieldInfoPtr_colors32), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x0600092D RID: 2349 RVA: 0x0002B6AC File Offset: 0x000298AC
		// (set) Token: 0x0600092E RID: 2350 RVA: 0x0002B6E0 File Offset: 0x000298E0
		public unsafe Il2CppStructArray<int> triangles
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MeshInfo.NativeFieldInfoPtr_triangles);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MeshInfo.NativeFieldInfoPtr_triangles), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x0600092F RID: 2351 RVA: 0x0002B708 File Offset: 0x00029908
		// (set) Token: 0x06000930 RID: 2352 RVA: 0x0002B73C File Offset: 0x0002993C
		public unsafe Material material
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MeshInfo.NativeFieldInfoPtr_material);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MeshInfo.NativeFieldInfoPtr_material), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040006D0 RID: 1744
		private static readonly IntPtr NativeFieldInfoPtr_s_DefaultColor;

		// Token: 0x040006D1 RID: 1745
		private static readonly IntPtr NativeFieldInfoPtr_s_DefaultNormal;

		// Token: 0x040006D2 RID: 1746
		private static readonly IntPtr NativeFieldInfoPtr_s_DefaultTangent;

		// Token: 0x040006D3 RID: 1747
		private static readonly IntPtr NativeFieldInfoPtr_s_DefaultBounds;

		// Token: 0x040006D4 RID: 1748
		private static readonly IntPtr NativeFieldInfoPtr_mesh;

		// Token: 0x040006D5 RID: 1749
		private static readonly IntPtr NativeFieldInfoPtr_vertexCount;

		// Token: 0x040006D6 RID: 1750
		private static readonly IntPtr NativeFieldInfoPtr_vertices;

		// Token: 0x040006D7 RID: 1751
		private static readonly IntPtr NativeFieldInfoPtr_normals;

		// Token: 0x040006D8 RID: 1752
		private static readonly IntPtr NativeFieldInfoPtr_tangents;

		// Token: 0x040006D9 RID: 1753
		private static readonly IntPtr NativeFieldInfoPtr_uvs0;

		// Token: 0x040006DA RID: 1754
		private static readonly IntPtr NativeFieldInfoPtr_uvs2;

		// Token: 0x040006DB RID: 1755
		private static readonly IntPtr NativeFieldInfoPtr_colors32;

		// Token: 0x040006DC RID: 1756
		private static readonly IntPtr NativeFieldInfoPtr_triangles;

		// Token: 0x040006DD RID: 1757
		private static readonly IntPtr NativeFieldInfoPtr_material;

		// Token: 0x040006DE RID: 1758
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Mesh_Int32_0;

		// Token: 0x040006DF RID: 1759
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Mesh_Int32_Boolean_0;

		// Token: 0x040006E0 RID: 1760
		private static readonly IntPtr NativeMethodInfoPtr_ResizeMeshInfo_Public_Void_Int32_0;

		// Token: 0x040006E1 RID: 1761
		private static readonly IntPtr NativeMethodInfoPtr_ResizeMeshInfo_Public_Void_Int32_Boolean_0;

		// Token: 0x040006E2 RID: 1762
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x040006E3 RID: 1763
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_Boolean_0;

		// Token: 0x040006E4 RID: 1764
		private static readonly IntPtr NativeMethodInfoPtr_ClearUnusedVertices_Public_Void_0;

		// Token: 0x040006E5 RID: 1765
		private static readonly IntPtr NativeMethodInfoPtr_ClearUnusedVertices_Public_Void_Int32_0;

		// Token: 0x040006E6 RID: 1766
		private static readonly IntPtr NativeMethodInfoPtr_ClearUnusedVertices_Public_Void_Int32_Boolean_0;

		// Token: 0x040006E7 RID: 1767
		private static readonly IntPtr NativeMethodInfoPtr_SortGeometry_Public_Void_VertexSortingOrder_0;

		// Token: 0x040006E8 RID: 1768
		private static readonly IntPtr NativeMethodInfoPtr_SortGeometry_Public_Void_IList_1_Int32_0;

		// Token: 0x040006E9 RID: 1769
		private static readonly IntPtr NativeMethodInfoPtr_SwapVertexData_Public_Void_Int32_Int32_0;
	}
}
