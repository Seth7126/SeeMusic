using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.TextCore
{
	// Token: 0x02000005 RID: 5
	[Serializable]
	[StructLayout(2)]
	public struct GlyphMetrics
	{
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00003FDC File Offset: 0x000021DC
		// (set) Token: 0x06000077 RID: 119 RVA: 0x0000440E File Offset: 0x0000260E
		public unsafe float width
		{
			[CallerCount(423)]
			[CachedScanResults(RefRangeStart = 749476, RefRangeEnd = 749899, XrefRangeStart = 749476, XrefRangeEnd = 749899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GlyphMetrics.NativeMethodInfoPtr_get_width_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Width = value;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600006D RID: 109 RVA: 0x00004020 File Offset: 0x00002220
		// (set) Token: 0x06000078 RID: 120 RVA: 0x00004418 File Offset: 0x00002618
		public unsafe float height
		{
			[CallerCount(451)]
			[CachedScanResults(RefRangeStart = 749950, RefRangeEnd = 750401, XrefRangeStart = 749950, XrefRangeEnd = 750401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GlyphMetrics.NativeMethodInfoPtr_get_height_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Height = value;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600006E RID: 110 RVA: 0x00004064 File Offset: 0x00002264
		// (set) Token: 0x06000079 RID: 121 RVA: 0x00004422 File Offset: 0x00002622
		public unsafe float horizontalBearingX
		{
			[CallerCount(1004)]
			[CachedScanResults(RefRangeStart = 750401, RefRangeEnd = 751405, XrefRangeStart = 750401, XrefRangeEnd = 751405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GlyphMetrics.NativeMethodInfoPtr_get_horizontalBearingX_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_HorizontalBearingX = value;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600006F RID: 111 RVA: 0x000040A8 File Offset: 0x000022A8
		// (set) Token: 0x0600007A RID: 122 RVA: 0x0000442C File Offset: 0x0000262C
		public unsafe float horizontalBearingY
		{
			[CallerCount(976)]
			[CachedScanResults(RefRangeStart = 751405, RefRangeEnd = 752381, XrefRangeStart = 751405, XrefRangeEnd = 752381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GlyphMetrics.NativeMethodInfoPtr_get_horizontalBearingY_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_HorizontalBearingY = value;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000070 RID: 112 RVA: 0x000040EC File Offset: 0x000022EC
		// (set) Token: 0x0600007B RID: 123 RVA: 0x00004436 File Offset: 0x00002636
		public unsafe float horizontalAdvance
		{
			[CallerCount(15)]
			[CachedScanResults(RefRangeStart = 1167718, RefRangeEnd = 1167733, XrefRangeStart = 1167718, XrefRangeEnd = 1167718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GlyphMetrics.NativeMethodInfoPtr_get_horizontalAdvance_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_HorizontalAdvance = value;
			}
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00004130 File Offset: 0x00002330
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1167733, RefRangeEnd = 1167738, XrefRangeStart = 1167733, XrefRangeEnd = 1167733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GlyphMetrics(float width, float height, float bearingX, float bearingY, float advance)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bearingX;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bearingY;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref advance;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GlyphMetrics.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_Single_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x000041C4 File Offset: 0x000023C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1167738, XrefRangeEnd = 1167742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GlyphMetrics.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00004208 File Offset: 0x00002408
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1167742, XrefRangeEnd = 1167746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GlyphMetrics.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00004260 File Offset: 0x00002460
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1167746, XrefRangeEnd = 1167752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(GlyphMetrics other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GlyphMetrics.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_GlyphMetrics_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000075 RID: 117 RVA: 0x000042B4 File Offset: 0x000024B4
		// Note: this type is marked as 'beforefieldinit'.
		static GlyphMetrics()
		{
			Il2CppClassPointerStore<GlyphMetrics>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TextCoreFontEngineModule.dll", "UnityEngine.TextCore", "GlyphMetrics");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GlyphMetrics>.NativeClassPtr);
			GlyphMetrics.NativeFieldInfoPtr_m_Width = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GlyphMetrics>.NativeClassPtr, "m_Width");
			GlyphMetrics.NativeFieldInfoPtr_m_Height = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GlyphMetrics>.NativeClassPtr, "m_Height");
			GlyphMetrics.NativeFieldInfoPtr_m_HorizontalBearingX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GlyphMetrics>.NativeClassPtr, "m_HorizontalBearingX");
			GlyphMetrics.NativeFieldInfoPtr_m_HorizontalBearingY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GlyphMetrics>.NativeClassPtr, "m_HorizontalBearingY");
			GlyphMetrics.NativeFieldInfoPtr_m_HorizontalAdvance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GlyphMetrics>.NativeClassPtr, "m_HorizontalAdvance");
			GlyphMetrics.NativeMethodInfoPtr_get_width_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GlyphMetrics>.NativeClassPtr, 100663345);
			GlyphMetrics.NativeMethodInfoPtr_get_height_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GlyphMetrics>.NativeClassPtr, 100663346);
			GlyphMetrics.NativeMethodInfoPtr_get_horizontalBearingX_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GlyphMetrics>.NativeClassPtr, 100663347);
			GlyphMetrics.NativeMethodInfoPtr_get_horizontalBearingY_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GlyphMetrics>.NativeClassPtr, 100663348);
			GlyphMetrics.NativeMethodInfoPtr_get_horizontalAdvance_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GlyphMetrics>.NativeClassPtr, 100663349);
			GlyphMetrics.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GlyphMetrics>.NativeClassPtr, 100663350);
			GlyphMetrics.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GlyphMetrics>.NativeClassPtr, 100663351);
			GlyphMetrics.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GlyphMetrics>.NativeClassPtr, 100663352);
			GlyphMetrics.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_GlyphMetrics_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GlyphMetrics>.NativeClassPtr, 100663353);
		}

		// Token: 0x06000076 RID: 118 RVA: 0x000043FC File Offset: 0x000025FC
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<GlyphMetrics>.NativeClassPtr, ref this));
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00004440 File Offset: 0x00002640
		public static bool operator ==(GlyphMetrics lhs, GlyphMetrics rhs)
		{
			return lhs.width == rhs.width && lhs.height == rhs.height && lhs.horizontalBearingX == rhs.horizontalBearingX && lhs.horizontalBearingY == rhs.horizontalBearingY && lhs.horizontalAdvance == rhs.horizontalAdvance;
		}

		// Token: 0x0600007D RID: 125 RVA: 0x000044A8 File Offset: 0x000026A8
		public static bool operator !=(GlyphMetrics lhs, GlyphMetrics rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x04000054 RID: 84
		private static readonly IntPtr NativeFieldInfoPtr_m_Width;

		// Token: 0x04000055 RID: 85
		private static readonly IntPtr NativeFieldInfoPtr_m_Height;

		// Token: 0x04000056 RID: 86
		private static readonly IntPtr NativeFieldInfoPtr_m_HorizontalBearingX;

		// Token: 0x04000057 RID: 87
		private static readonly IntPtr NativeFieldInfoPtr_m_HorizontalBearingY;

		// Token: 0x04000058 RID: 88
		private static readonly IntPtr NativeFieldInfoPtr_m_HorizontalAdvance;

		// Token: 0x04000059 RID: 89
		private static readonly IntPtr NativeMethodInfoPtr_get_width_Public_get_Single_0;

		// Token: 0x0400005A RID: 90
		private static readonly IntPtr NativeMethodInfoPtr_get_height_Public_get_Single_0;

		// Token: 0x0400005B RID: 91
		private static readonly IntPtr NativeMethodInfoPtr_get_horizontalBearingX_Public_get_Single_0;

		// Token: 0x0400005C RID: 92
		private static readonly IntPtr NativeMethodInfoPtr_get_horizontalBearingY_Public_get_Single_0;

		// Token: 0x0400005D RID: 93
		private static readonly IntPtr NativeMethodInfoPtr_get_horizontalAdvance_Public_get_Single_0;

		// Token: 0x0400005E RID: 94
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_Single_0;

		// Token: 0x0400005F RID: 95
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000060 RID: 96
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000061 RID: 97
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_GlyphMetrics_0;

		// Token: 0x04000062 RID: 98
		[FieldOffset(0)]
		public float m_Width;

		// Token: 0x04000063 RID: 99
		[FieldOffset(4)]
		public float m_Height;

		// Token: 0x04000064 RID: 100
		[FieldOffset(8)]
		public float m_HorizontalBearingX;

		// Token: 0x04000065 RID: 101
		[FieldOffset(12)]
		public float m_HorizontalBearingY;

		// Token: 0x04000066 RID: 102
		[FieldOffset(16)]
		public float m_HorizontalAdvance;
	}
}
