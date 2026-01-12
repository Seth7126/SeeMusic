using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x02000231 RID: 561
	public sealed class TransitionRunEvent : TransitionEventBase<TransitionRunEvent>
	{
		// Token: 0x06001C7B RID: 7291 RVA: 0x00087480 File Offset: 0x00085680
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652253, XrefRangeEnd = 652256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TransitionRunEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TransitionRunEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransitionRunEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C7C RID: 7292 RVA: 0x000874CB File Offset: 0x000856CB
		// Note: this type is marked as 'beforefieldinit'.
		static TransitionRunEvent()
		{
			Il2CppClassPointerStore<TransitionRunEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "TransitionRunEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TransitionRunEvent>.NativeClassPtr);
			TransitionRunEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransitionRunEvent>.NativeClassPtr, 100666636);
		}

		// Token: 0x06001C7D RID: 7293 RVA: 0x00087504 File Offset: 0x00085704
		public TransitionRunEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040013A1 RID: 5025
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
