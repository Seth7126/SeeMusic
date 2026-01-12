using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000134 RID: 308
	public class ScreenSpaceShadows : ScriptableRendererFeature
	{
		// Token: 0x060011A2 RID: 4514 RVA: 0x0004F938 File Offset: 0x0004DB38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 735459, XrefRangeEnd = 735484, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Create()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScreenSpaceShadows.NativeMethodInfoPtr_Create_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011A3 RID: 4515 RVA: 0x0004F988 File Offset: 0x0004DB88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 735484, XrefRangeEnd = 735498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScreenSpaceShadows.NativeMethodInfoPtr_AddRenderPasses_Public_Virtual_Void_ScriptableRenderer_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011A4 RID: 4516 RVA: 0x0004FA08 File Offset: 0x0004DC08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 735498, XrefRangeEnd = 735502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScreenSpaceShadows.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060011A5 RID: 4517 RVA: 0x0004FA68 File Offset: 0x0004DC68
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 735517, RefRangeEnd = 735519, XrefRangeStart = 735502, XrefRangeEnd = 735517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool LoadMaterial()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScreenSpaceShadows.NativeMethodInfoPtr_LoadMaterial_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011A6 RID: 4518 RVA: 0x0004FAB8 File Offset: 0x0004DCB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 735519, XrefRangeEnd = 735526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScreenSpaceShadows()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScreenSpaceShadows>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScreenSpaceShadows.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011A7 RID: 4519 RVA: 0x0004FB04 File Offset: 0x0004DD04
		// Note: this type is marked as 'beforefieldinit'.
		static ScreenSpaceShadows()
		{
			Il2CppClassPointerStore<ScreenSpaceShadows>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "ScreenSpaceShadows");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScreenSpaceShadows>.NativeClassPtr);
			ScreenSpaceShadows.NativeFieldInfoPtr_m_Shader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceShadows>.NativeClassPtr, "m_Shader");
			ScreenSpaceShadows.NativeFieldInfoPtr_m_Settings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceShadows>.NativeClassPtr, "m_Settings");
			ScreenSpaceShadows.NativeFieldInfoPtr_m_Material = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceShadows>.NativeClassPtr, "m_Material");
			ScreenSpaceShadows.NativeFieldInfoPtr_m_SSShadowsPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceShadows>.NativeClassPtr, "m_SSShadowsPass");
			ScreenSpaceShadows.NativeFieldInfoPtr_m_SSShadowsPostPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceShadows>.NativeClassPtr, "m_SSShadowsPostPass");
			ScreenSpaceShadows.NativeFieldInfoPtr_k_ShaderName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceShadows>.NativeClassPtr, "k_ShaderName");
			ScreenSpaceShadows.NativeMethodInfoPtr_Create_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenSpaceShadows>.NativeClassPtr, 100664958);
			ScreenSpaceShadows.NativeMethodInfoPtr_AddRenderPasses_Public_Virtual_Void_ScriptableRenderer_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenSpaceShadows>.NativeClassPtr, 100664959);
			ScreenSpaceShadows.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenSpaceShadows>.NativeClassPtr, 100664960);
			ScreenSpaceShadows.NativeMethodInfoPtr_LoadMaterial_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenSpaceShadows>.NativeClassPtr, 100664961);
			ScreenSpaceShadows.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenSpaceShadows>.NativeClassPtr, 100664962);
		}

		// Token: 0x060011A8 RID: 4520 RVA: 0x00003F6C File Offset: 0x0000216C
		public ScreenSpaceShadows(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x060011A9 RID: 4521 RVA: 0x0004FC10 File Offset: 0x0004DE10
		// (set) Token: 0x060011AA RID: 4522 RVA: 0x0004FC44 File Offset: 0x0004DE44
		public unsafe Shader m_Shader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceShadows.NativeFieldInfoPtr_m_Shader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceShadows.NativeFieldInfoPtr_m_Shader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x060011AB RID: 4523 RVA: 0x0004FC6C File Offset: 0x0004DE6C
		// (set) Token: 0x060011AC RID: 4524 RVA: 0x0004FCA0 File Offset: 0x0004DEA0
		public unsafe ScreenSpaceShadowsSettings m_Settings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceShadows.NativeFieldInfoPtr_m_Settings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScreenSpaceShadowsSettings>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceShadows.NativeFieldInfoPtr_m_Settings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x060011AD RID: 4525 RVA: 0x0004FCC8 File Offset: 0x0004DEC8
		// (set) Token: 0x060011AE RID: 4526 RVA: 0x0004FCFC File Offset: 0x0004DEFC
		public unsafe Material m_Material
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceShadows.NativeFieldInfoPtr_m_Material);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceShadows.NativeFieldInfoPtr_m_Material), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x060011AF RID: 4527 RVA: 0x0004FD24 File Offset: 0x0004DF24
		// (set) Token: 0x060011B0 RID: 4528 RVA: 0x0004FD58 File Offset: 0x0004DF58
		public unsafe ScreenSpaceShadows.ScreenSpaceShadowsPass m_SSShadowsPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceShadows.NativeFieldInfoPtr_m_SSShadowsPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScreenSpaceShadows.ScreenSpaceShadowsPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceShadows.NativeFieldInfoPtr_m_SSShadowsPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x060011B1 RID: 4529 RVA: 0x0004FD80 File Offset: 0x0004DF80
		// (set) Token: 0x060011B2 RID: 4530 RVA: 0x0004FDB4 File Offset: 0x0004DFB4
		public unsafe ScreenSpaceShadows.ScreenSpaceShadowsPostPass m_SSShadowsPostPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceShadows.NativeFieldInfoPtr_m_SSShadowsPostPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScreenSpaceShadows.ScreenSpaceShadowsPostPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceShadows.NativeFieldInfoPtr_m_SSShadowsPostPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x060011B3 RID: 4531 RVA: 0x0004FDDC File Offset: 0x0004DFDC
		// (set) Token: 0x060011B4 RID: 4532 RVA: 0x0004FDFC File Offset: 0x0004DFFC
		public unsafe static string k_ShaderName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ScreenSpaceShadows.NativeFieldInfoPtr_k_ShaderName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScreenSpaceShadows.NativeFieldInfoPtr_k_ShaderName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000C9C RID: 3228
		private static readonly IntPtr NativeFieldInfoPtr_m_Shader;

		// Token: 0x04000C9D RID: 3229
		private static readonly IntPtr NativeFieldInfoPtr_m_Settings;

		// Token: 0x04000C9E RID: 3230
		private static readonly IntPtr NativeFieldInfoPtr_m_Material;

		// Token: 0x04000C9F RID: 3231
		private static readonly IntPtr NativeFieldInfoPtr_m_SSShadowsPass;

		// Token: 0x04000CA0 RID: 3232
		private static readonly IntPtr NativeFieldInfoPtr_m_SSShadowsPostPass;

		// Token: 0x04000CA1 RID: 3233
		private static readonly IntPtr NativeFieldInfoPtr_k_ShaderName;

		// Token: 0x04000CA2 RID: 3234
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Virtual_Void_0;

		// Token: 0x04000CA3 RID: 3235
		private static readonly IntPtr NativeMethodInfoPtr_AddRenderPasses_Public_Virtual_Void_ScriptableRenderer_byref_RenderingData_0;

		// Token: 0x04000CA4 RID: 3236
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0;

		// Token: 0x04000CA5 RID: 3237
		private static readonly IntPtr NativeMethodInfoPtr_LoadMaterial_Private_Boolean_0;

		// Token: 0x04000CA6 RID: 3238
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000135 RID: 309
		public class ScreenSpaceShadowsPass : ScriptableRenderPass
		{
			// Token: 0x060011B5 RID: 4533 RVA: 0x0004FE14 File Offset: 0x0004E014
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 735263, XrefRangeEnd = 735278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ScreenSpaceShadowsPass()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScreenSpaceShadows.ScreenSpaceShadowsPass>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScreenSpaceShadows.ScreenSpaceShadowsPass.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060011B6 RID: 4534 RVA: 0x0004FE60 File Offset: 0x0004E060
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 735278, XrefRangeEnd = 735300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Setup(ScreenSpaceShadowsSettings featureSettings, Material material)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(featureSettings);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScreenSpaceShadows.ScreenSpaceShadowsPass.NativeMethodInfoPtr_Setup_Internal_Boolean_ScreenSpaceShadowsSettings_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060011B7 RID: 4535 RVA: 0x0004FEE0 File Offset: 0x0004E0E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 735300, XrefRangeEnd = 735342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScreenSpaceShadows.ScreenSpaceShadowsPass.NativeMethodInfoPtr_OnCameraSetup_Public_Virtual_Void_CommandBuffer_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060011B8 RID: 4536 RVA: 0x0004FF60 File Offset: 0x0004E160
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 735342, XrefRangeEnd = 735413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScreenSpaceShadows.ScreenSpaceShadowsPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060011B9 RID: 4537 RVA: 0x0004FFD8 File Offset: 0x0004E1D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 735413, XrefRangeEnd = 735424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void OnCameraCleanup(CommandBuffer cmd)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScreenSpaceShadows.ScreenSpaceShadowsPass.NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060011BA RID: 4538 RVA: 0x0005003C File Offset: 0x0004E23C
			// Note: this type is marked as 'beforefieldinit'.
			static ScreenSpaceShadowsPass()
			{
				Il2CppClassPointerStore<ScreenSpaceShadows.ScreenSpaceShadowsPass>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ScreenSpaceShadows>.NativeClassPtr, "ScreenSpaceShadowsPass");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScreenSpaceShadows.ScreenSpaceShadowsPass>.NativeClassPtr);
				ScreenSpaceShadows.ScreenSpaceShadowsPass.NativeFieldInfoPtr_m_ProfilerTag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceShadows.ScreenSpaceShadowsPass>.NativeClassPtr, "m_ProfilerTag");
				ScreenSpaceShadows.ScreenSpaceShadowsPass.NativeFieldInfoPtr_m_ProfilingSampler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceShadows.ScreenSpaceShadowsPass>.NativeClassPtr, "m_ProfilingSampler");
				ScreenSpaceShadows.ScreenSpaceShadowsPass.NativeFieldInfoPtr_m_Material = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceShadows.ScreenSpaceShadowsPass>.NativeClassPtr, "m_Material");
				ScreenSpaceShadows.ScreenSpaceShadowsPass.NativeFieldInfoPtr_m_CurrentSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceShadows.ScreenSpaceShadowsPass>.NativeClassPtr, "m_CurrentSettings");
				ScreenSpaceShadows.ScreenSpaceShadowsPass.NativeFieldInfoPtr_m_RenderTextureDescriptor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceShadows.ScreenSpaceShadowsPass>.NativeClassPtr, "m_RenderTextureDescriptor");
				ScreenSpaceShadows.ScreenSpaceShadowsPass.NativeFieldInfoPtr_m_RenderTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceShadows.ScreenSpaceShadowsPass>.NativeClassPtr, "m_RenderTarget");
				ScreenSpaceShadows.ScreenSpaceShadowsPass.NativeFieldInfoPtr_k_SSShadowsTextureName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceShadows.ScreenSpaceShadowsPass>.NativeClassPtr, "k_SSShadowsTextureName");
				ScreenSpaceShadows.ScreenSpaceShadowsPass.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenSpaceShadows.ScreenSpaceShadowsPass>.NativeClassPtr, 100664963);
				ScreenSpaceShadows.ScreenSpaceShadowsPass.NativeMethodInfoPtr_Setup_Internal_Boolean_ScreenSpaceShadowsSettings_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenSpaceShadows.ScreenSpaceShadowsPass>.NativeClassPtr, 100664964);
				ScreenSpaceShadows.ScreenSpaceShadowsPass.NativeMethodInfoPtr_OnCameraSetup_Public_Virtual_Void_CommandBuffer_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenSpaceShadows.ScreenSpaceShadowsPass>.NativeClassPtr, 100664965);
				ScreenSpaceShadows.ScreenSpaceShadowsPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenSpaceShadows.ScreenSpaceShadowsPass>.NativeClassPtr, 100664966);
				ScreenSpaceShadows.ScreenSpaceShadowsPass.NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenSpaceShadows.ScreenSpaceShadowsPass>.NativeClassPtr, 100664967);
			}

			// Token: 0x060011BB RID: 4539 RVA: 0x00003854 File Offset: 0x00001A54
			public ScreenSpaceShadowsPass(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700062C RID: 1580
			// (get) Token: 0x060011BC RID: 4540 RVA: 0x00050158 File Offset: 0x0004E358
			// (set) Token: 0x060011BD RID: 4541 RVA: 0x00050178 File Offset: 0x0004E378
			public unsafe static string m_ProfilerTag
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ScreenSpaceShadows.ScreenSpaceShadowsPass.NativeFieldInfoPtr_m_ProfilerTag, (void*)(&intPtr));
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScreenSpaceShadows.ScreenSpaceShadowsPass.NativeFieldInfoPtr_m_ProfilerTag, IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700062D RID: 1581
			// (get) Token: 0x060011BE RID: 4542 RVA: 0x00050190 File Offset: 0x0004E390
			// (set) Token: 0x060011BF RID: 4543 RVA: 0x000501BB File Offset: 0x0004E3BB
			public unsafe static ProfilingSampler m_ProfilingSampler
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ScreenSpaceShadows.ScreenSpaceShadowsPass.NativeFieldInfoPtr_m_ProfilingSampler, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScreenSpaceShadows.ScreenSpaceShadowsPass.NativeFieldInfoPtr_m_ProfilingSampler, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700062E RID: 1582
			// (get) Token: 0x060011C0 RID: 4544 RVA: 0x000501D0 File Offset: 0x0004E3D0
			// (set) Token: 0x060011C1 RID: 4545 RVA: 0x00050204 File Offset: 0x0004E404
			public unsafe Material m_Material
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceShadows.ScreenSpaceShadowsPass.NativeFieldInfoPtr_m_Material);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceShadows.ScreenSpaceShadowsPass.NativeFieldInfoPtr_m_Material), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700062F RID: 1583
			// (get) Token: 0x060011C2 RID: 4546 RVA: 0x0005022C File Offset: 0x0004E42C
			// (set) Token: 0x060011C3 RID: 4547 RVA: 0x00050260 File Offset: 0x0004E460
			public unsafe ScreenSpaceShadowsSettings m_CurrentSettings
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceShadows.ScreenSpaceShadowsPass.NativeFieldInfoPtr_m_CurrentSettings);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScreenSpaceShadowsSettings>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceShadows.ScreenSpaceShadowsPass.NativeFieldInfoPtr_m_CurrentSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000630 RID: 1584
			// (get) Token: 0x060011C4 RID: 4548 RVA: 0x00050288 File Offset: 0x0004E488
			// (set) Token: 0x060011C5 RID: 4549 RVA: 0x000502B0 File Offset: 0x0004E4B0
			public unsafe RenderTextureDescriptor m_RenderTextureDescriptor
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceShadows.ScreenSpaceShadowsPass.NativeFieldInfoPtr_m_RenderTextureDescriptor);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceShadows.ScreenSpaceShadowsPass.NativeFieldInfoPtr_m_RenderTextureDescriptor)) = value;
				}
			}

			// Token: 0x17000631 RID: 1585
			// (get) Token: 0x060011C6 RID: 4550 RVA: 0x000502D4 File Offset: 0x0004E4D4
			// (set) Token: 0x060011C7 RID: 4551 RVA: 0x000502FC File Offset: 0x0004E4FC
			public unsafe RenderTargetHandle m_RenderTarget
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceShadows.ScreenSpaceShadowsPass.NativeFieldInfoPtr_m_RenderTarget);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceShadows.ScreenSpaceShadowsPass.NativeFieldInfoPtr_m_RenderTarget)) = value;
				}
			}

			// Token: 0x17000632 RID: 1586
			// (get) Token: 0x060011C8 RID: 4552 RVA: 0x00050320 File Offset: 0x0004E520
			// (set) Token: 0x060011C9 RID: 4553 RVA: 0x00050340 File Offset: 0x0004E540
			public unsafe static string k_SSShadowsTextureName
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ScreenSpaceShadows.ScreenSpaceShadowsPass.NativeFieldInfoPtr_k_SSShadowsTextureName, (void*)(&intPtr));
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScreenSpaceShadows.ScreenSpaceShadowsPass.NativeFieldInfoPtr_k_SSShadowsTextureName, IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000CA7 RID: 3239
			private static readonly IntPtr NativeFieldInfoPtr_m_ProfilerTag;

			// Token: 0x04000CA8 RID: 3240
			private static readonly IntPtr NativeFieldInfoPtr_m_ProfilingSampler;

			// Token: 0x04000CA9 RID: 3241
			private static readonly IntPtr NativeFieldInfoPtr_m_Material;

			// Token: 0x04000CAA RID: 3242
			private static readonly IntPtr NativeFieldInfoPtr_m_CurrentSettings;

			// Token: 0x04000CAB RID: 3243
			private static readonly IntPtr NativeFieldInfoPtr_m_RenderTextureDescriptor;

			// Token: 0x04000CAC RID: 3244
			private static readonly IntPtr NativeFieldInfoPtr_m_RenderTarget;

			// Token: 0x04000CAD RID: 3245
			private static readonly IntPtr NativeFieldInfoPtr_k_SSShadowsTextureName;

			// Token: 0x04000CAE RID: 3246
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

			// Token: 0x04000CAF RID: 3247
			private static readonly IntPtr NativeMethodInfoPtr_Setup_Internal_Boolean_ScreenSpaceShadowsSettings_Material_0;

			// Token: 0x04000CB0 RID: 3248
			private static readonly IntPtr NativeMethodInfoPtr_OnCameraSetup_Public_Virtual_Void_CommandBuffer_byref_RenderingData_0;

			// Token: 0x04000CB1 RID: 3249
			private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0;

			// Token: 0x04000CB2 RID: 3250
			private static readonly IntPtr NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0;
		}

		// Token: 0x02000136 RID: 310
		public class ScreenSpaceShadowsPostPass : ScriptableRenderPass
		{
			// Token: 0x060011CA RID: 4554 RVA: 0x00050358 File Offset: 0x0004E558
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 735424, XrefRangeEnd = 735426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScreenSpaceShadows.ScreenSpaceShadowsPostPass.NativeMethodInfoPtr_Configure_Public_Virtual_Void_CommandBuffer_RenderTextureDescriptor_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060011CB RID: 4555 RVA: 0x000503D0 File Offset: 0x0004E5D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 735426, XrefRangeEnd = 735458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScreenSpaceShadows.ScreenSpaceShadowsPostPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060011CC RID: 4556 RVA: 0x00050448 File Offset: 0x0004E648
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 735458, XrefRangeEnd = 735459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ScreenSpaceShadowsPostPass()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScreenSpaceShadows.ScreenSpaceShadowsPostPass>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScreenSpaceShadows.ScreenSpaceShadowsPostPass.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060011CD RID: 4557 RVA: 0x00050494 File Offset: 0x0004E694
			// Note: this type is marked as 'beforefieldinit'.
			static ScreenSpaceShadowsPostPass()
			{
				Il2CppClassPointerStore<ScreenSpaceShadows.ScreenSpaceShadowsPostPass>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ScreenSpaceShadows>.NativeClassPtr, "ScreenSpaceShadowsPostPass");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScreenSpaceShadows.ScreenSpaceShadowsPostPass>.NativeClassPtr);
				ScreenSpaceShadows.ScreenSpaceShadowsPostPass.NativeFieldInfoPtr_m_ProfilerTag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceShadows.ScreenSpaceShadowsPostPass>.NativeClassPtr, "m_ProfilerTag");
				ScreenSpaceShadows.ScreenSpaceShadowsPostPass.NativeFieldInfoPtr_m_ProfilingSampler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceShadows.ScreenSpaceShadowsPostPass>.NativeClassPtr, "m_ProfilingSampler");
				ScreenSpaceShadows.ScreenSpaceShadowsPostPass.NativeMethodInfoPtr_Configure_Public_Virtual_Void_CommandBuffer_RenderTextureDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenSpaceShadows.ScreenSpaceShadowsPostPass>.NativeClassPtr, 100664969);
				ScreenSpaceShadows.ScreenSpaceShadowsPostPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenSpaceShadows.ScreenSpaceShadowsPostPass>.NativeClassPtr, 100664970);
				ScreenSpaceShadows.ScreenSpaceShadowsPostPass.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenSpaceShadows.ScreenSpaceShadowsPostPass>.NativeClassPtr, 100664971);
			}

			// Token: 0x060011CE RID: 4558 RVA: 0x00003854 File Offset: 0x00001A54
			public ScreenSpaceShadowsPostPass(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000633 RID: 1587
			// (get) Token: 0x060011CF RID: 4559 RVA: 0x00050524 File Offset: 0x0004E724
			// (set) Token: 0x060011D0 RID: 4560 RVA: 0x00050544 File Offset: 0x0004E744
			public unsafe static string m_ProfilerTag
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ScreenSpaceShadows.ScreenSpaceShadowsPostPass.NativeFieldInfoPtr_m_ProfilerTag, (void*)(&intPtr));
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScreenSpaceShadows.ScreenSpaceShadowsPostPass.NativeFieldInfoPtr_m_ProfilerTag, IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000634 RID: 1588
			// (get) Token: 0x060011D1 RID: 4561 RVA: 0x0005055C File Offset: 0x0004E75C
			// (set) Token: 0x060011D2 RID: 4562 RVA: 0x00050587 File Offset: 0x0004E787
			public unsafe static ProfilingSampler m_ProfilingSampler
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ScreenSpaceShadows.ScreenSpaceShadowsPostPass.NativeFieldInfoPtr_m_ProfilingSampler, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScreenSpaceShadows.ScreenSpaceShadowsPostPass.NativeFieldInfoPtr_m_ProfilingSampler, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000CB3 RID: 3251
			private static readonly IntPtr NativeFieldInfoPtr_m_ProfilerTag;

			// Token: 0x04000CB4 RID: 3252
			private static readonly IntPtr NativeFieldInfoPtr_m_ProfilingSampler;

			// Token: 0x04000CB5 RID: 3253
			private static readonly IntPtr NativeMethodInfoPtr_Configure_Public_Virtual_Void_CommandBuffer_RenderTextureDescriptor_0;

			// Token: 0x04000CB6 RID: 3254
			private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0;

			// Token: 0x04000CB7 RID: 3255
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
