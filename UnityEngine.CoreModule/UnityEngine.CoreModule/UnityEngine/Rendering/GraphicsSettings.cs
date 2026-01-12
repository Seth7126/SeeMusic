using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace UnityEngine.Rendering
{
	// Token: 0x0200083F RID: 2111
	public sealed class GraphicsSettings : Object
	{
		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x06002A96 RID: 10902 RVA: 0x00087D20 File Offset: 0x00085F20
		// (set) Token: 0x06002A97 RID: 10903 RVA: 0x00087D64 File Offset: 0x00085F64
		public unsafe static bool lightsUseLinearIntensity
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 841451, RefRangeEnd = 841458, XrefRangeStart = 841449, XrefRangeEnd = 841451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsSettings.NativeMethodInfoPtr_get_lightsUseLinearIntensity_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 841460, RefRangeEnd = 841461, XrefRangeStart = 841458, XrefRangeEnd = 841460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsSettings.NativeMethodInfoPtr_set_lightsUseLinearIntensity_Public_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x06002AB3 RID: 10931 RVA: 0x000886F6 File Offset: 0x000868F6
		// (set) Token: 0x06002A98 RID: 10904 RVA: 0x00087DAC File Offset: 0x00085FAC
		public unsafe static bool lightsUseColorTemperature
		{
			get
			{
				return GraphicsSettings.get_lightsUseColorTemperatureDelegateField();
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 841463, RefRangeEnd = 841464, XrefRangeStart = 841461, XrefRangeEnd = 841463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsSettings.NativeMethodInfoPtr_set_lightsUseColorTemperature_Public_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x06002AB4 RID: 10932 RVA: 0x00088702 File Offset: 0x00086902
		// (set) Token: 0x06002A99 RID: 10905 RVA: 0x00087DF4 File Offset: 0x00085FF4
		public unsafe static uint defaultRenderingLayerMask
		{
			get
			{
				return GraphicsSettings.get_defaultRenderingLayerMaskDelegateField();
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 841466, RefRangeEnd = 841467, XrefRangeStart = 841464, XrefRangeEnd = 841466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsSettings.NativeMethodInfoPtr_set_defaultRenderingLayerMask_Public_Static_set_Void_UInt32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x06002AB5 RID: 10933 RVA: 0x0008870E File Offset: 0x0008690E
		// (set) Token: 0x06002A9A RID: 10906 RVA: 0x00087E3C File Offset: 0x0008603C
		public unsafe static bool useScriptableRenderPipelineBatching
		{
			get
			{
				return GraphicsSettings.get_useScriptableRenderPipelineBatchingDelegateField();
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 841469, RefRangeEnd = 841470, XrefRangeStart = 841467, XrefRangeEnd = 841469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsSettings.NativeMethodInfoPtr_set_useScriptableRenderPipelineBatching_Public_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002A9B RID: 10907 RVA: 0x00087E84 File Offset: 0x00086084
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 841472, RefRangeEnd = 841473, XrefRangeStart = 841470, XrefRangeEnd = 841472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasShaderDefine(GraphicsTier tier, BuiltinShaderDefine defineHash)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref tier;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defineHash;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsSettings.NativeMethodInfoPtr_HasShaderDefine_Public_Static_Boolean_GraphicsTier_BuiltinShaderDefine_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002A9C RID: 10908 RVA: 0x00087EEC File Offset: 0x000860EC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 841479, RefRangeEnd = 841482, XrefRangeStart = 841473, XrefRangeEnd = 841479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasShaderDefine(BuiltinShaderDefine defineHash)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref defineHash;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsSettings.NativeMethodInfoPtr_HasShaderDefine_Public_Static_Boolean_BuiltinShaderDefine_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x06002A9D RID: 10909 RVA: 0x00087F40 File Offset: 0x00086140
		public unsafe static ScriptableObject INTERNAL_currentRenderPipeline
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 841482, XrefRangeEnd = 841484, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsSettings.NativeMethodInfoPtr_get_INTERNAL_currentRenderPipeline_Private_Static_get_ScriptableObject_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ScriptableObject>(intPtr3) : null;
			}
		}

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x06002A9E RID: 10910 RVA: 0x00087F88 File Offset: 0x00086188
		public unsafe static RenderPipelineAsset currentRenderPipeline
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 841487, RefRangeEnd = 841489, XrefRangeStart = 841484, XrefRangeEnd = 841487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsSettings.NativeMethodInfoPtr_get_currentRenderPipeline_Public_Static_get_RenderPipelineAsset_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderPipelineAsset>(intPtr3) : null;
			}
		}

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x06002A9F RID: 10911 RVA: 0x00087FD0 File Offset: 0x000861D0
		// (set) Token: 0x06002AA0 RID: 10912 RVA: 0x00088018 File Offset: 0x00086218
		public unsafe static RenderPipelineAsset renderPipelineAsset
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 841492, RefRangeEnd = 841494, XrefRangeStart = 841489, XrefRangeEnd = 841492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsSettings.NativeMethodInfoPtr_get_renderPipelineAsset_Public_Static_get_RenderPipelineAsset_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderPipelineAsset>(intPtr3) : null;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 841496, RefRangeEnd = 841498, XrefRangeStart = 841494, XrefRangeEnd = 841496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsSettings.NativeMethodInfoPtr_set_renderPipelineAsset_Public_Static_set_Void_RenderPipelineAsset_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x06002AA1 RID: 10913 RVA: 0x00088064 File Offset: 0x00086264
		// (set) Token: 0x06002AA2 RID: 10914 RVA: 0x000880AC File Offset: 0x000862AC
		public unsafe static ScriptableObject INTERNAL_defaultRenderPipeline
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 841498, XrefRangeEnd = 841500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsSettings.NativeMethodInfoPtr_get_INTERNAL_defaultRenderPipeline_Private_Static_get_ScriptableObject_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ScriptableObject>(intPtr3) : null;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 841496, RefRangeEnd = 841498, XrefRangeStart = 841496, XrefRangeEnd = 841498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsSettings.NativeMethodInfoPtr_set_INTERNAL_defaultRenderPipeline_Private_Static_set_Void_ScriptableObject_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x06002AA3 RID: 10915 RVA: 0x000880F8 File Offset: 0x000862F8
		// (set) Token: 0x06002AA4 RID: 10916 RVA: 0x00088140 File Offset: 0x00086340
		public unsafe static RenderPipelineAsset defaultRenderPipeline
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 841492, RefRangeEnd = 841494, XrefRangeStart = 841492, XrefRangeEnd = 841494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsSettings.NativeMethodInfoPtr_get_defaultRenderPipeline_Public_Static_get_RenderPipelineAsset_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderPipelineAsset>(intPtr3) : null;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 841496, RefRangeEnd = 841498, XrefRangeStart = 841496, XrefRangeEnd = 841498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsSettings.NativeMethodInfoPtr_set_defaultRenderPipeline_Public_Static_set_Void_RenderPipelineAsset_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002AA5 RID: 10917 RVA: 0x0008818C File Offset: 0x0008638C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 841506, RefRangeEnd = 841507, XrefRangeStart = 841500, XrefRangeEnd = 841506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterRenderPipelineSettings<T>(RenderPipelineGlobalSettings settings) where T : RenderPipeline
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(settings);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsSettings.MethodInfoStoreGeneric_RegisterRenderPipelineSettings_Public_Static_Void_RenderPipelineGlobalSettings_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002AA6 RID: 10918 RVA: 0x000881D8 File Offset: 0x000863D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 841509, RefRangeEnd = 841510, XrefRangeStart = 841507, XrefRangeEnd = 841509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterRenderPipeline(string renderpipelineName, Object settings)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(renderpipelineName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(settings);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsSettings.NativeMethodInfoPtr_RegisterRenderPipeline_Private_Static_Void_String_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002AA7 RID: 10919 RVA: 0x0008823C File Offset: 0x0008643C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 841516, RefRangeEnd = 841517, XrefRangeStart = 841510, XrefRangeEnd = 841516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UnregisterRenderPipelineSettings<T>() where T : RenderPipeline
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsSettings.MethodInfoStoreGeneric_UnregisterRenderPipelineSettings_Public_Static_Void_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002AA8 RID: 10920 RVA: 0x00088270 File Offset: 0x00086470
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 841519, RefRangeEnd = 841520, XrefRangeStart = 841517, XrefRangeEnd = 841519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UnregisterRenderPipeline(string renderpipelineName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(renderpipelineName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsSettings.NativeMethodInfoPtr_UnregisterRenderPipeline_Private_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002AA9 RID: 10921 RVA: 0x000882BC File Offset: 0x000864BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 841526, RefRangeEnd = 841528, XrefRangeStart = 841520, XrefRangeEnd = 841526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RenderPipelineGlobalSettings GetSettingsForRenderPipeline<T>() where T : RenderPipeline
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsSettings.MethodInfoStoreGeneric_GetSettingsForRenderPipeline_Public_Static_RenderPipelineGlobalSettings_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderPipelineGlobalSettings>(intPtr3) : null;
		}

		// Token: 0x06002AAA RID: 10922 RVA: 0x00088304 File Offset: 0x00086504
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 841530, RefRangeEnd = 841531, XrefRangeStart = 841528, XrefRangeEnd = 841530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object GetSettingsForRenderPipeline(string renderpipelineName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(renderpipelineName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsSettings.NativeMethodInfoPtr_GetSettingsForRenderPipeline_Private_Static_Object_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06002AAB RID: 10923 RVA: 0x00088364 File Offset: 0x00086564
		// Note: this type is marked as 'beforefieldinit'.
		static GraphicsSettings()
		{
			Il2CppClassPointerStore<GraphicsSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "GraphicsSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GraphicsSettings>.NativeClassPtr);
			GraphicsSettings.NativeMethodInfoPtr_get_lightsUseLinearIntensity_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsSettings>.NativeClassPtr, 100666413);
			GraphicsSettings.NativeMethodInfoPtr_set_lightsUseLinearIntensity_Public_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsSettings>.NativeClassPtr, 100666414);
			GraphicsSettings.NativeMethodInfoPtr_set_lightsUseColorTemperature_Public_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsSettings>.NativeClassPtr, 100666415);
			GraphicsSettings.NativeMethodInfoPtr_set_defaultRenderingLayerMask_Public_Static_set_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsSettings>.NativeClassPtr, 100666416);
			GraphicsSettings.NativeMethodInfoPtr_set_useScriptableRenderPipelineBatching_Public_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsSettings>.NativeClassPtr, 100666417);
			GraphicsSettings.NativeMethodInfoPtr_HasShaderDefine_Public_Static_Boolean_GraphicsTier_BuiltinShaderDefine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsSettings>.NativeClassPtr, 100666418);
			GraphicsSettings.NativeMethodInfoPtr_HasShaderDefine_Public_Static_Boolean_BuiltinShaderDefine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsSettings>.NativeClassPtr, 100666419);
			GraphicsSettings.NativeMethodInfoPtr_get_INTERNAL_currentRenderPipeline_Private_Static_get_ScriptableObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsSettings>.NativeClassPtr, 100666420);
			GraphicsSettings.NativeMethodInfoPtr_get_currentRenderPipeline_Public_Static_get_RenderPipelineAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsSettings>.NativeClassPtr, 100666421);
			GraphicsSettings.NativeMethodInfoPtr_get_renderPipelineAsset_Public_Static_get_RenderPipelineAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsSettings>.NativeClassPtr, 100666422);
			GraphicsSettings.NativeMethodInfoPtr_set_renderPipelineAsset_Public_Static_set_Void_RenderPipelineAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsSettings>.NativeClassPtr, 100666423);
			GraphicsSettings.NativeMethodInfoPtr_get_INTERNAL_defaultRenderPipeline_Private_Static_get_ScriptableObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsSettings>.NativeClassPtr, 100666424);
			GraphicsSettings.NativeMethodInfoPtr_set_INTERNAL_defaultRenderPipeline_Private_Static_set_Void_ScriptableObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsSettings>.NativeClassPtr, 100666425);
			GraphicsSettings.NativeMethodInfoPtr_get_defaultRenderPipeline_Public_Static_get_RenderPipelineAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsSettings>.NativeClassPtr, 100666426);
			GraphicsSettings.NativeMethodInfoPtr_set_defaultRenderPipeline_Public_Static_set_Void_RenderPipelineAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsSettings>.NativeClassPtr, 100666427);
			GraphicsSettings.NativeMethodInfoPtr_RegisterRenderPipelineSettings_Public_Static_Void_RenderPipelineGlobalSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsSettings>.NativeClassPtr, 100666428);
			GraphicsSettings.NativeMethodInfoPtr_RegisterRenderPipeline_Private_Static_Void_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsSettings>.NativeClassPtr, 100666429);
			GraphicsSettings.NativeMethodInfoPtr_UnregisterRenderPipelineSettings_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsSettings>.NativeClassPtr, 100666430);
			GraphicsSettings.NativeMethodInfoPtr_UnregisterRenderPipeline_Private_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsSettings>.NativeClassPtr, 100666431);
			GraphicsSettings.NativeMethodInfoPtr_GetSettingsForRenderPipeline_Public_Static_RenderPipelineGlobalSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsSettings>.NativeClassPtr, 100666432);
			GraphicsSettings.NativeMethodInfoPtr_GetSettingsForRenderPipeline_Private_Static_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsSettings>.NativeClassPtr, 100666433);
			GraphicsSettings.get_transparencySortModeDelegateField = IL2CPP.ResolveICall<GraphicsSettings.get_transparencySortModeDelegate>("UnityEngine.Rendering.GraphicsSettings::get_transparencySortMode");
			GraphicsSettings.set_transparencySortModeDelegateField = IL2CPP.ResolveICall<GraphicsSettings.set_transparencySortModeDelegate>("UnityEngine.Rendering.GraphicsSettings::set_transparencySortMode");
			GraphicsSettings.get_realtimeDirectRectangularAreaLightsDelegateField = IL2CPP.ResolveICall<GraphicsSettings.get_realtimeDirectRectangularAreaLightsDelegate>("UnityEngine.Rendering.GraphicsSettings::get_realtimeDirectRectangularAreaLights");
			GraphicsSettings.set_realtimeDirectRectangularAreaLightsDelegateField = IL2CPP.ResolveICall<GraphicsSettings.set_realtimeDirectRectangularAreaLightsDelegate>("UnityEngine.Rendering.GraphicsSettings::set_realtimeDirectRectangularAreaLights");
			GraphicsSettings.get_lightsUseColorTemperatureDelegateField = IL2CPP.ResolveICall<GraphicsSettings.get_lightsUseColorTemperatureDelegate>("UnityEngine.Rendering.GraphicsSettings::get_lightsUseColorTemperature");
			GraphicsSettings.get_defaultRenderingLayerMaskDelegateField = IL2CPP.ResolveICall<GraphicsSettings.get_defaultRenderingLayerMaskDelegate>("UnityEngine.Rendering.GraphicsSettings::get_defaultRenderingLayerMask");
			GraphicsSettings.get_useScriptableRenderPipelineBatchingDelegateField = IL2CPP.ResolveICall<GraphicsSettings.get_useScriptableRenderPipelineBatchingDelegate>("UnityEngine.Rendering.GraphicsSettings::get_useScriptableRenderPipelineBatching");
			GraphicsSettings.get_logWhenShaderIsCompiledDelegateField = IL2CPP.ResolveICall<GraphicsSettings.get_logWhenShaderIsCompiledDelegate>("UnityEngine.Rendering.GraphicsSettings::get_logWhenShaderIsCompiled");
			GraphicsSettings.set_logWhenShaderIsCompiledDelegateField = IL2CPP.ResolveICall<GraphicsSettings.set_logWhenShaderIsCompiledDelegate>("UnityEngine.Rendering.GraphicsSettings::set_logWhenShaderIsCompiled");
			GraphicsSettings.get_disableBuiltinCustomRenderTextureUpdateDelegateField = IL2CPP.ResolveICall<GraphicsSettings.get_disableBuiltinCustomRenderTextureUpdateDelegate>("UnityEngine.Rendering.GraphicsSettings::get_disableBuiltinCustomRenderTextureUpdate");
			GraphicsSettings.set_disableBuiltinCustomRenderTextureUpdateDelegateField = IL2CPP.ResolveICall<GraphicsSettings.set_disableBuiltinCustomRenderTextureUpdateDelegate>("UnityEngine.Rendering.GraphicsSettings::set_disableBuiltinCustomRenderTextureUpdate");
			GraphicsSettings.get_videoShadersIncludeModeDelegateField = IL2CPP.ResolveICall<GraphicsSettings.get_videoShadersIncludeModeDelegate>("UnityEngine.Rendering.GraphicsSettings::get_videoShadersIncludeMode");
			GraphicsSettings.GetAllConfiguredRenderPipelinesDelegateField = IL2CPP.ResolveICall<GraphicsSettings.GetAllConfiguredRenderPipelinesDelegate>("UnityEngine.Rendering.GraphicsSettings::GetAllConfiguredRenderPipelines");
			GraphicsSettings.GetGraphicsSettingsDelegateField = IL2CPP.ResolveICall<GraphicsSettings.GetGraphicsSettingsDelegate>("UnityEngine.Rendering.GraphicsSettings::GetGraphicsSettings");
			GraphicsSettings.SetShaderModeDelegateField = IL2CPP.ResolveICall<GraphicsSettings.SetShaderModeDelegate>("UnityEngine.Rendering.GraphicsSettings::SetShaderMode");
			GraphicsSettings.GetShaderModeDelegateField = IL2CPP.ResolveICall<GraphicsSettings.GetShaderModeDelegate>("UnityEngine.Rendering.GraphicsSettings::GetShaderMode");
			GraphicsSettings.SetCustomShaderDelegateField = IL2CPP.ResolveICall<GraphicsSettings.SetCustomShaderDelegate>("UnityEngine.Rendering.GraphicsSettings::SetCustomShader");
			GraphicsSettings.GetCustomShaderDelegateField = IL2CPP.ResolveICall<GraphicsSettings.GetCustomShaderDelegate>("UnityEngine.Rendering.GraphicsSettings::GetCustomShader");
			GraphicsSettings.get_cameraRelativeLightCullingDelegateField = IL2CPP.ResolveICall<GraphicsSettings.get_cameraRelativeLightCullingDelegate>("UnityEngine.Rendering.GraphicsSettings::get_cameraRelativeLightCulling");
			GraphicsSettings.set_cameraRelativeLightCullingDelegateField = IL2CPP.ResolveICall<GraphicsSettings.set_cameraRelativeLightCullingDelegate>("UnityEngine.Rendering.GraphicsSettings::set_cameraRelativeLightCulling");
			GraphicsSettings.get_cameraRelativeShadowCullingDelegateField = IL2CPP.ResolveICall<GraphicsSettings.get_cameraRelativeShadowCullingDelegate>("UnityEngine.Rendering.GraphicsSettings::get_cameraRelativeShadowCulling");
			GraphicsSettings.set_cameraRelativeShadowCullingDelegateField = IL2CPP.ResolveICall<GraphicsSettings.set_cameraRelativeShadowCullingDelegate>("UnityEngine.Rendering.GraphicsSettings::set_cameraRelativeShadowCulling");
			GraphicsSettings.get_transparencySortAxis_InjectedDelegateField = IL2CPP.ResolveICall<GraphicsSettings.get_transparencySortAxis_InjectedDelegate>("UnityEngine.Rendering.GraphicsSettings::get_transparencySortAxis_Injected");
			GraphicsSettings.set_transparencySortAxis_InjectedDelegateField = IL2CPP.ResolveICall<GraphicsSettings.set_transparencySortAxis_InjectedDelegate>("UnityEngine.Rendering.GraphicsSettings::set_transparencySortAxis_Injected");
		}

		// Token: 0x06002AAC RID: 10924 RVA: 0x0001B9E9 File Offset: 0x00019BE9
		public GraphicsSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x06002AAD RID: 10925 RVA: 0x000886A0 File Offset: 0x000868A0
		// (set) Token: 0x06002AAE RID: 10926 RVA: 0x000886AC File Offset: 0x000868AC
		public static TransparencySortMode transparencySortMode
		{
			get
			{
				return GraphicsSettings.get_transparencySortModeDelegateField();
			}
			set
			{
				GraphicsSettings.set_transparencySortModeDelegateField(value);
			}
		}

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x06002AAF RID: 10927 RVA: 0x000886BC File Offset: 0x000868BC
		// (set) Token: 0x06002AB0 RID: 10928 RVA: 0x000886D1 File Offset: 0x000868D1
		public static Vector3 transparencySortAxis
		{
			get
			{
				Vector3 vector;
				GraphicsSettings.get_transparencySortAxis_Injected(out vector);
				return vector;
			}
			set
			{
				GraphicsSettings.set_transparencySortAxis_Injected(ref value);
			}
		}

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x06002AB1 RID: 10929 RVA: 0x000886DA File Offset: 0x000868DA
		// (set) Token: 0x06002AB2 RID: 10930 RVA: 0x000886E6 File Offset: 0x000868E6
		public static bool realtimeDirectRectangularAreaLights
		{
			get
			{
				return GraphicsSettings.get_realtimeDirectRectangularAreaLightsDelegateField();
			}
			set
			{
				GraphicsSettings.set_realtimeDirectRectangularAreaLightsDelegateField(value);
			}
		}

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x06002AB6 RID: 10934 RVA: 0x0008871A File Offset: 0x0008691A
		// (set) Token: 0x06002AB7 RID: 10935 RVA: 0x00088726 File Offset: 0x00086926
		public static bool logWhenShaderIsCompiled
		{
			get
			{
				return GraphicsSettings.get_logWhenShaderIsCompiledDelegateField();
			}
			set
			{
				GraphicsSettings.set_logWhenShaderIsCompiledDelegateField(value);
			}
		}

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x06002AB8 RID: 10936 RVA: 0x00088736 File Offset: 0x00086936
		// (set) Token: 0x06002AB9 RID: 10937 RVA: 0x00088742 File Offset: 0x00086942
		public static bool disableBuiltinCustomRenderTextureUpdate
		{
			get
			{
				return GraphicsSettings.get_disableBuiltinCustomRenderTextureUpdateDelegateField();
			}
			set
			{
				GraphicsSettings.set_disableBuiltinCustomRenderTextureUpdateDelegateField(value);
			}
		}

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x06002ABA RID: 10938 RVA: 0x00088752 File Offset: 0x00086952
		public static VideoShadersIncludeMode videoShadersIncludeMode
		{
			get
			{
				return GraphicsSettings.get_videoShadersIncludeModeDelegateField();
			}
		}

		// Token: 0x06002ABB RID: 10939 RVA: 0x00088760 File Offset: 0x00086960
		public static Il2CppReferenceArray<ScriptableObject> GetAllConfiguredRenderPipelines()
		{
			IntPtr intPtr = GraphicsSettings.GetAllConfiguredRenderPipelinesDelegateField();
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ScriptableObject>>(intPtr2) : null;
		}

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x06002ABC RID: 10940 RVA: 0x0000386C File Offset: 0x00001A6C
		public static Il2CppReferenceArray<RenderPipelineAsset> allConfiguredRenderPipelines
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x06002ABD RID: 10941 RVA: 0x00088790 File Offset: 0x00086990
		public static Object GetGraphicsSettings()
		{
			IntPtr intPtr = GraphicsSettings.GetGraphicsSettingsDelegateField();
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
		}

		// Token: 0x06002ABE RID: 10942 RVA: 0x000887BF File Offset: 0x000869BF
		public static void SetShaderMode(BuiltinShaderType type, BuiltinShaderMode mode)
		{
			GraphicsSettings.SetShaderModeDelegateField(type, mode);
		}

		// Token: 0x06002ABF RID: 10943 RVA: 0x000887D3 File Offset: 0x000869D3
		public static BuiltinShaderMode GetShaderMode(BuiltinShaderType type)
		{
			return GraphicsSettings.GetShaderModeDelegateField(type);
		}

		// Token: 0x06002AC0 RID: 10944 RVA: 0x000887E3 File Offset: 0x000869E3
		public static void SetCustomShader(BuiltinShaderType type, Shader shader)
		{
			GraphicsSettings.SetCustomShaderDelegateField(type, IL2CPP.Il2CppObjectBaseToPtr(shader));
		}

		// Token: 0x06002AC1 RID: 10945 RVA: 0x000887FC File Offset: 0x000869FC
		public static Shader GetCustomShader(BuiltinShaderType type)
		{
			IntPtr intPtr = GraphicsSettings.GetCustomShaderDelegateField(type);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
		}

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x06002AC2 RID: 10946 RVA: 0x0008882F File Offset: 0x00086A2F
		// (set) Token: 0x06002AC3 RID: 10947 RVA: 0x0008883B File Offset: 0x00086A3B
		public static bool cameraRelativeLightCulling
		{
			get
			{
				return GraphicsSettings.get_cameraRelativeLightCullingDelegateField();
			}
			set
			{
				GraphicsSettings.set_cameraRelativeLightCullingDelegateField(value);
			}
		}

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x06002AC4 RID: 10948 RVA: 0x0008884B File Offset: 0x00086A4B
		// (set) Token: 0x06002AC5 RID: 10949 RVA: 0x00088857 File Offset: 0x00086A57
		public static bool cameraRelativeShadowCulling
		{
			get
			{
				return GraphicsSettings.get_cameraRelativeShadowCullingDelegateField();
			}
			set
			{
				GraphicsSettings.set_cameraRelativeShadowCullingDelegateField(value);
			}
		}

		// Token: 0x06002AC6 RID: 10950 RVA: 0x00088867 File Offset: 0x00086A67
		public static void get_transparencySortAxis_Injected(out Vector3 ret)
		{
			GraphicsSettings.get_transparencySortAxis_InjectedDelegateField(out ret);
		}

		// Token: 0x06002AC7 RID: 10951 RVA: 0x00088877 File Offset: 0x00086A77
		public static void set_transparencySortAxis_Injected(ref Vector3 value)
		{
			GraphicsSettings.set_transparencySortAxis_InjectedDelegateField(ref value);
		}

		// Token: 0x04001A61 RID: 6753
		private static readonly IntPtr NativeMethodInfoPtr_get_lightsUseLinearIntensity_Public_Static_get_Boolean_0;

		// Token: 0x04001A62 RID: 6754
		private static readonly IntPtr NativeMethodInfoPtr_set_lightsUseLinearIntensity_Public_Static_set_Void_Boolean_0;

		// Token: 0x04001A63 RID: 6755
		private static readonly IntPtr NativeMethodInfoPtr_set_lightsUseColorTemperature_Public_Static_set_Void_Boolean_0;

		// Token: 0x04001A64 RID: 6756
		private static readonly IntPtr NativeMethodInfoPtr_set_defaultRenderingLayerMask_Public_Static_set_Void_UInt32_0;

		// Token: 0x04001A65 RID: 6757
		private static readonly IntPtr NativeMethodInfoPtr_set_useScriptableRenderPipelineBatching_Public_Static_set_Void_Boolean_0;

		// Token: 0x04001A66 RID: 6758
		private static readonly IntPtr NativeMethodInfoPtr_HasShaderDefine_Public_Static_Boolean_GraphicsTier_BuiltinShaderDefine_0;

		// Token: 0x04001A67 RID: 6759
		private static readonly IntPtr NativeMethodInfoPtr_HasShaderDefine_Public_Static_Boolean_BuiltinShaderDefine_0;

		// Token: 0x04001A68 RID: 6760
		private static readonly IntPtr NativeMethodInfoPtr_get_INTERNAL_currentRenderPipeline_Private_Static_get_ScriptableObject_0;

		// Token: 0x04001A69 RID: 6761
		private static readonly IntPtr NativeMethodInfoPtr_get_currentRenderPipeline_Public_Static_get_RenderPipelineAsset_0;

		// Token: 0x04001A6A RID: 6762
		private static readonly IntPtr NativeMethodInfoPtr_get_renderPipelineAsset_Public_Static_get_RenderPipelineAsset_0;

		// Token: 0x04001A6B RID: 6763
		private static readonly IntPtr NativeMethodInfoPtr_set_renderPipelineAsset_Public_Static_set_Void_RenderPipelineAsset_0;

		// Token: 0x04001A6C RID: 6764
		private static readonly IntPtr NativeMethodInfoPtr_get_INTERNAL_defaultRenderPipeline_Private_Static_get_ScriptableObject_0;

		// Token: 0x04001A6D RID: 6765
		private static readonly IntPtr NativeMethodInfoPtr_set_INTERNAL_defaultRenderPipeline_Private_Static_set_Void_ScriptableObject_0;

		// Token: 0x04001A6E RID: 6766
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultRenderPipeline_Public_Static_get_RenderPipelineAsset_0;

		// Token: 0x04001A6F RID: 6767
		private static readonly IntPtr NativeMethodInfoPtr_set_defaultRenderPipeline_Public_Static_set_Void_RenderPipelineAsset_0;

		// Token: 0x04001A70 RID: 6768
		private static readonly IntPtr NativeMethodInfoPtr_RegisterRenderPipelineSettings_Public_Static_Void_RenderPipelineGlobalSettings_0;

		// Token: 0x04001A71 RID: 6769
		private static readonly IntPtr NativeMethodInfoPtr_RegisterRenderPipeline_Private_Static_Void_String_Object_0;

		// Token: 0x04001A72 RID: 6770
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterRenderPipelineSettings_Public_Static_Void_0;

		// Token: 0x04001A73 RID: 6771
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterRenderPipeline_Private_Static_Void_String_0;

		// Token: 0x04001A74 RID: 6772
		private static readonly IntPtr NativeMethodInfoPtr_GetSettingsForRenderPipeline_Public_Static_RenderPipelineGlobalSettings_0;

		// Token: 0x04001A75 RID: 6773
		private static readonly IntPtr NativeMethodInfoPtr_GetSettingsForRenderPipeline_Private_Static_Object_String_0;

		// Token: 0x04001A76 RID: 6774
		private static readonly GraphicsSettings.get_transparencySortModeDelegate get_transparencySortModeDelegateField;

		// Token: 0x04001A77 RID: 6775
		private static readonly GraphicsSettings.set_transparencySortModeDelegate set_transparencySortModeDelegateField;

		// Token: 0x04001A78 RID: 6776
		private static readonly GraphicsSettings.get_realtimeDirectRectangularAreaLightsDelegate get_realtimeDirectRectangularAreaLightsDelegateField;

		// Token: 0x04001A79 RID: 6777
		private static readonly GraphicsSettings.set_realtimeDirectRectangularAreaLightsDelegate set_realtimeDirectRectangularAreaLightsDelegateField;

		// Token: 0x04001A7A RID: 6778
		private static readonly GraphicsSettings.get_lightsUseColorTemperatureDelegate get_lightsUseColorTemperatureDelegateField;

		// Token: 0x04001A7B RID: 6779
		private static readonly GraphicsSettings.get_defaultRenderingLayerMaskDelegate get_defaultRenderingLayerMaskDelegateField;

		// Token: 0x04001A7C RID: 6780
		private static readonly GraphicsSettings.get_useScriptableRenderPipelineBatchingDelegate get_useScriptableRenderPipelineBatchingDelegateField;

		// Token: 0x04001A7D RID: 6781
		private static readonly GraphicsSettings.get_logWhenShaderIsCompiledDelegate get_logWhenShaderIsCompiledDelegateField;

		// Token: 0x04001A7E RID: 6782
		private static readonly GraphicsSettings.set_logWhenShaderIsCompiledDelegate set_logWhenShaderIsCompiledDelegateField;

		// Token: 0x04001A7F RID: 6783
		private static readonly GraphicsSettings.get_disableBuiltinCustomRenderTextureUpdateDelegate get_disableBuiltinCustomRenderTextureUpdateDelegateField;

		// Token: 0x04001A80 RID: 6784
		private static readonly GraphicsSettings.set_disableBuiltinCustomRenderTextureUpdateDelegate set_disableBuiltinCustomRenderTextureUpdateDelegateField;

		// Token: 0x04001A81 RID: 6785
		private static readonly GraphicsSettings.get_videoShadersIncludeModeDelegate get_videoShadersIncludeModeDelegateField;

		// Token: 0x04001A82 RID: 6786
		private static readonly GraphicsSettings.GetAllConfiguredRenderPipelinesDelegate GetAllConfiguredRenderPipelinesDelegateField;

		// Token: 0x04001A83 RID: 6787
		private static readonly GraphicsSettings.GetGraphicsSettingsDelegate GetGraphicsSettingsDelegateField;

		// Token: 0x04001A84 RID: 6788
		private static readonly GraphicsSettings.SetShaderModeDelegate SetShaderModeDelegateField;

		// Token: 0x04001A85 RID: 6789
		private static readonly GraphicsSettings.GetShaderModeDelegate GetShaderModeDelegateField;

		// Token: 0x04001A86 RID: 6790
		private static readonly GraphicsSettings.SetCustomShaderDelegate SetCustomShaderDelegateField;

		// Token: 0x04001A87 RID: 6791
		private static readonly GraphicsSettings.GetCustomShaderDelegate GetCustomShaderDelegateField;

		// Token: 0x04001A88 RID: 6792
		private static readonly GraphicsSettings.get_cameraRelativeLightCullingDelegate get_cameraRelativeLightCullingDelegateField;

		// Token: 0x04001A89 RID: 6793
		private static readonly GraphicsSettings.set_cameraRelativeLightCullingDelegate set_cameraRelativeLightCullingDelegateField;

		// Token: 0x04001A8A RID: 6794
		private static readonly GraphicsSettings.get_cameraRelativeShadowCullingDelegate get_cameraRelativeShadowCullingDelegateField;

		// Token: 0x04001A8B RID: 6795
		private static readonly GraphicsSettings.set_cameraRelativeShadowCullingDelegate set_cameraRelativeShadowCullingDelegateField;

		// Token: 0x04001A8C RID: 6796
		private static readonly GraphicsSettings.get_transparencySortAxis_InjectedDelegate get_transparencySortAxis_InjectedDelegateField;

		// Token: 0x04001A8D RID: 6797
		private static readonly GraphicsSettings.set_transparencySortAxis_InjectedDelegate set_transparencySortAxis_InjectedDelegateField;

		// Token: 0x02000840 RID: 2112
		private sealed class MethodInfoStoreGeneric_RegisterRenderPipelineSettings_Public_Static_Void_RenderPipelineGlobalSettings_0<T>
		{
			// Token: 0x04001A8E RID: 6798
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(GraphicsSettings.NativeMethodInfoPtr_RegisterRenderPipelineSettings_Public_Static_Void_RenderPipelineGlobalSettings_0, Il2CppClassPointerStore<GraphicsSettings>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000841 RID: 2113
		private sealed class MethodInfoStoreGeneric_UnregisterRenderPipelineSettings_Public_Static_Void_0<T>
		{
			// Token: 0x04001A8F RID: 6799
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(GraphicsSettings.NativeMethodInfoPtr_UnregisterRenderPipelineSettings_Public_Static_Void_0, Il2CppClassPointerStore<GraphicsSettings>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000842 RID: 2114
		private sealed class MethodInfoStoreGeneric_GetSettingsForRenderPipeline_Public_Static_RenderPipelineGlobalSettings_0<T>
		{
			// Token: 0x04001A90 RID: 6800
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(GraphicsSettings.NativeMethodInfoPtr_GetSettingsForRenderPipeline_Public_Static_RenderPipelineGlobalSettings_0, Il2CppClassPointerStore<GraphicsSettings>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000843 RID: 2115
		// (Invoke) Token: 0x06002ACC RID: 10956
		private delegate TransparencySortMode get_transparencySortModeDelegate();

		// Token: 0x02000844 RID: 2116
		// (Invoke) Token: 0x06002ACE RID: 10958
		private delegate void set_transparencySortModeDelegate(TransparencySortMode value);

		// Token: 0x02000845 RID: 2117
		// (Invoke) Token: 0x06002AD0 RID: 10960
		private delegate bool get_realtimeDirectRectangularAreaLightsDelegate();

		// Token: 0x02000846 RID: 2118
		// (Invoke) Token: 0x06002AD2 RID: 10962
		private delegate void set_realtimeDirectRectangularAreaLightsDelegate(bool value);

		// Token: 0x02000847 RID: 2119
		// (Invoke) Token: 0x06002AD4 RID: 10964
		private delegate bool get_lightsUseColorTemperatureDelegate();

		// Token: 0x02000848 RID: 2120
		// (Invoke) Token: 0x06002AD6 RID: 10966
		private delegate uint get_defaultRenderingLayerMaskDelegate();

		// Token: 0x02000849 RID: 2121
		// (Invoke) Token: 0x06002AD8 RID: 10968
		private delegate bool get_useScriptableRenderPipelineBatchingDelegate();

		// Token: 0x0200084A RID: 2122
		// (Invoke) Token: 0x06002ADA RID: 10970
		private delegate bool get_logWhenShaderIsCompiledDelegate();

		// Token: 0x0200084B RID: 2123
		// (Invoke) Token: 0x06002ADC RID: 10972
		private delegate void set_logWhenShaderIsCompiledDelegate(bool value);

		// Token: 0x0200084C RID: 2124
		// (Invoke) Token: 0x06002ADE RID: 10974
		private delegate bool get_disableBuiltinCustomRenderTextureUpdateDelegate();

		// Token: 0x0200084D RID: 2125
		// (Invoke) Token: 0x06002AE0 RID: 10976
		private delegate void set_disableBuiltinCustomRenderTextureUpdateDelegate(bool value);

		// Token: 0x0200084E RID: 2126
		// (Invoke) Token: 0x06002AE2 RID: 10978
		private delegate VideoShadersIncludeMode get_videoShadersIncludeModeDelegate();

		// Token: 0x0200084F RID: 2127
		// (Invoke) Token: 0x06002AE4 RID: 10980
		private delegate IntPtr GetAllConfiguredRenderPipelinesDelegate();

		// Token: 0x02000850 RID: 2128
		// (Invoke) Token: 0x06002AE6 RID: 10982
		private delegate IntPtr GetGraphicsSettingsDelegate();

		// Token: 0x02000851 RID: 2129
		// (Invoke) Token: 0x06002AE8 RID: 10984
		private delegate void SetShaderModeDelegate(BuiltinShaderType type, BuiltinShaderMode mode);

		// Token: 0x02000852 RID: 2130
		// (Invoke) Token: 0x06002AEA RID: 10986
		private delegate BuiltinShaderMode GetShaderModeDelegate(BuiltinShaderType type);

		// Token: 0x02000853 RID: 2131
		// (Invoke) Token: 0x06002AEC RID: 10988
		private delegate void SetCustomShaderDelegate(BuiltinShaderType type, IntPtr shader);

		// Token: 0x02000854 RID: 2132
		// (Invoke) Token: 0x06002AEE RID: 10990
		private delegate IntPtr GetCustomShaderDelegate(BuiltinShaderType type);

		// Token: 0x02000855 RID: 2133
		// (Invoke) Token: 0x06002AF0 RID: 10992
		private delegate bool get_cameraRelativeLightCullingDelegate();

		// Token: 0x02000856 RID: 2134
		// (Invoke) Token: 0x06002AF2 RID: 10994
		private delegate void set_cameraRelativeLightCullingDelegate(bool value);

		// Token: 0x02000857 RID: 2135
		// (Invoke) Token: 0x06002AF4 RID: 10996
		private delegate bool get_cameraRelativeShadowCullingDelegate();

		// Token: 0x02000858 RID: 2136
		// (Invoke) Token: 0x06002AF6 RID: 10998
		private delegate void set_cameraRelativeShadowCullingDelegate(bool value);

		// Token: 0x02000859 RID: 2137
		// (Invoke) Token: 0x06002AF8 RID: 11000
		private delegate void get_transparencySortAxis_InjectedDelegate([Out] IntPtr ret);

		// Token: 0x0200085A RID: 2138
		// (Invoke) Token: 0x06002AFA RID: 11002
		private delegate void set_transparencySortAxis_InjectedDelegate(IntPtr value);
	}
}
