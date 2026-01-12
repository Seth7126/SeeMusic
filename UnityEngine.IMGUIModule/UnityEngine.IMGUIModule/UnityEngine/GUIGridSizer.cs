using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace UnityEngine
{
	// Token: 0x0200006F RID: 111
	public sealed class GUIGridSizer : GUILayoutEntry
	{
		// Token: 0x0600059A RID: 1434 RVA: 0x000199E4 File Offset: 0x00017BE4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1089721, RefRangeEnd = 1089723, XrefRangeStart = 1089696, XrefRangeEnd = 1089721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Rect GetRect(Il2CppReferenceArray<GUIContent> contents, int xCount, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(contents);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref xCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(style);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIGridSizer.NativeMethodInfoPtr_GetRect_Public_Static_Rect_Il2CppReferenceArray_1_GUIContent_Int32_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x00019A80 File Offset: 0x00017C80
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1089745, RefRangeEnd = 1089746, XrefRangeStart = 1089723, XrefRangeEnd = 1089745, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GUIGridSizer(Il2CppReferenceArray<GUIContent> contents, int xCount, GUIStyle buttonStyle, Il2CppReferenceArray<GUILayoutOption> options)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GUIGridSizer>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(contents);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref xCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buttonStyle);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIGridSizer.NativeMethodInfoPtr__ctor_Private_Void_Il2CppReferenceArray_1_GUIContent_Int32_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x0600059C RID: 1436 RVA: 0x00019B28 File Offset: 0x00017D28
		public unsafe int rows
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIGridSizer.NativeMethodInfoPtr_get_rows_Private_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x00019B78 File Offset: 0x00017D78
		// Note: this type is marked as 'beforefieldinit'.
		static GUIGridSizer()
		{
			Il2CppClassPointerStore<GUIGridSizer>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.IMGUIModule.dll", "UnityEngine", "GUIGridSizer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GUIGridSizer>.NativeClassPtr);
			GUIGridSizer.NativeFieldInfoPtr_m_Count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIGridSizer>.NativeClassPtr, "m_Count");
			GUIGridSizer.NativeFieldInfoPtr_m_XCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIGridSizer>.NativeClassPtr, "m_XCount");
			GUIGridSizer.NativeFieldInfoPtr_m_MinButtonWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIGridSizer>.NativeClassPtr, "m_MinButtonWidth");
			GUIGridSizer.NativeFieldInfoPtr_m_MaxButtonWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIGridSizer>.NativeClassPtr, "m_MaxButtonWidth");
			GUIGridSizer.NativeFieldInfoPtr_m_MinButtonHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIGridSizer>.NativeClassPtr, "m_MinButtonHeight");
			GUIGridSizer.NativeFieldInfoPtr_m_MaxButtonHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIGridSizer>.NativeClassPtr, "m_MaxButtonHeight");
			GUIGridSizer.NativeMethodInfoPtr_GetRect_Public_Static_Rect_Il2CppReferenceArray_1_GUIContent_Int32_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIGridSizer>.NativeClassPtr, 100663858);
			GUIGridSizer.NativeMethodInfoPtr__ctor_Private_Void_Il2CppReferenceArray_1_GUIContent_Int32_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIGridSizer>.NativeClassPtr, 100663859);
			GUIGridSizer.NativeMethodInfoPtr_get_rows_Private_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIGridSizer>.NativeClassPtr, 100663860);
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x00019C5C File Offset: 0x00017E5C
		public GUIGridSizer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x00019C68 File Offset: 0x00017E68
		// (set) Token: 0x060005A0 RID: 1440 RVA: 0x00019C90 File Offset: 0x00017E90
		public unsafe int m_Count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIGridSizer.NativeFieldInfoPtr_m_Count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIGridSizer.NativeFieldInfoPtr_m_Count)) = value;
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060005A1 RID: 1441 RVA: 0x00019CB4 File Offset: 0x00017EB4
		// (set) Token: 0x060005A2 RID: 1442 RVA: 0x00019CDC File Offset: 0x00017EDC
		public unsafe int m_XCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIGridSizer.NativeFieldInfoPtr_m_XCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIGridSizer.NativeFieldInfoPtr_m_XCount)) = value;
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060005A3 RID: 1443 RVA: 0x00019D00 File Offset: 0x00017F00
		// (set) Token: 0x060005A4 RID: 1444 RVA: 0x00019D28 File Offset: 0x00017F28
		public unsafe float m_MinButtonWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIGridSizer.NativeFieldInfoPtr_m_MinButtonWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIGridSizer.NativeFieldInfoPtr_m_MinButtonWidth)) = value;
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060005A5 RID: 1445 RVA: 0x00019D4C File Offset: 0x00017F4C
		// (set) Token: 0x060005A6 RID: 1446 RVA: 0x00019D74 File Offset: 0x00017F74
		public unsafe float m_MaxButtonWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIGridSizer.NativeFieldInfoPtr_m_MaxButtonWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIGridSizer.NativeFieldInfoPtr_m_MaxButtonWidth)) = value;
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x00019D98 File Offset: 0x00017F98
		// (set) Token: 0x060005A8 RID: 1448 RVA: 0x00019DC0 File Offset: 0x00017FC0
		public unsafe float m_MinButtonHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIGridSizer.NativeFieldInfoPtr_m_MinButtonHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIGridSizer.NativeFieldInfoPtr_m_MinButtonHeight)) = value;
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x00019DE4 File Offset: 0x00017FE4
		// (set) Token: 0x060005AA RID: 1450 RVA: 0x00019E0C File Offset: 0x0001800C
		public unsafe float m_MaxButtonHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIGridSizer.NativeFieldInfoPtr_m_MaxButtonHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIGridSizer.NativeFieldInfoPtr_m_MaxButtonHeight)) = value;
			}
		}

		// Token: 0x04000345 RID: 837
		private static readonly IntPtr NativeFieldInfoPtr_m_Count;

		// Token: 0x04000346 RID: 838
		private static readonly IntPtr NativeFieldInfoPtr_m_XCount;

		// Token: 0x04000347 RID: 839
		private static readonly IntPtr NativeFieldInfoPtr_m_MinButtonWidth;

		// Token: 0x04000348 RID: 840
		private static readonly IntPtr NativeFieldInfoPtr_m_MaxButtonWidth;

		// Token: 0x04000349 RID: 841
		private static readonly IntPtr NativeFieldInfoPtr_m_MinButtonHeight;

		// Token: 0x0400034A RID: 842
		private static readonly IntPtr NativeFieldInfoPtr_m_MaxButtonHeight;

		// Token: 0x0400034B RID: 843
		private static readonly IntPtr NativeMethodInfoPtr_GetRect_Public_Static_Rect_Il2CppReferenceArray_1_GUIContent_Int32_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x0400034C RID: 844
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Il2CppReferenceArray_1_GUIContent_Int32_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x0400034D RID: 845
		private static readonly IntPtr NativeMethodInfoPtr_get_rows_Private_get_Int32_0;
	}
}
