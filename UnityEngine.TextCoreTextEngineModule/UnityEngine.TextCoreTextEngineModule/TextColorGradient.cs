using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x0200001F RID: 31
	[Serializable]
	public class TextColorGradient : ScriptableObject
	{
		// Token: 0x06000219 RID: 537 RVA: 0x0000BD18 File Offset: 0x00009F18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1043748, XrefRangeEnd = 1043756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextColorGradient()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextColorGradient>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextColorGradient.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0000BD64 File Offset: 0x00009F64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextColorGradient(Color color)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextColorGradient>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref color;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextColorGradient.NativeMethodInfoPtr__ctor_Public_Void_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0000BDC4 File Offset: 0x00009FC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextColorGradient(Color color0, Color color1, Color color2, Color color3)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextColorGradient>.NativeClassPtr))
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextColorGradient.NativeMethodInfoPtr__ctor_Public_Void_Color_Color_Color_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0000BE5C File Offset: 0x0000A05C
		// Note: this type is marked as 'beforefieldinit'.
		static TextColorGradient()
		{
			Il2CppClassPointerStore<TextColorGradient>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TextCoreTextEngineModule.dll", "UnityEngine.TextCore.Text", "TextColorGradient");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextColorGradient>.NativeClassPtr);
			TextColorGradient.NativeFieldInfoPtr_colorMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextColorGradient>.NativeClassPtr, "colorMode");
			TextColorGradient.NativeFieldInfoPtr_topLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextColorGradient>.NativeClassPtr, "topLeft");
			TextColorGradient.NativeFieldInfoPtr_topRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextColorGradient>.NativeClassPtr, "topRight");
			TextColorGradient.NativeFieldInfoPtr_bottomLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextColorGradient>.NativeClassPtr, "bottomLeft");
			TextColorGradient.NativeFieldInfoPtr_bottomRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextColorGradient>.NativeClassPtr, "bottomRight");
			TextColorGradient.NativeFieldInfoPtr_k_DefaultColorMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextColorGradient>.NativeClassPtr, "k_DefaultColorMode");
			TextColorGradient.NativeFieldInfoPtr_k_DefaultColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextColorGradient>.NativeClassPtr, "k_DefaultColor");
			TextColorGradient.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextColorGradient>.NativeClassPtr, 100663507);
			TextColorGradient.NativeMethodInfoPtr__ctor_Public_Void_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextColorGradient>.NativeClassPtr, 100663508);
			TextColorGradient.NativeMethodInfoPtr__ctor_Public_Void_Color_Color_Color_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextColorGradient>.NativeClassPtr, 100663509);
		}

		// Token: 0x0600021D RID: 541 RVA: 0x0000BB7C File Offset: 0x00009D7C
		public TextColorGradient(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600021E RID: 542 RVA: 0x0000BF54 File Offset: 0x0000A154
		// (set) Token: 0x0600021F RID: 543 RVA: 0x0000BF7C File Offset: 0x0000A17C
		public unsafe ColorGradientMode colorMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextColorGradient.NativeFieldInfoPtr_colorMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextColorGradient.NativeFieldInfoPtr_colorMode)) = value;
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000220 RID: 544 RVA: 0x0000BFA0 File Offset: 0x0000A1A0
		// (set) Token: 0x06000221 RID: 545 RVA: 0x0000BFC8 File Offset: 0x0000A1C8
		public unsafe Color topLeft
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextColorGradient.NativeFieldInfoPtr_topLeft);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextColorGradient.NativeFieldInfoPtr_topLeft)) = value;
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000222 RID: 546 RVA: 0x0000BFEC File Offset: 0x0000A1EC
		// (set) Token: 0x06000223 RID: 547 RVA: 0x0000C014 File Offset: 0x0000A214
		public unsafe Color topRight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextColorGradient.NativeFieldInfoPtr_topRight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextColorGradient.NativeFieldInfoPtr_topRight)) = value;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000224 RID: 548 RVA: 0x0000C038 File Offset: 0x0000A238
		// (set) Token: 0x06000225 RID: 549 RVA: 0x0000C060 File Offset: 0x0000A260
		public unsafe Color bottomLeft
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextColorGradient.NativeFieldInfoPtr_bottomLeft);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextColorGradient.NativeFieldInfoPtr_bottomLeft)) = value;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000226 RID: 550 RVA: 0x0000C084 File Offset: 0x0000A284
		// (set) Token: 0x06000227 RID: 551 RVA: 0x0000C0AC File Offset: 0x0000A2AC
		public unsafe Color bottomRight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextColorGradient.NativeFieldInfoPtr_bottomRight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextColorGradient.NativeFieldInfoPtr_bottomRight)) = value;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000228 RID: 552 RVA: 0x0000C0D0 File Offset: 0x0000A2D0
		// (set) Token: 0x06000229 RID: 553 RVA: 0x0000C0EE File Offset: 0x0000A2EE
		public unsafe static ColorGradientMode k_DefaultColorMode
		{
			get
			{
				ColorGradientMode colorGradientMode;
				IL2CPP.il2cpp_field_static_get_value(TextColorGradient.NativeFieldInfoPtr_k_DefaultColorMode, (void*)(&colorGradientMode));
				return colorGradientMode;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextColorGradient.NativeFieldInfoPtr_k_DefaultColorMode, (void*)(&value));
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x0600022A RID: 554 RVA: 0x0000C100 File Offset: 0x0000A300
		// (set) Token: 0x0600022B RID: 555 RVA: 0x0000C11E File Offset: 0x0000A31E
		public unsafe static Color k_DefaultColor
		{
			get
			{
				Color color;
				IL2CPP.il2cpp_field_static_get_value(TextColorGradient.NativeFieldInfoPtr_k_DefaultColor, (void*)(&color));
				return color;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextColorGradient.NativeFieldInfoPtr_k_DefaultColor, (void*)(&value));
			}
		}

		// Token: 0x04000199 RID: 409
		private static readonly IntPtr NativeFieldInfoPtr_colorMode;

		// Token: 0x0400019A RID: 410
		private static readonly IntPtr NativeFieldInfoPtr_topLeft;

		// Token: 0x0400019B RID: 411
		private static readonly IntPtr NativeFieldInfoPtr_topRight;

		// Token: 0x0400019C RID: 412
		private static readonly IntPtr NativeFieldInfoPtr_bottomLeft;

		// Token: 0x0400019D RID: 413
		private static readonly IntPtr NativeFieldInfoPtr_bottomRight;

		// Token: 0x0400019E RID: 414
		private static readonly IntPtr NativeFieldInfoPtr_k_DefaultColorMode;

		// Token: 0x0400019F RID: 415
		private static readonly IntPtr NativeFieldInfoPtr_k_DefaultColor;

		// Token: 0x040001A0 RID: 416
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040001A1 RID: 417
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Color_0;

		// Token: 0x040001A2 RID: 418
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Color_Color_Color_Color_0;
	}
}
