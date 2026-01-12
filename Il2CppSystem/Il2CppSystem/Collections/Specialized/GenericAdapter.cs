using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Collections.Specialized
{
	// Token: 0x02000328 RID: 808
	public class GenericAdapter : Object
	{
		// Token: 0x06002E73 RID: 11891 RVA: 0x000E9B38 File Offset: 0x000E7D38
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GenericAdapter(StringDictionary stringDictionary)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GenericAdapter>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stringDictionary);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter.NativeMethodInfoPtr__ctor_Internal_Void_StringDictionary_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002E74 RID: 11892 RVA: 0x000E9B9C File Offset: 0x000E7D9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 616966, XrefRangeEnd = 616974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Add(string key, string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter.NativeMethodInfoPtr_Add_Public_Virtual_Final_New_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002E75 RID: 11893 RVA: 0x000E9C10 File Offset: 0x000E7E10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 616974, XrefRangeEnd = 616975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool ContainsKey(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter.NativeMethodInfoPtr_ContainsKey_Public_Virtual_Final_New_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E76 RID: 11894 RVA: 0x000E9C78 File Offset: 0x000E7E78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 616975, XrefRangeEnd = 616976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter.NativeMethodInfoPtr_Clear_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000E52 RID: 3666
		// (get) Token: 0x06002E77 RID: 11895 RVA: 0x000E9CBC File Offset: 0x000E7EBC
		public unsafe virtual int Count
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E53 RID: 3667
		public unsafe virtual string this[string key]
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 616976, XrefRangeEnd = 616990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter.NativeMethodInfoPtr_get_Item_Public_Virtual_Final_New_get_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter.NativeMethodInfoPtr_set_Item_Public_Virtual_Final_New_set_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000E54 RID: 3668
		// (get) Token: 0x06002E7A RID: 11898 RVA: 0x000E9DE4 File Offset: 0x000E7FE4
		public unsafe virtual ICollection<string> Keys
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 616990, XrefRangeEnd = 616996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter.NativeMethodInfoPtr_get_Keys_Public_Virtual_Final_New_get_ICollection_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection<string>>(intPtr3) : null;
			}
		}

		// Token: 0x17000E55 RID: 3669
		// (get) Token: 0x06002E7B RID: 11899 RVA: 0x000E9E3C File Offset: 0x000E803C
		public unsafe virtual ICollection<string> Values
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 616996, XrefRangeEnd = 617002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter.NativeMethodInfoPtr_get_Values_Public_Virtual_Final_New_get_ICollection_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection<string>>(intPtr3) : null;
			}
		}

		// Token: 0x06002E7C RID: 11900 RVA: 0x000E9E94 File Offset: 0x000E8094
		[CallerCount(0)]
		public unsafe virtual bool Remove(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter.NativeMethodInfoPtr_Remove_Public_Virtual_Final_New_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E7D RID: 11901 RVA: 0x000E9EFC File Offset: 0x000E80FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 617002, XrefRangeEnd = 617003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool TryGetValue(string key, out string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(GenericAdapter.NativeMethodInfoPtr_TryGetValue_Public_Virtual_Final_New_Boolean_String_byref_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			value = IL2CPP.Il2CppStringToManaged(intPtr);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06002E7E RID: 11902 RVA: 0x000E9F8C File Offset: 0x000E818C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 617003, XrefRangeEnd = 617006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_String___Add(KeyValuePair<string, string> item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(item));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter.NativeMethodInfoPtr_System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_String___Add_Private_Virtual_Final_New_Void_KeyValuePair_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002E7F RID: 11903 RVA: 0x000E9FEC File Offset: 0x000E81EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 617006, XrefRangeEnd = 617010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_String___Contains(KeyValuePair<string, string> item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(item));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter.NativeMethodInfoPtr_System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_String___Contains_Private_Virtual_Final_New_Boolean_KeyValuePair_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E80 RID: 11904 RVA: 0x000EA058 File Offset: 0x000E8258
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 617010, XrefRangeEnd = 617035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_String___CopyTo(Il2CppReferenceArray<KeyValuePair<string, string>> array, int arrayIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arrayIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter.NativeMethodInfoPtr_System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_String___CopyTo_Private_Virtual_Final_New_Void_Il2CppReferenceArray_1_KeyValuePair_2_String_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000E56 RID: 3670
		// (get) Token: 0x06002E81 RID: 11905 RVA: 0x000EA0C4 File Offset: 0x000E82C4
		public unsafe virtual bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.String>>.IsReadOnly
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter.NativeMethodInfoPtr_System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_String___get_IsReadOnly_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E82 RID: 11906 RVA: 0x000EA114 File Offset: 0x000E8314
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 617035, XrefRangeEnd = 617039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_String___Remove(KeyValuePair<string, string> item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(item));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter.NativeMethodInfoPtr_System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_String___Remove_Private_Virtual_Final_New_Boolean_KeyValuePair_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E83 RID: 11907 RVA: 0x000EA180 File Offset: 0x000E8380
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 617039, XrefRangeEnd = 617044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator System_Collections_IEnumerable_GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06002E84 RID: 11908 RVA: 0x000EA1D8 File Offset: 0x000E83D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator<KeyValuePair<string, string>> GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_KeyValuePair_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<KeyValuePair<string, string>>>(intPtr3) : null;
		}

		// Token: 0x06002E85 RID: 11909 RVA: 0x000EA230 File Offset: 0x000E8430
		// Note: this type is marked as 'beforefieldinit'.
		static GenericAdapter()
		{
			Il2CppClassPointerStore<GenericAdapter>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Collections.Specialized", "GenericAdapter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GenericAdapter>.NativeClassPtr);
			GenericAdapter.NativeFieldInfoPtr_m_stringDictionary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericAdapter>.NativeClassPtr, "m_stringDictionary");
			GenericAdapter.NativeFieldInfoPtr__values = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericAdapter>.NativeClassPtr, "_values");
			GenericAdapter.NativeFieldInfoPtr__keys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericAdapter>.NativeClassPtr, "_keys");
			GenericAdapter.NativeMethodInfoPtr__ctor_Internal_Void_StringDictionary_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter>.NativeClassPtr, 100668926);
			GenericAdapter.NativeMethodInfoPtr_Add_Public_Virtual_Final_New_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter>.NativeClassPtr, 100668927);
			GenericAdapter.NativeMethodInfoPtr_ContainsKey_Public_Virtual_Final_New_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter>.NativeClassPtr, 100668928);
			GenericAdapter.NativeMethodInfoPtr_Clear_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter>.NativeClassPtr, 100668929);
			GenericAdapter.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter>.NativeClassPtr, 100668930);
			GenericAdapter.NativeMethodInfoPtr_get_Item_Public_Virtual_Final_New_get_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter>.NativeClassPtr, 100668931);
			GenericAdapter.NativeMethodInfoPtr_set_Item_Public_Virtual_Final_New_set_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter>.NativeClassPtr, 100668932);
			GenericAdapter.NativeMethodInfoPtr_get_Keys_Public_Virtual_Final_New_get_ICollection_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter>.NativeClassPtr, 100668933);
			GenericAdapter.NativeMethodInfoPtr_get_Values_Public_Virtual_Final_New_get_ICollection_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter>.NativeClassPtr, 100668934);
			GenericAdapter.NativeMethodInfoPtr_Remove_Public_Virtual_Final_New_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter>.NativeClassPtr, 100668935);
			GenericAdapter.NativeMethodInfoPtr_TryGetValue_Public_Virtual_Final_New_Boolean_String_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter>.NativeClassPtr, 100668936);
			GenericAdapter.NativeMethodInfoPtr_System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_String___Add_Private_Virtual_Final_New_Void_KeyValuePair_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter>.NativeClassPtr, 100668937);
			GenericAdapter.NativeMethodInfoPtr_System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_String___Contains_Private_Virtual_Final_New_Boolean_KeyValuePair_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter>.NativeClassPtr, 100668938);
			GenericAdapter.NativeMethodInfoPtr_System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_String___CopyTo_Private_Virtual_Final_New_Void_Il2CppReferenceArray_1_KeyValuePair_2_String_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter>.NativeClassPtr, 100668939);
			GenericAdapter.NativeMethodInfoPtr_System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_String___get_IsReadOnly_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter>.NativeClassPtr, 100668940);
			GenericAdapter.NativeMethodInfoPtr_System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_String___Remove_Private_Virtual_Final_New_Boolean_KeyValuePair_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter>.NativeClassPtr, 100668941);
			GenericAdapter.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter>.NativeClassPtr, 100668942);
			GenericAdapter.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_KeyValuePair_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter>.NativeClassPtr, 100668943);
		}

		// Token: 0x06002E86 RID: 11910 RVA: 0x0000257C File Offset: 0x0000077C
		public GenericAdapter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E4F RID: 3663
		// (get) Token: 0x06002E87 RID: 11911 RVA: 0x000EA404 File Offset: 0x000E8604
		// (set) Token: 0x06002E88 RID: 11912 RVA: 0x000EA438 File Offset: 0x000E8638
		public unsafe StringDictionary m_stringDictionary
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericAdapter.NativeFieldInfoPtr_m_stringDictionary);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringDictionary>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericAdapter.NativeFieldInfoPtr_m_stringDictionary), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E50 RID: 3664
		// (get) Token: 0x06002E89 RID: 11913 RVA: 0x000EA460 File Offset: 0x000E8660
		// (set) Token: 0x06002E8A RID: 11914 RVA: 0x000EA494 File Offset: 0x000E8694
		public unsafe GenericAdapter.ICollectionToGenericCollectionAdapter _values
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericAdapter.NativeFieldInfoPtr__values);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GenericAdapter.ICollectionToGenericCollectionAdapter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericAdapter.NativeFieldInfoPtr__values), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E51 RID: 3665
		// (get) Token: 0x06002E8B RID: 11915 RVA: 0x000EA4BC File Offset: 0x000E86BC
		// (set) Token: 0x06002E8C RID: 11916 RVA: 0x000EA4F0 File Offset: 0x000E86F0
		public unsafe GenericAdapter.ICollectionToGenericCollectionAdapter _keys
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericAdapter.NativeFieldInfoPtr__keys);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GenericAdapter.ICollectionToGenericCollectionAdapter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericAdapter.NativeFieldInfoPtr__keys), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002426 RID: 9254
		private static readonly IntPtr NativeFieldInfoPtr_m_stringDictionary;

		// Token: 0x04002427 RID: 9255
		private static readonly IntPtr NativeFieldInfoPtr__values;

		// Token: 0x04002428 RID: 9256
		private static readonly IntPtr NativeFieldInfoPtr__keys;

		// Token: 0x04002429 RID: 9257
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_StringDictionary_0;

		// Token: 0x0400242A RID: 9258
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Virtual_Final_New_Void_String_String_0;

		// Token: 0x0400242B RID: 9259
		private static readonly IntPtr NativeMethodInfoPtr_ContainsKey_Public_Virtual_Final_New_Boolean_String_0;

		// Token: 0x0400242C RID: 9260
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400242D RID: 9261
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x0400242E RID: 9262
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_Virtual_Final_New_get_String_String_0;

		// Token: 0x0400242F RID: 9263
		private static readonly IntPtr NativeMethodInfoPtr_set_Item_Public_Virtual_Final_New_set_Void_String_String_0;

		// Token: 0x04002430 RID: 9264
		private static readonly IntPtr NativeMethodInfoPtr_get_Keys_Public_Virtual_Final_New_get_ICollection_1_String_0;

		// Token: 0x04002431 RID: 9265
		private static readonly IntPtr NativeMethodInfoPtr_get_Values_Public_Virtual_Final_New_get_ICollection_1_String_0;

		// Token: 0x04002432 RID: 9266
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Virtual_Final_New_Boolean_String_0;

		// Token: 0x04002433 RID: 9267
		private static readonly IntPtr NativeMethodInfoPtr_TryGetValue_Public_Virtual_Final_New_Boolean_String_byref_String_0;

		// Token: 0x04002434 RID: 9268
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_String___Add_Private_Virtual_Final_New_Void_KeyValuePair_2_String_String_0;

		// Token: 0x04002435 RID: 9269
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_String___Contains_Private_Virtual_Final_New_Boolean_KeyValuePair_2_String_String_0;

		// Token: 0x04002436 RID: 9270
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_String___CopyTo_Private_Virtual_Final_New_Void_Il2CppReferenceArray_1_KeyValuePair_2_String_String_Int32_0;

		// Token: 0x04002437 RID: 9271
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_String___get_IsReadOnly_Private_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04002438 RID: 9272
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_ICollection_System_Collections_Generic_KeyValuePair_System_String_System_String___Remove_Private_Virtual_Final_New_Boolean_KeyValuePair_2_String_String_0;

		// Token: 0x04002439 RID: 9273
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

		// Token: 0x0400243A RID: 9274
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_KeyValuePair_2_String_String_0;

		// Token: 0x02000329 RID: 809
		public enum KeyOrValue
		{
			// Token: 0x0400243C RID: 9276
			Key,
			// Token: 0x0400243D RID: 9277
			Value
		}

		// Token: 0x0200032A RID: 810
		public class ICollectionToGenericCollectionAdapter : Object
		{
			// Token: 0x06002E8D RID: 11917 RVA: 0x000EA518 File Offset: 0x000E8718
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 616886, XrefRangeEnd = 616888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ICollectionToGenericCollectionAdapter(StringDictionary source, GenericAdapter.KeyOrValue keyOrValue)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GenericAdapter.ICollectionToGenericCollectionAdapter>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keyOrValue;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter.ICollectionToGenericCollectionAdapter.NativeMethodInfoPtr__ctor_Public_Void_StringDictionary_KeyOrValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002E8E RID: 11918 RVA: 0x000EA590 File Offset: 0x000E8790
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 616888, XrefRangeEnd = 616889, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void Add(string item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(item);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter.ICollectionToGenericCollectionAdapter.NativeMethodInfoPtr_Add_Public_Virtual_Final_New_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002E8F RID: 11919 RVA: 0x000EA5EC File Offset: 0x000E87EC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void Clear()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter.ICollectionToGenericCollectionAdapter.NativeMethodInfoPtr_Clear_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002E90 RID: 11920 RVA: 0x000EA630 File Offset: 0x000E8830
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 616905, RefRangeEnd = 616908, XrefRangeStart = 616889, XrefRangeEnd = 616905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void ThrowNotSupportedException()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter.ICollectionToGenericCollectionAdapter.NativeMethodInfoPtr_ThrowNotSupportedException_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002E91 RID: 11921 RVA: 0x000EA674 File Offset: 0x000E8874
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 616908, XrefRangeEnd = 616909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool Contains(string item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(item);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter.ICollectionToGenericCollectionAdapter.NativeMethodInfoPtr_Contains_Public_Virtual_Final_New_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002E92 RID: 11922 RVA: 0x000EA6DC File Offset: 0x000E88DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 616909, XrefRangeEnd = 616913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void CopyTo(Il2CppStringArray array, int arrayIndex)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arrayIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter.ICollectionToGenericCollectionAdapter.NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Il2CppStringArray_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000E59 RID: 3673
			// (get) Token: 0x06002E93 RID: 11923 RVA: 0x000EA748 File Offset: 0x000E8948
			public unsafe virtual int Count
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter.ICollectionToGenericCollectionAdapter.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000E5A RID: 3674
			// (get) Token: 0x06002E94 RID: 11924 RVA: 0x000EA798 File Offset: 0x000E8998
			public unsafe virtual bool IsReadOnly
			{
				[CallerCount(21)]
				[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter.ICollectionToGenericCollectionAdapter.NativeMethodInfoPtr_get_IsReadOnly_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002E95 RID: 11925 RVA: 0x000EA7E8 File Offset: 0x000E89E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool Remove(string item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(item);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter.ICollectionToGenericCollectionAdapter.NativeMethodInfoPtr_Remove_Public_Virtual_Final_New_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002E96 RID: 11926 RVA: 0x000EA850 File Offset: 0x000E8A50
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 616913, XrefRangeEnd = 616914, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ICollection GetUnderlyingCollection()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter.ICollectionToGenericCollectionAdapter.NativeMethodInfoPtr_GetUnderlyingCollection_Private_ICollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection>(intPtr3) : null;
			}

			// Token: 0x06002E97 RID: 11927 RVA: 0x000EA8A8 File Offset: 0x000E8AA8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 616914, XrefRangeEnd = 616919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual IEnumerator<string> GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter.ICollectionToGenericCollectionAdapter.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<string>>(intPtr3) : null;
			}

			// Token: 0x06002E98 RID: 11928 RVA: 0x000EA900 File Offset: 0x000E8B00
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 616919, XrefRangeEnd = 616924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter.ICollectionToGenericCollectionAdapter.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x06002E99 RID: 11929 RVA: 0x000EA958 File Offset: 0x000E8B58
			// Note: this type is marked as 'beforefieldinit'.
			static ICollectionToGenericCollectionAdapter()
			{
				Il2CppClassPointerStore<GenericAdapter.ICollectionToGenericCollectionAdapter>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GenericAdapter>.NativeClassPtr, "ICollectionToGenericCollectionAdapter");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GenericAdapter.ICollectionToGenericCollectionAdapter>.NativeClassPtr);
				GenericAdapter.ICollectionToGenericCollectionAdapter.NativeFieldInfoPtr__internal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericAdapter.ICollectionToGenericCollectionAdapter>.NativeClassPtr, "_internal");
				GenericAdapter.ICollectionToGenericCollectionAdapter.NativeFieldInfoPtr__keyOrValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericAdapter.ICollectionToGenericCollectionAdapter>.NativeClassPtr, "_keyOrValue");
				GenericAdapter.ICollectionToGenericCollectionAdapter.NativeMethodInfoPtr__ctor_Public_Void_StringDictionary_KeyOrValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter.ICollectionToGenericCollectionAdapter>.NativeClassPtr, 100668944);
				GenericAdapter.ICollectionToGenericCollectionAdapter.NativeMethodInfoPtr_Add_Public_Virtual_Final_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter.ICollectionToGenericCollectionAdapter>.NativeClassPtr, 100668945);
				GenericAdapter.ICollectionToGenericCollectionAdapter.NativeMethodInfoPtr_Clear_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter.ICollectionToGenericCollectionAdapter>.NativeClassPtr, 100668946);
				GenericAdapter.ICollectionToGenericCollectionAdapter.NativeMethodInfoPtr_ThrowNotSupportedException_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter.ICollectionToGenericCollectionAdapter>.NativeClassPtr, 100668947);
				GenericAdapter.ICollectionToGenericCollectionAdapter.NativeMethodInfoPtr_Contains_Public_Virtual_Final_New_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter.ICollectionToGenericCollectionAdapter>.NativeClassPtr, 100668948);
				GenericAdapter.ICollectionToGenericCollectionAdapter.NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Il2CppStringArray_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter.ICollectionToGenericCollectionAdapter>.NativeClassPtr, 100668949);
				GenericAdapter.ICollectionToGenericCollectionAdapter.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter.ICollectionToGenericCollectionAdapter>.NativeClassPtr, 100668950);
				GenericAdapter.ICollectionToGenericCollectionAdapter.NativeMethodInfoPtr_get_IsReadOnly_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter.ICollectionToGenericCollectionAdapter>.NativeClassPtr, 100668951);
				GenericAdapter.ICollectionToGenericCollectionAdapter.NativeMethodInfoPtr_Remove_Public_Virtual_Final_New_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter.ICollectionToGenericCollectionAdapter>.NativeClassPtr, 100668952);
				GenericAdapter.ICollectionToGenericCollectionAdapter.NativeMethodInfoPtr_GetUnderlyingCollection_Private_ICollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter.ICollectionToGenericCollectionAdapter>.NativeClassPtr, 100668953);
				GenericAdapter.ICollectionToGenericCollectionAdapter.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter.ICollectionToGenericCollectionAdapter>.NativeClassPtr, 100668954);
				GenericAdapter.ICollectionToGenericCollectionAdapter.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter.ICollectionToGenericCollectionAdapter>.NativeClassPtr, 100668955);
			}

			// Token: 0x06002E9A RID: 11930 RVA: 0x0000257C File Offset: 0x0000077C
			public ICollectionToGenericCollectionAdapter(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000E57 RID: 3671
			// (get) Token: 0x06002E9B RID: 11931 RVA: 0x000EAA9C File Offset: 0x000E8C9C
			// (set) Token: 0x06002E9C RID: 11932 RVA: 0x000EAAD0 File Offset: 0x000E8CD0
			public unsafe StringDictionary _internal
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericAdapter.ICollectionToGenericCollectionAdapter.NativeFieldInfoPtr__internal);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringDictionary>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericAdapter.ICollectionToGenericCollectionAdapter.NativeFieldInfoPtr__internal), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000E58 RID: 3672
			// (get) Token: 0x06002E9D RID: 11933 RVA: 0x000EAAF8 File Offset: 0x000E8CF8
			// (set) Token: 0x06002E9E RID: 11934 RVA: 0x000EAB20 File Offset: 0x000E8D20
			public unsafe GenericAdapter.KeyOrValue _keyOrValue
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericAdapter.ICollectionToGenericCollectionAdapter.NativeFieldInfoPtr__keyOrValue);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericAdapter.ICollectionToGenericCollectionAdapter.NativeFieldInfoPtr__keyOrValue)) = value;
				}
			}

			// Token: 0x0400243E RID: 9278
			private static readonly IntPtr NativeFieldInfoPtr__internal;

			// Token: 0x0400243F RID: 9279
			private static readonly IntPtr NativeFieldInfoPtr__keyOrValue;

			// Token: 0x04002440 RID: 9280
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_StringDictionary_KeyOrValue_0;

			// Token: 0x04002441 RID: 9281
			private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Virtual_Final_New_Void_String_0;

			// Token: 0x04002442 RID: 9282
			private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Virtual_Final_New_Void_0;

			// Token: 0x04002443 RID: 9283
			private static readonly IntPtr NativeMethodInfoPtr_ThrowNotSupportedException_Public_Void_0;

			// Token: 0x04002444 RID: 9284
			private static readonly IntPtr NativeMethodInfoPtr_Contains_Public_Virtual_Final_New_Boolean_String_0;

			// Token: 0x04002445 RID: 9285
			private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Il2CppStringArray_Int32_0;

			// Token: 0x04002446 RID: 9286
			private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0;

			// Token: 0x04002447 RID: 9287
			private static readonly IntPtr NativeMethodInfoPtr_get_IsReadOnly_Public_Virtual_Final_New_get_Boolean_0;

			// Token: 0x04002448 RID: 9288
			private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Virtual_Final_New_Boolean_String_0;

			// Token: 0x04002449 RID: 9289
			private static readonly IntPtr NativeMethodInfoPtr_GetUnderlyingCollection_Private_ICollection_0;

			// Token: 0x0400244A RID: 9290
			private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_String_0;

			// Token: 0x0400244B RID: 9291
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

			// Token: 0x0200032B RID: 811
			[ObfuscatedName("System.Collections.Specialized.GenericAdapter/ICollectionToGenericCollectionAdapter/<GetEnumerator>d__14")]
			public sealed class _GetEnumerator_d__14 : Object
			{
				// Token: 0x06002E9F RID: 11935 RVA: 0x000EAB44 File Offset: 0x000E8D44
				[CallerCount(337)]
				[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe _GetEnumerator_d__14(int param_1)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref param_1;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06002EA0 RID: 11936 RVA: 0x000EABA4 File Offset: 0x000E8DA4
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 616849, XrefRangeEnd = 616852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void System_IDisposable_Dispose()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06002EA1 RID: 11937 RVA: 0x000EABE8 File Offset: 0x000E8DE8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 616852, XrefRangeEnd = 616875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe bool MoveNext()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06002EA2 RID: 11938 RVA: 0x000EAC38 File Offset: 0x000E8E38
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 616875, XrefRangeEnd = 616880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void __m__Finally1()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x17000E5F RID: 3679
				// (get) Token: 0x06002EA3 RID: 11939 RVA: 0x000EAC7C File Offset: 0x000E8E7C
				public unsafe string System.Collections.Generic.IEnumerator<System.String>.Current
				{
					[CallerCount(11)]
					[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_String__get_Current_Private_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return IL2CPP.Il2CppStringToManaged(intPtr);
					}
				}

				// Token: 0x06002EA4 RID: 11940 RVA: 0x000EACC8 File Offset: 0x000E8EC8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 616880, XrefRangeEnd = 616886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void System_Collections_IEnumerator_Reset()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x17000E60 RID: 3680
				// (get) Token: 0x06002EA5 RID: 11941 RVA: 0x000EAD0C File Offset: 0x000E8F0C
				public unsafe Object System.Collections.IEnumerator.Current
				{
					[CallerCount(11)]
					[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
					}
				}

				// Token: 0x06002EA6 RID: 11942 RVA: 0x000EAD64 File Offset: 0x000E8F64
				// Note: this type is marked as 'beforefieldinit'.
				static _GetEnumerator_d__14()
				{
					Il2CppClassPointerStore<GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GenericAdapter.ICollectionToGenericCollectionAdapter>.NativeClassPtr, "<GetEnumerator>d__14");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14>.NativeClassPtr);
					GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14>.NativeClassPtr, "<>1__state");
					GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14>.NativeClassPtr, "<>2__current");
					GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14.NativeFieldInfoPtr_field_Public_ICollectionToGenericCollectionAdapter_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14>.NativeClassPtr, "<>4__this");
					GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14.NativeFieldInfoPtr___7__wrap1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14>.NativeClassPtr, "<>7__wrap1");
					GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14>.NativeClassPtr, 100668956);
					GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14>.NativeClassPtr, 100668957);
					GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14>.NativeClassPtr, 100668958);
					GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14>.NativeClassPtr, 100668959);
					GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_String__get_Current_Private_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14>.NativeClassPtr, 100668960);
					GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14>.NativeClassPtr, 100668961);
					GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14>.NativeClassPtr, 100668962);
				}

				// Token: 0x06002EA7 RID: 11943 RVA: 0x0000257C File Offset: 0x0000077C
				public _GetEnumerator_d__14(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000E5B RID: 3675
				// (get) Token: 0x06002EA8 RID: 11944 RVA: 0x000EAE6C File Offset: 0x000E906C
				// (set) Token: 0x06002EA9 RID: 11945 RVA: 0x000EAE94 File Offset: 0x000E9094
				public unsafe int field_Private_Int32_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14.NativeFieldInfoPtr_field_Private_Int32_0);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
					}
				}

				// Token: 0x17000E5C RID: 3676
				// (get) Token: 0x06002EAA RID: 11946 RVA: 0x000EAEB8 File Offset: 0x000E90B8
				// (set) Token: 0x06002EAB RID: 11947 RVA: 0x000EAEE1 File Offset: 0x000E90E1
				public unsafe string field_Private_String_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14.NativeFieldInfoPtr_field_Private_String_0);
						return IL2CPP.Il2CppStringToManaged(*intPtr);
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
					}
				}

				// Token: 0x17000E5D RID: 3677
				// (get) Token: 0x06002EAC RID: 11948 RVA: 0x000EAF08 File Offset: 0x000E9108
				// (set) Token: 0x06002EAD RID: 11949 RVA: 0x000EAF3C File Offset: 0x000E913C
				public unsafe GenericAdapter.ICollectionToGenericCollectionAdapter field_Public_ICollectionToGenericCollectionAdapter_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14.NativeFieldInfoPtr_field_Public_ICollectionToGenericCollectionAdapter_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<GenericAdapter.ICollectionToGenericCollectionAdapter>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14.NativeFieldInfoPtr_field_Public_ICollectionToGenericCollectionAdapter_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000E5E RID: 3678
				// (get) Token: 0x06002EAE RID: 11950 RVA: 0x000EAF64 File Offset: 0x000E9164
				// (set) Token: 0x06002EAF RID: 11951 RVA: 0x000EAF98 File Offset: 0x000E9198
				public unsafe IEnumerator __7__wrap1
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14.NativeFieldInfoPtr___7__wrap1);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericAdapter.ICollectionToGenericCollectionAdapter._GetEnumerator_d__14.NativeFieldInfoPtr___7__wrap1), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x0400244C RID: 9292
				private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

				// Token: 0x0400244D RID: 9293
				private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

				// Token: 0x0400244E RID: 9294
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_ICollectionToGenericCollectionAdapter_0;

				// Token: 0x0400244F RID: 9295
				private static readonly IntPtr NativeFieldInfoPtr___7__wrap1;

				// Token: 0x04002450 RID: 9296
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

				// Token: 0x04002451 RID: 9297
				private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

				// Token: 0x04002452 RID: 9298
				private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

				// Token: 0x04002453 RID: 9299
				private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

				// Token: 0x04002454 RID: 9300
				private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_String__get_Current_Private_Virtual_Final_New_get_String_0;

				// Token: 0x04002455 RID: 9301
				private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

				// Token: 0x04002456 RID: 9302
				private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
			}
		}

		// Token: 0x0200032C RID: 812
		[ObfuscatedName("System.Collections.Specialized.GenericAdapter/<GetEnumerator>d__25")]
		public sealed class _GetEnumerator_d__25 : Object
		{
			// Token: 0x06002EB0 RID: 11952 RVA: 0x000EAFC0 File Offset: 0x000E91C0
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _GetEnumerator_d__25(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GenericAdapter._GetEnumerator_d__25>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter._GetEnumerator_d__25.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002EB1 RID: 11953 RVA: 0x000EB020 File Offset: 0x000E9220
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 616924, XrefRangeEnd = 616927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter._GetEnumerator_d__25.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002EB2 RID: 11954 RVA: 0x000EB064 File Offset: 0x000E9264
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 616927, XrefRangeEnd = 616952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter._GetEnumerator_d__25.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06002EB3 RID: 11955 RVA: 0x000EB0B4 File Offset: 0x000E92B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 616952, XrefRangeEnd = 616957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter._GetEnumerator_d__25.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000E65 RID: 3685
			// (get) Token: 0x06002EB4 RID: 11956 RVA: 0x000EB0F8 File Offset: 0x000E92F8
			public unsafe KeyValuePair<string, string> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.String>>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter._GetEnumerator_d__25.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Collections_Generic_KeyValuePair_System_String_System_String___get_Current_Private_Virtual_Final_New_get_KeyValuePair_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new KeyValuePair<string, string>(intPtr);
				}
			}

			// Token: 0x06002EB5 RID: 11957 RVA: 0x000EB144 File Offset: 0x000E9344
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 616957, XrefRangeEnd = 616963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter._GetEnumerator_d__25.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000E66 RID: 3686
			// (get) Token: 0x06002EB6 RID: 11958 RVA: 0x000EB188 File Offset: 0x000E9388
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 616963, XrefRangeEnd = 616966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAdapter._GetEnumerator_d__25.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06002EB7 RID: 11959 RVA: 0x000EB1E0 File Offset: 0x000E93E0
			// Note: this type is marked as 'beforefieldinit'.
			static _GetEnumerator_d__25()
			{
				Il2CppClassPointerStore<GenericAdapter._GetEnumerator_d__25>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GenericAdapter>.NativeClassPtr, "<GetEnumerator>d__25");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GenericAdapter._GetEnumerator_d__25>.NativeClassPtr);
				GenericAdapter._GetEnumerator_d__25.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericAdapter._GetEnumerator_d__25>.NativeClassPtr, "<>1__state");
				GenericAdapter._GetEnumerator_d__25.NativeFieldInfoPtr_field_Private_KeyValuePair_2_String_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericAdapter._GetEnumerator_d__25>.NativeClassPtr, "<>2__current");
				GenericAdapter._GetEnumerator_d__25.NativeFieldInfoPtr_field_Public_GenericAdapter_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericAdapter._GetEnumerator_d__25>.NativeClassPtr, "<>4__this");
				GenericAdapter._GetEnumerator_d__25.NativeFieldInfoPtr___7__wrap1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericAdapter._GetEnumerator_d__25>.NativeClassPtr, "<>7__wrap1");
				GenericAdapter._GetEnumerator_d__25.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter._GetEnumerator_d__25>.NativeClassPtr, 100668963);
				GenericAdapter._GetEnumerator_d__25.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter._GetEnumerator_d__25>.NativeClassPtr, 100668964);
				GenericAdapter._GetEnumerator_d__25.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter._GetEnumerator_d__25>.NativeClassPtr, 100668965);
				GenericAdapter._GetEnumerator_d__25.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter._GetEnumerator_d__25>.NativeClassPtr, 100668966);
				GenericAdapter._GetEnumerator_d__25.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Collections_Generic_KeyValuePair_System_String_System_String___get_Current_Private_Virtual_Final_New_get_KeyValuePair_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter._GetEnumerator_d__25>.NativeClassPtr, 100668967);
				GenericAdapter._GetEnumerator_d__25.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter._GetEnumerator_d__25>.NativeClassPtr, 100668968);
				GenericAdapter._GetEnumerator_d__25.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAdapter._GetEnumerator_d__25>.NativeClassPtr, 100668969);
			}

			// Token: 0x06002EB8 RID: 11960 RVA: 0x0000257C File Offset: 0x0000077C
			public _GetEnumerator_d__25(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000E61 RID: 3681
			// (get) Token: 0x06002EB9 RID: 11961 RVA: 0x000EB2E8 File Offset: 0x000E94E8
			// (set) Token: 0x06002EBA RID: 11962 RVA: 0x000EB310 File Offset: 0x000E9510
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericAdapter._GetEnumerator_d__25.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericAdapter._GetEnumerator_d__25.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17000E62 RID: 3682
			// (get) Token: 0x06002EBB RID: 11963 RVA: 0x000EB334 File Offset: 0x000E9534
			// (set) Token: 0x06002EBC RID: 11964 RVA: 0x000EB366 File Offset: 0x000E9566
			public KeyValuePair<string, string> field_Private_KeyValuePair_2_String_String_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericAdapter._GetEnumerator_d__25.NativeFieldInfoPtr_field_Private_KeyValuePair_2_String_String_0);
					return new KeyValuePair<string, string>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<KeyValuePair<string, string>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericAdapter._GetEnumerator_d__25.NativeFieldInfoPtr_field_Private_KeyValuePair_2_String_String_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<KeyValuePair<string, string>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000E63 RID: 3683
			// (get) Token: 0x06002EBD RID: 11965 RVA: 0x000EB39C File Offset: 0x000E959C
			// (set) Token: 0x06002EBE RID: 11966 RVA: 0x000EB3D0 File Offset: 0x000E95D0
			public unsafe GenericAdapter field_Public_GenericAdapter_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericAdapter._GetEnumerator_d__25.NativeFieldInfoPtr_field_Public_GenericAdapter_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GenericAdapter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericAdapter._GetEnumerator_d__25.NativeFieldInfoPtr_field_Public_GenericAdapter_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000E64 RID: 3684
			// (get) Token: 0x06002EBF RID: 11967 RVA: 0x000EB3F8 File Offset: 0x000E95F8
			// (set) Token: 0x06002EC0 RID: 11968 RVA: 0x000EB42C File Offset: 0x000E962C
			public unsafe IEnumerator __7__wrap1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericAdapter._GetEnumerator_d__25.NativeFieldInfoPtr___7__wrap1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericAdapter._GetEnumerator_d__25.NativeFieldInfoPtr___7__wrap1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04002457 RID: 9303
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04002458 RID: 9304
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_KeyValuePair_2_String_String_0;

			// Token: 0x04002459 RID: 9305
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_GenericAdapter_0;

			// Token: 0x0400245A RID: 9306
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap1;

			// Token: 0x0400245B RID: 9307
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400245C RID: 9308
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400245D RID: 9309
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400245E RID: 9310
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x0400245F RID: 9311
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Collections_Generic_KeyValuePair_System_String_System_String___get_Current_Private_Virtual_Final_New_get_KeyValuePair_2_String_String_0;

			// Token: 0x04002460 RID: 9312
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04002461 RID: 9313
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
