using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x02000353 RID: 851
	public static class InitialStyle : Object
	{
		// Token: 0x06002E09 RID: 11785 RVA: 0x000D72AC File Offset: 0x000D54AC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 673178, RefRangeEnd = 673184, XrefRangeStart = 673174, XrefRangeEnd = 673178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ref ComputedStyle Get()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_Get_Public_Static_byref_ComputedStyle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ref ComputedStyle>(intPtr3) : null;
		}

		// Token: 0x06002E0A RID: 11786 RVA: 0x000D72F4 File Offset: 0x000D54F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 673189, RefRangeEnd = 673190, XrefRangeStart = 673184, XrefRangeEnd = 673189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ComputedStyle Acquire()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_Acquire_Public_Static_ComputedStyle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ComputedStyle(intPtr);
		}

		// Token: 0x17000E74 RID: 3700
		// (get) Token: 0x06002E0B RID: 11787 RVA: 0x000D7330 File Offset: 0x000D5530
		public unsafe static Align alignContent
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673197, RefRangeEnd = 673198, XrefRangeStart = 673190, XrefRangeEnd = 673197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_alignContent_Public_Static_get_Align_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E75 RID: 3701
		// (get) Token: 0x06002E0C RID: 11788 RVA: 0x000D7374 File Offset: 0x000D5574
		public unsafe static Align alignItems
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673205, RefRangeEnd = 673206, XrefRangeStart = 673198, XrefRangeEnd = 673205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_alignItems_Public_Static_get_Align_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E76 RID: 3702
		// (get) Token: 0x06002E0D RID: 11789 RVA: 0x000D73B8 File Offset: 0x000D55B8
		public unsafe static Align alignSelf
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673213, RefRangeEnd = 673214, XrefRangeStart = 673206, XrefRangeEnd = 673213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_alignSelf_Public_Static_get_Align_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E77 RID: 3703
		// (get) Token: 0x06002E0E RID: 11790 RVA: 0x000D73FC File Offset: 0x000D55FC
		public unsafe static Color backgroundColor
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 673221, RefRangeEnd = 673223, XrefRangeStart = 673214, XrefRangeEnd = 673221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_backgroundColor_Public_Static_get_Color_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E78 RID: 3704
		// (get) Token: 0x06002E0F RID: 11791 RVA: 0x000D7440 File Offset: 0x000D5640
		public unsafe static Background backgroundImage
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673230, RefRangeEnd = 673231, XrefRangeStart = 673223, XrefRangeEnd = 673230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_backgroundImage_Public_Static_get_Background_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Background(intPtr);
			}
		}

		// Token: 0x17000E79 RID: 3705
		// (get) Token: 0x06002E10 RID: 11792 RVA: 0x000D747C File Offset: 0x000D567C
		public unsafe static Color borderBottomColor
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673238, RefRangeEnd = 673239, XrefRangeStart = 673231, XrefRangeEnd = 673238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_borderBottomColor_Public_Static_get_Color_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E7A RID: 3706
		// (get) Token: 0x06002E11 RID: 11793 RVA: 0x000D74C0 File Offset: 0x000D56C0
		public unsafe static Length borderBottomLeftRadius
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673246, RefRangeEnd = 673247, XrefRangeStart = 673239, XrefRangeEnd = 673246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_borderBottomLeftRadius_Public_Static_get_Length_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E7B RID: 3707
		// (get) Token: 0x06002E12 RID: 11794 RVA: 0x000D7504 File Offset: 0x000D5704
		public unsafe static Length borderBottomRightRadius
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673254, RefRangeEnd = 673255, XrefRangeStart = 673247, XrefRangeEnd = 673254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_borderBottomRightRadius_Public_Static_get_Length_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E7C RID: 3708
		// (get) Token: 0x06002E13 RID: 11795 RVA: 0x000D7548 File Offset: 0x000D5748
		public unsafe static float borderBottomWidth
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673262, RefRangeEnd = 673263, XrefRangeStart = 673255, XrefRangeEnd = 673262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_borderBottomWidth_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E7D RID: 3709
		// (get) Token: 0x06002E14 RID: 11796 RVA: 0x000D758C File Offset: 0x000D578C
		public unsafe static Color borderLeftColor
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673270, RefRangeEnd = 673271, XrefRangeStart = 673263, XrefRangeEnd = 673270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_borderLeftColor_Public_Static_get_Color_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E7E RID: 3710
		// (get) Token: 0x06002E15 RID: 11797 RVA: 0x000D75D0 File Offset: 0x000D57D0
		public unsafe static float borderLeftWidth
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673278, RefRangeEnd = 673279, XrefRangeStart = 673271, XrefRangeEnd = 673278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_borderLeftWidth_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E7F RID: 3711
		// (get) Token: 0x06002E16 RID: 11798 RVA: 0x000D7614 File Offset: 0x000D5814
		public unsafe static Color borderRightColor
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673286, RefRangeEnd = 673287, XrefRangeStart = 673279, XrefRangeEnd = 673286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_borderRightColor_Public_Static_get_Color_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E80 RID: 3712
		// (get) Token: 0x06002E17 RID: 11799 RVA: 0x000D7658 File Offset: 0x000D5858
		public unsafe static float borderRightWidth
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673294, RefRangeEnd = 673295, XrefRangeStart = 673287, XrefRangeEnd = 673294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_borderRightWidth_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E81 RID: 3713
		// (get) Token: 0x06002E18 RID: 11800 RVA: 0x000D769C File Offset: 0x000D589C
		public unsafe static Color borderTopColor
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673302, RefRangeEnd = 673303, XrefRangeStart = 673295, XrefRangeEnd = 673302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_borderTopColor_Public_Static_get_Color_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E82 RID: 3714
		// (get) Token: 0x06002E19 RID: 11801 RVA: 0x000D76E0 File Offset: 0x000D58E0
		public unsafe static Length borderTopLeftRadius
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673310, RefRangeEnd = 673311, XrefRangeStart = 673303, XrefRangeEnd = 673310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_borderTopLeftRadius_Public_Static_get_Length_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E83 RID: 3715
		// (get) Token: 0x06002E1A RID: 11802 RVA: 0x000D7724 File Offset: 0x000D5924
		public unsafe static Length borderTopRightRadius
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673318, RefRangeEnd = 673319, XrefRangeStart = 673311, XrefRangeEnd = 673318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_borderTopRightRadius_Public_Static_get_Length_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E84 RID: 3716
		// (get) Token: 0x06002E1B RID: 11803 RVA: 0x000D7768 File Offset: 0x000D5968
		public unsafe static float borderTopWidth
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673326, RefRangeEnd = 673327, XrefRangeStart = 673319, XrefRangeEnd = 673326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_borderTopWidth_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E85 RID: 3717
		// (get) Token: 0x06002E1C RID: 11804 RVA: 0x000D77AC File Offset: 0x000D59AC
		public unsafe static Length bottom
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673334, RefRangeEnd = 673335, XrefRangeStart = 673327, XrefRangeEnd = 673334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_bottom_Public_Static_get_Length_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E86 RID: 3718
		// (get) Token: 0x06002E1D RID: 11805 RVA: 0x000D77F0 File Offset: 0x000D59F0
		public unsafe static Color color
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673342, RefRangeEnd = 673343, XrefRangeStart = 673335, XrefRangeEnd = 673342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_color_Public_Static_get_Color_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E87 RID: 3719
		// (get) Token: 0x06002E1E RID: 11806 RVA: 0x000D7834 File Offset: 0x000D5A34
		public unsafe static Cursor cursor
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 673343, XrefRangeEnd = 673350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_cursor_Public_Static_get_Cursor_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Cursor(intPtr);
			}
		}

		// Token: 0x17000E88 RID: 3720
		// (get) Token: 0x06002E1F RID: 11807 RVA: 0x000D7870 File Offset: 0x000D5A70
		public unsafe static DisplayStyle display
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673357, RefRangeEnd = 673358, XrefRangeStart = 673350, XrefRangeEnd = 673357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_display_Public_Static_get_DisplayStyle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E89 RID: 3721
		// (get) Token: 0x06002E20 RID: 11808 RVA: 0x000D78B4 File Offset: 0x000D5AB4
		public unsafe static Length flexBasis
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673365, RefRangeEnd = 673366, XrefRangeStart = 673358, XrefRangeEnd = 673365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_flexBasis_Public_Static_get_Length_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E8A RID: 3722
		// (get) Token: 0x06002E21 RID: 11809 RVA: 0x000D78F8 File Offset: 0x000D5AF8
		public unsafe static FlexDirection flexDirection
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673373, RefRangeEnd = 673374, XrefRangeStart = 673366, XrefRangeEnd = 673373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_flexDirection_Public_Static_get_FlexDirection_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E8B RID: 3723
		// (get) Token: 0x06002E22 RID: 11810 RVA: 0x000D793C File Offset: 0x000D5B3C
		public unsafe static float flexGrow
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673381, RefRangeEnd = 673382, XrefRangeStart = 673374, XrefRangeEnd = 673381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_flexGrow_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E8C RID: 3724
		// (get) Token: 0x06002E23 RID: 11811 RVA: 0x000D7980 File Offset: 0x000D5B80
		public unsafe static float flexShrink
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673389, RefRangeEnd = 673390, XrefRangeStart = 673382, XrefRangeEnd = 673389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_flexShrink_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E8D RID: 3725
		// (get) Token: 0x06002E24 RID: 11812 RVA: 0x000D79C4 File Offset: 0x000D5BC4
		public unsafe static Wrap flexWrap
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673397, RefRangeEnd = 673398, XrefRangeStart = 673390, XrefRangeEnd = 673397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_flexWrap_Public_Static_get_Wrap_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E8E RID: 3726
		// (get) Token: 0x06002E25 RID: 11813 RVA: 0x000D7A08 File Offset: 0x000D5C08
		public unsafe static Length fontSize
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673405, RefRangeEnd = 673406, XrefRangeStart = 673398, XrefRangeEnd = 673405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_fontSize_Public_Static_get_Length_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E8F RID: 3727
		// (get) Token: 0x06002E26 RID: 11814 RVA: 0x000D7A4C File Offset: 0x000D5C4C
		public unsafe static Length height
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673413, RefRangeEnd = 673414, XrefRangeStart = 673406, XrefRangeEnd = 673413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_height_Public_Static_get_Length_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E90 RID: 3728
		// (get) Token: 0x06002E27 RID: 11815 RVA: 0x000D7A90 File Offset: 0x000D5C90
		public unsafe static Justify justifyContent
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673421, RefRangeEnd = 673422, XrefRangeStart = 673414, XrefRangeEnd = 673421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_justifyContent_Public_Static_get_Justify_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E91 RID: 3729
		// (get) Token: 0x06002E28 RID: 11816 RVA: 0x000D7AD4 File Offset: 0x000D5CD4
		public unsafe static Length left
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673429, RefRangeEnd = 673430, XrefRangeStart = 673422, XrefRangeEnd = 673429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_left_Public_Static_get_Length_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E92 RID: 3730
		// (get) Token: 0x06002E29 RID: 11817 RVA: 0x000D7B18 File Offset: 0x000D5D18
		public unsafe static Length letterSpacing
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673437, RefRangeEnd = 673438, XrefRangeStart = 673430, XrefRangeEnd = 673437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_letterSpacing_Public_Static_get_Length_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E93 RID: 3731
		// (get) Token: 0x06002E2A RID: 11818 RVA: 0x000D7B5C File Offset: 0x000D5D5C
		public unsafe static Length marginBottom
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673445, RefRangeEnd = 673446, XrefRangeStart = 673438, XrefRangeEnd = 673445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_marginBottom_Public_Static_get_Length_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E94 RID: 3732
		// (get) Token: 0x06002E2B RID: 11819 RVA: 0x000D7BA0 File Offset: 0x000D5DA0
		public unsafe static Length marginLeft
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673453, RefRangeEnd = 673454, XrefRangeStart = 673446, XrefRangeEnd = 673453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_marginLeft_Public_Static_get_Length_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E95 RID: 3733
		// (get) Token: 0x06002E2C RID: 11820 RVA: 0x000D7BE4 File Offset: 0x000D5DE4
		public unsafe static Length marginRight
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673461, RefRangeEnd = 673462, XrefRangeStart = 673454, XrefRangeEnd = 673461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_marginRight_Public_Static_get_Length_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E96 RID: 3734
		// (get) Token: 0x06002E2D RID: 11821 RVA: 0x000D7C28 File Offset: 0x000D5E28
		public unsafe static Length marginTop
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673469, RefRangeEnd = 673470, XrefRangeStart = 673462, XrefRangeEnd = 673469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_marginTop_Public_Static_get_Length_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E97 RID: 3735
		// (get) Token: 0x06002E2E RID: 11822 RVA: 0x000D7C6C File Offset: 0x000D5E6C
		public unsafe static Length maxHeight
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673477, RefRangeEnd = 673478, XrefRangeStart = 673470, XrefRangeEnd = 673477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_maxHeight_Public_Static_get_Length_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E98 RID: 3736
		// (get) Token: 0x06002E2F RID: 11823 RVA: 0x000D7CB0 File Offset: 0x000D5EB0
		public unsafe static Length maxWidth
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673485, RefRangeEnd = 673486, XrefRangeStart = 673478, XrefRangeEnd = 673485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_maxWidth_Public_Static_get_Length_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E99 RID: 3737
		// (get) Token: 0x06002E30 RID: 11824 RVA: 0x000D7CF4 File Offset: 0x000D5EF4
		public unsafe static Length minHeight
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673493, RefRangeEnd = 673494, XrefRangeStart = 673486, XrefRangeEnd = 673493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_minHeight_Public_Static_get_Length_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E9A RID: 3738
		// (get) Token: 0x06002E31 RID: 11825 RVA: 0x000D7D38 File Offset: 0x000D5F38
		public unsafe static Length minWidth
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673501, RefRangeEnd = 673502, XrefRangeStart = 673494, XrefRangeEnd = 673501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_minWidth_Public_Static_get_Length_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E9B RID: 3739
		// (get) Token: 0x06002E32 RID: 11826 RVA: 0x000D7D7C File Offset: 0x000D5F7C
		public unsafe static float opacity
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673509, RefRangeEnd = 673510, XrefRangeStart = 673502, XrefRangeEnd = 673509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_opacity_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E9C RID: 3740
		// (get) Token: 0x06002E33 RID: 11827 RVA: 0x000D7DC0 File Offset: 0x000D5FC0
		public unsafe static OverflowInternal overflow
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673517, RefRangeEnd = 673518, XrefRangeStart = 673510, XrefRangeEnd = 673517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_overflow_Public_Static_get_OverflowInternal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E9D RID: 3741
		// (get) Token: 0x06002E34 RID: 11828 RVA: 0x000D7E04 File Offset: 0x000D6004
		public unsafe static Length paddingBottom
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673525, RefRangeEnd = 673526, XrefRangeStart = 673518, XrefRangeEnd = 673525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_paddingBottom_Public_Static_get_Length_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E9E RID: 3742
		// (get) Token: 0x06002E35 RID: 11829 RVA: 0x000D7E48 File Offset: 0x000D6048
		public unsafe static Length paddingLeft
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673533, RefRangeEnd = 673534, XrefRangeStart = 673526, XrefRangeEnd = 673533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_paddingLeft_Public_Static_get_Length_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E9F RID: 3743
		// (get) Token: 0x06002E36 RID: 11830 RVA: 0x000D7E8C File Offset: 0x000D608C
		public unsafe static Length paddingRight
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673541, RefRangeEnd = 673542, XrefRangeStart = 673534, XrefRangeEnd = 673541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_paddingRight_Public_Static_get_Length_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000EA0 RID: 3744
		// (get) Token: 0x06002E37 RID: 11831 RVA: 0x000D7ED0 File Offset: 0x000D60D0
		public unsafe static Length paddingTop
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673549, RefRangeEnd = 673550, XrefRangeStart = 673542, XrefRangeEnd = 673549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_paddingTop_Public_Static_get_Length_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000EA1 RID: 3745
		// (get) Token: 0x06002E38 RID: 11832 RVA: 0x000D7F14 File Offset: 0x000D6114
		public unsafe static Position position
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673557, RefRangeEnd = 673558, XrefRangeStart = 673550, XrefRangeEnd = 673557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_position_Public_Static_get_Position_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000EA2 RID: 3746
		// (get) Token: 0x06002E39 RID: 11833 RVA: 0x000D7F58 File Offset: 0x000D6158
		public unsafe static Length right
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673565, RefRangeEnd = 673566, XrefRangeStart = 673558, XrefRangeEnd = 673565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_right_Public_Static_get_Length_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000EA3 RID: 3747
		// (get) Token: 0x06002E3A RID: 11834 RVA: 0x000D7F9C File Offset: 0x000D619C
		public unsafe static Rotate rotate
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 673566, XrefRangeEnd = 673573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_rotate_Public_Static_get_Rotate_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000EA4 RID: 3748
		// (get) Token: 0x06002E3B RID: 11835 RVA: 0x000D7FE0 File Offset: 0x000D61E0
		public unsafe static Scale scale
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 673573, XrefRangeEnd = 673580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_scale_Public_Static_get_Scale_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000EA5 RID: 3749
		// (get) Token: 0x06002E3C RID: 11836 RVA: 0x000D8024 File Offset: 0x000D6224
		public unsafe static TextOverflow textOverflow
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673587, RefRangeEnd = 673588, XrefRangeStart = 673580, XrefRangeEnd = 673587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_textOverflow_Public_Static_get_TextOverflow_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000EA6 RID: 3750
		// (get) Token: 0x06002E3D RID: 11837 RVA: 0x000D8068 File Offset: 0x000D6268
		public unsafe static TextShadow textShadow
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 673588, XrefRangeEnd = 673595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_textShadow_Public_Static_get_TextShadow_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000EA7 RID: 3751
		// (get) Token: 0x06002E3E RID: 11838 RVA: 0x000D80AC File Offset: 0x000D62AC
		public unsafe static Length top
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673602, RefRangeEnd = 673603, XrefRangeStart = 673595, XrefRangeEnd = 673602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_top_Public_Static_get_Length_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000EA8 RID: 3752
		// (get) Token: 0x06002E3F RID: 11839 RVA: 0x000D80F0 File Offset: 0x000D62F0
		public unsafe static TransformOrigin transformOrigin
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 673603, XrefRangeEnd = 673610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_transformOrigin_Public_Static_get_TransformOrigin_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000EA9 RID: 3753
		// (get) Token: 0x06002E40 RID: 11840 RVA: 0x000D8134 File Offset: 0x000D6334
		public unsafe static List<TimeValue> transitionDelay
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673617, RefRangeEnd = 673618, XrefRangeStart = 673610, XrefRangeEnd = 673617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_transitionDelay_Public_Static_get_List_1_TimeValue_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<TimeValue>>(intPtr3) : null;
			}
		}

		// Token: 0x17000EAA RID: 3754
		// (get) Token: 0x06002E41 RID: 11841 RVA: 0x000D817C File Offset: 0x000D637C
		public unsafe static List<TimeValue> transitionDuration
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673625, RefRangeEnd = 673626, XrefRangeStart = 673618, XrefRangeEnd = 673625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_transitionDuration_Public_Static_get_List_1_TimeValue_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<TimeValue>>(intPtr3) : null;
			}
		}

		// Token: 0x17000EAB RID: 3755
		// (get) Token: 0x06002E42 RID: 11842 RVA: 0x000D81C4 File Offset: 0x000D63C4
		public unsafe static List<StylePropertyName> transitionProperty
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673633, RefRangeEnd = 673634, XrefRangeStart = 673626, XrefRangeEnd = 673633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_transitionProperty_Public_Static_get_List_1_StylePropertyName_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<StylePropertyName>>(intPtr3) : null;
			}
		}

		// Token: 0x17000EAC RID: 3756
		// (get) Token: 0x06002E43 RID: 11843 RVA: 0x000D820C File Offset: 0x000D640C
		public unsafe static List<EasingFunction> transitionTimingFunction
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673641, RefRangeEnd = 673642, XrefRangeStart = 673634, XrefRangeEnd = 673641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_transitionTimingFunction_Public_Static_get_List_1_EasingFunction_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<EasingFunction>>(intPtr3) : null;
			}
		}

		// Token: 0x17000EAD RID: 3757
		// (get) Token: 0x06002E44 RID: 11844 RVA: 0x000D8254 File Offset: 0x000D6454
		public unsafe static Translate translate
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673649, RefRangeEnd = 673650, XrefRangeStart = 673642, XrefRangeEnd = 673649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_translate_Public_Static_get_Translate_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000EAE RID: 3758
		// (get) Token: 0x06002E45 RID: 11845 RVA: 0x000D8298 File Offset: 0x000D6498
		public unsafe static Color unityBackgroundImageTintColor
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673657, RefRangeEnd = 673658, XrefRangeStart = 673650, XrefRangeEnd = 673657, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_unityBackgroundImageTintColor_Public_Static_get_Color_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000EAF RID: 3759
		// (get) Token: 0x06002E46 RID: 11846 RVA: 0x000D82DC File Offset: 0x000D64DC
		public unsafe static ScaleMode unityBackgroundScaleMode
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673665, RefRangeEnd = 673666, XrefRangeStart = 673658, XrefRangeEnd = 673665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_unityBackgroundScaleMode_Public_Static_get_ScaleMode_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000EB0 RID: 3760
		// (get) Token: 0x06002E47 RID: 11847 RVA: 0x000D8320 File Offset: 0x000D6520
		public unsafe static Font unityFont
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673673, RefRangeEnd = 673674, XrefRangeStart = 673666, XrefRangeEnd = 673673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_unityFont_Public_Static_get_Font_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Font>(intPtr3) : null;
			}
		}

		// Token: 0x17000EB1 RID: 3761
		// (get) Token: 0x06002E48 RID: 11848 RVA: 0x000D8368 File Offset: 0x000D6568
		public unsafe static FontDefinition unityFontDefinition
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673681, RefRangeEnd = 673682, XrefRangeStart = 673674, XrefRangeEnd = 673681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_unityFontDefinition_Public_Static_get_FontDefinition_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new FontDefinition(intPtr);
			}
		}

		// Token: 0x17000EB2 RID: 3762
		// (get) Token: 0x06002E49 RID: 11849 RVA: 0x000D83A4 File Offset: 0x000D65A4
		public unsafe static FontStyle unityFontStyleAndWeight
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673689, RefRangeEnd = 673690, XrefRangeStart = 673682, XrefRangeEnd = 673689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_unityFontStyleAndWeight_Public_Static_get_FontStyle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000EB3 RID: 3763
		// (get) Token: 0x06002E4A RID: 11850 RVA: 0x000D83E8 File Offset: 0x000D65E8
		public unsafe static OverflowClipBox unityOverflowClipBox
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673697, RefRangeEnd = 673698, XrefRangeStart = 673690, XrefRangeEnd = 673697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_unityOverflowClipBox_Public_Static_get_OverflowClipBox_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000EB4 RID: 3764
		// (get) Token: 0x06002E4B RID: 11851 RVA: 0x000D842C File Offset: 0x000D662C
		public unsafe static Length unityParagraphSpacing
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673705, RefRangeEnd = 673706, XrefRangeStart = 673698, XrefRangeEnd = 673705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_unityParagraphSpacing_Public_Static_get_Length_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000EB5 RID: 3765
		// (get) Token: 0x06002E4C RID: 11852 RVA: 0x000D8470 File Offset: 0x000D6670
		public unsafe static int unitySliceBottom
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673713, RefRangeEnd = 673714, XrefRangeStart = 673706, XrefRangeEnd = 673713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_unitySliceBottom_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000EB6 RID: 3766
		// (get) Token: 0x06002E4D RID: 11853 RVA: 0x000D84B4 File Offset: 0x000D66B4
		public unsafe static int unitySliceLeft
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673721, RefRangeEnd = 673722, XrefRangeStart = 673714, XrefRangeEnd = 673721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_unitySliceLeft_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000EB7 RID: 3767
		// (get) Token: 0x06002E4E RID: 11854 RVA: 0x000D84F8 File Offset: 0x000D66F8
		public unsafe static int unitySliceRight
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673729, RefRangeEnd = 673730, XrefRangeStart = 673722, XrefRangeEnd = 673729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_unitySliceRight_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000EB8 RID: 3768
		// (get) Token: 0x06002E4F RID: 11855 RVA: 0x000D853C File Offset: 0x000D673C
		public unsafe static int unitySliceTop
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673737, RefRangeEnd = 673738, XrefRangeStart = 673730, XrefRangeEnd = 673737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_unitySliceTop_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000EB9 RID: 3769
		// (get) Token: 0x06002E50 RID: 11856 RVA: 0x000D8580 File Offset: 0x000D6780
		public unsafe static TextAnchor unityTextAlign
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673745, RefRangeEnd = 673746, XrefRangeStart = 673738, XrefRangeEnd = 673745, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_unityTextAlign_Public_Static_get_TextAnchor_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000EBA RID: 3770
		// (get) Token: 0x06002E51 RID: 11857 RVA: 0x000D85C4 File Offset: 0x000D67C4
		public unsafe static Color unityTextOutlineColor
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673753, RefRangeEnd = 673754, XrefRangeStart = 673746, XrefRangeEnd = 673753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_unityTextOutlineColor_Public_Static_get_Color_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000EBB RID: 3771
		// (get) Token: 0x06002E52 RID: 11858 RVA: 0x000D8608 File Offset: 0x000D6808
		public unsafe static float unityTextOutlineWidth
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673761, RefRangeEnd = 673762, XrefRangeStart = 673754, XrefRangeEnd = 673761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_unityTextOutlineWidth_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000EBC RID: 3772
		// (get) Token: 0x06002E53 RID: 11859 RVA: 0x000D864C File Offset: 0x000D684C
		public unsafe static TextOverflowPosition unityTextOverflowPosition
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673769, RefRangeEnd = 673770, XrefRangeStart = 673762, XrefRangeEnd = 673769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_unityTextOverflowPosition_Public_Static_get_TextOverflowPosition_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000EBD RID: 3773
		// (get) Token: 0x06002E54 RID: 11860 RVA: 0x000D8690 File Offset: 0x000D6890
		public unsafe static Visibility visibility
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673777, RefRangeEnd = 673778, XrefRangeStart = 673770, XrefRangeEnd = 673777, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_visibility_Public_Static_get_Visibility_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000EBE RID: 3774
		// (get) Token: 0x06002E55 RID: 11861 RVA: 0x000D86D4 File Offset: 0x000D68D4
		public unsafe static WhiteSpace whiteSpace
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673785, RefRangeEnd = 673786, XrefRangeStart = 673778, XrefRangeEnd = 673785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_whiteSpace_Public_Static_get_WhiteSpace_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000EBF RID: 3775
		// (get) Token: 0x06002E56 RID: 11862 RVA: 0x000D8718 File Offset: 0x000D6918
		public unsafe static Length width
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673793, RefRangeEnd = 673794, XrefRangeStart = 673786, XrefRangeEnd = 673793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_width_Public_Static_get_Length_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000EC0 RID: 3776
		// (get) Token: 0x06002E57 RID: 11863 RVA: 0x000D875C File Offset: 0x000D695C
		public unsafe static Length wordSpacing
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 673801, RefRangeEnd = 673802, XrefRangeStart = 673794, XrefRangeEnd = 673801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitialStyle.NativeMethodInfoPtr_get_wordSpacing_Public_Static_get_Length_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E58 RID: 11864 RVA: 0x000D87A0 File Offset: 0x000D69A0
		// Note: this type is marked as 'beforefieldinit'.
		static InitialStyle()
		{
			Il2CppClassPointerStore<InitialStyle>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.StyleSheets", "InitialStyle");
			InitialStyle.NativeFieldInfoPtr_s_InitialStyle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, "s_InitialStyle");
			InitialStyle.NativeMethodInfoPtr_Get_Public_Static_byref_ComputedStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668427);
			InitialStyle.NativeMethodInfoPtr_Acquire_Public_Static_ComputedStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668428);
			InitialStyle.NativeMethodInfoPtr_get_alignContent_Public_Static_get_Align_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668430);
			InitialStyle.NativeMethodInfoPtr_get_alignItems_Public_Static_get_Align_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668431);
			InitialStyle.NativeMethodInfoPtr_get_alignSelf_Public_Static_get_Align_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668432);
			InitialStyle.NativeMethodInfoPtr_get_backgroundColor_Public_Static_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668433);
			InitialStyle.NativeMethodInfoPtr_get_backgroundImage_Public_Static_get_Background_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668434);
			InitialStyle.NativeMethodInfoPtr_get_borderBottomColor_Public_Static_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668435);
			InitialStyle.NativeMethodInfoPtr_get_borderBottomLeftRadius_Public_Static_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668436);
			InitialStyle.NativeMethodInfoPtr_get_borderBottomRightRadius_Public_Static_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668437);
			InitialStyle.NativeMethodInfoPtr_get_borderBottomWidth_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668438);
			InitialStyle.NativeMethodInfoPtr_get_borderLeftColor_Public_Static_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668439);
			InitialStyle.NativeMethodInfoPtr_get_borderLeftWidth_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668440);
			InitialStyle.NativeMethodInfoPtr_get_borderRightColor_Public_Static_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668441);
			InitialStyle.NativeMethodInfoPtr_get_borderRightWidth_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668442);
			InitialStyle.NativeMethodInfoPtr_get_borderTopColor_Public_Static_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668443);
			InitialStyle.NativeMethodInfoPtr_get_borderTopLeftRadius_Public_Static_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668444);
			InitialStyle.NativeMethodInfoPtr_get_borderTopRightRadius_Public_Static_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668445);
			InitialStyle.NativeMethodInfoPtr_get_borderTopWidth_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668446);
			InitialStyle.NativeMethodInfoPtr_get_bottom_Public_Static_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668447);
			InitialStyle.NativeMethodInfoPtr_get_color_Public_Static_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668448);
			InitialStyle.NativeMethodInfoPtr_get_cursor_Public_Static_get_Cursor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668449);
			InitialStyle.NativeMethodInfoPtr_get_display_Public_Static_get_DisplayStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668450);
			InitialStyle.NativeMethodInfoPtr_get_flexBasis_Public_Static_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668451);
			InitialStyle.NativeMethodInfoPtr_get_flexDirection_Public_Static_get_FlexDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668452);
			InitialStyle.NativeMethodInfoPtr_get_flexGrow_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668453);
			InitialStyle.NativeMethodInfoPtr_get_flexShrink_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668454);
			InitialStyle.NativeMethodInfoPtr_get_flexWrap_Public_Static_get_Wrap_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668455);
			InitialStyle.NativeMethodInfoPtr_get_fontSize_Public_Static_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668456);
			InitialStyle.NativeMethodInfoPtr_get_height_Public_Static_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668457);
			InitialStyle.NativeMethodInfoPtr_get_justifyContent_Public_Static_get_Justify_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668458);
			InitialStyle.NativeMethodInfoPtr_get_left_Public_Static_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668459);
			InitialStyle.NativeMethodInfoPtr_get_letterSpacing_Public_Static_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668460);
			InitialStyle.NativeMethodInfoPtr_get_marginBottom_Public_Static_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668461);
			InitialStyle.NativeMethodInfoPtr_get_marginLeft_Public_Static_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668462);
			InitialStyle.NativeMethodInfoPtr_get_marginRight_Public_Static_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668463);
			InitialStyle.NativeMethodInfoPtr_get_marginTop_Public_Static_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668464);
			InitialStyle.NativeMethodInfoPtr_get_maxHeight_Public_Static_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668465);
			InitialStyle.NativeMethodInfoPtr_get_maxWidth_Public_Static_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668466);
			InitialStyle.NativeMethodInfoPtr_get_minHeight_Public_Static_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668467);
			InitialStyle.NativeMethodInfoPtr_get_minWidth_Public_Static_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668468);
			InitialStyle.NativeMethodInfoPtr_get_opacity_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668469);
			InitialStyle.NativeMethodInfoPtr_get_overflow_Public_Static_get_OverflowInternal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668470);
			InitialStyle.NativeMethodInfoPtr_get_paddingBottom_Public_Static_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668471);
			InitialStyle.NativeMethodInfoPtr_get_paddingLeft_Public_Static_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668472);
			InitialStyle.NativeMethodInfoPtr_get_paddingRight_Public_Static_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668473);
			InitialStyle.NativeMethodInfoPtr_get_paddingTop_Public_Static_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668474);
			InitialStyle.NativeMethodInfoPtr_get_position_Public_Static_get_Position_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668475);
			InitialStyle.NativeMethodInfoPtr_get_right_Public_Static_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668476);
			InitialStyle.NativeMethodInfoPtr_get_rotate_Public_Static_get_Rotate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668477);
			InitialStyle.NativeMethodInfoPtr_get_scale_Public_Static_get_Scale_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668478);
			InitialStyle.NativeMethodInfoPtr_get_textOverflow_Public_Static_get_TextOverflow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668479);
			InitialStyle.NativeMethodInfoPtr_get_textShadow_Public_Static_get_TextShadow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668480);
			InitialStyle.NativeMethodInfoPtr_get_top_Public_Static_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668481);
			InitialStyle.NativeMethodInfoPtr_get_transformOrigin_Public_Static_get_TransformOrigin_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668482);
			InitialStyle.NativeMethodInfoPtr_get_transitionDelay_Public_Static_get_List_1_TimeValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668483);
			InitialStyle.NativeMethodInfoPtr_get_transitionDuration_Public_Static_get_List_1_TimeValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668484);
			InitialStyle.NativeMethodInfoPtr_get_transitionProperty_Public_Static_get_List_1_StylePropertyName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668485);
			InitialStyle.NativeMethodInfoPtr_get_transitionTimingFunction_Public_Static_get_List_1_EasingFunction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668486);
			InitialStyle.NativeMethodInfoPtr_get_translate_Public_Static_get_Translate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668487);
			InitialStyle.NativeMethodInfoPtr_get_unityBackgroundImageTintColor_Public_Static_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668488);
			InitialStyle.NativeMethodInfoPtr_get_unityBackgroundScaleMode_Public_Static_get_ScaleMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668489);
			InitialStyle.NativeMethodInfoPtr_get_unityFont_Public_Static_get_Font_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668490);
			InitialStyle.NativeMethodInfoPtr_get_unityFontDefinition_Public_Static_get_FontDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668491);
			InitialStyle.NativeMethodInfoPtr_get_unityFontStyleAndWeight_Public_Static_get_FontStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668492);
			InitialStyle.NativeMethodInfoPtr_get_unityOverflowClipBox_Public_Static_get_OverflowClipBox_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668493);
			InitialStyle.NativeMethodInfoPtr_get_unityParagraphSpacing_Public_Static_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668494);
			InitialStyle.NativeMethodInfoPtr_get_unitySliceBottom_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668495);
			InitialStyle.NativeMethodInfoPtr_get_unitySliceLeft_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668496);
			InitialStyle.NativeMethodInfoPtr_get_unitySliceRight_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668497);
			InitialStyle.NativeMethodInfoPtr_get_unitySliceTop_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668498);
			InitialStyle.NativeMethodInfoPtr_get_unityTextAlign_Public_Static_get_TextAnchor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668499);
			InitialStyle.NativeMethodInfoPtr_get_unityTextOutlineColor_Public_Static_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668500);
			InitialStyle.NativeMethodInfoPtr_get_unityTextOutlineWidth_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668501);
			InitialStyle.NativeMethodInfoPtr_get_unityTextOverflowPosition_Public_Static_get_TextOverflowPosition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668502);
			InitialStyle.NativeMethodInfoPtr_get_visibility_Public_Static_get_Visibility_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668503);
			InitialStyle.NativeMethodInfoPtr_get_whiteSpace_Public_Static_get_WhiteSpace_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668504);
			InitialStyle.NativeMethodInfoPtr_get_width_Public_Static_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668505);
			InitialStyle.NativeMethodInfoPtr_get_wordSpacing_Public_Static_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitialStyle>.NativeClassPtr, 100668506);
		}

		// Token: 0x06002E59 RID: 11865 RVA: 0x000022B4 File Offset: 0x000004B4
		public InitialStyle(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E73 RID: 3699
		// (get) Token: 0x06002E5A RID: 11866 RVA: 0x000D8E08 File Offset: 0x000D7008
		// (set) Token: 0x06002E5B RID: 11867 RVA: 0x000D8E4B File Offset: 0x000D704B
		public unsafe static ComputedStyle s_InitialStyle
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(InitialStyle.NativeFieldInfoPtr_s_InitialStyle, intPtr);
				return new ComputedStyle(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InitialStyle.NativeFieldInfoPtr_s_InitialStyle, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x04002011 RID: 8209
		private static readonly IntPtr NativeFieldInfoPtr_s_InitialStyle;

		// Token: 0x04002012 RID: 8210
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Static_byref_ComputedStyle_0;

		// Token: 0x04002013 RID: 8211
		private static readonly IntPtr NativeMethodInfoPtr_Acquire_Public_Static_ComputedStyle_0;

		// Token: 0x04002014 RID: 8212
		private static readonly IntPtr NativeMethodInfoPtr_get_alignContent_Public_Static_get_Align_0;

		// Token: 0x04002015 RID: 8213
		private static readonly IntPtr NativeMethodInfoPtr_get_alignItems_Public_Static_get_Align_0;

		// Token: 0x04002016 RID: 8214
		private static readonly IntPtr NativeMethodInfoPtr_get_alignSelf_Public_Static_get_Align_0;

		// Token: 0x04002017 RID: 8215
		private static readonly IntPtr NativeMethodInfoPtr_get_backgroundColor_Public_Static_get_Color_0;

		// Token: 0x04002018 RID: 8216
		private static readonly IntPtr NativeMethodInfoPtr_get_backgroundImage_Public_Static_get_Background_0;

		// Token: 0x04002019 RID: 8217
		private static readonly IntPtr NativeMethodInfoPtr_get_borderBottomColor_Public_Static_get_Color_0;

		// Token: 0x0400201A RID: 8218
		private static readonly IntPtr NativeMethodInfoPtr_get_borderBottomLeftRadius_Public_Static_get_Length_0;

		// Token: 0x0400201B RID: 8219
		private static readonly IntPtr NativeMethodInfoPtr_get_borderBottomRightRadius_Public_Static_get_Length_0;

		// Token: 0x0400201C RID: 8220
		private static readonly IntPtr NativeMethodInfoPtr_get_borderBottomWidth_Public_Static_get_Single_0;

		// Token: 0x0400201D RID: 8221
		private static readonly IntPtr NativeMethodInfoPtr_get_borderLeftColor_Public_Static_get_Color_0;

		// Token: 0x0400201E RID: 8222
		private static readonly IntPtr NativeMethodInfoPtr_get_borderLeftWidth_Public_Static_get_Single_0;

		// Token: 0x0400201F RID: 8223
		private static readonly IntPtr NativeMethodInfoPtr_get_borderRightColor_Public_Static_get_Color_0;

		// Token: 0x04002020 RID: 8224
		private static readonly IntPtr NativeMethodInfoPtr_get_borderRightWidth_Public_Static_get_Single_0;

		// Token: 0x04002021 RID: 8225
		private static readonly IntPtr NativeMethodInfoPtr_get_borderTopColor_Public_Static_get_Color_0;

		// Token: 0x04002022 RID: 8226
		private static readonly IntPtr NativeMethodInfoPtr_get_borderTopLeftRadius_Public_Static_get_Length_0;

		// Token: 0x04002023 RID: 8227
		private static readonly IntPtr NativeMethodInfoPtr_get_borderTopRightRadius_Public_Static_get_Length_0;

		// Token: 0x04002024 RID: 8228
		private static readonly IntPtr NativeMethodInfoPtr_get_borderTopWidth_Public_Static_get_Single_0;

		// Token: 0x04002025 RID: 8229
		private static readonly IntPtr NativeMethodInfoPtr_get_bottom_Public_Static_get_Length_0;

		// Token: 0x04002026 RID: 8230
		private static readonly IntPtr NativeMethodInfoPtr_get_color_Public_Static_get_Color_0;

		// Token: 0x04002027 RID: 8231
		private static readonly IntPtr NativeMethodInfoPtr_get_cursor_Public_Static_get_Cursor_0;

		// Token: 0x04002028 RID: 8232
		private static readonly IntPtr NativeMethodInfoPtr_get_display_Public_Static_get_DisplayStyle_0;

		// Token: 0x04002029 RID: 8233
		private static readonly IntPtr NativeMethodInfoPtr_get_flexBasis_Public_Static_get_Length_0;

		// Token: 0x0400202A RID: 8234
		private static readonly IntPtr NativeMethodInfoPtr_get_flexDirection_Public_Static_get_FlexDirection_0;

		// Token: 0x0400202B RID: 8235
		private static readonly IntPtr NativeMethodInfoPtr_get_flexGrow_Public_Static_get_Single_0;

		// Token: 0x0400202C RID: 8236
		private static readonly IntPtr NativeMethodInfoPtr_get_flexShrink_Public_Static_get_Single_0;

		// Token: 0x0400202D RID: 8237
		private static readonly IntPtr NativeMethodInfoPtr_get_flexWrap_Public_Static_get_Wrap_0;

		// Token: 0x0400202E RID: 8238
		private static readonly IntPtr NativeMethodInfoPtr_get_fontSize_Public_Static_get_Length_0;

		// Token: 0x0400202F RID: 8239
		private static readonly IntPtr NativeMethodInfoPtr_get_height_Public_Static_get_Length_0;

		// Token: 0x04002030 RID: 8240
		private static readonly IntPtr NativeMethodInfoPtr_get_justifyContent_Public_Static_get_Justify_0;

		// Token: 0x04002031 RID: 8241
		private static readonly IntPtr NativeMethodInfoPtr_get_left_Public_Static_get_Length_0;

		// Token: 0x04002032 RID: 8242
		private static readonly IntPtr NativeMethodInfoPtr_get_letterSpacing_Public_Static_get_Length_0;

		// Token: 0x04002033 RID: 8243
		private static readonly IntPtr NativeMethodInfoPtr_get_marginBottom_Public_Static_get_Length_0;

		// Token: 0x04002034 RID: 8244
		private static readonly IntPtr NativeMethodInfoPtr_get_marginLeft_Public_Static_get_Length_0;

		// Token: 0x04002035 RID: 8245
		private static readonly IntPtr NativeMethodInfoPtr_get_marginRight_Public_Static_get_Length_0;

		// Token: 0x04002036 RID: 8246
		private static readonly IntPtr NativeMethodInfoPtr_get_marginTop_Public_Static_get_Length_0;

		// Token: 0x04002037 RID: 8247
		private static readonly IntPtr NativeMethodInfoPtr_get_maxHeight_Public_Static_get_Length_0;

		// Token: 0x04002038 RID: 8248
		private static readonly IntPtr NativeMethodInfoPtr_get_maxWidth_Public_Static_get_Length_0;

		// Token: 0x04002039 RID: 8249
		private static readonly IntPtr NativeMethodInfoPtr_get_minHeight_Public_Static_get_Length_0;

		// Token: 0x0400203A RID: 8250
		private static readonly IntPtr NativeMethodInfoPtr_get_minWidth_Public_Static_get_Length_0;

		// Token: 0x0400203B RID: 8251
		private static readonly IntPtr NativeMethodInfoPtr_get_opacity_Public_Static_get_Single_0;

		// Token: 0x0400203C RID: 8252
		private static readonly IntPtr NativeMethodInfoPtr_get_overflow_Public_Static_get_OverflowInternal_0;

		// Token: 0x0400203D RID: 8253
		private static readonly IntPtr NativeMethodInfoPtr_get_paddingBottom_Public_Static_get_Length_0;

		// Token: 0x0400203E RID: 8254
		private static readonly IntPtr NativeMethodInfoPtr_get_paddingLeft_Public_Static_get_Length_0;

		// Token: 0x0400203F RID: 8255
		private static readonly IntPtr NativeMethodInfoPtr_get_paddingRight_Public_Static_get_Length_0;

		// Token: 0x04002040 RID: 8256
		private static readonly IntPtr NativeMethodInfoPtr_get_paddingTop_Public_Static_get_Length_0;

		// Token: 0x04002041 RID: 8257
		private static readonly IntPtr NativeMethodInfoPtr_get_position_Public_Static_get_Position_0;

		// Token: 0x04002042 RID: 8258
		private static readonly IntPtr NativeMethodInfoPtr_get_right_Public_Static_get_Length_0;

		// Token: 0x04002043 RID: 8259
		private static readonly IntPtr NativeMethodInfoPtr_get_rotate_Public_Static_get_Rotate_0;

		// Token: 0x04002044 RID: 8260
		private static readonly IntPtr NativeMethodInfoPtr_get_scale_Public_Static_get_Scale_0;

		// Token: 0x04002045 RID: 8261
		private static readonly IntPtr NativeMethodInfoPtr_get_textOverflow_Public_Static_get_TextOverflow_0;

		// Token: 0x04002046 RID: 8262
		private static readonly IntPtr NativeMethodInfoPtr_get_textShadow_Public_Static_get_TextShadow_0;

		// Token: 0x04002047 RID: 8263
		private static readonly IntPtr NativeMethodInfoPtr_get_top_Public_Static_get_Length_0;

		// Token: 0x04002048 RID: 8264
		private static readonly IntPtr NativeMethodInfoPtr_get_transformOrigin_Public_Static_get_TransformOrigin_0;

		// Token: 0x04002049 RID: 8265
		private static readonly IntPtr NativeMethodInfoPtr_get_transitionDelay_Public_Static_get_List_1_TimeValue_0;

		// Token: 0x0400204A RID: 8266
		private static readonly IntPtr NativeMethodInfoPtr_get_transitionDuration_Public_Static_get_List_1_TimeValue_0;

		// Token: 0x0400204B RID: 8267
		private static readonly IntPtr NativeMethodInfoPtr_get_transitionProperty_Public_Static_get_List_1_StylePropertyName_0;

		// Token: 0x0400204C RID: 8268
		private static readonly IntPtr NativeMethodInfoPtr_get_transitionTimingFunction_Public_Static_get_List_1_EasingFunction_0;

		// Token: 0x0400204D RID: 8269
		private static readonly IntPtr NativeMethodInfoPtr_get_translate_Public_Static_get_Translate_0;

		// Token: 0x0400204E RID: 8270
		private static readonly IntPtr NativeMethodInfoPtr_get_unityBackgroundImageTintColor_Public_Static_get_Color_0;

		// Token: 0x0400204F RID: 8271
		private static readonly IntPtr NativeMethodInfoPtr_get_unityBackgroundScaleMode_Public_Static_get_ScaleMode_0;

		// Token: 0x04002050 RID: 8272
		private static readonly IntPtr NativeMethodInfoPtr_get_unityFont_Public_Static_get_Font_0;

		// Token: 0x04002051 RID: 8273
		private static readonly IntPtr NativeMethodInfoPtr_get_unityFontDefinition_Public_Static_get_FontDefinition_0;

		// Token: 0x04002052 RID: 8274
		private static readonly IntPtr NativeMethodInfoPtr_get_unityFontStyleAndWeight_Public_Static_get_FontStyle_0;

		// Token: 0x04002053 RID: 8275
		private static readonly IntPtr NativeMethodInfoPtr_get_unityOverflowClipBox_Public_Static_get_OverflowClipBox_0;

		// Token: 0x04002054 RID: 8276
		private static readonly IntPtr NativeMethodInfoPtr_get_unityParagraphSpacing_Public_Static_get_Length_0;

		// Token: 0x04002055 RID: 8277
		private static readonly IntPtr NativeMethodInfoPtr_get_unitySliceBottom_Public_Static_get_Int32_0;

		// Token: 0x04002056 RID: 8278
		private static readonly IntPtr NativeMethodInfoPtr_get_unitySliceLeft_Public_Static_get_Int32_0;

		// Token: 0x04002057 RID: 8279
		private static readonly IntPtr NativeMethodInfoPtr_get_unitySliceRight_Public_Static_get_Int32_0;

		// Token: 0x04002058 RID: 8280
		private static readonly IntPtr NativeMethodInfoPtr_get_unitySliceTop_Public_Static_get_Int32_0;

		// Token: 0x04002059 RID: 8281
		private static readonly IntPtr NativeMethodInfoPtr_get_unityTextAlign_Public_Static_get_TextAnchor_0;

		// Token: 0x0400205A RID: 8282
		private static readonly IntPtr NativeMethodInfoPtr_get_unityTextOutlineColor_Public_Static_get_Color_0;

		// Token: 0x0400205B RID: 8283
		private static readonly IntPtr NativeMethodInfoPtr_get_unityTextOutlineWidth_Public_Static_get_Single_0;

		// Token: 0x0400205C RID: 8284
		private static readonly IntPtr NativeMethodInfoPtr_get_unityTextOverflowPosition_Public_Static_get_TextOverflowPosition_0;

		// Token: 0x0400205D RID: 8285
		private static readonly IntPtr NativeMethodInfoPtr_get_visibility_Public_Static_get_Visibility_0;

		// Token: 0x0400205E RID: 8286
		private static readonly IntPtr NativeMethodInfoPtr_get_whiteSpace_Public_Static_get_WhiteSpace_0;

		// Token: 0x0400205F RID: 8287
		private static readonly IntPtr NativeMethodInfoPtr_get_width_Public_Static_get_Length_0;

		// Token: 0x04002060 RID: 8288
		private static readonly IntPtr NativeMethodInfoPtr_get_wordSpacing_Public_Static_get_Length_0;
	}
}
