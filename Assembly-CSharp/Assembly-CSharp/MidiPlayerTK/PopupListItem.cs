using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace MidiPlayerTK
{
	// Token: 0x02000314 RID: 788
	public class PopupListItem : global::Il2CppSystem.Object
	{
		// Token: 0x17001C48 RID: 7240
		// (get) Token: 0x06008E95 RID: 36501 RVA: 0x002F0C00 File Offset: 0x002EEE00
		public unsafe int CountRow
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupListItem.NativeMethodInfoPtr_get_CountRow_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06008E96 RID: 36502 RVA: 0x002F0C50 File Offset: 0x002EEE50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 327834, XrefRangeEnd = 327870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Draw(List<MPTKListItem> plist, int pselected, CustomStyle style)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(plist);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pselected;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(style);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupListItem.NativeMethodInfoPtr_Draw_Public_Void_List_1_MPTKListItem_Int32_CustomStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008E97 RID: 36503 RVA: 0x002F0CD4 File Offset: 0x002EEED4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 327870, XrefRangeEnd = 327953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawWindow(int windowID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref windowID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupListItem.NativeMethodInfoPtr_DrawWindow_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06008E98 RID: 36504 RVA: 0x002F0D28 File Offset: 0x002EEF28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 327953, XrefRangeEnd = 327963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PositionWithScroll(ref Vector2 scrollerWindow)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &scrollerWindow;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupListItem.NativeMethodInfoPtr_PositionWithScroll_Public_Void_byref_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06008E99 RID: 36505 RVA: 0x002F0D80 File Offset: 0x002EEF80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 327963, XrefRangeEnd = 327964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Position(Vector2 positionbt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref positionbt;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupListItem.NativeMethodInfoPtr_Position_Public_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06008E9A RID: 36506 RVA: 0x002F0DD4 File Offset: 0x002EEFD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 327964, XrefRangeEnd = 327970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PopupListItem()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PopupListItem>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupListItem.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008E9B RID: 36507 RVA: 0x002F0E20 File Offset: 0x002EF020
		// Note: this type is marked as 'beforefieldinit'.
		static PopupListItem()
		{
			Il2CppClassPointerStore<PopupListItem>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "PopupListItem");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PopupListItem>.NativeClassPtr);
			PopupListItem.NativeFieldInfoPtr_Show = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PopupListItem>.NativeClassPtr, "Show");
			PopupListItem.NativeFieldInfoPtr_Title = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PopupListItem>.NativeClassPtr, "Title");
			PopupListItem.NativeFieldInfoPtr_ColCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PopupListItem>.NativeClassPtr, "ColCount");
			PopupListItem.NativeFieldInfoPtr_ColWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PopupListItem>.NativeClassPtr, "ColWidth");
			PopupListItem.NativeFieldInfoPtr_ColHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PopupListItem>.NativeClassPtr, "ColHeight");
			PopupListItem.NativeFieldInfoPtr_KeepOpen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PopupListItem>.NativeClassPtr, "KeepOpen");
			PopupListItem.NativeFieldInfoPtr_Tag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PopupListItem>.NativeClassPtr, "Tag");
			PopupListItem.NativeFieldInfoPtr_EspaceX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PopupListItem>.NativeClassPtr, "EspaceX");
			PopupListItem.NativeFieldInfoPtr_EspaceY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PopupListItem>.NativeClassPtr, "EspaceY");
			PopupListItem.NativeFieldInfoPtr_TitleHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PopupListItem>.NativeClassPtr, "TitleHeight");
			PopupListItem.NativeFieldInfoPtr_itemHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PopupListItem>.NativeClassPtr, "itemHeight");
			PopupListItem.NativeFieldInfoPtr_selectedItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PopupListItem>.NativeClassPtr, "selectedItem");
			PopupListItem.NativeFieldInfoPtr_myStyle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PopupListItem>.NativeClassPtr, "myStyle");
			PopupListItem.NativeFieldInfoPtr_positionbt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PopupListItem>.NativeClassPtr, "positionbt");
			PopupListItem.NativeFieldInfoPtr_list = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PopupListItem>.NativeClassPtr, "list");
			PopupListItem.NativeFieldInfoPtr_scrollPosSoundFont = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PopupListItem>.NativeClassPtr, "scrollPosSoundFont");
			PopupListItem.NativeFieldInfoPtr_resizedWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PopupListItem>.NativeClassPtr, "resizedWidth");
			PopupListItem.NativeFieldInfoPtr_resizedHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PopupListItem>.NativeClassPtr, "resizedHeight");
			PopupListItem.NativeFieldInfoPtr_calculatedColCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PopupListItem>.NativeClassPtr, "calculatedColCount");
			PopupListItem.NativeFieldInfoPtr_realItemCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PopupListItem>.NativeClassPtr, "realItemCount");
			PopupListItem.NativeFieldInfoPtr_countRow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PopupListItem>.NativeClassPtr, "countRow");
			PopupListItem.NativeFieldInfoPtr_filterItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PopupListItem>.NativeClassPtr, "filterItem");
			PopupListItem.NativeFieldInfoPtr_OnSelect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PopupListItem>.NativeClassPtr, "OnSelect");
			PopupListItem.NativeFieldInfoPtr_windowRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PopupListItem>.NativeClassPtr, "windowRect");
			PopupListItem.NativeMethodInfoPtr_get_CountRow_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupListItem>.NativeClassPtr, 100685646);
			PopupListItem.NativeMethodInfoPtr_Draw_Public_Void_List_1_MPTKListItem_Int32_CustomStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupListItem>.NativeClassPtr, 100685647);
			PopupListItem.NativeMethodInfoPtr_DrawWindow_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupListItem>.NativeClassPtr, 100685648);
			PopupListItem.NativeMethodInfoPtr_PositionWithScroll_Public_Void_byref_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupListItem>.NativeClassPtr, 100685649);
			PopupListItem.NativeMethodInfoPtr_Position_Public_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupListItem>.NativeClassPtr, 100685650);
			PopupListItem.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupListItem>.NativeClassPtr, 100685651);
		}

		// Token: 0x06008E9C RID: 36508 RVA: 0x00003C40 File Offset: 0x00001E40
		public PopupListItem(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001C30 RID: 7216
		// (get) Token: 0x06008E9D RID: 36509 RVA: 0x002F10A8 File Offset: 0x002EF2A8
		// (set) Token: 0x06008E9E RID: 36510 RVA: 0x002F10D0 File Offset: 0x002EF2D0
		public unsafe bool Show
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_Show);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_Show)) = value;
			}
		}

		// Token: 0x17001C31 RID: 7217
		// (get) Token: 0x06008E9F RID: 36511 RVA: 0x002F10F4 File Offset: 0x002EF2F4
		// (set) Token: 0x06008EA0 RID: 36512 RVA: 0x002F111D File Offset: 0x002EF31D
		public unsafe string Title
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_Title);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_Title), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001C32 RID: 7218
		// (get) Token: 0x06008EA1 RID: 36513 RVA: 0x002F1144 File Offset: 0x002EF344
		// (set) Token: 0x06008EA2 RID: 36514 RVA: 0x002F116C File Offset: 0x002EF36C
		public unsafe int ColCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_ColCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_ColCount)) = value;
			}
		}

		// Token: 0x17001C33 RID: 7219
		// (get) Token: 0x06008EA3 RID: 36515 RVA: 0x002F1190 File Offset: 0x002EF390
		// (set) Token: 0x06008EA4 RID: 36516 RVA: 0x002F11B8 File Offset: 0x002EF3B8
		public unsafe int ColWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_ColWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_ColWidth)) = value;
			}
		}

		// Token: 0x17001C34 RID: 7220
		// (get) Token: 0x06008EA5 RID: 36517 RVA: 0x002F11DC File Offset: 0x002EF3DC
		// (set) Token: 0x06008EA6 RID: 36518 RVA: 0x002F1204 File Offset: 0x002EF404
		public unsafe int ColHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_ColHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_ColHeight)) = value;
			}
		}

		// Token: 0x17001C35 RID: 7221
		// (get) Token: 0x06008EA7 RID: 36519 RVA: 0x002F1228 File Offset: 0x002EF428
		// (set) Token: 0x06008EA8 RID: 36520 RVA: 0x002F1250 File Offset: 0x002EF450
		public unsafe bool KeepOpen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_KeepOpen);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_KeepOpen)) = value;
			}
		}

		// Token: 0x17001C36 RID: 7222
		// (get) Token: 0x06008EA9 RID: 36521 RVA: 0x002F1274 File Offset: 0x002EF474
		// (set) Token: 0x06008EAA RID: 36522 RVA: 0x002F12A8 File Offset: 0x002EF4A8
		public unsafe global::Il2CppSystem.Object Tag
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_Tag);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_Tag), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001C37 RID: 7223
		// (get) Token: 0x06008EAB RID: 36523 RVA: 0x002F12D0 File Offset: 0x002EF4D0
		// (set) Token: 0x06008EAC RID: 36524 RVA: 0x002F12F8 File Offset: 0x002EF4F8
		public unsafe int EspaceX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_EspaceX);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_EspaceX)) = value;
			}
		}

		// Token: 0x17001C38 RID: 7224
		// (get) Token: 0x06008EAD RID: 36525 RVA: 0x002F131C File Offset: 0x002EF51C
		// (set) Token: 0x06008EAE RID: 36526 RVA: 0x002F1344 File Offset: 0x002EF544
		public unsafe int EspaceY
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_EspaceY);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_EspaceY)) = value;
			}
		}

		// Token: 0x17001C39 RID: 7225
		// (get) Token: 0x06008EAF RID: 36527 RVA: 0x002F1368 File Offset: 0x002EF568
		// (set) Token: 0x06008EB0 RID: 36528 RVA: 0x002F1390 File Offset: 0x002EF590
		public unsafe int TitleHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_TitleHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_TitleHeight)) = value;
			}
		}

		// Token: 0x17001C3A RID: 7226
		// (get) Token: 0x06008EB1 RID: 36529 RVA: 0x002F13B4 File Offset: 0x002EF5B4
		// (set) Token: 0x06008EB2 RID: 36530 RVA: 0x002F13DC File Offset: 0x002EF5DC
		public unsafe int itemHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_itemHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_itemHeight)) = value;
			}
		}

		// Token: 0x17001C3B RID: 7227
		// (get) Token: 0x06008EB3 RID: 36531 RVA: 0x002F1400 File Offset: 0x002EF600
		// (set) Token: 0x06008EB4 RID: 36532 RVA: 0x002F1428 File Offset: 0x002EF628
		public unsafe int selectedItem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_selectedItem);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_selectedItem)) = value;
			}
		}

		// Token: 0x17001C3C RID: 7228
		// (get) Token: 0x06008EB5 RID: 36533 RVA: 0x002F144C File Offset: 0x002EF64C
		// (set) Token: 0x06008EB6 RID: 36534 RVA: 0x002F1480 File Offset: 0x002EF680
		public unsafe CustomStyle myStyle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_myStyle);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CustomStyle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_myStyle), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001C3D RID: 7229
		// (get) Token: 0x06008EB7 RID: 36535 RVA: 0x002F14A8 File Offset: 0x002EF6A8
		// (set) Token: 0x06008EB8 RID: 36536 RVA: 0x002F14D0 File Offset: 0x002EF6D0
		public unsafe Vector2 positionbt
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_positionbt);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_positionbt)) = value;
			}
		}

		// Token: 0x17001C3E RID: 7230
		// (get) Token: 0x06008EB9 RID: 36537 RVA: 0x002F14F4 File Offset: 0x002EF6F4
		// (set) Token: 0x06008EBA RID: 36538 RVA: 0x002F1528 File Offset: 0x002EF728
		public unsafe List<MPTKListItem> list
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_list);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MPTKListItem>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_list), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001C3F RID: 7231
		// (get) Token: 0x06008EBB RID: 36539 RVA: 0x002F1550 File Offset: 0x002EF750
		// (set) Token: 0x06008EBC RID: 36540 RVA: 0x002F1578 File Offset: 0x002EF778
		public unsafe Vector2 scrollPosSoundFont
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_scrollPosSoundFont);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_scrollPosSoundFont)) = value;
			}
		}

		// Token: 0x17001C40 RID: 7232
		// (get) Token: 0x06008EBD RID: 36541 RVA: 0x002F159C File Offset: 0x002EF79C
		// (set) Token: 0x06008EBE RID: 36542 RVA: 0x002F15C4 File Offset: 0x002EF7C4
		public unsafe int resizedWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_resizedWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_resizedWidth)) = value;
			}
		}

		// Token: 0x17001C41 RID: 7233
		// (get) Token: 0x06008EBF RID: 36543 RVA: 0x002F15E8 File Offset: 0x002EF7E8
		// (set) Token: 0x06008EC0 RID: 36544 RVA: 0x002F1610 File Offset: 0x002EF810
		public unsafe int resizedHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_resizedHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_resizedHeight)) = value;
			}
		}

		// Token: 0x17001C42 RID: 7234
		// (get) Token: 0x06008EC1 RID: 36545 RVA: 0x002F1634 File Offset: 0x002EF834
		// (set) Token: 0x06008EC2 RID: 36546 RVA: 0x002F165C File Offset: 0x002EF85C
		public unsafe int calculatedColCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_calculatedColCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_calculatedColCount)) = value;
			}
		}

		// Token: 0x17001C43 RID: 7235
		// (get) Token: 0x06008EC3 RID: 36547 RVA: 0x002F1680 File Offset: 0x002EF880
		// (set) Token: 0x06008EC4 RID: 36548 RVA: 0x002F16A8 File Offset: 0x002EF8A8
		public unsafe int realItemCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_realItemCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_realItemCount)) = value;
			}
		}

		// Token: 0x17001C44 RID: 7236
		// (get) Token: 0x06008EC5 RID: 36549 RVA: 0x002F16CC File Offset: 0x002EF8CC
		// (set) Token: 0x06008EC6 RID: 36550 RVA: 0x002F16F4 File Offset: 0x002EF8F4
		public unsafe int countRow
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_countRow);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_countRow)) = value;
			}
		}

		// Token: 0x17001C45 RID: 7237
		// (get) Token: 0x06008EC7 RID: 36551 RVA: 0x002F1718 File Offset: 0x002EF918
		// (set) Token: 0x06008EC8 RID: 36552 RVA: 0x002F1741 File Offset: 0x002EF941
		public unsafe string filterItem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_filterItem);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_filterItem), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001C46 RID: 7238
		// (get) Token: 0x06008EC9 RID: 36553 RVA: 0x002F1768 File Offset: 0x002EF968
		// (set) Token: 0x06008ECA RID: 36554 RVA: 0x002F179C File Offset: 0x002EF99C
		public unsafe Action<global::Il2CppSystem.Object, int, int> OnSelect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_OnSelect);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<global::Il2CppSystem.Object, int, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_OnSelect), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001C47 RID: 7239
		// (get) Token: 0x06008ECB RID: 36555 RVA: 0x002F17C4 File Offset: 0x002EF9C4
		// (set) Token: 0x06008ECC RID: 36556 RVA: 0x002F17EC File Offset: 0x002EF9EC
		public unsafe Rect windowRect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_windowRect);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupListItem.NativeFieldInfoPtr_windowRect)) = value;
			}
		}

		// Token: 0x04007321 RID: 29473
		private static readonly IntPtr NativeFieldInfoPtr_Show;

		// Token: 0x04007322 RID: 29474
		private static readonly IntPtr NativeFieldInfoPtr_Title;

		// Token: 0x04007323 RID: 29475
		private static readonly IntPtr NativeFieldInfoPtr_ColCount;

		// Token: 0x04007324 RID: 29476
		private static readonly IntPtr NativeFieldInfoPtr_ColWidth;

		// Token: 0x04007325 RID: 29477
		private static readonly IntPtr NativeFieldInfoPtr_ColHeight;

		// Token: 0x04007326 RID: 29478
		private static readonly IntPtr NativeFieldInfoPtr_KeepOpen;

		// Token: 0x04007327 RID: 29479
		private static readonly IntPtr NativeFieldInfoPtr_Tag;

		// Token: 0x04007328 RID: 29480
		private static readonly IntPtr NativeFieldInfoPtr_EspaceX;

		// Token: 0x04007329 RID: 29481
		private static readonly IntPtr NativeFieldInfoPtr_EspaceY;

		// Token: 0x0400732A RID: 29482
		private static readonly IntPtr NativeFieldInfoPtr_TitleHeight;

		// Token: 0x0400732B RID: 29483
		private static readonly IntPtr NativeFieldInfoPtr_itemHeight;

		// Token: 0x0400732C RID: 29484
		private static readonly IntPtr NativeFieldInfoPtr_selectedItem;

		// Token: 0x0400732D RID: 29485
		private static readonly IntPtr NativeFieldInfoPtr_myStyle;

		// Token: 0x0400732E RID: 29486
		private static readonly IntPtr NativeFieldInfoPtr_positionbt;

		// Token: 0x0400732F RID: 29487
		private static readonly IntPtr NativeFieldInfoPtr_list;

		// Token: 0x04007330 RID: 29488
		private static readonly IntPtr NativeFieldInfoPtr_scrollPosSoundFont;

		// Token: 0x04007331 RID: 29489
		private static readonly IntPtr NativeFieldInfoPtr_resizedWidth;

		// Token: 0x04007332 RID: 29490
		private static readonly IntPtr NativeFieldInfoPtr_resizedHeight;

		// Token: 0x04007333 RID: 29491
		private static readonly IntPtr NativeFieldInfoPtr_calculatedColCount;

		// Token: 0x04007334 RID: 29492
		private static readonly IntPtr NativeFieldInfoPtr_realItemCount;

		// Token: 0x04007335 RID: 29493
		private static readonly IntPtr NativeFieldInfoPtr_countRow;

		// Token: 0x04007336 RID: 29494
		private static readonly IntPtr NativeFieldInfoPtr_filterItem;

		// Token: 0x04007337 RID: 29495
		private static readonly IntPtr NativeFieldInfoPtr_OnSelect;

		// Token: 0x04007338 RID: 29496
		private static readonly IntPtr NativeFieldInfoPtr_windowRect;

		// Token: 0x04007339 RID: 29497
		private static readonly IntPtr NativeMethodInfoPtr_get_CountRow_Public_get_Int32_0;

		// Token: 0x0400733A RID: 29498
		private static readonly IntPtr NativeMethodInfoPtr_Draw_Public_Void_List_1_MPTKListItem_Int32_CustomStyle_0;

		// Token: 0x0400733B RID: 29499
		private static readonly IntPtr NativeMethodInfoPtr_DrawWindow_Private_Void_Int32_0;

		// Token: 0x0400733C RID: 29500
		private static readonly IntPtr NativeMethodInfoPtr_PositionWithScroll_Public_Void_byref_Vector2_0;

		// Token: 0x0400733D RID: 29501
		private static readonly IntPtr NativeMethodInfoPtr_Position_Public_Void_Vector2_0;

		// Token: 0x0400733E RID: 29502
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
