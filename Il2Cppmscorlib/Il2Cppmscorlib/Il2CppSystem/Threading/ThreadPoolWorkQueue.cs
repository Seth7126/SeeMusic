using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x0200029B RID: 667
	public sealed class ThreadPoolWorkQueue : Object
	{
		// Token: 0x06002091 RID: 8337 RVA: 0x000BE3C4 File Offset: 0x000BC5C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295514, XrefRangeEnd = 1295528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ThreadPoolWorkQueue()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ThreadPoolWorkQueue>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolWorkQueue.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002092 RID: 8338 RVA: 0x000BE410 File Offset: 0x000BC610
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295528, XrefRangeEnd = 1295541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ThreadPoolWorkQueueThreadLocals EnsureCurrentThreadHasQueue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolWorkQueue.NativeMethodInfoPtr_EnsureCurrentThreadHasQueue_Public_ThreadPoolWorkQueueThreadLocals_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ThreadPoolWorkQueueThreadLocals>(intPtr3) : null;
		}

		// Token: 0x06002093 RID: 8339 RVA: 0x000BE468 File Offset: 0x000BC668
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1295550, RefRangeEnd = 1295554, XrefRangeStart = 1295541, XrefRangeEnd = 1295550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureThreadRequested()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolWorkQueue.NativeMethodInfoPtr_EnsureThreadRequested_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002094 RID: 8340 RVA: 0x000BE4AC File Offset: 0x000BC6AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295554, XrefRangeEnd = 1295557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MarkThreadRequestSatisfied()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolWorkQueue.NativeMethodInfoPtr_MarkThreadRequestSatisfied_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002095 RID: 8341 RVA: 0x000BE4F0 File Offset: 0x000BC6F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295557, XrefRangeEnd = 1295589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Enqueue(IThreadPoolWorkItem callback, bool forceGlobal)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref forceGlobal;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolWorkQueue.NativeMethodInfoPtr_Enqueue_Public_Void_IThreadPoolWorkItem_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002096 RID: 8342 RVA: 0x000BE55C File Offset: 0x000BC75C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295589, XrefRangeEnd = 1295593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool LocalFindAndPop(IThreadPoolWorkItem callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolWorkQueue.NativeMethodInfoPtr_LocalFindAndPop_Internal_Boolean_IThreadPoolWorkItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002097 RID: 8343 RVA: 0x000BE5C4 File Offset: 0x000BC7C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295593, XrefRangeEnd = 1295624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dequeue(ThreadPoolWorkQueueThreadLocals tl, out IThreadPoolWorkItem callback, out bool missedSteal)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tl);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &missedSteal;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ThreadPoolWorkQueue.NativeMethodInfoPtr_Dequeue_Public_Void_ThreadPoolWorkQueueThreadLocals_byref_IThreadPoolWorkItem_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			callback = ((intPtr4 == 0) ? null : new IThreadPoolWorkItem(intPtr4));
		}

		// Token: 0x06002098 RID: 8344 RVA: 0x000BE660 File Offset: 0x000BC860
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1295669, RefRangeEnd = 1295670, XrefRangeStart = 1295624, XrefRangeEnd = 1295669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Dispatch()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolWorkQueue.NativeMethodInfoPtr_Dispatch_Internal_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002099 RID: 8345 RVA: 0x000BE6A4 File Offset: 0x000BC8A4
		// Note: this type is marked as 'beforefieldinit'.
		static ThreadPoolWorkQueue()
		{
			Il2CppClassPointerStore<ThreadPoolWorkQueue>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "ThreadPoolWorkQueue");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ThreadPoolWorkQueue>.NativeClassPtr);
			ThreadPoolWorkQueue.NativeFieldInfoPtr_queueHead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadPoolWorkQueue>.NativeClassPtr, "queueHead");
			ThreadPoolWorkQueue.NativeFieldInfoPtr_queueTail = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadPoolWorkQueue>.NativeClassPtr, "queueTail");
			ThreadPoolWorkQueue.NativeFieldInfoPtr_allThreadQueues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadPoolWorkQueue>.NativeClassPtr, "allThreadQueues");
			ThreadPoolWorkQueue.NativeFieldInfoPtr_numOutstandingThreadRequests = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadPoolWorkQueue>.NativeClassPtr, "numOutstandingThreadRequests");
			ThreadPoolWorkQueue.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolWorkQueue>.NativeClassPtr, 100668201);
			ThreadPoolWorkQueue.NativeMethodInfoPtr_EnsureCurrentThreadHasQueue_Public_ThreadPoolWorkQueueThreadLocals_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolWorkQueue>.NativeClassPtr, 100668202);
			ThreadPoolWorkQueue.NativeMethodInfoPtr_EnsureThreadRequested_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolWorkQueue>.NativeClassPtr, 100668203);
			ThreadPoolWorkQueue.NativeMethodInfoPtr_MarkThreadRequestSatisfied_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolWorkQueue>.NativeClassPtr, 100668204);
			ThreadPoolWorkQueue.NativeMethodInfoPtr_Enqueue_Public_Void_IThreadPoolWorkItem_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolWorkQueue>.NativeClassPtr, 100668205);
			ThreadPoolWorkQueue.NativeMethodInfoPtr_LocalFindAndPop_Internal_Boolean_IThreadPoolWorkItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolWorkQueue>.NativeClassPtr, 100668206);
			ThreadPoolWorkQueue.NativeMethodInfoPtr_Dequeue_Public_Void_ThreadPoolWorkQueueThreadLocals_byref_IThreadPoolWorkItem_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolWorkQueue>.NativeClassPtr, 100668207);
			ThreadPoolWorkQueue.NativeMethodInfoPtr_Dispatch_Internal_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolWorkQueue>.NativeClassPtr, 100668208);
		}

		// Token: 0x0600209A RID: 8346 RVA: 0x0000215C File Offset: 0x0000035C
		public ThreadPoolWorkQueue(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x0600209B RID: 8347 RVA: 0x000BE7C4 File Offset: 0x000BC9C4
		// (set) Token: 0x0600209C RID: 8348 RVA: 0x000BE7F8 File Offset: 0x000BC9F8
		public unsafe ThreadPoolWorkQueue.QueueSegment queueHead
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPoolWorkQueue.NativeFieldInfoPtr_queueHead);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThreadPoolWorkQueue.QueueSegment>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPoolWorkQueue.NativeFieldInfoPtr_queueHead), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x0600209D RID: 8349 RVA: 0x000BE820 File Offset: 0x000BCA20
		// (set) Token: 0x0600209E RID: 8350 RVA: 0x000BE854 File Offset: 0x000BCA54
		public unsafe ThreadPoolWorkQueue.QueueSegment queueTail
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPoolWorkQueue.NativeFieldInfoPtr_queueTail);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThreadPoolWorkQueue.QueueSegment>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPoolWorkQueue.NativeFieldInfoPtr_queueTail), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x0600209F RID: 8351 RVA: 0x000BE87C File Offset: 0x000BCA7C
		// (set) Token: 0x060020A0 RID: 8352 RVA: 0x000BE8A7 File Offset: 0x000BCAA7
		public unsafe static ThreadPoolWorkQueue.SparseArray<ThreadPoolWorkQueue.WorkStealingQueue> allThreadQueues
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ThreadPoolWorkQueue.NativeFieldInfoPtr_allThreadQueues, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThreadPoolWorkQueue.SparseArray<ThreadPoolWorkQueue.WorkStealingQueue>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ThreadPoolWorkQueue.NativeFieldInfoPtr_allThreadQueues, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x060020A1 RID: 8353 RVA: 0x000BE8BC File Offset: 0x000BCABC
		// (set) Token: 0x060020A2 RID: 8354 RVA: 0x000BE8E4 File Offset: 0x000BCAE4
		public unsafe int numOutstandingThreadRequests
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPoolWorkQueue.NativeFieldInfoPtr_numOutstandingThreadRequests);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPoolWorkQueue.NativeFieldInfoPtr_numOutstandingThreadRequests)) = value;
			}
		}

		// Token: 0x04001EFC RID: 7932
		private static readonly IntPtr NativeFieldInfoPtr_queueHead;

		// Token: 0x04001EFD RID: 7933
		private static readonly IntPtr NativeFieldInfoPtr_queueTail;

		// Token: 0x04001EFE RID: 7934
		private static readonly IntPtr NativeFieldInfoPtr_allThreadQueues;

		// Token: 0x04001EFF RID: 7935
		private static readonly IntPtr NativeFieldInfoPtr_numOutstandingThreadRequests;

		// Token: 0x04001F00 RID: 7936
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001F01 RID: 7937
		private static readonly IntPtr NativeMethodInfoPtr_EnsureCurrentThreadHasQueue_Public_ThreadPoolWorkQueueThreadLocals_0;

		// Token: 0x04001F02 RID: 7938
		private static readonly IntPtr NativeMethodInfoPtr_EnsureThreadRequested_Internal_Void_0;

		// Token: 0x04001F03 RID: 7939
		private static readonly IntPtr NativeMethodInfoPtr_MarkThreadRequestSatisfied_Internal_Void_0;

		// Token: 0x04001F04 RID: 7940
		private static readonly IntPtr NativeMethodInfoPtr_Enqueue_Public_Void_IThreadPoolWorkItem_Boolean_0;

		// Token: 0x04001F05 RID: 7941
		private static readonly IntPtr NativeMethodInfoPtr_LocalFindAndPop_Internal_Boolean_IThreadPoolWorkItem_0;

		// Token: 0x04001F06 RID: 7942
		private static readonly IntPtr NativeMethodInfoPtr_Dequeue_Public_Void_ThreadPoolWorkQueueThreadLocals_byref_IThreadPoolWorkItem_byref_Boolean_0;

		// Token: 0x04001F07 RID: 7943
		private static readonly IntPtr NativeMethodInfoPtr_Dispatch_Internal_Static_Boolean_0;

		// Token: 0x0200029C RID: 668
		public class SparseArray<T> : Object where T : class
		{
			// Token: 0x060020A3 RID: 8355 RVA: 0x000BE908 File Offset: 0x000BCB08
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295261, XrefRangeEnd = 1295266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SparseArray(int initialSize)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ThreadPoolWorkQueue.SparseArray<T>>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref initialSize;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolWorkQueue.SparseArray<T>.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x17000633 RID: 1587
			// (get) Token: 0x060020A4 RID: 8356 RVA: 0x000BE968 File Offset: 0x000BCB68
			public unsafe Il2CppArrayBase<T> Current
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 1295267, RefRangeEnd = 1295268, XrefRangeStart = 1295266, XrefRangeEnd = 1295267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolWorkQueue.SparseArray<T>.NativeMethodInfoPtr_get_Current_Internal_get_Il2CppArrayBase_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
				}
			}

			// Token: 0x060020A5 RID: 8357 RVA: 0x000BE9B4 File Offset: 0x000BCBB4
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1295287, RefRangeEnd = 1295288, XrefRangeStart = 1295268, XrefRangeEnd = 1295287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int Add(T e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = e;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref e;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ThreadPoolWorkQueue.SparseArray<T>.NativeMethodInfoPtr_Add_Internal_Int32_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					return *IL2CPP.il2cpp_object_unbox(intPtr2);
				}
			}

			// Token: 0x060020A6 RID: 8358 RVA: 0x000BEA5C File Offset: 0x000BCC5C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1295301, RefRangeEnd = 1295302, XrefRangeStart = 1295288, XrefRangeEnd = 1295301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Remove(T e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = e;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref e;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ThreadPoolWorkQueue.SparseArray<T>.NativeMethodInfoPtr_Remove_Internal_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				}
			}

			// Token: 0x060020A7 RID: 8359 RVA: 0x000BEAF4 File Offset: 0x000BCCF4
			// Note: this type is marked as 'beforefieldinit'.
			static SparseArray()
			{
				Il2CppClassPointerStore<ThreadPoolWorkQueue.SparseArray<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ThreadPoolWorkQueue>.NativeClassPtr, "SparseArray`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ThreadPoolWorkQueue.SparseArray<T>>.NativeClassPtr);
				ThreadPoolWorkQueue.SparseArray<T>.NativeFieldInfoPtr_m_array = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadPoolWorkQueue.SparseArray<T>>.NativeClassPtr, "m_array");
				ThreadPoolWorkQueue.SparseArray<T>.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolWorkQueue.SparseArray<T>>.NativeClassPtr, 100668210);
				ThreadPoolWorkQueue.SparseArray<T>.NativeMethodInfoPtr_get_Current_Internal_get_Il2CppArrayBase_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolWorkQueue.SparseArray<T>>.NativeClassPtr, 100668211);
				ThreadPoolWorkQueue.SparseArray<T>.NativeMethodInfoPtr_Add_Internal_Int32_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolWorkQueue.SparseArray<T>>.NativeClassPtr, 100668212);
				ThreadPoolWorkQueue.SparseArray<T>.NativeMethodInfoPtr_Remove_Internal_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolWorkQueue.SparseArray<T>>.NativeClassPtr, 100668213);
			}

			// Token: 0x060020A8 RID: 8360 RVA: 0x0000215C File Offset: 0x0000035C
			public SparseArray(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000632 RID: 1586
			// (get) Token: 0x060020A9 RID: 8361 RVA: 0x000BEBC0 File Offset: 0x000BCDC0
			// (set) Token: 0x060020AA RID: 8362 RVA: 0x000BEBE9 File Offset: 0x000BCDE9
			public unsafe Il2CppArrayBase<T> m_array
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPoolWorkQueue.SparseArray<T>.NativeFieldInfoPtr_m_array);
					return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPoolWorkQueue.SparseArray<T>.NativeFieldInfoPtr_m_array), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001F08 RID: 7944
			private static readonly IntPtr NativeFieldInfoPtr_m_array;

			// Token: 0x04001F09 RID: 7945
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_0;

			// Token: 0x04001F0A RID: 7946
			private static readonly IntPtr NativeMethodInfoPtr_get_Current_Internal_get_Il2CppArrayBase_1_T_0;

			// Token: 0x04001F0B RID: 7947
			private static readonly IntPtr NativeMethodInfoPtr_Add_Internal_Int32_T_0;

			// Token: 0x04001F0C RID: 7948
			private static readonly IntPtr NativeMethodInfoPtr_Remove_Internal_Void_T_0;
		}

		// Token: 0x0200029D RID: 669
		public class WorkStealingQueue : Object
		{
			// Token: 0x060020AB RID: 8363 RVA: 0x000BEC10 File Offset: 0x000BCE10
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1295364, RefRangeEnd = 1295365, XrefRangeStart = 1295302, XrefRangeEnd = 1295364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void LocalPush(IThreadPoolWorkItem obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolWorkQueue.WorkStealingQueue.NativeMethodInfoPtr_LocalPush_Public_Void_IThreadPoolWorkItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060020AC RID: 8364 RVA: 0x000BEC6C File Offset: 0x000BCE6C
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1295396, RefRangeEnd = 1295398, XrefRangeStart = 1295365, XrefRangeEnd = 1295396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool LocalFindAndPop(IThreadPoolWorkItem obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolWorkQueue.WorkStealingQueue.NativeMethodInfoPtr_LocalFindAndPop_Public_Boolean_IThreadPoolWorkItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060020AD RID: 8365 RVA: 0x000BECD4 File Offset: 0x000BCED4
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1295440, RefRangeEnd = 1295441, XrefRangeStart = 1295398, XrefRangeEnd = 1295440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool LocalPop(out IThreadPoolWorkItem obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr = 0;
					ptr2 = &intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ThreadPoolWorkQueue.WorkStealingQueue.NativeMethodInfoPtr_LocalPop_Public_Boolean_byref_IThreadPoolWorkItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					IntPtr intPtr4 = intPtr;
					obj = ((intPtr4 == 0) ? null : new IThreadPoolWorkItem(intPtr4));
					return *IL2CPP.il2cpp_object_unbox(intPtr2);
				}
			}

			// Token: 0x060020AE RID: 8366 RVA: 0x000BED54 File Offset: 0x000BCF54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295441, XrefRangeEnd = 1295442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool TrySteal(out IThreadPoolWorkItem obj, ref bool missedSteal)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				IntPtr intPtr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					intPtr = 0;
					ptr2 = &intPtr;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &missedSteal;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ThreadPoolWorkQueue.WorkStealingQueue.NativeMethodInfoPtr_TrySteal_Public_Boolean_byref_IThreadPoolWorkItem_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				obj = ((intPtr4 == 0) ? null : new IThreadPoolWorkItem(intPtr4));
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}

			// Token: 0x060020AF RID: 8367 RVA: 0x000BEDE8 File Offset: 0x000BCFE8
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1295477, RefRangeEnd = 1295479, XrefRangeStart = 1295442, XrefRangeEnd = 1295477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool TrySteal(out IThreadPoolWorkItem obj, ref bool missedSteal, int millisecondsTimeout)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				IntPtr intPtr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					intPtr = 0;
					ptr2 = &intPtr;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &missedSteal;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref millisecondsTimeout;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ThreadPoolWorkQueue.WorkStealingQueue.NativeMethodInfoPtr_TrySteal_Private_Boolean_byref_IThreadPoolWorkItem_byref_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				obj = ((intPtr4 == 0) ? null : new IThreadPoolWorkItem(intPtr4));
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}

			// Token: 0x060020B0 RID: 8368 RVA: 0x000BEE90 File Offset: 0x000BD090
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295479, XrefRangeEnd = 1295487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe WorkStealingQueue()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ThreadPoolWorkQueue.WorkStealingQueue>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolWorkQueue.WorkStealingQueue.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060020B1 RID: 8369 RVA: 0x000BEEDC File Offset: 0x000BD0DC
			// Note: this type is marked as 'beforefieldinit'.
			static WorkStealingQueue()
			{
				Il2CppClassPointerStore<ThreadPoolWorkQueue.WorkStealingQueue>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ThreadPoolWorkQueue>.NativeClassPtr, "WorkStealingQueue");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ThreadPoolWorkQueue.WorkStealingQueue>.NativeClassPtr);
				ThreadPoolWorkQueue.WorkStealingQueue.NativeFieldInfoPtr_m_array = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadPoolWorkQueue.WorkStealingQueue>.NativeClassPtr, "m_array");
				ThreadPoolWorkQueue.WorkStealingQueue.NativeFieldInfoPtr_m_mask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadPoolWorkQueue.WorkStealingQueue>.NativeClassPtr, "m_mask");
				ThreadPoolWorkQueue.WorkStealingQueue.NativeFieldInfoPtr_m_headIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadPoolWorkQueue.WorkStealingQueue>.NativeClassPtr, "m_headIndex");
				ThreadPoolWorkQueue.WorkStealingQueue.NativeFieldInfoPtr_m_tailIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadPoolWorkQueue.WorkStealingQueue>.NativeClassPtr, "m_tailIndex");
				ThreadPoolWorkQueue.WorkStealingQueue.NativeFieldInfoPtr_m_foreignLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadPoolWorkQueue.WorkStealingQueue>.NativeClassPtr, "m_foreignLock");
				ThreadPoolWorkQueue.WorkStealingQueue.NativeMethodInfoPtr_LocalPush_Public_Void_IThreadPoolWorkItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolWorkQueue.WorkStealingQueue>.NativeClassPtr, 100668214);
				ThreadPoolWorkQueue.WorkStealingQueue.NativeMethodInfoPtr_LocalFindAndPop_Public_Boolean_IThreadPoolWorkItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolWorkQueue.WorkStealingQueue>.NativeClassPtr, 100668215);
				ThreadPoolWorkQueue.WorkStealingQueue.NativeMethodInfoPtr_LocalPop_Public_Boolean_byref_IThreadPoolWorkItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolWorkQueue.WorkStealingQueue>.NativeClassPtr, 100668216);
				ThreadPoolWorkQueue.WorkStealingQueue.NativeMethodInfoPtr_TrySteal_Public_Boolean_byref_IThreadPoolWorkItem_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolWorkQueue.WorkStealingQueue>.NativeClassPtr, 100668217);
				ThreadPoolWorkQueue.WorkStealingQueue.NativeMethodInfoPtr_TrySteal_Private_Boolean_byref_IThreadPoolWorkItem_byref_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolWorkQueue.WorkStealingQueue>.NativeClassPtr, 100668218);
				ThreadPoolWorkQueue.WorkStealingQueue.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolWorkQueue.WorkStealingQueue>.NativeClassPtr, 100668219);
			}

			// Token: 0x060020B2 RID: 8370 RVA: 0x0000215C File Offset: 0x0000035C
			public WorkStealingQueue(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000634 RID: 1588
			// (get) Token: 0x060020B3 RID: 8371 RVA: 0x000BEFE4 File Offset: 0x000BD1E4
			// (set) Token: 0x060020B4 RID: 8372 RVA: 0x000BF018 File Offset: 0x000BD218
			public unsafe Il2CppReferenceArray<IThreadPoolWorkItem> m_array
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPoolWorkQueue.WorkStealingQueue.NativeFieldInfoPtr_m_array);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IThreadPoolWorkItem>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPoolWorkQueue.WorkStealingQueue.NativeFieldInfoPtr_m_array), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000635 RID: 1589
			// (get) Token: 0x060020B5 RID: 8373 RVA: 0x000BF040 File Offset: 0x000BD240
			// (set) Token: 0x060020B6 RID: 8374 RVA: 0x000BF068 File Offset: 0x000BD268
			public unsafe int m_mask
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPoolWorkQueue.WorkStealingQueue.NativeFieldInfoPtr_m_mask);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPoolWorkQueue.WorkStealingQueue.NativeFieldInfoPtr_m_mask)) = value;
				}
			}

			// Token: 0x17000636 RID: 1590
			// (get) Token: 0x060020B7 RID: 8375 RVA: 0x000BF08C File Offset: 0x000BD28C
			// (set) Token: 0x060020B8 RID: 8376 RVA: 0x000BF0B4 File Offset: 0x000BD2B4
			public unsafe int m_headIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPoolWorkQueue.WorkStealingQueue.NativeFieldInfoPtr_m_headIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPoolWorkQueue.WorkStealingQueue.NativeFieldInfoPtr_m_headIndex)) = value;
				}
			}

			// Token: 0x17000637 RID: 1591
			// (get) Token: 0x060020B9 RID: 8377 RVA: 0x000BF0D8 File Offset: 0x000BD2D8
			// (set) Token: 0x060020BA RID: 8378 RVA: 0x000BF100 File Offset: 0x000BD300
			public unsafe int m_tailIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPoolWorkQueue.WorkStealingQueue.NativeFieldInfoPtr_m_tailIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPoolWorkQueue.WorkStealingQueue.NativeFieldInfoPtr_m_tailIndex)) = value;
				}
			}

			// Token: 0x17000638 RID: 1592
			// (get) Token: 0x060020BB RID: 8379 RVA: 0x000BF124 File Offset: 0x000BD324
			// (set) Token: 0x060020BC RID: 8380 RVA: 0x000BF14C File Offset: 0x000BD34C
			public unsafe SpinLock m_foreignLock
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPoolWorkQueue.WorkStealingQueue.NativeFieldInfoPtr_m_foreignLock);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPoolWorkQueue.WorkStealingQueue.NativeFieldInfoPtr_m_foreignLock)) = value;
				}
			}

			// Token: 0x04001F0D RID: 7949
			private static readonly IntPtr NativeFieldInfoPtr_m_array;

			// Token: 0x04001F0E RID: 7950
			private static readonly IntPtr NativeFieldInfoPtr_m_mask;

			// Token: 0x04001F0F RID: 7951
			private static readonly IntPtr NativeFieldInfoPtr_m_headIndex;

			// Token: 0x04001F10 RID: 7952
			private static readonly IntPtr NativeFieldInfoPtr_m_tailIndex;

			// Token: 0x04001F11 RID: 7953
			private static readonly IntPtr NativeFieldInfoPtr_m_foreignLock;

			// Token: 0x04001F12 RID: 7954
			private static readonly IntPtr NativeMethodInfoPtr_LocalPush_Public_Void_IThreadPoolWorkItem_0;

			// Token: 0x04001F13 RID: 7955
			private static readonly IntPtr NativeMethodInfoPtr_LocalFindAndPop_Public_Boolean_IThreadPoolWorkItem_0;

			// Token: 0x04001F14 RID: 7956
			private static readonly IntPtr NativeMethodInfoPtr_LocalPop_Public_Boolean_byref_IThreadPoolWorkItem_0;

			// Token: 0x04001F15 RID: 7957
			private static readonly IntPtr NativeMethodInfoPtr_TrySteal_Public_Boolean_byref_IThreadPoolWorkItem_byref_Boolean_0;

			// Token: 0x04001F16 RID: 7958
			private static readonly IntPtr NativeMethodInfoPtr_TrySteal_Private_Boolean_byref_IThreadPoolWorkItem_byref_Boolean_Int32_0;

			// Token: 0x04001F17 RID: 7959
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200029E RID: 670
		public class QueueSegment : Object
		{
			// Token: 0x060020BD RID: 8381 RVA: 0x000BF170 File Offset: 0x000BD370
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295487, XrefRangeEnd = 1295488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void GetIndexes(out int upper, out int lower)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &upper;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lower;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolWorkQueue.QueueSegment.NativeMethodInfoPtr_GetIndexes_Private_Void_byref_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060020BE RID: 8382 RVA: 0x000BF1DC File Offset: 0x000BD3DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295488, XrefRangeEnd = 1295490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool CompareExchangeIndexes(ref int prevUpper, int newUpper, ref int prevLower, int newLower)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &prevUpper;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newUpper;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &prevLower;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newLower;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolWorkQueue.QueueSegment.NativeMethodInfoPtr_CompareExchangeIndexes_Private_Boolean_byref_Int32_Int32_byref_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060020BF RID: 8383 RVA: 0x000BF27C File Offset: 0x000BD47C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295490, XrefRangeEnd = 1295495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe QueueSegment()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ThreadPoolWorkQueue.QueueSegment>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolWorkQueue.QueueSegment.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060020C0 RID: 8384 RVA: 0x000BF2C8 File Offset: 0x000BD4C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295495, XrefRangeEnd = 1295496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool IsUsedUp()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolWorkQueue.QueueSegment.NativeMethodInfoPtr_IsUsedUp_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060020C1 RID: 8385 RVA: 0x000BF318 File Offset: 0x000BD518
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295496, XrefRangeEnd = 1295501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool TryEnqueue(IThreadPoolWorkItem node)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolWorkQueue.QueueSegment.NativeMethodInfoPtr_TryEnqueue_Public_Boolean_IThreadPoolWorkItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060020C2 RID: 8386 RVA: 0x000BF380 File Offset: 0x000BD580
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295501, XrefRangeEnd = 1295514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool TryDequeue(out IThreadPoolWorkItem node)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr = 0;
					ptr2 = &intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ThreadPoolWorkQueue.QueueSegment.NativeMethodInfoPtr_TryDequeue_Public_Boolean_byref_IThreadPoolWorkItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					IntPtr intPtr4 = intPtr;
					node = ((intPtr4 == 0) ? null : new IThreadPoolWorkItem(intPtr4));
					return *IL2CPP.il2cpp_object_unbox(intPtr2);
				}
			}

			// Token: 0x060020C3 RID: 8387 RVA: 0x000BF400 File Offset: 0x000BD600
			// Note: this type is marked as 'beforefieldinit'.
			static QueueSegment()
			{
				Il2CppClassPointerStore<ThreadPoolWorkQueue.QueueSegment>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ThreadPoolWorkQueue>.NativeClassPtr, "QueueSegment");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ThreadPoolWorkQueue.QueueSegment>.NativeClassPtr);
				ThreadPoolWorkQueue.QueueSegment.NativeFieldInfoPtr_nodes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadPoolWorkQueue.QueueSegment>.NativeClassPtr, "nodes");
				ThreadPoolWorkQueue.QueueSegment.NativeFieldInfoPtr_indexes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadPoolWorkQueue.QueueSegment>.NativeClassPtr, "indexes");
				ThreadPoolWorkQueue.QueueSegment.NativeFieldInfoPtr_Next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadPoolWorkQueue.QueueSegment>.NativeClassPtr, "Next");
				ThreadPoolWorkQueue.QueueSegment.NativeMethodInfoPtr_GetIndexes_Private_Void_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolWorkQueue.QueueSegment>.NativeClassPtr, 100668220);
				ThreadPoolWorkQueue.QueueSegment.NativeMethodInfoPtr_CompareExchangeIndexes_Private_Boolean_byref_Int32_Int32_byref_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolWorkQueue.QueueSegment>.NativeClassPtr, 100668221);
				ThreadPoolWorkQueue.QueueSegment.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolWorkQueue.QueueSegment>.NativeClassPtr, 100668222);
				ThreadPoolWorkQueue.QueueSegment.NativeMethodInfoPtr_IsUsedUp_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolWorkQueue.QueueSegment>.NativeClassPtr, 100668223);
				ThreadPoolWorkQueue.QueueSegment.NativeMethodInfoPtr_TryEnqueue_Public_Boolean_IThreadPoolWorkItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolWorkQueue.QueueSegment>.NativeClassPtr, 100668224);
				ThreadPoolWorkQueue.QueueSegment.NativeMethodInfoPtr_TryDequeue_Public_Boolean_byref_IThreadPoolWorkItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolWorkQueue.QueueSegment>.NativeClassPtr, 100668225);
			}

			// Token: 0x060020C4 RID: 8388 RVA: 0x0000215C File Offset: 0x0000035C
			public QueueSegment(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000639 RID: 1593
			// (get) Token: 0x060020C5 RID: 8389 RVA: 0x000BF4E0 File Offset: 0x000BD6E0
			// (set) Token: 0x060020C6 RID: 8390 RVA: 0x000BF514 File Offset: 0x000BD714
			public unsafe Il2CppReferenceArray<IThreadPoolWorkItem> nodes
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPoolWorkQueue.QueueSegment.NativeFieldInfoPtr_nodes);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IThreadPoolWorkItem>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPoolWorkQueue.QueueSegment.NativeFieldInfoPtr_nodes), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700063A RID: 1594
			// (get) Token: 0x060020C7 RID: 8391 RVA: 0x000BF53C File Offset: 0x000BD73C
			// (set) Token: 0x060020C8 RID: 8392 RVA: 0x000BF564 File Offset: 0x000BD764
			public unsafe int indexes
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPoolWorkQueue.QueueSegment.NativeFieldInfoPtr_indexes);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPoolWorkQueue.QueueSegment.NativeFieldInfoPtr_indexes)) = value;
				}
			}

			// Token: 0x1700063B RID: 1595
			// (get) Token: 0x060020C9 RID: 8393 RVA: 0x000BF588 File Offset: 0x000BD788
			// (set) Token: 0x060020CA RID: 8394 RVA: 0x000BF5BC File Offset: 0x000BD7BC
			public unsafe ThreadPoolWorkQueue.QueueSegment Next
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPoolWorkQueue.QueueSegment.NativeFieldInfoPtr_Next);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThreadPoolWorkQueue.QueueSegment>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPoolWorkQueue.QueueSegment.NativeFieldInfoPtr_Next), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001F18 RID: 7960
			private static readonly IntPtr NativeFieldInfoPtr_nodes;

			// Token: 0x04001F19 RID: 7961
			private static readonly IntPtr NativeFieldInfoPtr_indexes;

			// Token: 0x04001F1A RID: 7962
			private static readonly IntPtr NativeFieldInfoPtr_Next;

			// Token: 0x04001F1B RID: 7963
			private static readonly IntPtr NativeMethodInfoPtr_GetIndexes_Private_Void_byref_Int32_byref_Int32_0;

			// Token: 0x04001F1C RID: 7964
			private static readonly IntPtr NativeMethodInfoPtr_CompareExchangeIndexes_Private_Boolean_byref_Int32_Int32_byref_Int32_Int32_0;

			// Token: 0x04001F1D RID: 7965
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001F1E RID: 7966
			private static readonly IntPtr NativeMethodInfoPtr_IsUsedUp_Public_Boolean_0;

			// Token: 0x04001F1F RID: 7967
			private static readonly IntPtr NativeMethodInfoPtr_TryEnqueue_Public_Boolean_IThreadPoolWorkItem_0;

			// Token: 0x04001F20 RID: 7968
			private static readonly IntPtr NativeMethodInfoPtr_TryDequeue_Public_Boolean_byref_IThreadPoolWorkItem_0;
		}
	}
}
