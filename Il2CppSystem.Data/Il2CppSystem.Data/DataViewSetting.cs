using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Data
{
	// Token: 0x02000052 RID: 82
	public class DataViewSetting : Object
	{
		// Token: 0x060007C1 RID: 1985 RVA: 0x0002EE34 File Offset: 0x0002D034
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 692855, XrefRangeEnd = 692861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataViewSetting()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataViewSetting>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataViewSetting.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x060007C2 RID: 1986 RVA: 0x0002EE80 File Offset: 0x0002D080
		public unsafe bool ApplyDefaultSort
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataViewSetting.NativeMethodInfoPtr_get_ApplyDefaultSort_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060007C3 RID: 1987 RVA: 0x0002EED0 File Offset: 0x0002D0D0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 683632, RefRangeEnd = 683634, XrefRangeStart = 683632, XrefRangeEnd = 683634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetDataViewManager(DataViewManager dataViewManager)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dataViewManager);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataViewSetting.NativeMethodInfoPtr_SetDataViewManager_Internal_Void_DataViewManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060007C4 RID: 1988 RVA: 0x0002EF2C File Offset: 0x0002D12C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 692861, XrefRangeEnd = 692862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetDataTable(DataTable table)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataViewSetting.NativeMethodInfoPtr_SetDataTable_Internal_Void_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x060007C5 RID: 1989 RVA: 0x0002EF88 File Offset: 0x0002D188
		public unsafe string RowFilter
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataViewSetting.NativeMethodInfoPtr_get_RowFilter_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x060007C6 RID: 1990 RVA: 0x0002EFD4 File Offset: 0x0002D1D4
		public unsafe DataViewRowState RowStateFilter
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 124166, RefRangeEnd = 124167, XrefRangeStart = 124166, XrefRangeEnd = 124167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataViewSetting.NativeMethodInfoPtr_get_RowStateFilter_Public_get_DataViewRowState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x060007C7 RID: 1991 RVA: 0x0002F024 File Offset: 0x0002D224
		public unsafe string Sort
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataViewSetting.NativeMethodInfoPtr_get_Sort_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x0002F070 File Offset: 0x0002D270
		// Note: this type is marked as 'beforefieldinit'.
		static DataViewSetting()
		{
			Il2CppClassPointerStore<DataViewSetting>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "DataViewSetting");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DataViewSetting>.NativeClassPtr);
			DataViewSetting.NativeFieldInfoPtr__dataViewManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataViewSetting>.NativeClassPtr, "_dataViewManager");
			DataViewSetting.NativeFieldInfoPtr__table = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataViewSetting>.NativeClassPtr, "_table");
			DataViewSetting.NativeFieldInfoPtr__sort = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataViewSetting>.NativeClassPtr, "_sort");
			DataViewSetting.NativeFieldInfoPtr__rowFilter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataViewSetting>.NativeClassPtr, "_rowFilter");
			DataViewSetting.NativeFieldInfoPtr__rowStateFilter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataViewSetting>.NativeClassPtr, "_rowStateFilter");
			DataViewSetting.NativeFieldInfoPtr__applyDefaultSort = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataViewSetting>.NativeClassPtr, "_applyDefaultSort");
			DataViewSetting.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataViewSetting>.NativeClassPtr, 100664544);
			DataViewSetting.NativeMethodInfoPtr_get_ApplyDefaultSort_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataViewSetting>.NativeClassPtr, 100664545);
			DataViewSetting.NativeMethodInfoPtr_SetDataViewManager_Internal_Void_DataViewManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataViewSetting>.NativeClassPtr, 100664546);
			DataViewSetting.NativeMethodInfoPtr_SetDataTable_Internal_Void_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataViewSetting>.NativeClassPtr, 100664547);
			DataViewSetting.NativeMethodInfoPtr_get_RowFilter_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataViewSetting>.NativeClassPtr, 100664548);
			DataViewSetting.NativeMethodInfoPtr_get_RowStateFilter_Public_get_DataViewRowState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataViewSetting>.NativeClassPtr, 100664549);
			DataViewSetting.NativeMethodInfoPtr_get_Sort_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataViewSetting>.NativeClassPtr, 100664550);
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x000022B0 File Offset: 0x000004B0
		public DataViewSetting(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x060007CA RID: 1994 RVA: 0x0002F1A4 File Offset: 0x0002D3A4
		// (set) Token: 0x060007CB RID: 1995 RVA: 0x0002F1D8 File Offset: 0x0002D3D8
		public unsafe DataViewManager _dataViewManager
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataViewSetting.NativeFieldInfoPtr__dataViewManager);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataViewManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataViewSetting.NativeFieldInfoPtr__dataViewManager), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x060007CC RID: 1996 RVA: 0x0002F200 File Offset: 0x0002D400
		// (set) Token: 0x060007CD RID: 1997 RVA: 0x0002F234 File Offset: 0x0002D434
		public unsafe DataTable _table
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataViewSetting.NativeFieldInfoPtr__table);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataViewSetting.NativeFieldInfoPtr__table), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x060007CE RID: 1998 RVA: 0x0002F25C File Offset: 0x0002D45C
		// (set) Token: 0x060007CF RID: 1999 RVA: 0x0002F285 File Offset: 0x0002D485
		public unsafe string _sort
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataViewSetting.NativeFieldInfoPtr__sort);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataViewSetting.NativeFieldInfoPtr__sort), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x060007D0 RID: 2000 RVA: 0x0002F2AC File Offset: 0x0002D4AC
		// (set) Token: 0x060007D1 RID: 2001 RVA: 0x0002F2D5 File Offset: 0x0002D4D5
		public unsafe string _rowFilter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataViewSetting.NativeFieldInfoPtr__rowFilter);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataViewSetting.NativeFieldInfoPtr__rowFilter), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x060007D2 RID: 2002 RVA: 0x0002F2FC File Offset: 0x0002D4FC
		// (set) Token: 0x060007D3 RID: 2003 RVA: 0x0002F324 File Offset: 0x0002D524
		public unsafe DataViewRowState _rowStateFilter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataViewSetting.NativeFieldInfoPtr__rowStateFilter);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataViewSetting.NativeFieldInfoPtr__rowStateFilter)) = value;
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x060007D4 RID: 2004 RVA: 0x0002F348 File Offset: 0x0002D548
		// (set) Token: 0x060007D5 RID: 2005 RVA: 0x0002F370 File Offset: 0x0002D570
		public unsafe bool _applyDefaultSort
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataViewSetting.NativeFieldInfoPtr__applyDefaultSort);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataViewSetting.NativeFieldInfoPtr__applyDefaultSort)) = value;
			}
		}

		// Token: 0x0400063C RID: 1596
		private static readonly IntPtr NativeFieldInfoPtr__dataViewManager;

		// Token: 0x0400063D RID: 1597
		private static readonly IntPtr NativeFieldInfoPtr__table;

		// Token: 0x0400063E RID: 1598
		private static readonly IntPtr NativeFieldInfoPtr__sort;

		// Token: 0x0400063F RID: 1599
		private static readonly IntPtr NativeFieldInfoPtr__rowFilter;

		// Token: 0x04000640 RID: 1600
		private static readonly IntPtr NativeFieldInfoPtr__rowStateFilter;

		// Token: 0x04000641 RID: 1601
		private static readonly IntPtr NativeFieldInfoPtr__applyDefaultSort;

		// Token: 0x04000642 RID: 1602
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04000643 RID: 1603
		private static readonly IntPtr NativeMethodInfoPtr_get_ApplyDefaultSort_Public_get_Boolean_0;

		// Token: 0x04000644 RID: 1604
		private static readonly IntPtr NativeMethodInfoPtr_SetDataViewManager_Internal_Void_DataViewManager_0;

		// Token: 0x04000645 RID: 1605
		private static readonly IntPtr NativeMethodInfoPtr_SetDataTable_Internal_Void_DataTable_0;

		// Token: 0x04000646 RID: 1606
		private static readonly IntPtr NativeMethodInfoPtr_get_RowFilter_Public_get_String_0;

		// Token: 0x04000647 RID: 1607
		private static readonly IntPtr NativeMethodInfoPtr_get_RowStateFilter_Public_get_DataViewRowState_0;

		// Token: 0x04000648 RID: 1608
		private static readonly IntPtr NativeMethodInfoPtr_get_Sort_Public_get_String_0;
	}
}
