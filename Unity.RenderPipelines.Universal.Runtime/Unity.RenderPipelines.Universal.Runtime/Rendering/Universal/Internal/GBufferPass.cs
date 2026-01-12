using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.Rendering.Universal.Internal
{
	// Token: 0x020001C1 RID: 449
	public class GBufferPass : ScriptableRenderPass
	{
		// Token: 0x06001D72 RID: 7538 RVA: 0x0007FA60 File Offset: 0x0007DC60
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 745156, RefRangeEnd = 745157, XrefRangeStart = 745112, XrefRangeEnd = 745156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GBufferPass(RenderPassEvent evt, RenderQueueRange renderQueueRange, LayerMask layerMask, StencilState stencilState, int stencilReference, DeferredLights deferredLights)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GBufferPass>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref evt;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref renderQueueRange;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerMask;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stencilState;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stencilReference;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(deferredLights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GBufferPass.NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_RenderQueueRange_LayerMask_StencilState_Int32_DeferredLights_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D73 RID: 7539 RVA: 0x0007FB24 File Offset: 0x0007DD24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 745157, XrefRangeEnd = 745173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GBufferPass.NativeMethodInfoPtr_Configure_Public_Virtual_Void_CommandBuffer_RenderTextureDescriptor_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D74 RID: 7540 RVA: 0x0007FB9C File Offset: 0x0007DD9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 745173, XrefRangeEnd = 745222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GBufferPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D75 RID: 7541 RVA: 0x0007FC14 File Offset: 0x0007DE14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 745222, XrefRangeEnd = 745229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnCameraCleanup(CommandBuffer cmd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GBufferPass.NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001D76 RID: 7542 RVA: 0x0007FC78 File Offset: 0x0007DE78
		// Note: this type is marked as 'beforefieldinit'.
		static GBufferPass()
		{
			Il2CppClassPointerStore<GBufferPass>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.Internal", "GBufferPass");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GBufferPass>.NativeClassPtr);
			GBufferPass.NativeFieldInfoPtr_s_CameraNormalsTextureID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GBufferPass>.NativeClassPtr, "s_CameraNormalsTextureID");
			GBufferPass.NativeFieldInfoPtr_s_ShaderTagLit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GBufferPass>.NativeClassPtr, "s_ShaderTagLit");
			GBufferPass.NativeFieldInfoPtr_s_ShaderTagSimpleLit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GBufferPass>.NativeClassPtr, "s_ShaderTagSimpleLit");
			GBufferPass.NativeFieldInfoPtr_s_ShaderTagUnlit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GBufferPass>.NativeClassPtr, "s_ShaderTagUnlit");
			GBufferPass.NativeFieldInfoPtr_s_ShaderTagUniversalGBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GBufferPass>.NativeClassPtr, "s_ShaderTagUniversalGBuffer");
			GBufferPass.NativeFieldInfoPtr_s_ShaderTagUniversalMaterialType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GBufferPass>.NativeClassPtr, "s_ShaderTagUniversalMaterialType");
			GBufferPass.NativeFieldInfoPtr_m_ProfilingSampler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GBufferPass>.NativeClassPtr, "m_ProfilingSampler");
			GBufferPass.NativeFieldInfoPtr_m_DeferredLights = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GBufferPass>.NativeClassPtr, "m_DeferredLights");
			GBufferPass.NativeFieldInfoPtr_m_ShaderTagValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GBufferPass>.NativeClassPtr, "m_ShaderTagValues");
			GBufferPass.NativeFieldInfoPtr_m_RenderStateBlocks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GBufferPass>.NativeClassPtr, "m_RenderStateBlocks");
			GBufferPass.NativeFieldInfoPtr_m_FilteringSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GBufferPass>.NativeClassPtr, "m_FilteringSettings");
			GBufferPass.NativeFieldInfoPtr_m_RenderStateBlock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GBufferPass>.NativeClassPtr, "m_RenderStateBlock");
			GBufferPass.NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_RenderQueueRange_LayerMask_StencilState_Int32_DeferredLights_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GBufferPass>.NativeClassPtr, 100665839);
			GBufferPass.NativeMethodInfoPtr_Configure_Public_Virtual_Void_CommandBuffer_RenderTextureDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GBufferPass>.NativeClassPtr, 100665840);
			GBufferPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GBufferPass>.NativeClassPtr, 100665841);
			GBufferPass.NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GBufferPass>.NativeClassPtr, 100665842);
		}

		// Token: 0x06001D77 RID: 7543 RVA: 0x00003854 File Offset: 0x00001A54
		public GBufferPass(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000AA0 RID: 2720
		// (get) Token: 0x06001D78 RID: 7544 RVA: 0x0007FDE8 File Offset: 0x0007DFE8
		// (set) Token: 0x06001D79 RID: 7545 RVA: 0x0007FE06 File Offset: 0x0007E006
		public unsafe static int s_CameraNormalsTextureID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(GBufferPass.NativeFieldInfoPtr_s_CameraNormalsTextureID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GBufferPass.NativeFieldInfoPtr_s_CameraNormalsTextureID, (void*)(&value));
			}
		}

		// Token: 0x17000AA1 RID: 2721
		// (get) Token: 0x06001D7A RID: 7546 RVA: 0x0007FE18 File Offset: 0x0007E018
		// (set) Token: 0x06001D7B RID: 7547 RVA: 0x0007FE36 File Offset: 0x0007E036
		public unsafe static ShaderTagId s_ShaderTagLit
		{
			get
			{
				ShaderTagId shaderTagId;
				IL2CPP.il2cpp_field_static_get_value(GBufferPass.NativeFieldInfoPtr_s_ShaderTagLit, (void*)(&shaderTagId));
				return shaderTagId;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GBufferPass.NativeFieldInfoPtr_s_ShaderTagLit, (void*)(&value));
			}
		}

		// Token: 0x17000AA2 RID: 2722
		// (get) Token: 0x06001D7C RID: 7548 RVA: 0x0007FE48 File Offset: 0x0007E048
		// (set) Token: 0x06001D7D RID: 7549 RVA: 0x0007FE66 File Offset: 0x0007E066
		public unsafe static ShaderTagId s_ShaderTagSimpleLit
		{
			get
			{
				ShaderTagId shaderTagId;
				IL2CPP.il2cpp_field_static_get_value(GBufferPass.NativeFieldInfoPtr_s_ShaderTagSimpleLit, (void*)(&shaderTagId));
				return shaderTagId;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GBufferPass.NativeFieldInfoPtr_s_ShaderTagSimpleLit, (void*)(&value));
			}
		}

		// Token: 0x17000AA3 RID: 2723
		// (get) Token: 0x06001D7E RID: 7550 RVA: 0x0007FE78 File Offset: 0x0007E078
		// (set) Token: 0x06001D7F RID: 7551 RVA: 0x0007FE96 File Offset: 0x0007E096
		public unsafe static ShaderTagId s_ShaderTagUnlit
		{
			get
			{
				ShaderTagId shaderTagId;
				IL2CPP.il2cpp_field_static_get_value(GBufferPass.NativeFieldInfoPtr_s_ShaderTagUnlit, (void*)(&shaderTagId));
				return shaderTagId;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GBufferPass.NativeFieldInfoPtr_s_ShaderTagUnlit, (void*)(&value));
			}
		}

		// Token: 0x17000AA4 RID: 2724
		// (get) Token: 0x06001D80 RID: 7552 RVA: 0x0007FEA8 File Offset: 0x0007E0A8
		// (set) Token: 0x06001D81 RID: 7553 RVA: 0x0007FEC6 File Offset: 0x0007E0C6
		public unsafe static ShaderTagId s_ShaderTagUniversalGBuffer
		{
			get
			{
				ShaderTagId shaderTagId;
				IL2CPP.il2cpp_field_static_get_value(GBufferPass.NativeFieldInfoPtr_s_ShaderTagUniversalGBuffer, (void*)(&shaderTagId));
				return shaderTagId;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GBufferPass.NativeFieldInfoPtr_s_ShaderTagUniversalGBuffer, (void*)(&value));
			}
		}

		// Token: 0x17000AA5 RID: 2725
		// (get) Token: 0x06001D82 RID: 7554 RVA: 0x0007FED8 File Offset: 0x0007E0D8
		// (set) Token: 0x06001D83 RID: 7555 RVA: 0x0007FEF6 File Offset: 0x0007E0F6
		public unsafe static ShaderTagId s_ShaderTagUniversalMaterialType
		{
			get
			{
				ShaderTagId shaderTagId;
				IL2CPP.il2cpp_field_static_get_value(GBufferPass.NativeFieldInfoPtr_s_ShaderTagUniversalMaterialType, (void*)(&shaderTagId));
				return shaderTagId;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GBufferPass.NativeFieldInfoPtr_s_ShaderTagUniversalMaterialType, (void*)(&value));
			}
		}

		// Token: 0x17000AA6 RID: 2726
		// (get) Token: 0x06001D84 RID: 7556 RVA: 0x0007FF08 File Offset: 0x0007E108
		// (set) Token: 0x06001D85 RID: 7557 RVA: 0x0007FF3C File Offset: 0x0007E13C
		public unsafe ProfilingSampler m_ProfilingSampler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GBufferPass.NativeFieldInfoPtr_m_ProfilingSampler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GBufferPass.NativeFieldInfoPtr_m_ProfilingSampler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AA7 RID: 2727
		// (get) Token: 0x06001D86 RID: 7558 RVA: 0x0007FF64 File Offset: 0x0007E164
		// (set) Token: 0x06001D87 RID: 7559 RVA: 0x0007FF98 File Offset: 0x0007E198
		public unsafe DeferredLights m_DeferredLights
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GBufferPass.NativeFieldInfoPtr_m_DeferredLights);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DeferredLights>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GBufferPass.NativeFieldInfoPtr_m_DeferredLights), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AA8 RID: 2728
		// (get) Token: 0x06001D88 RID: 7560 RVA: 0x0007FFC0 File Offset: 0x0007E1C0
		// (set) Token: 0x06001D89 RID: 7561 RVA: 0x0007FFF4 File Offset: 0x0007E1F4
		public unsafe Il2CppStructArray<ShaderTagId> m_ShaderTagValues
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GBufferPass.NativeFieldInfoPtr_m_ShaderTagValues);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<ShaderTagId>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GBufferPass.NativeFieldInfoPtr_m_ShaderTagValues), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AA9 RID: 2729
		// (get) Token: 0x06001D8A RID: 7562 RVA: 0x0008001C File Offset: 0x0007E21C
		// (set) Token: 0x06001D8B RID: 7563 RVA: 0x00080050 File Offset: 0x0007E250
		public unsafe Il2CppStructArray<RenderStateBlock> m_RenderStateBlocks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GBufferPass.NativeFieldInfoPtr_m_RenderStateBlocks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RenderStateBlock>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GBufferPass.NativeFieldInfoPtr_m_RenderStateBlocks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AAA RID: 2730
		// (get) Token: 0x06001D8C RID: 7564 RVA: 0x00080078 File Offset: 0x0007E278
		// (set) Token: 0x06001D8D RID: 7565 RVA: 0x000800A0 File Offset: 0x0007E2A0
		public unsafe FilteringSettings m_FilteringSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GBufferPass.NativeFieldInfoPtr_m_FilteringSettings);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GBufferPass.NativeFieldInfoPtr_m_FilteringSettings)) = value;
			}
		}

		// Token: 0x17000AAB RID: 2731
		// (get) Token: 0x06001D8E RID: 7566 RVA: 0x000800C4 File Offset: 0x0007E2C4
		// (set) Token: 0x06001D8F RID: 7567 RVA: 0x000800EC File Offset: 0x0007E2EC
		public unsafe RenderStateBlock m_RenderStateBlock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GBufferPass.NativeFieldInfoPtr_m_RenderStateBlock);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GBufferPass.NativeFieldInfoPtr_m_RenderStateBlock)) = value;
			}
		}

		// Token: 0x040014B3 RID: 5299
		private static readonly IntPtr NativeFieldInfoPtr_s_CameraNormalsTextureID;

		// Token: 0x040014B4 RID: 5300
		private static readonly IntPtr NativeFieldInfoPtr_s_ShaderTagLit;

		// Token: 0x040014B5 RID: 5301
		private static readonly IntPtr NativeFieldInfoPtr_s_ShaderTagSimpleLit;

		// Token: 0x040014B6 RID: 5302
		private static readonly IntPtr NativeFieldInfoPtr_s_ShaderTagUnlit;

		// Token: 0x040014B7 RID: 5303
		private static readonly IntPtr NativeFieldInfoPtr_s_ShaderTagUniversalGBuffer;

		// Token: 0x040014B8 RID: 5304
		private static readonly IntPtr NativeFieldInfoPtr_s_ShaderTagUniversalMaterialType;

		// Token: 0x040014B9 RID: 5305
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilingSampler;

		// Token: 0x040014BA RID: 5306
		private static readonly IntPtr NativeFieldInfoPtr_m_DeferredLights;

		// Token: 0x040014BB RID: 5307
		private static readonly IntPtr NativeFieldInfoPtr_m_ShaderTagValues;

		// Token: 0x040014BC RID: 5308
		private static readonly IntPtr NativeFieldInfoPtr_m_RenderStateBlocks;

		// Token: 0x040014BD RID: 5309
		private static readonly IntPtr NativeFieldInfoPtr_m_FilteringSettings;

		// Token: 0x040014BE RID: 5310
		private static readonly IntPtr NativeFieldInfoPtr_m_RenderStateBlock;

		// Token: 0x040014BF RID: 5311
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_RenderQueueRange_LayerMask_StencilState_Int32_DeferredLights_0;

		// Token: 0x040014C0 RID: 5312
		private static readonly IntPtr NativeMethodInfoPtr_Configure_Public_Virtual_Void_CommandBuffer_RenderTextureDescriptor_0;

		// Token: 0x040014C1 RID: 5313
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0;

		// Token: 0x040014C2 RID: 5314
		private static readonly IntPtr NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0;
	}
}
