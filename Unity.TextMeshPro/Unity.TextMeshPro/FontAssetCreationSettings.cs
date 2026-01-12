using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace TMPro
{
	// Token: 0x02000043 RID: 67
	[Serializable]
	public sealed class FontAssetCreationSettings : ValueType
	{
		// Token: 0x060005F4 RID: 1524 RVA: 0x0001C368 File Offset: 0x0001A568
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 910415, XrefRangeEnd = 910424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FontAssetCreationSettings(string sourceFontFileGUID, int pointSize, int pointSizeSamplingMode, int padding, int packingMode, int atlasWidth, int atlasHeight, int characterSelectionMode, string characterSet, int renderMode)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FontAssetCreationSettings>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceFontFileGUID);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pointSize;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pointSizeSamplingMode;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref padding;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref packingMode;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref atlasWidth;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref atlasHeight;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref characterSelectionMode;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(characterSet);
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref renderMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FontAssetCreationSettings.NativeMethodInfoPtr__ctor_Internal_Void_String_Int32_Int32_Int32_Int32_Int32_Int32_Int32_String_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x0001C484 File Offset: 0x0001A684
		// Note: this type is marked as 'beforefieldinit'.
		static FontAssetCreationSettings()
		{
			Il2CppClassPointerStore<FontAssetCreationSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "FontAssetCreationSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FontAssetCreationSettings>.NativeClassPtr);
			FontAssetCreationSettings.NativeFieldInfoPtr_sourceFontFileName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FontAssetCreationSettings>.NativeClassPtr, "sourceFontFileName");
			FontAssetCreationSettings.NativeFieldInfoPtr_sourceFontFileGUID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FontAssetCreationSettings>.NativeClassPtr, "sourceFontFileGUID");
			FontAssetCreationSettings.NativeFieldInfoPtr_pointSizeSamplingMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FontAssetCreationSettings>.NativeClassPtr, "pointSizeSamplingMode");
			FontAssetCreationSettings.NativeFieldInfoPtr_pointSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FontAssetCreationSettings>.NativeClassPtr, "pointSize");
			FontAssetCreationSettings.NativeFieldInfoPtr_padding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FontAssetCreationSettings>.NativeClassPtr, "padding");
			FontAssetCreationSettings.NativeFieldInfoPtr_packingMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FontAssetCreationSettings>.NativeClassPtr, "packingMode");
			FontAssetCreationSettings.NativeFieldInfoPtr_atlasWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FontAssetCreationSettings>.NativeClassPtr, "atlasWidth");
			FontAssetCreationSettings.NativeFieldInfoPtr_atlasHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FontAssetCreationSettings>.NativeClassPtr, "atlasHeight");
			FontAssetCreationSettings.NativeFieldInfoPtr_characterSetSelectionMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FontAssetCreationSettings>.NativeClassPtr, "characterSetSelectionMode");
			FontAssetCreationSettings.NativeFieldInfoPtr_characterSequence = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FontAssetCreationSettings>.NativeClassPtr, "characterSequence");
			FontAssetCreationSettings.NativeFieldInfoPtr_referencedFontAssetGUID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FontAssetCreationSettings>.NativeClassPtr, "referencedFontAssetGUID");
			FontAssetCreationSettings.NativeFieldInfoPtr_referencedTextAssetGUID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FontAssetCreationSettings>.NativeClassPtr, "referencedTextAssetGUID");
			FontAssetCreationSettings.NativeFieldInfoPtr_fontStyle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FontAssetCreationSettings>.NativeClassPtr, "fontStyle");
			FontAssetCreationSettings.NativeFieldInfoPtr_fontStyleModifier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FontAssetCreationSettings>.NativeClassPtr, "fontStyleModifier");
			FontAssetCreationSettings.NativeFieldInfoPtr_renderMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FontAssetCreationSettings>.NativeClassPtr, "renderMode");
			FontAssetCreationSettings.NativeFieldInfoPtr_includeFontFeatures = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FontAssetCreationSettings>.NativeClassPtr, "includeFontFeatures");
			FontAssetCreationSettings.NativeMethodInfoPtr__ctor_Internal_Void_String_Int32_Int32_Int32_Int32_Int32_Int32_Int32_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FontAssetCreationSettings>.NativeClassPtr, 100663865);
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x00003C5C File Offset: 0x00001E5C
		public FontAssetCreationSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x0001C608 File Offset: 0x0001A808
		public FontAssetCreationSettings()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FontAssetCreationSettings>.NativeClassPtr))
		{
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x060005F8 RID: 1528 RVA: 0x0001C61C File Offset: 0x0001A81C
		// (set) Token: 0x060005F9 RID: 1529 RVA: 0x0001C645 File Offset: 0x0001A845
		public unsafe string sourceFontFileName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontAssetCreationSettings.NativeFieldInfoPtr_sourceFontFileName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontAssetCreationSettings.NativeFieldInfoPtr_sourceFontFileName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x060005FA RID: 1530 RVA: 0x0001C66C File Offset: 0x0001A86C
		// (set) Token: 0x060005FB RID: 1531 RVA: 0x0001C695 File Offset: 0x0001A895
		public unsafe string sourceFontFileGUID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontAssetCreationSettings.NativeFieldInfoPtr_sourceFontFileGUID);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontAssetCreationSettings.NativeFieldInfoPtr_sourceFontFileGUID), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x060005FC RID: 1532 RVA: 0x0001C6BC File Offset: 0x0001A8BC
		// (set) Token: 0x060005FD RID: 1533 RVA: 0x0001C6E4 File Offset: 0x0001A8E4
		public unsafe int pointSizeSamplingMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontAssetCreationSettings.NativeFieldInfoPtr_pointSizeSamplingMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontAssetCreationSettings.NativeFieldInfoPtr_pointSizeSamplingMode)) = value;
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x060005FE RID: 1534 RVA: 0x0001C708 File Offset: 0x0001A908
		// (set) Token: 0x060005FF RID: 1535 RVA: 0x0001C730 File Offset: 0x0001A930
		public unsafe int pointSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontAssetCreationSettings.NativeFieldInfoPtr_pointSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontAssetCreationSettings.NativeFieldInfoPtr_pointSize)) = value;
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000600 RID: 1536 RVA: 0x0001C754 File Offset: 0x0001A954
		// (set) Token: 0x06000601 RID: 1537 RVA: 0x0001C77C File Offset: 0x0001A97C
		public unsafe int padding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontAssetCreationSettings.NativeFieldInfoPtr_padding);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontAssetCreationSettings.NativeFieldInfoPtr_padding)) = value;
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000602 RID: 1538 RVA: 0x0001C7A0 File Offset: 0x0001A9A0
		// (set) Token: 0x06000603 RID: 1539 RVA: 0x0001C7C8 File Offset: 0x0001A9C8
		public unsafe int packingMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontAssetCreationSettings.NativeFieldInfoPtr_packingMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontAssetCreationSettings.NativeFieldInfoPtr_packingMode)) = value;
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000604 RID: 1540 RVA: 0x0001C7EC File Offset: 0x0001A9EC
		// (set) Token: 0x06000605 RID: 1541 RVA: 0x0001C814 File Offset: 0x0001AA14
		public unsafe int atlasWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontAssetCreationSettings.NativeFieldInfoPtr_atlasWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontAssetCreationSettings.NativeFieldInfoPtr_atlasWidth)) = value;
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000606 RID: 1542 RVA: 0x0001C838 File Offset: 0x0001AA38
		// (set) Token: 0x06000607 RID: 1543 RVA: 0x0001C860 File Offset: 0x0001AA60
		public unsafe int atlasHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontAssetCreationSettings.NativeFieldInfoPtr_atlasHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontAssetCreationSettings.NativeFieldInfoPtr_atlasHeight)) = value;
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000608 RID: 1544 RVA: 0x0001C884 File Offset: 0x0001AA84
		// (set) Token: 0x06000609 RID: 1545 RVA: 0x0001C8AC File Offset: 0x0001AAAC
		public unsafe int characterSetSelectionMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontAssetCreationSettings.NativeFieldInfoPtr_characterSetSelectionMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontAssetCreationSettings.NativeFieldInfoPtr_characterSetSelectionMode)) = value;
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x0600060A RID: 1546 RVA: 0x0001C8D0 File Offset: 0x0001AAD0
		// (set) Token: 0x0600060B RID: 1547 RVA: 0x0001C8F9 File Offset: 0x0001AAF9
		public unsafe string characterSequence
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontAssetCreationSettings.NativeFieldInfoPtr_characterSequence);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontAssetCreationSettings.NativeFieldInfoPtr_characterSequence), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x0600060C RID: 1548 RVA: 0x0001C920 File Offset: 0x0001AB20
		// (set) Token: 0x0600060D RID: 1549 RVA: 0x0001C949 File Offset: 0x0001AB49
		public unsafe string referencedFontAssetGUID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontAssetCreationSettings.NativeFieldInfoPtr_referencedFontAssetGUID);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontAssetCreationSettings.NativeFieldInfoPtr_referencedFontAssetGUID), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x0600060E RID: 1550 RVA: 0x0001C970 File Offset: 0x0001AB70
		// (set) Token: 0x0600060F RID: 1551 RVA: 0x0001C999 File Offset: 0x0001AB99
		public unsafe string referencedTextAssetGUID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontAssetCreationSettings.NativeFieldInfoPtr_referencedTextAssetGUID);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontAssetCreationSettings.NativeFieldInfoPtr_referencedTextAssetGUID), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x0001C9C0 File Offset: 0x0001ABC0
		// (set) Token: 0x06000611 RID: 1553 RVA: 0x0001C9E8 File Offset: 0x0001ABE8
		public unsafe int fontStyle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontAssetCreationSettings.NativeFieldInfoPtr_fontStyle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontAssetCreationSettings.NativeFieldInfoPtr_fontStyle)) = value;
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000612 RID: 1554 RVA: 0x0001CA0C File Offset: 0x0001AC0C
		// (set) Token: 0x06000613 RID: 1555 RVA: 0x0001CA34 File Offset: 0x0001AC34
		public unsafe float fontStyleModifier
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontAssetCreationSettings.NativeFieldInfoPtr_fontStyleModifier);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontAssetCreationSettings.NativeFieldInfoPtr_fontStyleModifier)) = value;
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000614 RID: 1556 RVA: 0x0001CA58 File Offset: 0x0001AC58
		// (set) Token: 0x06000615 RID: 1557 RVA: 0x0001CA80 File Offset: 0x0001AC80
		public unsafe int renderMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontAssetCreationSettings.NativeFieldInfoPtr_renderMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontAssetCreationSettings.NativeFieldInfoPtr_renderMode)) = value;
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000616 RID: 1558 RVA: 0x0001CAA4 File Offset: 0x0001ACA4
		// (set) Token: 0x06000617 RID: 1559 RVA: 0x0001CACC File Offset: 0x0001ACCC
		public unsafe bool includeFontFeatures
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontAssetCreationSettings.NativeFieldInfoPtr_includeFontFeatures);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontAssetCreationSettings.NativeFieldInfoPtr_includeFontFeatures)) = value;
			}
		}

		// Token: 0x0400044C RID: 1100
		private static readonly IntPtr NativeFieldInfoPtr_sourceFontFileName;

		// Token: 0x0400044D RID: 1101
		private static readonly IntPtr NativeFieldInfoPtr_sourceFontFileGUID;

		// Token: 0x0400044E RID: 1102
		private static readonly IntPtr NativeFieldInfoPtr_pointSizeSamplingMode;

		// Token: 0x0400044F RID: 1103
		private static readonly IntPtr NativeFieldInfoPtr_pointSize;

		// Token: 0x04000450 RID: 1104
		private static readonly IntPtr NativeFieldInfoPtr_padding;

		// Token: 0x04000451 RID: 1105
		private static readonly IntPtr NativeFieldInfoPtr_packingMode;

		// Token: 0x04000452 RID: 1106
		private static readonly IntPtr NativeFieldInfoPtr_atlasWidth;

		// Token: 0x04000453 RID: 1107
		private static readonly IntPtr NativeFieldInfoPtr_atlasHeight;

		// Token: 0x04000454 RID: 1108
		private static readonly IntPtr NativeFieldInfoPtr_characterSetSelectionMode;

		// Token: 0x04000455 RID: 1109
		private static readonly IntPtr NativeFieldInfoPtr_characterSequence;

		// Token: 0x04000456 RID: 1110
		private static readonly IntPtr NativeFieldInfoPtr_referencedFontAssetGUID;

		// Token: 0x04000457 RID: 1111
		private static readonly IntPtr NativeFieldInfoPtr_referencedTextAssetGUID;

		// Token: 0x04000458 RID: 1112
		private static readonly IntPtr NativeFieldInfoPtr_fontStyle;

		// Token: 0x04000459 RID: 1113
		private static readonly IntPtr NativeFieldInfoPtr_fontStyleModifier;

		// Token: 0x0400045A RID: 1114
		private static readonly IntPtr NativeFieldInfoPtr_renderMode;

		// Token: 0x0400045B RID: 1115
		private static readonly IntPtr NativeFieldInfoPtr_includeFontFeatures;

		// Token: 0x0400045C RID: 1116
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_Int32_Int32_Int32_Int32_Int32_Int32_Int32_String_Int32_0;
	}
}
