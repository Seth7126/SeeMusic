using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal.Internal
{
	// Token: 0x020001C2 RID: 450
	public class MainLightShadowCasterPass : ScriptableRenderPass
	{
		// Token: 0x06001D90 RID: 7568 RVA: 0x00080110 File Offset: 0x0007E310
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 745311, RefRangeEnd = 745312, XrefRangeStart = 745229, XrefRangeEnd = 745311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MainLightShadowCasterPass(RenderPassEvent evt)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MainLightShadowCasterPass>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref evt;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MainLightShadowCasterPass.NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001D91 RID: 7569 RVA: 0x00080170 File Offset: 0x0007E370
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 745312, XrefRangeEnd = 745361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Setup(ref RenderingData renderingData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MainLightShadowCasterPass.NativeMethodInfoPtr_Setup_Public_Boolean_byref_RenderingData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001D92 RID: 7570 RVA: 0x000801D8 File Offset: 0x0007E3D8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 745366, RefRangeEnd = 745371, XrefRangeStart = 745361, XrefRangeEnd = 745366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SetupForEmptyRendering(ref RenderingData renderingData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MainLightShadowCasterPass.NativeMethodInfoPtr_SetupForEmptyRendering_Private_Boolean_byref_RenderingData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001D93 RID: 7571 RVA: 0x00080240 File Offset: 0x0007E440
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 745371, XrefRangeEnd = 745375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cameraTextureDescriptor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MainLightShadowCasterPass.NativeMethodInfoPtr_Configure_Public_Virtual_Void_CommandBuffer_RenderTextureDescriptor_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D94 RID: 7572 RVA: 0x000802B8 File Offset: 0x0007E4B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 745375, XrefRangeEnd = 745376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MainLightShadowCasterPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D95 RID: 7573 RVA: 0x00080330 File Offset: 0x0007E530
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 745376, XrefRangeEnd = 745382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnCameraCleanup(CommandBuffer cmd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MainLightShadowCasterPass.NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001D96 RID: 7574 RVA: 0x00080394 File Offset: 0x0007E594
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 745382, XrefRangeEnd = 745389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MainLightShadowCasterPass.NativeMethodInfoPtr_Clear_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D97 RID: 7575 RVA: 0x000803D8 File Offset: 0x0007E5D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 745389, XrefRangeEnd = 745415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetEmptyMainLightCascadeShadowmap(ref ScriptableRenderContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &context;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MainLightShadowCasterPass.NativeMethodInfoPtr_SetEmptyMainLightCascadeShadowmap_Private_Void_byref_ScriptableRenderContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001D98 RID: 7576 RVA: 0x00080430 File Offset: 0x0007E630
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 745468, RefRangeEnd = 745469, XrefRangeStart = 745415, XrefRangeEnd = 745468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RenderMainLightCascadeShadowmap(ref ScriptableRenderContext context, ref CullingResults cullResults, ref LightData lightData, ref ShadowData shadowData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &cullResults;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(lightData);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(shadowData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MainLightShadowCasterPass.NativeMethodInfoPtr_RenderMainLightCascadeShadowmap_Private_Void_byref_ScriptableRenderContext_byref_CullingResults_byref_LightData_byref_ShadowData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D99 RID: 7577 RVA: 0x000804CC File Offset: 0x0007E6CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 745510, RefRangeEnd = 745511, XrefRangeStart = 745469, XrefRangeEnd = 745510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupMainLightShadowReceiverConstants(CommandBuffer cmd, VisibleLight shadowLight, bool supportsSoftShadows)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shadowLight;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref supportsSoftShadows;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MainLightShadowCasterPass.NativeMethodInfoPtr_SetupMainLightShadowReceiverConstants_Private_Void_CommandBuffer_VisibleLight_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D9A RID: 7578 RVA: 0x0008054C File Offset: 0x0007E74C
		// Note: this type is marked as 'beforefieldinit'.
		static MainLightShadowCasterPass()
		{
			Il2CppClassPointerStore<MainLightShadowCasterPass>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.Internal", "MainLightShadowCasterPass");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MainLightShadowCasterPass>.NativeClassPtr);
			MainLightShadowCasterPass.NativeFieldInfoPtr_k_MaxCascades = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainLightShadowCasterPass>.NativeClassPtr, "k_MaxCascades");
			MainLightShadowCasterPass.NativeFieldInfoPtr_k_ShadowmapBufferBits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainLightShadowCasterPass>.NativeClassPtr, "k_ShadowmapBufferBits");
			MainLightShadowCasterPass.NativeFieldInfoPtr_m_CascadeBorder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainLightShadowCasterPass>.NativeClassPtr, "m_CascadeBorder");
			MainLightShadowCasterPass.NativeFieldInfoPtr_m_MaxShadowDistanceSq = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainLightShadowCasterPass>.NativeClassPtr, "m_MaxShadowDistanceSq");
			MainLightShadowCasterPass.NativeFieldInfoPtr_m_ShadowCasterCascadesCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainLightShadowCasterPass>.NativeClassPtr, "m_ShadowCasterCascadesCount");
			MainLightShadowCasterPass.NativeFieldInfoPtr_m_MainLightShadowmap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainLightShadowCasterPass>.NativeClassPtr, "m_MainLightShadowmap");
			MainLightShadowCasterPass.NativeFieldInfoPtr_m_MainLightShadowmapTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainLightShadowCasterPass>.NativeClassPtr, "m_MainLightShadowmapTexture");
			MainLightShadowCasterPass.NativeFieldInfoPtr_m_MainLightShadowMatrices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainLightShadowCasterPass>.NativeClassPtr, "m_MainLightShadowMatrices");
			MainLightShadowCasterPass.NativeFieldInfoPtr_m_CascadeSlices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainLightShadowCasterPass>.NativeClassPtr, "m_CascadeSlices");
			MainLightShadowCasterPass.NativeFieldInfoPtr_m_CascadeSplitDistances = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainLightShadowCasterPass>.NativeClassPtr, "m_CascadeSplitDistances");
			MainLightShadowCasterPass.NativeFieldInfoPtr_m_CreateEmptyShadowmap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainLightShadowCasterPass>.NativeClassPtr, "m_CreateEmptyShadowmap");
			MainLightShadowCasterPass.NativeFieldInfoPtr_m_ProfilingSetupSampler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainLightShadowCasterPass>.NativeClassPtr, "m_ProfilingSetupSampler");
			MainLightShadowCasterPass.NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainLightShadowCasterPass>.NativeClassPtr, 100665844);
			MainLightShadowCasterPass.NativeMethodInfoPtr_Setup_Public_Boolean_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainLightShadowCasterPass>.NativeClassPtr, 100665845);
			MainLightShadowCasterPass.NativeMethodInfoPtr_SetupForEmptyRendering_Private_Boolean_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainLightShadowCasterPass>.NativeClassPtr, 100665846);
			MainLightShadowCasterPass.NativeMethodInfoPtr_Configure_Public_Virtual_Void_CommandBuffer_RenderTextureDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainLightShadowCasterPass>.NativeClassPtr, 100665847);
			MainLightShadowCasterPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainLightShadowCasterPass>.NativeClassPtr, 100665848);
			MainLightShadowCasterPass.NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainLightShadowCasterPass>.NativeClassPtr, 100665849);
			MainLightShadowCasterPass.NativeMethodInfoPtr_Clear_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainLightShadowCasterPass>.NativeClassPtr, 100665850);
			MainLightShadowCasterPass.NativeMethodInfoPtr_SetEmptyMainLightCascadeShadowmap_Private_Void_byref_ScriptableRenderContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainLightShadowCasterPass>.NativeClassPtr, 100665851);
			MainLightShadowCasterPass.NativeMethodInfoPtr_RenderMainLightCascadeShadowmap_Private_Void_byref_ScriptableRenderContext_byref_CullingResults_byref_LightData_byref_ShadowData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainLightShadowCasterPass>.NativeClassPtr, 100665852);
			MainLightShadowCasterPass.NativeMethodInfoPtr_SetupMainLightShadowReceiverConstants_Private_Void_CommandBuffer_VisibleLight_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainLightShadowCasterPass>.NativeClassPtr, 100665853);
		}

		// Token: 0x06001D9B RID: 7579 RVA: 0x00003854 File Offset: 0x00001A54
		public MainLightShadowCasterPass(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000AAC RID: 2732
		// (get) Token: 0x06001D9C RID: 7580 RVA: 0x00080734 File Offset: 0x0007E934
		// (set) Token: 0x06001D9D RID: 7581 RVA: 0x00080752 File Offset: 0x0007E952
		public unsafe static int k_MaxCascades
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(MainLightShadowCasterPass.NativeFieldInfoPtr_k_MaxCascades, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MainLightShadowCasterPass.NativeFieldInfoPtr_k_MaxCascades, (void*)(&value));
			}
		}

		// Token: 0x17000AAD RID: 2733
		// (get) Token: 0x06001D9E RID: 7582 RVA: 0x00080764 File Offset: 0x0007E964
		// (set) Token: 0x06001D9F RID: 7583 RVA: 0x00080782 File Offset: 0x0007E982
		public unsafe static int k_ShadowmapBufferBits
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(MainLightShadowCasterPass.NativeFieldInfoPtr_k_ShadowmapBufferBits, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MainLightShadowCasterPass.NativeFieldInfoPtr_k_ShadowmapBufferBits, (void*)(&value));
			}
		}

		// Token: 0x17000AAE RID: 2734
		// (get) Token: 0x06001DA0 RID: 7584 RVA: 0x00080794 File Offset: 0x0007E994
		// (set) Token: 0x06001DA1 RID: 7585 RVA: 0x000807BC File Offset: 0x0007E9BC
		public unsafe float m_CascadeBorder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MainLightShadowCasterPass.NativeFieldInfoPtr_m_CascadeBorder);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MainLightShadowCasterPass.NativeFieldInfoPtr_m_CascadeBorder)) = value;
			}
		}

		// Token: 0x17000AAF RID: 2735
		// (get) Token: 0x06001DA2 RID: 7586 RVA: 0x000807E0 File Offset: 0x0007E9E0
		// (set) Token: 0x06001DA3 RID: 7587 RVA: 0x00080808 File Offset: 0x0007EA08
		public unsafe float m_MaxShadowDistanceSq
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MainLightShadowCasterPass.NativeFieldInfoPtr_m_MaxShadowDistanceSq);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MainLightShadowCasterPass.NativeFieldInfoPtr_m_MaxShadowDistanceSq)) = value;
			}
		}

		// Token: 0x17000AB0 RID: 2736
		// (get) Token: 0x06001DA4 RID: 7588 RVA: 0x0008082C File Offset: 0x0007EA2C
		// (set) Token: 0x06001DA5 RID: 7589 RVA: 0x00080854 File Offset: 0x0007EA54
		public unsafe int m_ShadowCasterCascadesCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MainLightShadowCasterPass.NativeFieldInfoPtr_m_ShadowCasterCascadesCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MainLightShadowCasterPass.NativeFieldInfoPtr_m_ShadowCasterCascadesCount)) = value;
			}
		}

		// Token: 0x17000AB1 RID: 2737
		// (get) Token: 0x06001DA6 RID: 7590 RVA: 0x00080878 File Offset: 0x0007EA78
		// (set) Token: 0x06001DA7 RID: 7591 RVA: 0x000808A0 File Offset: 0x0007EAA0
		public unsafe RenderTargetHandle m_MainLightShadowmap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MainLightShadowCasterPass.NativeFieldInfoPtr_m_MainLightShadowmap);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MainLightShadowCasterPass.NativeFieldInfoPtr_m_MainLightShadowmap)) = value;
			}
		}

		// Token: 0x17000AB2 RID: 2738
		// (get) Token: 0x06001DA8 RID: 7592 RVA: 0x000808C4 File Offset: 0x0007EAC4
		// (set) Token: 0x06001DA9 RID: 7593 RVA: 0x000808F8 File Offset: 0x0007EAF8
		public unsafe RenderTexture m_MainLightShadowmapTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MainLightShadowCasterPass.NativeFieldInfoPtr_m_MainLightShadowmapTexture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MainLightShadowCasterPass.NativeFieldInfoPtr_m_MainLightShadowmapTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AB3 RID: 2739
		// (get) Token: 0x06001DAA RID: 7594 RVA: 0x00080920 File Offset: 0x0007EB20
		// (set) Token: 0x06001DAB RID: 7595 RVA: 0x00080954 File Offset: 0x0007EB54
		public unsafe Il2CppStructArray<Matrix4x4> m_MainLightShadowMatrices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MainLightShadowCasterPass.NativeFieldInfoPtr_m_MainLightShadowMatrices);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Matrix4x4>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MainLightShadowCasterPass.NativeFieldInfoPtr_m_MainLightShadowMatrices), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AB4 RID: 2740
		// (get) Token: 0x06001DAC RID: 7596 RVA: 0x0008097C File Offset: 0x0007EB7C
		// (set) Token: 0x06001DAD RID: 7597 RVA: 0x000809B0 File Offset: 0x0007EBB0
		public unsafe Il2CppStructArray<ShadowSliceData> m_CascadeSlices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MainLightShadowCasterPass.NativeFieldInfoPtr_m_CascadeSlices);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<ShadowSliceData>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MainLightShadowCasterPass.NativeFieldInfoPtr_m_CascadeSlices), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AB5 RID: 2741
		// (get) Token: 0x06001DAE RID: 7598 RVA: 0x000809D8 File Offset: 0x0007EBD8
		// (set) Token: 0x06001DAF RID: 7599 RVA: 0x00080A0C File Offset: 0x0007EC0C
		public unsafe Il2CppStructArray<Vector4> m_CascadeSplitDistances
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MainLightShadowCasterPass.NativeFieldInfoPtr_m_CascadeSplitDistances);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector4>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MainLightShadowCasterPass.NativeFieldInfoPtr_m_CascadeSplitDistances), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AB6 RID: 2742
		// (get) Token: 0x06001DB0 RID: 7600 RVA: 0x00080A34 File Offset: 0x0007EC34
		// (set) Token: 0x06001DB1 RID: 7601 RVA: 0x00080A5C File Offset: 0x0007EC5C
		public unsafe bool m_CreateEmptyShadowmap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MainLightShadowCasterPass.NativeFieldInfoPtr_m_CreateEmptyShadowmap);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MainLightShadowCasterPass.NativeFieldInfoPtr_m_CreateEmptyShadowmap)) = value;
			}
		}

		// Token: 0x17000AB7 RID: 2743
		// (get) Token: 0x06001DB2 RID: 7602 RVA: 0x00080A80 File Offset: 0x0007EC80
		// (set) Token: 0x06001DB3 RID: 7603 RVA: 0x00080AB4 File Offset: 0x0007ECB4
		public unsafe ProfilingSampler m_ProfilingSetupSampler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MainLightShadowCasterPass.NativeFieldInfoPtr_m_ProfilingSetupSampler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MainLightShadowCasterPass.NativeFieldInfoPtr_m_ProfilingSetupSampler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040014C3 RID: 5315
		private static readonly IntPtr NativeFieldInfoPtr_k_MaxCascades;

		// Token: 0x040014C4 RID: 5316
		private static readonly IntPtr NativeFieldInfoPtr_k_ShadowmapBufferBits;

		// Token: 0x040014C5 RID: 5317
		private static readonly IntPtr NativeFieldInfoPtr_m_CascadeBorder;

		// Token: 0x040014C6 RID: 5318
		private static readonly IntPtr NativeFieldInfoPtr_m_MaxShadowDistanceSq;

		// Token: 0x040014C7 RID: 5319
		private static readonly IntPtr NativeFieldInfoPtr_m_ShadowCasterCascadesCount;

		// Token: 0x040014C8 RID: 5320
		private static readonly IntPtr NativeFieldInfoPtr_m_MainLightShadowmap;

		// Token: 0x040014C9 RID: 5321
		private static readonly IntPtr NativeFieldInfoPtr_m_MainLightShadowmapTexture;

		// Token: 0x040014CA RID: 5322
		private static readonly IntPtr NativeFieldInfoPtr_m_MainLightShadowMatrices;

		// Token: 0x040014CB RID: 5323
		private static readonly IntPtr NativeFieldInfoPtr_m_CascadeSlices;

		// Token: 0x040014CC RID: 5324
		private static readonly IntPtr NativeFieldInfoPtr_m_CascadeSplitDistances;

		// Token: 0x040014CD RID: 5325
		private static readonly IntPtr NativeFieldInfoPtr_m_CreateEmptyShadowmap;

		// Token: 0x040014CE RID: 5326
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilingSetupSampler;

		// Token: 0x040014CF RID: 5327
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_0;

		// Token: 0x040014D0 RID: 5328
		private static readonly IntPtr NativeMethodInfoPtr_Setup_Public_Boolean_byref_RenderingData_0;

		// Token: 0x040014D1 RID: 5329
		private static readonly IntPtr NativeMethodInfoPtr_SetupForEmptyRendering_Private_Boolean_byref_RenderingData_0;

		// Token: 0x040014D2 RID: 5330
		private static readonly IntPtr NativeMethodInfoPtr_Configure_Public_Virtual_Void_CommandBuffer_RenderTextureDescriptor_0;

		// Token: 0x040014D3 RID: 5331
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0;

		// Token: 0x040014D4 RID: 5332
		private static readonly IntPtr NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0;

		// Token: 0x040014D5 RID: 5333
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Private_Void_0;

		// Token: 0x040014D6 RID: 5334
		private static readonly IntPtr NativeMethodInfoPtr_SetEmptyMainLightCascadeShadowmap_Private_Void_byref_ScriptableRenderContext_0;

		// Token: 0x040014D7 RID: 5335
		private static readonly IntPtr NativeMethodInfoPtr_RenderMainLightCascadeShadowmap_Private_Void_byref_ScriptableRenderContext_byref_CullingResults_byref_LightData_byref_ShadowData_0;

		// Token: 0x040014D8 RID: 5336
		private static readonly IntPtr NativeMethodInfoPtr_SetupMainLightShadowReceiverConstants_Private_Void_CommandBuffer_VisibleLight_Boolean_0;

		// Token: 0x020001C3 RID: 451
		public static class MainLightShadowConstantBuffer : Object
		{
			// Token: 0x06001DB4 RID: 7604 RVA: 0x00080ADC File Offset: 0x0007ECDC
			// Note: this type is marked as 'beforefieldinit'.
			static MainLightShadowConstantBuffer()
			{
				Il2CppClassPointerStore<MainLightShadowCasterPass.MainLightShadowConstantBuffer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MainLightShadowCasterPass>.NativeClassPtr, "MainLightShadowConstantBuffer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MainLightShadowCasterPass.MainLightShadowConstantBuffer>.NativeClassPtr);
				MainLightShadowCasterPass.MainLightShadowConstantBuffer.NativeFieldInfoPtr__WorldToShadow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainLightShadowCasterPass.MainLightShadowConstantBuffer>.NativeClassPtr, "_WorldToShadow");
				MainLightShadowCasterPass.MainLightShadowConstantBuffer.NativeFieldInfoPtr__ShadowParams = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainLightShadowCasterPass.MainLightShadowConstantBuffer>.NativeClassPtr, "_ShadowParams");
				MainLightShadowCasterPass.MainLightShadowConstantBuffer.NativeFieldInfoPtr__CascadeShadowSplitSpheres0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainLightShadowCasterPass.MainLightShadowConstantBuffer>.NativeClassPtr, "_CascadeShadowSplitSpheres0");
				MainLightShadowCasterPass.MainLightShadowConstantBuffer.NativeFieldInfoPtr__CascadeShadowSplitSpheres1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainLightShadowCasterPass.MainLightShadowConstantBuffer>.NativeClassPtr, "_CascadeShadowSplitSpheres1");
				MainLightShadowCasterPass.MainLightShadowConstantBuffer.NativeFieldInfoPtr__CascadeShadowSplitSpheres2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainLightShadowCasterPass.MainLightShadowConstantBuffer>.NativeClassPtr, "_CascadeShadowSplitSpheres2");
				MainLightShadowCasterPass.MainLightShadowConstantBuffer.NativeFieldInfoPtr__CascadeShadowSplitSpheres3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainLightShadowCasterPass.MainLightShadowConstantBuffer>.NativeClassPtr, "_CascadeShadowSplitSpheres3");
				MainLightShadowCasterPass.MainLightShadowConstantBuffer.NativeFieldInfoPtr__CascadeShadowSplitSphereRadii = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainLightShadowCasterPass.MainLightShadowConstantBuffer>.NativeClassPtr, "_CascadeShadowSplitSphereRadii");
				MainLightShadowCasterPass.MainLightShadowConstantBuffer.NativeFieldInfoPtr__ShadowOffset0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainLightShadowCasterPass.MainLightShadowConstantBuffer>.NativeClassPtr, "_ShadowOffset0");
				MainLightShadowCasterPass.MainLightShadowConstantBuffer.NativeFieldInfoPtr__ShadowOffset1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainLightShadowCasterPass.MainLightShadowConstantBuffer>.NativeClassPtr, "_ShadowOffset1");
				MainLightShadowCasterPass.MainLightShadowConstantBuffer.NativeFieldInfoPtr__ShadowOffset2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainLightShadowCasterPass.MainLightShadowConstantBuffer>.NativeClassPtr, "_ShadowOffset2");
				MainLightShadowCasterPass.MainLightShadowConstantBuffer.NativeFieldInfoPtr__ShadowOffset3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainLightShadowCasterPass.MainLightShadowConstantBuffer>.NativeClassPtr, "_ShadowOffset3");
				MainLightShadowCasterPass.MainLightShadowConstantBuffer.NativeFieldInfoPtr__ShadowmapSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainLightShadowCasterPass.MainLightShadowConstantBuffer>.NativeClassPtr, "_ShadowmapSize");
			}

			// Token: 0x06001DB5 RID: 7605 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public MainLightShadowConstantBuffer(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000AB8 RID: 2744
			// (get) Token: 0x06001DB6 RID: 7606 RVA: 0x00080BF8 File Offset: 0x0007EDF8
			// (set) Token: 0x06001DB7 RID: 7607 RVA: 0x00080C16 File Offset: 0x0007EE16
			public unsafe static int _WorldToShadow
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MainLightShadowCasterPass.MainLightShadowConstantBuffer.NativeFieldInfoPtr__WorldToShadow, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MainLightShadowCasterPass.MainLightShadowConstantBuffer.NativeFieldInfoPtr__WorldToShadow, (void*)(&value));
				}
			}

			// Token: 0x17000AB9 RID: 2745
			// (get) Token: 0x06001DB8 RID: 7608 RVA: 0x00080C28 File Offset: 0x0007EE28
			// (set) Token: 0x06001DB9 RID: 7609 RVA: 0x00080C46 File Offset: 0x0007EE46
			public unsafe static int _ShadowParams
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MainLightShadowCasterPass.MainLightShadowConstantBuffer.NativeFieldInfoPtr__ShadowParams, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MainLightShadowCasterPass.MainLightShadowConstantBuffer.NativeFieldInfoPtr__ShadowParams, (void*)(&value));
				}
			}

			// Token: 0x17000ABA RID: 2746
			// (get) Token: 0x06001DBA RID: 7610 RVA: 0x00080C58 File Offset: 0x0007EE58
			// (set) Token: 0x06001DBB RID: 7611 RVA: 0x00080C76 File Offset: 0x0007EE76
			public unsafe static int _CascadeShadowSplitSpheres0
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MainLightShadowCasterPass.MainLightShadowConstantBuffer.NativeFieldInfoPtr__CascadeShadowSplitSpheres0, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MainLightShadowCasterPass.MainLightShadowConstantBuffer.NativeFieldInfoPtr__CascadeShadowSplitSpheres0, (void*)(&value));
				}
			}

			// Token: 0x17000ABB RID: 2747
			// (get) Token: 0x06001DBC RID: 7612 RVA: 0x00080C88 File Offset: 0x0007EE88
			// (set) Token: 0x06001DBD RID: 7613 RVA: 0x00080CA6 File Offset: 0x0007EEA6
			public unsafe static int _CascadeShadowSplitSpheres1
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MainLightShadowCasterPass.MainLightShadowConstantBuffer.NativeFieldInfoPtr__CascadeShadowSplitSpheres1, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MainLightShadowCasterPass.MainLightShadowConstantBuffer.NativeFieldInfoPtr__CascadeShadowSplitSpheres1, (void*)(&value));
				}
			}

			// Token: 0x17000ABC RID: 2748
			// (get) Token: 0x06001DBE RID: 7614 RVA: 0x00080CB8 File Offset: 0x0007EEB8
			// (set) Token: 0x06001DBF RID: 7615 RVA: 0x00080CD6 File Offset: 0x0007EED6
			public unsafe static int _CascadeShadowSplitSpheres2
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MainLightShadowCasterPass.MainLightShadowConstantBuffer.NativeFieldInfoPtr__CascadeShadowSplitSpheres2, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MainLightShadowCasterPass.MainLightShadowConstantBuffer.NativeFieldInfoPtr__CascadeShadowSplitSpheres2, (void*)(&value));
				}
			}

			// Token: 0x17000ABD RID: 2749
			// (get) Token: 0x06001DC0 RID: 7616 RVA: 0x00080CE8 File Offset: 0x0007EEE8
			// (set) Token: 0x06001DC1 RID: 7617 RVA: 0x00080D06 File Offset: 0x0007EF06
			public unsafe static int _CascadeShadowSplitSpheres3
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MainLightShadowCasterPass.MainLightShadowConstantBuffer.NativeFieldInfoPtr__CascadeShadowSplitSpheres3, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MainLightShadowCasterPass.MainLightShadowConstantBuffer.NativeFieldInfoPtr__CascadeShadowSplitSpheres3, (void*)(&value));
				}
			}

			// Token: 0x17000ABE RID: 2750
			// (get) Token: 0x06001DC2 RID: 7618 RVA: 0x00080D18 File Offset: 0x0007EF18
			// (set) Token: 0x06001DC3 RID: 7619 RVA: 0x00080D36 File Offset: 0x0007EF36
			public unsafe static int _CascadeShadowSplitSphereRadii
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MainLightShadowCasterPass.MainLightShadowConstantBuffer.NativeFieldInfoPtr__CascadeShadowSplitSphereRadii, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MainLightShadowCasterPass.MainLightShadowConstantBuffer.NativeFieldInfoPtr__CascadeShadowSplitSphereRadii, (void*)(&value));
				}
			}

			// Token: 0x17000ABF RID: 2751
			// (get) Token: 0x06001DC4 RID: 7620 RVA: 0x00080D48 File Offset: 0x0007EF48
			// (set) Token: 0x06001DC5 RID: 7621 RVA: 0x00080D66 File Offset: 0x0007EF66
			public unsafe static int _ShadowOffset0
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MainLightShadowCasterPass.MainLightShadowConstantBuffer.NativeFieldInfoPtr__ShadowOffset0, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MainLightShadowCasterPass.MainLightShadowConstantBuffer.NativeFieldInfoPtr__ShadowOffset0, (void*)(&value));
				}
			}

			// Token: 0x17000AC0 RID: 2752
			// (get) Token: 0x06001DC6 RID: 7622 RVA: 0x00080D78 File Offset: 0x0007EF78
			// (set) Token: 0x06001DC7 RID: 7623 RVA: 0x00080D96 File Offset: 0x0007EF96
			public unsafe static int _ShadowOffset1
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MainLightShadowCasterPass.MainLightShadowConstantBuffer.NativeFieldInfoPtr__ShadowOffset1, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MainLightShadowCasterPass.MainLightShadowConstantBuffer.NativeFieldInfoPtr__ShadowOffset1, (void*)(&value));
				}
			}

			// Token: 0x17000AC1 RID: 2753
			// (get) Token: 0x06001DC8 RID: 7624 RVA: 0x00080DA8 File Offset: 0x0007EFA8
			// (set) Token: 0x06001DC9 RID: 7625 RVA: 0x00080DC6 File Offset: 0x0007EFC6
			public unsafe static int _ShadowOffset2
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MainLightShadowCasterPass.MainLightShadowConstantBuffer.NativeFieldInfoPtr__ShadowOffset2, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MainLightShadowCasterPass.MainLightShadowConstantBuffer.NativeFieldInfoPtr__ShadowOffset2, (void*)(&value));
				}
			}

			// Token: 0x17000AC2 RID: 2754
			// (get) Token: 0x06001DCA RID: 7626 RVA: 0x00080DD8 File Offset: 0x0007EFD8
			// (set) Token: 0x06001DCB RID: 7627 RVA: 0x00080DF6 File Offset: 0x0007EFF6
			public unsafe static int _ShadowOffset3
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MainLightShadowCasterPass.MainLightShadowConstantBuffer.NativeFieldInfoPtr__ShadowOffset3, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MainLightShadowCasterPass.MainLightShadowConstantBuffer.NativeFieldInfoPtr__ShadowOffset3, (void*)(&value));
				}
			}

			// Token: 0x17000AC3 RID: 2755
			// (get) Token: 0x06001DCC RID: 7628 RVA: 0x00080E08 File Offset: 0x0007F008
			// (set) Token: 0x06001DCD RID: 7629 RVA: 0x00080E26 File Offset: 0x0007F026
			public unsafe static int _ShadowmapSize
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MainLightShadowCasterPass.MainLightShadowConstantBuffer.NativeFieldInfoPtr__ShadowmapSize, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MainLightShadowCasterPass.MainLightShadowConstantBuffer.NativeFieldInfoPtr__ShadowmapSize, (void*)(&value));
				}
			}

			// Token: 0x040014D9 RID: 5337
			private static readonly IntPtr NativeFieldInfoPtr__WorldToShadow;

			// Token: 0x040014DA RID: 5338
			private static readonly IntPtr NativeFieldInfoPtr__ShadowParams;

			// Token: 0x040014DB RID: 5339
			private static readonly IntPtr NativeFieldInfoPtr__CascadeShadowSplitSpheres0;

			// Token: 0x040014DC RID: 5340
			private static readonly IntPtr NativeFieldInfoPtr__CascadeShadowSplitSpheres1;

			// Token: 0x040014DD RID: 5341
			private static readonly IntPtr NativeFieldInfoPtr__CascadeShadowSplitSpheres2;

			// Token: 0x040014DE RID: 5342
			private static readonly IntPtr NativeFieldInfoPtr__CascadeShadowSplitSpheres3;

			// Token: 0x040014DF RID: 5343
			private static readonly IntPtr NativeFieldInfoPtr__CascadeShadowSplitSphereRadii;

			// Token: 0x040014E0 RID: 5344
			private static readonly IntPtr NativeFieldInfoPtr__ShadowOffset0;

			// Token: 0x040014E1 RID: 5345
			private static readonly IntPtr NativeFieldInfoPtr__ShadowOffset1;

			// Token: 0x040014E2 RID: 5346
			private static readonly IntPtr NativeFieldInfoPtr__ShadowOffset2;

			// Token: 0x040014E3 RID: 5347
			private static readonly IntPtr NativeFieldInfoPtr__ShadowOffset3;

			// Token: 0x040014E4 RID: 5348
			private static readonly IntPtr NativeFieldInfoPtr__ShadowmapSize;
		}
	}
}
