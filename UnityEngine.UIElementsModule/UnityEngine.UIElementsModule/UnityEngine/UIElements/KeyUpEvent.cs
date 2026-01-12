using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x020001F2 RID: 498
	public class KeyUpEvent : KeyboardEventBase<KeyUpEvent>
	{
		// Token: 0x06001A16 RID: 6678 RVA: 0x0007BFF0 File Offset: 0x0007A1F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 650254, XrefRangeEnd = 650257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KeyUpEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KeyUpEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyUpEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A17 RID: 6679 RVA: 0x0007C03B File Offset: 0x0007A23B
		// Note: this type is marked as 'beforefieldinit'.
		static KeyUpEvent()
		{
			Il2CppClassPointerStore<KeyUpEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "KeyUpEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KeyUpEvent>.NativeClassPtr);
			KeyUpEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyUpEvent>.NativeClassPtr, 100666298);
		}

		// Token: 0x06001A18 RID: 6680 RVA: 0x0007C074 File Offset: 0x0007A274
		public KeyUpEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040011F3 RID: 4595
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
