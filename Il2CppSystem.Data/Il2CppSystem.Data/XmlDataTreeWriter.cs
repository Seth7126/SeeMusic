using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Xml;

namespace Il2CppSystem.Data
{
	// Token: 0x020000A4 RID: 164
	public sealed class XmlDataTreeWriter : Object
	{
		// Token: 0x06000D89 RID: 3465 RVA: 0x0004F7F4 File Offset: 0x0004D9F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 705610, RefRangeEnd = 705612, XrefRangeStart = 705581, XrefRangeEnd = 705610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlDataTreeWriter(DataSet ds)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlDataTreeWriter>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ds);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDataTreeWriter.NativeMethodInfoPtr__ctor_Internal_Void_DataSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D8A RID: 3466 RVA: 0x0004F858 File Offset: 0x0004DA58
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 705639, RefRangeEnd = 705642, XrefRangeStart = 705612, XrefRangeEnd = 705639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlDataTreeWriter(DataTable dt, bool writeHierarchy)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlDataTreeWriter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref writeHierarchy;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDataTreeWriter.NativeMethodInfoPtr__ctor_Internal_Void_DataTable_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D8B RID: 3467 RVA: 0x0004F8D0 File Offset: 0x0004DAD0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 705658, RefRangeEnd = 705659, XrefRangeStart = 705642, XrefRangeEnd = 705658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<DataTable> CreateToplevelTables()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDataTreeWriter.NativeMethodInfoPtr_CreateToplevelTables_Private_Il2CppReferenceArray_1_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataTable>>(intPtr3) : null;
		}

		// Token: 0x06000D8C RID: 3468 RVA: 0x0004F928 File Offset: 0x0004DB28
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 705681, RefRangeEnd = 705683, XrefRangeStart = 705659, XrefRangeEnd = 705681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateTablesHierarchy(DataTable dt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDataTreeWriter.NativeMethodInfoPtr_CreateTablesHierarchy_Private_Void_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D8D RID: 3469 RVA: 0x0004F984 File Offset: 0x0004DB84
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 705687, RefRangeEnd = 705688, XrefRangeStart = 705683, XrefRangeEnd = 705687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool RowHasErrors(DataRow row)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDataTreeWriter.NativeMethodInfoPtr_RowHasErrors_Internal_Static_Boolean_DataRow_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D8E RID: 3470 RVA: 0x0004F9DC File Offset: 0x0004DBDC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 705740, RefRangeEnd = 705742, XrefRangeStart = 705688, XrefRangeEnd = 705740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SaveDiffgramData(XmlWriter xw, Hashtable rowsOrder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xw);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rowsOrder);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDataTreeWriter.NativeMethodInfoPtr_SaveDiffgramData_Internal_Void_XmlWriter_Hashtable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D8F RID: 3471 RVA: 0x0004FA50 File Offset: 0x0004DC50
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 705814, RefRangeEnd = 705817, XrefRangeStart = 705742, XrefRangeEnd = 705814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Save(XmlWriter xw, bool writeSchema)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xw);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref writeSchema;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDataTreeWriter.NativeMethodInfoPtr_Save_Internal_Void_XmlWriter_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D90 RID: 3472 RVA: 0x0004FABC File Offset: 0x0004DCBC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 705842, RefRangeEnd = 705843, XrefRangeStart = 705817, XrefRangeEnd = 705842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ArrayList GetNestedChildRelations(DataRow row)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDataTreeWriter.NativeMethodInfoPtr_GetNestedChildRelations_Private_ArrayList_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr3) : null;
			}
		}

		// Token: 0x06000D91 RID: 3473 RVA: 0x0004FB2C File Offset: 0x0004DD2C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 706130, RefRangeEnd = 706133, XrefRangeStart = 705843, XrefRangeEnd = 706130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void XmlDataRowWriter(DataRow row, string encodedTableName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(encodedTableName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDataTreeWriter.NativeMethodInfoPtr_XmlDataRowWriter_Internal_Void_DataRow_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D92 RID: 3474 RVA: 0x0004FBA0 File Offset: 0x0004DDA0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 706138, RefRangeEnd = 706139, XrefRangeStart = 706133, XrefRangeEnd = 706138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool PreserveSpace(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDataTreeWriter.NativeMethodInfoPtr_PreserveSpace_Internal_Static_Boolean_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D93 RID: 3475 RVA: 0x0004FBF8 File Offset: 0x0004DDF8
		// Note: this type is marked as 'beforefieldinit'.
		static XmlDataTreeWriter()
		{
			Il2CppClassPointerStore<XmlDataTreeWriter>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "XmlDataTreeWriter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlDataTreeWriter>.NativeClassPtr);
			XmlDataTreeWriter.NativeFieldInfoPtr__xmlw = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDataTreeWriter>.NativeClassPtr, "_xmlw");
			XmlDataTreeWriter.NativeFieldInfoPtr__ds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDataTreeWriter>.NativeClassPtr, "_ds");
			XmlDataTreeWriter.NativeFieldInfoPtr__dt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDataTreeWriter>.NativeClassPtr, "_dt");
			XmlDataTreeWriter.NativeFieldInfoPtr__dTables = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDataTreeWriter>.NativeClassPtr, "_dTables");
			XmlDataTreeWriter.NativeFieldInfoPtr__topLevelTables = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDataTreeWriter>.NativeClassPtr, "_topLevelTables");
			XmlDataTreeWriter.NativeFieldInfoPtr__fFromTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDataTreeWriter>.NativeClassPtr, "_fFromTable");
			XmlDataTreeWriter.NativeFieldInfoPtr__isDiffgram = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDataTreeWriter>.NativeClassPtr, "_isDiffgram");
			XmlDataTreeWriter.NativeFieldInfoPtr__rowsOrder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDataTreeWriter>.NativeClassPtr, "_rowsOrder");
			XmlDataTreeWriter.NativeFieldInfoPtr__writeHierarchy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDataTreeWriter>.NativeClassPtr, "_writeHierarchy");
			XmlDataTreeWriter.NativeMethodInfoPtr__ctor_Internal_Void_DataSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDataTreeWriter>.NativeClassPtr, 100665337);
			XmlDataTreeWriter.NativeMethodInfoPtr__ctor_Internal_Void_DataTable_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDataTreeWriter>.NativeClassPtr, 100665338);
			XmlDataTreeWriter.NativeMethodInfoPtr_CreateToplevelTables_Private_Il2CppReferenceArray_1_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDataTreeWriter>.NativeClassPtr, 100665339);
			XmlDataTreeWriter.NativeMethodInfoPtr_CreateTablesHierarchy_Private_Void_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDataTreeWriter>.NativeClassPtr, 100665340);
			XmlDataTreeWriter.NativeMethodInfoPtr_RowHasErrors_Internal_Static_Boolean_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDataTreeWriter>.NativeClassPtr, 100665341);
			XmlDataTreeWriter.NativeMethodInfoPtr_SaveDiffgramData_Internal_Void_XmlWriter_Hashtable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDataTreeWriter>.NativeClassPtr, 100665342);
			XmlDataTreeWriter.NativeMethodInfoPtr_Save_Internal_Void_XmlWriter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDataTreeWriter>.NativeClassPtr, 100665343);
			XmlDataTreeWriter.NativeMethodInfoPtr_GetNestedChildRelations_Private_ArrayList_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDataTreeWriter>.NativeClassPtr, 100665344);
			XmlDataTreeWriter.NativeMethodInfoPtr_XmlDataRowWriter_Internal_Void_DataRow_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDataTreeWriter>.NativeClassPtr, 100665345);
			XmlDataTreeWriter.NativeMethodInfoPtr_PreserveSpace_Internal_Static_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDataTreeWriter>.NativeClassPtr, 100665346);
		}

		// Token: 0x06000D94 RID: 3476 RVA: 0x000022B0 File Offset: 0x000004B0
		public XmlDataTreeWriter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06000D95 RID: 3477 RVA: 0x0004FDA4 File Offset: 0x0004DFA4
		// (set) Token: 0x06000D96 RID: 3478 RVA: 0x0004FDD8 File Offset: 0x0004DFD8
		public unsafe XmlWriter _xmlw
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataTreeWriter.NativeFieldInfoPtr__xmlw);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlWriter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataTreeWriter.NativeFieldInfoPtr__xmlw), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06000D97 RID: 3479 RVA: 0x0004FE00 File Offset: 0x0004E000
		// (set) Token: 0x06000D98 RID: 3480 RVA: 0x0004FE34 File Offset: 0x0004E034
		public unsafe DataSet _ds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataTreeWriter.NativeFieldInfoPtr__ds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataSet>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataTreeWriter.NativeFieldInfoPtr__ds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06000D99 RID: 3481 RVA: 0x0004FE5C File Offset: 0x0004E05C
		// (set) Token: 0x06000D9A RID: 3482 RVA: 0x0004FE90 File Offset: 0x0004E090
		public unsafe DataTable _dt
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataTreeWriter.NativeFieldInfoPtr__dt);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataTreeWriter.NativeFieldInfoPtr__dt), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06000D9B RID: 3483 RVA: 0x0004FEB8 File Offset: 0x0004E0B8
		// (set) Token: 0x06000D9C RID: 3484 RVA: 0x0004FEEC File Offset: 0x0004E0EC
		public unsafe ArrayList _dTables
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataTreeWriter.NativeFieldInfoPtr__dTables);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataTreeWriter.NativeFieldInfoPtr__dTables), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06000D9D RID: 3485 RVA: 0x0004FF14 File Offset: 0x0004E114
		// (set) Token: 0x06000D9E RID: 3486 RVA: 0x0004FF48 File Offset: 0x0004E148
		public unsafe Il2CppReferenceArray<DataTable> _topLevelTables
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataTreeWriter.NativeFieldInfoPtr__topLevelTables);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataTable>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataTreeWriter.NativeFieldInfoPtr__topLevelTables), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06000D9F RID: 3487 RVA: 0x0004FF70 File Offset: 0x0004E170
		// (set) Token: 0x06000DA0 RID: 3488 RVA: 0x0004FF98 File Offset: 0x0004E198
		public unsafe bool _fFromTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataTreeWriter.NativeFieldInfoPtr__fFromTable);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataTreeWriter.NativeFieldInfoPtr__fFromTable)) = value;
			}
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06000DA1 RID: 3489 RVA: 0x0004FFBC File Offset: 0x0004E1BC
		// (set) Token: 0x06000DA2 RID: 3490 RVA: 0x0004FFE4 File Offset: 0x0004E1E4
		public unsafe bool _isDiffgram
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataTreeWriter.NativeFieldInfoPtr__isDiffgram);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataTreeWriter.NativeFieldInfoPtr__isDiffgram)) = value;
			}
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06000DA3 RID: 3491 RVA: 0x00050008 File Offset: 0x0004E208
		// (set) Token: 0x06000DA4 RID: 3492 RVA: 0x0005003C File Offset: 0x0004E23C
		public unsafe Hashtable _rowsOrder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataTreeWriter.NativeFieldInfoPtr__rowsOrder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataTreeWriter.NativeFieldInfoPtr__rowsOrder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06000DA5 RID: 3493 RVA: 0x00050064 File Offset: 0x0004E264
		// (set) Token: 0x06000DA6 RID: 3494 RVA: 0x0005008C File Offset: 0x0004E28C
		public unsafe bool _writeHierarchy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataTreeWriter.NativeFieldInfoPtr__writeHierarchy);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataTreeWriter.NativeFieldInfoPtr__writeHierarchy)) = value;
			}
		}

		// Token: 0x04000B24 RID: 2852
		private static readonly IntPtr NativeFieldInfoPtr__xmlw;

		// Token: 0x04000B25 RID: 2853
		private static readonly IntPtr NativeFieldInfoPtr__ds;

		// Token: 0x04000B26 RID: 2854
		private static readonly IntPtr NativeFieldInfoPtr__dt;

		// Token: 0x04000B27 RID: 2855
		private static readonly IntPtr NativeFieldInfoPtr__dTables;

		// Token: 0x04000B28 RID: 2856
		private static readonly IntPtr NativeFieldInfoPtr__topLevelTables;

		// Token: 0x04000B29 RID: 2857
		private static readonly IntPtr NativeFieldInfoPtr__fFromTable;

		// Token: 0x04000B2A RID: 2858
		private static readonly IntPtr NativeFieldInfoPtr__isDiffgram;

		// Token: 0x04000B2B RID: 2859
		private static readonly IntPtr NativeFieldInfoPtr__rowsOrder;

		// Token: 0x04000B2C RID: 2860
		private static readonly IntPtr NativeFieldInfoPtr__writeHierarchy;

		// Token: 0x04000B2D RID: 2861
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_DataSet_0;

		// Token: 0x04000B2E RID: 2862
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_DataTable_Boolean_0;

		// Token: 0x04000B2F RID: 2863
		private static readonly IntPtr NativeMethodInfoPtr_CreateToplevelTables_Private_Il2CppReferenceArray_1_DataTable_0;

		// Token: 0x04000B30 RID: 2864
		private static readonly IntPtr NativeMethodInfoPtr_CreateTablesHierarchy_Private_Void_DataTable_0;

		// Token: 0x04000B31 RID: 2865
		private static readonly IntPtr NativeMethodInfoPtr_RowHasErrors_Internal_Static_Boolean_DataRow_0;

		// Token: 0x04000B32 RID: 2866
		private static readonly IntPtr NativeMethodInfoPtr_SaveDiffgramData_Internal_Void_XmlWriter_Hashtable_0;

		// Token: 0x04000B33 RID: 2867
		private static readonly IntPtr NativeMethodInfoPtr_Save_Internal_Void_XmlWriter_Boolean_0;

		// Token: 0x04000B34 RID: 2868
		private static readonly IntPtr NativeMethodInfoPtr_GetNestedChildRelations_Private_ArrayList_DataRow_0;

		// Token: 0x04000B35 RID: 2869
		private static readonly IntPtr NativeMethodInfoPtr_XmlDataRowWriter_Internal_Void_DataRow_String_0;

		// Token: 0x04000B36 RID: 2870
		private static readonly IntPtr NativeMethodInfoPtr_PreserveSpace_Internal_Static_Boolean_Object_0;
	}
}
