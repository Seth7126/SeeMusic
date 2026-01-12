using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.TextCore.Text;

namespace UnityEngine.UIElements
{
	// Token: 0x020002B4 RID: 692
	public class PanelTextSettings : TextSettings
	{
		// Token: 0x17000B8F RID: 2959
		// (get) Token: 0x0600253F RID: 9535 RVA: 0x000B0264 File Offset: 0x000AE464
		public unsafe static PanelTextSettings defaultPanelTextSettings
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 662441, RefRangeEnd = 662447, XrefRangeStart = 662416, XrefRangeEnd = 662441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelTextSettings.NativeMethodInfoPtr_get_defaultPanelTextSettings_Internal_Static_get_PanelTextSettings_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PanelTextSettings>(intPtr3) : null;
			}
		}

		// Token: 0x06002540 RID: 9536 RVA: 0x000B02AC File Offset: 0x000AE4AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 662447, XrefRangeEnd = 662540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UpdateLocalizationFontAsset()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelTextSettings.NativeMethodInfoPtr_UpdateLocalizationFontAsset_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002541 RID: 9537 RVA: 0x000B02E0 File Offset: 0x000AE4E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 662540, XrefRangeEnd = 662541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FontAsset GetCachedFontAsset(Font font)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(font);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelTextSettings.NativeMethodInfoPtr_GetCachedFontAsset_Internal_FontAsset_Font_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FontAsset>(intPtr3) : null;
			}
		}

		// Token: 0x06002542 RID: 9538 RVA: 0x000B0350 File Offset: 0x000AE550
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 662541, XrefRangeEnd = 662542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PanelTextSettings()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PanelTextSettings>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelTextSettings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002543 RID: 9539 RVA: 0x000B039C File Offset: 0x000AE59C
		// Note: this type is marked as 'beforefieldinit'.
		static PanelTextSettings()
		{
			Il2CppClassPointerStore<PanelTextSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "PanelTextSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PanelTextSettings>.NativeClassPtr);
			PanelTextSettings.NativeFieldInfoPtr_s_DefaultPanelTextSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelTextSettings>.NativeClassPtr, "s_DefaultPanelTextSettings");
			PanelTextSettings.NativeFieldInfoPtr_EditorGUIUtilityLoad = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelTextSettings>.NativeClassPtr, "EditorGUIUtilityLoad");
			PanelTextSettings.NativeFieldInfoPtr_GetCurrentLanguage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelTextSettings>.NativeClassPtr, "GetCurrentLanguage");
			PanelTextSettings.NativeFieldInfoPtr_s_DefaultEditorPanelTextSettingPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelTextSettings>.NativeClassPtr, "s_DefaultEditorPanelTextSettingPath");
			PanelTextSettings.NativeMethodInfoPtr_get_defaultPanelTextSettings_Internal_Static_get_PanelTextSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelTextSettings>.NativeClassPtr, 100667683);
			PanelTextSettings.NativeMethodInfoPtr_UpdateLocalizationFontAsset_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelTextSettings>.NativeClassPtr, 100667684);
			PanelTextSettings.NativeMethodInfoPtr_GetCachedFontAsset_Internal_FontAsset_Font_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelTextSettings>.NativeClassPtr, 100667685);
			PanelTextSettings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelTextSettings>.NativeClassPtr, 100667686);
		}

		// Token: 0x06002544 RID: 9540 RVA: 0x000B046C File Offset: 0x000AE66C
		public PanelTextSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B8B RID: 2955
		// (get) Token: 0x06002545 RID: 9541 RVA: 0x000B0478 File Offset: 0x000AE678
		// (set) Token: 0x06002546 RID: 9542 RVA: 0x000B04A3 File Offset: 0x000AE6A3
		public unsafe static PanelTextSettings s_DefaultPanelTextSettings
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PanelTextSettings.NativeFieldInfoPtr_s_DefaultPanelTextSettings, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PanelTextSettings>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PanelTextSettings.NativeFieldInfoPtr_s_DefaultPanelTextSettings, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B8C RID: 2956
		// (get) Token: 0x06002547 RID: 9543 RVA: 0x000B04B8 File Offset: 0x000AE6B8
		// (set) Token: 0x06002548 RID: 9544 RVA: 0x000B04E3 File Offset: 0x000AE6E3
		public unsafe static Func<string, Object> EditorGUIUtilityLoad
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PanelTextSettings.NativeFieldInfoPtr_EditorGUIUtilityLoad, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, Object>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PanelTextSettings.NativeFieldInfoPtr_EditorGUIUtilityLoad, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B8D RID: 2957
		// (get) Token: 0x06002549 RID: 9545 RVA: 0x000B04F8 File Offset: 0x000AE6F8
		// (set) Token: 0x0600254A RID: 9546 RVA: 0x000B0523 File Offset: 0x000AE723
		public unsafe static Func<SystemLanguage> GetCurrentLanguage
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PanelTextSettings.NativeFieldInfoPtr_GetCurrentLanguage, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<SystemLanguage>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PanelTextSettings.NativeFieldInfoPtr_GetCurrentLanguage, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B8E RID: 2958
		// (get) Token: 0x0600254B RID: 9547 RVA: 0x000B0538 File Offset: 0x000AE738
		// (set) Token: 0x0600254C RID: 9548 RVA: 0x000B0558 File Offset: 0x000AE758
		public unsafe static string s_DefaultEditorPanelTextSettingPath
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PanelTextSettings.NativeFieldInfoPtr_s_DefaultEditorPanelTextSettingPath, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PanelTextSettings.NativeFieldInfoPtr_s_DefaultEditorPanelTextSettingPath, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04001A46 RID: 6726
		private static readonly IntPtr NativeFieldInfoPtr_s_DefaultPanelTextSettings;

		// Token: 0x04001A47 RID: 6727
		private static readonly IntPtr NativeFieldInfoPtr_EditorGUIUtilityLoad;

		// Token: 0x04001A48 RID: 6728
		private static readonly IntPtr NativeFieldInfoPtr_GetCurrentLanguage;

		// Token: 0x04001A49 RID: 6729
		private static readonly IntPtr NativeFieldInfoPtr_s_DefaultEditorPanelTextSettingPath;

		// Token: 0x04001A4A RID: 6730
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultPanelTextSettings_Internal_Static_get_PanelTextSettings_0;

		// Token: 0x04001A4B RID: 6731
		private static readonly IntPtr NativeMethodInfoPtr_UpdateLocalizationFontAsset_Internal_Static_Void_0;

		// Token: 0x04001A4C RID: 6732
		private static readonly IntPtr NativeMethodInfoPtr_GetCachedFontAsset_Internal_FontAsset_Font_0;

		// Token: 0x04001A4D RID: 6733
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
