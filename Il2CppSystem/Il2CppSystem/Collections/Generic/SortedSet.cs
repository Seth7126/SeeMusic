using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Collections.Generic
{
	// Token: 0x0200034C RID: 844
	[Serializable]
	public class SortedSet<T> : Object
	{
		// Token: 0x060030CB RID: 12491 RVA: 0x000F7568 File Offset: 0x000F5768
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 618592, XrefRangeEnd = 618594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SortedSet()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060030CC RID: 12492 RVA: 0x000F75B4 File Offset: 0x000F57B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 618594, XrefRangeEnd = 618597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SortedSet(IComparer<T> comparer)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(comparer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.NativeMethodInfoPtr__ctor_Public_Void_IComparer_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060030CD RID: 12493 RVA: 0x000F7618 File Offset: 0x000F5818
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 618597, XrefRangeEnd = 618599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SortedSet(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060030CE RID: 12494 RVA: 0x000F7698 File Offset: 0x000F5898
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 618599, XrefRangeEnd = 618603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool InOrderTreeWalk(TreeWalkPredicate<T> action)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SortedSet<T>.NativeMethodInfoPtr_InOrderTreeWalk_Internal_Virtual_New_Boolean_TreeWalkPredicate_1_T_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000F25 RID: 3877
		// (get) Token: 0x060030CF RID: 12495 RVA: 0x000F770C File Offset: 0x000F590C
		public unsafe virtual int Count
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000F26 RID: 3878
		// (get) Token: 0x060030D0 RID: 12496 RVA: 0x000F775C File Offset: 0x000F595C
		public unsafe virtual bool System.Collections.Generic.ICollection<T>.IsReadOnly
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.NativeMethodInfoPtr_System_Collections_Generic_ICollection_T__get_IsReadOnly_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000F27 RID: 3879
		// (get) Token: 0x060030D1 RID: 12497 RVA: 0x000F77AC File Offset: 0x000F59AC
		public unsafe virtual bool System.Collections.ICollection.IsSynchronized
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.NativeMethodInfoPtr_System_Collections_ICollection_get_IsSynchronized_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000F28 RID: 3880
		// (get) Token: 0x060030D2 RID: 12498 RVA: 0x000F77FC File Offset: 0x000F59FC
		public unsafe virtual Object System.Collections.ICollection.SyncRoot
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 618603, XrefRangeEnd = 618608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.NativeMethodInfoPtr_System_Collections_ICollection_get_SyncRoot_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060030D3 RID: 12499 RVA: 0x000F7854 File Offset: 0x000F5A54
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void VersionCheck()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SortedSet<T>.NativeMethodInfoPtr_VersionCheck_Internal_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060030D4 RID: 12500 RVA: 0x000F78A4 File Offset: 0x000F5AA4
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsWithinRange(T item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = item;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref item;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SortedSet<T>.NativeMethodInfoPtr_IsWithinRange_Internal_Virtual_New_Boolean_T_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x060030D5 RID: 12501 RVA: 0x000F7954 File Offset: 0x000F5B54
		[CallerCount(0)]
		public unsafe virtual bool Add(T item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = item;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref item;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.NativeMethodInfoPtr_Add_Public_Virtual_Final_New_Boolean_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x060030D6 RID: 12502 RVA: 0x000F79FC File Offset: 0x000F5BFC
		[CallerCount(0)]
		public unsafe virtual void System_Collections_Generic_ICollection_T__Add(T item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = item;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref item;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.NativeMethodInfoPtr_System_Collections_Generic_ICollection_T__Add_Private_Virtual_Final_New_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x060030D7 RID: 12503 RVA: 0x000F7A94 File Offset: 0x000F5C94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 618608, XrefRangeEnd = 618615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool AddIfNotPresent(T item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = item;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref item;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SortedSet<T>.NativeMethodInfoPtr_AddIfNotPresent_Internal_Virtual_New_Boolean_T_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x060030D8 RID: 12504 RVA: 0x000F7B44 File Offset: 0x000F5D44
		[CallerCount(0)]
		public unsafe virtual bool Remove(T item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = item;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref item;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.NativeMethodInfoPtr_Remove_Public_Virtual_Final_New_Boolean_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x060030D9 RID: 12505 RVA: 0x000F7BEC File Offset: 0x000F5DEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 618615, XrefRangeEnd = 618624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool DoRemove(T item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = item;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref item;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SortedSet<T>.NativeMethodInfoPtr_DoRemove_Internal_Virtual_New_Boolean_T_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x060030DA RID: 12506 RVA: 0x000F7C9C File Offset: 0x000F5E9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 618624, XrefRangeEnd = 618625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SortedSet<T>.NativeMethodInfoPtr_Clear_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060030DB RID: 12507 RVA: 0x000F7CEC File Offset: 0x000F5EEC
		[CallerCount(0)]
		public unsafe virtual bool Contains(T item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = item;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref item;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SortedSet<T>.NativeMethodInfoPtr_Contains_Public_Virtual_New_Boolean_T_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x060030DC RID: 12508 RVA: 0x000F7D9C File Offset: 0x000F5F9C
		[CallerCount(0)]
		public unsafe virtual void CopyTo(Il2CppArrayBase<T> array, int index)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Il2CppArrayBase_1_T_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060030DD RID: 12509 RVA: 0x000F7E08 File Offset: 0x000F6008
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 618625, XrefRangeEnd = 618781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyTo(Il2CppArrayBase<T> array, int index, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.NativeMethodInfoPtr_CopyTo_Public_Void_Il2CppArrayBase_1_T_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060030DE RID: 12510 RVA: 0x000F7E88 File Offset: 0x000F6088
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 618781, XrefRangeEnd = 618797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_Collections_ICollection_CopyTo(Array array, int index)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.NativeMethodInfoPtr_System_Collections_ICollection_CopyTo_Private_Virtual_Final_New_Void_Array_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060030DF RID: 12511 RVA: 0x000F7EF4 File Offset: 0x000F60F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 618797, XrefRangeEnd = 618798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SortedSet<T>.Enumerator GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.NativeMethodInfoPtr_GetEnumerator_Public_Enumerator_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new SortedSet<T>.Enumerator(intPtr);
		}

		// Token: 0x060030E0 RID: 12512 RVA: 0x000F7F40 File Offset: 0x000F6140
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 618798, XrefRangeEnd = 618800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator<T> System_Collections_Generic_IEnumerable_T__GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_T__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<T>>(intPtr3) : null;
		}

		// Token: 0x060030E1 RID: 12513 RVA: 0x000F7F98 File Offset: 0x000F6198
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator System_Collections_IEnumerable_GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060030E2 RID: 12514 RVA: 0x000F7FF0 File Offset: 0x000F61F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 618800, XrefRangeEnd = 618805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InsertionBalance(SortedSet<T>.Node current, ref SortedSet<T>.Node parent, SortedSet<T>.Node grandParent, SortedSet<T>.Node greatGrandParent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(current);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(parent);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(grandParent);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(greatGrandParent);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.NativeMethodInfoPtr_InsertionBalance_Private_Void_Node_T_byref_Node_T_Node_T_Node_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			parent = ((intPtr4 == 0) ? null : new SortedSet.Node(intPtr4));
		}

		// Token: 0x060030E3 RID: 12515 RVA: 0x000F80B4 File Offset: 0x000F62B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 618805, XrefRangeEnd = 618806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReplaceChildOrRoot(SortedSet<T>.Node parent, SortedSet<T>.Node child, SortedSet<T>.Node newChild)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(child);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newChild);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.NativeMethodInfoPtr_ReplaceChildOrRoot_Private_Void_Node_T_Node_T_Node_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060030E4 RID: 12516 RVA: 0x000F8140 File Offset: 0x000F6340
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 618806, XrefRangeEnd = 618809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReplaceNode(SortedSet<T>.Node match, SortedSet<T>.Node parentOfMatch, SortedSet<T>.Node successor, SortedSet<T>.Node parentOfSuccessor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(match);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parentOfMatch);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(successor);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parentOfSuccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.NativeMethodInfoPtr_ReplaceNode_Private_Void_Node_T_Node_T_Node_T_Node_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060030E5 RID: 12517 RVA: 0x000F81E4 File Offset: 0x000F63E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 618809, XrefRangeEnd = 618813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual SortedSet<T>.Node FindNode(T item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = item;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref item;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SortedSet<T>.NativeMethodInfoPtr_FindNode_Internal_Virtual_New_Node_T_T_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr2;
				return (intPtr4 != 0) ? Il2CppObjectPool.Get<SortedSet<T>.Node>(intPtr4) : null;
			}
		}

		// Token: 0x060030E6 RID: 12518 RVA: 0x000F829C File Offset: 0x000F649C
		[CallerCount(0)]
		public unsafe void UpdateVersion()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.NativeMethodInfoPtr_UpdateVersion_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060030E7 RID: 12519 RVA: 0x000F82E0 File Offset: 0x000F64E0
		[CallerCount(0)]
		public unsafe virtual void System_Runtime_Serialization_ISerializable_GetObjectData(SerializationInfo info, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060030E8 RID: 12520 RVA: 0x000F8358 File Offset: 0x000F6558
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 618813, XrefRangeEnd = 618834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SortedSet<T>.NativeMethodInfoPtr_GetObjectData_Protected_Virtual_New_Void_SerializationInfo_StreamingContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060030E9 RID: 12521 RVA: 0x000F83DC File Offset: 0x000F65DC
		[CallerCount(0)]
		public unsafe virtual void System_Runtime_Serialization_IDeserializationCallback_OnDeserialization(Object sender)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.NativeMethodInfoPtr_System_Runtime_Serialization_IDeserializationCallback_OnDeserialization_Private_Virtual_Final_New_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060030EA RID: 12522 RVA: 0x000F8438 File Offset: 0x000F6638
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 618834, XrefRangeEnd = 618864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnDeserialization(Object sender)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SortedSet<T>.NativeMethodInfoPtr_OnDeserialization_Protected_Virtual_New_Void_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060030EB RID: 12523 RVA: 0x000F849C File Offset: 0x000F669C
		[CallerCount(0)]
		public unsafe static int Log2(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.NativeMethodInfoPtr_Log2_Private_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060030EC RID: 12524 RVA: 0x000F84F0 File Offset: 0x000F66F0
		// Note: this type is marked as 'beforefieldinit'.
		static SortedSet()
		{
			Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("System.dll", "System.Collections.Generic", "SortedSet`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr);
			SortedSet<T>.NativeFieldInfoPtr_root = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, "root");
			SortedSet<T>.NativeFieldInfoPtr_comparer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, "comparer");
			SortedSet<T>.NativeFieldInfoPtr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, "count");
			SortedSet<T>.NativeFieldInfoPtr_version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, "version");
			SortedSet<T>.NativeFieldInfoPtr__syncRoot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, "_syncRoot");
			SortedSet<T>.NativeFieldInfoPtr_siInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, "siInfo");
			SortedSet<T>.NativeFieldInfoPtr_ComparerName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, "ComparerName");
			SortedSet<T>.NativeFieldInfoPtr_CountName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, "CountName");
			SortedSet<T>.NativeFieldInfoPtr_ItemsName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, "ItemsName");
			SortedSet<T>.NativeFieldInfoPtr_VersionName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, "VersionName");
			SortedSet<T>.NativeFieldInfoPtr_TreeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, "TreeName");
			SortedSet<T>.NativeFieldInfoPtr_NodeValueName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, "NodeValueName");
			SortedSet<T>.NativeFieldInfoPtr_EnumStartName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, "EnumStartName");
			SortedSet<T>.NativeFieldInfoPtr_ReverseName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, "ReverseName");
			SortedSet<T>.NativeFieldInfoPtr_EnumVersionName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, "EnumVersionName");
			SortedSet<T>.NativeFieldInfoPtr_MinName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, "MinName");
			SortedSet<T>.NativeFieldInfoPtr_MaxName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, "MaxName");
			SortedSet<T>.NativeFieldInfoPtr_LowerBoundActiveName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, "LowerBoundActiveName");
			SortedSet<T>.NativeFieldInfoPtr_UpperBoundActiveName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, "UpperBoundActiveName");
			SortedSet<T>.NativeFieldInfoPtr_StackAllocThreshold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, "StackAllocThreshold");
			SortedSet<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, 100669260);
			SortedSet<T>.NativeMethodInfoPtr__ctor_Public_Void_IComparer_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, 100669261);
			SortedSet<T>.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, 100669262);
			SortedSet<T>.NativeMethodInfoPtr_InOrderTreeWalk_Internal_Virtual_New_Boolean_TreeWalkPredicate_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, 100669263);
			SortedSet<T>.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, 100669264);
			SortedSet<T>.NativeMethodInfoPtr_System_Collections_Generic_ICollection_T__get_IsReadOnly_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, 100669265);
			SortedSet<T>.NativeMethodInfoPtr_System_Collections_ICollection_get_IsSynchronized_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, 100669266);
			SortedSet<T>.NativeMethodInfoPtr_System_Collections_ICollection_get_SyncRoot_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, 100669267);
			SortedSet<T>.NativeMethodInfoPtr_VersionCheck_Internal_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, 100669268);
			SortedSet<T>.NativeMethodInfoPtr_IsWithinRange_Internal_Virtual_New_Boolean_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, 100669269);
			SortedSet<T>.NativeMethodInfoPtr_Add_Public_Virtual_Final_New_Boolean_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, 100669270);
			SortedSet<T>.NativeMethodInfoPtr_System_Collections_Generic_ICollection_T__Add_Private_Virtual_Final_New_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, 100669271);
			SortedSet<T>.NativeMethodInfoPtr_AddIfNotPresent_Internal_Virtual_New_Boolean_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, 100669272);
			SortedSet<T>.NativeMethodInfoPtr_Remove_Public_Virtual_Final_New_Boolean_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, 100669273);
			SortedSet<T>.NativeMethodInfoPtr_DoRemove_Internal_Virtual_New_Boolean_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, 100669274);
			SortedSet<T>.NativeMethodInfoPtr_Clear_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, 100669275);
			SortedSet<T>.NativeMethodInfoPtr_Contains_Public_Virtual_New_Boolean_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, 100669276);
			SortedSet<T>.NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Il2CppArrayBase_1_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, 100669277);
			SortedSet<T>.NativeMethodInfoPtr_CopyTo_Public_Void_Il2CppArrayBase_1_T_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, 100669278);
			SortedSet<T>.NativeMethodInfoPtr_System_Collections_ICollection_CopyTo_Private_Virtual_Final_New_Void_Array_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, 100669279);
			SortedSet<T>.NativeMethodInfoPtr_GetEnumerator_Public_Enumerator_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, 100669280);
			SortedSet<T>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_T__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, 100669281);
			SortedSet<T>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, 100669282);
			SortedSet<T>.NativeMethodInfoPtr_InsertionBalance_Private_Void_Node_T_byref_Node_T_Node_T_Node_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, 100669283);
			SortedSet<T>.NativeMethodInfoPtr_ReplaceChildOrRoot_Private_Void_Node_T_Node_T_Node_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, 100669284);
			SortedSet<T>.NativeMethodInfoPtr_ReplaceNode_Private_Void_Node_T_Node_T_Node_T_Node_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, 100669285);
			SortedSet<T>.NativeMethodInfoPtr_FindNode_Internal_Virtual_New_Node_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, 100669286);
			SortedSet<T>.NativeMethodInfoPtr_UpdateVersion_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, 100669287);
			SortedSet<T>.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, 100669288);
			SortedSet<T>.NativeMethodInfoPtr_GetObjectData_Protected_Virtual_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, 100669289);
			SortedSet<T>.NativeMethodInfoPtr_System_Runtime_Serialization_IDeserializationCallback_OnDeserialization_Private_Virtual_Final_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, 100669290);
			SortedSet<T>.NativeMethodInfoPtr_OnDeserialization_Protected_Virtual_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, 100669291);
			SortedSet<T>.NativeMethodInfoPtr_Log2_Private_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, 100669292);
		}

		// Token: 0x060030ED RID: 12525 RVA: 0x0000257C File Offset: 0x0000077C
		public SortedSet(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000F11 RID: 3857
		// (get) Token: 0x060030EE RID: 12526 RVA: 0x000F8980 File Offset: 0x000F6B80
		// (set) Token: 0x060030EF RID: 12527 RVA: 0x000F89B4 File Offset: 0x000F6BB4
		public unsafe SortedSet<T>.Node root
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.NativeFieldInfoPtr_root);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SortedSet<T>.Node>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.NativeFieldInfoPtr_root), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F12 RID: 3858
		// (get) Token: 0x060030F0 RID: 12528 RVA: 0x000F89DC File Offset: 0x000F6BDC
		// (set) Token: 0x060030F1 RID: 12529 RVA: 0x000F8A10 File Offset: 0x000F6C10
		public unsafe IComparer<T> comparer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.NativeFieldInfoPtr_comparer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IComparer<T>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.NativeFieldInfoPtr_comparer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F13 RID: 3859
		// (get) Token: 0x060030F2 RID: 12530 RVA: 0x000F8A38 File Offset: 0x000F6C38
		// (set) Token: 0x060030F3 RID: 12531 RVA: 0x000F8A60 File Offset: 0x000F6C60
		public unsafe int count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.NativeFieldInfoPtr_count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.NativeFieldInfoPtr_count)) = value;
			}
		}

		// Token: 0x17000F14 RID: 3860
		// (get) Token: 0x060030F4 RID: 12532 RVA: 0x000F8A84 File Offset: 0x000F6C84
		// (set) Token: 0x060030F5 RID: 12533 RVA: 0x000F8AAC File Offset: 0x000F6CAC
		public unsafe int version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.NativeFieldInfoPtr_version);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.NativeFieldInfoPtr_version)) = value;
			}
		}

		// Token: 0x17000F15 RID: 3861
		// (get) Token: 0x060030F6 RID: 12534 RVA: 0x000F8AD0 File Offset: 0x000F6CD0
		// (set) Token: 0x060030F7 RID: 12535 RVA: 0x000F8B04 File Offset: 0x000F6D04
		public unsafe Object _syncRoot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.NativeFieldInfoPtr__syncRoot);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.NativeFieldInfoPtr__syncRoot), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F16 RID: 3862
		// (get) Token: 0x060030F8 RID: 12536 RVA: 0x000F8B2C File Offset: 0x000F6D2C
		// (set) Token: 0x060030F9 RID: 12537 RVA: 0x000F8B60 File Offset: 0x000F6D60
		public unsafe SerializationInfo siInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.NativeFieldInfoPtr_siInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SerializationInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.NativeFieldInfoPtr_siInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F17 RID: 3863
		// (get) Token: 0x060030FA RID: 12538 RVA: 0x000F8B88 File Offset: 0x000F6D88
		// (set) Token: 0x060030FB RID: 12539 RVA: 0x000F8BA8 File Offset: 0x000F6DA8
		public unsafe static string ComparerName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SortedSet<T>.NativeFieldInfoPtr_ComparerName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SortedSet<T>.NativeFieldInfoPtr_ComparerName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F18 RID: 3864
		// (get) Token: 0x060030FC RID: 12540 RVA: 0x000F8BC0 File Offset: 0x000F6DC0
		// (set) Token: 0x060030FD RID: 12541 RVA: 0x000F8BE0 File Offset: 0x000F6DE0
		public unsafe static string CountName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SortedSet<T>.NativeFieldInfoPtr_CountName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SortedSet<T>.NativeFieldInfoPtr_CountName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F19 RID: 3865
		// (get) Token: 0x060030FE RID: 12542 RVA: 0x000F8BF8 File Offset: 0x000F6DF8
		// (set) Token: 0x060030FF RID: 12543 RVA: 0x000F8C18 File Offset: 0x000F6E18
		public unsafe static string ItemsName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SortedSet<T>.NativeFieldInfoPtr_ItemsName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SortedSet<T>.NativeFieldInfoPtr_ItemsName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F1A RID: 3866
		// (get) Token: 0x06003100 RID: 12544 RVA: 0x000F8C30 File Offset: 0x000F6E30
		// (set) Token: 0x06003101 RID: 12545 RVA: 0x000F8C50 File Offset: 0x000F6E50
		public unsafe static string VersionName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SortedSet<T>.NativeFieldInfoPtr_VersionName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SortedSet<T>.NativeFieldInfoPtr_VersionName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F1B RID: 3867
		// (get) Token: 0x06003102 RID: 12546 RVA: 0x000F8C68 File Offset: 0x000F6E68
		// (set) Token: 0x06003103 RID: 12547 RVA: 0x000F8C88 File Offset: 0x000F6E88
		public unsafe static string TreeName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SortedSet<T>.NativeFieldInfoPtr_TreeName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SortedSet<T>.NativeFieldInfoPtr_TreeName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F1C RID: 3868
		// (get) Token: 0x06003104 RID: 12548 RVA: 0x000F8CA0 File Offset: 0x000F6EA0
		// (set) Token: 0x06003105 RID: 12549 RVA: 0x000F8CC0 File Offset: 0x000F6EC0
		public unsafe static string NodeValueName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SortedSet<T>.NativeFieldInfoPtr_NodeValueName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SortedSet<T>.NativeFieldInfoPtr_NodeValueName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F1D RID: 3869
		// (get) Token: 0x06003106 RID: 12550 RVA: 0x000F8CD8 File Offset: 0x000F6ED8
		// (set) Token: 0x06003107 RID: 12551 RVA: 0x000F8CF8 File Offset: 0x000F6EF8
		public unsafe static string EnumStartName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SortedSet<T>.NativeFieldInfoPtr_EnumStartName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SortedSet<T>.NativeFieldInfoPtr_EnumStartName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F1E RID: 3870
		// (get) Token: 0x06003108 RID: 12552 RVA: 0x000F8D10 File Offset: 0x000F6F10
		// (set) Token: 0x06003109 RID: 12553 RVA: 0x000F8D30 File Offset: 0x000F6F30
		public unsafe static string ReverseName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SortedSet<T>.NativeFieldInfoPtr_ReverseName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SortedSet<T>.NativeFieldInfoPtr_ReverseName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F1F RID: 3871
		// (get) Token: 0x0600310A RID: 12554 RVA: 0x000F8D48 File Offset: 0x000F6F48
		// (set) Token: 0x0600310B RID: 12555 RVA: 0x000F8D68 File Offset: 0x000F6F68
		public unsafe static string EnumVersionName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SortedSet<T>.NativeFieldInfoPtr_EnumVersionName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SortedSet<T>.NativeFieldInfoPtr_EnumVersionName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F20 RID: 3872
		// (get) Token: 0x0600310C RID: 12556 RVA: 0x000F8D80 File Offset: 0x000F6F80
		// (set) Token: 0x0600310D RID: 12557 RVA: 0x000F8DA0 File Offset: 0x000F6FA0
		public unsafe static string MinName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SortedSet<T>.NativeFieldInfoPtr_MinName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SortedSet<T>.NativeFieldInfoPtr_MinName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F21 RID: 3873
		// (get) Token: 0x0600310E RID: 12558 RVA: 0x000F8DB8 File Offset: 0x000F6FB8
		// (set) Token: 0x0600310F RID: 12559 RVA: 0x000F8DD8 File Offset: 0x000F6FD8
		public unsafe static string MaxName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SortedSet<T>.NativeFieldInfoPtr_MaxName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SortedSet<T>.NativeFieldInfoPtr_MaxName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F22 RID: 3874
		// (get) Token: 0x06003110 RID: 12560 RVA: 0x000F8DF0 File Offset: 0x000F6FF0
		// (set) Token: 0x06003111 RID: 12561 RVA: 0x000F8E10 File Offset: 0x000F7010
		public unsafe static string LowerBoundActiveName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SortedSet<T>.NativeFieldInfoPtr_LowerBoundActiveName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SortedSet<T>.NativeFieldInfoPtr_LowerBoundActiveName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F23 RID: 3875
		// (get) Token: 0x06003112 RID: 12562 RVA: 0x000F8E28 File Offset: 0x000F7028
		// (set) Token: 0x06003113 RID: 12563 RVA: 0x000F8E48 File Offset: 0x000F7048
		public unsafe static string UpperBoundActiveName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SortedSet<T>.NativeFieldInfoPtr_UpperBoundActiveName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SortedSet<T>.NativeFieldInfoPtr_UpperBoundActiveName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F24 RID: 3876
		// (get) Token: 0x06003114 RID: 12564 RVA: 0x000F8E60 File Offset: 0x000F7060
		// (set) Token: 0x06003115 RID: 12565 RVA: 0x000F8E7E File Offset: 0x000F707E
		public unsafe static int StackAllocThreshold
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SortedSet<T>.NativeFieldInfoPtr_StackAllocThreshold, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SortedSet<T>.NativeFieldInfoPtr_StackAllocThreshold, (void*)(&value));
			}
		}

		// Token: 0x040025D6 RID: 9686
		private static readonly IntPtr NativeFieldInfoPtr_root;

		// Token: 0x040025D7 RID: 9687
		private static readonly IntPtr NativeFieldInfoPtr_comparer;

		// Token: 0x040025D8 RID: 9688
		private static readonly IntPtr NativeFieldInfoPtr_count;

		// Token: 0x040025D9 RID: 9689
		private static readonly IntPtr NativeFieldInfoPtr_version;

		// Token: 0x040025DA RID: 9690
		private static readonly IntPtr NativeFieldInfoPtr__syncRoot;

		// Token: 0x040025DB RID: 9691
		private static readonly IntPtr NativeFieldInfoPtr_siInfo;

		// Token: 0x040025DC RID: 9692
		private static readonly IntPtr NativeFieldInfoPtr_ComparerName;

		// Token: 0x040025DD RID: 9693
		private static readonly IntPtr NativeFieldInfoPtr_CountName;

		// Token: 0x040025DE RID: 9694
		private static readonly IntPtr NativeFieldInfoPtr_ItemsName;

		// Token: 0x040025DF RID: 9695
		private static readonly IntPtr NativeFieldInfoPtr_VersionName;

		// Token: 0x040025E0 RID: 9696
		private static readonly IntPtr NativeFieldInfoPtr_TreeName;

		// Token: 0x040025E1 RID: 9697
		private static readonly IntPtr NativeFieldInfoPtr_NodeValueName;

		// Token: 0x040025E2 RID: 9698
		private static readonly IntPtr NativeFieldInfoPtr_EnumStartName;

		// Token: 0x040025E3 RID: 9699
		private static readonly IntPtr NativeFieldInfoPtr_ReverseName;

		// Token: 0x040025E4 RID: 9700
		private static readonly IntPtr NativeFieldInfoPtr_EnumVersionName;

		// Token: 0x040025E5 RID: 9701
		private static readonly IntPtr NativeFieldInfoPtr_MinName;

		// Token: 0x040025E6 RID: 9702
		private static readonly IntPtr NativeFieldInfoPtr_MaxName;

		// Token: 0x040025E7 RID: 9703
		private static readonly IntPtr NativeFieldInfoPtr_LowerBoundActiveName;

		// Token: 0x040025E8 RID: 9704
		private static readonly IntPtr NativeFieldInfoPtr_UpperBoundActiveName;

		// Token: 0x040025E9 RID: 9705
		private static readonly IntPtr NativeFieldInfoPtr_StackAllocThreshold;

		// Token: 0x040025EA RID: 9706
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040025EB RID: 9707
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IComparer_1_T_0;

		// Token: 0x040025EC RID: 9708
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x040025ED RID: 9709
		private static readonly IntPtr NativeMethodInfoPtr_InOrderTreeWalk_Internal_Virtual_New_Boolean_TreeWalkPredicate_1_T_0;

		// Token: 0x040025EE RID: 9710
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x040025EF RID: 9711
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_ICollection_T__get_IsReadOnly_Private_Virtual_Final_New_get_Boolean_0;

		// Token: 0x040025F0 RID: 9712
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_ICollection_get_IsSynchronized_Private_Virtual_Final_New_get_Boolean_0;

		// Token: 0x040025F1 RID: 9713
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_ICollection_get_SyncRoot_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x040025F2 RID: 9714
		private static readonly IntPtr NativeMethodInfoPtr_VersionCheck_Internal_Virtual_New_Void_0;

		// Token: 0x040025F3 RID: 9715
		private static readonly IntPtr NativeMethodInfoPtr_IsWithinRange_Internal_Virtual_New_Boolean_T_0;

		// Token: 0x040025F4 RID: 9716
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Virtual_Final_New_Boolean_T_0;

		// Token: 0x040025F5 RID: 9717
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_ICollection_T__Add_Private_Virtual_Final_New_Void_T_0;

		// Token: 0x040025F6 RID: 9718
		private static readonly IntPtr NativeMethodInfoPtr_AddIfNotPresent_Internal_Virtual_New_Boolean_T_0;

		// Token: 0x040025F7 RID: 9719
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Virtual_Final_New_Boolean_T_0;

		// Token: 0x040025F8 RID: 9720
		private static readonly IntPtr NativeMethodInfoPtr_DoRemove_Internal_Virtual_New_Boolean_T_0;

		// Token: 0x040025F9 RID: 9721
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Virtual_New_Void_0;

		// Token: 0x040025FA RID: 9722
		private static readonly IntPtr NativeMethodInfoPtr_Contains_Public_Virtual_New_Boolean_T_0;

		// Token: 0x040025FB RID: 9723
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Il2CppArrayBase_1_T_Int32_0;

		// Token: 0x040025FC RID: 9724
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Void_Il2CppArrayBase_1_T_Int32_Int32_0;

		// Token: 0x040025FD RID: 9725
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_ICollection_CopyTo_Private_Virtual_Final_New_Void_Array_Int32_0;

		// Token: 0x040025FE RID: 9726
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Enumerator_T_0;

		// Token: 0x040025FF RID: 9727
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_T__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_T_0;

		// Token: 0x04002600 RID: 9728
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

		// Token: 0x04002601 RID: 9729
		private static readonly IntPtr NativeMethodInfoPtr_InsertionBalance_Private_Void_Node_T_byref_Node_T_Node_T_Node_T_0;

		// Token: 0x04002602 RID: 9730
		private static readonly IntPtr NativeMethodInfoPtr_ReplaceChildOrRoot_Private_Void_Node_T_Node_T_Node_T_0;

		// Token: 0x04002603 RID: 9731
		private static readonly IntPtr NativeMethodInfoPtr_ReplaceNode_Private_Void_Node_T_Node_T_Node_T_Node_T_0;

		// Token: 0x04002604 RID: 9732
		private static readonly IntPtr NativeMethodInfoPtr_FindNode_Internal_Virtual_New_Node_T_T_0;

		// Token: 0x04002605 RID: 9733
		private static readonly IntPtr NativeMethodInfoPtr_UpdateVersion_Internal_Void_0;

		// Token: 0x04002606 RID: 9734
		private static readonly IntPtr NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04002607 RID: 9735
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectData_Protected_Virtual_New_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04002608 RID: 9736
		private static readonly IntPtr NativeMethodInfoPtr_System_Runtime_Serialization_IDeserializationCallback_OnDeserialization_Private_Virtual_Final_New_Void_Object_0;

		// Token: 0x04002609 RID: 9737
		private static readonly IntPtr NativeMethodInfoPtr_OnDeserialization_Protected_Virtual_New_Void_Object_0;

		// Token: 0x0400260A RID: 9738
		private static readonly IntPtr NativeMethodInfoPtr_Log2_Private_Static_Int32_Int32_0;

		// Token: 0x0200034D RID: 845
		[Serializable]
		public sealed class Node : Object
		{
			// Token: 0x06003116 RID: 12566 RVA: 0x000F8E90 File Offset: 0x000F7090
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 618442, XrefRangeEnd = 618443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Node(T item, NodeColor color)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SortedSet<T>.Node>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = item;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref item;
					}
					ptr2 = intPtr;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref color;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Node.NativeMethodInfoPtr__ctor_Public_Void_T_NodeColor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}

			// Token: 0x06003117 RID: 12567 RVA: 0x000F8F44 File Offset: 0x000F7144
			[CallerCount(0)]
			public unsafe static bool IsNonNullRed(SortedSet<T>.Node node)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Node.NativeMethodInfoPtr_IsNonNullRed_Public_Static_Boolean_Node_T_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06003118 RID: 12568 RVA: 0x000F8F9C File Offset: 0x000F719C
			[CallerCount(0)]
			public unsafe static bool IsNullOrBlack(SortedSet<T>.Node node)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Node.NativeMethodInfoPtr_IsNullOrBlack_Public_Static_Boolean_Node_T_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000F2D RID: 3885
			// (get) Token: 0x06003119 RID: 12569 RVA: 0x000F8FF4 File Offset: 0x000F71F4
			// (set) Token: 0x0600311A RID: 12570 RVA: 0x000F9044 File Offset: 0x000F7244
			public unsafe T Item
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Node.NativeMethodInfoPtr_get_Item_Public_get_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
				}
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 618443, XrefRangeEnd = 618445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						ref IntPtr ptr2 = ref *ptr;
						IntPtr intPtr;
						if (!typeof(T).IsValueType)
						{
							T t = value;
							intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
						}
						else
						{
							intPtr = ref value;
						}
						ptr2 = intPtr;
						IntPtr intPtr3;
						IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Node.NativeMethodInfoPtr_set_Item_Public_set_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
						Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					}
				}
			}

			// Token: 0x17000F2E RID: 3886
			// (get) Token: 0x0600311B RID: 12571 RVA: 0x000F90DC File Offset: 0x000F72DC
			// (set) Token: 0x0600311C RID: 12572 RVA: 0x000F9134 File Offset: 0x000F7334
			public unsafe SortedSet<T>.Node Left
			{
				[CallerCount(8)]
				[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Node.NativeMethodInfoPtr_get_Left_Public_get_Node_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<SortedSet<T>.Node>(intPtr3) : null;
				}
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Node.NativeMethodInfoPtr_set_Left_Public_set_Void_Node_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000F2F RID: 3887
			// (get) Token: 0x0600311D RID: 12573 RVA: 0x000F9190 File Offset: 0x000F7390
			// (set) Token: 0x0600311E RID: 12574 RVA: 0x000F91E8 File Offset: 0x000F73E8
			public unsafe SortedSet<T>.Node Right
			{
				[CallerCount(3)]
				[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Node.NativeMethodInfoPtr_get_Right_Public_get_Node_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<SortedSet<T>.Node>(intPtr3) : null;
				}
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Node.NativeMethodInfoPtr_set_Right_Public_set_Void_Node_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000F30 RID: 3888
			// (get) Token: 0x0600311F RID: 12575 RVA: 0x000F9244 File Offset: 0x000F7444
			// (set) Token: 0x06003120 RID: 12576 RVA: 0x000F9294 File Offset: 0x000F7494
			public unsafe NodeColor Color
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Node.NativeMethodInfoPtr_get_Color_Public_get_NodeColor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(0)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Node.NativeMethodInfoPtr_set_Color_Public_set_Void_NodeColor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000F31 RID: 3889
			// (get) Token: 0x06003121 RID: 12577 RVA: 0x000F92E8 File Offset: 0x000F74E8
			public unsafe bool IsBlack
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Node.NativeMethodInfoPtr_get_IsBlack_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000F32 RID: 3890
			// (get) Token: 0x06003122 RID: 12578 RVA: 0x000F9338 File Offset: 0x000F7538
			public unsafe bool IsRed
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Node.NativeMethodInfoPtr_get_IsRed_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000F33 RID: 3891
			// (get) Token: 0x06003123 RID: 12579 RVA: 0x000F9388 File Offset: 0x000F7588
			public unsafe bool Is2Node
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Node.NativeMethodInfoPtr_get_Is2Node_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000F34 RID: 3892
			// (get) Token: 0x06003124 RID: 12580 RVA: 0x000F93D8 File Offset: 0x000F75D8
			public unsafe bool Is4Node
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Node.NativeMethodInfoPtr_get_Is4Node_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06003125 RID: 12581 RVA: 0x000F9428 File Offset: 0x000F7628
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 618445, RefRangeEnd = 618448, XrefRangeStart = 618445, XrefRangeEnd = 618445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void ColorBlack()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Node.NativeMethodInfoPtr_ColorBlack_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06003126 RID: 12582 RVA: 0x000F946C File Offset: 0x000F766C
			[CallerCount(0)]
			public unsafe void ColorRed()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Node.NativeMethodInfoPtr_ColorRed_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06003127 RID: 12583 RVA: 0x000F94B0 File Offset: 0x000F76B0
			[CallerCount(0)]
			public unsafe TreeRotation GetRotation(SortedSet<T>.Node current, SortedSet<T>.Node sibling)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(current);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sibling);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Node.NativeMethodInfoPtr_GetRotation_Public_TreeRotation_Node_T_Node_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06003128 RID: 12584 RVA: 0x000F9530 File Offset: 0x000F7730
			[CallerCount(0)]
			public unsafe SortedSet<T>.Node GetSibling(SortedSet<T>.Node node)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Node.NativeMethodInfoPtr_GetSibling_Public_Node_T_Node_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<SortedSet<T>.Node>(intPtr3) : null;
				}
			}

			// Token: 0x06003129 RID: 12585 RVA: 0x000F95A0 File Offset: 0x000F77A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 618448, XrefRangeEnd = 618455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Split4Node()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Node.NativeMethodInfoPtr_Split4Node_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600312A RID: 12586 RVA: 0x000F95E4 File Offset: 0x000F77E4
			[CallerCount(0)]
			public unsafe SortedSet<T>.Node Rotate(TreeRotation rotation)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref rotation;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Node.NativeMethodInfoPtr_Rotate_Public_Node_T_TreeRotation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<SortedSet<T>.Node>(intPtr3) : null;
				}
			}

			// Token: 0x0600312B RID: 12587 RVA: 0x000F964C File Offset: 0x000F784C
			[CallerCount(0)]
			public unsafe SortedSet<T>.Node RotateLeft()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Node.NativeMethodInfoPtr_RotateLeft_Public_Node_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SortedSet<T>.Node>(intPtr3) : null;
			}

			// Token: 0x0600312C RID: 12588 RVA: 0x000F96A4 File Offset: 0x000F78A4
			[CallerCount(0)]
			public unsafe SortedSet<T>.Node RotateLeftRight()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Node.NativeMethodInfoPtr_RotateLeftRight_Public_Node_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SortedSet<T>.Node>(intPtr3) : null;
			}

			// Token: 0x0600312D RID: 12589 RVA: 0x000F96FC File Offset: 0x000F78FC
			[CallerCount(0)]
			public unsafe SortedSet<T>.Node RotateRight()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Node.NativeMethodInfoPtr_RotateRight_Public_Node_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SortedSet<T>.Node>(intPtr3) : null;
			}

			// Token: 0x0600312E RID: 12590 RVA: 0x000F9754 File Offset: 0x000F7954
			[CallerCount(0)]
			public unsafe SortedSet<T>.Node RotateRightLeft()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Node.NativeMethodInfoPtr_RotateRightLeft_Public_Node_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SortedSet<T>.Node>(intPtr3) : null;
			}

			// Token: 0x0600312F RID: 12591 RVA: 0x000F97AC File Offset: 0x000F79AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 618455, XrefRangeEnd = 618456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Merge2Nodes()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Node.NativeMethodInfoPtr_Merge2Nodes_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06003130 RID: 12592 RVA: 0x000F97F0 File Offset: 0x000F79F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 618456, XrefRangeEnd = 618457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void ReplaceChild(SortedSet<T>.Node child, SortedSet<T>.Node newChild)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(child);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newChild);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Node.NativeMethodInfoPtr_ReplaceChild_Public_Void_Node_T_Node_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06003131 RID: 12593 RVA: 0x000F9864 File Offset: 0x000F7A64
			// Note: this type is marked as 'beforefieldinit'.
			static Node()
			{
				Il2CppClassPointerStore<SortedSet<T>.Node>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, "Node"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SortedSet<T>.Node>.NativeClassPtr);
				SortedSet<T>.Node.NativeFieldInfoPtr_field_Private_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortedSet<T>.Node>.NativeClassPtr, "<Item>k__BackingField");
				SortedSet<T>.Node.NativeFieldInfoPtr_field_Private_Node_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortedSet<T>.Node>.NativeClassPtr, "<Left>k__BackingField");
				SortedSet<T>.Node.NativeFieldInfoPtr_field_Private_Node_T_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortedSet<T>.Node>.NativeClassPtr, "<Right>k__BackingField");
				SortedSet<T>.Node.NativeFieldInfoPtr_field_Private_NodeColor_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortedSet<T>.Node>.NativeClassPtr, "<Color>k__BackingField");
				SortedSet<T>.Node.NativeMethodInfoPtr__ctor_Public_Void_T_NodeColor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Node>.NativeClassPtr, 100669293);
				SortedSet<T>.Node.NativeMethodInfoPtr_IsNonNullRed_Public_Static_Boolean_Node_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Node>.NativeClassPtr, 100669294);
				SortedSet<T>.Node.NativeMethodInfoPtr_IsNullOrBlack_Public_Static_Boolean_Node_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Node>.NativeClassPtr, 100669295);
				SortedSet<T>.Node.NativeMethodInfoPtr_get_Item_Public_get_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Node>.NativeClassPtr, 100669296);
				SortedSet<T>.Node.NativeMethodInfoPtr_set_Item_Public_set_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Node>.NativeClassPtr, 100669297);
				SortedSet<T>.Node.NativeMethodInfoPtr_get_Left_Public_get_Node_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Node>.NativeClassPtr, 100669298);
				SortedSet<T>.Node.NativeMethodInfoPtr_set_Left_Public_set_Void_Node_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Node>.NativeClassPtr, 100669299);
				SortedSet<T>.Node.NativeMethodInfoPtr_get_Right_Public_get_Node_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Node>.NativeClassPtr, 100669300);
				SortedSet<T>.Node.NativeMethodInfoPtr_set_Right_Public_set_Void_Node_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Node>.NativeClassPtr, 100669301);
				SortedSet<T>.Node.NativeMethodInfoPtr_get_Color_Public_get_NodeColor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Node>.NativeClassPtr, 100669302);
				SortedSet<T>.Node.NativeMethodInfoPtr_set_Color_Public_set_Void_NodeColor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Node>.NativeClassPtr, 100669303);
				SortedSet<T>.Node.NativeMethodInfoPtr_get_IsBlack_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Node>.NativeClassPtr, 100669304);
				SortedSet<T>.Node.NativeMethodInfoPtr_get_IsRed_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Node>.NativeClassPtr, 100669305);
				SortedSet<T>.Node.NativeMethodInfoPtr_get_Is2Node_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Node>.NativeClassPtr, 100669306);
				SortedSet<T>.Node.NativeMethodInfoPtr_get_Is4Node_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Node>.NativeClassPtr, 100669307);
				SortedSet<T>.Node.NativeMethodInfoPtr_ColorBlack_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Node>.NativeClassPtr, 100669308);
				SortedSet<T>.Node.NativeMethodInfoPtr_ColorRed_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Node>.NativeClassPtr, 100669309);
				SortedSet<T>.Node.NativeMethodInfoPtr_GetRotation_Public_TreeRotation_Node_T_Node_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Node>.NativeClassPtr, 100669310);
				SortedSet<T>.Node.NativeMethodInfoPtr_GetSibling_Public_Node_T_Node_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Node>.NativeClassPtr, 100669311);
				SortedSet<T>.Node.NativeMethodInfoPtr_Split4Node_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Node>.NativeClassPtr, 100669312);
				SortedSet<T>.Node.NativeMethodInfoPtr_Rotate_Public_Node_T_TreeRotation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Node>.NativeClassPtr, 100669313);
				SortedSet<T>.Node.NativeMethodInfoPtr_RotateLeft_Public_Node_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Node>.NativeClassPtr, 100669314);
				SortedSet<T>.Node.NativeMethodInfoPtr_RotateLeftRight_Public_Node_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Node>.NativeClassPtr, 100669315);
				SortedSet<T>.Node.NativeMethodInfoPtr_RotateRight_Public_Node_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Node>.NativeClassPtr, 100669316);
				SortedSet<T>.Node.NativeMethodInfoPtr_RotateRightLeft_Public_Node_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Node>.NativeClassPtr, 100669317);
				SortedSet<T>.Node.NativeMethodInfoPtr_Merge2Nodes_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Node>.NativeClassPtr, 100669318);
				SortedSet<T>.Node.NativeMethodInfoPtr_ReplaceChild_Public_Void_Node_T_Node_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Node>.NativeClassPtr, 100669319);
			}

			// Token: 0x06003132 RID: 12594 RVA: 0x0000257C File Offset: 0x0000077C
			public Node(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000F29 RID: 3881
			// (get) Token: 0x06003133 RID: 12595 RVA: 0x000F9B38 File Offset: 0x000F7D38
			// (set) Token: 0x06003134 RID: 12596 RVA: 0x000F9B64 File Offset: 0x000F7D64
			public unsafe T field_Private_T_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.Node.NativeFieldInfoPtr_field_Private_T_0);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.Node.NativeFieldInfoPtr_field_Private_T_0);
					Type typeFromHandle = typeof(T);
					if (!typeFromHandle.IsValueType)
					{
						if (!string.Equals(typeFromHandle.FullName, "System.String"))
						{
							IntPtr intPtr4;
							IntPtr intPtr3 = (intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase));
							if (intPtr3 != 0)
							{
								intPtr4 = intPtr3;
								if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
								{
									IntPtr intPtr5 = intPtr3;
									cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
									return;
								}
							}
							IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
						}
						else
						{
							IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
						}
					}
					else
					{
						*intPtr2 = value;
					}
				}
			}

			// Token: 0x17000F2A RID: 3882
			// (get) Token: 0x06003135 RID: 12597 RVA: 0x000F9C20 File Offset: 0x000F7E20
			// (set) Token: 0x06003136 RID: 12598 RVA: 0x000F9C54 File Offset: 0x000F7E54
			public unsafe SortedSet<T>.Node field_Private_Node_T_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.Node.NativeFieldInfoPtr_field_Private_Node_T_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SortedSet<T>.Node>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.Node.NativeFieldInfoPtr_field_Private_Node_T_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000F2B RID: 3883
			// (get) Token: 0x06003137 RID: 12599 RVA: 0x000F9C7C File Offset: 0x000F7E7C
			// (set) Token: 0x06003138 RID: 12600 RVA: 0x000F9CB0 File Offset: 0x000F7EB0
			public unsafe SortedSet<T>.Node field_Private_Node_T_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.Node.NativeFieldInfoPtr_field_Private_Node_T_1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SortedSet<T>.Node>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.Node.NativeFieldInfoPtr_field_Private_Node_T_1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000F2C RID: 3884
			// (get) Token: 0x06003139 RID: 12601 RVA: 0x000F9CD8 File Offset: 0x000F7ED8
			// (set) Token: 0x0600313A RID: 12602 RVA: 0x000F9D00 File Offset: 0x000F7F00
			public unsafe NodeColor field_Private_NodeColor_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.Node.NativeFieldInfoPtr_field_Private_NodeColor_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.Node.NativeFieldInfoPtr_field_Private_NodeColor_0)) = value;
				}
			}

			// Token: 0x0400260B RID: 9739
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_T_0;

			// Token: 0x0400260C RID: 9740
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Node_T_0;

			// Token: 0x0400260D RID: 9741
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Node_T_1;

			// Token: 0x0400260E RID: 9742
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_NodeColor_0;

			// Token: 0x0400260F RID: 9743
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_T_NodeColor_0;

			// Token: 0x04002610 RID: 9744
			private static readonly IntPtr NativeMethodInfoPtr_IsNonNullRed_Public_Static_Boolean_Node_T_0;

			// Token: 0x04002611 RID: 9745
			private static readonly IntPtr NativeMethodInfoPtr_IsNullOrBlack_Public_Static_Boolean_Node_T_0;

			// Token: 0x04002612 RID: 9746
			private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_T_0;

			// Token: 0x04002613 RID: 9747
			private static readonly IntPtr NativeMethodInfoPtr_set_Item_Public_set_Void_T_0;

			// Token: 0x04002614 RID: 9748
			private static readonly IntPtr NativeMethodInfoPtr_get_Left_Public_get_Node_T_0;

			// Token: 0x04002615 RID: 9749
			private static readonly IntPtr NativeMethodInfoPtr_set_Left_Public_set_Void_Node_T_0;

			// Token: 0x04002616 RID: 9750
			private static readonly IntPtr NativeMethodInfoPtr_get_Right_Public_get_Node_T_0;

			// Token: 0x04002617 RID: 9751
			private static readonly IntPtr NativeMethodInfoPtr_set_Right_Public_set_Void_Node_T_0;

			// Token: 0x04002618 RID: 9752
			private static readonly IntPtr NativeMethodInfoPtr_get_Color_Public_get_NodeColor_0;

			// Token: 0x04002619 RID: 9753
			private static readonly IntPtr NativeMethodInfoPtr_set_Color_Public_set_Void_NodeColor_0;

			// Token: 0x0400261A RID: 9754
			private static readonly IntPtr NativeMethodInfoPtr_get_IsBlack_Public_get_Boolean_0;

			// Token: 0x0400261B RID: 9755
			private static readonly IntPtr NativeMethodInfoPtr_get_IsRed_Public_get_Boolean_0;

			// Token: 0x0400261C RID: 9756
			private static readonly IntPtr NativeMethodInfoPtr_get_Is2Node_Public_get_Boolean_0;

			// Token: 0x0400261D RID: 9757
			private static readonly IntPtr NativeMethodInfoPtr_get_Is4Node_Public_get_Boolean_0;

			// Token: 0x0400261E RID: 9758
			private static readonly IntPtr NativeMethodInfoPtr_ColorBlack_Public_Void_0;

			// Token: 0x0400261F RID: 9759
			private static readonly IntPtr NativeMethodInfoPtr_ColorRed_Public_Void_0;

			// Token: 0x04002620 RID: 9760
			private static readonly IntPtr NativeMethodInfoPtr_GetRotation_Public_TreeRotation_Node_T_Node_T_0;

			// Token: 0x04002621 RID: 9761
			private static readonly IntPtr NativeMethodInfoPtr_GetSibling_Public_Node_T_Node_T_0;

			// Token: 0x04002622 RID: 9762
			private static readonly IntPtr NativeMethodInfoPtr_Split4Node_Public_Void_0;

			// Token: 0x04002623 RID: 9763
			private static readonly IntPtr NativeMethodInfoPtr_Rotate_Public_Node_T_TreeRotation_0;

			// Token: 0x04002624 RID: 9764
			private static readonly IntPtr NativeMethodInfoPtr_RotateLeft_Public_Node_T_0;

			// Token: 0x04002625 RID: 9765
			private static readonly IntPtr NativeMethodInfoPtr_RotateLeftRight_Public_Node_T_0;

			// Token: 0x04002626 RID: 9766
			private static readonly IntPtr NativeMethodInfoPtr_RotateRight_Public_Node_T_0;

			// Token: 0x04002627 RID: 9767
			private static readonly IntPtr NativeMethodInfoPtr_RotateRightLeft_Public_Node_T_0;

			// Token: 0x04002628 RID: 9768
			private static readonly IntPtr NativeMethodInfoPtr_Merge2Nodes_Public_Void_0;

			// Token: 0x04002629 RID: 9769
			private static readonly IntPtr NativeMethodInfoPtr_ReplaceChild_Public_Void_Node_T_Node_T_0;
		}

		// Token: 0x0200034E RID: 846
		[Serializable]
		public sealed class Enumerator : ValueType
		{
			// Token: 0x0600313B RID: 12603 RVA: 0x000F9D24 File Offset: 0x000F7F24
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 618463, RefRangeEnd = 618464, XrefRangeStart = 618457, XrefRangeEnd = 618463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Enumerator(SortedSet<T> set)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SortedSet<T>.Enumerator>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(set);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Enumerator.NativeMethodInfoPtr__ctor_Internal_Void_SortedSet_1_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600313C RID: 12604 RVA: 0x000F9D8C File Offset: 0x000F7F8C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 618483, RefRangeEnd = 618484, XrefRangeStart = 618464, XrefRangeEnd = 618483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Enumerator(SortedSet<T> set, bool reverse)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SortedSet<T>.Enumerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(set);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref reverse;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Enumerator.NativeMethodInfoPtr__ctor_Internal_Void_SortedSet_1_T_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600313D RID: 12605 RVA: 0x000F9E08 File Offset: 0x000F8008
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 618484, XrefRangeEnd = 618502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Runtime_Serialization_ISerializable_GetObjectData(SerializationInfo info, StreamingContext context)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Enumerator.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600313E RID: 12606 RVA: 0x000F9E84 File Offset: 0x000F8084
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 618502, XrefRangeEnd = 618508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Runtime_Serialization_IDeserializationCallback_OnDeserialization(Object sender)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Enumerator.NativeMethodInfoPtr_System_Runtime_Serialization_IDeserializationCallback_OnDeserialization_Private_Virtual_Final_New_Void_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600313F RID: 12607 RVA: 0x000F9EE4 File Offset: 0x000F80E4
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 618526, RefRangeEnd = 618528, XrefRangeStart = 618508, XrefRangeEnd = 618526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Initialize()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Enumerator.NativeMethodInfoPtr_Initialize_Private_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06003140 RID: 12608 RVA: 0x000F9F2C File Offset: 0x000F812C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 618555, RefRangeEnd = 618556, XrefRangeStart = 618528, XrefRangeEnd = 618555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Enumerator.NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06003141 RID: 12609 RVA: 0x000F9F84 File Offset: 0x000F8184
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Enumerator.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000F3B RID: 3899
			// (get) Token: 0x06003142 RID: 12610 RVA: 0x000F9FCC File Offset: 0x000F81CC
			public unsafe T Current
			{
				[CallerCount(3)]
				[CachedScanResults(RefRangeStart = 618556, RefRangeEnd = 618559, XrefRangeStart = 618556, XrefRangeEnd = 618556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Enumerator.NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
				}
			}

			// Token: 0x17000F3C RID: 3900
			// (get) Token: 0x06003143 RID: 12611 RVA: 0x000FA020 File Offset: 0x000F8220
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 618559, XrefRangeEnd = 618564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Enumerator.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x17000F3D RID: 3901
			// (get) Token: 0x06003144 RID: 12612 RVA: 0x000FA07C File Offset: 0x000F827C
			public unsafe bool NotStartedOrEnded
			{
				[CallerCount(3)]
				[CachedScanResults(RefRangeStart = 588952, RefRangeEnd = 588955, XrefRangeStart = 588952, XrefRangeEnd = 588955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Enumerator.NativeMethodInfoPtr_get_NotStartedOrEnded_Internal_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06003145 RID: 12613 RVA: 0x000FA0D4 File Offset: 0x000F82D4
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 618579, RefRangeEnd = 618581, XrefRangeStart = 618564, XrefRangeEnd = 618579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Enumerator.NativeMethodInfoPtr_Reset_Internal_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06003146 RID: 12614 RVA: 0x000FA11C File Offset: 0x000F831C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 618581, XrefRangeEnd = 618587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.Enumerator.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06003147 RID: 12615 RVA: 0x000FA164 File Offset: 0x000F8364
			// Note: this type is marked as 'beforefieldinit'.
			static Enumerator()
			{
				Il2CppClassPointerStore<SortedSet<T>.Enumerator>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, "Enumerator"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SortedSet<T>.Enumerator>.NativeClassPtr);
				SortedSet<T>.Enumerator.NativeFieldInfoPtr_s_dummyNode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortedSet<T>.Enumerator>.NativeClassPtr, "s_dummyNode");
				SortedSet<T>.Enumerator.NativeFieldInfoPtr__tree = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortedSet<T>.Enumerator>.NativeClassPtr, "_tree");
				SortedSet<T>.Enumerator.NativeFieldInfoPtr__version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortedSet<T>.Enumerator>.NativeClassPtr, "_version");
				SortedSet<T>.Enumerator.NativeFieldInfoPtr__stack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortedSet<T>.Enumerator>.NativeClassPtr, "_stack");
				SortedSet<T>.Enumerator.NativeFieldInfoPtr__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortedSet<T>.Enumerator>.NativeClassPtr, "_current");
				SortedSet<T>.Enumerator.NativeFieldInfoPtr__reverse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortedSet<T>.Enumerator>.NativeClassPtr, "_reverse");
				SortedSet<T>.Enumerator.NativeMethodInfoPtr__ctor_Internal_Void_SortedSet_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Enumerator>.NativeClassPtr, 100669320);
				SortedSet<T>.Enumerator.NativeMethodInfoPtr__ctor_Internal_Void_SortedSet_1_T_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Enumerator>.NativeClassPtr, 100669321);
				SortedSet<T>.Enumerator.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Enumerator>.NativeClassPtr, 100669322);
				SortedSet<T>.Enumerator.NativeMethodInfoPtr_System_Runtime_Serialization_IDeserializationCallback_OnDeserialization_Private_Virtual_Final_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Enumerator>.NativeClassPtr, 100669323);
				SortedSet<T>.Enumerator.NativeMethodInfoPtr_Initialize_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Enumerator>.NativeClassPtr, 100669324);
				SortedSet<T>.Enumerator.NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Enumerator>.NativeClassPtr, 100669325);
				SortedSet<T>.Enumerator.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Enumerator>.NativeClassPtr, 100669326);
				SortedSet<T>.Enumerator.NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Enumerator>.NativeClassPtr, 100669327);
				SortedSet<T>.Enumerator.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Enumerator>.NativeClassPtr, 100669328);
				SortedSet<T>.Enumerator.NativeMethodInfoPtr_get_NotStartedOrEnded_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Enumerator>.NativeClassPtr, 100669329);
				SortedSet<T>.Enumerator.NativeMethodInfoPtr_Reset_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Enumerator>.NativeClassPtr, 100669330);
				SortedSet<T>.Enumerator.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.Enumerator>.NativeClassPtr, 100669331);
			}

			// Token: 0x06003148 RID: 12616 RVA: 0x000042F3 File Offset: 0x000024F3
			public Enumerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06003149 RID: 12617 RVA: 0x000FA332 File Offset: 0x000F8532
			public Enumerator()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SortedSet<T>.Enumerator>.NativeClassPtr))
			{
			}

			// Token: 0x17000F35 RID: 3893
			// (get) Token: 0x0600314A RID: 12618 RVA: 0x000FA344 File Offset: 0x000F8544
			// (set) Token: 0x0600314B RID: 12619 RVA: 0x000FA36F File Offset: 0x000F856F
			public unsafe static SortedSet<T>.Node s_dummyNode
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SortedSet<T>.Enumerator.NativeFieldInfoPtr_s_dummyNode, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SortedSet<T>.Node>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SortedSet<T>.Enumerator.NativeFieldInfoPtr_s_dummyNode, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000F36 RID: 3894
			// (get) Token: 0x0600314C RID: 12620 RVA: 0x000FA384 File Offset: 0x000F8584
			// (set) Token: 0x0600314D RID: 12621 RVA: 0x000FA3B8 File Offset: 0x000F85B8
			public unsafe SortedSet<T> _tree
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.Enumerator.NativeFieldInfoPtr__tree);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SortedSet<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.Enumerator.NativeFieldInfoPtr__tree), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000F37 RID: 3895
			// (get) Token: 0x0600314E RID: 12622 RVA: 0x000FA3E0 File Offset: 0x000F85E0
			// (set) Token: 0x0600314F RID: 12623 RVA: 0x000FA408 File Offset: 0x000F8608
			public unsafe int _version
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.Enumerator.NativeFieldInfoPtr__version);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.Enumerator.NativeFieldInfoPtr__version)) = value;
				}
			}

			// Token: 0x17000F38 RID: 3896
			// (get) Token: 0x06003150 RID: 12624 RVA: 0x000FA42C File Offset: 0x000F862C
			// (set) Token: 0x06003151 RID: 12625 RVA: 0x000FA460 File Offset: 0x000F8660
			public unsafe Stack<SortedSet<T>.Node> _stack
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.Enumerator.NativeFieldInfoPtr__stack);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stack<SortedSet<T>.Node>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.Enumerator.NativeFieldInfoPtr__stack), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000F39 RID: 3897
			// (get) Token: 0x06003152 RID: 12626 RVA: 0x000FA488 File Offset: 0x000F8688
			// (set) Token: 0x06003153 RID: 12627 RVA: 0x000FA4BC File Offset: 0x000F86BC
			public unsafe SortedSet<T>.Node _current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.Enumerator.NativeFieldInfoPtr__current);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SortedSet<T>.Node>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.Enumerator.NativeFieldInfoPtr__current), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000F3A RID: 3898
			// (get) Token: 0x06003154 RID: 12628 RVA: 0x000FA4E4 File Offset: 0x000F86E4
			// (set) Token: 0x06003155 RID: 12629 RVA: 0x000FA50C File Offset: 0x000F870C
			public unsafe bool _reverse
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.Enumerator.NativeFieldInfoPtr__reverse);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.Enumerator.NativeFieldInfoPtr__reverse)) = value;
				}
			}

			// Token: 0x0400262A RID: 9770
			private static readonly IntPtr NativeFieldInfoPtr_s_dummyNode;

			// Token: 0x0400262B RID: 9771
			private static readonly IntPtr NativeFieldInfoPtr__tree;

			// Token: 0x0400262C RID: 9772
			private static readonly IntPtr NativeFieldInfoPtr__version;

			// Token: 0x0400262D RID: 9773
			private static readonly IntPtr NativeFieldInfoPtr__stack;

			// Token: 0x0400262E RID: 9774
			private static readonly IntPtr NativeFieldInfoPtr__current;

			// Token: 0x0400262F RID: 9775
			private static readonly IntPtr NativeFieldInfoPtr__reverse;

			// Token: 0x04002630 RID: 9776
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_SortedSet_1_T_0;

			// Token: 0x04002631 RID: 9777
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_SortedSet_1_T_Boolean_0;

			// Token: 0x04002632 RID: 9778
			private static readonly IntPtr NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0;

			// Token: 0x04002633 RID: 9779
			private static readonly IntPtr NativeMethodInfoPtr_System_Runtime_Serialization_IDeserializationCallback_OnDeserialization_Private_Virtual_Final_New_Void_Object_0;

			// Token: 0x04002634 RID: 9780
			private static readonly IntPtr NativeMethodInfoPtr_Initialize_Private_Void_0;

			// Token: 0x04002635 RID: 9781
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0;

			// Token: 0x04002636 RID: 9782
			private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

			// Token: 0x04002637 RID: 9783
			private static readonly IntPtr NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_T_0;

			// Token: 0x04002638 RID: 9784
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04002639 RID: 9785
			private static readonly IntPtr NativeMethodInfoPtr_get_NotStartedOrEnded_Internal_get_Boolean_0;

			// Token: 0x0400263A RID: 9786
			private static readonly IntPtr NativeMethodInfoPtr_Reset_Internal_Void_0;

			// Token: 0x0400263B RID: 9787
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;
		}

		// Token: 0x0200034F RID: 847
		[ObfuscatedName("System.Collections.Generic.SortedSet`1/<>c__DisplayClass52_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedInincoInTarUnique : Object
		{
			// Token: 0x06003156 RID: 12630 RVA: 0x000FA530 File Offset: 0x000F8730
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedInincoInTarUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SortedSet<T>.ObjectCompilerGeneratedNPrivateSealedInincoInTarUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.ObjectCompilerGeneratedNPrivateSealedInincoInTarUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06003157 RID: 12631 RVA: 0x000FA57C File Offset: 0x000F877C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 618587, XrefRangeEnd = 618588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _CopyTo_b__0(SortedSet<T>.Node node)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.ObjectCompilerGeneratedNPrivateSealedInincoInTarUnique.NativeMethodInfoPtr__CopyTo_b__0_Internal_Boolean_Node_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06003158 RID: 12632 RVA: 0x000FA5E4 File Offset: 0x000F87E4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedInincoInTarUnique()
			{
				Il2CppClassPointerStore<SortedSet<T>.ObjectCompilerGeneratedNPrivateSealedInincoInTarUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, "<>c__DisplayClass52_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SortedSet<T>.ObjectCompilerGeneratedNPrivateSealedInincoInTarUnique>.NativeClassPtr);
				SortedSet<T>.ObjectCompilerGeneratedNPrivateSealedInincoInTarUnique.NativeFieldInfoPtr_index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortedSet<T>.ObjectCompilerGeneratedNPrivateSealedInincoInTarUnique>.NativeClassPtr, "index");
				SortedSet<T>.ObjectCompilerGeneratedNPrivateSealedInincoInTarUnique.NativeFieldInfoPtr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortedSet<T>.ObjectCompilerGeneratedNPrivateSealedInincoInTarUnique>.NativeClassPtr, "count");
				SortedSet<T>.ObjectCompilerGeneratedNPrivateSealedInincoInTarUnique.NativeFieldInfoPtr_array = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortedSet<T>.ObjectCompilerGeneratedNPrivateSealedInincoInTarUnique>.NativeClassPtr, "array");
				SortedSet<T>.ObjectCompilerGeneratedNPrivateSealedInincoInTarUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.ObjectCompilerGeneratedNPrivateSealedInincoInTarUnique>.NativeClassPtr, 100669333);
				SortedSet<T>.ObjectCompilerGeneratedNPrivateSealedInincoInTarUnique.NativeMethodInfoPtr__CopyTo_b__0_Internal_Boolean_Node_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.ObjectCompilerGeneratedNPrivateSealedInincoInTarUnique>.NativeClassPtr, 100669334);
			}

			// Token: 0x06003159 RID: 12633 RVA: 0x0000257C File Offset: 0x0000077C
			public ObjectCompilerGeneratedNPrivateSealedInincoInTarUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000F3E RID: 3902
			// (get) Token: 0x0600315A RID: 12634 RVA: 0x000FA6B0 File Offset: 0x000F88B0
			// (set) Token: 0x0600315B RID: 12635 RVA: 0x000FA6D8 File Offset: 0x000F88D8
			public unsafe int index
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.ObjectCompilerGeneratedNPrivateSealedInincoInTarUnique.NativeFieldInfoPtr_index);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.ObjectCompilerGeneratedNPrivateSealedInincoInTarUnique.NativeFieldInfoPtr_index)) = value;
				}
			}

			// Token: 0x17000F3F RID: 3903
			// (get) Token: 0x0600315C RID: 12636 RVA: 0x000FA6FC File Offset: 0x000F88FC
			// (set) Token: 0x0600315D RID: 12637 RVA: 0x000FA724 File Offset: 0x000F8924
			public unsafe int count
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.ObjectCompilerGeneratedNPrivateSealedInincoInTarUnique.NativeFieldInfoPtr_count);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.ObjectCompilerGeneratedNPrivateSealedInincoInTarUnique.NativeFieldInfoPtr_count)) = value;
				}
			}

			// Token: 0x17000F40 RID: 3904
			// (get) Token: 0x0600315E RID: 12638 RVA: 0x000FA748 File Offset: 0x000F8948
			// (set) Token: 0x0600315F RID: 12639 RVA: 0x000FA771 File Offset: 0x000F8971
			public unsafe Il2CppArrayBase<T> array
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.ObjectCompilerGeneratedNPrivateSealedInincoInTarUnique.NativeFieldInfoPtr_array);
					return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.ObjectCompilerGeneratedNPrivateSealedInincoInTarUnique.NativeFieldInfoPtr_array), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400263C RID: 9788
			private static readonly IntPtr NativeFieldInfoPtr_index;

			// Token: 0x0400263D RID: 9789
			private static readonly IntPtr NativeFieldInfoPtr_count;

			// Token: 0x0400263E RID: 9790
			private static readonly IntPtr NativeFieldInfoPtr_array;

			// Token: 0x0400263F RID: 9791
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04002640 RID: 9792
			private static readonly IntPtr NativeMethodInfoPtr__CopyTo_b__0_Internal_Boolean_Node_T_0;
		}

		// Token: 0x02000350 RID: 848
		[ObfuscatedName("System.Collections.Generic.SortedSet`1/<>c__DisplayClass53_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedIninObobUnique : Object
		{
			// Token: 0x06003160 RID: 12640 RVA: 0x000FA798 File Offset: 0x000F8998
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedIninObobUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SortedSet<T>.ObjectCompilerGeneratedNPrivateSealedIninObobUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.ObjectCompilerGeneratedNPrivateSealedIninObobUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06003161 RID: 12641 RVA: 0x000FA7E4 File Offset: 0x000F89E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 618588, XrefRangeEnd = 618592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _System_Collections_ICollection_CopyTo_b__0(SortedSet<T>.Node node)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedSet<T>.ObjectCompilerGeneratedNPrivateSealedIninObobUnique.NativeMethodInfoPtr__System_Collections_ICollection_CopyTo_b__0_Internal_Boolean_Node_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06003162 RID: 12642 RVA: 0x000FA84C File Offset: 0x000F8A4C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedIninObobUnique()
			{
				Il2CppClassPointerStore<SortedSet<T>.ObjectCompilerGeneratedNPrivateSealedIninObobUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SortedSet<T>>.NativeClassPtr, "<>c__DisplayClass53_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SortedSet<T>.ObjectCompilerGeneratedNPrivateSealedIninObobUnique>.NativeClassPtr);
				SortedSet<T>.ObjectCompilerGeneratedNPrivateSealedIninObobUnique.NativeFieldInfoPtr_index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortedSet<T>.ObjectCompilerGeneratedNPrivateSealedIninObobUnique>.NativeClassPtr, "index");
				SortedSet<T>.ObjectCompilerGeneratedNPrivateSealedIninObobUnique.NativeFieldInfoPtr_objects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortedSet<T>.ObjectCompilerGeneratedNPrivateSealedIninObobUnique>.NativeClassPtr, "objects");
				SortedSet<T>.ObjectCompilerGeneratedNPrivateSealedIninObobUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.ObjectCompilerGeneratedNPrivateSealedIninObobUnique>.NativeClassPtr, 100669335);
				SortedSet<T>.ObjectCompilerGeneratedNPrivateSealedIninObobUnique.NativeMethodInfoPtr__System_Collections_ICollection_CopyTo_b__0_Internal_Boolean_Node_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedSet<T>.ObjectCompilerGeneratedNPrivateSealedIninObobUnique>.NativeClassPtr, 100669336);
			}

			// Token: 0x06003163 RID: 12643 RVA: 0x0000257C File Offset: 0x0000077C
			public ObjectCompilerGeneratedNPrivateSealedIninObobUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000F41 RID: 3905
			// (get) Token: 0x06003164 RID: 12644 RVA: 0x000FA904 File Offset: 0x000F8B04
			// (set) Token: 0x06003165 RID: 12645 RVA: 0x000FA92C File Offset: 0x000F8B2C
			public unsafe int index
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.ObjectCompilerGeneratedNPrivateSealedIninObobUnique.NativeFieldInfoPtr_index);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.ObjectCompilerGeneratedNPrivateSealedIninObobUnique.NativeFieldInfoPtr_index)) = value;
				}
			}

			// Token: 0x17000F42 RID: 3906
			// (get) Token: 0x06003166 RID: 12646 RVA: 0x000FA950 File Offset: 0x000F8B50
			// (set) Token: 0x06003167 RID: 12647 RVA: 0x000FA984 File Offset: 0x000F8B84
			public unsafe Il2CppReferenceArray<Object> objects
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.ObjectCompilerGeneratedNPrivateSealedIninObobUnique.NativeFieldInfoPtr_objects);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedSet<T>.ObjectCompilerGeneratedNPrivateSealedIninObobUnique.NativeFieldInfoPtr_objects), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04002641 RID: 9793
			private static readonly IntPtr NativeFieldInfoPtr_index;

			// Token: 0x04002642 RID: 9794
			private static readonly IntPtr NativeFieldInfoPtr_objects;

			// Token: 0x04002643 RID: 9795
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04002644 RID: 9796
			private static readonly IntPtr NativeMethodInfoPtr__System_Collections_ICollection_CopyTo_b__0_Internal_Boolean_Node_T_0;
		}
	}
}
