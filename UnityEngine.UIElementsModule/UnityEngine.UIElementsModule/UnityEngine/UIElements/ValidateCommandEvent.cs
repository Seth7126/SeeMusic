using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x020001CC RID: 460
	public class ValidateCommandEvent : CommandEventBase<ValidateCommandEvent>
	{
		// Token: 0x060018A6 RID: 6310 RVA: 0x00074A88 File Offset: 0x00072C88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 648904, XrefRangeEnd = 648907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValidateCommandEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ValidateCommandEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidateCommandEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060018A7 RID: 6311 RVA: 0x00074AD3 File Offset: 0x00072CD3
		// Note: this type is marked as 'beforefieldinit'.
		static ValidateCommandEvent()
		{
			Il2CppClassPointerStore<ValidateCommandEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "ValidateCommandEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ValidateCommandEvent>.NativeClassPtr);
			ValidateCommandEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidateCommandEvent>.NativeClassPtr, 100666089);
		}

		// Token: 0x060018A8 RID: 6312 RVA: 0x00074B0C File Offset: 0x00072D0C
		public ValidateCommandEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040010CD RID: 4301
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
