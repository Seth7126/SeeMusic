using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x02000203 RID: 515
	public class MouseOverEvent : MouseEventBase<MouseOverEvent>
	{
		// Token: 0x06001ACA RID: 6858 RVA: 0x0007F914 File Offset: 0x0007DB14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 650862, XrefRangeEnd = 650865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MouseOverEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MouseOverEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MouseOverEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001ACB RID: 6859 RVA: 0x0007F95F File Offset: 0x0007DB5F
		// Note: this type is marked as 'beforefieldinit'.
		static MouseOverEvent()
		{
			Il2CppClassPointerStore<MouseOverEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "MouseOverEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MouseOverEvent>.NativeClassPtr);
			MouseOverEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseOverEvent>.NativeClassPtr, 100666413);
		}

		// Token: 0x06001ACC RID: 6860 RVA: 0x0007F998 File Offset: 0x0007DB98
		public MouseOverEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001278 RID: 4728
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
