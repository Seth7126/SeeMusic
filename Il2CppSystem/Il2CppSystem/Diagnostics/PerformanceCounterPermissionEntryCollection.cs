using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x020003A0 RID: 928
	[Serializable]
	public class PerformanceCounterPermissionEntryCollection : CollectionBase
	{
		// Token: 0x060033D9 RID: 13273 RVA: 0x00107F88 File Offset: 0x00106188
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620330, XrefRangeEnd = 620333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PerformanceCounterPermissionEntryCollection()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PerformanceCounterPermissionEntryCollection>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerformanceCounterPermissionEntryCollection.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000FCF RID: 4047
		public unsafe PerformanceCounterPermissionEntry this[int index]
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620333, XrefRangeEnd = 620336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerformanceCounterPermissionEntryCollection.NativeMethodInfoPtr_get_Item_Public_get_PerformanceCounterPermissionEntry_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<PerformanceCounterPermissionEntry>(intPtr3) : null;
				}
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620336, XrefRangeEnd = 620339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerformanceCounterPermissionEntryCollection.NativeMethodInfoPtr_set_Item_Public_set_Void_Int32_PerformanceCounterPermissionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060033DC RID: 13276 RVA: 0x001080A8 File Offset: 0x001062A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620339, XrefRangeEnd = 620342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Add(PerformanceCounterPermissionEntry value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerformanceCounterPermissionEntryCollection.NativeMethodInfoPtr_Add_Public_Int32_PerformanceCounterPermissionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060033DD RID: 13277 RVA: 0x00108110 File Offset: 0x00106310
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620342, XrefRangeEnd = 620345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddRange(PerformanceCounterPermissionEntryCollection value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerformanceCounterPermissionEntryCollection.NativeMethodInfoPtr_AddRange_Public_Void_PerformanceCounterPermissionEntryCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060033DE RID: 13278 RVA: 0x0010816C File Offset: 0x0010636C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620345, XrefRangeEnd = 620348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddRange(Il2CppReferenceArray<PerformanceCounterPermissionEntry> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerformanceCounterPermissionEntryCollection.NativeMethodInfoPtr_AddRange_Public_Void_Il2CppReferenceArray_1_PerformanceCounterPermissionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060033DF RID: 13279 RVA: 0x001081C8 File Offset: 0x001063C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620348, XrefRangeEnd = 620351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Contains(PerformanceCounterPermissionEntry value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerformanceCounterPermissionEntryCollection.NativeMethodInfoPtr_Contains_Public_Boolean_PerformanceCounterPermissionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060033E0 RID: 13280 RVA: 0x00108230 File Offset: 0x00106430
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620351, XrefRangeEnd = 620354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyTo(Il2CppReferenceArray<PerformanceCounterPermissionEntry> array, int index)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerformanceCounterPermissionEntryCollection.NativeMethodInfoPtr_CopyTo_Public_Void_Il2CppReferenceArray_1_PerformanceCounterPermissionEntry_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060033E1 RID: 13281 RVA: 0x0010829C File Offset: 0x0010649C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620354, XrefRangeEnd = 620357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IndexOf(PerformanceCounterPermissionEntry value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerformanceCounterPermissionEntryCollection.NativeMethodInfoPtr_IndexOf_Public_Int32_PerformanceCounterPermissionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060033E2 RID: 13282 RVA: 0x00108304 File Offset: 0x00106504
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620357, XrefRangeEnd = 620360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Insert(int index, PerformanceCounterPermissionEntry value)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerformanceCounterPermissionEntryCollection.NativeMethodInfoPtr_Insert_Public_Void_Int32_PerformanceCounterPermissionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060033E3 RID: 13283 RVA: 0x00108370 File Offset: 0x00106570
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620360, XrefRangeEnd = 620363, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Remove(PerformanceCounterPermissionEntry value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerformanceCounterPermissionEntryCollection.NativeMethodInfoPtr_Remove_Public_Void_PerformanceCounterPermissionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060033E4 RID: 13284 RVA: 0x001083CC File Offset: 0x001065CC
		// Note: this type is marked as 'beforefieldinit'.
		static PerformanceCounterPermissionEntryCollection()
		{
			Il2CppClassPointerStore<PerformanceCounterPermissionEntryCollection>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "PerformanceCounterPermissionEntryCollection");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PerformanceCounterPermissionEntryCollection>.NativeClassPtr);
			PerformanceCounterPermissionEntryCollection.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerformanceCounterPermissionEntryCollection>.NativeClassPtr, 100669739);
			PerformanceCounterPermissionEntryCollection.NativeMethodInfoPtr_get_Item_Public_get_PerformanceCounterPermissionEntry_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerformanceCounterPermissionEntryCollection>.NativeClassPtr, 100669740);
			PerformanceCounterPermissionEntryCollection.NativeMethodInfoPtr_set_Item_Public_set_Void_Int32_PerformanceCounterPermissionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerformanceCounterPermissionEntryCollection>.NativeClassPtr, 100669741);
			PerformanceCounterPermissionEntryCollection.NativeMethodInfoPtr_Add_Public_Int32_PerformanceCounterPermissionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerformanceCounterPermissionEntryCollection>.NativeClassPtr, 100669742);
			PerformanceCounterPermissionEntryCollection.NativeMethodInfoPtr_AddRange_Public_Void_PerformanceCounterPermissionEntryCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerformanceCounterPermissionEntryCollection>.NativeClassPtr, 100669743);
			PerformanceCounterPermissionEntryCollection.NativeMethodInfoPtr_AddRange_Public_Void_Il2CppReferenceArray_1_PerformanceCounterPermissionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerformanceCounterPermissionEntryCollection>.NativeClassPtr, 100669744);
			PerformanceCounterPermissionEntryCollection.NativeMethodInfoPtr_Contains_Public_Boolean_PerformanceCounterPermissionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerformanceCounterPermissionEntryCollection>.NativeClassPtr, 100669745);
			PerformanceCounterPermissionEntryCollection.NativeMethodInfoPtr_CopyTo_Public_Void_Il2CppReferenceArray_1_PerformanceCounterPermissionEntry_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerformanceCounterPermissionEntryCollection>.NativeClassPtr, 100669746);
			PerformanceCounterPermissionEntryCollection.NativeMethodInfoPtr_IndexOf_Public_Int32_PerformanceCounterPermissionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerformanceCounterPermissionEntryCollection>.NativeClassPtr, 100669747);
			PerformanceCounterPermissionEntryCollection.NativeMethodInfoPtr_Insert_Public_Void_Int32_PerformanceCounterPermissionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerformanceCounterPermissionEntryCollection>.NativeClassPtr, 100669748);
			PerformanceCounterPermissionEntryCollection.NativeMethodInfoPtr_Remove_Public_Void_PerformanceCounterPermissionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerformanceCounterPermissionEntryCollection>.NativeClassPtr, 100669749);
		}

		// Token: 0x060033E5 RID: 13285 RVA: 0x000657EC File Offset: 0x000639EC
		public PerformanceCounterPermissionEntryCollection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002841 RID: 10305
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04002842 RID: 10306
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_PerformanceCounterPermissionEntry_Int32_0;

		// Token: 0x04002843 RID: 10307
		private static readonly IntPtr NativeMethodInfoPtr_set_Item_Public_set_Void_Int32_PerformanceCounterPermissionEntry_0;

		// Token: 0x04002844 RID: 10308
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Int32_PerformanceCounterPermissionEntry_0;

		// Token: 0x04002845 RID: 10309
		private static readonly IntPtr NativeMethodInfoPtr_AddRange_Public_Void_PerformanceCounterPermissionEntryCollection_0;

		// Token: 0x04002846 RID: 10310
		private static readonly IntPtr NativeMethodInfoPtr_AddRange_Public_Void_Il2CppReferenceArray_1_PerformanceCounterPermissionEntry_0;

		// Token: 0x04002847 RID: 10311
		private static readonly IntPtr NativeMethodInfoPtr_Contains_Public_Boolean_PerformanceCounterPermissionEntry_0;

		// Token: 0x04002848 RID: 10312
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Void_Il2CppReferenceArray_1_PerformanceCounterPermissionEntry_Int32_0;

		// Token: 0x04002849 RID: 10313
		private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Public_Int32_PerformanceCounterPermissionEntry_0;

		// Token: 0x0400284A RID: 10314
		private static readonly IntPtr NativeMethodInfoPtr_Insert_Public_Void_Int32_PerformanceCounterPermissionEntry_0;

		// Token: 0x0400284B RID: 10315
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Void_PerformanceCounterPermissionEntry_0;
	}
}
