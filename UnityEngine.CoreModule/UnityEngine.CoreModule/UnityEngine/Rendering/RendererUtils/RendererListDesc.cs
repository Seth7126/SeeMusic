using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.RendererUtils
{
	// Token: 0x0200091A RID: 2330
	public sealed class RendererListDesc : ValueType
	{
		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x060031A5 RID: 12709 RVA: 0x000A088C File Offset: 0x0009EA8C
		// (set) Token: 0x060031C5 RID: 12741 RVA: 0x0000386C File Offset: 0x00001A6C
		public unsafe CullingResults cullingResult
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererListDesc.NativeMethodInfoPtr_get_cullingResult_Internal_get_CullingResults_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x060031A6 RID: 12710 RVA: 0x000A08E4 File Offset: 0x0009EAE4
		// (set) Token: 0x060031C6 RID: 12742 RVA: 0x0000386C File Offset: 0x00001A6C
		public unsafe Camera camera
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererListDesc.NativeMethodInfoPtr_get_camera_Internal_get_Camera_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr3) : null;
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x060031A7 RID: 12711 RVA: 0x000A0940 File Offset: 0x0009EB40
		// (set) Token: 0x060031C7 RID: 12743 RVA: 0x0000386C File Offset: 0x00001A6C
		public unsafe ShaderTagId passName
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererListDesc.NativeMethodInfoPtr_get_passName_Internal_get_ShaderTagId_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x060031A8 RID: 12712 RVA: 0x000A0998 File Offset: 0x0009EB98
		// (set) Token: 0x060031C8 RID: 12744 RVA: 0x0000386C File Offset: 0x00001A6C
		public unsafe Il2CppStructArray<ShaderTagId> passNames
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererListDesc.NativeMethodInfoPtr_get_passNames_Internal_get_Il2CppStructArray_1_ShaderTagId_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<ShaderTagId>>(intPtr3) : null;
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x060031A9 RID: 12713 RVA: 0x000A09F4 File Offset: 0x0009EBF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845212, RefRangeEnd = 845213, XrefRangeStart = 845207, XrefRangeEnd = 845212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsValid()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererListDesc.NativeMethodInfoPtr_IsValid_Public_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060031AA RID: 12714 RVA: 0x000A0A4C File Offset: 0x0009EC4C
		// Note: this type is marked as 'beforefieldinit'.
		static RendererListDesc()
		{
			Il2CppClassPointerStore<RendererListDesc>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering.RendererUtils", "RendererListDesc");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RendererListDesc>.NativeClassPtr);
			RendererListDesc.NativeFieldInfoPtr_sortingCriteria = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererListDesc>.NativeClassPtr, "sortingCriteria");
			RendererListDesc.NativeFieldInfoPtr_rendererConfiguration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererListDesc>.NativeClassPtr, "rendererConfiguration");
			RendererListDesc.NativeFieldInfoPtr_renderQueueRange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererListDesc>.NativeClassPtr, "renderQueueRange");
			RendererListDesc.NativeFieldInfoPtr_stateBlock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererListDesc>.NativeClassPtr, "stateBlock");
			RendererListDesc.NativeFieldInfoPtr_overrideMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererListDesc>.NativeClassPtr, "overrideMaterial");
			RendererListDesc.NativeFieldInfoPtr_excludeObjectMotionVectors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererListDesc>.NativeClassPtr, "excludeObjectMotionVectors");
			RendererListDesc.NativeFieldInfoPtr_layerMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererListDesc>.NativeClassPtr, "layerMask");
			RendererListDesc.NativeFieldInfoPtr_overrideMaterialPassIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererListDesc>.NativeClassPtr, "overrideMaterialPassIndex");
			RendererListDesc.NativeFieldInfoPtr_field_Private_CullingResults_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererListDesc>.NativeClassPtr, "<cullingResult>k__BackingField");
			RendererListDesc.NativeFieldInfoPtr_field_Private_Camera_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererListDesc>.NativeClassPtr, "<camera>k__BackingField");
			RendererListDesc.NativeFieldInfoPtr_field_Private_ShaderTagId_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererListDesc>.NativeClassPtr, "<passName>k__BackingField");
			RendererListDesc.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_ShaderTagId_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererListDesc>.NativeClassPtr, "<passNames>k__BackingField");
			RendererListDesc.NativeMethodInfoPtr_get_cullingResult_Internal_get_CullingResults_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererListDesc>.NativeClassPtr, 100666971);
			RendererListDesc.NativeMethodInfoPtr_get_camera_Internal_get_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererListDesc>.NativeClassPtr, 100666972);
			RendererListDesc.NativeMethodInfoPtr_get_passName_Internal_get_ShaderTagId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererListDesc>.NativeClassPtr, 100666973);
			RendererListDesc.NativeMethodInfoPtr_get_passNames_Internal_get_Il2CppStructArray_1_ShaderTagId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererListDesc>.NativeClassPtr, 100666974);
			RendererListDesc.NativeMethodInfoPtr_IsValid_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererListDesc>.NativeClassPtr, 100666975);
		}

		// Token: 0x060031AB RID: 12715 RVA: 0x00004B12 File Offset: 0x00002D12
		public RendererListDesc(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060031AC RID: 12716 RVA: 0x000A0BD0 File Offset: 0x0009EDD0
		public RendererListDesc()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RendererListDesc>.NativeClassPtr))
		{
		}

		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x060031AD RID: 12717 RVA: 0x000A0BE4 File Offset: 0x0009EDE4
		// (set) Token: 0x060031AE RID: 12718 RVA: 0x000A0C0C File Offset: 0x0009EE0C
		public unsafe SortingCriteria sortingCriteria
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererListDesc.NativeFieldInfoPtr_sortingCriteria);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererListDesc.NativeFieldInfoPtr_sortingCriteria)) = value;
			}
		}

		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x060031AF RID: 12719 RVA: 0x000A0C30 File Offset: 0x0009EE30
		// (set) Token: 0x060031B0 RID: 12720 RVA: 0x000A0C58 File Offset: 0x0009EE58
		public unsafe PerObjectData rendererConfiguration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererListDesc.NativeFieldInfoPtr_rendererConfiguration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererListDesc.NativeFieldInfoPtr_rendererConfiguration)) = value;
			}
		}

		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x060031B1 RID: 12721 RVA: 0x000A0C7C File Offset: 0x0009EE7C
		// (set) Token: 0x060031B2 RID: 12722 RVA: 0x000A0CA4 File Offset: 0x0009EEA4
		public unsafe RenderQueueRange renderQueueRange
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererListDesc.NativeFieldInfoPtr_renderQueueRange);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererListDesc.NativeFieldInfoPtr_renderQueueRange)) = value;
			}
		}

		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x060031B3 RID: 12723 RVA: 0x000A0CC8 File Offset: 0x0009EEC8
		// (set) Token: 0x060031B4 RID: 12724 RVA: 0x000A0CFC File Offset: 0x0009EEFC
		public unsafe Nullable<RenderStateBlock> stateBlock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererListDesc.NativeFieldInfoPtr_stateBlock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<RenderStateBlock>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererListDesc.NativeFieldInfoPtr_stateBlock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x060031B5 RID: 12725 RVA: 0x000A0D24 File Offset: 0x0009EF24
		// (set) Token: 0x060031B6 RID: 12726 RVA: 0x000A0D58 File Offset: 0x0009EF58
		public unsafe Material overrideMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererListDesc.NativeFieldInfoPtr_overrideMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererListDesc.NativeFieldInfoPtr_overrideMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x060031B7 RID: 12727 RVA: 0x000A0D80 File Offset: 0x0009EF80
		// (set) Token: 0x060031B8 RID: 12728 RVA: 0x000A0DA8 File Offset: 0x0009EFA8
		public unsafe bool excludeObjectMotionVectors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererListDesc.NativeFieldInfoPtr_excludeObjectMotionVectors);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererListDesc.NativeFieldInfoPtr_excludeObjectMotionVectors)) = value;
			}
		}

		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x060031B9 RID: 12729 RVA: 0x000A0DCC File Offset: 0x0009EFCC
		// (set) Token: 0x060031BA RID: 12730 RVA: 0x000A0DF4 File Offset: 0x0009EFF4
		public unsafe int layerMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererListDesc.NativeFieldInfoPtr_layerMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererListDesc.NativeFieldInfoPtr_layerMask)) = value;
			}
		}

		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x060031BB RID: 12731 RVA: 0x000A0E18 File Offset: 0x0009F018
		// (set) Token: 0x060031BC RID: 12732 RVA: 0x000A0E40 File Offset: 0x0009F040
		public unsafe int overrideMaterialPassIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererListDesc.NativeFieldInfoPtr_overrideMaterialPassIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererListDesc.NativeFieldInfoPtr_overrideMaterialPassIndex)) = value;
			}
		}

		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x060031BD RID: 12733 RVA: 0x000A0E64 File Offset: 0x0009F064
		// (set) Token: 0x060031BE RID: 12734 RVA: 0x000A0E8C File Offset: 0x0009F08C
		public unsafe CullingResults field_Private_CullingResults_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererListDesc.NativeFieldInfoPtr_field_Private_CullingResults_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererListDesc.NativeFieldInfoPtr_field_Private_CullingResults_0)) = value;
			}
		}

		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x060031BF RID: 12735 RVA: 0x000A0EB0 File Offset: 0x0009F0B0
		// (set) Token: 0x060031C0 RID: 12736 RVA: 0x000A0EE4 File Offset: 0x0009F0E4
		public unsafe Camera field_Private_Camera_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererListDesc.NativeFieldInfoPtr_field_Private_Camera_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererListDesc.NativeFieldInfoPtr_field_Private_Camera_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x060031C1 RID: 12737 RVA: 0x000A0F0C File Offset: 0x0009F10C
		// (set) Token: 0x060031C2 RID: 12738 RVA: 0x000A0F34 File Offset: 0x0009F134
		public unsafe ShaderTagId field_Private_ShaderTagId_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererListDesc.NativeFieldInfoPtr_field_Private_ShaderTagId_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererListDesc.NativeFieldInfoPtr_field_Private_ShaderTagId_0)) = value;
			}
		}

		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x060031C3 RID: 12739 RVA: 0x000A0F58 File Offset: 0x0009F158
		// (set) Token: 0x060031C4 RID: 12740 RVA: 0x000A0F8C File Offset: 0x0009F18C
		public unsafe Il2CppStructArray<ShaderTagId> field_Private_Il2CppStructArray_1_ShaderTagId_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererListDesc.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_ShaderTagId_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<ShaderTagId>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererListDesc.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_ShaderTagId_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001F85 RID: 8069
		private static readonly IntPtr NativeFieldInfoPtr_sortingCriteria;

		// Token: 0x04001F86 RID: 8070
		private static readonly IntPtr NativeFieldInfoPtr_rendererConfiguration;

		// Token: 0x04001F87 RID: 8071
		private static readonly IntPtr NativeFieldInfoPtr_renderQueueRange;

		// Token: 0x04001F88 RID: 8072
		private static readonly IntPtr NativeFieldInfoPtr_stateBlock;

		// Token: 0x04001F89 RID: 8073
		private static readonly IntPtr NativeFieldInfoPtr_overrideMaterial;

		// Token: 0x04001F8A RID: 8074
		private static readonly IntPtr NativeFieldInfoPtr_excludeObjectMotionVectors;

		// Token: 0x04001F8B RID: 8075
		private static readonly IntPtr NativeFieldInfoPtr_layerMask;

		// Token: 0x04001F8C RID: 8076
		private static readonly IntPtr NativeFieldInfoPtr_overrideMaterialPassIndex;

		// Token: 0x04001F8D RID: 8077
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_CullingResults_0;

		// Token: 0x04001F8E RID: 8078
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Camera_0;

		// Token: 0x04001F8F RID: 8079
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ShaderTagId_0;

		// Token: 0x04001F90 RID: 8080
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_ShaderTagId_0;

		// Token: 0x04001F91 RID: 8081
		private static readonly IntPtr NativeMethodInfoPtr_get_cullingResult_Internal_get_CullingResults_0;

		// Token: 0x04001F92 RID: 8082
		private static readonly IntPtr NativeMethodInfoPtr_get_camera_Internal_get_Camera_0;

		// Token: 0x04001F93 RID: 8083
		private static readonly IntPtr NativeMethodInfoPtr_get_passName_Internal_get_ShaderTagId_0;

		// Token: 0x04001F94 RID: 8084
		private static readonly IntPtr NativeMethodInfoPtr_get_passNames_Internal_get_Il2CppStructArray_1_ShaderTagId_0;

		// Token: 0x04001F95 RID: 8085
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Public_Boolean_0;
	}
}
