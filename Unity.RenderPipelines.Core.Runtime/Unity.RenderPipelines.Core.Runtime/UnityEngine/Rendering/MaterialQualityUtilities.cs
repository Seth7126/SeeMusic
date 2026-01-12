using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x02000156 RID: 342
	public static class MaterialQualityUtilities : Object
	{
		// Token: 0x060010D7 RID: 4311 RVA: 0x00052C6C File Offset: 0x00050E6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937019, XrefRangeEnd = 937023, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MaterialQuality GetHighestQuality(this MaterialQuality levels)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref levels;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialQualityUtilities.NativeMethodInfoPtr_GetHighestQuality_Public_Static_MaterialQuality_MaterialQuality_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010D8 RID: 4312 RVA: 0x00052CC0 File Offset: 0x00050EC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937023, XrefRangeEnd = 937036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MaterialQuality GetClosestQuality(this MaterialQuality availableLevels, MaterialQuality requestedLevel)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref availableLevels;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref requestedLevel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialQualityUtilities.NativeMethodInfoPtr_GetClosestQuality_Public_Static_MaterialQuality_MaterialQuality_MaterialQuality_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010D9 RID: 4313 RVA: 0x00052D28 File Offset: 0x00050F28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937036, XrefRangeEnd = 937048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetGlobalShaderKeywords(this MaterialQuality level)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref level;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialQualityUtilities.NativeMethodInfoPtr_SetGlobalShaderKeywords_Public_Static_Void_MaterialQuality_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010DA RID: 4314 RVA: 0x00052D70 File Offset: 0x00050F70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937048, XrefRangeEnd = 937060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetGlobalShaderKeywords(this MaterialQuality level, CommandBuffer cmd)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref level;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialQualityUtilities.NativeMethodInfoPtr_SetGlobalShaderKeywords_Public_Static_Void_MaterialQuality_CommandBuffer_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010DB RID: 4315 RVA: 0x00052DD0 File Offset: 0x00050FD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937060, XrefRangeEnd = 937065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ToFirstIndex(this MaterialQuality level)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref level;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialQualityUtilities.NativeMethodInfoPtr_ToFirstIndex_Public_Static_Int32_MaterialQuality_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010DC RID: 4316 RVA: 0x00052E24 File Offset: 0x00051024
		[CallerCount(0)]
		public unsafe static MaterialQuality FromIndex(int index)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialQualityUtilities.NativeMethodInfoPtr_FromIndex_Public_Static_MaterialQuality_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010DD RID: 4317 RVA: 0x00052E78 File Offset: 0x00051078
		// Note: this type is marked as 'beforefieldinit'.
		static MaterialQualityUtilities()
		{
			Il2CppClassPointerStore<MaterialQualityUtilities>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "MaterialQualityUtilities");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MaterialQualityUtilities>.NativeClassPtr);
			MaterialQualityUtilities.NativeFieldInfoPtr_KeywordNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MaterialQualityUtilities>.NativeClassPtr, "KeywordNames");
			MaterialQualityUtilities.NativeFieldInfoPtr_EnumNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MaterialQualityUtilities>.NativeClassPtr, "EnumNames");
			MaterialQualityUtilities.NativeFieldInfoPtr_Keywords = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MaterialQualityUtilities>.NativeClassPtr, "Keywords");
			MaterialQualityUtilities.NativeMethodInfoPtr_GetHighestQuality_Public_Static_MaterialQuality_MaterialQuality_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialQualityUtilities>.NativeClassPtr, 100665111);
			MaterialQualityUtilities.NativeMethodInfoPtr_GetClosestQuality_Public_Static_MaterialQuality_MaterialQuality_MaterialQuality_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialQualityUtilities>.NativeClassPtr, 100665112);
			MaterialQualityUtilities.NativeMethodInfoPtr_SetGlobalShaderKeywords_Public_Static_Void_MaterialQuality_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialQualityUtilities>.NativeClassPtr, 100665113);
			MaterialQualityUtilities.NativeMethodInfoPtr_SetGlobalShaderKeywords_Public_Static_Void_MaterialQuality_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialQualityUtilities>.NativeClassPtr, 100665114);
			MaterialQualityUtilities.NativeMethodInfoPtr_ToFirstIndex_Public_Static_Int32_MaterialQuality_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialQualityUtilities>.NativeClassPtr, 100665115);
			MaterialQualityUtilities.NativeMethodInfoPtr_FromIndex_Public_Static_MaterialQuality_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialQualityUtilities>.NativeClassPtr, 100665116);
		}

		// Token: 0x060010DE RID: 4318 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public MaterialQualityUtilities(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x060010DF RID: 4319 RVA: 0x00052F5C File Offset: 0x0005115C
		// (set) Token: 0x060010E0 RID: 4320 RVA: 0x00052F87 File Offset: 0x00051187
		public unsafe static Il2CppStringArray KeywordNames
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MaterialQualityUtilities.NativeFieldInfoPtr_KeywordNames, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MaterialQualityUtilities.NativeFieldInfoPtr_KeywordNames, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x060010E1 RID: 4321 RVA: 0x00052F9C File Offset: 0x0005119C
		// (set) Token: 0x060010E2 RID: 4322 RVA: 0x00052FC7 File Offset: 0x000511C7
		public unsafe static Il2CppStringArray EnumNames
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MaterialQualityUtilities.NativeFieldInfoPtr_EnumNames, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MaterialQualityUtilities.NativeFieldInfoPtr_EnumNames, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x060010E3 RID: 4323 RVA: 0x00052FDC File Offset: 0x000511DC
		// (set) Token: 0x060010E4 RID: 4324 RVA: 0x00053007 File Offset: 0x00051207
		public unsafe static Il2CppReferenceArray<ShaderKeyword> Keywords
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MaterialQualityUtilities.NativeFieldInfoPtr_Keywords, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ShaderKeyword>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MaterialQualityUtilities.NativeFieldInfoPtr_Keywords, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000C85 RID: 3205
		private static readonly IntPtr NativeFieldInfoPtr_KeywordNames;

		// Token: 0x04000C86 RID: 3206
		private static readonly IntPtr NativeFieldInfoPtr_EnumNames;

		// Token: 0x04000C87 RID: 3207
		private static readonly IntPtr NativeFieldInfoPtr_Keywords;

		// Token: 0x04000C88 RID: 3208
		private static readonly IntPtr NativeMethodInfoPtr_GetHighestQuality_Public_Static_MaterialQuality_MaterialQuality_0;

		// Token: 0x04000C89 RID: 3209
		private static readonly IntPtr NativeMethodInfoPtr_GetClosestQuality_Public_Static_MaterialQuality_MaterialQuality_MaterialQuality_0;

		// Token: 0x04000C8A RID: 3210
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalShaderKeywords_Public_Static_Void_MaterialQuality_0;

		// Token: 0x04000C8B RID: 3211
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalShaderKeywords_Public_Static_Void_MaterialQuality_CommandBuffer_0;

		// Token: 0x04000C8C RID: 3212
		private static readonly IntPtr NativeMethodInfoPtr_ToFirstIndex_Public_Static_Int32_MaterialQuality_0;

		// Token: 0x04000C8D RID: 3213
		private static readonly IntPtr NativeMethodInfoPtr_FromIndex_Public_Static_MaterialQuality_Int32_0;
	}
}
