using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Data
{
	// Token: 0x0200003A RID: 58
	public sealed class DataRowCollection : InternalDataCollectionBase
	{
		// Token: 0x06000492 RID: 1170 RVA: 0x0001D4B0 File Offset: 0x0001B6B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 685246, RefRangeEnd = 685247, XrefRangeStart = 685233, XrefRangeEnd = 685246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataRowCollection(DataTable table)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataRowCollection>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowCollection.NativeMethodInfoPtr__ctor_Internal_Void_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000493 RID: 1171 RVA: 0x0001D514 File Offset: 0x0001B714
		public unsafe override int Count
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 685247, XrefRangeEnd = 685251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowCollection.NativeMethodInfoPtr_get_Count_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000110 RID: 272
		public unsafe DataRow this[int index]
		{
			[CallerCount(17)]
			[CachedScanResults(RefRangeStart = 685255, RefRangeEnd = 685272, XrefRangeStart = 685251, XrefRangeEnd = 685255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowCollection.NativeMethodInfoPtr_get_Item_Public_get_DataRow_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRow>(intPtr3) : null;
				}
			}
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x0001D5CC File Offset: 0x0001B7CC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 685274, RefRangeEnd = 685277, XrefRangeStart = 685272, XrefRangeEnd = 685274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(DataRow row)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowCollection.NativeMethodInfoPtr_Add_Public_Void_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x0001D628 File Offset: 0x0001B828
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 685286, RefRangeEnd = 685289, XrefRangeStart = 685277, XrefRangeEnd = 685286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DiffInsertAt(DataRow row, int pos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowCollection.NativeMethodInfoPtr_DiffInsertAt_Internal_Void_DataRow_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x0001D694 File Offset: 0x0001B894
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 685293, RefRangeEnd = 685296, XrefRangeStart = 685289, XrefRangeEnd = 685293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IndexOf(DataRow row)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowCollection.NativeMethodInfoPtr_IndexOf_Public_Int32_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x0001D6FC File Offset: 0x0001B8FC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 685299, RefRangeEnd = 685301, XrefRangeStart = 685296, XrefRangeEnd = 685299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataRow AddWithColumnEvents(Il2CppReferenceArray<Object> values = null)
		{
			if (values == null)
			{
				values = new Il2CppReferenceArray<Object>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(values);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowCollection.NativeMethodInfoPtr_AddWithColumnEvents_Internal_DataRow_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRow>(intPtr3) : null;
			}
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x0001D780 File Offset: 0x0001B980
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 685306, RefRangeEnd = 685308, XrefRangeStart = 685301, XrefRangeEnd = 685306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ArrayAdd(DataRow row)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowCollection.NativeMethodInfoPtr_ArrayAdd_Internal_Void_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x0001D7DC File Offset: 0x0001B9DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 685308, XrefRangeEnd = 685313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ArrayInsert(DataRow row, int pos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowCollection.NativeMethodInfoPtr_ArrayInsert_Internal_Void_DataRow_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x0001D848 File Offset: 0x0001BA48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 685317, RefRangeEnd = 685318, XrefRangeStart = 685313, XrefRangeEnd = 685317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ArrayClear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowCollection.NativeMethodInfoPtr_ArrayClear_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x0001D88C File Offset: 0x0001BA8C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 685326, RefRangeEnd = 685327, XrefRangeStart = 685318, XrefRangeEnd = 685326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ArrayRemove(DataRow row)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowCollection.NativeMethodInfoPtr_ArrayRemove_Internal_Void_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x0001D8E8 File Offset: 0x0001BAE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 685327, XrefRangeEnd = 685331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void CopyTo(Array ar, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ar);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowCollection.NativeMethodInfoPtr_CopyTo_Public_Virtual_Void_Array_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x0001D954 File Offset: 0x0001BB54
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 685335, RefRangeEnd = 685336, XrefRangeStart = 685331, XrefRangeEnd = 685335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyTo(Il2CppReferenceArray<DataRow> array, int index)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowCollection.NativeMethodInfoPtr_CopyTo_Public_Void_Il2CppReferenceArray_1_DataRow_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x0001D9C0 File Offset: 0x0001BBC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 685336, XrefRangeEnd = 685340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerator GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowCollection.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x0001DA16 File Offset: 0x0001BC16
		public DataRow AddWithColumnEvents(params Object[] values)
		{
			return this.AddWithColumnEvents(new Il2CppReferenceArray<Object>(values));
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x0001DA28 File Offset: 0x0001BC28
		// Note: this type is marked as 'beforefieldinit'.
		static DataRowCollection()
		{
			Il2CppClassPointerStore<DataRowCollection>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "DataRowCollection");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DataRowCollection>.NativeClassPtr);
			DataRowCollection.NativeFieldInfoPtr__table = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRowCollection>.NativeClassPtr, "_table");
			DataRowCollection.NativeFieldInfoPtr__list = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRowCollection>.NativeClassPtr, "_list");
			DataRowCollection.NativeFieldInfoPtr__nullInList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRowCollection>.NativeClassPtr, "_nullInList");
			DataRowCollection.NativeMethodInfoPtr__ctor_Internal_Void_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowCollection>.NativeClassPtr, 100664090);
			DataRowCollection.NativeMethodInfoPtr_get_Count_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowCollection>.NativeClassPtr, 100664091);
			DataRowCollection.NativeMethodInfoPtr_get_Item_Public_get_DataRow_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowCollection>.NativeClassPtr, 100664092);
			DataRowCollection.NativeMethodInfoPtr_Add_Public_Void_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowCollection>.NativeClassPtr, 100664093);
			DataRowCollection.NativeMethodInfoPtr_DiffInsertAt_Internal_Void_DataRow_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowCollection>.NativeClassPtr, 100664094);
			DataRowCollection.NativeMethodInfoPtr_IndexOf_Public_Int32_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowCollection>.NativeClassPtr, 100664095);
			DataRowCollection.NativeMethodInfoPtr_AddWithColumnEvents_Internal_DataRow_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowCollection>.NativeClassPtr, 100664096);
			DataRowCollection.NativeMethodInfoPtr_ArrayAdd_Internal_Void_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowCollection>.NativeClassPtr, 100664097);
			DataRowCollection.NativeMethodInfoPtr_ArrayInsert_Internal_Void_DataRow_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowCollection>.NativeClassPtr, 100664098);
			DataRowCollection.NativeMethodInfoPtr_ArrayClear_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowCollection>.NativeClassPtr, 100664099);
			DataRowCollection.NativeMethodInfoPtr_ArrayRemove_Internal_Void_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowCollection>.NativeClassPtr, 100664100);
			DataRowCollection.NativeMethodInfoPtr_CopyTo_Public_Virtual_Void_Array_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowCollection>.NativeClassPtr, 100664101);
			DataRowCollection.NativeMethodInfoPtr_CopyTo_Public_Void_Il2CppReferenceArray_1_DataRow_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowCollection>.NativeClassPtr, 100664102);
			DataRowCollection.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowCollection>.NativeClassPtr, 100664103);
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x00005F8C File Offset: 0x0000418C
		public DataRowCollection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060004A3 RID: 1187 RVA: 0x0001DBAC File Offset: 0x0001BDAC
		// (set) Token: 0x060004A4 RID: 1188 RVA: 0x0001DBE0 File Offset: 0x0001BDE0
		public unsafe DataTable _table
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRowCollection.NativeFieldInfoPtr__table);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRowCollection.NativeFieldInfoPtr__table), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060004A5 RID: 1189 RVA: 0x0001DC08 File Offset: 0x0001BE08
		// (set) Token: 0x060004A6 RID: 1190 RVA: 0x0001DC3C File Offset: 0x0001BE3C
		public unsafe DataRowCollection.DataRowTree _list
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRowCollection.NativeFieldInfoPtr__list);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataRowCollection.DataRowTree>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRowCollection.NativeFieldInfoPtr__list), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060004A7 RID: 1191 RVA: 0x0001DC64 File Offset: 0x0001BE64
		// (set) Token: 0x060004A8 RID: 1192 RVA: 0x0001DC8C File Offset: 0x0001BE8C
		public unsafe int _nullInList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRowCollection.NativeFieldInfoPtr__nullInList);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRowCollection.NativeFieldInfoPtr__nullInList)) = value;
			}
		}

		// Token: 0x040003C2 RID: 962
		private static readonly IntPtr NativeFieldInfoPtr__table;

		// Token: 0x040003C3 RID: 963
		private static readonly IntPtr NativeFieldInfoPtr__list;

		// Token: 0x040003C4 RID: 964
		private static readonly IntPtr NativeFieldInfoPtr__nullInList;

		// Token: 0x040003C5 RID: 965
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_DataTable_0;

		// Token: 0x040003C6 RID: 966
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_Virtual_get_Int32_0;

		// Token: 0x040003C7 RID: 967
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_DataRow_Int32_0;

		// Token: 0x040003C8 RID: 968
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Void_DataRow_0;

		// Token: 0x040003C9 RID: 969
		private static readonly IntPtr NativeMethodInfoPtr_DiffInsertAt_Internal_Void_DataRow_Int32_0;

		// Token: 0x040003CA RID: 970
		private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Public_Int32_DataRow_0;

		// Token: 0x040003CB RID: 971
		private static readonly IntPtr NativeMethodInfoPtr_AddWithColumnEvents_Internal_DataRow_Il2CppReferenceArray_1_Object_0;

		// Token: 0x040003CC RID: 972
		private static readonly IntPtr NativeMethodInfoPtr_ArrayAdd_Internal_Void_DataRow_0;

		// Token: 0x040003CD RID: 973
		private static readonly IntPtr NativeMethodInfoPtr_ArrayInsert_Internal_Void_DataRow_Int32_0;

		// Token: 0x040003CE RID: 974
		private static readonly IntPtr NativeMethodInfoPtr_ArrayClear_Internal_Void_0;

		// Token: 0x040003CF RID: 975
		private static readonly IntPtr NativeMethodInfoPtr_ArrayRemove_Internal_Void_DataRow_0;

		// Token: 0x040003D0 RID: 976
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Virtual_Void_Array_Int32_0;

		// Token: 0x040003D1 RID: 977
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Void_Il2CppReferenceArray_1_DataRow_Int32_0;

		// Token: 0x040003D2 RID: 978
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_IEnumerator_0;

		// Token: 0x0200003B RID: 59
		public sealed class DataRowTree : RBTree<DataRow>
		{
			// Token: 0x060004A9 RID: 1193 RVA: 0x0001DCB0 File Offset: 0x0001BEB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 685224, XrefRangeEnd = 685227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DataRowTree()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataRowCollection.DataRowTree>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowCollection.DataRowTree.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060004AA RID: 1194 RVA: 0x0001DCFC File Offset: 0x0001BEFC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 685227, XrefRangeEnd = 685230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int CompareNode(DataRow record1, DataRow record2)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(record1);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(record2);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowCollection.DataRowTree.NativeMethodInfoPtr_CompareNode_Protected_Virtual_Int32_DataRow_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060004AB RID: 1195 RVA: 0x0001DD7C File Offset: 0x0001BF7C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 685230, XrefRangeEnd = 685233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int CompareSateliteTreeNode(DataRow record1, DataRow record2)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(record1);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(record2);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowCollection.DataRowTree.NativeMethodInfoPtr_CompareSateliteTreeNode_Protected_Virtual_Int32_DataRow_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060004AC RID: 1196 RVA: 0x0001DDFC File Offset: 0x0001BFFC
			// Note: this type is marked as 'beforefieldinit'.
			static DataRowTree()
			{
				Il2CppClassPointerStore<DataRowCollection.DataRowTree>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DataRowCollection>.NativeClassPtr, "DataRowTree");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DataRowCollection.DataRowTree>.NativeClassPtr);
				DataRowCollection.DataRowTree.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowCollection.DataRowTree>.NativeClassPtr, 100664104);
				DataRowCollection.DataRowTree.NativeMethodInfoPtr_CompareNode_Protected_Virtual_Int32_DataRow_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowCollection.DataRowTree>.NativeClassPtr, 100664105);
				DataRowCollection.DataRowTree.NativeMethodInfoPtr_CompareSateliteTreeNode_Protected_Virtual_Int32_DataRow_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowCollection.DataRowTree>.NativeClassPtr, 100664106);
			}

			// Token: 0x060004AD RID: 1197 RVA: 0x0001DE63 File Offset: 0x0001C063
			public DataRowTree(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040003D3 RID: 979
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

			// Token: 0x040003D4 RID: 980
			private static readonly IntPtr NativeMethodInfoPtr_CompareNode_Protected_Virtual_Int32_DataRow_DataRow_0;

			// Token: 0x040003D5 RID: 981
			private static readonly IntPtr NativeMethodInfoPtr_CompareSateliteTreeNode_Protected_Virtual_Int32_DataRow_DataRow_0;
		}
	}
}
