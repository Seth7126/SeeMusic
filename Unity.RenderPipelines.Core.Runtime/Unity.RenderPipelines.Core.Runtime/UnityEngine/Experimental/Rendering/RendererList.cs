using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Rendering;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x0200003B RID: 59
	public sealed class RendererList : ValueType
	{
		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000303 RID: 771 RVA: 0x0000E834 File Offset: 0x0000CA34
		// (set) Token: 0x06000304 RID: 772 RVA: 0x0000E88C File Offset: 0x0000CA8C
		public unsafe bool isValid
		{
			[CallerCount(32)]
			[CachedScanResults(RefRangeStart = 576869, RefRangeEnd = 576901, XrefRangeStart = 576869, XrefRangeEnd = 576901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererList.NativeMethodInfoPtr_get_isValid_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererList.NativeMethodInfoPtr_set_isValid_Private_set_Void_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000305 RID: 773 RVA: 0x0000E8E8 File Offset: 0x0000CAE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924179, XrefRangeEnd = 924219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RendererList Create([In] ref RendererListDesc desc)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(desc);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererList.NativeMethodInfoPtr_Create_Public_Static_RendererList_byref_RendererListDesc_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new RendererList(intPtr);
			}
		}

		// Token: 0x06000306 RID: 774 RVA: 0x0000E93C File Offset: 0x0000CB3C
		// Note: this type is marked as 'beforefieldinit'.
		static RendererList()
		{
			Il2CppClassPointerStore<RendererList>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering", "RendererList");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RendererList>.NativeClassPtr);
			RendererList.NativeFieldInfoPtr_s_EmptyName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererList>.NativeClassPtr, "s_EmptyName");
			RendererList.NativeFieldInfoPtr_nullRendererList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererList>.NativeClassPtr, "nullRendererList");
			RendererList.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererList>.NativeClassPtr, "<isValid>k__BackingField");
			RendererList.NativeFieldInfoPtr_cullingResult = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererList>.NativeClassPtr, "cullingResult");
			RendererList.NativeFieldInfoPtr_drawSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererList>.NativeClassPtr, "drawSettings");
			RendererList.NativeFieldInfoPtr_filteringSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererList>.NativeClassPtr, "filteringSettings");
			RendererList.NativeFieldInfoPtr_stateBlock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererList>.NativeClassPtr, "stateBlock");
			RendererList.NativeMethodInfoPtr_get_isValid_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererList>.NativeClassPtr, 100663537);
			RendererList.NativeMethodInfoPtr_set_isValid_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererList>.NativeClassPtr, 100663538);
			RendererList.NativeMethodInfoPtr_Create_Public_Static_RendererList_byref_RendererListDesc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererList>.NativeClassPtr, 100663539);
		}

		// Token: 0x06000307 RID: 775 RVA: 0x0000415B File Offset: 0x0000235B
		public RendererList(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000308 RID: 776 RVA: 0x0000EA34 File Offset: 0x0000CC34
		public RendererList()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RendererList>.NativeClassPtr))
		{
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000309 RID: 777 RVA: 0x0000EA48 File Offset: 0x0000CC48
		// (set) Token: 0x0600030A RID: 778 RVA: 0x0000EA66 File Offset: 0x0000CC66
		public unsafe static ShaderTagId s_EmptyName
		{
			get
			{
				ShaderTagId shaderTagId;
				IL2CPP.il2cpp_field_static_get_value(RendererList.NativeFieldInfoPtr_s_EmptyName, (void*)(&shaderTagId));
				return shaderTagId;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RendererList.NativeFieldInfoPtr_s_EmptyName, (void*)(&value));
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x0600030B RID: 779 RVA: 0x0000EA78 File Offset: 0x0000CC78
		// (set) Token: 0x0600030C RID: 780 RVA: 0x0000EABB File Offset: 0x0000CCBB
		public unsafe static RendererList nullRendererList
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<RendererList>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(RendererList.NativeFieldInfoPtr_nullRendererList, intPtr);
				return new RendererList(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RendererList>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RendererList.NativeFieldInfoPtr_nullRendererList, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x0600030D RID: 781 RVA: 0x0000EAD8 File Offset: 0x0000CCD8
		// (set) Token: 0x0600030E RID: 782 RVA: 0x0000EB00 File Offset: 0x0000CD00
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererList.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererList.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x0600030F RID: 783 RVA: 0x0000EB24 File Offset: 0x0000CD24
		// (set) Token: 0x06000310 RID: 784 RVA: 0x0000EB4C File Offset: 0x0000CD4C
		public unsafe CullingResults cullingResult
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererList.NativeFieldInfoPtr_cullingResult);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererList.NativeFieldInfoPtr_cullingResult)) = value;
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000311 RID: 785 RVA: 0x0000EB70 File Offset: 0x0000CD70
		// (set) Token: 0x06000312 RID: 786 RVA: 0x0000EB98 File Offset: 0x0000CD98
		public unsafe DrawingSettings drawSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererList.NativeFieldInfoPtr_drawSettings);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererList.NativeFieldInfoPtr_drawSettings)) = value;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000313 RID: 787 RVA: 0x0000EBBC File Offset: 0x0000CDBC
		// (set) Token: 0x06000314 RID: 788 RVA: 0x0000EBE4 File Offset: 0x0000CDE4
		public unsafe FilteringSettings filteringSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererList.NativeFieldInfoPtr_filteringSettings);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererList.NativeFieldInfoPtr_filteringSettings)) = value;
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000315 RID: 789 RVA: 0x0000EC08 File Offset: 0x0000CE08
		// (set) Token: 0x06000316 RID: 790 RVA: 0x0000EC3C File Offset: 0x0000CE3C
		public unsafe Nullable<RenderStateBlock> stateBlock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererList.NativeFieldInfoPtr_stateBlock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<RenderStateBlock>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererList.NativeFieldInfoPtr_stateBlock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400023D RID: 573
		private static readonly IntPtr NativeFieldInfoPtr_s_EmptyName;

		// Token: 0x0400023E RID: 574
		private static readonly IntPtr NativeFieldInfoPtr_nullRendererList;

		// Token: 0x0400023F RID: 575
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04000240 RID: 576
		private static readonly IntPtr NativeFieldInfoPtr_cullingResult;

		// Token: 0x04000241 RID: 577
		private static readonly IntPtr NativeFieldInfoPtr_drawSettings;

		// Token: 0x04000242 RID: 578
		private static readonly IntPtr NativeFieldInfoPtr_filteringSettings;

		// Token: 0x04000243 RID: 579
		private static readonly IntPtr NativeFieldInfoPtr_stateBlock;

		// Token: 0x04000244 RID: 580
		private static readonly IntPtr NativeMethodInfoPtr_get_isValid_Public_get_Boolean_0;

		// Token: 0x04000245 RID: 581
		private static readonly IntPtr NativeMethodInfoPtr_set_isValid_Private_set_Void_Boolean_0;

		// Token: 0x04000246 RID: 582
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_RendererList_byref_RendererListDesc_0;
	}
}
