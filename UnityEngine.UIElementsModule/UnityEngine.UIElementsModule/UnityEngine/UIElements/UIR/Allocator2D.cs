using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x020002F8 RID: 760
	public class Allocator2D : Object
	{
		// Token: 0x060027BE RID: 10174 RVA: 0x000BB220 File Offset: 0x000B9420
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 665087, RefRangeEnd = 665088, XrefRangeStart = 665035, XrefRangeEnd = 665087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Allocator2D(Vector2Int minSize, Vector2Int maxSize, int rowHeightBias)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Allocator2D>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref minSize;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxSize;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rowHeightBias;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Allocator2D.NativeMethodInfoPtr__ctor_Public_Void_Vector2Int_Vector2Int_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060027BF RID: 10175 RVA: 0x000BB2A4 File Offset: 0x000B94A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 665138, RefRangeEnd = 665139, XrefRangeStart = 665088, XrefRangeEnd = 665138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryAllocate(int width, int height, out Allocator2D.Alloc2D alloc2D)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Allocator2D.NativeMethodInfoPtr_TryAllocate_Public_Boolean_Int32_Int32_byref_Alloc2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			alloc2D = ((intPtr4 == 0) ? null : new Allocator2D.Alloc2D(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060027C0 RID: 10176 RVA: 0x000BB348 File Offset: 0x000B9548
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 665158, RefRangeEnd = 665159, XrefRangeStart = 665139, XrefRangeEnd = 665158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Free(Allocator2D.Alloc2D alloc2D)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(alloc2D));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Allocator2D.NativeMethodInfoPtr_Free_Public_Void_Alloc2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060027C1 RID: 10177 RVA: 0x000BB3A8 File Offset: 0x000B95A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 665180, RefRangeEnd = 665181, XrefRangeStart = 665159, XrefRangeEnd = 665180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildAreas(List<Allocator2D.Area> areas, Vector2Int minSize, Vector2Int maxSize)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(areas);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minSize;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Allocator2D.NativeMethodInfoPtr_BuildAreas_Private_Static_Void_List_1_Area_Vector2Int_Vector2Int_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060027C2 RID: 10178 RVA: 0x000BB418 File Offset: 0x000B9618
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 665181, XrefRangeEnd = 665192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2Int ComputeMaxAllocSize(List<Allocator2D.Area> areas, int rowHeightBias)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(areas);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rowHeightBias;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Allocator2D.NativeMethodInfoPtr_ComputeMaxAllocSize_Private_Static_Vector2Int_List_1_Area_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060027C3 RID: 10179 RVA: 0x000BB484 File Offset: 0x000B9684
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 665192, XrefRangeEnd = 665199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<Allocator2D.Row> BuildRowArray(int maxRowHeight, int rowHeightBias)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref maxRowHeight;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rowHeightBias;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Allocator2D.NativeMethodInfoPtr_BuildRowArray_Private_Static_Il2CppReferenceArray_1_Row_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Allocator2D.Row>>(intPtr3) : null;
		}

		// Token: 0x060027C4 RID: 10180 RVA: 0x000BB4F0 File Offset: 0x000B96F0
		// Note: this type is marked as 'beforefieldinit'.
		static Allocator2D()
		{
			Il2CppClassPointerStore<Allocator2D>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR", "Allocator2D");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Allocator2D>.NativeClassPtr);
			Allocator2D.NativeFieldInfoPtr_m_MinSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Allocator2D>.NativeClassPtr, "m_MinSize");
			Allocator2D.NativeFieldInfoPtr_m_MaxSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Allocator2D>.NativeClassPtr, "m_MaxSize");
			Allocator2D.NativeFieldInfoPtr_m_MaxAllocSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Allocator2D>.NativeClassPtr, "m_MaxAllocSize");
			Allocator2D.NativeFieldInfoPtr_m_RowHeightBias = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Allocator2D>.NativeClassPtr, "m_RowHeightBias");
			Allocator2D.NativeFieldInfoPtr_m_Rows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Allocator2D>.NativeClassPtr, "m_Rows");
			Allocator2D.NativeFieldInfoPtr_m_Areas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Allocator2D>.NativeClassPtr, "m_Areas");
			Allocator2D.NativeMethodInfoPtr__ctor_Public_Void_Vector2Int_Vector2Int_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Allocator2D>.NativeClassPtr, 100667931);
			Allocator2D.NativeMethodInfoPtr_TryAllocate_Public_Boolean_Int32_Int32_byref_Alloc2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Allocator2D>.NativeClassPtr, 100667932);
			Allocator2D.NativeMethodInfoPtr_Free_Public_Void_Alloc2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Allocator2D>.NativeClassPtr, 100667933);
			Allocator2D.NativeMethodInfoPtr_BuildAreas_Private_Static_Void_List_1_Area_Vector2Int_Vector2Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Allocator2D>.NativeClassPtr, 100667934);
			Allocator2D.NativeMethodInfoPtr_ComputeMaxAllocSize_Private_Static_Vector2Int_List_1_Area_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Allocator2D>.NativeClassPtr, 100667935);
			Allocator2D.NativeMethodInfoPtr_BuildRowArray_Private_Static_Il2CppReferenceArray_1_Row_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Allocator2D>.NativeClassPtr, 100667936);
		}

		// Token: 0x060027C5 RID: 10181 RVA: 0x000022B4 File Offset: 0x000004B4
		public Allocator2D(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C5B RID: 3163
		// (get) Token: 0x060027C6 RID: 10182 RVA: 0x000BB610 File Offset: 0x000B9810
		// (set) Token: 0x060027C7 RID: 10183 RVA: 0x000BB638 File Offset: 0x000B9838
		public unsafe Vector2Int m_MinSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Allocator2D.NativeFieldInfoPtr_m_MinSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Allocator2D.NativeFieldInfoPtr_m_MinSize)) = value;
			}
		}

		// Token: 0x17000C5C RID: 3164
		// (get) Token: 0x060027C8 RID: 10184 RVA: 0x000BB65C File Offset: 0x000B985C
		// (set) Token: 0x060027C9 RID: 10185 RVA: 0x000BB684 File Offset: 0x000B9884
		public unsafe Vector2Int m_MaxSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Allocator2D.NativeFieldInfoPtr_m_MaxSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Allocator2D.NativeFieldInfoPtr_m_MaxSize)) = value;
			}
		}

		// Token: 0x17000C5D RID: 3165
		// (get) Token: 0x060027CA RID: 10186 RVA: 0x000BB6A8 File Offset: 0x000B98A8
		// (set) Token: 0x060027CB RID: 10187 RVA: 0x000BB6D0 File Offset: 0x000B98D0
		public unsafe Vector2Int m_MaxAllocSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Allocator2D.NativeFieldInfoPtr_m_MaxAllocSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Allocator2D.NativeFieldInfoPtr_m_MaxAllocSize)) = value;
			}
		}

		// Token: 0x17000C5E RID: 3166
		// (get) Token: 0x060027CC RID: 10188 RVA: 0x000BB6F4 File Offset: 0x000B98F4
		// (set) Token: 0x060027CD RID: 10189 RVA: 0x000BB71C File Offset: 0x000B991C
		public unsafe int m_RowHeightBias
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Allocator2D.NativeFieldInfoPtr_m_RowHeightBias);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Allocator2D.NativeFieldInfoPtr_m_RowHeightBias)) = value;
			}
		}

		// Token: 0x17000C5F RID: 3167
		// (get) Token: 0x060027CE RID: 10190 RVA: 0x000BB740 File Offset: 0x000B9940
		// (set) Token: 0x060027CF RID: 10191 RVA: 0x000BB774 File Offset: 0x000B9974
		public unsafe Il2CppReferenceArray<Allocator2D.Row> m_Rows
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Allocator2D.NativeFieldInfoPtr_m_Rows);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Allocator2D.Row>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Allocator2D.NativeFieldInfoPtr_m_Rows), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C60 RID: 3168
		// (get) Token: 0x060027D0 RID: 10192 RVA: 0x000BB79C File Offset: 0x000B999C
		// (set) Token: 0x060027D1 RID: 10193 RVA: 0x000BB7D0 File Offset: 0x000B99D0
		public unsafe List<Allocator2D.Area> m_Areas
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Allocator2D.NativeFieldInfoPtr_m_Areas);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Allocator2D.Area>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Allocator2D.NativeFieldInfoPtr_m_Areas), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C61 RID: 3169
		// (get) Token: 0x060027D2 RID: 10194 RVA: 0x000BB7F5 File Offset: 0x000B99F5
		public Vector2Int minSize
		{
			get
			{
				return this.m_MinSize;
			}
		}

		// Token: 0x17000C62 RID: 3170
		// (get) Token: 0x060027D3 RID: 10195 RVA: 0x000BB7FD File Offset: 0x000B99FD
		public Vector2Int maxSize
		{
			get
			{
				return this.m_MaxSize;
			}
		}

		// Token: 0x17000C63 RID: 3171
		// (get) Token: 0x060027D4 RID: 10196 RVA: 0x000BB805 File Offset: 0x000B9A05
		public Vector2Int maxAllocSize
		{
			get
			{
				return this.m_MaxAllocSize;
			}
		}

		// Token: 0x04001BAF RID: 7087
		private static readonly IntPtr NativeFieldInfoPtr_m_MinSize;

		// Token: 0x04001BB0 RID: 7088
		private static readonly IntPtr NativeFieldInfoPtr_m_MaxSize;

		// Token: 0x04001BB1 RID: 7089
		private static readonly IntPtr NativeFieldInfoPtr_m_MaxAllocSize;

		// Token: 0x04001BB2 RID: 7090
		private static readonly IntPtr NativeFieldInfoPtr_m_RowHeightBias;

		// Token: 0x04001BB3 RID: 7091
		private static readonly IntPtr NativeFieldInfoPtr_m_Rows;

		// Token: 0x04001BB4 RID: 7092
		private static readonly IntPtr NativeFieldInfoPtr_m_Areas;

		// Token: 0x04001BB5 RID: 7093
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Vector2Int_Vector2Int_Int32_0;

		// Token: 0x04001BB6 RID: 7094
		private static readonly IntPtr NativeMethodInfoPtr_TryAllocate_Public_Boolean_Int32_Int32_byref_Alloc2D_0;

		// Token: 0x04001BB7 RID: 7095
		private static readonly IntPtr NativeMethodInfoPtr_Free_Public_Void_Alloc2D_0;

		// Token: 0x04001BB8 RID: 7096
		private static readonly IntPtr NativeMethodInfoPtr_BuildAreas_Private_Static_Void_List_1_Area_Vector2Int_Vector2Int_0;

		// Token: 0x04001BB9 RID: 7097
		private static readonly IntPtr NativeMethodInfoPtr_ComputeMaxAllocSize_Private_Static_Vector2Int_List_1_Area_Int32_0;

		// Token: 0x04001BBA RID: 7098
		private static readonly IntPtr NativeMethodInfoPtr_BuildRowArray_Private_Static_Il2CppReferenceArray_1_Row_Int32_Int32_0;

		// Token: 0x020002F9 RID: 761
		public class Area : Object
		{
			// Token: 0x060027D5 RID: 10197 RVA: 0x000BB810 File Offset: 0x000B9A10
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 664974, RefRangeEnd = 664977, XrefRangeStart = 664967, XrefRangeEnd = 664974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Area(RectInt rect)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Allocator2D.Area>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref rect;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Allocator2D.Area.NativeMethodInfoPtr__ctor_Public_Void_RectInt_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060027D6 RID: 10198 RVA: 0x000BB870 File Offset: 0x000B9A70
			// Note: this type is marked as 'beforefieldinit'.
			static Area()
			{
				Il2CppClassPointerStore<Allocator2D.Area>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Allocator2D>.NativeClassPtr, "Area");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Allocator2D.Area>.NativeClassPtr);
				Allocator2D.Area.NativeFieldInfoPtr_rect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Allocator2D.Area>.NativeClassPtr, "rect");
				Allocator2D.Area.NativeFieldInfoPtr_allocator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Allocator2D.Area>.NativeClassPtr, "allocator");
				Allocator2D.Area.NativeMethodInfoPtr__ctor_Public_Void_RectInt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Allocator2D.Area>.NativeClassPtr, 100667937);
			}

			// Token: 0x060027D7 RID: 10199 RVA: 0x000022B4 File Offset: 0x000004B4
			public Area(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000C64 RID: 3172
			// (get) Token: 0x060027D8 RID: 10200 RVA: 0x000BB8D8 File Offset: 0x000B9AD8
			// (set) Token: 0x060027D9 RID: 10201 RVA: 0x000BB900 File Offset: 0x000B9B00
			public unsafe RectInt rect
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Allocator2D.Area.NativeFieldInfoPtr_rect);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Allocator2D.Area.NativeFieldInfoPtr_rect)) = value;
				}
			}

			// Token: 0x17000C65 RID: 3173
			// (get) Token: 0x060027DA RID: 10202 RVA: 0x000BB924 File Offset: 0x000B9B24
			// (set) Token: 0x060027DB RID: 10203 RVA: 0x000BB958 File Offset: 0x000B9B58
			public unsafe BestFitAllocator allocator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Allocator2D.Area.NativeFieldInfoPtr_allocator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BestFitAllocator>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Allocator2D.Area.NativeFieldInfoPtr_allocator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001BBB RID: 7099
			private static readonly IntPtr NativeFieldInfoPtr_rect;

			// Token: 0x04001BBC RID: 7100
			private static readonly IntPtr NativeFieldInfoPtr_allocator;

			// Token: 0x04001BBD RID: 7101
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RectInt_0;
		}

		// Token: 0x020002FA RID: 762
		public class Row : LinkedPoolItem<Allocator2D.Row>
		{
			// Token: 0x060027DC RID: 10204 RVA: 0x000BB980 File Offset: 0x000B9B80
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 664977, XrefRangeEnd = 664983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static Allocator2D.Row Create()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Allocator2D.Row.NativeMethodInfoPtr_Create_Private_Static_Row_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Allocator2D.Row>(intPtr3) : null;
			}

			// Token: 0x060027DD RID: 10205 RVA: 0x000BB9C8 File Offset: 0x000B9BC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 664983, XrefRangeEnd = 665010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void Reset(Allocator2D.Row row)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Allocator2D.Row.NativeMethodInfoPtr_Reset_Private_Static_Void_Row_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060027DE RID: 10206 RVA: 0x000BBA14 File Offset: 0x000B9C14
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 665010, XrefRangeEnd = 665028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Row()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Allocator2D.Row>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Allocator2D.Row.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060027DF RID: 10207 RVA: 0x000BBA60 File Offset: 0x000B9C60
			// Note: this type is marked as 'beforefieldinit'.
			static Row()
			{
				Il2CppClassPointerStore<Allocator2D.Row>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Allocator2D>.NativeClassPtr, "Row");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Allocator2D.Row>.NativeClassPtr);
				Allocator2D.Row.NativeFieldInfoPtr_rect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Allocator2D.Row>.NativeClassPtr, "rect");
				Allocator2D.Row.NativeFieldInfoPtr_area = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Allocator2D.Row>.NativeClassPtr, "area");
				Allocator2D.Row.NativeFieldInfoPtr_allocator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Allocator2D.Row>.NativeClassPtr, "allocator");
				Allocator2D.Row.NativeFieldInfoPtr_alloc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Allocator2D.Row>.NativeClassPtr, "alloc");
				Allocator2D.Row.NativeFieldInfoPtr_next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Allocator2D.Row>.NativeClassPtr, "next");
				Allocator2D.Row.NativeFieldInfoPtr_pool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Allocator2D.Row>.NativeClassPtr, "pool");
				Allocator2D.Row.NativeMethodInfoPtr_Create_Private_Static_Row_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Allocator2D.Row>.NativeClassPtr, 100667938);
				Allocator2D.Row.NativeMethodInfoPtr_Reset_Private_Static_Void_Row_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Allocator2D.Row>.NativeClassPtr, 100667939);
				Allocator2D.Row.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Allocator2D.Row>.NativeClassPtr, 100667940);
			}

			// Token: 0x060027E0 RID: 10208 RVA: 0x000BBB3F File Offset: 0x000B9D3F
			public Row(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000C66 RID: 3174
			// (get) Token: 0x060027E1 RID: 10209 RVA: 0x000BBB48 File Offset: 0x000B9D48
			// (set) Token: 0x060027E2 RID: 10210 RVA: 0x000BBB70 File Offset: 0x000B9D70
			public unsafe RectInt rect
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Allocator2D.Row.NativeFieldInfoPtr_rect);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Allocator2D.Row.NativeFieldInfoPtr_rect)) = value;
				}
			}

			// Token: 0x17000C67 RID: 3175
			// (get) Token: 0x060027E3 RID: 10211 RVA: 0x000BBB94 File Offset: 0x000B9D94
			// (set) Token: 0x060027E4 RID: 10212 RVA: 0x000BBBC8 File Offset: 0x000B9DC8
			public unsafe Allocator2D.Area area
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Allocator2D.Row.NativeFieldInfoPtr_area);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Allocator2D.Area>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Allocator2D.Row.NativeFieldInfoPtr_area), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000C68 RID: 3176
			// (get) Token: 0x060027E5 RID: 10213 RVA: 0x000BBBF0 File Offset: 0x000B9DF0
			// (set) Token: 0x060027E6 RID: 10214 RVA: 0x000BBC24 File Offset: 0x000B9E24
			public unsafe BestFitAllocator allocator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Allocator2D.Row.NativeFieldInfoPtr_allocator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BestFitAllocator>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Allocator2D.Row.NativeFieldInfoPtr_allocator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000C69 RID: 3177
			// (get) Token: 0x060027E7 RID: 10215 RVA: 0x000BBC4C File Offset: 0x000B9E4C
			// (set) Token: 0x060027E8 RID: 10216 RVA: 0x000BBC7E File Offset: 0x000B9E7E
			public Alloc alloc
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Allocator2D.Row.NativeFieldInfoPtr_alloc);
					return new Alloc(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Alloc>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Allocator2D.Row.NativeFieldInfoPtr_alloc), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Alloc>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000C6A RID: 3178
			// (get) Token: 0x060027E9 RID: 10217 RVA: 0x000BBCB4 File Offset: 0x000B9EB4
			// (set) Token: 0x060027EA RID: 10218 RVA: 0x000BBCE8 File Offset: 0x000B9EE8
			public unsafe Allocator2D.Row next
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Allocator2D.Row.NativeFieldInfoPtr_next);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Allocator2D.Row>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Allocator2D.Row.NativeFieldInfoPtr_next), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000C6B RID: 3179
			// (get) Token: 0x060027EB RID: 10219 RVA: 0x000BBD10 File Offset: 0x000B9F10
			// (set) Token: 0x060027EC RID: 10220 RVA: 0x000BBD3B File Offset: 0x000B9F3B
			public unsafe static LinkedPool<Allocator2D.Row> pool
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Allocator2D.Row.NativeFieldInfoPtr_pool, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<LinkedPool<Allocator2D.Row>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Allocator2D.Row.NativeFieldInfoPtr_pool, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001BBE RID: 7102
			private static readonly IntPtr NativeFieldInfoPtr_rect;

			// Token: 0x04001BBF RID: 7103
			private static readonly IntPtr NativeFieldInfoPtr_area;

			// Token: 0x04001BC0 RID: 7104
			private static readonly IntPtr NativeFieldInfoPtr_allocator;

			// Token: 0x04001BC1 RID: 7105
			private static readonly IntPtr NativeFieldInfoPtr_alloc;

			// Token: 0x04001BC2 RID: 7106
			private static readonly IntPtr NativeFieldInfoPtr_next;

			// Token: 0x04001BC3 RID: 7107
			private static readonly IntPtr NativeFieldInfoPtr_pool;

			// Token: 0x04001BC4 RID: 7108
			private static readonly IntPtr NativeMethodInfoPtr_Create_Private_Static_Row_0;

			// Token: 0x04001BC5 RID: 7109
			private static readonly IntPtr NativeMethodInfoPtr_Reset_Private_Static_Void_Row_0;

			// Token: 0x04001BC6 RID: 7110
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020002FB RID: 763
		public sealed class Alloc2D : ValueType
		{
			// Token: 0x060027ED RID: 10221 RVA: 0x000BBD50 File Offset: 0x000B9F50
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 665033, RefRangeEnd = 665035, XrefRangeStart = 665028, XrefRangeEnd = 665033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Alloc2D(Allocator2D.Row row, Alloc alloc, int width, int height)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Allocator2D.Alloc2D>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(alloc));
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Allocator2D.Alloc2D.NativeMethodInfoPtr__ctor_Public_Void_Row_Alloc_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060027EE RID: 10222 RVA: 0x000BBDFC File Offset: 0x000B9FFC
			// Note: this type is marked as 'beforefieldinit'.
			static Alloc2D()
			{
				Il2CppClassPointerStore<Allocator2D.Alloc2D>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Allocator2D>.NativeClassPtr, "Alloc2D");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Allocator2D.Alloc2D>.NativeClassPtr);
				Allocator2D.Alloc2D.NativeFieldInfoPtr_rect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Allocator2D.Alloc2D>.NativeClassPtr, "rect");
				Allocator2D.Alloc2D.NativeFieldInfoPtr_row = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Allocator2D.Alloc2D>.NativeClassPtr, "row");
				Allocator2D.Alloc2D.NativeFieldInfoPtr_alloc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Allocator2D.Alloc2D>.NativeClassPtr, "alloc");
				Allocator2D.Alloc2D.NativeMethodInfoPtr__ctor_Public_Void_Row_Alloc_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Allocator2D.Alloc2D>.NativeClassPtr, 100667942);
			}

			// Token: 0x060027EF RID: 10223 RVA: 0x0000679C File Offset: 0x0000499C
			public Alloc2D(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060027F0 RID: 10224 RVA: 0x000BBE77 File Offset: 0x000BA077
			public Alloc2D()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Allocator2D.Alloc2D>.NativeClassPtr))
			{
			}

			// Token: 0x17000C6C RID: 3180
			// (get) Token: 0x060027F1 RID: 10225 RVA: 0x000BBE8C File Offset: 0x000BA08C
			// (set) Token: 0x060027F2 RID: 10226 RVA: 0x000BBEB4 File Offset: 0x000BA0B4
			public unsafe RectInt rect
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Allocator2D.Alloc2D.NativeFieldInfoPtr_rect);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Allocator2D.Alloc2D.NativeFieldInfoPtr_rect)) = value;
				}
			}

			// Token: 0x17000C6D RID: 3181
			// (get) Token: 0x060027F3 RID: 10227 RVA: 0x000BBED8 File Offset: 0x000BA0D8
			// (set) Token: 0x060027F4 RID: 10228 RVA: 0x000BBF0C File Offset: 0x000BA10C
			public unsafe Allocator2D.Row row
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Allocator2D.Alloc2D.NativeFieldInfoPtr_row);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Allocator2D.Row>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Allocator2D.Alloc2D.NativeFieldInfoPtr_row), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000C6E RID: 3182
			// (get) Token: 0x060027F5 RID: 10229 RVA: 0x000BBF34 File Offset: 0x000BA134
			// (set) Token: 0x060027F6 RID: 10230 RVA: 0x000BBF66 File Offset: 0x000BA166
			public Alloc alloc
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Allocator2D.Alloc2D.NativeFieldInfoPtr_alloc);
					return new Alloc(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Alloc>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Allocator2D.Alloc2D.NativeFieldInfoPtr_alloc), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Alloc>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04001BC7 RID: 7111
			private static readonly IntPtr NativeFieldInfoPtr_rect;

			// Token: 0x04001BC8 RID: 7112
			private static readonly IntPtr NativeFieldInfoPtr_row;

			// Token: 0x04001BC9 RID: 7113
			private static readonly IntPtr NativeFieldInfoPtr_alloc;

			// Token: 0x04001BCA RID: 7114
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Row_Alloc_Int32_Int32_0;
		}
	}
}
