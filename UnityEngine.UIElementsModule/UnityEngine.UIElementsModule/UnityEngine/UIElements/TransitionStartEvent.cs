using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x02000232 RID: 562
	public sealed class TransitionStartEvent : TransitionEventBase<TransitionStartEvent>
	{
		// Token: 0x06001C7E RID: 7294 RVA: 0x00087510 File Offset: 0x00085710
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652256, XrefRangeEnd = 652259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TransitionStartEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TransitionStartEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransitionStartEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C7F RID: 7295 RVA: 0x0008755B File Offset: 0x0008575B
		// Note: this type is marked as 'beforefieldinit'.
		static TransitionStartEvent()
		{
			Il2CppClassPointerStore<TransitionStartEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "TransitionStartEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TransitionStartEvent>.NativeClassPtr);
			TransitionStartEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransitionStartEvent>.NativeClassPtr, 100666637);
		}

		// Token: 0x06001C80 RID: 7296 RVA: 0x00087594 File Offset: 0x00085794
		public TransitionStartEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040013A2 RID: 5026
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
