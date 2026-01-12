using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x0200022E RID: 558
	public sealed class Internal_DrawTextureArguments : ValueType
	{
		// Token: 0x06000B4C RID: 2892 RVA: 0x00023BC4 File Offset: 0x00021DC4
		// Note: this type is marked as 'beforefieldinit'.
		static Internal_DrawTextureArguments()
		{
			Il2CppClassPointerStore<Internal_DrawTextureArguments>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "Internal_DrawTextureArguments");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Internal_DrawTextureArguments>.NativeClassPtr);
			Internal_DrawTextureArguments.NativeFieldInfoPtr_screenRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Internal_DrawTextureArguments>.NativeClassPtr, "screenRect");
			Internal_DrawTextureArguments.NativeFieldInfoPtr_sourceRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Internal_DrawTextureArguments>.NativeClassPtr, "sourceRect");
			Internal_DrawTextureArguments.NativeFieldInfoPtr_leftBorder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Internal_DrawTextureArguments>.NativeClassPtr, "leftBorder");
			Internal_DrawTextureArguments.NativeFieldInfoPtr_rightBorder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Internal_DrawTextureArguments>.NativeClassPtr, "rightBorder");
			Internal_DrawTextureArguments.NativeFieldInfoPtr_topBorder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Internal_DrawTextureArguments>.NativeClassPtr, "topBorder");
			Internal_DrawTextureArguments.NativeFieldInfoPtr_bottomBorder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Internal_DrawTextureArguments>.NativeClassPtr, "bottomBorder");
			Internal_DrawTextureArguments.NativeFieldInfoPtr_leftBorderColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Internal_DrawTextureArguments>.NativeClassPtr, "leftBorderColor");
			Internal_DrawTextureArguments.NativeFieldInfoPtr_rightBorderColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Internal_DrawTextureArguments>.NativeClassPtr, "rightBorderColor");
			Internal_DrawTextureArguments.NativeFieldInfoPtr_topBorderColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Internal_DrawTextureArguments>.NativeClassPtr, "topBorderColor");
			Internal_DrawTextureArguments.NativeFieldInfoPtr_bottomBorderColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Internal_DrawTextureArguments>.NativeClassPtr, "bottomBorderColor");
			Internal_DrawTextureArguments.NativeFieldInfoPtr_color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Internal_DrawTextureArguments>.NativeClassPtr, "color");
			Internal_DrawTextureArguments.NativeFieldInfoPtr_borderWidths = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Internal_DrawTextureArguments>.NativeClassPtr, "borderWidths");
			Internal_DrawTextureArguments.NativeFieldInfoPtr_cornerRadiuses = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Internal_DrawTextureArguments>.NativeClassPtr, "cornerRadiuses");
			Internal_DrawTextureArguments.NativeFieldInfoPtr_smoothCorners = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Internal_DrawTextureArguments>.NativeClassPtr, "smoothCorners");
			Internal_DrawTextureArguments.NativeFieldInfoPtr_pass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Internal_DrawTextureArguments>.NativeClassPtr, "pass");
			Internal_DrawTextureArguments.NativeFieldInfoPtr_texture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Internal_DrawTextureArguments>.NativeClassPtr, "texture");
			Internal_DrawTextureArguments.NativeFieldInfoPtr_mat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Internal_DrawTextureArguments>.NativeClassPtr, "mat");
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x00004B12 File Offset: 0x00002D12
		public Internal_DrawTextureArguments(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x00023D48 File Offset: 0x00021F48
		public Internal_DrawTextureArguments()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Internal_DrawTextureArguments>.NativeClassPtr))
		{
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000B4F RID: 2895 RVA: 0x00023D5C File Offset: 0x00021F5C
		// (set) Token: 0x06000B50 RID: 2896 RVA: 0x00023D84 File Offset: 0x00021F84
		public unsafe Rect screenRect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Internal_DrawTextureArguments.NativeFieldInfoPtr_screenRect);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Internal_DrawTextureArguments.NativeFieldInfoPtr_screenRect)) = value;
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000B51 RID: 2897 RVA: 0x00023DA8 File Offset: 0x00021FA8
		// (set) Token: 0x06000B52 RID: 2898 RVA: 0x00023DD0 File Offset: 0x00021FD0
		public unsafe Rect sourceRect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Internal_DrawTextureArguments.NativeFieldInfoPtr_sourceRect);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Internal_DrawTextureArguments.NativeFieldInfoPtr_sourceRect)) = value;
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000B53 RID: 2899 RVA: 0x00023DF4 File Offset: 0x00021FF4
		// (set) Token: 0x06000B54 RID: 2900 RVA: 0x00023E1C File Offset: 0x0002201C
		public unsafe int leftBorder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Internal_DrawTextureArguments.NativeFieldInfoPtr_leftBorder);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Internal_DrawTextureArguments.NativeFieldInfoPtr_leftBorder)) = value;
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000B55 RID: 2901 RVA: 0x00023E40 File Offset: 0x00022040
		// (set) Token: 0x06000B56 RID: 2902 RVA: 0x00023E68 File Offset: 0x00022068
		public unsafe int rightBorder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Internal_DrawTextureArguments.NativeFieldInfoPtr_rightBorder);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Internal_DrawTextureArguments.NativeFieldInfoPtr_rightBorder)) = value;
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000B57 RID: 2903 RVA: 0x00023E8C File Offset: 0x0002208C
		// (set) Token: 0x06000B58 RID: 2904 RVA: 0x00023EB4 File Offset: 0x000220B4
		public unsafe int topBorder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Internal_DrawTextureArguments.NativeFieldInfoPtr_topBorder);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Internal_DrawTextureArguments.NativeFieldInfoPtr_topBorder)) = value;
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000B59 RID: 2905 RVA: 0x00023ED8 File Offset: 0x000220D8
		// (set) Token: 0x06000B5A RID: 2906 RVA: 0x00023F00 File Offset: 0x00022100
		public unsafe int bottomBorder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Internal_DrawTextureArguments.NativeFieldInfoPtr_bottomBorder);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Internal_DrawTextureArguments.NativeFieldInfoPtr_bottomBorder)) = value;
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000B5B RID: 2907 RVA: 0x00023F24 File Offset: 0x00022124
		// (set) Token: 0x06000B5C RID: 2908 RVA: 0x00023F4C File Offset: 0x0002214C
		public unsafe Color leftBorderColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Internal_DrawTextureArguments.NativeFieldInfoPtr_leftBorderColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Internal_DrawTextureArguments.NativeFieldInfoPtr_leftBorderColor)) = value;
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000B5D RID: 2909 RVA: 0x00023F70 File Offset: 0x00022170
		// (set) Token: 0x06000B5E RID: 2910 RVA: 0x00023F98 File Offset: 0x00022198
		public unsafe Color rightBorderColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Internal_DrawTextureArguments.NativeFieldInfoPtr_rightBorderColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Internal_DrawTextureArguments.NativeFieldInfoPtr_rightBorderColor)) = value;
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000B5F RID: 2911 RVA: 0x00023FBC File Offset: 0x000221BC
		// (set) Token: 0x06000B60 RID: 2912 RVA: 0x00023FE4 File Offset: 0x000221E4
		public unsafe Color topBorderColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Internal_DrawTextureArguments.NativeFieldInfoPtr_topBorderColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Internal_DrawTextureArguments.NativeFieldInfoPtr_topBorderColor)) = value;
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000B61 RID: 2913 RVA: 0x00024008 File Offset: 0x00022208
		// (set) Token: 0x06000B62 RID: 2914 RVA: 0x00024030 File Offset: 0x00022230
		public unsafe Color bottomBorderColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Internal_DrawTextureArguments.NativeFieldInfoPtr_bottomBorderColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Internal_DrawTextureArguments.NativeFieldInfoPtr_bottomBorderColor)) = value;
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000B63 RID: 2915 RVA: 0x00024054 File Offset: 0x00022254
		// (set) Token: 0x06000B64 RID: 2916 RVA: 0x0002407C File Offset: 0x0002227C
		public unsafe Color color
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Internal_DrawTextureArguments.NativeFieldInfoPtr_color);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Internal_DrawTextureArguments.NativeFieldInfoPtr_color)) = value;
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000B65 RID: 2917 RVA: 0x000240A0 File Offset: 0x000222A0
		// (set) Token: 0x06000B66 RID: 2918 RVA: 0x000240C8 File Offset: 0x000222C8
		public unsafe Vector4 borderWidths
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Internal_DrawTextureArguments.NativeFieldInfoPtr_borderWidths);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Internal_DrawTextureArguments.NativeFieldInfoPtr_borderWidths)) = value;
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000B67 RID: 2919 RVA: 0x000240EC File Offset: 0x000222EC
		// (set) Token: 0x06000B68 RID: 2920 RVA: 0x00024114 File Offset: 0x00022314
		public unsafe Vector4 cornerRadiuses
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Internal_DrawTextureArguments.NativeFieldInfoPtr_cornerRadiuses);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Internal_DrawTextureArguments.NativeFieldInfoPtr_cornerRadiuses)) = value;
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000B69 RID: 2921 RVA: 0x00024138 File Offset: 0x00022338
		// (set) Token: 0x06000B6A RID: 2922 RVA: 0x00024160 File Offset: 0x00022360
		public unsafe bool smoothCorners
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Internal_DrawTextureArguments.NativeFieldInfoPtr_smoothCorners);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Internal_DrawTextureArguments.NativeFieldInfoPtr_smoothCorners)) = value;
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000B6B RID: 2923 RVA: 0x00024184 File Offset: 0x00022384
		// (set) Token: 0x06000B6C RID: 2924 RVA: 0x000241AC File Offset: 0x000223AC
		public unsafe int pass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Internal_DrawTextureArguments.NativeFieldInfoPtr_pass);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Internal_DrawTextureArguments.NativeFieldInfoPtr_pass)) = value;
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000B6D RID: 2925 RVA: 0x000241D0 File Offset: 0x000223D0
		// (set) Token: 0x06000B6E RID: 2926 RVA: 0x00024204 File Offset: 0x00022404
		public unsafe Texture texture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Internal_DrawTextureArguments.NativeFieldInfoPtr_texture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Internal_DrawTextureArguments.NativeFieldInfoPtr_texture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000B6F RID: 2927 RVA: 0x0002422C File Offset: 0x0002242C
		// (set) Token: 0x06000B70 RID: 2928 RVA: 0x00024260 File Offset: 0x00022460
		public unsafe Material mat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Internal_DrawTextureArguments.NativeFieldInfoPtr_mat);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Internal_DrawTextureArguments.NativeFieldInfoPtr_mat), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400069F RID: 1695
		private static readonly IntPtr NativeFieldInfoPtr_screenRect;

		// Token: 0x040006A0 RID: 1696
		private static readonly IntPtr NativeFieldInfoPtr_sourceRect;

		// Token: 0x040006A1 RID: 1697
		private static readonly IntPtr NativeFieldInfoPtr_leftBorder;

		// Token: 0x040006A2 RID: 1698
		private static readonly IntPtr NativeFieldInfoPtr_rightBorder;

		// Token: 0x040006A3 RID: 1699
		private static readonly IntPtr NativeFieldInfoPtr_topBorder;

		// Token: 0x040006A4 RID: 1700
		private static readonly IntPtr NativeFieldInfoPtr_bottomBorder;

		// Token: 0x040006A5 RID: 1701
		private static readonly IntPtr NativeFieldInfoPtr_leftBorderColor;

		// Token: 0x040006A6 RID: 1702
		private static readonly IntPtr NativeFieldInfoPtr_rightBorderColor;

		// Token: 0x040006A7 RID: 1703
		private static readonly IntPtr NativeFieldInfoPtr_topBorderColor;

		// Token: 0x040006A8 RID: 1704
		private static readonly IntPtr NativeFieldInfoPtr_bottomBorderColor;

		// Token: 0x040006A9 RID: 1705
		private static readonly IntPtr NativeFieldInfoPtr_color;

		// Token: 0x040006AA RID: 1706
		private static readonly IntPtr NativeFieldInfoPtr_borderWidths;

		// Token: 0x040006AB RID: 1707
		private static readonly IntPtr NativeFieldInfoPtr_cornerRadiuses;

		// Token: 0x040006AC RID: 1708
		private static readonly IntPtr NativeFieldInfoPtr_smoothCorners;

		// Token: 0x040006AD RID: 1709
		private static readonly IntPtr NativeFieldInfoPtr_pass;

		// Token: 0x040006AE RID: 1710
		private static readonly IntPtr NativeFieldInfoPtr_texture;

		// Token: 0x040006AF RID: 1711
		private static readonly IntPtr NativeFieldInfoPtr_mat;
	}
}
