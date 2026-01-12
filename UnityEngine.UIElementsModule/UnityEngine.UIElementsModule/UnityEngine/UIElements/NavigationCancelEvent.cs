using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x02000211 RID: 529
	public class NavigationCancelEvent : NavigationEventBase<NavigationCancelEvent>
	{
		// Token: 0x06001B10 RID: 6928 RVA: 0x00080CB0 File Offset: 0x0007EEB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 651097, XrefRangeEnd = 651100, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NavigationCancelEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NavigationCancelEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NavigationCancelEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B11 RID: 6929 RVA: 0x00080CFB File Offset: 0x0007EEFB
		// Note: this type is marked as 'beforefieldinit'.
		static NavigationCancelEvent()
		{
			Il2CppClassPointerStore<NavigationCancelEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "NavigationCancelEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NavigationCancelEvent>.NativeClassPtr);
			NavigationCancelEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NavigationCancelEvent>.NativeClassPtr, 100666445);
		}

		// Token: 0x06001B12 RID: 6930 RVA: 0x00080D34 File Offset: 0x0007EF34
		public NavigationCancelEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040012AA RID: 4778
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
