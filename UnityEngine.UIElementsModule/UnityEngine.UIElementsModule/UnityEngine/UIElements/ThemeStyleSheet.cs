using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x020002B3 RID: 691
	[Serializable]
	public class ThemeStyleSheet : StyleSheet
	{
		// Token: 0x0600253B RID: 9531 RVA: 0x000B0164 File Offset: 0x000AE364
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 662410, XrefRangeEnd = 662412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ThemeStyleSheet.NativeMethodInfoPtr_OnEnable_Internal_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600253C RID: 9532 RVA: 0x000B01B4 File Offset: 0x000AE3B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 662412, XrefRangeEnd = 662416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ThemeStyleSheet()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ThemeStyleSheet>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThemeStyleSheet.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600253D RID: 9533 RVA: 0x000B0200 File Offset: 0x000AE400
		// Note: this type is marked as 'beforefieldinit'.
		static ThemeStyleSheet()
		{
			Il2CppClassPointerStore<ThemeStyleSheet>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "ThemeStyleSheet");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ThemeStyleSheet>.NativeClassPtr);
			ThemeStyleSheet.NativeMethodInfoPtr_OnEnable_Internal_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThemeStyleSheet>.NativeClassPtr, 100667681);
			ThemeStyleSheet.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThemeStyleSheet>.NativeClassPtr, 100667682);
		}

		// Token: 0x0600253E RID: 9534 RVA: 0x000B0258 File Offset: 0x000AE458
		public ThemeStyleSheet(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001A44 RID: 6724
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Internal_Virtual_Void_0;

		// Token: 0x04001A45 RID: 6725
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
