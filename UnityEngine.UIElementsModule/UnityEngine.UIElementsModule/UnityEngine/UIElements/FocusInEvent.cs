using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x020001E7 RID: 487
	public class FocusInEvent : FocusEventBase<FocusInEvent>
	{
		// Token: 0x060019CB RID: 6603 RVA: 0x0007A994 File Offset: 0x00078B94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 650005, XrefRangeEnd = 650008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FocusInEvent.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060019CC RID: 6604 RVA: 0x0007A9E4 File Offset: 0x00078BE4
		[CallerCount(0)]
		public new unsafe void LocalInit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusInEvent.NativeMethodInfoPtr_LocalInit_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060019CD RID: 6605 RVA: 0x0007AA28 File Offset: 0x00078C28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 650008, XrefRangeEnd = 650011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FocusInEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FocusInEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusInEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060019CE RID: 6606 RVA: 0x0007AA74 File Offset: 0x00078C74
		// Note: this type is marked as 'beforefieldinit'.
		static FocusInEvent()
		{
			Il2CppClassPointerStore<FocusInEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "FocusInEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FocusInEvent>.NativeClassPtr);
			FocusInEvent.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusInEvent>.NativeClassPtr, 100666255);
			FocusInEvent.NativeMethodInfoPtr_LocalInit_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusInEvent>.NativeClassPtr, 100666256);
			FocusInEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusInEvent>.NativeClassPtr, 100666257);
		}

		// Token: 0x060019CF RID: 6607 RVA: 0x0007AAE0 File Offset: 0x00078CE0
		public FocusInEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040011BC RID: 4540
		private static readonly IntPtr NativeMethodInfoPtr_Init_Protected_Virtual_Void_0;

		// Token: 0x040011BD RID: 4541
		private static readonly IntPtr NativeMethodInfoPtr_LocalInit_Private_Void_0;

		// Token: 0x040011BE RID: 4542
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
