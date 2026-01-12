using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x020001FD RID: 509
	public class ContextClickEvent : MouseEventBase<ContextClickEvent>
	{
		// Token: 0x06001AA4 RID: 6820 RVA: 0x0007EE40 File Offset: 0x0007D040
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 650758, XrefRangeEnd = 650761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ContextClickEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ContextClickEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextClickEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AA5 RID: 6821 RVA: 0x0007EE8B File Offset: 0x0007D08B
		// Note: this type is marked as 'beforefieldinit'.
		static ContextClickEvent()
		{
			Il2CppClassPointerStore<ContextClickEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "ContextClickEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ContextClickEvent>.NativeClassPtr);
			ContextClickEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextClickEvent>.NativeClassPtr, 100666390);
		}

		// Token: 0x06001AA6 RID: 6822 RVA: 0x0007EEC4 File Offset: 0x0007D0C4
		public ContextClickEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001260 RID: 4704
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
