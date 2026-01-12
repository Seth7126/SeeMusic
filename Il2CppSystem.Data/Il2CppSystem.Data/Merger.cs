using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Data
{
	// Token: 0x02000074 RID: 116
	public sealed class Merger : Object
	{
		// Token: 0x060009E6 RID: 2534 RVA: 0x0003AB38 File Offset: 0x00038D38
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 695708, RefRangeEnd = 695709, XrefRangeStart = 695706, XrefRangeEnd = 695708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Merger(DataSet dataSet, bool preserveChanges, MissingSchemaAction missingSchemaAction)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Merger>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dataSet);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref preserveChanges;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref missingSchemaAction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Merger.NativeMethodInfoPtr__ctor_Internal_Void_DataSet_Boolean_MissingSchemaAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009E7 RID: 2535 RVA: 0x0003ABC0 File Offset: 0x00038DC0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 695711, RefRangeEnd = 695712, XrefRangeStart = 695709, XrefRangeEnd = 695711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Merger(DataTable dataTable, bool preserveChanges, MissingSchemaAction missingSchemaAction)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Merger>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dataTable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref preserveChanges;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref missingSchemaAction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Merger.NativeMethodInfoPtr__ctor_Internal_Void_DataTable_Boolean_MissingSchemaAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009E8 RID: 2536 RVA: 0x0003AC48 File Offset: 0x00038E48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 695834, RefRangeEnd = 695835, XrefRangeStart = 695712, XrefRangeEnd = 695834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MergeDataSet(DataSet source)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Merger.NativeMethodInfoPtr_MergeDataSet_Internal_Void_DataSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060009E9 RID: 2537 RVA: 0x0003ACA4 File Offset: 0x00038EA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 695849, RefRangeEnd = 695850, XrefRangeStart = 695835, XrefRangeEnd = 695849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MergeTable(DataTable src)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(src);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Merger.NativeMethodInfoPtr_MergeTable_Internal_Void_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060009EA RID: 2538 RVA: 0x0003AD00 File Offset: 0x00038F00
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 695889, RefRangeEnd = 695890, XrefRangeStart = 695850, XrefRangeEnd = 695889, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MergeTable(DataTable src, DataTable dst)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(src);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dst);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Merger.NativeMethodInfoPtr_MergeTable_Private_Void_DataTable_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009EB RID: 2539 RVA: 0x0003AD74 File Offset: 0x00038F74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 695960, RefRangeEnd = 695961, XrefRangeStart = 695890, XrefRangeEnd = 695960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataTable MergeSchema(DataTable table)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Merger.NativeMethodInfoPtr_MergeSchema_Private_DataTable_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr3) : null;
			}
		}

		// Token: 0x060009EC RID: 2540 RVA: 0x0003ADE4 File Offset: 0x00038FE4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 695964, RefRangeEnd = 695966, XrefRangeStart = 695961, XrefRangeEnd = 695964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MergeTableData(DataTable src)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(src);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Merger.NativeMethodInfoPtr_MergeTableData_Private_Void_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060009ED RID: 2541 RVA: 0x0003AE40 File Offset: 0x00039040
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 695966, XrefRangeEnd = 695969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MergeConstraints(DataSet source)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Merger.NativeMethodInfoPtr_MergeConstraints_Private_Void_DataSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060009EE RID: 2542 RVA: 0x0003AE9C File Offset: 0x0003909C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 695986, RefRangeEnd = 695988, XrefRangeStart = 695969, XrefRangeEnd = 695986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MergeConstraints(DataTable table)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Merger.NativeMethodInfoPtr_MergeConstraints_Private_Void_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060009EF RID: 2543 RVA: 0x0003AEF8 File Offset: 0x000390F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 696069, RefRangeEnd = 696070, XrefRangeStart = 695988, XrefRangeEnd = 696069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MergeRelation(DataRelation relation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(relation);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Merger.NativeMethodInfoPtr_MergeRelation_Private_Void_DataRelation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060009F0 RID: 2544 RVA: 0x0003AF54 File Offset: 0x00039154
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 696082, RefRangeEnd = 696088, XrefRangeStart = 696070, XrefRangeEnd = 696082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MergeExtendedProperties(PropertyCollection src, PropertyCollection dst)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(src);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dst);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Merger.NativeMethodInfoPtr_MergeExtendedProperties_Private_Void_PropertyCollection_PropertyCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009F1 RID: 2545 RVA: 0x0003AFC8 File Offset: 0x000391C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696088, XrefRangeEnd = 696096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataKey GetSrcKey(DataTable src, DataTable dst)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(src);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dst);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Merger.NativeMethodInfoPtr_GetSrcKey_Private_DataKey_DataTable_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new DataKey(intPtr);
		}

		// Token: 0x060009F2 RID: 2546 RVA: 0x0003B044 File Offset: 0x00039244
		// Note: this type is marked as 'beforefieldinit'.
		static Merger()
		{
			Il2CppClassPointerStore<Merger>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "Merger");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Merger>.NativeClassPtr);
			Merger.NativeFieldInfoPtr__dataSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Merger>.NativeClassPtr, "_dataSet");
			Merger.NativeFieldInfoPtr__dataTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Merger>.NativeClassPtr, "_dataTable");
			Merger.NativeFieldInfoPtr__preserveChanges = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Merger>.NativeClassPtr, "_preserveChanges");
			Merger.NativeFieldInfoPtr__missingSchemaAction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Merger>.NativeClassPtr, "_missingSchemaAction");
			Merger.NativeFieldInfoPtr__isStandAlonetable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Merger>.NativeClassPtr, "_isStandAlonetable");
			Merger.NativeFieldInfoPtr__IgnoreNSforTableLookup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Merger>.NativeClassPtr, "_IgnoreNSforTableLookup");
			Merger.NativeMethodInfoPtr__ctor_Internal_Void_DataSet_Boolean_MissingSchemaAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Merger>.NativeClassPtr, 100664857);
			Merger.NativeMethodInfoPtr__ctor_Internal_Void_DataTable_Boolean_MissingSchemaAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Merger>.NativeClassPtr, 100664858);
			Merger.NativeMethodInfoPtr_MergeDataSet_Internal_Void_DataSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Merger>.NativeClassPtr, 100664859);
			Merger.NativeMethodInfoPtr_MergeTable_Internal_Void_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Merger>.NativeClassPtr, 100664860);
			Merger.NativeMethodInfoPtr_MergeTable_Private_Void_DataTable_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Merger>.NativeClassPtr, 100664861);
			Merger.NativeMethodInfoPtr_MergeSchema_Private_DataTable_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Merger>.NativeClassPtr, 100664862);
			Merger.NativeMethodInfoPtr_MergeTableData_Private_Void_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Merger>.NativeClassPtr, 100664863);
			Merger.NativeMethodInfoPtr_MergeConstraints_Private_Void_DataSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Merger>.NativeClassPtr, 100664864);
			Merger.NativeMethodInfoPtr_MergeConstraints_Private_Void_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Merger>.NativeClassPtr, 100664865);
			Merger.NativeMethodInfoPtr_MergeRelation_Private_Void_DataRelation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Merger>.NativeClassPtr, 100664866);
			Merger.NativeMethodInfoPtr_MergeExtendedProperties_Private_Void_PropertyCollection_PropertyCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Merger>.NativeClassPtr, 100664867);
			Merger.NativeMethodInfoPtr_GetSrcKey_Private_DataKey_DataTable_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Merger>.NativeClassPtr, 100664868);
		}

		// Token: 0x060009F3 RID: 2547 RVA: 0x000022B0 File Offset: 0x000004B0
		public Merger(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x060009F4 RID: 2548 RVA: 0x0003B1DC File Offset: 0x000393DC
		// (set) Token: 0x060009F5 RID: 2549 RVA: 0x0003B210 File Offset: 0x00039410
		public unsafe DataSet _dataSet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Merger.NativeFieldInfoPtr__dataSet);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataSet>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Merger.NativeFieldInfoPtr__dataSet), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x060009F6 RID: 2550 RVA: 0x0003B238 File Offset: 0x00039438
		// (set) Token: 0x060009F7 RID: 2551 RVA: 0x0003B26C File Offset: 0x0003946C
		public unsafe DataTable _dataTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Merger.NativeFieldInfoPtr__dataTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Merger.NativeFieldInfoPtr__dataTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x060009F8 RID: 2552 RVA: 0x0003B294 File Offset: 0x00039494
		// (set) Token: 0x060009F9 RID: 2553 RVA: 0x0003B2BC File Offset: 0x000394BC
		public unsafe bool _preserveChanges
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Merger.NativeFieldInfoPtr__preserveChanges);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Merger.NativeFieldInfoPtr__preserveChanges)) = value;
			}
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x060009FA RID: 2554 RVA: 0x0003B2E0 File Offset: 0x000394E0
		// (set) Token: 0x060009FB RID: 2555 RVA: 0x0003B308 File Offset: 0x00039508
		public unsafe MissingSchemaAction _missingSchemaAction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Merger.NativeFieldInfoPtr__missingSchemaAction);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Merger.NativeFieldInfoPtr__missingSchemaAction)) = value;
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x060009FC RID: 2556 RVA: 0x0003B32C File Offset: 0x0003952C
		// (set) Token: 0x060009FD RID: 2557 RVA: 0x0003B354 File Offset: 0x00039554
		public unsafe bool _isStandAlonetable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Merger.NativeFieldInfoPtr__isStandAlonetable);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Merger.NativeFieldInfoPtr__isStandAlonetable)) = value;
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x060009FE RID: 2558 RVA: 0x0003B378 File Offset: 0x00039578
		// (set) Token: 0x060009FF RID: 2559 RVA: 0x0003B3A0 File Offset: 0x000395A0
		public unsafe bool _IgnoreNSforTableLookup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Merger.NativeFieldInfoPtr__IgnoreNSforTableLookup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Merger.NativeFieldInfoPtr__IgnoreNSforTableLookup)) = value;
			}
		}

		// Token: 0x0400084F RID: 2127
		private static readonly IntPtr NativeFieldInfoPtr__dataSet;

		// Token: 0x04000850 RID: 2128
		private static readonly IntPtr NativeFieldInfoPtr__dataTable;

		// Token: 0x04000851 RID: 2129
		private static readonly IntPtr NativeFieldInfoPtr__preserveChanges;

		// Token: 0x04000852 RID: 2130
		private static readonly IntPtr NativeFieldInfoPtr__missingSchemaAction;

		// Token: 0x04000853 RID: 2131
		private static readonly IntPtr NativeFieldInfoPtr__isStandAlonetable;

		// Token: 0x04000854 RID: 2132
		private static readonly IntPtr NativeFieldInfoPtr__IgnoreNSforTableLookup;

		// Token: 0x04000855 RID: 2133
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_DataSet_Boolean_MissingSchemaAction_0;

		// Token: 0x04000856 RID: 2134
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_DataTable_Boolean_MissingSchemaAction_0;

		// Token: 0x04000857 RID: 2135
		private static readonly IntPtr NativeMethodInfoPtr_MergeDataSet_Internal_Void_DataSet_0;

		// Token: 0x04000858 RID: 2136
		private static readonly IntPtr NativeMethodInfoPtr_MergeTable_Internal_Void_DataTable_0;

		// Token: 0x04000859 RID: 2137
		private static readonly IntPtr NativeMethodInfoPtr_MergeTable_Private_Void_DataTable_DataTable_0;

		// Token: 0x0400085A RID: 2138
		private static readonly IntPtr NativeMethodInfoPtr_MergeSchema_Private_DataTable_DataTable_0;

		// Token: 0x0400085B RID: 2139
		private static readonly IntPtr NativeMethodInfoPtr_MergeTableData_Private_Void_DataTable_0;

		// Token: 0x0400085C RID: 2140
		private static readonly IntPtr NativeMethodInfoPtr_MergeConstraints_Private_Void_DataSet_0;

		// Token: 0x0400085D RID: 2141
		private static readonly IntPtr NativeMethodInfoPtr_MergeConstraints_Private_Void_DataTable_0;

		// Token: 0x0400085E RID: 2142
		private static readonly IntPtr NativeMethodInfoPtr_MergeRelation_Private_Void_DataRelation_0;

		// Token: 0x0400085F RID: 2143
		private static readonly IntPtr NativeMethodInfoPtr_MergeExtendedProperties_Private_Void_PropertyCollection_PropertyCollection_0;

		// Token: 0x04000860 RID: 2144
		private static readonly IntPtr NativeMethodInfoPtr_GetSrcKey_Private_DataKey_DataTable_DataTable_0;
	}
}
