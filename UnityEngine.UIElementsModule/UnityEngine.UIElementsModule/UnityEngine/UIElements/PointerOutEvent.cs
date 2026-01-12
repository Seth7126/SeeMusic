using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x02000229 RID: 553
	public sealed class PointerOutEvent : PointerEventBase<PointerOutEvent>
	{
		// Token: 0x06001C31 RID: 7217 RVA: 0x00086284 File Offset: 0x00084484
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652066, XrefRangeEnd = 652069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PointerOutEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PointerOutEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerOutEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C32 RID: 7218 RVA: 0x000862CF File Offset: 0x000844CF
		// Note: this type is marked as 'beforefieldinit'.
		static PointerOutEvent()
		{
			Il2CppClassPointerStore<PointerOutEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "PointerOutEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PointerOutEvent>.NativeClassPtr);
			PointerOutEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerOutEvent>.NativeClassPtr, 100666607);
		}

		// Token: 0x06001C33 RID: 7219 RVA: 0x00086308 File Offset: 0x00084508
		public PointerOutEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001375 RID: 4981
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
