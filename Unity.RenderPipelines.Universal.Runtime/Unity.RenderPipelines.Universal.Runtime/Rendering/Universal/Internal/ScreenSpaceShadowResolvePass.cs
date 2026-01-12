using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.Rendering.Universal.Internal
{
	// Token: 0x020001CA RID: 458
	public class ScreenSpaceShadowResolvePass : ScriptableRenderPass
	{
		// Token: 0x06001F12 RID: 7954 RVA: 0x0008596C File Offset: 0x00083B6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 746949, XrefRangeEnd = 746964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScreenSpaceShadowResolvePass(RenderPassEvent evt, Material screenspaceShadowsMaterial)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScreenSpaceShadowResolvePass>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref evt;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(screenspaceShadowsMaterial);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScreenSpaceShadowResolvePass.NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F13 RID: 7955 RVA: 0x000859E4 File Offset: 0x00083BE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 746964, XrefRangeEnd = 746970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Setup(RenderTextureDescriptor baseDescriptor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref baseDescriptor;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScreenSpaceShadowResolvePass.NativeMethodInfoPtr_Setup_Public_Void_RenderTextureDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001F14 RID: 7956 RVA: 0x00085A38 File Offset: 0x00083C38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 746970, XrefRangeEnd = 746977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScreenSpaceShadowResolvePass.NativeMethodInfoPtr_Configure_Public_Virtual_Void_CommandBuffer_RenderTextureDescriptor_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F15 RID: 7957 RVA: 0x00085AB0 File Offset: 0x00083CB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 746977, XrefRangeEnd = 747025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScreenSpaceShadowResolvePass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F16 RID: 7958 RVA: 0x00085B28 File Offset: 0x00083D28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 747025, XrefRangeEnd = 747036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnCameraCleanup(CommandBuffer cmd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScreenSpaceShadowResolvePass.NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001F17 RID: 7959 RVA: 0x00085B8C File Offset: 0x00083D8C
		// Note: this type is marked as 'beforefieldinit'.
		static ScreenSpaceShadowResolvePass()
		{
			Il2CppClassPointerStore<ScreenSpaceShadowResolvePass>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.Internal", "ScreenSpaceShadowResolvePass");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScreenSpaceShadowResolvePass>.NativeClassPtr);
			ScreenSpaceShadowResolvePass.NativeFieldInfoPtr_m_ScreenSpaceShadowsMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceShadowResolvePass>.NativeClassPtr, "m_ScreenSpaceShadowsMaterial");
			ScreenSpaceShadowResolvePass.NativeFieldInfoPtr_m_ScreenSpaceShadowmap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceShadowResolvePass>.NativeClassPtr, "m_ScreenSpaceShadowmap");
			ScreenSpaceShadowResolvePass.NativeFieldInfoPtr_m_RenderTextureDescriptor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceShadowResolvePass>.NativeClassPtr, "m_RenderTextureDescriptor");
			ScreenSpaceShadowResolvePass.NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenSpaceShadowResolvePass>.NativeClassPtr, 100665913);
			ScreenSpaceShadowResolvePass.NativeMethodInfoPtr_Setup_Public_Void_RenderTextureDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenSpaceShadowResolvePass>.NativeClassPtr, 100665914);
			ScreenSpaceShadowResolvePass.NativeMethodInfoPtr_Configure_Public_Virtual_Void_CommandBuffer_RenderTextureDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenSpaceShadowResolvePass>.NativeClassPtr, 100665915);
			ScreenSpaceShadowResolvePass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenSpaceShadowResolvePass>.NativeClassPtr, 100665916);
			ScreenSpaceShadowResolvePass.NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenSpaceShadowResolvePass>.NativeClassPtr, 100665917);
		}

		// Token: 0x06001F18 RID: 7960 RVA: 0x00003854 File Offset: 0x00001A54
		public ScreenSpaceShadowResolvePass(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B44 RID: 2884
		// (get) Token: 0x06001F19 RID: 7961 RVA: 0x00085C5C File Offset: 0x00083E5C
		// (set) Token: 0x06001F1A RID: 7962 RVA: 0x00085C90 File Offset: 0x00083E90
		public unsafe Material m_ScreenSpaceShadowsMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceShadowResolvePass.NativeFieldInfoPtr_m_ScreenSpaceShadowsMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceShadowResolvePass.NativeFieldInfoPtr_m_ScreenSpaceShadowsMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B45 RID: 2885
		// (get) Token: 0x06001F1B RID: 7963 RVA: 0x00085CB8 File Offset: 0x00083EB8
		// (set) Token: 0x06001F1C RID: 7964 RVA: 0x00085CE0 File Offset: 0x00083EE0
		public unsafe RenderTargetHandle m_ScreenSpaceShadowmap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceShadowResolvePass.NativeFieldInfoPtr_m_ScreenSpaceShadowmap);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceShadowResolvePass.NativeFieldInfoPtr_m_ScreenSpaceShadowmap)) = value;
			}
		}

		// Token: 0x17000B46 RID: 2886
		// (get) Token: 0x06001F1D RID: 7965 RVA: 0x00085D04 File Offset: 0x00083F04
		// (set) Token: 0x06001F1E RID: 7966 RVA: 0x00085D2C File Offset: 0x00083F2C
		public unsafe RenderTextureDescriptor m_RenderTextureDescriptor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceShadowResolvePass.NativeFieldInfoPtr_m_RenderTextureDescriptor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceShadowResolvePass.NativeFieldInfoPtr_m_RenderTextureDescriptor)) = value;
			}
		}

		// Token: 0x0400159C RID: 5532
		private static readonly IntPtr NativeFieldInfoPtr_m_ScreenSpaceShadowsMaterial;

		// Token: 0x0400159D RID: 5533
		private static readonly IntPtr NativeFieldInfoPtr_m_ScreenSpaceShadowmap;

		// Token: 0x0400159E RID: 5534
		private static readonly IntPtr NativeFieldInfoPtr_m_RenderTextureDescriptor;

		// Token: 0x0400159F RID: 5535
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_Material_0;

		// Token: 0x040015A0 RID: 5536
		private static readonly IntPtr NativeMethodInfoPtr_Setup_Public_Void_RenderTextureDescriptor_0;

		// Token: 0x040015A1 RID: 5537
		private static readonly IntPtr NativeMethodInfoPtr_Configure_Public_Virtual_Void_CommandBuffer_RenderTextureDescriptor_0;

		// Token: 0x040015A2 RID: 5538
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0;

		// Token: 0x040015A3 RID: 5539
		private static readonly IntPtr NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0;
	}
}
