using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Data
{
	// Token: 0x02000082 RID: 130
	public sealed class RelatedView : DataView
	{
		// Token: 0x06000AC5 RID: 2757 RVA: 0x0003FBBC File Offset: 0x0003DDBC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 696493, RefRangeEnd = 696494, XrefRangeStart = 696482, XrefRangeEnd = 696493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RelatedView(Il2CppReferenceArray<DataColumn> columns, Il2CppReferenceArray<Object> values)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RelatedView>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(columns);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RelatedView.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_DataColumn_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AC6 RID: 2758 RVA: 0x0003FC38 File Offset: 0x0003DE38
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 696507, RefRangeEnd = 696508, XrefRangeStart = 696494, XrefRangeEnd = 696507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RelatedView(DataRowView parentRowView, DataKey parentKey, Il2CppReferenceArray<DataColumn> childKeyColumns)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RelatedView>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parentRowView);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(parentKey));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(childKeyColumns);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RelatedView.NativeMethodInfoPtr__ctor_Public_Void_DataRowView_DataKey_Il2CppReferenceArray_1_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AC7 RID: 2759 RVA: 0x0003FCD0 File Offset: 0x0003DED0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 696514, RefRangeEnd = 696516, XrefRangeStart = 696508, XrefRangeEnd = 696514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<Object> GetParentValues()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RelatedView.NativeMethodInfoPtr_GetParentValues_Private_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
		}

		// Token: 0x06000AC8 RID: 2760 RVA: 0x0003FD28 File Offset: 0x0003DF28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696516, XrefRangeEnd = 696522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Invoke(DataRow row, DataRowVersion version)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref version;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RelatedView.NativeMethodInfoPtr_Invoke_Public_Virtual_Final_New_Boolean_DataRow_DataRowVersion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AC9 RID: 2761 RVA: 0x0003FDA4 File Offset: 0x0003DFA4
		[CallerCount(941)]
		[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IFilter GetFilter()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RelatedView.NativeMethodInfoPtr_GetFilter_Internal_Virtual_IFilter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IFilter>(intPtr3) : null;
		}

		// Token: 0x06000ACA RID: 2762 RVA: 0x0003FDFC File Offset: 0x0003DFFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696522, XrefRangeEnd = 696525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override DataRowView AddNew()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RelatedView.NativeMethodInfoPtr_AddNew_Public_Virtual_DataRowView_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRowView>(intPtr3) : null;
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x0003FE54 File Offset: 0x0003E054
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696525, XrefRangeEnd = 696527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetIndex(string newSort, DataViewRowState newRowStates, IFilter newRowFilter)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RelatedView.NativeMethodInfoPtr_SetIndex_Internal_Virtual_Void_String_DataViewRowState_IFilter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000ACC RID: 2764 RVA: 0x0003FED8 File Offset: 0x0003E0D8
		// Note: this type is marked as 'beforefieldinit'.
		static RelatedView()
		{
			Il2CppClassPointerStore<RelatedView>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "RelatedView");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RelatedView>.NativeClassPtr);
			RelatedView.NativeFieldInfoPtr__parentKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RelatedView>.NativeClassPtr, "_parentKey");
			RelatedView.NativeFieldInfoPtr__childKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RelatedView>.NativeClassPtr, "_childKey");
			RelatedView.NativeFieldInfoPtr__parentRowView = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RelatedView>.NativeClassPtr, "_parentRowView");
			RelatedView.NativeFieldInfoPtr__filterValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RelatedView>.NativeClassPtr, "_filterValues");
			RelatedView.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_DataColumn_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RelatedView>.NativeClassPtr, 100664975);
			RelatedView.NativeMethodInfoPtr__ctor_Public_Void_DataRowView_DataKey_Il2CppReferenceArray_1_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RelatedView>.NativeClassPtr, 100664976);
			RelatedView.NativeMethodInfoPtr_GetParentValues_Private_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RelatedView>.NativeClassPtr, 100664977);
			RelatedView.NativeMethodInfoPtr_Invoke_Public_Virtual_Final_New_Boolean_DataRow_DataRowVersion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RelatedView>.NativeClassPtr, 100664978);
			RelatedView.NativeMethodInfoPtr_GetFilter_Internal_Virtual_IFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RelatedView>.NativeClassPtr, 100664979);
			RelatedView.NativeMethodInfoPtr_AddNew_Public_Virtual_DataRowView_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RelatedView>.NativeClassPtr, 100664980);
			RelatedView.NativeMethodInfoPtr_SetIndex_Internal_Virtual_Void_String_DataViewRowState_IFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RelatedView>.NativeClassPtr, 100664981);
		}

		// Token: 0x06000ACD RID: 2765 RVA: 0x0003FFE4 File Offset: 0x0003E1E4
		public RelatedView(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000ACE RID: 2766 RVA: 0x0003FFF0 File Offset: 0x0003E1F0
		// (set) Token: 0x06000ACF RID: 2767 RVA: 0x00040024 File Offset: 0x0003E224
		public unsafe Nullable<DataKey> _parentKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RelatedView.NativeFieldInfoPtr__parentKey);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<DataKey>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RelatedView.NativeFieldInfoPtr__parentKey), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000AD0 RID: 2768 RVA: 0x0004004C File Offset: 0x0003E24C
		// (set) Token: 0x06000AD1 RID: 2769 RVA: 0x0004007E File Offset: 0x0003E27E
		public DataKey _childKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RelatedView.NativeFieldInfoPtr__childKey);
				return new DataKey(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DataKey>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RelatedView.NativeFieldInfoPtr__childKey), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DataKey>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06000AD2 RID: 2770 RVA: 0x000400B4 File Offset: 0x0003E2B4
		// (set) Token: 0x06000AD3 RID: 2771 RVA: 0x000400E8 File Offset: 0x0003E2E8
		public unsafe DataRowView _parentRowView
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RelatedView.NativeFieldInfoPtr__parentRowView);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataRowView>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RelatedView.NativeFieldInfoPtr__parentRowView), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000AD4 RID: 2772 RVA: 0x00040110 File Offset: 0x0003E310
		// (set) Token: 0x06000AD5 RID: 2773 RVA: 0x00040144 File Offset: 0x0003E344
		public unsafe Il2CppReferenceArray<Object> _filterValues
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RelatedView.NativeFieldInfoPtr__filterValues);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RelatedView.NativeFieldInfoPtr__filterValues), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000912 RID: 2322
		private static readonly IntPtr NativeFieldInfoPtr__parentKey;

		// Token: 0x04000913 RID: 2323
		private static readonly IntPtr NativeFieldInfoPtr__childKey;

		// Token: 0x04000914 RID: 2324
		private static readonly IntPtr NativeFieldInfoPtr__parentRowView;

		// Token: 0x04000915 RID: 2325
		private static readonly IntPtr NativeFieldInfoPtr__filterValues;

		// Token: 0x04000916 RID: 2326
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_DataColumn_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04000917 RID: 2327
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DataRowView_DataKey_Il2CppReferenceArray_1_DataColumn_0;

		// Token: 0x04000918 RID: 2328
		private static readonly IntPtr NativeMethodInfoPtr_GetParentValues_Private_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04000919 RID: 2329
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_Final_New_Boolean_DataRow_DataRowVersion_0;

		// Token: 0x0400091A RID: 2330
		private static readonly IntPtr NativeMethodInfoPtr_GetFilter_Internal_Virtual_IFilter_0;

		// Token: 0x0400091B RID: 2331
		private static readonly IntPtr NativeMethodInfoPtr_AddNew_Public_Virtual_DataRowView_0;

		// Token: 0x0400091C RID: 2332
		private static readonly IntPtr NativeMethodInfoPtr_SetIndex_Internal_Virtual_Void_String_DataViewRowState_IFilter_0;
	}
}
