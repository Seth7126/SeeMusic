using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine
{
	// Token: 0x02000072 RID: 114
	public sealed class GUIScrollGroup : GUILayoutGroup
	{
		// Token: 0x060005F3 RID: 1523 RVA: 0x0001AFE8 File Offset: 0x000191E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1090144, XrefRangeEnd = 1090162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GUIScrollGroup()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GUIScrollGroup>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIScrollGroup.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x0001B034 File Offset: 0x00019234
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1090162, XrefRangeEnd = 1090163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void CalcWidth()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIScrollGroup.NativeMethodInfoPtr_CalcWidth_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x0001B078 File Offset: 0x00019278
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1090163, XrefRangeEnd = 1090172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetHorizontal(float x, float width)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIScrollGroup.NativeMethodInfoPtr_SetHorizontal_Public_Virtual_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x0001B0E0 File Offset: 0x000192E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1090172, XrefRangeEnd = 1090176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void CalcHeight()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIScrollGroup.NativeMethodInfoPtr_CalcHeight_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x0001B124 File Offset: 0x00019324
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1090176, XrefRangeEnd = 1090181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetVertical(float y, float height)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref y;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIScrollGroup.NativeMethodInfoPtr_SetVertical_Public_Virtual_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x0001B18C File Offset: 0x0001938C
		// Note: this type is marked as 'beforefieldinit'.
		static GUIScrollGroup()
		{
			Il2CppClassPointerStore<GUIScrollGroup>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.IMGUIModule.dll", "UnityEngine", "GUIScrollGroup");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GUIScrollGroup>.NativeClassPtr);
			GUIScrollGroup.NativeFieldInfoPtr_calcMinWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIScrollGroup>.NativeClassPtr, "calcMinWidth");
			GUIScrollGroup.NativeFieldInfoPtr_calcMaxWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIScrollGroup>.NativeClassPtr, "calcMaxWidth");
			GUIScrollGroup.NativeFieldInfoPtr_calcMinHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIScrollGroup>.NativeClassPtr, "calcMinHeight");
			GUIScrollGroup.NativeFieldInfoPtr_calcMaxHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIScrollGroup>.NativeClassPtr, "calcMaxHeight");
			GUIScrollGroup.NativeFieldInfoPtr_clientWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIScrollGroup>.NativeClassPtr, "clientWidth");
			GUIScrollGroup.NativeFieldInfoPtr_clientHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIScrollGroup>.NativeClassPtr, "clientHeight");
			GUIScrollGroup.NativeFieldInfoPtr_allowHorizontalScroll = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIScrollGroup>.NativeClassPtr, "allowHorizontalScroll");
			GUIScrollGroup.NativeFieldInfoPtr_allowVerticalScroll = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIScrollGroup>.NativeClassPtr, "allowVerticalScroll");
			GUIScrollGroup.NativeFieldInfoPtr_needsHorizontalScrollbar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIScrollGroup>.NativeClassPtr, "needsHorizontalScrollbar");
			GUIScrollGroup.NativeFieldInfoPtr_needsVerticalScrollbar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIScrollGroup>.NativeClassPtr, "needsVerticalScrollbar");
			GUIScrollGroup.NativeFieldInfoPtr_horizontalScrollbar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIScrollGroup>.NativeClassPtr, "horizontalScrollbar");
			GUIScrollGroup.NativeFieldInfoPtr_verticalScrollbar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIScrollGroup>.NativeClassPtr, "verticalScrollbar");
			GUIScrollGroup.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIScrollGroup>.NativeClassPtr, 100663881);
			GUIScrollGroup.NativeMethodInfoPtr_CalcWidth_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIScrollGroup>.NativeClassPtr, 100663882);
			GUIScrollGroup.NativeMethodInfoPtr_SetHorizontal_Public_Virtual_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIScrollGroup>.NativeClassPtr, 100663883);
			GUIScrollGroup.NativeMethodInfoPtr_CalcHeight_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIScrollGroup>.NativeClassPtr, 100663884);
			GUIScrollGroup.NativeMethodInfoPtr_SetVertical_Public_Virtual_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIScrollGroup>.NativeClassPtr, 100663885);
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x0001B310 File Offset: 0x00019510
		public GUIScrollGroup(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x060005FA RID: 1530 RVA: 0x0001B31C File Offset: 0x0001951C
		// (set) Token: 0x060005FB RID: 1531 RVA: 0x0001B344 File Offset: 0x00019544
		public unsafe float calcMinWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIScrollGroup.NativeFieldInfoPtr_calcMinWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIScrollGroup.NativeFieldInfoPtr_calcMinWidth)) = value;
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x060005FC RID: 1532 RVA: 0x0001B368 File Offset: 0x00019568
		// (set) Token: 0x060005FD RID: 1533 RVA: 0x0001B390 File Offset: 0x00019590
		public unsafe float calcMaxWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIScrollGroup.NativeFieldInfoPtr_calcMaxWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIScrollGroup.NativeFieldInfoPtr_calcMaxWidth)) = value;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x060005FE RID: 1534 RVA: 0x0001B3B4 File Offset: 0x000195B4
		// (set) Token: 0x060005FF RID: 1535 RVA: 0x0001B3DC File Offset: 0x000195DC
		public unsafe float calcMinHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIScrollGroup.NativeFieldInfoPtr_calcMinHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIScrollGroup.NativeFieldInfoPtr_calcMinHeight)) = value;
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000600 RID: 1536 RVA: 0x0001B400 File Offset: 0x00019600
		// (set) Token: 0x06000601 RID: 1537 RVA: 0x0001B428 File Offset: 0x00019628
		public unsafe float calcMaxHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIScrollGroup.NativeFieldInfoPtr_calcMaxHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIScrollGroup.NativeFieldInfoPtr_calcMaxHeight)) = value;
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000602 RID: 1538 RVA: 0x0001B44C File Offset: 0x0001964C
		// (set) Token: 0x06000603 RID: 1539 RVA: 0x0001B474 File Offset: 0x00019674
		public unsafe float clientWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIScrollGroup.NativeFieldInfoPtr_clientWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIScrollGroup.NativeFieldInfoPtr_clientWidth)) = value;
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000604 RID: 1540 RVA: 0x0001B498 File Offset: 0x00019698
		// (set) Token: 0x06000605 RID: 1541 RVA: 0x0001B4C0 File Offset: 0x000196C0
		public unsafe float clientHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIScrollGroup.NativeFieldInfoPtr_clientHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIScrollGroup.NativeFieldInfoPtr_clientHeight)) = value;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000606 RID: 1542 RVA: 0x0001B4E4 File Offset: 0x000196E4
		// (set) Token: 0x06000607 RID: 1543 RVA: 0x0001B50C File Offset: 0x0001970C
		public unsafe bool allowHorizontalScroll
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIScrollGroup.NativeFieldInfoPtr_allowHorizontalScroll);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIScrollGroup.NativeFieldInfoPtr_allowHorizontalScroll)) = value;
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000608 RID: 1544 RVA: 0x0001B530 File Offset: 0x00019730
		// (set) Token: 0x06000609 RID: 1545 RVA: 0x0001B558 File Offset: 0x00019758
		public unsafe bool allowVerticalScroll
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIScrollGroup.NativeFieldInfoPtr_allowVerticalScroll);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIScrollGroup.NativeFieldInfoPtr_allowVerticalScroll)) = value;
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x0600060A RID: 1546 RVA: 0x0001B57C File Offset: 0x0001977C
		// (set) Token: 0x0600060B RID: 1547 RVA: 0x0001B5A4 File Offset: 0x000197A4
		public unsafe bool needsHorizontalScrollbar
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIScrollGroup.NativeFieldInfoPtr_needsHorizontalScrollbar);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIScrollGroup.NativeFieldInfoPtr_needsHorizontalScrollbar)) = value;
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x0600060C RID: 1548 RVA: 0x0001B5C8 File Offset: 0x000197C8
		// (set) Token: 0x0600060D RID: 1549 RVA: 0x0001B5F0 File Offset: 0x000197F0
		public unsafe bool needsVerticalScrollbar
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIScrollGroup.NativeFieldInfoPtr_needsVerticalScrollbar);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIScrollGroup.NativeFieldInfoPtr_needsVerticalScrollbar)) = value;
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x0600060E RID: 1550 RVA: 0x0001B614 File Offset: 0x00019814
		// (set) Token: 0x0600060F RID: 1551 RVA: 0x0001B648 File Offset: 0x00019848
		public unsafe GUIStyle horizontalScrollbar
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIScrollGroup.NativeFieldInfoPtr_horizontalScrollbar);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIScrollGroup.NativeFieldInfoPtr_horizontalScrollbar), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x0001B670 File Offset: 0x00019870
		// (set) Token: 0x06000611 RID: 1553 RVA: 0x0001B6A4 File Offset: 0x000198A4
		public unsafe GUIStyle verticalScrollbar
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIScrollGroup.NativeFieldInfoPtr_verticalScrollbar);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUIScrollGroup.NativeFieldInfoPtr_verticalScrollbar), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000379 RID: 889
		private static readonly IntPtr NativeFieldInfoPtr_calcMinWidth;

		// Token: 0x0400037A RID: 890
		private static readonly IntPtr NativeFieldInfoPtr_calcMaxWidth;

		// Token: 0x0400037B RID: 891
		private static readonly IntPtr NativeFieldInfoPtr_calcMinHeight;

		// Token: 0x0400037C RID: 892
		private static readonly IntPtr NativeFieldInfoPtr_calcMaxHeight;

		// Token: 0x0400037D RID: 893
		private static readonly IntPtr NativeFieldInfoPtr_clientWidth;

		// Token: 0x0400037E RID: 894
		private static readonly IntPtr NativeFieldInfoPtr_clientHeight;

		// Token: 0x0400037F RID: 895
		private static readonly IntPtr NativeFieldInfoPtr_allowHorizontalScroll;

		// Token: 0x04000380 RID: 896
		private static readonly IntPtr NativeFieldInfoPtr_allowVerticalScroll;

		// Token: 0x04000381 RID: 897
		private static readonly IntPtr NativeFieldInfoPtr_needsHorizontalScrollbar;

		// Token: 0x04000382 RID: 898
		private static readonly IntPtr NativeFieldInfoPtr_needsVerticalScrollbar;

		// Token: 0x04000383 RID: 899
		private static readonly IntPtr NativeFieldInfoPtr_horizontalScrollbar;

		// Token: 0x04000384 RID: 900
		private static readonly IntPtr NativeFieldInfoPtr_verticalScrollbar;

		// Token: 0x04000385 RID: 901
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000386 RID: 902
		private static readonly IntPtr NativeMethodInfoPtr_CalcWidth_Public_Virtual_Void_0;

		// Token: 0x04000387 RID: 903
		private static readonly IntPtr NativeMethodInfoPtr_SetHorizontal_Public_Virtual_Void_Single_Single_0;

		// Token: 0x04000388 RID: 904
		private static readonly IntPtr NativeMethodInfoPtr_CalcHeight_Public_Virtual_Void_0;

		// Token: 0x04000389 RID: 905
		private static readonly IntPtr NativeMethodInfoPtr_SetVertical_Public_Virtual_Void_Single_Single_0;
	}
}
