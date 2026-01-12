using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x0200029F RID: 671
	public sealed class ThreadPoolWorkQueueThreadLocals : Object
	{
		// Token: 0x060020CB RID: 8395 RVA: 0x000BF5E4 File Offset: 0x000BD7E4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1295702, RefRangeEnd = 1295704, XrefRangeStart = 1295670, XrefRangeEnd = 1295702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ThreadPoolWorkQueueThreadLocals(ThreadPoolWorkQueue tpq)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ThreadPoolWorkQueueThreadLocals>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tpq);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolWorkQueueThreadLocals.NativeMethodInfoPtr__ctor_Public_Void_ThreadPoolWorkQueue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060020CC RID: 8396 RVA: 0x000BF648 File Offset: 0x000BD848
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1295715, RefRangeEnd = 1295716, XrefRangeStart = 1295704, XrefRangeEnd = 1295715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CleanUp()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolWorkQueueThreadLocals.NativeMethodInfoPtr_CleanUp_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060020CD RID: 8397 RVA: 0x000BF68C File Offset: 0x000BD88C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295716, XrefRangeEnd = 1295723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolWorkQueueThreadLocals.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060020CE RID: 8398 RVA: 0x000BF6D0 File Offset: 0x000BD8D0
		// Note: this type is marked as 'beforefieldinit'.
		static ThreadPoolWorkQueueThreadLocals()
		{
			Il2CppClassPointerStore<ThreadPoolWorkQueueThreadLocals>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "ThreadPoolWorkQueueThreadLocals");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ThreadPoolWorkQueueThreadLocals>.NativeClassPtr);
			ThreadPoolWorkQueueThreadLocals.NativeFieldInfoPtr_threadLocals = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadPoolWorkQueueThreadLocals>.NativeClassPtr, "threadLocals");
			ThreadPoolWorkQueueThreadLocals.NativeFieldInfoPtr_workQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadPoolWorkQueueThreadLocals>.NativeClassPtr, "workQueue");
			ThreadPoolWorkQueueThreadLocals.NativeFieldInfoPtr_workStealingQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadPoolWorkQueueThreadLocals>.NativeClassPtr, "workStealingQueue");
			ThreadPoolWorkQueueThreadLocals.NativeFieldInfoPtr_random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadPoolWorkQueueThreadLocals>.NativeClassPtr, "random");
			ThreadPoolWorkQueueThreadLocals.NativeMethodInfoPtr__ctor_Public_Void_ThreadPoolWorkQueue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolWorkQueueThreadLocals>.NativeClassPtr, 100668226);
			ThreadPoolWorkQueueThreadLocals.NativeMethodInfoPtr_CleanUp_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolWorkQueueThreadLocals>.NativeClassPtr, 100668227);
			ThreadPoolWorkQueueThreadLocals.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolWorkQueueThreadLocals>.NativeClassPtr, 100668228);
		}

		// Token: 0x060020CF RID: 8399 RVA: 0x0000215C File Offset: 0x0000035C
		public ThreadPoolWorkQueueThreadLocals(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x060020D0 RID: 8400 RVA: 0x000BF78C File Offset: 0x000BD98C
		// (set) Token: 0x060020D1 RID: 8401 RVA: 0x000BF7B7 File Offset: 0x000BD9B7
		public unsafe static ThreadPoolWorkQueueThreadLocals threadLocals
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ThreadPoolWorkQueueThreadLocals.NativeFieldInfoPtr_threadLocals, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThreadPoolWorkQueueThreadLocals>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ThreadPoolWorkQueueThreadLocals.NativeFieldInfoPtr_threadLocals, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x060020D2 RID: 8402 RVA: 0x000BF7CC File Offset: 0x000BD9CC
		// (set) Token: 0x060020D3 RID: 8403 RVA: 0x000BF800 File Offset: 0x000BDA00
		public unsafe ThreadPoolWorkQueue workQueue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPoolWorkQueueThreadLocals.NativeFieldInfoPtr_workQueue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThreadPoolWorkQueue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPoolWorkQueueThreadLocals.NativeFieldInfoPtr_workQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x060020D4 RID: 8404 RVA: 0x000BF828 File Offset: 0x000BDA28
		// (set) Token: 0x060020D5 RID: 8405 RVA: 0x000BF85C File Offset: 0x000BDA5C
		public unsafe ThreadPoolWorkQueue.WorkStealingQueue workStealingQueue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPoolWorkQueueThreadLocals.NativeFieldInfoPtr_workStealingQueue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThreadPoolWorkQueue.WorkStealingQueue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPoolWorkQueueThreadLocals.NativeFieldInfoPtr_workStealingQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x060020D6 RID: 8406 RVA: 0x000BF884 File Offset: 0x000BDA84
		// (set) Token: 0x060020D7 RID: 8407 RVA: 0x000BF8B8 File Offset: 0x000BDAB8
		public unsafe Random random
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPoolWorkQueueThreadLocals.NativeFieldInfoPtr_random);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Random>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPoolWorkQueueThreadLocals.NativeFieldInfoPtr_random), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001F21 RID: 7969
		private static readonly IntPtr NativeFieldInfoPtr_threadLocals;

		// Token: 0x04001F22 RID: 7970
		private static readonly IntPtr NativeFieldInfoPtr_workQueue;

		// Token: 0x04001F23 RID: 7971
		private static readonly IntPtr NativeFieldInfoPtr_workStealingQueue;

		// Token: 0x04001F24 RID: 7972
		private static readonly IntPtr NativeFieldInfoPtr_random;

		// Token: 0x04001F25 RID: 7973
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ThreadPoolWorkQueue_0;

		// Token: 0x04001F26 RID: 7974
		private static readonly IntPtr NativeMethodInfoPtr_CleanUp_Private_Void_0;

		// Token: 0x04001F27 RID: 7975
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;
	}
}
