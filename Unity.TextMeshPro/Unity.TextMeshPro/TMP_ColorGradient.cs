using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000028 RID: 40
	[Serializable]
	public class TMP_ColorGradient : ScriptableObject
	{
		// Token: 0x0600039A RID: 922 RVA: 0x000117A0 File Offset: 0x0000F9A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 907449, XrefRangeEnd = 907457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TMP_ColorGradient()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_ColorGradient>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_ColorGradient.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600039B RID: 923 RVA: 0x000117EC File Offset: 0x0000F9EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 907457, XrefRangeEnd = 907458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TMP_ColorGradient(Color color)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_ColorGradient>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref color;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_ColorGradient.NativeMethodInfoPtr__ctor_Public_Void_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600039C RID: 924 RVA: 0x0001184C File Offset: 0x0000FA4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 907458, XrefRangeEnd = 907459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TMP_ColorGradient(Color color0, Color color1, Color color2, Color color3)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_ColorGradient>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref color0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref color1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref color2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref color3;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_ColorGradient.NativeMethodInfoPtr__ctor_Public_Void_Color_Color_Color_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600039D RID: 925 RVA: 0x000118E4 File Offset: 0x0000FAE4
		// Note: this type is marked as 'beforefieldinit'.
		static TMP_ColorGradient()
		{
			Il2CppClassPointerStore<TMP_ColorGradient>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "TMP_ColorGradient");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_ColorGradient>.NativeClassPtr);
			TMP_ColorGradient.NativeFieldInfoPtr_colorMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_ColorGradient>.NativeClassPtr, "colorMode");
			TMP_ColorGradient.NativeFieldInfoPtr_topLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_ColorGradient>.NativeClassPtr, "topLeft");
			TMP_ColorGradient.NativeFieldInfoPtr_topRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_ColorGradient>.NativeClassPtr, "topRight");
			TMP_ColorGradient.NativeFieldInfoPtr_bottomLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_ColorGradient>.NativeClassPtr, "bottomLeft");
			TMP_ColorGradient.NativeFieldInfoPtr_bottomRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_ColorGradient>.NativeClassPtr, "bottomRight");
			TMP_ColorGradient.NativeFieldInfoPtr_k_DefaultColorMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_ColorGradient>.NativeClassPtr, "k_DefaultColorMode");
			TMP_ColorGradient.NativeFieldInfoPtr_k_DefaultColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_ColorGradient>.NativeClassPtr, "k_DefaultColor");
			TMP_ColorGradient.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_ColorGradient>.NativeClassPtr, 100663617);
			TMP_ColorGradient.NativeMethodInfoPtr__ctor_Public_Void_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_ColorGradient>.NativeClassPtr, 100663618);
			TMP_ColorGradient.NativeMethodInfoPtr__ctor_Public_Void_Color_Color_Color_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_ColorGradient>.NativeClassPtr, 100663619);
		}

		// Token: 0x0600039E RID: 926 RVA: 0x0000F6D8 File Offset: 0x0000D8D8
		public TMP_ColorGradient(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x0600039F RID: 927 RVA: 0x000119DC File Offset: 0x0000FBDC
		// (set) Token: 0x060003A0 RID: 928 RVA: 0x00011A04 File Offset: 0x0000FC04
		public unsafe ColorMode colorMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_ColorGradient.NativeFieldInfoPtr_colorMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_ColorGradient.NativeFieldInfoPtr_colorMode)) = value;
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060003A1 RID: 929 RVA: 0x00011A28 File Offset: 0x0000FC28
		// (set) Token: 0x060003A2 RID: 930 RVA: 0x00011A50 File Offset: 0x0000FC50
		public unsafe Color topLeft
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_ColorGradient.NativeFieldInfoPtr_topLeft);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_ColorGradient.NativeFieldInfoPtr_topLeft)) = value;
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060003A3 RID: 931 RVA: 0x00011A74 File Offset: 0x0000FC74
		// (set) Token: 0x060003A4 RID: 932 RVA: 0x00011A9C File Offset: 0x0000FC9C
		public unsafe Color topRight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_ColorGradient.NativeFieldInfoPtr_topRight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_ColorGradient.NativeFieldInfoPtr_topRight)) = value;
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060003A5 RID: 933 RVA: 0x00011AC0 File Offset: 0x0000FCC0
		// (set) Token: 0x060003A6 RID: 934 RVA: 0x00011AE8 File Offset: 0x0000FCE8
		public unsafe Color bottomLeft
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_ColorGradient.NativeFieldInfoPtr_bottomLeft);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_ColorGradient.NativeFieldInfoPtr_bottomLeft)) = value;
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060003A7 RID: 935 RVA: 0x00011B0C File Offset: 0x0000FD0C
		// (set) Token: 0x060003A8 RID: 936 RVA: 0x00011B34 File Offset: 0x0000FD34
		public unsafe Color bottomRight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_ColorGradient.NativeFieldInfoPtr_bottomRight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_ColorGradient.NativeFieldInfoPtr_bottomRight)) = value;
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060003A9 RID: 937 RVA: 0x00011B58 File Offset: 0x0000FD58
		// (set) Token: 0x060003AA RID: 938 RVA: 0x00011B76 File Offset: 0x0000FD76
		public unsafe static ColorMode k_DefaultColorMode
		{
			get
			{
				ColorMode colorMode;
				IL2CPP.il2cpp_field_static_get_value(TMP_ColorGradient.NativeFieldInfoPtr_k_DefaultColorMode, (void*)(&colorMode));
				return colorMode;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_ColorGradient.NativeFieldInfoPtr_k_DefaultColorMode, (void*)(&value));
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060003AB RID: 939 RVA: 0x00011B88 File Offset: 0x0000FD88
		// (set) Token: 0x060003AC RID: 940 RVA: 0x00011BA6 File Offset: 0x0000FDA6
		public unsafe static Color k_DefaultColor
		{
			get
			{
				Color color;
				IL2CPP.il2cpp_field_static_get_value(TMP_ColorGradient.NativeFieldInfoPtr_k_DefaultColor, (void*)(&color));
				return color;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_ColorGradient.NativeFieldInfoPtr_k_DefaultColor, (void*)(&value));
			}
		}

		// Token: 0x040002A9 RID: 681
		private static readonly IntPtr NativeFieldInfoPtr_colorMode;

		// Token: 0x040002AA RID: 682
		private static readonly IntPtr NativeFieldInfoPtr_topLeft;

		// Token: 0x040002AB RID: 683
		private static readonly IntPtr NativeFieldInfoPtr_topRight;

		// Token: 0x040002AC RID: 684
		private static readonly IntPtr NativeFieldInfoPtr_bottomLeft;

		// Token: 0x040002AD RID: 685
		private static readonly IntPtr NativeFieldInfoPtr_bottomRight;

		// Token: 0x040002AE RID: 686
		private static readonly IntPtr NativeFieldInfoPtr_k_DefaultColorMode;

		// Token: 0x040002AF RID: 687
		private static readonly IntPtr NativeFieldInfoPtr_k_DefaultColor;

		// Token: 0x040002B0 RID: 688
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040002B1 RID: 689
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Color_0;

		// Token: 0x040002B2 RID: 690
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Color_Color_Color_Color_0;
	}
}
