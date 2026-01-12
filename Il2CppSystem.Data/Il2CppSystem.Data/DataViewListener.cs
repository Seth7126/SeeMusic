using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.ComponentModel;

namespace Il2CppSystem.Data
{
	// Token: 0x0200004F RID: 79
	public sealed class DataViewListener : Object
	{
		// Token: 0x060007A1 RID: 1953 RVA: 0x0002E4B0 File Offset: 0x0002C6B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 692691, XrefRangeEnd = 692698, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataViewListener(DataView dv)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataViewListener>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dv);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataViewListener.NativeMethodInfoPtr__ctor_Internal_Void_DataView_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x0002E514 File Offset: 0x0002C714
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 692698, XrefRangeEnd = 692705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataViewListener.NativeMethodInfoPtr_ChildRelationCollectionChanged_Private_Void_Object_CollectionChangeEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007A3 RID: 1955 RVA: 0x0002E588 File Offset: 0x0002C788
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 692705, XrefRangeEnd = 692712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataViewListener.NativeMethodInfoPtr_ParentRelationCollectionChanged_Private_Void_Object_CollectionChangeEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x0002E5FC File Offset: 0x0002C7FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 692712, XrefRangeEnd = 692718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ColumnCollectionChanged(Object sender, CollectionChangeEventArgs e)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataViewListener.NativeMethodInfoPtr_ColumnCollectionChanged_Private_Void_Object_CollectionChangeEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x0002E670 File Offset: 0x0002C870
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 692721, RefRangeEnd = 692722, XrefRangeStart = 692718, XrefRangeEnd = 692721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataViewListener.NativeMethodInfoPtr_MaintainDataView_Internal_Void_ListChangedType_DataRow_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x0002E6F0 File Offset: 0x0002C8F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 692732, RefRangeEnd = 692733, XrefRangeStart = 692722, XrefRangeEnd = 692732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void IndexListChanged(ListChangedEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataViewListener.NativeMethodInfoPtr_IndexListChanged_Internal_Void_ListChangedEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x0002E74C File Offset: 0x0002C94C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 692764, RefRangeEnd = 692765, XrefRangeStart = 692733, XrefRangeEnd = 692764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterMetaDataEvents(DataTable table)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataViewListener.NativeMethodInfoPtr_RegisterMetaDataEvents_Internal_Void_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x0002E7A8 File Offset: 0x0002C9A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 692765, XrefRangeEnd = 692766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterMetaDataEvents()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataViewListener.NativeMethodInfoPtr_UnregisterMetaDataEvents_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x0002E7EC File Offset: 0x0002C9EC
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 692803, RefRangeEnd = 692812, XrefRangeStart = 692766, XrefRangeEnd = 692803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterMetaDataEvents(bool updateListeners)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref updateListeners;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataViewListener.NativeMethodInfoPtr_UnregisterMetaDataEvents_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x0002E840 File Offset: 0x0002CA40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 692819, RefRangeEnd = 692820, XrefRangeStart = 692812, XrefRangeEnd = 692819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterListChangedEvent(Index index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(index);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataViewListener.NativeMethodInfoPtr_RegisterListChangedEvent_Internal_Void_Index_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x0002E89C File Offset: 0x0002CA9C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 692828, RefRangeEnd = 692835, XrefRangeStart = 692820, XrefRangeEnd = 692828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterListChangedEvent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataViewListener.NativeMethodInfoPtr_UnregisterListChangedEvent_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x0002E8E0 File Offset: 0x0002CAE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 692835, XrefRangeEnd = 692837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CleanUp(bool updateListeners)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref updateListeners;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataViewListener.NativeMethodInfoPtr_CleanUp_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x0002E934 File Offset: 0x0002CB34
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 692854, RefRangeEnd = 692855, XrefRangeStart = 692837, XrefRangeEnd = 692854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterListener(DataTable table)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataViewListener.NativeMethodInfoPtr_RegisterListener_Private_Void_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x0002E990 File Offset: 0x0002CB90
		// Note: this type is marked as 'beforefieldinit'.
		static DataViewListener()
		{
			Il2CppClassPointerStore<DataViewListener>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "DataViewListener");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DataViewListener>.NativeClassPtr);
			DataViewListener.NativeFieldInfoPtr__dvWeak = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataViewListener>.NativeClassPtr, "_dvWeak");
			DataViewListener.NativeFieldInfoPtr__table = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataViewListener>.NativeClassPtr, "_table");
			DataViewListener.NativeFieldInfoPtr__index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataViewListener>.NativeClassPtr, "_index");
			DataViewListener.NativeFieldInfoPtr__objectID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataViewListener>.NativeClassPtr, "_objectID");
			DataViewListener.NativeMethodInfoPtr__ctor_Internal_Void_DataView_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataViewListener>.NativeClassPtr, 100664529);
			DataViewListener.NativeMethodInfoPtr_ChildRelationCollectionChanged_Private_Void_Object_CollectionChangeEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataViewListener>.NativeClassPtr, 100664530);
			DataViewListener.NativeMethodInfoPtr_ParentRelationCollectionChanged_Private_Void_Object_CollectionChangeEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataViewListener>.NativeClassPtr, 100664531);
			DataViewListener.NativeMethodInfoPtr_ColumnCollectionChanged_Private_Void_Object_CollectionChangeEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataViewListener>.NativeClassPtr, 100664532);
			DataViewListener.NativeMethodInfoPtr_MaintainDataView_Internal_Void_ListChangedType_DataRow_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataViewListener>.NativeClassPtr, 100664533);
			DataViewListener.NativeMethodInfoPtr_IndexListChanged_Internal_Void_ListChangedEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataViewListener>.NativeClassPtr, 100664534);
			DataViewListener.NativeMethodInfoPtr_RegisterMetaDataEvents_Internal_Void_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataViewListener>.NativeClassPtr, 100664535);
			DataViewListener.NativeMethodInfoPtr_UnregisterMetaDataEvents_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataViewListener>.NativeClassPtr, 100664536);
			DataViewListener.NativeMethodInfoPtr_UnregisterMetaDataEvents_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataViewListener>.NativeClassPtr, 100664537);
			DataViewListener.NativeMethodInfoPtr_RegisterListChangedEvent_Internal_Void_Index_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataViewListener>.NativeClassPtr, 100664538);
			DataViewListener.NativeMethodInfoPtr_UnregisterListChangedEvent_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataViewListener>.NativeClassPtr, 100664539);
			DataViewListener.NativeMethodInfoPtr_CleanUp_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataViewListener>.NativeClassPtr, 100664540);
			DataViewListener.NativeMethodInfoPtr_RegisterListener_Private_Void_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataViewListener>.NativeClassPtr, 100664541);
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x000022B0 File Offset: 0x000004B0
		public DataViewListener(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x060007B0 RID: 1968 RVA: 0x0002EB14 File Offset: 0x0002CD14
		// (set) Token: 0x060007B1 RID: 1969 RVA: 0x0002EB48 File Offset: 0x0002CD48
		public unsafe WeakReference _dvWeak
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataViewListener.NativeFieldInfoPtr__dvWeak);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeakReference>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataViewListener.NativeFieldInfoPtr__dvWeak), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x060007B2 RID: 1970 RVA: 0x0002EB70 File Offset: 0x0002CD70
		// (set) Token: 0x060007B3 RID: 1971 RVA: 0x0002EBA4 File Offset: 0x0002CDA4
		public unsafe DataTable _table
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataViewListener.NativeFieldInfoPtr__table);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataViewListener.NativeFieldInfoPtr__table), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x060007B4 RID: 1972 RVA: 0x0002EBCC File Offset: 0x0002CDCC
		// (set) Token: 0x060007B5 RID: 1973 RVA: 0x0002EC00 File Offset: 0x0002CE00
		public unsafe Index _index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataViewListener.NativeFieldInfoPtr__index);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Index>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataViewListener.NativeFieldInfoPtr__index), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x060007B6 RID: 1974 RVA: 0x0002EC28 File Offset: 0x0002CE28
		// (set) Token: 0x060007B7 RID: 1975 RVA: 0x0002EC50 File Offset: 0x0002CE50
		public unsafe int _objectID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataViewListener.NativeFieldInfoPtr__objectID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataViewListener.NativeFieldInfoPtr__objectID)) = value;
			}
		}

		// Token: 0x0400061E RID: 1566
		private static readonly IntPtr NativeFieldInfoPtr__dvWeak;

		// Token: 0x0400061F RID: 1567
		private static readonly IntPtr NativeFieldInfoPtr__table;

		// Token: 0x04000620 RID: 1568
		private static readonly IntPtr NativeFieldInfoPtr__index;

		// Token: 0x04000621 RID: 1569
		private static readonly IntPtr NativeFieldInfoPtr__objectID;

		// Token: 0x04000622 RID: 1570
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_DataView_0;

		// Token: 0x04000623 RID: 1571
		private static readonly IntPtr NativeMethodInfoPtr_ChildRelationCollectionChanged_Private_Void_Object_CollectionChangeEventArgs_0;

		// Token: 0x04000624 RID: 1572
		private static readonly IntPtr NativeMethodInfoPtr_ParentRelationCollectionChanged_Private_Void_Object_CollectionChangeEventArgs_0;

		// Token: 0x04000625 RID: 1573
		private static readonly IntPtr NativeMethodInfoPtr_ColumnCollectionChanged_Private_Void_Object_CollectionChangeEventArgs_0;

		// Token: 0x04000626 RID: 1574
		private static readonly IntPtr NativeMethodInfoPtr_MaintainDataView_Internal_Void_ListChangedType_DataRow_Boolean_0;

		// Token: 0x04000627 RID: 1575
		private static readonly IntPtr NativeMethodInfoPtr_IndexListChanged_Internal_Void_ListChangedEventArgs_0;

		// Token: 0x04000628 RID: 1576
		private static readonly IntPtr NativeMethodInfoPtr_RegisterMetaDataEvents_Internal_Void_DataTable_0;

		// Token: 0x04000629 RID: 1577
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterMetaDataEvents_Internal_Void_0;

		// Token: 0x0400062A RID: 1578
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterMetaDataEvents_Private_Void_Boolean_0;

		// Token: 0x0400062B RID: 1579
		private static readonly IntPtr NativeMethodInfoPtr_RegisterListChangedEvent_Internal_Void_Index_0;

		// Token: 0x0400062C RID: 1580
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterListChangedEvent_Internal_Void_0;

		// Token: 0x0400062D RID: 1581
		private static readonly IntPtr NativeMethodInfoPtr_CleanUp_Private_Void_Boolean_0;

		// Token: 0x0400062E RID: 1582
		private static readonly IntPtr NativeMethodInfoPtr_RegisterListener_Private_Void_DataTable_0;
	}
}
