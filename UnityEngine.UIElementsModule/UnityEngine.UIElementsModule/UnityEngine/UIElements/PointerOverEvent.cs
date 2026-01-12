using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x02000228 RID: 552
	public sealed class PointerOverEvent : PointerEventBase<PointerOverEvent>
	{
		// Token: 0x06001C2E RID: 7214 RVA: 0x000861F4 File Offset: 0x000843F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652063, XrefRangeEnd = 652066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PointerOverEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PointerOverEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerOverEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C2F RID: 7215 RVA: 0x0008623F File Offset: 0x0008443F
		// Note: this type is marked as 'beforefieldinit'.
		static PointerOverEvent()
		{
			Il2CppClassPointerStore<PointerOverEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "PointerOverEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PointerOverEvent>.NativeClassPtr);
			PointerOverEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerOverEvent>.NativeClassPtr, 100666606);
		}

		// Token: 0x06001C30 RID: 7216 RVA: 0x00086278 File Offset: 0x00084478
		public PointerOverEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001374 RID: 4980
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
