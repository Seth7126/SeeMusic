using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Xml;

namespace Il2CppSystem.Data
{
	// Token: 0x020000A3 RID: 163
	public sealed class NewDiffgramGen : Object
	{
		// Token: 0x06000D69 RID: 3433 RVA: 0x0004EE5C File Offset: 0x0004D05C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 705296, RefRangeEnd = 705297, XrefRangeStart = 705279, XrefRangeEnd = 705296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NewDiffgramGen(DataSet ds)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NewDiffgramGen>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ds);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NewDiffgramGen.NativeMethodInfoPtr__ctor_Internal_Void_DataSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D6A RID: 3434 RVA: 0x0004EEC0 File Offset: 0x0004D0C0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 705313, RefRangeEnd = 705315, XrefRangeStart = 705297, XrefRangeEnd = 705313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NewDiffgramGen(DataTable dt, bool writeHierarchy)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NewDiffgramGen>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref writeHierarchy;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NewDiffgramGen.NativeMethodInfoPtr__ctor_Internal_Void_DataTable_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D6B RID: 3435 RVA: 0x0004EF38 File Offset: 0x0004D138
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 705337, RefRangeEnd = 705339, XrefRangeStart = 705315, XrefRangeEnd = 705337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateTableHierarchy(DataTable dt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NewDiffgramGen.NativeMethodInfoPtr_CreateTableHierarchy_Private_Void_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D6C RID: 3436 RVA: 0x0004EF94 File Offset: 0x0004D194
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 705353, RefRangeEnd = 705355, XrefRangeStart = 705339, XrefRangeEnd = 705353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoAssignments(ArrayList tables)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tables);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NewDiffgramGen.NativeMethodInfoPtr_DoAssignments_Private_Void_ArrayList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D6D RID: 3437 RVA: 0x0004EFF0 File Offset: 0x0004D1F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 705355, XrefRangeEnd = 705358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool EmptyData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NewDiffgramGen.NativeMethodInfoPtr_EmptyData_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D6E RID: 3438 RVA: 0x0004F040 File Offset: 0x0004D240
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 705359, RefRangeEnd = 705360, XrefRangeStart = 705358, XrefRangeEnd = 705359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Save(XmlWriter xmlw)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xmlw);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NewDiffgramGen.NativeMethodInfoPtr_Save_Internal_Void_XmlWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D6F RID: 3439 RVA: 0x0004F09C File Offset: 0x0004D29C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 705406, RefRangeEnd = 705409, XrefRangeStart = 705360, XrefRangeEnd = 705406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Save(XmlWriter xmlw, DataTable table)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xmlw);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(table);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NewDiffgramGen.NativeMethodInfoPtr_Save_Internal_Void_XmlWriter_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D70 RID: 3440 RVA: 0x0004F110 File Offset: 0x0004D310
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 705409, XrefRangeEnd = 705411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GenerateTable(DataTable table)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NewDiffgramGen.NativeMethodInfoPtr_GenerateTable_Private_Void_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D71 RID: 3441 RVA: 0x0004F16C File Offset: 0x0004D36C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 705473, RefRangeEnd = 705475, XrefRangeStart = 705411, XrefRangeEnd = 705473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GenerateTableErrors(DataTable table)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NewDiffgramGen.NativeMethodInfoPtr_GenerateTableErrors_Private_Void_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D72 RID: 3442 RVA: 0x0004F1C8 File Offset: 0x0004D3C8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 705538, RefRangeEnd = 705541, XrefRangeStart = 705475, XrefRangeEnd = 705538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GenerateRow(DataRow row)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NewDiffgramGen.NativeMethodInfoPtr_GenerateRow_Private_Void_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D73 RID: 3443 RVA: 0x0004F224 File Offset: 0x0004D424
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 705578, RefRangeEnd = 705580, XrefRangeStart = 705541, XrefRangeEnd = 705578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GenerateColumn(DataRow row, DataColumn col, DataRowVersion version)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(col);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref version;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NewDiffgramGen.NativeMethodInfoPtr_GenerateColumn_Private_Void_DataRow_DataColumn_DataRowVersion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D74 RID: 3444 RVA: 0x0004F2A8 File Offset: 0x0004D4A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 705580, XrefRangeEnd = 705581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string QualifiedName(string prefix, string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NewDiffgramGen.NativeMethodInfoPtr_QualifiedName_Internal_Static_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000D75 RID: 3445 RVA: 0x0004F314 File Offset: 0x0004D514
		// Note: this type is marked as 'beforefieldinit'.
		static NewDiffgramGen()
		{
			Il2CppClassPointerStore<NewDiffgramGen>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "NewDiffgramGen");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NewDiffgramGen>.NativeClassPtr);
			NewDiffgramGen.NativeFieldInfoPtr__doc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NewDiffgramGen>.NativeClassPtr, "_doc");
			NewDiffgramGen.NativeFieldInfoPtr__ds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NewDiffgramGen>.NativeClassPtr, "_ds");
			NewDiffgramGen.NativeFieldInfoPtr__dt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NewDiffgramGen>.NativeClassPtr, "_dt");
			NewDiffgramGen.NativeFieldInfoPtr__xmlw = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NewDiffgramGen>.NativeClassPtr, "_xmlw");
			NewDiffgramGen.NativeFieldInfoPtr__fBefore = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NewDiffgramGen>.NativeClassPtr, "_fBefore");
			NewDiffgramGen.NativeFieldInfoPtr__fErrors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NewDiffgramGen>.NativeClassPtr, "_fErrors");
			NewDiffgramGen.NativeFieldInfoPtr__rowsOrder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NewDiffgramGen>.NativeClassPtr, "_rowsOrder");
			NewDiffgramGen.NativeFieldInfoPtr__tables = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NewDiffgramGen>.NativeClassPtr, "_tables");
			NewDiffgramGen.NativeFieldInfoPtr__writeHierarchy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NewDiffgramGen>.NativeClassPtr, "_writeHierarchy");
			NewDiffgramGen.NativeMethodInfoPtr__ctor_Internal_Void_DataSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NewDiffgramGen>.NativeClassPtr, 100665325);
			NewDiffgramGen.NativeMethodInfoPtr__ctor_Internal_Void_DataTable_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NewDiffgramGen>.NativeClassPtr, 100665326);
			NewDiffgramGen.NativeMethodInfoPtr_CreateTableHierarchy_Private_Void_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NewDiffgramGen>.NativeClassPtr, 100665327);
			NewDiffgramGen.NativeMethodInfoPtr_DoAssignments_Private_Void_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NewDiffgramGen>.NativeClassPtr, 100665328);
			NewDiffgramGen.NativeMethodInfoPtr_EmptyData_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NewDiffgramGen>.NativeClassPtr, 100665329);
			NewDiffgramGen.NativeMethodInfoPtr_Save_Internal_Void_XmlWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NewDiffgramGen>.NativeClassPtr, 100665330);
			NewDiffgramGen.NativeMethodInfoPtr_Save_Internal_Void_XmlWriter_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NewDiffgramGen>.NativeClassPtr, 100665331);
			NewDiffgramGen.NativeMethodInfoPtr_GenerateTable_Private_Void_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NewDiffgramGen>.NativeClassPtr, 100665332);
			NewDiffgramGen.NativeMethodInfoPtr_GenerateTableErrors_Private_Void_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NewDiffgramGen>.NativeClassPtr, 100665333);
			NewDiffgramGen.NativeMethodInfoPtr_GenerateRow_Private_Void_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NewDiffgramGen>.NativeClassPtr, 100665334);
			NewDiffgramGen.NativeMethodInfoPtr_GenerateColumn_Private_Void_DataRow_DataColumn_DataRowVersion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NewDiffgramGen>.NativeClassPtr, 100665335);
			NewDiffgramGen.NativeMethodInfoPtr_QualifiedName_Internal_Static_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NewDiffgramGen>.NativeClassPtr, 100665336);
		}

		// Token: 0x06000D76 RID: 3446 RVA: 0x000022B0 File Offset: 0x000004B0
		public NewDiffgramGen(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000D77 RID: 3447 RVA: 0x0004F4E8 File Offset: 0x0004D6E8
		// (set) Token: 0x06000D78 RID: 3448 RVA: 0x0004F51C File Offset: 0x0004D71C
		public unsafe XmlDocument _doc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NewDiffgramGen.NativeFieldInfoPtr__doc);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlDocument>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NewDiffgramGen.NativeFieldInfoPtr__doc), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000D79 RID: 3449 RVA: 0x0004F544 File Offset: 0x0004D744
		// (set) Token: 0x06000D7A RID: 3450 RVA: 0x0004F578 File Offset: 0x0004D778
		public unsafe DataSet _ds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NewDiffgramGen.NativeFieldInfoPtr__ds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataSet>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NewDiffgramGen.NativeFieldInfoPtr__ds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06000D7B RID: 3451 RVA: 0x0004F5A0 File Offset: 0x0004D7A0
		// (set) Token: 0x06000D7C RID: 3452 RVA: 0x0004F5D4 File Offset: 0x0004D7D4
		public unsafe DataTable _dt
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NewDiffgramGen.NativeFieldInfoPtr__dt);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NewDiffgramGen.NativeFieldInfoPtr__dt), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06000D7D RID: 3453 RVA: 0x0004F5FC File Offset: 0x0004D7FC
		// (set) Token: 0x06000D7E RID: 3454 RVA: 0x0004F630 File Offset: 0x0004D830
		public unsafe XmlWriter _xmlw
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NewDiffgramGen.NativeFieldInfoPtr__xmlw);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlWriter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NewDiffgramGen.NativeFieldInfoPtr__xmlw), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06000D7F RID: 3455 RVA: 0x0004F658 File Offset: 0x0004D858
		// (set) Token: 0x06000D80 RID: 3456 RVA: 0x0004F680 File Offset: 0x0004D880
		public unsafe bool _fBefore
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NewDiffgramGen.NativeFieldInfoPtr__fBefore);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NewDiffgramGen.NativeFieldInfoPtr__fBefore)) = value;
			}
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06000D81 RID: 3457 RVA: 0x0004F6A4 File Offset: 0x0004D8A4
		// (set) Token: 0x06000D82 RID: 3458 RVA: 0x0004F6CC File Offset: 0x0004D8CC
		public unsafe bool _fErrors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NewDiffgramGen.NativeFieldInfoPtr__fErrors);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NewDiffgramGen.NativeFieldInfoPtr__fErrors)) = value;
			}
		}

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06000D83 RID: 3459 RVA: 0x0004F6F0 File Offset: 0x0004D8F0
		// (set) Token: 0x06000D84 RID: 3460 RVA: 0x0004F724 File Offset: 0x0004D924
		public unsafe Hashtable _rowsOrder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NewDiffgramGen.NativeFieldInfoPtr__rowsOrder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NewDiffgramGen.NativeFieldInfoPtr__rowsOrder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06000D85 RID: 3461 RVA: 0x0004F74C File Offset: 0x0004D94C
		// (set) Token: 0x06000D86 RID: 3462 RVA: 0x0004F780 File Offset: 0x0004D980
		public unsafe ArrayList _tables
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NewDiffgramGen.NativeFieldInfoPtr__tables);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NewDiffgramGen.NativeFieldInfoPtr__tables), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06000D87 RID: 3463 RVA: 0x0004F7A8 File Offset: 0x0004D9A8
		// (set) Token: 0x06000D88 RID: 3464 RVA: 0x0004F7D0 File Offset: 0x0004D9D0
		public unsafe bool _writeHierarchy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NewDiffgramGen.NativeFieldInfoPtr__writeHierarchy);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NewDiffgramGen.NativeFieldInfoPtr__writeHierarchy)) = value;
			}
		}

		// Token: 0x04000B0F RID: 2831
		private static readonly IntPtr NativeFieldInfoPtr__doc;

		// Token: 0x04000B10 RID: 2832
		private static readonly IntPtr NativeFieldInfoPtr__ds;

		// Token: 0x04000B11 RID: 2833
		private static readonly IntPtr NativeFieldInfoPtr__dt;

		// Token: 0x04000B12 RID: 2834
		private static readonly IntPtr NativeFieldInfoPtr__xmlw;

		// Token: 0x04000B13 RID: 2835
		private static readonly IntPtr NativeFieldInfoPtr__fBefore;

		// Token: 0x04000B14 RID: 2836
		private static readonly IntPtr NativeFieldInfoPtr__fErrors;

		// Token: 0x04000B15 RID: 2837
		private static readonly IntPtr NativeFieldInfoPtr__rowsOrder;

		// Token: 0x04000B16 RID: 2838
		private static readonly IntPtr NativeFieldInfoPtr__tables;

		// Token: 0x04000B17 RID: 2839
		private static readonly IntPtr NativeFieldInfoPtr__writeHierarchy;

		// Token: 0x04000B18 RID: 2840
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_DataSet_0;

		// Token: 0x04000B19 RID: 2841
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_DataTable_Boolean_0;

		// Token: 0x04000B1A RID: 2842
		private static readonly IntPtr NativeMethodInfoPtr_CreateTableHierarchy_Private_Void_DataTable_0;

		// Token: 0x04000B1B RID: 2843
		private static readonly IntPtr NativeMethodInfoPtr_DoAssignments_Private_Void_ArrayList_0;

		// Token: 0x04000B1C RID: 2844
		private static readonly IntPtr NativeMethodInfoPtr_EmptyData_Private_Boolean_0;

		// Token: 0x04000B1D RID: 2845
		private static readonly IntPtr NativeMethodInfoPtr_Save_Internal_Void_XmlWriter_0;

		// Token: 0x04000B1E RID: 2846
		private static readonly IntPtr NativeMethodInfoPtr_Save_Internal_Void_XmlWriter_DataTable_0;

		// Token: 0x04000B1F RID: 2847
		private static readonly IntPtr NativeMethodInfoPtr_GenerateTable_Private_Void_DataTable_0;

		// Token: 0x04000B20 RID: 2848
		private static readonly IntPtr NativeMethodInfoPtr_GenerateTableErrors_Private_Void_DataTable_0;

		// Token: 0x04000B21 RID: 2849
		private static readonly IntPtr NativeMethodInfoPtr_GenerateRow_Private_Void_DataRow_0;

		// Token: 0x04000B22 RID: 2850
		private static readonly IntPtr NativeMethodInfoPtr_GenerateColumn_Private_Void_DataRow_DataColumn_DataRowVersion_0;

		// Token: 0x04000B23 RID: 2851
		private static readonly IntPtr NativeMethodInfoPtr_QualifiedName_Internal_Static_String_String_String_0;
	}
}
