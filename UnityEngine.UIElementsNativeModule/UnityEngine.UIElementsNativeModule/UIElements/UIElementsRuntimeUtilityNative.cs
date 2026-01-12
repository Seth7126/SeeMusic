using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000041 RID: 65
	public static class UIElementsRuntimeUtilityNative : Object
	{
		// Token: 0x060001E2 RID: 482 RVA: 0x00008D64 File Offset: 0x00006F64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161979, XrefRangeEnd = 1161981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RepaintOverlayPanels()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtilityNative.NativeMethodInfoPtr_RepaintOverlayPanels_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x00008D98 File Offset: 0x00006F98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161981, XrefRangeEnd = 1161983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UpdateRuntimePanels()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtilityNative.NativeMethodInfoPtr_UpdateRuntimePanels_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00008DCC File Offset: 0x00006FCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161983, XrefRangeEnd = 1161985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RepaintOffscreenPanels()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtilityNative.NativeMethodInfoPtr_RepaintOffscreenPanels_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00008E00 File Offset: 0x00007000
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1161987, RefRangeEnd = 1161989, XrefRangeStart = 1161985, XrefRangeEnd = 1161987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterPlayerloopCallback()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtilityNative.NativeMethodInfoPtr_RegisterPlayerloopCallback_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00008E34 File Offset: 0x00007034
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1161991, RefRangeEnd = 1161993, XrefRangeStart = 1161989, XrefRangeEnd = 1161991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UnregisterPlayerloopCallback()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtilityNative.NativeMethodInfoPtr_UnregisterPlayerloopCallback_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00008E68 File Offset: 0x00007068
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1161995, RefRangeEnd = 1161996, XrefRangeStart = 1161993, XrefRangeEnd = 1161995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void VisualElementCreation()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtilityNative.NativeMethodInfoPtr_VisualElementCreation_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x00008E9C File Offset: 0x0000709C
		// Note: this type is marked as 'beforefieldinit'.
		static UIElementsRuntimeUtilityNative()
		{
			Il2CppClassPointerStore<UIElementsRuntimeUtilityNative>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsNativeModule.dll", "UnityEngine.UIElements", "UIElementsRuntimeUtilityNative");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UIElementsRuntimeUtilityNative>.NativeClassPtr);
			UIElementsRuntimeUtilityNative.NativeFieldInfoPtr_RepaintOverlayPanelsCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIElementsRuntimeUtilityNative>.NativeClassPtr, "RepaintOverlayPanelsCallback");
			UIElementsRuntimeUtilityNative.NativeFieldInfoPtr_UpdateRuntimePanelsCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIElementsRuntimeUtilityNative>.NativeClassPtr, "UpdateRuntimePanelsCallback");
			UIElementsRuntimeUtilityNative.NativeFieldInfoPtr_RepaintOffscreenPanelsCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIElementsRuntimeUtilityNative>.NativeClassPtr, "RepaintOffscreenPanelsCallback");
			UIElementsRuntimeUtilityNative.NativeMethodInfoPtr_RepaintOverlayPanels_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtilityNative>.NativeClassPtr, 100663485);
			UIElementsRuntimeUtilityNative.NativeMethodInfoPtr_UpdateRuntimePanels_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtilityNative>.NativeClassPtr, 100663486);
			UIElementsRuntimeUtilityNative.NativeMethodInfoPtr_RepaintOffscreenPanels_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtilityNative>.NativeClassPtr, 100663487);
			UIElementsRuntimeUtilityNative.NativeMethodInfoPtr_RegisterPlayerloopCallback_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtilityNative>.NativeClassPtr, 100663488);
			UIElementsRuntimeUtilityNative.NativeMethodInfoPtr_UnregisterPlayerloopCallback_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtilityNative>.NativeClassPtr, 100663489);
			UIElementsRuntimeUtilityNative.NativeMethodInfoPtr_VisualElementCreation_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtilityNative>.NativeClassPtr, 100663490);
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x000025A7 File Offset: 0x000007A7
		public UIElementsRuntimeUtilityNative(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001EA RID: 490 RVA: 0x00008F80 File Offset: 0x00007180
		// (set) Token: 0x060001EB RID: 491 RVA: 0x00008FAB File Offset: 0x000071AB
		public unsafe static Action RepaintOverlayPanelsCallback
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UIElementsRuntimeUtilityNative.NativeFieldInfoPtr_RepaintOverlayPanelsCallback, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIElementsRuntimeUtilityNative.NativeFieldInfoPtr_RepaintOverlayPanelsCallback, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001EC RID: 492 RVA: 0x00008FC0 File Offset: 0x000071C0
		// (set) Token: 0x060001ED RID: 493 RVA: 0x00008FEB File Offset: 0x000071EB
		public unsafe static Action UpdateRuntimePanelsCallback
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UIElementsRuntimeUtilityNative.NativeFieldInfoPtr_UpdateRuntimePanelsCallback, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIElementsRuntimeUtilityNative.NativeFieldInfoPtr_UpdateRuntimePanelsCallback, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001EE RID: 494 RVA: 0x00009000 File Offset: 0x00007200
		// (set) Token: 0x060001EF RID: 495 RVA: 0x0000902B File Offset: 0x0000722B
		public unsafe static Action RepaintOffscreenPanelsCallback
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UIElementsRuntimeUtilityNative.NativeFieldInfoPtr_RepaintOffscreenPanelsCallback, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIElementsRuntimeUtilityNative.NativeFieldInfoPtr_RepaintOffscreenPanelsCallback, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000142 RID: 322
		private static readonly IntPtr NativeFieldInfoPtr_RepaintOverlayPanelsCallback;

		// Token: 0x04000143 RID: 323
		private static readonly IntPtr NativeFieldInfoPtr_UpdateRuntimePanelsCallback;

		// Token: 0x04000144 RID: 324
		private static readonly IntPtr NativeFieldInfoPtr_RepaintOffscreenPanelsCallback;

		// Token: 0x04000145 RID: 325
		private static readonly IntPtr NativeMethodInfoPtr_RepaintOverlayPanels_Public_Static_Void_0;

		// Token: 0x04000146 RID: 326
		private static readonly IntPtr NativeMethodInfoPtr_UpdateRuntimePanels_Public_Static_Void_0;

		// Token: 0x04000147 RID: 327
		private static readonly IntPtr NativeMethodInfoPtr_RepaintOffscreenPanels_Public_Static_Void_0;

		// Token: 0x04000148 RID: 328
		private static readonly IntPtr NativeMethodInfoPtr_RegisterPlayerloopCallback_Public_Static_Void_0;

		// Token: 0x04000149 RID: 329
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterPlayerloopCallback_Public_Static_Void_0;

		// Token: 0x0400014A RID: 330
		private static readonly IntPtr NativeMethodInfoPtr_VisualElementCreation_Public_Static_Void_0;
	}
}
