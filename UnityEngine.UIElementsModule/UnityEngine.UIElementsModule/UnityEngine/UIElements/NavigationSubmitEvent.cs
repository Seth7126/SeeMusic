using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x02000212 RID: 530
	public class NavigationSubmitEvent : NavigationEventBase<NavigationSubmitEvent>
	{
		// Token: 0x06001B13 RID: 6931 RVA: 0x00080D40 File Offset: 0x0007EF40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 651100, XrefRangeEnd = 651103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NavigationSubmitEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NavigationSubmitEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NavigationSubmitEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B14 RID: 6932 RVA: 0x00080D8B File Offset: 0x0007EF8B
		// Note: this type is marked as 'beforefieldinit'.
		static NavigationSubmitEvent()
		{
			Il2CppClassPointerStore<NavigationSubmitEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "NavigationSubmitEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NavigationSubmitEvent>.NativeClassPtr);
			NavigationSubmitEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NavigationSubmitEvent>.NativeClassPtr, 100666446);
		}

		// Token: 0x06001B15 RID: 6933 RVA: 0x00080DC4 File Offset: 0x0007EFC4
		public NavigationSubmitEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040012AB RID: 4779
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
