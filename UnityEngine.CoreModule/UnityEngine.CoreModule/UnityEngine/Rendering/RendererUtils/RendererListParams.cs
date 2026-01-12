using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.RendererUtils
{
	// Token: 0x0200091B RID: 2331
	public sealed class RendererListParams : ValueType
	{
		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x060031DC RID: 12764 RVA: 0x0000386C File Offset: 0x00001A6C
		// (set) Token: 0x060031C9 RID: 12745 RVA: 0x000A0FB4 File Offset: 0x0009F1B4
		public unsafe bool isValid
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererListParams.NativeMethodInfoPtr_set_isValid_Private_set_Void_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060031CA RID: 12746 RVA: 0x000A1010 File Offset: 0x0009F210
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845264, RefRangeEnd = 845265, XrefRangeStart = 845213, XrefRangeEnd = 845264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RendererListParams Create([In] ref RendererListDesc desc)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(desc);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererListParams.NativeMethodInfoPtr_Create_Internal_Static_RendererListParams_byref_RendererListDesc_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new RendererListParams(intPtr);
			}
		}

		// Token: 0x060031CB RID: 12747 RVA: 0x000A1064 File Offset: 0x0009F264
		// Note: this type is marked as 'beforefieldinit'.
		static RendererListParams()
		{
			Il2CppClassPointerStore<RendererListParams>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering.RendererUtils", "RendererListParams");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RendererListParams>.NativeClassPtr);
			RendererListParams.NativeFieldInfoPtr_s_EmptyName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererListParams>.NativeClassPtr, "s_EmptyName");
			RendererListParams.NativeFieldInfoPtr_nullRendererList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererListParams>.NativeClassPtr, "nullRendererList");
			RendererListParams.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererListParams>.NativeClassPtr, "<isValid>k__BackingField");
			RendererListParams.NativeFieldInfoPtr_cullingResult = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererListParams>.NativeClassPtr, "cullingResult");
			RendererListParams.NativeFieldInfoPtr_drawSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererListParams>.NativeClassPtr, "drawSettings");
			RendererListParams.NativeFieldInfoPtr_filteringSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererListParams>.NativeClassPtr, "filteringSettings");
			RendererListParams.NativeFieldInfoPtr_stateBlock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererListParams>.NativeClassPtr, "stateBlock");
			RendererListParams.NativeMethodInfoPtr_set_isValid_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererListParams>.NativeClassPtr, 100666976);
			RendererListParams.NativeMethodInfoPtr_Create_Internal_Static_RendererListParams_byref_RendererListDesc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererListParams>.NativeClassPtr, 100666977);
		}

		// Token: 0x060031CC RID: 12748 RVA: 0x00004B12 File Offset: 0x00002D12
		public RendererListParams(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060031CD RID: 12749 RVA: 0x000A1148 File Offset: 0x0009F348
		public RendererListParams()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RendererListParams>.NativeClassPtr))
		{
		}

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x060031CE RID: 12750 RVA: 0x000A115C File Offset: 0x0009F35C
		// (set) Token: 0x060031CF RID: 12751 RVA: 0x000A117A File Offset: 0x0009F37A
		public unsafe static ShaderTagId s_EmptyName
		{
			get
			{
				ShaderTagId shaderTagId;
				IL2CPP.il2cpp_field_static_get_value(RendererListParams.NativeFieldInfoPtr_s_EmptyName, (void*)(&shaderTagId));
				return shaderTagId;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RendererListParams.NativeFieldInfoPtr_s_EmptyName, (void*)(&value));
			}
		}

		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x060031D0 RID: 12752 RVA: 0x000A118C File Offset: 0x0009F38C
		// (set) Token: 0x060031D1 RID: 12753 RVA: 0x000A11CF File Offset: 0x0009F3CF
		public unsafe static RendererListParams nullRendererList
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<RendererListParams>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(RendererListParams.NativeFieldInfoPtr_nullRendererList, intPtr);
				return new RendererListParams(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RendererListParams>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RendererListParams.NativeFieldInfoPtr_nullRendererList, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x060031D2 RID: 12754 RVA: 0x000A11EC File Offset: 0x0009F3EC
		// (set) Token: 0x060031D3 RID: 12755 RVA: 0x000A1214 File Offset: 0x0009F414
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererListParams.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererListParams.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x060031D4 RID: 12756 RVA: 0x000A1238 File Offset: 0x0009F438
		// (set) Token: 0x060031D5 RID: 12757 RVA: 0x000A1260 File Offset: 0x0009F460
		public unsafe CullingResults cullingResult
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererListParams.NativeFieldInfoPtr_cullingResult);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererListParams.NativeFieldInfoPtr_cullingResult)) = value;
			}
		}

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x060031D6 RID: 12758 RVA: 0x000A1284 File Offset: 0x0009F484
		// (set) Token: 0x060031D7 RID: 12759 RVA: 0x000A12AC File Offset: 0x0009F4AC
		public unsafe DrawingSettings drawSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererListParams.NativeFieldInfoPtr_drawSettings);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererListParams.NativeFieldInfoPtr_drawSettings)) = value;
			}
		}

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x060031D8 RID: 12760 RVA: 0x000A12D0 File Offset: 0x0009F4D0
		// (set) Token: 0x060031D9 RID: 12761 RVA: 0x000A12F8 File Offset: 0x0009F4F8
		public unsafe FilteringSettings filteringSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererListParams.NativeFieldInfoPtr_filteringSettings);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererListParams.NativeFieldInfoPtr_filteringSettings)) = value;
			}
		}

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x060031DA RID: 12762 RVA: 0x000A131C File Offset: 0x0009F51C
		// (set) Token: 0x060031DB RID: 12763 RVA: 0x000A1350 File Offset: 0x0009F550
		public unsafe Nullable<RenderStateBlock> stateBlock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererListParams.NativeFieldInfoPtr_stateBlock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<RenderStateBlock>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RendererListParams.NativeFieldInfoPtr_stateBlock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001F96 RID: 8086
		private static readonly IntPtr NativeFieldInfoPtr_s_EmptyName;

		// Token: 0x04001F97 RID: 8087
		private static readonly IntPtr NativeFieldInfoPtr_nullRendererList;

		// Token: 0x04001F98 RID: 8088
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04001F99 RID: 8089
		private static readonly IntPtr NativeFieldInfoPtr_cullingResult;

		// Token: 0x04001F9A RID: 8090
		private static readonly IntPtr NativeFieldInfoPtr_drawSettings;

		// Token: 0x04001F9B RID: 8091
		private static readonly IntPtr NativeFieldInfoPtr_filteringSettings;

		// Token: 0x04001F9C RID: 8092
		private static readonly IntPtr NativeFieldInfoPtr_stateBlock;

		// Token: 0x04001F9D RID: 8093
		private static readonly IntPtr NativeMethodInfoPtr_set_isValid_Private_set_Void_Boolean_0;

		// Token: 0x04001F9E RID: 8094
		private static readonly IntPtr NativeMethodInfoPtr_Create_Internal_Static_RendererListParams_byref_RendererListDesc_0;
	}
}
