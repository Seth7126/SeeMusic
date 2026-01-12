using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.Rendering.Universal.Internal
{
	// Token: 0x020001BA RID: 442
	public class CopyDepthPass : ScriptableRenderPass
	{
		// Token: 0x17000A74 RID: 2676
		// (get) Token: 0x06001CE5 RID: 7397 RVA: 0x0007CF80 File Offset: 0x0007B180
		// (set) Token: 0x06001CE6 RID: 7398 RVA: 0x0007CFD0 File Offset: 0x0007B1D0
		public unsafe RenderTargetHandle source
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CopyDepthPass.NativeMethodInfoPtr_get_source_Private_get_RenderTargetHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CopyDepthPass.NativeMethodInfoPtr_set_source_Private_set_Void_RenderTargetHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A75 RID: 2677
		// (get) Token: 0x06001CE7 RID: 7399 RVA: 0x0007D024 File Offset: 0x0007B224
		// (set) Token: 0x06001CE8 RID: 7400 RVA: 0x0007D074 File Offset: 0x0007B274
		public unsafe RenderTargetHandle destination
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CopyDepthPass.NativeMethodInfoPtr_get_destination_Private_get_RenderTargetHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CopyDepthPass.NativeMethodInfoPtr_set_destination_Private_set_Void_RenderTargetHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A76 RID: 2678
		// (get) Token: 0x06001CE9 RID: 7401 RVA: 0x0007D0C8 File Offset: 0x0007B2C8
		// (set) Token: 0x06001CEA RID: 7402 RVA: 0x0007D118 File Offset: 0x0007B318
		public unsafe bool AllocateRT
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CopyDepthPass.NativeMethodInfoPtr_get_AllocateRT_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CopyDepthPass.NativeMethodInfoPtr_set_AllocateRT_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A77 RID: 2679
		// (get) Token: 0x06001CEB RID: 7403 RVA: 0x0007D16C File Offset: 0x0007B36C
		// (set) Token: 0x06001CEC RID: 7404 RVA: 0x0007D1BC File Offset: 0x0007B3BC
		public unsafe int MssaSamples
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CopyDepthPass.NativeMethodInfoPtr_get_MssaSamples_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CopyDepthPass.NativeMethodInfoPtr_set_MssaSamples_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001CED RID: 7405 RVA: 0x0007D210 File Offset: 0x0007B410
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 744544, RefRangeEnd = 744552, XrefRangeStart = 744535, XrefRangeEnd = 744544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CopyDepthPass(RenderPassEvent evt, Material copyDepthMaterial)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CopyDepthPass>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref evt;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(copyDepthMaterial);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CopyDepthPass.NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CEE RID: 7406 RVA: 0x0007D288 File Offset: 0x0007B488
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 744556, RefRangeEnd = 744557, XrefRangeStart = 744552, XrefRangeEnd = 744556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Setup(RenderTargetHandle source, RenderTargetHandle destination)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref source;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destination;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CopyDepthPass.NativeMethodInfoPtr_Setup_Public_Void_RenderTargetHandle_RenderTargetHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CEF RID: 7407 RVA: 0x0007D2F0 File Offset: 0x0007B4F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 744557, XrefRangeEnd = 744569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CopyDepthPass.NativeMethodInfoPtr_OnCameraSetup_Public_Virtual_Void_CommandBuffer_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CF0 RID: 7408 RVA: 0x0007D370 File Offset: 0x0007B570
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 744569, XrefRangeEnd = 744663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CopyDepthPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CF1 RID: 7409 RVA: 0x0007D3E8 File Offset: 0x0007B5E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 744663, XrefRangeEnd = 744670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnCameraCleanup(CommandBuffer cmd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CopyDepthPass.NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001CF2 RID: 7410 RVA: 0x0007D44C File Offset: 0x0007B64C
		// Note: this type is marked as 'beforefieldinit'.
		static CopyDepthPass()
		{
			Il2CppClassPointerStore<CopyDepthPass>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.Internal", "CopyDepthPass");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CopyDepthPass>.NativeClassPtr);
			CopyDepthPass.NativeFieldInfoPtr_field_Private_RenderTargetHandle_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CopyDepthPass>.NativeClassPtr, "<source>k__BackingField");
			CopyDepthPass.NativeFieldInfoPtr_field_Private_RenderTargetHandle_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CopyDepthPass>.NativeClassPtr, "<destination>k__BackingField");
			CopyDepthPass.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CopyDepthPass>.NativeClassPtr, "<AllocateRT>k__BackingField");
			CopyDepthPass.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CopyDepthPass>.NativeClassPtr, "<MssaSamples>k__BackingField");
			CopyDepthPass.NativeFieldInfoPtr_m_CopyDepthMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CopyDepthPass>.NativeClassPtr, "m_CopyDepthMaterial");
			CopyDepthPass.NativeMethodInfoPtr_get_source_Private_get_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CopyDepthPass>.NativeClassPtr, 100665776);
			CopyDepthPass.NativeMethodInfoPtr_set_source_Private_set_Void_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CopyDepthPass>.NativeClassPtr, 100665777);
			CopyDepthPass.NativeMethodInfoPtr_get_destination_Private_get_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CopyDepthPass>.NativeClassPtr, 100665778);
			CopyDepthPass.NativeMethodInfoPtr_set_destination_Private_set_Void_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CopyDepthPass>.NativeClassPtr, 100665779);
			CopyDepthPass.NativeMethodInfoPtr_get_AllocateRT_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CopyDepthPass>.NativeClassPtr, 100665780);
			CopyDepthPass.NativeMethodInfoPtr_set_AllocateRT_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CopyDepthPass>.NativeClassPtr, 100665781);
			CopyDepthPass.NativeMethodInfoPtr_get_MssaSamples_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CopyDepthPass>.NativeClassPtr, 100665782);
			CopyDepthPass.NativeMethodInfoPtr_set_MssaSamples_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CopyDepthPass>.NativeClassPtr, 100665783);
			CopyDepthPass.NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CopyDepthPass>.NativeClassPtr, 100665784);
			CopyDepthPass.NativeMethodInfoPtr_Setup_Public_Void_RenderTargetHandle_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CopyDepthPass>.NativeClassPtr, 100665785);
			CopyDepthPass.NativeMethodInfoPtr_OnCameraSetup_Public_Virtual_Void_CommandBuffer_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CopyDepthPass>.NativeClassPtr, 100665786);
			CopyDepthPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CopyDepthPass>.NativeClassPtr, 100665787);
			CopyDepthPass.NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CopyDepthPass>.NativeClassPtr, 100665788);
		}

		// Token: 0x06001CF3 RID: 7411 RVA: 0x00003854 File Offset: 0x00001A54
		public CopyDepthPass(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000A6F RID: 2671
		// (get) Token: 0x06001CF4 RID: 7412 RVA: 0x0007D5E4 File Offset: 0x0007B7E4
		// (set) Token: 0x06001CF5 RID: 7413 RVA: 0x0007D60C File Offset: 0x0007B80C
		public unsafe RenderTargetHandle field_Private_RenderTargetHandle_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CopyDepthPass.NativeFieldInfoPtr_field_Private_RenderTargetHandle_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CopyDepthPass.NativeFieldInfoPtr_field_Private_RenderTargetHandle_0)) = value;
			}
		}

		// Token: 0x17000A70 RID: 2672
		// (get) Token: 0x06001CF6 RID: 7414 RVA: 0x0007D630 File Offset: 0x0007B830
		// (set) Token: 0x06001CF7 RID: 7415 RVA: 0x0007D658 File Offset: 0x0007B858
		public unsafe RenderTargetHandle field_Private_RenderTargetHandle_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CopyDepthPass.NativeFieldInfoPtr_field_Private_RenderTargetHandle_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CopyDepthPass.NativeFieldInfoPtr_field_Private_RenderTargetHandle_1)) = value;
			}
		}

		// Token: 0x17000A71 RID: 2673
		// (get) Token: 0x06001CF8 RID: 7416 RVA: 0x0007D67C File Offset: 0x0007B87C
		// (set) Token: 0x06001CF9 RID: 7417 RVA: 0x0007D6A4 File Offset: 0x0007B8A4
		public new unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CopyDepthPass.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CopyDepthPass.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000A72 RID: 2674
		// (get) Token: 0x06001CFA RID: 7418 RVA: 0x0007D6C8 File Offset: 0x0007B8C8
		// (set) Token: 0x06001CFB RID: 7419 RVA: 0x0007D6F0 File Offset: 0x0007B8F0
		public new unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CopyDepthPass.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CopyDepthPass.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000A73 RID: 2675
		// (get) Token: 0x06001CFC RID: 7420 RVA: 0x0007D714 File Offset: 0x0007B914
		// (set) Token: 0x06001CFD RID: 7421 RVA: 0x0007D748 File Offset: 0x0007B948
		public unsafe Material m_CopyDepthMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CopyDepthPass.NativeFieldInfoPtr_m_CopyDepthMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CopyDepthPass.NativeFieldInfoPtr_m_CopyDepthMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001456 RID: 5206
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_RenderTargetHandle_0;

		// Token: 0x04001457 RID: 5207
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_RenderTargetHandle_1;

		// Token: 0x04001458 RID: 5208
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04001459 RID: 5209
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x0400145A RID: 5210
		private static readonly IntPtr NativeFieldInfoPtr_m_CopyDepthMaterial;

		// Token: 0x0400145B RID: 5211
		private static readonly IntPtr NativeMethodInfoPtr_get_source_Private_get_RenderTargetHandle_0;

		// Token: 0x0400145C RID: 5212
		private static readonly IntPtr NativeMethodInfoPtr_set_source_Private_set_Void_RenderTargetHandle_0;

		// Token: 0x0400145D RID: 5213
		private static readonly IntPtr NativeMethodInfoPtr_get_destination_Private_get_RenderTargetHandle_0;

		// Token: 0x0400145E RID: 5214
		private static readonly IntPtr NativeMethodInfoPtr_set_destination_Private_set_Void_RenderTargetHandle_0;

		// Token: 0x0400145F RID: 5215
		private static readonly IntPtr NativeMethodInfoPtr_get_AllocateRT_Internal_get_Boolean_0;

		// Token: 0x04001460 RID: 5216
		private static readonly IntPtr NativeMethodInfoPtr_set_AllocateRT_Internal_set_Void_Boolean_0;

		// Token: 0x04001461 RID: 5217
		private static readonly IntPtr NativeMethodInfoPtr_get_MssaSamples_Internal_get_Int32_0;

		// Token: 0x04001462 RID: 5218
		private static readonly IntPtr NativeMethodInfoPtr_set_MssaSamples_Internal_set_Void_Int32_0;

		// Token: 0x04001463 RID: 5219
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_Material_0;

		// Token: 0x04001464 RID: 5220
		private static readonly IntPtr NativeMethodInfoPtr_Setup_Public_Void_RenderTargetHandle_RenderTargetHandle_0;

		// Token: 0x04001465 RID: 5221
		private static readonly IntPtr NativeMethodInfoPtr_OnCameraSetup_Public_Virtual_Void_CommandBuffer_byref_RenderingData_0;

		// Token: 0x04001466 RID: 5222
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0;

		// Token: 0x04001467 RID: 5223
		private static readonly IntPtr NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0;
	}
}
