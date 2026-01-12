using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x020001C7 RID: 455
	public class MouseCaptureEvent : MouseCaptureEventBase<MouseCaptureEvent>
	{
		// Token: 0x06001883 RID: 6275 RVA: 0x00073E04 File Offset: 0x00072004
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 648844, XrefRangeEnd = 648847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MouseCaptureEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MouseCaptureEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MouseCaptureEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001884 RID: 6276 RVA: 0x00073E4F File Offset: 0x0007204F
		// Note: this type is marked as 'beforefieldinit'.
		static MouseCaptureEvent()
		{
			Il2CppClassPointerStore<MouseCaptureEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "MouseCaptureEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MouseCaptureEvent>.NativeClassPtr);
			MouseCaptureEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseCaptureEvent>.NativeClassPtr, 100666070);
		}

		// Token: 0x06001885 RID: 6277 RVA: 0x00073E88 File Offset: 0x00072088
		public MouseCaptureEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040010B7 RID: 4279
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
