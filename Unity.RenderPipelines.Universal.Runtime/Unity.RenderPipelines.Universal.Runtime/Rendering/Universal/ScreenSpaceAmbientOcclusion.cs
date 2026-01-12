using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000130 RID: 304
	public class ScreenSpaceAmbientOcclusion : ScriptableRendererFeature
	{
		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x06001139 RID: 4409 RVA: 0x0004E2F4 File Offset: 0x0004C4F4
		public unsafe bool afterOpaque
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScreenSpaceAmbientOcclusion.NativeMethodInfoPtr_get_afterOpaque_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600113A RID: 4410 RVA: 0x0004E344 File Offset: 0x0004C544
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 735213, XrefRangeEnd = 735220, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Create()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScreenSpaceAmbientOcclusion.NativeMethodInfoPtr_Create_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600113B RID: 4411 RVA: 0x0004E394 File Offset: 0x0004C594
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 735220, XrefRangeEnd = 735235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScreenSpaceAmbientOcclusion.NativeMethodInfoPtr_AddRenderPasses_Public_Virtual_Void_ScriptableRenderer_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600113C RID: 4412 RVA: 0x0004E414 File Offset: 0x0004C614
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 735235, XrefRangeEnd = 735239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScreenSpaceAmbientOcclusion.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600113D RID: 4413 RVA: 0x0004E474 File Offset: 0x0004C674
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 735254, RefRangeEnd = 735256, XrefRangeStart = 735239, XrefRangeEnd = 735254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetMaterial()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScreenSpaceAmbientOcclusion.NativeMethodInfoPtr_GetMaterial_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600113E RID: 4414 RVA: 0x0004E4C4 File Offset: 0x0004C6C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 735256, XrefRangeEnd = 735263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScreenSpaceAmbientOcclusion()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScreenSpaceAmbientOcclusion.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600113F RID: 4415 RVA: 0x0004E510 File Offset: 0x0004C710
		// Note: this type is marked as 'beforefieldinit'.
		static ScreenSpaceAmbientOcclusion()
		{
			Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "ScreenSpaceAmbientOcclusion");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion>.NativeClassPtr);
			ScreenSpaceAmbientOcclusion.NativeFieldInfoPtr_m_Shader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion>.NativeClassPtr, "m_Shader");
			ScreenSpaceAmbientOcclusion.NativeFieldInfoPtr_m_Settings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion>.NativeClassPtr, "m_Settings");
			ScreenSpaceAmbientOcclusion.NativeFieldInfoPtr_m_Material = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion>.NativeClassPtr, "m_Material");
			ScreenSpaceAmbientOcclusion.NativeFieldInfoPtr_m_SSAOPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion>.NativeClassPtr, "m_SSAOPass");
			ScreenSpaceAmbientOcclusion.NativeFieldInfoPtr_k_ShaderName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion>.NativeClassPtr, "k_ShaderName");
			ScreenSpaceAmbientOcclusion.NativeFieldInfoPtr_k_OrthographicCameraKeyword = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion>.NativeClassPtr, "k_OrthographicCameraKeyword");
			ScreenSpaceAmbientOcclusion.NativeFieldInfoPtr_k_NormalReconstructionLowKeyword = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion>.NativeClassPtr, "k_NormalReconstructionLowKeyword");
			ScreenSpaceAmbientOcclusion.NativeFieldInfoPtr_k_NormalReconstructionMediumKeyword = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion>.NativeClassPtr, "k_NormalReconstructionMediumKeyword");
			ScreenSpaceAmbientOcclusion.NativeFieldInfoPtr_k_NormalReconstructionHighKeyword = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion>.NativeClassPtr, "k_NormalReconstructionHighKeyword");
			ScreenSpaceAmbientOcclusion.NativeFieldInfoPtr_k_SourceDepthKeyword = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion>.NativeClassPtr, "k_SourceDepthKeyword");
			ScreenSpaceAmbientOcclusion.NativeFieldInfoPtr_k_SourceDepthNormalsKeyword = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion>.NativeClassPtr, "k_SourceDepthNormalsKeyword");
			ScreenSpaceAmbientOcclusion.NativeMethodInfoPtr_get_afterOpaque_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion>.NativeClassPtr, 100664942);
			ScreenSpaceAmbientOcclusion.NativeMethodInfoPtr_Create_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion>.NativeClassPtr, 100664943);
			ScreenSpaceAmbientOcclusion.NativeMethodInfoPtr_AddRenderPasses_Public_Virtual_Void_ScriptableRenderer_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion>.NativeClassPtr, 100664944);
			ScreenSpaceAmbientOcclusion.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion>.NativeClassPtr, 100664945);
			ScreenSpaceAmbientOcclusion.NativeMethodInfoPtr_GetMaterial_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion>.NativeClassPtr, 100664946);
			ScreenSpaceAmbientOcclusion.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion>.NativeClassPtr, 100664947);
		}

		// Token: 0x06001140 RID: 4416 RVA: 0x00003F6C File Offset: 0x0000216C
		public ScreenSpaceAmbientOcclusion(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x06001141 RID: 4417 RVA: 0x0004E694 File Offset: 0x0004C894
		// (set) Token: 0x06001142 RID: 4418 RVA: 0x0004E6C8 File Offset: 0x0004C8C8
		public unsafe Shader m_Shader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.NativeFieldInfoPtr_m_Shader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.NativeFieldInfoPtr_m_Shader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x06001143 RID: 4419 RVA: 0x0004E6F0 File Offset: 0x0004C8F0
		// (set) Token: 0x06001144 RID: 4420 RVA: 0x0004E724 File Offset: 0x0004C924
		public unsafe ScreenSpaceAmbientOcclusionSettings m_Settings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.NativeFieldInfoPtr_m_Settings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScreenSpaceAmbientOcclusionSettings>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.NativeFieldInfoPtr_m_Settings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x06001145 RID: 4421 RVA: 0x0004E74C File Offset: 0x0004C94C
		// (set) Token: 0x06001146 RID: 4422 RVA: 0x0004E780 File Offset: 0x0004C980
		public unsafe Material m_Material
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.NativeFieldInfoPtr_m_Material);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.NativeFieldInfoPtr_m_Material), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x06001147 RID: 4423 RVA: 0x0004E7A8 File Offset: 0x0004C9A8
		// (set) Token: 0x06001148 RID: 4424 RVA: 0x0004E7DC File Offset: 0x0004C9DC
		public unsafe ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass m_SSAOPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.NativeFieldInfoPtr_m_SSAOPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.NativeFieldInfoPtr_m_SSAOPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x06001149 RID: 4425 RVA: 0x0004E804 File Offset: 0x0004CA04
		// (set) Token: 0x0600114A RID: 4426 RVA: 0x0004E824 File Offset: 0x0004CA24
		public unsafe static string k_ShaderName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ScreenSpaceAmbientOcclusion.NativeFieldInfoPtr_k_ShaderName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScreenSpaceAmbientOcclusion.NativeFieldInfoPtr_k_ShaderName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x0600114B RID: 4427 RVA: 0x0004E83C File Offset: 0x0004CA3C
		// (set) Token: 0x0600114C RID: 4428 RVA: 0x0004E85C File Offset: 0x0004CA5C
		public unsafe static string k_OrthographicCameraKeyword
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ScreenSpaceAmbientOcclusion.NativeFieldInfoPtr_k_OrthographicCameraKeyword, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScreenSpaceAmbientOcclusion.NativeFieldInfoPtr_k_OrthographicCameraKeyword, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x0600114D RID: 4429 RVA: 0x0004E874 File Offset: 0x0004CA74
		// (set) Token: 0x0600114E RID: 4430 RVA: 0x0004E894 File Offset: 0x0004CA94
		public unsafe static string k_NormalReconstructionLowKeyword
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ScreenSpaceAmbientOcclusion.NativeFieldInfoPtr_k_NormalReconstructionLowKeyword, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScreenSpaceAmbientOcclusion.NativeFieldInfoPtr_k_NormalReconstructionLowKeyword, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x0600114F RID: 4431 RVA: 0x0004E8AC File Offset: 0x0004CAAC
		// (set) Token: 0x06001150 RID: 4432 RVA: 0x0004E8CC File Offset: 0x0004CACC
		public unsafe static string k_NormalReconstructionMediumKeyword
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ScreenSpaceAmbientOcclusion.NativeFieldInfoPtr_k_NormalReconstructionMediumKeyword, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScreenSpaceAmbientOcclusion.NativeFieldInfoPtr_k_NormalReconstructionMediumKeyword, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x06001151 RID: 4433 RVA: 0x0004E8E4 File Offset: 0x0004CAE4
		// (set) Token: 0x06001152 RID: 4434 RVA: 0x0004E904 File Offset: 0x0004CB04
		public unsafe static string k_NormalReconstructionHighKeyword
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ScreenSpaceAmbientOcclusion.NativeFieldInfoPtr_k_NormalReconstructionHighKeyword, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScreenSpaceAmbientOcclusion.NativeFieldInfoPtr_k_NormalReconstructionHighKeyword, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x06001153 RID: 4435 RVA: 0x0004E91C File Offset: 0x0004CB1C
		// (set) Token: 0x06001154 RID: 4436 RVA: 0x0004E93C File Offset: 0x0004CB3C
		public unsafe static string k_SourceDepthKeyword
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ScreenSpaceAmbientOcclusion.NativeFieldInfoPtr_k_SourceDepthKeyword, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScreenSpaceAmbientOcclusion.NativeFieldInfoPtr_k_SourceDepthKeyword, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x06001155 RID: 4437 RVA: 0x0004E954 File Offset: 0x0004CB54
		// (set) Token: 0x06001156 RID: 4438 RVA: 0x0004E974 File Offset: 0x0004CB74
		public unsafe static string k_SourceDepthNormalsKeyword
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ScreenSpaceAmbientOcclusion.NativeFieldInfoPtr_k_SourceDepthNormalsKeyword, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScreenSpaceAmbientOcclusion.NativeFieldInfoPtr_k_SourceDepthNormalsKeyword, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000C5D RID: 3165
		private static readonly IntPtr NativeFieldInfoPtr_m_Shader;

		// Token: 0x04000C5E RID: 3166
		private static readonly IntPtr NativeFieldInfoPtr_m_Settings;

		// Token: 0x04000C5F RID: 3167
		private static readonly IntPtr NativeFieldInfoPtr_m_Material;

		// Token: 0x04000C60 RID: 3168
		private static readonly IntPtr NativeFieldInfoPtr_m_SSAOPass;

		// Token: 0x04000C61 RID: 3169
		private static readonly IntPtr NativeFieldInfoPtr_k_ShaderName;

		// Token: 0x04000C62 RID: 3170
		private static readonly IntPtr NativeFieldInfoPtr_k_OrthographicCameraKeyword;

		// Token: 0x04000C63 RID: 3171
		private static readonly IntPtr NativeFieldInfoPtr_k_NormalReconstructionLowKeyword;

		// Token: 0x04000C64 RID: 3172
		private static readonly IntPtr NativeFieldInfoPtr_k_NormalReconstructionMediumKeyword;

		// Token: 0x04000C65 RID: 3173
		private static readonly IntPtr NativeFieldInfoPtr_k_NormalReconstructionHighKeyword;

		// Token: 0x04000C66 RID: 3174
		private static readonly IntPtr NativeFieldInfoPtr_k_SourceDepthKeyword;

		// Token: 0x04000C67 RID: 3175
		private static readonly IntPtr NativeFieldInfoPtr_k_SourceDepthNormalsKeyword;

		// Token: 0x04000C68 RID: 3176
		private static readonly IntPtr NativeMethodInfoPtr_get_afterOpaque_Internal_get_Boolean_0;

		// Token: 0x04000C69 RID: 3177
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Virtual_Void_0;

		// Token: 0x04000C6A RID: 3178
		private static readonly IntPtr NativeMethodInfoPtr_AddRenderPasses_Public_Virtual_Void_ScriptableRenderer_byref_RenderingData_0;

		// Token: 0x04000C6B RID: 3179
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0;

		// Token: 0x04000C6C RID: 3180
		private static readonly IntPtr NativeMethodInfoPtr_GetMaterial_Private_Boolean_0;

		// Token: 0x04000C6D RID: 3181
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000131 RID: 305
		public class ScreenSpaceAmbientOcclusionPass : ScriptableRenderPass
		{
			// Token: 0x17000625 RID: 1573
			// (get) Token: 0x06001157 RID: 4439 RVA: 0x0004E98C File Offset: 0x0004CB8C
			public unsafe bool isRendererDeferred
			{
				[CallerCount(2)]
				[CachedScanResults(RefRangeStart = 734938, RefRangeEnd = 734940, XrefRangeStart = 734936, XrefRangeEnd = 734938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeMethodInfoPtr_get_isRendererDeferred_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001158 RID: 4440 RVA: 0x0004E9DC File Offset: 0x0004CBDC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 734979, RefRangeEnd = 734980, XrefRangeStart = 734940, XrefRangeEnd = 734979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ScreenSpaceAmbientOcclusionPass()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001159 RID: 4441 RVA: 0x0004EA28 File Offset: 0x0004CC28
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 734980, XrefRangeEnd = 734990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Setup(ScreenSpaceAmbientOcclusionSettings featureSettings, ScriptableRenderer renderer, Material material)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(featureSettings);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(renderer);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeMethodInfoPtr_Setup_Internal_Boolean_ScreenSpaceAmbientOcclusionSettings_ScriptableRenderer_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600115A RID: 4442 RVA: 0x0004EAC0 File Offset: 0x0004CCC0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 734990, XrefRangeEnd = 735090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeMethodInfoPtr_OnCameraSetup_Public_Virtual_Void_CommandBuffer_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600115B RID: 4443 RVA: 0x0004EB40 File Offset: 0x0004CD40
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 735090, XrefRangeEnd = 735169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600115C RID: 4444 RVA: 0x0004EBB8 File Offset: 0x0004CDB8
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 735177, RefRangeEnd = 735182, XrefRangeStart = 735169, XrefRangeEnd = 735177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Render(CommandBuffer cmd, RenderTargetIdentifier target, ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.ShaderPasses pass)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref target;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pass;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeMethodInfoPtr_Render_Private_Void_CommandBuffer_RenderTargetIdentifier_ShaderPasses_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600115D RID: 4445 RVA: 0x0004EC38 File Offset: 0x0004CE38
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 735182, XrefRangeEnd = 735188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void RenderAndSetBaseMap(CommandBuffer cmd, RenderTargetIdentifier baseMap, RenderTargetIdentifier target, ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.ShaderPasses pass)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref baseMap;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref target;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pass;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeMethodInfoPtr_RenderAndSetBaseMap_Private_Void_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_ShaderPasses_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600115E RID: 4446 RVA: 0x0004ECCC File Offset: 0x0004CECC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 735188, XrefRangeEnd = 735213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void OnCameraCleanup(CommandBuffer cmd)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600115F RID: 4447 RVA: 0x0004ED30 File Offset: 0x0004CF30
			// Note: this type is marked as 'beforefieldinit'.
			static ScreenSpaceAmbientOcclusionPass()
			{
				Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion>.NativeClassPtr, "ScreenSpaceAmbientOcclusionPass");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr);
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_SupportsR8RenderTextureFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, "m_SupportsR8RenderTextureFormat");
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_Material = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, "m_Material");
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_CameraTopLeftCorner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, "m_CameraTopLeftCorner");
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_CameraXExtent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, "m_CameraXExtent");
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_CameraYExtent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, "m_CameraYExtent");
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_CameraZExtent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, "m_CameraZExtent");
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_CameraViewProjections = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, "m_CameraViewProjections");
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_ProfilingSampler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, "m_ProfilingSampler");
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_Renderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, "m_Renderer");
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_SSAOTexture1Target = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, "m_SSAOTexture1Target");
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_SSAOTexture2Target = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, "m_SSAOTexture2Target");
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_SSAOTexture3Target = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, "m_SSAOTexture3Target");
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_SSAOTextureFinalTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, "m_SSAOTextureFinalTarget");
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_AOPassDescriptor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, "m_AOPassDescriptor");
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_BlurPassesDescriptor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, "m_BlurPassesDescriptor");
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_FinalDescriptor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, "m_FinalDescriptor");
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_CurrentSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, "m_CurrentSettings");
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_k_SSAOTextureName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, "k_SSAOTextureName");
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_k_SSAOAmbientOcclusionParamName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, "k_SSAOAmbientOcclusionParamName");
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_s_BaseMapID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, "s_BaseMapID");
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_s_SSAOParamsID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, "s_SSAOParamsID");
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_s_SSAOTexture1ID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, "s_SSAOTexture1ID");
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_s_SSAOTexture2ID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, "s_SSAOTexture2ID");
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_s_SSAOTexture3ID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, "s_SSAOTexture3ID");
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_s_SSAOTextureFinalID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, "s_SSAOTextureFinalID");
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_s_CameraViewXExtentID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, "s_CameraViewXExtentID");
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_s_CameraViewYExtentID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, "s_CameraViewYExtentID");
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_s_CameraViewZExtentID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, "s_CameraViewZExtentID");
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_s_ProjectionParams2ID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, "s_ProjectionParams2ID");
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_s_CameraViewProjectionsID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, "s_CameraViewProjectionsID");
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_s_CameraViewTopLeftCornerID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, "s_CameraViewTopLeftCornerID");
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeMethodInfoPtr_get_isRendererDeferred_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, 100664948);
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, 100664949);
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeMethodInfoPtr_Setup_Internal_Boolean_ScreenSpaceAmbientOcclusionSettings_ScriptableRenderer_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, 100664950);
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeMethodInfoPtr_OnCameraSetup_Public_Virtual_Void_CommandBuffer_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, 100664951);
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, 100664952);
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeMethodInfoPtr_Render_Private_Void_CommandBuffer_RenderTargetIdentifier_ShaderPasses_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, 100664953);
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeMethodInfoPtr_RenderAndSetBaseMap_Private_Void_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_ShaderPasses_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, 100664954);
				ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass>.NativeClassPtr, 100664955);
			}

			// Token: 0x06001160 RID: 4448 RVA: 0x00003854 File Offset: 0x00001A54
			public ScreenSpaceAmbientOcclusionPass(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000606 RID: 1542
			// (get) Token: 0x06001161 RID: 4449 RVA: 0x0004F068 File Offset: 0x0004D268
			// (set) Token: 0x06001162 RID: 4450 RVA: 0x0004F090 File Offset: 0x0004D290
			public unsafe bool m_SupportsR8RenderTextureFormat
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_SupportsR8RenderTextureFormat);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_SupportsR8RenderTextureFormat)) = value;
				}
			}

			// Token: 0x17000607 RID: 1543
			// (get) Token: 0x06001163 RID: 4451 RVA: 0x0004F0B4 File Offset: 0x0004D2B4
			// (set) Token: 0x06001164 RID: 4452 RVA: 0x0004F0E8 File Offset: 0x0004D2E8
			public unsafe Material m_Material
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_Material);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_Material), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000608 RID: 1544
			// (get) Token: 0x06001165 RID: 4453 RVA: 0x0004F110 File Offset: 0x0004D310
			// (set) Token: 0x06001166 RID: 4454 RVA: 0x0004F144 File Offset: 0x0004D344
			public unsafe Il2CppStructArray<Vector4> m_CameraTopLeftCorner
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_CameraTopLeftCorner);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector4>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_CameraTopLeftCorner), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000609 RID: 1545
			// (get) Token: 0x06001167 RID: 4455 RVA: 0x0004F16C File Offset: 0x0004D36C
			// (set) Token: 0x06001168 RID: 4456 RVA: 0x0004F1A0 File Offset: 0x0004D3A0
			public unsafe Il2CppStructArray<Vector4> m_CameraXExtent
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_CameraXExtent);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector4>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_CameraXExtent), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700060A RID: 1546
			// (get) Token: 0x06001169 RID: 4457 RVA: 0x0004F1C8 File Offset: 0x0004D3C8
			// (set) Token: 0x0600116A RID: 4458 RVA: 0x0004F1FC File Offset: 0x0004D3FC
			public unsafe Il2CppStructArray<Vector4> m_CameraYExtent
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_CameraYExtent);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector4>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_CameraYExtent), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700060B RID: 1547
			// (get) Token: 0x0600116B RID: 4459 RVA: 0x0004F224 File Offset: 0x0004D424
			// (set) Token: 0x0600116C RID: 4460 RVA: 0x0004F258 File Offset: 0x0004D458
			public unsafe Il2CppStructArray<Vector4> m_CameraZExtent
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_CameraZExtent);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector4>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_CameraZExtent), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700060C RID: 1548
			// (get) Token: 0x0600116D RID: 4461 RVA: 0x0004F280 File Offset: 0x0004D480
			// (set) Token: 0x0600116E RID: 4462 RVA: 0x0004F2B4 File Offset: 0x0004D4B4
			public unsafe Il2CppStructArray<Matrix4x4> m_CameraViewProjections
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_CameraViewProjections);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Matrix4x4>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_CameraViewProjections), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700060D RID: 1549
			// (get) Token: 0x0600116F RID: 4463 RVA: 0x0004F2DC File Offset: 0x0004D4DC
			// (set) Token: 0x06001170 RID: 4464 RVA: 0x0004F310 File Offset: 0x0004D510
			public unsafe ProfilingSampler m_ProfilingSampler
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_ProfilingSampler);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_ProfilingSampler), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700060E RID: 1550
			// (get) Token: 0x06001171 RID: 4465 RVA: 0x0004F338 File Offset: 0x0004D538
			// (set) Token: 0x06001172 RID: 4466 RVA: 0x0004F36C File Offset: 0x0004D56C
			public unsafe ScriptableRenderer m_Renderer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_Renderer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptableRenderer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_Renderer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700060F RID: 1551
			// (get) Token: 0x06001173 RID: 4467 RVA: 0x0004F394 File Offset: 0x0004D594
			// (set) Token: 0x06001174 RID: 4468 RVA: 0x0004F3BC File Offset: 0x0004D5BC
			public unsafe RenderTargetIdentifier m_SSAOTexture1Target
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_SSAOTexture1Target);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_SSAOTexture1Target)) = value;
				}
			}

			// Token: 0x17000610 RID: 1552
			// (get) Token: 0x06001175 RID: 4469 RVA: 0x0004F3E0 File Offset: 0x0004D5E0
			// (set) Token: 0x06001176 RID: 4470 RVA: 0x0004F408 File Offset: 0x0004D608
			public unsafe RenderTargetIdentifier m_SSAOTexture2Target
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_SSAOTexture2Target);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_SSAOTexture2Target)) = value;
				}
			}

			// Token: 0x17000611 RID: 1553
			// (get) Token: 0x06001177 RID: 4471 RVA: 0x0004F42C File Offset: 0x0004D62C
			// (set) Token: 0x06001178 RID: 4472 RVA: 0x0004F454 File Offset: 0x0004D654
			public unsafe RenderTargetIdentifier m_SSAOTexture3Target
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_SSAOTexture3Target);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_SSAOTexture3Target)) = value;
				}
			}

			// Token: 0x17000612 RID: 1554
			// (get) Token: 0x06001179 RID: 4473 RVA: 0x0004F478 File Offset: 0x0004D678
			// (set) Token: 0x0600117A RID: 4474 RVA: 0x0004F4A0 File Offset: 0x0004D6A0
			public unsafe RenderTargetIdentifier m_SSAOTextureFinalTarget
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_SSAOTextureFinalTarget);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_SSAOTextureFinalTarget)) = value;
				}
			}

			// Token: 0x17000613 RID: 1555
			// (get) Token: 0x0600117B RID: 4475 RVA: 0x0004F4C4 File Offset: 0x0004D6C4
			// (set) Token: 0x0600117C RID: 4476 RVA: 0x0004F4EC File Offset: 0x0004D6EC
			public unsafe RenderTextureDescriptor m_AOPassDescriptor
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_AOPassDescriptor);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_AOPassDescriptor)) = value;
				}
			}

			// Token: 0x17000614 RID: 1556
			// (get) Token: 0x0600117D RID: 4477 RVA: 0x0004F510 File Offset: 0x0004D710
			// (set) Token: 0x0600117E RID: 4478 RVA: 0x0004F538 File Offset: 0x0004D738
			public unsafe RenderTextureDescriptor m_BlurPassesDescriptor
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_BlurPassesDescriptor);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_BlurPassesDescriptor)) = value;
				}
			}

			// Token: 0x17000615 RID: 1557
			// (get) Token: 0x0600117F RID: 4479 RVA: 0x0004F55C File Offset: 0x0004D75C
			// (set) Token: 0x06001180 RID: 4480 RVA: 0x0004F584 File Offset: 0x0004D784
			public unsafe RenderTextureDescriptor m_FinalDescriptor
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_FinalDescriptor);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_FinalDescriptor)) = value;
				}
			}

			// Token: 0x17000616 RID: 1558
			// (get) Token: 0x06001181 RID: 4481 RVA: 0x0004F5A8 File Offset: 0x0004D7A8
			// (set) Token: 0x06001182 RID: 4482 RVA: 0x0004F5DC File Offset: 0x0004D7DC
			public unsafe ScreenSpaceAmbientOcclusionSettings m_CurrentSettings
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_CurrentSettings);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScreenSpaceAmbientOcclusionSettings>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_m_CurrentSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000617 RID: 1559
			// (get) Token: 0x06001183 RID: 4483 RVA: 0x0004F604 File Offset: 0x0004D804
			// (set) Token: 0x06001184 RID: 4484 RVA: 0x0004F624 File Offset: 0x0004D824
			public unsafe static string k_SSAOTextureName
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_k_SSAOTextureName, (void*)(&intPtr));
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_k_SSAOTextureName, IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000618 RID: 1560
			// (get) Token: 0x06001185 RID: 4485 RVA: 0x0004F63C File Offset: 0x0004D83C
			// (set) Token: 0x06001186 RID: 4486 RVA: 0x0004F65C File Offset: 0x0004D85C
			public unsafe static string k_SSAOAmbientOcclusionParamName
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_k_SSAOAmbientOcclusionParamName, (void*)(&intPtr));
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_k_SSAOAmbientOcclusionParamName, IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000619 RID: 1561
			// (get) Token: 0x06001187 RID: 4487 RVA: 0x0004F674 File Offset: 0x0004D874
			// (set) Token: 0x06001188 RID: 4488 RVA: 0x0004F692 File Offset: 0x0004D892
			public unsafe static int s_BaseMapID
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_s_BaseMapID, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_s_BaseMapID, (void*)(&value));
				}
			}

			// Token: 0x1700061A RID: 1562
			// (get) Token: 0x06001189 RID: 4489 RVA: 0x0004F6A4 File Offset: 0x0004D8A4
			// (set) Token: 0x0600118A RID: 4490 RVA: 0x0004F6C2 File Offset: 0x0004D8C2
			public unsafe static int s_SSAOParamsID
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_s_SSAOParamsID, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_s_SSAOParamsID, (void*)(&value));
				}
			}

			// Token: 0x1700061B RID: 1563
			// (get) Token: 0x0600118B RID: 4491 RVA: 0x0004F6D4 File Offset: 0x0004D8D4
			// (set) Token: 0x0600118C RID: 4492 RVA: 0x0004F6F2 File Offset: 0x0004D8F2
			public unsafe static int s_SSAOTexture1ID
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_s_SSAOTexture1ID, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_s_SSAOTexture1ID, (void*)(&value));
				}
			}

			// Token: 0x1700061C RID: 1564
			// (get) Token: 0x0600118D RID: 4493 RVA: 0x0004F704 File Offset: 0x0004D904
			// (set) Token: 0x0600118E RID: 4494 RVA: 0x0004F722 File Offset: 0x0004D922
			public unsafe static int s_SSAOTexture2ID
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_s_SSAOTexture2ID, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_s_SSAOTexture2ID, (void*)(&value));
				}
			}

			// Token: 0x1700061D RID: 1565
			// (get) Token: 0x0600118F RID: 4495 RVA: 0x0004F734 File Offset: 0x0004D934
			// (set) Token: 0x06001190 RID: 4496 RVA: 0x0004F752 File Offset: 0x0004D952
			public unsafe static int s_SSAOTexture3ID
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_s_SSAOTexture3ID, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_s_SSAOTexture3ID, (void*)(&value));
				}
			}

			// Token: 0x1700061E RID: 1566
			// (get) Token: 0x06001191 RID: 4497 RVA: 0x0004F764 File Offset: 0x0004D964
			// (set) Token: 0x06001192 RID: 4498 RVA: 0x0004F782 File Offset: 0x0004D982
			public unsafe static int s_SSAOTextureFinalID
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_s_SSAOTextureFinalID, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_s_SSAOTextureFinalID, (void*)(&value));
				}
			}

			// Token: 0x1700061F RID: 1567
			// (get) Token: 0x06001193 RID: 4499 RVA: 0x0004F794 File Offset: 0x0004D994
			// (set) Token: 0x06001194 RID: 4500 RVA: 0x0004F7B2 File Offset: 0x0004D9B2
			public unsafe static int s_CameraViewXExtentID
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_s_CameraViewXExtentID, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_s_CameraViewXExtentID, (void*)(&value));
				}
			}

			// Token: 0x17000620 RID: 1568
			// (get) Token: 0x06001195 RID: 4501 RVA: 0x0004F7C4 File Offset: 0x0004D9C4
			// (set) Token: 0x06001196 RID: 4502 RVA: 0x0004F7E2 File Offset: 0x0004D9E2
			public unsafe static int s_CameraViewYExtentID
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_s_CameraViewYExtentID, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_s_CameraViewYExtentID, (void*)(&value));
				}
			}

			// Token: 0x17000621 RID: 1569
			// (get) Token: 0x06001197 RID: 4503 RVA: 0x0004F7F4 File Offset: 0x0004D9F4
			// (set) Token: 0x06001198 RID: 4504 RVA: 0x0004F812 File Offset: 0x0004DA12
			public unsafe static int s_CameraViewZExtentID
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_s_CameraViewZExtentID, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_s_CameraViewZExtentID, (void*)(&value));
				}
			}

			// Token: 0x17000622 RID: 1570
			// (get) Token: 0x06001199 RID: 4505 RVA: 0x0004F824 File Offset: 0x0004DA24
			// (set) Token: 0x0600119A RID: 4506 RVA: 0x0004F842 File Offset: 0x0004DA42
			public unsafe static int s_ProjectionParams2ID
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_s_ProjectionParams2ID, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_s_ProjectionParams2ID, (void*)(&value));
				}
			}

			// Token: 0x17000623 RID: 1571
			// (get) Token: 0x0600119B RID: 4507 RVA: 0x0004F854 File Offset: 0x0004DA54
			// (set) Token: 0x0600119C RID: 4508 RVA: 0x0004F872 File Offset: 0x0004DA72
			public unsafe static int s_CameraViewProjectionsID
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_s_CameraViewProjectionsID, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_s_CameraViewProjectionsID, (void*)(&value));
				}
			}

			// Token: 0x17000624 RID: 1572
			// (get) Token: 0x0600119D RID: 4509 RVA: 0x0004F884 File Offset: 0x0004DA84
			// (set) Token: 0x0600119E RID: 4510 RVA: 0x0004F8A2 File Offset: 0x0004DAA2
			public unsafe static int s_CameraViewTopLeftCornerID
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_s_CameraViewTopLeftCornerID, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.NativeFieldInfoPtr_s_CameraViewTopLeftCornerID, (void*)(&value));
				}
			}

			// Token: 0x04000C6E RID: 3182
			private static readonly IntPtr NativeFieldInfoPtr_m_SupportsR8RenderTextureFormat;

			// Token: 0x04000C6F RID: 3183
			private static readonly IntPtr NativeFieldInfoPtr_m_Material;

			// Token: 0x04000C70 RID: 3184
			private static readonly IntPtr NativeFieldInfoPtr_m_CameraTopLeftCorner;

			// Token: 0x04000C71 RID: 3185
			private static readonly IntPtr NativeFieldInfoPtr_m_CameraXExtent;

			// Token: 0x04000C72 RID: 3186
			private static readonly IntPtr NativeFieldInfoPtr_m_CameraYExtent;

			// Token: 0x04000C73 RID: 3187
			private static readonly IntPtr NativeFieldInfoPtr_m_CameraZExtent;

			// Token: 0x04000C74 RID: 3188
			private static readonly IntPtr NativeFieldInfoPtr_m_CameraViewProjections;

			// Token: 0x04000C75 RID: 3189
			private static readonly IntPtr NativeFieldInfoPtr_m_ProfilingSampler;

			// Token: 0x04000C76 RID: 3190
			private static readonly IntPtr NativeFieldInfoPtr_m_Renderer;

			// Token: 0x04000C77 RID: 3191
			private static readonly IntPtr NativeFieldInfoPtr_m_SSAOTexture1Target;

			// Token: 0x04000C78 RID: 3192
			private static readonly IntPtr NativeFieldInfoPtr_m_SSAOTexture2Target;

			// Token: 0x04000C79 RID: 3193
			private static readonly IntPtr NativeFieldInfoPtr_m_SSAOTexture3Target;

			// Token: 0x04000C7A RID: 3194
			private static readonly IntPtr NativeFieldInfoPtr_m_SSAOTextureFinalTarget;

			// Token: 0x04000C7B RID: 3195
			private static readonly IntPtr NativeFieldInfoPtr_m_AOPassDescriptor;

			// Token: 0x04000C7C RID: 3196
			private static readonly IntPtr NativeFieldInfoPtr_m_BlurPassesDescriptor;

			// Token: 0x04000C7D RID: 3197
			private static readonly IntPtr NativeFieldInfoPtr_m_FinalDescriptor;

			// Token: 0x04000C7E RID: 3198
			private static readonly IntPtr NativeFieldInfoPtr_m_CurrentSettings;

			// Token: 0x04000C7F RID: 3199
			private static readonly IntPtr NativeFieldInfoPtr_k_SSAOTextureName;

			// Token: 0x04000C80 RID: 3200
			private static readonly IntPtr NativeFieldInfoPtr_k_SSAOAmbientOcclusionParamName;

			// Token: 0x04000C81 RID: 3201
			private static readonly IntPtr NativeFieldInfoPtr_s_BaseMapID;

			// Token: 0x04000C82 RID: 3202
			private static readonly IntPtr NativeFieldInfoPtr_s_SSAOParamsID;

			// Token: 0x04000C83 RID: 3203
			private static readonly IntPtr NativeFieldInfoPtr_s_SSAOTexture1ID;

			// Token: 0x04000C84 RID: 3204
			private static readonly IntPtr NativeFieldInfoPtr_s_SSAOTexture2ID;

			// Token: 0x04000C85 RID: 3205
			private static readonly IntPtr NativeFieldInfoPtr_s_SSAOTexture3ID;

			// Token: 0x04000C86 RID: 3206
			private static readonly IntPtr NativeFieldInfoPtr_s_SSAOTextureFinalID;

			// Token: 0x04000C87 RID: 3207
			private static readonly IntPtr NativeFieldInfoPtr_s_CameraViewXExtentID;

			// Token: 0x04000C88 RID: 3208
			private static readonly IntPtr NativeFieldInfoPtr_s_CameraViewYExtentID;

			// Token: 0x04000C89 RID: 3209
			private static readonly IntPtr NativeFieldInfoPtr_s_CameraViewZExtentID;

			// Token: 0x04000C8A RID: 3210
			private static readonly IntPtr NativeFieldInfoPtr_s_ProjectionParams2ID;

			// Token: 0x04000C8B RID: 3211
			private static readonly IntPtr NativeFieldInfoPtr_s_CameraViewProjectionsID;

			// Token: 0x04000C8C RID: 3212
			private static readonly IntPtr NativeFieldInfoPtr_s_CameraViewTopLeftCornerID;

			// Token: 0x04000C8D RID: 3213
			private static readonly IntPtr NativeMethodInfoPtr_get_isRendererDeferred_Private_get_Boolean_0;

			// Token: 0x04000C8E RID: 3214
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

			// Token: 0x04000C8F RID: 3215
			private static readonly IntPtr NativeMethodInfoPtr_Setup_Internal_Boolean_ScreenSpaceAmbientOcclusionSettings_ScriptableRenderer_Material_0;

			// Token: 0x04000C90 RID: 3216
			private static readonly IntPtr NativeMethodInfoPtr_OnCameraSetup_Public_Virtual_Void_CommandBuffer_byref_RenderingData_0;

			// Token: 0x04000C91 RID: 3217
			private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0;

			// Token: 0x04000C92 RID: 3218
			private static readonly IntPtr NativeMethodInfoPtr_Render_Private_Void_CommandBuffer_RenderTargetIdentifier_ShaderPasses_0;

			// Token: 0x04000C93 RID: 3219
			private static readonly IntPtr NativeMethodInfoPtr_RenderAndSetBaseMap_Private_Void_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_ShaderPasses_0;

			// Token: 0x04000C94 RID: 3220
			private static readonly IntPtr NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0;

			// Token: 0x02000132 RID: 306
			public enum ShaderPasses
			{
				// Token: 0x04000C96 RID: 3222
				AO,
				// Token: 0x04000C97 RID: 3223
				BlurHorizontal,
				// Token: 0x04000C98 RID: 3224
				BlurVertical,
				// Token: 0x04000C99 RID: 3225
				BlurFinal,
				// Token: 0x04000C9A RID: 3226
				AfterOpaque
			}
		}
	}
}
