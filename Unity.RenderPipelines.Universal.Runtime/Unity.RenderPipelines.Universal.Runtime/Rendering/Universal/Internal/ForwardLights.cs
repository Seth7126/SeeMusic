using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal.Internal
{
	// Token: 0x020001B2 RID: 434
	public class ForwardLights : Object
	{
		// Token: 0x06001C0F RID: 7183 RVA: 0x0007A234 File Offset: 0x00078434
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 743640, XrefRangeEnd = 743657, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ForwardLights()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForwardLights.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C10 RID: 7184 RVA: 0x0007A280 File Offset: 0x00078480
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 743753, RefRangeEnd = 743755, XrefRangeStart = 743657, XrefRangeEnd = 743753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ForwardLights(ForwardLights.InitParams initParams)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(initParams));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForwardLights.NativeMethodInfoPtr__ctor_Internal_Void_InitParams_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001C11 RID: 7185 RVA: 0x0007A2E8 File Offset: 0x000784E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 743945, RefRangeEnd = 743946, XrefRangeStart = 743755, XrefRangeEnd = 743945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessLights(ref RenderingData renderingData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForwardLights.NativeMethodInfoPtr_ProcessLights_Internal_Void_byref_RenderingData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001C12 RID: 7186 RVA: 0x0007A344 File Offset: 0x00078544
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 744051, RefRangeEnd = 744052, XrefRangeStart = 743946, XrefRangeEnd = 744051, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Setup(ScriptableRenderContext context, ref RenderingData renderingData)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForwardLights.NativeMethodInfoPtr_Setup_Public_Void_ScriptableRenderContext_byref_RenderingData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C13 RID: 7187 RVA: 0x0007A3B4 File Offset: 0x000785B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 744054, RefRangeEnd = 744055, XrefRangeStart = 744052, XrefRangeEnd = 744054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Cleanup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForwardLights.NativeMethodInfoPtr_Cleanup_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C14 RID: 7188 RVA: 0x0007A3F8 File Offset: 0x000785F8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 744070, RefRangeEnd = 744072, XrefRangeStart = 744055, XrefRangeEnd = 744070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitializeLightConstants(NativeArray<VisibleLight> lights, int lightIndex, out Vector4 lightPos, out Vector4 lightColor, out Vector4 lightAttenuation, out Vector4 lightSpotDir, out Vector4 lightOcclusionProbeChannel, out uint lightLayerMask)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(lights));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lightIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lightPos;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lightColor;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lightAttenuation;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lightSpotDir;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lightOcclusionProbeChannel;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lightLayerMask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForwardLights.NativeMethodInfoPtr_InitializeLightConstants_Private_Void_NativeArray_1_VisibleLight_Int32_byref_Vector4_byref_Vector4_byref_Vector4_byref_Vector4_byref_Vector4_byref_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C15 RID: 7189 RVA: 0x0007A4E4 File Offset: 0x000786E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 744072, XrefRangeEnd = 744074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupShaderLightConstants(CommandBuffer cmd, ref RenderingData renderingData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForwardLights.NativeMethodInfoPtr_SetupShaderLightConstants_Private_Void_CommandBuffer_byref_RenderingData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C16 RID: 7190 RVA: 0x0007A558 File Offset: 0x00078758
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 744098, RefRangeEnd = 744100, XrefRangeStart = 744074, XrefRangeEnd = 744098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupMainLightConstants(CommandBuffer cmd, ref LightData lightData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(lightData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForwardLights.NativeMethodInfoPtr_SetupMainLightConstants_Private_Void_CommandBuffer_byref_LightData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C17 RID: 7191 RVA: 0x0007A5CC File Offset: 0x000787CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 744152, RefRangeEnd = 744154, XrefRangeStart = 744100, XrefRangeEnd = 744152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupAdditionalLightConstants(CommandBuffer cmd, ref RenderingData renderingData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForwardLights.NativeMethodInfoPtr_SetupAdditionalLightConstants_Private_Void_CommandBuffer_byref_RenderingData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C18 RID: 7192 RVA: 0x0007A640 File Offset: 0x00078840
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 744154, XrefRangeEnd = 744168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int SetupPerObjectLightIndices(CullingResults cullResults, ref LightData lightData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cullResults;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(lightData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForwardLights.NativeMethodInfoPtr_SetupPerObjectLightIndices_Private_Int32_CullingResults_byref_LightData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001C19 RID: 7193 RVA: 0x0007A6BC File Offset: 0x000788BC
		// Note: this type is marked as 'beforefieldinit'.
		static ForwardLights()
		{
			Il2CppClassPointerStore<ForwardLights>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.Internal", "ForwardLights");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr);
			ForwardLights.NativeFieldInfoPtr_m_AdditionalLightsBufferId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr, "m_AdditionalLightsBufferId");
			ForwardLights.NativeFieldInfoPtr_m_AdditionalLightsIndicesId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr, "m_AdditionalLightsIndicesId");
			ForwardLights.NativeFieldInfoPtr_k_SetupLightConstants = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr, "k_SetupLightConstants");
			ForwardLights.NativeFieldInfoPtr_m_ProfilingSampler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr, "m_ProfilingSampler");
			ForwardLights.NativeFieldInfoPtr_m_MixedLightingSetup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr, "m_MixedLightingSetup");
			ForwardLights.NativeFieldInfoPtr_m_AdditionalLightPositions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr, "m_AdditionalLightPositions");
			ForwardLights.NativeFieldInfoPtr_m_AdditionalLightColors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr, "m_AdditionalLightColors");
			ForwardLights.NativeFieldInfoPtr_m_AdditionalLightAttenuations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr, "m_AdditionalLightAttenuations");
			ForwardLights.NativeFieldInfoPtr_m_AdditionalLightSpotDirections = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr, "m_AdditionalLightSpotDirections");
			ForwardLights.NativeFieldInfoPtr_m_AdditionalLightOcclusionProbeChannels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr, "m_AdditionalLightOcclusionProbeChannels");
			ForwardLights.NativeFieldInfoPtr_m_AdditionalLightsLayerMasks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr, "m_AdditionalLightsLayerMasks");
			ForwardLights.NativeFieldInfoPtr_m_UseStructuredBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr, "m_UseStructuredBuffer");
			ForwardLights.NativeFieldInfoPtr_m_UseClusteredRendering = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr, "m_UseClusteredRendering");
			ForwardLights.NativeFieldInfoPtr_m_DirectionalLightCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr, "m_DirectionalLightCount");
			ForwardLights.NativeFieldInfoPtr_m_ActualTileWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr, "m_ActualTileWidth");
			ForwardLights.NativeFieldInfoPtr_m_TileResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr, "m_TileResolution");
			ForwardLights.NativeFieldInfoPtr_m_RequestedTileWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr, "m_RequestedTileWidth");
			ForwardLights.NativeFieldInfoPtr_m_ZBinFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr, "m_ZBinFactor");
			ForwardLights.NativeFieldInfoPtr_m_ZBinOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr, "m_ZBinOffset");
			ForwardLights.NativeFieldInfoPtr_m_CullingHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr, "m_CullingHandle");
			ForwardLights.NativeFieldInfoPtr_m_ZBins = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr, "m_ZBins");
			ForwardLights.NativeFieldInfoPtr_m_TileLightMasks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr, "m_TileLightMasks");
			ForwardLights.NativeFieldInfoPtr_m_ZBinBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr, "m_ZBinBuffer");
			ForwardLights.NativeFieldInfoPtr_m_TileBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr, "m_TileBuffer");
			ForwardLights.NativeFieldInfoPtr_m_LightCookieManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr, "m_LightCookieManager");
			ForwardLights.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr, 100665740);
			ForwardLights.NativeMethodInfoPtr__ctor_Internal_Void_InitParams_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr, 100665741);
			ForwardLights.NativeMethodInfoPtr_ProcessLights_Internal_Void_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr, 100665742);
			ForwardLights.NativeMethodInfoPtr_Setup_Public_Void_ScriptableRenderContext_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr, 100665743);
			ForwardLights.NativeMethodInfoPtr_Cleanup_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr, 100665744);
			ForwardLights.NativeMethodInfoPtr_InitializeLightConstants_Private_Void_NativeArray_1_VisibleLight_Int32_byref_Vector4_byref_Vector4_byref_Vector4_byref_Vector4_byref_Vector4_byref_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr, 100665745);
			ForwardLights.NativeMethodInfoPtr_SetupShaderLightConstants_Private_Void_CommandBuffer_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr, 100665746);
			ForwardLights.NativeMethodInfoPtr_SetupMainLightConstants_Private_Void_CommandBuffer_byref_LightData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr, 100665747);
			ForwardLights.NativeMethodInfoPtr_SetupAdditionalLightConstants_Private_Void_CommandBuffer_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr, 100665748);
			ForwardLights.NativeMethodInfoPtr_SetupPerObjectLightIndices_Private_Int32_CullingResults_byref_LightData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr, 100665749);
		}

		// Token: 0x06001C1A RID: 7194 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public ForwardLights(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000A1A RID: 2586
		// (get) Token: 0x06001C1B RID: 7195 RVA: 0x0007A9A8 File Offset: 0x00078BA8
		// (set) Token: 0x06001C1C RID: 7196 RVA: 0x0007A9D0 File Offset: 0x00078BD0
		public unsafe int m_AdditionalLightsBufferId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_AdditionalLightsBufferId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_AdditionalLightsBufferId)) = value;
			}
		}

		// Token: 0x17000A1B RID: 2587
		// (get) Token: 0x06001C1D RID: 7197 RVA: 0x0007A9F4 File Offset: 0x00078BF4
		// (set) Token: 0x06001C1E RID: 7198 RVA: 0x0007AA1C File Offset: 0x00078C1C
		public unsafe int m_AdditionalLightsIndicesId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_AdditionalLightsIndicesId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_AdditionalLightsIndicesId)) = value;
			}
		}

		// Token: 0x17000A1C RID: 2588
		// (get) Token: 0x06001C1F RID: 7199 RVA: 0x0007AA40 File Offset: 0x00078C40
		// (set) Token: 0x06001C20 RID: 7200 RVA: 0x0007AA60 File Offset: 0x00078C60
		public unsafe static string k_SetupLightConstants
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ForwardLights.NativeFieldInfoPtr_k_SetupLightConstants, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ForwardLights.NativeFieldInfoPtr_k_SetupLightConstants, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000A1D RID: 2589
		// (get) Token: 0x06001C21 RID: 7201 RVA: 0x0007AA78 File Offset: 0x00078C78
		// (set) Token: 0x06001C22 RID: 7202 RVA: 0x0007AAA3 File Offset: 0x00078CA3
		public unsafe static ProfilingSampler m_ProfilingSampler
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ForwardLights.NativeFieldInfoPtr_m_ProfilingSampler, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ForwardLights.NativeFieldInfoPtr_m_ProfilingSampler, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A1E RID: 2590
		// (get) Token: 0x06001C23 RID: 7203 RVA: 0x0007AAB8 File Offset: 0x00078CB8
		// (set) Token: 0x06001C24 RID: 7204 RVA: 0x0007AAE0 File Offset: 0x00078CE0
		public unsafe MixedLightingSetup m_MixedLightingSetup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_MixedLightingSetup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_MixedLightingSetup)) = value;
			}
		}

		// Token: 0x17000A1F RID: 2591
		// (get) Token: 0x06001C25 RID: 7205 RVA: 0x0007AB04 File Offset: 0x00078D04
		// (set) Token: 0x06001C26 RID: 7206 RVA: 0x0007AB38 File Offset: 0x00078D38
		public unsafe Il2CppStructArray<Vector4> m_AdditionalLightPositions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_AdditionalLightPositions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector4>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_AdditionalLightPositions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A20 RID: 2592
		// (get) Token: 0x06001C27 RID: 7207 RVA: 0x0007AB60 File Offset: 0x00078D60
		// (set) Token: 0x06001C28 RID: 7208 RVA: 0x0007AB94 File Offset: 0x00078D94
		public unsafe Il2CppStructArray<Vector4> m_AdditionalLightColors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_AdditionalLightColors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector4>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_AdditionalLightColors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A21 RID: 2593
		// (get) Token: 0x06001C29 RID: 7209 RVA: 0x0007ABBC File Offset: 0x00078DBC
		// (set) Token: 0x06001C2A RID: 7210 RVA: 0x0007ABF0 File Offset: 0x00078DF0
		public unsafe Il2CppStructArray<Vector4> m_AdditionalLightAttenuations
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_AdditionalLightAttenuations);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector4>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_AdditionalLightAttenuations), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A22 RID: 2594
		// (get) Token: 0x06001C2B RID: 7211 RVA: 0x0007AC18 File Offset: 0x00078E18
		// (set) Token: 0x06001C2C RID: 7212 RVA: 0x0007AC4C File Offset: 0x00078E4C
		public unsafe Il2CppStructArray<Vector4> m_AdditionalLightSpotDirections
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_AdditionalLightSpotDirections);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector4>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_AdditionalLightSpotDirections), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A23 RID: 2595
		// (get) Token: 0x06001C2D RID: 7213 RVA: 0x0007AC74 File Offset: 0x00078E74
		// (set) Token: 0x06001C2E RID: 7214 RVA: 0x0007ACA8 File Offset: 0x00078EA8
		public unsafe Il2CppStructArray<Vector4> m_AdditionalLightOcclusionProbeChannels
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_AdditionalLightOcclusionProbeChannels);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector4>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_AdditionalLightOcclusionProbeChannels), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A24 RID: 2596
		// (get) Token: 0x06001C2F RID: 7215 RVA: 0x0007ACD0 File Offset: 0x00078ED0
		// (set) Token: 0x06001C30 RID: 7216 RVA: 0x0007AD04 File Offset: 0x00078F04
		public unsafe Il2CppStructArray<float> m_AdditionalLightsLayerMasks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_AdditionalLightsLayerMasks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_AdditionalLightsLayerMasks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A25 RID: 2597
		// (get) Token: 0x06001C31 RID: 7217 RVA: 0x0007AD2C File Offset: 0x00078F2C
		// (set) Token: 0x06001C32 RID: 7218 RVA: 0x0007AD54 File Offset: 0x00078F54
		public unsafe bool m_UseStructuredBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_UseStructuredBuffer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_UseStructuredBuffer)) = value;
			}
		}

		// Token: 0x17000A26 RID: 2598
		// (get) Token: 0x06001C33 RID: 7219 RVA: 0x0007AD78 File Offset: 0x00078F78
		// (set) Token: 0x06001C34 RID: 7220 RVA: 0x0007ADA0 File Offset: 0x00078FA0
		public unsafe bool m_UseClusteredRendering
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_UseClusteredRendering);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_UseClusteredRendering)) = value;
			}
		}

		// Token: 0x17000A27 RID: 2599
		// (get) Token: 0x06001C35 RID: 7221 RVA: 0x0007ADC4 File Offset: 0x00078FC4
		// (set) Token: 0x06001C36 RID: 7222 RVA: 0x0007ADEC File Offset: 0x00078FEC
		public unsafe int m_DirectionalLightCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_DirectionalLightCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_DirectionalLightCount)) = value;
			}
		}

		// Token: 0x17000A28 RID: 2600
		// (get) Token: 0x06001C37 RID: 7223 RVA: 0x0007AE10 File Offset: 0x00079010
		// (set) Token: 0x06001C38 RID: 7224 RVA: 0x0007AE38 File Offset: 0x00079038
		public unsafe int m_ActualTileWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_ActualTileWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_ActualTileWidth)) = value;
			}
		}

		// Token: 0x17000A29 RID: 2601
		// (get) Token: 0x06001C39 RID: 7225 RVA: 0x0007AE5C File Offset: 0x0007905C
		// (set) Token: 0x06001C3A RID: 7226 RVA: 0x0007AE84 File Offset: 0x00079084
		public unsafe int2 m_TileResolution
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_TileResolution);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_TileResolution)) = value;
			}
		}

		// Token: 0x17000A2A RID: 2602
		// (get) Token: 0x06001C3B RID: 7227 RVA: 0x0007AEA8 File Offset: 0x000790A8
		// (set) Token: 0x06001C3C RID: 7228 RVA: 0x0007AED0 File Offset: 0x000790D0
		public unsafe int m_RequestedTileWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_RequestedTileWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_RequestedTileWidth)) = value;
			}
		}

		// Token: 0x17000A2B RID: 2603
		// (get) Token: 0x06001C3D RID: 7229 RVA: 0x0007AEF4 File Offset: 0x000790F4
		// (set) Token: 0x06001C3E RID: 7230 RVA: 0x0007AF1C File Offset: 0x0007911C
		public unsafe float m_ZBinFactor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_ZBinFactor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_ZBinFactor)) = value;
			}
		}

		// Token: 0x17000A2C RID: 2604
		// (get) Token: 0x06001C3F RID: 7231 RVA: 0x0007AF40 File Offset: 0x00079140
		// (set) Token: 0x06001C40 RID: 7232 RVA: 0x0007AF68 File Offset: 0x00079168
		public unsafe int m_ZBinOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_ZBinOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_ZBinOffset)) = value;
			}
		}

		// Token: 0x17000A2D RID: 2605
		// (get) Token: 0x06001C41 RID: 7233 RVA: 0x0007AF8C File Offset: 0x0007918C
		// (set) Token: 0x06001C42 RID: 7234 RVA: 0x0007AFB4 File Offset: 0x000791B4
		public unsafe JobHandle m_CullingHandle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_CullingHandle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_CullingHandle)) = value;
			}
		}

		// Token: 0x17000A2E RID: 2606
		// (get) Token: 0x06001C43 RID: 7235 RVA: 0x0007AFD8 File Offset: 0x000791D8
		// (set) Token: 0x06001C44 RID: 7236 RVA: 0x0007B00A File Offset: 0x0007920A
		public NativeArray<ZBin> m_ZBins
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_ZBins);
				return new NativeArray<ZBin>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<ZBin>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_ZBins), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<ZBin>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000A2F RID: 2607
		// (get) Token: 0x06001C45 RID: 7237 RVA: 0x0007B040 File Offset: 0x00079240
		// (set) Token: 0x06001C46 RID: 7238 RVA: 0x0007B072 File Offset: 0x00079272
		public NativeArray<uint> m_TileLightMasks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_TileLightMasks);
				return new NativeArray<uint>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<uint>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_TileLightMasks), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<uint>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000A30 RID: 2608
		// (get) Token: 0x06001C47 RID: 7239 RVA: 0x0007B0A8 File Offset: 0x000792A8
		// (set) Token: 0x06001C48 RID: 7240 RVA: 0x0007B0DC File Offset: 0x000792DC
		public unsafe ComputeBuffer m_ZBinBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_ZBinBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComputeBuffer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_ZBinBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A31 RID: 2609
		// (get) Token: 0x06001C49 RID: 7241 RVA: 0x0007B104 File Offset: 0x00079304
		// (set) Token: 0x06001C4A RID: 7242 RVA: 0x0007B138 File Offset: 0x00079338
		public unsafe ComputeBuffer m_TileBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_TileBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComputeBuffer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_TileBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A32 RID: 2610
		// (get) Token: 0x06001C4B RID: 7243 RVA: 0x0007B160 File Offset: 0x00079360
		// (set) Token: 0x06001C4C RID: 7244 RVA: 0x0007B194 File Offset: 0x00079394
		public unsafe LightCookieManager m_LightCookieManager
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_LightCookieManager);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LightCookieManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.NativeFieldInfoPtr_m_LightCookieManager), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040013E3 RID: 5091
		private static readonly IntPtr NativeFieldInfoPtr_m_AdditionalLightsBufferId;

		// Token: 0x040013E4 RID: 5092
		private static readonly IntPtr NativeFieldInfoPtr_m_AdditionalLightsIndicesId;

		// Token: 0x040013E5 RID: 5093
		private static readonly IntPtr NativeFieldInfoPtr_k_SetupLightConstants;

		// Token: 0x040013E6 RID: 5094
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilingSampler;

		// Token: 0x040013E7 RID: 5095
		private static readonly IntPtr NativeFieldInfoPtr_m_MixedLightingSetup;

		// Token: 0x040013E8 RID: 5096
		private static readonly IntPtr NativeFieldInfoPtr_m_AdditionalLightPositions;

		// Token: 0x040013E9 RID: 5097
		private static readonly IntPtr NativeFieldInfoPtr_m_AdditionalLightColors;

		// Token: 0x040013EA RID: 5098
		private static readonly IntPtr NativeFieldInfoPtr_m_AdditionalLightAttenuations;

		// Token: 0x040013EB RID: 5099
		private static readonly IntPtr NativeFieldInfoPtr_m_AdditionalLightSpotDirections;

		// Token: 0x040013EC RID: 5100
		private static readonly IntPtr NativeFieldInfoPtr_m_AdditionalLightOcclusionProbeChannels;

		// Token: 0x040013ED RID: 5101
		private static readonly IntPtr NativeFieldInfoPtr_m_AdditionalLightsLayerMasks;

		// Token: 0x040013EE RID: 5102
		private static readonly IntPtr NativeFieldInfoPtr_m_UseStructuredBuffer;

		// Token: 0x040013EF RID: 5103
		private static readonly IntPtr NativeFieldInfoPtr_m_UseClusteredRendering;

		// Token: 0x040013F0 RID: 5104
		private static readonly IntPtr NativeFieldInfoPtr_m_DirectionalLightCount;

		// Token: 0x040013F1 RID: 5105
		private static readonly IntPtr NativeFieldInfoPtr_m_ActualTileWidth;

		// Token: 0x040013F2 RID: 5106
		private static readonly IntPtr NativeFieldInfoPtr_m_TileResolution;

		// Token: 0x040013F3 RID: 5107
		private static readonly IntPtr NativeFieldInfoPtr_m_RequestedTileWidth;

		// Token: 0x040013F4 RID: 5108
		private static readonly IntPtr NativeFieldInfoPtr_m_ZBinFactor;

		// Token: 0x040013F5 RID: 5109
		private static readonly IntPtr NativeFieldInfoPtr_m_ZBinOffset;

		// Token: 0x040013F6 RID: 5110
		private static readonly IntPtr NativeFieldInfoPtr_m_CullingHandle;

		// Token: 0x040013F7 RID: 5111
		private static readonly IntPtr NativeFieldInfoPtr_m_ZBins;

		// Token: 0x040013F8 RID: 5112
		private static readonly IntPtr NativeFieldInfoPtr_m_TileLightMasks;

		// Token: 0x040013F9 RID: 5113
		private static readonly IntPtr NativeFieldInfoPtr_m_ZBinBuffer;

		// Token: 0x040013FA RID: 5114
		private static readonly IntPtr NativeFieldInfoPtr_m_TileBuffer;

		// Token: 0x040013FB RID: 5115
		private static readonly IntPtr NativeFieldInfoPtr_m_LightCookieManager;

		// Token: 0x040013FC RID: 5116
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040013FD RID: 5117
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_InitParams_0;

		// Token: 0x040013FE RID: 5118
		private static readonly IntPtr NativeMethodInfoPtr_ProcessLights_Internal_Void_byref_RenderingData_0;

		// Token: 0x040013FF RID: 5119
		private static readonly IntPtr NativeMethodInfoPtr_Setup_Public_Void_ScriptableRenderContext_byref_RenderingData_0;

		// Token: 0x04001400 RID: 5120
		private static readonly IntPtr NativeMethodInfoPtr_Cleanup_Internal_Void_0;

		// Token: 0x04001401 RID: 5121
		private static readonly IntPtr NativeMethodInfoPtr_InitializeLightConstants_Private_Void_NativeArray_1_VisibleLight_Int32_byref_Vector4_byref_Vector4_byref_Vector4_byref_Vector4_byref_Vector4_byref_UInt32_0;

		// Token: 0x04001402 RID: 5122
		private static readonly IntPtr NativeMethodInfoPtr_SetupShaderLightConstants_Private_Void_CommandBuffer_byref_RenderingData_0;

		// Token: 0x04001403 RID: 5123
		private static readonly IntPtr NativeMethodInfoPtr_SetupMainLightConstants_Private_Void_CommandBuffer_byref_LightData_0;

		// Token: 0x04001404 RID: 5124
		private static readonly IntPtr NativeMethodInfoPtr_SetupAdditionalLightConstants_Private_Void_CommandBuffer_byref_RenderingData_0;

		// Token: 0x04001405 RID: 5125
		private static readonly IntPtr NativeMethodInfoPtr_SetupPerObjectLightIndices_Private_Int32_CullingResults_byref_LightData_0;

		// Token: 0x020001B3 RID: 435
		public static class LightConstantBuffer : Object
		{
			// Token: 0x06001C4D RID: 7245 RVA: 0x0007B1BC File Offset: 0x000793BC
			// Note: this type is marked as 'beforefieldinit'.
			static LightConstantBuffer()
			{
				Il2CppClassPointerStore<ForwardLights.LightConstantBuffer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr, "LightConstantBuffer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ForwardLights.LightConstantBuffer>.NativeClassPtr);
				ForwardLights.LightConstantBuffer.NativeFieldInfoPtr__MainLightPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights.LightConstantBuffer>.NativeClassPtr, "_MainLightPosition");
				ForwardLights.LightConstantBuffer.NativeFieldInfoPtr__MainLightColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights.LightConstantBuffer>.NativeClassPtr, "_MainLightColor");
				ForwardLights.LightConstantBuffer.NativeFieldInfoPtr__MainLightOcclusionProbesChannel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights.LightConstantBuffer>.NativeClassPtr, "_MainLightOcclusionProbesChannel");
				ForwardLights.LightConstantBuffer.NativeFieldInfoPtr__MainLightLayerMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights.LightConstantBuffer>.NativeClassPtr, "_MainLightLayerMask");
				ForwardLights.LightConstantBuffer.NativeFieldInfoPtr__AdditionalLightsCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights.LightConstantBuffer>.NativeClassPtr, "_AdditionalLightsCount");
				ForwardLights.LightConstantBuffer.NativeFieldInfoPtr__AdditionalLightsPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights.LightConstantBuffer>.NativeClassPtr, "_AdditionalLightsPosition");
				ForwardLights.LightConstantBuffer.NativeFieldInfoPtr__AdditionalLightsColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights.LightConstantBuffer>.NativeClassPtr, "_AdditionalLightsColor");
				ForwardLights.LightConstantBuffer.NativeFieldInfoPtr__AdditionalLightsAttenuation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights.LightConstantBuffer>.NativeClassPtr, "_AdditionalLightsAttenuation");
				ForwardLights.LightConstantBuffer.NativeFieldInfoPtr__AdditionalLightsSpotDir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights.LightConstantBuffer>.NativeClassPtr, "_AdditionalLightsSpotDir");
				ForwardLights.LightConstantBuffer.NativeFieldInfoPtr__AdditionalLightOcclusionProbeChannel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights.LightConstantBuffer>.NativeClassPtr, "_AdditionalLightOcclusionProbeChannel");
				ForwardLights.LightConstantBuffer.NativeFieldInfoPtr__AdditionalLightsLayerMasks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights.LightConstantBuffer>.NativeClassPtr, "_AdditionalLightsLayerMasks");
			}

			// Token: 0x06001C4E RID: 7246 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public LightConstantBuffer(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000A33 RID: 2611
			// (get) Token: 0x06001C4F RID: 7247 RVA: 0x0007B2C4 File Offset: 0x000794C4
			// (set) Token: 0x06001C50 RID: 7248 RVA: 0x0007B2E2 File Offset: 0x000794E2
			public unsafe static int _MainLightPosition
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ForwardLights.LightConstantBuffer.NativeFieldInfoPtr__MainLightPosition, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ForwardLights.LightConstantBuffer.NativeFieldInfoPtr__MainLightPosition, (void*)(&value));
				}
			}

			// Token: 0x17000A34 RID: 2612
			// (get) Token: 0x06001C51 RID: 7249 RVA: 0x0007B2F4 File Offset: 0x000794F4
			// (set) Token: 0x06001C52 RID: 7250 RVA: 0x0007B312 File Offset: 0x00079512
			public unsafe static int _MainLightColor
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ForwardLights.LightConstantBuffer.NativeFieldInfoPtr__MainLightColor, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ForwardLights.LightConstantBuffer.NativeFieldInfoPtr__MainLightColor, (void*)(&value));
				}
			}

			// Token: 0x17000A35 RID: 2613
			// (get) Token: 0x06001C53 RID: 7251 RVA: 0x0007B324 File Offset: 0x00079524
			// (set) Token: 0x06001C54 RID: 7252 RVA: 0x0007B342 File Offset: 0x00079542
			public unsafe static int _MainLightOcclusionProbesChannel
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ForwardLights.LightConstantBuffer.NativeFieldInfoPtr__MainLightOcclusionProbesChannel, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ForwardLights.LightConstantBuffer.NativeFieldInfoPtr__MainLightOcclusionProbesChannel, (void*)(&value));
				}
			}

			// Token: 0x17000A36 RID: 2614
			// (get) Token: 0x06001C55 RID: 7253 RVA: 0x0007B354 File Offset: 0x00079554
			// (set) Token: 0x06001C56 RID: 7254 RVA: 0x0007B372 File Offset: 0x00079572
			public unsafe static int _MainLightLayerMask
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ForwardLights.LightConstantBuffer.NativeFieldInfoPtr__MainLightLayerMask, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ForwardLights.LightConstantBuffer.NativeFieldInfoPtr__MainLightLayerMask, (void*)(&value));
				}
			}

			// Token: 0x17000A37 RID: 2615
			// (get) Token: 0x06001C57 RID: 7255 RVA: 0x0007B384 File Offset: 0x00079584
			// (set) Token: 0x06001C58 RID: 7256 RVA: 0x0007B3A2 File Offset: 0x000795A2
			public unsafe static int _AdditionalLightsCount
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ForwardLights.LightConstantBuffer.NativeFieldInfoPtr__AdditionalLightsCount, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ForwardLights.LightConstantBuffer.NativeFieldInfoPtr__AdditionalLightsCount, (void*)(&value));
				}
			}

			// Token: 0x17000A38 RID: 2616
			// (get) Token: 0x06001C59 RID: 7257 RVA: 0x0007B3B4 File Offset: 0x000795B4
			// (set) Token: 0x06001C5A RID: 7258 RVA: 0x0007B3D2 File Offset: 0x000795D2
			public unsafe static int _AdditionalLightsPosition
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ForwardLights.LightConstantBuffer.NativeFieldInfoPtr__AdditionalLightsPosition, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ForwardLights.LightConstantBuffer.NativeFieldInfoPtr__AdditionalLightsPosition, (void*)(&value));
				}
			}

			// Token: 0x17000A39 RID: 2617
			// (get) Token: 0x06001C5B RID: 7259 RVA: 0x0007B3E4 File Offset: 0x000795E4
			// (set) Token: 0x06001C5C RID: 7260 RVA: 0x0007B402 File Offset: 0x00079602
			public unsafe static int _AdditionalLightsColor
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ForwardLights.LightConstantBuffer.NativeFieldInfoPtr__AdditionalLightsColor, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ForwardLights.LightConstantBuffer.NativeFieldInfoPtr__AdditionalLightsColor, (void*)(&value));
				}
			}

			// Token: 0x17000A3A RID: 2618
			// (get) Token: 0x06001C5D RID: 7261 RVA: 0x0007B414 File Offset: 0x00079614
			// (set) Token: 0x06001C5E RID: 7262 RVA: 0x0007B432 File Offset: 0x00079632
			public unsafe static int _AdditionalLightsAttenuation
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ForwardLights.LightConstantBuffer.NativeFieldInfoPtr__AdditionalLightsAttenuation, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ForwardLights.LightConstantBuffer.NativeFieldInfoPtr__AdditionalLightsAttenuation, (void*)(&value));
				}
			}

			// Token: 0x17000A3B RID: 2619
			// (get) Token: 0x06001C5F RID: 7263 RVA: 0x0007B444 File Offset: 0x00079644
			// (set) Token: 0x06001C60 RID: 7264 RVA: 0x0007B462 File Offset: 0x00079662
			public unsafe static int _AdditionalLightsSpotDir
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ForwardLights.LightConstantBuffer.NativeFieldInfoPtr__AdditionalLightsSpotDir, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ForwardLights.LightConstantBuffer.NativeFieldInfoPtr__AdditionalLightsSpotDir, (void*)(&value));
				}
			}

			// Token: 0x17000A3C RID: 2620
			// (get) Token: 0x06001C61 RID: 7265 RVA: 0x0007B474 File Offset: 0x00079674
			// (set) Token: 0x06001C62 RID: 7266 RVA: 0x0007B492 File Offset: 0x00079692
			public unsafe static int _AdditionalLightOcclusionProbeChannel
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ForwardLights.LightConstantBuffer.NativeFieldInfoPtr__AdditionalLightOcclusionProbeChannel, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ForwardLights.LightConstantBuffer.NativeFieldInfoPtr__AdditionalLightOcclusionProbeChannel, (void*)(&value));
				}
			}

			// Token: 0x17000A3D RID: 2621
			// (get) Token: 0x06001C63 RID: 7267 RVA: 0x0007B4A4 File Offset: 0x000796A4
			// (set) Token: 0x06001C64 RID: 7268 RVA: 0x0007B4C2 File Offset: 0x000796C2
			public unsafe static int _AdditionalLightsLayerMasks
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ForwardLights.LightConstantBuffer.NativeFieldInfoPtr__AdditionalLightsLayerMasks, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ForwardLights.LightConstantBuffer.NativeFieldInfoPtr__AdditionalLightsLayerMasks, (void*)(&value));
				}
			}

			// Token: 0x04001406 RID: 5126
			private static readonly IntPtr NativeFieldInfoPtr__MainLightPosition;

			// Token: 0x04001407 RID: 5127
			private static readonly IntPtr NativeFieldInfoPtr__MainLightColor;

			// Token: 0x04001408 RID: 5128
			private static readonly IntPtr NativeFieldInfoPtr__MainLightOcclusionProbesChannel;

			// Token: 0x04001409 RID: 5129
			private static readonly IntPtr NativeFieldInfoPtr__MainLightLayerMask;

			// Token: 0x0400140A RID: 5130
			private static readonly IntPtr NativeFieldInfoPtr__AdditionalLightsCount;

			// Token: 0x0400140B RID: 5131
			private static readonly IntPtr NativeFieldInfoPtr__AdditionalLightsPosition;

			// Token: 0x0400140C RID: 5132
			private static readonly IntPtr NativeFieldInfoPtr__AdditionalLightsColor;

			// Token: 0x0400140D RID: 5133
			private static readonly IntPtr NativeFieldInfoPtr__AdditionalLightsAttenuation;

			// Token: 0x0400140E RID: 5134
			private static readonly IntPtr NativeFieldInfoPtr__AdditionalLightsSpotDir;

			// Token: 0x0400140F RID: 5135
			private static readonly IntPtr NativeFieldInfoPtr__AdditionalLightOcclusionProbeChannel;

			// Token: 0x04001410 RID: 5136
			private static readonly IntPtr NativeFieldInfoPtr__AdditionalLightsLayerMasks;
		}

		// Token: 0x020001B4 RID: 436
		public sealed class InitParams : ValueType
		{
			// Token: 0x06001C65 RID: 7269 RVA: 0x0007B4D4 File Offset: 0x000796D4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 743624, XrefRangeEnd = 743640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static ForwardLights.InitParams GetDefault()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForwardLights.InitParams.NativeMethodInfoPtr_GetDefault_Internal_Static_InitParams_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ForwardLights.InitParams(intPtr);
			}

			// Token: 0x06001C66 RID: 7270 RVA: 0x0007B510 File Offset: 0x00079710
			// Note: this type is marked as 'beforefieldinit'.
			static InitParams()
			{
				Il2CppClassPointerStore<ForwardLights.InitParams>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ForwardLights>.NativeClassPtr, "InitParams");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ForwardLights.InitParams>.NativeClassPtr);
				ForwardLights.InitParams.NativeFieldInfoPtr_lightCookieManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights.InitParams>.NativeClassPtr, "lightCookieManager");
				ForwardLights.InitParams.NativeFieldInfoPtr_clusteredRendering = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights.InitParams>.NativeClassPtr, "clusteredRendering");
				ForwardLights.InitParams.NativeFieldInfoPtr_tileSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardLights.InitParams>.NativeClassPtr, "tileSize");
				ForwardLights.InitParams.NativeMethodInfoPtr_GetDefault_Internal_Static_InitParams_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForwardLights.InitParams>.NativeClassPtr, 100665751);
			}

			// Token: 0x06001C67 RID: 7271 RVA: 0x0001105C File Offset: 0x0000F25C
			public InitParams(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001C68 RID: 7272 RVA: 0x0007B58B File Offset: 0x0007978B
			public InitParams()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ForwardLights.InitParams>.NativeClassPtr))
			{
			}

			// Token: 0x17000A3E RID: 2622
			// (get) Token: 0x06001C69 RID: 7273 RVA: 0x0007B5A0 File Offset: 0x000797A0
			// (set) Token: 0x06001C6A RID: 7274 RVA: 0x0007B5D4 File Offset: 0x000797D4
			public unsafe LightCookieManager lightCookieManager
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.InitParams.NativeFieldInfoPtr_lightCookieManager);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<LightCookieManager>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.InitParams.NativeFieldInfoPtr_lightCookieManager), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A3F RID: 2623
			// (get) Token: 0x06001C6B RID: 7275 RVA: 0x0007B5FC File Offset: 0x000797FC
			// (set) Token: 0x06001C6C RID: 7276 RVA: 0x0007B624 File Offset: 0x00079824
			public unsafe bool clusteredRendering
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.InitParams.NativeFieldInfoPtr_clusteredRendering);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.InitParams.NativeFieldInfoPtr_clusteredRendering)) = value;
				}
			}

			// Token: 0x17000A40 RID: 2624
			// (get) Token: 0x06001C6D RID: 7277 RVA: 0x0007B648 File Offset: 0x00079848
			// (set) Token: 0x06001C6E RID: 7278 RVA: 0x0007B670 File Offset: 0x00079870
			public unsafe int tileSize
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.InitParams.NativeFieldInfoPtr_tileSize);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardLights.InitParams.NativeFieldInfoPtr_tileSize)) = value;
				}
			}

			// Token: 0x04001411 RID: 5137
			private static readonly IntPtr NativeFieldInfoPtr_lightCookieManager;

			// Token: 0x04001412 RID: 5138
			private static readonly IntPtr NativeFieldInfoPtr_clusteredRendering;

			// Token: 0x04001413 RID: 5139
			private static readonly IntPtr NativeFieldInfoPtr_tileSize;

			// Token: 0x04001414 RID: 5140
			private static readonly IntPtr NativeMethodInfoPtr_GetDefault_Internal_Static_InitParams_0;
		}
	}
}
