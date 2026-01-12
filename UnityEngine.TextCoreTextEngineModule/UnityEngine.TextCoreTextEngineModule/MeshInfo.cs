using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x02000017 RID: 23
	public sealed class MeshInfo : ValueType
	{
		// Token: 0x0600019E RID: 414 RVA: 0x00009A2C File Offset: 0x00007C2C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1043331, RefRangeEnd = 1043332, XrefRangeStart = 1043303, XrefRangeEnd = 1043331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MeshInfo(int size)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MeshInfo>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshInfo.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00009A90 File Offset: 0x00007C90
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1043346, RefRangeEnd = 1043350, XrefRangeStart = 1043332, XrefRangeEnd = 1043346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResizeMeshInfo(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshInfo.NativeMethodInfoPtr_ResizeMeshInfo_Internal_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00009AEC File Offset: 0x00007CEC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1043351, RefRangeEnd = 1043353, XrefRangeStart = 1043350, XrefRangeEnd = 1043351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear(bool uploadChanges)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref uploadChanges;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshInfo.NativeMethodInfoPtr_Clear_Internal_Void_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00009B48 File Offset: 0x00007D48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1043354, RefRangeEnd = 1043355, XrefRangeStart = 1043353, XrefRangeEnd = 1043354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearUnusedVertices()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshInfo.NativeMethodInfoPtr_ClearUnusedVertices_Internal_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00009B90 File Offset: 0x00007D90
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1043359, RefRangeEnd = 1043361, XrefRangeStart = 1043355, XrefRangeEnd = 1043359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SortGeometry(VertexSortingOrder order)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref order;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshInfo.NativeMethodInfoPtr_SortGeometry_Internal_Void_VertexSortingOrder_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00009BEC File Offset: 0x00007DEC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1043361, RefRangeEnd = 1043362, XrefRangeStart = 1043361, XrefRangeEnd = 1043361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshInfo.NativeMethodInfoPtr_SwapVertexData_Internal_Void_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00009C58 File Offset: 0x00007E58
		// Note: this type is marked as 'beforefieldinit'.
		static MeshInfo()
		{
			Il2CppClassPointerStore<MeshInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TextCoreTextEngineModule.dll", "UnityEngine.TextCore.Text", "MeshInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MeshInfo>.NativeClassPtr);
			MeshInfo.NativeFieldInfoPtr_k_DefaultColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshInfo>.NativeClassPtr, "k_DefaultColor");
			MeshInfo.NativeFieldInfoPtr_vertexCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshInfo>.NativeClassPtr, "vertexCount");
			MeshInfo.NativeFieldInfoPtr_vertices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshInfo>.NativeClassPtr, "vertices");
			MeshInfo.NativeFieldInfoPtr_uvs0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshInfo>.NativeClassPtr, "uvs0");
			MeshInfo.NativeFieldInfoPtr_uvs2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshInfo>.NativeClassPtr, "uvs2");
			MeshInfo.NativeFieldInfoPtr_colors32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshInfo>.NativeClassPtr, "colors32");
			MeshInfo.NativeFieldInfoPtr_triangles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshInfo>.NativeClassPtr, "triangles");
			MeshInfo.NativeFieldInfoPtr_material = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshInfo>.NativeClassPtr, "material");
			MeshInfo.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshInfo>.NativeClassPtr, 100663458);
			MeshInfo.NativeMethodInfoPtr_ResizeMeshInfo_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshInfo>.NativeClassPtr, 100663459);
			MeshInfo.NativeMethodInfoPtr_Clear_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshInfo>.NativeClassPtr, 100663460);
			MeshInfo.NativeMethodInfoPtr_ClearUnusedVertices_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshInfo>.NativeClassPtr, 100663461);
			MeshInfo.NativeMethodInfoPtr_SortGeometry_Internal_Void_VertexSortingOrder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshInfo>.NativeClassPtr, 100663462);
			MeshInfo.NativeMethodInfoPtr_SwapVertexData_Internal_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshInfo>.NativeClassPtr, 100663463);
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0000248C File Offset: 0x0000068C
		public MeshInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00009DA0 File Offset: 0x00007FA0
		public MeshInfo()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MeshInfo>.NativeClassPtr))
		{
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x00009DB4 File Offset: 0x00007FB4
		// (set) Token: 0x060001A8 RID: 424 RVA: 0x00009DD2 File Offset: 0x00007FD2
		public unsafe static Color32 k_DefaultColor
		{
			get
			{
				Color32 color;
				IL2CPP.il2cpp_field_static_get_value(MeshInfo.NativeFieldInfoPtr_k_DefaultColor, (void*)(&color));
				return color;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MeshInfo.NativeFieldInfoPtr_k_DefaultColor, (void*)(&value));
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x00009DE4 File Offset: 0x00007FE4
		// (set) Token: 0x060001AA RID: 426 RVA: 0x00009E0C File Offset: 0x0000800C
		public unsafe int vertexCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshInfo.NativeFieldInfoPtr_vertexCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshInfo.NativeFieldInfoPtr_vertexCount)) = value;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060001AB RID: 427 RVA: 0x00009E30 File Offset: 0x00008030
		// (set) Token: 0x060001AC RID: 428 RVA: 0x00009E64 File Offset: 0x00008064
		public unsafe Il2CppStructArray<Vector3> vertices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshInfo.NativeFieldInfoPtr_vertices);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshInfo.NativeFieldInfoPtr_vertices), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060001AD RID: 429 RVA: 0x00009E8C File Offset: 0x0000808C
		// (set) Token: 0x060001AE RID: 430 RVA: 0x00009EC0 File Offset: 0x000080C0
		public unsafe Il2CppStructArray<Vector2> uvs0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshInfo.NativeFieldInfoPtr_uvs0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshInfo.NativeFieldInfoPtr_uvs0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060001AF RID: 431 RVA: 0x00009EE8 File Offset: 0x000080E8
		// (set) Token: 0x060001B0 RID: 432 RVA: 0x00009F1C File Offset: 0x0000811C
		public unsafe Il2CppStructArray<Vector2> uvs2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshInfo.NativeFieldInfoPtr_uvs2);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshInfo.NativeFieldInfoPtr_uvs2), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x00009F44 File Offset: 0x00008144
		// (set) Token: 0x060001B2 RID: 434 RVA: 0x00009F78 File Offset: 0x00008178
		public unsafe Il2CppStructArray<Color32> colors32
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshInfo.NativeFieldInfoPtr_colors32);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Color32>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshInfo.NativeFieldInfoPtr_colors32), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x00009FA0 File Offset: 0x000081A0
		// (set) Token: 0x060001B4 RID: 436 RVA: 0x00009FD4 File Offset: 0x000081D4
		public unsafe Il2CppStructArray<int> triangles
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshInfo.NativeFieldInfoPtr_triangles);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshInfo.NativeFieldInfoPtr_triangles), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x00009FFC File Offset: 0x000081FC
		// (set) Token: 0x060001B6 RID: 438 RVA: 0x0000A030 File Offset: 0x00008230
		public unsafe Material material
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshInfo.NativeFieldInfoPtr_material);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshInfo.NativeFieldInfoPtr_material), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0000A058 File Offset: 0x00008258
		public void ClearUnusedVertices(int startIndex)
		{
			int num = this.vertices.Length - startIndex;
			bool flag = num > 0;
			if (flag)
			{
				Array.Clear(this.vertices, startIndex, num);
			}
		}

		// Token: 0x04000147 RID: 327
		private static readonly IntPtr NativeFieldInfoPtr_k_DefaultColor;

		// Token: 0x04000148 RID: 328
		private static readonly IntPtr NativeFieldInfoPtr_vertexCount;

		// Token: 0x04000149 RID: 329
		private static readonly IntPtr NativeFieldInfoPtr_vertices;

		// Token: 0x0400014A RID: 330
		private static readonly IntPtr NativeFieldInfoPtr_uvs0;

		// Token: 0x0400014B RID: 331
		private static readonly IntPtr NativeFieldInfoPtr_uvs2;

		// Token: 0x0400014C RID: 332
		private static readonly IntPtr NativeFieldInfoPtr_colors32;

		// Token: 0x0400014D RID: 333
		private static readonly IntPtr NativeFieldInfoPtr_triangles;

		// Token: 0x0400014E RID: 334
		private static readonly IntPtr NativeFieldInfoPtr_material;

		// Token: 0x0400014F RID: 335
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04000150 RID: 336
		private static readonly IntPtr NativeMethodInfoPtr_ResizeMeshInfo_Internal_Void_Int32_0;

		// Token: 0x04000151 RID: 337
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Internal_Void_Boolean_0;

		// Token: 0x04000152 RID: 338
		private static readonly IntPtr NativeMethodInfoPtr_ClearUnusedVertices_Internal_Void_0;

		// Token: 0x04000153 RID: 339
		private static readonly IntPtr NativeMethodInfoPtr_SortGeometry_Internal_Void_VertexSortingOrder_0;

		// Token: 0x04000154 RID: 340
		private static readonly IntPtr NativeMethodInfoPtr_SwapVertexData_Internal_Void_Int32_Int32_0;
	}
}
