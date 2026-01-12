using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace TMPro
{
	// Token: 0x02000041 RID: 65
	[Serializable]
	public class FaceInfo_Legacy : Object
	{
		// Token: 0x060005C3 RID: 1475 RVA: 0x0001B9E4 File Offset: 0x00019BE4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FaceInfo_Legacy()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FaceInfo_Legacy>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo_Legacy.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x0001BA30 File Offset: 0x00019C30
		// Note: this type is marked as 'beforefieldinit'.
		static FaceInfo_Legacy()
		{
			Il2CppClassPointerStore<FaceInfo_Legacy>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "FaceInfo_Legacy");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FaceInfo_Legacy>.NativeClassPtr);
			FaceInfo_Legacy.NativeFieldInfoPtr_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo_Legacy>.NativeClassPtr, "Name");
			FaceInfo_Legacy.NativeFieldInfoPtr_PointSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo_Legacy>.NativeClassPtr, "PointSize");
			FaceInfo_Legacy.NativeFieldInfoPtr_Scale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo_Legacy>.NativeClassPtr, "Scale");
			FaceInfo_Legacy.NativeFieldInfoPtr_CharacterCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo_Legacy>.NativeClassPtr, "CharacterCount");
			FaceInfo_Legacy.NativeFieldInfoPtr_LineHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo_Legacy>.NativeClassPtr, "LineHeight");
			FaceInfo_Legacy.NativeFieldInfoPtr_Baseline = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo_Legacy>.NativeClassPtr, "Baseline");
			FaceInfo_Legacy.NativeFieldInfoPtr_Ascender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo_Legacy>.NativeClassPtr, "Ascender");
			FaceInfo_Legacy.NativeFieldInfoPtr_CapHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo_Legacy>.NativeClassPtr, "CapHeight");
			FaceInfo_Legacy.NativeFieldInfoPtr_Descender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo_Legacy>.NativeClassPtr, "Descender");
			FaceInfo_Legacy.NativeFieldInfoPtr_CenterLine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo_Legacy>.NativeClassPtr, "CenterLine");
			FaceInfo_Legacy.NativeFieldInfoPtr_SuperscriptOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo_Legacy>.NativeClassPtr, "SuperscriptOffset");
			FaceInfo_Legacy.NativeFieldInfoPtr_SubscriptOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo_Legacy>.NativeClassPtr, "SubscriptOffset");
			FaceInfo_Legacy.NativeFieldInfoPtr_SubSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo_Legacy>.NativeClassPtr, "SubSize");
			FaceInfo_Legacy.NativeFieldInfoPtr_Underline = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo_Legacy>.NativeClassPtr, "Underline");
			FaceInfo_Legacy.NativeFieldInfoPtr_UnderlineThickness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo_Legacy>.NativeClassPtr, "UnderlineThickness");
			FaceInfo_Legacy.NativeFieldInfoPtr_strikethrough = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo_Legacy>.NativeClassPtr, "strikethrough");
			FaceInfo_Legacy.NativeFieldInfoPtr_strikethroughThickness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo_Legacy>.NativeClassPtr, "strikethroughThickness");
			FaceInfo_Legacy.NativeFieldInfoPtr_TabWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo_Legacy>.NativeClassPtr, "TabWidth");
			FaceInfo_Legacy.NativeFieldInfoPtr_Padding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo_Legacy>.NativeClassPtr, "Padding");
			FaceInfo_Legacy.NativeFieldInfoPtr_AtlasWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo_Legacy>.NativeClassPtr, "AtlasWidth");
			FaceInfo_Legacy.NativeFieldInfoPtr_AtlasHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo_Legacy>.NativeClassPtr, "AtlasHeight");
			FaceInfo_Legacy.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo_Legacy>.NativeClassPtr, 100663862);
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x00002240 File Offset: 0x00000440
		public FaceInfo_Legacy(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060005C6 RID: 1478 RVA: 0x0001BC18 File Offset: 0x00019E18
		// (set) Token: 0x060005C7 RID: 1479 RVA: 0x0001BC41 File Offset: 0x00019E41
		public unsafe string Name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_Name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_Name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060005C8 RID: 1480 RVA: 0x0001BC68 File Offset: 0x00019E68
		// (set) Token: 0x060005C9 RID: 1481 RVA: 0x0001BC90 File Offset: 0x00019E90
		public unsafe float PointSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_PointSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_PointSize)) = value;
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060005CA RID: 1482 RVA: 0x0001BCB4 File Offset: 0x00019EB4
		// (set) Token: 0x060005CB RID: 1483 RVA: 0x0001BCDC File Offset: 0x00019EDC
		public unsafe float Scale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_Scale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_Scale)) = value;
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x0001BD00 File Offset: 0x00019F00
		// (set) Token: 0x060005CD RID: 1485 RVA: 0x0001BD28 File Offset: 0x00019F28
		public unsafe int CharacterCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_CharacterCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_CharacterCount)) = value;
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x0001BD4C File Offset: 0x00019F4C
		// (set) Token: 0x060005CF RID: 1487 RVA: 0x0001BD74 File Offset: 0x00019F74
		public unsafe float LineHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_LineHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_LineHeight)) = value;
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x060005D0 RID: 1488 RVA: 0x0001BD98 File Offset: 0x00019F98
		// (set) Token: 0x060005D1 RID: 1489 RVA: 0x0001BDC0 File Offset: 0x00019FC0
		public unsafe float Baseline
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_Baseline);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_Baseline)) = value;
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x060005D2 RID: 1490 RVA: 0x0001BDE4 File Offset: 0x00019FE4
		// (set) Token: 0x060005D3 RID: 1491 RVA: 0x0001BE0C File Offset: 0x0001A00C
		public unsafe float Ascender
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_Ascender);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_Ascender)) = value;
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x060005D4 RID: 1492 RVA: 0x0001BE30 File Offset: 0x0001A030
		// (set) Token: 0x060005D5 RID: 1493 RVA: 0x0001BE58 File Offset: 0x0001A058
		public unsafe float CapHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_CapHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_CapHeight)) = value;
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x060005D6 RID: 1494 RVA: 0x0001BE7C File Offset: 0x0001A07C
		// (set) Token: 0x060005D7 RID: 1495 RVA: 0x0001BEA4 File Offset: 0x0001A0A4
		public unsafe float Descender
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_Descender);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_Descender)) = value;
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x060005D8 RID: 1496 RVA: 0x0001BEC8 File Offset: 0x0001A0C8
		// (set) Token: 0x060005D9 RID: 1497 RVA: 0x0001BEF0 File Offset: 0x0001A0F0
		public unsafe float CenterLine
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_CenterLine);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_CenterLine)) = value;
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x060005DA RID: 1498 RVA: 0x0001BF14 File Offset: 0x0001A114
		// (set) Token: 0x060005DB RID: 1499 RVA: 0x0001BF3C File Offset: 0x0001A13C
		public unsafe float SuperscriptOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_SuperscriptOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_SuperscriptOffset)) = value;
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x060005DC RID: 1500 RVA: 0x0001BF60 File Offset: 0x0001A160
		// (set) Token: 0x060005DD RID: 1501 RVA: 0x0001BF88 File Offset: 0x0001A188
		public unsafe float SubscriptOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_SubscriptOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_SubscriptOffset)) = value;
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x060005DE RID: 1502 RVA: 0x0001BFAC File Offset: 0x0001A1AC
		// (set) Token: 0x060005DF RID: 1503 RVA: 0x0001BFD4 File Offset: 0x0001A1D4
		public unsafe float SubSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_SubSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_SubSize)) = value;
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x060005E0 RID: 1504 RVA: 0x0001BFF8 File Offset: 0x0001A1F8
		// (set) Token: 0x060005E1 RID: 1505 RVA: 0x0001C020 File Offset: 0x0001A220
		public unsafe float Underline
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_Underline);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_Underline)) = value;
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x060005E2 RID: 1506 RVA: 0x0001C044 File Offset: 0x0001A244
		// (set) Token: 0x060005E3 RID: 1507 RVA: 0x0001C06C File Offset: 0x0001A26C
		public unsafe float UnderlineThickness
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_UnderlineThickness);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_UnderlineThickness)) = value;
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060005E4 RID: 1508 RVA: 0x0001C090 File Offset: 0x0001A290
		// (set) Token: 0x060005E5 RID: 1509 RVA: 0x0001C0B8 File Offset: 0x0001A2B8
		public unsafe float strikethrough
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_strikethrough);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_strikethrough)) = value;
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x060005E6 RID: 1510 RVA: 0x0001C0DC File Offset: 0x0001A2DC
		// (set) Token: 0x060005E7 RID: 1511 RVA: 0x0001C104 File Offset: 0x0001A304
		public unsafe float strikethroughThickness
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_strikethroughThickness);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_strikethroughThickness)) = value;
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x060005E8 RID: 1512 RVA: 0x0001C128 File Offset: 0x0001A328
		// (set) Token: 0x060005E9 RID: 1513 RVA: 0x0001C150 File Offset: 0x0001A350
		public unsafe float TabWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_TabWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_TabWidth)) = value;
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x060005EA RID: 1514 RVA: 0x0001C174 File Offset: 0x0001A374
		// (set) Token: 0x060005EB RID: 1515 RVA: 0x0001C19C File Offset: 0x0001A39C
		public unsafe float Padding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_Padding);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_Padding)) = value;
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x060005EC RID: 1516 RVA: 0x0001C1C0 File Offset: 0x0001A3C0
		// (set) Token: 0x060005ED RID: 1517 RVA: 0x0001C1E8 File Offset: 0x0001A3E8
		public unsafe float AtlasWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_AtlasWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_AtlasWidth)) = value;
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x060005EE RID: 1518 RVA: 0x0001C20C File Offset: 0x0001A40C
		// (set) Token: 0x060005EF RID: 1519 RVA: 0x0001C234 File Offset: 0x0001A434
		public unsafe float AtlasHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_AtlasHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo_Legacy.NativeFieldInfoPtr_AtlasHeight)) = value;
			}
		}

		// Token: 0x04000434 RID: 1076
		private static readonly IntPtr NativeFieldInfoPtr_Name;

		// Token: 0x04000435 RID: 1077
		private static readonly IntPtr NativeFieldInfoPtr_PointSize;

		// Token: 0x04000436 RID: 1078
		private static readonly IntPtr NativeFieldInfoPtr_Scale;

		// Token: 0x04000437 RID: 1079
		private static readonly IntPtr NativeFieldInfoPtr_CharacterCount;

		// Token: 0x04000438 RID: 1080
		private static readonly IntPtr NativeFieldInfoPtr_LineHeight;

		// Token: 0x04000439 RID: 1081
		private static readonly IntPtr NativeFieldInfoPtr_Baseline;

		// Token: 0x0400043A RID: 1082
		private static readonly IntPtr NativeFieldInfoPtr_Ascender;

		// Token: 0x0400043B RID: 1083
		private static readonly IntPtr NativeFieldInfoPtr_CapHeight;

		// Token: 0x0400043C RID: 1084
		private static readonly IntPtr NativeFieldInfoPtr_Descender;

		// Token: 0x0400043D RID: 1085
		private static readonly IntPtr NativeFieldInfoPtr_CenterLine;

		// Token: 0x0400043E RID: 1086
		private static readonly IntPtr NativeFieldInfoPtr_SuperscriptOffset;

		// Token: 0x0400043F RID: 1087
		private static readonly IntPtr NativeFieldInfoPtr_SubscriptOffset;

		// Token: 0x04000440 RID: 1088
		private static readonly IntPtr NativeFieldInfoPtr_SubSize;

		// Token: 0x04000441 RID: 1089
		private static readonly IntPtr NativeFieldInfoPtr_Underline;

		// Token: 0x04000442 RID: 1090
		private static readonly IntPtr NativeFieldInfoPtr_UnderlineThickness;

		// Token: 0x04000443 RID: 1091
		private static readonly IntPtr NativeFieldInfoPtr_strikethrough;

		// Token: 0x04000444 RID: 1092
		private static readonly IntPtr NativeFieldInfoPtr_strikethroughThickness;

		// Token: 0x04000445 RID: 1093
		private static readonly IntPtr NativeFieldInfoPtr_TabWidth;

		// Token: 0x04000446 RID: 1094
		private static readonly IntPtr NativeFieldInfoPtr_Padding;

		// Token: 0x04000447 RID: 1095
		private static readonly IntPtr NativeFieldInfoPtr_AtlasWidth;

		// Token: 0x04000448 RID: 1096
		private static readonly IntPtr NativeFieldInfoPtr_AtlasHeight;

		// Token: 0x04000449 RID: 1097
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
