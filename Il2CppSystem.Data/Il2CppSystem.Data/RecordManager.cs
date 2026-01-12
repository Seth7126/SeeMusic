using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Data
{
	// Token: 0x02000081 RID: 129
	public sealed class RecordManager : Object
	{
		// Token: 0x06000AA6 RID: 2726 RVA: 0x0003F198 File Offset: 0x0003D398
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 696379, RefRangeEnd = 696380, XrefRangeStart = 696365, XrefRangeEnd = 696379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RecordManager(DataTable table)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RecordManager>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RecordManager.NativeMethodInfoPtr__ctor_Internal_Void_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000AA7 RID: 2727 RVA: 0x0003F1FC File Offset: 0x0003D3FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 696396, RefRangeEnd = 696397, XrefRangeStart = 696380, XrefRangeEnd = 696396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GrowRecordCapacity()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RecordManager.NativeMethodInfoPtr_GrowRecordCapacity_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000AA8 RID: 2728 RVA: 0x0003F240 File Offset: 0x0003D440
		public unsafe int LastFreeRecord
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RecordManager.NativeMethodInfoPtr_get_LastFreeRecord_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000AA9 RID: 2729 RVA: 0x0003F290 File Offset: 0x0003D490
		// (set) Token: 0x06000AAA RID: 2730 RVA: 0x0003F2E0 File Offset: 0x0003D4E0
		public unsafe int MinimumCapacity
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RecordManager.NativeMethodInfoPtr_get_MinimumCapacity_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 696397, RefRangeEnd = 696400, XrefRangeStart = 696397, XrefRangeEnd = 696397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RecordManager.NativeMethodInfoPtr_set_MinimumCapacity_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000AAB RID: 2731 RVA: 0x0003F334 File Offset: 0x0003D534
		// (set) Token: 0x06000AAC RID: 2732 RVA: 0x0003F384 File Offset: 0x0003D584
		public unsafe int RecordCapacity
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RecordManager.NativeMethodInfoPtr_get_RecordCapacity_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696400, XrefRangeEnd = 696403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RecordManager.NativeMethodInfoPtr_set_RecordCapacity_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000AAD RID: 2733 RVA: 0x0003F3D8 File Offset: 0x0003D5D8
		[CallerCount(0)]
		public unsafe static int NewCapacity(int capacity)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref capacity;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RecordManager.NativeMethodInfoPtr_NewCapacity_Internal_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x0003F42C File Offset: 0x0003D62C
		[CallerCount(0)]
		public unsafe int NormalizedMinimumCapacity(int capacity)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref capacity;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RecordManager.NativeMethodInfoPtr_NormalizedMinimumCapacity_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x0003F490 File Offset: 0x0003D690
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 696407, RefRangeEnd = 696411, XrefRangeStart = 696403, XrefRangeEnd = 696407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int NewRecordBase()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RecordManager.NativeMethodInfoPtr_NewRecordBase_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x0003F4E0 File Offset: 0x0003D6E0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 696418, RefRangeEnd = 696422, XrefRangeStart = 696411, XrefRangeEnd = 696418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FreeRecord(ref int record)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &record;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RecordManager.NativeMethodInfoPtr_FreeRecord_Internal_Void_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x0003F538 File Offset: 0x0003D738
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 696428, RefRangeEnd = 696429, XrefRangeStart = 696422, XrefRangeEnd = 696428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear(bool clearAll)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref clearAll;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RecordManager.NativeMethodInfoPtr_Clear_Internal_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170002A6 RID: 678
		public unsafe DataRow this[int record]
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 696429, RefRangeEnd = 696437, XrefRangeStart = 696429, XrefRangeEnd = 696429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref record;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RecordManager.NativeMethodInfoPtr_get_Item_Internal_get_DataRow_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRow>(intPtr3) : null;
				}
			}
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 696443, RefRangeEnd = 696453, XrefRangeStart = 696437, XrefRangeEnd = 696443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref record;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RecordManager.NativeMethodInfoPtr_set_Item_Internal_set_Void_Int32_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x0003F660 File Offset: 0x0003D860
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 696454, RefRangeEnd = 696456, XrefRangeStart = 696453, XrefRangeEnd = 696454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ImportRecord(DataTable src, int record)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(src);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref record;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RecordManager.NativeMethodInfoPtr_ImportRecord_Internal_Int32_DataTable_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x0003F6DC File Offset: 0x0003D8DC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 696472, RefRangeEnd = 696480, XrefRangeStart = 696456, XrefRangeEnd = 696472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CopyRecord(DataTable src, int record, int copy)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(src);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref record;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref copy;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RecordManager.NativeMethodInfoPtr_CopyRecord_Internal_Int32_DataTable_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x0003F76C File Offset: 0x0003D96C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 696481, RefRangeEnd = 696482, XrefRangeStart = 696480, XrefRangeEnd = 696481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetRowCache(Il2CppReferenceArray<DataRow> newRows)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(newRows);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RecordManager.NativeMethodInfoPtr_SetRowCache_Internal_Void_Il2CppReferenceArray_1_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x0003F7C8 File Offset: 0x0003D9C8
		// Note: this type is marked as 'beforefieldinit'.
		static RecordManager()
		{
			Il2CppClassPointerStore<RecordManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "RecordManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RecordManager>.NativeClassPtr);
			RecordManager.NativeFieldInfoPtr__table = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RecordManager>.NativeClassPtr, "_table");
			RecordManager.NativeFieldInfoPtr__lastFreeRecord = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RecordManager>.NativeClassPtr, "_lastFreeRecord");
			RecordManager.NativeFieldInfoPtr__minimumCapacity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RecordManager>.NativeClassPtr, "_minimumCapacity");
			RecordManager.NativeFieldInfoPtr__recordCapacity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RecordManager>.NativeClassPtr, "_recordCapacity");
			RecordManager.NativeFieldInfoPtr__freeRecordList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RecordManager>.NativeClassPtr, "_freeRecordList");
			RecordManager.NativeFieldInfoPtr__rows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RecordManager>.NativeClassPtr, "_rows");
			RecordManager.NativeMethodInfoPtr__ctor_Internal_Void_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RecordManager>.NativeClassPtr, 100664958);
			RecordManager.NativeMethodInfoPtr_GrowRecordCapacity_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RecordManager>.NativeClassPtr, 100664959);
			RecordManager.NativeMethodInfoPtr_get_LastFreeRecord_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RecordManager>.NativeClassPtr, 100664960);
			RecordManager.NativeMethodInfoPtr_get_MinimumCapacity_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RecordManager>.NativeClassPtr, 100664961);
			RecordManager.NativeMethodInfoPtr_set_MinimumCapacity_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RecordManager>.NativeClassPtr, 100664962);
			RecordManager.NativeMethodInfoPtr_get_RecordCapacity_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RecordManager>.NativeClassPtr, 100664963);
			RecordManager.NativeMethodInfoPtr_set_RecordCapacity_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RecordManager>.NativeClassPtr, 100664964);
			RecordManager.NativeMethodInfoPtr_NewCapacity_Internal_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RecordManager>.NativeClassPtr, 100664965);
			RecordManager.NativeMethodInfoPtr_NormalizedMinimumCapacity_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RecordManager>.NativeClassPtr, 100664966);
			RecordManager.NativeMethodInfoPtr_NewRecordBase_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RecordManager>.NativeClassPtr, 100664967);
			RecordManager.NativeMethodInfoPtr_FreeRecord_Internal_Void_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RecordManager>.NativeClassPtr, 100664968);
			RecordManager.NativeMethodInfoPtr_Clear_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RecordManager>.NativeClassPtr, 100664969);
			RecordManager.NativeMethodInfoPtr_get_Item_Internal_get_DataRow_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RecordManager>.NativeClassPtr, 100664970);
			RecordManager.NativeMethodInfoPtr_set_Item_Internal_set_Void_Int32_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RecordManager>.NativeClassPtr, 100664971);
			RecordManager.NativeMethodInfoPtr_ImportRecord_Internal_Int32_DataTable_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RecordManager>.NativeClassPtr, 100664972);
			RecordManager.NativeMethodInfoPtr_CopyRecord_Internal_Int32_DataTable_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RecordManager>.NativeClassPtr, 100664973);
			RecordManager.NativeMethodInfoPtr_SetRowCache_Internal_Void_Il2CppReferenceArray_1_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RecordManager>.NativeClassPtr, 100664974);
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x000022B0 File Offset: 0x000004B0
		public RecordManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000AB9 RID: 2745 RVA: 0x0003F9C4 File Offset: 0x0003DBC4
		// (set) Token: 0x06000ABA RID: 2746 RVA: 0x0003F9F8 File Offset: 0x0003DBF8
		public unsafe DataTable _table
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RecordManager.NativeFieldInfoPtr__table);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RecordManager.NativeFieldInfoPtr__table), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000ABB RID: 2747 RVA: 0x0003FA20 File Offset: 0x0003DC20
		// (set) Token: 0x06000ABC RID: 2748 RVA: 0x0003FA48 File Offset: 0x0003DC48
		public unsafe int _lastFreeRecord
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RecordManager.NativeFieldInfoPtr__lastFreeRecord);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RecordManager.NativeFieldInfoPtr__lastFreeRecord)) = value;
			}
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06000ABD RID: 2749 RVA: 0x0003FA6C File Offset: 0x0003DC6C
		// (set) Token: 0x06000ABE RID: 2750 RVA: 0x0003FA94 File Offset: 0x0003DC94
		public unsafe int _minimumCapacity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RecordManager.NativeFieldInfoPtr__minimumCapacity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RecordManager.NativeFieldInfoPtr__minimumCapacity)) = value;
			}
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000ABF RID: 2751 RVA: 0x0003FAB8 File Offset: 0x0003DCB8
		// (set) Token: 0x06000AC0 RID: 2752 RVA: 0x0003FAE0 File Offset: 0x0003DCE0
		public unsafe int _recordCapacity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RecordManager.NativeFieldInfoPtr__recordCapacity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RecordManager.NativeFieldInfoPtr__recordCapacity)) = value;
			}
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000AC1 RID: 2753 RVA: 0x0003FB04 File Offset: 0x0003DD04
		// (set) Token: 0x06000AC2 RID: 2754 RVA: 0x0003FB38 File Offset: 0x0003DD38
		public unsafe List<int> _freeRecordList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RecordManager.NativeFieldInfoPtr__freeRecordList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RecordManager.NativeFieldInfoPtr__freeRecordList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000AC3 RID: 2755 RVA: 0x0003FB60 File Offset: 0x0003DD60
		// (set) Token: 0x06000AC4 RID: 2756 RVA: 0x0003FB94 File Offset: 0x0003DD94
		public unsafe Il2CppReferenceArray<DataRow> _rows
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RecordManager.NativeFieldInfoPtr__rows);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataRow>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RecordManager.NativeFieldInfoPtr__rows), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040008FB RID: 2299
		private static readonly IntPtr NativeFieldInfoPtr__table;

		// Token: 0x040008FC RID: 2300
		private static readonly IntPtr NativeFieldInfoPtr__lastFreeRecord;

		// Token: 0x040008FD RID: 2301
		private static readonly IntPtr NativeFieldInfoPtr__minimumCapacity;

		// Token: 0x040008FE RID: 2302
		private static readonly IntPtr NativeFieldInfoPtr__recordCapacity;

		// Token: 0x040008FF RID: 2303
		private static readonly IntPtr NativeFieldInfoPtr__freeRecordList;

		// Token: 0x04000900 RID: 2304
		private static readonly IntPtr NativeFieldInfoPtr__rows;

		// Token: 0x04000901 RID: 2305
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_DataTable_0;

		// Token: 0x04000902 RID: 2306
		private static readonly IntPtr NativeMethodInfoPtr_GrowRecordCapacity_Private_Void_0;

		// Token: 0x04000903 RID: 2307
		private static readonly IntPtr NativeMethodInfoPtr_get_LastFreeRecord_Internal_get_Int32_0;

		// Token: 0x04000904 RID: 2308
		private static readonly IntPtr NativeMethodInfoPtr_get_MinimumCapacity_Internal_get_Int32_0;

		// Token: 0x04000905 RID: 2309
		private static readonly IntPtr NativeMethodInfoPtr_set_MinimumCapacity_Internal_set_Void_Int32_0;

		// Token: 0x04000906 RID: 2310
		private static readonly IntPtr NativeMethodInfoPtr_get_RecordCapacity_Internal_get_Int32_0;

		// Token: 0x04000907 RID: 2311
		private static readonly IntPtr NativeMethodInfoPtr_set_RecordCapacity_Internal_set_Void_Int32_0;

		// Token: 0x04000908 RID: 2312
		private static readonly IntPtr NativeMethodInfoPtr_NewCapacity_Internal_Static_Int32_Int32_0;

		// Token: 0x04000909 RID: 2313
		private static readonly IntPtr NativeMethodInfoPtr_NormalizedMinimumCapacity_Private_Int32_Int32_0;

		// Token: 0x0400090A RID: 2314
		private static readonly IntPtr NativeMethodInfoPtr_NewRecordBase_Internal_Int32_0;

		// Token: 0x0400090B RID: 2315
		private static readonly IntPtr NativeMethodInfoPtr_FreeRecord_Internal_Void_byref_Int32_0;

		// Token: 0x0400090C RID: 2316
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Internal_Void_Boolean_0;

		// Token: 0x0400090D RID: 2317
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Internal_get_DataRow_Int32_0;

		// Token: 0x0400090E RID: 2318
		private static readonly IntPtr NativeMethodInfoPtr_set_Item_Internal_set_Void_Int32_DataRow_0;

		// Token: 0x0400090F RID: 2319
		private static readonly IntPtr NativeMethodInfoPtr_ImportRecord_Internal_Int32_DataTable_Int32_0;

		// Token: 0x04000910 RID: 2320
		private static readonly IntPtr NativeMethodInfoPtr_CopyRecord_Internal_Int32_DataTable_Int32_Int32_0;

		// Token: 0x04000911 RID: 2321
		private static readonly IntPtr NativeMethodInfoPtr_SetRowCache_Internal_Void_Il2CppReferenceArray_1_DataRow_0;
	}
}
