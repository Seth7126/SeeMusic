using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x02000214 RID: 532
	public class AttachToPanelEvent : PanelChangedEventBase<AttachToPanelEvent>
	{
		// Token: 0x06001B24 RID: 6948 RVA: 0x00081274 File Offset: 0x0007F474
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 651114, XrefRangeEnd = 651117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AttachToPanelEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AttachToPanelEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AttachToPanelEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B25 RID: 6949 RVA: 0x000812BF File Offset: 0x0007F4BF
		// Note: this type is marked as 'beforefieldinit'.
		static AttachToPanelEvent()
		{
			Il2CppClassPointerStore<AttachToPanelEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "AttachToPanelEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AttachToPanelEvent>.NativeClassPtr);
			AttachToPanelEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttachToPanelEvent>.NativeClassPtr, 100666455);
		}

		// Token: 0x06001B26 RID: 6950 RVA: 0x000812F8 File Offset: 0x0007F4F8
		public AttachToPanelEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040012B6 RID: 4790
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
