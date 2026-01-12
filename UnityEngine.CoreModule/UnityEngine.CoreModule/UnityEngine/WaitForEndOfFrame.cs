using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x020005C1 RID: 1473
	public sealed class WaitForEndOfFrame : YieldInstruction
	{
		// Token: 0x06001E92 RID: 7826 RVA: 0x00063104 File Offset: 0x00061304
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WaitForEndOfFrame()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WaitForEndOfFrame>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaitForEndOfFrame.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E93 RID: 7827 RVA: 0x0006314F File Offset: 0x0006134F
		// Note: this type is marked as 'beforefieldinit'.
		static WaitForEndOfFrame()
		{
			Il2CppClassPointerStore<WaitForEndOfFrame>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "WaitForEndOfFrame");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WaitForEndOfFrame>.NativeClassPtr);
			WaitForEndOfFrame.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaitForEndOfFrame>.NativeClassPtr, 100665571);
		}

		// Token: 0x06001E94 RID: 7828 RVA: 0x0005892F File Offset: 0x00056B2F
		public WaitForEndOfFrame(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400132F RID: 4911
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
