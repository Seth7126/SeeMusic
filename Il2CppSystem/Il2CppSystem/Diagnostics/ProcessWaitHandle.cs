using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMicrosoft.Win32.SafeHandles;
using Il2CppSystem.Threading;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x02000125 RID: 293
	public class ProcessWaitHandle : WaitHandle
	{
		// Token: 0x06001165 RID: 4453 RVA: 0x0005A788 File Offset: 0x00058988
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 583426, RefRangeEnd = 583430, XrefRangeStart = 583414, XrefRangeEnd = 583426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProcessWaitHandle(SafeProcessHandle processHandle)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProcessWaitHandle>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(processHandle);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessWaitHandle.NativeMethodInfoPtr__ctor_Internal_Void_SafeProcessHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001166 RID: 4454 RVA: 0x0005A7EA File Offset: 0x000589EA
		// Note: this type is marked as 'beforefieldinit'.
		static ProcessWaitHandle()
		{
			Il2CppClassPointerStore<ProcessWaitHandle>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "ProcessWaitHandle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProcessWaitHandle>.NativeClassPtr);
			ProcessWaitHandle.NativeMethodInfoPtr__ctor_Internal_Void_SafeProcessHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessWaitHandle>.NativeClassPtr, 100665522);
		}

		// Token: 0x06001167 RID: 4455 RVA: 0x0005A823 File Offset: 0x00058A23
		public ProcessWaitHandle(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000DA9 RID: 3497
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_SafeProcessHandle_0;
	}
}
