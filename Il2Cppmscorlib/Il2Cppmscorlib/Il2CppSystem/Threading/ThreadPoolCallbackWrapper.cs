using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Internal.Runtime.Augments;

namespace Il2CppSystem.Threading
{
	// Token: 0x02000271 RID: 625
	public sealed class ThreadPoolCallbackWrapper : ValueType
	{
		// Token: 0x06001E4D RID: 7757 RVA: 0x000B3B00 File Offset: 0x000B1D00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1290309, XrefRangeEnd = 1290314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ThreadPoolCallbackWrapper Enter()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolCallbackWrapper.NativeMethodInfoPtr_Enter_Public_Static_ThreadPoolCallbackWrapper_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ThreadPoolCallbackWrapper(intPtr);
		}

		// Token: 0x06001E4E RID: 7758 RVA: 0x000B3B3C File Offset: 0x000B1D3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1290314, XrefRangeEnd = 1290315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Exit(bool resetThread = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref resetThread;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolCallbackWrapper.NativeMethodInfoPtr_Exit_Public_Void_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001E4F RID: 7759 RVA: 0x000B3B98 File Offset: 0x000B1D98
		// Note: this type is marked as 'beforefieldinit'.
		static ThreadPoolCallbackWrapper()
		{
			Il2CppClassPointerStore<ThreadPoolCallbackWrapper>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "ThreadPoolCallbackWrapper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ThreadPoolCallbackWrapper>.NativeClassPtr);
			ThreadPoolCallbackWrapper.NativeFieldInfoPtr__currentThread = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadPoolCallbackWrapper>.NativeClassPtr, "_currentThread");
			ThreadPoolCallbackWrapper.NativeMethodInfoPtr_Enter_Public_Static_ThreadPoolCallbackWrapper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolCallbackWrapper>.NativeClassPtr, 100667929);
			ThreadPoolCallbackWrapper.NativeMethodInfoPtr_Exit_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolCallbackWrapper>.NativeClassPtr, 100667930);
		}

		// Token: 0x06001E50 RID: 7760 RVA: 0x00007B0B File Offset: 0x00005D0B
		public ThreadPoolCallbackWrapper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001E51 RID: 7761 RVA: 0x000B3C04 File Offset: 0x000B1E04
		public ThreadPoolCallbackWrapper()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ThreadPoolCallbackWrapper>.NativeClassPtr))
		{
		}

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x06001E52 RID: 7762 RVA: 0x000B3C18 File Offset: 0x000B1E18
		// (set) Token: 0x06001E53 RID: 7763 RVA: 0x000B3C4C File Offset: 0x000B1E4C
		public unsafe RuntimeThread _currentThread
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPoolCallbackWrapper.NativeFieldInfoPtr__currentThread);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RuntimeThread>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPoolCallbackWrapper.NativeFieldInfoPtr__currentThread), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001D6D RID: 7533
		private static readonly IntPtr NativeFieldInfoPtr__currentThread;

		// Token: 0x04001D6E RID: 7534
		private static readonly IntPtr NativeMethodInfoPtr_Enter_Public_Static_ThreadPoolCallbackWrapper_0;

		// Token: 0x04001D6F RID: 7535
		private static readonly IntPtr NativeMethodInfoPtr_Exit_Public_Void_Boolean_0;
	}
}
