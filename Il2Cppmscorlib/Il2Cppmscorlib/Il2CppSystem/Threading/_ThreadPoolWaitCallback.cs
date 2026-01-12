using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x020002A0 RID: 672
	public static class _ThreadPoolWaitCallback : Object
	{
		// Token: 0x060020D8 RID: 8408 RVA: 0x000BF8E0 File Offset: 0x000BDAE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295723, XrefRangeEnd = 1295771, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool PerformWaitCallback()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(_ThreadPoolWaitCallback.NativeMethodInfoPtr_PerformWaitCallback_Internal_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060020D9 RID: 8409 RVA: 0x000BF921 File Offset: 0x000BDB21
		// Note: this type is marked as 'beforefieldinit'.
		static _ThreadPoolWaitCallback()
		{
			Il2CppClassPointerStore<_ThreadPoolWaitCallback>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "_ThreadPoolWaitCallback");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<_ThreadPoolWaitCallback>.NativeClassPtr);
			_ThreadPoolWaitCallback.NativeMethodInfoPtr_PerformWaitCallback_Internal_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_ThreadPoolWaitCallback>.NativeClassPtr, 100668229);
		}

		// Token: 0x060020DA RID: 8410 RVA: 0x0000215C File Offset: 0x0000035C
		public _ThreadPoolWaitCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001F28 RID: 7976
		private static readonly IntPtr NativeMethodInfoPtr_PerformWaitCallback_Internal_Static_Boolean_0;
	}
}
