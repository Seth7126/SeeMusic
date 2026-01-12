using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000249 RID: 585
	public static class RuntimeEventDispatcher : Object
	{
		// Token: 0x06001D89 RID: 7561 RVA: 0x0008B6F0 File Offset: 0x000898F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 652806, RefRangeEnd = 652807, XrefRangeStart = 652758, XrefRangeEnd = 652806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static EventDispatcher Create()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeEventDispatcher.NativeMethodInfoPtr_Create_Public_Static_EventDispatcher_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<EventDispatcher>(intPtr3) : null;
		}

		// Token: 0x06001D8A RID: 7562 RVA: 0x0008B737 File Offset: 0x00089937
		// Note: this type is marked as 'beforefieldinit'.
		static RuntimeEventDispatcher()
		{
			Il2CppClassPointerStore<RuntimeEventDispatcher>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "RuntimeEventDispatcher");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RuntimeEventDispatcher>.NativeClassPtr);
			RuntimeEventDispatcher.NativeMethodInfoPtr_Create_Public_Static_EventDispatcher_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeEventDispatcher>.NativeClassPtr, 100666740);
		}

		// Token: 0x06001D8B RID: 7563 RVA: 0x000022B4 File Offset: 0x000004B4
		public RuntimeEventDispatcher(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001449 RID: 5193
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_EventDispatcher_0;
	}
}
