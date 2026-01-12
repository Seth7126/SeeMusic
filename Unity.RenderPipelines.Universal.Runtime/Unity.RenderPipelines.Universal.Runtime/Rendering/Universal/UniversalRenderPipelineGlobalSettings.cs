using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200017E RID: 382
	public class UniversalRenderPipelineGlobalSettings : RenderPipelineGlobalSettings
	{
		// Token: 0x060016E5 RID: 5861 RVA: 0x000637FC File Offset: 0x000619FC
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnBeforeSerialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060016E6 RID: 5862 RVA: 0x00063840 File Offset: 0x00061A40
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnAfterDeserialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x060016E7 RID: 5863 RVA: 0x00063884 File Offset: 0x00061A84
		public unsafe static UniversalRenderPipelineGlobalSettings instance
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 739152, RefRangeEnd = 739156, XrefRangeStart = 739129, XrefRangeEnd = 739152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr_get_instance_Public_Static_get_UniversalRenderPipelineGlobalSettings_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UniversalRenderPipelineGlobalSettings>(intPtr3) : null;
			}
		}

		// Token: 0x060016E8 RID: 5864 RVA: 0x000638CC File Offset: 0x00061ACC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 739156, XrefRangeEnd = 739179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UpdateGraphicsSettings(UniversalRenderPipelineGlobalSettings newSettings)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(newSettings);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr_UpdateGraphicsSettings_Internal_Static_Void_UniversalRenderPipelineGlobalSettings_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060016E9 RID: 5865 RVA: 0x00063918 File Offset: 0x00061B18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 739179, XrefRangeEnd = 739180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr_Reset_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000850 RID: 2128
		// (get) Token: 0x060016EA RID: 5866 RVA: 0x0006395C File Offset: 0x00061B5C
		public unsafe Il2CppStringArray renderingLayerNames
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 739181, RefRangeEnd = 739182, XrefRangeStart = 739180, XrefRangeEnd = 739181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr_get_renderingLayerNames_Private_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x060016EB RID: 5867 RVA: 0x000639B4 File Offset: 0x00061BB4
		public unsafe Il2CppStringArray prefixedRenderingLayerNames
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 739183, RefRangeEnd = 739184, XrefRangeStart = 739182, XrefRangeEnd = 739183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr_get_prefixedRenderingLayerNames_Private_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x060016EC RID: 5868 RVA: 0x00063A0C File Offset: 0x00061C0C
		public unsafe Il2CppStringArray renderingLayerMaskNames
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 739181, RefRangeEnd = 739182, XrefRangeStart = 739181, XrefRangeEnd = 739182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr_get_renderingLayerMaskNames_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x17000853 RID: 2131
		// (get) Token: 0x060016ED RID: 5869 RVA: 0x00063A64 File Offset: 0x00061C64
		public unsafe Il2CppStringArray prefixedRenderingLayerMaskNames
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 739183, RefRangeEnd = 739184, XrefRangeStart = 739183, XrefRangeEnd = 739184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr_get_prefixedRenderingLayerMaskNames_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x060016EE RID: 5870 RVA: 0x00063ABC File Offset: 0x00061CBC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 739229, RefRangeEnd = 739235, XrefRangeStart = 739184, XrefRangeEnd = 739229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateRenderingLayerNames()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr_UpdateRenderingLayerNames_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000854 RID: 2132
		// (get) Token: 0x060016EF RID: 5871 RVA: 0x00063B00 File Offset: 0x00061D00
		public unsafe Il2CppStringArray prefixedLightLayerNames
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 739235, XrefRangeEnd = 739236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr_get_prefixedLightLayerNames_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x17000855 RID: 2133
		// (get) Token: 0x060016F0 RID: 5872 RVA: 0x00063B58 File Offset: 0x00061D58
		public unsafe Il2CppStringArray lightLayerNames
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 739256, RefRangeEnd = 739257, XrefRangeStart = 739236, XrefRangeEnd = 739256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr_get_lightLayerNames_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x060016F1 RID: 5873 RVA: 0x00063BB0 File Offset: 0x00061DB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 739257, XrefRangeEnd = 739278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetRenderingLayerNames()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr_ResetRenderingLayerNames_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000856 RID: 2134
		// (get) Token: 0x060016F2 RID: 5874 RVA: 0x00063BF4 File Offset: 0x00061DF4
		// (set) Token: 0x060016F3 RID: 5875 RVA: 0x00063C44 File Offset: 0x00061E44
		public unsafe bool stripDebugVariants
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr_get_stripDebugVariants_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr_set_stripDebugVariants_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x060016F4 RID: 5876 RVA: 0x00063C98 File Offset: 0x00061E98
		// (set) Token: 0x060016F5 RID: 5877 RVA: 0x00063CE8 File Offset: 0x00061EE8
		public unsafe bool stripUnusedPostProcessingVariants
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr_get_stripUnusedPostProcessingVariants_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr_set_stripUnusedPostProcessingVariants_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x060016F6 RID: 5878 RVA: 0x00063D3C File Offset: 0x00061F3C
		// (set) Token: 0x060016F7 RID: 5879 RVA: 0x00063D8C File Offset: 0x00061F8C
		public unsafe bool stripUnusedVariants
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr_get_stripUnusedVariants_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr_set_stripUnusedVariants_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060016F8 RID: 5880 RVA: 0x00063DE0 File Offset: 0x00061FE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 739278, XrefRangeEnd = 739300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UniversalRenderPipelineGlobalSettings()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060016F9 RID: 5881 RVA: 0x00063E2C File Offset: 0x0006202C
		// Note: this type is marked as 'beforefieldinit'.
		static UniversalRenderPipelineGlobalSettings()
		{
			Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "UniversalRenderPipelineGlobalSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr);
			UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_k_AssetVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, "k_AssetVersion");
			UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_cachedInstance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, "cachedInstance");
			UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_defaultAssetName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, "defaultAssetName");
			UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_m_RenderingLayerNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, "m_RenderingLayerNames");
			UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_m_PrefixedRenderingLayerNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, "m_PrefixedRenderingLayerNames");
			UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_m_PrefixedLightLayerNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, "m_PrefixedLightLayerNames");
			UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_k_DefaultLightLayerNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, "k_DefaultLightLayerNames");
			UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_lightLayerName0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, "lightLayerName0");
			UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_lightLayerName1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, "lightLayerName1");
			UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_lightLayerName2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, "lightLayerName2");
			UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_lightLayerName3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, "lightLayerName3");
			UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_lightLayerName4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, "lightLayerName4");
			UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_lightLayerName5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, "lightLayerName5");
			UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_lightLayerName6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, "lightLayerName6");
			UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_lightLayerName7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, "lightLayerName7");
			UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_m_LightLayerNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, "m_LightLayerNames");
			UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_m_StripDebugVariants = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, "m_StripDebugVariants");
			UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_m_StripUnusedPostProcessingVariants = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, "m_StripUnusedPostProcessingVariants");
			UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_m_StripUnusedVariants = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, "m_StripUnusedVariants");
			UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_supportRuntimeDebugDisplay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, "supportRuntimeDebugDisplay");
			UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, 100665288);
			UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, 100665289);
			UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr_get_instance_Public_Static_get_UniversalRenderPipelineGlobalSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, 100665290);
			UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr_UpdateGraphicsSettings_Internal_Static_Void_UniversalRenderPipelineGlobalSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, 100665291);
			UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr_Reset_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, 100665292);
			UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr_get_renderingLayerNames_Private_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, 100665293);
			UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr_get_prefixedRenderingLayerNames_Private_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, 100665294);
			UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr_get_renderingLayerMaskNames_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, 100665295);
			UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr_get_prefixedRenderingLayerMaskNames_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, 100665296);
			UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr_UpdateRenderingLayerNames_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, 100665297);
			UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr_get_prefixedLightLayerNames_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, 100665298);
			UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr_get_lightLayerNames_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, 100665299);
			UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr_ResetRenderingLayerNames_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, 100665300);
			UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr_get_stripDebugVariants_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, 100665301);
			UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr_set_stripDebugVariants_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, 100665302);
			UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr_get_stripUnusedPostProcessingVariants_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, 100665303);
			UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr_set_stripUnusedPostProcessingVariants_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, 100665304);
			UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr_get_stripUnusedVariants_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, 100665305);
			UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr_set_stripUnusedVariants_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, 100665306);
			UniversalRenderPipelineGlobalSettings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineGlobalSettings>.NativeClassPtr, 100665307);
		}

		// Token: 0x060016FA RID: 5882 RVA: 0x0006417C File Offset: 0x0006237C
		public UniversalRenderPipelineGlobalSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x060016FB RID: 5883 RVA: 0x00064188 File Offset: 0x00062388
		// (set) Token: 0x060016FC RID: 5884 RVA: 0x000641B0 File Offset: 0x000623B0
		public unsafe int k_AssetVersion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_k_AssetVersion);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_k_AssetVersion)) = value;
			}
		}

		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x060016FD RID: 5885 RVA: 0x000641D4 File Offset: 0x000623D4
		// (set) Token: 0x060016FE RID: 5886 RVA: 0x000641FF File Offset: 0x000623FF
		public unsafe static UniversalRenderPipelineGlobalSettings cachedInstance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_cachedInstance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UniversalRenderPipelineGlobalSettings>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_cachedInstance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x060016FF RID: 5887 RVA: 0x00064214 File Offset: 0x00062414
		// (set) Token: 0x06001700 RID: 5888 RVA: 0x00064234 File Offset: 0x00062434
		public unsafe static string defaultAssetName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_defaultAssetName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_defaultAssetName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x06001701 RID: 5889 RVA: 0x0006424C File Offset: 0x0006244C
		// (set) Token: 0x06001702 RID: 5890 RVA: 0x00064280 File Offset: 0x00062480
		public unsafe Il2CppStringArray m_RenderingLayerNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_m_RenderingLayerNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_m_RenderingLayerNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x06001703 RID: 5891 RVA: 0x000642A8 File Offset: 0x000624A8
		// (set) Token: 0x06001704 RID: 5892 RVA: 0x000642DC File Offset: 0x000624DC
		public unsafe Il2CppStringArray m_PrefixedRenderingLayerNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_m_PrefixedRenderingLayerNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_m_PrefixedRenderingLayerNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x06001705 RID: 5893 RVA: 0x00064304 File Offset: 0x00062504
		// (set) Token: 0x06001706 RID: 5894 RVA: 0x00064338 File Offset: 0x00062538
		public unsafe Il2CppStringArray m_PrefixedLightLayerNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_m_PrefixedLightLayerNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_m_PrefixedLightLayerNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x06001707 RID: 5895 RVA: 0x00064360 File Offset: 0x00062560
		// (set) Token: 0x06001708 RID: 5896 RVA: 0x0006438B File Offset: 0x0006258B
		public unsafe static Il2CppStringArray k_DefaultLightLayerNames
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_k_DefaultLightLayerNames, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_k_DefaultLightLayerNames, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x06001709 RID: 5897 RVA: 0x000643A0 File Offset: 0x000625A0
		// (set) Token: 0x0600170A RID: 5898 RVA: 0x000643C9 File Offset: 0x000625C9
		public unsafe string lightLayerName0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_lightLayerName0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_lightLayerName0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x0600170B RID: 5899 RVA: 0x000643F0 File Offset: 0x000625F0
		// (set) Token: 0x0600170C RID: 5900 RVA: 0x00064419 File Offset: 0x00062619
		public unsafe string lightLayerName1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_lightLayerName1);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_lightLayerName1), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x0600170D RID: 5901 RVA: 0x00064440 File Offset: 0x00062640
		// (set) Token: 0x0600170E RID: 5902 RVA: 0x00064469 File Offset: 0x00062669
		public unsafe string lightLayerName2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_lightLayerName2);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_lightLayerName2), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x0600170F RID: 5903 RVA: 0x00064490 File Offset: 0x00062690
		// (set) Token: 0x06001710 RID: 5904 RVA: 0x000644B9 File Offset: 0x000626B9
		public unsafe string lightLayerName3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_lightLayerName3);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_lightLayerName3), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x06001711 RID: 5905 RVA: 0x000644E0 File Offset: 0x000626E0
		// (set) Token: 0x06001712 RID: 5906 RVA: 0x00064509 File Offset: 0x00062709
		public unsafe string lightLayerName4
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_lightLayerName4);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_lightLayerName4), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x06001713 RID: 5907 RVA: 0x00064530 File Offset: 0x00062730
		// (set) Token: 0x06001714 RID: 5908 RVA: 0x00064559 File Offset: 0x00062759
		public unsafe string lightLayerName5
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_lightLayerName5);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_lightLayerName5), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x06001715 RID: 5909 RVA: 0x00064580 File Offset: 0x00062780
		// (set) Token: 0x06001716 RID: 5910 RVA: 0x000645A9 File Offset: 0x000627A9
		public unsafe string lightLayerName6
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_lightLayerName6);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_lightLayerName6), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000849 RID: 2121
		// (get) Token: 0x06001717 RID: 5911 RVA: 0x000645D0 File Offset: 0x000627D0
		// (set) Token: 0x06001718 RID: 5912 RVA: 0x000645F9 File Offset: 0x000627F9
		public unsafe string lightLayerName7
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_lightLayerName7);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_lightLayerName7), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700084A RID: 2122
		// (get) Token: 0x06001719 RID: 5913 RVA: 0x00064620 File Offset: 0x00062820
		// (set) Token: 0x0600171A RID: 5914 RVA: 0x00064654 File Offset: 0x00062854
		public unsafe Il2CppStringArray m_LightLayerNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_m_LightLayerNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_m_LightLayerNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x0600171B RID: 5915 RVA: 0x0006467C File Offset: 0x0006287C
		// (set) Token: 0x0600171C RID: 5916 RVA: 0x000646A4 File Offset: 0x000628A4
		public unsafe bool m_StripDebugVariants
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_m_StripDebugVariants);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_m_StripDebugVariants)) = value;
			}
		}

		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x0600171D RID: 5917 RVA: 0x000646C8 File Offset: 0x000628C8
		// (set) Token: 0x0600171E RID: 5918 RVA: 0x000646F0 File Offset: 0x000628F0
		public unsafe bool m_StripUnusedPostProcessingVariants
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_m_StripUnusedPostProcessingVariants);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_m_StripUnusedPostProcessingVariants)) = value;
			}
		}

		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x0600171F RID: 5919 RVA: 0x00064714 File Offset: 0x00062914
		// (set) Token: 0x06001720 RID: 5920 RVA: 0x0006473C File Offset: 0x0006293C
		public unsafe bool m_StripUnusedVariants
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_m_StripUnusedVariants);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_m_StripUnusedVariants)) = value;
			}
		}

		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x06001721 RID: 5921 RVA: 0x00064760 File Offset: 0x00062960
		// (set) Token: 0x06001722 RID: 5922 RVA: 0x00064788 File Offset: 0x00062988
		public unsafe bool supportRuntimeDebugDisplay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_supportRuntimeDebugDisplay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineGlobalSettings.NativeFieldInfoPtr_supportRuntimeDebugDisplay)) = value;
			}
		}

		// Token: 0x0400105F RID: 4191
		private static readonly IntPtr NativeFieldInfoPtr_k_AssetVersion;

		// Token: 0x04001060 RID: 4192
		private static readonly IntPtr NativeFieldInfoPtr_cachedInstance;

		// Token: 0x04001061 RID: 4193
		private static readonly IntPtr NativeFieldInfoPtr_defaultAssetName;

		// Token: 0x04001062 RID: 4194
		private static readonly IntPtr NativeFieldInfoPtr_m_RenderingLayerNames;

		// Token: 0x04001063 RID: 4195
		private static readonly IntPtr NativeFieldInfoPtr_m_PrefixedRenderingLayerNames;

		// Token: 0x04001064 RID: 4196
		private static readonly IntPtr NativeFieldInfoPtr_m_PrefixedLightLayerNames;

		// Token: 0x04001065 RID: 4197
		private static readonly IntPtr NativeFieldInfoPtr_k_DefaultLightLayerNames;

		// Token: 0x04001066 RID: 4198
		private static readonly IntPtr NativeFieldInfoPtr_lightLayerName0;

		// Token: 0x04001067 RID: 4199
		private static readonly IntPtr NativeFieldInfoPtr_lightLayerName1;

		// Token: 0x04001068 RID: 4200
		private static readonly IntPtr NativeFieldInfoPtr_lightLayerName2;

		// Token: 0x04001069 RID: 4201
		private static readonly IntPtr NativeFieldInfoPtr_lightLayerName3;

		// Token: 0x0400106A RID: 4202
		private static readonly IntPtr NativeFieldInfoPtr_lightLayerName4;

		// Token: 0x0400106B RID: 4203
		private static readonly IntPtr NativeFieldInfoPtr_lightLayerName5;

		// Token: 0x0400106C RID: 4204
		private static readonly IntPtr NativeFieldInfoPtr_lightLayerName6;

		// Token: 0x0400106D RID: 4205
		private static readonly IntPtr NativeFieldInfoPtr_lightLayerName7;

		// Token: 0x0400106E RID: 4206
		private static readonly IntPtr NativeFieldInfoPtr_m_LightLayerNames;

		// Token: 0x0400106F RID: 4207
		private static readonly IntPtr NativeFieldInfoPtr_m_StripDebugVariants;

		// Token: 0x04001070 RID: 4208
		private static readonly IntPtr NativeFieldInfoPtr_m_StripUnusedPostProcessingVariants;

		// Token: 0x04001071 RID: 4209
		private static readonly IntPtr NativeFieldInfoPtr_m_StripUnusedVariants;

		// Token: 0x04001072 RID: 4210
		private static readonly IntPtr NativeFieldInfoPtr_supportRuntimeDebugDisplay;

		// Token: 0x04001073 RID: 4211
		private static readonly IntPtr NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0;

		// Token: 0x04001074 RID: 4212
		private static readonly IntPtr NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0;

		// Token: 0x04001075 RID: 4213
		private static readonly IntPtr NativeMethodInfoPtr_get_instance_Public_Static_get_UniversalRenderPipelineGlobalSettings_0;

		// Token: 0x04001076 RID: 4214
		private static readonly IntPtr NativeMethodInfoPtr_UpdateGraphicsSettings_Internal_Static_Void_UniversalRenderPipelineGlobalSettings_0;

		// Token: 0x04001077 RID: 4215
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Private_Void_0;

		// Token: 0x04001078 RID: 4216
		private static readonly IntPtr NativeMethodInfoPtr_get_renderingLayerNames_Private_get_Il2CppStringArray_0;

		// Token: 0x04001079 RID: 4217
		private static readonly IntPtr NativeMethodInfoPtr_get_prefixedRenderingLayerNames_Private_get_Il2CppStringArray_0;

		// Token: 0x0400107A RID: 4218
		private static readonly IntPtr NativeMethodInfoPtr_get_renderingLayerMaskNames_Public_get_Il2CppStringArray_0;

		// Token: 0x0400107B RID: 4219
		private static readonly IntPtr NativeMethodInfoPtr_get_prefixedRenderingLayerMaskNames_Public_get_Il2CppStringArray_0;

		// Token: 0x0400107C RID: 4220
		private static readonly IntPtr NativeMethodInfoPtr_UpdateRenderingLayerNames_Internal_Void_0;

		// Token: 0x0400107D RID: 4221
		private static readonly IntPtr NativeMethodInfoPtr_get_prefixedLightLayerNames_Public_get_Il2CppStringArray_0;

		// Token: 0x0400107E RID: 4222
		private static readonly IntPtr NativeMethodInfoPtr_get_lightLayerNames_Public_get_Il2CppStringArray_0;

		// Token: 0x0400107F RID: 4223
		private static readonly IntPtr NativeMethodInfoPtr_ResetRenderingLayerNames_Internal_Void_0;

		// Token: 0x04001080 RID: 4224
		private static readonly IntPtr NativeMethodInfoPtr_get_stripDebugVariants_Public_get_Boolean_0;

		// Token: 0x04001081 RID: 4225
		private static readonly IntPtr NativeMethodInfoPtr_set_stripDebugVariants_Public_set_Void_Boolean_0;

		// Token: 0x04001082 RID: 4226
		private static readonly IntPtr NativeMethodInfoPtr_get_stripUnusedPostProcessingVariants_Public_get_Boolean_0;

		// Token: 0x04001083 RID: 4227
		private static readonly IntPtr NativeMethodInfoPtr_set_stripUnusedPostProcessingVariants_Public_set_Void_Boolean_0;

		// Token: 0x04001084 RID: 4228
		private static readonly IntPtr NativeMethodInfoPtr_get_stripUnusedVariants_Public_get_Boolean_0;

		// Token: 0x04001085 RID: 4229
		private static readonly IntPtr NativeMethodInfoPtr_set_stripUnusedVariants_Public_set_Void_Boolean_0;

		// Token: 0x04001086 RID: 4230
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
