using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering.Universal.Internal
{
	// Token: 0x020001BE RID: 446
	public class DrawObjectsPass : ScriptableRenderPass
	{
		// Token: 0x06001D4A RID: 7498 RVA: 0x0007EEB4 File Offset: 0x0007D0B4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 744901, RefRangeEnd = 744904, XrefRangeStart = 744867, XrefRangeEnd = 744901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DrawObjectsPass(string profilerTag, Il2CppStructArray<ShaderTagId> shaderTagIds, bool opaque, RenderPassEvent evt, RenderQueueRange renderQueueRange, LayerMask layerMask, StencilState stencilState, int stencilReference)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DrawObjectsPass>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(profilerTag);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(shaderTagIds);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref opaque;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref evt;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref renderQueueRange;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerMask;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stencilState;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stencilReference;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DrawObjectsPass.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppStructArray_1_ShaderTagId_Boolean_RenderPassEvent_RenderQueueRange_LayerMask_StencilState_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D4B RID: 7499 RVA: 0x0007EFA0 File Offset: 0x0007D1A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 744904, XrefRangeEnd = 744917, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DrawObjectsPass(string profilerTag, bool opaque, RenderPassEvent evt, RenderQueueRange renderQueueRange, LayerMask layerMask, StencilState stencilState, int stencilReference)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DrawObjectsPass>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(profilerTag);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref opaque;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref evt;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref renderQueueRange;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerMask;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stencilState;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stencilReference;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DrawObjectsPass.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_RenderPassEvent_RenderQueueRange_LayerMask_StencilState_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D4C RID: 7500 RVA: 0x0007F074 File Offset: 0x0007D274
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 744938, RefRangeEnd = 744940, XrefRangeStart = 744917, XrefRangeEnd = 744938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DrawObjectsPass(URPProfileId profileId, bool opaque, RenderPassEvent evt, RenderQueueRange renderQueueRange, LayerMask layerMask, StencilState stencilState, int stencilReference)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DrawObjectsPass>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref profileId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref opaque;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref evt;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref renderQueueRange;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerMask;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stencilState;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stencilReference;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DrawObjectsPass.NativeMethodInfoPtr__ctor_Internal_Void_URPProfileId_Boolean_RenderPassEvent_RenderQueueRange_LayerMask_StencilState_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D4D RID: 7501 RVA: 0x0007F144 File Offset: 0x0007D344
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 744940, XrefRangeEnd = 744948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DrawObjectsPass.NativeMethodInfoPtr_OnCameraSetup_Public_Virtual_Void_CommandBuffer_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D4E RID: 7502 RVA: 0x0007F1C4 File Offset: 0x0007D3C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 744948, XrefRangeEnd = 745005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DrawObjectsPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D4F RID: 7503 RVA: 0x0007F23C File Offset: 0x0007D43C
		// Note: this type is marked as 'beforefieldinit'.
		static DrawObjectsPass()
		{
			Il2CppClassPointerStore<DrawObjectsPass>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.Internal", "DrawObjectsPass");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DrawObjectsPass>.NativeClassPtr);
			DrawObjectsPass.NativeFieldInfoPtr_m_FilteringSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DrawObjectsPass>.NativeClassPtr, "m_FilteringSettings");
			DrawObjectsPass.NativeFieldInfoPtr_m_RenderStateBlock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DrawObjectsPass>.NativeClassPtr, "m_RenderStateBlock");
			DrawObjectsPass.NativeFieldInfoPtr_m_ShaderTagIdList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DrawObjectsPass>.NativeClassPtr, "m_ShaderTagIdList");
			DrawObjectsPass.NativeFieldInfoPtr_m_ProfilerTag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DrawObjectsPass>.NativeClassPtr, "m_ProfilerTag");
			DrawObjectsPass.NativeFieldInfoPtr_m_ProfilingSampler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DrawObjectsPass>.NativeClassPtr, "m_ProfilingSampler");
			DrawObjectsPass.NativeFieldInfoPtr_m_IsOpaque = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DrawObjectsPass>.NativeClassPtr, "m_IsOpaque");
			DrawObjectsPass.NativeFieldInfoPtr_m_UseDepthPriming = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DrawObjectsPass>.NativeClassPtr, "m_UseDepthPriming");
			DrawObjectsPass.NativeFieldInfoPtr_s_DrawObjectPassDataPropID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DrawObjectsPass>.NativeClassPtr, "s_DrawObjectPassDataPropID");
			DrawObjectsPass.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppStructArray_1_ShaderTagId_Boolean_RenderPassEvent_RenderQueueRange_LayerMask_StencilState_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DrawObjectsPass>.NativeClassPtr, 100665827);
			DrawObjectsPass.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_RenderPassEvent_RenderQueueRange_LayerMask_StencilState_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DrawObjectsPass>.NativeClassPtr, 100665828);
			DrawObjectsPass.NativeMethodInfoPtr__ctor_Internal_Void_URPProfileId_Boolean_RenderPassEvent_RenderQueueRange_LayerMask_StencilState_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DrawObjectsPass>.NativeClassPtr, 100665829);
			DrawObjectsPass.NativeMethodInfoPtr_OnCameraSetup_Public_Virtual_Void_CommandBuffer_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DrawObjectsPass>.NativeClassPtr, 100665830);
			DrawObjectsPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DrawObjectsPass>.NativeClassPtr, 100665831);
		}

		// Token: 0x06001D50 RID: 7504 RVA: 0x00003854 File Offset: 0x00001A54
		public DrawObjectsPass(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000A94 RID: 2708
		// (get) Token: 0x06001D51 RID: 7505 RVA: 0x0007F370 File Offset: 0x0007D570
		// (set) Token: 0x06001D52 RID: 7506 RVA: 0x0007F398 File Offset: 0x0007D598
		public unsafe FilteringSettings m_FilteringSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DrawObjectsPass.NativeFieldInfoPtr_m_FilteringSettings);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DrawObjectsPass.NativeFieldInfoPtr_m_FilteringSettings)) = value;
			}
		}

		// Token: 0x17000A95 RID: 2709
		// (get) Token: 0x06001D53 RID: 7507 RVA: 0x0007F3BC File Offset: 0x0007D5BC
		// (set) Token: 0x06001D54 RID: 7508 RVA: 0x0007F3E4 File Offset: 0x0007D5E4
		public unsafe RenderStateBlock m_RenderStateBlock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DrawObjectsPass.NativeFieldInfoPtr_m_RenderStateBlock);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DrawObjectsPass.NativeFieldInfoPtr_m_RenderStateBlock)) = value;
			}
		}

		// Token: 0x17000A96 RID: 2710
		// (get) Token: 0x06001D55 RID: 7509 RVA: 0x0007F408 File Offset: 0x0007D608
		// (set) Token: 0x06001D56 RID: 7510 RVA: 0x0007F43C File Offset: 0x0007D63C
		public unsafe List<ShaderTagId> m_ShaderTagIdList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DrawObjectsPass.NativeFieldInfoPtr_m_ShaderTagIdList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ShaderTagId>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DrawObjectsPass.NativeFieldInfoPtr_m_ShaderTagIdList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A97 RID: 2711
		// (get) Token: 0x06001D57 RID: 7511 RVA: 0x0007F464 File Offset: 0x0007D664
		// (set) Token: 0x06001D58 RID: 7512 RVA: 0x0007F48D File Offset: 0x0007D68D
		public unsafe string m_ProfilerTag
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DrawObjectsPass.NativeFieldInfoPtr_m_ProfilerTag);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DrawObjectsPass.NativeFieldInfoPtr_m_ProfilerTag), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000A98 RID: 2712
		// (get) Token: 0x06001D59 RID: 7513 RVA: 0x0007F4B4 File Offset: 0x0007D6B4
		// (set) Token: 0x06001D5A RID: 7514 RVA: 0x0007F4E8 File Offset: 0x0007D6E8
		public unsafe ProfilingSampler m_ProfilingSampler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DrawObjectsPass.NativeFieldInfoPtr_m_ProfilingSampler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DrawObjectsPass.NativeFieldInfoPtr_m_ProfilingSampler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A99 RID: 2713
		// (get) Token: 0x06001D5B RID: 7515 RVA: 0x0007F510 File Offset: 0x0007D710
		// (set) Token: 0x06001D5C RID: 7516 RVA: 0x0007F538 File Offset: 0x0007D738
		public unsafe bool m_IsOpaque
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DrawObjectsPass.NativeFieldInfoPtr_m_IsOpaque);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DrawObjectsPass.NativeFieldInfoPtr_m_IsOpaque)) = value;
			}
		}

		// Token: 0x17000A9A RID: 2714
		// (get) Token: 0x06001D5D RID: 7517 RVA: 0x0007F55C File Offset: 0x0007D75C
		// (set) Token: 0x06001D5E RID: 7518 RVA: 0x0007F584 File Offset: 0x0007D784
		public unsafe bool m_UseDepthPriming
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DrawObjectsPass.NativeFieldInfoPtr_m_UseDepthPriming);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DrawObjectsPass.NativeFieldInfoPtr_m_UseDepthPriming)) = value;
			}
		}

		// Token: 0x17000A9B RID: 2715
		// (get) Token: 0x06001D5F RID: 7519 RVA: 0x0007F5A8 File Offset: 0x0007D7A8
		// (set) Token: 0x06001D60 RID: 7520 RVA: 0x0007F5C6 File Offset: 0x0007D7C6
		public unsafe static int s_DrawObjectPassDataPropID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DrawObjectsPass.NativeFieldInfoPtr_s_DrawObjectPassDataPropID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DrawObjectsPass.NativeFieldInfoPtr_s_DrawObjectPassDataPropID, (void*)(&value));
			}
		}

		// Token: 0x0400149D RID: 5277
		private static readonly IntPtr NativeFieldInfoPtr_m_FilteringSettings;

		// Token: 0x0400149E RID: 5278
		private static readonly IntPtr NativeFieldInfoPtr_m_RenderStateBlock;

		// Token: 0x0400149F RID: 5279
		private static readonly IntPtr NativeFieldInfoPtr_m_ShaderTagIdList;

		// Token: 0x040014A0 RID: 5280
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilerTag;

		// Token: 0x040014A1 RID: 5281
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilingSampler;

		// Token: 0x040014A2 RID: 5282
		private static readonly IntPtr NativeFieldInfoPtr_m_IsOpaque;

		// Token: 0x040014A3 RID: 5283
		private static readonly IntPtr NativeFieldInfoPtr_m_UseDepthPriming;

		// Token: 0x040014A4 RID: 5284
		private static readonly IntPtr NativeFieldInfoPtr_s_DrawObjectPassDataPropID;

		// Token: 0x040014A5 RID: 5285
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppStructArray_1_ShaderTagId_Boolean_RenderPassEvent_RenderQueueRange_LayerMask_StencilState_Int32_0;

		// Token: 0x040014A6 RID: 5286
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_RenderPassEvent_RenderQueueRange_LayerMask_StencilState_Int32_0;

		// Token: 0x040014A7 RID: 5287
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_URPProfileId_Boolean_RenderPassEvent_RenderQueueRange_LayerMask_StencilState_Int32_0;

		// Token: 0x040014A8 RID: 5288
		private static readonly IntPtr NativeMethodInfoPtr_OnCameraSetup_Public_Virtual_Void_CommandBuffer_byref_RenderingData_0;

		// Token: 0x040014A9 RID: 5289
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0;

		// Token: 0x020001BF RID: 447
		[ObfuscatedName("UnityEngine.Rendering.Universal.Internal.DrawObjectsPass/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObDrUnique : Object
		{
			// Token: 0x06001D61 RID: 7521 RVA: 0x0007F5D8 File Offset: 0x0007D7D8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObDrUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DrawObjectsPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DrawObjectsPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001D62 RID: 7522 RVA: 0x0007F624 File Offset: 0x0007D824
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 744863, XrefRangeEnd = 744867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Execute_b__12_0(ScriptableRenderContext ctx, ref RenderingData data, ref DrawingSettings ds, ref FilteringSettings fs, ref RenderStateBlock rsb)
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DrawObjectsPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique.NativeMethodInfoPtr__Execute_b__12_0_Internal_Void_ScriptableRenderContext_byref_RenderingData_byref_DrawingSettings_byref_FilteringSettings_byref_RenderStateBlock_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001D63 RID: 7523 RVA: 0x0007F6D0 File Offset: 0x0007D8D0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObDrUnique()
			{
				Il2CppClassPointerStore<DrawObjectsPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DrawObjectsPass>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DrawObjectsPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique>.NativeClassPtr);
				DrawObjectsPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DrawObjectsPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique>.NativeClassPtr, "<>9");
				DrawObjectsPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique.NativeFieldInfoPtr___9__12_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DrawObjectsPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique>.NativeClassPtr, "<>9__12_0");
				DrawObjectsPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DrawObjectsPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique>.NativeClassPtr, 100665834);
				DrawObjectsPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique.NativeMethodInfoPtr__Execute_b__12_0_Internal_Void_ScriptableRenderContext_byref_RenderingData_byref_DrawingSettings_byref_FilteringSettings_byref_RenderStateBlock_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DrawObjectsPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique>.NativeClassPtr, 100665835);
			}

			// Token: 0x06001D64 RID: 7524 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public ObjectCompilerGeneratedNPrivateSealedObDrUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000A9C RID: 2716
			// (get) Token: 0x06001D65 RID: 7525 RVA: 0x0007F74C File Offset: 0x0007D94C
			// (set) Token: 0x06001D66 RID: 7526 RVA: 0x0007F777 File Offset: 0x0007D977
			public unsafe static DrawObjectsPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DrawObjectsPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DrawObjectsPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DrawObjectsPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A9D RID: 2717
			// (get) Token: 0x06001D67 RID: 7527 RVA: 0x0007F78C File Offset: 0x0007D98C
			// (set) Token: 0x06001D68 RID: 7528 RVA: 0x0007F7B7 File Offset: 0x0007D9B7
			public unsafe static DebugHandler.DrawFunction __9__12_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DrawObjectsPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique.NativeFieldInfoPtr___9__12_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugHandler.DrawFunction>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DrawObjectsPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique.NativeFieldInfoPtr___9__12_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040014AA RID: 5290
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040014AB RID: 5291
			private static readonly IntPtr NativeFieldInfoPtr___9__12_0;

			// Token: 0x040014AC RID: 5292
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040014AD RID: 5293
			private static readonly IntPtr NativeMethodInfoPtr__Execute_b__12_0_Internal_Void_ScriptableRenderContext_byref_RenderingData_byref_DrawingSettings_byref_FilteringSettings_byref_RenderStateBlock_0;
		}
	}
}
