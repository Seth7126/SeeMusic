using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000125 RID: 293
	[Serializable]
	public class SerializedVirtualizationData : Object
	{
		// Token: 0x06000EE6 RID: 3814 RVA: 0x0004B92C File Offset: 0x00049B2C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SerializedVirtualizationData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SerializedVirtualizationData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializedVirtualizationData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EE7 RID: 3815 RVA: 0x0004B978 File Offset: 0x00049B78
		// Note: this type is marked as 'beforefieldinit'.
		static SerializedVirtualizationData()
		{
			Il2CppClassPointerStore<SerializedVirtualizationData>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "SerializedVirtualizationData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SerializedVirtualizationData>.NativeClassPtr);
			SerializedVirtualizationData.NativeFieldInfoPtr_scrollOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializedVirtualizationData>.NativeClassPtr, "scrollOffset");
			SerializedVirtualizationData.NativeFieldInfoPtr_firstVisibleIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializedVirtualizationData>.NativeClassPtr, "firstVisibleIndex");
			SerializedVirtualizationData.NativeFieldInfoPtr_contentPadding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializedVirtualizationData>.NativeClassPtr, "contentPadding");
			SerializedVirtualizationData.NativeFieldInfoPtr_contentHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializedVirtualizationData>.NativeClassPtr, "contentHeight");
			SerializedVirtualizationData.NativeFieldInfoPtr_anchoredItemIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializedVirtualizationData>.NativeClassPtr, "anchoredItemIndex");
			SerializedVirtualizationData.NativeFieldInfoPtr_anchorOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializedVirtualizationData>.NativeClassPtr, "anchorOffset");
			SerializedVirtualizationData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializedVirtualizationData>.NativeClassPtr, 100665146);
		}

		// Token: 0x06000EE8 RID: 3816 RVA: 0x000022B4 File Offset: 0x000004B4
		public SerializedVirtualizationData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06000EE9 RID: 3817 RVA: 0x0004BA34 File Offset: 0x00049C34
		// (set) Token: 0x06000EEA RID: 3818 RVA: 0x0004BA5C File Offset: 0x00049C5C
		public unsafe Vector2 scrollOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializedVirtualizationData.NativeFieldInfoPtr_scrollOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializedVirtualizationData.NativeFieldInfoPtr_scrollOffset)) = value;
			}
		}

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06000EEB RID: 3819 RVA: 0x0004BA80 File Offset: 0x00049C80
		// (set) Token: 0x06000EEC RID: 3820 RVA: 0x0004BAA8 File Offset: 0x00049CA8
		public unsafe int firstVisibleIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializedVirtualizationData.NativeFieldInfoPtr_firstVisibleIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializedVirtualizationData.NativeFieldInfoPtr_firstVisibleIndex)) = value;
			}
		}

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06000EED RID: 3821 RVA: 0x0004BACC File Offset: 0x00049CCC
		// (set) Token: 0x06000EEE RID: 3822 RVA: 0x0004BAF4 File Offset: 0x00049CF4
		public unsafe float contentPadding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializedVirtualizationData.NativeFieldInfoPtr_contentPadding);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializedVirtualizationData.NativeFieldInfoPtr_contentPadding)) = value;
			}
		}

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06000EEF RID: 3823 RVA: 0x0004BB18 File Offset: 0x00049D18
		// (set) Token: 0x06000EF0 RID: 3824 RVA: 0x0004BB40 File Offset: 0x00049D40
		public unsafe float contentHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializedVirtualizationData.NativeFieldInfoPtr_contentHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializedVirtualizationData.NativeFieldInfoPtr_contentHeight)) = value;
			}
		}

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x06000EF1 RID: 3825 RVA: 0x0004BB64 File Offset: 0x00049D64
		// (set) Token: 0x06000EF2 RID: 3826 RVA: 0x0004BB8C File Offset: 0x00049D8C
		public unsafe int anchoredItemIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializedVirtualizationData.NativeFieldInfoPtr_anchoredItemIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializedVirtualizationData.NativeFieldInfoPtr_anchoredItemIndex)) = value;
			}
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06000EF3 RID: 3827 RVA: 0x0004BBB0 File Offset: 0x00049DB0
		// (set) Token: 0x06000EF4 RID: 3828 RVA: 0x0004BBD8 File Offset: 0x00049DD8
		public unsafe float anchorOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializedVirtualizationData.NativeFieldInfoPtr_anchorOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializedVirtualizationData.NativeFieldInfoPtr_anchorOffset)) = value;
			}
		}

		// Token: 0x04000AD7 RID: 2775
		private static readonly IntPtr NativeFieldInfoPtr_scrollOffset;

		// Token: 0x04000AD8 RID: 2776
		private static readonly IntPtr NativeFieldInfoPtr_firstVisibleIndex;

		// Token: 0x04000AD9 RID: 2777
		private static readonly IntPtr NativeFieldInfoPtr_contentPadding;

		// Token: 0x04000ADA RID: 2778
		private static readonly IntPtr NativeFieldInfoPtr_contentHeight;

		// Token: 0x04000ADB RID: 2779
		private static readonly IntPtr NativeFieldInfoPtr_anchoredItemIndex;

		// Token: 0x04000ADC RID: 2780
		private static readonly IntPtr NativeFieldInfoPtr_anchorOffset;

		// Token: 0x04000ADD RID: 2781
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
