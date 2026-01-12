using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Rendering;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x0200003C RID: 60
	public sealed class RendererListDesc : ValueType
	{
		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000317 RID: 791 RVA: 0x0000EC64 File Offset: 0x0000CE64
		// (set) Token: 0x06000318 RID: 792 RVA: 0x0000ECBC File Offset: 0x0000CEBC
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
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererListDesc.NativeMethodInfoPtr_set_cullingResult_Private_set_Void_CullingResults_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000319 RID: 793 RVA: 0x0000ED18 File Offset: 0x0000CF18
		// (set) Token: 0x0600031A RID: 794 RVA: 0x0000ED74 File Offset: 0x0000CF74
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererListDesc.NativeMethodInfoPtr_set_camera_Internal_set_Void_Camera_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x0600031B RID: 795 RVA: 0x0000EDD4 File Offset: 0x0000CFD4
		// (set) Token: 0x0600031C RID: 796 RVA: 0x0000EE2C File Offset: 0x0000D02C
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
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererListDesc.NativeMethodInfoPtr_set_passName_Private_set_Void_ShaderTagId_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x0600031D RID: 797 RVA: 0x0000EE88 File Offset: 0x0000D088
		// (set) Token: 0x0600031E RID: 798 RVA: 0x0000EEE4 File Offset: 0x0000D0E4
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererListDesc.NativeMethodInfoPtr_set_passNames_Private_set_Void_Il2CppStructArray_1_ShaderTagId_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600031F RID: 799 RVA: 0x0000EF44 File Offset: 0x0000D144
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924219, XrefRangeEnd = 924222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RendererListDesc(ShaderTagId passName, CullingResults cullingResult, Camera camera)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RendererListDesc>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref passName;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cullingResult;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererListDesc.NativeMethodInfoPtr__ctor_Public_Void_ShaderTagId_CullingResults_Camera_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000320 RID: 800 RVA: 0x0000EFD4 File Offset: 0x0000D1D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924222, XrefRangeEnd = 924227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RendererListDesc(Il2CppStructArray<ShaderTagId> passNames, CullingResults cullingResult, Camera camera)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RendererListDesc>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(passNames);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cullingResult;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererListDesc.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_ShaderTagId_CullingResults_Camera_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000321 RID: 801 RVA: 0x0000F068 File Offset: 0x0000D268
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 924234, RefRangeEnd = 924235, XrefRangeStart = 924227, XrefRangeEnd = 924234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsValid()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererListDesc.NativeMethodInfoPtr_IsValid_Public_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000322 RID: 802 RVA: 0x0000F0C0 File Offset: 0x0000D2C0
		// Note: this type is marked as 'beforefieldinit'.
		static RendererListDesc()
		{
			Il2CppClassPointerStore<RendererListDesc>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering", "RendererListDesc");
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
			RendererListDesc.NativeMethodInfoPtr_get_cullingResult_Internal_get_CullingResults_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererListDesc>.NativeClassPtr, 100663541);
			RendererListDesc.NativeMethodInfoPtr_set_cullingResult_Private_set_Void_CullingResults_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererListDesc>.NativeClassPtr, 100663542);
			RendererListDesc.NativeMethodInfoPtr_get_camera_Internal_get_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererListDesc>.NativeClassPtr, 100663543);
			RendererListDesc.NativeMethodInfoPtr_set_camera_Internal_set_Void_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererListDesc>.NativeClassPtr, 100663544);
			RendererListDesc.NativeMethodInfoPtr_get_passName_Internal_get_ShaderTagId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererListDesc>.NativeClassPtr, 100663545);
			RendererListDesc.NativeMethodInfoPtr_set_passName_Private_set_Void_ShaderTagId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererListDesc>.NativeClassPtr, 100663546);
			RendererListDesc.NativeMethodInfoPtr_get_passNames_Internal_get_Il2CppStructArray_1_ShaderTagId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererListDesc>.NativeClassPtr, 100663547);
			RendererListDesc.NativeMethodInfoPtr_set_passNames_Private_set_Void_Il2CppStructArray_1_ShaderTagId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererListDesc>.NativeClassPtr, 100663548);
			RendererListDesc.NativeMethodInfoPtr__ctor_Public_Void_ShaderTagId_CullingResults_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererListDesc>.NativeClassPtr, 100663549);
			RendererListDesc.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_ShaderTagId_CullingResults_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererListDesc>.NativeClassPtr, 100663550);
			RendererListDesc.NativeMethodInfoPtr_IsValid_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererListDesc>.NativeClassPtr, 100663551);
		}

		// Token: 0x06000323 RID: 803 RVA: 0x0000415B File Offset: 0x0000235B
		public RendererListDesc(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000324 RID: 804 RVA: 0x0000F2BC File Offset: 0x0000D4BC
		public RendererListDesc()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RendererListDesc>.NativeClassPtr))
		{
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000325 RID: 805 RVA: 0x0000F2D0 File Offset: 0x0000D4D0
		// (set) Token: 0x06000326 RID: 806 RVA: 0x0000F2F8 File Offset: 0x0000D4F8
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

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000327 RID: 807 RVA: 0x0000F31C File Offset: 0x0000D51C
		// (set) Token: 0x06000328 RID: 808 RVA: 0x0000F344 File Offset: 0x0000D544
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

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000329 RID: 809 RVA: 0x0000F368 File Offset: 0x0000D568
		// (set) Token: 0x0600032A RID: 810 RVA: 0x0000F390 File Offset: 0x0000D590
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

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x0600032B RID: 811 RVA: 0x0000F3B4 File Offset: 0x0000D5B4
		// (set) Token: 0x0600032C RID: 812 RVA: 0x0000F3E8 File Offset: 0x0000D5E8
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

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x0600032D RID: 813 RVA: 0x0000F410 File Offset: 0x0000D610
		// (set) Token: 0x0600032E RID: 814 RVA: 0x0000F444 File Offset: 0x0000D644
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

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x0600032F RID: 815 RVA: 0x0000F46C File Offset: 0x0000D66C
		// (set) Token: 0x06000330 RID: 816 RVA: 0x0000F494 File Offset: 0x0000D694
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

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000331 RID: 817 RVA: 0x0000F4B8 File Offset: 0x0000D6B8
		// (set) Token: 0x06000332 RID: 818 RVA: 0x0000F4E0 File Offset: 0x0000D6E0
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

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000333 RID: 819 RVA: 0x0000F504 File Offset: 0x0000D704
		// (set) Token: 0x06000334 RID: 820 RVA: 0x0000F52C File Offset: 0x0000D72C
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

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000335 RID: 821 RVA: 0x0000F550 File Offset: 0x0000D750
		// (set) Token: 0x06000336 RID: 822 RVA: 0x0000F578 File Offset: 0x0000D778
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

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000337 RID: 823 RVA: 0x0000F59C File Offset: 0x0000D79C
		// (set) Token: 0x06000338 RID: 824 RVA: 0x0000F5D0 File Offset: 0x0000D7D0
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

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000339 RID: 825 RVA: 0x0000F5F8 File Offset: 0x0000D7F8
		// (set) Token: 0x0600033A RID: 826 RVA: 0x0000F620 File Offset: 0x0000D820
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

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x0600033B RID: 827 RVA: 0x0000F644 File Offset: 0x0000D844
		// (set) Token: 0x0600033C RID: 828 RVA: 0x0000F678 File Offset: 0x0000D878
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

		// Token: 0x04000247 RID: 583
		private static readonly IntPtr NativeFieldInfoPtr_sortingCriteria;

		// Token: 0x04000248 RID: 584
		private static readonly IntPtr NativeFieldInfoPtr_rendererConfiguration;

		// Token: 0x04000249 RID: 585
		private static readonly IntPtr NativeFieldInfoPtr_renderQueueRange;

		// Token: 0x0400024A RID: 586
		private static readonly IntPtr NativeFieldInfoPtr_stateBlock;

		// Token: 0x0400024B RID: 587
		private static readonly IntPtr NativeFieldInfoPtr_overrideMaterial;

		// Token: 0x0400024C RID: 588
		private static readonly IntPtr NativeFieldInfoPtr_excludeObjectMotionVectors;

		// Token: 0x0400024D RID: 589
		private static readonly IntPtr NativeFieldInfoPtr_layerMask;

		// Token: 0x0400024E RID: 590
		private static readonly IntPtr NativeFieldInfoPtr_overrideMaterialPassIndex;

		// Token: 0x0400024F RID: 591
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_CullingResults_0;

		// Token: 0x04000250 RID: 592
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Camera_0;

		// Token: 0x04000251 RID: 593
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ShaderTagId_0;

		// Token: 0x04000252 RID: 594
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_ShaderTagId_0;

		// Token: 0x04000253 RID: 595
		private static readonly IntPtr NativeMethodInfoPtr_get_cullingResult_Internal_get_CullingResults_0;

		// Token: 0x04000254 RID: 596
		private static readonly IntPtr NativeMethodInfoPtr_set_cullingResult_Private_set_Void_CullingResults_0;

		// Token: 0x04000255 RID: 597
		private static readonly IntPtr NativeMethodInfoPtr_get_camera_Internal_get_Camera_0;

		// Token: 0x04000256 RID: 598
		private static readonly IntPtr NativeMethodInfoPtr_set_camera_Internal_set_Void_Camera_0;

		// Token: 0x04000257 RID: 599
		private static readonly IntPtr NativeMethodInfoPtr_get_passName_Internal_get_ShaderTagId_0;

		// Token: 0x04000258 RID: 600
		private static readonly IntPtr NativeMethodInfoPtr_set_passName_Private_set_Void_ShaderTagId_0;

		// Token: 0x04000259 RID: 601
		private static readonly IntPtr NativeMethodInfoPtr_get_passNames_Internal_get_Il2CppStructArray_1_ShaderTagId_0;

		// Token: 0x0400025A RID: 602
		private static readonly IntPtr NativeMethodInfoPtr_set_passNames_Private_set_Void_Il2CppStructArray_1_ShaderTagId_0;

		// Token: 0x0400025B RID: 603
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ShaderTagId_CullingResults_Camera_0;

		// Token: 0x0400025C RID: 604
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_ShaderTagId_CullingResults_Camera_0;

		// Token: 0x0400025D RID: 605
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Public_Boolean_0;
	}
}
