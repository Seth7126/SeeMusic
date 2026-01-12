using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using Il2CppSystem.Text;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.UI;

namespace TMPro
{
	// Token: 0x02000097 RID: 151
	public class TMP_Text : MaskableGraphic
	{
		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x06000BE8 RID: 3048 RVA: 0x0003661C File Offset: 0x0003481C
		// (set) Token: 0x06000BE9 RID: 3049 RVA: 0x00036674 File Offset: 0x00034874
		public unsafe virtual string text
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_get_text_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 916868, XrefRangeEnd = 916870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_set_text_Public_Virtual_New_set_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x06000BEA RID: 3050 RVA: 0x000366D8 File Offset: 0x000348D8
		// (set) Token: 0x06000BEB RID: 3051 RVA: 0x00036730 File Offset: 0x00034930
		public unsafe ITextPreprocessor textPreprocessor
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_textPreprocessor_Public_get_ITextPreprocessor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ITextPreprocessor>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_textPreprocessor_Public_set_Void_ITextPreprocessor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x06000BEC RID: 3052 RVA: 0x0003678C File Offset: 0x0003498C
		// (set) Token: 0x06000BED RID: 3053 RVA: 0x000367DC File Offset: 0x000349DC
		public unsafe bool isRightToLeftText
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_isRightToLeftText_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_isRightToLeftText_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x06000BEE RID: 3054 RVA: 0x00036830 File Offset: 0x00034A30
		// (set) Token: 0x06000BEF RID: 3055 RVA: 0x00036888 File Offset: 0x00034A88
		public unsafe TMP_FontAsset font
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_font_Public_get_TMP_FontAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TMP_FontAsset>(intPtr3) : null;
			}
			[CallerCount(481)]
			[CachedScanResults(RefRangeStart = 916875, RefRangeEnd = 917356, XrefRangeStart = 916870, XrefRangeEnd = 916875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_font_Public_set_Void_TMP_FontAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x06000BF0 RID: 3056 RVA: 0x000368E4 File Offset: 0x00034AE4
		// (set) Token: 0x06000BF1 RID: 3057 RVA: 0x00036948 File Offset: 0x00034B48
		public unsafe virtual Material fontSharedMaterial
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_get_fontSharedMaterial_Public_Virtual_New_get_Material_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 917356, XrefRangeEnd = 917360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_set_fontSharedMaterial_Public_Virtual_New_set_Void_Material_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x06000BF2 RID: 3058 RVA: 0x000369AC File Offset: 0x00034BAC
		// (set) Token: 0x06000BF3 RID: 3059 RVA: 0x00036A10 File Offset: 0x00034C10
		public unsafe virtual Il2CppReferenceArray<Material> fontSharedMaterials
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_get_fontSharedMaterials_Public_Virtual_New_get_Il2CppReferenceArray_1_Material_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Material>>(intPtr3) : null;
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_set_fontSharedMaterials_Public_Virtual_New_set_Void_Il2CppReferenceArray_1_Material_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x06000BF4 RID: 3060 RVA: 0x00036A74 File Offset: 0x00034C74
		// (set) Token: 0x06000BF5 RID: 3061 RVA: 0x00036ACC File Offset: 0x00034CCC
		public unsafe Material fontMaterial
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 917360, RefRangeEnd = 917362, XrefRangeStart = 917360, XrefRangeEnd = 917360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_fontMaterial_Public_get_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 917362, XrefRangeEnd = 917369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_fontMaterial_Public_set_Void_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x06000BF6 RID: 3062 RVA: 0x00036B28 File Offset: 0x00034D28
		// (set) Token: 0x06000BF7 RID: 3063 RVA: 0x00036B8C File Offset: 0x00034D8C
		public unsafe virtual Il2CppReferenceArray<Material> fontMaterials
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_get_fontMaterials_Public_Virtual_New_get_Il2CppReferenceArray_1_Material_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Material>>(intPtr3) : null;
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_set_fontMaterials_Public_Virtual_New_set_Void_Il2CppReferenceArray_1_Material_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x06000BF8 RID: 3064 RVA: 0x00036BF0 File Offset: 0x00034DF0
		// (set) Token: 0x06000BF9 RID: 3065 RVA: 0x00036C4C File Offset: 0x00034E4C
		public unsafe override Color color
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_get_color_Public_Virtual_get_Color_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_set_color_Public_Virtual_set_Void_Color_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x06000BFA RID: 3066 RVA: 0x00036CAC File Offset: 0x00034EAC
		// (set) Token: 0x06000BFB RID: 3067 RVA: 0x00036CFC File Offset: 0x00034EFC
		public unsafe float alpha
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_alpha_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_alpha_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x06000BFC RID: 3068 RVA: 0x00036D50 File Offset: 0x00034F50
		// (set) Token: 0x06000BFD RID: 3069 RVA: 0x00036DA0 File Offset: 0x00034FA0
		public unsafe bool enableVertexGradient
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_enableVertexGradient_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_enableVertexGradient_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x06000BFE RID: 3070 RVA: 0x00036DF4 File Offset: 0x00034FF4
		// (set) Token: 0x06000BFF RID: 3071 RVA: 0x00036E44 File Offset: 0x00035044
		public unsafe VertexGradient colorGradient
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_colorGradient_Public_get_VertexGradient_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_colorGradient_Public_set_Void_VertexGradient_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x06000C00 RID: 3072 RVA: 0x00036E98 File Offset: 0x00035098
		// (set) Token: 0x06000C01 RID: 3073 RVA: 0x00036EF0 File Offset: 0x000350F0
		public unsafe TMP_ColorGradient colorGradientPreset
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_colorGradientPreset_Public_get_TMP_ColorGradient_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TMP_ColorGradient>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 917369, XrefRangeEnd = 917370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_colorGradientPreset_Public_set_Void_TMP_ColorGradient_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x06000C02 RID: 3074 RVA: 0x00036F4C File Offset: 0x0003514C
		// (set) Token: 0x06000C03 RID: 3075 RVA: 0x00036FA4 File Offset: 0x000351A4
		public unsafe TMP_SpriteAsset spriteAsset
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_spriteAsset_Public_get_TMP_SpriteAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TMP_SpriteAsset>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 917370, XrefRangeEnd = 917371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_spriteAsset_Public_set_Void_TMP_SpriteAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x06000C04 RID: 3076 RVA: 0x00037000 File Offset: 0x00035200
		// (set) Token: 0x06000C05 RID: 3077 RVA: 0x00037050 File Offset: 0x00035250
		public unsafe bool tintAllSprites
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_tintAllSprites_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_tintAllSprites_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x06000C06 RID: 3078 RVA: 0x000370A4 File Offset: 0x000352A4
		// (set) Token: 0x06000C07 RID: 3079 RVA: 0x000370FC File Offset: 0x000352FC
		public unsafe TMP_StyleSheet styleSheet
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_styleSheet_Public_get_TMP_StyleSheet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TMP_StyleSheet>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 917371, XrefRangeEnd = 917372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_styleSheet_Public_set_Void_TMP_StyleSheet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x06000C08 RID: 3080 RVA: 0x00037158 File Offset: 0x00035358
		// (set) Token: 0x06000C09 RID: 3081 RVA: 0x000371B0 File Offset: 0x000353B0
		public unsafe TMP_Style textStyle
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 917376, RefRangeEnd = 917378, XrefRangeStart = 917372, XrefRangeEnd = 917376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_textStyle_Public_get_TMP_Style_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TMP_Style>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 917378, XrefRangeEnd = 917380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_textStyle_Public_set_Void_TMP_Style_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x06000C0A RID: 3082 RVA: 0x0003720C File Offset: 0x0003540C
		// (set) Token: 0x06000C0B RID: 3083 RVA: 0x0003725C File Offset: 0x0003545C
		public unsafe bool overrideColorTags
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_overrideColorTags_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_overrideColorTags_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x06000C0C RID: 3084 RVA: 0x000372B0 File Offset: 0x000354B0
		// (set) Token: 0x06000C0D RID: 3085 RVA: 0x00037300 File Offset: 0x00035500
		public unsafe Color32 faceColor
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 917380, XrefRangeEnd = 917390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_faceColor_Public_get_Color32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 917390, XrefRangeEnd = 917391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_faceColor_Public_set_Void_Color32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x06000C0E RID: 3086 RVA: 0x00037354 File Offset: 0x00035554
		// (set) Token: 0x06000C0F RID: 3087 RVA: 0x000373A4 File Offset: 0x000355A4
		public unsafe Color32 outlineColor
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 917391, XrefRangeEnd = 917401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_outlineColor_Public_get_Color32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 917401, XrefRangeEnd = 917402, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_outlineColor_Public_set_Void_Color32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x06000C10 RID: 3088 RVA: 0x000373F8 File Offset: 0x000355F8
		// (set) Token: 0x06000C11 RID: 3089 RVA: 0x00037448 File Offset: 0x00035648
		public unsafe float outlineWidth
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 917402, XrefRangeEnd = 917411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_outlineWidth_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(19)]
			[CachedScanResults(RefRangeStart = 917411, RefRangeEnd = 917430, XrefRangeStart = 917411, XrefRangeEnd = 917411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_outlineWidth_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x06000C12 RID: 3090 RVA: 0x0003749C File Offset: 0x0003569C
		// (set) Token: 0x06000C13 RID: 3091 RVA: 0x000374EC File Offset: 0x000356EC
		public unsafe float fontSize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_fontSize_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(271)]
			[CachedScanResults(RefRangeStart = 917430, RefRangeEnd = 917701, XrefRangeStart = 917430, XrefRangeEnd = 917430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_fontSize_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x06000C14 RID: 3092 RVA: 0x00037540 File Offset: 0x00035740
		// (set) Token: 0x06000C15 RID: 3093 RVA: 0x00037590 File Offset: 0x00035790
		public unsafe FontWeight fontWeight
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_fontWeight_Public_get_FontWeight_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_fontWeight_Public_set_Void_FontWeight_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x06000C16 RID: 3094 RVA: 0x000375E4 File Offset: 0x000357E4
		public unsafe float pixelsPerUnit
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 917701, XrefRangeEnd = 917717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_pixelsPerUnit_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x06000C17 RID: 3095 RVA: 0x00037634 File Offset: 0x00035834
		// (set) Token: 0x06000C18 RID: 3096 RVA: 0x00037684 File Offset: 0x00035884
		public unsafe bool enableAutoSizing
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_enableAutoSizing_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_enableAutoSizing_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x06000C19 RID: 3097 RVA: 0x000376D8 File Offset: 0x000358D8
		// (set) Token: 0x06000C1A RID: 3098 RVA: 0x00037728 File Offset: 0x00035928
		public unsafe float fontSizeMin
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_fontSizeMin_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_fontSizeMin_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x06000C1B RID: 3099 RVA: 0x0003777C File Offset: 0x0003597C
		// (set) Token: 0x06000C1C RID: 3100 RVA: 0x000377CC File Offset: 0x000359CC
		public unsafe float fontSizeMax
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_fontSizeMax_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_fontSizeMax_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x06000C1D RID: 3101 RVA: 0x00037820 File Offset: 0x00035A20
		// (set) Token: 0x06000C1E RID: 3102 RVA: 0x00037870 File Offset: 0x00035A70
		public unsafe FontStyles fontStyle
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_fontStyle_Public_get_FontStyles_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(15)]
			[CachedScanResults(RefRangeStart = 917717, RefRangeEnd = 917732, XrefRangeStart = 917717, XrefRangeEnd = 917717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_fontStyle_Public_set_Void_FontStyles_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x06000C1F RID: 3103 RVA: 0x000378C4 File Offset: 0x00035AC4
		public unsafe bool isUsingBold
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_isUsingBold_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x06000C20 RID: 3104 RVA: 0x00037914 File Offset: 0x00035B14
		// (set) Token: 0x06000C21 RID: 3105 RVA: 0x00037964 File Offset: 0x00035B64
		public unsafe HorizontalAlignmentOptions horizontalAlignment
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_horizontalAlignment_Public_get_HorizontalAlignmentOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_horizontalAlignment_Public_set_Void_HorizontalAlignmentOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x06000C22 RID: 3106 RVA: 0x000379B8 File Offset: 0x00035BB8
		// (set) Token: 0x06000C23 RID: 3107 RVA: 0x00037A08 File Offset: 0x00035C08
		public unsafe VerticalAlignmentOptions verticalAlignment
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_verticalAlignment_Public_get_VerticalAlignmentOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_verticalAlignment_Public_set_Void_VerticalAlignmentOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x06000C24 RID: 3108 RVA: 0x00037A5C File Offset: 0x00035C5C
		// (set) Token: 0x06000C25 RID: 3109 RVA: 0x00037AAC File Offset: 0x00035CAC
		public unsafe TextAlignmentOptions alignment
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_alignment_Public_get_TextAlignmentOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(56)]
			[CachedScanResults(RefRangeStart = 917732, RefRangeEnd = 917788, XrefRangeStart = 917732, XrefRangeEnd = 917732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_alignment_Public_set_Void_TextAlignmentOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x06000C26 RID: 3110 RVA: 0x00037B00 File Offset: 0x00035D00
		// (set) Token: 0x06000C27 RID: 3111 RVA: 0x00037B50 File Offset: 0x00035D50
		public unsafe float characterSpacing
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_characterSpacing_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_characterSpacing_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x06000C28 RID: 3112 RVA: 0x00037BA4 File Offset: 0x00035DA4
		// (set) Token: 0x06000C29 RID: 3113 RVA: 0x00037BF4 File Offset: 0x00035DF4
		public unsafe float wordSpacing
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_wordSpacing_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_wordSpacing_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x06000C2A RID: 3114 RVA: 0x00037C48 File Offset: 0x00035E48
		// (set) Token: 0x06000C2B RID: 3115 RVA: 0x00037C98 File Offset: 0x00035E98
		public unsafe float lineSpacing
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_lineSpacing_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_lineSpacing_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x06000C2C RID: 3116 RVA: 0x00037CEC File Offset: 0x00035EEC
		// (set) Token: 0x06000C2D RID: 3117 RVA: 0x00037D3C File Offset: 0x00035F3C
		public unsafe float lineSpacingAdjustment
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_lineSpacingAdjustment_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_lineSpacingAdjustment_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x06000C2E RID: 3118 RVA: 0x00037D90 File Offset: 0x00035F90
		// (set) Token: 0x06000C2F RID: 3119 RVA: 0x00037DE0 File Offset: 0x00035FE0
		public unsafe float paragraphSpacing
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_paragraphSpacing_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_paragraphSpacing_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x06000C30 RID: 3120 RVA: 0x00037E34 File Offset: 0x00036034
		// (set) Token: 0x06000C31 RID: 3121 RVA: 0x00037E84 File Offset: 0x00036084
		public unsafe float characterWidthAdjustment
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_characterWidthAdjustment_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_characterWidthAdjustment_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x06000C32 RID: 3122 RVA: 0x00037ED8 File Offset: 0x000360D8
		// (set) Token: 0x06000C33 RID: 3123 RVA: 0x00037F28 File Offset: 0x00036128
		public unsafe bool enableWordWrapping
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_enableWordWrapping_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(17)]
			[CachedScanResults(RefRangeStart = 917788, RefRangeEnd = 917805, XrefRangeStart = 917788, XrefRangeEnd = 917788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_enableWordWrapping_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x06000C34 RID: 3124 RVA: 0x00037F7C File Offset: 0x0003617C
		// (set) Token: 0x06000C35 RID: 3125 RVA: 0x00037FCC File Offset: 0x000361CC
		public unsafe float wordWrappingRatios
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_wordWrappingRatios_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_wordWrappingRatios_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x06000C36 RID: 3126 RVA: 0x00038020 File Offset: 0x00036220
		// (set) Token: 0x06000C37 RID: 3127 RVA: 0x00038070 File Offset: 0x00036270
		public unsafe TextOverflowModes overflowMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_overflowMode_Public_get_TextOverflowModes_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 917805, RefRangeEnd = 917811, XrefRangeStart = 917805, XrefRangeEnd = 917805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_overflowMode_Public_set_Void_TextOverflowModes_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x06000C38 RID: 3128 RVA: 0x000380C4 File Offset: 0x000362C4
		public unsafe bool isTextOverflowing
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_isTextOverflowing_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x06000C39 RID: 3129 RVA: 0x00038114 File Offset: 0x00036314
		public unsafe int firstOverflowCharacterIndex
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_firstOverflowCharacterIndex_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x06000C3A RID: 3130 RVA: 0x00038164 File Offset: 0x00036364
		// (set) Token: 0x06000C3B RID: 3131 RVA: 0x000381BC File Offset: 0x000363BC
		public unsafe TMP_Text linkedTextComponent
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_linkedTextComponent_Public_get_TMP_Text_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TMP_Text>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 917821, RefRangeEnd = 917822, XrefRangeStart = 917811, XrefRangeEnd = 917821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_linkedTextComponent_Public_set_Void_TMP_Text_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x06000C3C RID: 3132 RVA: 0x00038218 File Offset: 0x00036418
		public unsafe bool isTextTruncated
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_isTextTruncated_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x06000C3D RID: 3133 RVA: 0x00038268 File Offset: 0x00036468
		// (set) Token: 0x06000C3E RID: 3134 RVA: 0x000382B8 File Offset: 0x000364B8
		public unsafe bool enableKerning
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_enableKerning_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_enableKerning_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x06000C3F RID: 3135 RVA: 0x0003830C File Offset: 0x0003650C
		// (set) Token: 0x06000C40 RID: 3136 RVA: 0x0003835C File Offset: 0x0003655C
		public unsafe bool extraPadding
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_extraPadding_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 917822, RefRangeEnd = 917824, XrefRangeStart = 917822, XrefRangeEnd = 917822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_extraPadding_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x06000C41 RID: 3137 RVA: 0x000383B0 File Offset: 0x000365B0
		// (set) Token: 0x06000C42 RID: 3138 RVA: 0x00038400 File Offset: 0x00036600
		public unsafe bool richText
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_richText_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 917824, RefRangeEnd = 917827, XrefRangeStart = 917824, XrefRangeEnd = 917824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_richText_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x06000C43 RID: 3139 RVA: 0x00038454 File Offset: 0x00036654
		// (set) Token: 0x06000C44 RID: 3140 RVA: 0x000384A4 File Offset: 0x000366A4
		public unsafe bool parseCtrlCharacters
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_parseCtrlCharacters_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_parseCtrlCharacters_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x06000C45 RID: 3141 RVA: 0x000384F8 File Offset: 0x000366F8
		// (set) Token: 0x06000C46 RID: 3142 RVA: 0x00038548 File Offset: 0x00036748
		public unsafe bool isOverlay
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_isOverlay_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_isOverlay_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x06000C47 RID: 3143 RVA: 0x0003859C File Offset: 0x0003679C
		// (set) Token: 0x06000C48 RID: 3144 RVA: 0x000385EC File Offset: 0x000367EC
		public unsafe bool isOrthographic
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_isOrthographic_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_isOrthographic_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x06000C49 RID: 3145 RVA: 0x00038640 File Offset: 0x00036840
		// (set) Token: 0x06000C4A RID: 3146 RVA: 0x00038690 File Offset: 0x00036890
		public unsafe bool enableCulling
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_enableCulling_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_enableCulling_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x06000C4B RID: 3147 RVA: 0x000386E4 File Offset: 0x000368E4
		// (set) Token: 0x06000C4C RID: 3148 RVA: 0x00038734 File Offset: 0x00036934
		public unsafe bool ignoreVisibility
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_ignoreVisibility_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_ignoreVisibility_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x06000C4D RID: 3149 RVA: 0x00038788 File Offset: 0x00036988
		// (set) Token: 0x06000C4E RID: 3150 RVA: 0x000387D8 File Offset: 0x000369D8
		public unsafe TextureMappingOptions horizontalMapping
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_horizontalMapping_Public_get_TextureMappingOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_horizontalMapping_Public_set_Void_TextureMappingOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x06000C4F RID: 3151 RVA: 0x0003882C File Offset: 0x00036A2C
		// (set) Token: 0x06000C50 RID: 3152 RVA: 0x0003887C File Offset: 0x00036A7C
		public unsafe TextureMappingOptions verticalMapping
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_verticalMapping_Public_get_TextureMappingOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_verticalMapping_Public_set_Void_TextureMappingOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x06000C51 RID: 3153 RVA: 0x000388D0 File Offset: 0x00036AD0
		// (set) Token: 0x06000C52 RID: 3154 RVA: 0x00038920 File Offset: 0x00036B20
		public unsafe float mappingUvLineOffset
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_mappingUvLineOffset_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_mappingUvLineOffset_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x06000C53 RID: 3155 RVA: 0x00038974 File Offset: 0x00036B74
		// (set) Token: 0x06000C54 RID: 3156 RVA: 0x000389C4 File Offset: 0x00036BC4
		public unsafe TextRenderFlags renderMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_renderMode_Public_get_TextRenderFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_renderMode_Public_set_Void_TextRenderFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x06000C55 RID: 3157 RVA: 0x00038A18 File Offset: 0x00036C18
		// (set) Token: 0x06000C56 RID: 3158 RVA: 0x00038A68 File Offset: 0x00036C68
		public unsafe VertexSortingOrder geometrySortingOrder
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_geometrySortingOrder_Public_get_VertexSortingOrder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_geometrySortingOrder_Public_set_Void_VertexSortingOrder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x06000C57 RID: 3159 RVA: 0x00038ABC File Offset: 0x00036CBC
		// (set) Token: 0x06000C58 RID: 3160 RVA: 0x00038B0C File Offset: 0x00036D0C
		public unsafe bool isTextObjectScaleStatic
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_isTextObjectScaleStatic_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 917827, XrefRangeEnd = 917833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_isTextObjectScaleStatic_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x06000C59 RID: 3161 RVA: 0x00038B60 File Offset: 0x00036D60
		// (set) Token: 0x06000C5A RID: 3162 RVA: 0x00038BB0 File Offset: 0x00036DB0
		public unsafe bool vertexBufferAutoSizeReduction
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_vertexBufferAutoSizeReduction_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_vertexBufferAutoSizeReduction_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x06000C5B RID: 3163 RVA: 0x00038C04 File Offset: 0x00036E04
		// (set) Token: 0x06000C5C RID: 3164 RVA: 0x00038C54 File Offset: 0x00036E54
		public unsafe int firstVisibleCharacter
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_firstVisibleCharacter_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 917833, RefRangeEnd = 917839, XrefRangeStart = 917833, XrefRangeEnd = 917833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_firstVisibleCharacter_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x06000C5D RID: 3165 RVA: 0x00038CA8 File Offset: 0x00036EA8
		// (set) Token: 0x06000C5E RID: 3166 RVA: 0x00038CF8 File Offset: 0x00036EF8
		public unsafe int maxVisibleCharacters
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_maxVisibleCharacters_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_maxVisibleCharacters_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x06000C5F RID: 3167 RVA: 0x00038D4C File Offset: 0x00036F4C
		// (set) Token: 0x06000C60 RID: 3168 RVA: 0x00038D9C File Offset: 0x00036F9C
		public unsafe int maxVisibleWords
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_maxVisibleWords_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_maxVisibleWords_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x06000C61 RID: 3169 RVA: 0x00038DF0 File Offset: 0x00036FF0
		// (set) Token: 0x06000C62 RID: 3170 RVA: 0x00038E40 File Offset: 0x00037040
		public unsafe int maxVisibleLines
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_maxVisibleLines_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_maxVisibleLines_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x06000C63 RID: 3171 RVA: 0x00038E94 File Offset: 0x00037094
		// (set) Token: 0x06000C64 RID: 3172 RVA: 0x00038EE4 File Offset: 0x000370E4
		public unsafe bool useMaxVisibleDescender
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_useMaxVisibleDescender_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_useMaxVisibleDescender_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x06000C65 RID: 3173 RVA: 0x00038F38 File Offset: 0x00037138
		// (set) Token: 0x06000C66 RID: 3174 RVA: 0x00038F88 File Offset: 0x00037188
		public unsafe int pageToDisplay
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_pageToDisplay_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_pageToDisplay_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x06000C67 RID: 3175 RVA: 0x00038FDC File Offset: 0x000371DC
		// (set) Token: 0x06000C68 RID: 3176 RVA: 0x00039038 File Offset: 0x00037238
		public unsafe virtual Vector4 margin
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_get_margin_Public_Virtual_New_get_Vector4_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_set_margin_Public_Virtual_New_set_Void_Vector4_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x06000C69 RID: 3177 RVA: 0x00039098 File Offset: 0x00037298
		public unsafe TMP_TextInfo textInfo
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_textInfo_Public_get_TMP_TextInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TMP_TextInfo>(intPtr3) : null;
			}
		}

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x06000C6A RID: 3178 RVA: 0x000390F0 File Offset: 0x000372F0
		// (set) Token: 0x06000C6B RID: 3179 RVA: 0x00039140 File Offset: 0x00037340
		public unsafe bool havePropertiesChanged
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_havePropertiesChanged_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 917839, RefRangeEnd = 917843, XrefRangeStart = 917839, XrefRangeEnd = 917839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_havePropertiesChanged_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x06000C6C RID: 3180 RVA: 0x00039194 File Offset: 0x00037394
		// (set) Token: 0x06000C6D RID: 3181 RVA: 0x000391E4 File Offset: 0x000373E4
		public unsafe bool isUsingLegacyAnimationComponent
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_isUsingLegacyAnimationComponent_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_isUsingLegacyAnimationComponent_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x06000C6E RID: 3182 RVA: 0x00039238 File Offset: 0x00037438
		public new unsafe Transform transform
		{
			[CallerCount(28)]
			[CachedScanResults(RefRangeStart = 917851, RefRangeEnd = 917879, XrefRangeStart = 917843, XrefRangeEnd = 917851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_transform_Public_get_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
			}
		}

		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x06000C6F RID: 3183 RVA: 0x00039290 File Offset: 0x00037490
		public new unsafe RectTransform rectTransform
		{
			[CallerCount(51)]
			[CachedScanResults(RefRangeStart = 917887, RefRangeEnd = 917938, XrefRangeStart = 917879, XrefRangeEnd = 917887, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_rectTransform_Public_get_RectTransform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
			}
		}

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x06000C70 RID: 3184 RVA: 0x000392E8 File Offset: 0x000374E8
		// (set) Token: 0x06000C71 RID: 3185 RVA: 0x00039344 File Offset: 0x00037544
		public unsafe virtual bool autoSizeTextContainer
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_get_autoSizeTextContainer_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_set_autoSizeTextContainer_Public_Virtual_New_set_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x06000C72 RID: 3186 RVA: 0x000393A4 File Offset: 0x000375A4
		public unsafe virtual Mesh mesh
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_get_mesh_Public_Virtual_New_get_Mesh_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr3) : null;
			}
		}

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x06000C73 RID: 3187 RVA: 0x00039408 File Offset: 0x00037608
		// (set) Token: 0x06000C74 RID: 3188 RVA: 0x00039458 File Offset: 0x00037658
		public unsafe bool isVolumetricText
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_isVolumetricText_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 917938, XrefRangeEnd = 917939, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_set_isVolumetricText_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x06000C75 RID: 3189 RVA: 0x000394AC File Offset: 0x000376AC
		public unsafe Bounds bounds
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 917943, RefRangeEnd = 917944, XrefRangeStart = 917939, XrefRangeEnd = 917943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_bounds_Public_get_Bounds_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x06000C76 RID: 3190 RVA: 0x000394FC File Offset: 0x000376FC
		public unsafe Bounds textBounds
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 917945, RefRangeEnd = 917947, XrefRangeStart = 917944, XrefRangeEnd = 917945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_textBounds_Public_get_Bounds_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C77 RID: 3191 RVA: 0x0003954C File Offset: 0x0003774C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 917947, XrefRangeEnd = 917960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void add_OnFontAssetRequest(Func<int, string, TMP_FontAsset> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_add_OnFontAssetRequest_Public_Static_add_Void_Func_3_Int32_String_TMP_FontAsset_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C78 RID: 3192 RVA: 0x00039598 File Offset: 0x00037798
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 917960, XrefRangeEnd = 917973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void remove_OnFontAssetRequest(Func<int, string, TMP_FontAsset> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_remove_OnFontAssetRequest_Public_Static_rem_Void_Func_3_Int32_String_TMP_FontAsset_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C79 RID: 3193 RVA: 0x000395E4 File Offset: 0x000377E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 917973, XrefRangeEnd = 917986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void add_OnSpriteAssetRequest(Func<int, string, TMP_SpriteAsset> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_add_OnSpriteAssetRequest_Public_Static_add_Void_Func_3_Int32_String_TMP_SpriteAsset_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C7A RID: 3194 RVA: 0x00039630 File Offset: 0x00037830
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 917986, XrefRangeEnd = 917999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void remove_OnSpriteAssetRequest(Func<int, string, TMP_SpriteAsset> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_remove_OnSpriteAssetRequest_Public_Static_rem_Void_Func_3_Int32_String_TMP_SpriteAsset_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C7B RID: 3195 RVA: 0x0003967C File Offset: 0x0003787C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 917999, XrefRangeEnd = 918004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void add_OnPreRenderText(Action<TMP_TextInfo> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_add_OnPreRenderText_Public_Virtual_New_add_Void_Action_1_TMP_TextInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C7C RID: 3196 RVA: 0x000396E0 File Offset: 0x000378E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918004, XrefRangeEnd = 918009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void remove_OnPreRenderText(Action<TMP_TextInfo> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_remove_OnPreRenderText_Public_Virtual_New_rem_Void_Action_1_TMP_TextInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x06000C7D RID: 3197 RVA: 0x00039744 File Offset: 0x00037944
		public unsafe TMP_SpriteAnimator spriteAnimator
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918009, XrefRangeEnd = 918025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_spriteAnimator_Protected_get_TMP_SpriteAnimator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TMP_SpriteAnimator>(intPtr3) : null;
			}
		}

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x06000C7E RID: 3198 RVA: 0x0003979C File Offset: 0x0003799C
		public unsafe virtual float flexibleHeight
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_flexibleHeight_Public_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x06000C7F RID: 3199 RVA: 0x000397EC File Offset: 0x000379EC
		public unsafe virtual float flexibleWidth
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_flexibleWidth_Public_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x06000C80 RID: 3200 RVA: 0x0003983C File Offset: 0x00037A3C
		public unsafe virtual float minWidth
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_minWidth_Public_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x06000C81 RID: 3201 RVA: 0x0003988C File Offset: 0x00037A8C
		public unsafe virtual float minHeight
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_minHeight_Public_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x06000C82 RID: 3202 RVA: 0x000398DC File Offset: 0x00037ADC
		public unsafe float maxWidth
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_maxWidth_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x06000C83 RID: 3203 RVA: 0x0003992C File Offset: 0x00037B2C
		public unsafe float maxHeight
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_maxHeight_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x06000C84 RID: 3204 RVA: 0x0003997C File Offset: 0x00037B7C
		public unsafe LayoutElement layoutElement
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918025, XrefRangeEnd = 918033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_layoutElement_Protected_get_LayoutElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LayoutElement>(intPtr3) : null;
			}
		}

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x06000C85 RID: 3205 RVA: 0x000399D4 File Offset: 0x00037BD4
		public unsafe virtual float preferredWidth
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918033, XrefRangeEnd = 918034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_get_preferredWidth_Public_Virtual_New_get_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x06000C86 RID: 3206 RVA: 0x00039A30 File Offset: 0x00037C30
		public unsafe virtual float preferredHeight
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918034, XrefRangeEnd = 918035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_get_preferredHeight_Public_Virtual_New_get_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x06000C87 RID: 3207 RVA: 0x00039A8C File Offset: 0x00037C8C
		public unsafe virtual float renderedWidth
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918035, XrefRangeEnd = 918037, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_get_renderedWidth_Public_Virtual_New_get_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x06000C88 RID: 3208 RVA: 0x00039AE8 File Offset: 0x00037CE8
		public unsafe virtual float renderedHeight
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918037, XrefRangeEnd = 918039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_get_renderedHeight_Public_Virtual_New_get_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x06000C89 RID: 3209 RVA: 0x00039B44 File Offset: 0x00037D44
		public unsafe virtual int layoutPriority
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_get_layoutPriority_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C8A RID: 3210 RVA: 0x00039B94 File Offset: 0x00037D94
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void LoadFontAsset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_LoadFontAsset_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C8B RID: 3211 RVA: 0x00039BE4 File Offset: 0x00037DE4
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetSharedMaterial(Material mat)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mat);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_SetSharedMaterial_Protected_Virtual_New_Void_Material_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C8C RID: 3212 RVA: 0x00039C48 File Offset: 0x00037E48
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Material GetMaterial(Material mat)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mat);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_GetMaterial_Protected_Virtual_New_Material_Material_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
			}
		}

		// Token: 0x06000C8D RID: 3213 RVA: 0x00039CC0 File Offset: 0x00037EC0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetFontBaseMaterial(Material mat)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mat);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_SetFontBaseMaterial_Protected_Virtual_New_Void_Material_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C8E RID: 3214 RVA: 0x00039D24 File Offset: 0x00037F24
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Il2CppReferenceArray<Material> GetSharedMaterials()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_GetSharedMaterials_Protected_Virtual_New_Il2CppReferenceArray_1_Material_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Material>>(intPtr3) : null;
		}

		// Token: 0x06000C8F RID: 3215 RVA: 0x00039D88 File Offset: 0x00037F88
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetSharedMaterials(Il2CppReferenceArray<Material> materials)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(materials);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_SetSharedMaterials_Protected_Virtual_New_Void_Il2CppReferenceArray_1_Material_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C90 RID: 3216 RVA: 0x00039DEC File Offset: 0x00037FEC
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Il2CppReferenceArray<Material> GetMaterials(Il2CppReferenceArray<Material> mats)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mats);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_GetMaterials_Protected_Virtual_New_Il2CppReferenceArray_1_Material_Il2CppReferenceArray_1_Material_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Material>>(intPtr3) : null;
			}
		}

		// Token: 0x06000C91 RID: 3217 RVA: 0x00039E64 File Offset: 0x00038064
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918039, XrefRangeEnd = 918050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Material CreateMaterialInstance(Material source)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_CreateMaterialInstance_Protected_Virtual_New_Material_Material_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
			}
		}

		// Token: 0x06000C92 RID: 3218 RVA: 0x00039EDC File Offset: 0x000380DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918050, XrefRangeEnd = 918054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVertexColorGradient(TMP_ColorGradient gradient)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(gradient);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_SetVertexColorGradient_Protected_Void_TMP_ColorGradient_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C93 RID: 3219 RVA: 0x00039F38 File Offset: 0x00038138
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTextSortingOrder(VertexSortingOrder order)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref order;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_SetTextSortingOrder_Protected_Void_VertexSortingOrder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C94 RID: 3220 RVA: 0x00039F8C File Offset: 0x0003818C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTextSortingOrder(Il2CppStructArray<int> order)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(order);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_SetTextSortingOrder_Protected_Void_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C95 RID: 3221 RVA: 0x00039FE8 File Offset: 0x000381E8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetFaceColor(Color32 color)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref color;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_SetFaceColor_Protected_Virtual_New_Void_Color32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C96 RID: 3222 RVA: 0x0003A048 File Offset: 0x00038248
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetOutlineColor(Color32 color)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref color;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_SetOutlineColor_Protected_Virtual_New_Void_Color32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C97 RID: 3223 RVA: 0x0003A0A8 File Offset: 0x000382A8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetOutlineThickness(float thickness)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref thickness;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_SetOutlineThickness_Protected_Virtual_New_Void_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C98 RID: 3224 RVA: 0x0003A108 File Offset: 0x00038308
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetShaderDepth()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_SetShaderDepth_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C99 RID: 3225 RVA: 0x0003A158 File Offset: 0x00038358
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetCulling()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_SetCulling_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C9A RID: 3226 RVA: 0x0003A1A8 File Offset: 0x000383A8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UpdateCulling()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_UpdateCulling_Internal_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C9B RID: 3227 RVA: 0x0003A1F8 File Offset: 0x000383F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918054, XrefRangeEnd = 918068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual float GetPaddingForMaterial()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_GetPaddingForMaterial_Protected_Virtual_New_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x0003A254 File Offset: 0x00038454
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918068, XrefRangeEnd = 918079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual float GetPaddingForMaterial(Material mat)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mat);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_GetPaddingForMaterial_Protected_Virtual_New_Single_Material_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x0003A2C8 File Offset: 0x000384C8
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Il2CppStructArray<Vector3> GetTextContainerLocalCorners()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_GetTextContainerLocalCorners_Protected_Virtual_New_Il2CppStructArray_1_Vector3_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr3) : null;
		}

		// Token: 0x06000C9E RID: 3230 RVA: 0x0003A32C File Offset: 0x0003852C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ForceMeshUpdate(bool ignoreActiveState = false, bool forceTextReparsing = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ignoreActiveState;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref forceTextReparsing;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_ForceMeshUpdate_Public_Virtual_New_Void_Boolean_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C9F RID: 3231 RVA: 0x0003A3A0 File Offset: 0x000385A0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UpdateGeometry(Mesh mesh, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_UpdateGeometry_Public_Virtual_New_Void_Mesh_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x0003A418 File Offset: 0x00038618
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UpdateVertexData(TMP_VertexDataUpdateFlags flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_UpdateVertexData_Public_Virtual_New_Void_TMP_VertexDataUpdateFlags_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x0003A478 File Offset: 0x00038678
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UpdateVertexData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_UpdateVertexData_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CA2 RID: 3234 RVA: 0x0003A4C8 File Offset: 0x000386C8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetVertices(Il2CppStructArray<Vector3> vertices)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(vertices);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_SetVertices_Public_Virtual_New_Void_Il2CppStructArray_1_Vector3_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x0003A52C File Offset: 0x0003872C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UpdateMeshPadding()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_UpdateMeshPadding_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x0003A57C File Offset: 0x0003877C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918079, XrefRangeEnd = 918080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void CrossFadeColor(Color targetColor, float duration, bool ignoreTimeScale, bool useAlpha)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref targetColor;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref duration;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreTimeScale;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useAlpha;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_CrossFadeColor_Public_Virtual_Void_Color_Single_Boolean_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CA5 RID: 3237 RVA: 0x0003A614 File Offset: 0x00038814
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918080, XrefRangeEnd = 918081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void CrossFadeAlpha(float alpha, float duration, bool ignoreTimeScale)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref alpha;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref duration;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreTimeScale;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_CrossFadeAlpha_Public_Virtual_Void_Single_Single_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CA6 RID: 3238 RVA: 0x0003A69C File Offset: 0x0003889C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void InternalCrossFadeColor(Color targetColor, float duration, bool ignoreTimeScale, bool useAlpha)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref targetColor;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref duration;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreTimeScale;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useAlpha;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_InternalCrossFadeColor_Protected_Virtual_New_Void_Color_Single_Boolean_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CA7 RID: 3239 RVA: 0x0003A734 File Offset: 0x00038934
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void InternalCrossFadeAlpha(float alpha, float duration, bool ignoreTimeScale)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref alpha;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref duration;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreTimeScale;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_InternalCrossFadeAlpha_Protected_Virtual_New_Void_Single_Single_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CA8 RID: 3240 RVA: 0x0003A7BC File Offset: 0x000389BC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 918093, RefRangeEnd = 918098, XrefRangeStart = 918081, XrefRangeEnd = 918093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseInputText()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_ParseInputText_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CA9 RID: 3241 RVA: 0x0003A800 File Offset: 0x00038A00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918098, XrefRangeEnd = 918103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PopulateTextBackingArray(string sourceText)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceText);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_PopulateTextBackingArray_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CAA RID: 3242 RVA: 0x0003A85C File Offset: 0x00038A5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918103, XrefRangeEnd = 918111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PopulateTextBackingArray(string sourceText, int start, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceText);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_PopulateTextBackingArray_Private_Void_String_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CAB RID: 3243 RVA: 0x0003A8DC File Offset: 0x00038ADC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918111, XrefRangeEnd = 918122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PopulateTextBackingArray(StringBuilder sourceText, int start, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sourceText);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_PopulateTextBackingArray_Private_Void_StringBuilder_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CAC RID: 3244 RVA: 0x0003A95C File Offset: 0x00038B5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918122, XrefRangeEnd = 918129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PopulateTextBackingArray(Il2CppStructArray<char> sourceText, int start, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sourceText);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_PopulateTextBackingArray_Private_Void_Il2CppStructArray_1_Char_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CAD RID: 3245 RVA: 0x0003A9DC File Offset: 0x00038BDC
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 918204, RefRangeEnd = 918215, XrefRangeStart = 918129, XrefRangeEnd = 918204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PopulateTextProcessingArray()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_PopulateTextProcessingArray_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x0003AA20 File Offset: 0x00038C20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918215, XrefRangeEnd = 918221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTextInternal(string sourceText)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceText);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_SetTextInternal_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x0003AA7C File Offset: 0x00038C7C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 918230, RefRangeEnd = 918232, XrefRangeStart = 918221, XrefRangeEnd = 918230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetText(string sourceText, bool syncTextInputBox = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceText);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref syncTextInputBox;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_SetText_Public_Void_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CB0 RID: 3248 RVA: 0x0003AAE8 File Offset: 0x00038CE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918232, XrefRangeEnd = 918233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetText(string sourceText, float arg0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceText);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg0;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_SetText_Public_Void_String_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x0003AB54 File Offset: 0x00038D54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918233, XrefRangeEnd = 918234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetText(string sourceText, float arg0, float arg1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceText);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_SetText_Public_Void_String_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CB2 RID: 3250 RVA: 0x0003ABD4 File Offset: 0x00038DD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918234, XrefRangeEnd = 918235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetText(string sourceText, float arg0, float arg1, float arg2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceText);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_SetText_Public_Void_String_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CB3 RID: 3251 RVA: 0x0003AC68 File Offset: 0x00038E68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918235, XrefRangeEnd = 918236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetText(string sourceText, float arg0, float arg1, float arg2, float arg3)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceText);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg2;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg3;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_SetText_Public_Void_String_Single_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CB4 RID: 3252 RVA: 0x0003AD10 File Offset: 0x00038F10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918236, XrefRangeEnd = 918237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetText(string sourceText, float arg0, float arg1, float arg2, float arg3, float arg4)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceText);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg2;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg3;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg4;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_SetText_Public_Void_String_Single_Single_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CB5 RID: 3253 RVA: 0x0003ADC8 File Offset: 0x00038FC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918237, XrefRangeEnd = 918238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetText(string sourceText, float arg0, float arg1, float arg2, float arg3, float arg4, float arg5)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceText);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg2;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg3;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg4;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg5;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_SetText_Public_Void_String_Single_Single_Single_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CB6 RID: 3254 RVA: 0x0003AE94 File Offset: 0x00039094
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918238, XrefRangeEnd = 918239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetText(string sourceText, float arg0, float arg1, float arg2, float arg3, float arg4, float arg5, float arg6)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceText);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg2;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg3;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg4;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg5;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg6;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_SetText_Public_Void_String_Single_Single_Single_Single_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CB7 RID: 3255 RVA: 0x0003AF74 File Offset: 0x00039174
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 918260, RefRangeEnd = 918267, XrefRangeStart = 918239, XrefRangeEnd = 918260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetText(string sourceText, float arg0, float arg1, float arg2, float arg3, float arg4, float arg5, float arg6, float arg7)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceText);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg2;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg3;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg4;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg5;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg6;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg7;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_SetText_Public_Void_String_Single_Single_Single_Single_Single_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CB8 RID: 3256 RVA: 0x0003B068 File Offset: 0x00039268
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918267, XrefRangeEnd = 918280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetText(StringBuilder sourceText)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sourceText);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_SetText_Public_Void_StringBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CB9 RID: 3257 RVA: 0x0003B0C4 File Offset: 0x000392C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918280, XrefRangeEnd = 918293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetText(StringBuilder sourceText, int start, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sourceText);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_SetText_Private_Void_StringBuilder_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CBA RID: 3258 RVA: 0x0003B144 File Offset: 0x00039344
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918293, XrefRangeEnd = 918301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetText(Il2CppStructArray<char> sourceText)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sourceText);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_SetText_Public_Void_Il2CppStructArray_1_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CBB RID: 3259 RVA: 0x0003B1A0 File Offset: 0x000393A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918301, XrefRangeEnd = 918302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetText(Il2CppStructArray<char> sourceText, int start, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sourceText);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_SetText_Public_Void_Il2CppStructArray_1_Char_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CBC RID: 3260 RVA: 0x0003B220 File Offset: 0x00039420
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetCharArray(Il2CppStructArray<char> sourceText)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sourceText);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_SetCharArray_Public_Void_Il2CppStructArray_1_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CBD RID: 3261 RVA: 0x0003B27C File Offset: 0x0003947C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 918312, RefRangeEnd = 918313, XrefRangeStart = 918302, XrefRangeEnd = 918312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetCharArray(Il2CppStructArray<char> sourceText, int start, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sourceText);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_SetCharArray_Public_Void_Il2CppStructArray_1_Char_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CBE RID: 3262 RVA: 0x0003B2FC File Offset: 0x000394FC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 918324, RefRangeEnd = 918330, XrefRangeStart = 918313, XrefRangeEnd = 918324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TMP_Style GetStyle(int hashCode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hashCode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_GetStyle_Private_TMP_Style_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TMP_Style>(intPtr3) : null;
			}
		}

		// Token: 0x06000CBF RID: 3263 RVA: 0x0003B364 File Offset: 0x00039564
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 918347, RefRangeEnd = 918348, XrefRangeStart = 918330, XrefRangeEnd = 918347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ReplaceOpeningStyleTag(ref TMP_Text.TextBackingContainer sourceText, int srcIndex, out int srcOffset, ref Il2CppStructArray<TMP_Text.UnicodeChar> charBuffer, ref int writeIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(sourceText);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &srcOffset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(charBuffer);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &writeIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_ReplaceOpeningStyleTag_Private_Boolean_byref_TextBackingContainer_Int32_byref_Int32_byref_Il2CppStructArray_1_UnicodeChar_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CC0 RID: 3264 RVA: 0x0003B420 File Offset: 0x00039620
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 918379, RefRangeEnd = 918381, XrefRangeStart = 918348, XrefRangeEnd = 918379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ReplaceOpeningStyleTag(ref Il2CppStructArray<int> sourceText, int srcIndex, out int srcOffset, ref Il2CppStructArray<TMP_Text.UnicodeChar> charBuffer, ref int writeIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(sourceText);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &srcOffset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(charBuffer);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &writeIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_ReplaceOpeningStyleTag_Private_Boolean_byref_Il2CppStructArray_1_Int32_Int32_byref_Int32_byref_Il2CppStructArray_1_UnicodeChar_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CC1 RID: 3265 RVA: 0x0003B4DC File Offset: 0x000396DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 918388, RefRangeEnd = 918389, XrefRangeStart = 918381, XrefRangeEnd = 918388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReplaceClosingStyleTag(ref TMP_Text.TextBackingContainer sourceText, int srcIndex, ref Il2CppStructArray<TMP_Text.UnicodeChar> charBuffer, ref int writeIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(sourceText);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(charBuffer);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &writeIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_ReplaceClosingStyleTag_Private_Void_byref_TextBackingContainer_Int32_byref_Il2CppStructArray_1_UnicodeChar_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CC2 RID: 3266 RVA: 0x0003B578 File Offset: 0x00039778
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 918415, RefRangeEnd = 918417, XrefRangeStart = 918389, XrefRangeEnd = 918415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReplaceClosingStyleTag(ref Il2CppStructArray<int> sourceText, int srcIndex, ref Il2CppStructArray<TMP_Text.UnicodeChar> charBuffer, ref int writeIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(sourceText);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(charBuffer);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &writeIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_ReplaceClosingStyleTag_Private_Void_byref_Il2CppStructArray_1_Int32_Int32_byref_Il2CppStructArray_1_UnicodeChar_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CC3 RID: 3267 RVA: 0x0003B614 File Offset: 0x00039814
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 918423, RefRangeEnd = 918424, XrefRangeStart = 918417, XrefRangeEnd = 918423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool InsertOpeningStyleTag(TMP_Style style, int srcIndex, ref Il2CppStructArray<TMP_Text.UnicodeChar> charBuffer, ref int writeIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(style);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(charBuffer);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &writeIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_InsertOpeningStyleTag_Private_Boolean_TMP_Style_Int32_byref_Il2CppStructArray_1_UnicodeChar_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CC4 RID: 3268 RVA: 0x0003B6BC File Offset: 0x000398BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 918431, RefRangeEnd = 918432, XrefRangeStart = 918424, XrefRangeEnd = 918431, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InsertClosingStyleTag(ref Il2CppStructArray<TMP_Text.UnicodeChar> charBuffer, ref int writeIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(charBuffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &writeIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_InsertClosingStyleTag_Private_Void_byref_Il2CppStructArray_1_UnicodeChar_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CC5 RID: 3269 RVA: 0x0003B72C File Offset: 0x0003992C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 918436, RefRangeEnd = 918438, XrefRangeStart = 918432, XrefRangeEnd = 918436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetMarkupTagHashCode(Il2CppStructArray<int> tagDefinition, int readIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tagDefinition);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref readIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_GetMarkupTagHashCode_Private_Int32_Il2CppStructArray_1_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CC6 RID: 3270 RVA: 0x0003B7A8 File Offset: 0x000399A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918438, XrefRangeEnd = 918444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetMarkupTagHashCode(TMP_Text.TextBackingContainer tagDefinition, int readIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(tagDefinition));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref readIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_GetMarkupTagHashCode_Private_Int32_TextBackingContainer_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CC7 RID: 3271 RVA: 0x0003B828 File Offset: 0x00039A28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918444, XrefRangeEnd = 918449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetStyleHashCode(ref Il2CppStructArray<int> text, int index, out int closeIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &closeIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_GetStyleHashCode_Private_Int32_byref_Il2CppStructArray_1_Int32_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CC8 RID: 3272 RVA: 0x0003B8B8 File Offset: 0x00039AB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918449, XrefRangeEnd = 918459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetStyleHashCode(ref TMP_Text.TextBackingContainer text, int index, out int closeIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &closeIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_GetStyleHashCode_Private_Int32_byref_TextBackingContainer_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CC9 RID: 3273 RVA: 0x0003B948 File Offset: 0x00039B48
		[CallerCount(25)]
		[CachedScanResults(RefRangeStart = 918461, RefRangeEnd = 918486, XrefRangeStart = 918459, XrefRangeEnd = 918461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResizeInternalArray<T>(ref Il2CppArrayBase<T> array)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(array);
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TMP_Text.MethodInfoStoreGeneric_ResizeInternalArray_Private_Void_byref_Il2CppArrayBase_1_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				array = ((intPtr4 == 0) ? null : new Il2CppArrayBase(intPtr4));
			}
		}

		// Token: 0x06000CCA RID: 3274 RVA: 0x0003B9C4 File Offset: 0x00039BC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 918487, RefRangeEnd = 918488, XrefRangeStart = 918486, XrefRangeEnd = 918487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResizeInternalArray<T>(ref Il2CppArrayBase<T> array, int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(array);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TMP_Text.MethodInfoStoreGeneric_ResizeInternalArray_Private_Void_byref_Il2CppArrayBase_1_T_Int32_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			array = ((intPtr4 == 0) ? null : new Il2CppArrayBase(intPtr4));
		}

		// Token: 0x06000CCB RID: 3275 RVA: 0x0003BA50 File Offset: 0x00039C50
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 918523, RefRangeEnd = 918524, XrefRangeStart = 918488, XrefRangeEnd = 918523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddFloatToInternalTextBackingArray(float value, int padding, int precision, ref int writeIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref padding;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref precision;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &writeIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_AddFloatToInternalTextBackingArray_Private_Void_Single_Int32_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CCC RID: 3276 RVA: 0x0003BAE0 File Offset: 0x00039CE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918524, XrefRangeEnd = 918530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddIntegerToInternalTextBackingArray(double number, int padding, ref int writeIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref number;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref padding;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &writeIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_AddIntegerToInternalTextBackingArray_Private_Void_Double_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CCD RID: 3277 RVA: 0x0003BB5C File Offset: 0x00039D5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918530, XrefRangeEnd = 918539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string InternalTextBackingArrayToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_InternalTextBackingArrayToString_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000CCE RID: 3278 RVA: 0x0003BBA8 File Offset: 0x00039DA8
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int SetArraySizes(Il2CppStructArray<TMP_Text.UnicodeChar> unicodeChars)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(unicodeChars);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_SetArraySizes_Internal_Virtual_New_Int32_Il2CppStructArray_1_UnicodeChar_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CCF RID: 3279 RVA: 0x0003BC1C File Offset: 0x00039E1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918539, XrefRangeEnd = 918541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 GetPreferredValues()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_GetPreferredValues_Public_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CD0 RID: 3280 RVA: 0x0003BC6C File Offset: 0x00039E6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918541, XrefRangeEnd = 918544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 GetPreferredValues(float width, float height)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_GetPreferredValues_Public_Vector2_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CD1 RID: 3281 RVA: 0x0003BCE4 File Offset: 0x00039EE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918544, XrefRangeEnd = 918556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 GetPreferredValues(string text)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_GetPreferredValues_Public_Vector2_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CD2 RID: 3282 RVA: 0x0003BD4C File Offset: 0x00039F4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918556, XrefRangeEnd = 918564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 GetPreferredValues(string text, float width, float height)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_GetPreferredValues_Public_Vector2_String_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CD3 RID: 3283 RVA: 0x0003BDDC File Offset: 0x00039FDC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 918575, RefRangeEnd = 918577, XrefRangeStart = 918564, XrefRangeEnd = 918575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetPreferredWidth()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_GetPreferredWidth_Protected_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CD4 RID: 3284 RVA: 0x0003BE2C File Offset: 0x0003A02C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 918578, RefRangeEnd = 918581, XrefRangeStart = 918577, XrefRangeEnd = 918578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetPreferredWidth(Vector2 margin)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref margin;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_GetPreferredWidth_Private_Single_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CD5 RID: 3285 RVA: 0x0003BE90 File Offset: 0x0003A090
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 918596, RefRangeEnd = 918598, XrefRangeStart = 918581, XrefRangeEnd = 918596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetPreferredHeight()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_GetPreferredHeight_Protected_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CD6 RID: 3286 RVA: 0x0003BEE0 File Offset: 0x0003A0E0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 918599, RefRangeEnd = 918602, XrefRangeStart = 918598, XrefRangeEnd = 918599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetPreferredHeight(Vector2 margin)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref margin;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_GetPreferredHeight_Private_Single_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CD7 RID: 3287 RVA: 0x0003BF44 File Offset: 0x0003A144
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918602, XrefRangeEnd = 918604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 GetRenderedValues()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_GetRenderedValues_Public_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CD8 RID: 3288 RVA: 0x0003BF94 File Offset: 0x0003A194
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918604, XrefRangeEnd = 918606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 GetRenderedValues(bool onlyVisibleCharacters)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref onlyVisibleCharacters;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_GetRenderedValues_Public_Vector2_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CD9 RID: 3289 RVA: 0x0003BFF8 File Offset: 0x0003A1F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetRenderedWidth()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_GetRenderedWidth_Private_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CDA RID: 3290 RVA: 0x0003C048 File Offset: 0x0003A248
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918606, XrefRangeEnd = 918608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetRenderedWidth(bool onlyVisibleCharacters)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref onlyVisibleCharacters;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_GetRenderedWidth_Protected_Single_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CDB RID: 3291 RVA: 0x0003C0AC File Offset: 0x0003A2AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetRenderedHeight()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_GetRenderedHeight_Private_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CDC RID: 3292 RVA: 0x0003C0FC File Offset: 0x0003A2FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918608, XrefRangeEnd = 918610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetRenderedHeight(bool onlyVisibleCharacters)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref onlyVisibleCharacters;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_GetRenderedHeight_Protected_Single_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CDD RID: 3293 RVA: 0x0003C160 File Offset: 0x0003A360
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 918610, XrefRangeEnd = 918823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Vector2 CalculatePreferredValues(ref float fontSize, Vector2 marginSize, bool isTextAutoSizingEnabled, bool isWordWrappingEnabled)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &fontSize;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref marginSize;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isTextAutoSizingEnabled;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isWordWrappingEnabled;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_CalculatePreferredValues_Protected_Virtual_New_Vector2_byref_Single_Vector2_Boolean_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CDE RID: 3294 RVA: 0x0003C208 File Offset: 0x0003A408
		[CallerCount(232)]
		[CachedScanResults(RefRangeStart = 918823, RefRangeEnd = 919055, XrefRangeStart = 918823, XrefRangeEnd = 918823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Bounds GetCompoundBounds()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_GetCompoundBounds_Protected_Virtual_New_Bounds_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CDF RID: 3295 RVA: 0x0003C264 File Offset: 0x0003A464
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 919055, XrefRangeEnd = 919056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Rect GetCanvasSpaceClippingRect()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_GetCanvasSpaceClippingRect_Internal_Virtual_New_Rect_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x0003C2C0 File Offset: 0x0003A4C0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 919067, RefRangeEnd = 919073, XrefRangeStart = 919056, XrefRangeEnd = 919067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Bounds GetTextBounds()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_GetTextBounds_Protected_Bounds_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CE1 RID: 3297 RVA: 0x0003C310 File Offset: 0x0003A510
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 919084, RefRangeEnd = 919087, XrefRangeStart = 919073, XrefRangeEnd = 919084, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Bounds GetTextBounds(bool onlyVisibleCharacters)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref onlyVisibleCharacters;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_GetTextBounds_Protected_Bounds_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CE2 RID: 3298 RVA: 0x0003C374 File Offset: 0x0003A574
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 919087, RefRangeEnd = 919090, XrefRangeStart = 919087, XrefRangeEnd = 919087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AdjustLineOffset(int startIndex, int endIndex, float offset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref startIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_AdjustLineOffset_Protected_Void_Int32_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CE3 RID: 3299 RVA: 0x0003C3F0 File Offset: 0x0003A5F0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 919106, RefRangeEnd = 919109, XrefRangeStart = 919090, XrefRangeEnd = 919106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResizeLineExtents(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_ResizeLineExtents_Protected_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CE4 RID: 3300 RVA: 0x0003C444 File Offset: 0x0003A644
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual TMP_TextInfo GetTextInfo(string text)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_GetTextInfo_Public_Virtual_New_TMP_TextInfo_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TMP_TextInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06000CE5 RID: 3301 RVA: 0x0003C4BC File Offset: 0x0003A6BC
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ComputeMarginSize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_ComputeMarginSize_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CE6 RID: 3302 RVA: 0x0003C50C File Offset: 0x0003A70C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 919124, RefRangeEnd = 919130, XrefRangeStart = 919109, XrefRangeEnd = 919124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InsertNewLine(int i, float baseScale, float currentElementScale, float currentEmScale, float glyphAdjustment, float boldSpacingAdjustment, float characterSpacingAdjustment, float width, float lineGap, ref bool isMaxVisibleDescenderSet, ref float maxVisibleDescender)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref baseScale;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref currentElementScale;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref currentEmScale;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref glyphAdjustment;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref boldSpacingAdjustment;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref characterSpacingAdjustment;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lineGap;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &isMaxVisibleDescenderSet;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &maxVisibleDescender;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_InsertNewLine_Protected_Void_Int32_Single_Single_Single_Single_Single_Single_Single_Single_byref_Boolean_byref_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CE7 RID: 3303 RVA: 0x0003C624 File Offset: 0x0003A824
		[CallerCount(36)]
		[CachedScanResults(RefRangeStart = 919150, RefRangeEnd = 919186, XrefRangeStart = 919130, XrefRangeEnd = 919150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SaveWordWrappingState(ref WordWrapState state, int index, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(state);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_SaveWordWrappingState_Protected_Void_byref_WordWrapState_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CE8 RID: 3304 RVA: 0x0003C6A4 File Offset: 0x0003A8A4
		[CallerCount(25)]
		[CachedScanResults(RefRangeStart = 919207, RefRangeEnd = 919232, XrefRangeStart = 919186, XrefRangeEnd = 919207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int RestoreWordWrappingState(ref WordWrapState state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(state);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_RestoreWordWrappingState_Protected_Int32_byref_WordWrapState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CE9 RID: 3305 RVA: 0x0003C70C File Offset: 0x0003A90C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 919232, XrefRangeEnd = 919271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SaveGlyphVertexInfo(float padding, float style_padding, Color32 vertexColor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref padding;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref style_padding;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref vertexColor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_SaveGlyphVertexInfo_Protected_Virtual_New_Void_Single_Single_Color32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CEA RID: 3306 RVA: 0x0003C794 File Offset: 0x0003A994
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 919271, XrefRangeEnd = 919315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SaveSpriteVertexInfo(Color32 vertexColor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref vertexColor;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_SaveSpriteVertexInfo_Protected_Virtual_New_Void_Color32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CEB RID: 3307 RVA: 0x0003C7F4 File Offset: 0x0003A9F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 919315, XrefRangeEnd = 919320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void FillCharacterVertexBuffers(int i, int index_X4)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index_X4;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_FillCharacterVertexBuffers_Protected_Virtual_New_Void_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CEC RID: 3308 RVA: 0x0003C868 File Offset: 0x0003AA68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 919320, XrefRangeEnd = 919325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void FillCharacterVertexBuffers(int i, int index_X4, bool isVolumetric)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index_X4;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isVolumetric;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_FillCharacterVertexBuffers_Protected_Virtual_New_Void_Int32_Int32_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CED RID: 3309 RVA: 0x0003C8F0 File Offset: 0x0003AAF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 919325, XrefRangeEnd = 919330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void FillSpriteVertexBuffers(int i, int index_X4)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index_X4;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_FillSpriteVertexBuffers_Protected_Virtual_New_Void_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CEE RID: 3310 RVA: 0x0003C964 File Offset: 0x0003AB64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 919330, XrefRangeEnd = 919355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void DrawUnderlineMesh(Vector3 start, Vector3 end, ref int index, float startScale, float endScale, float maxScale, float sdfScale, Color32 underlineColor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref start;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &index;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startScale;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endScale;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxScale;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sdfScale;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref underlineColor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_DrawUnderlineMesh_Protected_Virtual_New_Void_Vector3_Vector3_byref_Int32_Single_Single_Single_Single_Color32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x0003CA4C File Offset: 0x0003AC4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 919355, XrefRangeEnd = 919365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void DrawTextHighlight(Vector3 start, Vector3 end, ref int index, Color32 highlightColor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref start;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &index;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref highlightColor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_DrawTextHighlight_Protected_Virtual_New_Void_Vector3_Vector3_byref_Int32_Color32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CF0 RID: 3312 RVA: 0x0003CAE8 File Offset: 0x0003ACE8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 919402, RefRangeEnd = 919404, XrefRangeStart = 919365, XrefRangeEnd = 919402, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadDefaultSettings()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_LoadDefaultSettings_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CF1 RID: 3313 RVA: 0x0003CB2C File Offset: 0x0003AD2C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 919406, RefRangeEnd = 919408, XrefRangeStart = 919404, XrefRangeEnd = 919406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetSpecialCharacters(TMP_FontAsset fontAsset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fontAsset);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_GetSpecialCharacters_Protected_Void_TMP_FontAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CF2 RID: 3314 RVA: 0x0003CB88 File Offset: 0x0003AD88
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 919433, RefRangeEnd = 919436, XrefRangeStart = 919408, XrefRangeEnd = 919433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetEllipsisSpecialCharacter(TMP_FontAsset fontAsset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fontAsset);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_GetEllipsisSpecialCharacter_Protected_Void_TMP_FontAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CF3 RID: 3315 RVA: 0x0003CBE4 File Offset: 0x0003ADE4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 919451, RefRangeEnd = 919454, XrefRangeStart = 919436, XrefRangeEnd = 919451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetUnderlineSpecialCharacter(TMP_FontAsset fontAsset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fontAsset);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_GetUnderlineSpecialCharacter_Protected_Void_TMP_FontAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CF4 RID: 3316 RVA: 0x0003CC40 File Offset: 0x0003AE40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 919454, XrefRangeEnd = 919455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReplaceTagWithCharacter(Il2CppStructArray<int> chars, int insertionIndex, int tagLength, char c)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chars);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref insertionIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tagLength;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref c;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_ReplaceTagWithCharacter_Protected_Void_Il2CppStructArray_1_Int32_Int32_Int32_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CF5 RID: 3317 RVA: 0x0003CCD4 File Offset: 0x0003AED4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 919455, XrefRangeEnd = 919456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TMP_FontAsset GetFontAssetForWeight(int fontWeight)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fontWeight;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_GetFontAssetForWeight_Protected_TMP_FontAsset_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TMP_FontAsset>(intPtr3) : null;
			}
		}

		// Token: 0x06000CF6 RID: 3318 RVA: 0x0003CD3C File Offset: 0x0003AF3C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 919474, RefRangeEnd = 919476, XrefRangeStart = 919456, XrefRangeEnd = 919474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TMP_TextElement GetTextElement(uint unicode, TMP_FontAsset fontAsset, FontStyles fontStyle, FontWeight fontWeight, out bool isUsingAlternativeTypeface)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref unicode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fontAsset);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fontStyle;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fontWeight;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &isUsingAlternativeTypeface;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_GetTextElement_Internal_TMP_TextElement_UInt32_TMP_FontAsset_FontStyles_FontWeight_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TMP_TextElement>(intPtr3) : null;
		}

		// Token: 0x06000CF7 RID: 3319 RVA: 0x0003CDF8 File Offset: 0x0003AFF8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetActiveSubMeshes(bool state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_SetActiveSubMeshes_Protected_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CF8 RID: 3320 RVA: 0x0003CE58 File Offset: 0x0003B058
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void DestroySubMeshObjects()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_DestroySubMeshObjects_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CF9 RID: 3321 RVA: 0x0003CEA8 File Offset: 0x0003B0A8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ClearMesh()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_ClearMesh_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CFA RID: 3322 RVA: 0x0003CEF8 File Offset: 0x0003B0F8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ClearMesh(bool uploadGeometry)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref uploadGeometry;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_ClearMesh_Public_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x0003CF58 File Offset: 0x0003B158
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 919476, XrefRangeEnd = 919482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetParsedText()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_GetParsedText_Public_Virtual_New_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x0003CFB0 File Offset: 0x0003B1B0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 919492, RefRangeEnd = 919494, XrefRangeStart = 919482, XrefRangeEnd = 919492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsSelfOrLinkedAncestor(TMP_Text targetTextComponent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(targetTextComponent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_IsSelfOrLinkedAncestor_Internal_Boolean_TMP_Text_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CFD RID: 3325 RVA: 0x0003D018 File Offset: 0x0003B218
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 919506, RefRangeEnd = 919509, XrefRangeStart = 919494, XrefRangeEnd = 919506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReleaseLinkedTextComponent(TMP_Text targetTextComponent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(targetTextComponent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_ReleaseLinkedTextComponent_Internal_Void_TMP_Text_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CFE RID: 3326 RVA: 0x0003D074 File Offset: 0x0003B274
		[CallerCount(0)]
		public unsafe Vector2 PackUV(float x, float y, float scale)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scale;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_PackUV_Protected_Vector2_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CFF RID: 3327 RVA: 0x0003D0FC File Offset: 0x0003B2FC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 919509, RefRangeEnd = 919517, XrefRangeStart = 919509, XrefRangeEnd = 919509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float PackUV(float x, float y)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_PackUV_Protected_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D00 RID: 3328 RVA: 0x0003D174 File Offset: 0x0003B374
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void InternalUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TMP_Text.NativeMethodInfoPtr_InternalUpdate_Internal_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D01 RID: 3329 RVA: 0x0003D1C4 File Offset: 0x0003B3C4
		[CallerCount(82)]
		[CachedScanResults(RefRangeStart = 919517, RefRangeEnd = 919599, XrefRangeStart = 919517, XrefRangeEnd = 919517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int HexToInt(char hex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_HexToInt_Protected_Int32_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D02 RID: 3330 RVA: 0x0003D228 File Offset: 0x0003B428
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 919599, XrefRangeEnd = 919607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetUTF16(string text, int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_GetUTF16_Protected_Int32_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D03 RID: 3331 RVA: 0x0003D2A4 File Offset: 0x0003B4A4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 919611, RefRangeEnd = 919613, XrefRangeStart = 919607, XrefRangeEnd = 919611, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetUTF16(Il2CppStructArray<int> text, int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_GetUTF16_Protected_Int32_Il2CppStructArray_1_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D04 RID: 3332 RVA: 0x0003D320 File Offset: 0x0003B520
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 919611, RefRangeEnd = 919613, XrefRangeStart = 919611, XrefRangeEnd = 919613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetUTF16(Il2CppStructArray<uint> text, int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_GetUTF16_Internal_Int32_Il2CppStructArray_1_UInt32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D05 RID: 3333 RVA: 0x0003D39C File Offset: 0x0003B59C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 919613, XrefRangeEnd = 919621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetUTF16(StringBuilder text, int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_GetUTF16_Protected_Int32_StringBuilder_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D06 RID: 3334 RVA: 0x0003D418 File Offset: 0x0003B618
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 919629, RefRangeEnd = 919630, XrefRangeStart = 919621, XrefRangeEnd = 919629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetUTF16(TMP_Text.TextBackingContainer text, int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(text));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_GetUTF16_Private_Int32_TextBackingContainer_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D07 RID: 3335 RVA: 0x0003D498 File Offset: 0x0003B698
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 919630, XrefRangeEnd = 919646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetUTF32(string text, int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_GetUTF32_Protected_Int32_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D08 RID: 3336 RVA: 0x0003D514 File Offset: 0x0003B714
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 919654, RefRangeEnd = 919656, XrefRangeStart = 919646, XrefRangeEnd = 919654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetUTF32(Il2CppStructArray<int> text, int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_GetUTF32_Protected_Int32_Il2CppStructArray_1_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D09 RID: 3337 RVA: 0x0003D590 File Offset: 0x0003B790
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 919654, RefRangeEnd = 919656, XrefRangeStart = 919654, XrefRangeEnd = 919656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetUTF32(Il2CppStructArray<uint> text, int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_GetUTF32_Internal_Int32_Il2CppStructArray_1_UInt32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D0A RID: 3338 RVA: 0x0003D60C File Offset: 0x0003B80C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 919656, XrefRangeEnd = 919672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetUTF32(StringBuilder text, int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_GetUTF32_Protected_Int32_StringBuilder_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D0B RID: 3339 RVA: 0x0003D688 File Offset: 0x0003B888
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 919688, RefRangeEnd = 919689, XrefRangeStart = 919672, XrefRangeEnd = 919688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetUTF32(TMP_Text.TextBackingContainer text, int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(text));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_GetUTF32_Private_Int32_TextBackingContainer_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D0C RID: 3340 RVA: 0x0003D708 File Offset: 0x0003B908
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 919705, RefRangeEnd = 919706, XrefRangeStart = 919689, XrefRangeEnd = 919705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 HexCharsToColor(Il2CppStructArray<char> hexChars, int tagCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(hexChars);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tagCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_HexCharsToColor_Protected_Color32_Il2CppStructArray_1_Char_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D0D RID: 3341 RVA: 0x0003D784 File Offset: 0x0003B984
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 919706, XrefRangeEnd = 919719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 HexCharsToColor(Il2CppStructArray<char> hexChars, int startIndex, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(hexChars);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_HexCharsToColor_Protected_Color32_Il2CppStructArray_1_Char_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D0E RID: 3342 RVA: 0x0003D814 File Offset: 0x0003BA14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 919719, XrefRangeEnd = 919723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetAttributeParameters(Il2CppStructArray<char> chars, int startIndex, int length, ref Il2CppStructArray<float> parameters)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chars);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(parameters);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_GetAttributeParameters_Private_Int32_Il2CppStructArray_1_Char_Int32_Int32_byref_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D0F RID: 3343 RVA: 0x0003D8BC File Offset: 0x0003BABC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 919723, XrefRangeEnd = 919724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float ConvertToFloat(Il2CppStructArray<char> chars, int startIndex, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chars);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_ConvertToFloat_Protected_Single_Il2CppStructArray_1_Char_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D10 RID: 3344 RVA: 0x0003D94C File Offset: 0x0003BB4C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 919727, RefRangeEnd = 919728, XrefRangeStart = 919724, XrefRangeEnd = 919727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float ConvertToFloat(Il2CppStructArray<char> chars, int startIndex, int length, out int lastIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chars);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lastIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_ConvertToFloat_Protected_Single_Il2CppStructArray_1_Char_Int32_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D11 RID: 3345 RVA: 0x0003D9F0 File Offset: 0x0003BBF0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 919894, RefRangeEnd = 919899, XrefRangeStart = 919728, XrefRangeEnd = 919894, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ValidateHtmlTag(Il2CppStructArray<TMP_Text.UnicodeChar> chars, int startIndex, out int endIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chars);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &endIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr_ValidateHtmlTag_Internal_Boolean_Il2CppStructArray_1_UnicodeChar_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D12 RID: 3346 RVA: 0x0003DA80 File Offset: 0x0003BC80
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 920024, RefRangeEnd = 920026, XrefRangeStart = 919899, XrefRangeEnd = 920024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TMP_Text()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D13 RID: 3347 RVA: 0x0003DACC File Offset: 0x0003BCCC
		// Note: this type is marked as 'beforefieldinit'.
		static TMP_Text()
		{
			Il2CppClassPointerStore<TMP_Text>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "TMP_Text");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr);
			TMP_Text.NativeFieldInfoPtr_m_text = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_text");
			TMP_Text.NativeFieldInfoPtr_m_IsTextBackingStringDirty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_IsTextBackingStringDirty");
			TMP_Text.NativeFieldInfoPtr_m_TextPreprocessor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_TextPreprocessor");
			TMP_Text.NativeFieldInfoPtr_m_isRightToLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_isRightToLeft");
			TMP_Text.NativeFieldInfoPtr_m_fontAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_fontAsset");
			TMP_Text.NativeFieldInfoPtr_m_currentFontAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_currentFontAsset");
			TMP_Text.NativeFieldInfoPtr_m_isSDFShader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_isSDFShader");
			TMP_Text.NativeFieldInfoPtr_m_sharedMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_sharedMaterial");
			TMP_Text.NativeFieldInfoPtr_m_currentMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_currentMaterial");
			TMP_Text.NativeFieldInfoPtr_m_materialReferences = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_materialReferences");
			TMP_Text.NativeFieldInfoPtr_m_materialReferenceIndexLookup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_materialReferenceIndexLookup");
			TMP_Text.NativeFieldInfoPtr_m_materialReferenceStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_materialReferenceStack");
			TMP_Text.NativeFieldInfoPtr_m_currentMaterialIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_currentMaterialIndex");
			TMP_Text.NativeFieldInfoPtr_m_fontSharedMaterials = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_fontSharedMaterials");
			TMP_Text.NativeFieldInfoPtr_m_fontMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_fontMaterial");
			TMP_Text.NativeFieldInfoPtr_m_fontMaterials = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_fontMaterials");
			TMP_Text.NativeFieldInfoPtr_m_isMaterialDirty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_isMaterialDirty");
			TMP_Text.NativeFieldInfoPtr_m_fontColor32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_fontColor32");
			TMP_Text.NativeFieldInfoPtr_m_fontColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_fontColor");
			TMP_Text.NativeFieldInfoPtr_s_colorWhite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "s_colorWhite");
			TMP_Text.NativeFieldInfoPtr_m_underlineColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_underlineColor");
			TMP_Text.NativeFieldInfoPtr_m_strikethroughColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_strikethroughColor");
			TMP_Text.NativeFieldInfoPtr_m_enableVertexGradient = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_enableVertexGradient");
			TMP_Text.NativeFieldInfoPtr_m_colorMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_colorMode");
			TMP_Text.NativeFieldInfoPtr_m_fontColorGradient = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_fontColorGradient");
			TMP_Text.NativeFieldInfoPtr_m_fontColorGradientPreset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_fontColorGradientPreset");
			TMP_Text.NativeFieldInfoPtr_m_spriteAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_spriteAsset");
			TMP_Text.NativeFieldInfoPtr_m_tintAllSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_tintAllSprites");
			TMP_Text.NativeFieldInfoPtr_m_tintSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_tintSprite");
			TMP_Text.NativeFieldInfoPtr_m_spriteColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_spriteColor");
			TMP_Text.NativeFieldInfoPtr_m_StyleSheet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_StyleSheet");
			TMP_Text.NativeFieldInfoPtr_m_TextStyle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_TextStyle");
			TMP_Text.NativeFieldInfoPtr_m_TextStyleHashCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_TextStyleHashCode");
			TMP_Text.NativeFieldInfoPtr_m_overrideHtmlColors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_overrideHtmlColors");
			TMP_Text.NativeFieldInfoPtr_m_faceColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_faceColor");
			TMP_Text.NativeFieldInfoPtr_m_outlineColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_outlineColor");
			TMP_Text.NativeFieldInfoPtr_m_outlineWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_outlineWidth");
			TMP_Text.NativeFieldInfoPtr_m_fontSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_fontSize");
			TMP_Text.NativeFieldInfoPtr_m_currentFontSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_currentFontSize");
			TMP_Text.NativeFieldInfoPtr_m_fontSizeBase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_fontSizeBase");
			TMP_Text.NativeFieldInfoPtr_m_sizeStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_sizeStack");
			TMP_Text.NativeFieldInfoPtr_m_fontWeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_fontWeight");
			TMP_Text.NativeFieldInfoPtr_m_FontWeightInternal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_FontWeightInternal");
			TMP_Text.NativeFieldInfoPtr_m_FontWeightStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_FontWeightStack");
			TMP_Text.NativeFieldInfoPtr_m_enableAutoSizing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_enableAutoSizing");
			TMP_Text.NativeFieldInfoPtr_m_maxFontSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_maxFontSize");
			TMP_Text.NativeFieldInfoPtr_m_minFontSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_minFontSize");
			TMP_Text.NativeFieldInfoPtr_m_AutoSizeIterationCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_AutoSizeIterationCount");
			TMP_Text.NativeFieldInfoPtr_m_AutoSizeMaxIterationCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_AutoSizeMaxIterationCount");
			TMP_Text.NativeFieldInfoPtr_m_IsAutoSizePointSizeSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_IsAutoSizePointSizeSet");
			TMP_Text.NativeFieldInfoPtr_m_fontSizeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_fontSizeMin");
			TMP_Text.NativeFieldInfoPtr_m_fontSizeMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_fontSizeMax");
			TMP_Text.NativeFieldInfoPtr_m_fontStyle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_fontStyle");
			TMP_Text.NativeFieldInfoPtr_m_FontStyleInternal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_FontStyleInternal");
			TMP_Text.NativeFieldInfoPtr_m_fontStyleStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_fontStyleStack");
			TMP_Text.NativeFieldInfoPtr_m_isUsingBold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_isUsingBold");
			TMP_Text.NativeFieldInfoPtr_m_HorizontalAlignment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_HorizontalAlignment");
			TMP_Text.NativeFieldInfoPtr_m_VerticalAlignment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_VerticalAlignment");
			TMP_Text.NativeFieldInfoPtr_m_textAlignment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_textAlignment");
			TMP_Text.NativeFieldInfoPtr_m_lineJustification = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_lineJustification");
			TMP_Text.NativeFieldInfoPtr_m_lineJustificationStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_lineJustificationStack");
			TMP_Text.NativeFieldInfoPtr_m_textContainerLocalCorners = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_textContainerLocalCorners");
			TMP_Text.NativeFieldInfoPtr_m_characterSpacing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_characterSpacing");
			TMP_Text.NativeFieldInfoPtr_m_cSpacing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_cSpacing");
			TMP_Text.NativeFieldInfoPtr_m_monoSpacing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_monoSpacing");
			TMP_Text.NativeFieldInfoPtr_m_wordSpacing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_wordSpacing");
			TMP_Text.NativeFieldInfoPtr_m_lineSpacing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_lineSpacing");
			TMP_Text.NativeFieldInfoPtr_m_lineSpacingDelta = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_lineSpacingDelta");
			TMP_Text.NativeFieldInfoPtr_m_lineHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_lineHeight");
			TMP_Text.NativeFieldInfoPtr_m_IsDrivenLineSpacing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_IsDrivenLineSpacing");
			TMP_Text.NativeFieldInfoPtr_m_lineSpacingMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_lineSpacingMax");
			TMP_Text.NativeFieldInfoPtr_m_paragraphSpacing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_paragraphSpacing");
			TMP_Text.NativeFieldInfoPtr_m_charWidthMaxAdj = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_charWidthMaxAdj");
			TMP_Text.NativeFieldInfoPtr_m_charWidthAdjDelta = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_charWidthAdjDelta");
			TMP_Text.NativeFieldInfoPtr_m_enableWordWrapping = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_enableWordWrapping");
			TMP_Text.NativeFieldInfoPtr_m_isCharacterWrappingEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_isCharacterWrappingEnabled");
			TMP_Text.NativeFieldInfoPtr_m_isNonBreakingSpace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_isNonBreakingSpace");
			TMP_Text.NativeFieldInfoPtr_m_isIgnoringAlignment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_isIgnoringAlignment");
			TMP_Text.NativeFieldInfoPtr_m_wordWrappingRatios = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_wordWrappingRatios");
			TMP_Text.NativeFieldInfoPtr_m_overflowMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_overflowMode");
			TMP_Text.NativeFieldInfoPtr_m_firstOverflowCharacterIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_firstOverflowCharacterIndex");
			TMP_Text.NativeFieldInfoPtr_m_linkedTextComponent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_linkedTextComponent");
			TMP_Text.NativeFieldInfoPtr_parentLinkedComponent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "parentLinkedComponent");
			TMP_Text.NativeFieldInfoPtr_m_isTextTruncated = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_isTextTruncated");
			TMP_Text.NativeFieldInfoPtr_m_enableKerning = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_enableKerning");
			TMP_Text.NativeFieldInfoPtr_m_GlyphHorizontalAdvanceAdjustment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_GlyphHorizontalAdvanceAdjustment");
			TMP_Text.NativeFieldInfoPtr_m_enableExtraPadding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_enableExtraPadding");
			TMP_Text.NativeFieldInfoPtr_checkPaddingRequired = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "checkPaddingRequired");
			TMP_Text.NativeFieldInfoPtr_m_isRichText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_isRichText");
			TMP_Text.NativeFieldInfoPtr_m_parseCtrlCharacters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_parseCtrlCharacters");
			TMP_Text.NativeFieldInfoPtr_m_isOverlay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_isOverlay");
			TMP_Text.NativeFieldInfoPtr_m_isOrthographic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_isOrthographic");
			TMP_Text.NativeFieldInfoPtr_m_isCullingEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_isCullingEnabled");
			TMP_Text.NativeFieldInfoPtr_m_isMaskingEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_isMaskingEnabled");
			TMP_Text.NativeFieldInfoPtr_isMaskUpdateRequired = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "isMaskUpdateRequired");
			TMP_Text.NativeFieldInfoPtr_m_ignoreCulling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_ignoreCulling");
			TMP_Text.NativeFieldInfoPtr_m_horizontalMapping = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_horizontalMapping");
			TMP_Text.NativeFieldInfoPtr_m_verticalMapping = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_verticalMapping");
			TMP_Text.NativeFieldInfoPtr_m_uvLineOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_uvLineOffset");
			TMP_Text.NativeFieldInfoPtr_m_renderMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_renderMode");
			TMP_Text.NativeFieldInfoPtr_m_geometrySortingOrder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_geometrySortingOrder");
			TMP_Text.NativeFieldInfoPtr_m_IsTextObjectScaleStatic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_IsTextObjectScaleStatic");
			TMP_Text.NativeFieldInfoPtr_m_VertexBufferAutoSizeReduction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_VertexBufferAutoSizeReduction");
			TMP_Text.NativeFieldInfoPtr_m_firstVisibleCharacter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_firstVisibleCharacter");
			TMP_Text.NativeFieldInfoPtr_m_maxVisibleCharacters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_maxVisibleCharacters");
			TMP_Text.NativeFieldInfoPtr_m_maxVisibleWords = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_maxVisibleWords");
			TMP_Text.NativeFieldInfoPtr_m_maxVisibleLines = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_maxVisibleLines");
			TMP_Text.NativeFieldInfoPtr_m_useMaxVisibleDescender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_useMaxVisibleDescender");
			TMP_Text.NativeFieldInfoPtr_m_pageToDisplay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_pageToDisplay");
			TMP_Text.NativeFieldInfoPtr_m_isNewPage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_isNewPage");
			TMP_Text.NativeFieldInfoPtr_m_margin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_margin");
			TMP_Text.NativeFieldInfoPtr_m_marginLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_marginLeft");
			TMP_Text.NativeFieldInfoPtr_m_marginRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_marginRight");
			TMP_Text.NativeFieldInfoPtr_m_marginWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_marginWidth");
			TMP_Text.NativeFieldInfoPtr_m_marginHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_marginHeight");
			TMP_Text.NativeFieldInfoPtr_m_width = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_width");
			TMP_Text.NativeFieldInfoPtr_m_textInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_textInfo");
			TMP_Text.NativeFieldInfoPtr_m_havePropertiesChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_havePropertiesChanged");
			TMP_Text.NativeFieldInfoPtr_m_isUsingLegacyAnimationComponent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_isUsingLegacyAnimationComponent");
			TMP_Text.NativeFieldInfoPtr_m_transform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_transform");
			TMP_Text.NativeFieldInfoPtr_m_rectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_rectTransform");
			TMP_Text.NativeFieldInfoPtr_m_PreviousRectTransformSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_PreviousRectTransformSize");
			TMP_Text.NativeFieldInfoPtr_m_PreviousPivotPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_PreviousPivotPosition");
			TMP_Text.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "<autoSizeTextContainer>k__BackingField");
			TMP_Text.NativeFieldInfoPtr_m_autoSizeTextContainer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_autoSizeTextContainer");
			TMP_Text.NativeFieldInfoPtr_m_mesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_mesh");
			TMP_Text.NativeFieldInfoPtr_m_isVolumetricText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_isVolumetricText");
			TMP_Text.NativeFieldInfoPtr_OnFontAssetRequest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "OnFontAssetRequest");
			TMP_Text.NativeFieldInfoPtr_OnSpriteAssetRequest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "OnSpriteAssetRequest");
			TMP_Text.NativeFieldInfoPtr_OnPreRenderText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "OnPreRenderText");
			TMP_Text.NativeFieldInfoPtr_m_spriteAnimator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_spriteAnimator");
			TMP_Text.NativeFieldInfoPtr_m_flexibleHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_flexibleHeight");
			TMP_Text.NativeFieldInfoPtr_m_flexibleWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_flexibleWidth");
			TMP_Text.NativeFieldInfoPtr_m_minWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_minWidth");
			TMP_Text.NativeFieldInfoPtr_m_minHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_minHeight");
			TMP_Text.NativeFieldInfoPtr_m_maxWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_maxWidth");
			TMP_Text.NativeFieldInfoPtr_m_maxHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_maxHeight");
			TMP_Text.NativeFieldInfoPtr_m_LayoutElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_LayoutElement");
			TMP_Text.NativeFieldInfoPtr_m_preferredWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_preferredWidth");
			TMP_Text.NativeFieldInfoPtr_m_renderedWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_renderedWidth");
			TMP_Text.NativeFieldInfoPtr_m_isPreferredWidthDirty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_isPreferredWidthDirty");
			TMP_Text.NativeFieldInfoPtr_m_preferredHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_preferredHeight");
			TMP_Text.NativeFieldInfoPtr_m_renderedHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_renderedHeight");
			TMP_Text.NativeFieldInfoPtr_m_isPreferredHeightDirty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_isPreferredHeightDirty");
			TMP_Text.NativeFieldInfoPtr_m_isCalculatingPreferredValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_isCalculatingPreferredValues");
			TMP_Text.NativeFieldInfoPtr_m_layoutPriority = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_layoutPriority");
			TMP_Text.NativeFieldInfoPtr_m_isLayoutDirty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_isLayoutDirty");
			TMP_Text.NativeFieldInfoPtr_m_isAwake = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_isAwake");
			TMP_Text.NativeFieldInfoPtr_m_isWaitingOnResourceLoad = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_isWaitingOnResourceLoad");
			TMP_Text.NativeFieldInfoPtr_m_inputSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_inputSource");
			TMP_Text.NativeFieldInfoPtr_m_fontScaleMultiplier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_fontScaleMultiplier");
			TMP_Text.NativeFieldInfoPtr_m_htmlTag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_htmlTag");
			TMP_Text.NativeFieldInfoPtr_m_xmlAttribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_xmlAttribute");
			TMP_Text.NativeFieldInfoPtr_m_attributeParameterValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_attributeParameterValues");
			TMP_Text.NativeFieldInfoPtr_tag_LineIndent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "tag_LineIndent");
			TMP_Text.NativeFieldInfoPtr_tag_Indent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "tag_Indent");
			TMP_Text.NativeFieldInfoPtr_m_indentStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_indentStack");
			TMP_Text.NativeFieldInfoPtr_tag_NoParsing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "tag_NoParsing");
			TMP_Text.NativeFieldInfoPtr_m_isParsingText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_isParsingText");
			TMP_Text.NativeFieldInfoPtr_m_FXMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_FXMatrix");
			TMP_Text.NativeFieldInfoPtr_m_isFXMatrixSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_isFXMatrixSet");
			TMP_Text.NativeFieldInfoPtr_m_TextProcessingArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_TextProcessingArray");
			TMP_Text.NativeFieldInfoPtr_m_InternalTextProcessingArraySize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_InternalTextProcessingArraySize");
			TMP_Text.NativeFieldInfoPtr_m_internalCharacterInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_internalCharacterInfo");
			TMP_Text.NativeFieldInfoPtr_m_totalCharacterCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_totalCharacterCount");
			TMP_Text.NativeFieldInfoPtr_m_SavedWordWrapState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_SavedWordWrapState");
			TMP_Text.NativeFieldInfoPtr_m_SavedLineState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_SavedLineState");
			TMP_Text.NativeFieldInfoPtr_m_SavedEllipsisState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_SavedEllipsisState");
			TMP_Text.NativeFieldInfoPtr_m_SavedLastValidState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_SavedLastValidState");
			TMP_Text.NativeFieldInfoPtr_m_SavedSoftLineBreakState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_SavedSoftLineBreakState");
			TMP_Text.NativeFieldInfoPtr_m_EllipsisInsertionCandidateStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_EllipsisInsertionCandidateStack");
			TMP_Text.NativeFieldInfoPtr_m_characterCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_characterCount");
			TMP_Text.NativeFieldInfoPtr_m_firstCharacterOfLine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_firstCharacterOfLine");
			TMP_Text.NativeFieldInfoPtr_m_firstVisibleCharacterOfLine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_firstVisibleCharacterOfLine");
			TMP_Text.NativeFieldInfoPtr_m_lastCharacterOfLine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_lastCharacterOfLine");
			TMP_Text.NativeFieldInfoPtr_m_lastVisibleCharacterOfLine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_lastVisibleCharacterOfLine");
			TMP_Text.NativeFieldInfoPtr_m_lineNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_lineNumber");
			TMP_Text.NativeFieldInfoPtr_m_lineVisibleCharacterCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_lineVisibleCharacterCount");
			TMP_Text.NativeFieldInfoPtr_m_pageNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_pageNumber");
			TMP_Text.NativeFieldInfoPtr_m_PageAscender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_PageAscender");
			TMP_Text.NativeFieldInfoPtr_m_maxTextAscender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_maxTextAscender");
			TMP_Text.NativeFieldInfoPtr_m_maxCapHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_maxCapHeight");
			TMP_Text.NativeFieldInfoPtr_m_ElementAscender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_ElementAscender");
			TMP_Text.NativeFieldInfoPtr_m_ElementDescender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_ElementDescender");
			TMP_Text.NativeFieldInfoPtr_m_maxLineAscender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_maxLineAscender");
			TMP_Text.NativeFieldInfoPtr_m_maxLineDescender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_maxLineDescender");
			TMP_Text.NativeFieldInfoPtr_m_startOfLineAscender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_startOfLineAscender");
			TMP_Text.NativeFieldInfoPtr_m_startOfLineDescender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_startOfLineDescender");
			TMP_Text.NativeFieldInfoPtr_m_lineOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_lineOffset");
			TMP_Text.NativeFieldInfoPtr_m_meshExtents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_meshExtents");
			TMP_Text.NativeFieldInfoPtr_m_htmlColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_htmlColor");
			TMP_Text.NativeFieldInfoPtr_m_colorStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_colorStack");
			TMP_Text.NativeFieldInfoPtr_m_underlineColorStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_underlineColorStack");
			TMP_Text.NativeFieldInfoPtr_m_strikethroughColorStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_strikethroughColorStack");
			TMP_Text.NativeFieldInfoPtr_m_HighlightStateStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_HighlightStateStack");
			TMP_Text.NativeFieldInfoPtr_m_colorGradientPreset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_colorGradientPreset");
			TMP_Text.NativeFieldInfoPtr_m_colorGradientStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_colorGradientStack");
			TMP_Text.NativeFieldInfoPtr_m_colorGradientPresetIsTinted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_colorGradientPresetIsTinted");
			TMP_Text.NativeFieldInfoPtr_m_tabSpacing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_tabSpacing");
			TMP_Text.NativeFieldInfoPtr_m_spacing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_spacing");
			TMP_Text.NativeFieldInfoPtr_m_TextStyleStacks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_TextStyleStacks");
			TMP_Text.NativeFieldInfoPtr_m_TextStyleStackDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_TextStyleStackDepth");
			TMP_Text.NativeFieldInfoPtr_m_ItalicAngleStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_ItalicAngleStack");
			TMP_Text.NativeFieldInfoPtr_m_ItalicAngle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_ItalicAngle");
			TMP_Text.NativeFieldInfoPtr_m_actionStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_actionStack");
			TMP_Text.NativeFieldInfoPtr_m_padding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_padding");
			TMP_Text.NativeFieldInfoPtr_m_baselineOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_baselineOffset");
			TMP_Text.NativeFieldInfoPtr_m_baselineOffsetStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_baselineOffsetStack");
			TMP_Text.NativeFieldInfoPtr_m_xAdvance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_xAdvance");
			TMP_Text.NativeFieldInfoPtr_m_textElementType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_textElementType");
			TMP_Text.NativeFieldInfoPtr_m_cached_TextElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_cached_TextElement");
			TMP_Text.NativeFieldInfoPtr_m_Ellipsis = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_Ellipsis");
			TMP_Text.NativeFieldInfoPtr_m_Underline = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_Underline");
			TMP_Text.NativeFieldInfoPtr_m_defaultSpriteAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_defaultSpriteAsset");
			TMP_Text.NativeFieldInfoPtr_m_currentSpriteAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_currentSpriteAsset");
			TMP_Text.NativeFieldInfoPtr_m_spriteCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_spriteCount");
			TMP_Text.NativeFieldInfoPtr_m_spriteIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_spriteIndex");
			TMP_Text.NativeFieldInfoPtr_m_spriteAnimationID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_spriteAnimationID");
			TMP_Text.NativeFieldInfoPtr_k_ParseTextMarker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "k_ParseTextMarker");
			TMP_Text.NativeFieldInfoPtr_k_InsertNewLineMarker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "k_InsertNewLineMarker");
			TMP_Text.NativeFieldInfoPtr_m_ignoreActiveState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_ignoreActiveState");
			TMP_Text.NativeFieldInfoPtr_m_TextBackingArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "m_TextBackingArray");
			TMP_Text.NativeFieldInfoPtr_k_Power = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "k_Power");
			TMP_Text.NativeFieldInfoPtr_k_LargePositiveVector2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "k_LargePositiveVector2");
			TMP_Text.NativeFieldInfoPtr_k_LargeNegativeVector2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "k_LargeNegativeVector2");
			TMP_Text.NativeFieldInfoPtr_k_LargePositiveFloat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "k_LargePositiveFloat");
			TMP_Text.NativeFieldInfoPtr_k_LargeNegativeFloat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "k_LargeNegativeFloat");
			TMP_Text.NativeFieldInfoPtr_k_LargePositiveInt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "k_LargePositiveInt");
			TMP_Text.NativeFieldInfoPtr_k_LargeNegativeInt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "k_LargeNegativeInt");
			TMP_Text.NativeMethodInfoPtr_get_text_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664483);
			TMP_Text.NativeMethodInfoPtr_set_text_Public_Virtual_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664484);
			TMP_Text.NativeMethodInfoPtr_get_textPreprocessor_Public_get_ITextPreprocessor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664485);
			TMP_Text.NativeMethodInfoPtr_set_textPreprocessor_Public_set_Void_ITextPreprocessor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664486);
			TMP_Text.NativeMethodInfoPtr_get_isRightToLeftText_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664487);
			TMP_Text.NativeMethodInfoPtr_set_isRightToLeftText_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664488);
			TMP_Text.NativeMethodInfoPtr_get_font_Public_get_TMP_FontAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664489);
			TMP_Text.NativeMethodInfoPtr_set_font_Public_set_Void_TMP_FontAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664490);
			TMP_Text.NativeMethodInfoPtr_get_fontSharedMaterial_Public_Virtual_New_get_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664491);
			TMP_Text.NativeMethodInfoPtr_set_fontSharedMaterial_Public_Virtual_New_set_Void_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664492);
			TMP_Text.NativeMethodInfoPtr_get_fontSharedMaterials_Public_Virtual_New_get_Il2CppReferenceArray_1_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664493);
			TMP_Text.NativeMethodInfoPtr_set_fontSharedMaterials_Public_Virtual_New_set_Void_Il2CppReferenceArray_1_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664494);
			TMP_Text.NativeMethodInfoPtr_get_fontMaterial_Public_get_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664495);
			TMP_Text.NativeMethodInfoPtr_set_fontMaterial_Public_set_Void_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664496);
			TMP_Text.NativeMethodInfoPtr_get_fontMaterials_Public_Virtual_New_get_Il2CppReferenceArray_1_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664497);
			TMP_Text.NativeMethodInfoPtr_set_fontMaterials_Public_Virtual_New_set_Void_Il2CppReferenceArray_1_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664498);
			TMP_Text.NativeMethodInfoPtr_get_color_Public_Virtual_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664499);
			TMP_Text.NativeMethodInfoPtr_set_color_Public_Virtual_set_Void_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664500);
			TMP_Text.NativeMethodInfoPtr_get_alpha_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664501);
			TMP_Text.NativeMethodInfoPtr_set_alpha_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664502);
			TMP_Text.NativeMethodInfoPtr_get_enableVertexGradient_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664503);
			TMP_Text.NativeMethodInfoPtr_set_enableVertexGradient_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664504);
			TMP_Text.NativeMethodInfoPtr_get_colorGradient_Public_get_VertexGradient_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664505);
			TMP_Text.NativeMethodInfoPtr_set_colorGradient_Public_set_Void_VertexGradient_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664506);
			TMP_Text.NativeMethodInfoPtr_get_colorGradientPreset_Public_get_TMP_ColorGradient_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664507);
			TMP_Text.NativeMethodInfoPtr_set_colorGradientPreset_Public_set_Void_TMP_ColorGradient_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664508);
			TMP_Text.NativeMethodInfoPtr_get_spriteAsset_Public_get_TMP_SpriteAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664509);
			TMP_Text.NativeMethodInfoPtr_set_spriteAsset_Public_set_Void_TMP_SpriteAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664510);
			TMP_Text.NativeMethodInfoPtr_get_tintAllSprites_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664511);
			TMP_Text.NativeMethodInfoPtr_set_tintAllSprites_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664512);
			TMP_Text.NativeMethodInfoPtr_get_styleSheet_Public_get_TMP_StyleSheet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664513);
			TMP_Text.NativeMethodInfoPtr_set_styleSheet_Public_set_Void_TMP_StyleSheet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664514);
			TMP_Text.NativeMethodInfoPtr_get_textStyle_Public_get_TMP_Style_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664515);
			TMP_Text.NativeMethodInfoPtr_set_textStyle_Public_set_Void_TMP_Style_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664516);
			TMP_Text.NativeMethodInfoPtr_get_overrideColorTags_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664517);
			TMP_Text.NativeMethodInfoPtr_set_overrideColorTags_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664518);
			TMP_Text.NativeMethodInfoPtr_get_faceColor_Public_get_Color32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664519);
			TMP_Text.NativeMethodInfoPtr_set_faceColor_Public_set_Void_Color32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664520);
			TMP_Text.NativeMethodInfoPtr_get_outlineColor_Public_get_Color32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664521);
			TMP_Text.NativeMethodInfoPtr_set_outlineColor_Public_set_Void_Color32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664522);
			TMP_Text.NativeMethodInfoPtr_get_outlineWidth_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664523);
			TMP_Text.NativeMethodInfoPtr_set_outlineWidth_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664524);
			TMP_Text.NativeMethodInfoPtr_get_fontSize_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664525);
			TMP_Text.NativeMethodInfoPtr_set_fontSize_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664526);
			TMP_Text.NativeMethodInfoPtr_get_fontWeight_Public_get_FontWeight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664527);
			TMP_Text.NativeMethodInfoPtr_set_fontWeight_Public_set_Void_FontWeight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664528);
			TMP_Text.NativeMethodInfoPtr_get_pixelsPerUnit_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664529);
			TMP_Text.NativeMethodInfoPtr_get_enableAutoSizing_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664530);
			TMP_Text.NativeMethodInfoPtr_set_enableAutoSizing_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664531);
			TMP_Text.NativeMethodInfoPtr_get_fontSizeMin_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664532);
			TMP_Text.NativeMethodInfoPtr_set_fontSizeMin_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664533);
			TMP_Text.NativeMethodInfoPtr_get_fontSizeMax_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664534);
			TMP_Text.NativeMethodInfoPtr_set_fontSizeMax_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664535);
			TMP_Text.NativeMethodInfoPtr_get_fontStyle_Public_get_FontStyles_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664536);
			TMP_Text.NativeMethodInfoPtr_set_fontStyle_Public_set_Void_FontStyles_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664537);
			TMP_Text.NativeMethodInfoPtr_get_isUsingBold_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664538);
			TMP_Text.NativeMethodInfoPtr_get_horizontalAlignment_Public_get_HorizontalAlignmentOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664539);
			TMP_Text.NativeMethodInfoPtr_set_horizontalAlignment_Public_set_Void_HorizontalAlignmentOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664540);
			TMP_Text.NativeMethodInfoPtr_get_verticalAlignment_Public_get_VerticalAlignmentOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664541);
			TMP_Text.NativeMethodInfoPtr_set_verticalAlignment_Public_set_Void_VerticalAlignmentOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664542);
			TMP_Text.NativeMethodInfoPtr_get_alignment_Public_get_TextAlignmentOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664543);
			TMP_Text.NativeMethodInfoPtr_set_alignment_Public_set_Void_TextAlignmentOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664544);
			TMP_Text.NativeMethodInfoPtr_get_characterSpacing_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664545);
			TMP_Text.NativeMethodInfoPtr_set_characterSpacing_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664546);
			TMP_Text.NativeMethodInfoPtr_get_wordSpacing_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664547);
			TMP_Text.NativeMethodInfoPtr_set_wordSpacing_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664548);
			TMP_Text.NativeMethodInfoPtr_get_lineSpacing_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664549);
			TMP_Text.NativeMethodInfoPtr_set_lineSpacing_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664550);
			TMP_Text.NativeMethodInfoPtr_get_lineSpacingAdjustment_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664551);
			TMP_Text.NativeMethodInfoPtr_set_lineSpacingAdjustment_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664552);
			TMP_Text.NativeMethodInfoPtr_get_paragraphSpacing_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664553);
			TMP_Text.NativeMethodInfoPtr_set_paragraphSpacing_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664554);
			TMP_Text.NativeMethodInfoPtr_get_characterWidthAdjustment_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664555);
			TMP_Text.NativeMethodInfoPtr_set_characterWidthAdjustment_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664556);
			TMP_Text.NativeMethodInfoPtr_get_enableWordWrapping_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664557);
			TMP_Text.NativeMethodInfoPtr_set_enableWordWrapping_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664558);
			TMP_Text.NativeMethodInfoPtr_get_wordWrappingRatios_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664559);
			TMP_Text.NativeMethodInfoPtr_set_wordWrappingRatios_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664560);
			TMP_Text.NativeMethodInfoPtr_get_overflowMode_Public_get_TextOverflowModes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664561);
			TMP_Text.NativeMethodInfoPtr_set_overflowMode_Public_set_Void_TextOverflowModes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664562);
			TMP_Text.NativeMethodInfoPtr_get_isTextOverflowing_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664563);
			TMP_Text.NativeMethodInfoPtr_get_firstOverflowCharacterIndex_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664564);
			TMP_Text.NativeMethodInfoPtr_get_linkedTextComponent_Public_get_TMP_Text_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664565);
			TMP_Text.NativeMethodInfoPtr_set_linkedTextComponent_Public_set_Void_TMP_Text_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664566);
			TMP_Text.NativeMethodInfoPtr_get_isTextTruncated_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664567);
			TMP_Text.NativeMethodInfoPtr_get_enableKerning_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664568);
			TMP_Text.NativeMethodInfoPtr_set_enableKerning_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664569);
			TMP_Text.NativeMethodInfoPtr_get_extraPadding_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664570);
			TMP_Text.NativeMethodInfoPtr_set_extraPadding_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664571);
			TMP_Text.NativeMethodInfoPtr_get_richText_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664572);
			TMP_Text.NativeMethodInfoPtr_set_richText_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664573);
			TMP_Text.NativeMethodInfoPtr_get_parseCtrlCharacters_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664574);
			TMP_Text.NativeMethodInfoPtr_set_parseCtrlCharacters_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664575);
			TMP_Text.NativeMethodInfoPtr_get_isOverlay_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664576);
			TMP_Text.NativeMethodInfoPtr_set_isOverlay_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664577);
			TMP_Text.NativeMethodInfoPtr_get_isOrthographic_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664578);
			TMP_Text.NativeMethodInfoPtr_set_isOrthographic_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664579);
			TMP_Text.NativeMethodInfoPtr_get_enableCulling_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664580);
			TMP_Text.NativeMethodInfoPtr_set_enableCulling_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664581);
			TMP_Text.NativeMethodInfoPtr_get_ignoreVisibility_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664582);
			TMP_Text.NativeMethodInfoPtr_set_ignoreVisibility_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664583);
			TMP_Text.NativeMethodInfoPtr_get_horizontalMapping_Public_get_TextureMappingOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664584);
			TMP_Text.NativeMethodInfoPtr_set_horizontalMapping_Public_set_Void_TextureMappingOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664585);
			TMP_Text.NativeMethodInfoPtr_get_verticalMapping_Public_get_TextureMappingOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664586);
			TMP_Text.NativeMethodInfoPtr_set_verticalMapping_Public_set_Void_TextureMappingOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664587);
			TMP_Text.NativeMethodInfoPtr_get_mappingUvLineOffset_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664588);
			TMP_Text.NativeMethodInfoPtr_set_mappingUvLineOffset_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664589);
			TMP_Text.NativeMethodInfoPtr_get_renderMode_Public_get_TextRenderFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664590);
			TMP_Text.NativeMethodInfoPtr_set_renderMode_Public_set_Void_TextRenderFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664591);
			TMP_Text.NativeMethodInfoPtr_get_geometrySortingOrder_Public_get_VertexSortingOrder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664592);
			TMP_Text.NativeMethodInfoPtr_set_geometrySortingOrder_Public_set_Void_VertexSortingOrder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664593);
			TMP_Text.NativeMethodInfoPtr_get_isTextObjectScaleStatic_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664594);
			TMP_Text.NativeMethodInfoPtr_set_isTextObjectScaleStatic_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664595);
			TMP_Text.NativeMethodInfoPtr_get_vertexBufferAutoSizeReduction_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664596);
			TMP_Text.NativeMethodInfoPtr_set_vertexBufferAutoSizeReduction_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664597);
			TMP_Text.NativeMethodInfoPtr_get_firstVisibleCharacter_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664598);
			TMP_Text.NativeMethodInfoPtr_set_firstVisibleCharacter_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664599);
			TMP_Text.NativeMethodInfoPtr_get_maxVisibleCharacters_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664600);
			TMP_Text.NativeMethodInfoPtr_set_maxVisibleCharacters_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664601);
			TMP_Text.NativeMethodInfoPtr_get_maxVisibleWords_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664602);
			TMP_Text.NativeMethodInfoPtr_set_maxVisibleWords_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664603);
			TMP_Text.NativeMethodInfoPtr_get_maxVisibleLines_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664604);
			TMP_Text.NativeMethodInfoPtr_set_maxVisibleLines_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664605);
			TMP_Text.NativeMethodInfoPtr_get_useMaxVisibleDescender_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664606);
			TMP_Text.NativeMethodInfoPtr_set_useMaxVisibleDescender_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664607);
			TMP_Text.NativeMethodInfoPtr_get_pageToDisplay_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664608);
			TMP_Text.NativeMethodInfoPtr_set_pageToDisplay_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664609);
			TMP_Text.NativeMethodInfoPtr_get_margin_Public_Virtual_New_get_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664610);
			TMP_Text.NativeMethodInfoPtr_set_margin_Public_Virtual_New_set_Void_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664611);
			TMP_Text.NativeMethodInfoPtr_get_textInfo_Public_get_TMP_TextInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664612);
			TMP_Text.NativeMethodInfoPtr_get_havePropertiesChanged_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664613);
			TMP_Text.NativeMethodInfoPtr_set_havePropertiesChanged_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664614);
			TMP_Text.NativeMethodInfoPtr_get_isUsingLegacyAnimationComponent_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664615);
			TMP_Text.NativeMethodInfoPtr_set_isUsingLegacyAnimationComponent_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664616);
			TMP_Text.NativeMethodInfoPtr_get_transform_Public_get_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664617);
			TMP_Text.NativeMethodInfoPtr_get_rectTransform_Public_get_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664618);
			TMP_Text.NativeMethodInfoPtr_get_autoSizeTextContainer_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664619);
			TMP_Text.NativeMethodInfoPtr_set_autoSizeTextContainer_Public_Virtual_New_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664620);
			TMP_Text.NativeMethodInfoPtr_get_mesh_Public_Virtual_New_get_Mesh_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664621);
			TMP_Text.NativeMethodInfoPtr_get_isVolumetricText_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664622);
			TMP_Text.NativeMethodInfoPtr_set_isVolumetricText_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664623);
			TMP_Text.NativeMethodInfoPtr_get_bounds_Public_get_Bounds_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664624);
			TMP_Text.NativeMethodInfoPtr_get_textBounds_Public_get_Bounds_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664625);
			TMP_Text.NativeMethodInfoPtr_add_OnFontAssetRequest_Public_Static_add_Void_Func_3_Int32_String_TMP_FontAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664626);
			TMP_Text.NativeMethodInfoPtr_remove_OnFontAssetRequest_Public_Static_rem_Void_Func_3_Int32_String_TMP_FontAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664627);
			TMP_Text.NativeMethodInfoPtr_add_OnSpriteAssetRequest_Public_Static_add_Void_Func_3_Int32_String_TMP_SpriteAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664628);
			TMP_Text.NativeMethodInfoPtr_remove_OnSpriteAssetRequest_Public_Static_rem_Void_Func_3_Int32_String_TMP_SpriteAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664629);
			TMP_Text.NativeMethodInfoPtr_add_OnPreRenderText_Public_Virtual_New_add_Void_Action_1_TMP_TextInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664630);
			TMP_Text.NativeMethodInfoPtr_remove_OnPreRenderText_Public_Virtual_New_rem_Void_Action_1_TMP_TextInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664631);
			TMP_Text.NativeMethodInfoPtr_get_spriteAnimator_Protected_get_TMP_SpriteAnimator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664632);
			TMP_Text.NativeMethodInfoPtr_get_flexibleHeight_Public_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664633);
			TMP_Text.NativeMethodInfoPtr_get_flexibleWidth_Public_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664634);
			TMP_Text.NativeMethodInfoPtr_get_minWidth_Public_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664635);
			TMP_Text.NativeMethodInfoPtr_get_minHeight_Public_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664636);
			TMP_Text.NativeMethodInfoPtr_get_maxWidth_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664637);
			TMP_Text.NativeMethodInfoPtr_get_maxHeight_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664638);
			TMP_Text.NativeMethodInfoPtr_get_layoutElement_Protected_get_LayoutElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664639);
			TMP_Text.NativeMethodInfoPtr_get_preferredWidth_Public_Virtual_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664640);
			TMP_Text.NativeMethodInfoPtr_get_preferredHeight_Public_Virtual_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664641);
			TMP_Text.NativeMethodInfoPtr_get_renderedWidth_Public_Virtual_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664642);
			TMP_Text.NativeMethodInfoPtr_get_renderedHeight_Public_Virtual_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664643);
			TMP_Text.NativeMethodInfoPtr_get_layoutPriority_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664644);
			TMP_Text.NativeMethodInfoPtr_LoadFontAsset_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664645);
			TMP_Text.NativeMethodInfoPtr_SetSharedMaterial_Protected_Virtual_New_Void_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664646);
			TMP_Text.NativeMethodInfoPtr_GetMaterial_Protected_Virtual_New_Material_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664647);
			TMP_Text.NativeMethodInfoPtr_SetFontBaseMaterial_Protected_Virtual_New_Void_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664648);
			TMP_Text.NativeMethodInfoPtr_GetSharedMaterials_Protected_Virtual_New_Il2CppReferenceArray_1_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664649);
			TMP_Text.NativeMethodInfoPtr_SetSharedMaterials_Protected_Virtual_New_Void_Il2CppReferenceArray_1_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664650);
			TMP_Text.NativeMethodInfoPtr_GetMaterials_Protected_Virtual_New_Il2CppReferenceArray_1_Material_Il2CppReferenceArray_1_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664651);
			TMP_Text.NativeMethodInfoPtr_CreateMaterialInstance_Protected_Virtual_New_Material_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664652);
			TMP_Text.NativeMethodInfoPtr_SetVertexColorGradient_Protected_Void_TMP_ColorGradient_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664653);
			TMP_Text.NativeMethodInfoPtr_SetTextSortingOrder_Protected_Void_VertexSortingOrder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664654);
			TMP_Text.NativeMethodInfoPtr_SetTextSortingOrder_Protected_Void_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664655);
			TMP_Text.NativeMethodInfoPtr_SetFaceColor_Protected_Virtual_New_Void_Color32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664656);
			TMP_Text.NativeMethodInfoPtr_SetOutlineColor_Protected_Virtual_New_Void_Color32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664657);
			TMP_Text.NativeMethodInfoPtr_SetOutlineThickness_Protected_Virtual_New_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664658);
			TMP_Text.NativeMethodInfoPtr_SetShaderDepth_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664659);
			TMP_Text.NativeMethodInfoPtr_SetCulling_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664660);
			TMP_Text.NativeMethodInfoPtr_UpdateCulling_Internal_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664661);
			TMP_Text.NativeMethodInfoPtr_GetPaddingForMaterial_Protected_Virtual_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664662);
			TMP_Text.NativeMethodInfoPtr_GetPaddingForMaterial_Protected_Virtual_New_Single_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664663);
			TMP_Text.NativeMethodInfoPtr_GetTextContainerLocalCorners_Protected_Virtual_New_Il2CppStructArray_1_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664664);
			TMP_Text.NativeMethodInfoPtr_ForceMeshUpdate_Public_Virtual_New_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664665);
			TMP_Text.NativeMethodInfoPtr_UpdateGeometry_Public_Virtual_New_Void_Mesh_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664666);
			TMP_Text.NativeMethodInfoPtr_UpdateVertexData_Public_Virtual_New_Void_TMP_VertexDataUpdateFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664667);
			TMP_Text.NativeMethodInfoPtr_UpdateVertexData_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664668);
			TMP_Text.NativeMethodInfoPtr_SetVertices_Public_Virtual_New_Void_Il2CppStructArray_1_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664669);
			TMP_Text.NativeMethodInfoPtr_UpdateMeshPadding_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664670);
			TMP_Text.NativeMethodInfoPtr_CrossFadeColor_Public_Virtual_Void_Color_Single_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664671);
			TMP_Text.NativeMethodInfoPtr_CrossFadeAlpha_Public_Virtual_Void_Single_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664672);
			TMP_Text.NativeMethodInfoPtr_InternalCrossFadeColor_Protected_Virtual_New_Void_Color_Single_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664673);
			TMP_Text.NativeMethodInfoPtr_InternalCrossFadeAlpha_Protected_Virtual_New_Void_Single_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664674);
			TMP_Text.NativeMethodInfoPtr_ParseInputText_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664675);
			TMP_Text.NativeMethodInfoPtr_PopulateTextBackingArray_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664676);
			TMP_Text.NativeMethodInfoPtr_PopulateTextBackingArray_Private_Void_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664677);
			TMP_Text.NativeMethodInfoPtr_PopulateTextBackingArray_Private_Void_StringBuilder_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664678);
			TMP_Text.NativeMethodInfoPtr_PopulateTextBackingArray_Private_Void_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664679);
			TMP_Text.NativeMethodInfoPtr_PopulateTextProcessingArray_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664680);
			TMP_Text.NativeMethodInfoPtr_SetTextInternal_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664681);
			TMP_Text.NativeMethodInfoPtr_SetText_Public_Void_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664682);
			TMP_Text.NativeMethodInfoPtr_SetText_Public_Void_String_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664683);
			TMP_Text.NativeMethodInfoPtr_SetText_Public_Void_String_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664684);
			TMP_Text.NativeMethodInfoPtr_SetText_Public_Void_String_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664685);
			TMP_Text.NativeMethodInfoPtr_SetText_Public_Void_String_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664686);
			TMP_Text.NativeMethodInfoPtr_SetText_Public_Void_String_Single_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664687);
			TMP_Text.NativeMethodInfoPtr_SetText_Public_Void_String_Single_Single_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664688);
			TMP_Text.NativeMethodInfoPtr_SetText_Public_Void_String_Single_Single_Single_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664689);
			TMP_Text.NativeMethodInfoPtr_SetText_Public_Void_String_Single_Single_Single_Single_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664690);
			TMP_Text.NativeMethodInfoPtr_SetText_Public_Void_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664691);
			TMP_Text.NativeMethodInfoPtr_SetText_Private_Void_StringBuilder_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664692);
			TMP_Text.NativeMethodInfoPtr_SetText_Public_Void_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664693);
			TMP_Text.NativeMethodInfoPtr_SetText_Public_Void_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664694);
			TMP_Text.NativeMethodInfoPtr_SetCharArray_Public_Void_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664695);
			TMP_Text.NativeMethodInfoPtr_SetCharArray_Public_Void_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664696);
			TMP_Text.NativeMethodInfoPtr_GetStyle_Private_TMP_Style_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664697);
			TMP_Text.NativeMethodInfoPtr_ReplaceOpeningStyleTag_Private_Boolean_byref_TextBackingContainer_Int32_byref_Int32_byref_Il2CppStructArray_1_UnicodeChar_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664698);
			TMP_Text.NativeMethodInfoPtr_ReplaceOpeningStyleTag_Private_Boolean_byref_Il2CppStructArray_1_Int32_Int32_byref_Int32_byref_Il2CppStructArray_1_UnicodeChar_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664699);
			TMP_Text.NativeMethodInfoPtr_ReplaceClosingStyleTag_Private_Void_byref_TextBackingContainer_Int32_byref_Il2CppStructArray_1_UnicodeChar_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664700);
			TMP_Text.NativeMethodInfoPtr_ReplaceClosingStyleTag_Private_Void_byref_Il2CppStructArray_1_Int32_Int32_byref_Il2CppStructArray_1_UnicodeChar_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664701);
			TMP_Text.NativeMethodInfoPtr_InsertOpeningStyleTag_Private_Boolean_TMP_Style_Int32_byref_Il2CppStructArray_1_UnicodeChar_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664702);
			TMP_Text.NativeMethodInfoPtr_InsertClosingStyleTag_Private_Void_byref_Il2CppStructArray_1_UnicodeChar_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664703);
			TMP_Text.NativeMethodInfoPtr_GetMarkupTagHashCode_Private_Int32_Il2CppStructArray_1_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664704);
			TMP_Text.NativeMethodInfoPtr_GetMarkupTagHashCode_Private_Int32_TextBackingContainer_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664705);
			TMP_Text.NativeMethodInfoPtr_GetStyleHashCode_Private_Int32_byref_Il2CppStructArray_1_Int32_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664706);
			TMP_Text.NativeMethodInfoPtr_GetStyleHashCode_Private_Int32_byref_TextBackingContainer_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664707);
			TMP_Text.NativeMethodInfoPtr_ResizeInternalArray_Private_Void_byref_Il2CppArrayBase_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664708);
			TMP_Text.NativeMethodInfoPtr_ResizeInternalArray_Private_Void_byref_Il2CppArrayBase_1_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664709);
			TMP_Text.NativeMethodInfoPtr_AddFloatToInternalTextBackingArray_Private_Void_Single_Int32_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664710);
			TMP_Text.NativeMethodInfoPtr_AddIntegerToInternalTextBackingArray_Private_Void_Double_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664711);
			TMP_Text.NativeMethodInfoPtr_InternalTextBackingArrayToString_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664712);
			TMP_Text.NativeMethodInfoPtr_SetArraySizes_Internal_Virtual_New_Int32_Il2CppStructArray_1_UnicodeChar_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664713);
			TMP_Text.NativeMethodInfoPtr_GetPreferredValues_Public_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664714);
			TMP_Text.NativeMethodInfoPtr_GetPreferredValues_Public_Vector2_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664715);
			TMP_Text.NativeMethodInfoPtr_GetPreferredValues_Public_Vector2_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664716);
			TMP_Text.NativeMethodInfoPtr_GetPreferredValues_Public_Vector2_String_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664717);
			TMP_Text.NativeMethodInfoPtr_GetPreferredWidth_Protected_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664718);
			TMP_Text.NativeMethodInfoPtr_GetPreferredWidth_Private_Single_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664719);
			TMP_Text.NativeMethodInfoPtr_GetPreferredHeight_Protected_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664720);
			TMP_Text.NativeMethodInfoPtr_GetPreferredHeight_Private_Single_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664721);
			TMP_Text.NativeMethodInfoPtr_GetRenderedValues_Public_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664722);
			TMP_Text.NativeMethodInfoPtr_GetRenderedValues_Public_Vector2_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664723);
			TMP_Text.NativeMethodInfoPtr_GetRenderedWidth_Private_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664724);
			TMP_Text.NativeMethodInfoPtr_GetRenderedWidth_Protected_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664725);
			TMP_Text.NativeMethodInfoPtr_GetRenderedHeight_Private_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664726);
			TMP_Text.NativeMethodInfoPtr_GetRenderedHeight_Protected_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664727);
			TMP_Text.NativeMethodInfoPtr_CalculatePreferredValues_Protected_Virtual_New_Vector2_byref_Single_Vector2_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664728);
			TMP_Text.NativeMethodInfoPtr_GetCompoundBounds_Protected_Virtual_New_Bounds_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664729);
			TMP_Text.NativeMethodInfoPtr_GetCanvasSpaceClippingRect_Internal_Virtual_New_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664730);
			TMP_Text.NativeMethodInfoPtr_GetTextBounds_Protected_Bounds_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664731);
			TMP_Text.NativeMethodInfoPtr_GetTextBounds_Protected_Bounds_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664732);
			TMP_Text.NativeMethodInfoPtr_AdjustLineOffset_Protected_Void_Int32_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664733);
			TMP_Text.NativeMethodInfoPtr_ResizeLineExtents_Protected_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664734);
			TMP_Text.NativeMethodInfoPtr_GetTextInfo_Public_Virtual_New_TMP_TextInfo_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664735);
			TMP_Text.NativeMethodInfoPtr_ComputeMarginSize_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664736);
			TMP_Text.NativeMethodInfoPtr_InsertNewLine_Protected_Void_Int32_Single_Single_Single_Single_Single_Single_Single_Single_byref_Boolean_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664737);
			TMP_Text.NativeMethodInfoPtr_SaveWordWrappingState_Protected_Void_byref_WordWrapState_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664738);
			TMP_Text.NativeMethodInfoPtr_RestoreWordWrappingState_Protected_Int32_byref_WordWrapState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664739);
			TMP_Text.NativeMethodInfoPtr_SaveGlyphVertexInfo_Protected_Virtual_New_Void_Single_Single_Color32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664740);
			TMP_Text.NativeMethodInfoPtr_SaveSpriteVertexInfo_Protected_Virtual_New_Void_Color32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664741);
			TMP_Text.NativeMethodInfoPtr_FillCharacterVertexBuffers_Protected_Virtual_New_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664742);
			TMP_Text.NativeMethodInfoPtr_FillCharacterVertexBuffers_Protected_Virtual_New_Void_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664743);
			TMP_Text.NativeMethodInfoPtr_FillSpriteVertexBuffers_Protected_Virtual_New_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664744);
			TMP_Text.NativeMethodInfoPtr_DrawUnderlineMesh_Protected_Virtual_New_Void_Vector3_Vector3_byref_Int32_Single_Single_Single_Single_Color32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664745);
			TMP_Text.NativeMethodInfoPtr_DrawTextHighlight_Protected_Virtual_New_Void_Vector3_Vector3_byref_Int32_Color32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664746);
			TMP_Text.NativeMethodInfoPtr_LoadDefaultSettings_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664747);
			TMP_Text.NativeMethodInfoPtr_GetSpecialCharacters_Protected_Void_TMP_FontAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664748);
			TMP_Text.NativeMethodInfoPtr_GetEllipsisSpecialCharacter_Protected_Void_TMP_FontAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664749);
			TMP_Text.NativeMethodInfoPtr_GetUnderlineSpecialCharacter_Protected_Void_TMP_FontAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664750);
			TMP_Text.NativeMethodInfoPtr_ReplaceTagWithCharacter_Protected_Void_Il2CppStructArray_1_Int32_Int32_Int32_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664751);
			TMP_Text.NativeMethodInfoPtr_GetFontAssetForWeight_Protected_TMP_FontAsset_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664752);
			TMP_Text.NativeMethodInfoPtr_GetTextElement_Internal_TMP_TextElement_UInt32_TMP_FontAsset_FontStyles_FontWeight_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664753);
			TMP_Text.NativeMethodInfoPtr_SetActiveSubMeshes_Protected_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664754);
			TMP_Text.NativeMethodInfoPtr_DestroySubMeshObjects_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664755);
			TMP_Text.NativeMethodInfoPtr_ClearMesh_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664756);
			TMP_Text.NativeMethodInfoPtr_ClearMesh_Public_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664757);
			TMP_Text.NativeMethodInfoPtr_GetParsedText_Public_Virtual_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664758);
			TMP_Text.NativeMethodInfoPtr_IsSelfOrLinkedAncestor_Internal_Boolean_TMP_Text_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664759);
			TMP_Text.NativeMethodInfoPtr_ReleaseLinkedTextComponent_Internal_Void_TMP_Text_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664760);
			TMP_Text.NativeMethodInfoPtr_PackUV_Protected_Vector2_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664761);
			TMP_Text.NativeMethodInfoPtr_PackUV_Protected_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664762);
			TMP_Text.NativeMethodInfoPtr_InternalUpdate_Internal_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664763);
			TMP_Text.NativeMethodInfoPtr_HexToInt_Protected_Int32_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664764);
			TMP_Text.NativeMethodInfoPtr_GetUTF16_Protected_Int32_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664765);
			TMP_Text.NativeMethodInfoPtr_GetUTF16_Protected_Int32_Il2CppStructArray_1_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664766);
			TMP_Text.NativeMethodInfoPtr_GetUTF16_Internal_Int32_Il2CppStructArray_1_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664767);
			TMP_Text.NativeMethodInfoPtr_GetUTF16_Protected_Int32_StringBuilder_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664768);
			TMP_Text.NativeMethodInfoPtr_GetUTF16_Private_Int32_TextBackingContainer_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664769);
			TMP_Text.NativeMethodInfoPtr_GetUTF32_Protected_Int32_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664770);
			TMP_Text.NativeMethodInfoPtr_GetUTF32_Protected_Int32_Il2CppStructArray_1_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664771);
			TMP_Text.NativeMethodInfoPtr_GetUTF32_Internal_Int32_Il2CppStructArray_1_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664772);
			TMP_Text.NativeMethodInfoPtr_GetUTF32_Protected_Int32_StringBuilder_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664773);
			TMP_Text.NativeMethodInfoPtr_GetUTF32_Private_Int32_TextBackingContainer_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664774);
			TMP_Text.NativeMethodInfoPtr_HexCharsToColor_Protected_Color32_Il2CppStructArray_1_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664775);
			TMP_Text.NativeMethodInfoPtr_HexCharsToColor_Protected_Color32_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664776);
			TMP_Text.NativeMethodInfoPtr_GetAttributeParameters_Private_Int32_Il2CppStructArray_1_Char_Int32_Int32_byref_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664777);
			TMP_Text.NativeMethodInfoPtr_ConvertToFloat_Protected_Single_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664778);
			TMP_Text.NativeMethodInfoPtr_ConvertToFloat_Protected_Single_Il2CppStructArray_1_Char_Int32_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664779);
			TMP_Text.NativeMethodInfoPtr_ValidateHtmlTag_Internal_Boolean_Il2CppStructArray_1_UnicodeChar_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664780);
			TMP_Text.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, 100664781);
		}

		// Token: 0x06000D14 RID: 3348 RVA: 0x0002C978 File Offset: 0x0002AB78
		public TMP_Text(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06000D15 RID: 3349 RVA: 0x0004043C File Offset: 0x0003E63C
		// (set) Token: 0x06000D16 RID: 3350 RVA: 0x00040465 File Offset: 0x0003E665
		public unsafe string m_text
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_text);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_text), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x06000D17 RID: 3351 RVA: 0x0004048C File Offset: 0x0003E68C
		// (set) Token: 0x06000D18 RID: 3352 RVA: 0x000404B4 File Offset: 0x0003E6B4
		public unsafe bool m_IsTextBackingStringDirty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_IsTextBackingStringDirty);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_IsTextBackingStringDirty)) = value;
			}
		}

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06000D19 RID: 3353 RVA: 0x000404D8 File Offset: 0x0003E6D8
		// (set) Token: 0x06000D1A RID: 3354 RVA: 0x0004050C File Offset: 0x0003E70C
		public unsafe ITextPreprocessor m_TextPreprocessor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_TextPreprocessor);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITextPreprocessor>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_TextPreprocessor), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06000D1B RID: 3355 RVA: 0x00040534 File Offset: 0x0003E734
		// (set) Token: 0x06000D1C RID: 3356 RVA: 0x0004055C File Offset: 0x0003E75C
		public unsafe bool m_isRightToLeft
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isRightToLeft);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isRightToLeft)) = value;
			}
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06000D1D RID: 3357 RVA: 0x00040580 File Offset: 0x0003E780
		// (set) Token: 0x06000D1E RID: 3358 RVA: 0x000405B4 File Offset: 0x0003E7B4
		public unsafe TMP_FontAsset m_fontAsset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_fontAsset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_FontAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_fontAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06000D1F RID: 3359 RVA: 0x000405DC File Offset: 0x0003E7DC
		// (set) Token: 0x06000D20 RID: 3360 RVA: 0x00040610 File Offset: 0x0003E810
		public unsafe TMP_FontAsset m_currentFontAsset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_currentFontAsset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_FontAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_currentFontAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06000D21 RID: 3361 RVA: 0x00040638 File Offset: 0x0003E838
		// (set) Token: 0x06000D22 RID: 3362 RVA: 0x00040660 File Offset: 0x0003E860
		public unsafe bool m_isSDFShader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isSDFShader);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isSDFShader)) = value;
			}
		}

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x06000D23 RID: 3363 RVA: 0x00040684 File Offset: 0x0003E884
		// (set) Token: 0x06000D24 RID: 3364 RVA: 0x000406B8 File Offset: 0x0003E8B8
		public unsafe Material m_sharedMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_sharedMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_sharedMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06000D25 RID: 3365 RVA: 0x000406E0 File Offset: 0x0003E8E0
		// (set) Token: 0x06000D26 RID: 3366 RVA: 0x00040714 File Offset: 0x0003E914
		public unsafe Material m_currentMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_currentMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_currentMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x06000D27 RID: 3367 RVA: 0x0004073C File Offset: 0x0003E93C
		// (set) Token: 0x06000D28 RID: 3368 RVA: 0x00040767 File Offset: 0x0003E967
		public unsafe static Il2CppReferenceArray<MaterialReference> m_materialReferences
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TMP_Text.NativeFieldInfoPtr_m_materialReferences, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<MaterialReference>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_Text.NativeFieldInfoPtr_m_materialReferences, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x06000D29 RID: 3369 RVA: 0x0004077C File Offset: 0x0003E97C
		// (set) Token: 0x06000D2A RID: 3370 RVA: 0x000407A7 File Offset: 0x0003E9A7
		public unsafe static Dictionary<int, int> m_materialReferenceIndexLookup
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TMP_Text.NativeFieldInfoPtr_m_materialReferenceIndexLookup, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_Text.NativeFieldInfoPtr_m_materialReferenceIndexLookup, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x06000D2B RID: 3371 RVA: 0x000407BC File Offset: 0x0003E9BC
		// (set) Token: 0x06000D2C RID: 3372 RVA: 0x000407FF File Offset: 0x0003E9FF
		public unsafe static TMP_TextProcessingStack<MaterialReference> m_materialReferenceStack
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TMP_TextProcessingStack<MaterialReference>>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(TMP_Text.NativeFieldInfoPtr_m_materialReferenceStack, intPtr);
				return new TMP_TextProcessingStack<MaterialReference>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_TextProcessingStack<MaterialReference>>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_Text.NativeFieldInfoPtr_m_materialReferenceStack, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x06000D2D RID: 3373 RVA: 0x0004081C File Offset: 0x0003EA1C
		// (set) Token: 0x06000D2E RID: 3374 RVA: 0x00040844 File Offset: 0x0003EA44
		public unsafe int m_currentMaterialIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_currentMaterialIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_currentMaterialIndex)) = value;
			}
		}

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x06000D2F RID: 3375 RVA: 0x00040868 File Offset: 0x0003EA68
		// (set) Token: 0x06000D30 RID: 3376 RVA: 0x0004089C File Offset: 0x0003EA9C
		public unsafe Il2CppReferenceArray<Material> m_fontSharedMaterials
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_fontSharedMaterials);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Material>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_fontSharedMaterials), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x06000D31 RID: 3377 RVA: 0x000408C4 File Offset: 0x0003EAC4
		// (set) Token: 0x06000D32 RID: 3378 RVA: 0x000408F8 File Offset: 0x0003EAF8
		public unsafe Material m_fontMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_fontMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_fontMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x06000D33 RID: 3379 RVA: 0x00040920 File Offset: 0x0003EB20
		// (set) Token: 0x06000D34 RID: 3380 RVA: 0x00040954 File Offset: 0x0003EB54
		public unsafe Il2CppReferenceArray<Material> m_fontMaterials
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_fontMaterials);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Material>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_fontMaterials), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x06000D35 RID: 3381 RVA: 0x0004097C File Offset: 0x0003EB7C
		// (set) Token: 0x06000D36 RID: 3382 RVA: 0x000409A4 File Offset: 0x0003EBA4
		public unsafe bool m_isMaterialDirty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isMaterialDirty);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isMaterialDirty)) = value;
			}
		}

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x06000D37 RID: 3383 RVA: 0x000409C8 File Offset: 0x0003EBC8
		// (set) Token: 0x06000D38 RID: 3384 RVA: 0x000409F0 File Offset: 0x0003EBF0
		public unsafe Color32 m_fontColor32
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_fontColor32);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_fontColor32)) = value;
			}
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x06000D39 RID: 3385 RVA: 0x00040A14 File Offset: 0x0003EC14
		// (set) Token: 0x06000D3A RID: 3386 RVA: 0x00040A3C File Offset: 0x0003EC3C
		public unsafe Color m_fontColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_fontColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_fontColor)) = value;
			}
		}

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x06000D3B RID: 3387 RVA: 0x00040A60 File Offset: 0x0003EC60
		// (set) Token: 0x06000D3C RID: 3388 RVA: 0x00040A7E File Offset: 0x0003EC7E
		public unsafe static Color32 s_colorWhite
		{
			get
			{
				Color32 color;
				IL2CPP.il2cpp_field_static_get_value(TMP_Text.NativeFieldInfoPtr_s_colorWhite, (void*)(&color));
				return color;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_Text.NativeFieldInfoPtr_s_colorWhite, (void*)(&value));
			}
		}

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x06000D3D RID: 3389 RVA: 0x00040A90 File Offset: 0x0003EC90
		// (set) Token: 0x06000D3E RID: 3390 RVA: 0x00040AB8 File Offset: 0x0003ECB8
		public unsafe Color32 m_underlineColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_underlineColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_underlineColor)) = value;
			}
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06000D3F RID: 3391 RVA: 0x00040ADC File Offset: 0x0003ECDC
		// (set) Token: 0x06000D40 RID: 3392 RVA: 0x00040B04 File Offset: 0x0003ED04
		public unsafe Color32 m_strikethroughColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_strikethroughColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_strikethroughColor)) = value;
			}
		}

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06000D41 RID: 3393 RVA: 0x00040B28 File Offset: 0x0003ED28
		// (set) Token: 0x06000D42 RID: 3394 RVA: 0x00040B50 File Offset: 0x0003ED50
		public unsafe bool m_enableVertexGradient
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_enableVertexGradient);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_enableVertexGradient)) = value;
			}
		}

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06000D43 RID: 3395 RVA: 0x00040B74 File Offset: 0x0003ED74
		// (set) Token: 0x06000D44 RID: 3396 RVA: 0x00040B9C File Offset: 0x0003ED9C
		public unsafe ColorMode m_colorMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_colorMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_colorMode)) = value;
			}
		}

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06000D45 RID: 3397 RVA: 0x00040BC0 File Offset: 0x0003EDC0
		// (set) Token: 0x06000D46 RID: 3398 RVA: 0x00040BE8 File Offset: 0x0003EDE8
		public unsafe VertexGradient m_fontColorGradient
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_fontColorGradient);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_fontColorGradient)) = value;
			}
		}

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x06000D47 RID: 3399 RVA: 0x00040C0C File Offset: 0x0003EE0C
		// (set) Token: 0x06000D48 RID: 3400 RVA: 0x00040C40 File Offset: 0x0003EE40
		public unsafe TMP_ColorGradient m_fontColorGradientPreset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_fontColorGradientPreset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_ColorGradient>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_fontColorGradientPreset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06000D49 RID: 3401 RVA: 0x00040C68 File Offset: 0x0003EE68
		// (set) Token: 0x06000D4A RID: 3402 RVA: 0x00040C9C File Offset: 0x0003EE9C
		public unsafe TMP_SpriteAsset m_spriteAsset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_spriteAsset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_SpriteAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_spriteAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x06000D4B RID: 3403 RVA: 0x00040CC4 File Offset: 0x0003EEC4
		// (set) Token: 0x06000D4C RID: 3404 RVA: 0x00040CEC File Offset: 0x0003EEEC
		public unsafe bool m_tintAllSprites
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_tintAllSprites);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_tintAllSprites)) = value;
			}
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x06000D4D RID: 3405 RVA: 0x00040D10 File Offset: 0x0003EF10
		// (set) Token: 0x06000D4E RID: 3406 RVA: 0x00040D38 File Offset: 0x0003EF38
		public unsafe bool m_tintSprite
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_tintSprite);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_tintSprite)) = value;
			}
		}

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x06000D4F RID: 3407 RVA: 0x00040D5C File Offset: 0x0003EF5C
		// (set) Token: 0x06000D50 RID: 3408 RVA: 0x00040D84 File Offset: 0x0003EF84
		public unsafe Color32 m_spriteColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_spriteColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_spriteColor)) = value;
			}
		}

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x06000D51 RID: 3409 RVA: 0x00040DA8 File Offset: 0x0003EFA8
		// (set) Token: 0x06000D52 RID: 3410 RVA: 0x00040DDC File Offset: 0x0003EFDC
		public unsafe TMP_StyleSheet m_StyleSheet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_StyleSheet);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_StyleSheet>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_StyleSheet), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x06000D53 RID: 3411 RVA: 0x00040E04 File Offset: 0x0003F004
		// (set) Token: 0x06000D54 RID: 3412 RVA: 0x00040E38 File Offset: 0x0003F038
		public unsafe TMP_Style m_TextStyle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_TextStyle);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_Style>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_TextStyle), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06000D55 RID: 3413 RVA: 0x00040E60 File Offset: 0x0003F060
		// (set) Token: 0x06000D56 RID: 3414 RVA: 0x00040E88 File Offset: 0x0003F088
		public unsafe int m_TextStyleHashCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_TextStyleHashCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_TextStyleHashCode)) = value;
			}
		}

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x06000D57 RID: 3415 RVA: 0x00040EAC File Offset: 0x0003F0AC
		// (set) Token: 0x06000D58 RID: 3416 RVA: 0x00040ED4 File Offset: 0x0003F0D4
		public unsafe bool m_overrideHtmlColors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_overrideHtmlColors);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_overrideHtmlColors)) = value;
			}
		}

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x06000D59 RID: 3417 RVA: 0x00040EF8 File Offset: 0x0003F0F8
		// (set) Token: 0x06000D5A RID: 3418 RVA: 0x00040F20 File Offset: 0x0003F120
		public unsafe Color32 m_faceColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_faceColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_faceColor)) = value;
			}
		}

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x06000D5B RID: 3419 RVA: 0x00040F44 File Offset: 0x0003F144
		// (set) Token: 0x06000D5C RID: 3420 RVA: 0x00040F6C File Offset: 0x0003F16C
		public unsafe Color32 m_outlineColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_outlineColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_outlineColor)) = value;
			}
		}

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x06000D5D RID: 3421 RVA: 0x00040F90 File Offset: 0x0003F190
		// (set) Token: 0x06000D5E RID: 3422 RVA: 0x00040FB8 File Offset: 0x0003F1B8
		public unsafe float m_outlineWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_outlineWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_outlineWidth)) = value;
			}
		}

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x06000D5F RID: 3423 RVA: 0x00040FDC File Offset: 0x0003F1DC
		// (set) Token: 0x06000D60 RID: 3424 RVA: 0x00041004 File Offset: 0x0003F204
		public unsafe float m_fontSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_fontSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_fontSize)) = value;
			}
		}

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x06000D61 RID: 3425 RVA: 0x00041028 File Offset: 0x0003F228
		// (set) Token: 0x06000D62 RID: 3426 RVA: 0x00041050 File Offset: 0x0003F250
		public unsafe float m_currentFontSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_currentFontSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_currentFontSize)) = value;
			}
		}

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x06000D63 RID: 3427 RVA: 0x00041074 File Offset: 0x0003F274
		// (set) Token: 0x06000D64 RID: 3428 RVA: 0x0004109C File Offset: 0x0003F29C
		public unsafe float m_fontSizeBase
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_fontSizeBase);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_fontSizeBase)) = value;
			}
		}

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x06000D65 RID: 3429 RVA: 0x000410C0 File Offset: 0x0003F2C0
		// (set) Token: 0x06000D66 RID: 3430 RVA: 0x000410F2 File Offset: 0x0003F2F2
		public TMP_TextProcessingStack<float> m_sizeStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_sizeStack);
				return new TMP_TextProcessingStack<float>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_TextProcessingStack<float>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_sizeStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TMP_TextProcessingStack<float>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x06000D67 RID: 3431 RVA: 0x00041128 File Offset: 0x0003F328
		// (set) Token: 0x06000D68 RID: 3432 RVA: 0x00041150 File Offset: 0x0003F350
		public unsafe FontWeight m_fontWeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_fontWeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_fontWeight)) = value;
			}
		}

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x06000D69 RID: 3433 RVA: 0x00041174 File Offset: 0x0003F374
		// (set) Token: 0x06000D6A RID: 3434 RVA: 0x0004119C File Offset: 0x0003F39C
		public unsafe FontWeight m_FontWeightInternal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_FontWeightInternal);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_FontWeightInternal)) = value;
			}
		}

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x06000D6B RID: 3435 RVA: 0x000411C0 File Offset: 0x0003F3C0
		// (set) Token: 0x06000D6C RID: 3436 RVA: 0x000411F2 File Offset: 0x0003F3F2
		public TMP_TextProcessingStack<FontWeight> m_FontWeightStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_FontWeightStack);
				return new TMP_TextProcessingStack<FontWeight>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_TextProcessingStack<FontWeight>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_FontWeightStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TMP_TextProcessingStack<FontWeight>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x06000D6D RID: 3437 RVA: 0x00041228 File Offset: 0x0003F428
		// (set) Token: 0x06000D6E RID: 3438 RVA: 0x00041250 File Offset: 0x0003F450
		public unsafe bool m_enableAutoSizing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_enableAutoSizing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_enableAutoSizing)) = value;
			}
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x06000D6F RID: 3439 RVA: 0x00041274 File Offset: 0x0003F474
		// (set) Token: 0x06000D70 RID: 3440 RVA: 0x0004129C File Offset: 0x0003F49C
		public unsafe float m_maxFontSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_maxFontSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_maxFontSize)) = value;
			}
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06000D71 RID: 3441 RVA: 0x000412C0 File Offset: 0x0003F4C0
		// (set) Token: 0x06000D72 RID: 3442 RVA: 0x000412E8 File Offset: 0x0003F4E8
		public unsafe float m_minFontSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_minFontSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_minFontSize)) = value;
			}
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x06000D73 RID: 3443 RVA: 0x0004130C File Offset: 0x0003F50C
		// (set) Token: 0x06000D74 RID: 3444 RVA: 0x00041334 File Offset: 0x0003F534
		public unsafe int m_AutoSizeIterationCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_AutoSizeIterationCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_AutoSizeIterationCount)) = value;
			}
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x06000D75 RID: 3445 RVA: 0x00041358 File Offset: 0x0003F558
		// (set) Token: 0x06000D76 RID: 3446 RVA: 0x00041380 File Offset: 0x0003F580
		public unsafe int m_AutoSizeMaxIterationCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_AutoSizeMaxIterationCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_AutoSizeMaxIterationCount)) = value;
			}
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x06000D77 RID: 3447 RVA: 0x000413A4 File Offset: 0x0003F5A4
		// (set) Token: 0x06000D78 RID: 3448 RVA: 0x000413CC File Offset: 0x0003F5CC
		public unsafe bool m_IsAutoSizePointSizeSet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_IsAutoSizePointSizeSet);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_IsAutoSizePointSizeSet)) = value;
			}
		}

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x06000D79 RID: 3449 RVA: 0x000413F0 File Offset: 0x0003F5F0
		// (set) Token: 0x06000D7A RID: 3450 RVA: 0x00041418 File Offset: 0x0003F618
		public unsafe float m_fontSizeMin
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_fontSizeMin);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_fontSizeMin)) = value;
			}
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x06000D7B RID: 3451 RVA: 0x0004143C File Offset: 0x0003F63C
		// (set) Token: 0x06000D7C RID: 3452 RVA: 0x00041464 File Offset: 0x0003F664
		public unsafe float m_fontSizeMax
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_fontSizeMax);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_fontSizeMax)) = value;
			}
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x06000D7D RID: 3453 RVA: 0x00041488 File Offset: 0x0003F688
		// (set) Token: 0x06000D7E RID: 3454 RVA: 0x000414B0 File Offset: 0x0003F6B0
		public unsafe FontStyles m_fontStyle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_fontStyle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_fontStyle)) = value;
			}
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x06000D7F RID: 3455 RVA: 0x000414D4 File Offset: 0x0003F6D4
		// (set) Token: 0x06000D80 RID: 3456 RVA: 0x000414FC File Offset: 0x0003F6FC
		public unsafe FontStyles m_FontStyleInternal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_FontStyleInternal);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_FontStyleInternal)) = value;
			}
		}

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x06000D81 RID: 3457 RVA: 0x00041520 File Offset: 0x0003F720
		// (set) Token: 0x06000D82 RID: 3458 RVA: 0x00041548 File Offset: 0x0003F748
		public unsafe TMP_FontStyleStack m_fontStyleStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_fontStyleStack);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_fontStyleStack)) = value;
			}
		}

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x06000D83 RID: 3459 RVA: 0x0004156C File Offset: 0x0003F76C
		// (set) Token: 0x06000D84 RID: 3460 RVA: 0x00041594 File Offset: 0x0003F794
		public unsafe bool m_isUsingBold
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isUsingBold);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isUsingBold)) = value;
			}
		}

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x06000D85 RID: 3461 RVA: 0x000415B8 File Offset: 0x0003F7B8
		// (set) Token: 0x06000D86 RID: 3462 RVA: 0x000415E0 File Offset: 0x0003F7E0
		public unsafe HorizontalAlignmentOptions m_HorizontalAlignment
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_HorizontalAlignment);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_HorizontalAlignment)) = value;
			}
		}

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06000D87 RID: 3463 RVA: 0x00041604 File Offset: 0x0003F804
		// (set) Token: 0x06000D88 RID: 3464 RVA: 0x0004162C File Offset: 0x0003F82C
		public unsafe VerticalAlignmentOptions m_VerticalAlignment
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_VerticalAlignment);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_VerticalAlignment)) = value;
			}
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06000D89 RID: 3465 RVA: 0x00041650 File Offset: 0x0003F850
		// (set) Token: 0x06000D8A RID: 3466 RVA: 0x00041678 File Offset: 0x0003F878
		public unsafe TextAlignmentOptions m_textAlignment
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_textAlignment);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_textAlignment)) = value;
			}
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06000D8B RID: 3467 RVA: 0x0004169C File Offset: 0x0003F89C
		// (set) Token: 0x06000D8C RID: 3468 RVA: 0x000416C4 File Offset: 0x0003F8C4
		public unsafe HorizontalAlignmentOptions m_lineJustification
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_lineJustification);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_lineJustification)) = value;
			}
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06000D8D RID: 3469 RVA: 0x000416E8 File Offset: 0x0003F8E8
		// (set) Token: 0x06000D8E RID: 3470 RVA: 0x0004171A File Offset: 0x0003F91A
		public TMP_TextProcessingStack<HorizontalAlignmentOptions> m_lineJustificationStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_lineJustificationStack);
				return new TMP_TextProcessingStack<HorizontalAlignmentOptions>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_TextProcessingStack<HorizontalAlignmentOptions>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_lineJustificationStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TMP_TextProcessingStack<HorizontalAlignmentOptions>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06000D8F RID: 3471 RVA: 0x00041750 File Offset: 0x0003F950
		// (set) Token: 0x06000D90 RID: 3472 RVA: 0x00041784 File Offset: 0x0003F984
		public unsafe Il2CppStructArray<Vector3> m_textContainerLocalCorners
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_textContainerLocalCorners);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_textContainerLocalCorners), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06000D91 RID: 3473 RVA: 0x000417AC File Offset: 0x0003F9AC
		// (set) Token: 0x06000D92 RID: 3474 RVA: 0x000417D4 File Offset: 0x0003F9D4
		public unsafe float m_characterSpacing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_characterSpacing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_characterSpacing)) = value;
			}
		}

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06000D93 RID: 3475 RVA: 0x000417F8 File Offset: 0x0003F9F8
		// (set) Token: 0x06000D94 RID: 3476 RVA: 0x00041820 File Offset: 0x0003FA20
		public unsafe float m_cSpacing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_cSpacing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_cSpacing)) = value;
			}
		}

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06000D95 RID: 3477 RVA: 0x00041844 File Offset: 0x0003FA44
		// (set) Token: 0x06000D96 RID: 3478 RVA: 0x0004186C File Offset: 0x0003FA6C
		public unsafe float m_monoSpacing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_monoSpacing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_monoSpacing)) = value;
			}
		}

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06000D97 RID: 3479 RVA: 0x00041890 File Offset: 0x0003FA90
		// (set) Token: 0x06000D98 RID: 3480 RVA: 0x000418B8 File Offset: 0x0003FAB8
		public unsafe float m_wordSpacing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_wordSpacing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_wordSpacing)) = value;
			}
		}

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x06000D99 RID: 3481 RVA: 0x000418DC File Offset: 0x0003FADC
		// (set) Token: 0x06000D9A RID: 3482 RVA: 0x00041904 File Offset: 0x0003FB04
		public unsafe float m_lineSpacing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_lineSpacing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_lineSpacing)) = value;
			}
		}

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x06000D9B RID: 3483 RVA: 0x00041928 File Offset: 0x0003FB28
		// (set) Token: 0x06000D9C RID: 3484 RVA: 0x00041950 File Offset: 0x0003FB50
		public unsafe float m_lineSpacingDelta
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_lineSpacingDelta);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_lineSpacingDelta)) = value;
			}
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x06000D9D RID: 3485 RVA: 0x00041974 File Offset: 0x0003FB74
		// (set) Token: 0x06000D9E RID: 3486 RVA: 0x0004199C File Offset: 0x0003FB9C
		public unsafe float m_lineHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_lineHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_lineHeight)) = value;
			}
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06000D9F RID: 3487 RVA: 0x000419C0 File Offset: 0x0003FBC0
		// (set) Token: 0x06000DA0 RID: 3488 RVA: 0x000419E8 File Offset: 0x0003FBE8
		public unsafe bool m_IsDrivenLineSpacing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_IsDrivenLineSpacing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_IsDrivenLineSpacing)) = value;
			}
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06000DA1 RID: 3489 RVA: 0x00041A0C File Offset: 0x0003FC0C
		// (set) Token: 0x06000DA2 RID: 3490 RVA: 0x00041A34 File Offset: 0x0003FC34
		public unsafe float m_lineSpacingMax
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_lineSpacingMax);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_lineSpacingMax)) = value;
			}
		}

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06000DA3 RID: 3491 RVA: 0x00041A58 File Offset: 0x0003FC58
		// (set) Token: 0x06000DA4 RID: 3492 RVA: 0x00041A80 File Offset: 0x0003FC80
		public unsafe float m_paragraphSpacing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_paragraphSpacing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_paragraphSpacing)) = value;
			}
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06000DA5 RID: 3493 RVA: 0x00041AA4 File Offset: 0x0003FCA4
		// (set) Token: 0x06000DA6 RID: 3494 RVA: 0x00041ACC File Offset: 0x0003FCCC
		public unsafe float m_charWidthMaxAdj
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_charWidthMaxAdj);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_charWidthMaxAdj)) = value;
			}
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06000DA7 RID: 3495 RVA: 0x00041AF0 File Offset: 0x0003FCF0
		// (set) Token: 0x06000DA8 RID: 3496 RVA: 0x00041B18 File Offset: 0x0003FD18
		public unsafe float m_charWidthAdjDelta
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_charWidthAdjDelta);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_charWidthAdjDelta)) = value;
			}
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06000DA9 RID: 3497 RVA: 0x00041B3C File Offset: 0x0003FD3C
		// (set) Token: 0x06000DAA RID: 3498 RVA: 0x00041B64 File Offset: 0x0003FD64
		public unsafe bool m_enableWordWrapping
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_enableWordWrapping);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_enableWordWrapping)) = value;
			}
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x06000DAB RID: 3499 RVA: 0x00041B88 File Offset: 0x0003FD88
		// (set) Token: 0x06000DAC RID: 3500 RVA: 0x00041BB0 File Offset: 0x0003FDB0
		public unsafe bool m_isCharacterWrappingEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isCharacterWrappingEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isCharacterWrappingEnabled)) = value;
			}
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06000DAD RID: 3501 RVA: 0x00041BD4 File Offset: 0x0003FDD4
		// (set) Token: 0x06000DAE RID: 3502 RVA: 0x00041BFC File Offset: 0x0003FDFC
		public unsafe bool m_isNonBreakingSpace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isNonBreakingSpace);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isNonBreakingSpace)) = value;
			}
		}

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06000DAF RID: 3503 RVA: 0x00041C20 File Offset: 0x0003FE20
		// (set) Token: 0x06000DB0 RID: 3504 RVA: 0x00041C48 File Offset: 0x0003FE48
		public unsafe bool m_isIgnoringAlignment
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isIgnoringAlignment);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isIgnoringAlignment)) = value;
			}
		}

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x06000DB1 RID: 3505 RVA: 0x00041C6C File Offset: 0x0003FE6C
		// (set) Token: 0x06000DB2 RID: 3506 RVA: 0x00041C94 File Offset: 0x0003FE94
		public unsafe float m_wordWrappingRatios
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_wordWrappingRatios);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_wordWrappingRatios)) = value;
			}
		}

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x06000DB3 RID: 3507 RVA: 0x00041CB8 File Offset: 0x0003FEB8
		// (set) Token: 0x06000DB4 RID: 3508 RVA: 0x00041CE0 File Offset: 0x0003FEE0
		public unsafe TextOverflowModes m_overflowMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_overflowMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_overflowMode)) = value;
			}
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x06000DB5 RID: 3509 RVA: 0x00041D04 File Offset: 0x0003FF04
		// (set) Token: 0x06000DB6 RID: 3510 RVA: 0x00041D2C File Offset: 0x0003FF2C
		public unsafe int m_firstOverflowCharacterIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_firstOverflowCharacterIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_firstOverflowCharacterIndex)) = value;
			}
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x06000DB7 RID: 3511 RVA: 0x00041D50 File Offset: 0x0003FF50
		// (set) Token: 0x06000DB8 RID: 3512 RVA: 0x00041D84 File Offset: 0x0003FF84
		public unsafe TMP_Text m_linkedTextComponent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_linkedTextComponent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_Text>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_linkedTextComponent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x06000DB9 RID: 3513 RVA: 0x00041DAC File Offset: 0x0003FFAC
		// (set) Token: 0x06000DBA RID: 3514 RVA: 0x00041DE0 File Offset: 0x0003FFE0
		public unsafe TMP_Text parentLinkedComponent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_parentLinkedComponent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_Text>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_parentLinkedComponent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x06000DBB RID: 3515 RVA: 0x00041E08 File Offset: 0x00040008
		// (set) Token: 0x06000DBC RID: 3516 RVA: 0x00041E30 File Offset: 0x00040030
		public unsafe bool m_isTextTruncated
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isTextTruncated);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isTextTruncated)) = value;
			}
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x06000DBD RID: 3517 RVA: 0x00041E54 File Offset: 0x00040054
		// (set) Token: 0x06000DBE RID: 3518 RVA: 0x00041E7C File Offset: 0x0004007C
		public unsafe bool m_enableKerning
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_enableKerning);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_enableKerning)) = value;
			}
		}

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x06000DBF RID: 3519 RVA: 0x00041EA0 File Offset: 0x000400A0
		// (set) Token: 0x06000DC0 RID: 3520 RVA: 0x00041EC8 File Offset: 0x000400C8
		public unsafe float m_GlyphHorizontalAdvanceAdjustment
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_GlyphHorizontalAdvanceAdjustment);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_GlyphHorizontalAdvanceAdjustment)) = value;
			}
		}

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x06000DC1 RID: 3521 RVA: 0x00041EEC File Offset: 0x000400EC
		// (set) Token: 0x06000DC2 RID: 3522 RVA: 0x00041F14 File Offset: 0x00040114
		public unsafe bool m_enableExtraPadding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_enableExtraPadding);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_enableExtraPadding)) = value;
			}
		}

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x06000DC3 RID: 3523 RVA: 0x00041F38 File Offset: 0x00040138
		// (set) Token: 0x06000DC4 RID: 3524 RVA: 0x00041F60 File Offset: 0x00040160
		public unsafe bool checkPaddingRequired
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_checkPaddingRequired);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_checkPaddingRequired)) = value;
			}
		}

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x06000DC5 RID: 3525 RVA: 0x00041F84 File Offset: 0x00040184
		// (set) Token: 0x06000DC6 RID: 3526 RVA: 0x00041FAC File Offset: 0x000401AC
		public unsafe bool m_isRichText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isRichText);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isRichText)) = value;
			}
		}

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x06000DC7 RID: 3527 RVA: 0x00041FD0 File Offset: 0x000401D0
		// (set) Token: 0x06000DC8 RID: 3528 RVA: 0x00041FF8 File Offset: 0x000401F8
		public unsafe bool m_parseCtrlCharacters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_parseCtrlCharacters);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_parseCtrlCharacters)) = value;
			}
		}

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x06000DC9 RID: 3529 RVA: 0x0004201C File Offset: 0x0004021C
		// (set) Token: 0x06000DCA RID: 3530 RVA: 0x00042044 File Offset: 0x00040244
		public unsafe bool m_isOverlay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isOverlay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isOverlay)) = value;
			}
		}

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x06000DCB RID: 3531 RVA: 0x00042068 File Offset: 0x00040268
		// (set) Token: 0x06000DCC RID: 3532 RVA: 0x00042090 File Offset: 0x00040290
		public unsafe bool m_isOrthographic
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isOrthographic);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isOrthographic)) = value;
			}
		}

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06000DCD RID: 3533 RVA: 0x000420B4 File Offset: 0x000402B4
		// (set) Token: 0x06000DCE RID: 3534 RVA: 0x000420DC File Offset: 0x000402DC
		public unsafe bool m_isCullingEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isCullingEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isCullingEnabled)) = value;
			}
		}

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06000DCF RID: 3535 RVA: 0x00042100 File Offset: 0x00040300
		// (set) Token: 0x06000DD0 RID: 3536 RVA: 0x00042128 File Offset: 0x00040328
		public unsafe bool m_isMaskingEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isMaskingEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isMaskingEnabled)) = value;
			}
		}

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06000DD1 RID: 3537 RVA: 0x0004214C File Offset: 0x0004034C
		// (set) Token: 0x06000DD2 RID: 3538 RVA: 0x00042174 File Offset: 0x00040374
		public unsafe bool isMaskUpdateRequired
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_isMaskUpdateRequired);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_isMaskUpdateRequired)) = value;
			}
		}

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06000DD3 RID: 3539 RVA: 0x00042198 File Offset: 0x00040398
		// (set) Token: 0x06000DD4 RID: 3540 RVA: 0x000421C0 File Offset: 0x000403C0
		public unsafe bool m_ignoreCulling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_ignoreCulling);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_ignoreCulling)) = value;
			}
		}

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x06000DD5 RID: 3541 RVA: 0x000421E4 File Offset: 0x000403E4
		// (set) Token: 0x06000DD6 RID: 3542 RVA: 0x0004220C File Offset: 0x0004040C
		public unsafe TextureMappingOptions m_horizontalMapping
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_horizontalMapping);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_horizontalMapping)) = value;
			}
		}

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x06000DD7 RID: 3543 RVA: 0x00042230 File Offset: 0x00040430
		// (set) Token: 0x06000DD8 RID: 3544 RVA: 0x00042258 File Offset: 0x00040458
		public unsafe TextureMappingOptions m_verticalMapping
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_verticalMapping);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_verticalMapping)) = value;
			}
		}

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x06000DD9 RID: 3545 RVA: 0x0004227C File Offset: 0x0004047C
		// (set) Token: 0x06000DDA RID: 3546 RVA: 0x000422A4 File Offset: 0x000404A4
		public unsafe float m_uvLineOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_uvLineOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_uvLineOffset)) = value;
			}
		}

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x06000DDB RID: 3547 RVA: 0x000422C8 File Offset: 0x000404C8
		// (set) Token: 0x06000DDC RID: 3548 RVA: 0x000422F0 File Offset: 0x000404F0
		public unsafe TextRenderFlags m_renderMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_renderMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_renderMode)) = value;
			}
		}

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x06000DDD RID: 3549 RVA: 0x00042314 File Offset: 0x00040514
		// (set) Token: 0x06000DDE RID: 3550 RVA: 0x0004233C File Offset: 0x0004053C
		public unsafe VertexSortingOrder m_geometrySortingOrder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_geometrySortingOrder);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_geometrySortingOrder)) = value;
			}
		}

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x06000DDF RID: 3551 RVA: 0x00042360 File Offset: 0x00040560
		// (set) Token: 0x06000DE0 RID: 3552 RVA: 0x00042388 File Offset: 0x00040588
		public unsafe bool m_IsTextObjectScaleStatic
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_IsTextObjectScaleStatic);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_IsTextObjectScaleStatic)) = value;
			}
		}

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x06000DE1 RID: 3553 RVA: 0x000423AC File Offset: 0x000405AC
		// (set) Token: 0x06000DE2 RID: 3554 RVA: 0x000423D4 File Offset: 0x000405D4
		public unsafe bool m_VertexBufferAutoSizeReduction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_VertexBufferAutoSizeReduction);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_VertexBufferAutoSizeReduction)) = value;
			}
		}

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x06000DE3 RID: 3555 RVA: 0x000423F8 File Offset: 0x000405F8
		// (set) Token: 0x06000DE4 RID: 3556 RVA: 0x00042420 File Offset: 0x00040620
		public unsafe int m_firstVisibleCharacter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_firstVisibleCharacter);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_firstVisibleCharacter)) = value;
			}
		}

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x06000DE5 RID: 3557 RVA: 0x00042444 File Offset: 0x00040644
		// (set) Token: 0x06000DE6 RID: 3558 RVA: 0x0004246C File Offset: 0x0004066C
		public unsafe int m_maxVisibleCharacters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_maxVisibleCharacters);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_maxVisibleCharacters)) = value;
			}
		}

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x06000DE7 RID: 3559 RVA: 0x00042490 File Offset: 0x00040690
		// (set) Token: 0x06000DE8 RID: 3560 RVA: 0x000424B8 File Offset: 0x000406B8
		public unsafe int m_maxVisibleWords
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_maxVisibleWords);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_maxVisibleWords)) = value;
			}
		}

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x06000DE9 RID: 3561 RVA: 0x000424DC File Offset: 0x000406DC
		// (set) Token: 0x06000DEA RID: 3562 RVA: 0x00042504 File Offset: 0x00040704
		public unsafe int m_maxVisibleLines
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_maxVisibleLines);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_maxVisibleLines)) = value;
			}
		}

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x06000DEB RID: 3563 RVA: 0x00042528 File Offset: 0x00040728
		// (set) Token: 0x06000DEC RID: 3564 RVA: 0x00042550 File Offset: 0x00040750
		public unsafe bool m_useMaxVisibleDescender
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_useMaxVisibleDescender);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_useMaxVisibleDescender)) = value;
			}
		}

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x06000DED RID: 3565 RVA: 0x00042574 File Offset: 0x00040774
		// (set) Token: 0x06000DEE RID: 3566 RVA: 0x0004259C File Offset: 0x0004079C
		public unsafe int m_pageToDisplay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_pageToDisplay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_pageToDisplay)) = value;
			}
		}

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x06000DEF RID: 3567 RVA: 0x000425C0 File Offset: 0x000407C0
		// (set) Token: 0x06000DF0 RID: 3568 RVA: 0x000425E8 File Offset: 0x000407E8
		public unsafe bool m_isNewPage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isNewPage);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isNewPage)) = value;
			}
		}

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x06000DF1 RID: 3569 RVA: 0x0004260C File Offset: 0x0004080C
		// (set) Token: 0x06000DF2 RID: 3570 RVA: 0x00042634 File Offset: 0x00040834
		public unsafe Vector4 m_margin
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_margin);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_margin)) = value;
			}
		}

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x06000DF3 RID: 3571 RVA: 0x00042658 File Offset: 0x00040858
		// (set) Token: 0x06000DF4 RID: 3572 RVA: 0x00042680 File Offset: 0x00040880
		public unsafe float m_marginLeft
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_marginLeft);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_marginLeft)) = value;
			}
		}

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x06000DF5 RID: 3573 RVA: 0x000426A4 File Offset: 0x000408A4
		// (set) Token: 0x06000DF6 RID: 3574 RVA: 0x000426CC File Offset: 0x000408CC
		public unsafe float m_marginRight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_marginRight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_marginRight)) = value;
			}
		}

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x06000DF7 RID: 3575 RVA: 0x000426F0 File Offset: 0x000408F0
		// (set) Token: 0x06000DF8 RID: 3576 RVA: 0x00042718 File Offset: 0x00040918
		public unsafe float m_marginWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_marginWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_marginWidth)) = value;
			}
		}

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x06000DF9 RID: 3577 RVA: 0x0004273C File Offset: 0x0004093C
		// (set) Token: 0x06000DFA RID: 3578 RVA: 0x00042764 File Offset: 0x00040964
		public unsafe float m_marginHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_marginHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_marginHeight)) = value;
			}
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x06000DFB RID: 3579 RVA: 0x00042788 File Offset: 0x00040988
		// (set) Token: 0x06000DFC RID: 3580 RVA: 0x000427B0 File Offset: 0x000409B0
		public unsafe float m_width
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_width);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_width)) = value;
			}
		}

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x06000DFD RID: 3581 RVA: 0x000427D4 File Offset: 0x000409D4
		// (set) Token: 0x06000DFE RID: 3582 RVA: 0x00042808 File Offset: 0x00040A08
		public unsafe TMP_TextInfo m_textInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_textInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_TextInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_textInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x06000DFF RID: 3583 RVA: 0x00042830 File Offset: 0x00040A30
		// (set) Token: 0x06000E00 RID: 3584 RVA: 0x00042858 File Offset: 0x00040A58
		public unsafe bool m_havePropertiesChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_havePropertiesChanged);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_havePropertiesChanged)) = value;
			}
		}

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x06000E01 RID: 3585 RVA: 0x0004287C File Offset: 0x00040A7C
		// (set) Token: 0x06000E02 RID: 3586 RVA: 0x000428A4 File Offset: 0x00040AA4
		public unsafe bool m_isUsingLegacyAnimationComponent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isUsingLegacyAnimationComponent);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isUsingLegacyAnimationComponent)) = value;
			}
		}

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x06000E03 RID: 3587 RVA: 0x000428C8 File Offset: 0x00040AC8
		// (set) Token: 0x06000E04 RID: 3588 RVA: 0x000428FC File Offset: 0x00040AFC
		public unsafe Transform m_transform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_transform);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_transform), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x06000E05 RID: 3589 RVA: 0x00042924 File Offset: 0x00040B24
		// (set) Token: 0x06000E06 RID: 3590 RVA: 0x00042958 File Offset: 0x00040B58
		public unsafe RectTransform m_rectTransform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_rectTransform);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_rectTransform), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x06000E07 RID: 3591 RVA: 0x00042980 File Offset: 0x00040B80
		// (set) Token: 0x06000E08 RID: 3592 RVA: 0x000429A8 File Offset: 0x00040BA8
		public unsafe Vector2 m_PreviousRectTransformSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_PreviousRectTransformSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_PreviousRectTransformSize)) = value;
			}
		}

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x06000E09 RID: 3593 RVA: 0x000429CC File Offset: 0x00040BCC
		// (set) Token: 0x06000E0A RID: 3594 RVA: 0x000429F4 File Offset: 0x00040BF4
		public unsafe Vector2 m_PreviousPivotPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_PreviousPivotPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_PreviousPivotPosition)) = value;
			}
		}

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x06000E0B RID: 3595 RVA: 0x00042A18 File Offset: 0x00040C18
		// (set) Token: 0x06000E0C RID: 3596 RVA: 0x00042A40 File Offset: 0x00040C40
		public new unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06000E0D RID: 3597 RVA: 0x00042A64 File Offset: 0x00040C64
		// (set) Token: 0x06000E0E RID: 3598 RVA: 0x00042A8C File Offset: 0x00040C8C
		public unsafe bool m_autoSizeTextContainer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_autoSizeTextContainer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_autoSizeTextContainer)) = value;
			}
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06000E0F RID: 3599 RVA: 0x00042AB0 File Offset: 0x00040CB0
		// (set) Token: 0x06000E10 RID: 3600 RVA: 0x00042AE4 File Offset: 0x00040CE4
		public unsafe Mesh m_mesh
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_mesh);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_mesh), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x06000E11 RID: 3601 RVA: 0x00042B0C File Offset: 0x00040D0C
		// (set) Token: 0x06000E12 RID: 3602 RVA: 0x00042B34 File Offset: 0x00040D34
		public unsafe bool m_isVolumetricText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isVolumetricText);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isVolumetricText)) = value;
			}
		}

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x06000E13 RID: 3603 RVA: 0x00042B58 File Offset: 0x00040D58
		// (set) Token: 0x06000E14 RID: 3604 RVA: 0x00042B83 File Offset: 0x00040D83
		public unsafe static Func<int, string, TMP_FontAsset> OnFontAssetRequest
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TMP_Text.NativeFieldInfoPtr_OnFontAssetRequest, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, string, TMP_FontAsset>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_Text.NativeFieldInfoPtr_OnFontAssetRequest, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x06000E15 RID: 3605 RVA: 0x00042B98 File Offset: 0x00040D98
		// (set) Token: 0x06000E16 RID: 3606 RVA: 0x00042BC3 File Offset: 0x00040DC3
		public unsafe static Func<int, string, TMP_SpriteAsset> OnSpriteAssetRequest
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TMP_Text.NativeFieldInfoPtr_OnSpriteAssetRequest, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, string, TMP_SpriteAsset>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_Text.NativeFieldInfoPtr_OnSpriteAssetRequest, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06000E17 RID: 3607 RVA: 0x00042BD8 File Offset: 0x00040DD8
		// (set) Token: 0x06000E18 RID: 3608 RVA: 0x00042C0C File Offset: 0x00040E0C
		public unsafe Action<TMP_TextInfo> OnPreRenderText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_OnPreRenderText);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<TMP_TextInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_OnPreRenderText), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06000E19 RID: 3609 RVA: 0x00042C34 File Offset: 0x00040E34
		// (set) Token: 0x06000E1A RID: 3610 RVA: 0x00042C68 File Offset: 0x00040E68
		public unsafe TMP_SpriteAnimator m_spriteAnimator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_spriteAnimator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_SpriteAnimator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_spriteAnimator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06000E1B RID: 3611 RVA: 0x00042C90 File Offset: 0x00040E90
		// (set) Token: 0x06000E1C RID: 3612 RVA: 0x00042CB8 File Offset: 0x00040EB8
		public unsafe float m_flexibleHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_flexibleHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_flexibleHeight)) = value;
			}
		}

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x06000E1D RID: 3613 RVA: 0x00042CDC File Offset: 0x00040EDC
		// (set) Token: 0x06000E1E RID: 3614 RVA: 0x00042D04 File Offset: 0x00040F04
		public unsafe float m_flexibleWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_flexibleWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_flexibleWidth)) = value;
			}
		}

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x06000E1F RID: 3615 RVA: 0x00042D28 File Offset: 0x00040F28
		// (set) Token: 0x06000E20 RID: 3616 RVA: 0x00042D50 File Offset: 0x00040F50
		public unsafe float m_minWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_minWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_minWidth)) = value;
			}
		}

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x06000E21 RID: 3617 RVA: 0x00042D74 File Offset: 0x00040F74
		// (set) Token: 0x06000E22 RID: 3618 RVA: 0x00042D9C File Offset: 0x00040F9C
		public unsafe float m_minHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_minHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_minHeight)) = value;
			}
		}

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06000E23 RID: 3619 RVA: 0x00042DC0 File Offset: 0x00040FC0
		// (set) Token: 0x06000E24 RID: 3620 RVA: 0x00042DE8 File Offset: 0x00040FE8
		public unsafe float m_maxWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_maxWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_maxWidth)) = value;
			}
		}

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06000E25 RID: 3621 RVA: 0x00042E0C File Offset: 0x0004100C
		// (set) Token: 0x06000E26 RID: 3622 RVA: 0x00042E34 File Offset: 0x00041034
		public unsafe float m_maxHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_maxHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_maxHeight)) = value;
			}
		}

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x06000E27 RID: 3623 RVA: 0x00042E58 File Offset: 0x00041058
		// (set) Token: 0x06000E28 RID: 3624 RVA: 0x00042E8C File Offset: 0x0004108C
		public unsafe LayoutElement m_LayoutElement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_LayoutElement);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LayoutElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_LayoutElement), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x06000E29 RID: 3625 RVA: 0x00042EB4 File Offset: 0x000410B4
		// (set) Token: 0x06000E2A RID: 3626 RVA: 0x00042EDC File Offset: 0x000410DC
		public unsafe float m_preferredWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_preferredWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_preferredWidth)) = value;
			}
		}

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x06000E2B RID: 3627 RVA: 0x00042F00 File Offset: 0x00041100
		// (set) Token: 0x06000E2C RID: 3628 RVA: 0x00042F28 File Offset: 0x00041128
		public unsafe float m_renderedWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_renderedWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_renderedWidth)) = value;
			}
		}

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x06000E2D RID: 3629 RVA: 0x00042F4C File Offset: 0x0004114C
		// (set) Token: 0x06000E2E RID: 3630 RVA: 0x00042F74 File Offset: 0x00041174
		public unsafe bool m_isPreferredWidthDirty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isPreferredWidthDirty);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isPreferredWidthDirty)) = value;
			}
		}

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x06000E2F RID: 3631 RVA: 0x00042F98 File Offset: 0x00041198
		// (set) Token: 0x06000E30 RID: 3632 RVA: 0x00042FC0 File Offset: 0x000411C0
		public unsafe float m_preferredHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_preferredHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_preferredHeight)) = value;
			}
		}

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06000E31 RID: 3633 RVA: 0x00042FE4 File Offset: 0x000411E4
		// (set) Token: 0x06000E32 RID: 3634 RVA: 0x0004300C File Offset: 0x0004120C
		public unsafe float m_renderedHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_renderedHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_renderedHeight)) = value;
			}
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06000E33 RID: 3635 RVA: 0x00043030 File Offset: 0x00041230
		// (set) Token: 0x06000E34 RID: 3636 RVA: 0x00043058 File Offset: 0x00041258
		public unsafe bool m_isPreferredHeightDirty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isPreferredHeightDirty);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isPreferredHeightDirty)) = value;
			}
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06000E35 RID: 3637 RVA: 0x0004307C File Offset: 0x0004127C
		// (set) Token: 0x06000E36 RID: 3638 RVA: 0x000430A4 File Offset: 0x000412A4
		public unsafe bool m_isCalculatingPreferredValues
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isCalculatingPreferredValues);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isCalculatingPreferredValues)) = value;
			}
		}

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x06000E37 RID: 3639 RVA: 0x000430C8 File Offset: 0x000412C8
		// (set) Token: 0x06000E38 RID: 3640 RVA: 0x000430F0 File Offset: 0x000412F0
		public unsafe int m_layoutPriority
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_layoutPriority);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_layoutPriority)) = value;
			}
		}

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x06000E39 RID: 3641 RVA: 0x00043114 File Offset: 0x00041314
		// (set) Token: 0x06000E3A RID: 3642 RVA: 0x0004313C File Offset: 0x0004133C
		public unsafe bool m_isLayoutDirty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isLayoutDirty);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isLayoutDirty)) = value;
			}
		}

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06000E3B RID: 3643 RVA: 0x00043160 File Offset: 0x00041360
		// (set) Token: 0x06000E3C RID: 3644 RVA: 0x00043188 File Offset: 0x00041388
		public unsafe bool m_isAwake
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isAwake);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isAwake)) = value;
			}
		}

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x06000E3D RID: 3645 RVA: 0x000431AC File Offset: 0x000413AC
		// (set) Token: 0x06000E3E RID: 3646 RVA: 0x000431D4 File Offset: 0x000413D4
		public unsafe bool m_isWaitingOnResourceLoad
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isWaitingOnResourceLoad);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isWaitingOnResourceLoad)) = value;
			}
		}

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06000E3F RID: 3647 RVA: 0x000431F8 File Offset: 0x000413F8
		// (set) Token: 0x06000E40 RID: 3648 RVA: 0x00043220 File Offset: 0x00041420
		public unsafe TMP_Text.TextInputSources m_inputSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_inputSource);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_inputSource)) = value;
			}
		}

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x06000E41 RID: 3649 RVA: 0x00043244 File Offset: 0x00041444
		// (set) Token: 0x06000E42 RID: 3650 RVA: 0x0004326C File Offset: 0x0004146C
		public unsafe float m_fontScaleMultiplier
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_fontScaleMultiplier);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_fontScaleMultiplier)) = value;
			}
		}

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x06000E43 RID: 3651 RVA: 0x00043290 File Offset: 0x00041490
		// (set) Token: 0x06000E44 RID: 3652 RVA: 0x000432BB File Offset: 0x000414BB
		public unsafe static Il2CppStructArray<char> m_htmlTag
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TMP_Text.NativeFieldInfoPtr_m_htmlTag, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_Text.NativeFieldInfoPtr_m_htmlTag, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x06000E45 RID: 3653 RVA: 0x000432D0 File Offset: 0x000414D0
		// (set) Token: 0x06000E46 RID: 3654 RVA: 0x000432FB File Offset: 0x000414FB
		public unsafe static Il2CppStructArray<RichTextTagAttribute> m_xmlAttribute
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TMP_Text.NativeFieldInfoPtr_m_xmlAttribute, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RichTextTagAttribute>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_Text.NativeFieldInfoPtr_m_xmlAttribute, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x06000E47 RID: 3655 RVA: 0x00043310 File Offset: 0x00041510
		// (set) Token: 0x06000E48 RID: 3656 RVA: 0x0004333B File Offset: 0x0004153B
		public unsafe static Il2CppStructArray<float> m_attributeParameterValues
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TMP_Text.NativeFieldInfoPtr_m_attributeParameterValues, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_Text.NativeFieldInfoPtr_m_attributeParameterValues, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06000E49 RID: 3657 RVA: 0x00043350 File Offset: 0x00041550
		// (set) Token: 0x06000E4A RID: 3658 RVA: 0x00043378 File Offset: 0x00041578
		public unsafe float tag_LineIndent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_tag_LineIndent);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_tag_LineIndent)) = value;
			}
		}

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x06000E4B RID: 3659 RVA: 0x0004339C File Offset: 0x0004159C
		// (set) Token: 0x06000E4C RID: 3660 RVA: 0x000433C4 File Offset: 0x000415C4
		public unsafe float tag_Indent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_tag_Indent);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_tag_Indent)) = value;
			}
		}

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x06000E4D RID: 3661 RVA: 0x000433E8 File Offset: 0x000415E8
		// (set) Token: 0x06000E4E RID: 3662 RVA: 0x0004341A File Offset: 0x0004161A
		public TMP_TextProcessingStack<float> m_indentStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_indentStack);
				return new TMP_TextProcessingStack<float>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_TextProcessingStack<float>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_indentStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TMP_TextProcessingStack<float>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x06000E4F RID: 3663 RVA: 0x00043450 File Offset: 0x00041650
		// (set) Token: 0x06000E50 RID: 3664 RVA: 0x00043478 File Offset: 0x00041678
		public unsafe bool tag_NoParsing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_tag_NoParsing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_tag_NoParsing)) = value;
			}
		}

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06000E51 RID: 3665 RVA: 0x0004349C File Offset: 0x0004169C
		// (set) Token: 0x06000E52 RID: 3666 RVA: 0x000434C4 File Offset: 0x000416C4
		public unsafe bool m_isParsingText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isParsingText);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isParsingText)) = value;
			}
		}

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06000E53 RID: 3667 RVA: 0x000434E8 File Offset: 0x000416E8
		// (set) Token: 0x06000E54 RID: 3668 RVA: 0x00043510 File Offset: 0x00041710
		public unsafe Matrix4x4 m_FXMatrix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_FXMatrix);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_FXMatrix)) = value;
			}
		}

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06000E55 RID: 3669 RVA: 0x00043534 File Offset: 0x00041734
		// (set) Token: 0x06000E56 RID: 3670 RVA: 0x0004355C File Offset: 0x0004175C
		public unsafe bool m_isFXMatrixSet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isFXMatrixSet);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_isFXMatrixSet)) = value;
			}
		}

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06000E57 RID: 3671 RVA: 0x00043580 File Offset: 0x00041780
		// (set) Token: 0x06000E58 RID: 3672 RVA: 0x000435B4 File Offset: 0x000417B4
		public unsafe Il2CppStructArray<TMP_Text.UnicodeChar> m_TextProcessingArray
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_TextProcessingArray);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<TMP_Text.UnicodeChar>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_TextProcessingArray), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06000E59 RID: 3673 RVA: 0x000435DC File Offset: 0x000417DC
		// (set) Token: 0x06000E5A RID: 3674 RVA: 0x00043604 File Offset: 0x00041804
		public unsafe int m_InternalTextProcessingArraySize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_InternalTextProcessingArraySize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_InternalTextProcessingArraySize)) = value;
			}
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06000E5B RID: 3675 RVA: 0x00043628 File Offset: 0x00041828
		// (set) Token: 0x06000E5C RID: 3676 RVA: 0x0004365C File Offset: 0x0004185C
		public unsafe Il2CppReferenceArray<TMP_CharacterInfo> m_internalCharacterInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_internalCharacterInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TMP_CharacterInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_internalCharacterInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06000E5D RID: 3677 RVA: 0x00043684 File Offset: 0x00041884
		// (set) Token: 0x06000E5E RID: 3678 RVA: 0x000436AC File Offset: 0x000418AC
		public unsafe int m_totalCharacterCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_totalCharacterCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_totalCharacterCount)) = value;
			}
		}

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06000E5F RID: 3679 RVA: 0x000436D0 File Offset: 0x000418D0
		// (set) Token: 0x06000E60 RID: 3680 RVA: 0x00043713 File Offset: 0x00041913
		public unsafe static WordWrapState m_SavedWordWrapState
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(TMP_Text.NativeFieldInfoPtr_m_SavedWordWrapState, intPtr);
				return new WordWrapState(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_Text.NativeFieldInfoPtr_m_SavedWordWrapState, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x06000E61 RID: 3681 RVA: 0x00043730 File Offset: 0x00041930
		// (set) Token: 0x06000E62 RID: 3682 RVA: 0x00043773 File Offset: 0x00041973
		public unsafe static WordWrapState m_SavedLineState
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(TMP_Text.NativeFieldInfoPtr_m_SavedLineState, intPtr);
				return new WordWrapState(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_Text.NativeFieldInfoPtr_m_SavedLineState, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06000E63 RID: 3683 RVA: 0x00043790 File Offset: 0x00041990
		// (set) Token: 0x06000E64 RID: 3684 RVA: 0x000437D3 File Offset: 0x000419D3
		public unsafe static WordWrapState m_SavedEllipsisState
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(TMP_Text.NativeFieldInfoPtr_m_SavedEllipsisState, intPtr);
				return new WordWrapState(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_Text.NativeFieldInfoPtr_m_SavedEllipsisState, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06000E65 RID: 3685 RVA: 0x000437F0 File Offset: 0x000419F0
		// (set) Token: 0x06000E66 RID: 3686 RVA: 0x00043833 File Offset: 0x00041A33
		public unsafe static WordWrapState m_SavedLastValidState
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(TMP_Text.NativeFieldInfoPtr_m_SavedLastValidState, intPtr);
				return new WordWrapState(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_Text.NativeFieldInfoPtr_m_SavedLastValidState, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x06000E67 RID: 3687 RVA: 0x00043850 File Offset: 0x00041A50
		// (set) Token: 0x06000E68 RID: 3688 RVA: 0x00043893 File Offset: 0x00041A93
		public unsafe static WordWrapState m_SavedSoftLineBreakState
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(TMP_Text.NativeFieldInfoPtr_m_SavedSoftLineBreakState, intPtr);
				return new WordWrapState(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_Text.NativeFieldInfoPtr_m_SavedSoftLineBreakState, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x06000E69 RID: 3689 RVA: 0x000438B0 File Offset: 0x00041AB0
		// (set) Token: 0x06000E6A RID: 3690 RVA: 0x000438F3 File Offset: 0x00041AF3
		public unsafe static TMP_TextProcessingStack<WordWrapState> m_EllipsisInsertionCandidateStack
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TMP_TextProcessingStack<WordWrapState>>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(TMP_Text.NativeFieldInfoPtr_m_EllipsisInsertionCandidateStack, intPtr);
				return new TMP_TextProcessingStack<WordWrapState>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_TextProcessingStack<WordWrapState>>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_Text.NativeFieldInfoPtr_m_EllipsisInsertionCandidateStack, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06000E6B RID: 3691 RVA: 0x00043910 File Offset: 0x00041B10
		// (set) Token: 0x06000E6C RID: 3692 RVA: 0x00043938 File Offset: 0x00041B38
		public unsafe int m_characterCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_characterCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_characterCount)) = value;
			}
		}

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x06000E6D RID: 3693 RVA: 0x0004395C File Offset: 0x00041B5C
		// (set) Token: 0x06000E6E RID: 3694 RVA: 0x00043984 File Offset: 0x00041B84
		public unsafe int m_firstCharacterOfLine
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_firstCharacterOfLine);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_firstCharacterOfLine)) = value;
			}
		}

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06000E6F RID: 3695 RVA: 0x000439A8 File Offset: 0x00041BA8
		// (set) Token: 0x06000E70 RID: 3696 RVA: 0x000439D0 File Offset: 0x00041BD0
		public unsafe int m_firstVisibleCharacterOfLine
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_firstVisibleCharacterOfLine);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_firstVisibleCharacterOfLine)) = value;
			}
		}

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x06000E71 RID: 3697 RVA: 0x000439F4 File Offset: 0x00041BF4
		// (set) Token: 0x06000E72 RID: 3698 RVA: 0x00043A1C File Offset: 0x00041C1C
		public unsafe int m_lastCharacterOfLine
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_lastCharacterOfLine);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_lastCharacterOfLine)) = value;
			}
		}

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x06000E73 RID: 3699 RVA: 0x00043A40 File Offset: 0x00041C40
		// (set) Token: 0x06000E74 RID: 3700 RVA: 0x00043A68 File Offset: 0x00041C68
		public unsafe int m_lastVisibleCharacterOfLine
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_lastVisibleCharacterOfLine);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_lastVisibleCharacterOfLine)) = value;
			}
		}

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x06000E75 RID: 3701 RVA: 0x00043A8C File Offset: 0x00041C8C
		// (set) Token: 0x06000E76 RID: 3702 RVA: 0x00043AB4 File Offset: 0x00041CB4
		public unsafe int m_lineNumber
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_lineNumber);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_lineNumber)) = value;
			}
		}

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x06000E77 RID: 3703 RVA: 0x00043AD8 File Offset: 0x00041CD8
		// (set) Token: 0x06000E78 RID: 3704 RVA: 0x00043B00 File Offset: 0x00041D00
		public unsafe int m_lineVisibleCharacterCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_lineVisibleCharacterCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_lineVisibleCharacterCount)) = value;
			}
		}

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06000E79 RID: 3705 RVA: 0x00043B24 File Offset: 0x00041D24
		// (set) Token: 0x06000E7A RID: 3706 RVA: 0x00043B4C File Offset: 0x00041D4C
		public unsafe int m_pageNumber
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_pageNumber);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_pageNumber)) = value;
			}
		}

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06000E7B RID: 3707 RVA: 0x00043B70 File Offset: 0x00041D70
		// (set) Token: 0x06000E7C RID: 3708 RVA: 0x00043B98 File Offset: 0x00041D98
		public unsafe float m_PageAscender
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_PageAscender);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_PageAscender)) = value;
			}
		}

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06000E7D RID: 3709 RVA: 0x00043BBC File Offset: 0x00041DBC
		// (set) Token: 0x06000E7E RID: 3710 RVA: 0x00043BE4 File Offset: 0x00041DE4
		public unsafe float m_maxTextAscender
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_maxTextAscender);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_maxTextAscender)) = value;
			}
		}

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x06000E7F RID: 3711 RVA: 0x00043C08 File Offset: 0x00041E08
		// (set) Token: 0x06000E80 RID: 3712 RVA: 0x00043C30 File Offset: 0x00041E30
		public unsafe float m_maxCapHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_maxCapHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_maxCapHeight)) = value;
			}
		}

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x06000E81 RID: 3713 RVA: 0x00043C54 File Offset: 0x00041E54
		// (set) Token: 0x06000E82 RID: 3714 RVA: 0x00043C7C File Offset: 0x00041E7C
		public unsafe float m_ElementAscender
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_ElementAscender);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_ElementAscender)) = value;
			}
		}

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x06000E83 RID: 3715 RVA: 0x00043CA0 File Offset: 0x00041EA0
		// (set) Token: 0x06000E84 RID: 3716 RVA: 0x00043CC8 File Offset: 0x00041EC8
		public unsafe float m_ElementDescender
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_ElementDescender);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_ElementDescender)) = value;
			}
		}

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x06000E85 RID: 3717 RVA: 0x00043CEC File Offset: 0x00041EEC
		// (set) Token: 0x06000E86 RID: 3718 RVA: 0x00043D14 File Offset: 0x00041F14
		public unsafe float m_maxLineAscender
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_maxLineAscender);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_maxLineAscender)) = value;
			}
		}

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x06000E87 RID: 3719 RVA: 0x00043D38 File Offset: 0x00041F38
		// (set) Token: 0x06000E88 RID: 3720 RVA: 0x00043D60 File Offset: 0x00041F60
		public unsafe float m_maxLineDescender
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_maxLineDescender);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_maxLineDescender)) = value;
			}
		}

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x06000E89 RID: 3721 RVA: 0x00043D84 File Offset: 0x00041F84
		// (set) Token: 0x06000E8A RID: 3722 RVA: 0x00043DAC File Offset: 0x00041FAC
		public unsafe float m_startOfLineAscender
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_startOfLineAscender);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_startOfLineAscender)) = value;
			}
		}

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x06000E8B RID: 3723 RVA: 0x00043DD0 File Offset: 0x00041FD0
		// (set) Token: 0x06000E8C RID: 3724 RVA: 0x00043DF8 File Offset: 0x00041FF8
		public unsafe float m_startOfLineDescender
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_startOfLineDescender);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_startOfLineDescender)) = value;
			}
		}

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06000E8D RID: 3725 RVA: 0x00043E1C File Offset: 0x0004201C
		// (set) Token: 0x06000E8E RID: 3726 RVA: 0x00043E44 File Offset: 0x00042044
		public unsafe float m_lineOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_lineOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_lineOffset)) = value;
			}
		}

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06000E8F RID: 3727 RVA: 0x00043E68 File Offset: 0x00042068
		// (set) Token: 0x06000E90 RID: 3728 RVA: 0x00043E90 File Offset: 0x00042090
		public unsafe Extents m_meshExtents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_meshExtents);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_meshExtents)) = value;
			}
		}

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06000E91 RID: 3729 RVA: 0x00043EB4 File Offset: 0x000420B4
		// (set) Token: 0x06000E92 RID: 3730 RVA: 0x00043EDC File Offset: 0x000420DC
		public unsafe Color32 m_htmlColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_htmlColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_htmlColor)) = value;
			}
		}

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06000E93 RID: 3731 RVA: 0x00043F00 File Offset: 0x00042100
		// (set) Token: 0x06000E94 RID: 3732 RVA: 0x00043F32 File Offset: 0x00042132
		public TMP_TextProcessingStack<Color32> m_colorStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_colorStack);
				return new TMP_TextProcessingStack<Color32>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_TextProcessingStack<Color32>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_colorStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TMP_TextProcessingStack<Color32>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06000E95 RID: 3733 RVA: 0x00043F68 File Offset: 0x00042168
		// (set) Token: 0x06000E96 RID: 3734 RVA: 0x00043F9A File Offset: 0x0004219A
		public TMP_TextProcessingStack<Color32> m_underlineColorStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_underlineColorStack);
				return new TMP_TextProcessingStack<Color32>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_TextProcessingStack<Color32>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_underlineColorStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TMP_TextProcessingStack<Color32>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x06000E97 RID: 3735 RVA: 0x00043FD0 File Offset: 0x000421D0
		// (set) Token: 0x06000E98 RID: 3736 RVA: 0x00044002 File Offset: 0x00042202
		public TMP_TextProcessingStack<Color32> m_strikethroughColorStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_strikethroughColorStack);
				return new TMP_TextProcessingStack<Color32>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_TextProcessingStack<Color32>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_strikethroughColorStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TMP_TextProcessingStack<Color32>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x06000E99 RID: 3737 RVA: 0x00044038 File Offset: 0x00042238
		// (set) Token: 0x06000E9A RID: 3738 RVA: 0x0004406A File Offset: 0x0004226A
		public TMP_TextProcessingStack<HighlightState> m_HighlightStateStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_HighlightStateStack);
				return new TMP_TextProcessingStack<HighlightState>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_TextProcessingStack<HighlightState>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_HighlightStateStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TMP_TextProcessingStack<HighlightState>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x06000E9B RID: 3739 RVA: 0x000440A0 File Offset: 0x000422A0
		// (set) Token: 0x06000E9C RID: 3740 RVA: 0x000440D4 File Offset: 0x000422D4
		public unsafe TMP_ColorGradient m_colorGradientPreset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_colorGradientPreset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_ColorGradient>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_colorGradientPreset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x06000E9D RID: 3741 RVA: 0x000440FC File Offset: 0x000422FC
		// (set) Token: 0x06000E9E RID: 3742 RVA: 0x0004412E File Offset: 0x0004232E
		public TMP_TextProcessingStack<TMP_ColorGradient> m_colorGradientStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_colorGradientStack);
				return new TMP_TextProcessingStack<TMP_ColorGradient>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_TextProcessingStack<TMP_ColorGradient>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_colorGradientStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TMP_TextProcessingStack<TMP_ColorGradient>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x06000E9F RID: 3743 RVA: 0x00044164 File Offset: 0x00042364
		// (set) Token: 0x06000EA0 RID: 3744 RVA: 0x0004418C File Offset: 0x0004238C
		public unsafe bool m_colorGradientPresetIsTinted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_colorGradientPresetIsTinted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_colorGradientPresetIsTinted)) = value;
			}
		}

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x06000EA1 RID: 3745 RVA: 0x000441B0 File Offset: 0x000423B0
		// (set) Token: 0x06000EA2 RID: 3746 RVA: 0x000441D8 File Offset: 0x000423D8
		public unsafe float m_tabSpacing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_tabSpacing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_tabSpacing)) = value;
			}
		}

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x06000EA3 RID: 3747 RVA: 0x000441FC File Offset: 0x000423FC
		// (set) Token: 0x06000EA4 RID: 3748 RVA: 0x00044224 File Offset: 0x00042424
		public unsafe float m_spacing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_spacing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_spacing)) = value;
			}
		}

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06000EA5 RID: 3749 RVA: 0x00044248 File Offset: 0x00042448
		// (set) Token: 0x06000EA6 RID: 3750 RVA: 0x0004427C File Offset: 0x0004247C
		public unsafe Il2CppReferenceArray<TMP_TextProcessingStack<int>> m_TextStyleStacks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_TextStyleStacks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TMP_TextProcessingStack<int>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_TextStyleStacks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06000EA7 RID: 3751 RVA: 0x000442A4 File Offset: 0x000424A4
		// (set) Token: 0x06000EA8 RID: 3752 RVA: 0x000442CC File Offset: 0x000424CC
		public unsafe int m_TextStyleStackDepth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_TextStyleStackDepth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_TextStyleStackDepth)) = value;
			}
		}

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06000EA9 RID: 3753 RVA: 0x000442F0 File Offset: 0x000424F0
		// (set) Token: 0x06000EAA RID: 3754 RVA: 0x00044322 File Offset: 0x00042522
		public TMP_TextProcessingStack<int> m_ItalicAngleStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_ItalicAngleStack);
				return new TMP_TextProcessingStack<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_TextProcessingStack<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_ItalicAngleStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TMP_TextProcessingStack<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x06000EAB RID: 3755 RVA: 0x00044358 File Offset: 0x00042558
		// (set) Token: 0x06000EAC RID: 3756 RVA: 0x00044380 File Offset: 0x00042580
		public unsafe int m_ItalicAngle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_ItalicAngle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_ItalicAngle)) = value;
			}
		}

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06000EAD RID: 3757 RVA: 0x000443A4 File Offset: 0x000425A4
		// (set) Token: 0x06000EAE RID: 3758 RVA: 0x000443D6 File Offset: 0x000425D6
		public TMP_TextProcessingStack<int> m_actionStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_actionStack);
				return new TMP_TextProcessingStack<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_TextProcessingStack<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_actionStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TMP_TextProcessingStack<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06000EAF RID: 3759 RVA: 0x0004440C File Offset: 0x0004260C
		// (set) Token: 0x06000EB0 RID: 3760 RVA: 0x00044434 File Offset: 0x00042634
		public unsafe float m_padding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_padding);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_padding)) = value;
			}
		}

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x06000EB1 RID: 3761 RVA: 0x00044458 File Offset: 0x00042658
		// (set) Token: 0x06000EB2 RID: 3762 RVA: 0x00044480 File Offset: 0x00042680
		public unsafe float m_baselineOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_baselineOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_baselineOffset)) = value;
			}
		}

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x06000EB3 RID: 3763 RVA: 0x000444A4 File Offset: 0x000426A4
		// (set) Token: 0x06000EB4 RID: 3764 RVA: 0x000444D6 File Offset: 0x000426D6
		public TMP_TextProcessingStack<float> m_baselineOffsetStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_baselineOffsetStack);
				return new TMP_TextProcessingStack<float>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_TextProcessingStack<float>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_baselineOffsetStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TMP_TextProcessingStack<float>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x06000EB5 RID: 3765 RVA: 0x0004450C File Offset: 0x0004270C
		// (set) Token: 0x06000EB6 RID: 3766 RVA: 0x00044534 File Offset: 0x00042734
		public unsafe float m_xAdvance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_xAdvance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_xAdvance)) = value;
			}
		}

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x06000EB7 RID: 3767 RVA: 0x00044558 File Offset: 0x00042758
		// (set) Token: 0x06000EB8 RID: 3768 RVA: 0x00044580 File Offset: 0x00042780
		public unsafe TMP_TextElementType m_textElementType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_textElementType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_textElementType)) = value;
			}
		}

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x06000EB9 RID: 3769 RVA: 0x000445A4 File Offset: 0x000427A4
		// (set) Token: 0x06000EBA RID: 3770 RVA: 0x000445D8 File Offset: 0x000427D8
		public unsafe TMP_TextElement m_cached_TextElement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_cached_TextElement);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_TextElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_cached_TextElement), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x06000EBB RID: 3771 RVA: 0x00044600 File Offset: 0x00042800
		// (set) Token: 0x06000EBC RID: 3772 RVA: 0x00044632 File Offset: 0x00042832
		public TMP_Text.SpecialCharacter m_Ellipsis
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_Ellipsis);
				return new TMP_Text.SpecialCharacter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_Text.SpecialCharacter>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_Ellipsis), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TMP_Text.SpecialCharacter>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x06000EBD RID: 3773 RVA: 0x00044668 File Offset: 0x00042868
		// (set) Token: 0x06000EBE RID: 3774 RVA: 0x0004469A File Offset: 0x0004289A
		public TMP_Text.SpecialCharacter m_Underline
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_Underline);
				return new TMP_Text.SpecialCharacter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_Text.SpecialCharacter>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_Underline), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TMP_Text.SpecialCharacter>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x06000EBF RID: 3775 RVA: 0x000446D0 File Offset: 0x000428D0
		// (set) Token: 0x06000EC0 RID: 3776 RVA: 0x00044704 File Offset: 0x00042904
		public unsafe TMP_SpriteAsset m_defaultSpriteAsset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_defaultSpriteAsset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_SpriteAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_defaultSpriteAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x06000EC1 RID: 3777 RVA: 0x0004472C File Offset: 0x0004292C
		// (set) Token: 0x06000EC2 RID: 3778 RVA: 0x00044760 File Offset: 0x00042960
		public unsafe TMP_SpriteAsset m_currentSpriteAsset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_currentSpriteAsset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_SpriteAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_currentSpriteAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x06000EC3 RID: 3779 RVA: 0x00044788 File Offset: 0x00042988
		// (set) Token: 0x06000EC4 RID: 3780 RVA: 0x000447B0 File Offset: 0x000429B0
		public unsafe int m_spriteCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_spriteCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_spriteCount)) = value;
			}
		}

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x06000EC5 RID: 3781 RVA: 0x000447D4 File Offset: 0x000429D4
		// (set) Token: 0x06000EC6 RID: 3782 RVA: 0x000447FC File Offset: 0x000429FC
		public unsafe int m_spriteIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_spriteIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_spriteIndex)) = value;
			}
		}

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x06000EC7 RID: 3783 RVA: 0x00044820 File Offset: 0x00042A20
		// (set) Token: 0x06000EC8 RID: 3784 RVA: 0x00044848 File Offset: 0x00042A48
		public unsafe int m_spriteAnimationID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_spriteAnimationID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_spriteAnimationID)) = value;
			}
		}

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06000EC9 RID: 3785 RVA: 0x0004486C File Offset: 0x00042A6C
		// (set) Token: 0x06000ECA RID: 3786 RVA: 0x0004488A File Offset: 0x00042A8A
		public unsafe static ProfilerMarker k_ParseTextMarker
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(TMP_Text.NativeFieldInfoPtr_k_ParseTextMarker, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_Text.NativeFieldInfoPtr_k_ParseTextMarker, (void*)(&value));
			}
		}

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x06000ECB RID: 3787 RVA: 0x0004489C File Offset: 0x00042A9C
		// (set) Token: 0x06000ECC RID: 3788 RVA: 0x000448BA File Offset: 0x00042ABA
		public unsafe static ProfilerMarker k_InsertNewLineMarker
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(TMP_Text.NativeFieldInfoPtr_k_InsertNewLineMarker, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_Text.NativeFieldInfoPtr_k_InsertNewLineMarker, (void*)(&value));
			}
		}

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06000ECD RID: 3789 RVA: 0x000448CC File Offset: 0x00042ACC
		// (set) Token: 0x06000ECE RID: 3790 RVA: 0x000448F4 File Offset: 0x00042AF4
		public unsafe bool m_ignoreActiveState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_ignoreActiveState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_ignoreActiveState)) = value;
			}
		}

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x06000ECF RID: 3791 RVA: 0x00044918 File Offset: 0x00042B18
		// (set) Token: 0x06000ED0 RID: 3792 RVA: 0x0004494A File Offset: 0x00042B4A
		public TMP_Text.TextBackingContainer m_TextBackingArray
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_TextBackingArray);
				return new TMP_Text.TextBackingContainer(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_Text.TextBackingContainer>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_m_TextBackingArray), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TMP_Text.TextBackingContainer>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x06000ED1 RID: 3793 RVA: 0x00044980 File Offset: 0x00042B80
		// (set) Token: 0x06000ED2 RID: 3794 RVA: 0x000449B4 File Offset: 0x00042BB4
		public unsafe Il2CppStructArray<Decimal> k_Power
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_k_Power);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Decimal>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.NativeFieldInfoPtr_k_Power), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x06000ED3 RID: 3795 RVA: 0x000449DC File Offset: 0x00042BDC
		// (set) Token: 0x06000ED4 RID: 3796 RVA: 0x000449FA File Offset: 0x00042BFA
		public unsafe static Vector2 k_LargePositiveVector2
		{
			get
			{
				Vector2 vector;
				IL2CPP.il2cpp_field_static_get_value(TMP_Text.NativeFieldInfoPtr_k_LargePositiveVector2, (void*)(&vector));
				return vector;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_Text.NativeFieldInfoPtr_k_LargePositiveVector2, (void*)(&value));
			}
		}

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x06000ED5 RID: 3797 RVA: 0x00044A0C File Offset: 0x00042C0C
		// (set) Token: 0x06000ED6 RID: 3798 RVA: 0x00044A2A File Offset: 0x00042C2A
		public unsafe static Vector2 k_LargeNegativeVector2
		{
			get
			{
				Vector2 vector;
				IL2CPP.il2cpp_field_static_get_value(TMP_Text.NativeFieldInfoPtr_k_LargeNegativeVector2, (void*)(&vector));
				return vector;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_Text.NativeFieldInfoPtr_k_LargeNegativeVector2, (void*)(&value));
			}
		}

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x06000ED7 RID: 3799 RVA: 0x00044A3C File Offset: 0x00042C3C
		// (set) Token: 0x06000ED8 RID: 3800 RVA: 0x00044A5A File Offset: 0x00042C5A
		public unsafe static float k_LargePositiveFloat
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(TMP_Text.NativeFieldInfoPtr_k_LargePositiveFloat, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_Text.NativeFieldInfoPtr_k_LargePositiveFloat, (void*)(&value));
			}
		}

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x06000ED9 RID: 3801 RVA: 0x00044A6C File Offset: 0x00042C6C
		// (set) Token: 0x06000EDA RID: 3802 RVA: 0x00044A8A File Offset: 0x00042C8A
		public unsafe static float k_LargeNegativeFloat
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(TMP_Text.NativeFieldInfoPtr_k_LargeNegativeFloat, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_Text.NativeFieldInfoPtr_k_LargeNegativeFloat, (void*)(&value));
			}
		}

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x06000EDB RID: 3803 RVA: 0x00044A9C File Offset: 0x00042C9C
		// (set) Token: 0x06000EDC RID: 3804 RVA: 0x00044ABA File Offset: 0x00042CBA
		public unsafe static int k_LargePositiveInt
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TMP_Text.NativeFieldInfoPtr_k_LargePositiveInt, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_Text.NativeFieldInfoPtr_k_LargePositiveInt, (void*)(&value));
			}
		}

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x06000EDD RID: 3805 RVA: 0x00044ACC File Offset: 0x00042CCC
		// (set) Token: 0x06000EDE RID: 3806 RVA: 0x00044AEA File Offset: 0x00042CEA
		public unsafe static int k_LargeNegativeInt
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TMP_Text.NativeFieldInfoPtr_k_LargeNegativeInt, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_Text.NativeFieldInfoPtr_k_LargeNegativeInt, (void*)(&value));
			}
		}

		// Token: 0x04000992 RID: 2450
		private static readonly IntPtr NativeFieldInfoPtr_m_text;

		// Token: 0x04000993 RID: 2451
		private static readonly IntPtr NativeFieldInfoPtr_m_IsTextBackingStringDirty;

		// Token: 0x04000994 RID: 2452
		private static readonly IntPtr NativeFieldInfoPtr_m_TextPreprocessor;

		// Token: 0x04000995 RID: 2453
		private static readonly IntPtr NativeFieldInfoPtr_m_isRightToLeft;

		// Token: 0x04000996 RID: 2454
		private static readonly IntPtr NativeFieldInfoPtr_m_fontAsset;

		// Token: 0x04000997 RID: 2455
		private static readonly IntPtr NativeFieldInfoPtr_m_currentFontAsset;

		// Token: 0x04000998 RID: 2456
		private static readonly IntPtr NativeFieldInfoPtr_m_isSDFShader;

		// Token: 0x04000999 RID: 2457
		private static readonly IntPtr NativeFieldInfoPtr_m_sharedMaterial;

		// Token: 0x0400099A RID: 2458
		private static readonly IntPtr NativeFieldInfoPtr_m_currentMaterial;

		// Token: 0x0400099B RID: 2459
		private static readonly IntPtr NativeFieldInfoPtr_m_materialReferences;

		// Token: 0x0400099C RID: 2460
		private static readonly IntPtr NativeFieldInfoPtr_m_materialReferenceIndexLookup;

		// Token: 0x0400099D RID: 2461
		private static readonly IntPtr NativeFieldInfoPtr_m_materialReferenceStack;

		// Token: 0x0400099E RID: 2462
		private static readonly IntPtr NativeFieldInfoPtr_m_currentMaterialIndex;

		// Token: 0x0400099F RID: 2463
		private static readonly IntPtr NativeFieldInfoPtr_m_fontSharedMaterials;

		// Token: 0x040009A0 RID: 2464
		private static readonly IntPtr NativeFieldInfoPtr_m_fontMaterial;

		// Token: 0x040009A1 RID: 2465
		private static readonly IntPtr NativeFieldInfoPtr_m_fontMaterials;

		// Token: 0x040009A2 RID: 2466
		private static readonly IntPtr NativeFieldInfoPtr_m_isMaterialDirty;

		// Token: 0x040009A3 RID: 2467
		private static readonly IntPtr NativeFieldInfoPtr_m_fontColor32;

		// Token: 0x040009A4 RID: 2468
		private static readonly IntPtr NativeFieldInfoPtr_m_fontColor;

		// Token: 0x040009A5 RID: 2469
		private static readonly IntPtr NativeFieldInfoPtr_s_colorWhite;

		// Token: 0x040009A6 RID: 2470
		private static readonly IntPtr NativeFieldInfoPtr_m_underlineColor;

		// Token: 0x040009A7 RID: 2471
		private static readonly IntPtr NativeFieldInfoPtr_m_strikethroughColor;

		// Token: 0x040009A8 RID: 2472
		private static readonly IntPtr NativeFieldInfoPtr_m_enableVertexGradient;

		// Token: 0x040009A9 RID: 2473
		private static readonly IntPtr NativeFieldInfoPtr_m_colorMode;

		// Token: 0x040009AA RID: 2474
		private static readonly IntPtr NativeFieldInfoPtr_m_fontColorGradient;

		// Token: 0x040009AB RID: 2475
		private static readonly IntPtr NativeFieldInfoPtr_m_fontColorGradientPreset;

		// Token: 0x040009AC RID: 2476
		private static readonly IntPtr NativeFieldInfoPtr_m_spriteAsset;

		// Token: 0x040009AD RID: 2477
		private static readonly IntPtr NativeFieldInfoPtr_m_tintAllSprites;

		// Token: 0x040009AE RID: 2478
		private static readonly IntPtr NativeFieldInfoPtr_m_tintSprite;

		// Token: 0x040009AF RID: 2479
		private static readonly IntPtr NativeFieldInfoPtr_m_spriteColor;

		// Token: 0x040009B0 RID: 2480
		private static readonly IntPtr NativeFieldInfoPtr_m_StyleSheet;

		// Token: 0x040009B1 RID: 2481
		private static readonly IntPtr NativeFieldInfoPtr_m_TextStyle;

		// Token: 0x040009B2 RID: 2482
		private static readonly IntPtr NativeFieldInfoPtr_m_TextStyleHashCode;

		// Token: 0x040009B3 RID: 2483
		private static readonly IntPtr NativeFieldInfoPtr_m_overrideHtmlColors;

		// Token: 0x040009B4 RID: 2484
		private static readonly IntPtr NativeFieldInfoPtr_m_faceColor;

		// Token: 0x040009B5 RID: 2485
		private static readonly IntPtr NativeFieldInfoPtr_m_outlineColor;

		// Token: 0x040009B6 RID: 2486
		private static readonly IntPtr NativeFieldInfoPtr_m_outlineWidth;

		// Token: 0x040009B7 RID: 2487
		private static readonly IntPtr NativeFieldInfoPtr_m_fontSize;

		// Token: 0x040009B8 RID: 2488
		private static readonly IntPtr NativeFieldInfoPtr_m_currentFontSize;

		// Token: 0x040009B9 RID: 2489
		private static readonly IntPtr NativeFieldInfoPtr_m_fontSizeBase;

		// Token: 0x040009BA RID: 2490
		private static readonly IntPtr NativeFieldInfoPtr_m_sizeStack;

		// Token: 0x040009BB RID: 2491
		private static readonly IntPtr NativeFieldInfoPtr_m_fontWeight;

		// Token: 0x040009BC RID: 2492
		private static readonly IntPtr NativeFieldInfoPtr_m_FontWeightInternal;

		// Token: 0x040009BD RID: 2493
		private static readonly IntPtr NativeFieldInfoPtr_m_FontWeightStack;

		// Token: 0x040009BE RID: 2494
		private static readonly IntPtr NativeFieldInfoPtr_m_enableAutoSizing;

		// Token: 0x040009BF RID: 2495
		private static readonly IntPtr NativeFieldInfoPtr_m_maxFontSize;

		// Token: 0x040009C0 RID: 2496
		private static readonly IntPtr NativeFieldInfoPtr_m_minFontSize;

		// Token: 0x040009C1 RID: 2497
		private static readonly IntPtr NativeFieldInfoPtr_m_AutoSizeIterationCount;

		// Token: 0x040009C2 RID: 2498
		private static readonly IntPtr NativeFieldInfoPtr_m_AutoSizeMaxIterationCount;

		// Token: 0x040009C3 RID: 2499
		private static readonly IntPtr NativeFieldInfoPtr_m_IsAutoSizePointSizeSet;

		// Token: 0x040009C4 RID: 2500
		private static readonly IntPtr NativeFieldInfoPtr_m_fontSizeMin;

		// Token: 0x040009C5 RID: 2501
		private static readonly IntPtr NativeFieldInfoPtr_m_fontSizeMax;

		// Token: 0x040009C6 RID: 2502
		private static readonly IntPtr NativeFieldInfoPtr_m_fontStyle;

		// Token: 0x040009C7 RID: 2503
		private static readonly IntPtr NativeFieldInfoPtr_m_FontStyleInternal;

		// Token: 0x040009C8 RID: 2504
		private static readonly IntPtr NativeFieldInfoPtr_m_fontStyleStack;

		// Token: 0x040009C9 RID: 2505
		private static readonly IntPtr NativeFieldInfoPtr_m_isUsingBold;

		// Token: 0x040009CA RID: 2506
		private static readonly IntPtr NativeFieldInfoPtr_m_HorizontalAlignment;

		// Token: 0x040009CB RID: 2507
		private static readonly IntPtr NativeFieldInfoPtr_m_VerticalAlignment;

		// Token: 0x040009CC RID: 2508
		private static readonly IntPtr NativeFieldInfoPtr_m_textAlignment;

		// Token: 0x040009CD RID: 2509
		private static readonly IntPtr NativeFieldInfoPtr_m_lineJustification;

		// Token: 0x040009CE RID: 2510
		private static readonly IntPtr NativeFieldInfoPtr_m_lineJustificationStack;

		// Token: 0x040009CF RID: 2511
		private static readonly IntPtr NativeFieldInfoPtr_m_textContainerLocalCorners;

		// Token: 0x040009D0 RID: 2512
		private static readonly IntPtr NativeFieldInfoPtr_m_characterSpacing;

		// Token: 0x040009D1 RID: 2513
		private static readonly IntPtr NativeFieldInfoPtr_m_cSpacing;

		// Token: 0x040009D2 RID: 2514
		private static readonly IntPtr NativeFieldInfoPtr_m_monoSpacing;

		// Token: 0x040009D3 RID: 2515
		private static readonly IntPtr NativeFieldInfoPtr_m_wordSpacing;

		// Token: 0x040009D4 RID: 2516
		private static readonly IntPtr NativeFieldInfoPtr_m_lineSpacing;

		// Token: 0x040009D5 RID: 2517
		private static readonly IntPtr NativeFieldInfoPtr_m_lineSpacingDelta;

		// Token: 0x040009D6 RID: 2518
		private static readonly IntPtr NativeFieldInfoPtr_m_lineHeight;

		// Token: 0x040009D7 RID: 2519
		private static readonly IntPtr NativeFieldInfoPtr_m_IsDrivenLineSpacing;

		// Token: 0x040009D8 RID: 2520
		private static readonly IntPtr NativeFieldInfoPtr_m_lineSpacingMax;

		// Token: 0x040009D9 RID: 2521
		private static readonly IntPtr NativeFieldInfoPtr_m_paragraphSpacing;

		// Token: 0x040009DA RID: 2522
		private static readonly IntPtr NativeFieldInfoPtr_m_charWidthMaxAdj;

		// Token: 0x040009DB RID: 2523
		private static readonly IntPtr NativeFieldInfoPtr_m_charWidthAdjDelta;

		// Token: 0x040009DC RID: 2524
		private static readonly IntPtr NativeFieldInfoPtr_m_enableWordWrapping;

		// Token: 0x040009DD RID: 2525
		private static readonly IntPtr NativeFieldInfoPtr_m_isCharacterWrappingEnabled;

		// Token: 0x040009DE RID: 2526
		private static readonly IntPtr NativeFieldInfoPtr_m_isNonBreakingSpace;

		// Token: 0x040009DF RID: 2527
		private static readonly IntPtr NativeFieldInfoPtr_m_isIgnoringAlignment;

		// Token: 0x040009E0 RID: 2528
		private static readonly IntPtr NativeFieldInfoPtr_m_wordWrappingRatios;

		// Token: 0x040009E1 RID: 2529
		private static readonly IntPtr NativeFieldInfoPtr_m_overflowMode;

		// Token: 0x040009E2 RID: 2530
		private static readonly IntPtr NativeFieldInfoPtr_m_firstOverflowCharacterIndex;

		// Token: 0x040009E3 RID: 2531
		private static readonly IntPtr NativeFieldInfoPtr_m_linkedTextComponent;

		// Token: 0x040009E4 RID: 2532
		private static readonly IntPtr NativeFieldInfoPtr_parentLinkedComponent;

		// Token: 0x040009E5 RID: 2533
		private static readonly IntPtr NativeFieldInfoPtr_m_isTextTruncated;

		// Token: 0x040009E6 RID: 2534
		private static readonly IntPtr NativeFieldInfoPtr_m_enableKerning;

		// Token: 0x040009E7 RID: 2535
		private static readonly IntPtr NativeFieldInfoPtr_m_GlyphHorizontalAdvanceAdjustment;

		// Token: 0x040009E8 RID: 2536
		private static readonly IntPtr NativeFieldInfoPtr_m_enableExtraPadding;

		// Token: 0x040009E9 RID: 2537
		private static readonly IntPtr NativeFieldInfoPtr_checkPaddingRequired;

		// Token: 0x040009EA RID: 2538
		private static readonly IntPtr NativeFieldInfoPtr_m_isRichText;

		// Token: 0x040009EB RID: 2539
		private static readonly IntPtr NativeFieldInfoPtr_m_parseCtrlCharacters;

		// Token: 0x040009EC RID: 2540
		private static readonly IntPtr NativeFieldInfoPtr_m_isOverlay;

		// Token: 0x040009ED RID: 2541
		private static readonly IntPtr NativeFieldInfoPtr_m_isOrthographic;

		// Token: 0x040009EE RID: 2542
		private static readonly IntPtr NativeFieldInfoPtr_m_isCullingEnabled;

		// Token: 0x040009EF RID: 2543
		private static readonly IntPtr NativeFieldInfoPtr_m_isMaskingEnabled;

		// Token: 0x040009F0 RID: 2544
		private static readonly IntPtr NativeFieldInfoPtr_isMaskUpdateRequired;

		// Token: 0x040009F1 RID: 2545
		private static readonly IntPtr NativeFieldInfoPtr_m_ignoreCulling;

		// Token: 0x040009F2 RID: 2546
		private static readonly IntPtr NativeFieldInfoPtr_m_horizontalMapping;

		// Token: 0x040009F3 RID: 2547
		private static readonly IntPtr NativeFieldInfoPtr_m_verticalMapping;

		// Token: 0x040009F4 RID: 2548
		private static readonly IntPtr NativeFieldInfoPtr_m_uvLineOffset;

		// Token: 0x040009F5 RID: 2549
		private static readonly IntPtr NativeFieldInfoPtr_m_renderMode;

		// Token: 0x040009F6 RID: 2550
		private static readonly IntPtr NativeFieldInfoPtr_m_geometrySortingOrder;

		// Token: 0x040009F7 RID: 2551
		private static readonly IntPtr NativeFieldInfoPtr_m_IsTextObjectScaleStatic;

		// Token: 0x040009F8 RID: 2552
		private static readonly IntPtr NativeFieldInfoPtr_m_VertexBufferAutoSizeReduction;

		// Token: 0x040009F9 RID: 2553
		private static readonly IntPtr NativeFieldInfoPtr_m_firstVisibleCharacter;

		// Token: 0x040009FA RID: 2554
		private static readonly IntPtr NativeFieldInfoPtr_m_maxVisibleCharacters;

		// Token: 0x040009FB RID: 2555
		private static readonly IntPtr NativeFieldInfoPtr_m_maxVisibleWords;

		// Token: 0x040009FC RID: 2556
		private static readonly IntPtr NativeFieldInfoPtr_m_maxVisibleLines;

		// Token: 0x040009FD RID: 2557
		private static readonly IntPtr NativeFieldInfoPtr_m_useMaxVisibleDescender;

		// Token: 0x040009FE RID: 2558
		private static readonly IntPtr NativeFieldInfoPtr_m_pageToDisplay;

		// Token: 0x040009FF RID: 2559
		private static readonly IntPtr NativeFieldInfoPtr_m_isNewPage;

		// Token: 0x04000A00 RID: 2560
		private static readonly IntPtr NativeFieldInfoPtr_m_margin;

		// Token: 0x04000A01 RID: 2561
		private static readonly IntPtr NativeFieldInfoPtr_m_marginLeft;

		// Token: 0x04000A02 RID: 2562
		private static readonly IntPtr NativeFieldInfoPtr_m_marginRight;

		// Token: 0x04000A03 RID: 2563
		private static readonly IntPtr NativeFieldInfoPtr_m_marginWidth;

		// Token: 0x04000A04 RID: 2564
		private static readonly IntPtr NativeFieldInfoPtr_m_marginHeight;

		// Token: 0x04000A05 RID: 2565
		private static readonly IntPtr NativeFieldInfoPtr_m_width;

		// Token: 0x04000A06 RID: 2566
		private static readonly IntPtr NativeFieldInfoPtr_m_textInfo;

		// Token: 0x04000A07 RID: 2567
		private static readonly IntPtr NativeFieldInfoPtr_m_havePropertiesChanged;

		// Token: 0x04000A08 RID: 2568
		private static readonly IntPtr NativeFieldInfoPtr_m_isUsingLegacyAnimationComponent;

		// Token: 0x04000A09 RID: 2569
		private static readonly IntPtr NativeFieldInfoPtr_m_transform;

		// Token: 0x04000A0A RID: 2570
		private static readonly IntPtr NativeFieldInfoPtr_m_rectTransform;

		// Token: 0x04000A0B RID: 2571
		private static readonly IntPtr NativeFieldInfoPtr_m_PreviousRectTransformSize;

		// Token: 0x04000A0C RID: 2572
		private static readonly IntPtr NativeFieldInfoPtr_m_PreviousPivotPosition;

		// Token: 0x04000A0D RID: 2573
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04000A0E RID: 2574
		private static readonly IntPtr NativeFieldInfoPtr_m_autoSizeTextContainer;

		// Token: 0x04000A0F RID: 2575
		private static readonly IntPtr NativeFieldInfoPtr_m_mesh;

		// Token: 0x04000A10 RID: 2576
		private static readonly IntPtr NativeFieldInfoPtr_m_isVolumetricText;

		// Token: 0x04000A11 RID: 2577
		private static readonly IntPtr NativeFieldInfoPtr_OnFontAssetRequest;

		// Token: 0x04000A12 RID: 2578
		private static readonly IntPtr NativeFieldInfoPtr_OnSpriteAssetRequest;

		// Token: 0x04000A13 RID: 2579
		private static readonly IntPtr NativeFieldInfoPtr_OnPreRenderText;

		// Token: 0x04000A14 RID: 2580
		private static readonly IntPtr NativeFieldInfoPtr_m_spriteAnimator;

		// Token: 0x04000A15 RID: 2581
		private static readonly IntPtr NativeFieldInfoPtr_m_flexibleHeight;

		// Token: 0x04000A16 RID: 2582
		private static readonly IntPtr NativeFieldInfoPtr_m_flexibleWidth;

		// Token: 0x04000A17 RID: 2583
		private static readonly IntPtr NativeFieldInfoPtr_m_minWidth;

		// Token: 0x04000A18 RID: 2584
		private static readonly IntPtr NativeFieldInfoPtr_m_minHeight;

		// Token: 0x04000A19 RID: 2585
		private static readonly IntPtr NativeFieldInfoPtr_m_maxWidth;

		// Token: 0x04000A1A RID: 2586
		private static readonly IntPtr NativeFieldInfoPtr_m_maxHeight;

		// Token: 0x04000A1B RID: 2587
		private static readonly IntPtr NativeFieldInfoPtr_m_LayoutElement;

		// Token: 0x04000A1C RID: 2588
		private static readonly IntPtr NativeFieldInfoPtr_m_preferredWidth;

		// Token: 0x04000A1D RID: 2589
		private static readonly IntPtr NativeFieldInfoPtr_m_renderedWidth;

		// Token: 0x04000A1E RID: 2590
		private static readonly IntPtr NativeFieldInfoPtr_m_isPreferredWidthDirty;

		// Token: 0x04000A1F RID: 2591
		private static readonly IntPtr NativeFieldInfoPtr_m_preferredHeight;

		// Token: 0x04000A20 RID: 2592
		private static readonly IntPtr NativeFieldInfoPtr_m_renderedHeight;

		// Token: 0x04000A21 RID: 2593
		private static readonly IntPtr NativeFieldInfoPtr_m_isPreferredHeightDirty;

		// Token: 0x04000A22 RID: 2594
		private static readonly IntPtr NativeFieldInfoPtr_m_isCalculatingPreferredValues;

		// Token: 0x04000A23 RID: 2595
		private static readonly IntPtr NativeFieldInfoPtr_m_layoutPriority;

		// Token: 0x04000A24 RID: 2596
		private static readonly IntPtr NativeFieldInfoPtr_m_isLayoutDirty;

		// Token: 0x04000A25 RID: 2597
		private static readonly IntPtr NativeFieldInfoPtr_m_isAwake;

		// Token: 0x04000A26 RID: 2598
		private static readonly IntPtr NativeFieldInfoPtr_m_isWaitingOnResourceLoad;

		// Token: 0x04000A27 RID: 2599
		private static readonly IntPtr NativeFieldInfoPtr_m_inputSource;

		// Token: 0x04000A28 RID: 2600
		private static readonly IntPtr NativeFieldInfoPtr_m_fontScaleMultiplier;

		// Token: 0x04000A29 RID: 2601
		private static readonly IntPtr NativeFieldInfoPtr_m_htmlTag;

		// Token: 0x04000A2A RID: 2602
		private static readonly IntPtr NativeFieldInfoPtr_m_xmlAttribute;

		// Token: 0x04000A2B RID: 2603
		private static readonly IntPtr NativeFieldInfoPtr_m_attributeParameterValues;

		// Token: 0x04000A2C RID: 2604
		private static readonly IntPtr NativeFieldInfoPtr_tag_LineIndent;

		// Token: 0x04000A2D RID: 2605
		private static readonly IntPtr NativeFieldInfoPtr_tag_Indent;

		// Token: 0x04000A2E RID: 2606
		private static readonly IntPtr NativeFieldInfoPtr_m_indentStack;

		// Token: 0x04000A2F RID: 2607
		private static readonly IntPtr NativeFieldInfoPtr_tag_NoParsing;

		// Token: 0x04000A30 RID: 2608
		private static readonly IntPtr NativeFieldInfoPtr_m_isParsingText;

		// Token: 0x04000A31 RID: 2609
		private static readonly IntPtr NativeFieldInfoPtr_m_FXMatrix;

		// Token: 0x04000A32 RID: 2610
		private static readonly IntPtr NativeFieldInfoPtr_m_isFXMatrixSet;

		// Token: 0x04000A33 RID: 2611
		private static readonly IntPtr NativeFieldInfoPtr_m_TextProcessingArray;

		// Token: 0x04000A34 RID: 2612
		private static readonly IntPtr NativeFieldInfoPtr_m_InternalTextProcessingArraySize;

		// Token: 0x04000A35 RID: 2613
		private static readonly IntPtr NativeFieldInfoPtr_m_internalCharacterInfo;

		// Token: 0x04000A36 RID: 2614
		private static readonly IntPtr NativeFieldInfoPtr_m_totalCharacterCount;

		// Token: 0x04000A37 RID: 2615
		private static readonly IntPtr NativeFieldInfoPtr_m_SavedWordWrapState;

		// Token: 0x04000A38 RID: 2616
		private static readonly IntPtr NativeFieldInfoPtr_m_SavedLineState;

		// Token: 0x04000A39 RID: 2617
		private static readonly IntPtr NativeFieldInfoPtr_m_SavedEllipsisState;

		// Token: 0x04000A3A RID: 2618
		private static readonly IntPtr NativeFieldInfoPtr_m_SavedLastValidState;

		// Token: 0x04000A3B RID: 2619
		private static readonly IntPtr NativeFieldInfoPtr_m_SavedSoftLineBreakState;

		// Token: 0x04000A3C RID: 2620
		private static readonly IntPtr NativeFieldInfoPtr_m_EllipsisInsertionCandidateStack;

		// Token: 0x04000A3D RID: 2621
		private static readonly IntPtr NativeFieldInfoPtr_m_characterCount;

		// Token: 0x04000A3E RID: 2622
		private static readonly IntPtr NativeFieldInfoPtr_m_firstCharacterOfLine;

		// Token: 0x04000A3F RID: 2623
		private static readonly IntPtr NativeFieldInfoPtr_m_firstVisibleCharacterOfLine;

		// Token: 0x04000A40 RID: 2624
		private static readonly IntPtr NativeFieldInfoPtr_m_lastCharacterOfLine;

		// Token: 0x04000A41 RID: 2625
		private static readonly IntPtr NativeFieldInfoPtr_m_lastVisibleCharacterOfLine;

		// Token: 0x04000A42 RID: 2626
		private static readonly IntPtr NativeFieldInfoPtr_m_lineNumber;

		// Token: 0x04000A43 RID: 2627
		private static readonly IntPtr NativeFieldInfoPtr_m_lineVisibleCharacterCount;

		// Token: 0x04000A44 RID: 2628
		private static readonly IntPtr NativeFieldInfoPtr_m_pageNumber;

		// Token: 0x04000A45 RID: 2629
		private static readonly IntPtr NativeFieldInfoPtr_m_PageAscender;

		// Token: 0x04000A46 RID: 2630
		private static readonly IntPtr NativeFieldInfoPtr_m_maxTextAscender;

		// Token: 0x04000A47 RID: 2631
		private static readonly IntPtr NativeFieldInfoPtr_m_maxCapHeight;

		// Token: 0x04000A48 RID: 2632
		private static readonly IntPtr NativeFieldInfoPtr_m_ElementAscender;

		// Token: 0x04000A49 RID: 2633
		private static readonly IntPtr NativeFieldInfoPtr_m_ElementDescender;

		// Token: 0x04000A4A RID: 2634
		private static readonly IntPtr NativeFieldInfoPtr_m_maxLineAscender;

		// Token: 0x04000A4B RID: 2635
		private static readonly IntPtr NativeFieldInfoPtr_m_maxLineDescender;

		// Token: 0x04000A4C RID: 2636
		private static readonly IntPtr NativeFieldInfoPtr_m_startOfLineAscender;

		// Token: 0x04000A4D RID: 2637
		private static readonly IntPtr NativeFieldInfoPtr_m_startOfLineDescender;

		// Token: 0x04000A4E RID: 2638
		private static readonly IntPtr NativeFieldInfoPtr_m_lineOffset;

		// Token: 0x04000A4F RID: 2639
		private static readonly IntPtr NativeFieldInfoPtr_m_meshExtents;

		// Token: 0x04000A50 RID: 2640
		private static readonly IntPtr NativeFieldInfoPtr_m_htmlColor;

		// Token: 0x04000A51 RID: 2641
		private static readonly IntPtr NativeFieldInfoPtr_m_colorStack;

		// Token: 0x04000A52 RID: 2642
		private static readonly IntPtr NativeFieldInfoPtr_m_underlineColorStack;

		// Token: 0x04000A53 RID: 2643
		private static readonly IntPtr NativeFieldInfoPtr_m_strikethroughColorStack;

		// Token: 0x04000A54 RID: 2644
		private static readonly IntPtr NativeFieldInfoPtr_m_HighlightStateStack;

		// Token: 0x04000A55 RID: 2645
		private static readonly IntPtr NativeFieldInfoPtr_m_colorGradientPreset;

		// Token: 0x04000A56 RID: 2646
		private static readonly IntPtr NativeFieldInfoPtr_m_colorGradientStack;

		// Token: 0x04000A57 RID: 2647
		private static readonly IntPtr NativeFieldInfoPtr_m_colorGradientPresetIsTinted;

		// Token: 0x04000A58 RID: 2648
		private static readonly IntPtr NativeFieldInfoPtr_m_tabSpacing;

		// Token: 0x04000A59 RID: 2649
		private static readonly IntPtr NativeFieldInfoPtr_m_spacing;

		// Token: 0x04000A5A RID: 2650
		private static readonly IntPtr NativeFieldInfoPtr_m_TextStyleStacks;

		// Token: 0x04000A5B RID: 2651
		private static readonly IntPtr NativeFieldInfoPtr_m_TextStyleStackDepth;

		// Token: 0x04000A5C RID: 2652
		private static readonly IntPtr NativeFieldInfoPtr_m_ItalicAngleStack;

		// Token: 0x04000A5D RID: 2653
		private static readonly IntPtr NativeFieldInfoPtr_m_ItalicAngle;

		// Token: 0x04000A5E RID: 2654
		private static readonly IntPtr NativeFieldInfoPtr_m_actionStack;

		// Token: 0x04000A5F RID: 2655
		private static readonly IntPtr NativeFieldInfoPtr_m_padding;

		// Token: 0x04000A60 RID: 2656
		private static readonly IntPtr NativeFieldInfoPtr_m_baselineOffset;

		// Token: 0x04000A61 RID: 2657
		private static readonly IntPtr NativeFieldInfoPtr_m_baselineOffsetStack;

		// Token: 0x04000A62 RID: 2658
		private static readonly IntPtr NativeFieldInfoPtr_m_xAdvance;

		// Token: 0x04000A63 RID: 2659
		private static readonly IntPtr NativeFieldInfoPtr_m_textElementType;

		// Token: 0x04000A64 RID: 2660
		private static readonly IntPtr NativeFieldInfoPtr_m_cached_TextElement;

		// Token: 0x04000A65 RID: 2661
		private static readonly IntPtr NativeFieldInfoPtr_m_Ellipsis;

		// Token: 0x04000A66 RID: 2662
		private static readonly IntPtr NativeFieldInfoPtr_m_Underline;

		// Token: 0x04000A67 RID: 2663
		private static readonly IntPtr NativeFieldInfoPtr_m_defaultSpriteAsset;

		// Token: 0x04000A68 RID: 2664
		private static readonly IntPtr NativeFieldInfoPtr_m_currentSpriteAsset;

		// Token: 0x04000A69 RID: 2665
		private static readonly IntPtr NativeFieldInfoPtr_m_spriteCount;

		// Token: 0x04000A6A RID: 2666
		private static readonly IntPtr NativeFieldInfoPtr_m_spriteIndex;

		// Token: 0x04000A6B RID: 2667
		private static readonly IntPtr NativeFieldInfoPtr_m_spriteAnimationID;

		// Token: 0x04000A6C RID: 2668
		private static readonly IntPtr NativeFieldInfoPtr_k_ParseTextMarker;

		// Token: 0x04000A6D RID: 2669
		private static readonly IntPtr NativeFieldInfoPtr_k_InsertNewLineMarker;

		// Token: 0x04000A6E RID: 2670
		private static readonly IntPtr NativeFieldInfoPtr_m_ignoreActiveState;

		// Token: 0x04000A6F RID: 2671
		private static readonly IntPtr NativeFieldInfoPtr_m_TextBackingArray;

		// Token: 0x04000A70 RID: 2672
		private static readonly IntPtr NativeFieldInfoPtr_k_Power;

		// Token: 0x04000A71 RID: 2673
		private static readonly IntPtr NativeFieldInfoPtr_k_LargePositiveVector2;

		// Token: 0x04000A72 RID: 2674
		private static readonly IntPtr NativeFieldInfoPtr_k_LargeNegativeVector2;

		// Token: 0x04000A73 RID: 2675
		private static readonly IntPtr NativeFieldInfoPtr_k_LargePositiveFloat;

		// Token: 0x04000A74 RID: 2676
		private static readonly IntPtr NativeFieldInfoPtr_k_LargeNegativeFloat;

		// Token: 0x04000A75 RID: 2677
		private static readonly IntPtr NativeFieldInfoPtr_k_LargePositiveInt;

		// Token: 0x04000A76 RID: 2678
		private static readonly IntPtr NativeFieldInfoPtr_k_LargeNegativeInt;

		// Token: 0x04000A77 RID: 2679
		private static readonly IntPtr NativeMethodInfoPtr_get_text_Public_Virtual_New_get_String_0;

		// Token: 0x04000A78 RID: 2680
		private static readonly IntPtr NativeMethodInfoPtr_set_text_Public_Virtual_New_set_Void_String_0;

		// Token: 0x04000A79 RID: 2681
		private static readonly IntPtr NativeMethodInfoPtr_get_textPreprocessor_Public_get_ITextPreprocessor_0;

		// Token: 0x04000A7A RID: 2682
		private static readonly IntPtr NativeMethodInfoPtr_set_textPreprocessor_Public_set_Void_ITextPreprocessor_0;

		// Token: 0x04000A7B RID: 2683
		private static readonly IntPtr NativeMethodInfoPtr_get_isRightToLeftText_Public_get_Boolean_0;

		// Token: 0x04000A7C RID: 2684
		private static readonly IntPtr NativeMethodInfoPtr_set_isRightToLeftText_Public_set_Void_Boolean_0;

		// Token: 0x04000A7D RID: 2685
		private static readonly IntPtr NativeMethodInfoPtr_get_font_Public_get_TMP_FontAsset_0;

		// Token: 0x04000A7E RID: 2686
		private static readonly IntPtr NativeMethodInfoPtr_set_font_Public_set_Void_TMP_FontAsset_0;

		// Token: 0x04000A7F RID: 2687
		private static readonly IntPtr NativeMethodInfoPtr_get_fontSharedMaterial_Public_Virtual_New_get_Material_0;

		// Token: 0x04000A80 RID: 2688
		private static readonly IntPtr NativeMethodInfoPtr_set_fontSharedMaterial_Public_Virtual_New_set_Void_Material_0;

		// Token: 0x04000A81 RID: 2689
		private static readonly IntPtr NativeMethodInfoPtr_get_fontSharedMaterials_Public_Virtual_New_get_Il2CppReferenceArray_1_Material_0;

		// Token: 0x04000A82 RID: 2690
		private static readonly IntPtr NativeMethodInfoPtr_set_fontSharedMaterials_Public_Virtual_New_set_Void_Il2CppReferenceArray_1_Material_0;

		// Token: 0x04000A83 RID: 2691
		private static readonly IntPtr NativeMethodInfoPtr_get_fontMaterial_Public_get_Material_0;

		// Token: 0x04000A84 RID: 2692
		private static readonly IntPtr NativeMethodInfoPtr_set_fontMaterial_Public_set_Void_Material_0;

		// Token: 0x04000A85 RID: 2693
		private static readonly IntPtr NativeMethodInfoPtr_get_fontMaterials_Public_Virtual_New_get_Il2CppReferenceArray_1_Material_0;

		// Token: 0x04000A86 RID: 2694
		private static readonly IntPtr NativeMethodInfoPtr_set_fontMaterials_Public_Virtual_New_set_Void_Il2CppReferenceArray_1_Material_0;

		// Token: 0x04000A87 RID: 2695
		private static readonly IntPtr NativeMethodInfoPtr_get_color_Public_Virtual_get_Color_0;

		// Token: 0x04000A88 RID: 2696
		private static readonly IntPtr NativeMethodInfoPtr_set_color_Public_Virtual_set_Void_Color_0;

		// Token: 0x04000A89 RID: 2697
		private static readonly IntPtr NativeMethodInfoPtr_get_alpha_Public_get_Single_0;

		// Token: 0x04000A8A RID: 2698
		private static readonly IntPtr NativeMethodInfoPtr_set_alpha_Public_set_Void_Single_0;

		// Token: 0x04000A8B RID: 2699
		private static readonly IntPtr NativeMethodInfoPtr_get_enableVertexGradient_Public_get_Boolean_0;

		// Token: 0x04000A8C RID: 2700
		private static readonly IntPtr NativeMethodInfoPtr_set_enableVertexGradient_Public_set_Void_Boolean_0;

		// Token: 0x04000A8D RID: 2701
		private static readonly IntPtr NativeMethodInfoPtr_get_colorGradient_Public_get_VertexGradient_0;

		// Token: 0x04000A8E RID: 2702
		private static readonly IntPtr NativeMethodInfoPtr_set_colorGradient_Public_set_Void_VertexGradient_0;

		// Token: 0x04000A8F RID: 2703
		private static readonly IntPtr NativeMethodInfoPtr_get_colorGradientPreset_Public_get_TMP_ColorGradient_0;

		// Token: 0x04000A90 RID: 2704
		private static readonly IntPtr NativeMethodInfoPtr_set_colorGradientPreset_Public_set_Void_TMP_ColorGradient_0;

		// Token: 0x04000A91 RID: 2705
		private static readonly IntPtr NativeMethodInfoPtr_get_spriteAsset_Public_get_TMP_SpriteAsset_0;

		// Token: 0x04000A92 RID: 2706
		private static readonly IntPtr NativeMethodInfoPtr_set_spriteAsset_Public_set_Void_TMP_SpriteAsset_0;

		// Token: 0x04000A93 RID: 2707
		private static readonly IntPtr NativeMethodInfoPtr_get_tintAllSprites_Public_get_Boolean_0;

		// Token: 0x04000A94 RID: 2708
		private static readonly IntPtr NativeMethodInfoPtr_set_tintAllSprites_Public_set_Void_Boolean_0;

		// Token: 0x04000A95 RID: 2709
		private static readonly IntPtr NativeMethodInfoPtr_get_styleSheet_Public_get_TMP_StyleSheet_0;

		// Token: 0x04000A96 RID: 2710
		private static readonly IntPtr NativeMethodInfoPtr_set_styleSheet_Public_set_Void_TMP_StyleSheet_0;

		// Token: 0x04000A97 RID: 2711
		private static readonly IntPtr NativeMethodInfoPtr_get_textStyle_Public_get_TMP_Style_0;

		// Token: 0x04000A98 RID: 2712
		private static readonly IntPtr NativeMethodInfoPtr_set_textStyle_Public_set_Void_TMP_Style_0;

		// Token: 0x04000A99 RID: 2713
		private static readonly IntPtr NativeMethodInfoPtr_get_overrideColorTags_Public_get_Boolean_0;

		// Token: 0x04000A9A RID: 2714
		private static readonly IntPtr NativeMethodInfoPtr_set_overrideColorTags_Public_set_Void_Boolean_0;

		// Token: 0x04000A9B RID: 2715
		private static readonly IntPtr NativeMethodInfoPtr_get_faceColor_Public_get_Color32_0;

		// Token: 0x04000A9C RID: 2716
		private static readonly IntPtr NativeMethodInfoPtr_set_faceColor_Public_set_Void_Color32_0;

		// Token: 0x04000A9D RID: 2717
		private static readonly IntPtr NativeMethodInfoPtr_get_outlineColor_Public_get_Color32_0;

		// Token: 0x04000A9E RID: 2718
		private static readonly IntPtr NativeMethodInfoPtr_set_outlineColor_Public_set_Void_Color32_0;

		// Token: 0x04000A9F RID: 2719
		private static readonly IntPtr NativeMethodInfoPtr_get_outlineWidth_Public_get_Single_0;

		// Token: 0x04000AA0 RID: 2720
		private static readonly IntPtr NativeMethodInfoPtr_set_outlineWidth_Public_set_Void_Single_0;

		// Token: 0x04000AA1 RID: 2721
		private static readonly IntPtr NativeMethodInfoPtr_get_fontSize_Public_get_Single_0;

		// Token: 0x04000AA2 RID: 2722
		private static readonly IntPtr NativeMethodInfoPtr_set_fontSize_Public_set_Void_Single_0;

		// Token: 0x04000AA3 RID: 2723
		private static readonly IntPtr NativeMethodInfoPtr_get_fontWeight_Public_get_FontWeight_0;

		// Token: 0x04000AA4 RID: 2724
		private static readonly IntPtr NativeMethodInfoPtr_set_fontWeight_Public_set_Void_FontWeight_0;

		// Token: 0x04000AA5 RID: 2725
		private static readonly IntPtr NativeMethodInfoPtr_get_pixelsPerUnit_Public_get_Single_0;

		// Token: 0x04000AA6 RID: 2726
		private static readonly IntPtr NativeMethodInfoPtr_get_enableAutoSizing_Public_get_Boolean_0;

		// Token: 0x04000AA7 RID: 2727
		private static readonly IntPtr NativeMethodInfoPtr_set_enableAutoSizing_Public_set_Void_Boolean_0;

		// Token: 0x04000AA8 RID: 2728
		private static readonly IntPtr NativeMethodInfoPtr_get_fontSizeMin_Public_get_Single_0;

		// Token: 0x04000AA9 RID: 2729
		private static readonly IntPtr NativeMethodInfoPtr_set_fontSizeMin_Public_set_Void_Single_0;

		// Token: 0x04000AAA RID: 2730
		private static readonly IntPtr NativeMethodInfoPtr_get_fontSizeMax_Public_get_Single_0;

		// Token: 0x04000AAB RID: 2731
		private static readonly IntPtr NativeMethodInfoPtr_set_fontSizeMax_Public_set_Void_Single_0;

		// Token: 0x04000AAC RID: 2732
		private static readonly IntPtr NativeMethodInfoPtr_get_fontStyle_Public_get_FontStyles_0;

		// Token: 0x04000AAD RID: 2733
		private static readonly IntPtr NativeMethodInfoPtr_set_fontStyle_Public_set_Void_FontStyles_0;

		// Token: 0x04000AAE RID: 2734
		private static readonly IntPtr NativeMethodInfoPtr_get_isUsingBold_Public_get_Boolean_0;

		// Token: 0x04000AAF RID: 2735
		private static readonly IntPtr NativeMethodInfoPtr_get_horizontalAlignment_Public_get_HorizontalAlignmentOptions_0;

		// Token: 0x04000AB0 RID: 2736
		private static readonly IntPtr NativeMethodInfoPtr_set_horizontalAlignment_Public_set_Void_HorizontalAlignmentOptions_0;

		// Token: 0x04000AB1 RID: 2737
		private static readonly IntPtr NativeMethodInfoPtr_get_verticalAlignment_Public_get_VerticalAlignmentOptions_0;

		// Token: 0x04000AB2 RID: 2738
		private static readonly IntPtr NativeMethodInfoPtr_set_verticalAlignment_Public_set_Void_VerticalAlignmentOptions_0;

		// Token: 0x04000AB3 RID: 2739
		private static readonly IntPtr NativeMethodInfoPtr_get_alignment_Public_get_TextAlignmentOptions_0;

		// Token: 0x04000AB4 RID: 2740
		private static readonly IntPtr NativeMethodInfoPtr_set_alignment_Public_set_Void_TextAlignmentOptions_0;

		// Token: 0x04000AB5 RID: 2741
		private static readonly IntPtr NativeMethodInfoPtr_get_characterSpacing_Public_get_Single_0;

		// Token: 0x04000AB6 RID: 2742
		private static readonly IntPtr NativeMethodInfoPtr_set_characterSpacing_Public_set_Void_Single_0;

		// Token: 0x04000AB7 RID: 2743
		private static readonly IntPtr NativeMethodInfoPtr_get_wordSpacing_Public_get_Single_0;

		// Token: 0x04000AB8 RID: 2744
		private static readonly IntPtr NativeMethodInfoPtr_set_wordSpacing_Public_set_Void_Single_0;

		// Token: 0x04000AB9 RID: 2745
		private static readonly IntPtr NativeMethodInfoPtr_get_lineSpacing_Public_get_Single_0;

		// Token: 0x04000ABA RID: 2746
		private static readonly IntPtr NativeMethodInfoPtr_set_lineSpacing_Public_set_Void_Single_0;

		// Token: 0x04000ABB RID: 2747
		private static readonly IntPtr NativeMethodInfoPtr_get_lineSpacingAdjustment_Public_get_Single_0;

		// Token: 0x04000ABC RID: 2748
		private static readonly IntPtr NativeMethodInfoPtr_set_lineSpacingAdjustment_Public_set_Void_Single_0;

		// Token: 0x04000ABD RID: 2749
		private static readonly IntPtr NativeMethodInfoPtr_get_paragraphSpacing_Public_get_Single_0;

		// Token: 0x04000ABE RID: 2750
		private static readonly IntPtr NativeMethodInfoPtr_set_paragraphSpacing_Public_set_Void_Single_0;

		// Token: 0x04000ABF RID: 2751
		private static readonly IntPtr NativeMethodInfoPtr_get_characterWidthAdjustment_Public_get_Single_0;

		// Token: 0x04000AC0 RID: 2752
		private static readonly IntPtr NativeMethodInfoPtr_set_characterWidthAdjustment_Public_set_Void_Single_0;

		// Token: 0x04000AC1 RID: 2753
		private static readonly IntPtr NativeMethodInfoPtr_get_enableWordWrapping_Public_get_Boolean_0;

		// Token: 0x04000AC2 RID: 2754
		private static readonly IntPtr NativeMethodInfoPtr_set_enableWordWrapping_Public_set_Void_Boolean_0;

		// Token: 0x04000AC3 RID: 2755
		private static readonly IntPtr NativeMethodInfoPtr_get_wordWrappingRatios_Public_get_Single_0;

		// Token: 0x04000AC4 RID: 2756
		private static readonly IntPtr NativeMethodInfoPtr_set_wordWrappingRatios_Public_set_Void_Single_0;

		// Token: 0x04000AC5 RID: 2757
		private static readonly IntPtr NativeMethodInfoPtr_get_overflowMode_Public_get_TextOverflowModes_0;

		// Token: 0x04000AC6 RID: 2758
		private static readonly IntPtr NativeMethodInfoPtr_set_overflowMode_Public_set_Void_TextOverflowModes_0;

		// Token: 0x04000AC7 RID: 2759
		private static readonly IntPtr NativeMethodInfoPtr_get_isTextOverflowing_Public_get_Boolean_0;

		// Token: 0x04000AC8 RID: 2760
		private static readonly IntPtr NativeMethodInfoPtr_get_firstOverflowCharacterIndex_Public_get_Int32_0;

		// Token: 0x04000AC9 RID: 2761
		private static readonly IntPtr NativeMethodInfoPtr_get_linkedTextComponent_Public_get_TMP_Text_0;

		// Token: 0x04000ACA RID: 2762
		private static readonly IntPtr NativeMethodInfoPtr_set_linkedTextComponent_Public_set_Void_TMP_Text_0;

		// Token: 0x04000ACB RID: 2763
		private static readonly IntPtr NativeMethodInfoPtr_get_isTextTruncated_Public_get_Boolean_0;

		// Token: 0x04000ACC RID: 2764
		private static readonly IntPtr NativeMethodInfoPtr_get_enableKerning_Public_get_Boolean_0;

		// Token: 0x04000ACD RID: 2765
		private static readonly IntPtr NativeMethodInfoPtr_set_enableKerning_Public_set_Void_Boolean_0;

		// Token: 0x04000ACE RID: 2766
		private static readonly IntPtr NativeMethodInfoPtr_get_extraPadding_Public_get_Boolean_0;

		// Token: 0x04000ACF RID: 2767
		private static readonly IntPtr NativeMethodInfoPtr_set_extraPadding_Public_set_Void_Boolean_0;

		// Token: 0x04000AD0 RID: 2768
		private static readonly IntPtr NativeMethodInfoPtr_get_richText_Public_get_Boolean_0;

		// Token: 0x04000AD1 RID: 2769
		private static readonly IntPtr NativeMethodInfoPtr_set_richText_Public_set_Void_Boolean_0;

		// Token: 0x04000AD2 RID: 2770
		private static readonly IntPtr NativeMethodInfoPtr_get_parseCtrlCharacters_Public_get_Boolean_0;

		// Token: 0x04000AD3 RID: 2771
		private static readonly IntPtr NativeMethodInfoPtr_set_parseCtrlCharacters_Public_set_Void_Boolean_0;

		// Token: 0x04000AD4 RID: 2772
		private static readonly IntPtr NativeMethodInfoPtr_get_isOverlay_Public_get_Boolean_0;

		// Token: 0x04000AD5 RID: 2773
		private static readonly IntPtr NativeMethodInfoPtr_set_isOverlay_Public_set_Void_Boolean_0;

		// Token: 0x04000AD6 RID: 2774
		private static readonly IntPtr NativeMethodInfoPtr_get_isOrthographic_Public_get_Boolean_0;

		// Token: 0x04000AD7 RID: 2775
		private static readonly IntPtr NativeMethodInfoPtr_set_isOrthographic_Public_set_Void_Boolean_0;

		// Token: 0x04000AD8 RID: 2776
		private static readonly IntPtr NativeMethodInfoPtr_get_enableCulling_Public_get_Boolean_0;

		// Token: 0x04000AD9 RID: 2777
		private static readonly IntPtr NativeMethodInfoPtr_set_enableCulling_Public_set_Void_Boolean_0;

		// Token: 0x04000ADA RID: 2778
		private static readonly IntPtr NativeMethodInfoPtr_get_ignoreVisibility_Public_get_Boolean_0;

		// Token: 0x04000ADB RID: 2779
		private static readonly IntPtr NativeMethodInfoPtr_set_ignoreVisibility_Public_set_Void_Boolean_0;

		// Token: 0x04000ADC RID: 2780
		private static readonly IntPtr NativeMethodInfoPtr_get_horizontalMapping_Public_get_TextureMappingOptions_0;

		// Token: 0x04000ADD RID: 2781
		private static readonly IntPtr NativeMethodInfoPtr_set_horizontalMapping_Public_set_Void_TextureMappingOptions_0;

		// Token: 0x04000ADE RID: 2782
		private static readonly IntPtr NativeMethodInfoPtr_get_verticalMapping_Public_get_TextureMappingOptions_0;

		// Token: 0x04000ADF RID: 2783
		private static readonly IntPtr NativeMethodInfoPtr_set_verticalMapping_Public_set_Void_TextureMappingOptions_0;

		// Token: 0x04000AE0 RID: 2784
		private static readonly IntPtr NativeMethodInfoPtr_get_mappingUvLineOffset_Public_get_Single_0;

		// Token: 0x04000AE1 RID: 2785
		private static readonly IntPtr NativeMethodInfoPtr_set_mappingUvLineOffset_Public_set_Void_Single_0;

		// Token: 0x04000AE2 RID: 2786
		private static readonly IntPtr NativeMethodInfoPtr_get_renderMode_Public_get_TextRenderFlags_0;

		// Token: 0x04000AE3 RID: 2787
		private static readonly IntPtr NativeMethodInfoPtr_set_renderMode_Public_set_Void_TextRenderFlags_0;

		// Token: 0x04000AE4 RID: 2788
		private static readonly IntPtr NativeMethodInfoPtr_get_geometrySortingOrder_Public_get_VertexSortingOrder_0;

		// Token: 0x04000AE5 RID: 2789
		private static readonly IntPtr NativeMethodInfoPtr_set_geometrySortingOrder_Public_set_Void_VertexSortingOrder_0;

		// Token: 0x04000AE6 RID: 2790
		private static readonly IntPtr NativeMethodInfoPtr_get_isTextObjectScaleStatic_Public_get_Boolean_0;

		// Token: 0x04000AE7 RID: 2791
		private static readonly IntPtr NativeMethodInfoPtr_set_isTextObjectScaleStatic_Public_set_Void_Boolean_0;

		// Token: 0x04000AE8 RID: 2792
		private static readonly IntPtr NativeMethodInfoPtr_get_vertexBufferAutoSizeReduction_Public_get_Boolean_0;

		// Token: 0x04000AE9 RID: 2793
		private static readonly IntPtr NativeMethodInfoPtr_set_vertexBufferAutoSizeReduction_Public_set_Void_Boolean_0;

		// Token: 0x04000AEA RID: 2794
		private static readonly IntPtr NativeMethodInfoPtr_get_firstVisibleCharacter_Public_get_Int32_0;

		// Token: 0x04000AEB RID: 2795
		private static readonly IntPtr NativeMethodInfoPtr_set_firstVisibleCharacter_Public_set_Void_Int32_0;

		// Token: 0x04000AEC RID: 2796
		private static readonly IntPtr NativeMethodInfoPtr_get_maxVisibleCharacters_Public_get_Int32_0;

		// Token: 0x04000AED RID: 2797
		private static readonly IntPtr NativeMethodInfoPtr_set_maxVisibleCharacters_Public_set_Void_Int32_0;

		// Token: 0x04000AEE RID: 2798
		private static readonly IntPtr NativeMethodInfoPtr_get_maxVisibleWords_Public_get_Int32_0;

		// Token: 0x04000AEF RID: 2799
		private static readonly IntPtr NativeMethodInfoPtr_set_maxVisibleWords_Public_set_Void_Int32_0;

		// Token: 0x04000AF0 RID: 2800
		private static readonly IntPtr NativeMethodInfoPtr_get_maxVisibleLines_Public_get_Int32_0;

		// Token: 0x04000AF1 RID: 2801
		private static readonly IntPtr NativeMethodInfoPtr_set_maxVisibleLines_Public_set_Void_Int32_0;

		// Token: 0x04000AF2 RID: 2802
		private static readonly IntPtr NativeMethodInfoPtr_get_useMaxVisibleDescender_Public_get_Boolean_0;

		// Token: 0x04000AF3 RID: 2803
		private static readonly IntPtr NativeMethodInfoPtr_set_useMaxVisibleDescender_Public_set_Void_Boolean_0;

		// Token: 0x04000AF4 RID: 2804
		private static readonly IntPtr NativeMethodInfoPtr_get_pageToDisplay_Public_get_Int32_0;

		// Token: 0x04000AF5 RID: 2805
		private static readonly IntPtr NativeMethodInfoPtr_set_pageToDisplay_Public_set_Void_Int32_0;

		// Token: 0x04000AF6 RID: 2806
		private static readonly IntPtr NativeMethodInfoPtr_get_margin_Public_Virtual_New_get_Vector4_0;

		// Token: 0x04000AF7 RID: 2807
		private static readonly IntPtr NativeMethodInfoPtr_set_margin_Public_Virtual_New_set_Void_Vector4_0;

		// Token: 0x04000AF8 RID: 2808
		private static readonly IntPtr NativeMethodInfoPtr_get_textInfo_Public_get_TMP_TextInfo_0;

		// Token: 0x04000AF9 RID: 2809
		private static readonly IntPtr NativeMethodInfoPtr_get_havePropertiesChanged_Public_get_Boolean_0;

		// Token: 0x04000AFA RID: 2810
		private static readonly IntPtr NativeMethodInfoPtr_set_havePropertiesChanged_Public_set_Void_Boolean_0;

		// Token: 0x04000AFB RID: 2811
		private static readonly IntPtr NativeMethodInfoPtr_get_isUsingLegacyAnimationComponent_Public_get_Boolean_0;

		// Token: 0x04000AFC RID: 2812
		private static readonly IntPtr NativeMethodInfoPtr_set_isUsingLegacyAnimationComponent_Public_set_Void_Boolean_0;

		// Token: 0x04000AFD RID: 2813
		private static readonly IntPtr NativeMethodInfoPtr_get_transform_Public_get_Transform_0;

		// Token: 0x04000AFE RID: 2814
		private static readonly IntPtr NativeMethodInfoPtr_get_rectTransform_Public_get_RectTransform_0;

		// Token: 0x04000AFF RID: 2815
		private static readonly IntPtr NativeMethodInfoPtr_get_autoSizeTextContainer_Public_Virtual_New_get_Boolean_0;

		// Token: 0x04000B00 RID: 2816
		private static readonly IntPtr NativeMethodInfoPtr_set_autoSizeTextContainer_Public_Virtual_New_set_Void_Boolean_0;

		// Token: 0x04000B01 RID: 2817
		private static readonly IntPtr NativeMethodInfoPtr_get_mesh_Public_Virtual_New_get_Mesh_0;

		// Token: 0x04000B02 RID: 2818
		private static readonly IntPtr NativeMethodInfoPtr_get_isVolumetricText_Public_get_Boolean_0;

		// Token: 0x04000B03 RID: 2819
		private static readonly IntPtr NativeMethodInfoPtr_set_isVolumetricText_Public_set_Void_Boolean_0;

		// Token: 0x04000B04 RID: 2820
		private static readonly IntPtr NativeMethodInfoPtr_get_bounds_Public_get_Bounds_0;

		// Token: 0x04000B05 RID: 2821
		private static readonly IntPtr NativeMethodInfoPtr_get_textBounds_Public_get_Bounds_0;

		// Token: 0x04000B06 RID: 2822
		private static readonly IntPtr NativeMethodInfoPtr_add_OnFontAssetRequest_Public_Static_add_Void_Func_3_Int32_String_TMP_FontAsset_0;

		// Token: 0x04000B07 RID: 2823
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnFontAssetRequest_Public_Static_rem_Void_Func_3_Int32_String_TMP_FontAsset_0;

		// Token: 0x04000B08 RID: 2824
		private static readonly IntPtr NativeMethodInfoPtr_add_OnSpriteAssetRequest_Public_Static_add_Void_Func_3_Int32_String_TMP_SpriteAsset_0;

		// Token: 0x04000B09 RID: 2825
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnSpriteAssetRequest_Public_Static_rem_Void_Func_3_Int32_String_TMP_SpriteAsset_0;

		// Token: 0x04000B0A RID: 2826
		private static readonly IntPtr NativeMethodInfoPtr_add_OnPreRenderText_Public_Virtual_New_add_Void_Action_1_TMP_TextInfo_0;

		// Token: 0x04000B0B RID: 2827
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnPreRenderText_Public_Virtual_New_rem_Void_Action_1_TMP_TextInfo_0;

		// Token: 0x04000B0C RID: 2828
		private static readonly IntPtr NativeMethodInfoPtr_get_spriteAnimator_Protected_get_TMP_SpriteAnimator_0;

		// Token: 0x04000B0D RID: 2829
		private static readonly IntPtr NativeMethodInfoPtr_get_flexibleHeight_Public_Virtual_Final_New_get_Single_0;

		// Token: 0x04000B0E RID: 2830
		private static readonly IntPtr NativeMethodInfoPtr_get_flexibleWidth_Public_Virtual_Final_New_get_Single_0;

		// Token: 0x04000B0F RID: 2831
		private static readonly IntPtr NativeMethodInfoPtr_get_minWidth_Public_Virtual_Final_New_get_Single_0;

		// Token: 0x04000B10 RID: 2832
		private static readonly IntPtr NativeMethodInfoPtr_get_minHeight_Public_Virtual_Final_New_get_Single_0;

		// Token: 0x04000B11 RID: 2833
		private static readonly IntPtr NativeMethodInfoPtr_get_maxWidth_Public_get_Single_0;

		// Token: 0x04000B12 RID: 2834
		private static readonly IntPtr NativeMethodInfoPtr_get_maxHeight_Public_get_Single_0;

		// Token: 0x04000B13 RID: 2835
		private static readonly IntPtr NativeMethodInfoPtr_get_layoutElement_Protected_get_LayoutElement_0;

		// Token: 0x04000B14 RID: 2836
		private static readonly IntPtr NativeMethodInfoPtr_get_preferredWidth_Public_Virtual_New_get_Single_0;

		// Token: 0x04000B15 RID: 2837
		private static readonly IntPtr NativeMethodInfoPtr_get_preferredHeight_Public_Virtual_New_get_Single_0;

		// Token: 0x04000B16 RID: 2838
		private static readonly IntPtr NativeMethodInfoPtr_get_renderedWidth_Public_Virtual_New_get_Single_0;

		// Token: 0x04000B17 RID: 2839
		private static readonly IntPtr NativeMethodInfoPtr_get_renderedHeight_Public_Virtual_New_get_Single_0;

		// Token: 0x04000B18 RID: 2840
		private static readonly IntPtr NativeMethodInfoPtr_get_layoutPriority_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x04000B19 RID: 2841
		private static readonly IntPtr NativeMethodInfoPtr_LoadFontAsset_Protected_Virtual_New_Void_0;

		// Token: 0x04000B1A RID: 2842
		private static readonly IntPtr NativeMethodInfoPtr_SetSharedMaterial_Protected_Virtual_New_Void_Material_0;

		// Token: 0x04000B1B RID: 2843
		private static readonly IntPtr NativeMethodInfoPtr_GetMaterial_Protected_Virtual_New_Material_Material_0;

		// Token: 0x04000B1C RID: 2844
		private static readonly IntPtr NativeMethodInfoPtr_SetFontBaseMaterial_Protected_Virtual_New_Void_Material_0;

		// Token: 0x04000B1D RID: 2845
		private static readonly IntPtr NativeMethodInfoPtr_GetSharedMaterials_Protected_Virtual_New_Il2CppReferenceArray_1_Material_0;

		// Token: 0x04000B1E RID: 2846
		private static readonly IntPtr NativeMethodInfoPtr_SetSharedMaterials_Protected_Virtual_New_Void_Il2CppReferenceArray_1_Material_0;

		// Token: 0x04000B1F RID: 2847
		private static readonly IntPtr NativeMethodInfoPtr_GetMaterials_Protected_Virtual_New_Il2CppReferenceArray_1_Material_Il2CppReferenceArray_1_Material_0;

		// Token: 0x04000B20 RID: 2848
		private static readonly IntPtr NativeMethodInfoPtr_CreateMaterialInstance_Protected_Virtual_New_Material_Material_0;

		// Token: 0x04000B21 RID: 2849
		private static readonly IntPtr NativeMethodInfoPtr_SetVertexColorGradient_Protected_Void_TMP_ColorGradient_0;

		// Token: 0x04000B22 RID: 2850
		private static readonly IntPtr NativeMethodInfoPtr_SetTextSortingOrder_Protected_Void_VertexSortingOrder_0;

		// Token: 0x04000B23 RID: 2851
		private static readonly IntPtr NativeMethodInfoPtr_SetTextSortingOrder_Protected_Void_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000B24 RID: 2852
		private static readonly IntPtr NativeMethodInfoPtr_SetFaceColor_Protected_Virtual_New_Void_Color32_0;

		// Token: 0x04000B25 RID: 2853
		private static readonly IntPtr NativeMethodInfoPtr_SetOutlineColor_Protected_Virtual_New_Void_Color32_0;

		// Token: 0x04000B26 RID: 2854
		private static readonly IntPtr NativeMethodInfoPtr_SetOutlineThickness_Protected_Virtual_New_Void_Single_0;

		// Token: 0x04000B27 RID: 2855
		private static readonly IntPtr NativeMethodInfoPtr_SetShaderDepth_Protected_Virtual_New_Void_0;

		// Token: 0x04000B28 RID: 2856
		private static readonly IntPtr NativeMethodInfoPtr_SetCulling_Protected_Virtual_New_Void_0;

		// Token: 0x04000B29 RID: 2857
		private static readonly IntPtr NativeMethodInfoPtr_UpdateCulling_Internal_Virtual_New_Void_0;

		// Token: 0x04000B2A RID: 2858
		private static readonly IntPtr NativeMethodInfoPtr_GetPaddingForMaterial_Protected_Virtual_New_Single_0;

		// Token: 0x04000B2B RID: 2859
		private static readonly IntPtr NativeMethodInfoPtr_GetPaddingForMaterial_Protected_Virtual_New_Single_Material_0;

		// Token: 0x04000B2C RID: 2860
		private static readonly IntPtr NativeMethodInfoPtr_GetTextContainerLocalCorners_Protected_Virtual_New_Il2CppStructArray_1_Vector3_0;

		// Token: 0x04000B2D RID: 2861
		private static readonly IntPtr NativeMethodInfoPtr_ForceMeshUpdate_Public_Virtual_New_Void_Boolean_Boolean_0;

		// Token: 0x04000B2E RID: 2862
		private static readonly IntPtr NativeMethodInfoPtr_UpdateGeometry_Public_Virtual_New_Void_Mesh_Int32_0;

		// Token: 0x04000B2F RID: 2863
		private static readonly IntPtr NativeMethodInfoPtr_UpdateVertexData_Public_Virtual_New_Void_TMP_VertexDataUpdateFlags_0;

		// Token: 0x04000B30 RID: 2864
		private static readonly IntPtr NativeMethodInfoPtr_UpdateVertexData_Public_Virtual_New_Void_0;

		// Token: 0x04000B31 RID: 2865
		private static readonly IntPtr NativeMethodInfoPtr_SetVertices_Public_Virtual_New_Void_Il2CppStructArray_1_Vector3_0;

		// Token: 0x04000B32 RID: 2866
		private static readonly IntPtr NativeMethodInfoPtr_UpdateMeshPadding_Public_Virtual_New_Void_0;

		// Token: 0x04000B33 RID: 2867
		private static readonly IntPtr NativeMethodInfoPtr_CrossFadeColor_Public_Virtual_Void_Color_Single_Boolean_Boolean_0;

		// Token: 0x04000B34 RID: 2868
		private static readonly IntPtr NativeMethodInfoPtr_CrossFadeAlpha_Public_Virtual_Void_Single_Single_Boolean_0;

		// Token: 0x04000B35 RID: 2869
		private static readonly IntPtr NativeMethodInfoPtr_InternalCrossFadeColor_Protected_Virtual_New_Void_Color_Single_Boolean_Boolean_0;

		// Token: 0x04000B36 RID: 2870
		private static readonly IntPtr NativeMethodInfoPtr_InternalCrossFadeAlpha_Protected_Virtual_New_Void_Single_Single_Boolean_0;

		// Token: 0x04000B37 RID: 2871
		private static readonly IntPtr NativeMethodInfoPtr_ParseInputText_Protected_Void_0;

		// Token: 0x04000B38 RID: 2872
		private static readonly IntPtr NativeMethodInfoPtr_PopulateTextBackingArray_Private_Void_String_0;

		// Token: 0x04000B39 RID: 2873
		private static readonly IntPtr NativeMethodInfoPtr_PopulateTextBackingArray_Private_Void_String_Int32_Int32_0;

		// Token: 0x04000B3A RID: 2874
		private static readonly IntPtr NativeMethodInfoPtr_PopulateTextBackingArray_Private_Void_StringBuilder_Int32_Int32_0;

		// Token: 0x04000B3B RID: 2875
		private static readonly IntPtr NativeMethodInfoPtr_PopulateTextBackingArray_Private_Void_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x04000B3C RID: 2876
		private static readonly IntPtr NativeMethodInfoPtr_PopulateTextProcessingArray_Private_Void_0;

		// Token: 0x04000B3D RID: 2877
		private static readonly IntPtr NativeMethodInfoPtr_SetTextInternal_Private_Void_String_0;

		// Token: 0x04000B3E RID: 2878
		private static readonly IntPtr NativeMethodInfoPtr_SetText_Public_Void_String_Boolean_0;

		// Token: 0x04000B3F RID: 2879
		private static readonly IntPtr NativeMethodInfoPtr_SetText_Public_Void_String_Single_0;

		// Token: 0x04000B40 RID: 2880
		private static readonly IntPtr NativeMethodInfoPtr_SetText_Public_Void_String_Single_Single_0;

		// Token: 0x04000B41 RID: 2881
		private static readonly IntPtr NativeMethodInfoPtr_SetText_Public_Void_String_Single_Single_Single_0;

		// Token: 0x04000B42 RID: 2882
		private static readonly IntPtr NativeMethodInfoPtr_SetText_Public_Void_String_Single_Single_Single_Single_0;

		// Token: 0x04000B43 RID: 2883
		private static readonly IntPtr NativeMethodInfoPtr_SetText_Public_Void_String_Single_Single_Single_Single_Single_0;

		// Token: 0x04000B44 RID: 2884
		private static readonly IntPtr NativeMethodInfoPtr_SetText_Public_Void_String_Single_Single_Single_Single_Single_Single_0;

		// Token: 0x04000B45 RID: 2885
		private static readonly IntPtr NativeMethodInfoPtr_SetText_Public_Void_String_Single_Single_Single_Single_Single_Single_Single_0;

		// Token: 0x04000B46 RID: 2886
		private static readonly IntPtr NativeMethodInfoPtr_SetText_Public_Void_String_Single_Single_Single_Single_Single_Single_Single_Single_0;

		// Token: 0x04000B47 RID: 2887
		private static readonly IntPtr NativeMethodInfoPtr_SetText_Public_Void_StringBuilder_0;

		// Token: 0x04000B48 RID: 2888
		private static readonly IntPtr NativeMethodInfoPtr_SetText_Private_Void_StringBuilder_Int32_Int32_0;

		// Token: 0x04000B49 RID: 2889
		private static readonly IntPtr NativeMethodInfoPtr_SetText_Public_Void_Il2CppStructArray_1_Char_0;

		// Token: 0x04000B4A RID: 2890
		private static readonly IntPtr NativeMethodInfoPtr_SetText_Public_Void_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x04000B4B RID: 2891
		private static readonly IntPtr NativeMethodInfoPtr_SetCharArray_Public_Void_Il2CppStructArray_1_Char_0;

		// Token: 0x04000B4C RID: 2892
		private static readonly IntPtr NativeMethodInfoPtr_SetCharArray_Public_Void_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x04000B4D RID: 2893
		private static readonly IntPtr NativeMethodInfoPtr_GetStyle_Private_TMP_Style_Int32_0;

		// Token: 0x04000B4E RID: 2894
		private static readonly IntPtr NativeMethodInfoPtr_ReplaceOpeningStyleTag_Private_Boolean_byref_TextBackingContainer_Int32_byref_Int32_byref_Il2CppStructArray_1_UnicodeChar_byref_Int32_0;

		// Token: 0x04000B4F RID: 2895
		private static readonly IntPtr NativeMethodInfoPtr_ReplaceOpeningStyleTag_Private_Boolean_byref_Il2CppStructArray_1_Int32_Int32_byref_Int32_byref_Il2CppStructArray_1_UnicodeChar_byref_Int32_0;

		// Token: 0x04000B50 RID: 2896
		private static readonly IntPtr NativeMethodInfoPtr_ReplaceClosingStyleTag_Private_Void_byref_TextBackingContainer_Int32_byref_Il2CppStructArray_1_UnicodeChar_byref_Int32_0;

		// Token: 0x04000B51 RID: 2897
		private static readonly IntPtr NativeMethodInfoPtr_ReplaceClosingStyleTag_Private_Void_byref_Il2CppStructArray_1_Int32_Int32_byref_Il2CppStructArray_1_UnicodeChar_byref_Int32_0;

		// Token: 0x04000B52 RID: 2898
		private static readonly IntPtr NativeMethodInfoPtr_InsertOpeningStyleTag_Private_Boolean_TMP_Style_Int32_byref_Il2CppStructArray_1_UnicodeChar_byref_Int32_0;

		// Token: 0x04000B53 RID: 2899
		private static readonly IntPtr NativeMethodInfoPtr_InsertClosingStyleTag_Private_Void_byref_Il2CppStructArray_1_UnicodeChar_byref_Int32_0;

		// Token: 0x04000B54 RID: 2900
		private static readonly IntPtr NativeMethodInfoPtr_GetMarkupTagHashCode_Private_Int32_Il2CppStructArray_1_Int32_Int32_0;

		// Token: 0x04000B55 RID: 2901
		private static readonly IntPtr NativeMethodInfoPtr_GetMarkupTagHashCode_Private_Int32_TextBackingContainer_Int32_0;

		// Token: 0x04000B56 RID: 2902
		private static readonly IntPtr NativeMethodInfoPtr_GetStyleHashCode_Private_Int32_byref_Il2CppStructArray_1_Int32_Int32_byref_Int32_0;

		// Token: 0x04000B57 RID: 2903
		private static readonly IntPtr NativeMethodInfoPtr_GetStyleHashCode_Private_Int32_byref_TextBackingContainer_Int32_byref_Int32_0;

		// Token: 0x04000B58 RID: 2904
		private static readonly IntPtr NativeMethodInfoPtr_ResizeInternalArray_Private_Void_byref_Il2CppArrayBase_1_T_0;

		// Token: 0x04000B59 RID: 2905
		private static readonly IntPtr NativeMethodInfoPtr_ResizeInternalArray_Private_Void_byref_Il2CppArrayBase_1_T_Int32_0;

		// Token: 0x04000B5A RID: 2906
		private static readonly IntPtr NativeMethodInfoPtr_AddFloatToInternalTextBackingArray_Private_Void_Single_Int32_Int32_byref_Int32_0;

		// Token: 0x04000B5B RID: 2907
		private static readonly IntPtr NativeMethodInfoPtr_AddIntegerToInternalTextBackingArray_Private_Void_Double_Int32_byref_Int32_0;

		// Token: 0x04000B5C RID: 2908
		private static readonly IntPtr NativeMethodInfoPtr_InternalTextBackingArrayToString_Private_String_0;

		// Token: 0x04000B5D RID: 2909
		private static readonly IntPtr NativeMethodInfoPtr_SetArraySizes_Internal_Virtual_New_Int32_Il2CppStructArray_1_UnicodeChar_0;

		// Token: 0x04000B5E RID: 2910
		private static readonly IntPtr NativeMethodInfoPtr_GetPreferredValues_Public_Vector2_0;

		// Token: 0x04000B5F RID: 2911
		private static readonly IntPtr NativeMethodInfoPtr_GetPreferredValues_Public_Vector2_Single_Single_0;

		// Token: 0x04000B60 RID: 2912
		private static readonly IntPtr NativeMethodInfoPtr_GetPreferredValues_Public_Vector2_String_0;

		// Token: 0x04000B61 RID: 2913
		private static readonly IntPtr NativeMethodInfoPtr_GetPreferredValues_Public_Vector2_String_Single_Single_0;

		// Token: 0x04000B62 RID: 2914
		private static readonly IntPtr NativeMethodInfoPtr_GetPreferredWidth_Protected_Single_0;

		// Token: 0x04000B63 RID: 2915
		private static readonly IntPtr NativeMethodInfoPtr_GetPreferredWidth_Private_Single_Vector2_0;

		// Token: 0x04000B64 RID: 2916
		private static readonly IntPtr NativeMethodInfoPtr_GetPreferredHeight_Protected_Single_0;

		// Token: 0x04000B65 RID: 2917
		private static readonly IntPtr NativeMethodInfoPtr_GetPreferredHeight_Private_Single_Vector2_0;

		// Token: 0x04000B66 RID: 2918
		private static readonly IntPtr NativeMethodInfoPtr_GetRenderedValues_Public_Vector2_0;

		// Token: 0x04000B67 RID: 2919
		private static readonly IntPtr NativeMethodInfoPtr_GetRenderedValues_Public_Vector2_Boolean_0;

		// Token: 0x04000B68 RID: 2920
		private static readonly IntPtr NativeMethodInfoPtr_GetRenderedWidth_Private_Single_0;

		// Token: 0x04000B69 RID: 2921
		private static readonly IntPtr NativeMethodInfoPtr_GetRenderedWidth_Protected_Single_Boolean_0;

		// Token: 0x04000B6A RID: 2922
		private static readonly IntPtr NativeMethodInfoPtr_GetRenderedHeight_Private_Single_0;

		// Token: 0x04000B6B RID: 2923
		private static readonly IntPtr NativeMethodInfoPtr_GetRenderedHeight_Protected_Single_Boolean_0;

		// Token: 0x04000B6C RID: 2924
		private static readonly IntPtr NativeMethodInfoPtr_CalculatePreferredValues_Protected_Virtual_New_Vector2_byref_Single_Vector2_Boolean_Boolean_0;

		// Token: 0x04000B6D RID: 2925
		private static readonly IntPtr NativeMethodInfoPtr_GetCompoundBounds_Protected_Virtual_New_Bounds_0;

		// Token: 0x04000B6E RID: 2926
		private static readonly IntPtr NativeMethodInfoPtr_GetCanvasSpaceClippingRect_Internal_Virtual_New_Rect_0;

		// Token: 0x04000B6F RID: 2927
		private static readonly IntPtr NativeMethodInfoPtr_GetTextBounds_Protected_Bounds_0;

		// Token: 0x04000B70 RID: 2928
		private static readonly IntPtr NativeMethodInfoPtr_GetTextBounds_Protected_Bounds_Boolean_0;

		// Token: 0x04000B71 RID: 2929
		private static readonly IntPtr NativeMethodInfoPtr_AdjustLineOffset_Protected_Void_Int32_Int32_Single_0;

		// Token: 0x04000B72 RID: 2930
		private static readonly IntPtr NativeMethodInfoPtr_ResizeLineExtents_Protected_Void_Int32_0;

		// Token: 0x04000B73 RID: 2931
		private static readonly IntPtr NativeMethodInfoPtr_GetTextInfo_Public_Virtual_New_TMP_TextInfo_String_0;

		// Token: 0x04000B74 RID: 2932
		private static readonly IntPtr NativeMethodInfoPtr_ComputeMarginSize_Public_Virtual_New_Void_0;

		// Token: 0x04000B75 RID: 2933
		private static readonly IntPtr NativeMethodInfoPtr_InsertNewLine_Protected_Void_Int32_Single_Single_Single_Single_Single_Single_Single_Single_byref_Boolean_byref_Single_0;

		// Token: 0x04000B76 RID: 2934
		private static readonly IntPtr NativeMethodInfoPtr_SaveWordWrappingState_Protected_Void_byref_WordWrapState_Int32_Int32_0;

		// Token: 0x04000B77 RID: 2935
		private static readonly IntPtr NativeMethodInfoPtr_RestoreWordWrappingState_Protected_Int32_byref_WordWrapState_0;

		// Token: 0x04000B78 RID: 2936
		private static readonly IntPtr NativeMethodInfoPtr_SaveGlyphVertexInfo_Protected_Virtual_New_Void_Single_Single_Color32_0;

		// Token: 0x04000B79 RID: 2937
		private static readonly IntPtr NativeMethodInfoPtr_SaveSpriteVertexInfo_Protected_Virtual_New_Void_Color32_0;

		// Token: 0x04000B7A RID: 2938
		private static readonly IntPtr NativeMethodInfoPtr_FillCharacterVertexBuffers_Protected_Virtual_New_Void_Int32_Int32_0;

		// Token: 0x04000B7B RID: 2939
		private static readonly IntPtr NativeMethodInfoPtr_FillCharacterVertexBuffers_Protected_Virtual_New_Void_Int32_Int32_Boolean_0;

		// Token: 0x04000B7C RID: 2940
		private static readonly IntPtr NativeMethodInfoPtr_FillSpriteVertexBuffers_Protected_Virtual_New_Void_Int32_Int32_0;

		// Token: 0x04000B7D RID: 2941
		private static readonly IntPtr NativeMethodInfoPtr_DrawUnderlineMesh_Protected_Virtual_New_Void_Vector3_Vector3_byref_Int32_Single_Single_Single_Single_Color32_0;

		// Token: 0x04000B7E RID: 2942
		private static readonly IntPtr NativeMethodInfoPtr_DrawTextHighlight_Protected_Virtual_New_Void_Vector3_Vector3_byref_Int32_Color32_0;

		// Token: 0x04000B7F RID: 2943
		private static readonly IntPtr NativeMethodInfoPtr_LoadDefaultSettings_Protected_Void_0;

		// Token: 0x04000B80 RID: 2944
		private static readonly IntPtr NativeMethodInfoPtr_GetSpecialCharacters_Protected_Void_TMP_FontAsset_0;

		// Token: 0x04000B81 RID: 2945
		private static readonly IntPtr NativeMethodInfoPtr_GetEllipsisSpecialCharacter_Protected_Void_TMP_FontAsset_0;

		// Token: 0x04000B82 RID: 2946
		private static readonly IntPtr NativeMethodInfoPtr_GetUnderlineSpecialCharacter_Protected_Void_TMP_FontAsset_0;

		// Token: 0x04000B83 RID: 2947
		private static readonly IntPtr NativeMethodInfoPtr_ReplaceTagWithCharacter_Protected_Void_Il2CppStructArray_1_Int32_Int32_Int32_Char_0;

		// Token: 0x04000B84 RID: 2948
		private static readonly IntPtr NativeMethodInfoPtr_GetFontAssetForWeight_Protected_TMP_FontAsset_Int32_0;

		// Token: 0x04000B85 RID: 2949
		private static readonly IntPtr NativeMethodInfoPtr_GetTextElement_Internal_TMP_TextElement_UInt32_TMP_FontAsset_FontStyles_FontWeight_byref_Boolean_0;

		// Token: 0x04000B86 RID: 2950
		private static readonly IntPtr NativeMethodInfoPtr_SetActiveSubMeshes_Protected_Virtual_New_Void_Boolean_0;

		// Token: 0x04000B87 RID: 2951
		private static readonly IntPtr NativeMethodInfoPtr_DestroySubMeshObjects_Protected_Virtual_New_Void_0;

		// Token: 0x04000B88 RID: 2952
		private static readonly IntPtr NativeMethodInfoPtr_ClearMesh_Public_Virtual_New_Void_0;

		// Token: 0x04000B89 RID: 2953
		private static readonly IntPtr NativeMethodInfoPtr_ClearMesh_Public_Virtual_New_Void_Boolean_0;

		// Token: 0x04000B8A RID: 2954
		private static readonly IntPtr NativeMethodInfoPtr_GetParsedText_Public_Virtual_New_String_0;

		// Token: 0x04000B8B RID: 2955
		private static readonly IntPtr NativeMethodInfoPtr_IsSelfOrLinkedAncestor_Internal_Boolean_TMP_Text_0;

		// Token: 0x04000B8C RID: 2956
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseLinkedTextComponent_Internal_Void_TMP_Text_0;

		// Token: 0x04000B8D RID: 2957
		private static readonly IntPtr NativeMethodInfoPtr_PackUV_Protected_Vector2_Single_Single_Single_0;

		// Token: 0x04000B8E RID: 2958
		private static readonly IntPtr NativeMethodInfoPtr_PackUV_Protected_Single_Single_Single_0;

		// Token: 0x04000B8F RID: 2959
		private static readonly IntPtr NativeMethodInfoPtr_InternalUpdate_Internal_Virtual_New_Void_0;

		// Token: 0x04000B90 RID: 2960
		private static readonly IntPtr NativeMethodInfoPtr_HexToInt_Protected_Int32_Char_0;

		// Token: 0x04000B91 RID: 2961
		private static readonly IntPtr NativeMethodInfoPtr_GetUTF16_Protected_Int32_String_Int32_0;

		// Token: 0x04000B92 RID: 2962
		private static readonly IntPtr NativeMethodInfoPtr_GetUTF16_Protected_Int32_Il2CppStructArray_1_Int32_Int32_0;

		// Token: 0x04000B93 RID: 2963
		private static readonly IntPtr NativeMethodInfoPtr_GetUTF16_Internal_Int32_Il2CppStructArray_1_UInt32_Int32_0;

		// Token: 0x04000B94 RID: 2964
		private static readonly IntPtr NativeMethodInfoPtr_GetUTF16_Protected_Int32_StringBuilder_Int32_0;

		// Token: 0x04000B95 RID: 2965
		private static readonly IntPtr NativeMethodInfoPtr_GetUTF16_Private_Int32_TextBackingContainer_Int32_0;

		// Token: 0x04000B96 RID: 2966
		private static readonly IntPtr NativeMethodInfoPtr_GetUTF32_Protected_Int32_String_Int32_0;

		// Token: 0x04000B97 RID: 2967
		private static readonly IntPtr NativeMethodInfoPtr_GetUTF32_Protected_Int32_Il2CppStructArray_1_Int32_Int32_0;

		// Token: 0x04000B98 RID: 2968
		private static readonly IntPtr NativeMethodInfoPtr_GetUTF32_Internal_Int32_Il2CppStructArray_1_UInt32_Int32_0;

		// Token: 0x04000B99 RID: 2969
		private static readonly IntPtr NativeMethodInfoPtr_GetUTF32_Protected_Int32_StringBuilder_Int32_0;

		// Token: 0x04000B9A RID: 2970
		private static readonly IntPtr NativeMethodInfoPtr_GetUTF32_Private_Int32_TextBackingContainer_Int32_0;

		// Token: 0x04000B9B RID: 2971
		private static readonly IntPtr NativeMethodInfoPtr_HexCharsToColor_Protected_Color32_Il2CppStructArray_1_Char_Int32_0;

		// Token: 0x04000B9C RID: 2972
		private static readonly IntPtr NativeMethodInfoPtr_HexCharsToColor_Protected_Color32_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x04000B9D RID: 2973
		private static readonly IntPtr NativeMethodInfoPtr_GetAttributeParameters_Private_Int32_Il2CppStructArray_1_Char_Int32_Int32_byref_Il2CppStructArray_1_Single_0;

		// Token: 0x04000B9E RID: 2974
		private static readonly IntPtr NativeMethodInfoPtr_ConvertToFloat_Protected_Single_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x04000B9F RID: 2975
		private static readonly IntPtr NativeMethodInfoPtr_ConvertToFloat_Protected_Single_Il2CppStructArray_1_Char_Int32_Int32_byref_Int32_0;

		// Token: 0x04000BA0 RID: 2976
		private static readonly IntPtr NativeMethodInfoPtr_ValidateHtmlTag_Internal_Boolean_Il2CppStructArray_1_UnicodeChar_Int32_byref_Int32_0;

		// Token: 0x04000BA1 RID: 2977
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x02000098 RID: 152
		[StructLayout(2)]
		public struct CharacterSubstitution
		{
			// Token: 0x06000EDF RID: 3807 RVA: 0x00044AFC File Offset: 0x00042CFC
			[CallerCount(40)]
			[CachedScanResults(RefRangeStart = 506549, RefRangeEnd = 506589, XrefRangeStart = 506549, XrefRangeEnd = 506589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CharacterSubstitution(int index, uint unicode)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref unicode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.CharacterSubstitution.NativeMethodInfoPtr__ctor_Public_Void_Int32_UInt32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000EE0 RID: 3808 RVA: 0x00044B54 File Offset: 0x00042D54
			// Note: this type is marked as 'beforefieldinit'.
			static CharacterSubstitution()
			{
				Il2CppClassPointerStore<TMP_Text.CharacterSubstitution>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "CharacterSubstitution");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_Text.CharacterSubstitution>.NativeClassPtr);
				TMP_Text.CharacterSubstitution.NativeFieldInfoPtr_index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text.CharacterSubstitution>.NativeClassPtr, "index");
				TMP_Text.CharacterSubstitution.NativeFieldInfoPtr_unicode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text.CharacterSubstitution>.NativeClassPtr, "unicode");
				TMP_Text.CharacterSubstitution.NativeMethodInfoPtr__ctor_Public_Void_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text.CharacterSubstitution>.NativeClassPtr, 100664783);
			}

			// Token: 0x06000EE1 RID: 3809 RVA: 0x00044BBB File Offset: 0x00042DBB
			public global::Il2CppSystem.Object BoxIl2CppObject()
			{
				return new global::Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_Text.CharacterSubstitution>.NativeClassPtr, ref this));
			}

			// Token: 0x04000BA2 RID: 2978
			private static readonly IntPtr NativeFieldInfoPtr_index;

			// Token: 0x04000BA3 RID: 2979
			private static readonly IntPtr NativeFieldInfoPtr_unicode;

			// Token: 0x04000BA4 RID: 2980
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_UInt32_0;

			// Token: 0x04000BA5 RID: 2981
			[FieldOffset(0)]
			public int index;

			// Token: 0x04000BA6 RID: 2982
			[FieldOffset(4)]
			public uint unicode;
		}

		// Token: 0x02000099 RID: 153
		public enum TextInputSources
		{
			// Token: 0x04000BA8 RID: 2984
			TextInputBox,
			// Token: 0x04000BA9 RID: 2985
			SetText,
			// Token: 0x04000BAA RID: 2986
			SetTextArray,
			// Token: 0x04000BAB RID: 2987
			TextString
		}

		// Token: 0x0200009A RID: 154
		[StructLayout(2)]
		public struct UnicodeChar
		{
			// Token: 0x06000EE2 RID: 3810 RVA: 0x00044BD0 File Offset: 0x00042DD0
			// Note: this type is marked as 'beforefieldinit'.
			static UnicodeChar()
			{
				Il2CppClassPointerStore<TMP_Text.UnicodeChar>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "UnicodeChar");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_Text.UnicodeChar>.NativeClassPtr);
				TMP_Text.UnicodeChar.NativeFieldInfoPtr_unicode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text.UnicodeChar>.NativeClassPtr, "unicode");
				TMP_Text.UnicodeChar.NativeFieldInfoPtr_stringIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text.UnicodeChar>.NativeClassPtr, "stringIndex");
				TMP_Text.UnicodeChar.NativeFieldInfoPtr_length = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text.UnicodeChar>.NativeClassPtr, "length");
			}

			// Token: 0x06000EE3 RID: 3811 RVA: 0x00044C37 File Offset: 0x00042E37
			public global::Il2CppSystem.Object BoxIl2CppObject()
			{
				return new global::Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_Text.UnicodeChar>.NativeClassPtr, ref this));
			}

			// Token: 0x04000BAC RID: 2988
			private static readonly IntPtr NativeFieldInfoPtr_unicode;

			// Token: 0x04000BAD RID: 2989
			private static readonly IntPtr NativeFieldInfoPtr_stringIndex;

			// Token: 0x04000BAE RID: 2990
			private static readonly IntPtr NativeFieldInfoPtr_length;

			// Token: 0x04000BAF RID: 2991
			[FieldOffset(0)]
			public int unicode;

			// Token: 0x04000BB0 RID: 2992
			[FieldOffset(4)]
			public int stringIndex;

			// Token: 0x04000BB1 RID: 2993
			[FieldOffset(8)]
			public int length;
		}

		// Token: 0x0200009B RID: 155
		public sealed class SpecialCharacter : ValueType
		{
			// Token: 0x06000EE4 RID: 3812 RVA: 0x00044C4C File Offset: 0x00042E4C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 916769, RefRangeEnd = 916770, XrefRangeStart = 916756, XrefRangeEnd = 916769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SpecialCharacter(TMP_Character character, int materialIndex)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_Text.SpecialCharacter>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(character);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref materialIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.SpecialCharacter.NativeMethodInfoPtr__ctor_Public_Void_TMP_Character_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000EE5 RID: 3813 RVA: 0x00044CC8 File Offset: 0x00042EC8
			// Note: this type is marked as 'beforefieldinit'.
			static SpecialCharacter()
			{
				Il2CppClassPointerStore<TMP_Text.SpecialCharacter>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "SpecialCharacter");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_Text.SpecialCharacter>.NativeClassPtr);
				TMP_Text.SpecialCharacter.NativeFieldInfoPtr_character = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text.SpecialCharacter>.NativeClassPtr, "character");
				TMP_Text.SpecialCharacter.NativeFieldInfoPtr_fontAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text.SpecialCharacter>.NativeClassPtr, "fontAsset");
				TMP_Text.SpecialCharacter.NativeFieldInfoPtr_material = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text.SpecialCharacter>.NativeClassPtr, "material");
				TMP_Text.SpecialCharacter.NativeFieldInfoPtr_materialIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text.SpecialCharacter>.NativeClassPtr, "materialIndex");
				TMP_Text.SpecialCharacter.NativeMethodInfoPtr__ctor_Public_Void_TMP_Character_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text.SpecialCharacter>.NativeClassPtr, 100664784);
			}

			// Token: 0x06000EE6 RID: 3814 RVA: 0x00003C5C File Offset: 0x00001E5C
			public SpecialCharacter(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000EE7 RID: 3815 RVA: 0x00044D57 File Offset: 0x00042F57
			public SpecialCharacter()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_Text.SpecialCharacter>.NativeClassPtr))
			{
			}

			// Token: 0x1700057A RID: 1402
			// (get) Token: 0x06000EE8 RID: 3816 RVA: 0x00044D6C File Offset: 0x00042F6C
			// (set) Token: 0x06000EE9 RID: 3817 RVA: 0x00044DA0 File Offset: 0x00042FA0
			public unsafe TMP_Character character
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.SpecialCharacter.NativeFieldInfoPtr_character);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_Character>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.SpecialCharacter.NativeFieldInfoPtr_character), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700057B RID: 1403
			// (get) Token: 0x06000EEA RID: 3818 RVA: 0x00044DC8 File Offset: 0x00042FC8
			// (set) Token: 0x06000EEB RID: 3819 RVA: 0x00044DFC File Offset: 0x00042FFC
			public unsafe TMP_FontAsset fontAsset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.SpecialCharacter.NativeFieldInfoPtr_fontAsset);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_FontAsset>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.SpecialCharacter.NativeFieldInfoPtr_fontAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700057C RID: 1404
			// (get) Token: 0x06000EEC RID: 3820 RVA: 0x00044E24 File Offset: 0x00043024
			// (set) Token: 0x06000EED RID: 3821 RVA: 0x00044E58 File Offset: 0x00043058
			public unsafe Material material
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.SpecialCharacter.NativeFieldInfoPtr_material);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.SpecialCharacter.NativeFieldInfoPtr_material), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700057D RID: 1405
			// (get) Token: 0x06000EEE RID: 3822 RVA: 0x00044E80 File Offset: 0x00043080
			// (set) Token: 0x06000EEF RID: 3823 RVA: 0x00044EA8 File Offset: 0x000430A8
			public unsafe int materialIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.SpecialCharacter.NativeFieldInfoPtr_materialIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.SpecialCharacter.NativeFieldInfoPtr_materialIndex)) = value;
				}
			}

			// Token: 0x04000BB2 RID: 2994
			private static readonly IntPtr NativeFieldInfoPtr_character;

			// Token: 0x04000BB3 RID: 2995
			private static readonly IntPtr NativeFieldInfoPtr_fontAsset;

			// Token: 0x04000BB4 RID: 2996
			private static readonly IntPtr NativeFieldInfoPtr_material;

			// Token: 0x04000BB5 RID: 2997
			private static readonly IntPtr NativeFieldInfoPtr_materialIndex;

			// Token: 0x04000BB6 RID: 2998
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TMP_Character_Int32_0;
		}

		// Token: 0x0200009C RID: 156
		public sealed class TextBackingContainer : ValueType
		{
			// Token: 0x17000580 RID: 1408
			// (get) Token: 0x06000EF0 RID: 3824 RVA: 0x00044ECC File Offset: 0x000430CC
			public unsafe int Capacity
			{
				[CallerCount(22)]
				[CachedScanResults(RefRangeStart = 629950, RefRangeEnd = 629972, XrefRangeStart = 629950, XrefRangeEnd = 629972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.TextBackingContainer.NativeMethodInfoPtr_get_Capacity_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000581 RID: 1409
			// (get) Token: 0x06000EF1 RID: 3825 RVA: 0x00044F24 File Offset: 0x00043124
			// (set) Token: 0x06000EF2 RID: 3826 RVA: 0x00044F7C File Offset: 0x0004317C
			public unsafe int Count
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.TextBackingContainer.NativeMethodInfoPtr_get_Count_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(12)]
				[CachedScanResults(RefRangeStart = 172954, RefRangeEnd = 172966, XrefRangeStart = 172954, XrefRangeEnd = 172966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.TextBackingContainer.NativeMethodInfoPtr_set_Count_Public_set_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000582 RID: 1410
			public unsafe uint this[int index]
			{
				[CallerCount(32)]
				[CachedScanResults(RefRangeStart = 916770, RefRangeEnd = 916802, XrefRangeStart = 916770, XrefRangeEnd = 916770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.TextBackingContainer.NativeMethodInfoPtr_get_Item_Public_get_UInt32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}
				[CallerCount(39)]
				[CachedScanResults(RefRangeStart = 916806, RefRangeEnd = 916845, XrefRangeStart = 916802, XrefRangeEnd = 916806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.TextBackingContainer.NativeMethodInfoPtr_set_Item_Public_set_Void_Int32_UInt32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000EF5 RID: 3829 RVA: 0x000450AC File Offset: 0x000432AC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 916849, RefRangeEnd = 916850, XrefRangeStart = 916845, XrefRangeEnd = 916849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TextBackingContainer(int size)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_Text.TextBackingContainer>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref size;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.TextBackingContainer.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000EF6 RID: 3830 RVA: 0x00045110 File Offset: 0x00043310
			[CallerCount(14)]
			[CachedScanResults(RefRangeStart = 916854, RefRangeEnd = 916868, XrefRangeStart = 916850, XrefRangeEnd = 916854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Resize(int size)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref size;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.TextBackingContainer.NativeMethodInfoPtr_Resize_Public_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000EF7 RID: 3831 RVA: 0x0004516C File Offset: 0x0004336C
			// Note: this type is marked as 'beforefieldinit'.
			static TextBackingContainer()
			{
				Il2CppClassPointerStore<TMP_Text.TextBackingContainer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "TextBackingContainer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_Text.TextBackingContainer>.NativeClassPtr);
				TMP_Text.TextBackingContainer.NativeFieldInfoPtr_m_Array = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text.TextBackingContainer>.NativeClassPtr, "m_Array");
				TMP_Text.TextBackingContainer.NativeFieldInfoPtr_m_Count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text.TextBackingContainer>.NativeClassPtr, "m_Count");
				TMP_Text.TextBackingContainer.NativeMethodInfoPtr_get_Capacity_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text.TextBackingContainer>.NativeClassPtr, 100664785);
				TMP_Text.TextBackingContainer.NativeMethodInfoPtr_get_Count_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text.TextBackingContainer>.NativeClassPtr, 100664786);
				TMP_Text.TextBackingContainer.NativeMethodInfoPtr_set_Count_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text.TextBackingContainer>.NativeClassPtr, 100664787);
				TMP_Text.TextBackingContainer.NativeMethodInfoPtr_get_Item_Public_get_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text.TextBackingContainer>.NativeClassPtr, 100664788);
				TMP_Text.TextBackingContainer.NativeMethodInfoPtr_set_Item_Public_set_Void_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text.TextBackingContainer>.NativeClassPtr, 100664789);
				TMP_Text.TextBackingContainer.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text.TextBackingContainer>.NativeClassPtr, 100664790);
				TMP_Text.TextBackingContainer.NativeMethodInfoPtr_Resize_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text.TextBackingContainer>.NativeClassPtr, 100664791);
			}

			// Token: 0x06000EF8 RID: 3832 RVA: 0x00003C5C File Offset: 0x00001E5C
			public TextBackingContainer(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000EF9 RID: 3833 RVA: 0x0004524B File Offset: 0x0004344B
			public TextBackingContainer()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_Text.TextBackingContainer>.NativeClassPtr))
			{
			}

			// Token: 0x1700057E RID: 1406
			// (get) Token: 0x06000EFA RID: 3834 RVA: 0x00045260 File Offset: 0x00043460
			// (set) Token: 0x06000EFB RID: 3835 RVA: 0x00045294 File Offset: 0x00043494
			public unsafe Il2CppStructArray<uint> m_Array
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.TextBackingContainer.NativeFieldInfoPtr_m_Array);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.TextBackingContainer.NativeFieldInfoPtr_m_Array), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700057F RID: 1407
			// (get) Token: 0x06000EFC RID: 3836 RVA: 0x000452BC File Offset: 0x000434BC
			// (set) Token: 0x06000EFD RID: 3837 RVA: 0x000452E4 File Offset: 0x000434E4
			public unsafe int m_Count
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.TextBackingContainer.NativeFieldInfoPtr_m_Count);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Text.TextBackingContainer.NativeFieldInfoPtr_m_Count)) = value;
				}
			}

			// Token: 0x04000BB7 RID: 2999
			private static readonly IntPtr NativeFieldInfoPtr_m_Array;

			// Token: 0x04000BB8 RID: 3000
			private static readonly IntPtr NativeFieldInfoPtr_m_Count;

			// Token: 0x04000BB9 RID: 3001
			private static readonly IntPtr NativeMethodInfoPtr_get_Capacity_Public_get_Int32_0;

			// Token: 0x04000BBA RID: 3002
			private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_get_Int32_0;

			// Token: 0x04000BBB RID: 3003
			private static readonly IntPtr NativeMethodInfoPtr_set_Count_Public_set_Void_Int32_0;

			// Token: 0x04000BBC RID: 3004
			private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_UInt32_Int32_0;

			// Token: 0x04000BBD RID: 3005
			private static readonly IntPtr NativeMethodInfoPtr_set_Item_Public_set_Void_Int32_UInt32_0;

			// Token: 0x04000BBE RID: 3006
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04000BBF RID: 3007
			private static readonly IntPtr NativeMethodInfoPtr_Resize_Public_Void_Int32_0;
		}

		// Token: 0x0200009D RID: 157
		[ObfuscatedName("TMPro.TMP_Text/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObAc1TMUnique : global::Il2CppSystem.Object
		{
			// Token: 0x06000EFE RID: 3838 RVA: 0x00045308 File Offset: 0x00043508
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObAc1TMUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_Text.ObjectCompilerGeneratedNPrivateSealedObAc1TMUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.ObjectCompilerGeneratedNPrivateSealedObAc1TMUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000EFF RID: 3839 RVA: 0x00045354 File Offset: 0x00043554
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __ctor_b__622_0(TMP_TextInfo <p0>)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(<p0>);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Text.ObjectCompilerGeneratedNPrivateSealedObAc1TMUnique.NativeMethodInfoPtr___ctor_b__622_0_Internal_Void_TMP_TextInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000F00 RID: 3840 RVA: 0x000453B0 File Offset: 0x000435B0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObAc1TMUnique()
			{
				Il2CppClassPointerStore<TMP_Text.ObjectCompilerGeneratedNPrivateSealedObAc1TMUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TMP_Text>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_Text.ObjectCompilerGeneratedNPrivateSealedObAc1TMUnique>.NativeClassPtr);
				TMP_Text.ObjectCompilerGeneratedNPrivateSealedObAc1TMUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text.ObjectCompilerGeneratedNPrivateSealedObAc1TMUnique>.NativeClassPtr, "<>9");
				TMP_Text.ObjectCompilerGeneratedNPrivateSealedObAc1TMUnique.NativeFieldInfoPtr___9__622_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Text.ObjectCompilerGeneratedNPrivateSealedObAc1TMUnique>.NativeClassPtr, "<>9__622_0");
				TMP_Text.ObjectCompilerGeneratedNPrivateSealedObAc1TMUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text.ObjectCompilerGeneratedNPrivateSealedObAc1TMUnique>.NativeClassPtr, 100664793);
				TMP_Text.ObjectCompilerGeneratedNPrivateSealedObAc1TMUnique.NativeMethodInfoPtr___ctor_b__622_0_Internal_Void_TMP_TextInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Text.ObjectCompilerGeneratedNPrivateSealedObAc1TMUnique>.NativeClassPtr, 100664794);
			}

			// Token: 0x06000F01 RID: 3841 RVA: 0x00002240 File Offset: 0x00000440
			public ObjectCompilerGeneratedNPrivateSealedObAc1TMUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000583 RID: 1411
			// (get) Token: 0x06000F02 RID: 3842 RVA: 0x0004542C File Offset: 0x0004362C
			// (set) Token: 0x06000F03 RID: 3843 RVA: 0x00045457 File Offset: 0x00043657
			public unsafe static TMP_Text.ObjectCompilerGeneratedNPrivateSealedObAc1TMUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TMP_Text.ObjectCompilerGeneratedNPrivateSealedObAc1TMUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_Text.ObjectCompilerGeneratedNPrivateSealedObAc1TMUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TMP_Text.ObjectCompilerGeneratedNPrivateSealedObAc1TMUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000584 RID: 1412
			// (get) Token: 0x06000F04 RID: 3844 RVA: 0x0004546C File Offset: 0x0004366C
			// (set) Token: 0x06000F05 RID: 3845 RVA: 0x00045497 File Offset: 0x00043697
			public unsafe static Action<TMP_TextInfo> __9__622_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TMP_Text.ObjectCompilerGeneratedNPrivateSealedObAc1TMUnique.NativeFieldInfoPtr___9__622_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<TMP_TextInfo>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TMP_Text.ObjectCompilerGeneratedNPrivateSealedObAc1TMUnique.NativeFieldInfoPtr___9__622_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000BC0 RID: 3008
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000BC1 RID: 3009
			private static readonly IntPtr NativeFieldInfoPtr___9__622_0;

			// Token: 0x04000BC2 RID: 3010
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000BC3 RID: 3011
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__622_0_Internal_Void_TMP_TextInfo_0;
		}

		// Token: 0x0200009E RID: 158
		private sealed class MethodInfoStoreGeneric_ResizeInternalArray_Private_Void_byref_Il2CppArrayBase_1_T_0<T>
		{
			// Token: 0x04000BC4 RID: 3012
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(TMP_Text.NativeMethodInfoPtr_ResizeInternalArray_Private_Void_byref_Il2CppArrayBase_1_T_0, Il2CppClassPointerStore<TMP_Text>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200009F RID: 159
		private sealed class MethodInfoStoreGeneric_ResizeInternalArray_Private_Void_byref_Il2CppArrayBase_1_T_Int32_0<T>
		{
			// Token: 0x04000BC5 RID: 3013
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(TMP_Text.NativeMethodInfoPtr_ResizeInternalArray_Private_Void_byref_Il2CppArrayBase_1_T_Int32_0, Il2CppClassPointerStore<TMP_Text>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
