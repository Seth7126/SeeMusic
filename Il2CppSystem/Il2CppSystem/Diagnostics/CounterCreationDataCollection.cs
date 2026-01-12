using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x0200036A RID: 874
	[Serializable]
	public class CounterCreationDataCollection : CollectionBase
	{
		// Token: 0x06003239 RID: 12857 RVA: 0x000FE9E4 File Offset: 0x000FCBE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619374, XrefRangeEnd = 619377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CounterCreationDataCollection()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CounterCreationDataCollection>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CounterCreationDataCollection.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600323A RID: 12858 RVA: 0x000FEA30 File Offset: 0x000FCC30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619377, XrefRangeEnd = 619380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CounterCreationDataCollection(CounterCreationDataCollection value)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CounterCreationDataCollection>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CounterCreationDataCollection.NativeMethodInfoPtr__ctor_Public_Void_CounterCreationDataCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600323B RID: 12859 RVA: 0x000FEA94 File Offset: 0x000FCC94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619380, XrefRangeEnd = 619383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CounterCreationDataCollection(Il2CppReferenceArray<CounterCreationData> value)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CounterCreationDataCollection>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CounterCreationDataCollection.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_CounterCreationData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000F6E RID: 3950
		public unsafe CounterCreationData this[int index]
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619383, XrefRangeEnd = 619386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CounterCreationDataCollection.NativeMethodInfoPtr_get_Item_Public_get_CounterCreationData_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<CounterCreationData>(intPtr3) : null;
				}
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619386, XrefRangeEnd = 619389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CounterCreationDataCollection.NativeMethodInfoPtr_set_Item_Public_set_Void_Int32_CounterCreationData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600323E RID: 12862 RVA: 0x000FEBCC File Offset: 0x000FCDCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619389, XrefRangeEnd = 619392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Add(CounterCreationData value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CounterCreationDataCollection.NativeMethodInfoPtr_Add_Public_Int32_CounterCreationData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600323F RID: 12863 RVA: 0x000FEC34 File Offset: 0x000FCE34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619392, XrefRangeEnd = 619395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddRange(CounterCreationDataCollection value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CounterCreationDataCollection.NativeMethodInfoPtr_AddRange_Public_Void_CounterCreationDataCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003240 RID: 12864 RVA: 0x000FEC90 File Offset: 0x000FCE90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619395, XrefRangeEnd = 619398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddRange(Il2CppReferenceArray<CounterCreationData> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CounterCreationDataCollection.NativeMethodInfoPtr_AddRange_Public_Void_Il2CppReferenceArray_1_CounterCreationData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003241 RID: 12865 RVA: 0x000FECEC File Offset: 0x000FCEEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619398, XrefRangeEnd = 619401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Contains(CounterCreationData value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CounterCreationDataCollection.NativeMethodInfoPtr_Contains_Public_Boolean_CounterCreationData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003242 RID: 12866 RVA: 0x000FED54 File Offset: 0x000FCF54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619401, XrefRangeEnd = 619404, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyTo(Il2CppReferenceArray<CounterCreationData> array, int index)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CounterCreationDataCollection.NativeMethodInfoPtr_CopyTo_Public_Void_Il2CppReferenceArray_1_CounterCreationData_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003243 RID: 12867 RVA: 0x000FEDC0 File Offset: 0x000FCFC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619404, XrefRangeEnd = 619407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IndexOf(CounterCreationData value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CounterCreationDataCollection.NativeMethodInfoPtr_IndexOf_Public_Int32_CounterCreationData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003244 RID: 12868 RVA: 0x000FEE28 File Offset: 0x000FD028
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619407, XrefRangeEnd = 619410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Insert(int index, CounterCreationData value)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CounterCreationDataCollection.NativeMethodInfoPtr_Insert_Public_Void_Int32_CounterCreationData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003245 RID: 12869 RVA: 0x000FEE94 File Offset: 0x000FD094
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619410, XrefRangeEnd = 619413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Remove(CounterCreationData value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CounterCreationDataCollection.NativeMethodInfoPtr_Remove_Public_Virtual_New_Void_CounterCreationData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003246 RID: 12870 RVA: 0x000FEEF8 File Offset: 0x000FD0F8
		// Note: this type is marked as 'beforefieldinit'.
		static CounterCreationDataCollection()
		{
			Il2CppClassPointerStore<CounterCreationDataCollection>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "CounterCreationDataCollection");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CounterCreationDataCollection>.NativeClassPtr);
			CounterCreationDataCollection.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CounterCreationDataCollection>.NativeClassPtr, 100669428);
			CounterCreationDataCollection.NativeMethodInfoPtr__ctor_Public_Void_CounterCreationDataCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CounterCreationDataCollection>.NativeClassPtr, 100669429);
			CounterCreationDataCollection.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_CounterCreationData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CounterCreationDataCollection>.NativeClassPtr, 100669430);
			CounterCreationDataCollection.NativeMethodInfoPtr_get_Item_Public_get_CounterCreationData_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CounterCreationDataCollection>.NativeClassPtr, 100669431);
			CounterCreationDataCollection.NativeMethodInfoPtr_set_Item_Public_set_Void_Int32_CounterCreationData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CounterCreationDataCollection>.NativeClassPtr, 100669432);
			CounterCreationDataCollection.NativeMethodInfoPtr_Add_Public_Int32_CounterCreationData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CounterCreationDataCollection>.NativeClassPtr, 100669433);
			CounterCreationDataCollection.NativeMethodInfoPtr_AddRange_Public_Void_CounterCreationDataCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CounterCreationDataCollection>.NativeClassPtr, 100669434);
			CounterCreationDataCollection.NativeMethodInfoPtr_AddRange_Public_Void_Il2CppReferenceArray_1_CounterCreationData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CounterCreationDataCollection>.NativeClassPtr, 100669435);
			CounterCreationDataCollection.NativeMethodInfoPtr_Contains_Public_Boolean_CounterCreationData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CounterCreationDataCollection>.NativeClassPtr, 100669436);
			CounterCreationDataCollection.NativeMethodInfoPtr_CopyTo_Public_Void_Il2CppReferenceArray_1_CounterCreationData_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CounterCreationDataCollection>.NativeClassPtr, 100669437);
			CounterCreationDataCollection.NativeMethodInfoPtr_IndexOf_Public_Int32_CounterCreationData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CounterCreationDataCollection>.NativeClassPtr, 100669438);
			CounterCreationDataCollection.NativeMethodInfoPtr_Insert_Public_Void_Int32_CounterCreationData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CounterCreationDataCollection>.NativeClassPtr, 100669439);
			CounterCreationDataCollection.NativeMethodInfoPtr_Remove_Public_Virtual_New_Void_CounterCreationData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CounterCreationDataCollection>.NativeClassPtr, 100669440);
		}

		// Token: 0x06003247 RID: 12871 RVA: 0x000657EC File Offset: 0x000639EC
		public CounterCreationDataCollection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040026CF RID: 9935
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040026D0 RID: 9936
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CounterCreationDataCollection_0;

		// Token: 0x040026D1 RID: 9937
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_CounterCreationData_0;

		// Token: 0x040026D2 RID: 9938
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_CounterCreationData_Int32_0;

		// Token: 0x040026D3 RID: 9939
		private static readonly IntPtr NativeMethodInfoPtr_set_Item_Public_set_Void_Int32_CounterCreationData_0;

		// Token: 0x040026D4 RID: 9940
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Int32_CounterCreationData_0;

		// Token: 0x040026D5 RID: 9941
		private static readonly IntPtr NativeMethodInfoPtr_AddRange_Public_Void_CounterCreationDataCollection_0;

		// Token: 0x040026D6 RID: 9942
		private static readonly IntPtr NativeMethodInfoPtr_AddRange_Public_Void_Il2CppReferenceArray_1_CounterCreationData_0;

		// Token: 0x040026D7 RID: 9943
		private static readonly IntPtr NativeMethodInfoPtr_Contains_Public_Boolean_CounterCreationData_0;

		// Token: 0x040026D8 RID: 9944
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Void_Il2CppReferenceArray_1_CounterCreationData_Int32_0;

		// Token: 0x040026D9 RID: 9945
		private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Public_Int32_CounterCreationData_0;

		// Token: 0x040026DA RID: 9946
		private static readonly IntPtr NativeMethodInfoPtr_Insert_Public_Void_Int32_CounterCreationData_0;

		// Token: 0x040026DB RID: 9947
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Virtual_New_Void_CounterCreationData_0;
	}
}
