using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.Win32.SafeHandles;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Diagnostics;
using Il2CppSystem.Threading;

namespace Il2CppSystem.Net.Sockets
{
	// Token: 0x02000265 RID: 613
	public sealed class SafeSocketHandle : SafeHandleMinusOneIsInvalid
	{
		// Token: 0x060024EB RID: 9451 RVA: 0x000B8B48 File Offset: 0x000B6D48
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 605015, RefRangeEnd = 605017, XrefRangeStart = 605003, XrefRangeEnd = 605015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SafeSocketHandle(IntPtr preexistingHandle, bool ownsHandle)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SafeSocketHandle>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref preexistingHandle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ownsHandle;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeSocketHandle.NativeMethodInfoPtr__ctor_Public_Void_IntPtr_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024EC RID: 9452 RVA: 0x000B8BB8 File Offset: 0x000B6DB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 605017, XrefRangeEnd = 605090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool ReleaseHandle()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeSocketHandle.NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060024ED RID: 9453 RVA: 0x000B8C08 File Offset: 0x000B6E08
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 605105, RefRangeEnd = 605112, XrefRangeStart = 605090, XrefRangeEnd = 605105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterForBlockingSyscall()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeSocketHandle.NativeMethodInfoPtr_RegisterForBlockingSyscall_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024EE RID: 9454 RVA: 0x000B8C4C File Offset: 0x000B6E4C
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 605132, RefRangeEnd = 605146, XrefRangeStart = 605112, XrefRangeEnd = 605132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnRegisterForBlockingSyscall()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeSocketHandle.NativeMethodInfoPtr_UnRegisterForBlockingSyscall_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024EF RID: 9455 RVA: 0x000B8C90 File Offset: 0x000B6E90
		// Note: this type is marked as 'beforefieldinit'.
		static SafeSocketHandle()
		{
			Il2CppClassPointerStore<SafeSocketHandle>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Sockets", "SafeSocketHandle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SafeSocketHandle>.NativeClassPtr);
			SafeSocketHandle.NativeFieldInfoPtr_blocking_threads = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SafeSocketHandle>.NativeClassPtr, "blocking_threads");
			SafeSocketHandle.NativeFieldInfoPtr_threads_stacktraces = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SafeSocketHandle>.NativeClassPtr, "threads_stacktraces");
			SafeSocketHandle.NativeFieldInfoPtr_in_cleanup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SafeSocketHandle>.NativeClassPtr, "in_cleanup");
			SafeSocketHandle.NativeFieldInfoPtr_THROW_ON_ABORT_RETRIES = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SafeSocketHandle>.NativeClassPtr, "THROW_ON_ABORT_RETRIES");
			SafeSocketHandle.NativeMethodInfoPtr__ctor_Public_Void_IntPtr_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeSocketHandle>.NativeClassPtr, 100667695);
			SafeSocketHandle.NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeSocketHandle>.NativeClassPtr, 100667696);
			SafeSocketHandle.NativeMethodInfoPtr_RegisterForBlockingSyscall_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeSocketHandle>.NativeClassPtr, 100667697);
			SafeSocketHandle.NativeMethodInfoPtr_UnRegisterForBlockingSyscall_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeSocketHandle>.NativeClassPtr, 100667698);
		}

		// Token: 0x060024F0 RID: 9456 RVA: 0x000B8D60 File Offset: 0x000B6F60
		public SafeSocketHandle(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000BA1 RID: 2977
		// (get) Token: 0x060024F1 RID: 9457 RVA: 0x000B8D6C File Offset: 0x000B6F6C
		// (set) Token: 0x060024F2 RID: 9458 RVA: 0x000B8DA0 File Offset: 0x000B6FA0
		public unsafe List<Thread> blocking_threads
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SafeSocketHandle.NativeFieldInfoPtr_blocking_threads);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Thread>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SafeSocketHandle.NativeFieldInfoPtr_blocking_threads), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BA2 RID: 2978
		// (get) Token: 0x060024F3 RID: 9459 RVA: 0x000B8DC8 File Offset: 0x000B6FC8
		// (set) Token: 0x060024F4 RID: 9460 RVA: 0x000B8DFC File Offset: 0x000B6FFC
		public unsafe Dictionary<Thread, StackTrace> threads_stacktraces
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SafeSocketHandle.NativeFieldInfoPtr_threads_stacktraces);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Thread, StackTrace>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SafeSocketHandle.NativeFieldInfoPtr_threads_stacktraces), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BA3 RID: 2979
		// (get) Token: 0x060024F5 RID: 9461 RVA: 0x000B8E24 File Offset: 0x000B7024
		// (set) Token: 0x060024F6 RID: 9462 RVA: 0x000B8E4C File Offset: 0x000B704C
		public unsafe bool in_cleanup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SafeSocketHandle.NativeFieldInfoPtr_in_cleanup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SafeSocketHandle.NativeFieldInfoPtr_in_cleanup)) = value;
			}
		}

		// Token: 0x17000BA4 RID: 2980
		// (get) Token: 0x060024F7 RID: 9463 RVA: 0x000B8E70 File Offset: 0x000B7070
		// (set) Token: 0x060024F8 RID: 9464 RVA: 0x000B8E8E File Offset: 0x000B708E
		public unsafe static bool THROW_ON_ABORT_RETRIES
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(SafeSocketHandle.NativeFieldInfoPtr_THROW_ON_ABORT_RETRIES, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SafeSocketHandle.NativeFieldInfoPtr_THROW_ON_ABORT_RETRIES, (void*)(&value));
			}
		}

		// Token: 0x04001D9A RID: 7578
		private static readonly IntPtr NativeFieldInfoPtr_blocking_threads;

		// Token: 0x04001D9B RID: 7579
		private static readonly IntPtr NativeFieldInfoPtr_threads_stacktraces;

		// Token: 0x04001D9C RID: 7580
		private static readonly IntPtr NativeFieldInfoPtr_in_cleanup;

		// Token: 0x04001D9D RID: 7581
		private static readonly IntPtr NativeFieldInfoPtr_THROW_ON_ABORT_RETRIES;

		// Token: 0x04001D9E RID: 7582
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IntPtr_Boolean_0;

		// Token: 0x04001D9F RID: 7583
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0;

		// Token: 0x04001DA0 RID: 7584
		private static readonly IntPtr NativeMethodInfoPtr_RegisterForBlockingSyscall_Public_Void_0;

		// Token: 0x04001DA1 RID: 7585
		private static readonly IntPtr NativeMethodInfoPtr_UnRegisterForBlockingSyscall_Public_Void_0;
	}
}
