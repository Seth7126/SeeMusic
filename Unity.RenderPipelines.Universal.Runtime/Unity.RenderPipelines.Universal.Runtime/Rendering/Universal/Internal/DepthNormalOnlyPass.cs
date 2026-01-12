using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering.Universal.Internal
{
	// Token: 0x020001BC RID: 444
	public class DepthNormalOnlyPass : ScriptableRenderPass
	{
		// Token: 0x17000A83 RID: 2691
		// (get) Token: 0x06001D06 RID: 7430 RVA: 0x0007DA2C File Offset: 0x0007BC2C
		// (set) Token: 0x06001D07 RID: 7431 RVA: 0x0007DA7C File Offset: 0x0007BC7C
		public unsafe RenderTextureDescriptor normalDescriptor
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DepthNormalOnlyPass.NativeMethodInfoPtr_get_normalDescriptor_Internal_get_RenderTextureDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DepthNormalOnlyPass.NativeMethodInfoPtr_set_normalDescriptor_Internal_set_Void_RenderTextureDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A84 RID: 2692
		// (get) Token: 0x06001D08 RID: 7432 RVA: 0x0007DAD0 File Offset: 0x0007BCD0
		// (set) Token: 0x06001D09 RID: 7433 RVA: 0x0007DB20 File Offset: 0x0007BD20
		public unsafe RenderTextureDescriptor depthDescriptor
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DepthNormalOnlyPass.NativeMethodInfoPtr_get_depthDescriptor_Internal_get_RenderTextureDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DepthNormalOnlyPass.NativeMethodInfoPtr_set_depthDescriptor_Internal_set_Void_RenderTextureDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A85 RID: 2693
		// (get) Token: 0x06001D0A RID: 7434 RVA: 0x0007DB74 File Offset: 0x0007BD74
		// (set) Token: 0x06001D0B RID: 7435 RVA: 0x0007DBC4 File Offset: 0x0007BDC4
		public unsafe bool allocateDepth
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DepthNormalOnlyPass.NativeMethodInfoPtr_get_allocateDepth_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DepthNormalOnlyPass.NativeMethodInfoPtr_set_allocateDepth_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A86 RID: 2694
		// (get) Token: 0x06001D0C RID: 7436 RVA: 0x0007DC18 File Offset: 0x0007BE18
		// (set) Token: 0x06001D0D RID: 7437 RVA: 0x0007DC68 File Offset: 0x0007BE68
		public unsafe bool allocateNormal
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DepthNormalOnlyPass.NativeMethodInfoPtr_get_allocateNormal_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DepthNormalOnlyPass.NativeMethodInfoPtr_set_allocateNormal_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A87 RID: 2695
		// (get) Token: 0x06001D0E RID: 7438 RVA: 0x0007DCBC File Offset: 0x0007BEBC
		// (set) Token: 0x06001D0F RID: 7439 RVA: 0x0007DD14 File Offset: 0x0007BF14
		public unsafe List<ShaderTagId> shaderTagIds
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DepthNormalOnlyPass.NativeMethodInfoPtr_get_shaderTagIds_Internal_get_List_1_ShaderTagId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<ShaderTagId>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 744689, XrefRangeEnd = 744690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DepthNormalOnlyPass.NativeMethodInfoPtr_set_shaderTagIds_Internal_set_Void_List_1_ShaderTagId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A88 RID: 2696
		// (get) Token: 0x06001D10 RID: 7440 RVA: 0x0007DD70 File Offset: 0x0007BF70
		// (set) Token: 0x06001D11 RID: 7441 RVA: 0x0007DDC0 File Offset: 0x0007BFC0
		public unsafe RenderTargetHandle depthHandle
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DepthNormalOnlyPass.NativeMethodInfoPtr_get_depthHandle_Private_get_RenderTargetHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DepthNormalOnlyPass.NativeMethodInfoPtr_set_depthHandle_Private_set_Void_RenderTargetHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A89 RID: 2697
		// (get) Token: 0x06001D12 RID: 7442 RVA: 0x0007DE14 File Offset: 0x0007C014
		// (set) Token: 0x06001D13 RID: 7443 RVA: 0x0007DE64 File Offset: 0x0007C064
		public unsafe RenderTargetHandle normalHandle
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DepthNormalOnlyPass.NativeMethodInfoPtr_get_normalHandle_Private_get_RenderTargetHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DepthNormalOnlyPass.NativeMethodInfoPtr_set_normalHandle_Private_set_Void_RenderTargetHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001D14 RID: 7444 RVA: 0x0007DEB8 File Offset: 0x0007C0B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 744703, RefRangeEnd = 744704, XrefRangeStart = 744690, XrefRangeEnd = 744703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DepthNormalOnlyPass(RenderPassEvent evt, RenderQueueRange renderQueueRange, LayerMask layerMask)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DepthNormalOnlyPass>.NativeClassPtr))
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DepthNormalOnlyPass.NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_RenderQueueRange_LayerMask_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D15 RID: 7445 RVA: 0x0007DF3C File Offset: 0x0007C13C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 744704, XrefRangeEnd = 744720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Setup(RenderTextureDescriptor baseDescriptor, RenderTargetHandle depthHandle, RenderTargetHandle normalHandle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref baseDescriptor;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthHandle;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref normalHandle;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DepthNormalOnlyPass.NativeMethodInfoPtr_Setup_Public_Void_RenderTextureDescriptor_RenderTargetHandle_RenderTargetHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D16 RID: 7446 RVA: 0x0007DFB8 File Offset: 0x0007C1B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 744720, XrefRangeEnd = 744743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DepthNormalOnlyPass.NativeMethodInfoPtr_OnCameraSetup_Public_Virtual_Void_CommandBuffer_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D17 RID: 7447 RVA: 0x0007E038 File Offset: 0x0007C238
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 744743, XrefRangeEnd = 744772, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DepthNormalOnlyPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D18 RID: 7448 RVA: 0x0007E0B0 File Offset: 0x0007C2B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 744772, XrefRangeEnd = 744787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnCameraCleanup(CommandBuffer cmd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DepthNormalOnlyPass.NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001D19 RID: 7449 RVA: 0x0007E114 File Offset: 0x0007C314
		// Note: this type is marked as 'beforefieldinit'.
		static DepthNormalOnlyPass()
		{
			Il2CppClassPointerStore<DepthNormalOnlyPass>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.Internal", "DepthNormalOnlyPass");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DepthNormalOnlyPass>.NativeClassPtr);
			DepthNormalOnlyPass.NativeFieldInfoPtr_field_Private_RenderTextureDescriptor_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DepthNormalOnlyPass>.NativeClassPtr, "<normalDescriptor>k__BackingField");
			DepthNormalOnlyPass.NativeFieldInfoPtr_field_Private_RenderTextureDescriptor_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DepthNormalOnlyPass>.NativeClassPtr, "<depthDescriptor>k__BackingField");
			DepthNormalOnlyPass.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DepthNormalOnlyPass>.NativeClassPtr, "<allocateDepth>k__BackingField");
			DepthNormalOnlyPass.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DepthNormalOnlyPass>.NativeClassPtr, "<allocateNormal>k__BackingField");
			DepthNormalOnlyPass.NativeFieldInfoPtr_field_Private_List_1_ShaderTagId_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DepthNormalOnlyPass>.NativeClassPtr, "<shaderTagIds>k__BackingField");
			DepthNormalOnlyPass.NativeFieldInfoPtr_field_Private_RenderTargetHandle_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DepthNormalOnlyPass>.NativeClassPtr, "<depthHandle>k__BackingField");
			DepthNormalOnlyPass.NativeFieldInfoPtr_field_Private_RenderTargetHandle_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DepthNormalOnlyPass>.NativeClassPtr, "<normalHandle>k__BackingField");
			DepthNormalOnlyPass.NativeFieldInfoPtr_m_FilteringSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DepthNormalOnlyPass>.NativeClassPtr, "m_FilteringSettings");
			DepthNormalOnlyPass.NativeFieldInfoPtr_m_RendererMSAASamples = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DepthNormalOnlyPass>.NativeClassPtr, "m_RendererMSAASamples");
			DepthNormalOnlyPass.NativeFieldInfoPtr_k_DepthNormals = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DepthNormalOnlyPass>.NativeClassPtr, "k_DepthNormals");
			DepthNormalOnlyPass.NativeMethodInfoPtr_get_normalDescriptor_Internal_get_RenderTextureDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthNormalOnlyPass>.NativeClassPtr, 100665793);
			DepthNormalOnlyPass.NativeMethodInfoPtr_set_normalDescriptor_Internal_set_Void_RenderTextureDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthNormalOnlyPass>.NativeClassPtr, 100665794);
			DepthNormalOnlyPass.NativeMethodInfoPtr_get_depthDescriptor_Internal_get_RenderTextureDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthNormalOnlyPass>.NativeClassPtr, 100665795);
			DepthNormalOnlyPass.NativeMethodInfoPtr_set_depthDescriptor_Internal_set_Void_RenderTextureDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthNormalOnlyPass>.NativeClassPtr, 100665796);
			DepthNormalOnlyPass.NativeMethodInfoPtr_get_allocateDepth_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthNormalOnlyPass>.NativeClassPtr, 100665797);
			DepthNormalOnlyPass.NativeMethodInfoPtr_set_allocateDepth_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthNormalOnlyPass>.NativeClassPtr, 100665798);
			DepthNormalOnlyPass.NativeMethodInfoPtr_get_allocateNormal_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthNormalOnlyPass>.NativeClassPtr, 100665799);
			DepthNormalOnlyPass.NativeMethodInfoPtr_set_allocateNormal_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthNormalOnlyPass>.NativeClassPtr, 100665800);
			DepthNormalOnlyPass.NativeMethodInfoPtr_get_shaderTagIds_Internal_get_List_1_ShaderTagId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthNormalOnlyPass>.NativeClassPtr, 100665801);
			DepthNormalOnlyPass.NativeMethodInfoPtr_set_shaderTagIds_Internal_set_Void_List_1_ShaderTagId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthNormalOnlyPass>.NativeClassPtr, 100665802);
			DepthNormalOnlyPass.NativeMethodInfoPtr_get_depthHandle_Private_get_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthNormalOnlyPass>.NativeClassPtr, 100665803);
			DepthNormalOnlyPass.NativeMethodInfoPtr_set_depthHandle_Private_set_Void_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthNormalOnlyPass>.NativeClassPtr, 100665804);
			DepthNormalOnlyPass.NativeMethodInfoPtr_get_normalHandle_Private_get_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthNormalOnlyPass>.NativeClassPtr, 100665805);
			DepthNormalOnlyPass.NativeMethodInfoPtr_set_normalHandle_Private_set_Void_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthNormalOnlyPass>.NativeClassPtr, 100665806);
			DepthNormalOnlyPass.NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_RenderQueueRange_LayerMask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthNormalOnlyPass>.NativeClassPtr, 100665807);
			DepthNormalOnlyPass.NativeMethodInfoPtr_Setup_Public_Void_RenderTextureDescriptor_RenderTargetHandle_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthNormalOnlyPass>.NativeClassPtr, 100665808);
			DepthNormalOnlyPass.NativeMethodInfoPtr_OnCameraSetup_Public_Virtual_Void_CommandBuffer_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthNormalOnlyPass>.NativeClassPtr, 100665809);
			DepthNormalOnlyPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthNormalOnlyPass>.NativeClassPtr, 100665810);
			DepthNormalOnlyPass.NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DepthNormalOnlyPass>.NativeClassPtr, 100665811);
		}

		// Token: 0x06001D1A RID: 7450 RVA: 0x00003854 File Offset: 0x00001A54
		public DepthNormalOnlyPass(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000A79 RID: 2681
		// (get) Token: 0x06001D1B RID: 7451 RVA: 0x0007E388 File Offset: 0x0007C588
		// (set) Token: 0x06001D1C RID: 7452 RVA: 0x0007E3B0 File Offset: 0x0007C5B0
		public unsafe RenderTextureDescriptor field_Private_RenderTextureDescriptor_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DepthNormalOnlyPass.NativeFieldInfoPtr_field_Private_RenderTextureDescriptor_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DepthNormalOnlyPass.NativeFieldInfoPtr_field_Private_RenderTextureDescriptor_0)) = value;
			}
		}

		// Token: 0x17000A7A RID: 2682
		// (get) Token: 0x06001D1D RID: 7453 RVA: 0x0007E3D4 File Offset: 0x0007C5D4
		// (set) Token: 0x06001D1E RID: 7454 RVA: 0x0007E3FC File Offset: 0x0007C5FC
		public unsafe RenderTextureDescriptor field_Private_RenderTextureDescriptor_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DepthNormalOnlyPass.NativeFieldInfoPtr_field_Private_RenderTextureDescriptor_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DepthNormalOnlyPass.NativeFieldInfoPtr_field_Private_RenderTextureDescriptor_1)) = value;
			}
		}

		// Token: 0x17000A7B RID: 2683
		// (get) Token: 0x06001D1F RID: 7455 RVA: 0x0007E420 File Offset: 0x0007C620
		// (set) Token: 0x06001D20 RID: 7456 RVA: 0x0007E448 File Offset: 0x0007C648
		public new unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DepthNormalOnlyPass.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DepthNormalOnlyPass.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000A7C RID: 2684
		// (get) Token: 0x06001D21 RID: 7457 RVA: 0x0007E46C File Offset: 0x0007C66C
		// (set) Token: 0x06001D22 RID: 7458 RVA: 0x0007E494 File Offset: 0x0007C694
		public new unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DepthNormalOnlyPass.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DepthNormalOnlyPass.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x17000A7D RID: 2685
		// (get) Token: 0x06001D23 RID: 7459 RVA: 0x0007E4B8 File Offset: 0x0007C6B8
		// (set) Token: 0x06001D24 RID: 7460 RVA: 0x0007E4EC File Offset: 0x0007C6EC
		public unsafe List<ShaderTagId> field_Private_List_1_ShaderTagId_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DepthNormalOnlyPass.NativeFieldInfoPtr_field_Private_List_1_ShaderTagId_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ShaderTagId>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DepthNormalOnlyPass.NativeFieldInfoPtr_field_Private_List_1_ShaderTagId_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A7E RID: 2686
		// (get) Token: 0x06001D25 RID: 7461 RVA: 0x0007E514 File Offset: 0x0007C714
		// (set) Token: 0x06001D26 RID: 7462 RVA: 0x0007E53C File Offset: 0x0007C73C
		public unsafe RenderTargetHandle field_Private_RenderTargetHandle_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DepthNormalOnlyPass.NativeFieldInfoPtr_field_Private_RenderTargetHandle_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DepthNormalOnlyPass.NativeFieldInfoPtr_field_Private_RenderTargetHandle_0)) = value;
			}
		}

		// Token: 0x17000A7F RID: 2687
		// (get) Token: 0x06001D27 RID: 7463 RVA: 0x0007E560 File Offset: 0x0007C760
		// (set) Token: 0x06001D28 RID: 7464 RVA: 0x0007E588 File Offset: 0x0007C788
		public unsafe RenderTargetHandle field_Private_RenderTargetHandle_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DepthNormalOnlyPass.NativeFieldInfoPtr_field_Private_RenderTargetHandle_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DepthNormalOnlyPass.NativeFieldInfoPtr_field_Private_RenderTargetHandle_1)) = value;
			}
		}

		// Token: 0x17000A80 RID: 2688
		// (get) Token: 0x06001D29 RID: 7465 RVA: 0x0007E5AC File Offset: 0x0007C7AC
		// (set) Token: 0x06001D2A RID: 7466 RVA: 0x0007E5D4 File Offset: 0x0007C7D4
		public unsafe FilteringSettings m_FilteringSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DepthNormalOnlyPass.NativeFieldInfoPtr_m_FilteringSettings);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DepthNormalOnlyPass.NativeFieldInfoPtr_m_FilteringSettings)) = value;
			}
		}

		// Token: 0x17000A81 RID: 2689
		// (get) Token: 0x06001D2B RID: 7467 RVA: 0x0007E5F8 File Offset: 0x0007C7F8
		// (set) Token: 0x06001D2C RID: 7468 RVA: 0x0007E620 File Offset: 0x0007C820
		public unsafe int m_RendererMSAASamples
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DepthNormalOnlyPass.NativeFieldInfoPtr_m_RendererMSAASamples);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DepthNormalOnlyPass.NativeFieldInfoPtr_m_RendererMSAASamples)) = value;
			}
		}

		// Token: 0x17000A82 RID: 2690
		// (get) Token: 0x06001D2D RID: 7469 RVA: 0x0007E644 File Offset: 0x0007C844
		// (set) Token: 0x06001D2E RID: 7470 RVA: 0x0007E66F File Offset: 0x0007C86F
		public unsafe static List<ShaderTagId> k_DepthNormals
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DepthNormalOnlyPass.NativeFieldInfoPtr_k_DepthNormals, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ShaderTagId>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DepthNormalOnlyPass.NativeFieldInfoPtr_k_DepthNormals, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400146D RID: 5229
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_RenderTextureDescriptor_0;

		// Token: 0x0400146E RID: 5230
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_RenderTextureDescriptor_1;

		// Token: 0x0400146F RID: 5231
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04001470 RID: 5232
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x04001471 RID: 5233
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_List_1_ShaderTagId_0;

		// Token: 0x04001472 RID: 5234
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_RenderTargetHandle_0;

		// Token: 0x04001473 RID: 5235
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_RenderTargetHandle_1;

		// Token: 0x04001474 RID: 5236
		private static readonly IntPtr NativeFieldInfoPtr_m_FilteringSettings;

		// Token: 0x04001475 RID: 5237
		private static readonly IntPtr NativeFieldInfoPtr_m_RendererMSAASamples;

		// Token: 0x04001476 RID: 5238
		private static readonly IntPtr NativeFieldInfoPtr_k_DepthNormals;

		// Token: 0x04001477 RID: 5239
		private static readonly IntPtr NativeMethodInfoPtr_get_normalDescriptor_Internal_get_RenderTextureDescriptor_0;

		// Token: 0x04001478 RID: 5240
		private static readonly IntPtr NativeMethodInfoPtr_set_normalDescriptor_Internal_set_Void_RenderTextureDescriptor_0;

		// Token: 0x04001479 RID: 5241
		private static readonly IntPtr NativeMethodInfoPtr_get_depthDescriptor_Internal_get_RenderTextureDescriptor_0;

		// Token: 0x0400147A RID: 5242
		private static readonly IntPtr NativeMethodInfoPtr_set_depthDescriptor_Internal_set_Void_RenderTextureDescriptor_0;

		// Token: 0x0400147B RID: 5243
		private static readonly IntPtr NativeMethodInfoPtr_get_allocateDepth_Internal_get_Boolean_0;

		// Token: 0x0400147C RID: 5244
		private static readonly IntPtr NativeMethodInfoPtr_set_allocateDepth_Internal_set_Void_Boolean_0;

		// Token: 0x0400147D RID: 5245
		private static readonly IntPtr NativeMethodInfoPtr_get_allocateNormal_Internal_get_Boolean_0;

		// Token: 0x0400147E RID: 5246
		private static readonly IntPtr NativeMethodInfoPtr_set_allocateNormal_Internal_set_Void_Boolean_0;

		// Token: 0x0400147F RID: 5247
		private static readonly IntPtr NativeMethodInfoPtr_get_shaderTagIds_Internal_get_List_1_ShaderTagId_0;

		// Token: 0x04001480 RID: 5248
		private static readonly IntPtr NativeMethodInfoPtr_set_shaderTagIds_Internal_set_Void_List_1_ShaderTagId_0;

		// Token: 0x04001481 RID: 5249
		private static readonly IntPtr NativeMethodInfoPtr_get_depthHandle_Private_get_RenderTargetHandle_0;

		// Token: 0x04001482 RID: 5250
		private static readonly IntPtr NativeMethodInfoPtr_set_depthHandle_Private_set_Void_RenderTargetHandle_0;

		// Token: 0x04001483 RID: 5251
		private static readonly IntPtr NativeMethodInfoPtr_get_normalHandle_Private_get_RenderTargetHandle_0;

		// Token: 0x04001484 RID: 5252
		private static readonly IntPtr NativeMethodInfoPtr_set_normalHandle_Private_set_Void_RenderTargetHandle_0;

		// Token: 0x04001485 RID: 5253
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_RenderQueueRange_LayerMask_0;

		// Token: 0x04001486 RID: 5254
		private static readonly IntPtr NativeMethodInfoPtr_Setup_Public_Void_RenderTextureDescriptor_RenderTargetHandle_RenderTargetHandle_0;

		// Token: 0x04001487 RID: 5255
		private static readonly IntPtr NativeMethodInfoPtr_OnCameraSetup_Public_Virtual_Void_CommandBuffer_byref_RenderingData_0;

		// Token: 0x04001488 RID: 5256
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0;

		// Token: 0x04001489 RID: 5257
		private static readonly IntPtr NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0;
	}
}
