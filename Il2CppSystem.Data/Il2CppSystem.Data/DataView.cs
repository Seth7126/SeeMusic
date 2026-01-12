using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.ComponentModel;

namespace Il2CppSystem.Data
{
	// Token: 0x0200004D RID: 77
	public class DataView : MarshalByValueComponent
	{
		// Token: 0x06000729 RID: 1833 RVA: 0x0002BD7C File Offset: 0x00029F7C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 692180, RefRangeEnd = 692182, XrefRangeStart = 692124, XrefRangeEnd = 692180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataView(DataTable table, bool locked)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataView>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref locked;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr__ctor_Internal_Void_DataTable_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x0600072A RID: 1834 RVA: 0x0002BDF4 File Offset: 0x00029FF4
		public unsafe bool AllowDelete
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_get_AllowDelete_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x0600072B RID: 1835 RVA: 0x0002BE44 File Offset: 0x0002A044
		public unsafe bool AllowNew
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_get_AllowNew_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x0600072C RID: 1836 RVA: 0x0002BE94 File Offset: 0x0002A094
		public unsafe virtual int Count
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 692182, XrefRangeEnd = 692186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x0600072D RID: 1837 RVA: 0x0002BEE4 File Offset: 0x0002A0E4
		public unsafe int CountFromIndex
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_get_CountFromIndex_Private_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x0600072E RID: 1838 RVA: 0x0002BF34 File Offset: 0x0002A134
		public unsafe DataViewManager DataViewManager
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_get_DataViewManager_Public_get_DataViewManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataViewManager>(intPtr3) : null;
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x0600072F RID: 1839 RVA: 0x0002BF8C File Offset: 0x0002A18C
		public unsafe bool IsOpen
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_get_IsOpen_Protected_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000730 RID: 1840 RVA: 0x0002BFDC File Offset: 0x0002A1DC
		public unsafe virtual bool System.Collections.ICollection.IsSynchronized
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_System_Collections_ICollection_get_IsSynchronized_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000731 RID: 1841 RVA: 0x0002C02C File Offset: 0x0002A22C
		public unsafe DataViewRowState RowStateFilter
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_get_RowStateFilter_Public_get_DataViewRowState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000732 RID: 1842 RVA: 0x0002C07C File Offset: 0x0002A27C
		public unsafe string Sort
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 692186, XrefRangeEnd = 692187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_get_Sort_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000733 RID: 1843 RVA: 0x0002C0C8 File Offset: 0x0002A2C8
		public unsafe Comparison<DataRow> SortComparison
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_get_SortComparison_Internal_get_Comparison_1_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Comparison<DataRow>>(intPtr3) : null;
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000734 RID: 1844 RVA: 0x0002C120 File Offset: 0x0002A320
		public unsafe virtual Object System.Collections.ICollection.SyncRoot
		{
			[CallerCount(941)]
			[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_System_Collections_ICollection_get_SyncRoot_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000735 RID: 1845 RVA: 0x0002C178 File Offset: 0x0002A378
		public unsafe DataTable Table
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_get_Table_Public_get_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr3) : null;
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000736 RID: 1846 RVA: 0x0002C1D0 File Offset: 0x0002A3D0
		// (set) Token: 0x06000737 RID: 1847 RVA: 0x0002C238 File Offset: 0x0002A438
		public unsafe virtual Object System.Collections.IList.Item
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 692187, XrefRangeEnd = 692192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref recordIndex;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_System_Collections_IList_get_Item_Private_Virtual_Final_New_get_Object_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 692192, XrefRangeEnd = 692195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref recordIndex;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_System_Collections_IList_set_Item_Private_Virtual_Final_New_set_Void_Int32_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170001EE RID: 494
		public unsafe DataRowView this[int recordIndex]
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref recordIndex;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_get_Item_Public_get_DataRowView_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRowView>(intPtr3) : null;
				}
			}
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x0002C30C File Offset: 0x0002A50C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 692235, RefRangeEnd = 692236, XrefRangeStart = 692195, XrefRangeEnd = 692235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual DataRowView AddNew()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataView.NativeMethodInfoPtr_AddNew_Public_Virtual_New_DataRowView_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRowView>(intPtr3) : null;
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x0002C370 File Offset: 0x0002A570
		[CallerCount(0)]
		public unsafe void CheckOpen()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_CheckOpen_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x0002C3B4 File Offset: 0x0002A5B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 692236, XrefRangeEnd = 692238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Close()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_Close_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x0002C3F8 File Offset: 0x0002A5F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 692238, XrefRangeEnd = 692252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void CopyTo(Array array, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Array_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x0002C464 File Offset: 0x0002A664
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 692268, RefRangeEnd = 692269, XrefRangeStart = 692252, XrefRangeEnd = 692268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyTo(Il2CppReferenceArray<DataRowView> array, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_CopyTo_Private_Void_Il2CppReferenceArray_1_DataRowView_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x0002C4D0 File Offset: 0x0002A6D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 692269, XrefRangeEnd = 692271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Delete(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_Delete_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x0002C524 File Offset: 0x0002A724
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 692296, RefRangeEnd = 692298, XrefRangeStart = 692271, XrefRangeEnd = 692296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Delete(DataRow row)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_Delete_Internal_Void_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x0002C580 File Offset: 0x0002A780
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 692298, XrefRangeEnd = 692301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataView.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x0002C5E0 File Offset: 0x0002A7E0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 692326, RefRangeEnd = 692329, XrefRangeStart = 692301, XrefRangeEnd = 692326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FinishAddNew(bool success)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref success;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_FinishAddNew_Internal_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x0002C634 File Offset: 0x0002A834
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 692329, XrefRangeEnd = 692338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000743 RID: 1859 RVA: 0x0002C68C File Offset: 0x0002A88C
		public unsafe virtual bool System.Collections.IList.IsReadOnly
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_System_Collections_IList_get_IsReadOnly_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000744 RID: 1860 RVA: 0x0002C6DC File Offset: 0x0002A8DC
		public unsafe virtual bool System.Collections.IList.IsFixedSize
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_System_Collections_IList_get_IsFixedSize_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x0002C72C File Offset: 0x0002A92C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 692338, XrefRangeEnd = 692341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int System_Collections_IList_Add(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_System_Collections_IList_Add_Private_Virtual_Final_New_Int32_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x0002C794 File Offset: 0x0002A994
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 692341, XrefRangeEnd = 692344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_Collections_IList_Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_System_Collections_IList_Clear_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x0002C7D8 File Offset: 0x0002A9D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 692344, XrefRangeEnd = 692349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool System_Collections_IList_Contains(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_System_Collections_IList_Contains_Private_Virtual_Final_New_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x0002C840 File Offset: 0x0002AA40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 692349, XrefRangeEnd = 692354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int System_Collections_IList_IndexOf(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_System_Collections_IList_IndexOf_Private_Virtual_Final_New_Int32_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x0002C8A8 File Offset: 0x0002AAA8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 692359, RefRangeEnd = 692363, XrefRangeStart = 692354, XrefRangeEnd = 692359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IndexOf(DataRowView rowview)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rowview);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_IndexOf_Internal_Int32_DataRowView_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x0002C910 File Offset: 0x0002AB10
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 692368, RefRangeEnd = 692369, XrefRangeStart = 692363, XrefRangeEnd = 692368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IndexOfDataRowView(DataRowView rowview)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rowview);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_IndexOfDataRowView_Private_Int32_DataRowView_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x0002C978 File Offset: 0x0002AB78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 692369, XrefRangeEnd = 692372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_Collections_IList_Insert(int index, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_System_Collections_IList_Insert_Private_Virtual_Final_New_Void_Int32_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x0002C9E4 File Offset: 0x0002ABE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 692372, XrefRangeEnd = 692384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_Collections_IList_Remove(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_System_Collections_IList_Remove_Private_Virtual_Final_New_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x0002CA40 File Offset: 0x0002AC40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_Collections_IList_RemoveAt(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_System_Collections_IList_RemoveAt_Private_Virtual_Final_New_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x0002CA94 File Offset: 0x0002AC94
		[CallerCount(0)]
		public unsafe virtual IFilter GetFilter()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataView.NativeMethodInfoPtr_GetFilter_Internal_Virtual_New_IFilter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IFilter>(intPtr3) : null;
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x0002CAF8 File Offset: 0x0002ACF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 692384, XrefRangeEnd = 692387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetRecord(int recordIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref recordIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_GetRecord_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x0002CB5C File Offset: 0x0002AD5C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 692396, RefRangeEnd = 692402, XrefRangeStart = 692387, XrefRangeEnd = 692396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataRow GetRow(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_GetRow_Internal_DataRow_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRow>(intPtr3) : null;
			}
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x0002CBC4 File Offset: 0x0002ADC4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 692407, RefRangeEnd = 692409, XrefRangeStart = 692402, XrefRangeEnd = 692407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataRowView GetRowView(int record)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref record;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_GetRowView_Private_DataRowView_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRowView>(intPtr3) : null;
			}
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x0002CC2C File Offset: 0x0002AE2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 692409, XrefRangeEnd = 692413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataRowView GetRowView(DataRow dr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_GetRowView_Private_DataRowView_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRowView>(intPtr3) : null;
			}
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x0002CC9C File Offset: 0x0002AE9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 692413, XrefRangeEnd = 692414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void IndexListChanged(Object sender, ListChangedEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataView.NativeMethodInfoPtr_IndexListChanged_Protected_Virtual_New_Void_Object_ListChangedEventArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x0002CD18 File Offset: 0x0002AF18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 692414, XrefRangeEnd = 692419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void IndexListChangedInternal(ListChangedEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_IndexListChangedInternal_Internal_Void_ListChangedEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x0002CD74 File Offset: 0x0002AF74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 692427, RefRangeEnd = 692428, XrefRangeStart = 692419, XrefRangeEnd = 692427, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MaintainDataView(ListChangedType changedType, DataRow row, bool trackAddRemove)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref changedType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(row);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref trackAddRemove;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_MaintainDataView_Internal_Void_ListChangedType_DataRow_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x0002CDF4 File Offset: 0x0002AFF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 692428, XrefRangeEnd = 692465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnListChanged(ListChangedEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataView.NativeMethodInfoPtr_OnListChanged_Protected_Virtual_New_Void_ListChangedEventArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x0002CE58 File Offset: 0x0002B058
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 692466, RefRangeEnd = 692467, XrefRangeStart = 692465, XrefRangeEnd = 692466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_Reset_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x0002CE9C File Offset: 0x0002B09C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 692502, RefRangeEnd = 692506, XrefRangeStart = 692467, XrefRangeEnd = 692502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetRowViewCache()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_ResetRowViewCache_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x0002CEE0 File Offset: 0x0002B0E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 692519, RefRangeEnd = 692520, XrefRangeStart = 692506, XrefRangeEnd = 692519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetDataViewManager(DataViewManager dataViewManager)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dataViewManager);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_SetDataViewManager_Internal_Void_DataViewManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x0002CF3C File Offset: 0x0002B13C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 692520, XrefRangeEnd = 692521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetIndex(string newSort, DataViewRowState newRowStates, IFilter newRowFilter)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(newSort);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newRowStates;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newRowFilter);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataView.NativeMethodInfoPtr_SetIndex_Internal_Virtual_New_Void_String_DataViewRowState_IFilter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x0002CFCC File Offset: 0x0002B1CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 692551, RefRangeEnd = 692553, XrefRangeStart = 692521, XrefRangeEnd = 692551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetIndex2(string newSort, DataViewRowState newRowStates, IFilter newRowFilter, bool fireEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(newSort);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newRowStates;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newRowFilter);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fireEvent;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_SetIndex2_Internal_Void_String_DataViewRowState_IFilter_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x0002D064 File Offset: 0x0002B264
		[CallerCount(0)]
		public unsafe void UpdateIndex()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_UpdateIndex_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x0002D0A8 File Offset: 0x0002B2A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 692553, XrefRangeEnd = 692563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UpdateIndex(bool force)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref force;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataView.NativeMethodInfoPtr_UpdateIndex_Protected_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x0002D108 File Offset: 0x0002B308
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 692603, RefRangeEnd = 692605, XrefRangeStart = 692563, XrefRangeEnd = 692603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateIndex(bool force, bool fireEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref force;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fireEvent;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_UpdateIndex_Internal_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x0002D170 File Offset: 0x0002B370
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 692633, RefRangeEnd = 692634, XrefRangeStart = 692605, XrefRangeEnd = 692633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ChildRelationCollectionChanged(Object sender, CollectionChangeEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_ChildRelationCollectionChanged_Internal_Void_Object_CollectionChangeEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x0002D1E4 File Offset: 0x0002B3E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 692662, RefRangeEnd = 692663, XrefRangeStart = 692634, XrefRangeEnd = 692662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParentRelationCollectionChanged(Object sender, CollectionChangeEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_ParentRelationCollectionChanged_Internal_Void_Object_CollectionChangeEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x0002D258 File Offset: 0x0002B458
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 692663, XrefRangeEnd = 692691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ColumnCollectionChanged(Object sender, CollectionChangeEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataView.NativeMethodInfoPtr_ColumnCollectionChanged_Protected_Virtual_New_Void_Object_CollectionChangeEventArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x0002D2D4 File Offset: 0x0002B4D4
		[CallerCount(0)]
		public unsafe void ColumnCollectionChangedInternal(Object sender, CollectionChangeEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_ColumnCollectionChangedInternal_Internal_Void_Object_CollectionChangeEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000763 RID: 1891 RVA: 0x0002D348 File Offset: 0x0002B548
		public unsafe int ObjectID
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.NativeMethodInfoPtr_get_ObjectID_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x0002D398 File Offset: 0x0002B598
		// Note: this type is marked as 'beforefieldinit'.
		static DataView()
		{
			Il2CppClassPointerStore<DataView>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "DataView");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DataView>.NativeClassPtr);
			DataView.NativeFieldInfoPtr__dataViewManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataView>.NativeClassPtr, "_dataViewManager");
			DataView.NativeFieldInfoPtr__table = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataView>.NativeClassPtr, "_table");
			DataView.NativeFieldInfoPtr__locked = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataView>.NativeClassPtr, "_locked");
			DataView.NativeFieldInfoPtr__index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataView>.NativeClassPtr, "_index");
			DataView.NativeFieldInfoPtr__findIndexes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataView>.NativeClassPtr, "_findIndexes");
			DataView.NativeFieldInfoPtr__sort = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataView>.NativeClassPtr, "_sort");
			DataView.NativeFieldInfoPtr__comparison = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataView>.NativeClassPtr, "_comparison");
			DataView.NativeFieldInfoPtr__rowFilter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataView>.NativeClassPtr, "_rowFilter");
			DataView.NativeFieldInfoPtr__recordStates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataView>.NativeClassPtr, "_recordStates");
			DataView.NativeFieldInfoPtr__shouldOpen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataView>.NativeClassPtr, "_shouldOpen");
			DataView.NativeFieldInfoPtr__open = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataView>.NativeClassPtr, "_open");
			DataView.NativeFieldInfoPtr__allowNew = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataView>.NativeClassPtr, "_allowNew");
			DataView.NativeFieldInfoPtr__allowEdit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataView>.NativeClassPtr, "_allowEdit");
			DataView.NativeFieldInfoPtr__allowDelete = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataView>.NativeClassPtr, "_allowDelete");
			DataView.NativeFieldInfoPtr__applyDefaultSort = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataView>.NativeClassPtr, "_applyDefaultSort");
			DataView.NativeFieldInfoPtr__addNewRow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataView>.NativeClassPtr, "_addNewRow");
			DataView.NativeFieldInfoPtr__addNewMoved = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataView>.NativeClassPtr, "_addNewMoved");
			DataView.NativeFieldInfoPtr__onListChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataView>.NativeClassPtr, "_onListChanged");
			DataView.NativeFieldInfoPtr_s_resetEventArgs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataView>.NativeClassPtr, "s_resetEventArgs");
			DataView.NativeFieldInfoPtr__delayedRecordStates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataView>.NativeClassPtr, "_delayedRecordStates");
			DataView.NativeFieldInfoPtr__fEndInitInProgress = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataView>.NativeClassPtr, "_fEndInitInProgress");
			DataView.NativeFieldInfoPtr__rowViewCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataView>.NativeClassPtr, "_rowViewCache");
			DataView.NativeFieldInfoPtr__rowViewBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataView>.NativeClassPtr, "_rowViewBuffer");
			DataView.NativeFieldInfoPtr__dvListener = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataView>.NativeClassPtr, "_dvListener");
			DataView.NativeFieldInfoPtr_s_objectTypeCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataView>.NativeClassPtr, "s_objectTypeCount");
			DataView.NativeFieldInfoPtr__objectID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataView>.NativeClassPtr, "_objectID");
			DataView.NativeMethodInfoPtr__ctor_Internal_Void_DataTable_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664465);
			DataView.NativeMethodInfoPtr_get_AllowDelete_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664466);
			DataView.NativeMethodInfoPtr_get_AllowNew_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664467);
			DataView.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664468);
			DataView.NativeMethodInfoPtr_get_CountFromIndex_Private_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664469);
			DataView.NativeMethodInfoPtr_get_DataViewManager_Public_get_DataViewManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664470);
			DataView.NativeMethodInfoPtr_get_IsOpen_Protected_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664471);
			DataView.NativeMethodInfoPtr_System_Collections_ICollection_get_IsSynchronized_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664472);
			DataView.NativeMethodInfoPtr_get_RowStateFilter_Public_get_DataViewRowState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664473);
			DataView.NativeMethodInfoPtr_get_Sort_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664474);
			DataView.NativeMethodInfoPtr_get_SortComparison_Internal_get_Comparison_1_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664475);
			DataView.NativeMethodInfoPtr_System_Collections_ICollection_get_SyncRoot_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664476);
			DataView.NativeMethodInfoPtr_get_Table_Public_get_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664477);
			DataView.NativeMethodInfoPtr_System_Collections_IList_get_Item_Private_Virtual_Final_New_get_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664478);
			DataView.NativeMethodInfoPtr_System_Collections_IList_set_Item_Private_Virtual_Final_New_set_Void_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664479);
			DataView.NativeMethodInfoPtr_get_Item_Public_get_DataRowView_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664480);
			DataView.NativeMethodInfoPtr_AddNew_Public_Virtual_New_DataRowView_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664481);
			DataView.NativeMethodInfoPtr_CheckOpen_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664482);
			DataView.NativeMethodInfoPtr_Close_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664483);
			DataView.NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Array_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664484);
			DataView.NativeMethodInfoPtr_CopyTo_Private_Void_Il2CppReferenceArray_1_DataRowView_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664485);
			DataView.NativeMethodInfoPtr_Delete_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664486);
			DataView.NativeMethodInfoPtr_Delete_Internal_Void_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664487);
			DataView.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664488);
			DataView.NativeMethodInfoPtr_FinishAddNew_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664489);
			DataView.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664490);
			DataView.NativeMethodInfoPtr_System_Collections_IList_get_IsReadOnly_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664491);
			DataView.NativeMethodInfoPtr_System_Collections_IList_get_IsFixedSize_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664492);
			DataView.NativeMethodInfoPtr_System_Collections_IList_Add_Private_Virtual_Final_New_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664493);
			DataView.NativeMethodInfoPtr_System_Collections_IList_Clear_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664494);
			DataView.NativeMethodInfoPtr_System_Collections_IList_Contains_Private_Virtual_Final_New_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664495);
			DataView.NativeMethodInfoPtr_System_Collections_IList_IndexOf_Private_Virtual_Final_New_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664496);
			DataView.NativeMethodInfoPtr_IndexOf_Internal_Int32_DataRowView_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664497);
			DataView.NativeMethodInfoPtr_IndexOfDataRowView_Private_Int32_DataRowView_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664498);
			DataView.NativeMethodInfoPtr_System_Collections_IList_Insert_Private_Virtual_Final_New_Void_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664499);
			DataView.NativeMethodInfoPtr_System_Collections_IList_Remove_Private_Virtual_Final_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664500);
			DataView.NativeMethodInfoPtr_System_Collections_IList_RemoveAt_Private_Virtual_Final_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664501);
			DataView.NativeMethodInfoPtr_GetFilter_Internal_Virtual_New_IFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664502);
			DataView.NativeMethodInfoPtr_GetRecord_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664503);
			DataView.NativeMethodInfoPtr_GetRow_Internal_DataRow_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664504);
			DataView.NativeMethodInfoPtr_GetRowView_Private_DataRowView_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664505);
			DataView.NativeMethodInfoPtr_GetRowView_Private_DataRowView_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664506);
			DataView.NativeMethodInfoPtr_IndexListChanged_Protected_Virtual_New_Void_Object_ListChangedEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664507);
			DataView.NativeMethodInfoPtr_IndexListChangedInternal_Internal_Void_ListChangedEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664508);
			DataView.NativeMethodInfoPtr_MaintainDataView_Internal_Void_ListChangedType_DataRow_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664509);
			DataView.NativeMethodInfoPtr_OnListChanged_Protected_Virtual_New_Void_ListChangedEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664510);
			DataView.NativeMethodInfoPtr_Reset_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664511);
			DataView.NativeMethodInfoPtr_ResetRowViewCache_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664512);
			DataView.NativeMethodInfoPtr_SetDataViewManager_Internal_Void_DataViewManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664513);
			DataView.NativeMethodInfoPtr_SetIndex_Internal_Virtual_New_Void_String_DataViewRowState_IFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664514);
			DataView.NativeMethodInfoPtr_SetIndex2_Internal_Void_String_DataViewRowState_IFilter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664515);
			DataView.NativeMethodInfoPtr_UpdateIndex_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664516);
			DataView.NativeMethodInfoPtr_UpdateIndex_Protected_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664517);
			DataView.NativeMethodInfoPtr_UpdateIndex_Internal_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664518);
			DataView.NativeMethodInfoPtr_ChildRelationCollectionChanged_Internal_Void_Object_CollectionChangeEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664519);
			DataView.NativeMethodInfoPtr_ParentRelationCollectionChanged_Internal_Void_Object_CollectionChangeEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664520);
			DataView.NativeMethodInfoPtr_ColumnCollectionChanged_Protected_Virtual_New_Void_Object_CollectionChangeEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664521);
			DataView.NativeMethodInfoPtr_ColumnCollectionChangedInternal_Internal_Void_Object_CollectionChangeEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664522);
			DataView.NativeMethodInfoPtr_get_ObjectID_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView>.NativeClassPtr, 100664523);
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x00009EE4 File Offset: 0x000080E4
		public DataView(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000766 RID: 1894 RVA: 0x0002DA6C File Offset: 0x0002BC6C
		// (set) Token: 0x06000767 RID: 1895 RVA: 0x0002DAA0 File Offset: 0x0002BCA0
		public unsafe DataViewManager _dataViewManager
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__dataViewManager);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataViewManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__dataViewManager), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000768 RID: 1896 RVA: 0x0002DAC8 File Offset: 0x0002BCC8
		// (set) Token: 0x06000769 RID: 1897 RVA: 0x0002DAFC File Offset: 0x0002BCFC
		public unsafe DataTable _table
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__table);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__table), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x0600076A RID: 1898 RVA: 0x0002DB24 File Offset: 0x0002BD24
		// (set) Token: 0x0600076B RID: 1899 RVA: 0x0002DB4C File Offset: 0x0002BD4C
		public unsafe bool _locked
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__locked);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__locked)) = value;
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x0600076C RID: 1900 RVA: 0x0002DB70 File Offset: 0x0002BD70
		// (set) Token: 0x0600076D RID: 1901 RVA: 0x0002DBA4 File Offset: 0x0002BDA4
		public unsafe Index _index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__index);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Index>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__index), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x0600076E RID: 1902 RVA: 0x0002DBCC File Offset: 0x0002BDCC
		// (set) Token: 0x0600076F RID: 1903 RVA: 0x0002DC00 File Offset: 0x0002BE00
		public unsafe Dictionary<string, Index> _findIndexes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__findIndexes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Index>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__findIndexes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000770 RID: 1904 RVA: 0x0002DC28 File Offset: 0x0002BE28
		// (set) Token: 0x06000771 RID: 1905 RVA: 0x0002DC51 File Offset: 0x0002BE51
		public unsafe string _sort
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__sort);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__sort), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000772 RID: 1906 RVA: 0x0002DC78 File Offset: 0x0002BE78
		// (set) Token: 0x06000773 RID: 1907 RVA: 0x0002DCAC File Offset: 0x0002BEAC
		public unsafe Comparison<DataRow> _comparison
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__comparison);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Comparison<DataRow>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__comparison), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000774 RID: 1908 RVA: 0x0002DCD4 File Offset: 0x0002BED4
		// (set) Token: 0x06000775 RID: 1909 RVA: 0x0002DD08 File Offset: 0x0002BF08
		public unsafe IFilter _rowFilter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__rowFilter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IFilter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__rowFilter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000776 RID: 1910 RVA: 0x0002DD30 File Offset: 0x0002BF30
		// (set) Token: 0x06000777 RID: 1911 RVA: 0x0002DD58 File Offset: 0x0002BF58
		public unsafe DataViewRowState _recordStates
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__recordStates);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__recordStates)) = value;
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000778 RID: 1912 RVA: 0x0002DD7C File Offset: 0x0002BF7C
		// (set) Token: 0x06000779 RID: 1913 RVA: 0x0002DDA4 File Offset: 0x0002BFA4
		public unsafe bool _shouldOpen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__shouldOpen);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__shouldOpen)) = value;
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x0600077A RID: 1914 RVA: 0x0002DDC8 File Offset: 0x0002BFC8
		// (set) Token: 0x0600077B RID: 1915 RVA: 0x0002DDF0 File Offset: 0x0002BFF0
		public unsafe bool _open
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__open);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__open)) = value;
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x0600077C RID: 1916 RVA: 0x0002DE14 File Offset: 0x0002C014
		// (set) Token: 0x0600077D RID: 1917 RVA: 0x0002DE3C File Offset: 0x0002C03C
		public unsafe bool _allowNew
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__allowNew);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__allowNew)) = value;
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x0600077E RID: 1918 RVA: 0x0002DE60 File Offset: 0x0002C060
		// (set) Token: 0x0600077F RID: 1919 RVA: 0x0002DE88 File Offset: 0x0002C088
		public unsafe bool _allowEdit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__allowEdit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__allowEdit)) = value;
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000780 RID: 1920 RVA: 0x0002DEAC File Offset: 0x0002C0AC
		// (set) Token: 0x06000781 RID: 1921 RVA: 0x0002DED4 File Offset: 0x0002C0D4
		public unsafe bool _allowDelete
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__allowDelete);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__allowDelete)) = value;
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000782 RID: 1922 RVA: 0x0002DEF8 File Offset: 0x0002C0F8
		// (set) Token: 0x06000783 RID: 1923 RVA: 0x0002DF20 File Offset: 0x0002C120
		public unsafe bool _applyDefaultSort
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__applyDefaultSort);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__applyDefaultSort)) = value;
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000784 RID: 1924 RVA: 0x0002DF44 File Offset: 0x0002C144
		// (set) Token: 0x06000785 RID: 1925 RVA: 0x0002DF78 File Offset: 0x0002C178
		public unsafe DataRow _addNewRow
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__addNewRow);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataRow>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__addNewRow), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000786 RID: 1926 RVA: 0x0002DFA0 File Offset: 0x0002C1A0
		// (set) Token: 0x06000787 RID: 1927 RVA: 0x0002DFD4 File Offset: 0x0002C1D4
		public unsafe ListChangedEventArgs _addNewMoved
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__addNewMoved);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ListChangedEventArgs>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__addNewMoved), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000788 RID: 1928 RVA: 0x0002DFFC File Offset: 0x0002C1FC
		// (set) Token: 0x06000789 RID: 1929 RVA: 0x0002E030 File Offset: 0x0002C230
		public unsafe ListChangedEventHandler _onListChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__onListChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ListChangedEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__onListChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x0600078A RID: 1930 RVA: 0x0002E058 File Offset: 0x0002C258
		// (set) Token: 0x0600078B RID: 1931 RVA: 0x0002E083 File Offset: 0x0002C283
		public unsafe static ListChangedEventArgs s_resetEventArgs
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DataView.NativeFieldInfoPtr_s_resetEventArgs, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ListChangedEventArgs>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DataView.NativeFieldInfoPtr_s_resetEventArgs, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x0600078C RID: 1932 RVA: 0x0002E098 File Offset: 0x0002C298
		// (set) Token: 0x0600078D RID: 1933 RVA: 0x0002E0C0 File Offset: 0x0002C2C0
		public unsafe DataViewRowState _delayedRecordStates
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__delayedRecordStates);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__delayedRecordStates)) = value;
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x0600078E RID: 1934 RVA: 0x0002E0E4 File Offset: 0x0002C2E4
		// (set) Token: 0x0600078F RID: 1935 RVA: 0x0002E10C File Offset: 0x0002C30C
		public unsafe bool _fEndInitInProgress
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__fEndInitInProgress);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__fEndInitInProgress)) = value;
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000790 RID: 1936 RVA: 0x0002E130 File Offset: 0x0002C330
		// (set) Token: 0x06000791 RID: 1937 RVA: 0x0002E164 File Offset: 0x0002C364
		public unsafe Dictionary<DataRow, DataRowView> _rowViewCache
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__rowViewCache);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<DataRow, DataRowView>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__rowViewCache), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000792 RID: 1938 RVA: 0x0002E18C File Offset: 0x0002C38C
		// (set) Token: 0x06000793 RID: 1939 RVA: 0x0002E1C0 File Offset: 0x0002C3C0
		public unsafe Dictionary<DataRow, DataRowView> _rowViewBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__rowViewBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<DataRow, DataRowView>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__rowViewBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000794 RID: 1940 RVA: 0x0002E1E8 File Offset: 0x0002C3E8
		// (set) Token: 0x06000795 RID: 1941 RVA: 0x0002E21C File Offset: 0x0002C41C
		public unsafe DataViewListener _dvListener
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__dvListener);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataViewListener>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__dvListener), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000796 RID: 1942 RVA: 0x0002E244 File Offset: 0x0002C444
		// (set) Token: 0x06000797 RID: 1943 RVA: 0x0002E262 File Offset: 0x0002C462
		public unsafe static int s_objectTypeCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DataView.NativeFieldInfoPtr_s_objectTypeCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DataView.NativeFieldInfoPtr_s_objectTypeCount, (void*)(&value));
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000798 RID: 1944 RVA: 0x0002E274 File Offset: 0x0002C474
		// (set) Token: 0x06000799 RID: 1945 RVA: 0x0002E29C File Offset: 0x0002C49C
		public unsafe int _objectID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__objectID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataView.NativeFieldInfoPtr__objectID)) = value;
			}
		}

		// Token: 0x040005C5 RID: 1477
		private static readonly IntPtr NativeFieldInfoPtr__dataViewManager;

		// Token: 0x040005C6 RID: 1478
		private static readonly IntPtr NativeFieldInfoPtr__table;

		// Token: 0x040005C7 RID: 1479
		private static readonly IntPtr NativeFieldInfoPtr__locked;

		// Token: 0x040005C8 RID: 1480
		private static readonly IntPtr NativeFieldInfoPtr__index;

		// Token: 0x040005C9 RID: 1481
		private static readonly IntPtr NativeFieldInfoPtr__findIndexes;

		// Token: 0x040005CA RID: 1482
		private static readonly IntPtr NativeFieldInfoPtr__sort;

		// Token: 0x040005CB RID: 1483
		private static readonly IntPtr NativeFieldInfoPtr__comparison;

		// Token: 0x040005CC RID: 1484
		private static readonly IntPtr NativeFieldInfoPtr__rowFilter;

		// Token: 0x040005CD RID: 1485
		private static readonly IntPtr NativeFieldInfoPtr__recordStates;

		// Token: 0x040005CE RID: 1486
		private static readonly IntPtr NativeFieldInfoPtr__shouldOpen;

		// Token: 0x040005CF RID: 1487
		private static readonly IntPtr NativeFieldInfoPtr__open;

		// Token: 0x040005D0 RID: 1488
		private static readonly IntPtr NativeFieldInfoPtr__allowNew;

		// Token: 0x040005D1 RID: 1489
		private static readonly IntPtr NativeFieldInfoPtr__allowEdit;

		// Token: 0x040005D2 RID: 1490
		private static readonly IntPtr NativeFieldInfoPtr__allowDelete;

		// Token: 0x040005D3 RID: 1491
		private static readonly IntPtr NativeFieldInfoPtr__applyDefaultSort;

		// Token: 0x040005D4 RID: 1492
		private static readonly IntPtr NativeFieldInfoPtr__addNewRow;

		// Token: 0x040005D5 RID: 1493
		private static readonly IntPtr NativeFieldInfoPtr__addNewMoved;

		// Token: 0x040005D6 RID: 1494
		private static readonly IntPtr NativeFieldInfoPtr__onListChanged;

		// Token: 0x040005D7 RID: 1495
		private static readonly IntPtr NativeFieldInfoPtr_s_resetEventArgs;

		// Token: 0x040005D8 RID: 1496
		private static readonly IntPtr NativeFieldInfoPtr__delayedRecordStates;

		// Token: 0x040005D9 RID: 1497
		private static readonly IntPtr NativeFieldInfoPtr__fEndInitInProgress;

		// Token: 0x040005DA RID: 1498
		private static readonly IntPtr NativeFieldInfoPtr__rowViewCache;

		// Token: 0x040005DB RID: 1499
		private static readonly IntPtr NativeFieldInfoPtr__rowViewBuffer;

		// Token: 0x040005DC RID: 1500
		private static readonly IntPtr NativeFieldInfoPtr__dvListener;

		// Token: 0x040005DD RID: 1501
		private static readonly IntPtr NativeFieldInfoPtr_s_objectTypeCount;

		// Token: 0x040005DE RID: 1502
		private static readonly IntPtr NativeFieldInfoPtr__objectID;

		// Token: 0x040005DF RID: 1503
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_DataTable_Boolean_0;

		// Token: 0x040005E0 RID: 1504
		private static readonly IntPtr NativeMethodInfoPtr_get_AllowDelete_Public_get_Boolean_0;

		// Token: 0x040005E1 RID: 1505
		private static readonly IntPtr NativeMethodInfoPtr_get_AllowNew_Public_get_Boolean_0;

		// Token: 0x040005E2 RID: 1506
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x040005E3 RID: 1507
		private static readonly IntPtr NativeMethodInfoPtr_get_CountFromIndex_Private_get_Int32_0;

		// Token: 0x040005E4 RID: 1508
		private static readonly IntPtr NativeMethodInfoPtr_get_DataViewManager_Public_get_DataViewManager_0;

		// Token: 0x040005E5 RID: 1509
		private static readonly IntPtr NativeMethodInfoPtr_get_IsOpen_Protected_get_Boolean_0;

		// Token: 0x040005E6 RID: 1510
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_ICollection_get_IsSynchronized_Private_Virtual_Final_New_get_Boolean_0;

		// Token: 0x040005E7 RID: 1511
		private static readonly IntPtr NativeMethodInfoPtr_get_RowStateFilter_Public_get_DataViewRowState_0;

		// Token: 0x040005E8 RID: 1512
		private static readonly IntPtr NativeMethodInfoPtr_get_Sort_Public_get_String_0;

		// Token: 0x040005E9 RID: 1513
		private static readonly IntPtr NativeMethodInfoPtr_get_SortComparison_Internal_get_Comparison_1_DataRow_0;

		// Token: 0x040005EA RID: 1514
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_ICollection_get_SyncRoot_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x040005EB RID: 1515
		private static readonly IntPtr NativeMethodInfoPtr_get_Table_Public_get_DataTable_0;

		// Token: 0x040005EC RID: 1516
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IList_get_Item_Private_Virtual_Final_New_get_Object_Int32_0;

		// Token: 0x040005ED RID: 1517
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IList_set_Item_Private_Virtual_Final_New_set_Void_Int32_Object_0;

		// Token: 0x040005EE RID: 1518
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_DataRowView_Int32_0;

		// Token: 0x040005EF RID: 1519
		private static readonly IntPtr NativeMethodInfoPtr_AddNew_Public_Virtual_New_DataRowView_0;

		// Token: 0x040005F0 RID: 1520
		private static readonly IntPtr NativeMethodInfoPtr_CheckOpen_Private_Void_0;

		// Token: 0x040005F1 RID: 1521
		private static readonly IntPtr NativeMethodInfoPtr_Close_Protected_Void_0;

		// Token: 0x040005F2 RID: 1522
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Array_Int32_0;

		// Token: 0x040005F3 RID: 1523
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Private_Void_Il2CppReferenceArray_1_DataRowView_Int32_0;

		// Token: 0x040005F4 RID: 1524
		private static readonly IntPtr NativeMethodInfoPtr_Delete_Public_Void_Int32_0;

		// Token: 0x040005F5 RID: 1525
		private static readonly IntPtr NativeMethodInfoPtr_Delete_Internal_Void_DataRow_0;

		// Token: 0x040005F6 RID: 1526
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0;

		// Token: 0x040005F7 RID: 1527
		private static readonly IntPtr NativeMethodInfoPtr_FinishAddNew_Internal_Void_Boolean_0;

		// Token: 0x040005F8 RID: 1528
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0;

		// Token: 0x040005F9 RID: 1529
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IList_get_IsReadOnly_Private_Virtual_Final_New_get_Boolean_0;

		// Token: 0x040005FA RID: 1530
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IList_get_IsFixedSize_Private_Virtual_Final_New_get_Boolean_0;

		// Token: 0x040005FB RID: 1531
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IList_Add_Private_Virtual_Final_New_Int32_Object_0;

		// Token: 0x040005FC RID: 1532
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IList_Clear_Private_Virtual_Final_New_Void_0;

		// Token: 0x040005FD RID: 1533
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IList_Contains_Private_Virtual_Final_New_Boolean_Object_0;

		// Token: 0x040005FE RID: 1534
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IList_IndexOf_Private_Virtual_Final_New_Int32_Object_0;

		// Token: 0x040005FF RID: 1535
		private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Internal_Int32_DataRowView_0;

		// Token: 0x04000600 RID: 1536
		private static readonly IntPtr NativeMethodInfoPtr_IndexOfDataRowView_Private_Int32_DataRowView_0;

		// Token: 0x04000601 RID: 1537
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IList_Insert_Private_Virtual_Final_New_Void_Int32_Object_0;

		// Token: 0x04000602 RID: 1538
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IList_Remove_Private_Virtual_Final_New_Void_Object_0;

		// Token: 0x04000603 RID: 1539
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IList_RemoveAt_Private_Virtual_Final_New_Void_Int32_0;

		// Token: 0x04000604 RID: 1540
		private static readonly IntPtr NativeMethodInfoPtr_GetFilter_Internal_Virtual_New_IFilter_0;

		// Token: 0x04000605 RID: 1541
		private static readonly IntPtr NativeMethodInfoPtr_GetRecord_Private_Int32_Int32_0;

		// Token: 0x04000606 RID: 1542
		private static readonly IntPtr NativeMethodInfoPtr_GetRow_Internal_DataRow_Int32_0;

		// Token: 0x04000607 RID: 1543
		private static readonly IntPtr NativeMethodInfoPtr_GetRowView_Private_DataRowView_Int32_0;

		// Token: 0x04000608 RID: 1544
		private static readonly IntPtr NativeMethodInfoPtr_GetRowView_Private_DataRowView_DataRow_0;

		// Token: 0x04000609 RID: 1545
		private static readonly IntPtr NativeMethodInfoPtr_IndexListChanged_Protected_Virtual_New_Void_Object_ListChangedEventArgs_0;

		// Token: 0x0400060A RID: 1546
		private static readonly IntPtr NativeMethodInfoPtr_IndexListChangedInternal_Internal_Void_ListChangedEventArgs_0;

		// Token: 0x0400060B RID: 1547
		private static readonly IntPtr NativeMethodInfoPtr_MaintainDataView_Internal_Void_ListChangedType_DataRow_Boolean_0;

		// Token: 0x0400060C RID: 1548
		private static readonly IntPtr NativeMethodInfoPtr_OnListChanged_Protected_Virtual_New_Void_ListChangedEventArgs_0;

		// Token: 0x0400060D RID: 1549
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Protected_Void_0;

		// Token: 0x0400060E RID: 1550
		private static readonly IntPtr NativeMethodInfoPtr_ResetRowViewCache_Internal_Void_0;

		// Token: 0x0400060F RID: 1551
		private static readonly IntPtr NativeMethodInfoPtr_SetDataViewManager_Internal_Void_DataViewManager_0;

		// Token: 0x04000610 RID: 1552
		private static readonly IntPtr NativeMethodInfoPtr_SetIndex_Internal_Virtual_New_Void_String_DataViewRowState_IFilter_0;

		// Token: 0x04000611 RID: 1553
		private static readonly IntPtr NativeMethodInfoPtr_SetIndex2_Internal_Void_String_DataViewRowState_IFilter_Boolean_0;

		// Token: 0x04000612 RID: 1554
		private static readonly IntPtr NativeMethodInfoPtr_UpdateIndex_Protected_Void_0;

		// Token: 0x04000613 RID: 1555
		private static readonly IntPtr NativeMethodInfoPtr_UpdateIndex_Protected_Virtual_New_Void_Boolean_0;

		// Token: 0x04000614 RID: 1556
		private static readonly IntPtr NativeMethodInfoPtr_UpdateIndex_Internal_Void_Boolean_Boolean_0;

		// Token: 0x04000615 RID: 1557
		private static readonly IntPtr NativeMethodInfoPtr_ChildRelationCollectionChanged_Internal_Void_Object_CollectionChangeEventArgs_0;

		// Token: 0x04000616 RID: 1558
		private static readonly IntPtr NativeMethodInfoPtr_ParentRelationCollectionChanged_Internal_Void_Object_CollectionChangeEventArgs_0;

		// Token: 0x04000617 RID: 1559
		private static readonly IntPtr NativeMethodInfoPtr_ColumnCollectionChanged_Protected_Virtual_New_Void_Object_CollectionChangeEventArgs_0;

		// Token: 0x04000618 RID: 1560
		private static readonly IntPtr NativeMethodInfoPtr_ColumnCollectionChangedInternal_Internal_Void_Object_CollectionChangeEventArgs_0;

		// Token: 0x04000619 RID: 1561
		private static readonly IntPtr NativeMethodInfoPtr_get_ObjectID_Internal_get_Int32_0;

		// Token: 0x0200004E RID: 78
		public sealed class DataRowReferenceComparer : Object
		{
			// Token: 0x0600079A RID: 1946 RVA: 0x0002E2C0 File Offset: 0x0002C4C0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DataRowReferenceComparer()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataView.DataRowReferenceComparer>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.DataRowReferenceComparer.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600079B RID: 1947 RVA: 0x0002E30C File Offset: 0x0002C50C
			[CallerCount(0)]
			public unsafe bool Equals(DataRow x, DataRow y)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(y);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.DataRowReferenceComparer.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_DataRow_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600079C RID: 1948 RVA: 0x0002E38C File Offset: 0x0002C58C
			[CallerCount(0)]
			public unsafe int GetHashCode(DataRow obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataView.DataRowReferenceComparer.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600079D RID: 1949 RVA: 0x0002E3F4 File Offset: 0x0002C5F4
			// Note: this type is marked as 'beforefieldinit'.
			static DataRowReferenceComparer()
			{
				Il2CppClassPointerStore<DataView.DataRowReferenceComparer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DataView>.NativeClassPtr, "DataRowReferenceComparer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DataView.DataRowReferenceComparer>.NativeClassPtr);
				DataView.DataRowReferenceComparer.NativeFieldInfoPtr_s_default = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataView.DataRowReferenceComparer>.NativeClassPtr, "s_default");
				DataView.DataRowReferenceComparer.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView.DataRowReferenceComparer>.NativeClassPtr, 100664525);
				DataView.DataRowReferenceComparer.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_DataRow_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView.DataRowReferenceComparer>.NativeClassPtr, 100664526);
				DataView.DataRowReferenceComparer.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataView.DataRowReferenceComparer>.NativeClassPtr, 100664527);
			}

			// Token: 0x0600079E RID: 1950 RVA: 0x000022B0 File Offset: 0x000004B0
			public DataRowReferenceComparer(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001F2 RID: 498
			// (get) Token: 0x0600079F RID: 1951 RVA: 0x0002E470 File Offset: 0x0002C670
			// (set) Token: 0x060007A0 RID: 1952 RVA: 0x0002E49B File Offset: 0x0002C69B
			public unsafe static DataView.DataRowReferenceComparer s_default
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DataView.DataRowReferenceComparer.NativeFieldInfoPtr_s_default, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataView.DataRowReferenceComparer>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DataView.DataRowReferenceComparer.NativeFieldInfoPtr_s_default, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400061A RID: 1562
			private static readonly IntPtr NativeFieldInfoPtr_s_default;

			// Token: 0x0400061B RID: 1563
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

			// Token: 0x0400061C RID: 1564
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_DataRow_DataRow_0;

			// Token: 0x0400061D RID: 1565
			private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_DataRow_0;
		}
	}
}
