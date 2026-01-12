using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Runtime.ConstrainedExecution;

namespace Il2CppSystem.Threading
{
	// Token: 0x020002AC RID: 684
	public sealed class ReaderWriterLock : CriticalFinalizerObject
	{
		// Token: 0x06002166 RID: 8550 RVA: 0x000C2C98 File Offset: 0x000C0E98
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1296416, RefRangeEnd = 1296421, XrefRangeStart = 1296399, XrefRangeEnd = 1296416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReaderWriterLock()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReaderWriterLock>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLock.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002167 RID: 8551 RVA: 0x000C2CE4 File Offset: 0x000C0EE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLock.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x06002168 RID: 8552 RVA: 0x000C2D28 File Offset: 0x000C0F28
		public unsafe bool IsReaderLockHeld
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1296432, RefRangeEnd = 1296434, XrefRangeStart = 1296421, XrefRangeEnd = 1296432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLock.NativeMethodInfoPtr_get_IsReaderLockHeld_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x06002169 RID: 8553 RVA: 0x000C2D78 File Offset: 0x000C0F78
		public unsafe bool IsWriterLockHeld
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1296439, RefRangeEnd = 1296443, XrefRangeStart = 1296434, XrefRangeEnd = 1296439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLock.NativeMethodInfoPtr_get_IsWriterLockHeld_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600216A RID: 8554 RVA: 0x000C2DC8 File Offset: 0x000C0FC8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1296444, RefRangeEnd = 1296447, XrefRangeStart = 1296443, XrefRangeEnd = 1296444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AcquireReaderLock(int millisecondsTimeout)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref millisecondsTimeout;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLock.NativeMethodInfoPtr_AcquireReaderLock_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600216B RID: 8555 RVA: 0x000C2E1C File Offset: 0x000C101C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1296476, RefRangeEnd = 1296477, XrefRangeStart = 1296447, XrefRangeEnd = 1296476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AcquireReaderLock(int millisecondsTimeout, int initialLockCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref millisecondsTimeout;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref initialLockCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLock.NativeMethodInfoPtr_AcquireReaderLock_Private_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600216C RID: 8556 RVA: 0x000C2E84 File Offset: 0x000C1084
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1296478, RefRangeEnd = 1296485, XrefRangeStart = 1296477, XrefRangeEnd = 1296478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AcquireWriterLock(int millisecondsTimeout)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref millisecondsTimeout;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLock.NativeMethodInfoPtr_AcquireWriterLock_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600216D RID: 8557 RVA: 0x000C2ED8 File Offset: 0x000C10D8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1296496, RefRangeEnd = 1296498, XrefRangeStart = 1296485, XrefRangeEnd = 1296496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AcquireWriterLock(int millisecondsTimeout, int initialLockCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref millisecondsTimeout;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref initialLockCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLock.NativeMethodInfoPtr_AcquireWriterLock_Private_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600216E RID: 8558 RVA: 0x000C2F40 File Offset: 0x000C1140
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1296524, RefRangeEnd = 1296530, XrefRangeStart = 1296498, XrefRangeEnd = 1296524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReleaseReaderLock()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLock.NativeMethodInfoPtr_ReleaseReaderLock_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600216F RID: 8559 RVA: 0x000C2F84 File Offset: 0x000C1184
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296530, XrefRangeEnd = 1296542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReleaseReaderLock(int currentCount, int releaseCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref currentCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref releaseCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLock.NativeMethodInfoPtr_ReleaseReaderLock_Private_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002170 RID: 8560 RVA: 0x000C2FEC File Offset: 0x000C11EC
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 1296552, RefRangeEnd = 1296566, XrefRangeStart = 1296542, XrefRangeEnd = 1296552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReleaseWriterLock()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLock.NativeMethodInfoPtr_ReleaseWriterLock_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002171 RID: 8561 RVA: 0x000C3030 File Offset: 0x000C1230
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296566, XrefRangeEnd = 1296568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReleaseWriterLock(int releaseCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref releaseCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLock.NativeMethodInfoPtr_ReleaseWriterLock_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002172 RID: 8562 RVA: 0x000C3084 File Offset: 0x000C1284
		[CallerCount(0)]
		public unsafe bool HasWriterLock()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterLock.NativeMethodInfoPtr_HasWriterLock_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002173 RID: 8563 RVA: 0x000C30D4 File Offset: 0x000C12D4
		// Note: this type is marked as 'beforefieldinit'.
		static ReaderWriterLock()
		{
			Il2CppClassPointerStore<ReaderWriterLock>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "ReaderWriterLock");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReaderWriterLock>.NativeClassPtr);
			ReaderWriterLock.NativeFieldInfoPtr_seq_num = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReaderWriterLock>.NativeClassPtr, "seq_num");
			ReaderWriterLock.NativeFieldInfoPtr_state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReaderWriterLock>.NativeClassPtr, "state");
			ReaderWriterLock.NativeFieldInfoPtr_readers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReaderWriterLock>.NativeClassPtr, "readers");
			ReaderWriterLock.NativeFieldInfoPtr_writer_lock_owner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReaderWriterLock>.NativeClassPtr, "writer_lock_owner");
			ReaderWriterLock.NativeFieldInfoPtr_writer_queue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReaderWriterLock>.NativeClassPtr, "writer_queue");
			ReaderWriterLock.NativeFieldInfoPtr_reader_locks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReaderWriterLock>.NativeClassPtr, "reader_locks");
			ReaderWriterLock.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLock>.NativeClassPtr, 100668314);
			ReaderWriterLock.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLock>.NativeClassPtr, 100668315);
			ReaderWriterLock.NativeMethodInfoPtr_get_IsReaderLockHeld_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLock>.NativeClassPtr, 100668316);
			ReaderWriterLock.NativeMethodInfoPtr_get_IsWriterLockHeld_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLock>.NativeClassPtr, 100668317);
			ReaderWriterLock.NativeMethodInfoPtr_AcquireReaderLock_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLock>.NativeClassPtr, 100668318);
			ReaderWriterLock.NativeMethodInfoPtr_AcquireReaderLock_Private_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLock>.NativeClassPtr, 100668319);
			ReaderWriterLock.NativeMethodInfoPtr_AcquireWriterLock_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLock>.NativeClassPtr, 100668320);
			ReaderWriterLock.NativeMethodInfoPtr_AcquireWriterLock_Private_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLock>.NativeClassPtr, 100668321);
			ReaderWriterLock.NativeMethodInfoPtr_ReleaseReaderLock_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLock>.NativeClassPtr, 100668322);
			ReaderWriterLock.NativeMethodInfoPtr_ReleaseReaderLock_Private_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLock>.NativeClassPtr, 100668323);
			ReaderWriterLock.NativeMethodInfoPtr_ReleaseWriterLock_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLock>.NativeClassPtr, 100668324);
			ReaderWriterLock.NativeMethodInfoPtr_ReleaseWriterLock_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLock>.NativeClassPtr, 100668325);
			ReaderWriterLock.NativeMethodInfoPtr_HasWriterLock_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterLock>.NativeClassPtr, 100668326);
		}

		// Token: 0x06002174 RID: 8564 RVA: 0x000474DC File Offset: 0x000456DC
		public ReaderWriterLock(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x06002175 RID: 8565 RVA: 0x000C3280 File Offset: 0x000C1480
		// (set) Token: 0x06002176 RID: 8566 RVA: 0x000C32A8 File Offset: 0x000C14A8
		public unsafe int seq_num
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLock.NativeFieldInfoPtr_seq_num);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLock.NativeFieldInfoPtr_seq_num)) = value;
			}
		}

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x06002177 RID: 8567 RVA: 0x000C32CC File Offset: 0x000C14CC
		// (set) Token: 0x06002178 RID: 8568 RVA: 0x000C32F4 File Offset: 0x000C14F4
		public unsafe int state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLock.NativeFieldInfoPtr_state);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLock.NativeFieldInfoPtr_state)) = value;
			}
		}

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x06002179 RID: 8569 RVA: 0x000C3318 File Offset: 0x000C1518
		// (set) Token: 0x0600217A RID: 8570 RVA: 0x000C3340 File Offset: 0x000C1540
		public unsafe int readers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLock.NativeFieldInfoPtr_readers);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLock.NativeFieldInfoPtr_readers)) = value;
			}
		}

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x0600217B RID: 8571 RVA: 0x000C3364 File Offset: 0x000C1564
		// (set) Token: 0x0600217C RID: 8572 RVA: 0x000C338C File Offset: 0x000C158C
		public unsafe int writer_lock_owner
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLock.NativeFieldInfoPtr_writer_lock_owner);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLock.NativeFieldInfoPtr_writer_lock_owner)) = value;
			}
		}

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x0600217D RID: 8573 RVA: 0x000C33B0 File Offset: 0x000C15B0
		// (set) Token: 0x0600217E RID: 8574 RVA: 0x000C33E4 File Offset: 0x000C15E4
		public unsafe LockQueue writer_queue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLock.NativeFieldInfoPtr_writer_queue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LockQueue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLock.NativeFieldInfoPtr_writer_queue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x0600217F RID: 8575 RVA: 0x000C340C File Offset: 0x000C160C
		// (set) Token: 0x06002180 RID: 8576 RVA: 0x000C3440 File Offset: 0x000C1640
		public unsafe Hashtable reader_locks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLock.NativeFieldInfoPtr_reader_locks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterLock.NativeFieldInfoPtr_reader_locks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001F91 RID: 8081
		private static readonly IntPtr NativeFieldInfoPtr_seq_num;

		// Token: 0x04001F92 RID: 8082
		private static readonly IntPtr NativeFieldInfoPtr_state;

		// Token: 0x04001F93 RID: 8083
		private static readonly IntPtr NativeFieldInfoPtr_readers;

		// Token: 0x04001F94 RID: 8084
		private static readonly IntPtr NativeFieldInfoPtr_writer_lock_owner;

		// Token: 0x04001F95 RID: 8085
		private static readonly IntPtr NativeFieldInfoPtr_writer_queue;

		// Token: 0x04001F96 RID: 8086
		private static readonly IntPtr NativeFieldInfoPtr_reader_locks;

		// Token: 0x04001F97 RID: 8087
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001F98 RID: 8088
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x04001F99 RID: 8089
		private static readonly IntPtr NativeMethodInfoPtr_get_IsReaderLockHeld_Public_get_Boolean_0;

		// Token: 0x04001F9A RID: 8090
		private static readonly IntPtr NativeMethodInfoPtr_get_IsWriterLockHeld_Public_get_Boolean_0;

		// Token: 0x04001F9B RID: 8091
		private static readonly IntPtr NativeMethodInfoPtr_AcquireReaderLock_Public_Void_Int32_0;

		// Token: 0x04001F9C RID: 8092
		private static readonly IntPtr NativeMethodInfoPtr_AcquireReaderLock_Private_Void_Int32_Int32_0;

		// Token: 0x04001F9D RID: 8093
		private static readonly IntPtr NativeMethodInfoPtr_AcquireWriterLock_Public_Void_Int32_0;

		// Token: 0x04001F9E RID: 8094
		private static readonly IntPtr NativeMethodInfoPtr_AcquireWriterLock_Private_Void_Int32_Int32_0;

		// Token: 0x04001F9F RID: 8095
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseReaderLock_Public_Void_0;

		// Token: 0x04001FA0 RID: 8096
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseReaderLock_Private_Void_Int32_Int32_0;

		// Token: 0x04001FA1 RID: 8097
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseWriterLock_Public_Void_0;

		// Token: 0x04001FA2 RID: 8098
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseWriterLock_Private_Void_Int32_0;

		// Token: 0x04001FA3 RID: 8099
		private static readonly IntPtr NativeMethodInfoPtr_HasWriterLock_Private_Boolean_0;
	}
}
