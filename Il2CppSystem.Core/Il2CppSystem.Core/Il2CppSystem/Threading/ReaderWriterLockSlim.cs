using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x0200037E RID: 894
	public class ReaderWriterLockSlim : Object
	{
		// Token: 0x06001E0D RID: 7693 RVA: 0x000A8444 File Offset: 0x000A6644
		[CallerCount(0)]
		public unsafe void InitializeThreadCounts()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_InitializeThreadCounts_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E0E RID: 7694 RVA: 0x000A8488 File Offset: 0x000A6688
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 877874, RefRangeEnd = 877876, XrefRangeStart = 877870, XrefRangeEnd = 877874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReaderWriterLockSlim()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E0F RID: 7695 RVA: 0x000A84D4 File Offset: 0x000A66D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 877876, XrefRangeEnd = 877880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReaderWriterLockSlim(LockRecursionPolicy recursionPolicy)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref recursionPolicy;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr__ctor_Public_Void_LockRecursionPolicy_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001E10 RID: 7696 RVA: 0x000A8534 File Offset: 0x000A6734
		[CallerCount(0)]
		public unsafe static bool IsRWEntryEmpty(ReaderWriterCount rwc)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rwc);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_IsRWEntryEmpty_Private_Static_Boolean_ReaderWriterCount_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001E11 RID: 7697 RVA: 0x000A858C File Offset: 0x000A678C
		[CallerCount(0)]
		public unsafe bool IsRwHashEntryChanged(ReaderWriterCount lrwc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lrwc);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_IsRwHashEntryChanged_Private_Boolean_ReaderWriterCount_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001E12 RID: 7698 RVA: 0x000A85F4 File Offset: 0x000A67F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 877880, XrefRangeEnd = 877895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReaderWriterCount GetThreadRWCount(bool dontAllocate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dontAllocate;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_GetThreadRWCount_Private_ReaderWriterCount_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReaderWriterCount>(intPtr3) : null;
			}
		}

		// Token: 0x06001E13 RID: 7699 RVA: 0x000A865C File Offset: 0x000A685C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 877896, RefRangeEnd = 877901, XrefRangeStart = 877895, XrefRangeEnd = 877896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnterReadLock()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_EnterReadLock_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E14 RID: 7700 RVA: 0x000A86A0 File Offset: 0x000A68A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 877901, XrefRangeEnd = 877911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryEnterReadLock(int millisecondsTimeout)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref millisecondsTimeout;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_TryEnterReadLock_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001E15 RID: 7701 RVA: 0x000A8704 File Offset: 0x000A6904
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 877911, XrefRangeEnd = 877912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryEnterReadLock(ReaderWriterLockSlim.TimeoutTracker timeout)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref timeout;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_TryEnterReadLock_Private_Boolean_TimeoutTracker_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001E16 RID: 7702 RVA: 0x000A8768 File Offset: 0x000A6968
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 877918, RefRangeEnd = 877921, XrefRangeStart = 877912, XrefRangeEnd = 877918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryEnterReadLockCore(ReaderWriterLockSlim.TimeoutTracker timeout)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref timeout;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_TryEnterReadLockCore_Private_Boolean_TimeoutTracker_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001E17 RID: 7703 RVA: 0x000A87CC File Offset: 0x000A69CC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 877922, RefRangeEnd = 877928, XrefRangeStart = 877921, XrefRangeEnd = 877922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnterWriteLock()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_EnterWriteLock_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E18 RID: 7704 RVA: 0x000A8810 File Offset: 0x000A6A10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 877928, XrefRangeEnd = 877938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryEnterWriteLock(int millisecondsTimeout)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref millisecondsTimeout;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_TryEnterWriteLock_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001E19 RID: 7705 RVA: 0x000A8874 File Offset: 0x000A6A74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 877938, XrefRangeEnd = 877939, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryEnterWriteLock(ReaderWriterLockSlim.TimeoutTracker timeout)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref timeout;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_TryEnterWriteLock_Private_Boolean_TimeoutTracker_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001E1A RID: 7706 RVA: 0x000A88D8 File Offset: 0x000A6AD8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 877947, RefRangeEnd = 877950, XrefRangeStart = 877939, XrefRangeEnd = 877947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryEnterWriteLockCore(ReaderWriterLockSlim.TimeoutTracker timeout)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref timeout;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_TryEnterWriteLockCore_Private_Boolean_TimeoutTracker_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001E1B RID: 7707 RVA: 0x000A893C File Offset: 0x000A6B3C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 877951, RefRangeEnd = 877953, XrefRangeStart = 877950, XrefRangeEnd = 877951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnterUpgradeableReadLock()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_EnterUpgradeableReadLock_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E1C RID: 7708 RVA: 0x000A8980 File Offset: 0x000A6B80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 877953, XrefRangeEnd = 877963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryEnterUpgradeableReadLock(int millisecondsTimeout)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref millisecondsTimeout;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_TryEnterUpgradeableReadLock_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001E1D RID: 7709 RVA: 0x000A89E4 File Offset: 0x000A6BE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 877963, XrefRangeEnd = 877964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryEnterUpgradeableReadLock(ReaderWriterLockSlim.TimeoutTracker timeout)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref timeout;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_TryEnterUpgradeableReadLock_Private_Boolean_TimeoutTracker_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001E1E RID: 7710 RVA: 0x000A8A48 File Offset: 0x000A6C48
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 877971, RefRangeEnd = 877974, XrefRangeStart = 877964, XrefRangeEnd = 877971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryEnterUpgradeableReadLockCore(ReaderWriterLockSlim.TimeoutTracker timeout)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref timeout;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_TryEnterUpgradeableReadLockCore_Private_Boolean_TimeoutTracker_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001E1F RID: 7711 RVA: 0x000A8AAC File Offset: 0x000A6CAC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 877986, RefRangeEnd = 877991, XrefRangeStart = 877974, XrefRangeEnd = 877986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExitReadLock()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_ExitReadLock_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E20 RID: 7712 RVA: 0x000A8AF0 File Offset: 0x000A6CF0
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 877995, RefRangeEnd = 878007, XrefRangeStart = 877991, XrefRangeEnd = 877995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExitWriteLock()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_ExitWriteLock_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E21 RID: 7713 RVA: 0x000A8B34 File Offset: 0x000A6D34
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 878028, RefRangeEnd = 878033, XrefRangeStart = 878007, XrefRangeEnd = 878028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExitUpgradeableReadLock()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_ExitUpgradeableReadLock_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E22 RID: 7714 RVA: 0x000A8B78 File Offset: 0x000A6D78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878033, XrefRangeEnd = 878045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LazyCreateEvent(ref EventWaitHandle waitEvent, bool makeAutoResetEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(waitEvent);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref makeAutoResetEvent;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_LazyCreateEvent_Private_Void_byref_EventWaitHandle_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			waitEvent = ((intPtr4 == 0) ? null : new EventWaitHandle(intPtr4));
		}

		// Token: 0x06001E23 RID: 7715 RVA: 0x000A8C04 File Offset: 0x000A6E04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878045, XrefRangeEnd = 878052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool WaitOnEvent(EventWaitHandle waitEvent, ref uint numWaiters, ReaderWriterLockSlim.TimeoutTracker timeout, bool isWriteWaiter)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(waitEvent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &numWaiters;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeout;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isWriteWaiter;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_WaitOnEvent_Private_Boolean_EventWaitHandle_byref_UInt32_TimeoutTracker_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001E24 RID: 7716 RVA: 0x000A8CA8 File Offset: 0x000A6EA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878052, XrefRangeEnd = 878058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExitAndWakeUpAppropriateWaiters()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_ExitAndWakeUpAppropriateWaiters_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E25 RID: 7717 RVA: 0x000A8CEC File Offset: 0x000A6EEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878058, XrefRangeEnd = 878064, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExitAndWakeUpAppropriateWaitersPreferringWriters()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_ExitAndWakeUpAppropriateWaitersPreferringWriters_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E26 RID: 7718 RVA: 0x000A8D30 File Offset: 0x000A6F30
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 878067, RefRangeEnd = 878069, XrefRangeStart = 878064, XrefRangeEnd = 878067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExitAndWakeUpAppropriateReadWaiters()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_ExitAndWakeUpAppropriateReadWaiters_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E27 RID: 7719 RVA: 0x000A8D74 File Offset: 0x000A6F74
		[CallerCount(0)]
		public unsafe bool IsWriterAcquired()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_IsWriterAcquired_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001E28 RID: 7720 RVA: 0x000A8DC4 File Offset: 0x000A6FC4
		[CallerCount(0)]
		public unsafe void SetWriterAcquired()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_SetWriterAcquired_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E29 RID: 7721 RVA: 0x000A8E08 File Offset: 0x000A7008
		[CallerCount(0)]
		public unsafe void ClearWriterAcquired()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_ClearWriterAcquired_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E2A RID: 7722 RVA: 0x000A8E4C File Offset: 0x000A704C
		[CallerCount(0)]
		public unsafe void SetWritersWaiting()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_SetWritersWaiting_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E2B RID: 7723 RVA: 0x000A8E90 File Offset: 0x000A7090
		[CallerCount(0)]
		public unsafe void ClearWritersWaiting()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_ClearWritersWaiting_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E2C RID: 7724 RVA: 0x000A8ED4 File Offset: 0x000A70D4
		[CallerCount(0)]
		public unsafe void SetUpgraderWaiting()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_SetUpgraderWaiting_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E2D RID: 7725 RVA: 0x000A8F18 File Offset: 0x000A7118
		[CallerCount(0)]
		public unsafe void ClearUpgraderWaiting()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_ClearUpgraderWaiting_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E2E RID: 7726 RVA: 0x000A8F5C File Offset: 0x000A715C
		[CallerCount(0)]
		public unsafe uint GetNumReaders()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_GetNumReaders_Private_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001E2F RID: 7727 RVA: 0x000A8FAC File Offset: 0x000A71AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878069, XrefRangeEnd = 878071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnterMyLock()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_EnterMyLock_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E30 RID: 7728 RVA: 0x000A8FF0 File Offset: 0x000A71F0
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 878081, RefRangeEnd = 878090, XrefRangeStart = 878071, XrefRangeEnd = 878081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnterMyLockSpin()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_EnterMyLockSpin_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E31 RID: 7729 RVA: 0x000A9034 File Offset: 0x000A7234
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878090, XrefRangeEnd = 878091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExitMyLock()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_ExitMyLock_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E32 RID: 7730 RVA: 0x000A9078 File Offset: 0x000A7278
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878091, XrefRangeEnd = 878098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SpinWait(int SpinCount)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref SpinCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_SpinWait_Private_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001E33 RID: 7731 RVA: 0x000A90C0 File Offset: 0x000A72C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878098, XrefRangeEnd = 878099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E34 RID: 7732 RVA: 0x000A9104 File Offset: 0x000A7304
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 878118, RefRangeEnd = 878119, XrefRangeStart = 878099, XrefRangeEnd = 878118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_Dispose_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x06001E35 RID: 7733 RVA: 0x000A9158 File Offset: 0x000A7358
		public unsafe bool IsReadLockHeld
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878119, XrefRangeEnd = 878123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_get_IsReadLockHeld_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x06001E36 RID: 7734 RVA: 0x000A91A8 File Offset: 0x000A73A8
		public unsafe bool IsUpgradeableReadLockHeld
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878123, XrefRangeEnd = 878125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_get_IsUpgradeableReadLockHeld_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x06001E37 RID: 7735 RVA: 0x000A91F8 File Offset: 0x000A73F8
		public unsafe bool IsWriteLockHeld
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878125, XrefRangeEnd = 878127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_get_IsWriteLockHeld_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x06001E38 RID: 7736 RVA: 0x000A9248 File Offset: 0x000A7448
		public unsafe int RecursiveReadCount
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878127, XrefRangeEnd = 878131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_get_RecursiveReadCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x06001E39 RID: 7737 RVA: 0x000A9298 File Offset: 0x000A7498
		public unsafe int RecursiveUpgradeCount
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878131, XrefRangeEnd = 878133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_get_RecursiveUpgradeCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x06001E3A RID: 7738 RVA: 0x000A92E8 File Offset: 0x000A74E8
		public unsafe int RecursiveWriteCount
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878133, XrefRangeEnd = 878135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_get_RecursiveWriteCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x06001E3B RID: 7739 RVA: 0x000A9338 File Offset: 0x000A7538
		public unsafe int WaitingReadCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_get_WaitingReadCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x06001E3C RID: 7740 RVA: 0x000A9388 File Offset: 0x000A7588
		public unsafe int WaitingUpgradeCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_get_WaitingUpgradeCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x06001E3D RID: 7741 RVA: 0x000A93D8 File Offset: 0x000A75D8
		public unsafe int WaitingWriteCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.NativeMethodInfoPtr_get_WaitingWriteCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001E3E RID: 7742 RVA: 0x000A9428 File Offset: 0x000A7628
		// Note: this type is marked as 'beforefieldinit'.
		static ReaderWriterLockSlim()
		{
			Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Threading", "ReaderWriterLockSlim");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr);
			ReaderWriterLockSlim.NativeFieldInfoPtr_fIsReentrant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, "fIsReentrant");
			ReaderWriterLockSlim.NativeFieldInfoPtr_myLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, "myLock");
			ReaderWriterLockSlim.NativeFieldInfoPtr_numWriteWaiters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, "numWriteWaiters");
			ReaderWriterLockSlim.NativeFieldInfoPtr_numReadWaiters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, "numReadWaiters");
			ReaderWriterLockSlim.NativeFieldInfoPtr_numWriteUpgradeWaiters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, "numWriteUpgradeWaiters");
			ReaderWriterLockSlim.NativeFieldInfoPtr_numUpgradeWaiters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, "numUpgradeWaiters");
			ReaderWriterLockSlim.NativeFieldInfoPtr_fNoWaiters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, "fNoWaiters");
			ReaderWriterLockSlim.NativeFieldInfoPtr_upgradeLockOwnerId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, "upgradeLockOwnerId");
			ReaderWriterLockSlim.NativeFieldInfoPtr_writeLockOwnerId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, "writeLockOwnerId");
			ReaderWriterLockSlim.NativeFieldInfoPtr_writeEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, "writeEvent");
			ReaderWriterLockSlim.NativeFieldInfoPtr_readEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, "readEvent");
			ReaderWriterLockSlim.NativeFieldInfoPtr_upgradeEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, "upgradeEvent");
			ReaderWriterLockSlim.NativeFieldInfoPtr_waitUpgradeEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, "waitUpgradeEvent");
			ReaderWriterLockSlim.NativeFieldInfoPtr_s_nextLockID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, "s_nextLockID");
			ReaderWriterLockSlim.NativeFieldInfoPtr_lockID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, "lockID");
			ReaderWriterLockSlim.NativeFieldInfoPtr_t_rwc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, "t_rwc");
			ReaderWriterLockSlim.NativeFieldInfoPtr_fUpgradeThreadHoldingRead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, "fUpgradeThreadHoldingRead");
			ReaderWriterLockSlim.NativeFieldInfoPtr_owners = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, "owners");
			ReaderWriterLockSlim.NativeFieldInfoPtr_fDisposed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, "fDisposed");
			ReaderWriterLockSlim.NativeMethodInfoPtr_InitializeThreadCounts_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667019);
			ReaderWriterLockSlim.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667020);
			ReaderWriterLockSlim.NativeMethodInfoPtr__ctor_Public_Void_LockRecursionPolicy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667021);
			ReaderWriterLockSlim.NativeMethodInfoPtr_IsRWEntryEmpty_Private_Static_Boolean_ReaderWriterCount_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667022);
			ReaderWriterLockSlim.NativeMethodInfoPtr_IsRwHashEntryChanged_Private_Boolean_ReaderWriterCount_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667023);
			ReaderWriterLockSlim.NativeMethodInfoPtr_GetThreadRWCount_Private_ReaderWriterCount_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667024);
			ReaderWriterLockSlim.NativeMethodInfoPtr_EnterReadLock_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667025);
			ReaderWriterLockSlim.NativeMethodInfoPtr_TryEnterReadLock_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667026);
			ReaderWriterLockSlim.NativeMethodInfoPtr_TryEnterReadLock_Private_Boolean_TimeoutTracker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667027);
			ReaderWriterLockSlim.NativeMethodInfoPtr_TryEnterReadLockCore_Private_Boolean_TimeoutTracker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667028);
			ReaderWriterLockSlim.NativeMethodInfoPtr_EnterWriteLock_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667029);
			ReaderWriterLockSlim.NativeMethodInfoPtr_TryEnterWriteLock_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667030);
			ReaderWriterLockSlim.NativeMethodInfoPtr_TryEnterWriteLock_Private_Boolean_TimeoutTracker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667031);
			ReaderWriterLockSlim.NativeMethodInfoPtr_TryEnterWriteLockCore_Private_Boolean_TimeoutTracker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667032);
			ReaderWriterLockSlim.NativeMethodInfoPtr_EnterUpgradeableReadLock_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667033);
			ReaderWriterLockSlim.NativeMethodInfoPtr_TryEnterUpgradeableReadLock_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667034);
			ReaderWriterLockSlim.NativeMethodInfoPtr_TryEnterUpgradeableReadLock_Private_Boolean_TimeoutTracker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667035);
			ReaderWriterLockSlim.NativeMethodInfoPtr_TryEnterUpgradeableReadLockCore_Private_Boolean_TimeoutTracker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667036);
			ReaderWriterLockSlim.NativeMethodInfoPtr_ExitReadLock_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667037);
			ReaderWriterLockSlim.NativeMethodInfoPtr_ExitWriteLock_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667038);
			ReaderWriterLockSlim.NativeMethodInfoPtr_ExitUpgradeableReadLock_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667039);
			ReaderWriterLockSlim.NativeMethodInfoPtr_LazyCreateEvent_Private_Void_byref_EventWaitHandle_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667040);
			ReaderWriterLockSlim.NativeMethodInfoPtr_WaitOnEvent_Private_Boolean_EventWaitHandle_byref_UInt32_TimeoutTracker_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667041);
			ReaderWriterLockSlim.NativeMethodInfoPtr_ExitAndWakeUpAppropriateWaiters_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667042);
			ReaderWriterLockSlim.NativeMethodInfoPtr_ExitAndWakeUpAppropriateWaitersPreferringWriters_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667043);
			ReaderWriterLockSlim.NativeMethodInfoPtr_ExitAndWakeUpAppropriateReadWaiters_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667044);
			ReaderWriterLockSlim.NativeMethodInfoPtr_IsWriterAcquired_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667045);
			ReaderWriterLockSlim.NativeMethodInfoPtr_SetWriterAcquired_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667046);
			ReaderWriterLockSlim.NativeMethodInfoPtr_ClearWriterAcquired_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667047);
			ReaderWriterLockSlim.NativeMethodInfoPtr_SetWritersWaiting_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667048);
			ReaderWriterLockSlim.NativeMethodInfoPtr_ClearWritersWaiting_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667049);
			ReaderWriterLockSlim.NativeMethodInfoPtr_SetUpgraderWaiting_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667050);
			ReaderWriterLockSlim.NativeMethodInfoPtr_ClearUpgraderWaiting_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667051);
			ReaderWriterLockSlim.NativeMethodInfoPtr_GetNumReaders_Private_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667052);
			ReaderWriterLockSlim.NativeMethodInfoPtr_EnterMyLock_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667053);
			ReaderWriterLockSlim.NativeMethodInfoPtr_EnterMyLockSpin_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667054);
			ReaderWriterLockSlim.NativeMethodInfoPtr_ExitMyLock_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667055);
			ReaderWriterLockSlim.NativeMethodInfoPtr_SpinWait_Private_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667056);
			ReaderWriterLockSlim.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667057);
			ReaderWriterLockSlim.NativeMethodInfoPtr_Dispose_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667058);
			ReaderWriterLockSlim.NativeMethodInfoPtr_get_IsReadLockHeld_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667059);
			ReaderWriterLockSlim.NativeMethodInfoPtr_get_IsUpgradeableReadLockHeld_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667060);
			ReaderWriterLockSlim.NativeMethodInfoPtr_get_IsWriteLockHeld_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667061);
			ReaderWriterLockSlim.NativeMethodInfoPtr_get_RecursiveReadCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667062);
			ReaderWriterLockSlim.NativeMethodInfoPtr_get_RecursiveUpgradeCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667063);
			ReaderWriterLockSlim.NativeMethodInfoPtr_get_RecursiveWriteCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667064);
			ReaderWriterLockSlim.NativeMethodInfoPtr_get_WaitingReadCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667065);
			ReaderWriterLockSlim.NativeMethodInfoPtr_get_WaitingUpgradeCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667066);
			ReaderWriterLockSlim.NativeMethodInfoPtr_get_WaitingWriteCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, 100667067);
		}

		// Token: 0x06001E3F RID: 7743 RVA: 0x00002075 File Offset: 0x00000275
		public ReaderWriterLockSlim(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x06001E40 RID: 7744 RVA: 0x000A99A8 File Offset: 0x000A7BA8
		// (set) Token: 0x06001E41 RID: 7745 RVA: 0x000A99D0 File Offset: 0x000A7BD0
		public unsafe bool fIsReentrant
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLockSlim.NativeFieldInfoPtr_fIsReentrant);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLockSlim.NativeFieldInfoPtr_fIsReentrant)) = value;
			}
		}

		// Token: 0x17000794 RID: 1940
		// (get) Token: 0x06001E42 RID: 7746 RVA: 0x000A99F4 File Offset: 0x000A7BF4
		// (set) Token: 0x06001E43 RID: 7747 RVA: 0x000A9A1C File Offset: 0x000A7C1C
		public unsafe int myLock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLockSlim.NativeFieldInfoPtr_myLock);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLockSlim.NativeFieldInfoPtr_myLock)) = value;
			}
		}

		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x06001E44 RID: 7748 RVA: 0x000A9A40 File Offset: 0x000A7C40
		// (set) Token: 0x06001E45 RID: 7749 RVA: 0x000A9A68 File Offset: 0x000A7C68
		public unsafe uint numWriteWaiters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLockSlim.NativeFieldInfoPtr_numWriteWaiters);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLockSlim.NativeFieldInfoPtr_numWriteWaiters)) = value;
			}
		}

		// Token: 0x17000796 RID: 1942
		// (get) Token: 0x06001E46 RID: 7750 RVA: 0x000A9A8C File Offset: 0x000A7C8C
		// (set) Token: 0x06001E47 RID: 7751 RVA: 0x000A9AB4 File Offset: 0x000A7CB4
		public unsafe uint numReadWaiters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLockSlim.NativeFieldInfoPtr_numReadWaiters);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLockSlim.NativeFieldInfoPtr_numReadWaiters)) = value;
			}
		}

		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x06001E48 RID: 7752 RVA: 0x000A9AD8 File Offset: 0x000A7CD8
		// (set) Token: 0x06001E49 RID: 7753 RVA: 0x000A9B00 File Offset: 0x000A7D00
		public unsafe uint numWriteUpgradeWaiters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLockSlim.NativeFieldInfoPtr_numWriteUpgradeWaiters);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLockSlim.NativeFieldInfoPtr_numWriteUpgradeWaiters)) = value;
			}
		}

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x06001E4A RID: 7754 RVA: 0x000A9B24 File Offset: 0x000A7D24
		// (set) Token: 0x06001E4B RID: 7755 RVA: 0x000A9B4C File Offset: 0x000A7D4C
		public unsafe uint numUpgradeWaiters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLockSlim.NativeFieldInfoPtr_numUpgradeWaiters);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLockSlim.NativeFieldInfoPtr_numUpgradeWaiters)) = value;
			}
		}

		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x06001E4C RID: 7756 RVA: 0x000A9B70 File Offset: 0x000A7D70
		// (set) Token: 0x06001E4D RID: 7757 RVA: 0x000A9B98 File Offset: 0x000A7D98
		public unsafe bool fNoWaiters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLockSlim.NativeFieldInfoPtr_fNoWaiters);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLockSlim.NativeFieldInfoPtr_fNoWaiters)) = value;
			}
		}

		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x06001E4E RID: 7758 RVA: 0x000A9BBC File Offset: 0x000A7DBC
		// (set) Token: 0x06001E4F RID: 7759 RVA: 0x000A9BE4 File Offset: 0x000A7DE4
		public unsafe int upgradeLockOwnerId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLockSlim.NativeFieldInfoPtr_upgradeLockOwnerId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLockSlim.NativeFieldInfoPtr_upgradeLockOwnerId)) = value;
			}
		}

		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x06001E50 RID: 7760 RVA: 0x000A9C08 File Offset: 0x000A7E08
		// (set) Token: 0x06001E51 RID: 7761 RVA: 0x000A9C30 File Offset: 0x000A7E30
		public unsafe int writeLockOwnerId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLockSlim.NativeFieldInfoPtr_writeLockOwnerId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLockSlim.NativeFieldInfoPtr_writeLockOwnerId)) = value;
			}
		}

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x06001E52 RID: 7762 RVA: 0x000A9C54 File Offset: 0x000A7E54
		// (set) Token: 0x06001E53 RID: 7763 RVA: 0x000A9C88 File Offset: 0x000A7E88
		public unsafe EventWaitHandle writeEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLockSlim.NativeFieldInfoPtr_writeEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventWaitHandle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLockSlim.NativeFieldInfoPtr_writeEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x06001E54 RID: 7764 RVA: 0x000A9CB0 File Offset: 0x000A7EB0
		// (set) Token: 0x06001E55 RID: 7765 RVA: 0x000A9CE4 File Offset: 0x000A7EE4
		public unsafe EventWaitHandle readEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLockSlim.NativeFieldInfoPtr_readEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventWaitHandle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLockSlim.NativeFieldInfoPtr_readEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x06001E56 RID: 7766 RVA: 0x000A9D0C File Offset: 0x000A7F0C
		// (set) Token: 0x06001E57 RID: 7767 RVA: 0x000A9D40 File Offset: 0x000A7F40
		public unsafe EventWaitHandle upgradeEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLockSlim.NativeFieldInfoPtr_upgradeEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventWaitHandle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLockSlim.NativeFieldInfoPtr_upgradeEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x06001E58 RID: 7768 RVA: 0x000A9D68 File Offset: 0x000A7F68
		// (set) Token: 0x06001E59 RID: 7769 RVA: 0x000A9D9C File Offset: 0x000A7F9C
		public unsafe EventWaitHandle waitUpgradeEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLockSlim.NativeFieldInfoPtr_waitUpgradeEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventWaitHandle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLockSlim.NativeFieldInfoPtr_waitUpgradeEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x06001E5A RID: 7770 RVA: 0x000A9DC4 File Offset: 0x000A7FC4
		// (set) Token: 0x06001E5B RID: 7771 RVA: 0x000A9DE2 File Offset: 0x000A7FE2
		public unsafe static long s_nextLockID
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(ReaderWriterLockSlim.NativeFieldInfoPtr_s_nextLockID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ReaderWriterLockSlim.NativeFieldInfoPtr_s_nextLockID, (void*)(&value));
			}
		}

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x06001E5C RID: 7772 RVA: 0x000A9DF4 File Offset: 0x000A7FF4
		// (set) Token: 0x06001E5D RID: 7773 RVA: 0x000A9E1C File Offset: 0x000A801C
		public unsafe long lockID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLockSlim.NativeFieldInfoPtr_lockID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLockSlim.NativeFieldInfoPtr_lockID)) = value;
			}
		}

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x06001E5E RID: 7774 RVA: 0x000A9E40 File Offset: 0x000A8040
		// (set) Token: 0x06001E5F RID: 7775 RVA: 0x000A9E6B File Offset: 0x000A806B
		public unsafe static ReaderWriterCount t_rwc
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ReaderWriterLockSlim.NativeFieldInfoPtr_t_rwc, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReaderWriterCount>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ReaderWriterLockSlim.NativeFieldInfoPtr_t_rwc, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x06001E60 RID: 7776 RVA: 0x000A9E80 File Offset: 0x000A8080
		// (set) Token: 0x06001E61 RID: 7777 RVA: 0x000A9EA8 File Offset: 0x000A80A8
		public unsafe bool fUpgradeThreadHoldingRead
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLockSlim.NativeFieldInfoPtr_fUpgradeThreadHoldingRead);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLockSlim.NativeFieldInfoPtr_fUpgradeThreadHoldingRead)) = value;
			}
		}

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x06001E62 RID: 7778 RVA: 0x000A9ECC File Offset: 0x000A80CC
		// (set) Token: 0x06001E63 RID: 7779 RVA: 0x000A9EF4 File Offset: 0x000A80F4
		public unsafe uint owners
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLockSlim.NativeFieldInfoPtr_owners);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLockSlim.NativeFieldInfoPtr_owners)) = value;
			}
		}

		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x06001E64 RID: 7780 RVA: 0x000A9F18 File Offset: 0x000A8118
		// (set) Token: 0x06001E65 RID: 7781 RVA: 0x000A9F40 File Offset: 0x000A8140
		public unsafe bool fDisposed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLockSlim.NativeFieldInfoPtr_fDisposed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLockSlim.NativeFieldInfoPtr_fDisposed)) = value;
			}
		}

		// Token: 0x04001474 RID: 5236
		private static readonly IntPtr NativeFieldInfoPtr_fIsReentrant;

		// Token: 0x04001475 RID: 5237
		private static readonly IntPtr NativeFieldInfoPtr_myLock;

		// Token: 0x04001476 RID: 5238
		private static readonly IntPtr NativeFieldInfoPtr_numWriteWaiters;

		// Token: 0x04001477 RID: 5239
		private static readonly IntPtr NativeFieldInfoPtr_numReadWaiters;

		// Token: 0x04001478 RID: 5240
		private static readonly IntPtr NativeFieldInfoPtr_numWriteUpgradeWaiters;

		// Token: 0x04001479 RID: 5241
		private static readonly IntPtr NativeFieldInfoPtr_numUpgradeWaiters;

		// Token: 0x0400147A RID: 5242
		private static readonly IntPtr NativeFieldInfoPtr_fNoWaiters;

		// Token: 0x0400147B RID: 5243
		private static readonly IntPtr NativeFieldInfoPtr_upgradeLockOwnerId;

		// Token: 0x0400147C RID: 5244
		private static readonly IntPtr NativeFieldInfoPtr_writeLockOwnerId;

		// Token: 0x0400147D RID: 5245
		private static readonly IntPtr NativeFieldInfoPtr_writeEvent;

		// Token: 0x0400147E RID: 5246
		private static readonly IntPtr NativeFieldInfoPtr_readEvent;

		// Token: 0x0400147F RID: 5247
		private static readonly IntPtr NativeFieldInfoPtr_upgradeEvent;

		// Token: 0x04001480 RID: 5248
		private static readonly IntPtr NativeFieldInfoPtr_waitUpgradeEvent;

		// Token: 0x04001481 RID: 5249
		private static readonly IntPtr NativeFieldInfoPtr_s_nextLockID;

		// Token: 0x04001482 RID: 5250
		private static readonly IntPtr NativeFieldInfoPtr_lockID;

		// Token: 0x04001483 RID: 5251
		private static readonly IntPtr NativeFieldInfoPtr_t_rwc;

		// Token: 0x04001484 RID: 5252
		private static readonly IntPtr NativeFieldInfoPtr_fUpgradeThreadHoldingRead;

		// Token: 0x04001485 RID: 5253
		private static readonly IntPtr NativeFieldInfoPtr_owners;

		// Token: 0x04001486 RID: 5254
		private static readonly IntPtr NativeFieldInfoPtr_fDisposed;

		// Token: 0x04001487 RID: 5255
		private static readonly IntPtr NativeMethodInfoPtr_InitializeThreadCounts_Private_Void_0;

		// Token: 0x04001488 RID: 5256
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001489 RID: 5257
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_LockRecursionPolicy_0;

		// Token: 0x0400148A RID: 5258
		private static readonly IntPtr NativeMethodInfoPtr_IsRWEntryEmpty_Private_Static_Boolean_ReaderWriterCount_0;

		// Token: 0x0400148B RID: 5259
		private static readonly IntPtr NativeMethodInfoPtr_IsRwHashEntryChanged_Private_Boolean_ReaderWriterCount_0;

		// Token: 0x0400148C RID: 5260
		private static readonly IntPtr NativeMethodInfoPtr_GetThreadRWCount_Private_ReaderWriterCount_Boolean_0;

		// Token: 0x0400148D RID: 5261
		private static readonly IntPtr NativeMethodInfoPtr_EnterReadLock_Public_Void_0;

		// Token: 0x0400148E RID: 5262
		private static readonly IntPtr NativeMethodInfoPtr_TryEnterReadLock_Public_Boolean_Int32_0;

		// Token: 0x0400148F RID: 5263
		private static readonly IntPtr NativeMethodInfoPtr_TryEnterReadLock_Private_Boolean_TimeoutTracker_0;

		// Token: 0x04001490 RID: 5264
		private static readonly IntPtr NativeMethodInfoPtr_TryEnterReadLockCore_Private_Boolean_TimeoutTracker_0;

		// Token: 0x04001491 RID: 5265
		private static readonly IntPtr NativeMethodInfoPtr_EnterWriteLock_Public_Void_0;

		// Token: 0x04001492 RID: 5266
		private static readonly IntPtr NativeMethodInfoPtr_TryEnterWriteLock_Public_Boolean_Int32_0;

		// Token: 0x04001493 RID: 5267
		private static readonly IntPtr NativeMethodInfoPtr_TryEnterWriteLock_Private_Boolean_TimeoutTracker_0;

		// Token: 0x04001494 RID: 5268
		private static readonly IntPtr NativeMethodInfoPtr_TryEnterWriteLockCore_Private_Boolean_TimeoutTracker_0;

		// Token: 0x04001495 RID: 5269
		private static readonly IntPtr NativeMethodInfoPtr_EnterUpgradeableReadLock_Public_Void_0;

		// Token: 0x04001496 RID: 5270
		private static readonly IntPtr NativeMethodInfoPtr_TryEnterUpgradeableReadLock_Public_Boolean_Int32_0;

		// Token: 0x04001497 RID: 5271
		private static readonly IntPtr NativeMethodInfoPtr_TryEnterUpgradeableReadLock_Private_Boolean_TimeoutTracker_0;

		// Token: 0x04001498 RID: 5272
		private static readonly IntPtr NativeMethodInfoPtr_TryEnterUpgradeableReadLockCore_Private_Boolean_TimeoutTracker_0;

		// Token: 0x04001499 RID: 5273
		private static readonly IntPtr NativeMethodInfoPtr_ExitReadLock_Public_Void_0;

		// Token: 0x0400149A RID: 5274
		private static readonly IntPtr NativeMethodInfoPtr_ExitWriteLock_Public_Void_0;

		// Token: 0x0400149B RID: 5275
		private static readonly IntPtr NativeMethodInfoPtr_ExitUpgradeableReadLock_Public_Void_0;

		// Token: 0x0400149C RID: 5276
		private static readonly IntPtr NativeMethodInfoPtr_LazyCreateEvent_Private_Void_byref_EventWaitHandle_Boolean_0;

		// Token: 0x0400149D RID: 5277
		private static readonly IntPtr NativeMethodInfoPtr_WaitOnEvent_Private_Boolean_EventWaitHandle_byref_UInt32_TimeoutTracker_Boolean_0;

		// Token: 0x0400149E RID: 5278
		private static readonly IntPtr NativeMethodInfoPtr_ExitAndWakeUpAppropriateWaiters_Private_Void_0;

		// Token: 0x0400149F RID: 5279
		private static readonly IntPtr NativeMethodInfoPtr_ExitAndWakeUpAppropriateWaitersPreferringWriters_Private_Void_0;

		// Token: 0x040014A0 RID: 5280
		private static readonly IntPtr NativeMethodInfoPtr_ExitAndWakeUpAppropriateReadWaiters_Private_Void_0;

		// Token: 0x040014A1 RID: 5281
		private static readonly IntPtr NativeMethodInfoPtr_IsWriterAcquired_Private_Boolean_0;

		// Token: 0x040014A2 RID: 5282
		private static readonly IntPtr NativeMethodInfoPtr_SetWriterAcquired_Private_Void_0;

		// Token: 0x040014A3 RID: 5283
		private static readonly IntPtr NativeMethodInfoPtr_ClearWriterAcquired_Private_Void_0;

		// Token: 0x040014A4 RID: 5284
		private static readonly IntPtr NativeMethodInfoPtr_SetWritersWaiting_Private_Void_0;

		// Token: 0x040014A5 RID: 5285
		private static readonly IntPtr NativeMethodInfoPtr_ClearWritersWaiting_Private_Void_0;

		// Token: 0x040014A6 RID: 5286
		private static readonly IntPtr NativeMethodInfoPtr_SetUpgraderWaiting_Private_Void_0;

		// Token: 0x040014A7 RID: 5287
		private static readonly IntPtr NativeMethodInfoPtr_ClearUpgraderWaiting_Private_Void_0;

		// Token: 0x040014A8 RID: 5288
		private static readonly IntPtr NativeMethodInfoPtr_GetNumReaders_Private_UInt32_0;

		// Token: 0x040014A9 RID: 5289
		private static readonly IntPtr NativeMethodInfoPtr_EnterMyLock_Private_Void_0;

		// Token: 0x040014AA RID: 5290
		private static readonly IntPtr NativeMethodInfoPtr_EnterMyLockSpin_Private_Void_0;

		// Token: 0x040014AB RID: 5291
		private static readonly IntPtr NativeMethodInfoPtr_ExitMyLock_Private_Void_0;

		// Token: 0x040014AC RID: 5292
		private static readonly IntPtr NativeMethodInfoPtr_SpinWait_Private_Static_Void_Int32_0;

		// Token: 0x040014AD RID: 5293
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x040014AE RID: 5294
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Private_Void_Boolean_0;

		// Token: 0x040014AF RID: 5295
		private static readonly IntPtr NativeMethodInfoPtr_get_IsReadLockHeld_Public_get_Boolean_0;

		// Token: 0x040014B0 RID: 5296
		private static readonly IntPtr NativeMethodInfoPtr_get_IsUpgradeableReadLockHeld_Public_get_Boolean_0;

		// Token: 0x040014B1 RID: 5297
		private static readonly IntPtr NativeMethodInfoPtr_get_IsWriteLockHeld_Public_get_Boolean_0;

		// Token: 0x040014B2 RID: 5298
		private static readonly IntPtr NativeMethodInfoPtr_get_RecursiveReadCount_Public_get_Int32_0;

		// Token: 0x040014B3 RID: 5299
		private static readonly IntPtr NativeMethodInfoPtr_get_RecursiveUpgradeCount_Public_get_Int32_0;

		// Token: 0x040014B4 RID: 5300
		private static readonly IntPtr NativeMethodInfoPtr_get_RecursiveWriteCount_Public_get_Int32_0;

		// Token: 0x040014B5 RID: 5301
		private static readonly IntPtr NativeMethodInfoPtr_get_WaitingReadCount_Public_get_Int32_0;

		// Token: 0x040014B6 RID: 5302
		private static readonly IntPtr NativeMethodInfoPtr_get_WaitingUpgradeCount_Public_get_Int32_0;

		// Token: 0x040014B7 RID: 5303
		private static readonly IntPtr NativeMethodInfoPtr_get_WaitingWriteCount_Public_get_Int32_0;

		// Token: 0x0200037F RID: 895
		[StructLayout(2)]
		public struct TimeoutTracker
		{
			// Token: 0x06001E66 RID: 7782 RVA: 0x000A9F64 File Offset: 0x000A8164
			[CallerCount(0)]
			public unsafe TimeoutTracker(int millisecondsTimeout)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref millisecondsTimeout;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.TimeoutTracker.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x170007AF RID: 1967
			// (get) Token: 0x06001E67 RID: 7783 RVA: 0x000A9FAC File Offset: 0x000A81AC
			public unsafe int RemainingMilliseconds
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 877868, XrefRangeEnd = 877869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.TimeoutTracker.NativeMethodInfoPtr_get_RemainingMilliseconds_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170007B0 RID: 1968
			// (get) Token: 0x06001E68 RID: 7784 RVA: 0x000A9FF0 File Offset: 0x000A81F0
			public unsafe bool IsExpired
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 877869, XrefRangeEnd = 877870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLockSlim.TimeoutTracker.NativeMethodInfoPtr_get_IsExpired_Public_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001E69 RID: 7785 RVA: 0x000AA034 File Offset: 0x000A8234
			// Note: this type is marked as 'beforefieldinit'.
			static TimeoutTracker()
			{
				Il2CppClassPointerStore<ReaderWriterLockSlim.TimeoutTracker>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ReaderWriterLockSlim>.NativeClassPtr, "TimeoutTracker");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReaderWriterLockSlim.TimeoutTracker>.NativeClassPtr);
				ReaderWriterLockSlim.TimeoutTracker.NativeFieldInfoPtr_m_total = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReaderWriterLockSlim.TimeoutTracker>.NativeClassPtr, "m_total");
				ReaderWriterLockSlim.TimeoutTracker.NativeFieldInfoPtr_m_start = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReaderWriterLockSlim.TimeoutTracker>.NativeClassPtr, "m_start");
				ReaderWriterLockSlim.TimeoutTracker.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim.TimeoutTracker>.NativeClassPtr, 100667068);
				ReaderWriterLockSlim.TimeoutTracker.NativeMethodInfoPtr_get_RemainingMilliseconds_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim.TimeoutTracker>.NativeClassPtr, 100667069);
				ReaderWriterLockSlim.TimeoutTracker.NativeMethodInfoPtr_get_IsExpired_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLockSlim.TimeoutTracker>.NativeClassPtr, 100667070);
			}

			// Token: 0x06001E6A RID: 7786 RVA: 0x000AA0C3 File Offset: 0x000A82C3
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ReaderWriterLockSlim.TimeoutTracker>.NativeClassPtr, ref this));
			}

			// Token: 0x040014B8 RID: 5304
			private static readonly IntPtr NativeFieldInfoPtr_m_total;

			// Token: 0x040014B9 RID: 5305
			private static readonly IntPtr NativeFieldInfoPtr_m_start;

			// Token: 0x040014BA RID: 5306
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040014BB RID: 5307
			private static readonly IntPtr NativeMethodInfoPtr_get_RemainingMilliseconds_Public_get_Int32_0;

			// Token: 0x040014BC RID: 5308
			private static readonly IntPtr NativeMethodInfoPtr_get_IsExpired_Public_get_Boolean_0;

			// Token: 0x040014BD RID: 5309
			[FieldOffset(0)]
			public int m_total;

			// Token: 0x040014BE RID: 5310
			[FieldOffset(4)]
			public int m_start;
		}
	}
}
