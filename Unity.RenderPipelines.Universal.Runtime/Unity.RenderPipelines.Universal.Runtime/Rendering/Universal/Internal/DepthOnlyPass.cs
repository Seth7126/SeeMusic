using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.Rendering.Universal.Internal
{
	// Token: 0x020001BD RID: 445
	public class DepthOnlyPass : ScriptableRenderPass
	{
		// Token: 0x17000A90 RID: 2704
		// (get) Token: 0x06001D2F RID: 7471 RVA: 0x0007E684 File Offset: 0x0007C884
		// (set) Token: 0x06001D30 RID: 7472 RVA: 0x0007E6D4 File Offset: 0x0007C8D4
		public unsafe RenderTargetHandle depthAttachmentHandle
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DepthOnlyPass.NativeMethodInfoPtr_get_depthAttachmentHandle_Private_get_RenderTargetHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DepthOnlyPass.NativeMethodInfoPtr_set_depthAttachmentHandle_Private_set_Void_RenderTargetHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A91 RID: 2705
		// (get) Token: 0x06001D31 RID: 7473 RVA: 0x0007E728 File Offset: 0x0007C928
		// (set) Token: 0x06001D32 RID: 7474 RVA: 0x0007E778 File Offset: 0x0007C978
		public unsafe RenderTextureDescriptor descriptor
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DepthOnlyPass.NativeMethodInfoPtr_get_descriptor_Internal_get_RenderTextureDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DepthOnlyPass.NativeMethodInfoPtr_set_descriptor_Internal_set_Void_RenderTextureDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A92 RID: 2706
		// (get) Token: 0x06001D33 RID: 7475 RVA: 0x0007E7CC File Offset: 0x0007C9CC
		// (set) Token: 0x06001D34 RID: 7476 RVA: 0x0007E81C File Offset: 0x0007CA1C
		public unsafe bool allocateDepth
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DepthOnlyPass.NativeMethodInfoPtr_get_allocateDepth_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DepthOnlyPass.NativeMethodInfoPtr_set_allocateDepth_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A93 RID: 2707
		// (get) Token: 0x06001D35 RID: 7477 RVA: 0x0007E870 File Offset: 0x0007CA70
		// (set) Token: 0x06001D36 RID: 7478 RVA: 0x0007E8C0 File Offset: 0x0007CAC0
		public unsafe ShaderTagId shaderTagId
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DepthOnlyPass.NativeMethodInfoPtr_get_shaderTagId_Internal_get_ShaderTagId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DepthOnlyPass.NativeMethodInfoPtr_set_shaderTagId_Internal_set_Void_ShaderTagId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001D37 RID: 7479 RVA: 0x0007E914 File Offset: 0x0007CB14
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 744804, RefRangeEnd = 744805, XrefRangeStart = 744787, XrefRangeEnd = 744804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DepthOnlyPass(RenderPassEvent evt, RenderQueueRange renderQueueRange, LayerMask layerMask)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DepthOnlyPass>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref evt;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref renderQueueRange;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerMask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DepthOnlyPass.NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_RenderQueueRange_LayerMask_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D38 RID: 7480 RVA: 0x0007E998 File Offset: 0x0007CB98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 744805, XrefRangeEnd = 744811, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Setup(RenderTextureDescriptor baseDescriptor, RenderTargetHandle depthAttachmentHandle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref baseDescriptor;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthAttachmentHandle;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DepthOnlyPass.NativeMethodInfoPtr_Setup_Public_Void_RenderTextureDescriptor_RenderTargetHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D39 RID: 7481 RVA: 0x0007EA00 File Offset: 0x0007CC00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 744811, XrefRangeEnd = 744823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DepthOnlyPass.NativeMethodInfoPtr_OnCameraSetup_Public_Virtual_Void_CommandBuffer_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D3A RID: 7482 RVA: 0x0007EA80 File Offset: 0x0007CC80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 744823, XrefRangeEnd = 744852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DepthOnlyPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D3B RID: 7483 RVA: 0x0007EAF8 File Offset: 0x0007CCF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 744852, XrefRangeEnd = 744863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnCameraCleanup(CommandBuffer cmd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DepthOnlyPass.NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001D3C RID: 7484 RVA: 0x0007EB5C File Offset: 0x0007CD5C
		// Note: this type is marked as 'beforefieldinit'.
		static DepthOnlyPass()
		{
			Il2CppClassPointerStore<DepthOnlyPass>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.Internal", "DepthOnlyPass");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DepthOnlyPass>.NativeClassPtr);
			DepthOnlyPass.NativeFieldInfoPtr_k_ShaderTagId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DepthOnlyPass>.NativeClassPtr, "k_ShaderTagId");
			DepthOnlyPass.NativeFieldInfoPtr_field_Private_RenderTargetHandle_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DepthOnlyPass>.NativeClassPtr, "<depthAttachmentHandle>k__BackingField");
			DepthOnlyPass.NativeFieldInfoPtr_field_Private_RenderTextureDescriptor_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DepthOnlyPass>.NativeClassPtr, "<descriptor>k__BackingField");
			DepthOnlyPass.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DepthOnlyPass>.NativeClassPtr, "<allocateDepth>k__BackingField");
			DepthOnlyPass.NativeFieldInfoPtr_field_Private_ShaderTagId_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DepthOnlyPass>.NativeClassPtr, "<shaderTagId>k__BackingField");
			DepthOnlyPass.NativeFieldInfoPtr_m_FilteringSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DepthOnlyPass>.NativeClassPtr, "m_FilteringSettings");
			DepthOnlyPass.NativeMethodInfoPtr_get_depthAttachmentHandle_Private_get_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthOnlyPass>.NativeClassPtr, 100665813);
			DepthOnlyPass.NativeMethodInfoPtr_set_depthAttachmentHandle_Private_set_Void_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthOnlyPass>.NativeClassPtr, 100665814);
			DepthOnlyPass.NativeMethodInfoPtr_get_descriptor_Internal_get_RenderTextureDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthOnlyPass>.NativeClassPtr, 100665815);
			DepthOnlyPass.NativeMethodInfoPtr_set_descriptor_Internal_set_Void_RenderTextureDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthOnlyPass>.NativeClassPtr, 100665816);
			DepthOnlyPass.NativeMethodInfoPtr_get_allocateDepth_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthOnlyPass>.NativeClassPtr, 100665817);
			DepthOnlyPass.NativeMethodInfoPtr_set_allocateDepth_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthOnlyPass>.NativeClassPtr, 100665818);
			DepthOnlyPass.NativeMethodInfoPtr_get_shaderTagId_Internal_get_ShaderTagId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthOnlyPass>.NativeClassPtr, 100665819);
			DepthOnlyPass.NativeMethodInfoPtr_set_shaderTagId_Internal_set_Void_ShaderTagId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthOnlyPass>.NativeClassPtr, 100665820);
			DepthOnlyPass.NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_RenderQueueRange_LayerMask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthOnlyPass>.NativeClassPtr, 100665821);
			DepthOnlyPass.NativeMethodInfoPtr_Setup_Public_Void_RenderTextureDescriptor_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthOnlyPass>.NativeClassPtr, 100665822);
			DepthOnlyPass.NativeMethodInfoPtr_OnCameraSetup_Public_Virtual_Void_CommandBuffer_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthOnlyPass>.NativeClassPtr, 100665823);
			DepthOnlyPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthOnlyPass>.NativeClassPtr, 100665824);
			DepthOnlyPass.NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthOnlyPass>.NativeClassPtr, 100665825);
		}

		// Token: 0x06001D3D RID: 7485 RVA: 0x00003854 File Offset: 0x00001A54
		public DepthOnlyPass(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000A8A RID: 2698
		// (get) Token: 0x06001D3E RID: 7486 RVA: 0x0007ED08 File Offset: 0x0007CF08
		// (set) Token: 0x06001D3F RID: 7487 RVA: 0x0007ED26 File Offset: 0x0007CF26
		public unsafe static ShaderTagId k_ShaderTagId
		{
			get
			{
				ShaderTagId shaderTagId;
				IL2CPP.il2cpp_field_static_get_value(DepthOnlyPass.NativeFieldInfoPtr_k_ShaderTagId, (void*)(&shaderTagId));
				return shaderTagId;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DepthOnlyPass.NativeFieldInfoPtr_k_ShaderTagId, (void*)(&value));
			}
		}

		// Token: 0x17000A8B RID: 2699
		// (get) Token: 0x06001D40 RID: 7488 RVA: 0x0007ED38 File Offset: 0x0007CF38
		// (set) Token: 0x06001D41 RID: 7489 RVA: 0x0007ED60 File Offset: 0x0007CF60
		public unsafe RenderTargetHandle field_Private_RenderTargetHandle_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DepthOnlyPass.NativeFieldInfoPtr_field_Private_RenderTargetHandle_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DepthOnlyPass.NativeFieldInfoPtr_field_Private_RenderTargetHandle_0)) = value;
			}
		}

		// Token: 0x17000A8C RID: 2700
		// (get) Token: 0x06001D42 RID: 7490 RVA: 0x0007ED84 File Offset: 0x0007CF84
		// (set) Token: 0x06001D43 RID: 7491 RVA: 0x0007EDAC File Offset: 0x0007CFAC
		public unsafe RenderTextureDescriptor field_Private_RenderTextureDescriptor_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DepthOnlyPass.NativeFieldInfoPtr_field_Private_RenderTextureDescriptor_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DepthOnlyPass.NativeFieldInfoPtr_field_Private_RenderTextureDescriptor_0)) = value;
			}
		}

		// Token: 0x17000A8D RID: 2701
		// (get) Token: 0x06001D44 RID: 7492 RVA: 0x0007EDD0 File Offset: 0x0007CFD0
		// (set) Token: 0x06001D45 RID: 7493 RVA: 0x0007EDF8 File Offset: 0x0007CFF8
		public new unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DepthOnlyPass.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DepthOnlyPass.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000A8E RID: 2702
		// (get) Token: 0x06001D46 RID: 7494 RVA: 0x0007EE1C File Offset: 0x0007D01C
		// (set) Token: 0x06001D47 RID: 7495 RVA: 0x0007EE44 File Offset: 0x0007D044
		public unsafe ShaderTagId field_Private_ShaderTagId_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DepthOnlyPass.NativeFieldInfoPtr_field_Private_ShaderTagId_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DepthOnlyPass.NativeFieldInfoPtr_field_Private_ShaderTagId_0)) = value;
			}
		}

		// Token: 0x17000A8F RID: 2703
		// (get) Token: 0x06001D48 RID: 7496 RVA: 0x0007EE68 File Offset: 0x0007D068
		// (set) Token: 0x06001D49 RID: 7497 RVA: 0x0007EE90 File Offset: 0x0007D090
		public unsafe FilteringSettings m_FilteringSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DepthOnlyPass.NativeFieldInfoPtr_m_FilteringSettings);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DepthOnlyPass.NativeFieldInfoPtr_m_FilteringSettings)) = value;
			}
		}

		// Token: 0x0400148A RID: 5258
		private static readonly IntPtr NativeFieldInfoPtr_k_ShaderTagId;

		// Token: 0x0400148B RID: 5259
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_RenderTargetHandle_0;

		// Token: 0x0400148C RID: 5260
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_RenderTextureDescriptor_0;

		// Token: 0x0400148D RID: 5261
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x0400148E RID: 5262
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ShaderTagId_0;

		// Token: 0x0400148F RID: 5263
		private static readonly IntPtr NativeFieldInfoPtr_m_FilteringSettings;

		// Token: 0x04001490 RID: 5264
		private static readonly IntPtr NativeMethodInfoPtr_get_depthAttachmentHandle_Private_get_RenderTargetHandle_0;

		// Token: 0x04001491 RID: 5265
		private static readonly IntPtr NativeMethodInfoPtr_set_depthAttachmentHandle_Private_set_Void_RenderTargetHandle_0;

		// Token: 0x04001492 RID: 5266
		private static readonly IntPtr NativeMethodInfoPtr_get_descriptor_Internal_get_RenderTextureDescriptor_0;

		// Token: 0x04001493 RID: 5267
		private static readonly IntPtr NativeMethodInfoPtr_set_descriptor_Internal_set_Void_RenderTextureDescriptor_0;

		// Token: 0x04001494 RID: 5268
		private static readonly IntPtr NativeMethodInfoPtr_get_allocateDepth_Internal_get_Boolean_0;

		// Token: 0x04001495 RID: 5269
		private static readonly IntPtr NativeMethodInfoPtr_set_allocateDepth_Internal_set_Void_Boolean_0;

		// Token: 0x04001496 RID: 5270
		private static readonly IntPtr NativeMethodInfoPtr_get_shaderTagId_Internal_get_ShaderTagId_0;

		// Token: 0x04001497 RID: 5271
		private static readonly IntPtr NativeMethodInfoPtr_set_shaderTagId_Internal_set_Void_ShaderTagId_0;

		// Token: 0x04001498 RID: 5272
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_RenderQueueRange_LayerMask_0;

		// Token: 0x04001499 RID: 5273
		private static readonly IntPtr NativeMethodInfoPtr_Setup_Public_Void_RenderTextureDescriptor_RenderTargetHandle_0;

		// Token: 0x0400149A RID: 5274
		private static readonly IntPtr NativeMethodInfoPtr_OnCameraSetup_Public_Virtual_Void_CommandBuffer_byref_RenderingData_0;

		// Token: 0x0400149B RID: 5275
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0;

		// Token: 0x0400149C RID: 5276
		private static readonly IntPtr NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0;
	}
}
