using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Threading;

namespace Il2CppSystem.Net
{
	// Token: 0x020001BC RID: 444
	public static class TimerThread : Object
	{
		// Token: 0x06001967 RID: 6503 RVA: 0x00082AEC File Offset: 0x00080CEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593772, XrefRangeEnd = 593795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimerThread.Queue CreateQueue(int durationMilliseconds)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref durationMilliseconds;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerThread.NativeMethodInfoPtr_CreateQueue_Internal_Static_Queue_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimerThread.Queue>(intPtr3) : null;
			}
		}

		// Token: 0x06001968 RID: 6504 RVA: 0x00082B48 File Offset: 0x00080D48
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 593885, RefRangeEnd = 593887, XrefRangeStart = 593795, XrefRangeEnd = 593885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimerThread.Queue GetOrCreateQueue(int durationMilliseconds)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref durationMilliseconds;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerThread.NativeMethodInfoPtr_GetOrCreateQueue_Internal_Static_Queue_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimerThread.Queue>(intPtr3) : null;
			}
		}

		// Token: 0x06001969 RID: 6505 RVA: 0x00082BA4 File Offset: 0x00080DA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593887, XrefRangeEnd = 593905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Prod()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerThread.NativeMethodInfoPtr_Prod_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600196A RID: 6506 RVA: 0x00082BD8 File Offset: 0x00080DD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593905, XrefRangeEnd = 594003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThreadProc()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerThread.NativeMethodInfoPtr_ThreadProc_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600196B RID: 6507 RVA: 0x00082C0C File Offset: 0x00080E0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 594003, XrefRangeEnd = 594011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void StopTimerThread()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerThread.NativeMethodInfoPtr_StopTimerThread_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600196C RID: 6508 RVA: 0x00082C40 File Offset: 0x00080E40
		[CallerCount(0)]
		public unsafe static bool IsTickBetween(int start, int end, int comparand)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref start;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref comparand;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerThread.NativeMethodInfoPtr_IsTickBetween_Private_Static_Boolean_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600196D RID: 6509 RVA: 0x00082CBC File Offset: 0x00080EBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 594011, XrefRangeEnd = 594022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnDomainUnload(Object sender, EventArgs e)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerThread.NativeMethodInfoPtr_OnDomainUnload_Private_Static_Void_Object_EventArgs_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600196E RID: 6510 RVA: 0x00082D20 File Offset: 0x00080F20
		// Note: this type is marked as 'beforefieldinit'.
		static TimerThread()
		{
			Il2CppClassPointerStore<TimerThread>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "TimerThread");
			TimerThread.NativeFieldInfoPtr_s_Queues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimerThread>.NativeClassPtr, "s_Queues");
			TimerThread.NativeFieldInfoPtr_s_NewQueues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimerThread>.NativeClassPtr, "s_NewQueues");
			TimerThread.NativeFieldInfoPtr_s_ThreadState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimerThread>.NativeClassPtr, "s_ThreadState");
			TimerThread.NativeFieldInfoPtr_s_ThreadReadyEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimerThread>.NativeClassPtr, "s_ThreadReadyEvent");
			TimerThread.NativeFieldInfoPtr_s_ThreadShutdownEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimerThread>.NativeClassPtr, "s_ThreadShutdownEvent");
			TimerThread.NativeFieldInfoPtr_s_ThreadEvents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimerThread>.NativeClassPtr, "s_ThreadEvents");
			TimerThread.NativeFieldInfoPtr_s_CacheScanIteration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimerThread>.NativeClassPtr, "s_CacheScanIteration");
			TimerThread.NativeFieldInfoPtr_s_QueuesCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimerThread>.NativeClassPtr, "s_QueuesCache");
			TimerThread.NativeMethodInfoPtr_CreateQueue_Internal_Static_Queue_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerThread>.NativeClassPtr, 100666572);
			TimerThread.NativeMethodInfoPtr_GetOrCreateQueue_Internal_Static_Queue_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerThread>.NativeClassPtr, 100666573);
			TimerThread.NativeMethodInfoPtr_Prod_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerThread>.NativeClassPtr, 100666574);
			TimerThread.NativeMethodInfoPtr_ThreadProc_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerThread>.NativeClassPtr, 100666575);
			TimerThread.NativeMethodInfoPtr_StopTimerThread_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerThread>.NativeClassPtr, 100666576);
			TimerThread.NativeMethodInfoPtr_IsTickBetween_Private_Static_Boolean_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerThread>.NativeClassPtr, 100666577);
			TimerThread.NativeMethodInfoPtr_OnDomainUnload_Private_Static_Void_Object_EventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerThread>.NativeClassPtr, 100666578);
		}

		// Token: 0x0600196F RID: 6511 RVA: 0x0000257C File Offset: 0x0000077C
		public TimerThread(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x06001970 RID: 6512 RVA: 0x00082E74 File Offset: 0x00081074
		// (set) Token: 0x06001971 RID: 6513 RVA: 0x00082E9F File Offset: 0x0008109F
		public unsafe static LinkedList<WeakReference> s_Queues
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TimerThread.NativeFieldInfoPtr_s_Queues, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LinkedList<WeakReference>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimerThread.NativeFieldInfoPtr_s_Queues, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x06001972 RID: 6514 RVA: 0x00082EB4 File Offset: 0x000810B4
		// (set) Token: 0x06001973 RID: 6515 RVA: 0x00082EDF File Offset: 0x000810DF
		public unsafe static LinkedList<WeakReference> s_NewQueues
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TimerThread.NativeFieldInfoPtr_s_NewQueues, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LinkedList<WeakReference>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimerThread.NativeFieldInfoPtr_s_NewQueues, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x06001974 RID: 6516 RVA: 0x00082EF4 File Offset: 0x000810F4
		// (set) Token: 0x06001975 RID: 6517 RVA: 0x00082F12 File Offset: 0x00081112
		public unsafe static int s_ThreadState
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TimerThread.NativeFieldInfoPtr_s_ThreadState, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimerThread.NativeFieldInfoPtr_s_ThreadState, (void*)(&value));
			}
		}

		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x06001976 RID: 6518 RVA: 0x00082F24 File Offset: 0x00081124
		// (set) Token: 0x06001977 RID: 6519 RVA: 0x00082F4F File Offset: 0x0008114F
		public unsafe static AutoResetEvent s_ThreadReadyEvent
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TimerThread.NativeFieldInfoPtr_s_ThreadReadyEvent, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AutoResetEvent>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimerThread.NativeFieldInfoPtr_s_ThreadReadyEvent, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x06001978 RID: 6520 RVA: 0x00082F64 File Offset: 0x00081164
		// (set) Token: 0x06001979 RID: 6521 RVA: 0x00082F8F File Offset: 0x0008118F
		public unsafe static ManualResetEvent s_ThreadShutdownEvent
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TimerThread.NativeFieldInfoPtr_s_ThreadShutdownEvent, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ManualResetEvent>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimerThread.NativeFieldInfoPtr_s_ThreadShutdownEvent, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x0600197A RID: 6522 RVA: 0x00082FA4 File Offset: 0x000811A4
		// (set) Token: 0x0600197B RID: 6523 RVA: 0x00082FCF File Offset: 0x000811CF
		public unsafe static Il2CppReferenceArray<WaitHandle> s_ThreadEvents
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TimerThread.NativeFieldInfoPtr_s_ThreadEvents, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<WaitHandle>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimerThread.NativeFieldInfoPtr_s_ThreadEvents, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x0600197C RID: 6524 RVA: 0x00082FE4 File Offset: 0x000811E4
		// (set) Token: 0x0600197D RID: 6525 RVA: 0x00083002 File Offset: 0x00081202
		public unsafe static int s_CacheScanIteration
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TimerThread.NativeFieldInfoPtr_s_CacheScanIteration, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimerThread.NativeFieldInfoPtr_s_CacheScanIteration, (void*)(&value));
			}
		}

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x0600197E RID: 6526 RVA: 0x00083014 File Offset: 0x00081214
		// (set) Token: 0x0600197F RID: 6527 RVA: 0x0008303F File Offset: 0x0008123F
		public unsafe static Hashtable s_QueuesCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TimerThread.NativeFieldInfoPtr_s_QueuesCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimerThread.NativeFieldInfoPtr_s_QueuesCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400150C RID: 5388
		private static readonly IntPtr NativeFieldInfoPtr_s_Queues;

		// Token: 0x0400150D RID: 5389
		private static readonly IntPtr NativeFieldInfoPtr_s_NewQueues;

		// Token: 0x0400150E RID: 5390
		private static readonly IntPtr NativeFieldInfoPtr_s_ThreadState;

		// Token: 0x0400150F RID: 5391
		private static readonly IntPtr NativeFieldInfoPtr_s_ThreadReadyEvent;

		// Token: 0x04001510 RID: 5392
		private static readonly IntPtr NativeFieldInfoPtr_s_ThreadShutdownEvent;

		// Token: 0x04001511 RID: 5393
		private static readonly IntPtr NativeFieldInfoPtr_s_ThreadEvents;

		// Token: 0x04001512 RID: 5394
		private static readonly IntPtr NativeFieldInfoPtr_s_CacheScanIteration;

		// Token: 0x04001513 RID: 5395
		private static readonly IntPtr NativeFieldInfoPtr_s_QueuesCache;

		// Token: 0x04001514 RID: 5396
		private static readonly IntPtr NativeMethodInfoPtr_CreateQueue_Internal_Static_Queue_Int32_0;

		// Token: 0x04001515 RID: 5397
		private static readonly IntPtr NativeMethodInfoPtr_GetOrCreateQueue_Internal_Static_Queue_Int32_0;

		// Token: 0x04001516 RID: 5398
		private static readonly IntPtr NativeMethodInfoPtr_Prod_Private_Static_Void_0;

		// Token: 0x04001517 RID: 5399
		private static readonly IntPtr NativeMethodInfoPtr_ThreadProc_Private_Static_Void_0;

		// Token: 0x04001518 RID: 5400
		private static readonly IntPtr NativeMethodInfoPtr_StopTimerThread_Private_Static_Void_0;

		// Token: 0x04001519 RID: 5401
		private static readonly IntPtr NativeMethodInfoPtr_IsTickBetween_Private_Static_Boolean_Int32_Int32_Int32_0;

		// Token: 0x0400151A RID: 5402
		private static readonly IntPtr NativeMethodInfoPtr_OnDomainUnload_Private_Static_Void_Object_EventArgs_0;

		// Token: 0x020001BD RID: 445
		public class Queue : Object
		{
			// Token: 0x06001980 RID: 6528 RVA: 0x00083054 File Offset: 0x00081254
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Queue(int durationMilliseconds)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimerThread.Queue>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref durationMilliseconds;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerThread.Queue.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x170007A1 RID: 1953
			// (get) Token: 0x06001981 RID: 6529 RVA: 0x000830B4 File Offset: 0x000812B4
			public unsafe int Duration
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerThread.Queue.NativeMethodInfoPtr_get_Duration_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001982 RID: 6530 RVA: 0x00083104 File Offset: 0x00081304
			[CallerCount(0)]
			public unsafe virtual TimerThread.Timer CreateTimer(TimerThread.Callback callback, Object context)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TimerThread.Queue.NativeMethodInfoPtr_CreateTimer_Internal_Abstract_Virtual_New_Timer_Callback_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimerThread.Timer>(intPtr3) : null;
			}

			// Token: 0x06001983 RID: 6531 RVA: 0x00083194 File Offset: 0x00081394
			// Note: this type is marked as 'beforefieldinit'.
			static Queue()
			{
				Il2CppClassPointerStore<TimerThread.Queue>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TimerThread>.NativeClassPtr, "Queue");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimerThread.Queue>.NativeClassPtr);
				TimerThread.Queue.NativeFieldInfoPtr_m_DurationMilliseconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimerThread.Queue>.NativeClassPtr, "m_DurationMilliseconds");
				TimerThread.Queue.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerThread.Queue>.NativeClassPtr, 100666579);
				TimerThread.Queue.NativeMethodInfoPtr_get_Duration_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerThread.Queue>.NativeClassPtr, 100666580);
				TimerThread.Queue.NativeMethodInfoPtr_CreateTimer_Internal_Abstract_Virtual_New_Timer_Callback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerThread.Queue>.NativeClassPtr, 100666581);
			}

			// Token: 0x06001984 RID: 6532 RVA: 0x0000257C File Offset: 0x0000077C
			public Queue(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170007A0 RID: 1952
			// (get) Token: 0x06001985 RID: 6533 RVA: 0x00083210 File Offset: 0x00081410
			// (set) Token: 0x06001986 RID: 6534 RVA: 0x00083238 File Offset: 0x00081438
			public unsafe int m_DurationMilliseconds
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimerThread.Queue.NativeFieldInfoPtr_m_DurationMilliseconds);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimerThread.Queue.NativeFieldInfoPtr_m_DurationMilliseconds)) = value;
				}
			}

			// Token: 0x0400151B RID: 5403
			private static readonly IntPtr NativeFieldInfoPtr_m_DurationMilliseconds;

			// Token: 0x0400151C RID: 5404
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_0;

			// Token: 0x0400151D RID: 5405
			private static readonly IntPtr NativeMethodInfoPtr_get_Duration_Internal_get_Int32_0;

			// Token: 0x0400151E RID: 5406
			private static readonly IntPtr NativeMethodInfoPtr_CreateTimer_Internal_Abstract_Virtual_New_Timer_Callback_Object_0;
		}

		// Token: 0x020001BE RID: 446
		public class Timer : Object
		{
			// Token: 0x06001987 RID: 6535 RVA: 0x0008325C File Offset: 0x0008145C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593649, XrefRangeEnd = 593651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Timer(int durationMilliseconds)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimerThread.Timer>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref durationMilliseconds;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerThread.Timer.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x170007A4 RID: 1956
			// (get) Token: 0x06001988 RID: 6536 RVA: 0x000832BC File Offset: 0x000814BC
			public unsafe int StartTime
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerThread.Timer.NativeMethodInfoPtr_get_StartTime_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170007A5 RID: 1957
			// (get) Token: 0x06001989 RID: 6537 RVA: 0x0008330C File Offset: 0x0008150C
			public unsafe int Expiration
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerThread.Timer.NativeMethodInfoPtr_get_Expiration_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600198A RID: 6538 RVA: 0x0008335C File Offset: 0x0008155C
			[CallerCount(0)]
			public unsafe virtual bool Cancel()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TimerThread.Timer.NativeMethodInfoPtr_Cancel_Internal_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170007A6 RID: 1958
			// (get) Token: 0x0600198B RID: 6539 RVA: 0x000833B8 File Offset: 0x000815B8
			public unsafe virtual bool HasExpired
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TimerThread.Timer.NativeMethodInfoPtr_get_HasExpired_Internal_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600198C RID: 6540 RVA: 0x00083414 File Offset: 0x00081614
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 593651, RefRangeEnd = 593653, XrefRangeStart = 593651, XrefRangeEnd = 593651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerThread.Timer.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600198D RID: 6541 RVA: 0x00083458 File Offset: 0x00081658
			// Note: this type is marked as 'beforefieldinit'.
			static Timer()
			{
				Il2CppClassPointerStore<TimerThread.Timer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TimerThread>.NativeClassPtr, "Timer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimerThread.Timer>.NativeClassPtr);
				TimerThread.Timer.NativeFieldInfoPtr_m_StartTimeMilliseconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimerThread.Timer>.NativeClassPtr, "m_StartTimeMilliseconds");
				TimerThread.Timer.NativeFieldInfoPtr_m_DurationMilliseconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimerThread.Timer>.NativeClassPtr, "m_DurationMilliseconds");
				TimerThread.Timer.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerThread.Timer>.NativeClassPtr, 100666582);
				TimerThread.Timer.NativeMethodInfoPtr_get_StartTime_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerThread.Timer>.NativeClassPtr, 100666583);
				TimerThread.Timer.NativeMethodInfoPtr_get_Expiration_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerThread.Timer>.NativeClassPtr, 100666584);
				TimerThread.Timer.NativeMethodInfoPtr_Cancel_Internal_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerThread.Timer>.NativeClassPtr, 100666585);
				TimerThread.Timer.NativeMethodInfoPtr_get_HasExpired_Internal_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerThread.Timer>.NativeClassPtr, 100666586);
				TimerThread.Timer.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerThread.Timer>.NativeClassPtr, 100666587);
			}

			// Token: 0x0600198E RID: 6542 RVA: 0x0000257C File Offset: 0x0000077C
			public Timer(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170007A2 RID: 1954
			// (get) Token: 0x0600198F RID: 6543 RVA: 0x00083524 File Offset: 0x00081724
			// (set) Token: 0x06001990 RID: 6544 RVA: 0x0008354C File Offset: 0x0008174C
			public unsafe int m_StartTimeMilliseconds
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimerThread.Timer.NativeFieldInfoPtr_m_StartTimeMilliseconds);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimerThread.Timer.NativeFieldInfoPtr_m_StartTimeMilliseconds)) = value;
				}
			}

			// Token: 0x170007A3 RID: 1955
			// (get) Token: 0x06001991 RID: 6545 RVA: 0x00083570 File Offset: 0x00081770
			// (set) Token: 0x06001992 RID: 6546 RVA: 0x00083598 File Offset: 0x00081798
			public unsafe int m_DurationMilliseconds
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimerThread.Timer.NativeFieldInfoPtr_m_DurationMilliseconds);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimerThread.Timer.NativeFieldInfoPtr_m_DurationMilliseconds)) = value;
				}
			}

			// Token: 0x0400151F RID: 5407
			private static readonly IntPtr NativeFieldInfoPtr_m_StartTimeMilliseconds;

			// Token: 0x04001520 RID: 5408
			private static readonly IntPtr NativeFieldInfoPtr_m_DurationMilliseconds;

			// Token: 0x04001521 RID: 5409
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_0;

			// Token: 0x04001522 RID: 5410
			private static readonly IntPtr NativeMethodInfoPtr_get_StartTime_Internal_get_Int32_0;

			// Token: 0x04001523 RID: 5411
			private static readonly IntPtr NativeMethodInfoPtr_get_Expiration_Internal_get_Int32_0;

			// Token: 0x04001524 RID: 5412
			private static readonly IntPtr NativeMethodInfoPtr_Cancel_Internal_Abstract_Virtual_New_Boolean_0;

			// Token: 0x04001525 RID: 5413
			private static readonly IntPtr NativeMethodInfoPtr_get_HasExpired_Internal_Abstract_Virtual_New_get_Boolean_0;

			// Token: 0x04001526 RID: 5414
			private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;
		}

		// Token: 0x020001BF RID: 447
		public sealed class Callback : MulticastDelegate
		{
			// Token: 0x06001993 RID: 6547 RVA: 0x000835BC File Offset: 0x000817BC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593653, XrefRangeEnd = 593665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Callback(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimerThread.Callback>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerThread.Callback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001994 RID: 6548 RVA: 0x00083634 File Offset: 0x00081834
			[CallerCount(0)]
			public unsafe void Invoke(TimerThread.Timer timer, int timeNoticed, Object context)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(timer);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeNoticed;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerThread.Callback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Timer_Int32_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001995 RID: 6549 RVA: 0x000836B8 File Offset: 0x000818B8
			// Note: this type is marked as 'beforefieldinit'.
			static Callback()
			{
				Il2CppClassPointerStore<TimerThread.Callback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TimerThread>.NativeClassPtr, "Callback");
				TimerThread.Callback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerThread.Callback>.NativeClassPtr, 100666588);
				TimerThread.Callback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Timer_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerThread.Callback>.NativeClassPtr, 100666589);
			}

			// Token: 0x06001996 RID: 6550 RVA: 0x00003A93 File Offset: 0x00001C93
			public Callback(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001997 RID: 6551 RVA: 0x000836F6 File Offset: 0x000818F6
			public static implicit operator TimerThread.Callback(Action<TimerThread.Timer, int, Object> A_0)
			{
				return DelegateSupport.ConvertDelegate<TimerThread.Callback>(A_0);
			}

			// Token: 0x06001998 RID: 6552 RVA: 0x000836FE File Offset: 0x000818FE
			public static TimerThread.Callback operator +(TimerThread.Callback A_0, TimerThread.Callback A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<TimerThread.Callback>();
			}

			// Token: 0x06001999 RID: 6553 RVA: 0x0008370C File Offset: 0x0008190C
			public static TimerThread.Callback operator -(TimerThread.Callback A_0, TimerThread.Callback A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<TimerThread.Callback>();
				}
				return delegate2;
			}

			// Token: 0x04001527 RID: 5415
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04001528 RID: 5416
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Timer_Int32_Object_0;
		}

		// Token: 0x020001C0 RID: 448
		public class TimerQueue : TimerThread.Queue
		{
			// Token: 0x0600199A RID: 6554 RVA: 0x00083720 File Offset: 0x00081920
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 593675, RefRangeEnd = 593677, XrefRangeStart = 593665, XrefRangeEnd = 593675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TimerQueue(int durationMilliseconds)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimerThread.TimerQueue>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref durationMilliseconds;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerThread.TimerQueue.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600199B RID: 6555 RVA: 0x00083780 File Offset: 0x00081980
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593677, XrefRangeEnd = 593718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override TimerThread.Timer CreateTimer(TimerThread.Callback callback, Object context)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TimerThread.TimerQueue.NativeMethodInfoPtr_CreateTimer_Internal_Virtual_Timer_Callback_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimerThread.Timer>(intPtr3) : null;
			}

			// Token: 0x0600199C RID: 6556 RVA: 0x00083810 File Offset: 0x00081A10
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 593728, RefRangeEnd = 593729, XrefRangeStart = 593718, XrefRangeEnd = 593728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Fire(out int nextExpiration)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &nextExpiration;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerThread.TimerQueue.NativeMethodInfoPtr_Fire_Internal_Boolean_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600199D RID: 6557 RVA: 0x00083874 File Offset: 0x00081A74
			// Note: this type is marked as 'beforefieldinit'.
			static TimerQueue()
			{
				Il2CppClassPointerStore<TimerThread.TimerQueue>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TimerThread>.NativeClassPtr, "TimerQueue");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimerThread.TimerQueue>.NativeClassPtr);
				TimerThread.TimerQueue.NativeFieldInfoPtr_m_ThisHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimerThread.TimerQueue>.NativeClassPtr, "m_ThisHandle");
				TimerThread.TimerQueue.NativeFieldInfoPtr_m_Timers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimerThread.TimerQueue>.NativeClassPtr, "m_Timers");
				TimerThread.TimerQueue.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerThread.TimerQueue>.NativeClassPtr, 100666590);
				TimerThread.TimerQueue.NativeMethodInfoPtr_CreateTimer_Internal_Virtual_Timer_Callback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerThread.TimerQueue>.NativeClassPtr, 100666591);
				TimerThread.TimerQueue.NativeMethodInfoPtr_Fire_Internal_Boolean_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerThread.TimerQueue>.NativeClassPtr, 100666592);
			}

			// Token: 0x0600199E RID: 6558 RVA: 0x00083903 File Offset: 0x00081B03
			public TimerQueue(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170007A7 RID: 1959
			// (get) Token: 0x0600199F RID: 6559 RVA: 0x0008390C File Offset: 0x00081B0C
			// (set) Token: 0x060019A0 RID: 6560 RVA: 0x00083934 File Offset: 0x00081B34
			public unsafe IntPtr m_ThisHandle
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimerThread.TimerQueue.NativeFieldInfoPtr_m_ThisHandle);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimerThread.TimerQueue.NativeFieldInfoPtr_m_ThisHandle)) = value;
				}
			}

			// Token: 0x170007A8 RID: 1960
			// (get) Token: 0x060019A1 RID: 6561 RVA: 0x00083958 File Offset: 0x00081B58
			// (set) Token: 0x060019A2 RID: 6562 RVA: 0x0008398C File Offset: 0x00081B8C
			public unsafe TimerThread.TimerNode m_Timers
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimerThread.TimerQueue.NativeFieldInfoPtr_m_Timers);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimerThread.TimerNode>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimerThread.TimerQueue.NativeFieldInfoPtr_m_Timers), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001529 RID: 5417
			private static readonly IntPtr NativeFieldInfoPtr_m_ThisHandle;

			// Token: 0x0400152A RID: 5418
			private static readonly IntPtr NativeFieldInfoPtr_m_Timers;

			// Token: 0x0400152B RID: 5419
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_0;

			// Token: 0x0400152C RID: 5420
			private static readonly IntPtr NativeMethodInfoPtr_CreateTimer_Internal_Virtual_Timer_Callback_Object_0;

			// Token: 0x0400152D RID: 5421
			private static readonly IntPtr NativeMethodInfoPtr_Fire_Internal_Boolean_byref_Int32_0;
		}

		// Token: 0x020001C1 RID: 449
		public class InfiniteTimerQueue : TimerThread.Queue
		{
			// Token: 0x060019A3 RID: 6563 RVA: 0x000839B4 File Offset: 0x00081BB4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593729, XrefRangeEnd = 593730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe InfiniteTimerQueue()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimerThread.InfiniteTimerQueue>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerThread.InfiniteTimerQueue.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060019A4 RID: 6564 RVA: 0x00083A00 File Offset: 0x00081C00
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593730, XrefRangeEnd = 593735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override TimerThread.Timer CreateTimer(TimerThread.Callback callback, Object context)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TimerThread.InfiniteTimerQueue.NativeMethodInfoPtr_CreateTimer_Internal_Virtual_Timer_Callback_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimerThread.Timer>(intPtr3) : null;
			}

			// Token: 0x060019A5 RID: 6565 RVA: 0x00083A90 File Offset: 0x00081C90
			// Note: this type is marked as 'beforefieldinit'.
			static InfiniteTimerQueue()
			{
				Il2CppClassPointerStore<TimerThread.InfiniteTimerQueue>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TimerThread>.NativeClassPtr, "InfiniteTimerQueue");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimerThread.InfiniteTimerQueue>.NativeClassPtr);
				TimerThread.InfiniteTimerQueue.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerThread.InfiniteTimerQueue>.NativeClassPtr, 100666593);
				TimerThread.InfiniteTimerQueue.NativeMethodInfoPtr_CreateTimer_Internal_Virtual_Timer_Callback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerThread.InfiniteTimerQueue>.NativeClassPtr, 100666594);
			}

			// Token: 0x060019A6 RID: 6566 RVA: 0x00083903 File Offset: 0x00081B03
			public InfiniteTimerQueue(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400152E RID: 5422
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

			// Token: 0x0400152F RID: 5423
			private static readonly IntPtr NativeMethodInfoPtr_CreateTimer_Internal_Virtual_Timer_Callback_Object_0;
		}

		// Token: 0x020001C2 RID: 450
		public class TimerNode : TimerThread.Timer
		{
			// Token: 0x060019A7 RID: 6567 RVA: 0x00083AE4 File Offset: 0x00081CE4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593735, XrefRangeEnd = 593740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TimerNode(TimerThread.Callback callback, Object context, int durationMilliseconds, Object queueLock)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimerThread.TimerNode>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationMilliseconds;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(queueLock);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerThread.TimerNode.NativeMethodInfoPtr__ctor_Internal_Void_Callback_Object_Int32_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060019A8 RID: 6568 RVA: 0x00083B8C File Offset: 0x00081D8C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593740, XrefRangeEnd = 593742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TimerNode()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimerThread.TimerNode>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerThread.TimerNode.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170007AF RID: 1967
			// (get) Token: 0x060019A9 RID: 6569 RVA: 0x00083BD8 File Offset: 0x00081DD8
			public unsafe override bool HasExpired
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TimerThread.TimerNode.NativeMethodInfoPtr_get_HasExpired_Internal_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170007B0 RID: 1968
			// (get) Token: 0x060019AA RID: 6570 RVA: 0x00083C34 File Offset: 0x00081E34
			// (set) Token: 0x060019AB RID: 6571 RVA: 0x00083C8C File Offset: 0x00081E8C
			public unsafe TimerThread.TimerNode Next
			{
				[CallerCount(12)]
				[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerThread.TimerNode.NativeMethodInfoPtr_get_Next_Internal_get_TimerNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimerThread.TimerNode>(intPtr3) : null;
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerThread.TimerNode.NativeMethodInfoPtr_set_Next_Internal_set_Void_TimerNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x170007B1 RID: 1969
			// (get) Token: 0x060019AC RID: 6572 RVA: 0x00083CE8 File Offset: 0x00081EE8
			// (set) Token: 0x060019AD RID: 6573 RVA: 0x00083D40 File Offset: 0x00081F40
			public unsafe TimerThread.TimerNode Prev
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerThread.TimerNode.NativeMethodInfoPtr_get_Prev_Internal_get_TimerNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimerThread.TimerNode>(intPtr3) : null;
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerThread.TimerNode.NativeMethodInfoPtr_set_Prev_Internal_set_Void_TimerNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x060019AE RID: 6574 RVA: 0x00083D9C File Offset: 0x00081F9C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593742, XrefRangeEnd = 593752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool Cancel()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TimerThread.TimerNode.NativeMethodInfoPtr_Cancel_Internal_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060019AF RID: 6575 RVA: 0x00083DF8 File Offset: 0x00081FF8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593752, XrefRangeEnd = 593769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Fire()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerThread.TimerNode.NativeMethodInfoPtr_Fire_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060019B0 RID: 6576 RVA: 0x00083E48 File Offset: 0x00082048
			// Note: this type is marked as 'beforefieldinit'.
			static TimerNode()
			{
				Il2CppClassPointerStore<TimerThread.TimerNode>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TimerThread>.NativeClassPtr, "TimerNode");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimerThread.TimerNode>.NativeClassPtr);
				TimerThread.TimerNode.NativeFieldInfoPtr_m_TimerState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimerThread.TimerNode>.NativeClassPtr, "m_TimerState");
				TimerThread.TimerNode.NativeFieldInfoPtr_m_Callback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimerThread.TimerNode>.NativeClassPtr, "m_Callback");
				TimerThread.TimerNode.NativeFieldInfoPtr_m_Context = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimerThread.TimerNode>.NativeClassPtr, "m_Context");
				TimerThread.TimerNode.NativeFieldInfoPtr_m_QueueLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimerThread.TimerNode>.NativeClassPtr, "m_QueueLock");
				TimerThread.TimerNode.NativeFieldInfoPtr_next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimerThread.TimerNode>.NativeClassPtr, "next");
				TimerThread.TimerNode.NativeFieldInfoPtr_prev = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimerThread.TimerNode>.NativeClassPtr, "prev");
				TimerThread.TimerNode.NativeMethodInfoPtr__ctor_Internal_Void_Callback_Object_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerThread.TimerNode>.NativeClassPtr, 100666595);
				TimerThread.TimerNode.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerThread.TimerNode>.NativeClassPtr, 100666596);
				TimerThread.TimerNode.NativeMethodInfoPtr_get_HasExpired_Internal_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerThread.TimerNode>.NativeClassPtr, 100666597);
				TimerThread.TimerNode.NativeMethodInfoPtr_get_Next_Internal_get_TimerNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerThread.TimerNode>.NativeClassPtr, 100666598);
				TimerThread.TimerNode.NativeMethodInfoPtr_set_Next_Internal_set_Void_TimerNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerThread.TimerNode>.NativeClassPtr, 100666599);
				TimerThread.TimerNode.NativeMethodInfoPtr_get_Prev_Internal_get_TimerNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerThread.TimerNode>.NativeClassPtr, 100666600);
				TimerThread.TimerNode.NativeMethodInfoPtr_set_Prev_Internal_set_Void_TimerNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerThread.TimerNode>.NativeClassPtr, 100666601);
				TimerThread.TimerNode.NativeMethodInfoPtr_Cancel_Internal_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerThread.TimerNode>.NativeClassPtr, 100666602);
				TimerThread.TimerNode.NativeMethodInfoPtr_Fire_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerThread.TimerNode>.NativeClassPtr, 100666603);
			}

			// Token: 0x060019B1 RID: 6577 RVA: 0x00083F9F File Offset: 0x0008219F
			public TimerNode(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170007A9 RID: 1961
			// (get) Token: 0x060019B2 RID: 6578 RVA: 0x00083FA8 File Offset: 0x000821A8
			// (set) Token: 0x060019B3 RID: 6579 RVA: 0x00083FD0 File Offset: 0x000821D0
			public unsafe TimerThread.TimerNode.TimerState m_TimerState
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimerThread.TimerNode.NativeFieldInfoPtr_m_TimerState);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimerThread.TimerNode.NativeFieldInfoPtr_m_TimerState)) = value;
				}
			}

			// Token: 0x170007AA RID: 1962
			// (get) Token: 0x060019B4 RID: 6580 RVA: 0x00083FF4 File Offset: 0x000821F4
			// (set) Token: 0x060019B5 RID: 6581 RVA: 0x00084028 File Offset: 0x00082228
			public unsafe TimerThread.Callback m_Callback
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimerThread.TimerNode.NativeFieldInfoPtr_m_Callback);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimerThread.Callback>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimerThread.TimerNode.NativeFieldInfoPtr_m_Callback), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170007AB RID: 1963
			// (get) Token: 0x060019B6 RID: 6582 RVA: 0x00084050 File Offset: 0x00082250
			// (set) Token: 0x060019B7 RID: 6583 RVA: 0x00084084 File Offset: 0x00082284
			public unsafe Object m_Context
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimerThread.TimerNode.NativeFieldInfoPtr_m_Context);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimerThread.TimerNode.NativeFieldInfoPtr_m_Context), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170007AC RID: 1964
			// (get) Token: 0x060019B8 RID: 6584 RVA: 0x000840AC File Offset: 0x000822AC
			// (set) Token: 0x060019B9 RID: 6585 RVA: 0x000840E0 File Offset: 0x000822E0
			public unsafe Object m_QueueLock
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimerThread.TimerNode.NativeFieldInfoPtr_m_QueueLock);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimerThread.TimerNode.NativeFieldInfoPtr_m_QueueLock), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170007AD RID: 1965
			// (get) Token: 0x060019BA RID: 6586 RVA: 0x00084108 File Offset: 0x00082308
			// (set) Token: 0x060019BB RID: 6587 RVA: 0x0008413C File Offset: 0x0008233C
			public unsafe TimerThread.TimerNode next
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimerThread.TimerNode.NativeFieldInfoPtr_next);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimerThread.TimerNode>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimerThread.TimerNode.NativeFieldInfoPtr_next), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170007AE RID: 1966
			// (get) Token: 0x060019BC RID: 6588 RVA: 0x00084164 File Offset: 0x00082364
			// (set) Token: 0x060019BD RID: 6589 RVA: 0x00084198 File Offset: 0x00082398
			public unsafe TimerThread.TimerNode prev
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimerThread.TimerNode.NativeFieldInfoPtr_prev);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimerThread.TimerNode>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimerThread.TimerNode.NativeFieldInfoPtr_prev), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001530 RID: 5424
			private static readonly IntPtr NativeFieldInfoPtr_m_TimerState;

			// Token: 0x04001531 RID: 5425
			private static readonly IntPtr NativeFieldInfoPtr_m_Callback;

			// Token: 0x04001532 RID: 5426
			private static readonly IntPtr NativeFieldInfoPtr_m_Context;

			// Token: 0x04001533 RID: 5427
			private static readonly IntPtr NativeFieldInfoPtr_m_QueueLock;

			// Token: 0x04001534 RID: 5428
			private static readonly IntPtr NativeFieldInfoPtr_next;

			// Token: 0x04001535 RID: 5429
			private static readonly IntPtr NativeFieldInfoPtr_prev;

			// Token: 0x04001536 RID: 5430
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Callback_Object_Int32_Object_0;

			// Token: 0x04001537 RID: 5431
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

			// Token: 0x04001538 RID: 5432
			private static readonly IntPtr NativeMethodInfoPtr_get_HasExpired_Internal_Virtual_get_Boolean_0;

			// Token: 0x04001539 RID: 5433
			private static readonly IntPtr NativeMethodInfoPtr_get_Next_Internal_get_TimerNode_0;

			// Token: 0x0400153A RID: 5434
			private static readonly IntPtr NativeMethodInfoPtr_set_Next_Internal_set_Void_TimerNode_0;

			// Token: 0x0400153B RID: 5435
			private static readonly IntPtr NativeMethodInfoPtr_get_Prev_Internal_get_TimerNode_0;

			// Token: 0x0400153C RID: 5436
			private static readonly IntPtr NativeMethodInfoPtr_set_Prev_Internal_set_Void_TimerNode_0;

			// Token: 0x0400153D RID: 5437
			private static readonly IntPtr NativeMethodInfoPtr_Cancel_Internal_Virtual_Boolean_0;

			// Token: 0x0400153E RID: 5438
			private static readonly IntPtr NativeMethodInfoPtr_Fire_Internal_Boolean_0;

			// Token: 0x020001C3 RID: 451
			public enum TimerState
			{
				// Token: 0x04001540 RID: 5440
				Ready,
				// Token: 0x04001541 RID: 5441
				Fired,
				// Token: 0x04001542 RID: 5442
				Cancelled,
				// Token: 0x04001543 RID: 5443
				Sentinel
			}
		}

		// Token: 0x020001C4 RID: 452
		public class InfiniteTimer : TimerThread.Timer
		{
			// Token: 0x060019BE RID: 6590 RVA: 0x000841C0 File Offset: 0x000823C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593769, XrefRangeEnd = 593771, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe InfiniteTimer()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimerThread.InfiniteTimer>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerThread.InfiniteTimer.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170007B3 RID: 1971
			// (get) Token: 0x060019BF RID: 6591 RVA: 0x0008420C File Offset: 0x0008240C
			public unsafe override bool HasExpired
			{
				[CallerCount(256)]
				[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TimerThread.InfiniteTimer.NativeMethodInfoPtr_get_HasExpired_Internal_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060019C0 RID: 6592 RVA: 0x00084268 File Offset: 0x00082468
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593771, XrefRangeEnd = 593772, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool Cancel()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TimerThread.InfiniteTimer.NativeMethodInfoPtr_Cancel_Internal_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060019C1 RID: 6593 RVA: 0x000842C4 File Offset: 0x000824C4
			// Note: this type is marked as 'beforefieldinit'.
			static InfiniteTimer()
			{
				Il2CppClassPointerStore<TimerThread.InfiniteTimer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TimerThread>.NativeClassPtr, "InfiniteTimer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimerThread.InfiniteTimer>.NativeClassPtr);
				TimerThread.InfiniteTimer.NativeFieldInfoPtr_cancelled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimerThread.InfiniteTimer>.NativeClassPtr, "cancelled");
				TimerThread.InfiniteTimer.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerThread.InfiniteTimer>.NativeClassPtr, 100666604);
				TimerThread.InfiniteTimer.NativeMethodInfoPtr_get_HasExpired_Internal_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerThread.InfiniteTimer>.NativeClassPtr, 100666605);
				TimerThread.InfiniteTimer.NativeMethodInfoPtr_Cancel_Internal_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerThread.InfiniteTimer>.NativeClassPtr, 100666606);
			}

			// Token: 0x060019C2 RID: 6594 RVA: 0x00083F9F File Offset: 0x0008219F
			public InfiniteTimer(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170007B2 RID: 1970
			// (get) Token: 0x060019C3 RID: 6595 RVA: 0x00084340 File Offset: 0x00082540
			// (set) Token: 0x060019C4 RID: 6596 RVA: 0x00084368 File Offset: 0x00082568
			public unsafe int cancelled
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimerThread.InfiniteTimer.NativeFieldInfoPtr_cancelled);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimerThread.InfiniteTimer.NativeFieldInfoPtr_cancelled)) = value;
				}
			}

			// Token: 0x04001544 RID: 5444
			private static readonly IntPtr NativeFieldInfoPtr_cancelled;

			// Token: 0x04001545 RID: 5445
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

			// Token: 0x04001546 RID: 5446
			private static readonly IntPtr NativeMethodInfoPtr_get_HasExpired_Internal_Virtual_get_Boolean_0;

			// Token: 0x04001547 RID: 5447
			private static readonly IntPtr NativeMethodInfoPtr_Cancel_Internal_Virtual_Boolean_0;
		}
	}
}
