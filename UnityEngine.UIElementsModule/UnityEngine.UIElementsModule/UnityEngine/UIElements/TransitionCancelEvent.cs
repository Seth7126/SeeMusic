using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x02000234 RID: 564
	public sealed class TransitionCancelEvent : TransitionEventBase<TransitionCancelEvent>
	{
		// Token: 0x06001C84 RID: 7300 RVA: 0x00087630 File Offset: 0x00085830
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652262, XrefRangeEnd = 652265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TransitionCancelEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TransitionCancelEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransitionCancelEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C85 RID: 7301 RVA: 0x0008767B File Offset: 0x0008587B
		// Note: this type is marked as 'beforefieldinit'.
		static TransitionCancelEvent()
		{
			Il2CppClassPointerStore<TransitionCancelEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "TransitionCancelEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TransitionCancelEvent>.NativeClassPtr);
			TransitionCancelEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransitionCancelEvent>.NativeClassPtr, 100666639);
		}

		// Token: 0x06001C86 RID: 7302 RVA: 0x000876B4 File Offset: 0x000858B4
		public TransitionCancelEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040013A4 RID: 5028
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
