using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x020001F1 RID: 497
	public class KeyDownEvent : KeyboardEventBase<KeyDownEvent>
	{
		// Token: 0x06001A12 RID: 6674 RVA: 0x0007BEE4 File Offset: 0x0007A0E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 650250, RefRangeEnd = 650251, XrefRangeStart = 650246, XrefRangeEnd = 650250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetEquivalentImguiEvent(Event outImguiEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(outImguiEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyDownEvent.NativeMethodInfoPtr_GetEquivalentImguiEvent_Internal_Void_Event_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001A13 RID: 6675 RVA: 0x0007BF40 File Offset: 0x0007A140
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 650251, XrefRangeEnd = 650254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KeyDownEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KeyDownEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyDownEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A14 RID: 6676 RVA: 0x0007BF8C File Offset: 0x0007A18C
		// Note: this type is marked as 'beforefieldinit'.
		static KeyDownEvent()
		{
			Il2CppClassPointerStore<KeyDownEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "KeyDownEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KeyDownEvent>.NativeClassPtr);
			KeyDownEvent.NativeMethodInfoPtr_GetEquivalentImguiEvent_Internal_Void_Event_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyDownEvent>.NativeClassPtr, 100666296);
			KeyDownEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyDownEvent>.NativeClassPtr, 100666297);
		}

		// Token: 0x06001A15 RID: 6677 RVA: 0x0007BFE4 File Offset: 0x0007A1E4
		public KeyDownEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040011F1 RID: 4593
		private static readonly IntPtr NativeMethodInfoPtr_GetEquivalentImguiEvent_Internal_Void_Event_0;

		// Token: 0x040011F2 RID: 4594
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
