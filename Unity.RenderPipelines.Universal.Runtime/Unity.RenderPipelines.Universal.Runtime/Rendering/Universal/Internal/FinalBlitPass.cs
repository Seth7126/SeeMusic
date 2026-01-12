using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.Rendering.Universal.Internal
{
	// Token: 0x020001C0 RID: 448
	public class FinalBlitPass : ScriptableRenderPass
	{
		// Token: 0x06001D69 RID: 7529 RVA: 0x0007F7CC File Offset: 0x0007D9CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 745014, RefRangeEnd = 745016, XrefRangeStart = 745005, XrefRangeEnd = 745014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FinalBlitPass(RenderPassEvent evt, Material blitMaterial)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FinalBlitPass>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref evt;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(blitMaterial);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FinalBlitPass.NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D6A RID: 7530 RVA: 0x0007F844 File Offset: 0x0007DA44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 745016, XrefRangeEnd = 745020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Setup(RenderTextureDescriptor baseDescriptor, RenderTargetHandle colorHandle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref baseDescriptor;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorHandle;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FinalBlitPass.NativeMethodInfoPtr_Setup_Public_Void_RenderTextureDescriptor_RenderTargetHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D6B RID: 7531 RVA: 0x0007F8AC File Offset: 0x0007DAAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 745020, XrefRangeEnd = 745112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FinalBlitPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D6C RID: 7532 RVA: 0x0007F924 File Offset: 0x0007DB24
		// Note: this type is marked as 'beforefieldinit'.
		static FinalBlitPass()
		{
			Il2CppClassPointerStore<FinalBlitPass>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.Internal", "FinalBlitPass");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FinalBlitPass>.NativeClassPtr);
			FinalBlitPass.NativeFieldInfoPtr_m_Source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FinalBlitPass>.NativeClassPtr, "m_Source");
			FinalBlitPass.NativeFieldInfoPtr_m_BlitMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FinalBlitPass>.NativeClassPtr, "m_BlitMaterial");
			FinalBlitPass.NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FinalBlitPass>.NativeClassPtr, 100665836);
			FinalBlitPass.NativeMethodInfoPtr_Setup_Public_Void_RenderTextureDescriptor_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FinalBlitPass>.NativeClassPtr, 100665837);
			FinalBlitPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FinalBlitPass>.NativeClassPtr, 100665838);
		}

		// Token: 0x06001D6D RID: 7533 RVA: 0x00003854 File Offset: 0x00001A54
		public FinalBlitPass(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000A9E RID: 2718
		// (get) Token: 0x06001D6E RID: 7534 RVA: 0x0007F9B8 File Offset: 0x0007DBB8
		// (set) Token: 0x06001D6F RID: 7535 RVA: 0x0007F9E0 File Offset: 0x0007DBE0
		public unsafe RenderTargetIdentifier m_Source
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FinalBlitPass.NativeFieldInfoPtr_m_Source);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FinalBlitPass.NativeFieldInfoPtr_m_Source)) = value;
			}
		}

		// Token: 0x17000A9F RID: 2719
		// (get) Token: 0x06001D70 RID: 7536 RVA: 0x0007FA04 File Offset: 0x0007DC04
		// (set) Token: 0x06001D71 RID: 7537 RVA: 0x0007FA38 File Offset: 0x0007DC38
		public unsafe Material m_BlitMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FinalBlitPass.NativeFieldInfoPtr_m_BlitMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FinalBlitPass.NativeFieldInfoPtr_m_BlitMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040014AE RID: 5294
		private static readonly IntPtr NativeFieldInfoPtr_m_Source;

		// Token: 0x040014AF RID: 5295
		private static readonly IntPtr NativeFieldInfoPtr_m_BlitMaterial;

		// Token: 0x040014B0 RID: 5296
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_Material_0;

		// Token: 0x040014B1 RID: 5297
		private static readonly IntPtr NativeMethodInfoPtr_Setup_Public_Void_RenderTextureDescriptor_RenderTargetHandle_0;

		// Token: 0x040014B2 RID: 5298
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0;
	}
}
