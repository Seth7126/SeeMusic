using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Threading;

namespace Il2CppSystem.Collections.Concurrent
{
	// Token: 0x0200032D RID: 813
	[Serializable]
	public class ConcurrentBag<T> : Object
	{
		// Token: 0x06002EC1 RID: 11969 RVA: 0x000EB454 File Offset: 0x000E9654
		[CallerCount(43)]
		[CachedScanResults(RefRangeStart = 617120, RefRangeEnd = 617163, XrefRangeStart = 617115, XrefRangeEnd = 617120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConcurrentBag()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConcurrentBag<T>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentBag<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002EC2 RID: 11970 RVA: 0x000EB4A0 File Offset: 0x000E96A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 617163, RefRangeEnd = 617164, XrefRangeStart = 617163, XrefRangeEnd = 617163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(T item)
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
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ConcurrentBag<T>.NativeMethodInfoPtr_Add_Public_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x06002EC3 RID: 11971 RVA: 0x000EB538 File Offset: 0x000E9738
		[CallerCount(0)]
		public unsafe ConcurrentBag<T>.WorkStealingQueue GetCurrentThreadWorkStealingQueue(bool forceCreate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref forceCreate;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentBag<T>.NativeMethodInfoPtr_GetCurrentThreadWorkStealingQueue_Private_WorkStealingQueue_T_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConcurrentBag<T>.WorkStealingQueue>(intPtr3) : null;
			}
		}

		// Token: 0x06002EC4 RID: 11972 RVA: 0x000EB5A0 File Offset: 0x000E97A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 617164, XrefRangeEnd = 617173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConcurrentBag<T>.WorkStealingQueue CreateWorkStealingQueueForCurrentThread()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentBag<T>.NativeMethodInfoPtr_CreateWorkStealingQueueForCurrentThread_Private_WorkStealingQueue_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConcurrentBag<T>.WorkStealingQueue>(intPtr3) : null;
		}

		// Token: 0x06002EC5 RID: 11973 RVA: 0x000EB5F8 File Offset: 0x000E97F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 617173, XrefRangeEnd = 617175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConcurrentBag<T>.WorkStealingQueue GetUnownedWorkStealingQueue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentBag<T>.NativeMethodInfoPtr_GetUnownedWorkStealingQueue_Private_WorkStealingQueue_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConcurrentBag<T>.WorkStealingQueue>(intPtr3) : null;
		}

		// Token: 0x06002EC6 RID: 11974 RVA: 0x000EB650 File Offset: 0x000E9850
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 617175, XrefRangeEnd = 617177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentBag<T>.NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Il2CppArrayBase_1_T_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002EC7 RID: 11975 RVA: 0x000EB6BC File Offset: 0x000E98BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 617177, XrefRangeEnd = 617178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CopyFromEachQueueToArray(Il2CppArrayBase<T> array, int index)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentBag<T>.NativeMethodInfoPtr_CopyFromEachQueueToArray_Private_Int32_Il2CppArrayBase_1_T_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002EC8 RID: 11976 RVA: 0x000EB738 File Offset: 0x000E9938
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 617178, XrefRangeEnd = 617182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentBag<T>.NativeMethodInfoPtr_System_Collections_ICollection_CopyTo_Private_Virtual_Final_New_Void_Array_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002EC9 RID: 11977 RVA: 0x000EB7A4 File Offset: 0x000E99A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 617182, XrefRangeEnd = 617186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Il2CppArrayBase<T> ToArray()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentBag<T>.NativeMethodInfoPtr_ToArray_Public_Virtual_Final_New_Il2CppArrayBase_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
		}

		// Token: 0x06002ECA RID: 11978 RVA: 0x000EB7F0 File Offset: 0x000E99F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 617186, XrefRangeEnd = 617188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator<T> GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentBag<T>.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<T>>(intPtr3) : null;
		}

		// Token: 0x06002ECB RID: 11979 RVA: 0x000EB848 File Offset: 0x000E9A48
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 617188, RefRangeEnd = 617190, XrefRangeStart = 617188, XrefRangeEnd = 617188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator System_Collections_IEnumerable_GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentBag<T>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x17000E6A RID: 3690
		// (get) Token: 0x06002ECC RID: 11980 RVA: 0x000EB8A0 File Offset: 0x000E9AA0
		public unsafe virtual int Count
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 617190, XrefRangeEnd = 617192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentBag<T>.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E6B RID: 3691
		// (get) Token: 0x06002ECD RID: 11981 RVA: 0x000EB8F0 File Offset: 0x000E9AF0
		public unsafe int DangerousCount
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 617192, XrefRangeEnd = 617194, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentBag<T>.NativeMethodInfoPtr_get_DangerousCount_Private_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E6C RID: 3692
		// (get) Token: 0x06002ECE RID: 11982 RVA: 0x000EB940 File Offset: 0x000E9B40
		public unsafe virtual bool System.Collections.ICollection.IsSynchronized
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentBag<T>.NativeMethodInfoPtr_System_Collections_ICollection_get_IsSynchronized_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E6D RID: 3693
		// (get) Token: 0x06002ECF RID: 11983 RVA: 0x000EB990 File Offset: 0x000E9B90
		public unsafe virtual Object System.Collections.ICollection.SyncRoot
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 617194, XrefRangeEnd = 617201, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentBag<T>.NativeMethodInfoPtr_System_Collections_ICollection_get_SyncRoot_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x17000E6E RID: 3694
		// (get) Token: 0x06002ED0 RID: 11984 RVA: 0x000EB9E8 File Offset: 0x000E9BE8
		public unsafe Object GlobalQueuesLock
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentBag<T>.NativeMethodInfoPtr_get_GlobalQueuesLock_Private_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06002ED1 RID: 11985 RVA: 0x000EBA40 File Offset: 0x000E9C40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 617201, XrefRangeEnd = 617213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FreezeBag(ref bool lockTaken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &lockTaken;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentBag<T>.NativeMethodInfoPtr_FreezeBag_Private_Void_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002ED2 RID: 11986 RVA: 0x000EBA98 File Offset: 0x000E9C98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 617213, XrefRangeEnd = 617216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnfreezeBag(bool lockTaken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lockTaken;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentBag<T>.NativeMethodInfoPtr_UnfreezeBag_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002ED3 RID: 11987 RVA: 0x000EBAEC File Offset: 0x000E9CEC
		// Note: this type is marked as 'beforefieldinit'.
		static ConcurrentBag()
		{
			Il2CppClassPointerStore<ConcurrentBag<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("System.dll", "System.Collections.Concurrent", "ConcurrentBag`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConcurrentBag<T>>.NativeClassPtr);
			ConcurrentBag<T>.NativeFieldInfoPtr__locals = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentBag<T>>.NativeClassPtr, "_locals");
			ConcurrentBag<T>.NativeFieldInfoPtr__workStealingQueues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentBag<T>>.NativeClassPtr, "_workStealingQueues");
			ConcurrentBag<T>.NativeFieldInfoPtr__emptyToNonEmptyListTransitionCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentBag<T>>.NativeClassPtr, "_emptyToNonEmptyListTransitionCount");
			ConcurrentBag<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentBag<T>>.NativeClassPtr, 100668970);
			ConcurrentBag<T>.NativeMethodInfoPtr_Add_Public_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentBag<T>>.NativeClassPtr, 100668971);
			ConcurrentBag<T>.NativeMethodInfoPtr_GetCurrentThreadWorkStealingQueue_Private_WorkStealingQueue_T_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentBag<T>>.NativeClassPtr, 100668972);
			ConcurrentBag<T>.NativeMethodInfoPtr_CreateWorkStealingQueueForCurrentThread_Private_WorkStealingQueue_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentBag<T>>.NativeClassPtr, 100668973);
			ConcurrentBag<T>.NativeMethodInfoPtr_GetUnownedWorkStealingQueue_Private_WorkStealingQueue_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentBag<T>>.NativeClassPtr, 100668974);
			ConcurrentBag<T>.NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Il2CppArrayBase_1_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentBag<T>>.NativeClassPtr, 100668975);
			ConcurrentBag<T>.NativeMethodInfoPtr_CopyFromEachQueueToArray_Private_Int32_Il2CppArrayBase_1_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentBag<T>>.NativeClassPtr, 100668976);
			ConcurrentBag<T>.NativeMethodInfoPtr_System_Collections_ICollection_CopyTo_Private_Virtual_Final_New_Void_Array_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentBag<T>>.NativeClassPtr, 100668977);
			ConcurrentBag<T>.NativeMethodInfoPtr_ToArray_Public_Virtual_Final_New_Il2CppArrayBase_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentBag<T>>.NativeClassPtr, 100668978);
			ConcurrentBag<T>.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentBag<T>>.NativeClassPtr, 100668979);
			ConcurrentBag<T>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentBag<T>>.NativeClassPtr, 100668980);
			ConcurrentBag<T>.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentBag<T>>.NativeClassPtr, 100668981);
			ConcurrentBag<T>.NativeMethodInfoPtr_get_DangerousCount_Private_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentBag<T>>.NativeClassPtr, 100668982);
			ConcurrentBag<T>.NativeMethodInfoPtr_System_Collections_ICollection_get_IsSynchronized_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentBag<T>>.NativeClassPtr, 100668983);
			ConcurrentBag<T>.NativeMethodInfoPtr_System_Collections_ICollection_get_SyncRoot_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentBag<T>>.NativeClassPtr, 100668984);
			ConcurrentBag<T>.NativeMethodInfoPtr_get_GlobalQueuesLock_Private_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentBag<T>>.NativeClassPtr, 100668985);
			ConcurrentBag<T>.NativeMethodInfoPtr_FreezeBag_Private_Void_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentBag<T>>.NativeClassPtr, 100668986);
			ConcurrentBag<T>.NativeMethodInfoPtr_UnfreezeBag_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentBag<T>>.NativeClassPtr, 100668987);
		}

		// Token: 0x06002ED4 RID: 11988 RVA: 0x0000257C File Offset: 0x0000077C
		public ConcurrentBag(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E67 RID: 3687
		// (get) Token: 0x06002ED5 RID: 11989 RVA: 0x000EBCFC File Offset: 0x000E9EFC
		// (set) Token: 0x06002ED6 RID: 11990 RVA: 0x000EBD30 File Offset: 0x000E9F30
		public unsafe ThreadLocal<ConcurrentBag<T>.WorkStealingQueue> _locals
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentBag<T>.NativeFieldInfoPtr__locals);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThreadLocal<ConcurrentBag<T>.WorkStealingQueue>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentBag<T>.NativeFieldInfoPtr__locals), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E68 RID: 3688
		// (get) Token: 0x06002ED7 RID: 11991 RVA: 0x000EBD58 File Offset: 0x000E9F58
		// (set) Token: 0x06002ED8 RID: 11992 RVA: 0x000EBD8C File Offset: 0x000E9F8C
		public unsafe ConcurrentBag<T>.WorkStealingQueue _workStealingQueues
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentBag<T>.NativeFieldInfoPtr__workStealingQueues);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConcurrentBag<T>.WorkStealingQueue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentBag<T>.NativeFieldInfoPtr__workStealingQueues), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E69 RID: 3689
		// (get) Token: 0x06002ED9 RID: 11993 RVA: 0x000EBDB4 File Offset: 0x000E9FB4
		// (set) Token: 0x06002EDA RID: 11994 RVA: 0x000EBDDC File Offset: 0x000E9FDC
		public unsafe long _emptyToNonEmptyListTransitionCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentBag<T>.NativeFieldInfoPtr__emptyToNonEmptyListTransitionCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentBag<T>.NativeFieldInfoPtr__emptyToNonEmptyListTransitionCount)) = value;
			}
		}

		// Token: 0x04002462 RID: 9314
		private static readonly IntPtr NativeFieldInfoPtr__locals;

		// Token: 0x04002463 RID: 9315
		private static readonly IntPtr NativeFieldInfoPtr__workStealingQueues;

		// Token: 0x04002464 RID: 9316
		private static readonly IntPtr NativeFieldInfoPtr__emptyToNonEmptyListTransitionCount;

		// Token: 0x04002465 RID: 9317
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04002466 RID: 9318
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Void_T_0;

		// Token: 0x04002467 RID: 9319
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentThreadWorkStealingQueue_Private_WorkStealingQueue_T_Boolean_0;

		// Token: 0x04002468 RID: 9320
		private static readonly IntPtr NativeMethodInfoPtr_CreateWorkStealingQueueForCurrentThread_Private_WorkStealingQueue_T_0;

		// Token: 0x04002469 RID: 9321
		private static readonly IntPtr NativeMethodInfoPtr_GetUnownedWorkStealingQueue_Private_WorkStealingQueue_T_0;

		// Token: 0x0400246A RID: 9322
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Il2CppArrayBase_1_T_Int32_0;

		// Token: 0x0400246B RID: 9323
		private static readonly IntPtr NativeMethodInfoPtr_CopyFromEachQueueToArray_Private_Int32_Il2CppArrayBase_1_T_Int32_0;

		// Token: 0x0400246C RID: 9324
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_ICollection_CopyTo_Private_Virtual_Final_New_Void_Array_Int32_0;

		// Token: 0x0400246D RID: 9325
		private static readonly IntPtr NativeMethodInfoPtr_ToArray_Public_Virtual_Final_New_Il2CppArrayBase_1_T_0;

		// Token: 0x0400246E RID: 9326
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_T_0;

		// Token: 0x0400246F RID: 9327
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

		// Token: 0x04002470 RID: 9328
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x04002471 RID: 9329
		private static readonly IntPtr NativeMethodInfoPtr_get_DangerousCount_Private_get_Int32_0;

		// Token: 0x04002472 RID: 9330
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_ICollection_get_IsSynchronized_Private_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04002473 RID: 9331
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_ICollection_get_SyncRoot_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x04002474 RID: 9332
		private static readonly IntPtr NativeMethodInfoPtr_get_GlobalQueuesLock_Private_get_Object_0;

		// Token: 0x04002475 RID: 9333
		private static readonly IntPtr NativeMethodInfoPtr_FreezeBag_Private_Void_byref_Boolean_0;

		// Token: 0x04002476 RID: 9334
		private static readonly IntPtr NativeMethodInfoPtr_UnfreezeBag_Private_Void_Boolean_0;

		// Token: 0x0200032E RID: 814
		public sealed class WorkStealingQueue : Object
		{
			// Token: 0x06002EDB RID: 11995 RVA: 0x000EBE00 File Offset: 0x000EA000
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 617044, XrefRangeEnd = 617052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe WorkStealingQueue(ConcurrentBag<T>.WorkStealingQueue nextQueue)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConcurrentBag<T>.WorkStealingQueue>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(nextQueue);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentBag<T>.WorkStealingQueue.NativeMethodInfoPtr__ctor_Internal_Void_WorkStealingQueue_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002EDC RID: 11996 RVA: 0x000EBE64 File Offset: 0x000EA064
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 617052, XrefRangeEnd = 617109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void LocalPush(T item, ref long emptyToNonEmptyListTransitionCount)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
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
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &emptyToNonEmptyListTransitionCount;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ConcurrentBag<T>.WorkStealingQueue.NativeMethodInfoPtr_LocalPush_Internal_Void_T_byref_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}

			// Token: 0x06002EDD RID: 11997 RVA: 0x000EBF10 File Offset: 0x000EA110
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 617109, XrefRangeEnd = 617113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int DangerousCopyTo(Il2CppArrayBase<T> array, int arrayIndex)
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentBag<T>.WorkStealingQueue.NativeMethodInfoPtr_DangerousCopyTo_Internal_Int32_Il2CppArrayBase_1_T_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17000E79 RID: 3705
			// (get) Token: 0x06002EDE RID: 11998 RVA: 0x000EBF8C File Offset: 0x000EA18C
			public unsafe int DangerousCount
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentBag<T>.WorkStealingQueue.NativeMethodInfoPtr_get_DangerousCount_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002EDF RID: 11999 RVA: 0x000EBFDC File Offset: 0x000EA1DC
			// Note: this type is marked as 'beforefieldinit'.
			static WorkStealingQueue()
			{
				Il2CppClassPointerStore<ConcurrentBag<T>.WorkStealingQueue>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ConcurrentBag<T>>.NativeClassPtr, "WorkStealingQueue"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConcurrentBag<T>.WorkStealingQueue>.NativeClassPtr);
				ConcurrentBag<T>.WorkStealingQueue.NativeFieldInfoPtr__headIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentBag<T>.WorkStealingQueue>.NativeClassPtr, "_headIndex");
				ConcurrentBag<T>.WorkStealingQueue.NativeFieldInfoPtr__tailIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentBag<T>.WorkStealingQueue>.NativeClassPtr, "_tailIndex");
				ConcurrentBag<T>.WorkStealingQueue.NativeFieldInfoPtr__array = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentBag<T>.WorkStealingQueue>.NativeClassPtr, "_array");
				ConcurrentBag<T>.WorkStealingQueue.NativeFieldInfoPtr__mask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentBag<T>.WorkStealingQueue>.NativeClassPtr, "_mask");
				ConcurrentBag<T>.WorkStealingQueue.NativeFieldInfoPtr__addTakeCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentBag<T>.WorkStealingQueue>.NativeClassPtr, "_addTakeCount");
				ConcurrentBag<T>.WorkStealingQueue.NativeFieldInfoPtr__stealCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentBag<T>.WorkStealingQueue>.NativeClassPtr, "_stealCount");
				ConcurrentBag<T>.WorkStealingQueue.NativeFieldInfoPtr__currentOp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentBag<T>.WorkStealingQueue>.NativeClassPtr, "_currentOp");
				ConcurrentBag<T>.WorkStealingQueue.NativeFieldInfoPtr__frozen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentBag<T>.WorkStealingQueue>.NativeClassPtr, "_frozen");
				ConcurrentBag<T>.WorkStealingQueue.NativeFieldInfoPtr__nextQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentBag<T>.WorkStealingQueue>.NativeClassPtr, "_nextQueue");
				ConcurrentBag<T>.WorkStealingQueue.NativeFieldInfoPtr__ownerThreadId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentBag<T>.WorkStealingQueue>.NativeClassPtr, "_ownerThreadId");
				ConcurrentBag<T>.WorkStealingQueue.NativeMethodInfoPtr__ctor_Internal_Void_WorkStealingQueue_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentBag<T>.WorkStealingQueue>.NativeClassPtr, 100668988);
				ConcurrentBag<T>.WorkStealingQueue.NativeMethodInfoPtr_LocalPush_Internal_Void_T_byref_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentBag<T>.WorkStealingQueue>.NativeClassPtr, 100668989);
				ConcurrentBag<T>.WorkStealingQueue.NativeMethodInfoPtr_DangerousCopyTo_Internal_Int32_Il2CppArrayBase_1_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentBag<T>.WorkStealingQueue>.NativeClassPtr, 100668990);
				ConcurrentBag<T>.WorkStealingQueue.NativeMethodInfoPtr_get_DangerousCount_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentBag<T>.WorkStealingQueue>.NativeClassPtr, 100668991);
			}

			// Token: 0x06002EE0 RID: 12000 RVA: 0x0000257C File Offset: 0x0000077C
			public WorkStealingQueue(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000E6F RID: 3695
			// (get) Token: 0x06002EE1 RID: 12001 RVA: 0x000EC15C File Offset: 0x000EA35C
			// (set) Token: 0x06002EE2 RID: 12002 RVA: 0x000EC184 File Offset: 0x000EA384
			public unsafe int _headIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentBag<T>.WorkStealingQueue.NativeFieldInfoPtr__headIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentBag<T>.WorkStealingQueue.NativeFieldInfoPtr__headIndex)) = value;
				}
			}

			// Token: 0x17000E70 RID: 3696
			// (get) Token: 0x06002EE3 RID: 12003 RVA: 0x000EC1A8 File Offset: 0x000EA3A8
			// (set) Token: 0x06002EE4 RID: 12004 RVA: 0x000EC1D0 File Offset: 0x000EA3D0
			public unsafe int _tailIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentBag<T>.WorkStealingQueue.NativeFieldInfoPtr__tailIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentBag<T>.WorkStealingQueue.NativeFieldInfoPtr__tailIndex)) = value;
				}
			}

			// Token: 0x17000E71 RID: 3697
			// (get) Token: 0x06002EE5 RID: 12005 RVA: 0x000EC1F4 File Offset: 0x000EA3F4
			// (set) Token: 0x06002EE6 RID: 12006 RVA: 0x000EC21D File Offset: 0x000EA41D
			public unsafe Il2CppArrayBase<T> _array
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentBag<T>.WorkStealingQueue.NativeFieldInfoPtr__array);
					return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentBag<T>.WorkStealingQueue.NativeFieldInfoPtr__array), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000E72 RID: 3698
			// (get) Token: 0x06002EE7 RID: 12007 RVA: 0x000EC244 File Offset: 0x000EA444
			// (set) Token: 0x06002EE8 RID: 12008 RVA: 0x000EC26C File Offset: 0x000EA46C
			public unsafe int _mask
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentBag<T>.WorkStealingQueue.NativeFieldInfoPtr__mask);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentBag<T>.WorkStealingQueue.NativeFieldInfoPtr__mask)) = value;
				}
			}

			// Token: 0x17000E73 RID: 3699
			// (get) Token: 0x06002EE9 RID: 12009 RVA: 0x000EC290 File Offset: 0x000EA490
			// (set) Token: 0x06002EEA RID: 12010 RVA: 0x000EC2B8 File Offset: 0x000EA4B8
			public unsafe int _addTakeCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentBag<T>.WorkStealingQueue.NativeFieldInfoPtr__addTakeCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentBag<T>.WorkStealingQueue.NativeFieldInfoPtr__addTakeCount)) = value;
				}
			}

			// Token: 0x17000E74 RID: 3700
			// (get) Token: 0x06002EEB RID: 12011 RVA: 0x000EC2DC File Offset: 0x000EA4DC
			// (set) Token: 0x06002EEC RID: 12012 RVA: 0x000EC304 File Offset: 0x000EA504
			public unsafe int _stealCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentBag<T>.WorkStealingQueue.NativeFieldInfoPtr__stealCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentBag<T>.WorkStealingQueue.NativeFieldInfoPtr__stealCount)) = value;
				}
			}

			// Token: 0x17000E75 RID: 3701
			// (get) Token: 0x06002EED RID: 12013 RVA: 0x000EC328 File Offset: 0x000EA528
			// (set) Token: 0x06002EEE RID: 12014 RVA: 0x000EC350 File Offset: 0x000EA550
			public unsafe int _currentOp
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentBag<T>.WorkStealingQueue.NativeFieldInfoPtr__currentOp);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentBag<T>.WorkStealingQueue.NativeFieldInfoPtr__currentOp)) = value;
				}
			}

			// Token: 0x17000E76 RID: 3702
			// (get) Token: 0x06002EEF RID: 12015 RVA: 0x000EC374 File Offset: 0x000EA574
			// (set) Token: 0x06002EF0 RID: 12016 RVA: 0x000EC39C File Offset: 0x000EA59C
			public unsafe bool _frozen
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentBag<T>.WorkStealingQueue.NativeFieldInfoPtr__frozen);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentBag<T>.WorkStealingQueue.NativeFieldInfoPtr__frozen)) = value;
				}
			}

			// Token: 0x17000E77 RID: 3703
			// (get) Token: 0x06002EF1 RID: 12017 RVA: 0x000EC3C0 File Offset: 0x000EA5C0
			// (set) Token: 0x06002EF2 RID: 12018 RVA: 0x000EC3F4 File Offset: 0x000EA5F4
			public unsafe ConcurrentBag<T>.WorkStealingQueue _nextQueue
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentBag<T>.WorkStealingQueue.NativeFieldInfoPtr__nextQueue);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConcurrentBag<T>.WorkStealingQueue>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentBag<T>.WorkStealingQueue.NativeFieldInfoPtr__nextQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000E78 RID: 3704
			// (get) Token: 0x06002EF3 RID: 12019 RVA: 0x000EC41C File Offset: 0x000EA61C
			// (set) Token: 0x06002EF4 RID: 12020 RVA: 0x000EC444 File Offset: 0x000EA644
			public unsafe int _ownerThreadId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentBag<T>.WorkStealingQueue.NativeFieldInfoPtr__ownerThreadId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentBag<T>.WorkStealingQueue.NativeFieldInfoPtr__ownerThreadId)) = value;
				}
			}

			// Token: 0x04002477 RID: 9335
			private static readonly IntPtr NativeFieldInfoPtr__headIndex;

			// Token: 0x04002478 RID: 9336
			private static readonly IntPtr NativeFieldInfoPtr__tailIndex;

			// Token: 0x04002479 RID: 9337
			private static readonly IntPtr NativeFieldInfoPtr__array;

			// Token: 0x0400247A RID: 9338
			private static readonly IntPtr NativeFieldInfoPtr__mask;

			// Token: 0x0400247B RID: 9339
			private static readonly IntPtr NativeFieldInfoPtr__addTakeCount;

			// Token: 0x0400247C RID: 9340
			private static readonly IntPtr NativeFieldInfoPtr__stealCount;

			// Token: 0x0400247D RID: 9341
			private static readonly IntPtr NativeFieldInfoPtr__currentOp;

			// Token: 0x0400247E RID: 9342
			private static readonly IntPtr NativeFieldInfoPtr__frozen;

			// Token: 0x0400247F RID: 9343
			private static readonly IntPtr NativeFieldInfoPtr__nextQueue;

			// Token: 0x04002480 RID: 9344
			private static readonly IntPtr NativeFieldInfoPtr__ownerThreadId;

			// Token: 0x04002481 RID: 9345
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_WorkStealingQueue_T_0;

			// Token: 0x04002482 RID: 9346
			private static readonly IntPtr NativeMethodInfoPtr_LocalPush_Internal_Void_T_byref_Int64_0;

			// Token: 0x04002483 RID: 9347
			private static readonly IntPtr NativeMethodInfoPtr_DangerousCopyTo_Internal_Int32_Il2CppArrayBase_1_T_Int32_0;

			// Token: 0x04002484 RID: 9348
			private static readonly IntPtr NativeMethodInfoPtr_get_DangerousCount_Internal_get_Int32_0;
		}

		// Token: 0x0200032F RID: 815
		[Serializable]
		public sealed class Enumerator : Object
		{
			// Token: 0x06002EF5 RID: 12021 RVA: 0x000EC468 File Offset: 0x000EA668
			[CallerCount(194)]
			[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Enumerator(Il2CppArrayBase<T> array)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConcurrentBag<T>.Enumerator>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentBag<T>.Enumerator.NativeMethodInfoPtr__ctor_Public_Void_Il2CppArrayBase_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002EF6 RID: 12022 RVA: 0x000EC4CC File Offset: 0x000EA6CC
			[CallerCount(0)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentBag<T>.Enumerator.NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17000E7D RID: 3709
			// (get) Token: 0x06002EF7 RID: 12023 RVA: 0x000EC51C File Offset: 0x000EA71C
			public unsafe T Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentBag<T>.Enumerator.NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
				}
			}

			// Token: 0x17000E7E RID: 3710
			// (get) Token: 0x06002EF8 RID: 12024 RVA: 0x000EC56C File Offset: 0x000EA76C
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 617113, XrefRangeEnd = 617115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentBag<T>.Enumerator.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06002EF9 RID: 12025 RVA: 0x000EC5C4 File Offset: 0x000EA7C4
			[CallerCount(0)]
			public unsafe void Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentBag<T>.Enumerator.NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002EFA RID: 12026 RVA: 0x000EC608 File Offset: 0x000EA808
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentBag<T>.Enumerator.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002EFB RID: 12027 RVA: 0x000EC64C File Offset: 0x000EA84C
			// Note: this type is marked as 'beforefieldinit'.
			static Enumerator()
			{
				Il2CppClassPointerStore<ConcurrentBag<T>.Enumerator>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ConcurrentBag<T>>.NativeClassPtr, "Enumerator"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConcurrentBag<T>.Enumerator>.NativeClassPtr);
				ConcurrentBag<T>.Enumerator.NativeFieldInfoPtr__array = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentBag<T>.Enumerator>.NativeClassPtr, "_array");
				ConcurrentBag<T>.Enumerator.NativeFieldInfoPtr__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentBag<T>.Enumerator>.NativeClassPtr, "_current");
				ConcurrentBag<T>.Enumerator.NativeFieldInfoPtr__index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentBag<T>.Enumerator>.NativeClassPtr, "_index");
				ConcurrentBag<T>.Enumerator.NativeMethodInfoPtr__ctor_Public_Void_Il2CppArrayBase_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentBag<T>.Enumerator>.NativeClassPtr, 100668992);
				ConcurrentBag<T>.Enumerator.NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentBag<T>.Enumerator>.NativeClassPtr, 100668993);
				ConcurrentBag<T>.Enumerator.NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentBag<T>.Enumerator>.NativeClassPtr, 100668994);
				ConcurrentBag<T>.Enumerator.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentBag<T>.Enumerator>.NativeClassPtr, 100668995);
				ConcurrentBag<T>.Enumerator.NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentBag<T>.Enumerator>.NativeClassPtr, 100668996);
				ConcurrentBag<T>.Enumerator.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentBag<T>.Enumerator>.NativeClassPtr, 100668997);
			}

			// Token: 0x06002EFC RID: 12028 RVA: 0x0000257C File Offset: 0x0000077C
			public Enumerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000E7A RID: 3706
			// (get) Token: 0x06002EFD RID: 12029 RVA: 0x000EC768 File Offset: 0x000EA968
			// (set) Token: 0x06002EFE RID: 12030 RVA: 0x000EC791 File Offset: 0x000EA991
			public unsafe Il2CppArrayBase<T> _array
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentBag<T>.Enumerator.NativeFieldInfoPtr__array);
					return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentBag<T>.Enumerator.NativeFieldInfoPtr__array), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000E7B RID: 3707
			// (get) Token: 0x06002EFF RID: 12031 RVA: 0x000EC7B8 File Offset: 0x000EA9B8
			// (set) Token: 0x06002F00 RID: 12032 RVA: 0x000EC7E4 File Offset: 0x000EA9E4
			public unsafe T _current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentBag<T>.Enumerator.NativeFieldInfoPtr__current);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentBag<T>.Enumerator.NativeFieldInfoPtr__current);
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

			// Token: 0x17000E7C RID: 3708
			// (get) Token: 0x06002F01 RID: 12033 RVA: 0x000EC8A0 File Offset: 0x000EAAA0
			// (set) Token: 0x06002F02 RID: 12034 RVA: 0x000EC8C8 File Offset: 0x000EAAC8
			public unsafe int _index
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentBag<T>.Enumerator.NativeFieldInfoPtr__index);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentBag<T>.Enumerator.NativeFieldInfoPtr__index)) = value;
				}
			}

			// Token: 0x04002485 RID: 9349
			private static readonly IntPtr NativeFieldInfoPtr__array;

			// Token: 0x04002486 RID: 9350
			private static readonly IntPtr NativeFieldInfoPtr__current;

			// Token: 0x04002487 RID: 9351
			private static readonly IntPtr NativeFieldInfoPtr__index;

			// Token: 0x04002488 RID: 9352
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppArrayBase_1_T_0;

			// Token: 0x04002489 RID: 9353
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0;

			// Token: 0x0400248A RID: 9354
			private static readonly IntPtr NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_T_0;

			// Token: 0x0400248B RID: 9355
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x0400248C RID: 9356
			private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0;

			// Token: 0x0400248D RID: 9357
			private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;
		}
	}
}
