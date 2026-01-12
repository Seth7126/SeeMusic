using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace TMPro
{
	// Token: 0x02000069 RID: 105
	[StructLayout(2)]
	public struct TMP_LineInfo
	{
		// Token: 0x060008A9 RID: 2217 RVA: 0x000292B8 File Offset: 0x000274B8
		// Note: this type is marked as 'beforefieldinit'.
		static TMP_LineInfo()
		{
			Il2CppClassPointerStore<TMP_LineInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "TMP_LineInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_LineInfo>.NativeClassPtr);
			TMP_LineInfo.NativeFieldInfoPtr_controlCharacterCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_LineInfo>.NativeClassPtr, "controlCharacterCount");
			TMP_LineInfo.NativeFieldInfoPtr_characterCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_LineInfo>.NativeClassPtr, "characterCount");
			TMP_LineInfo.NativeFieldInfoPtr_visibleCharacterCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_LineInfo>.NativeClassPtr, "visibleCharacterCount");
			TMP_LineInfo.NativeFieldInfoPtr_spaceCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_LineInfo>.NativeClassPtr, "spaceCount");
			TMP_LineInfo.NativeFieldInfoPtr_wordCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_LineInfo>.NativeClassPtr, "wordCount");
			TMP_LineInfo.NativeFieldInfoPtr_firstCharacterIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_LineInfo>.NativeClassPtr, "firstCharacterIndex");
			TMP_LineInfo.NativeFieldInfoPtr_firstVisibleCharacterIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_LineInfo>.NativeClassPtr, "firstVisibleCharacterIndex");
			TMP_LineInfo.NativeFieldInfoPtr_lastCharacterIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_LineInfo>.NativeClassPtr, "lastCharacterIndex");
			TMP_LineInfo.NativeFieldInfoPtr_lastVisibleCharacterIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_LineInfo>.NativeClassPtr, "lastVisibleCharacterIndex");
			TMP_LineInfo.NativeFieldInfoPtr_length = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_LineInfo>.NativeClassPtr, "length");
			TMP_LineInfo.NativeFieldInfoPtr_lineHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_LineInfo>.NativeClassPtr, "lineHeight");
			TMP_LineInfo.NativeFieldInfoPtr_ascender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_LineInfo>.NativeClassPtr, "ascender");
			TMP_LineInfo.NativeFieldInfoPtr_baseline = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_LineInfo>.NativeClassPtr, "baseline");
			TMP_LineInfo.NativeFieldInfoPtr_descender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_LineInfo>.NativeClassPtr, "descender");
			TMP_LineInfo.NativeFieldInfoPtr_maxAdvance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_LineInfo>.NativeClassPtr, "maxAdvance");
			TMP_LineInfo.NativeFieldInfoPtr_width = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_LineInfo>.NativeClassPtr, "width");
			TMP_LineInfo.NativeFieldInfoPtr_marginLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_LineInfo>.NativeClassPtr, "marginLeft");
			TMP_LineInfo.NativeFieldInfoPtr_marginRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_LineInfo>.NativeClassPtr, "marginRight");
			TMP_LineInfo.NativeFieldInfoPtr_alignment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_LineInfo>.NativeClassPtr, "alignment");
			TMP_LineInfo.NativeFieldInfoPtr_lineExtents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_LineInfo>.NativeClassPtr, "lineExtents");
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x00029478 File Offset: 0x00027678
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_LineInfo>.NativeClassPtr, ref this));
		}

		// Token: 0x04000670 RID: 1648
		private static readonly IntPtr NativeFieldInfoPtr_controlCharacterCount;

		// Token: 0x04000671 RID: 1649
		private static readonly IntPtr NativeFieldInfoPtr_characterCount;

		// Token: 0x04000672 RID: 1650
		private static readonly IntPtr NativeFieldInfoPtr_visibleCharacterCount;

		// Token: 0x04000673 RID: 1651
		private static readonly IntPtr NativeFieldInfoPtr_spaceCount;

		// Token: 0x04000674 RID: 1652
		private static readonly IntPtr NativeFieldInfoPtr_wordCount;

		// Token: 0x04000675 RID: 1653
		private static readonly IntPtr NativeFieldInfoPtr_firstCharacterIndex;

		// Token: 0x04000676 RID: 1654
		private static readonly IntPtr NativeFieldInfoPtr_firstVisibleCharacterIndex;

		// Token: 0x04000677 RID: 1655
		private static readonly IntPtr NativeFieldInfoPtr_lastCharacterIndex;

		// Token: 0x04000678 RID: 1656
		private static readonly IntPtr NativeFieldInfoPtr_lastVisibleCharacterIndex;

		// Token: 0x04000679 RID: 1657
		private static readonly IntPtr NativeFieldInfoPtr_length;

		// Token: 0x0400067A RID: 1658
		private static readonly IntPtr NativeFieldInfoPtr_lineHeight;

		// Token: 0x0400067B RID: 1659
		private static readonly IntPtr NativeFieldInfoPtr_ascender;

		// Token: 0x0400067C RID: 1660
		private static readonly IntPtr NativeFieldInfoPtr_baseline;

		// Token: 0x0400067D RID: 1661
		private static readonly IntPtr NativeFieldInfoPtr_descender;

		// Token: 0x0400067E RID: 1662
		private static readonly IntPtr NativeFieldInfoPtr_maxAdvance;

		// Token: 0x0400067F RID: 1663
		private static readonly IntPtr NativeFieldInfoPtr_width;

		// Token: 0x04000680 RID: 1664
		private static readonly IntPtr NativeFieldInfoPtr_marginLeft;

		// Token: 0x04000681 RID: 1665
		private static readonly IntPtr NativeFieldInfoPtr_marginRight;

		// Token: 0x04000682 RID: 1666
		private static readonly IntPtr NativeFieldInfoPtr_alignment;

		// Token: 0x04000683 RID: 1667
		private static readonly IntPtr NativeFieldInfoPtr_lineExtents;

		// Token: 0x04000684 RID: 1668
		[FieldOffset(0)]
		public int controlCharacterCount;

		// Token: 0x04000685 RID: 1669
		[FieldOffset(4)]
		public int characterCount;

		// Token: 0x04000686 RID: 1670
		[FieldOffset(8)]
		public int visibleCharacterCount;

		// Token: 0x04000687 RID: 1671
		[FieldOffset(12)]
		public int spaceCount;

		// Token: 0x04000688 RID: 1672
		[FieldOffset(16)]
		public int wordCount;

		// Token: 0x04000689 RID: 1673
		[FieldOffset(20)]
		public int firstCharacterIndex;

		// Token: 0x0400068A RID: 1674
		[FieldOffset(24)]
		public int firstVisibleCharacterIndex;

		// Token: 0x0400068B RID: 1675
		[FieldOffset(28)]
		public int lastCharacterIndex;

		// Token: 0x0400068C RID: 1676
		[FieldOffset(32)]
		public int lastVisibleCharacterIndex;

		// Token: 0x0400068D RID: 1677
		[FieldOffset(36)]
		public float length;

		// Token: 0x0400068E RID: 1678
		[FieldOffset(40)]
		public float lineHeight;

		// Token: 0x0400068F RID: 1679
		[FieldOffset(44)]
		public float ascender;

		// Token: 0x04000690 RID: 1680
		[FieldOffset(48)]
		public float baseline;

		// Token: 0x04000691 RID: 1681
		[FieldOffset(52)]
		public float descender;

		// Token: 0x04000692 RID: 1682
		[FieldOffset(56)]
		public float maxAdvance;

		// Token: 0x04000693 RID: 1683
		[FieldOffset(60)]
		public float width;

		// Token: 0x04000694 RID: 1684
		[FieldOffset(64)]
		public float marginLeft;

		// Token: 0x04000695 RID: 1685
		[FieldOffset(68)]
		public float marginRight;

		// Token: 0x04000696 RID: 1686
		[FieldOffset(72)]
		public HorizontalAlignmentOptions alignment;

		// Token: 0x04000697 RID: 1687
		[FieldOffset(76)]
		public Extents lineExtents;
	}
}
