using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x0200011D RID: 285
	public class ProcessInfo : Object
	{
		// Token: 0x060010A7 RID: 4263 RVA: 0x00056644 File Offset: 0x00054844
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProcessInfo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProcessInfo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProcessInfo.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010A8 RID: 4264 RVA: 0x0005668F File Offset: 0x0005488F
		// Note: this type is marked as 'beforefieldinit'.
		static ProcessInfo()
		{
			Il2CppClassPointerStore<ProcessInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "ProcessInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProcessInfo>.NativeClassPtr);
			ProcessInfo.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProcessInfo>.NativeClassPtr, 100665405);
		}

		// Token: 0x060010A9 RID: 4265 RVA: 0x0000257C File Offset: 0x0000077C
		public ProcessInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000D17 RID: 3351
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
