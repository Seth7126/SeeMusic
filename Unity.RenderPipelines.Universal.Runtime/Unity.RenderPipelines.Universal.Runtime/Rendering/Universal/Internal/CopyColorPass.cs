using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.Rendering.Universal.Internal
{
	// Token: 0x020001B9 RID: 441
	public class CopyColorPass : ScriptableRenderPass
	{
		// Token: 0x17000A6D RID: 2669
		// (get) Token: 0x06001CCE RID: 7374 RVA: 0x0007C88C File Offset: 0x0007AA8C
		// (set) Token: 0x06001CCF RID: 7375 RVA: 0x0007C8DC File Offset: 0x0007AADC
		public unsafe RenderTargetIdentifier source
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CopyColorPass.NativeMethodInfoPtr_get_source_Private_get_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CopyColorPass.NativeMethodInfoPtr_set_source_Private_set_Void_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A6E RID: 2670
		// (get) Token: 0x06001CD0 RID: 7376 RVA: 0x0007C930 File Offset: 0x0007AB30
		// (set) Token: 0x06001CD1 RID: 7377 RVA: 0x0007C980 File Offset: 0x0007AB80
		public unsafe RenderTargetHandle destination
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CopyColorPass.NativeMethodInfoPtr_get_destination_Private_get_RenderTargetHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CopyColorPass.NativeMethodInfoPtr_set_destination_Private_set_Void_RenderTargetHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001CD2 RID: 7378 RVA: 0x0007C9D4 File Offset: 0x0007ABD4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 744460, RefRangeEnd = 744461, XrefRangeStart = 744447, XrefRangeEnd = 744460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CopyColorPass(RenderPassEvent evt, Material samplingMaterial, Material copyColorMaterial = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CopyColorPass>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref evt;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(samplingMaterial);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(copyColorMaterial);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CopyColorPass.NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_Material_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CD3 RID: 7379 RVA: 0x0007CA64 File Offset: 0x0007AC64
		[CallerCount(0)]
		public unsafe void Setup(RenderTargetIdentifier source, RenderTargetHandle destination, Downsampling downsampling)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref source;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destination;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref downsampling;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CopyColorPass.NativeMethodInfoPtr_Setup_Public_Void_RenderTargetIdentifier_RenderTargetHandle_Downsampling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CD4 RID: 7380 RVA: 0x0007CAE0 File Offset: 0x0007ACE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 744461, XrefRangeEnd = 744467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CopyColorPass.NativeMethodInfoPtr_OnCameraSetup_Public_Virtual_Void_CommandBuffer_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CD5 RID: 7381 RVA: 0x0007CB60 File Offset: 0x0007AD60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 744467, XrefRangeEnd = 744526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CopyColorPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CD6 RID: 7382 RVA: 0x0007CBD8 File Offset: 0x0007ADD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 744526, XrefRangeEnd = 744535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnCameraCleanup(CommandBuffer cmd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CopyColorPass.NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001CD7 RID: 7383 RVA: 0x0007CC3C File Offset: 0x0007AE3C
		// Note: this type is marked as 'beforefieldinit'.
		static CopyColorPass()
		{
			Il2CppClassPointerStore<CopyColorPass>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.Internal", "CopyColorPass");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CopyColorPass>.NativeClassPtr);
			CopyColorPass.NativeFieldInfoPtr_m_SampleOffsetShaderHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CopyColorPass>.NativeClassPtr, "m_SampleOffsetShaderHandle");
			CopyColorPass.NativeFieldInfoPtr_m_SamplingMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CopyColorPass>.NativeClassPtr, "m_SamplingMaterial");
			CopyColorPass.NativeFieldInfoPtr_m_DownsamplingMethod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CopyColorPass>.NativeClassPtr, "m_DownsamplingMethod");
			CopyColorPass.NativeFieldInfoPtr_m_CopyColorMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CopyColorPass>.NativeClassPtr, "m_CopyColorMaterial");
			CopyColorPass.NativeFieldInfoPtr_field_Private_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CopyColorPass>.NativeClassPtr, "<source>k__BackingField");
			CopyColorPass.NativeFieldInfoPtr_field_Private_RenderTargetHandle_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CopyColorPass>.NativeClassPtr, "<destination>k__BackingField");
			CopyColorPass.NativeMethodInfoPtr_get_source_Private_get_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CopyColorPass>.NativeClassPtr, 100665767);
			CopyColorPass.NativeMethodInfoPtr_set_source_Private_set_Void_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CopyColorPass>.NativeClassPtr, 100665768);
			CopyColorPass.NativeMethodInfoPtr_get_destination_Private_get_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CopyColorPass>.NativeClassPtr, 100665769);
			CopyColorPass.NativeMethodInfoPtr_set_destination_Private_set_Void_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CopyColorPass>.NativeClassPtr, 100665770);
			CopyColorPass.NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_Material_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CopyColorPass>.NativeClassPtr, 100665771);
			CopyColorPass.NativeMethodInfoPtr_Setup_Public_Void_RenderTargetIdentifier_RenderTargetHandle_Downsampling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CopyColorPass>.NativeClassPtr, 100665772);
			CopyColorPass.NativeMethodInfoPtr_OnCameraSetup_Public_Virtual_Void_CommandBuffer_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CopyColorPass>.NativeClassPtr, 100665773);
			CopyColorPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CopyColorPass>.NativeClassPtr, 100665774);
			CopyColorPass.NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CopyColorPass>.NativeClassPtr, 100665775);
		}

		// Token: 0x06001CD8 RID: 7384 RVA: 0x00003854 File Offset: 0x00001A54
		public CopyColorPass(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000A67 RID: 2663
		// (get) Token: 0x06001CD9 RID: 7385 RVA: 0x0007CD98 File Offset: 0x0007AF98
		// (set) Token: 0x06001CDA RID: 7386 RVA: 0x0007CDC0 File Offset: 0x0007AFC0
		public unsafe int m_SampleOffsetShaderHandle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CopyColorPass.NativeFieldInfoPtr_m_SampleOffsetShaderHandle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CopyColorPass.NativeFieldInfoPtr_m_SampleOffsetShaderHandle)) = value;
			}
		}

		// Token: 0x17000A68 RID: 2664
		// (get) Token: 0x06001CDB RID: 7387 RVA: 0x0007CDE4 File Offset: 0x0007AFE4
		// (set) Token: 0x06001CDC RID: 7388 RVA: 0x0007CE18 File Offset: 0x0007B018
		public unsafe Material m_SamplingMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CopyColorPass.NativeFieldInfoPtr_m_SamplingMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CopyColorPass.NativeFieldInfoPtr_m_SamplingMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A69 RID: 2665
		// (get) Token: 0x06001CDD RID: 7389 RVA: 0x0007CE40 File Offset: 0x0007B040
		// (set) Token: 0x06001CDE RID: 7390 RVA: 0x0007CE68 File Offset: 0x0007B068
		public unsafe Downsampling m_DownsamplingMethod
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CopyColorPass.NativeFieldInfoPtr_m_DownsamplingMethod);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CopyColorPass.NativeFieldInfoPtr_m_DownsamplingMethod)) = value;
			}
		}

		// Token: 0x17000A6A RID: 2666
		// (get) Token: 0x06001CDF RID: 7391 RVA: 0x0007CE8C File Offset: 0x0007B08C
		// (set) Token: 0x06001CE0 RID: 7392 RVA: 0x0007CEC0 File Offset: 0x0007B0C0
		public unsafe Material m_CopyColorMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CopyColorPass.NativeFieldInfoPtr_m_CopyColorMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CopyColorPass.NativeFieldInfoPtr_m_CopyColorMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A6B RID: 2667
		// (get) Token: 0x06001CE1 RID: 7393 RVA: 0x0007CEE8 File Offset: 0x0007B0E8
		// (set) Token: 0x06001CE2 RID: 7394 RVA: 0x0007CF10 File Offset: 0x0007B110
		public unsafe RenderTargetIdentifier field_Private_RenderTargetIdentifier_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CopyColorPass.NativeFieldInfoPtr_field_Private_RenderTargetIdentifier_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CopyColorPass.NativeFieldInfoPtr_field_Private_RenderTargetIdentifier_0)) = value;
			}
		}

		// Token: 0x17000A6C RID: 2668
		// (get) Token: 0x06001CE3 RID: 7395 RVA: 0x0007CF34 File Offset: 0x0007B134
		// (set) Token: 0x06001CE4 RID: 7396 RVA: 0x0007CF5C File Offset: 0x0007B15C
		public unsafe RenderTargetHandle field_Private_RenderTargetHandle_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CopyColorPass.NativeFieldInfoPtr_field_Private_RenderTargetHandle_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CopyColorPass.NativeFieldInfoPtr_field_Private_RenderTargetHandle_0)) = value;
			}
		}

		// Token: 0x04001447 RID: 5191
		private static readonly IntPtr NativeFieldInfoPtr_m_SampleOffsetShaderHandle;

		// Token: 0x04001448 RID: 5192
		private static readonly IntPtr NativeFieldInfoPtr_m_SamplingMaterial;

		// Token: 0x04001449 RID: 5193
		private static readonly IntPtr NativeFieldInfoPtr_m_DownsamplingMethod;

		// Token: 0x0400144A RID: 5194
		private static readonly IntPtr NativeFieldInfoPtr_m_CopyColorMaterial;

		// Token: 0x0400144B RID: 5195
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_RenderTargetIdentifier_0;

		// Token: 0x0400144C RID: 5196
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_RenderTargetHandle_0;

		// Token: 0x0400144D RID: 5197
		private static readonly IntPtr NativeMethodInfoPtr_get_source_Private_get_RenderTargetIdentifier_0;

		// Token: 0x0400144E RID: 5198
		private static readonly IntPtr NativeMethodInfoPtr_set_source_Private_set_Void_RenderTargetIdentifier_0;

		// Token: 0x0400144F RID: 5199
		private static readonly IntPtr NativeMethodInfoPtr_get_destination_Private_get_RenderTargetHandle_0;

		// Token: 0x04001450 RID: 5200
		private static readonly IntPtr NativeMethodInfoPtr_set_destination_Private_set_Void_RenderTargetHandle_0;

		// Token: 0x04001451 RID: 5201
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_Material_Material_0;

		// Token: 0x04001452 RID: 5202
		private static readonly IntPtr NativeMethodInfoPtr_Setup_Public_Void_RenderTargetIdentifier_RenderTargetHandle_Downsampling_0;

		// Token: 0x04001453 RID: 5203
		private static readonly IntPtr NativeMethodInfoPtr_OnCameraSetup_Public_Virtual_Void_CommandBuffer_byref_RenderingData_0;

		// Token: 0x04001454 RID: 5204
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0;

		// Token: 0x04001455 RID: 5205
		private static readonly IntPtr NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0;
	}
}
