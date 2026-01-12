using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x020002A9 RID: 681
	public class LockQueue : Object
	{
		// Token: 0x06002151 RID: 8529 RVA: 0x000C2630 File Offset: 0x000C0830
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LockQueue(ReaderWriterLock rwlock)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LockQueue>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rwlock);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LockQueue.NativeMethodInfoPtr__ctor_Public_Void_ReaderWriterLock_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002152 RID: 8530 RVA: 0x000C2694 File Offset: 0x000C0894
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1296353, RefRangeEnd = 1296354, XrefRangeStart = 1296345, XrefRangeEnd = 1296353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Wait(int timeout)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref timeout;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LockQueue.NativeMethodInfoPtr_Wait_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x06002153 RID: 8531 RVA: 0x000C26F8 File Offset: 0x000C08F8
		public unsafe bool IsEmpty
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1296358, RefRangeEnd = 1296364, XrefRangeStart = 1296354, XrefRangeEnd = 1296358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LockQueue.NativeMethodInfoPtr_get_IsEmpty_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002154 RID: 8532 RVA: 0x000C2748 File Offset: 0x000C0948
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1296370, RefRangeEnd = 1296374, XrefRangeStart = 1296364, XrefRangeEnd = 1296370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pulse()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LockQueue.NativeMethodInfoPtr_Pulse_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002155 RID: 8533 RVA: 0x000C278C File Offset: 0x000C098C
		// Note: this type is marked as 'beforefieldinit'.
		static LockQueue()
		{
			Il2CppClassPointerStore<LockQueue>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "LockQueue");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LockQueue>.NativeClassPtr);
			LockQueue.NativeFieldInfoPtr_rwlock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LockQueue>.NativeClassPtr, "rwlock");
			LockQueue.NativeFieldInfoPtr_lockCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LockQueue>.NativeClassPtr, "lockCount");
			LockQueue.NativeMethodInfoPtr__ctor_Public_Void_ReaderWriterLock_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LockQueue>.NativeClassPtr, 100668303);
			LockQueue.NativeMethodInfoPtr_Wait_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LockQueue>.NativeClassPtr, 100668304);
			LockQueue.NativeMethodInfoPtr_get_IsEmpty_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LockQueue>.NativeClassPtr, 100668305);
			LockQueue.NativeMethodInfoPtr_Pulse_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LockQueue>.NativeClassPtr, 100668306);
		}

		// Token: 0x06002156 RID: 8534 RVA: 0x0000215C File Offset: 0x0000035C
		public LockQueue(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x06002157 RID: 8535 RVA: 0x000C2834 File Offset: 0x000C0A34
		// (set) Token: 0x06002158 RID: 8536 RVA: 0x000C2868 File Offset: 0x000C0A68
		public unsafe ReaderWriterLock rwlock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LockQueue.NativeFieldInfoPtr_rwlock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReaderWriterLock>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LockQueue.NativeFieldInfoPtr_rwlock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x06002159 RID: 8537 RVA: 0x000C2890 File Offset: 0x000C0A90
		// (set) Token: 0x0600215A RID: 8538 RVA: 0x000C28B8 File Offset: 0x000C0AB8
		public unsafe int lockCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LockQueue.NativeFieldInfoPtr_lockCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LockQueue.NativeFieldInfoPtr_lockCount)) = value;
			}
		}

		// Token: 0x04001F84 RID: 8068
		private static readonly IntPtr NativeFieldInfoPtr_rwlock;

		// Token: 0x04001F85 RID: 8069
		private static readonly IntPtr NativeFieldInfoPtr_lockCount;

		// Token: 0x04001F86 RID: 8070
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ReaderWriterLock_0;

		// Token: 0x04001F87 RID: 8071
		private static readonly IntPtr NativeMethodInfoPtr_Wait_Public_Boolean_Int32_0;

		// Token: 0x04001F88 RID: 8072
		private static readonly IntPtr NativeMethodInfoPtr_get_IsEmpty_Public_get_Boolean_0;

		// Token: 0x04001F89 RID: 8073
		private static readonly IntPtr NativeMethodInfoPtr_Pulse_Public_Void_0;
	}
}
