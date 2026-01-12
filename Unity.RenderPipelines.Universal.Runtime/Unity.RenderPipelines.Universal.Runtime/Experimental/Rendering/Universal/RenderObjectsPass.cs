using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace UnityEngine.Experimental.Rendering.Universal
{
	// Token: 0x02000006 RID: 6
	public class RenderObjectsPass : ScriptableRenderPass
	{
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000038 RID: 56 RVA: 0x00003250 File Offset: 0x00001450
		// (set) Token: 0x06000039 RID: 57 RVA: 0x000032A8 File Offset: 0x000014A8
		public unsafe Material overrideMaterial
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderObjectsPass.NativeMethodInfoPtr_get_overrideMaterial_Public_get_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderObjectsPass.NativeMethodInfoPtr_set_overrideMaterial_Public_set_Void_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600003A RID: 58 RVA: 0x00003304 File Offset: 0x00001504
		// (set) Token: 0x0600003B RID: 59 RVA: 0x00003354 File Offset: 0x00001554
		public unsafe int overrideMaterialPassIndex
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderObjectsPass.NativeMethodInfoPtr_get_overrideMaterialPassIndex_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderObjectsPass.NativeMethodInfoPtr_set_overrideMaterialPassIndex_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600003C RID: 60 RVA: 0x000033A8 File Offset: 0x000015A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 720068, XrefRangeEnd = 720072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetDetphState(bool writeEnabled, CompareFunction function = CompareFunction.Less)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref writeEnabled;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref function;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderObjectsPass.NativeMethodInfoPtr_SetDetphState_Public_Void_Boolean_CompareFunction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00003410 File Offset: 0x00001610
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 720072, XrefRangeEnd = 720082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetStencilState(int reference, CompareFunction compareFunction, StencilOp passOp, StencilOp failOp, StencilOp zFailOp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref reference;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref compareFunction;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref passOp;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref failOp;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref zFailOp;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderObjectsPass.NativeMethodInfoPtr_SetStencilState_Public_Void_Int32_CompareFunction_StencilOp_StencilOp_StencilOp_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x000034B0 File Offset: 0x000016B0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 720136, RefRangeEnd = 720138, XrefRangeStart = 720082, XrefRangeEnd = 720136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderObjectsPass(string profilerTag, RenderPassEvent renderPassEvent, Il2CppStringArray shaderTags, RenderQueueType renderQueueType, int layerMask, RenderObjects.CustomCameraSettings cameraSettings)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderObjectsPass>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(profilerTag);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref renderPassEvent;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(shaderTags);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref renderQueueType;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerMask;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cameraSettings);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderObjectsPass.NativeMethodInfoPtr__ctor_Public_Void_String_RenderPassEvent_Il2CppStringArray_RenderQueueType_Int32_CustomCameraSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x0000357C File Offset: 0x0000177C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 720138, XrefRangeEnd = 720147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderObjectsPass(URPProfileId profileId, RenderPassEvent renderPassEvent, Il2CppStringArray shaderTags, RenderQueueType renderQueueType, int layerMask, RenderObjects.CustomCameraSettings cameraSettings)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderObjectsPass>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref profileId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref renderPassEvent;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(shaderTags);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref renderQueueType;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerMask;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cameraSettings);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderObjectsPass.NativeMethodInfoPtr__ctor_Internal_Void_URPProfileId_RenderPassEvent_Il2CppStringArray_RenderQueueType_Int32_CustomCameraSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00003644 File Offset: 0x00001844
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 720147, XrefRangeEnd = 720219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RenderObjectsPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x000036BC File Offset: 0x000018BC
		// Note: this type is marked as 'beforefieldinit'.
		static RenderObjectsPass()
		{
			Il2CppClassPointerStore<RenderObjectsPass>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Experimental.Rendering.Universal", "RenderObjectsPass");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderObjectsPass>.NativeClassPtr);
			RenderObjectsPass.NativeFieldInfoPtr_renderQueueType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderObjectsPass>.NativeClassPtr, "renderQueueType");
			RenderObjectsPass.NativeFieldInfoPtr_m_FilteringSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderObjectsPass>.NativeClassPtr, "m_FilteringSettings");
			RenderObjectsPass.NativeFieldInfoPtr_m_CameraSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderObjectsPass>.NativeClassPtr, "m_CameraSettings");
			RenderObjectsPass.NativeFieldInfoPtr_m_ProfilerTag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderObjectsPass>.NativeClassPtr, "m_ProfilerTag");
			RenderObjectsPass.NativeFieldInfoPtr_m_ProfilingSampler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderObjectsPass>.NativeClassPtr, "m_ProfilingSampler");
			RenderObjectsPass.NativeFieldInfoPtr_field_Private_Material_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderObjectsPass>.NativeClassPtr, "<overrideMaterial>k__BackingField");
			RenderObjectsPass.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderObjectsPass>.NativeClassPtr, "<overrideMaterialPassIndex>k__BackingField");
			RenderObjectsPass.NativeFieldInfoPtr_m_ShaderTagIdList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderObjectsPass>.NativeClassPtr, "m_ShaderTagIdList");
			RenderObjectsPass.NativeFieldInfoPtr_m_RenderStateBlock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderObjectsPass>.NativeClassPtr, "m_RenderStateBlock");
			RenderObjectsPass.NativeMethodInfoPtr_get_overrideMaterial_Public_get_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderObjectsPass>.NativeClassPtr, 100663334);
			RenderObjectsPass.NativeMethodInfoPtr_set_overrideMaterial_Public_set_Void_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderObjectsPass>.NativeClassPtr, 100663335);
			RenderObjectsPass.NativeMethodInfoPtr_get_overrideMaterialPassIndex_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderObjectsPass>.NativeClassPtr, 100663336);
			RenderObjectsPass.NativeMethodInfoPtr_set_overrideMaterialPassIndex_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderObjectsPass>.NativeClassPtr, 100663337);
			RenderObjectsPass.NativeMethodInfoPtr_SetDetphState_Public_Void_Boolean_CompareFunction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderObjectsPass>.NativeClassPtr, 100663338);
			RenderObjectsPass.NativeMethodInfoPtr_SetStencilState_Public_Void_Int32_CompareFunction_StencilOp_StencilOp_StencilOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderObjectsPass>.NativeClassPtr, 100663339);
			RenderObjectsPass.NativeMethodInfoPtr__ctor_Public_Void_String_RenderPassEvent_Il2CppStringArray_RenderQueueType_Int32_CustomCameraSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderObjectsPass>.NativeClassPtr, 100663340);
			RenderObjectsPass.NativeMethodInfoPtr__ctor_Internal_Void_URPProfileId_RenderPassEvent_Il2CppStringArray_RenderQueueType_Int32_CustomCameraSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderObjectsPass>.NativeClassPtr, 100663341);
			RenderObjectsPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderObjectsPass>.NativeClassPtr, 100663342);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00003854 File Offset: 0x00001A54
		public RenderObjectsPass(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000043 RID: 67 RVA: 0x00003860 File Offset: 0x00001A60
		// (set) Token: 0x06000044 RID: 68 RVA: 0x00003888 File Offset: 0x00001A88
		public unsafe RenderQueueType renderQueueType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjectsPass.NativeFieldInfoPtr_renderQueueType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjectsPass.NativeFieldInfoPtr_renderQueueType)) = value;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000045 RID: 69 RVA: 0x000038AC File Offset: 0x00001AAC
		// (set) Token: 0x06000046 RID: 70 RVA: 0x000038D4 File Offset: 0x00001AD4
		public unsafe FilteringSettings m_FilteringSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjectsPass.NativeFieldInfoPtr_m_FilteringSettings);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjectsPass.NativeFieldInfoPtr_m_FilteringSettings)) = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000047 RID: 71 RVA: 0x000038F8 File Offset: 0x00001AF8
		// (set) Token: 0x06000048 RID: 72 RVA: 0x0000392C File Offset: 0x00001B2C
		public unsafe RenderObjects.CustomCameraSettings m_CameraSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjectsPass.NativeFieldInfoPtr_m_CameraSettings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderObjects.CustomCameraSettings>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjectsPass.NativeFieldInfoPtr_m_CameraSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00003954 File Offset: 0x00001B54
		// (set) Token: 0x0600004A RID: 74 RVA: 0x0000397D File Offset: 0x00001B7D
		public unsafe string m_ProfilerTag
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjectsPass.NativeFieldInfoPtr_m_ProfilerTag);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjectsPass.NativeFieldInfoPtr_m_ProfilerTag), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600004B RID: 75 RVA: 0x000039A4 File Offset: 0x00001BA4
		// (set) Token: 0x0600004C RID: 76 RVA: 0x000039D8 File Offset: 0x00001BD8
		public unsafe ProfilingSampler m_ProfilingSampler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjectsPass.NativeFieldInfoPtr_m_ProfilingSampler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjectsPass.NativeFieldInfoPtr_m_ProfilingSampler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00003A00 File Offset: 0x00001C00
		// (set) Token: 0x0600004E RID: 78 RVA: 0x00003A34 File Offset: 0x00001C34
		public unsafe Material field_Private_Material_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjectsPass.NativeFieldInfoPtr_field_Private_Material_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjectsPass.NativeFieldInfoPtr_field_Private_Material_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00003A5C File Offset: 0x00001C5C
		// (set) Token: 0x06000050 RID: 80 RVA: 0x00003A84 File Offset: 0x00001C84
		public new unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjectsPass.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjectsPass.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00003AA8 File Offset: 0x00001CA8
		// (set) Token: 0x06000052 RID: 82 RVA: 0x00003ADC File Offset: 0x00001CDC
		public unsafe List<ShaderTagId> m_ShaderTagIdList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjectsPass.NativeFieldInfoPtr_m_ShaderTagIdList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ShaderTagId>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjectsPass.NativeFieldInfoPtr_m_ShaderTagIdList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00003B04 File Offset: 0x00001D04
		// (set) Token: 0x06000054 RID: 84 RVA: 0x00003B2C File Offset: 0x00001D2C
		public unsafe RenderStateBlock m_RenderStateBlock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjectsPass.NativeFieldInfoPtr_m_RenderStateBlock);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjectsPass.NativeFieldInfoPtr_m_RenderStateBlock)) = value;
			}
		}

		// Token: 0x0400003B RID: 59
		private static readonly IntPtr NativeFieldInfoPtr_renderQueueType;

		// Token: 0x0400003C RID: 60
		private static readonly IntPtr NativeFieldInfoPtr_m_FilteringSettings;

		// Token: 0x0400003D RID: 61
		private static readonly IntPtr NativeFieldInfoPtr_m_CameraSettings;

		// Token: 0x0400003E RID: 62
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilerTag;

		// Token: 0x0400003F RID: 63
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilingSampler;

		// Token: 0x04000040 RID: 64
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Material_0;

		// Token: 0x04000041 RID: 65
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04000042 RID: 66
		private static readonly IntPtr NativeFieldInfoPtr_m_ShaderTagIdList;

		// Token: 0x04000043 RID: 67
		private static readonly IntPtr NativeFieldInfoPtr_m_RenderStateBlock;

		// Token: 0x04000044 RID: 68
		private static readonly IntPtr NativeMethodInfoPtr_get_overrideMaterial_Public_get_Material_0;

		// Token: 0x04000045 RID: 69
		private static readonly IntPtr NativeMethodInfoPtr_set_overrideMaterial_Public_set_Void_Material_0;

		// Token: 0x04000046 RID: 70
		private static readonly IntPtr NativeMethodInfoPtr_get_overrideMaterialPassIndex_Public_get_Int32_0;

		// Token: 0x04000047 RID: 71
		private static readonly IntPtr NativeMethodInfoPtr_set_overrideMaterialPassIndex_Public_set_Void_Int32_0;

		// Token: 0x04000048 RID: 72
		private static readonly IntPtr NativeMethodInfoPtr_SetDetphState_Public_Void_Boolean_CompareFunction_0;

		// Token: 0x04000049 RID: 73
		private static readonly IntPtr NativeMethodInfoPtr_SetStencilState_Public_Void_Int32_CompareFunction_StencilOp_StencilOp_StencilOp_0;

		// Token: 0x0400004A RID: 74
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_RenderPassEvent_Il2CppStringArray_RenderQueueType_Int32_CustomCameraSettings_0;

		// Token: 0x0400004B RID: 75
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_URPProfileId_RenderPassEvent_Il2CppStringArray_RenderQueueType_Int32_CustomCameraSettings_0;

		// Token: 0x0400004C RID: 76
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0;

		// Token: 0x02000007 RID: 7
		[ObfuscatedName("UnityEngine.Experimental.Rendering.Universal.RenderObjectsPass/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObDrUnique : Object
		{
			// Token: 0x06000055 RID: 85 RVA: 0x00003B50 File Offset: 0x00001D50
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObDrUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderObjectsPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderObjectsPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000056 RID: 86 RVA: 0x00003B9C File Offset: 0x00001D9C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 720064, XrefRangeEnd = 720068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Execute_b__19_0(ScriptableRenderContext ctx, ref RenderingData data, ref DrawingSettings ds, ref FilteringSettings fs, ref RenderStateBlock rsb)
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderObjectsPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique.NativeMethodInfoPtr__Execute_b__19_0_Internal_Void_ScriptableRenderContext_byref_RenderingData_byref_DrawingSettings_byref_FilteringSettings_byref_RenderStateBlock_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000057 RID: 87 RVA: 0x00003C48 File Offset: 0x00001E48
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObDrUnique()
			{
				Il2CppClassPointerStore<RenderObjectsPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RenderObjectsPass>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderObjectsPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique>.NativeClassPtr);
				RenderObjectsPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderObjectsPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique>.NativeClassPtr, "<>9");
				RenderObjectsPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique.NativeFieldInfoPtr___9__19_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderObjectsPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique>.NativeClassPtr, "<>9__19_0");
				RenderObjectsPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderObjectsPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique>.NativeClassPtr, 100663344);
				RenderObjectsPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique.NativeMethodInfoPtr__Execute_b__19_0_Internal_Void_ScriptableRenderContext_byref_RenderingData_byref_DrawingSettings_byref_FilteringSettings_byref_RenderStateBlock_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderObjectsPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique>.NativeClassPtr, 100663345);
			}

			// Token: 0x06000058 RID: 88 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public ObjectCompilerGeneratedNPrivateSealedObDrUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000023 RID: 35
			// (get) Token: 0x06000059 RID: 89 RVA: 0x00003CCC File Offset: 0x00001ECC
			// (set) Token: 0x0600005A RID: 90 RVA: 0x00003CF7 File Offset: 0x00001EF7
			public unsafe static RenderObjectsPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RenderObjectsPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderObjectsPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RenderObjectsPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000024 RID: 36
			// (get) Token: 0x0600005B RID: 91 RVA: 0x00003D0C File Offset: 0x00001F0C
			// (set) Token: 0x0600005C RID: 92 RVA: 0x00003D37 File Offset: 0x00001F37
			public unsafe static DebugHandler.DrawFunction __9__19_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RenderObjectsPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique.NativeFieldInfoPtr___9__19_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugHandler.DrawFunction>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RenderObjectsPass.ObjectCompilerGeneratedNPrivateSealedObDrUnique.NativeFieldInfoPtr___9__19_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400004D RID: 77
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400004E RID: 78
			private static readonly IntPtr NativeFieldInfoPtr___9__19_0;

			// Token: 0x0400004F RID: 79
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000050 RID: 80
			private static readonly IntPtr NativeMethodInfoPtr__Execute_b__19_0_Internal_Void_ScriptableRenderContext_byref_RenderingData_byref_DrawingSettings_byref_FilteringSettings_byref_RenderStateBlock_0;
		}
	}
}
