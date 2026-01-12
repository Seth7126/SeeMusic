using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace TMPro
{
	// Token: 0x020000A2 RID: 162
	[Serializable]
	public class TMP_TextElement_Legacy : Object
	{
		// Token: 0x06000F22 RID: 3874 RVA: 0x00045CC4 File Offset: 0x00043EC4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TMP_TextElement_Legacy()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_TextElement_Legacy>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_TextElement_Legacy.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F23 RID: 3875 RVA: 0x00045D10 File Offset: 0x00043F10
		// Note: this type is marked as 'beforefieldinit'.
		static TMP_TextElement_Legacy()
		{
			Il2CppClassPointerStore<TMP_TextElement_Legacy>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "TMP_TextElement_Legacy");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_TextElement_Legacy>.NativeClassPtr);
			TMP_TextElement_Legacy.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_TextElement_Legacy>.NativeClassPtr, "id");
			TMP_TextElement_Legacy.NativeFieldInfoPtr_x = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_TextElement_Legacy>.NativeClassPtr, "x");
			TMP_TextElement_Legacy.NativeFieldInfoPtr_y = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_TextElement_Legacy>.NativeClassPtr, "y");
			TMP_TextElement_Legacy.NativeFieldInfoPtr_width = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_TextElement_Legacy>.NativeClassPtr, "width");
			TMP_TextElement_Legacy.NativeFieldInfoPtr_height = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_TextElement_Legacy>.NativeClassPtr, "height");
			TMP_TextElement_Legacy.NativeFieldInfoPtr_xOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_TextElement_Legacy>.NativeClassPtr, "xOffset");
			TMP_TextElement_Legacy.NativeFieldInfoPtr_yOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_TextElement_Legacy>.NativeClassPtr, "yOffset");
			TMP_TextElement_Legacy.NativeFieldInfoPtr_xAdvance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_TextElement_Legacy>.NativeClassPtr, "xAdvance");
			TMP_TextElement_Legacy.NativeFieldInfoPtr_scale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_TextElement_Legacy>.NativeClassPtr, "scale");
			TMP_TextElement_Legacy.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_TextElement_Legacy>.NativeClassPtr, 100664807);
		}

		// Token: 0x06000F24 RID: 3876 RVA: 0x00002240 File Offset: 0x00000440
		public TMP_TextElement_Legacy(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x06000F25 RID: 3877 RVA: 0x00045E08 File Offset: 0x00044008
		// (set) Token: 0x06000F26 RID: 3878 RVA: 0x00045E30 File Offset: 0x00044030
		public unsafe int id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextElement_Legacy.NativeFieldInfoPtr_id);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextElement_Legacy.NativeFieldInfoPtr_id)) = value;
			}
		}

		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x06000F27 RID: 3879 RVA: 0x00045E54 File Offset: 0x00044054
		// (set) Token: 0x06000F28 RID: 3880 RVA: 0x00045E7C File Offset: 0x0004407C
		public unsafe float x
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextElement_Legacy.NativeFieldInfoPtr_x);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextElement_Legacy.NativeFieldInfoPtr_x)) = value;
			}
		}

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x06000F29 RID: 3881 RVA: 0x00045EA0 File Offset: 0x000440A0
		// (set) Token: 0x06000F2A RID: 3882 RVA: 0x00045EC8 File Offset: 0x000440C8
		public unsafe float y
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextElement_Legacy.NativeFieldInfoPtr_y);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextElement_Legacy.NativeFieldInfoPtr_y)) = value;
			}
		}

		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x06000F2B RID: 3883 RVA: 0x00045EEC File Offset: 0x000440EC
		// (set) Token: 0x06000F2C RID: 3884 RVA: 0x00045F14 File Offset: 0x00044114
		public unsafe float width
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextElement_Legacy.NativeFieldInfoPtr_width);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextElement_Legacy.NativeFieldInfoPtr_width)) = value;
			}
		}

		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x06000F2D RID: 3885 RVA: 0x00045F38 File Offset: 0x00044138
		// (set) Token: 0x06000F2E RID: 3886 RVA: 0x00045F60 File Offset: 0x00044160
		public unsafe float height
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextElement_Legacy.NativeFieldInfoPtr_height);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextElement_Legacy.NativeFieldInfoPtr_height)) = value;
			}
		}

		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x06000F2F RID: 3887 RVA: 0x00045F84 File Offset: 0x00044184
		// (set) Token: 0x06000F30 RID: 3888 RVA: 0x00045FAC File Offset: 0x000441AC
		public unsafe float xOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextElement_Legacy.NativeFieldInfoPtr_xOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextElement_Legacy.NativeFieldInfoPtr_xOffset)) = value;
			}
		}

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x06000F31 RID: 3889 RVA: 0x00045FD0 File Offset: 0x000441D0
		// (set) Token: 0x06000F32 RID: 3890 RVA: 0x00045FF8 File Offset: 0x000441F8
		public unsafe float yOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextElement_Legacy.NativeFieldInfoPtr_yOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextElement_Legacy.NativeFieldInfoPtr_yOffset)) = value;
			}
		}

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x06000F33 RID: 3891 RVA: 0x0004601C File Offset: 0x0004421C
		// (set) Token: 0x06000F34 RID: 3892 RVA: 0x00046044 File Offset: 0x00044244
		public unsafe float xAdvance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextElement_Legacy.NativeFieldInfoPtr_xAdvance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextElement_Legacy.NativeFieldInfoPtr_xAdvance)) = value;
			}
		}

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x06000F35 RID: 3893 RVA: 0x00046068 File Offset: 0x00044268
		// (set) Token: 0x06000F36 RID: 3894 RVA: 0x00046090 File Offset: 0x00044290
		public unsafe float scale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextElement_Legacy.NativeFieldInfoPtr_scale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextElement_Legacy.NativeFieldInfoPtr_scale)) = value;
			}
		}

		// Token: 0x04000BDB RID: 3035
		private static readonly IntPtr NativeFieldInfoPtr_id;

		// Token: 0x04000BDC RID: 3036
		private static readonly IntPtr NativeFieldInfoPtr_x;

		// Token: 0x04000BDD RID: 3037
		private static readonly IntPtr NativeFieldInfoPtr_y;

		// Token: 0x04000BDE RID: 3038
		private static readonly IntPtr NativeFieldInfoPtr_width;

		// Token: 0x04000BDF RID: 3039
		private static readonly IntPtr NativeFieldInfoPtr_height;

		// Token: 0x04000BE0 RID: 3040
		private static readonly IntPtr NativeFieldInfoPtr_xOffset;

		// Token: 0x04000BE1 RID: 3041
		private static readonly IntPtr NativeFieldInfoPtr_yOffset;

		// Token: 0x04000BE2 RID: 3042
		private static readonly IntPtr NativeFieldInfoPtr_xAdvance;

		// Token: 0x04000BE3 RID: 3043
		private static readonly IntPtr NativeFieldInfoPtr_scale;

		// Token: 0x04000BE4 RID: 3044
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
