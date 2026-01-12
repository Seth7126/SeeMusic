using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x02000215 RID: 533
	public class DetachFromPanelEvent : PanelChangedEventBase<DetachFromPanelEvent>
	{
		// Token: 0x06001B27 RID: 6951 RVA: 0x00081304 File Offset: 0x0007F504
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 651117, XrefRangeEnd = 651120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DetachFromPanelEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DetachFromPanelEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DetachFromPanelEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B28 RID: 6952 RVA: 0x0008134F File Offset: 0x0007F54F
		// Note: this type is marked as 'beforefieldinit'.
		static DetachFromPanelEvent()
		{
			Il2CppClassPointerStore<DetachFromPanelEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "DetachFromPanelEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DetachFromPanelEvent>.NativeClassPtr);
			DetachFromPanelEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DetachFromPanelEvent>.NativeClassPtr, 100666456);
		}

		// Token: 0x06001B29 RID: 6953 RVA: 0x00081388 File Offset: 0x0007F588
		public DetachFromPanelEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040012B7 RID: 4791
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
