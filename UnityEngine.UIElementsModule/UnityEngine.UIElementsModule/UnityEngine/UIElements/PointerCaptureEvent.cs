using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x020001C4 RID: 452
	public class PointerCaptureEvent : PointerCaptureEventBase<PointerCaptureEvent>
	{
		// Token: 0x06001878 RID: 6264 RVA: 0x00073BAC File Offset: 0x00071DAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 648835, XrefRangeEnd = 648838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PointerCaptureEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PointerCaptureEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerCaptureEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001879 RID: 6265 RVA: 0x00073BF7 File Offset: 0x00071DF7
		// Note: this type is marked as 'beforefieldinit'.
		static PointerCaptureEvent()
		{
			Il2CppClassPointerStore<PointerCaptureEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "PointerCaptureEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PointerCaptureEvent>.NativeClassPtr);
			PointerCaptureEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerCaptureEvent>.NativeClassPtr, 100666066);
		}

		// Token: 0x0600187A RID: 6266 RVA: 0x00073C30 File Offset: 0x00071E30
		public PointerCaptureEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040010B3 RID: 4275
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
