using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x020001E6 RID: 486
	public class BlurEvent : FocusEventBase<BlurEvent>
	{
		// Token: 0x060019C7 RID: 6599 RVA: 0x0007A880 File Offset: 0x00078A80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 649999, XrefRangeEnd = 650002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void PreDispatch(IPanel panel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(panel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BlurEvent.NativeMethodInfoPtr_PreDispatch_FamOrAssem_Virtual_Void_IPanel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060019C8 RID: 6600 RVA: 0x0007A8E4 File Offset: 0x00078AE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 650002, XrefRangeEnd = 650005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BlurEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BlurEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BlurEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060019C9 RID: 6601 RVA: 0x0007A930 File Offset: 0x00078B30
		// Note: this type is marked as 'beforefieldinit'.
		static BlurEvent()
		{
			Il2CppClassPointerStore<BlurEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "BlurEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BlurEvent>.NativeClassPtr);
			BlurEvent.NativeMethodInfoPtr_PreDispatch_FamOrAssem_Virtual_Void_IPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlurEvent>.NativeClassPtr, 100666253);
			BlurEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BlurEvent>.NativeClassPtr, 100666254);
		}

		// Token: 0x060019CA RID: 6602 RVA: 0x0007A988 File Offset: 0x00078B88
		public BlurEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040011BA RID: 4538
		private static readonly IntPtr NativeMethodInfoPtr_PreDispatch_FamOrAssem_Virtual_Void_IPanel_0;

		// Token: 0x040011BB RID: 4539
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
