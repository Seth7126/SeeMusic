using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x020001C6 RID: 454
	public class MouseCaptureOutEvent : MouseCaptureEventBase<MouseCaptureOutEvent>
	{
		// Token: 0x06001880 RID: 6272 RVA: 0x00073D74 File Offset: 0x00071F74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 648841, XrefRangeEnd = 648844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MouseCaptureOutEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MouseCaptureOutEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MouseCaptureOutEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001881 RID: 6273 RVA: 0x00073DBF File Offset: 0x00071FBF
		// Note: this type is marked as 'beforefieldinit'.
		static MouseCaptureOutEvent()
		{
			Il2CppClassPointerStore<MouseCaptureOutEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "MouseCaptureOutEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MouseCaptureOutEvent>.NativeClassPtr);
			MouseCaptureOutEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseCaptureOutEvent>.NativeClassPtr, 100666069);
		}

		// Token: 0x06001882 RID: 6274 RVA: 0x00073DF8 File Offset: 0x00071FF8
		public MouseCaptureOutEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040010B6 RID: 4278
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
