using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200003E RID: 62
	public class Render2DLightingPass : ScriptableRenderPass
	{
		// Token: 0x06000363 RID: 867 RVA: 0x00012A5C File Offset: 0x00010C5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 723644, XrefRangeEnd = 723649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Render2DLightingPass(Renderer2DData rendererData, Material blitMaterial, Material samplingMaterial)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Render2DLightingPass>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rendererData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(blitMaterial);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(samplingMaterial);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Render2DLightingPass.NativeMethodInfoPtr__ctor_Public_Void_Renderer2DData_Material_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000364 RID: 868 RVA: 0x00012AF0 File Offset: 0x00010CF0
		[CallerCount(0)]
		public unsafe void Setup(bool useDepth)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref useDepth;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Render2DLightingPass.NativeMethodInfoPtr_Setup_Internal_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000365 RID: 869 RVA: 0x00012B44 File Offset: 0x00010D44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 723649, XrefRangeEnd = 723654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetTransparencySortingMode(Camera camera, ref SortingSettings sortingSettings)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &sortingSettings;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Render2DLightingPass.NativeMethodInfoPtr_GetTransparencySortingMode_Private_Void_Camera_byref_SortingSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000366 RID: 870 RVA: 0x00012BB4 File Offset: 0x00010DB4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 723701, RefRangeEnd = 723704, XrefRangeStart = 723654, XrefRangeEnd = 723701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyCameraSortingLayerRenderTexture(ScriptableRenderContext context, RenderingData renderingData, RenderBufferStoreAction mainTargetStoreAction)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mainTargetStoreAction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Render2DLightingPass.NativeMethodInfoPtr_CopyCameraSortingLayerRenderTexture_Private_Void_ScriptableRenderContext_RenderingData_RenderBufferStoreAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000367 RID: 871 RVA: 0x00012C38 File Offset: 0x00010E38
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 723711, RefRangeEnd = 723714, XrefRangeStart = 723704, XrefRangeEnd = 723711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe short GetCameraSortingLayerBoundsIndex()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Render2DLightingPass.NativeMethodInfoPtr_GetCameraSortingLayerBoundsIndex_Private_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000368 RID: 872 RVA: 0x00012C88 File Offset: 0x00010E88
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 723724, RefRangeEnd = 723725, XrefRangeStart = 723714, XrefRangeEnd = 723724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DetermineWhenToResolve(int startIndex, int batchesDrawn, int batchCount, Il2CppStructArray<LayerBatch> layerBatches, out int resolveDuringBatch, out bool resolveIsAfterCopy)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref startIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref batchesDrawn;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref batchCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(layerBatches);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &resolveDuringBatch;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &resolveIsAfterCopy;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Render2DLightingPass.NativeMethodInfoPtr_DetermineWhenToResolve_Private_Void_Int32_Int32_Int32_Il2CppStructArray_1_LayerBatch_byref_Int32_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000369 RID: 873 RVA: 0x00012D44 File Offset: 0x00010F44
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 723747, RefRangeEnd = 723752, XrefRangeStart = 723725, XrefRangeEnd = 723747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Render(ScriptableRenderContext context, CommandBuffer cmd, ref RenderingData renderingData, ref FilteringSettings filterSettings, DrawingSettings drawSettings)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &filterSettings;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref drawSettings;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Render2DLightingPass.NativeMethodInfoPtr_Render_Private_Void_ScriptableRenderContext_CommandBuffer_byref_RenderingData_byref_FilteringSettings_DrawingSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600036A RID: 874 RVA: 0x00012DF0 File Offset: 0x00010FF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 723864, RefRangeEnd = 723865, XrefRangeStart = 723752, XrefRangeEnd = 723864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int DrawLayerBatches(Il2CppStructArray<LayerBatch> layerBatches, int batchCount, int startIndex, CommandBuffer cmd, ScriptableRenderContext context, ref RenderingData renderingData, ref FilteringSettings filterSettings, ref DrawingSettings normalsDrawSettings, ref DrawingSettings drawSettings, ref RenderTextureDescriptor desc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(layerBatches);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref batchCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref context;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &filterSettings;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &normalsDrawSettings;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &drawSettings;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &desc;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Render2DLightingPass.NativeMethodInfoPtr_DrawLayerBatches_Private_Int32_Il2CppStructArray_1_LayerBatch_Int32_Int32_CommandBuffer_ScriptableRenderContext_byref_RenderingData_byref_FilteringSettings_byref_DrawingSettings_byref_DrawingSettings_byref_RenderTextureDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600036B RID: 875 RVA: 0x00012F14 File Offset: 0x00011114
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 723865, XrefRangeEnd = 724042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Render2DLightingPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x0600036C RID: 876 RVA: 0x00012F8C File Offset: 0x0001118C
		public unsafe virtual Renderer2DData UnityEngine.Rendering.Universal.IRenderPass2D.rendererData
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Render2DLightingPass.NativeMethodInfoPtr_UnityEngine_Rendering_Universal_IRenderPass2D_get_rendererData_Private_Virtual_Final_New_get_Renderer2DData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Renderer2DData>(intPtr3) : null;
			}
		}

		// Token: 0x0600036D RID: 877 RVA: 0x00012FE4 File Offset: 0x000111E4
		// Note: this type is marked as 'beforefieldinit'.
		static Render2DLightingPass()
		{
			Il2CppClassPointerStore<Render2DLightingPass>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "Render2DLightingPass");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Render2DLightingPass>.NativeClassPtr);
			Render2DLightingPass.NativeFieldInfoPtr_k_HDREmulationScaleID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Render2DLightingPass>.NativeClassPtr, "k_HDREmulationScaleID");
			Render2DLightingPass.NativeFieldInfoPtr_k_InverseHDREmulationScaleID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Render2DLightingPass>.NativeClassPtr, "k_InverseHDREmulationScaleID");
			Render2DLightingPass.NativeFieldInfoPtr_k_UseSceneLightingID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Render2DLightingPass>.NativeClassPtr, "k_UseSceneLightingID");
			Render2DLightingPass.NativeFieldInfoPtr_k_RendererColorID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Render2DLightingPass>.NativeClassPtr, "k_RendererColorID");
			Render2DLightingPass.NativeFieldInfoPtr_k_CameraSortingLayerTextureID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Render2DLightingPass>.NativeClassPtr, "k_CameraSortingLayerTextureID");
			Render2DLightingPass.NativeFieldInfoPtr_k_ShapeLightTextureIDs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Render2DLightingPass>.NativeClassPtr, "k_ShapeLightTextureIDs");
			Render2DLightingPass.NativeFieldInfoPtr_k_CombinedRenderingPassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Render2DLightingPass>.NativeClassPtr, "k_CombinedRenderingPassName");
			Render2DLightingPass.NativeFieldInfoPtr_k_NormalsRenderingPassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Render2DLightingPass>.NativeClassPtr, "k_NormalsRenderingPassName");
			Render2DLightingPass.NativeFieldInfoPtr_k_LegacyPassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Render2DLightingPass>.NativeClassPtr, "k_LegacyPassName");
			Render2DLightingPass.NativeFieldInfoPtr_k_ShaderTags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Render2DLightingPass>.NativeClassPtr, "k_ShaderTags");
			Render2DLightingPass.NativeFieldInfoPtr_m_ProfilingDrawLights = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Render2DLightingPass>.NativeClassPtr, "m_ProfilingDrawLights");
			Render2DLightingPass.NativeFieldInfoPtr_m_ProfilingDrawLightTextures = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Render2DLightingPass>.NativeClassPtr, "m_ProfilingDrawLightTextures");
			Render2DLightingPass.NativeFieldInfoPtr_m_ProfilingDrawRenderers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Render2DLightingPass>.NativeClassPtr, "m_ProfilingDrawRenderers");
			Render2DLightingPass.NativeFieldInfoPtr_m_ProfilingDrawLayerBatch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Render2DLightingPass>.NativeClassPtr, "m_ProfilingDrawLayerBatch");
			Render2DLightingPass.NativeFieldInfoPtr_m_ProfilingSamplerUnlit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Render2DLightingPass>.NativeClassPtr, "m_ProfilingSamplerUnlit");
			Render2DLightingPass.NativeFieldInfoPtr_m_BlitMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Render2DLightingPass>.NativeClassPtr, "m_BlitMaterial");
			Render2DLightingPass.NativeFieldInfoPtr_m_SamplingMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Render2DLightingPass>.NativeClassPtr, "m_SamplingMaterial");
			Render2DLightingPass.NativeFieldInfoPtr_m_Renderer2DData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Render2DLightingPass>.NativeClassPtr, "m_Renderer2DData");
			Render2DLightingPass.NativeFieldInfoPtr_m_NeedsDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Render2DLightingPass>.NativeClassPtr, "m_NeedsDepth");
			Render2DLightingPass.NativeFieldInfoPtr_m_CameraSortingLayerBoundsIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Render2DLightingPass>.NativeClassPtr, "m_CameraSortingLayerBoundsIndex");
			Render2DLightingPass.NativeMethodInfoPtr__ctor_Public_Void_Renderer2DData_Material_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Render2DLightingPass>.NativeClassPtr, 100663697);
			Render2DLightingPass.NativeMethodInfoPtr_Setup_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Render2DLightingPass>.NativeClassPtr, 100663698);
			Render2DLightingPass.NativeMethodInfoPtr_GetTransparencySortingMode_Private_Void_Camera_byref_SortingSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Render2DLightingPass>.NativeClassPtr, 100663699);
			Render2DLightingPass.NativeMethodInfoPtr_CopyCameraSortingLayerRenderTexture_Private_Void_ScriptableRenderContext_RenderingData_RenderBufferStoreAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Render2DLightingPass>.NativeClassPtr, 100663700);
			Render2DLightingPass.NativeMethodInfoPtr_GetCameraSortingLayerBoundsIndex_Private_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Render2DLightingPass>.NativeClassPtr, 100663701);
			Render2DLightingPass.NativeMethodInfoPtr_DetermineWhenToResolve_Private_Void_Int32_Int32_Int32_Il2CppStructArray_1_LayerBatch_byref_Int32_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Render2DLightingPass>.NativeClassPtr, 100663702);
			Render2DLightingPass.NativeMethodInfoPtr_Render_Private_Void_ScriptableRenderContext_CommandBuffer_byref_RenderingData_byref_FilteringSettings_DrawingSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Render2DLightingPass>.NativeClassPtr, 100663703);
			Render2DLightingPass.NativeMethodInfoPtr_DrawLayerBatches_Private_Int32_Il2CppStructArray_1_LayerBatch_Int32_Int32_CommandBuffer_ScriptableRenderContext_byref_RenderingData_byref_FilteringSettings_byref_DrawingSettings_byref_DrawingSettings_byref_RenderTextureDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Render2DLightingPass>.NativeClassPtr, 100663704);
			Render2DLightingPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Render2DLightingPass>.NativeClassPtr, 100663705);
			Render2DLightingPass.NativeMethodInfoPtr_UnityEngine_Rendering_Universal_IRenderPass2D_get_rendererData_Private_Virtual_Final_New_get_Renderer2DData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Render2DLightingPass>.NativeClassPtr, 100663706);
		}

		// Token: 0x0600036E RID: 878 RVA: 0x00003854 File Offset: 0x00001A54
		public Render2DLightingPass(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x0600036F RID: 879 RVA: 0x0001326C File Offset: 0x0001146C
		// (set) Token: 0x06000370 RID: 880 RVA: 0x0001328A File Offset: 0x0001148A
		public unsafe static int k_HDREmulationScaleID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Render2DLightingPass.NativeFieldInfoPtr_k_HDREmulationScaleID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Render2DLightingPass.NativeFieldInfoPtr_k_HDREmulationScaleID, (void*)(&value));
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000371 RID: 881 RVA: 0x0001329C File Offset: 0x0001149C
		// (set) Token: 0x06000372 RID: 882 RVA: 0x000132BA File Offset: 0x000114BA
		public unsafe static int k_InverseHDREmulationScaleID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Render2DLightingPass.NativeFieldInfoPtr_k_InverseHDREmulationScaleID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Render2DLightingPass.NativeFieldInfoPtr_k_InverseHDREmulationScaleID, (void*)(&value));
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000373 RID: 883 RVA: 0x000132CC File Offset: 0x000114CC
		// (set) Token: 0x06000374 RID: 884 RVA: 0x000132EA File Offset: 0x000114EA
		public unsafe static int k_UseSceneLightingID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Render2DLightingPass.NativeFieldInfoPtr_k_UseSceneLightingID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Render2DLightingPass.NativeFieldInfoPtr_k_UseSceneLightingID, (void*)(&value));
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000375 RID: 885 RVA: 0x000132FC File Offset: 0x000114FC
		// (set) Token: 0x06000376 RID: 886 RVA: 0x0001331A File Offset: 0x0001151A
		public unsafe static int k_RendererColorID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Render2DLightingPass.NativeFieldInfoPtr_k_RendererColorID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Render2DLightingPass.NativeFieldInfoPtr_k_RendererColorID, (void*)(&value));
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000377 RID: 887 RVA: 0x0001332C File Offset: 0x0001152C
		// (set) Token: 0x06000378 RID: 888 RVA: 0x0001334A File Offset: 0x0001154A
		public unsafe static int k_CameraSortingLayerTextureID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Render2DLightingPass.NativeFieldInfoPtr_k_CameraSortingLayerTextureID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Render2DLightingPass.NativeFieldInfoPtr_k_CameraSortingLayerTextureID, (void*)(&value));
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000379 RID: 889 RVA: 0x0001335C File Offset: 0x0001155C
		// (set) Token: 0x0600037A RID: 890 RVA: 0x00013387 File Offset: 0x00011587
		public unsafe static Il2CppStructArray<int> k_ShapeLightTextureIDs
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Render2DLightingPass.NativeFieldInfoPtr_k_ShapeLightTextureIDs, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Render2DLightingPass.NativeFieldInfoPtr_k_ShapeLightTextureIDs, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x0600037B RID: 891 RVA: 0x0001339C File Offset: 0x0001159C
		// (set) Token: 0x0600037C RID: 892 RVA: 0x000133BA File Offset: 0x000115BA
		public unsafe static ShaderTagId k_CombinedRenderingPassName
		{
			get
			{
				ShaderTagId shaderTagId;
				IL2CPP.il2cpp_field_static_get_value(Render2DLightingPass.NativeFieldInfoPtr_k_CombinedRenderingPassName, (void*)(&shaderTagId));
				return shaderTagId;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Render2DLightingPass.NativeFieldInfoPtr_k_CombinedRenderingPassName, (void*)(&value));
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x0600037D RID: 893 RVA: 0x000133CC File Offset: 0x000115CC
		// (set) Token: 0x0600037E RID: 894 RVA: 0x000133EA File Offset: 0x000115EA
		public unsafe static ShaderTagId k_NormalsRenderingPassName
		{
			get
			{
				ShaderTagId shaderTagId;
				IL2CPP.il2cpp_field_static_get_value(Render2DLightingPass.NativeFieldInfoPtr_k_NormalsRenderingPassName, (void*)(&shaderTagId));
				return shaderTagId;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Render2DLightingPass.NativeFieldInfoPtr_k_NormalsRenderingPassName, (void*)(&value));
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x0600037F RID: 895 RVA: 0x000133FC File Offset: 0x000115FC
		// (set) Token: 0x06000380 RID: 896 RVA: 0x0001341A File Offset: 0x0001161A
		public unsafe static ShaderTagId k_LegacyPassName
		{
			get
			{
				ShaderTagId shaderTagId;
				IL2CPP.il2cpp_field_static_get_value(Render2DLightingPass.NativeFieldInfoPtr_k_LegacyPassName, (void*)(&shaderTagId));
				return shaderTagId;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Render2DLightingPass.NativeFieldInfoPtr_k_LegacyPassName, (void*)(&value));
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000381 RID: 897 RVA: 0x0001342C File Offset: 0x0001162C
		// (set) Token: 0x06000382 RID: 898 RVA: 0x00013457 File Offset: 0x00011657
		public unsafe static List<ShaderTagId> k_ShaderTags
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Render2DLightingPass.NativeFieldInfoPtr_k_ShaderTags, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ShaderTagId>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Render2DLightingPass.NativeFieldInfoPtr_k_ShaderTags, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000383 RID: 899 RVA: 0x0001346C File Offset: 0x0001166C
		// (set) Token: 0x06000384 RID: 900 RVA: 0x00013497 File Offset: 0x00011697
		public unsafe static ProfilingSampler m_ProfilingDrawLights
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Render2DLightingPass.NativeFieldInfoPtr_m_ProfilingDrawLights, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Render2DLightingPass.NativeFieldInfoPtr_m_ProfilingDrawLights, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000385 RID: 901 RVA: 0x000134AC File Offset: 0x000116AC
		// (set) Token: 0x06000386 RID: 902 RVA: 0x000134D7 File Offset: 0x000116D7
		public unsafe static ProfilingSampler m_ProfilingDrawLightTextures
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Render2DLightingPass.NativeFieldInfoPtr_m_ProfilingDrawLightTextures, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Render2DLightingPass.NativeFieldInfoPtr_m_ProfilingDrawLightTextures, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000387 RID: 903 RVA: 0x000134EC File Offset: 0x000116EC
		// (set) Token: 0x06000388 RID: 904 RVA: 0x00013517 File Offset: 0x00011717
		public unsafe static ProfilingSampler m_ProfilingDrawRenderers
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Render2DLightingPass.NativeFieldInfoPtr_m_ProfilingDrawRenderers, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Render2DLightingPass.NativeFieldInfoPtr_m_ProfilingDrawRenderers, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000389 RID: 905 RVA: 0x0001352C File Offset: 0x0001172C
		// (set) Token: 0x0600038A RID: 906 RVA: 0x00013557 File Offset: 0x00011757
		public unsafe static ProfilingSampler m_ProfilingDrawLayerBatch
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Render2DLightingPass.NativeFieldInfoPtr_m_ProfilingDrawLayerBatch, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Render2DLightingPass.NativeFieldInfoPtr_m_ProfilingDrawLayerBatch, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x0600038B RID: 907 RVA: 0x0001356C File Offset: 0x0001176C
		// (set) Token: 0x0600038C RID: 908 RVA: 0x00013597 File Offset: 0x00011797
		public unsafe static ProfilingSampler m_ProfilingSamplerUnlit
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Render2DLightingPass.NativeFieldInfoPtr_m_ProfilingSamplerUnlit, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Render2DLightingPass.NativeFieldInfoPtr_m_ProfilingSamplerUnlit, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x0600038D RID: 909 RVA: 0x000135AC File Offset: 0x000117AC
		// (set) Token: 0x0600038E RID: 910 RVA: 0x000135E0 File Offset: 0x000117E0
		public unsafe Material m_BlitMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Render2DLightingPass.NativeFieldInfoPtr_m_BlitMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Render2DLightingPass.NativeFieldInfoPtr_m_BlitMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x0600038F RID: 911 RVA: 0x00013608 File Offset: 0x00011808
		// (set) Token: 0x06000390 RID: 912 RVA: 0x0001363C File Offset: 0x0001183C
		public unsafe Material m_SamplingMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Render2DLightingPass.NativeFieldInfoPtr_m_SamplingMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Render2DLightingPass.NativeFieldInfoPtr_m_SamplingMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000391 RID: 913 RVA: 0x00013664 File Offset: 0x00011864
		// (set) Token: 0x06000392 RID: 914 RVA: 0x00013698 File Offset: 0x00011898
		public unsafe Renderer2DData m_Renderer2DData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Render2DLightingPass.NativeFieldInfoPtr_m_Renderer2DData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Renderer2DData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Render2DLightingPass.NativeFieldInfoPtr_m_Renderer2DData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000393 RID: 915 RVA: 0x000136C0 File Offset: 0x000118C0
		// (set) Token: 0x06000394 RID: 916 RVA: 0x000136E8 File Offset: 0x000118E8
		public unsafe bool m_NeedsDepth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Render2DLightingPass.NativeFieldInfoPtr_m_NeedsDepth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Render2DLightingPass.NativeFieldInfoPtr_m_NeedsDepth)) = value;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000395 RID: 917 RVA: 0x0001370C File Offset: 0x0001190C
		// (set) Token: 0x06000396 RID: 918 RVA: 0x00013734 File Offset: 0x00011934
		public unsafe short m_CameraSortingLayerBoundsIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Render2DLightingPass.NativeFieldInfoPtr_m_CameraSortingLayerBoundsIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Render2DLightingPass.NativeFieldInfoPtr_m_CameraSortingLayerBoundsIndex)) = value;
			}
		}

		// Token: 0x040002D5 RID: 725
		private static readonly IntPtr NativeFieldInfoPtr_k_HDREmulationScaleID;

		// Token: 0x040002D6 RID: 726
		private static readonly IntPtr NativeFieldInfoPtr_k_InverseHDREmulationScaleID;

		// Token: 0x040002D7 RID: 727
		private static readonly IntPtr NativeFieldInfoPtr_k_UseSceneLightingID;

		// Token: 0x040002D8 RID: 728
		private static readonly IntPtr NativeFieldInfoPtr_k_RendererColorID;

		// Token: 0x040002D9 RID: 729
		private static readonly IntPtr NativeFieldInfoPtr_k_CameraSortingLayerTextureID;

		// Token: 0x040002DA RID: 730
		private static readonly IntPtr NativeFieldInfoPtr_k_ShapeLightTextureIDs;

		// Token: 0x040002DB RID: 731
		private static readonly IntPtr NativeFieldInfoPtr_k_CombinedRenderingPassName;

		// Token: 0x040002DC RID: 732
		private static readonly IntPtr NativeFieldInfoPtr_k_NormalsRenderingPassName;

		// Token: 0x040002DD RID: 733
		private static readonly IntPtr NativeFieldInfoPtr_k_LegacyPassName;

		// Token: 0x040002DE RID: 734
		private static readonly IntPtr NativeFieldInfoPtr_k_ShaderTags;

		// Token: 0x040002DF RID: 735
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilingDrawLights;

		// Token: 0x040002E0 RID: 736
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilingDrawLightTextures;

		// Token: 0x040002E1 RID: 737
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilingDrawRenderers;

		// Token: 0x040002E2 RID: 738
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilingDrawLayerBatch;

		// Token: 0x040002E3 RID: 739
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilingSamplerUnlit;

		// Token: 0x040002E4 RID: 740
		private static readonly IntPtr NativeFieldInfoPtr_m_BlitMaterial;

		// Token: 0x040002E5 RID: 741
		private static readonly IntPtr NativeFieldInfoPtr_m_SamplingMaterial;

		// Token: 0x040002E6 RID: 742
		private static readonly IntPtr NativeFieldInfoPtr_m_Renderer2DData;

		// Token: 0x040002E7 RID: 743
		private static readonly IntPtr NativeFieldInfoPtr_m_NeedsDepth;

		// Token: 0x040002E8 RID: 744
		private static readonly IntPtr NativeFieldInfoPtr_m_CameraSortingLayerBoundsIndex;

		// Token: 0x040002E9 RID: 745
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Renderer2DData_Material_Material_0;

		// Token: 0x040002EA RID: 746
		private static readonly IntPtr NativeMethodInfoPtr_Setup_Internal_Void_Boolean_0;

		// Token: 0x040002EB RID: 747
		private static readonly IntPtr NativeMethodInfoPtr_GetTransparencySortingMode_Private_Void_Camera_byref_SortingSettings_0;

		// Token: 0x040002EC RID: 748
		private static readonly IntPtr NativeMethodInfoPtr_CopyCameraSortingLayerRenderTexture_Private_Void_ScriptableRenderContext_RenderingData_RenderBufferStoreAction_0;

		// Token: 0x040002ED RID: 749
		private static readonly IntPtr NativeMethodInfoPtr_GetCameraSortingLayerBoundsIndex_Private_Int16_0;

		// Token: 0x040002EE RID: 750
		private static readonly IntPtr NativeMethodInfoPtr_DetermineWhenToResolve_Private_Void_Int32_Int32_Int32_Il2CppStructArray_1_LayerBatch_byref_Int32_byref_Boolean_0;

		// Token: 0x040002EF RID: 751
		private static readonly IntPtr NativeMethodInfoPtr_Render_Private_Void_ScriptableRenderContext_CommandBuffer_byref_RenderingData_byref_FilteringSettings_DrawingSettings_0;

		// Token: 0x040002F0 RID: 752
		private static readonly IntPtr NativeMethodInfoPtr_DrawLayerBatches_Private_Int32_Il2CppStructArray_1_LayerBatch_Int32_Int32_CommandBuffer_ScriptableRenderContext_byref_RenderingData_byref_FilteringSettings_byref_DrawingSettings_byref_DrawingSettings_byref_RenderTextureDescriptor_0;

		// Token: 0x040002F1 RID: 753
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0;

		// Token: 0x040002F2 RID: 754
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_Rendering_Universal_IRenderPass2D_get_rendererData_Private_Virtual_Final_New_get_Renderer2DData_0;

		// Token: 0x0200003F RID: 63
		[ObfuscatedName("UnityEngine.Rendering.Universal.Render2DLightingPass/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObDrUnique : Object
		{
			// Token: 0x06000397 RID: 919 RVA: 0x00013758 File Offset: 0x00011958
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObDrUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Render2DLightingPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Render2DLightingPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000398 RID: 920 RVA: 0x000137A4 File Offset: 0x000119A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 723640, XrefRangeEnd = 723644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Render_b__26_0(ScriptableRenderContext ctx, ref RenderingData data, ref DrawingSettings ds, ref FilteringSettings fs, ref RenderStateBlock rsb)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref ctx;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(data);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ds;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &fs;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &rsb;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Render2DLightingPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique.NativeMethodInfoPtr__Render_b__26_0_Internal_Void_ScriptableRenderContext_byref_RenderingData_byref_DrawingSettings_byref_FilteringSettings_byref_RenderStateBlock_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000399 RID: 921 RVA: 0x00013850 File Offset: 0x00011A50
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObDrUnique()
			{
				Il2CppClassPointerStore<Render2DLightingPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Render2DLightingPass>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Render2DLightingPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique>.NativeClassPtr);
				Render2DLightingPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Render2DLightingPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique>.NativeClassPtr, "<>9");
				Render2DLightingPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique.NativeFieldInfoPtr___9__26_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Render2DLightingPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique>.NativeClassPtr, "<>9__26_0");
				Render2DLightingPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Render2DLightingPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique>.NativeClassPtr, 100663709);
				Render2DLightingPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique.NativeMethodInfoPtr__Render_b__26_0_Internal_Void_ScriptableRenderContext_byref_RenderingData_byref_DrawingSettings_byref_FilteringSettings_byref_RenderStateBlock_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Render2DLightingPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique>.NativeClassPtr, 100663710);
			}

			// Token: 0x0600039A RID: 922 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public ObjectCompilerGeneratedNPrivateSealedObDrUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000126 RID: 294
			// (get) Token: 0x0600039B RID: 923 RVA: 0x000138CC File Offset: 0x00011ACC
			// (set) Token: 0x0600039C RID: 924 RVA: 0x000138F7 File Offset: 0x00011AF7
			public unsafe static Render2DLightingPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Render2DLightingPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Render2DLightingPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Render2DLightingPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000127 RID: 295
			// (get) Token: 0x0600039D RID: 925 RVA: 0x0001390C File Offset: 0x00011B0C
			// (set) Token: 0x0600039E RID: 926 RVA: 0x00013937 File Offset: 0x00011B37
			public unsafe static DebugHandler.DrawFunction __9__26_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Render2DLightingPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique.NativeFieldInfoPtr___9__26_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugHandler.DrawFunction>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Render2DLightingPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique.NativeFieldInfoPtr___9__26_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040002F3 RID: 755
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040002F4 RID: 756
			private static readonly IntPtr NativeFieldInfoPtr___9__26_0;

			// Token: 0x040002F5 RID: 757
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040002F6 RID: 758
			private static readonly IntPtr NativeMethodInfoPtr__Render_b__26_0_Internal_Void_ScriptableRenderContext_byref_RenderingData_byref_DrawingSettings_byref_FilteringSettings_byref_RenderStateBlock_0;
		}
	}
}
