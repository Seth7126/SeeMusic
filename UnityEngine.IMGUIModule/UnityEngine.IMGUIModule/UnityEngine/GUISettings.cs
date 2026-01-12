using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000044 RID: 68
	[Serializable]
	public sealed class GUISettings : Object
	{
		// Token: 0x0600035A RID: 858 RVA: 0x0000FAB0 File Offset: 0x0000DCB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1087180, XrefRangeEnd = 1087182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Internal_GetCursorFlashSpeed()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISettings.NativeMethodInfoPtr_Internal_GetCursorFlashSpeed_Private_Static_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600035B RID: 859 RVA: 0x0000FAF4 File Offset: 0x0000DCF4
		// (set) Token: 0x0600036D RID: 877 RVA: 0x0000FF69 File Offset: 0x0000E169
		public unsafe bool doubleClickSelectsWord
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1043756, RefRangeEnd = 1043758, XrefRangeStart = 1043756, XrefRangeEnd = 1043758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISettings.NativeMethodInfoPtr_get_doubleClickSelectsWord_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_DoubleClickSelectsWord = value;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x0600035C RID: 860 RVA: 0x0000FB44 File Offset: 0x0000DD44
		// (set) Token: 0x0600036E RID: 878 RVA: 0x0000FF73 File Offset: 0x0000E173
		public unsafe bool tripleClickSelectsLine
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISettings.NativeMethodInfoPtr_get_tripleClickSelectsLine_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_TripleClickSelectsLine = value;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x0600035D RID: 861 RVA: 0x0000FB94 File Offset: 0x0000DD94
		// (set) Token: 0x0600036F RID: 879 RVA: 0x0000FF7D File Offset: 0x0000E17D
		public unsafe Color cursorColor
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISettings.NativeMethodInfoPtr_get_cursorColor_Public_get_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_CursorColor = value;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600035E RID: 862 RVA: 0x0000FBE4 File Offset: 0x0000DDE4
		// (set) Token: 0x06000370 RID: 880 RVA: 0x0000FF87 File Offset: 0x0000E187
		public unsafe float cursorFlashSpeed
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1087182, XrefRangeEnd = 1087184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISettings.NativeMethodInfoPtr_get_cursorFlashSpeed_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_CursorFlashSpeed = value;
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600035F RID: 863 RVA: 0x0000FC34 File Offset: 0x0000DE34
		// (set) Token: 0x06000371 RID: 881 RVA: 0x0000FF91 File Offset: 0x0000E191
		public unsafe Color selectionColor
		{
			[CallerCount(22)]
			[CachedScanResults(RefRangeStart = 1087184, RefRangeEnd = 1087206, XrefRangeStart = 1087184, XrefRangeEnd = 1087184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISettings.NativeMethodInfoPtr_get_selectionColor_Public_get_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_SelectionColor = value;
			}
		}

		// Token: 0x06000360 RID: 864 RVA: 0x0000FC84 File Offset: 0x0000DE84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1087206, XrefRangeEnd = 1087207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GUISettings()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GUISettings>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISettings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000361 RID: 865 RVA: 0x0000FCD0 File Offset: 0x0000DED0
		// Note: this type is marked as 'beforefieldinit'.
		static GUISettings()
		{
			Il2CppClassPointerStore<GUISettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.IMGUIModule.dll", "UnityEngine", "GUISettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GUISettings>.NativeClassPtr);
			GUISettings.NativeFieldInfoPtr_m_DoubleClickSelectsWord = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUISettings>.NativeClassPtr, "m_DoubleClickSelectsWord");
			GUISettings.NativeFieldInfoPtr_m_TripleClickSelectsLine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUISettings>.NativeClassPtr, "m_TripleClickSelectsLine");
			GUISettings.NativeFieldInfoPtr_m_CursorColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUISettings>.NativeClassPtr, "m_CursorColor");
			GUISettings.NativeFieldInfoPtr_m_CursorFlashSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUISettings>.NativeClassPtr, "m_CursorFlashSpeed");
			GUISettings.NativeFieldInfoPtr_m_SelectionColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUISettings>.NativeClassPtr, "m_SelectionColor");
			GUISettings.NativeMethodInfoPtr_Internal_GetCursorFlashSpeed_Private_Static_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISettings>.NativeClassPtr, 100663599);
			GUISettings.NativeMethodInfoPtr_get_doubleClickSelectsWord_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISettings>.NativeClassPtr, 100663600);
			GUISettings.NativeMethodInfoPtr_get_tripleClickSelectsLine_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISettings>.NativeClassPtr, 100663601);
			GUISettings.NativeMethodInfoPtr_get_cursorColor_Public_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISettings>.NativeClassPtr, 100663602);
			GUISettings.NativeMethodInfoPtr_get_cursorFlashSpeed_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISettings>.NativeClassPtr, 100663603);
			GUISettings.NativeMethodInfoPtr_get_selectionColor_Public_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISettings>.NativeClassPtr, 100663604);
			GUISettings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISettings>.NativeClassPtr, 100663605);
		}

		// Token: 0x06000362 RID: 866 RVA: 0x000036CA File Offset: 0x000018CA
		public GUISettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000363 RID: 867 RVA: 0x0000FDF0 File Offset: 0x0000DFF0
		// (set) Token: 0x06000364 RID: 868 RVA: 0x0000FE18 File Offset: 0x0000E018
		public unsafe bool m_DoubleClickSelectsWord
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISettings.NativeFieldInfoPtr_m_DoubleClickSelectsWord);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISettings.NativeFieldInfoPtr_m_DoubleClickSelectsWord)) = value;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000365 RID: 869 RVA: 0x0000FE3C File Offset: 0x0000E03C
		// (set) Token: 0x06000366 RID: 870 RVA: 0x0000FE64 File Offset: 0x0000E064
		public unsafe bool m_TripleClickSelectsLine
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISettings.NativeFieldInfoPtr_m_TripleClickSelectsLine);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISettings.NativeFieldInfoPtr_m_TripleClickSelectsLine)) = value;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000367 RID: 871 RVA: 0x0000FE88 File Offset: 0x0000E088
		// (set) Token: 0x06000368 RID: 872 RVA: 0x0000FEB0 File Offset: 0x0000E0B0
		public unsafe Color m_CursorColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISettings.NativeFieldInfoPtr_m_CursorColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISettings.NativeFieldInfoPtr_m_CursorColor)) = value;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000369 RID: 873 RVA: 0x0000FED4 File Offset: 0x0000E0D4
		// (set) Token: 0x0600036A RID: 874 RVA: 0x0000FEFC File Offset: 0x0000E0FC
		public unsafe float m_CursorFlashSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISettings.NativeFieldInfoPtr_m_CursorFlashSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISettings.NativeFieldInfoPtr_m_CursorFlashSpeed)) = value;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600036B RID: 875 RVA: 0x0000FF20 File Offset: 0x0000E120
		// (set) Token: 0x0600036C RID: 876 RVA: 0x0000FF48 File Offset: 0x0000E148
		public unsafe Color m_SelectionColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISettings.NativeFieldInfoPtr_m_SelectionColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISettings.NativeFieldInfoPtr_m_SelectionColor)) = value;
			}
		}

		// Token: 0x040001D1 RID: 465
		private static readonly IntPtr NativeFieldInfoPtr_m_DoubleClickSelectsWord;

		// Token: 0x040001D2 RID: 466
		private static readonly IntPtr NativeFieldInfoPtr_m_TripleClickSelectsLine;

		// Token: 0x040001D3 RID: 467
		private static readonly IntPtr NativeFieldInfoPtr_m_CursorColor;

		// Token: 0x040001D4 RID: 468
		private static readonly IntPtr NativeFieldInfoPtr_m_CursorFlashSpeed;

		// Token: 0x040001D5 RID: 469
		private static readonly IntPtr NativeFieldInfoPtr_m_SelectionColor;

		// Token: 0x040001D6 RID: 470
		private static readonly IntPtr NativeMethodInfoPtr_Internal_GetCursorFlashSpeed_Private_Static_Single_0;

		// Token: 0x040001D7 RID: 471
		private static readonly IntPtr NativeMethodInfoPtr_get_doubleClickSelectsWord_Public_get_Boolean_0;

		// Token: 0x040001D8 RID: 472
		private static readonly IntPtr NativeMethodInfoPtr_get_tripleClickSelectsLine_Public_get_Boolean_0;

		// Token: 0x040001D9 RID: 473
		private static readonly IntPtr NativeMethodInfoPtr_get_cursorColor_Public_get_Color_0;

		// Token: 0x040001DA RID: 474
		private static readonly IntPtr NativeMethodInfoPtr_get_cursorFlashSpeed_Public_get_Single_0;

		// Token: 0x040001DB RID: 475
		private static readonly IntPtr NativeMethodInfoPtr_get_selectionColor_Public_get_Color_0;

		// Token: 0x040001DC RID: 476
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
