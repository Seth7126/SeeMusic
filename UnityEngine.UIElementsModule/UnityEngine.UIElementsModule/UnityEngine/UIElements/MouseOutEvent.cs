using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x02000204 RID: 516
	public class MouseOutEvent : MouseEventBase<MouseOutEvent>
	{
		// Token: 0x06001ACD RID: 6861 RVA: 0x0007F9A4 File Offset: 0x0007DBA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 650865, XrefRangeEnd = 650868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MouseOutEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MouseOutEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MouseOutEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001ACE RID: 6862 RVA: 0x0007F9EF File Offset: 0x0007DBEF
		// Note: this type is marked as 'beforefieldinit'.
		static MouseOutEvent()
		{
			Il2CppClassPointerStore<MouseOutEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "MouseOutEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MouseOutEvent>.NativeClassPtr);
			MouseOutEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseOutEvent>.NativeClassPtr, 100666414);
		}

		// Token: 0x06001ACF RID: 6863 RVA: 0x0007FA28 File Offset: 0x0007DC28
		public MouseOutEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001279 RID: 4729
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
