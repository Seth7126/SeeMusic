using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000077 RID: 119
	public class DebugDisplaySettingsLighting : Object
	{
		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000783 RID: 1923 RVA: 0x000247D8 File Offset: 0x000229D8
		// (set) Token: 0x06000784 RID: 1924 RVA: 0x00024828 File Offset: 0x00022A28
		public unsafe DebugLightingMode DebugLightingMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsLighting.NativeMethodInfoPtr_get_DebugLightingMode_Internal_get_DebugLightingMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 277378, RefRangeEnd = 277382, XrefRangeStart = 277378, XrefRangeEnd = 277382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsLighting.NativeMethodInfoPtr_set_DebugLightingMode_Private_set_Void_DebugLightingMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000785 RID: 1925 RVA: 0x0002487C File Offset: 0x00022A7C
		// (set) Token: 0x06000786 RID: 1926 RVA: 0x000248CC File Offset: 0x00022ACC
		public unsafe DebugLightingFeatureFlags DebugLightingFeatureFlagsMask
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsLighting.NativeMethodInfoPtr_get_DebugLightingFeatureFlagsMask_Internal_get_DebugLightingFeatureFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 442484, RefRangeEnd = 442492, XrefRangeStart = 442484, XrefRangeEnd = 442492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsLighting.NativeMethodInfoPtr_set_DebugLightingFeatureFlagsMask_Private_set_Void_DebugLightingFeatureFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06000787 RID: 1927 RVA: 0x00024920 File Offset: 0x00022B20
		public unsafe virtual bool AreAnySettingsActive
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsLighting.NativeMethodInfoPtr_get_AreAnySettingsActive_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000788 RID: 1928 RVA: 0x00024970 File Offset: 0x00022B70
		public unsafe virtual bool IsPostProcessingAllowed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsLighting.NativeMethodInfoPtr_get_IsPostProcessingAllowed_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000789 RID: 1929 RVA: 0x000249C0 File Offset: 0x00022BC0
		public unsafe virtual bool IsLightingActive
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsLighting.NativeMethodInfoPtr_get_IsLightingActive_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x00024A10 File Offset: 0x00022C10
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool TryGetScreenClearColor(ref Color color)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &color;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsLighting.NativeMethodInfoPtr_TryGetScreenClearColor_Public_Virtual_Final_New_Boolean_byref_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x00024A74 File Offset: 0x00022C74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726938, XrefRangeEnd = 726963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IDebugDisplaySettingsPanelDisposable CreatePanel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsLighting.NativeMethodInfoPtr_CreatePanel_Public_Virtual_Final_New_IDebugDisplaySettingsPanelDisposable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDebugDisplaySettingsPanelDisposable>(intPtr3) : null;
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x00024ACC File Offset: 0x00022CCC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebugDisplaySettingsLighting()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsLighting>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsLighting.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x00024B18 File Offset: 0x00022D18
		// Note: this type is marked as 'beforefieldinit'.
		static DebugDisplaySettingsLighting()
		{
			Il2CppClassPointerStore<DebugDisplaySettingsLighting>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "DebugDisplaySettingsLighting");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsLighting>.NativeClassPtr);
			DebugDisplaySettingsLighting.NativeFieldInfoPtr_field_Private_DebugLightingMode_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsLighting>.NativeClassPtr, "<DebugLightingMode>k__BackingField");
			DebugDisplaySettingsLighting.NativeFieldInfoPtr_field_Private_DebugLightingFeatureFlags_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsLighting>.NativeClassPtr, "<DebugLightingFeatureFlagsMask>k__BackingField");
			DebugDisplaySettingsLighting.NativeMethodInfoPtr_get_DebugLightingMode_Internal_get_DebugLightingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsLighting>.NativeClassPtr, 100664084);
			DebugDisplaySettingsLighting.NativeMethodInfoPtr_set_DebugLightingMode_Private_set_Void_DebugLightingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsLighting>.NativeClassPtr, 100664085);
			DebugDisplaySettingsLighting.NativeMethodInfoPtr_get_DebugLightingFeatureFlagsMask_Internal_get_DebugLightingFeatureFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsLighting>.NativeClassPtr, 100664086);
			DebugDisplaySettingsLighting.NativeMethodInfoPtr_set_DebugLightingFeatureFlagsMask_Private_set_Void_DebugLightingFeatureFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsLighting>.NativeClassPtr, 100664087);
			DebugDisplaySettingsLighting.NativeMethodInfoPtr_get_AreAnySettingsActive_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsLighting>.NativeClassPtr, 100664088);
			DebugDisplaySettingsLighting.NativeMethodInfoPtr_get_IsPostProcessingAllowed_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsLighting>.NativeClassPtr, 100664089);
			DebugDisplaySettingsLighting.NativeMethodInfoPtr_get_IsLightingActive_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsLighting>.NativeClassPtr, 100664090);
			DebugDisplaySettingsLighting.NativeMethodInfoPtr_TryGetScreenClearColor_Public_Virtual_Final_New_Boolean_byref_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsLighting>.NativeClassPtr, 100664091);
			DebugDisplaySettingsLighting.NativeMethodInfoPtr_CreatePanel_Public_Virtual_Final_New_IDebugDisplaySettingsPanelDisposable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsLighting>.NativeClassPtr, 100664092);
			DebugDisplaySettingsLighting.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsLighting>.NativeClassPtr, 100664093);
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public DebugDisplaySettingsLighting(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x0600078F RID: 1935 RVA: 0x00024C38 File Offset: 0x00022E38
		// (set) Token: 0x06000790 RID: 1936 RVA: 0x00024C60 File Offset: 0x00022E60
		public unsafe DebugLightingMode field_Private_DebugLightingMode_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsLighting.NativeFieldInfoPtr_field_Private_DebugLightingMode_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsLighting.NativeFieldInfoPtr_field_Private_DebugLightingMode_0)) = value;
			}
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000791 RID: 1937 RVA: 0x00024C84 File Offset: 0x00022E84
		// (set) Token: 0x06000792 RID: 1938 RVA: 0x00024CAC File Offset: 0x00022EAC
		public unsafe DebugLightingFeatureFlags field_Private_DebugLightingFeatureFlags_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsLighting.NativeFieldInfoPtr_field_Private_DebugLightingFeatureFlags_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsLighting.NativeFieldInfoPtr_field_Private_DebugLightingFeatureFlags_0)) = value;
			}
		}

		// Token: 0x040005E1 RID: 1505
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DebugLightingMode_0;

		// Token: 0x040005E2 RID: 1506
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DebugLightingFeatureFlags_0;

		// Token: 0x040005E3 RID: 1507
		private static readonly IntPtr NativeMethodInfoPtr_get_DebugLightingMode_Internal_get_DebugLightingMode_0;

		// Token: 0x040005E4 RID: 1508
		private static readonly IntPtr NativeMethodInfoPtr_set_DebugLightingMode_Private_set_Void_DebugLightingMode_0;

		// Token: 0x040005E5 RID: 1509
		private static readonly IntPtr NativeMethodInfoPtr_get_DebugLightingFeatureFlagsMask_Internal_get_DebugLightingFeatureFlags_0;

		// Token: 0x040005E6 RID: 1510
		private static readonly IntPtr NativeMethodInfoPtr_set_DebugLightingFeatureFlagsMask_Private_set_Void_DebugLightingFeatureFlags_0;

		// Token: 0x040005E7 RID: 1511
		private static readonly IntPtr NativeMethodInfoPtr_get_AreAnySettingsActive_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x040005E8 RID: 1512
		private static readonly IntPtr NativeMethodInfoPtr_get_IsPostProcessingAllowed_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x040005E9 RID: 1513
		private static readonly IntPtr NativeMethodInfoPtr_get_IsLightingActive_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x040005EA RID: 1514
		private static readonly IntPtr NativeMethodInfoPtr_TryGetScreenClearColor_Public_Virtual_Final_New_Boolean_byref_Color_0;

		// Token: 0x040005EB RID: 1515
		private static readonly IntPtr NativeMethodInfoPtr_CreatePanel_Public_Virtual_Final_New_IDebugDisplaySettingsPanelDisposable_0;

		// Token: 0x040005EC RID: 1516
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000078 RID: 120
		public static class Strings : Object
		{
			// Token: 0x06000793 RID: 1939 RVA: 0x00024CD0 File Offset: 0x00022ED0
			// Note: this type is marked as 'beforefieldinit'.
			static Strings()
			{
				Il2CppClassPointerStore<DebugDisplaySettingsLighting.Strings>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsLighting>.NativeClassPtr, "Strings");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsLighting.Strings>.NativeClassPtr);
				DebugDisplaySettingsLighting.Strings.NativeFieldInfoPtr_LightingDebugMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsLighting.Strings>.NativeClassPtr, "LightingDebugMode");
				DebugDisplaySettingsLighting.Strings.NativeFieldInfoPtr_LightingFeatures = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsLighting.Strings>.NativeClassPtr, "LightingFeatures");
			}

			// Token: 0x06000794 RID: 1940 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public Strings(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002CB RID: 715
			// (get) Token: 0x06000795 RID: 1941 RVA: 0x00024D24 File Offset: 0x00022F24
			// (set) Token: 0x06000796 RID: 1942 RVA: 0x00024D67 File Offset: 0x00022F67
			public unsafe static DebugUI.Widget.NameAndTooltip LightingDebugMode
			{
				get
				{
					IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, (UIntPtr)0)];
					IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsLighting.Strings.NativeFieldInfoPtr_LightingDebugMode, intPtr);
					return new DebugUI.Widget.NameAndTooltip(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, intPtr));
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsLighting.Strings.NativeFieldInfoPtr_LightingDebugMode, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
				}
			}

			// Token: 0x170002CC RID: 716
			// (get) Token: 0x06000797 RID: 1943 RVA: 0x00024D84 File Offset: 0x00022F84
			// (set) Token: 0x06000798 RID: 1944 RVA: 0x00024DC7 File Offset: 0x00022FC7
			public unsafe static DebugUI.Widget.NameAndTooltip LightingFeatures
			{
				get
				{
					IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, (UIntPtr)0)];
					IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsLighting.Strings.NativeFieldInfoPtr_LightingFeatures, intPtr);
					return new DebugUI.Widget.NameAndTooltip(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, intPtr));
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsLighting.Strings.NativeFieldInfoPtr_LightingFeatures, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
				}
			}

			// Token: 0x040005ED RID: 1517
			private static readonly IntPtr NativeFieldInfoPtr_LightingDebugMode;

			// Token: 0x040005EE RID: 1518
			private static readonly IntPtr NativeFieldInfoPtr_LightingFeatures;
		}

		// Token: 0x02000079 RID: 121
		public static class WidgetFactory : Object
		{
			// Token: 0x06000799 RID: 1945 RVA: 0x00024DE4 File Offset: 0x00022FE4
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 726870, RefRangeEnd = 726873, XrefRangeStart = 726812, XrefRangeEnd = 726870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static DebugUI.Widget CreateLightingDebugMode(DebugDisplaySettingsLighting data)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsLighting.WidgetFactory.NativeMethodInfoPtr_CreateLightingDebugMode_Internal_Static_Widget_DebugDisplaySettingsLighting_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUI.Widget>(intPtr3) : null;
				}
			}

			// Token: 0x0600079A RID: 1946 RVA: 0x00024E44 File Offset: 0x00023044
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 726910, RefRangeEnd = 726913, XrefRangeStart = 726873, XrefRangeEnd = 726910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static DebugUI.Widget CreateLightingFeatures(DebugDisplaySettingsLighting data)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsLighting.WidgetFactory.NativeMethodInfoPtr_CreateLightingFeatures_Internal_Static_Widget_DebugDisplaySettingsLighting_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUI.Widget>(intPtr3) : null;
				}
			}

			// Token: 0x0600079B RID: 1947 RVA: 0x00024EA4 File Offset: 0x000230A4
			// Note: this type is marked as 'beforefieldinit'.
			static WidgetFactory()
			{
				Il2CppClassPointerStore<DebugDisplaySettingsLighting.WidgetFactory>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsLighting>.NativeClassPtr, "WidgetFactory");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsLighting.WidgetFactory>.NativeClassPtr);
				DebugDisplaySettingsLighting.WidgetFactory.NativeMethodInfoPtr_CreateLightingDebugMode_Internal_Static_Widget_DebugDisplaySettingsLighting_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsLighting.WidgetFactory>.NativeClassPtr, 100664095);
				DebugDisplaySettingsLighting.WidgetFactory.NativeMethodInfoPtr_CreateLightingFeatures_Internal_Static_Widget_DebugDisplaySettingsLighting_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsLighting.WidgetFactory>.NativeClassPtr, 100664096);
			}

			// Token: 0x0600079C RID: 1948 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public WidgetFactory(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040005EF RID: 1519
			private static readonly IntPtr NativeMethodInfoPtr_CreateLightingDebugMode_Internal_Static_Widget_DebugDisplaySettingsLighting_0;

			// Token: 0x040005F0 RID: 1520
			private static readonly IntPtr NativeMethodInfoPtr_CreateLightingFeatures_Internal_Static_Widget_DebugDisplaySettingsLighting_0;

			// Token: 0x0200007A RID: 122
			[ObfuscatedName("UnityEngine.Rendering.Universal.DebugDisplaySettingsLighting/WidgetFactory/<>c__DisplayClass0_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoInUnique : Object
			{
				// Token: 0x0600079D RID: 1949 RVA: 0x00024EF8 File Offset: 0x000230F8
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoInUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoInUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoInUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600079E RID: 1950 RVA: 0x00024F44 File Offset: 0x00023144
				[CallerCount(0)]
				public unsafe int _CreateLightingDebugMode_b__0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoInUnique.NativeMethodInfoPtr__CreateLightingDebugMode_b__0_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600079F RID: 1951 RVA: 0x00024F94 File Offset: 0x00023194
				[CallerCount(0)]
				public unsafe int _CreateLightingDebugMode_b__2()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoInUnique.NativeMethodInfoPtr__CreateLightingDebugMode_b__2_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060007A0 RID: 1952 RVA: 0x00024FE4 File Offset: 0x000231E4
				[CallerCount(0)]
				public unsafe void _CreateLightingDebugMode_b__3(int value)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoInUnique.NativeMethodInfoPtr__CreateLightingDebugMode_b__3_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060007A1 RID: 1953 RVA: 0x00025038 File Offset: 0x00023238
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoInUnique()
				{
					Il2CppClassPointerStore<DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoInUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsLighting.WidgetFactory>.NativeClassPtr, "<>c__DisplayClass0_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoInUnique>.NativeClassPtr);
					DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoInUnique.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoInUnique>.NativeClassPtr, "data");
					DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoInUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoInUnique>.NativeClassPtr, 100664097);
					DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoInUnique.NativeMethodInfoPtr__CreateLightingDebugMode_b__0_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoInUnique>.NativeClassPtr, 100664098);
					DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoInUnique.NativeMethodInfoPtr__CreateLightingDebugMode_b__2_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoInUnique>.NativeClassPtr, 100664099);
					DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoInUnique.NativeMethodInfoPtr__CreateLightingDebugMode_b__3_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoInUnique>.NativeClassPtr, 100664100);
				}

				// Token: 0x060007A2 RID: 1954 RVA: 0x00003CC3 File Offset: 0x00001EC3
				public ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoInUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170002CD RID: 717
				// (get) Token: 0x060007A3 RID: 1955 RVA: 0x000250C8 File Offset: 0x000232C8
				// (set) Token: 0x060007A4 RID: 1956 RVA: 0x000250FC File Offset: 0x000232FC
				public unsafe DebugDisplaySettingsLighting data
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoInUnique.NativeFieldInfoPtr_data);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsLighting>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoInUnique.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040005F1 RID: 1521
				private static readonly IntPtr NativeFieldInfoPtr_data;

				// Token: 0x040005F2 RID: 1522
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040005F3 RID: 1523
				private static readonly IntPtr NativeMethodInfoPtr__CreateLightingDebugMode_b__0_Internal_Int32_0;

				// Token: 0x040005F4 RID: 1524
				private static readonly IntPtr NativeMethodInfoPtr__CreateLightingDebugMode_b__2_Internal_Int32_0;

				// Token: 0x040005F5 RID: 1525
				private static readonly IntPtr NativeMethodInfoPtr__CreateLightingDebugMode_b__3_Internal_Void_Int32_0;
			}

			// Token: 0x0200007B RID: 123
			[ObfuscatedName("UnityEngine.Rendering.Universal.DebugDisplaySettingsLighting/WidgetFactory/<>c")]
			[Serializable]
			public sealed class ObjectCompilerGeneratedNPrivateSealedObAc1InUnique : Object
			{
				// Token: 0x060007A5 RID: 1957 RVA: 0x00025124 File Offset: 0x00023324
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedObAc1InUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060007A6 RID: 1958 RVA: 0x00025170 File Offset: 0x00023370
				[CallerCount(14744)]
				[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _CreateLightingDebugMode_b__0_1(int value)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InUnique.NativeMethodInfoPtr__CreateLightingDebugMode_b__0_1_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060007A7 RID: 1959 RVA: 0x000251C4 File Offset: 0x000233C4
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedObAc1InUnique()
				{
					Il2CppClassPointerStore<DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsLighting.WidgetFactory>.NativeClassPtr, "<>c");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InUnique>.NativeClassPtr);
					DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InUnique>.NativeClassPtr, "<>9");
					DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InUnique.NativeFieldInfoPtr___9__0_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InUnique>.NativeClassPtr, "<>9__0_1");
					DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InUnique>.NativeClassPtr, 100664102);
					DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InUnique.NativeMethodInfoPtr__CreateLightingDebugMode_b__0_1_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InUnique>.NativeClassPtr, 100664103);
				}

				// Token: 0x060007A8 RID: 1960 RVA: 0x00003CC3 File Offset: 0x00001EC3
				public ObjectCompilerGeneratedNPrivateSealedObAc1InUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170002CE RID: 718
				// (get) Token: 0x060007A9 RID: 1961 RVA: 0x00025240 File Offset: 0x00023440
				// (set) Token: 0x060007AA RID: 1962 RVA: 0x0002526B File Offset: 0x0002346B
				public unsafe static DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InUnique __9
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InUnique>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170002CF RID: 719
				// (get) Token: 0x060007AB RID: 1963 RVA: 0x00025280 File Offset: 0x00023480
				// (set) Token: 0x060007AC RID: 1964 RVA: 0x000252AB File Offset: 0x000234AB
				public unsafe static Action<int> __9__0_1
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InUnique.NativeFieldInfoPtr___9__0_1, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1InUnique.NativeFieldInfoPtr___9__0_1, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040005F6 RID: 1526
				private static readonly IntPtr NativeFieldInfoPtr___9;

				// Token: 0x040005F7 RID: 1527
				private static readonly IntPtr NativeFieldInfoPtr___9__0_1;

				// Token: 0x040005F8 RID: 1528
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040005F9 RID: 1529
				private static readonly IntPtr NativeMethodInfoPtr__CreateLightingDebugMode_b__0_1_Internal_Void_Int32_0;
			}

			// Token: 0x0200007C RID: 124
			[ObfuscatedName("UnityEngine.Rendering.Universal.DebugDisplaySettingsLighting/WidgetFactory/<>c__DisplayClass1_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedDedaVoEnvaVoEnUnique : Object
			{
				// Token: 0x060007AD RID: 1965 RVA: 0x000252C0 File Offset: 0x000234C0
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedDedaVoEnvaVoEnUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoEnvaVoEnUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoEnvaVoEnUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060007AE RID: 1966 RVA: 0x0002530C File Offset: 0x0002350C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726806, XrefRangeEnd = 726809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe Enum _CreateLightingFeatures_b__0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoEnvaVoEnUnique.NativeMethodInfoPtr__CreateLightingFeatures_b__0_Internal_Enum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new Enum(intPtr);
				}

				// Token: 0x060007AF RID: 1967 RVA: 0x00025358 File Offset: 0x00023558
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726809, XrefRangeEnd = 726812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _CreateLightingFeatures_b__1(Enum value)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoEnvaVoEnUnique.NativeMethodInfoPtr__CreateLightingFeatures_b__1_Internal_Void_Enum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060007B0 RID: 1968 RVA: 0x000253B8 File Offset: 0x000235B8
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedDedaVoEnvaVoEnUnique()
				{
					Il2CppClassPointerStore<DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoEnvaVoEnUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsLighting.WidgetFactory>.NativeClassPtr, "<>c__DisplayClass1_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoEnvaVoEnUnique>.NativeClassPtr);
					DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoEnvaVoEnUnique.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoEnvaVoEnUnique>.NativeClassPtr, "data");
					DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoEnvaVoEnUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoEnvaVoEnUnique>.NativeClassPtr, 100664104);
					DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoEnvaVoEnUnique.NativeMethodInfoPtr__CreateLightingFeatures_b__0_Internal_Enum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoEnvaVoEnUnique>.NativeClassPtr, 100664105);
					DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoEnvaVoEnUnique.NativeMethodInfoPtr__CreateLightingFeatures_b__1_Internal_Void_Enum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoEnvaVoEnUnique>.NativeClassPtr, 100664106);
				}

				// Token: 0x060007B1 RID: 1969 RVA: 0x00003CC3 File Offset: 0x00001EC3
				public ObjectCompilerGeneratedNPrivateSealedDedaVoEnvaVoEnUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170002D0 RID: 720
				// (get) Token: 0x060007B2 RID: 1970 RVA: 0x00025434 File Offset: 0x00023634
				// (set) Token: 0x060007B3 RID: 1971 RVA: 0x00025468 File Offset: 0x00023668
				public unsafe DebugDisplaySettingsLighting data
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoEnvaVoEnUnique.NativeFieldInfoPtr_data);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsLighting>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsLighting.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoEnvaVoEnUnique.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040005FA RID: 1530
				private static readonly IntPtr NativeFieldInfoPtr_data;

				// Token: 0x040005FB RID: 1531
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040005FC RID: 1532
				private static readonly IntPtr NativeMethodInfoPtr__CreateLightingFeatures_b__0_Internal_Enum_0;

				// Token: 0x040005FD RID: 1533
				private static readonly IntPtr NativeMethodInfoPtr__CreateLightingFeatures_b__1_Internal_Void_Enum_0;
			}
		}

		// Token: 0x0200007D RID: 125
		public class SettingsPanel : DebugDisplaySettingsPanel
		{
			// Token: 0x170002D1 RID: 721
			// (get) Token: 0x060007B4 RID: 1972 RVA: 0x00025490 File Offset: 0x00023690
			public unsafe override string PanelName
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726913, XrefRangeEnd = 726915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugDisplaySettingsLighting.SettingsPanel.NativeMethodInfoPtr_get_PanelName_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060007B5 RID: 1973 RVA: 0x000254E8 File Offset: 0x000236E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726915, XrefRangeEnd = 726938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SettingsPanel(DebugDisplaySettingsLighting data)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsLighting.SettingsPanel>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsLighting.SettingsPanel.NativeMethodInfoPtr__ctor_Public_Void_DebugDisplaySettingsLighting_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060007B6 RID: 1974 RVA: 0x0002554C File Offset: 0x0002374C
			// Note: this type is marked as 'beforefieldinit'.
			static SettingsPanel()
			{
				Il2CppClassPointerStore<DebugDisplaySettingsLighting.SettingsPanel>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsLighting>.NativeClassPtr, "SettingsPanel");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsLighting.SettingsPanel>.NativeClassPtr);
				DebugDisplaySettingsLighting.SettingsPanel.NativeMethodInfoPtr_get_PanelName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsLighting.SettingsPanel>.NativeClassPtr, 100664107);
				DebugDisplaySettingsLighting.SettingsPanel.NativeMethodInfoPtr__ctor_Public_Void_DebugDisplaySettingsLighting_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsLighting.SettingsPanel>.NativeClassPtr, 100664108);
			}

			// Token: 0x060007B7 RID: 1975 RVA: 0x000244B3 File Offset: 0x000226B3
			public SettingsPanel(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040005FE RID: 1534
			private static readonly IntPtr NativeMethodInfoPtr_get_PanelName_Public_Virtual_get_String_0;

			// Token: 0x040005FF RID: 1535
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DebugDisplaySettingsLighting_0;
		}
	}
}
