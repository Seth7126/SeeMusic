using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x02000233 RID: 563
	public sealed class TransitionEndEvent : TransitionEventBase<TransitionEndEvent>
	{
		// Token: 0x06001C81 RID: 7297 RVA: 0x000875A0 File Offset: 0x000857A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652259, XrefRangeEnd = 652262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TransitionEndEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TransitionEndEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransitionEndEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C82 RID: 7298 RVA: 0x000875EB File Offset: 0x000857EB
		// Note: this type is marked as 'beforefieldinit'.
		static TransitionEndEvent()
		{
			Il2CppClassPointerStore<TransitionEndEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "TransitionEndEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TransitionEndEvent>.NativeClassPtr);
			TransitionEndEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransitionEndEvent>.NativeClassPtr, 100666638);
		}

		// Token: 0x06001C83 RID: 7299 RVA: 0x00087624 File Offset: 0x00085824
		public TransitionEndEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040013A3 RID: 5027
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
