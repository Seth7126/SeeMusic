using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x020001C3 RID: 451
	public class PointerCaptureOutEvent : PointerCaptureEventBase<PointerCaptureOutEvent>
	{
		// Token: 0x06001875 RID: 6261 RVA: 0x00073B1C File Offset: 0x00071D1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 648832, XrefRangeEnd = 648835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PointerCaptureOutEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PointerCaptureOutEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerCaptureOutEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001876 RID: 6262 RVA: 0x00073B67 File Offset: 0x00071D67
		// Note: this type is marked as 'beforefieldinit'.
		static PointerCaptureOutEvent()
		{
			Il2CppClassPointerStore<PointerCaptureOutEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "PointerCaptureOutEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PointerCaptureOutEvent>.NativeClassPtr);
			PointerCaptureOutEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerCaptureOutEvent>.NativeClassPtr, 100666065);
		}

		// Token: 0x06001877 RID: 6263 RVA: 0x00073BA0 File Offset: 0x00071DA0
		public PointerCaptureOutEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040010B2 RID: 4274
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
