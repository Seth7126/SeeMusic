using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000072 RID: 114
	public class DebugDisplaySettingsCommon : Object
	{
		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x0600075C RID: 1884 RVA: 0x00023EF4 File Offset: 0x000220F4
		public unsafe virtual bool AreAnySettingsActive
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726780, XrefRangeEnd = 726786, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsCommon.NativeMethodInfoPtr_get_AreAnySettingsActive_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x0600075D RID: 1885 RVA: 0x00023F44 File Offset: 0x00022144
		public unsafe virtual bool IsPostProcessingAllowed
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726786, XrefRangeEnd = 726792, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsCommon.NativeMethodInfoPtr_get_IsPostProcessingAllowed_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x0600075E RID: 1886 RVA: 0x00023F94 File Offset: 0x00022194
		public unsafe virtual bool IsLightingActive
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726792, XrefRangeEnd = 726796, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsCommon.NativeMethodInfoPtr_get_IsLightingActive_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x00023FE4 File Offset: 0x000221E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726796, XrefRangeEnd = 726802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool TryGetScreenClearColor(ref Color color)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &color;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsCommon.NativeMethodInfoPtr_TryGetScreenClearColor_Public_Virtual_Final_New_Boolean_byref_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x00024048 File Offset: 0x00022248
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726802, XrefRangeEnd = 726806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IDebugDisplaySettingsPanelDisposable CreatePanel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsCommon.NativeMethodInfoPtr_CreatePanel_Public_Virtual_Final_New_IDebugDisplaySettingsPanelDisposable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDebugDisplaySettingsPanelDisposable>(intPtr3) : null;
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x000240A0 File Offset: 0x000222A0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebugDisplaySettingsCommon()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsCommon>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsCommon.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x000240EC File Offset: 0x000222EC
		// Note: this type is marked as 'beforefieldinit'.
		static DebugDisplaySettingsCommon()
		{
			Il2CppClassPointerStore<DebugDisplaySettingsCommon>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "DebugDisplaySettingsCommon");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsCommon>.NativeClassPtr);
			DebugDisplaySettingsCommon.NativeMethodInfoPtr_get_AreAnySettingsActive_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsCommon>.NativeClassPtr, 100664067);
			DebugDisplaySettingsCommon.NativeMethodInfoPtr_get_IsPostProcessingAllowed_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsCommon>.NativeClassPtr, 100664068);
			DebugDisplaySettingsCommon.NativeMethodInfoPtr_get_IsLightingActive_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsCommon>.NativeClassPtr, 100664069);
			DebugDisplaySettingsCommon.NativeMethodInfoPtr_TryGetScreenClearColor_Public_Virtual_Final_New_Boolean_byref_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsCommon>.NativeClassPtr, 100664070);
			DebugDisplaySettingsCommon.NativeMethodInfoPtr_CreatePanel_Public_Virtual_Final_New_IDebugDisplaySettingsPanelDisposable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsCommon>.NativeClassPtr, 100664071);
			DebugDisplaySettingsCommon.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsCommon>.NativeClassPtr, 100664072);
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public DebugDisplaySettingsCommon(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040005CB RID: 1483
		private static readonly IntPtr NativeMethodInfoPtr_get_AreAnySettingsActive_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x040005CC RID: 1484
		private static readonly IntPtr NativeMethodInfoPtr_get_IsPostProcessingAllowed_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x040005CD RID: 1485
		private static readonly IntPtr NativeMethodInfoPtr_get_IsLightingActive_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x040005CE RID: 1486
		private static readonly IntPtr NativeMethodInfoPtr_TryGetScreenClearColor_Public_Virtual_Final_New_Boolean_byref_Color_0;

		// Token: 0x040005CF RID: 1487
		private static readonly IntPtr NativeMethodInfoPtr_CreatePanel_Public_Virtual_Final_New_IDebugDisplaySettingsPanelDisposable_0;

		// Token: 0x040005D0 RID: 1488
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000073 RID: 115
		public static class WidgetFactory : Object
		{
			// Token: 0x06000764 RID: 1892 RVA: 0x00024194 File Offset: 0x00022394
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 726605, RefRangeEnd = 726610, XrefRangeStart = 726582, XrefRangeEnd = 726605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static DebugUI.Widget CreateMissingDebugShadersWarning()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsCommon.WidgetFactory.NativeMethodInfoPtr_CreateMissingDebugShadersWarning_Internal_Static_Widget_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUI.Widget>(intPtr3) : null;
			}

			// Token: 0x06000765 RID: 1893 RVA: 0x000241DB File Offset: 0x000223DB
			// Note: this type is marked as 'beforefieldinit'.
			static WidgetFactory()
			{
				Il2CppClassPointerStore<DebugDisplaySettingsCommon.WidgetFactory>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsCommon>.NativeClassPtr, "WidgetFactory");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsCommon.WidgetFactory>.NativeClassPtr);
				DebugDisplaySettingsCommon.WidgetFactory.NativeMethodInfoPtr_CreateMissingDebugShadersWarning_Internal_Static_Widget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsCommon.WidgetFactory>.NativeClassPtr, 100664073);
			}

			// Token: 0x06000766 RID: 1894 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public WidgetFactory(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040005D1 RID: 1489
			private static readonly IntPtr NativeMethodInfoPtr_CreateMissingDebugShadersWarning_Internal_Static_Widget_0;

			// Token: 0x02000074 RID: 116
			[ObfuscatedName("UnityEngine.Rendering.Universal.DebugDisplaySettingsCommon/WidgetFactory/<>c")]
			[Serializable]
			public sealed class ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique : Object
			{
				// Token: 0x06000767 RID: 1895 RVA: 0x00024210 File Offset: 0x00022410
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsCommon.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsCommon.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000768 RID: 1896 RVA: 0x0002425C File Offset: 0x0002245C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726574, XrefRangeEnd = 726582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe bool _CreateMissingDebugShadersWarning_b__0_0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsCommon.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeMethodInfoPtr__CreateMissingDebugShadersWarning_b__0_0_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000769 RID: 1897 RVA: 0x000242AC File Offset: 0x000224AC
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique()
				{
					Il2CppClassPointerStore<DebugDisplaySettingsCommon.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsCommon.WidgetFactory>.NativeClassPtr, "<>c");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsCommon.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr);
					DebugDisplaySettingsCommon.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsCommon.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr, "<>9");
					DebugDisplaySettingsCommon.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeFieldInfoPtr___9__0_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsCommon.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr, "<>9__0_0");
					DebugDisplaySettingsCommon.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsCommon.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr, 100664075);
					DebugDisplaySettingsCommon.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeMethodInfoPtr__CreateMissingDebugShadersWarning_b__0_0_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsCommon.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr, 100664076);
				}

				// Token: 0x0600076A RID: 1898 RVA: 0x00003CC3 File Offset: 0x00001EC3
				public ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170002BC RID: 700
				// (get) Token: 0x0600076B RID: 1899 RVA: 0x00024328 File Offset: 0x00022528
				// (set) Token: 0x0600076C RID: 1900 RVA: 0x00024353 File Offset: 0x00022553
				public unsafe static DebugDisplaySettingsCommon.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique __9
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsCommon.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsCommon.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsCommon.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170002BD RID: 701
				// (get) Token: 0x0600076D RID: 1901 RVA: 0x00024368 File Offset: 0x00022568
				// (set) Token: 0x0600076E RID: 1902 RVA: 0x00024393 File Offset: 0x00022593
				public unsafe static Func<bool> __9__0_0
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsCommon.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeFieldInfoPtr___9__0_0, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<bool>>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsCommon.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeFieldInfoPtr___9__0_0, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040005D2 RID: 1490
				private static readonly IntPtr NativeFieldInfoPtr___9;

				// Token: 0x040005D3 RID: 1491
				private static readonly IntPtr NativeFieldInfoPtr___9__0_0;

				// Token: 0x040005D4 RID: 1492
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040005D5 RID: 1493
				private static readonly IntPtr NativeMethodInfoPtr__CreateMissingDebugShadersWarning_b__0_0_Internal_Boolean_0;
			}
		}

		// Token: 0x02000075 RID: 117
		public class SettingsPanel : DebugDisplaySettingsPanel
		{
			// Token: 0x170002BF RID: 703
			// (get) Token: 0x0600076F RID: 1903 RVA: 0x000243A8 File Offset: 0x000225A8
			public unsafe override string PanelName
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726628, XrefRangeEnd = 726630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugDisplaySettingsCommon.SettingsPanel.NativeMethodInfoPtr_get_PanelName_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06000770 RID: 1904 RVA: 0x00024400 File Offset: 0x00022600
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 726779, RefRangeEnd = 726780, XrefRangeStart = 726630, XrefRangeEnd = 726779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SettingsPanel()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsCommon.SettingsPanel>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsCommon.SettingsPanel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000771 RID: 1905 RVA: 0x0002444C File Offset: 0x0002264C
			// Note: this type is marked as 'beforefieldinit'.
			static SettingsPanel()
			{
				Il2CppClassPointerStore<DebugDisplaySettingsCommon.SettingsPanel>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsCommon>.NativeClassPtr, "SettingsPanel");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsCommon.SettingsPanel>.NativeClassPtr);
				DebugDisplaySettingsCommon.SettingsPanel.NativeFieldInfoPtr_k_GoToSectionString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsCommon.SettingsPanel>.NativeClassPtr, "k_GoToSectionString");
				DebugDisplaySettingsCommon.SettingsPanel.NativeMethodInfoPtr_get_PanelName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsCommon.SettingsPanel>.NativeClassPtr, 100664077);
				DebugDisplaySettingsCommon.SettingsPanel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsCommon.SettingsPanel>.NativeClassPtr, 100664078);
			}

			// Token: 0x06000772 RID: 1906 RVA: 0x000244B3 File Offset: 0x000226B3
			public SettingsPanel(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002BE RID: 702
			// (get) Token: 0x06000773 RID: 1907 RVA: 0x000244BC File Offset: 0x000226BC
			// (set) Token: 0x06000774 RID: 1908 RVA: 0x000244DC File Offset: 0x000226DC
			public unsafe static string k_GoToSectionString
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsCommon.SettingsPanel.NativeFieldInfoPtr_k_GoToSectionString, (void*)(&intPtr));
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsCommon.SettingsPanel.NativeFieldInfoPtr_k_GoToSectionString, IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x040005D6 RID: 1494
			private static readonly IntPtr NativeFieldInfoPtr_k_GoToSectionString;

			// Token: 0x040005D7 RID: 1495
			private static readonly IntPtr NativeMethodInfoPtr_get_PanelName_Public_Virtual_get_String_0;

			// Token: 0x040005D8 RID: 1496
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x02000076 RID: 118
			[ObfuscatedName("UnityEngine.Rendering.Universal.DebugDisplaySettingsCommon/SettingsPanel/<>c")]
			[Serializable]
			public sealed class ObjectCompilerGeneratedNPrivateSealedObAcAcAcUnique : Object
			{
				// Token: 0x06000775 RID: 1909 RVA: 0x000244F4 File Offset: 0x000226F4
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedObAcAcAcUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsCommon.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedObAcAcAcUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsCommon.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedObAcAcAcUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000776 RID: 1910 RVA: 0x00024540 File Offset: 0x00022740
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726610, XrefRangeEnd = 726616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void __ctor_b__3_0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsCommon.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedObAcAcAcUnique.NativeMethodInfoPtr___ctor_b__3_0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000777 RID: 1911 RVA: 0x00024584 File Offset: 0x00022784
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726616, XrefRangeEnd = 726622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void __ctor_b__3_1()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsCommon.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedObAcAcAcUnique.NativeMethodInfoPtr___ctor_b__3_1_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000778 RID: 1912 RVA: 0x000245C8 File Offset: 0x000227C8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726622, XrefRangeEnd = 726628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void __ctor_b__3_2()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsCommon.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedObAcAcAcUnique.NativeMethodInfoPtr___ctor_b__3_2_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000779 RID: 1913 RVA: 0x0002460C File Offset: 0x0002280C
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedObAcAcAcUnique()
				{
					Il2CppClassPointerStore<DebugDisplaySettingsCommon.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedObAcAcAcUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsCommon.SettingsPanel>.NativeClassPtr, "<>c");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsCommon.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedObAcAcAcUnique>.NativeClassPtr);
					DebugDisplaySettingsCommon.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedObAcAcAcUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsCommon.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedObAcAcAcUnique>.NativeClassPtr, "<>9");
					DebugDisplaySettingsCommon.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedObAcAcAcUnique.NativeFieldInfoPtr___9__3_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsCommon.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedObAcAcAcUnique>.NativeClassPtr, "<>9__3_0");
					DebugDisplaySettingsCommon.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedObAcAcAcUnique.NativeFieldInfoPtr___9__3_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsCommon.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedObAcAcAcUnique>.NativeClassPtr, "<>9__3_1");
					DebugDisplaySettingsCommon.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedObAcAcAcUnique.NativeFieldInfoPtr___9__3_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsCommon.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedObAcAcAcUnique>.NativeClassPtr, "<>9__3_2");
					DebugDisplaySettingsCommon.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedObAcAcAcUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsCommon.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedObAcAcAcUnique>.NativeClassPtr, 100664080);
					DebugDisplaySettingsCommon.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedObAcAcAcUnique.NativeMethodInfoPtr___ctor_b__3_0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsCommon.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedObAcAcAcUnique>.NativeClassPtr, 100664081);
					DebugDisplaySettingsCommon.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedObAcAcAcUnique.NativeMethodInfoPtr___ctor_b__3_1_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsCommon.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedObAcAcAcUnique>.NativeClassPtr, 100664082);
					DebugDisplaySettingsCommon.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedObAcAcAcUnique.NativeMethodInfoPtr___ctor_b__3_2_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsCommon.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedObAcAcAcUnique>.NativeClassPtr, 100664083);
				}

				// Token: 0x0600077A RID: 1914 RVA: 0x00003CC3 File Offset: 0x00001EC3
				public ObjectCompilerGeneratedNPrivateSealedObAcAcAcUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170002C0 RID: 704
				// (get) Token: 0x0600077B RID: 1915 RVA: 0x000246D8 File Offset: 0x000228D8
				// (set) Token: 0x0600077C RID: 1916 RVA: 0x00024703 File Offset: 0x00022903
				public unsafe static DebugDisplaySettingsCommon.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedObAcAcAcUnique __9
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsCommon.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedObAcAcAcUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsCommon.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedObAcAcAcUnique>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsCommon.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedObAcAcAcUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170002C1 RID: 705
				// (get) Token: 0x0600077D RID: 1917 RVA: 0x00024718 File Offset: 0x00022918
				// (set) Token: 0x0600077E RID: 1918 RVA: 0x00024743 File Offset: 0x00022943
				public unsafe static Action __9__3_0
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsCommon.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedObAcAcAcUnique.NativeFieldInfoPtr___9__3_0, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsCommon.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedObAcAcAcUnique.NativeFieldInfoPtr___9__3_0, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170002C2 RID: 706
				// (get) Token: 0x0600077F RID: 1919 RVA: 0x00024758 File Offset: 0x00022958
				// (set) Token: 0x06000780 RID: 1920 RVA: 0x00024783 File Offset: 0x00022983
				public unsafe static Action __9__3_1
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsCommon.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedObAcAcAcUnique.NativeFieldInfoPtr___9__3_1, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsCommon.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedObAcAcAcUnique.NativeFieldInfoPtr___9__3_1, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170002C3 RID: 707
				// (get) Token: 0x06000781 RID: 1921 RVA: 0x00024798 File Offset: 0x00022998
				// (set) Token: 0x06000782 RID: 1922 RVA: 0x000247C3 File Offset: 0x000229C3
				public unsafe static Action __9__3_2
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsCommon.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedObAcAcAcUnique.NativeFieldInfoPtr___9__3_2, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsCommon.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedObAcAcAcUnique.NativeFieldInfoPtr___9__3_2, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040005D9 RID: 1497
				private static readonly IntPtr NativeFieldInfoPtr___9;

				// Token: 0x040005DA RID: 1498
				private static readonly IntPtr NativeFieldInfoPtr___9__3_0;

				// Token: 0x040005DB RID: 1499
				private static readonly IntPtr NativeFieldInfoPtr___9__3_1;

				// Token: 0x040005DC RID: 1500
				private static readonly IntPtr NativeFieldInfoPtr___9__3_2;

				// Token: 0x040005DD RID: 1501
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040005DE RID: 1502
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__3_0_Internal_Void_0;

				// Token: 0x040005DF RID: 1503
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__3_1_Internal_Void_0;

				// Token: 0x040005E0 RID: 1504
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__3_2_Internal_Void_0;
			}
		}
	}
}
