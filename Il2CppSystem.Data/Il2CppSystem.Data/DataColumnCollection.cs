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
	// Token: 0x0200001F RID: 31
	public sealed class DataColumnCollection : InternalDataCollectionBase
	{
		// Token: 0x060001B5 RID: 437 RVA: 0x0000C344 File Offset: 0x0000A544
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 679654, RefRangeEnd = 679655, XrefRangeStart = 679630, XrefRangeEnd = 679654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataColumnCollection(DataTable table)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnCollection.NativeMethodInfoPtr__ctor_Internal_Void_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x0000C3A8 File Offset: 0x0000A5A8
		public unsafe override ArrayList List
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnCollection.NativeMethodInfoPtr_get_List_Protected_Virtual_get_ArrayList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr3) : null;
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x0000C400 File Offset: 0x0000A600
		public unsafe Il2CppReferenceArray<DataColumn> ColumnsImplementingIChangeTracking
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnCollection.NativeMethodInfoPtr_get_ColumnsImplementingIChangeTracking_Internal_get_Il2CppReferenceArray_1_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataColumn>>(intPtr3) : null;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060001B8 RID: 440 RVA: 0x0000C458 File Offset: 0x0000A658
		public unsafe int ColumnsImplementingIChangeTrackingCount
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 75131, RefRangeEnd = 75134, XrefRangeStart = 75131, XrefRangeEnd = 75134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnCollection.NativeMethodInfoPtr_get_ColumnsImplementingIChangeTrackingCount_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x0000C4A8 File Offset: 0x0000A6A8
		public unsafe int ColumnsImplementingIRevertibleChangeTrackingCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnCollection.NativeMethodInfoPtr_get_ColumnsImplementingIRevertibleChangeTrackingCount_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000098 RID: 152
		public unsafe DataColumn this[int index]
		{
			[CallerCount(84)]
			[CachedScanResults(RefRangeStart = 679657, RefRangeEnd = 679741, XrefRangeStart = 679655, XrefRangeEnd = 679657, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnCollection.NativeMethodInfoPtr_get_Item_Public_get_DataColumn_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataColumn>(intPtr3) : null;
				}
			}
		}

		// Token: 0x17000099 RID: 153
		public unsafe DataColumn this[string name]
		{
			[CallerCount(34)]
			[CachedScanResults(RefRangeStart = 679746, RefRangeEnd = 679780, XrefRangeStart = 679741, XrefRangeEnd = 679746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnCollection.NativeMethodInfoPtr_get_Item_Public_get_DataColumn_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataColumn>(intPtr3) : null;
				}
			}
		}

		// Token: 0x1700009A RID: 154
		public unsafe DataColumn this[string name, string ns]
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 679785, RefRangeEnd = 679789, XrefRangeStart = 679780, XrefRangeEnd = 679785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnCollection.NativeMethodInfoPtr_get_Item_Internal_get_DataColumn_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataColumn>(intPtr3) : null;
			}
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0000C658 File Offset: 0x0000A858
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 679790, RefRangeEnd = 679803, XrefRangeStart = 679789, XrefRangeEnd = 679790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(DataColumn column)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnCollection.NativeMethodInfoPtr_Add_Public_Void_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0000C6B4 File Offset: 0x0000A8B4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 679830, RefRangeEnd = 679835, XrefRangeStart = 679803, XrefRangeEnd = 679830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddAt(int index, DataColumn column)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(column);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnCollection.NativeMethodInfoPtr_AddAt_Internal_Void_Int32_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0000C720 File Offset: 0x0000A920
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 679839, RefRangeEnd = 679840, XrefRangeStart = 679835, XrefRangeEnd = 679839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_CollectionChanged(CollectionChangeEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnCollection.NativeMethodInfoPtr_add_CollectionChanged_Public_add_Void_CollectionChangeEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0000C77C File Offset: 0x0000A97C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 679844, RefRangeEnd = 679845, XrefRangeStart = 679840, XrefRangeEnd = 679844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_CollectionChanged(CollectionChangeEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnCollection.NativeMethodInfoPtr_remove_CollectionChanged_Public_rem_Void_CollectionChangeEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0000C7D8 File Offset: 0x0000A9D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 679849, RefRangeEnd = 679850, XrefRangeStart = 679845, XrefRangeEnd = 679849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_ColumnPropertyChanged(CollectionChangeEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnCollection.NativeMethodInfoPtr_add_ColumnPropertyChanged_Internal_add_Void_CollectionChangeEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0000C834 File Offset: 0x0000AA34
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 679854, RefRangeEnd = 679855, XrefRangeStart = 679850, XrefRangeEnd = 679854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_ColumnPropertyChanged(CollectionChangeEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnCollection.NativeMethodInfoPtr_remove_ColumnPropertyChanged_Internal_rem_Void_CollectionChangeEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0000C890 File Offset: 0x0000AA90
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 679857, RefRangeEnd = 679859, XrefRangeStart = 679855, XrefRangeEnd = 679857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ArrayAdd(DataColumn column)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnCollection.NativeMethodInfoPtr_ArrayAdd_Private_Void_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0000C8EC File Offset: 0x0000AAEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 679859, XrefRangeEnd = 679860, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ArrayAdd(int index, DataColumn column)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(column);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnCollection.NativeMethodInfoPtr_ArrayAdd_Private_Void_Int32_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x0000C958 File Offset: 0x0000AB58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 679876, RefRangeEnd = 679877, XrefRangeStart = 679860, XrefRangeEnd = 679876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ArrayRemove(DataColumn column)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnCollection.NativeMethodInfoPtr_ArrayRemove_Private_Void_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0000C9B4 File Offset: 0x0000ABB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 679877, XrefRangeEnd = 679893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string AssignName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnCollection.NativeMethodInfoPtr_AssignName_Internal_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0000CA00 File Offset: 0x0000AC00
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 679926, RefRangeEnd = 679929, XrefRangeStart = 679893, XrefRangeEnd = 679926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BaseAdd(DataColumn column)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnCollection.NativeMethodInfoPtr_BaseAdd_Private_Void_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x0000CA5C File Offset: 0x0000AC5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 679929, XrefRangeEnd = 679940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BaseGroupSwitch(Il2CppReferenceArray<DataColumn> oldArray, int oldLength, Il2CppReferenceArray<DataColumn> newArray, int newLength)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(oldArray);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref oldLength;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newArray);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnCollection.NativeMethodInfoPtr_BaseGroupSwitch_Private_Void_Il2CppReferenceArray_1_DataColumn_Int32_Il2CppReferenceArray_1_DataColumn_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x0000CAF4 File Offset: 0x0000ACF4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 679948, RefRangeEnd = 679951, XrefRangeStart = 679940, XrefRangeEnd = 679948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BaseRemove(DataColumn column)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnCollection.NativeMethodInfoPtr_BaseRemove_Private_Void_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0000CB50 File Offset: 0x0000AD50
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 680006, RefRangeEnd = 680007, XrefRangeStart = 679951, XrefRangeEnd = 680006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanRemove(DataColumn column, bool fThrowException)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fThrowException;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnCollection.NativeMethodInfoPtr_CanRemove_Internal_Boolean_DataColumn_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0000CBCC File Offset: 0x0000ADCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 680007, XrefRangeEnd = 680008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckIChangeTracking(DataColumn column)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnCollection.NativeMethodInfoPtr_CheckIChangeTracking_Private_Void_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0000CC28 File Offset: 0x0000AE28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 680030, RefRangeEnd = 680031, XrefRangeStart = 680008, XrefRangeEnd = 680030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnCollection.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0000CC6C File Offset: 0x0000AE6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 680034, RefRangeEnd = 680035, XrefRangeStart = 680031, XrefRangeEnd = 680034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Contains(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnCollection.NativeMethodInfoPtr_Contains_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0000CCD4 File Offset: 0x0000AED4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 680038, RefRangeEnd = 680043, XrefRangeStart = 680035, XrefRangeEnd = 680038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Contains(string name, bool caseSensitive)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref caseSensitive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnCollection.NativeMethodInfoPtr_Contains_Internal_Boolean_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001CF RID: 463 RVA: 0x0000CD50 File Offset: 0x0000AF50
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 680050, RefRangeEnd = 680060, XrefRangeStart = 680043, XrefRangeEnd = 680050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IndexOf(string columnName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(columnName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnCollection.NativeMethodInfoPtr_IndexOf_Public_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x0000CDB8 File Offset: 0x0000AFB8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 680065, RefRangeEnd = 680068, XrefRangeStart = 680060, XrefRangeEnd = 680065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IndexOfCaseInsensitive(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnCollection.NativeMethodInfoPtr_IndexOfCaseInsensitive_Internal_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x0000CE20 File Offset: 0x0000B020
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 680072, RefRangeEnd = 680078, XrefRangeStart = 680068, XrefRangeEnd = 680072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string MakeName(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnCollection.NativeMethodInfoPtr_MakeName_Private_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0000CE80 File Offset: 0x0000B080
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 680078, XrefRangeEnd = 680080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnCollectionChanged(CollectionChangeEventArgs ccevent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ccevent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnCollection.NativeMethodInfoPtr_OnCollectionChanged_Private_Void_CollectionChangeEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0000CEDC File Offset: 0x0000B0DC
		[CallerCount(0)]
		public unsafe void OnCollectionChanging(CollectionChangeEventArgs ccevent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ccevent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnCollection.NativeMethodInfoPtr_OnCollectionChanging_Private_Void_CollectionChangeEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x0000CF38 File Offset: 0x0000B138
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 680081, RefRangeEnd = 680082, XrefRangeStart = 680080, XrefRangeEnd = 680081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnColumnPropertyChanged(CollectionChangeEventArgs ccevent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ccevent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnCollection.NativeMethodInfoPtr_OnColumnPropertyChanged_Internal_Void_CollectionChangeEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x0000CF94 File Offset: 0x0000B194
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 680090, RefRangeEnd = 680094, XrefRangeStart = 680082, XrefRangeEnd = 680090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterColumnName(string name, DataColumn column)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(column);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnCollection.NativeMethodInfoPtr_RegisterColumnName_Internal_Void_String_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0000D008 File Offset: 0x0000B208
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 680097, RefRangeEnd = 680098, XrefRangeStart = 680094, XrefRangeEnd = 680097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanRegisterName(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnCollection.NativeMethodInfoPtr_CanRegisterName_Internal_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0000D070 File Offset: 0x0000B270
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 680110, RefRangeEnd = 680111, XrefRangeStart = 680098, XrefRangeEnd = 680110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Remove(DataColumn column)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnCollection.NativeMethodInfoPtr_Remove_Public_Void_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x0000D0CC File Offset: 0x0000B2CC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 680121, RefRangeEnd = 680126, XrefRangeStart = 680111, XrefRangeEnd = 680121, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterName(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnCollection.NativeMethodInfoPtr_UnregisterName_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x0000D128 File Offset: 0x0000B328
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 680137, RefRangeEnd = 680142, XrefRangeStart = 680126, XrefRangeEnd = 680137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddColumnsImplementingIChangeTrackingList(DataColumn dataColumn)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dataColumn);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnCollection.NativeMethodInfoPtr_AddColumnsImplementingIChangeTrackingList_Private_Void_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001DA RID: 474 RVA: 0x0000D184 File Offset: 0x0000B384
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 680142, XrefRangeEnd = 680153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveColumnsImplementingIChangeTrackingList(DataColumn dataColumn)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dataColumn);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnCollection.NativeMethodInfoPtr_RemoveColumnsImplementingIChangeTrackingList_Private_Void_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001DB RID: 475 RVA: 0x0000D1E0 File Offset: 0x0000B3E0
		// Note: this type is marked as 'beforefieldinit'.
		static DataColumnCollection()
		{
			Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "DataColumnCollection");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr);
			DataColumnCollection.NativeFieldInfoPtr__table = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, "_table");
			DataColumnCollection.NativeFieldInfoPtr__list = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, "_list");
			DataColumnCollection.NativeFieldInfoPtr__defaultNameIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, "_defaultNameIndex");
			DataColumnCollection.NativeFieldInfoPtr__delayedAddRangeColumns = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, "_delayedAddRangeColumns");
			DataColumnCollection.NativeFieldInfoPtr__columnFromName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, "_columnFromName");
			DataColumnCollection.NativeFieldInfoPtr__fInClear = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, "_fInClear");
			DataColumnCollection.NativeFieldInfoPtr__columnsImplementingIChangeTracking = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, "_columnsImplementingIChangeTracking");
			DataColumnCollection.NativeFieldInfoPtr__nColumnsImplementingIChangeTracking = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, "_nColumnsImplementingIChangeTracking");
			DataColumnCollection.NativeFieldInfoPtr__nColumnsImplementingIRevertibleChangeTracking = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, "_nColumnsImplementingIRevertibleChangeTracking");
			DataColumnCollection.NativeFieldInfoPtr_CollectionChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, "CollectionChanged");
			DataColumnCollection.NativeFieldInfoPtr_CollectionChanging = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, "CollectionChanging");
			DataColumnCollection.NativeFieldInfoPtr_ColumnPropertyChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, "ColumnPropertyChanged");
			DataColumnCollection.NativeMethodInfoPtr__ctor_Internal_Void_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, 100663557);
			DataColumnCollection.NativeMethodInfoPtr_get_List_Protected_Virtual_get_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, 100663558);
			DataColumnCollection.NativeMethodInfoPtr_get_ColumnsImplementingIChangeTracking_Internal_get_Il2CppReferenceArray_1_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, 100663559);
			DataColumnCollection.NativeMethodInfoPtr_get_ColumnsImplementingIChangeTrackingCount_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, 100663560);
			DataColumnCollection.NativeMethodInfoPtr_get_ColumnsImplementingIRevertibleChangeTrackingCount_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, 100663561);
			DataColumnCollection.NativeMethodInfoPtr_get_Item_Public_get_DataColumn_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, 100663562);
			DataColumnCollection.NativeMethodInfoPtr_get_Item_Public_get_DataColumn_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, 100663563);
			DataColumnCollection.NativeMethodInfoPtr_get_Item_Internal_get_DataColumn_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, 100663564);
			DataColumnCollection.NativeMethodInfoPtr_Add_Public_Void_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, 100663565);
			DataColumnCollection.NativeMethodInfoPtr_AddAt_Internal_Void_Int32_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, 100663566);
			DataColumnCollection.NativeMethodInfoPtr_add_CollectionChanged_Public_add_Void_CollectionChangeEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, 100663567);
			DataColumnCollection.NativeMethodInfoPtr_remove_CollectionChanged_Public_rem_Void_CollectionChangeEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, 100663568);
			DataColumnCollection.NativeMethodInfoPtr_add_ColumnPropertyChanged_Internal_add_Void_CollectionChangeEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, 100663569);
			DataColumnCollection.NativeMethodInfoPtr_remove_ColumnPropertyChanged_Internal_rem_Void_CollectionChangeEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, 100663570);
			DataColumnCollection.NativeMethodInfoPtr_ArrayAdd_Private_Void_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, 100663571);
			DataColumnCollection.NativeMethodInfoPtr_ArrayAdd_Private_Void_Int32_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, 100663572);
			DataColumnCollection.NativeMethodInfoPtr_ArrayRemove_Private_Void_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, 100663573);
			DataColumnCollection.NativeMethodInfoPtr_AssignName_Internal_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, 100663574);
			DataColumnCollection.NativeMethodInfoPtr_BaseAdd_Private_Void_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, 100663575);
			DataColumnCollection.NativeMethodInfoPtr_BaseGroupSwitch_Private_Void_Il2CppReferenceArray_1_DataColumn_Int32_Il2CppReferenceArray_1_DataColumn_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, 100663576);
			DataColumnCollection.NativeMethodInfoPtr_BaseRemove_Private_Void_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, 100663577);
			DataColumnCollection.NativeMethodInfoPtr_CanRemove_Internal_Boolean_DataColumn_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, 100663578);
			DataColumnCollection.NativeMethodInfoPtr_CheckIChangeTracking_Private_Void_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, 100663579);
			DataColumnCollection.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, 100663580);
			DataColumnCollection.NativeMethodInfoPtr_Contains_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, 100663581);
			DataColumnCollection.NativeMethodInfoPtr_Contains_Internal_Boolean_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, 100663582);
			DataColumnCollection.NativeMethodInfoPtr_IndexOf_Public_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, 100663583);
			DataColumnCollection.NativeMethodInfoPtr_IndexOfCaseInsensitive_Internal_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, 100663584);
			DataColumnCollection.NativeMethodInfoPtr_MakeName_Private_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, 100663585);
			DataColumnCollection.NativeMethodInfoPtr_OnCollectionChanged_Private_Void_CollectionChangeEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, 100663586);
			DataColumnCollection.NativeMethodInfoPtr_OnCollectionChanging_Private_Void_CollectionChangeEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, 100663587);
			DataColumnCollection.NativeMethodInfoPtr_OnColumnPropertyChanged_Internal_Void_CollectionChangeEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, 100663588);
			DataColumnCollection.NativeMethodInfoPtr_RegisterColumnName_Internal_Void_String_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, 100663589);
			DataColumnCollection.NativeMethodInfoPtr_CanRegisterName_Internal_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, 100663590);
			DataColumnCollection.NativeMethodInfoPtr_Remove_Public_Void_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, 100663591);
			DataColumnCollection.NativeMethodInfoPtr_UnregisterName_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, 100663592);
			DataColumnCollection.NativeMethodInfoPtr_AddColumnsImplementingIChangeTrackingList_Private_Void_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, 100663593);
			DataColumnCollection.NativeMethodInfoPtr_RemoveColumnsImplementingIChangeTrackingList_Private_Void_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnCollection>.NativeClassPtr, 100663594);
		}

		// Token: 0x060001DC RID: 476 RVA: 0x00005F8C File Offset: 0x0000418C
		public DataColumnCollection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060001DD RID: 477 RVA: 0x0000D5F8 File Offset: 0x0000B7F8
		// (set) Token: 0x060001DE RID: 478 RVA: 0x0000D62C File Offset: 0x0000B82C
		public unsafe DataTable _table
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumnCollection.NativeFieldInfoPtr__table);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumnCollection.NativeFieldInfoPtr__table), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060001DF RID: 479 RVA: 0x0000D654 File Offset: 0x0000B854
		// (set) Token: 0x060001E0 RID: 480 RVA: 0x0000D688 File Offset: 0x0000B888
		public unsafe ArrayList _list
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumnCollection.NativeFieldInfoPtr__list);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumnCollection.NativeFieldInfoPtr__list), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x0000D6B0 File Offset: 0x0000B8B0
		// (set) Token: 0x060001E2 RID: 482 RVA: 0x0000D6D8 File Offset: 0x0000B8D8
		public unsafe int _defaultNameIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumnCollection.NativeFieldInfoPtr__defaultNameIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumnCollection.NativeFieldInfoPtr__defaultNameIndex)) = value;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x0000D6FC File Offset: 0x0000B8FC
		// (set) Token: 0x060001E4 RID: 484 RVA: 0x0000D730 File Offset: 0x0000B930
		public unsafe Il2CppReferenceArray<DataColumn> _delayedAddRangeColumns
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumnCollection.NativeFieldInfoPtr__delayedAddRangeColumns);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataColumn>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumnCollection.NativeFieldInfoPtr__delayedAddRangeColumns), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x0000D758 File Offset: 0x0000B958
		// (set) Token: 0x060001E6 RID: 486 RVA: 0x0000D78C File Offset: 0x0000B98C
		public unsafe Dictionary<string, DataColumn> _columnFromName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumnCollection.NativeFieldInfoPtr__columnFromName);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, DataColumn>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumnCollection.NativeFieldInfoPtr__columnFromName), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x0000D7B4 File Offset: 0x0000B9B4
		// (set) Token: 0x060001E8 RID: 488 RVA: 0x0000D7DC File Offset: 0x0000B9DC
		public unsafe bool _fInClear
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumnCollection.NativeFieldInfoPtr__fInClear);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumnCollection.NativeFieldInfoPtr__fInClear)) = value;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x0000D800 File Offset: 0x0000BA00
		// (set) Token: 0x060001EA RID: 490 RVA: 0x0000D834 File Offset: 0x0000BA34
		public unsafe Il2CppReferenceArray<DataColumn> _columnsImplementingIChangeTracking
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumnCollection.NativeFieldInfoPtr__columnsImplementingIChangeTracking);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataColumn>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumnCollection.NativeFieldInfoPtr__columnsImplementingIChangeTracking), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060001EB RID: 491 RVA: 0x0000D85C File Offset: 0x0000BA5C
		// (set) Token: 0x060001EC RID: 492 RVA: 0x0000D884 File Offset: 0x0000BA84
		public unsafe int _nColumnsImplementingIChangeTracking
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumnCollection.NativeFieldInfoPtr__nColumnsImplementingIChangeTracking);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumnCollection.NativeFieldInfoPtr__nColumnsImplementingIChangeTracking)) = value;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060001ED RID: 493 RVA: 0x0000D8A8 File Offset: 0x0000BAA8
		// (set) Token: 0x060001EE RID: 494 RVA: 0x0000D8D0 File Offset: 0x0000BAD0
		public unsafe int _nColumnsImplementingIRevertibleChangeTracking
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumnCollection.NativeFieldInfoPtr__nColumnsImplementingIRevertibleChangeTracking);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumnCollection.NativeFieldInfoPtr__nColumnsImplementingIRevertibleChangeTracking)) = value;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060001EF RID: 495 RVA: 0x0000D8F4 File Offset: 0x0000BAF4
		// (set) Token: 0x060001F0 RID: 496 RVA: 0x0000D928 File Offset: 0x0000BB28
		public unsafe CollectionChangeEventHandler CollectionChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumnCollection.NativeFieldInfoPtr_CollectionChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CollectionChangeEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumnCollection.NativeFieldInfoPtr_CollectionChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x0000D950 File Offset: 0x0000BB50
		// (set) Token: 0x060001F2 RID: 498 RVA: 0x0000D984 File Offset: 0x0000BB84
		public unsafe CollectionChangeEventHandler CollectionChanging
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumnCollection.NativeFieldInfoPtr_CollectionChanging);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CollectionChangeEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumnCollection.NativeFieldInfoPtr_CollectionChanging), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x0000D9AC File Offset: 0x0000BBAC
		// (set) Token: 0x060001F4 RID: 500 RVA: 0x0000D9E0 File Offset: 0x0000BBE0
		public unsafe CollectionChangeEventHandler ColumnPropertyChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumnCollection.NativeFieldInfoPtr_ColumnPropertyChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CollectionChangeEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumnCollection.NativeFieldInfoPtr_ColumnPropertyChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400015B RID: 347
		private static readonly IntPtr NativeFieldInfoPtr__table;

		// Token: 0x0400015C RID: 348
		private static readonly IntPtr NativeFieldInfoPtr__list;

		// Token: 0x0400015D RID: 349
		private static readonly IntPtr NativeFieldInfoPtr__defaultNameIndex;

		// Token: 0x0400015E RID: 350
		private static readonly IntPtr NativeFieldInfoPtr__delayedAddRangeColumns;

		// Token: 0x0400015F RID: 351
		private static readonly IntPtr NativeFieldInfoPtr__columnFromName;

		// Token: 0x04000160 RID: 352
		private static readonly IntPtr NativeFieldInfoPtr__fInClear;

		// Token: 0x04000161 RID: 353
		private static readonly IntPtr NativeFieldInfoPtr__columnsImplementingIChangeTracking;

		// Token: 0x04000162 RID: 354
		private static readonly IntPtr NativeFieldInfoPtr__nColumnsImplementingIChangeTracking;

		// Token: 0x04000163 RID: 355
		private static readonly IntPtr NativeFieldInfoPtr__nColumnsImplementingIRevertibleChangeTracking;

		// Token: 0x04000164 RID: 356
		private static readonly IntPtr NativeFieldInfoPtr_CollectionChanged;

		// Token: 0x04000165 RID: 357
		private static readonly IntPtr NativeFieldInfoPtr_CollectionChanging;

		// Token: 0x04000166 RID: 358
		private static readonly IntPtr NativeFieldInfoPtr_ColumnPropertyChanged;

		// Token: 0x04000167 RID: 359
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_DataTable_0;

		// Token: 0x04000168 RID: 360
		private static readonly IntPtr NativeMethodInfoPtr_get_List_Protected_Virtual_get_ArrayList_0;

		// Token: 0x04000169 RID: 361
		private static readonly IntPtr NativeMethodInfoPtr_get_ColumnsImplementingIChangeTracking_Internal_get_Il2CppReferenceArray_1_DataColumn_0;

		// Token: 0x0400016A RID: 362
		private static readonly IntPtr NativeMethodInfoPtr_get_ColumnsImplementingIChangeTrackingCount_Internal_get_Int32_0;

		// Token: 0x0400016B RID: 363
		private static readonly IntPtr NativeMethodInfoPtr_get_ColumnsImplementingIRevertibleChangeTrackingCount_Internal_get_Int32_0;

		// Token: 0x0400016C RID: 364
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_DataColumn_Int32_0;

		// Token: 0x0400016D RID: 365
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_DataColumn_String_0;

		// Token: 0x0400016E RID: 366
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Internal_get_DataColumn_String_String_0;

		// Token: 0x0400016F RID: 367
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Void_DataColumn_0;

		// Token: 0x04000170 RID: 368
		private static readonly IntPtr NativeMethodInfoPtr_AddAt_Internal_Void_Int32_DataColumn_0;

		// Token: 0x04000171 RID: 369
		private static readonly IntPtr NativeMethodInfoPtr_add_CollectionChanged_Public_add_Void_CollectionChangeEventHandler_0;

		// Token: 0x04000172 RID: 370
		private static readonly IntPtr NativeMethodInfoPtr_remove_CollectionChanged_Public_rem_Void_CollectionChangeEventHandler_0;

		// Token: 0x04000173 RID: 371
		private static readonly IntPtr NativeMethodInfoPtr_add_ColumnPropertyChanged_Internal_add_Void_CollectionChangeEventHandler_0;

		// Token: 0x04000174 RID: 372
		private static readonly IntPtr NativeMethodInfoPtr_remove_ColumnPropertyChanged_Internal_rem_Void_CollectionChangeEventHandler_0;

		// Token: 0x04000175 RID: 373
		private static readonly IntPtr NativeMethodInfoPtr_ArrayAdd_Private_Void_DataColumn_0;

		// Token: 0x04000176 RID: 374
		private static readonly IntPtr NativeMethodInfoPtr_ArrayAdd_Private_Void_Int32_DataColumn_0;

		// Token: 0x04000177 RID: 375
		private static readonly IntPtr NativeMethodInfoPtr_ArrayRemove_Private_Void_DataColumn_0;

		// Token: 0x04000178 RID: 376
		private static readonly IntPtr NativeMethodInfoPtr_AssignName_Internal_String_0;

		// Token: 0x04000179 RID: 377
		private static readonly IntPtr NativeMethodInfoPtr_BaseAdd_Private_Void_DataColumn_0;

		// Token: 0x0400017A RID: 378
		private static readonly IntPtr NativeMethodInfoPtr_BaseGroupSwitch_Private_Void_Il2CppReferenceArray_1_DataColumn_Int32_Il2CppReferenceArray_1_DataColumn_Int32_0;

		// Token: 0x0400017B RID: 379
		private static readonly IntPtr NativeMethodInfoPtr_BaseRemove_Private_Void_DataColumn_0;

		// Token: 0x0400017C RID: 380
		private static readonly IntPtr NativeMethodInfoPtr_CanRemove_Internal_Boolean_DataColumn_Boolean_0;

		// Token: 0x0400017D RID: 381
		private static readonly IntPtr NativeMethodInfoPtr_CheckIChangeTracking_Private_Void_DataColumn_0;

		// Token: 0x0400017E RID: 382
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x0400017F RID: 383
		private static readonly IntPtr NativeMethodInfoPtr_Contains_Public_Boolean_String_0;

		// Token: 0x04000180 RID: 384
		private static readonly IntPtr NativeMethodInfoPtr_Contains_Internal_Boolean_String_Boolean_0;

		// Token: 0x04000181 RID: 385
		private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Public_Int32_String_0;

		// Token: 0x04000182 RID: 386
		private static readonly IntPtr NativeMethodInfoPtr_IndexOfCaseInsensitive_Internal_Int32_String_0;

		// Token: 0x04000183 RID: 387
		private static readonly IntPtr NativeMethodInfoPtr_MakeName_Private_String_Int32_0;

		// Token: 0x04000184 RID: 388
		private static readonly IntPtr NativeMethodInfoPtr_OnCollectionChanged_Private_Void_CollectionChangeEventArgs_0;

		// Token: 0x04000185 RID: 389
		private static readonly IntPtr NativeMethodInfoPtr_OnCollectionChanging_Private_Void_CollectionChangeEventArgs_0;

		// Token: 0x04000186 RID: 390
		private static readonly IntPtr NativeMethodInfoPtr_OnColumnPropertyChanged_Internal_Void_CollectionChangeEventArgs_0;

		// Token: 0x04000187 RID: 391
		private static readonly IntPtr NativeMethodInfoPtr_RegisterColumnName_Internal_Void_String_DataColumn_0;

		// Token: 0x04000188 RID: 392
		private static readonly IntPtr NativeMethodInfoPtr_CanRegisterName_Internal_Boolean_String_0;

		// Token: 0x04000189 RID: 393
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Void_DataColumn_0;

		// Token: 0x0400018A RID: 394
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterName_Internal_Void_String_0;

		// Token: 0x0400018B RID: 395
		private static readonly IntPtr NativeMethodInfoPtr_AddColumnsImplementingIChangeTrackingList_Private_Void_DataColumn_0;

		// Token: 0x0400018C RID: 396
		private static readonly IntPtr NativeMethodInfoPtr_RemoveColumnsImplementingIChangeTrackingList_Private_Void_DataColumn_0;
	}
}
