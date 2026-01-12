using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Rendering.Universal.Internal;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000162 RID: 354
	public sealed class UniversalRenderer : ScriptableRenderer
	{
		// Token: 0x060013BC RID: 5052 RVA: 0x00058C90 File Offset: 0x00056E90
		[CallerCount(0)]
		public unsafe override int SupportedCameraStackingTypes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderer.NativeMethodInfoPtr_SupportedCameraStackingTypes_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x060013BD RID: 5053 RVA: 0x00058CE0 File Offset: 0x00056EE0
		public unsafe RenderingMode renderingMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderer.NativeMethodInfoPtr_get_renderingMode_Internal_get_RenderingMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x060013BE RID: 5054 RVA: 0x00058D30 File Offset: 0x00056F30
		public unsafe RenderingMode actualRenderingMode
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 736943, RefRangeEnd = 736945, XrefRangeStart = 736940, XrefRangeEnd = 736943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderer.NativeMethodInfoPtr_get_actualRenderingMode_Internal_get_RenderingMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x060013BF RID: 5055 RVA: 0x00058D80 File Offset: 0x00056F80
		public unsafe bool accurateGbufferNormals
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderer.NativeMethodInfoPtr_get_accurateGbufferNormals_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x060013C0 RID: 5056 RVA: 0x00058DD0 File Offset: 0x00056FD0
		// (set) Token: 0x060013C1 RID: 5057 RVA: 0x00058E20 File Offset: 0x00057020
		public unsafe DepthPrimingMode depthPrimingMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderer.NativeMethodInfoPtr_get_depthPrimingMode_Public_get_DepthPrimingMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderer.NativeMethodInfoPtr_set_depthPrimingMode_Public_set_Void_DepthPrimingMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x060013C2 RID: 5058 RVA: 0x00058E74 File Offset: 0x00057074
		public unsafe ColorGradingLutPass colorGradingLutPass
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderer.NativeMethodInfoPtr_get_colorGradingLutPass_Internal_get_ColorGradingLutPass_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ColorGradingLutPass>(intPtr3) : null;
			}
		}

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x060013C3 RID: 5059 RVA: 0x00058ECC File Offset: 0x000570CC
		public unsafe PostProcessPass postProcessPass
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderer.NativeMethodInfoPtr_get_postProcessPass_Internal_get_PostProcessPass_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PostProcessPass>(intPtr3) : null;
			}
		}

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x060013C4 RID: 5060 RVA: 0x00058F24 File Offset: 0x00057124
		public unsafe PostProcessPass finalPostProcessPass
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderer.NativeMethodInfoPtr_get_finalPostProcessPass_Internal_get_PostProcessPass_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PostProcessPass>(intPtr3) : null;
			}
		}

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x060013C5 RID: 5061 RVA: 0x00058F7C File Offset: 0x0005717C
		public unsafe RenderTargetHandle colorGradingLut
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderer.NativeMethodInfoPtr_get_colorGradingLut_Internal_get_RenderTargetHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x060013C6 RID: 5062 RVA: 0x00058FCC File Offset: 0x000571CC
		public unsafe DeferredLights deferredLights
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderer.NativeMethodInfoPtr_get_deferredLights_Internal_get_DeferredLights_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DeferredLights>(intPtr3) : null;
			}
		}

		// Token: 0x060013C7 RID: 5063 RVA: 0x00059024 File Offset: 0x00057224
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 737256, RefRangeEnd = 737257, XrefRangeStart = 736945, XrefRangeEnd = 737256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UniversalRenderer(UniversalRendererData data)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderer.NativeMethodInfoPtr__ctor_Public_Void_UniversalRendererData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060013C8 RID: 5064 RVA: 0x00059088 File Offset: 0x00057288
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 737257, XrefRangeEnd = 737282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderer.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060013C9 RID: 5065 RVA: 0x000590DC File Offset: 0x000572DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 737282, XrefRangeEnd = 737286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupFinalPassDebug(ref CameraData cameraData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderer.NativeMethodInfoPtr_SetupFinalPassDebug_Private_Void_byref_CameraData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060013CA RID: 5066 RVA: 0x00059138 File Offset: 0x00057338
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 737286, XrefRangeEnd = 737288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsDepthPrimingEnabled(ref CameraData cameraData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderer.NativeMethodInfoPtr_IsDepthPrimingEnabled_Private_Boolean_byref_CameraData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060013CB RID: 5067 RVA: 0x000591A0 File Offset: 0x000573A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 737288, XrefRangeEnd = 737311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Setup(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderer.NativeMethodInfoPtr_Setup_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060013CC RID: 5068 RVA: 0x00059210 File Offset: 0x00057410
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 737311, XrefRangeEnd = 737316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetupLights(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderer.NativeMethodInfoPtr_SetupLights_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060013CD RID: 5069 RVA: 0x00059280 File Offset: 0x00057480
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 737316, XrefRangeEnd = 737353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetupCullingParameters(ref ScriptableCullingParameters cullingParameters, ref CameraData cameraData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &cullingParameters;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderer.NativeMethodInfoPtr_SetupCullingParameters_Public_Virtual_Void_byref_ScriptableCullingParameters_byref_CameraData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060013CE RID: 5070 RVA: 0x000592F0 File Offset: 0x000574F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 737353, XrefRangeEnd = 737376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void FinishRendering(CommandBuffer cmd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderer.NativeMethodInfoPtr_FinishRendering_Public_Virtual_Void_CommandBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060013CF RID: 5071 RVA: 0x0005934C File Offset: 0x0005754C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 737376, XrefRangeEnd = 737387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnqueueDeferred(ref RenderingData renderingData, bool hasDepthPrepass, bool hasNormalPrepass, bool applyMainShadow, bool applyAdditionalShadow)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasDepthPrepass;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasNormalPrepass;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref applyMainShadow;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref applyAdditionalShadow;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderer.NativeMethodInfoPtr_EnqueueDeferred_Private_Void_byref_RenderingData_Boolean_Boolean_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060013D0 RID: 5072 RVA: 0x000593F4 File Offset: 0x000575F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 737387, XrefRangeEnd = 737395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UniversalRenderer.RenderPassInputSummary GetRenderPassInputs(ref RenderingData renderingData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderer.NativeMethodInfoPtr_GetRenderPassInputs_Private_RenderPassInputSummary_byref_RenderingData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060013D1 RID: 5073 RVA: 0x0005945C File Offset: 0x0005765C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 737395, XrefRangeEnd = 737396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsGLESDevice()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderer.NativeMethodInfoPtr_IsGLESDevice_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060013D2 RID: 5074 RVA: 0x000594AC File Offset: 0x000576AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 737396, XrefRangeEnd = 737477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateCameraRenderTarget(ScriptableRenderContext context, ref RenderTextureDescriptor descriptor, bool primedDepth)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &descriptor;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref primedDepth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderer.NativeMethodInfoPtr_CreateCameraRenderTarget_Private_Void_ScriptableRenderContext_byref_RenderTextureDescriptor_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060013D3 RID: 5075 RVA: 0x00059528 File Offset: 0x00057728
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 737477, XrefRangeEnd = 737479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool PlatformRequiresExplicitMsaaResolve()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderer.NativeMethodInfoPtr_PlatformRequiresExplicitMsaaResolve_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060013D4 RID: 5076 RVA: 0x00059578 File Offset: 0x00057778
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 737479, XrefRangeEnd = 737497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool RequiresIntermediateColorTexture(ref CameraData cameraData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderer.NativeMethodInfoPtr_RequiresIntermediateColorTexture_Private_Boolean_byref_CameraData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060013D5 RID: 5077 RVA: 0x000595E0 File Offset: 0x000577E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 737507, RefRangeEnd = 737508, XrefRangeStart = 737497, XrefRangeEnd = 737507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanCopyDepth(ref CameraData cameraData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderer.NativeMethodInfoPtr_CanCopyDepth_Private_Boolean_byref_CameraData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060013D6 RID: 5078 RVA: 0x00059648 File Offset: 0x00057848
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 737508, XrefRangeEnd = 737540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SwapColorBuffer(CommandBuffer cmd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderer.NativeMethodInfoPtr_SwapColorBuffer_Internal_Virtual_Void_CommandBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060013D7 RID: 5079 RVA: 0x000596A4 File Offset: 0x000578A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 737540, XrefRangeEnd = 737545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override RenderTargetIdentifier GetCameraColorFrontBuffer(CommandBuffer cmd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderer.NativeMethodInfoPtr_GetCameraColorFrontBuffer_Internal_Virtual_RenderTargetIdentifier_CommandBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060013D8 RID: 5080 RVA: 0x0005970C File Offset: 0x0005790C
		[CallerCount(0)]
		public unsafe override void EnableSwapBufferMSAA(bool enable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref enable;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderer.NativeMethodInfoPtr_EnableSwapBufferMSAA_Internal_Virtual_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060013D9 RID: 5081 RVA: 0x00059760 File Offset: 0x00057960
		// Note: this type is marked as 'beforefieldinit'.
		static UniversalRenderer()
		{
			Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "UniversalRenderer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr);
			UniversalRenderer.NativeFieldInfoPtr_k_DepthStencilBufferBits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "k_DepthStencilBufferBits");
			UniversalRenderer.NativeFieldInfoPtr_k_DepthNormalsOnly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "k_DepthNormalsOnly");
			UniversalRenderer.NativeFieldInfoPtr_m_DepthPrepass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_DepthPrepass");
			UniversalRenderer.NativeFieldInfoPtr_m_DepthNormalPrepass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_DepthNormalPrepass");
			UniversalRenderer.NativeFieldInfoPtr_m_PrimedDepthCopyPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_PrimedDepthCopyPass");
			UniversalRenderer.NativeFieldInfoPtr_m_MotionVectorPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_MotionVectorPass");
			UniversalRenderer.NativeFieldInfoPtr_m_MainLightShadowCasterPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_MainLightShadowCasterPass");
			UniversalRenderer.NativeFieldInfoPtr_m_AdditionalLightsShadowCasterPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_AdditionalLightsShadowCasterPass");
			UniversalRenderer.NativeFieldInfoPtr_m_GBufferPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_GBufferPass");
			UniversalRenderer.NativeFieldInfoPtr_m_GBufferCopyDepthPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_GBufferCopyDepthPass");
			UniversalRenderer.NativeFieldInfoPtr_m_TileDepthRangePass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_TileDepthRangePass");
			UniversalRenderer.NativeFieldInfoPtr_m_TileDepthRangeExtraPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_TileDepthRangeExtraPass");
			UniversalRenderer.NativeFieldInfoPtr_m_DeferredPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_DeferredPass");
			UniversalRenderer.NativeFieldInfoPtr_m_RenderOpaqueForwardOnlyPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_RenderOpaqueForwardOnlyPass");
			UniversalRenderer.NativeFieldInfoPtr_m_RenderOpaqueForwardPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_RenderOpaqueForwardPass");
			UniversalRenderer.NativeFieldInfoPtr_m_DrawSkyboxPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_DrawSkyboxPass");
			UniversalRenderer.NativeFieldInfoPtr_m_CopyDepthPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_CopyDepthPass");
			UniversalRenderer.NativeFieldInfoPtr_m_CopyColorPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_CopyColorPass");
			UniversalRenderer.NativeFieldInfoPtr_m_TransparentSettingsPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_TransparentSettingsPass");
			UniversalRenderer.NativeFieldInfoPtr_m_RenderTransparentForwardPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_RenderTransparentForwardPass");
			UniversalRenderer.NativeFieldInfoPtr_m_OnRenderObjectCallbackPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_OnRenderObjectCallbackPass");
			UniversalRenderer.NativeFieldInfoPtr_m_FinalBlitPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_FinalBlitPass");
			UniversalRenderer.NativeFieldInfoPtr_m_CapturePass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_CapturePass");
			UniversalRenderer.NativeFieldInfoPtr_m_XROcclusionMeshPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_XROcclusionMeshPass");
			UniversalRenderer.NativeFieldInfoPtr_m_XRCopyDepthPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_XRCopyDepthPass");
			UniversalRenderer.NativeFieldInfoPtr_m_ColorBufferSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_ColorBufferSystem");
			UniversalRenderer.NativeFieldInfoPtr_m_ActiveCameraColorAttachment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_ActiveCameraColorAttachment");
			UniversalRenderer.NativeFieldInfoPtr_m_ColorFrontBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_ColorFrontBuffer");
			UniversalRenderer.NativeFieldInfoPtr_m_ActiveCameraDepthAttachment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_ActiveCameraDepthAttachment");
			UniversalRenderer.NativeFieldInfoPtr_m_CameraDepthAttachment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_CameraDepthAttachment");
			UniversalRenderer.NativeFieldInfoPtr_m_DepthTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_DepthTexture");
			UniversalRenderer.NativeFieldInfoPtr_m_NormalsTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_NormalsTexture");
			UniversalRenderer.NativeFieldInfoPtr_m_OpaqueColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_OpaqueColor");
			UniversalRenderer.NativeFieldInfoPtr_m_DepthInfoTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_DepthInfoTexture");
			UniversalRenderer.NativeFieldInfoPtr_m_TileDepthInfoTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_TileDepthInfoTexture");
			UniversalRenderer.NativeFieldInfoPtr_m_ForwardLights = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_ForwardLights");
			UniversalRenderer.NativeFieldInfoPtr_m_DeferredLights = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_DeferredLights");
			UniversalRenderer.NativeFieldInfoPtr_m_RenderingMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_RenderingMode");
			UniversalRenderer.NativeFieldInfoPtr_m_DepthPrimingMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_DepthPrimingMode");
			UniversalRenderer.NativeFieldInfoPtr_m_CopyDepthMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_CopyDepthMode");
			UniversalRenderer.NativeFieldInfoPtr_m_DepthPrimingRecommended = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_DepthPrimingRecommended");
			UniversalRenderer.NativeFieldInfoPtr_m_DefaultStencilState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_DefaultStencilState");
			UniversalRenderer.NativeFieldInfoPtr_m_LightCookieManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_LightCookieManager");
			UniversalRenderer.NativeFieldInfoPtr_m_IntermediateTextureMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_IntermediateTextureMode");
			UniversalRenderer.NativeFieldInfoPtr_m_BlitMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_BlitMaterial");
			UniversalRenderer.NativeFieldInfoPtr_m_CopyDepthMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_CopyDepthMaterial");
			UniversalRenderer.NativeFieldInfoPtr_m_SamplingMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_SamplingMaterial");
			UniversalRenderer.NativeFieldInfoPtr_m_TileDepthInfoMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_TileDepthInfoMaterial");
			UniversalRenderer.NativeFieldInfoPtr_m_TileDeferredMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_TileDeferredMaterial");
			UniversalRenderer.NativeFieldInfoPtr_m_StencilDeferredMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_StencilDeferredMaterial");
			UniversalRenderer.NativeFieldInfoPtr_m_CameraMotionVecMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_CameraMotionVecMaterial");
			UniversalRenderer.NativeFieldInfoPtr_m_ObjectMotionVecMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_ObjectMotionVecMaterial");
			UniversalRenderer.NativeFieldInfoPtr_m_PostProcessPasses = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "m_PostProcessPasses");
			UniversalRenderer.NativeMethodInfoPtr_SupportedCameraStackingTypes_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, 100665158);
			UniversalRenderer.NativeMethodInfoPtr_get_renderingMode_Internal_get_RenderingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, 100665159);
			UniversalRenderer.NativeMethodInfoPtr_get_actualRenderingMode_Internal_get_RenderingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, 100665160);
			UniversalRenderer.NativeMethodInfoPtr_get_accurateGbufferNormals_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, 100665161);
			UniversalRenderer.NativeMethodInfoPtr_get_depthPrimingMode_Public_get_DepthPrimingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, 100665162);
			UniversalRenderer.NativeMethodInfoPtr_set_depthPrimingMode_Public_set_Void_DepthPrimingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, 100665163);
			UniversalRenderer.NativeMethodInfoPtr_get_colorGradingLutPass_Internal_get_ColorGradingLutPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, 100665164);
			UniversalRenderer.NativeMethodInfoPtr_get_postProcessPass_Internal_get_PostProcessPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, 100665165);
			UniversalRenderer.NativeMethodInfoPtr_get_finalPostProcessPass_Internal_get_PostProcessPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, 100665166);
			UniversalRenderer.NativeMethodInfoPtr_get_colorGradingLut_Internal_get_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, 100665167);
			UniversalRenderer.NativeMethodInfoPtr_get_deferredLights_Internal_get_DeferredLights_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, 100665168);
			UniversalRenderer.NativeMethodInfoPtr__ctor_Public_Void_UniversalRendererData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, 100665169);
			UniversalRenderer.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, 100665170);
			UniversalRenderer.NativeMethodInfoPtr_SetupFinalPassDebug_Private_Void_byref_CameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, 100665171);
			UniversalRenderer.NativeMethodInfoPtr_IsDepthPrimingEnabled_Private_Boolean_byref_CameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, 100665172);
			UniversalRenderer.NativeMethodInfoPtr_Setup_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, 100665173);
			UniversalRenderer.NativeMethodInfoPtr_SetupLights_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, 100665174);
			UniversalRenderer.NativeMethodInfoPtr_SetupCullingParameters_Public_Virtual_Void_byref_ScriptableCullingParameters_byref_CameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, 100665175);
			UniversalRenderer.NativeMethodInfoPtr_FinishRendering_Public_Virtual_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, 100665176);
			UniversalRenderer.NativeMethodInfoPtr_EnqueueDeferred_Private_Void_byref_RenderingData_Boolean_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, 100665177);
			UniversalRenderer.NativeMethodInfoPtr_GetRenderPassInputs_Private_RenderPassInputSummary_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, 100665178);
			UniversalRenderer.NativeMethodInfoPtr_IsGLESDevice_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, 100665179);
			UniversalRenderer.NativeMethodInfoPtr_CreateCameraRenderTarget_Private_Void_ScriptableRenderContext_byref_RenderTextureDescriptor_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, 100665180);
			UniversalRenderer.NativeMethodInfoPtr_PlatformRequiresExplicitMsaaResolve_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, 100665181);
			UniversalRenderer.NativeMethodInfoPtr_RequiresIntermediateColorTexture_Private_Boolean_byref_CameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, 100665182);
			UniversalRenderer.NativeMethodInfoPtr_CanCopyDepth_Private_Boolean_byref_CameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, 100665183);
			UniversalRenderer.NativeMethodInfoPtr_SwapColorBuffer_Internal_Virtual_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, 100665184);
			UniversalRenderer.NativeMethodInfoPtr_GetCameraColorFrontBuffer_Internal_Virtual_RenderTargetIdentifier_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, 100665185);
			UniversalRenderer.NativeMethodInfoPtr_EnableSwapBufferMSAA_Internal_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, 100665186);
		}

		// Token: 0x060013DA RID: 5082 RVA: 0x000171B8 File Offset: 0x000153B8
		public UniversalRenderer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x060013DB RID: 5083 RVA: 0x00059DF8 File Offset: 0x00057FF8
		// (set) Token: 0x060013DC RID: 5084 RVA: 0x00059E16 File Offset: 0x00058016
		public unsafe static int k_DepthStencilBufferBits
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(UniversalRenderer.NativeFieldInfoPtr_k_DepthStencilBufferBits, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalRenderer.NativeFieldInfoPtr_k_DepthStencilBufferBits, (void*)(&value));
			}
		}

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x060013DD RID: 5085 RVA: 0x00059E28 File Offset: 0x00058028
		// (set) Token: 0x060013DE RID: 5086 RVA: 0x00059E53 File Offset: 0x00058053
		public unsafe static List<ShaderTagId> k_DepthNormalsOnly
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UniversalRenderer.NativeFieldInfoPtr_k_DepthNormalsOnly, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ShaderTagId>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalRenderer.NativeFieldInfoPtr_k_DepthNormalsOnly, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x060013DF RID: 5087 RVA: 0x00059E68 File Offset: 0x00058068
		// (set) Token: 0x060013E0 RID: 5088 RVA: 0x00059E9C File Offset: 0x0005809C
		public unsafe DepthOnlyPass m_DepthPrepass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_DepthPrepass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DepthOnlyPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_DepthPrepass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x060013E1 RID: 5089 RVA: 0x00059EC4 File Offset: 0x000580C4
		// (set) Token: 0x060013E2 RID: 5090 RVA: 0x00059EF8 File Offset: 0x000580F8
		public unsafe DepthNormalOnlyPass m_DepthNormalPrepass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_DepthNormalPrepass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DepthNormalOnlyPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_DepthNormalPrepass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x060013E3 RID: 5091 RVA: 0x00059F20 File Offset: 0x00058120
		// (set) Token: 0x060013E4 RID: 5092 RVA: 0x00059F54 File Offset: 0x00058154
		public unsafe CopyDepthPass m_PrimedDepthCopyPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_PrimedDepthCopyPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CopyDepthPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_PrimedDepthCopyPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x060013E5 RID: 5093 RVA: 0x00059F7C File Offset: 0x0005817C
		// (set) Token: 0x060013E6 RID: 5094 RVA: 0x00059FB0 File Offset: 0x000581B0
		public unsafe MotionVectorRenderPass m_MotionVectorPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_MotionVectorPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MotionVectorRenderPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_MotionVectorPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x060013E7 RID: 5095 RVA: 0x00059FD8 File Offset: 0x000581D8
		// (set) Token: 0x060013E8 RID: 5096 RVA: 0x0005A00C File Offset: 0x0005820C
		public unsafe MainLightShadowCasterPass m_MainLightShadowCasterPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_MainLightShadowCasterPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MainLightShadowCasterPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_MainLightShadowCasterPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x060013E9 RID: 5097 RVA: 0x0005A034 File Offset: 0x00058234
		// (set) Token: 0x060013EA RID: 5098 RVA: 0x0005A068 File Offset: 0x00058268
		public unsafe AdditionalLightsShadowCasterPass m_AdditionalLightsShadowCasterPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_AdditionalLightsShadowCasterPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AdditionalLightsShadowCasterPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_AdditionalLightsShadowCasterPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x060013EB RID: 5099 RVA: 0x0005A090 File Offset: 0x00058290
		// (set) Token: 0x060013EC RID: 5100 RVA: 0x0005A0C4 File Offset: 0x000582C4
		public unsafe GBufferPass m_GBufferPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_GBufferPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GBufferPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_GBufferPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x060013ED RID: 5101 RVA: 0x0005A0EC File Offset: 0x000582EC
		// (set) Token: 0x060013EE RID: 5102 RVA: 0x0005A120 File Offset: 0x00058320
		public unsafe CopyDepthPass m_GBufferCopyDepthPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_GBufferCopyDepthPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CopyDepthPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_GBufferCopyDepthPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x060013EF RID: 5103 RVA: 0x0005A148 File Offset: 0x00058348
		// (set) Token: 0x060013F0 RID: 5104 RVA: 0x0005A17C File Offset: 0x0005837C
		public unsafe TileDepthRangePass m_TileDepthRangePass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_TileDepthRangePass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TileDepthRangePass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_TileDepthRangePass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006E4 RID: 1764
		// (get) Token: 0x060013F1 RID: 5105 RVA: 0x0005A1A4 File Offset: 0x000583A4
		// (set) Token: 0x060013F2 RID: 5106 RVA: 0x0005A1D8 File Offset: 0x000583D8
		public unsafe TileDepthRangePass m_TileDepthRangeExtraPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_TileDepthRangeExtraPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TileDepthRangePass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_TileDepthRangeExtraPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006E5 RID: 1765
		// (get) Token: 0x060013F3 RID: 5107 RVA: 0x0005A200 File Offset: 0x00058400
		// (set) Token: 0x060013F4 RID: 5108 RVA: 0x0005A234 File Offset: 0x00058434
		public unsafe DeferredPass m_DeferredPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_DeferredPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DeferredPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_DeferredPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x060013F5 RID: 5109 RVA: 0x0005A25C File Offset: 0x0005845C
		// (set) Token: 0x060013F6 RID: 5110 RVA: 0x0005A290 File Offset: 0x00058490
		public unsafe DrawObjectsPass m_RenderOpaqueForwardOnlyPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_RenderOpaqueForwardOnlyPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DrawObjectsPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_RenderOpaqueForwardOnlyPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x060013F7 RID: 5111 RVA: 0x0005A2B8 File Offset: 0x000584B8
		// (set) Token: 0x060013F8 RID: 5112 RVA: 0x0005A2EC File Offset: 0x000584EC
		public unsafe DrawObjectsPass m_RenderOpaqueForwardPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_RenderOpaqueForwardPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DrawObjectsPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_RenderOpaqueForwardPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006E8 RID: 1768
		// (get) Token: 0x060013F9 RID: 5113 RVA: 0x0005A314 File Offset: 0x00058514
		// (set) Token: 0x060013FA RID: 5114 RVA: 0x0005A348 File Offset: 0x00058548
		public unsafe DrawSkyboxPass m_DrawSkyboxPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_DrawSkyboxPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DrawSkyboxPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_DrawSkyboxPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006E9 RID: 1769
		// (get) Token: 0x060013FB RID: 5115 RVA: 0x0005A370 File Offset: 0x00058570
		// (set) Token: 0x060013FC RID: 5116 RVA: 0x0005A3A4 File Offset: 0x000585A4
		public unsafe CopyDepthPass m_CopyDepthPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_CopyDepthPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CopyDepthPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_CopyDepthPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006EA RID: 1770
		// (get) Token: 0x060013FD RID: 5117 RVA: 0x0005A3CC File Offset: 0x000585CC
		// (set) Token: 0x060013FE RID: 5118 RVA: 0x0005A400 File Offset: 0x00058600
		public unsafe CopyColorPass m_CopyColorPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_CopyColorPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CopyColorPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_CopyColorPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006EB RID: 1771
		// (get) Token: 0x060013FF RID: 5119 RVA: 0x0005A428 File Offset: 0x00058628
		// (set) Token: 0x06001400 RID: 5120 RVA: 0x0005A45C File Offset: 0x0005865C
		public unsafe TransparentSettingsPass m_TransparentSettingsPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_TransparentSettingsPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TransparentSettingsPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_TransparentSettingsPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006EC RID: 1772
		// (get) Token: 0x06001401 RID: 5121 RVA: 0x0005A484 File Offset: 0x00058684
		// (set) Token: 0x06001402 RID: 5122 RVA: 0x0005A4B8 File Offset: 0x000586B8
		public unsafe DrawObjectsPass m_RenderTransparentForwardPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_RenderTransparentForwardPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DrawObjectsPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_RenderTransparentForwardPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006ED RID: 1773
		// (get) Token: 0x06001403 RID: 5123 RVA: 0x0005A4E0 File Offset: 0x000586E0
		// (set) Token: 0x06001404 RID: 5124 RVA: 0x0005A514 File Offset: 0x00058714
		public unsafe InvokeOnRenderObjectCallbackPass m_OnRenderObjectCallbackPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_OnRenderObjectCallbackPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InvokeOnRenderObjectCallbackPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_OnRenderObjectCallbackPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006EE RID: 1774
		// (get) Token: 0x06001405 RID: 5125 RVA: 0x0005A53C File Offset: 0x0005873C
		// (set) Token: 0x06001406 RID: 5126 RVA: 0x0005A570 File Offset: 0x00058770
		public unsafe FinalBlitPass m_FinalBlitPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_FinalBlitPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FinalBlitPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_FinalBlitPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006EF RID: 1775
		// (get) Token: 0x06001407 RID: 5127 RVA: 0x0005A598 File Offset: 0x00058798
		// (set) Token: 0x06001408 RID: 5128 RVA: 0x0005A5CC File Offset: 0x000587CC
		public unsafe CapturePass m_CapturePass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_CapturePass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CapturePass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_CapturePass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x06001409 RID: 5129 RVA: 0x0005A5F4 File Offset: 0x000587F4
		// (set) Token: 0x0600140A RID: 5130 RVA: 0x0005A628 File Offset: 0x00058828
		public unsafe XROcclusionMeshPass m_XROcclusionMeshPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_XROcclusionMeshPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XROcclusionMeshPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_XROcclusionMeshPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x0600140B RID: 5131 RVA: 0x0005A650 File Offset: 0x00058850
		// (set) Token: 0x0600140C RID: 5132 RVA: 0x0005A684 File Offset: 0x00058884
		public unsafe CopyDepthPass m_XRCopyDepthPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_XRCopyDepthPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CopyDepthPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_XRCopyDepthPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x0600140D RID: 5133 RVA: 0x0005A6AC File Offset: 0x000588AC
		// (set) Token: 0x0600140E RID: 5134 RVA: 0x0005A6E0 File Offset: 0x000588E0
		public unsafe RenderTargetBufferSystem m_ColorBufferSystem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_ColorBufferSystem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTargetBufferSystem>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_ColorBufferSystem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x0600140F RID: 5135 RVA: 0x0005A708 File Offset: 0x00058908
		// (set) Token: 0x06001410 RID: 5136 RVA: 0x0005A730 File Offset: 0x00058930
		public unsafe RenderTargetHandle m_ActiveCameraColorAttachment
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_ActiveCameraColorAttachment);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_ActiveCameraColorAttachment)) = value;
			}
		}

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x06001411 RID: 5137 RVA: 0x0005A754 File Offset: 0x00058954
		// (set) Token: 0x06001412 RID: 5138 RVA: 0x0005A77C File Offset: 0x0005897C
		public unsafe RenderTargetHandle m_ColorFrontBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_ColorFrontBuffer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_ColorFrontBuffer)) = value;
			}
		}

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x06001413 RID: 5139 RVA: 0x0005A7A0 File Offset: 0x000589A0
		// (set) Token: 0x06001414 RID: 5140 RVA: 0x0005A7C8 File Offset: 0x000589C8
		public unsafe RenderTargetHandle m_ActiveCameraDepthAttachment
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_ActiveCameraDepthAttachment);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_ActiveCameraDepthAttachment)) = value;
			}
		}

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x06001415 RID: 5141 RVA: 0x0005A7EC File Offset: 0x000589EC
		// (set) Token: 0x06001416 RID: 5142 RVA: 0x0005A814 File Offset: 0x00058A14
		public unsafe RenderTargetHandle m_CameraDepthAttachment
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_CameraDepthAttachment);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_CameraDepthAttachment)) = value;
			}
		}

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x06001417 RID: 5143 RVA: 0x0005A838 File Offset: 0x00058A38
		// (set) Token: 0x06001418 RID: 5144 RVA: 0x0005A860 File Offset: 0x00058A60
		public unsafe RenderTargetHandle m_DepthTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_DepthTexture);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_DepthTexture)) = value;
			}
		}

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x06001419 RID: 5145 RVA: 0x0005A884 File Offset: 0x00058A84
		// (set) Token: 0x0600141A RID: 5146 RVA: 0x0005A8AC File Offset: 0x00058AAC
		public unsafe RenderTargetHandle m_NormalsTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_NormalsTexture);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_NormalsTexture)) = value;
			}
		}

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x0600141B RID: 5147 RVA: 0x0005A8D0 File Offset: 0x00058AD0
		// (set) Token: 0x0600141C RID: 5148 RVA: 0x0005A8F8 File Offset: 0x00058AF8
		public unsafe RenderTargetHandle m_OpaqueColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_OpaqueColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_OpaqueColor)) = value;
			}
		}

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x0600141D RID: 5149 RVA: 0x0005A91C File Offset: 0x00058B1C
		// (set) Token: 0x0600141E RID: 5150 RVA: 0x0005A944 File Offset: 0x00058B44
		public unsafe RenderTargetHandle m_DepthInfoTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_DepthInfoTexture);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_DepthInfoTexture)) = value;
			}
		}

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x0600141F RID: 5151 RVA: 0x0005A968 File Offset: 0x00058B68
		// (set) Token: 0x06001420 RID: 5152 RVA: 0x0005A990 File Offset: 0x00058B90
		public unsafe RenderTargetHandle m_TileDepthInfoTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_TileDepthInfoTexture);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_TileDepthInfoTexture)) = value;
			}
		}

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x06001421 RID: 5153 RVA: 0x0005A9B4 File Offset: 0x00058BB4
		// (set) Token: 0x06001422 RID: 5154 RVA: 0x0005A9E8 File Offset: 0x00058BE8
		public unsafe ForwardLights m_ForwardLights
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_ForwardLights);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ForwardLights>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_ForwardLights), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x06001423 RID: 5155 RVA: 0x0005AA10 File Offset: 0x00058C10
		// (set) Token: 0x06001424 RID: 5156 RVA: 0x0005AA44 File Offset: 0x00058C44
		public unsafe DeferredLights m_DeferredLights
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_DeferredLights);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DeferredLights>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_DeferredLights), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x06001425 RID: 5157 RVA: 0x0005AA6C File Offset: 0x00058C6C
		// (set) Token: 0x06001426 RID: 5158 RVA: 0x0005AA94 File Offset: 0x00058C94
		public unsafe RenderingMode m_RenderingMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_RenderingMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_RenderingMode)) = value;
			}
		}

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x06001427 RID: 5159 RVA: 0x0005AAB8 File Offset: 0x00058CB8
		// (set) Token: 0x06001428 RID: 5160 RVA: 0x0005AAE0 File Offset: 0x00058CE0
		public unsafe DepthPrimingMode m_DepthPrimingMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_DepthPrimingMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_DepthPrimingMode)) = value;
			}
		}

		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x06001429 RID: 5161 RVA: 0x0005AB04 File Offset: 0x00058D04
		// (set) Token: 0x0600142A RID: 5162 RVA: 0x0005AB2C File Offset: 0x00058D2C
		public unsafe CopyDepthMode m_CopyDepthMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_CopyDepthMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_CopyDepthMode)) = value;
			}
		}

		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x0600142B RID: 5163 RVA: 0x0005AB50 File Offset: 0x00058D50
		// (set) Token: 0x0600142C RID: 5164 RVA: 0x0005AB78 File Offset: 0x00058D78
		public unsafe bool m_DepthPrimingRecommended
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_DepthPrimingRecommended);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_DepthPrimingRecommended)) = value;
			}
		}

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x0600142D RID: 5165 RVA: 0x0005AB9C File Offset: 0x00058D9C
		// (set) Token: 0x0600142E RID: 5166 RVA: 0x0005ABC4 File Offset: 0x00058DC4
		public unsafe StencilState m_DefaultStencilState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_DefaultStencilState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_DefaultStencilState)) = value;
			}
		}

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x0600142F RID: 5167 RVA: 0x0005ABE8 File Offset: 0x00058DE8
		// (set) Token: 0x06001430 RID: 5168 RVA: 0x0005AC1C File Offset: 0x00058E1C
		public unsafe LightCookieManager m_LightCookieManager
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_LightCookieManager);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LightCookieManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_LightCookieManager), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x06001431 RID: 5169 RVA: 0x0005AC44 File Offset: 0x00058E44
		// (set) Token: 0x06001432 RID: 5170 RVA: 0x0005AC6C File Offset: 0x00058E6C
		public unsafe IntermediateTextureMode m_IntermediateTextureMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_IntermediateTextureMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_IntermediateTextureMode)) = value;
			}
		}

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x06001433 RID: 5171 RVA: 0x0005AC90 File Offset: 0x00058E90
		// (set) Token: 0x06001434 RID: 5172 RVA: 0x0005ACC4 File Offset: 0x00058EC4
		public unsafe Material m_BlitMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_BlitMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_BlitMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x06001435 RID: 5173 RVA: 0x0005ACEC File Offset: 0x00058EEC
		// (set) Token: 0x06001436 RID: 5174 RVA: 0x0005AD20 File Offset: 0x00058F20
		public unsafe Material m_CopyDepthMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_CopyDepthMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_CopyDepthMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x06001437 RID: 5175 RVA: 0x0005AD48 File Offset: 0x00058F48
		// (set) Token: 0x06001438 RID: 5176 RVA: 0x0005AD7C File Offset: 0x00058F7C
		public unsafe Material m_SamplingMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_SamplingMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_SamplingMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x06001439 RID: 5177 RVA: 0x0005ADA4 File Offset: 0x00058FA4
		// (set) Token: 0x0600143A RID: 5178 RVA: 0x0005ADD8 File Offset: 0x00058FD8
		public unsafe Material m_TileDepthInfoMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_TileDepthInfoMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_TileDepthInfoMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x0600143B RID: 5179 RVA: 0x0005AE00 File Offset: 0x00059000
		// (set) Token: 0x0600143C RID: 5180 RVA: 0x0005AE34 File Offset: 0x00059034
		public unsafe Material m_TileDeferredMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_TileDeferredMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_TileDeferredMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x0600143D RID: 5181 RVA: 0x0005AE5C File Offset: 0x0005905C
		// (set) Token: 0x0600143E RID: 5182 RVA: 0x0005AE90 File Offset: 0x00059090
		public unsafe Material m_StencilDeferredMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_StencilDeferredMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_StencilDeferredMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x0600143F RID: 5183 RVA: 0x0005AEB8 File Offset: 0x000590B8
		// (set) Token: 0x06001440 RID: 5184 RVA: 0x0005AEEC File Offset: 0x000590EC
		public unsafe Material m_CameraMotionVecMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_CameraMotionVecMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_CameraMotionVecMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x06001441 RID: 5185 RVA: 0x0005AF14 File Offset: 0x00059114
		// (set) Token: 0x06001442 RID: 5186 RVA: 0x0005AF48 File Offset: 0x00059148
		public unsafe Material m_ObjectMotionVecMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_ObjectMotionVecMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_ObjectMotionVecMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x06001443 RID: 5187 RVA: 0x0005AF70 File Offset: 0x00059170
		// (set) Token: 0x06001444 RID: 5188 RVA: 0x0005AFA2 File Offset: 0x000591A2
		public PostProcessPasses m_PostProcessPasses
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_PostProcessPasses);
				return new PostProcessPasses(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<PostProcessPasses>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderer.NativeFieldInfoPtr_m_PostProcessPasses), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<PostProcessPasses>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x04000E48 RID: 3656
		private static readonly IntPtr NativeFieldInfoPtr_k_DepthStencilBufferBits;

		// Token: 0x04000E49 RID: 3657
		private static readonly IntPtr NativeFieldInfoPtr_k_DepthNormalsOnly;

		// Token: 0x04000E4A RID: 3658
		private static readonly IntPtr NativeFieldInfoPtr_m_DepthPrepass;

		// Token: 0x04000E4B RID: 3659
		private static readonly IntPtr NativeFieldInfoPtr_m_DepthNormalPrepass;

		// Token: 0x04000E4C RID: 3660
		private static readonly IntPtr NativeFieldInfoPtr_m_PrimedDepthCopyPass;

		// Token: 0x04000E4D RID: 3661
		private static readonly IntPtr NativeFieldInfoPtr_m_MotionVectorPass;

		// Token: 0x04000E4E RID: 3662
		private static readonly IntPtr NativeFieldInfoPtr_m_MainLightShadowCasterPass;

		// Token: 0x04000E4F RID: 3663
		private static readonly IntPtr NativeFieldInfoPtr_m_AdditionalLightsShadowCasterPass;

		// Token: 0x04000E50 RID: 3664
		private static readonly IntPtr NativeFieldInfoPtr_m_GBufferPass;

		// Token: 0x04000E51 RID: 3665
		private static readonly IntPtr NativeFieldInfoPtr_m_GBufferCopyDepthPass;

		// Token: 0x04000E52 RID: 3666
		private static readonly IntPtr NativeFieldInfoPtr_m_TileDepthRangePass;

		// Token: 0x04000E53 RID: 3667
		private static readonly IntPtr NativeFieldInfoPtr_m_TileDepthRangeExtraPass;

		// Token: 0x04000E54 RID: 3668
		private static readonly IntPtr NativeFieldInfoPtr_m_DeferredPass;

		// Token: 0x04000E55 RID: 3669
		private static readonly IntPtr NativeFieldInfoPtr_m_RenderOpaqueForwardOnlyPass;

		// Token: 0x04000E56 RID: 3670
		private static readonly IntPtr NativeFieldInfoPtr_m_RenderOpaqueForwardPass;

		// Token: 0x04000E57 RID: 3671
		private static readonly IntPtr NativeFieldInfoPtr_m_DrawSkyboxPass;

		// Token: 0x04000E58 RID: 3672
		private static readonly IntPtr NativeFieldInfoPtr_m_CopyDepthPass;

		// Token: 0x04000E59 RID: 3673
		private static readonly IntPtr NativeFieldInfoPtr_m_CopyColorPass;

		// Token: 0x04000E5A RID: 3674
		private static readonly IntPtr NativeFieldInfoPtr_m_TransparentSettingsPass;

		// Token: 0x04000E5B RID: 3675
		private static readonly IntPtr NativeFieldInfoPtr_m_RenderTransparentForwardPass;

		// Token: 0x04000E5C RID: 3676
		private static readonly IntPtr NativeFieldInfoPtr_m_OnRenderObjectCallbackPass;

		// Token: 0x04000E5D RID: 3677
		private static readonly IntPtr NativeFieldInfoPtr_m_FinalBlitPass;

		// Token: 0x04000E5E RID: 3678
		private static readonly IntPtr NativeFieldInfoPtr_m_CapturePass;

		// Token: 0x04000E5F RID: 3679
		private static readonly IntPtr NativeFieldInfoPtr_m_XROcclusionMeshPass;

		// Token: 0x04000E60 RID: 3680
		private static readonly IntPtr NativeFieldInfoPtr_m_XRCopyDepthPass;

		// Token: 0x04000E61 RID: 3681
		private static readonly IntPtr NativeFieldInfoPtr_m_ColorBufferSystem;

		// Token: 0x04000E62 RID: 3682
		private static readonly IntPtr NativeFieldInfoPtr_m_ActiveCameraColorAttachment;

		// Token: 0x04000E63 RID: 3683
		private static readonly IntPtr NativeFieldInfoPtr_m_ColorFrontBuffer;

		// Token: 0x04000E64 RID: 3684
		private static readonly IntPtr NativeFieldInfoPtr_m_ActiveCameraDepthAttachment;

		// Token: 0x04000E65 RID: 3685
		private static readonly IntPtr NativeFieldInfoPtr_m_CameraDepthAttachment;

		// Token: 0x04000E66 RID: 3686
		private static readonly IntPtr NativeFieldInfoPtr_m_DepthTexture;

		// Token: 0x04000E67 RID: 3687
		private static readonly IntPtr NativeFieldInfoPtr_m_NormalsTexture;

		// Token: 0x04000E68 RID: 3688
		private static readonly IntPtr NativeFieldInfoPtr_m_OpaqueColor;

		// Token: 0x04000E69 RID: 3689
		private static readonly IntPtr NativeFieldInfoPtr_m_DepthInfoTexture;

		// Token: 0x04000E6A RID: 3690
		private static readonly IntPtr NativeFieldInfoPtr_m_TileDepthInfoTexture;

		// Token: 0x04000E6B RID: 3691
		private static readonly IntPtr NativeFieldInfoPtr_m_ForwardLights;

		// Token: 0x04000E6C RID: 3692
		private static readonly IntPtr NativeFieldInfoPtr_m_DeferredLights;

		// Token: 0x04000E6D RID: 3693
		private static readonly IntPtr NativeFieldInfoPtr_m_RenderingMode;

		// Token: 0x04000E6E RID: 3694
		private static readonly IntPtr NativeFieldInfoPtr_m_DepthPrimingMode;

		// Token: 0x04000E6F RID: 3695
		private static readonly IntPtr NativeFieldInfoPtr_m_CopyDepthMode;

		// Token: 0x04000E70 RID: 3696
		private static readonly IntPtr NativeFieldInfoPtr_m_DepthPrimingRecommended;

		// Token: 0x04000E71 RID: 3697
		private static readonly IntPtr NativeFieldInfoPtr_m_DefaultStencilState;

		// Token: 0x04000E72 RID: 3698
		private static readonly IntPtr NativeFieldInfoPtr_m_LightCookieManager;

		// Token: 0x04000E73 RID: 3699
		private static readonly IntPtr NativeFieldInfoPtr_m_IntermediateTextureMode;

		// Token: 0x04000E74 RID: 3700
		private static readonly IntPtr NativeFieldInfoPtr_m_BlitMaterial;

		// Token: 0x04000E75 RID: 3701
		private static readonly IntPtr NativeFieldInfoPtr_m_CopyDepthMaterial;

		// Token: 0x04000E76 RID: 3702
		private static readonly IntPtr NativeFieldInfoPtr_m_SamplingMaterial;

		// Token: 0x04000E77 RID: 3703
		private static readonly IntPtr NativeFieldInfoPtr_m_TileDepthInfoMaterial;

		// Token: 0x04000E78 RID: 3704
		private static readonly IntPtr NativeFieldInfoPtr_m_TileDeferredMaterial;

		// Token: 0x04000E79 RID: 3705
		private static readonly IntPtr NativeFieldInfoPtr_m_StencilDeferredMaterial;

		// Token: 0x04000E7A RID: 3706
		private static readonly IntPtr NativeFieldInfoPtr_m_CameraMotionVecMaterial;

		// Token: 0x04000E7B RID: 3707
		private static readonly IntPtr NativeFieldInfoPtr_m_ObjectMotionVecMaterial;

		// Token: 0x04000E7C RID: 3708
		private static readonly IntPtr NativeFieldInfoPtr_m_PostProcessPasses;

		// Token: 0x04000E7D RID: 3709
		private static readonly IntPtr NativeMethodInfoPtr_SupportedCameraStackingTypes_Public_Virtual_Int32_0;

		// Token: 0x04000E7E RID: 3710
		private static readonly IntPtr NativeMethodInfoPtr_get_renderingMode_Internal_get_RenderingMode_0;

		// Token: 0x04000E7F RID: 3711
		private static readonly IntPtr NativeMethodInfoPtr_get_actualRenderingMode_Internal_get_RenderingMode_0;

		// Token: 0x04000E80 RID: 3712
		private static readonly IntPtr NativeMethodInfoPtr_get_accurateGbufferNormals_Internal_get_Boolean_0;

		// Token: 0x04000E81 RID: 3713
		private static readonly IntPtr NativeMethodInfoPtr_get_depthPrimingMode_Public_get_DepthPrimingMode_0;

		// Token: 0x04000E82 RID: 3714
		private static readonly IntPtr NativeMethodInfoPtr_set_depthPrimingMode_Public_set_Void_DepthPrimingMode_0;

		// Token: 0x04000E83 RID: 3715
		private static readonly IntPtr NativeMethodInfoPtr_get_colorGradingLutPass_Internal_get_ColorGradingLutPass_0;

		// Token: 0x04000E84 RID: 3716
		private static readonly IntPtr NativeMethodInfoPtr_get_postProcessPass_Internal_get_PostProcessPass_0;

		// Token: 0x04000E85 RID: 3717
		private static readonly IntPtr NativeMethodInfoPtr_get_finalPostProcessPass_Internal_get_PostProcessPass_0;

		// Token: 0x04000E86 RID: 3718
		private static readonly IntPtr NativeMethodInfoPtr_get_colorGradingLut_Internal_get_RenderTargetHandle_0;

		// Token: 0x04000E87 RID: 3719
		private static readonly IntPtr NativeMethodInfoPtr_get_deferredLights_Internal_get_DeferredLights_0;

		// Token: 0x04000E88 RID: 3720
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_UniversalRendererData_0;

		// Token: 0x04000E89 RID: 3721
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0;

		// Token: 0x04000E8A RID: 3722
		private static readonly IntPtr NativeMethodInfoPtr_SetupFinalPassDebug_Private_Void_byref_CameraData_0;

		// Token: 0x04000E8B RID: 3723
		private static readonly IntPtr NativeMethodInfoPtr_IsDepthPrimingEnabled_Private_Boolean_byref_CameraData_0;

		// Token: 0x04000E8C RID: 3724
		private static readonly IntPtr NativeMethodInfoPtr_Setup_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0;

		// Token: 0x04000E8D RID: 3725
		private static readonly IntPtr NativeMethodInfoPtr_SetupLights_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0;

		// Token: 0x04000E8E RID: 3726
		private static readonly IntPtr NativeMethodInfoPtr_SetupCullingParameters_Public_Virtual_Void_byref_ScriptableCullingParameters_byref_CameraData_0;

		// Token: 0x04000E8F RID: 3727
		private static readonly IntPtr NativeMethodInfoPtr_FinishRendering_Public_Virtual_Void_CommandBuffer_0;

		// Token: 0x04000E90 RID: 3728
		private static readonly IntPtr NativeMethodInfoPtr_EnqueueDeferred_Private_Void_byref_RenderingData_Boolean_Boolean_Boolean_Boolean_0;

		// Token: 0x04000E91 RID: 3729
		private static readonly IntPtr NativeMethodInfoPtr_GetRenderPassInputs_Private_RenderPassInputSummary_byref_RenderingData_0;

		// Token: 0x04000E92 RID: 3730
		private static readonly IntPtr NativeMethodInfoPtr_IsGLESDevice_Private_Boolean_0;

		// Token: 0x04000E93 RID: 3731
		private static readonly IntPtr NativeMethodInfoPtr_CreateCameraRenderTarget_Private_Void_ScriptableRenderContext_byref_RenderTextureDescriptor_Boolean_0;

		// Token: 0x04000E94 RID: 3732
		private static readonly IntPtr NativeMethodInfoPtr_PlatformRequiresExplicitMsaaResolve_Private_Boolean_0;

		// Token: 0x04000E95 RID: 3733
		private static readonly IntPtr NativeMethodInfoPtr_RequiresIntermediateColorTexture_Private_Boolean_byref_CameraData_0;

		// Token: 0x04000E96 RID: 3734
		private static readonly IntPtr NativeMethodInfoPtr_CanCopyDepth_Private_Boolean_byref_CameraData_0;

		// Token: 0x04000E97 RID: 3735
		private static readonly IntPtr NativeMethodInfoPtr_SwapColorBuffer_Internal_Virtual_Void_CommandBuffer_0;

		// Token: 0x04000E98 RID: 3736
		private static readonly IntPtr NativeMethodInfoPtr_GetCameraColorFrontBuffer_Internal_Virtual_RenderTargetIdentifier_CommandBuffer_0;

		// Token: 0x04000E99 RID: 3737
		private static readonly IntPtr NativeMethodInfoPtr_EnableSwapBufferMSAA_Internal_Virtual_Void_Boolean_0;

		// Token: 0x02000163 RID: 355
		public new static class Profiling : Object
		{
			// Token: 0x06001445 RID: 5189 RVA: 0x0005AFD8 File Offset: 0x000591D8
			// Note: this type is marked as 'beforefieldinit'.
			static Profiling()
			{
				Il2CppClassPointerStore<UniversalRenderer.Profiling>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "Profiling");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UniversalRenderer.Profiling>.NativeClassPtr);
				UniversalRenderer.Profiling.NativeFieldInfoPtr_k_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer.Profiling>.NativeClassPtr, "k_Name");
				UniversalRenderer.Profiling.NativeFieldInfoPtr_createCameraRenderTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer.Profiling>.NativeClassPtr, "createCameraRenderTarget");
			}

			// Token: 0x06001446 RID: 5190 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public Profiling(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000717 RID: 1815
			// (get) Token: 0x06001447 RID: 5191 RVA: 0x0005B02C File Offset: 0x0005922C
			// (set) Token: 0x06001448 RID: 5192 RVA: 0x0005B04C File Offset: 0x0005924C
			public unsafe static string k_Name
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UniversalRenderer.Profiling.NativeFieldInfoPtr_k_Name, (void*)(&intPtr));
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UniversalRenderer.Profiling.NativeFieldInfoPtr_k_Name, IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000718 RID: 1816
			// (get) Token: 0x06001449 RID: 5193 RVA: 0x0005B064 File Offset: 0x00059264
			// (set) Token: 0x0600144A RID: 5194 RVA: 0x0005B08F File Offset: 0x0005928F
			public unsafe static ProfilingSampler createCameraRenderTarget
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UniversalRenderer.Profiling.NativeFieldInfoPtr_createCameraRenderTarget, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UniversalRenderer.Profiling.NativeFieldInfoPtr_createCameraRenderTarget, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000E9A RID: 3738
			private static readonly IntPtr NativeFieldInfoPtr_k_Name;

			// Token: 0x04000E9B RID: 3739
			private static readonly IntPtr NativeFieldInfoPtr_createCameraRenderTarget;
		}

		// Token: 0x02000164 RID: 356
		[StructLayout(2)]
		public struct RenderPassInputSummary
		{
			// Token: 0x0600144B RID: 5195 RVA: 0x0005B0A4 File Offset: 0x000592A4
			// Note: this type is marked as 'beforefieldinit'.
			static RenderPassInputSummary()
			{
				Il2CppClassPointerStore<UniversalRenderer.RenderPassInputSummary>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "RenderPassInputSummary");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UniversalRenderer.RenderPassInputSummary>.NativeClassPtr);
				UniversalRenderer.RenderPassInputSummary.NativeFieldInfoPtr_requiresDepthTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer.RenderPassInputSummary>.NativeClassPtr, "requiresDepthTexture");
				UniversalRenderer.RenderPassInputSummary.NativeFieldInfoPtr_requiresDepthPrepass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer.RenderPassInputSummary>.NativeClassPtr, "requiresDepthPrepass");
				UniversalRenderer.RenderPassInputSummary.NativeFieldInfoPtr_requiresNormalsTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer.RenderPassInputSummary>.NativeClassPtr, "requiresNormalsTexture");
				UniversalRenderer.RenderPassInputSummary.NativeFieldInfoPtr_requiresColorTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer.RenderPassInputSummary>.NativeClassPtr, "requiresColorTexture");
				UniversalRenderer.RenderPassInputSummary.NativeFieldInfoPtr_requiresColorTextureCreated = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer.RenderPassInputSummary>.NativeClassPtr, "requiresColorTextureCreated");
				UniversalRenderer.RenderPassInputSummary.NativeFieldInfoPtr_requiresMotionVectors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer.RenderPassInputSummary>.NativeClassPtr, "requiresMotionVectors");
				UniversalRenderer.RenderPassInputSummary.NativeFieldInfoPtr_requiresDepthNormalAtEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer.RenderPassInputSummary>.NativeClassPtr, "requiresDepthNormalAtEvent");
				UniversalRenderer.RenderPassInputSummary.NativeFieldInfoPtr_requiresDepthTextureEarliestEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer.RenderPassInputSummary>.NativeClassPtr, "requiresDepthTextureEarliestEvent");
			}

			// Token: 0x0600144C RID: 5196 RVA: 0x0005B16F File Offset: 0x0005936F
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UniversalRenderer.RenderPassInputSummary>.NativeClassPtr, ref this));
			}

			// Token: 0x04000E9C RID: 3740
			private static readonly IntPtr NativeFieldInfoPtr_requiresDepthTexture;

			// Token: 0x04000E9D RID: 3741
			private static readonly IntPtr NativeFieldInfoPtr_requiresDepthPrepass;

			// Token: 0x04000E9E RID: 3742
			private static readonly IntPtr NativeFieldInfoPtr_requiresNormalsTexture;

			// Token: 0x04000E9F RID: 3743
			private static readonly IntPtr NativeFieldInfoPtr_requiresColorTexture;

			// Token: 0x04000EA0 RID: 3744
			private static readonly IntPtr NativeFieldInfoPtr_requiresColorTextureCreated;

			// Token: 0x04000EA1 RID: 3745
			private static readonly IntPtr NativeFieldInfoPtr_requiresMotionVectors;

			// Token: 0x04000EA2 RID: 3746
			private static readonly IntPtr NativeFieldInfoPtr_requiresDepthNormalAtEvent;

			// Token: 0x04000EA3 RID: 3747
			private static readonly IntPtr NativeFieldInfoPtr_requiresDepthTextureEarliestEvent;

			// Token: 0x04000EA4 RID: 3748
			[FieldOffset(0)]
			[MarshalAs(4)]
			public bool requiresDepthTexture;

			// Token: 0x04000EA5 RID: 3749
			[FieldOffset(1)]
			[MarshalAs(4)]
			public bool requiresDepthPrepass;

			// Token: 0x04000EA6 RID: 3750
			[FieldOffset(2)]
			[MarshalAs(4)]
			public bool requiresNormalsTexture;

			// Token: 0x04000EA7 RID: 3751
			[FieldOffset(3)]
			[MarshalAs(4)]
			public bool requiresColorTexture;

			// Token: 0x04000EA8 RID: 3752
			[FieldOffset(4)]
			[MarshalAs(4)]
			public bool requiresColorTextureCreated;

			// Token: 0x04000EA9 RID: 3753
			[FieldOffset(5)]
			[MarshalAs(4)]
			public bool requiresMotionVectors;

			// Token: 0x04000EAA RID: 3754
			[FieldOffset(8)]
			public RenderPassEvent requiresDepthNormalAtEvent;

			// Token: 0x04000EAB RID: 3755
			[FieldOffset(12)]
			public RenderPassEvent requiresDepthTextureEarliestEvent;
		}

		// Token: 0x02000165 RID: 357
		[ObfuscatedName("UnityEngine.Rendering.Universal.UniversalRenderer/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique : Object
		{
			// Token: 0x0600144D RID: 5197 RVA: 0x0005B184 File Offset: 0x00059384
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UniversalRenderer.ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderer.ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600144E RID: 5198 RVA: 0x0005B1D0 File Offset: 0x000593D0
			[CallerCount(0)]
			public unsafe bool _Setup_b__78_0(ScriptableRenderPass x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderer.ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique.NativeMethodInfoPtr__Setup_b__78_0_Internal_Boolean_ScriptableRenderPass_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600144F RID: 5199 RVA: 0x0005B238 File Offset: 0x00059438
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique()
			{
				Il2CppClassPointerStore<UniversalRenderer.ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UniversalRenderer>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UniversalRenderer.ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique>.NativeClassPtr);
				UniversalRenderer.ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer.ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique>.NativeClassPtr, "<>9");
				UniversalRenderer.ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique.NativeFieldInfoPtr___9__78_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderer.ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique>.NativeClassPtr, "<>9__78_0");
				UniversalRenderer.ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderer.ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique>.NativeClassPtr, 100665190);
				UniversalRenderer.ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique.NativeMethodInfoPtr__Setup_b__78_0_Internal_Boolean_ScriptableRenderPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderer.ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique>.NativeClassPtr, 100665191);
			}

			// Token: 0x06001450 RID: 5200 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000719 RID: 1817
			// (get) Token: 0x06001451 RID: 5201 RVA: 0x0005B2B4 File Offset: 0x000594B4
			// (set) Token: 0x06001452 RID: 5202 RVA: 0x0005B2DF File Offset: 0x000594DF
			public unsafe static UniversalRenderer.ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UniversalRenderer.ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UniversalRenderer.ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UniversalRenderer.ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700071A RID: 1818
			// (get) Token: 0x06001453 RID: 5203 RVA: 0x0005B2F4 File Offset: 0x000594F4
			// (set) Token: 0x06001454 RID: 5204 RVA: 0x0005B31F File Offset: 0x0005951F
			public unsafe static Predicate<ScriptableRenderPass> __9__78_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UniversalRenderer.ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique.NativeFieldInfoPtr___9__78_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<ScriptableRenderPass>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UniversalRenderer.ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique.NativeFieldInfoPtr___9__78_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000EAC RID: 3756
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000EAD RID: 3757
			private static readonly IntPtr NativeFieldInfoPtr___9__78_0;

			// Token: 0x04000EAE RID: 3758
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000EAF RID: 3759
			private static readonly IntPtr NativeMethodInfoPtr__Setup_b__78_0_Internal_Boolean_ScriptableRenderPass_0;
		}
	}
}
