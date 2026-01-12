using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Rendering.Universal.Internal;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000048 RID: 72
	public class Renderer2D : ScriptableRenderer
	{
		// Token: 0x17000171 RID: 369
		// (get) Token: 0x0600044D RID: 1101 RVA: 0x00016958 File Offset: 0x00014B58
		public unsafe bool createColorTexture
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2D.NativeMethodInfoPtr_get_createColorTexture_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x0600044E RID: 1102 RVA: 0x000169A8 File Offset: 0x00014BA8
		public unsafe bool createDepthTexture
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2D.NativeMethodInfoPtr_get_createDepthTexture_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x0600044F RID: 1103 RVA: 0x000169F8 File Offset: 0x00014BF8
		public unsafe ColorGradingLutPass colorGradingLutPass
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2D.NativeMethodInfoPtr_get_colorGradingLutPass_Internal_get_ColorGradingLutPass_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ColorGradingLutPass>(intPtr3) : null;
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x00016A50 File Offset: 0x00014C50
		public unsafe PostProcessPass postProcessPass
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2D.NativeMethodInfoPtr_get_postProcessPass_Internal_get_PostProcessPass_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PostProcessPass>(intPtr3) : null;
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000451 RID: 1105 RVA: 0x00016AA8 File Offset: 0x00014CA8
		public unsafe PostProcessPass finalPostProcessPass
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2D.NativeMethodInfoPtr_get_finalPostProcessPass_Internal_get_PostProcessPass_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PostProcessPass>(intPtr3) : null;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000452 RID: 1106 RVA: 0x00016B00 File Offset: 0x00014D00
		public unsafe RenderTargetHandle afterPostProcessColorHandle
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2D.NativeMethodInfoPtr_get_afterPostProcessColorHandle_Internal_get_RenderTargetHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000453 RID: 1107 RVA: 0x00016B50 File Offset: 0x00014D50
		public unsafe RenderTargetHandle colorGradingLutHandle
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2D.NativeMethodInfoPtr_get_colorGradingLutHandle_Internal_get_RenderTargetHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x00016BA0 File Offset: 0x00014DA0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 506384, RefRangeEnd = 506387, XrefRangeStart = 506384, XrefRangeEnd = 506387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int SupportedCameraStackingTypes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Renderer2D.NativeMethodInfoPtr_SupportedCameraStackingTypes_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x00016BFC File Offset: 0x00014DFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 724958, RefRangeEnd = 724959, XrefRangeStart = 724898, XrefRangeEnd = 724958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Renderer2D(Renderer2DData data)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Renderer2D>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2D.NativeMethodInfoPtr__ctor_Public_Void_Renderer2DData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x00016C60 File Offset: 0x00014E60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 724959, XrefRangeEnd = 724960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Renderer2D.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x00016CC0 File Offset: 0x00014EC0
		[CallerCount(0)]
		public unsafe Renderer2DData GetRenderer2DData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2D.NativeMethodInfoPtr_GetRenderer2DData_Public_Renderer2DData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Renderer2DData>(intPtr3) : null;
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x00016D18 File Offset: 0x00014F18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 724961, RefRangeEnd = 724962, XrefRangeStart = 724960, XrefRangeEnd = 724961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateRenderTextures(ref CameraData cameraData, bool forceCreateColorTexture, FilterMode colorTextureFilterMode, CommandBuffer cmd, out RenderTargetHandle colorTargetHandle, out RenderTargetHandle depthTargetHandle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref forceCreateColorTexture;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorTextureFilterMode;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &colorTargetHandle;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &depthTargetHandle;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2D.NativeMethodInfoPtr_CreateRenderTextures_Private_Void_byref_CameraData_Boolean_FilterMode_CommandBuffer_byref_RenderTargetHandle_byref_RenderTargetHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x00016DD8 File Offset: 0x00014FD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 724962, XrefRangeEnd = 725055, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Renderer2D.NativeMethodInfoPtr_Setup_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x00016E50 File Offset: 0x00015050
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 725055, XrefRangeEnd = 725064, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Renderer2D.NativeMethodInfoPtr_SetupCullingParameters_Public_Virtual_Void_byref_ScriptableCullingParameters_byref_CameraData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x00016ECC File Offset: 0x000150CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 725064, XrefRangeEnd = 725071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void FinishRendering(CommandBuffer cmd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Renderer2D.NativeMethodInfoPtr_FinishRendering_Public_Virtual_Void_CommandBuffer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x00016F30 File Offset: 0x00015130
		// Note: this type is marked as 'beforefieldinit'.
		static Renderer2D()
		{
			Il2CppClassPointerStore<Renderer2D>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "Renderer2D");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Renderer2D>.NativeClassPtr);
			Renderer2D.NativeFieldInfoPtr_k_DepthBufferBits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2D>.NativeClassPtr, "k_DepthBufferBits");
			Renderer2D.NativeFieldInfoPtr_m_Render2DLightingPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2D>.NativeClassPtr, "m_Render2DLightingPass");
			Renderer2D.NativeFieldInfoPtr_m_PixelPerfectBackgroundPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2D>.NativeClassPtr, "m_PixelPerfectBackgroundPass");
			Renderer2D.NativeFieldInfoPtr_m_FinalBlitPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2D>.NativeClassPtr, "m_FinalBlitPass");
			Renderer2D.NativeFieldInfoPtr_m_LightCullResult = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2D>.NativeClassPtr, "m_LightCullResult");
			Renderer2D.NativeFieldInfoPtr_m_ProfilingSampler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2D>.NativeClassPtr, "m_ProfilingSampler");
			Renderer2D.NativeFieldInfoPtr_m_UseDepthStencilBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2D>.NativeClassPtr, "m_UseDepthStencilBuffer");
			Renderer2D.NativeFieldInfoPtr_m_CreateColorTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2D>.NativeClassPtr, "m_CreateColorTexture");
			Renderer2D.NativeFieldInfoPtr_m_CreateDepthTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2D>.NativeClassPtr, "m_CreateDepthTexture");
			Renderer2D.NativeFieldInfoPtr_k_ColorTextureHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2D>.NativeClassPtr, "k_ColorTextureHandle");
			Renderer2D.NativeFieldInfoPtr_k_DepthTextureHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2D>.NativeClassPtr, "k_DepthTextureHandle");
			Renderer2D.NativeFieldInfoPtr_m_BlitMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2D>.NativeClassPtr, "m_BlitMaterial");
			Renderer2D.NativeFieldInfoPtr_m_SamplingMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2D>.NativeClassPtr, "m_SamplingMaterial");
			Renderer2D.NativeFieldInfoPtr_m_Renderer2DData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2D>.NativeClassPtr, "m_Renderer2DData");
			Renderer2D.NativeFieldInfoPtr_m_PostProcessPasses = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2D>.NativeClassPtr, "m_PostProcessPasses");
			Renderer2D.NativeMethodInfoPtr_get_createColorTexture_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2D>.NativeClassPtr, 100663772);
			Renderer2D.NativeMethodInfoPtr_get_createDepthTexture_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2D>.NativeClassPtr, 100663773);
			Renderer2D.NativeMethodInfoPtr_get_colorGradingLutPass_Internal_get_ColorGradingLutPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2D>.NativeClassPtr, 100663774);
			Renderer2D.NativeMethodInfoPtr_get_postProcessPass_Internal_get_PostProcessPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2D>.NativeClassPtr, 100663775);
			Renderer2D.NativeMethodInfoPtr_get_finalPostProcessPass_Internal_get_PostProcessPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2D>.NativeClassPtr, 100663776);
			Renderer2D.NativeMethodInfoPtr_get_afterPostProcessColorHandle_Internal_get_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2D>.NativeClassPtr, 100663777);
			Renderer2D.NativeMethodInfoPtr_get_colorGradingLutHandle_Internal_get_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2D>.NativeClassPtr, 100663778);
			Renderer2D.NativeMethodInfoPtr_SupportedCameraStackingTypes_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2D>.NativeClassPtr, 100663779);
			Renderer2D.NativeMethodInfoPtr__ctor_Public_Void_Renderer2DData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2D>.NativeClassPtr, 100663780);
			Renderer2D.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2D>.NativeClassPtr, 100663781);
			Renderer2D.NativeMethodInfoPtr_GetRenderer2DData_Public_Renderer2DData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2D>.NativeClassPtr, 100663782);
			Renderer2D.NativeMethodInfoPtr_CreateRenderTextures_Private_Void_byref_CameraData_Boolean_FilterMode_CommandBuffer_byref_RenderTargetHandle_byref_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2D>.NativeClassPtr, 100663783);
			Renderer2D.NativeMethodInfoPtr_Setup_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2D>.NativeClassPtr, 100663784);
			Renderer2D.NativeMethodInfoPtr_SetupCullingParameters_Public_Virtual_Void_byref_ScriptableCullingParameters_byref_CameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2D>.NativeClassPtr, 100663785);
			Renderer2D.NativeMethodInfoPtr_FinishRendering_Public_Virtual_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2D>.NativeClassPtr, 100663786);
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x000171B8 File Offset: 0x000153B8
		public Renderer2D(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x0600045E RID: 1118 RVA: 0x000171C4 File Offset: 0x000153C4
		// (set) Token: 0x0600045F RID: 1119 RVA: 0x000171E2 File Offset: 0x000153E2
		public unsafe static int k_DepthBufferBits
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Renderer2D.NativeFieldInfoPtr_k_DepthBufferBits, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Renderer2D.NativeFieldInfoPtr_k_DepthBufferBits, (void*)(&value));
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000460 RID: 1120 RVA: 0x000171F4 File Offset: 0x000153F4
		// (set) Token: 0x06000461 RID: 1121 RVA: 0x00017228 File Offset: 0x00015428
		public unsafe Render2DLightingPass m_Render2DLightingPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2D.NativeFieldInfoPtr_m_Render2DLightingPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Render2DLightingPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2D.NativeFieldInfoPtr_m_Render2DLightingPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000462 RID: 1122 RVA: 0x00017250 File Offset: 0x00015450
		// (set) Token: 0x06000463 RID: 1123 RVA: 0x00017284 File Offset: 0x00015484
		public unsafe PixelPerfectBackgroundPass m_PixelPerfectBackgroundPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2D.NativeFieldInfoPtr_m_PixelPerfectBackgroundPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PixelPerfectBackgroundPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2D.NativeFieldInfoPtr_m_PixelPerfectBackgroundPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000464 RID: 1124 RVA: 0x000172AC File Offset: 0x000154AC
		// (set) Token: 0x06000465 RID: 1125 RVA: 0x000172E0 File Offset: 0x000154E0
		public unsafe FinalBlitPass m_FinalBlitPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2D.NativeFieldInfoPtr_m_FinalBlitPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FinalBlitPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2D.NativeFieldInfoPtr_m_FinalBlitPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000466 RID: 1126 RVA: 0x00017308 File Offset: 0x00015508
		// (set) Token: 0x06000467 RID: 1127 RVA: 0x0001733C File Offset: 0x0001553C
		public unsafe Light2DCullResult m_LightCullResult
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2D.NativeFieldInfoPtr_m_LightCullResult);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Light2DCullResult>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2D.NativeFieldInfoPtr_m_LightCullResult), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000468 RID: 1128 RVA: 0x00017364 File Offset: 0x00015564
		// (set) Token: 0x06000469 RID: 1129 RVA: 0x0001738F File Offset: 0x0001558F
		public unsafe static ProfilingSampler m_ProfilingSampler
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Renderer2D.NativeFieldInfoPtr_m_ProfilingSampler, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Renderer2D.NativeFieldInfoPtr_m_ProfilingSampler, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x0600046A RID: 1130 RVA: 0x000173A4 File Offset: 0x000155A4
		// (set) Token: 0x0600046B RID: 1131 RVA: 0x000173CC File Offset: 0x000155CC
		public unsafe bool m_UseDepthStencilBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2D.NativeFieldInfoPtr_m_UseDepthStencilBuffer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2D.NativeFieldInfoPtr_m_UseDepthStencilBuffer)) = value;
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x0600046C RID: 1132 RVA: 0x000173F0 File Offset: 0x000155F0
		// (set) Token: 0x0600046D RID: 1133 RVA: 0x00017418 File Offset: 0x00015618
		public unsafe bool m_CreateColorTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2D.NativeFieldInfoPtr_m_CreateColorTexture);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2D.NativeFieldInfoPtr_m_CreateColorTexture)) = value;
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x0600046E RID: 1134 RVA: 0x0001743C File Offset: 0x0001563C
		// (set) Token: 0x0600046F RID: 1135 RVA: 0x00017464 File Offset: 0x00015664
		public unsafe bool m_CreateDepthTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2D.NativeFieldInfoPtr_m_CreateDepthTexture);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2D.NativeFieldInfoPtr_m_CreateDepthTexture)) = value;
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000470 RID: 1136 RVA: 0x00017488 File Offset: 0x00015688
		// (set) Token: 0x06000471 RID: 1137 RVA: 0x000174B0 File Offset: 0x000156B0
		public unsafe RenderTargetHandle k_ColorTextureHandle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2D.NativeFieldInfoPtr_k_ColorTextureHandle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2D.NativeFieldInfoPtr_k_ColorTextureHandle)) = value;
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000472 RID: 1138 RVA: 0x000174D4 File Offset: 0x000156D4
		// (set) Token: 0x06000473 RID: 1139 RVA: 0x000174FC File Offset: 0x000156FC
		public unsafe RenderTargetHandle k_DepthTextureHandle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2D.NativeFieldInfoPtr_k_DepthTextureHandle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2D.NativeFieldInfoPtr_k_DepthTextureHandle)) = value;
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000474 RID: 1140 RVA: 0x00017520 File Offset: 0x00015720
		// (set) Token: 0x06000475 RID: 1141 RVA: 0x00017554 File Offset: 0x00015754
		public unsafe Material m_BlitMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2D.NativeFieldInfoPtr_m_BlitMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2D.NativeFieldInfoPtr_m_BlitMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000476 RID: 1142 RVA: 0x0001757C File Offset: 0x0001577C
		// (set) Token: 0x06000477 RID: 1143 RVA: 0x000175B0 File Offset: 0x000157B0
		public unsafe Material m_SamplingMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2D.NativeFieldInfoPtr_m_SamplingMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2D.NativeFieldInfoPtr_m_SamplingMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000478 RID: 1144 RVA: 0x000175D8 File Offset: 0x000157D8
		// (set) Token: 0x06000479 RID: 1145 RVA: 0x0001760C File Offset: 0x0001580C
		public unsafe Renderer2DData m_Renderer2DData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2D.NativeFieldInfoPtr_m_Renderer2DData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Renderer2DData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2D.NativeFieldInfoPtr_m_Renderer2DData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x00017634 File Offset: 0x00015834
		// (set) Token: 0x0600047B RID: 1147 RVA: 0x00017666 File Offset: 0x00015866
		public PostProcessPasses m_PostProcessPasses
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2D.NativeFieldInfoPtr_m_PostProcessPasses);
				return new PostProcessPasses(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<PostProcessPasses>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2D.NativeFieldInfoPtr_m_PostProcessPasses), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<PostProcessPasses>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x04000374 RID: 884
		private static readonly IntPtr NativeFieldInfoPtr_k_DepthBufferBits;

		// Token: 0x04000375 RID: 885
		private static readonly IntPtr NativeFieldInfoPtr_m_Render2DLightingPass;

		// Token: 0x04000376 RID: 886
		private static readonly IntPtr NativeFieldInfoPtr_m_PixelPerfectBackgroundPass;

		// Token: 0x04000377 RID: 887
		private static readonly IntPtr NativeFieldInfoPtr_m_FinalBlitPass;

		// Token: 0x04000378 RID: 888
		private static readonly IntPtr NativeFieldInfoPtr_m_LightCullResult;

		// Token: 0x04000379 RID: 889
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilingSampler;

		// Token: 0x0400037A RID: 890
		private static readonly IntPtr NativeFieldInfoPtr_m_UseDepthStencilBuffer;

		// Token: 0x0400037B RID: 891
		private static readonly IntPtr NativeFieldInfoPtr_m_CreateColorTexture;

		// Token: 0x0400037C RID: 892
		private static readonly IntPtr NativeFieldInfoPtr_m_CreateDepthTexture;

		// Token: 0x0400037D RID: 893
		private static readonly IntPtr NativeFieldInfoPtr_k_ColorTextureHandle;

		// Token: 0x0400037E RID: 894
		private static readonly IntPtr NativeFieldInfoPtr_k_DepthTextureHandle;

		// Token: 0x0400037F RID: 895
		private static readonly IntPtr NativeFieldInfoPtr_m_BlitMaterial;

		// Token: 0x04000380 RID: 896
		private static readonly IntPtr NativeFieldInfoPtr_m_SamplingMaterial;

		// Token: 0x04000381 RID: 897
		private static readonly IntPtr NativeFieldInfoPtr_m_Renderer2DData;

		// Token: 0x04000382 RID: 898
		private static readonly IntPtr NativeFieldInfoPtr_m_PostProcessPasses;

		// Token: 0x04000383 RID: 899
		private static readonly IntPtr NativeMethodInfoPtr_get_createColorTexture_Internal_get_Boolean_0;

		// Token: 0x04000384 RID: 900
		private static readonly IntPtr NativeMethodInfoPtr_get_createDepthTexture_Internal_get_Boolean_0;

		// Token: 0x04000385 RID: 901
		private static readonly IntPtr NativeMethodInfoPtr_get_colorGradingLutPass_Internal_get_ColorGradingLutPass_0;

		// Token: 0x04000386 RID: 902
		private static readonly IntPtr NativeMethodInfoPtr_get_postProcessPass_Internal_get_PostProcessPass_0;

		// Token: 0x04000387 RID: 903
		private static readonly IntPtr NativeMethodInfoPtr_get_finalPostProcessPass_Internal_get_PostProcessPass_0;

		// Token: 0x04000388 RID: 904
		private static readonly IntPtr NativeMethodInfoPtr_get_afterPostProcessColorHandle_Internal_get_RenderTargetHandle_0;

		// Token: 0x04000389 RID: 905
		private static readonly IntPtr NativeMethodInfoPtr_get_colorGradingLutHandle_Internal_get_RenderTargetHandle_0;

		// Token: 0x0400038A RID: 906
		private static readonly IntPtr NativeMethodInfoPtr_SupportedCameraStackingTypes_Public_Virtual_Int32_0;

		// Token: 0x0400038B RID: 907
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Renderer2DData_0;

		// Token: 0x0400038C RID: 908
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0;

		// Token: 0x0400038D RID: 909
		private static readonly IntPtr NativeMethodInfoPtr_GetRenderer2DData_Public_Renderer2DData_0;

		// Token: 0x0400038E RID: 910
		private static readonly IntPtr NativeMethodInfoPtr_CreateRenderTextures_Private_Void_byref_CameraData_Boolean_FilterMode_CommandBuffer_byref_RenderTargetHandle_byref_RenderTargetHandle_0;

		// Token: 0x0400038F RID: 911
		private static readonly IntPtr NativeMethodInfoPtr_Setup_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0;

		// Token: 0x04000390 RID: 912
		private static readonly IntPtr NativeMethodInfoPtr_SetupCullingParameters_Public_Virtual_Void_byref_ScriptableCullingParameters_byref_CameraData_0;

		// Token: 0x04000391 RID: 913
		private static readonly IntPtr NativeMethodInfoPtr_FinishRendering_Public_Virtual_Void_CommandBuffer_0;

		// Token: 0x02000049 RID: 73
		[ObfuscatedName("UnityEngine.Rendering.Universal.Renderer2D/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique : Object
		{
			// Token: 0x0600047C RID: 1148 RVA: 0x0001769C File Offset: 0x0001589C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Renderer2D.ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2D.ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600047D RID: 1149 RVA: 0x000176E8 File Offset: 0x000158E8
			[CallerCount(0)]
			public unsafe bool _Setup_b__34_0(ScriptableRenderPass x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2D.ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique.NativeMethodInfoPtr__Setup_b__34_0_Internal_Boolean_ScriptableRenderPass_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600047E RID: 1150 RVA: 0x00017750 File Offset: 0x00015950
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique()
			{
				Il2CppClassPointerStore<Renderer2D.ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Renderer2D>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Renderer2D.ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique>.NativeClassPtr);
				Renderer2D.ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2D.ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique>.NativeClassPtr, "<>9");
				Renderer2D.ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique.NativeFieldInfoPtr___9__34_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2D.ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique>.NativeClassPtr, "<>9__34_0");
				Renderer2D.ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2D.ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique>.NativeClassPtr, 100663789);
				Renderer2D.ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique.NativeMethodInfoPtr__Setup_b__34_0_Internal_Boolean_ScriptableRenderPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2D.ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique>.NativeClassPtr, 100663790);
			}

			// Token: 0x0600047F RID: 1151 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000178 RID: 376
			// (get) Token: 0x06000480 RID: 1152 RVA: 0x000177CC File Offset: 0x000159CC
			// (set) Token: 0x06000481 RID: 1153 RVA: 0x000177F7 File Offset: 0x000159F7
			public unsafe static Renderer2D.ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Renderer2D.ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Renderer2D.ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Renderer2D.ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000179 RID: 377
			// (get) Token: 0x06000482 RID: 1154 RVA: 0x0001780C File Offset: 0x00015A0C
			// (set) Token: 0x06000483 RID: 1155 RVA: 0x00017837 File Offset: 0x00015A37
			public unsafe static Predicate<ScriptableRenderPass> __9__34_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Renderer2D.ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique.NativeFieldInfoPtr___9__34_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<ScriptableRenderPass>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Renderer2D.ObjectCompilerGeneratedNPrivateSealedObPr1ScUnique.NativeFieldInfoPtr___9__34_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000392 RID: 914
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000393 RID: 915
			private static readonly IntPtr NativeFieldInfoPtr___9__34_0;

			// Token: 0x04000394 RID: 916
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000395 RID: 917
			private static readonly IntPtr NativeMethodInfoPtr__Setup_b__34_0_Internal_Boolean_ScriptableRenderPass_0;
		}
	}
}
