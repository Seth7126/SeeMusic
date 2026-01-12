using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using TMPro;
using UnityEngine;

namespace Michsky.UI.ModernUIPack
{
	// Token: 0x0200013D RID: 317
	public class UIManager : ScriptableObject
	{
		// Token: 0x06003D9B RID: 15771 RVA: 0x0014D394 File Offset: 0x0014B594
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 150896, XrefRangeEnd = 150897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UIManager()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UIManager>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIManager.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003D9C RID: 15772 RVA: 0x0014D3E0 File Offset: 0x0014B5E0
		// Note: this type is marked as 'beforefieldinit'.
		static UIManager()
		{
			Il2CppClassPointerStore<UIManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "Michsky.UI.ModernUIPack", "UIManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UIManager>.NativeClassPtr);
			UIManager.NativeFieldInfoPtr_enableDynamicUpdate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "enableDynamicUpdate");
			UIManager.NativeFieldInfoPtr_enableExtendedColorPicker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "enableExtendedColorPicker");
			UIManager.NativeFieldInfoPtr_editorHints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "editorHints");
			UIManager.NativeFieldInfoPtr_animatedIconColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "animatedIconColor");
			UIManager.NativeFieldInfoPtr_buttonThemeType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "buttonThemeType");
			UIManager.NativeFieldInfoPtr_buttonFont = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "buttonFont");
			UIManager.NativeFieldInfoPtr_buttonFontSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "buttonFontSize");
			UIManager.NativeFieldInfoPtr_buttonBorderColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "buttonBorderColor");
			UIManager.NativeFieldInfoPtr_buttonFilledColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "buttonFilledColor");
			UIManager.NativeFieldInfoPtr_buttonTextBasicColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "buttonTextBasicColor");
			UIManager.NativeFieldInfoPtr_buttonTextColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "buttonTextColor");
			UIManager.NativeFieldInfoPtr_buttonTextHighlightedColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "buttonTextHighlightedColor");
			UIManager.NativeFieldInfoPtr_buttonIconBasicColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "buttonIconBasicColor");
			UIManager.NativeFieldInfoPtr_buttonIconColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "buttonIconColor");
			UIManager.NativeFieldInfoPtr_buttonIconHighlightedColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "buttonIconHighlightedColor");
			UIManager.NativeFieldInfoPtr_dropdownItemFont = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "dropdownItemFont");
			UIManager.NativeFieldInfoPtr_dropdownThemeType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "dropdownThemeType");
			UIManager.NativeFieldInfoPtr_dropdownAnimationType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "dropdownAnimationType");
			UIManager.NativeFieldInfoPtr_dropdownFont = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "dropdownFont");
			UIManager.NativeFieldInfoPtr_dropdownColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "dropdownColor");
			UIManager.NativeFieldInfoPtr_dropdownTextColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "dropdownTextColor");
			UIManager.NativeFieldInfoPtr_dropdownIconColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "dropdownIconColor");
			UIManager.NativeFieldInfoPtr_dropdownItemColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "dropdownItemColor");
			UIManager.NativeFieldInfoPtr_dropdownItemTextColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "dropdownItemTextColor");
			UIManager.NativeFieldInfoPtr_dropdownItemIconColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "dropdownItemIconColor");
			UIManager.NativeFieldInfoPtr_selectorFont = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "selectorFont");
			UIManager.NativeFieldInfoPtr_selectorColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "selectorColor");
			UIManager.NativeFieldInfoPtr_selectorHighlightedColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "selectorHighlightedColor");
			UIManager.NativeFieldInfoPtr_hSelectorInvertAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "hSelectorInvertAnimation");
			UIManager.NativeFieldInfoPtr_hSelectorLoopSelection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "hSelectorLoopSelection");
			UIManager.NativeFieldInfoPtr_inputFieldFont = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "inputFieldFont");
			UIManager.NativeFieldInfoPtr_inputFieldColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "inputFieldColor");
			UIManager.NativeFieldInfoPtr_modalWindowTitleFont = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "modalWindowTitleFont");
			UIManager.NativeFieldInfoPtr_modalWindowContentFont = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "modalWindowContentFont");
			UIManager.NativeFieldInfoPtr_modalThemeType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "modalThemeType");
			UIManager.NativeFieldInfoPtr_modalWindowTitleColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "modalWindowTitleColor");
			UIManager.NativeFieldInfoPtr_modalWindowDescriptionColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "modalWindowDescriptionColor");
			UIManager.NativeFieldInfoPtr_modalWindowIconColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "modalWindowIconColor");
			UIManager.NativeFieldInfoPtr_modalWindowBackgroundColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "modalWindowBackgroundColor");
			UIManager.NativeFieldInfoPtr_modalWindowContentPanelColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "modalWindowContentPanelColor");
			UIManager.NativeFieldInfoPtr_notificationTitleFont = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "notificationTitleFont");
			UIManager.NativeFieldInfoPtr_notificationDescriptionFont = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "notificationDescriptionFont");
			UIManager.NativeFieldInfoPtr_notificationThemeType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "notificationThemeType");
			UIManager.NativeFieldInfoPtr_notificationBackgroundColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "notificationBackgroundColor");
			UIManager.NativeFieldInfoPtr_notificationTitleColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "notificationTitleColor");
			UIManager.NativeFieldInfoPtr_notificationDescriptionColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "notificationDescriptionColor");
			UIManager.NativeFieldInfoPtr_notificationIconColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "notificationIconColor");
			UIManager.NativeFieldInfoPtr_progressBarLabelFont = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "progressBarLabelFont");
			UIManager.NativeFieldInfoPtr_progressBarColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "progressBarColor");
			UIManager.NativeFieldInfoPtr_progressBarBackgroundColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "progressBarBackgroundColor");
			UIManager.NativeFieldInfoPtr_progressBarLoopBackgroundColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "progressBarLoopBackgroundColor");
			UIManager.NativeFieldInfoPtr_progressBarLabelColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "progressBarLabelColor");
			UIManager.NativeFieldInfoPtr_scrollbarColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "scrollbarColor");
			UIManager.NativeFieldInfoPtr_scrollbarBackgroundColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "scrollbarBackgroundColor");
			UIManager.NativeFieldInfoPtr_sliderLabelFont = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "sliderLabelFont");
			UIManager.NativeFieldInfoPtr_sliderThemeType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "sliderThemeType");
			UIManager.NativeFieldInfoPtr_sliderColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "sliderColor");
			UIManager.NativeFieldInfoPtr_sliderBackgroundColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "sliderBackgroundColor");
			UIManager.NativeFieldInfoPtr_sliderLabelColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "sliderLabelColor");
			UIManager.NativeFieldInfoPtr_sliderPopupLabelColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "sliderPopupLabelColor");
			UIManager.NativeFieldInfoPtr_sliderHandleColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "sliderHandleColor");
			UIManager.NativeFieldInfoPtr_switchBorderColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "switchBorderColor");
			UIManager.NativeFieldInfoPtr_switchBackgroundColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "switchBackgroundColor");
			UIManager.NativeFieldInfoPtr_switchHandleOnColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "switchHandleOnColor");
			UIManager.NativeFieldInfoPtr_switchHandleOffColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "switchHandleOffColor");
			UIManager.NativeFieldInfoPtr_toggleFont = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "toggleFont");
			UIManager.NativeFieldInfoPtr_toggleThemeType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "toggleThemeType");
			UIManager.NativeFieldInfoPtr_toggleTextColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "toggleTextColor");
			UIManager.NativeFieldInfoPtr_toggleBorderColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "toggleBorderColor");
			UIManager.NativeFieldInfoPtr_toggleBackgroundColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "toggleBackgroundColor");
			UIManager.NativeFieldInfoPtr_toggleCheckColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "toggleCheckColor");
			UIManager.NativeFieldInfoPtr_tooltipFont = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "tooltipFont");
			UIManager.NativeFieldInfoPtr_tooltipTextColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "tooltipTextColor");
			UIManager.NativeFieldInfoPtr_tooltipBackgroundColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIManager>.NativeClassPtr, "tooltipBackgroundColor");
			UIManager.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIManager>.NativeClassPtr, 100673352);
		}

		// Token: 0x06003D9D RID: 15773 RVA: 0x00066EC0 File Offset: 0x000650C0
		public UIManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000BA6 RID: 2982
		// (get) Token: 0x06003D9E RID: 15774 RVA: 0x0014D9EC File Offset: 0x0014BBEC
		// (set) Token: 0x06003D9F RID: 15775 RVA: 0x0014DA14 File Offset: 0x0014BC14
		public unsafe bool enableDynamicUpdate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_enableDynamicUpdate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_enableDynamicUpdate)) = value;
			}
		}

		// Token: 0x17000BA7 RID: 2983
		// (get) Token: 0x06003DA0 RID: 15776 RVA: 0x0014DA38 File Offset: 0x0014BC38
		// (set) Token: 0x06003DA1 RID: 15777 RVA: 0x0014DA60 File Offset: 0x0014BC60
		public unsafe bool enableExtendedColorPicker
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_enableExtendedColorPicker);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_enableExtendedColorPicker)) = value;
			}
		}

		// Token: 0x17000BA8 RID: 2984
		// (get) Token: 0x06003DA2 RID: 15778 RVA: 0x0014DA84 File Offset: 0x0014BC84
		// (set) Token: 0x06003DA3 RID: 15779 RVA: 0x0014DAAC File Offset: 0x0014BCAC
		public unsafe bool editorHints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_editorHints);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_editorHints)) = value;
			}
		}

		// Token: 0x17000BA9 RID: 2985
		// (get) Token: 0x06003DA4 RID: 15780 RVA: 0x0014DAD0 File Offset: 0x0014BCD0
		// (set) Token: 0x06003DA5 RID: 15781 RVA: 0x0014DAF8 File Offset: 0x0014BCF8
		public unsafe Color animatedIconColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_animatedIconColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_animatedIconColor)) = value;
			}
		}

		// Token: 0x17000BAA RID: 2986
		// (get) Token: 0x06003DA6 RID: 15782 RVA: 0x0014DB1C File Offset: 0x0014BD1C
		// (set) Token: 0x06003DA7 RID: 15783 RVA: 0x0014DB44 File Offset: 0x0014BD44
		public unsafe UIManager.EnumNPublicSealedvaBACU3v0 buttonThemeType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_buttonThemeType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_buttonThemeType)) = value;
			}
		}

		// Token: 0x17000BAB RID: 2987
		// (get) Token: 0x06003DA8 RID: 15784 RVA: 0x0014DB68 File Offset: 0x0014BD68
		// (set) Token: 0x06003DA9 RID: 15785 RVA: 0x0014DB9C File Offset: 0x0014BD9C
		public unsafe TMP_FontAsset buttonFont
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_buttonFont);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_FontAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_buttonFont), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BAC RID: 2988
		// (get) Token: 0x06003DAA RID: 15786 RVA: 0x0014DBC4 File Offset: 0x0014BDC4
		// (set) Token: 0x06003DAB RID: 15787 RVA: 0x0014DBEC File Offset: 0x0014BDEC
		public unsafe float buttonFontSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_buttonFontSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_buttonFontSize)) = value;
			}
		}

		// Token: 0x17000BAD RID: 2989
		// (get) Token: 0x06003DAC RID: 15788 RVA: 0x0014DC10 File Offset: 0x0014BE10
		// (set) Token: 0x06003DAD RID: 15789 RVA: 0x0014DC38 File Offset: 0x0014BE38
		public unsafe Color buttonBorderColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_buttonBorderColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_buttonBorderColor)) = value;
			}
		}

		// Token: 0x17000BAE RID: 2990
		// (get) Token: 0x06003DAE RID: 15790 RVA: 0x0014DC5C File Offset: 0x0014BE5C
		// (set) Token: 0x06003DAF RID: 15791 RVA: 0x0014DC84 File Offset: 0x0014BE84
		public unsafe Color buttonFilledColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_buttonFilledColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_buttonFilledColor)) = value;
			}
		}

		// Token: 0x17000BAF RID: 2991
		// (get) Token: 0x06003DB0 RID: 15792 RVA: 0x0014DCA8 File Offset: 0x0014BEA8
		// (set) Token: 0x06003DB1 RID: 15793 RVA: 0x0014DCD0 File Offset: 0x0014BED0
		public unsafe Color buttonTextBasicColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_buttonTextBasicColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_buttonTextBasicColor)) = value;
			}
		}

		// Token: 0x17000BB0 RID: 2992
		// (get) Token: 0x06003DB2 RID: 15794 RVA: 0x0014DCF4 File Offset: 0x0014BEF4
		// (set) Token: 0x06003DB3 RID: 15795 RVA: 0x0014DD1C File Offset: 0x0014BF1C
		public unsafe Color buttonTextColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_buttonTextColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_buttonTextColor)) = value;
			}
		}

		// Token: 0x17000BB1 RID: 2993
		// (get) Token: 0x06003DB4 RID: 15796 RVA: 0x0014DD40 File Offset: 0x0014BF40
		// (set) Token: 0x06003DB5 RID: 15797 RVA: 0x0014DD68 File Offset: 0x0014BF68
		public unsafe Color buttonTextHighlightedColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_buttonTextHighlightedColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_buttonTextHighlightedColor)) = value;
			}
		}

		// Token: 0x17000BB2 RID: 2994
		// (get) Token: 0x06003DB6 RID: 15798 RVA: 0x0014DD8C File Offset: 0x0014BF8C
		// (set) Token: 0x06003DB7 RID: 15799 RVA: 0x0014DDB4 File Offset: 0x0014BFB4
		public unsafe Color buttonIconBasicColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_buttonIconBasicColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_buttonIconBasicColor)) = value;
			}
		}

		// Token: 0x17000BB3 RID: 2995
		// (get) Token: 0x06003DB8 RID: 15800 RVA: 0x0014DDD8 File Offset: 0x0014BFD8
		// (set) Token: 0x06003DB9 RID: 15801 RVA: 0x0014DE00 File Offset: 0x0014C000
		public unsafe Color buttonIconColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_buttonIconColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_buttonIconColor)) = value;
			}
		}

		// Token: 0x17000BB4 RID: 2996
		// (get) Token: 0x06003DBA RID: 15802 RVA: 0x0014DE24 File Offset: 0x0014C024
		// (set) Token: 0x06003DBB RID: 15803 RVA: 0x0014DE4C File Offset: 0x0014C04C
		public unsafe Color buttonIconHighlightedColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_buttonIconHighlightedColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_buttonIconHighlightedColor)) = value;
			}
		}

		// Token: 0x17000BB5 RID: 2997
		// (get) Token: 0x06003DBC RID: 15804 RVA: 0x0014DE70 File Offset: 0x0014C070
		// (set) Token: 0x06003DBD RID: 15805 RVA: 0x0014DEA4 File Offset: 0x0014C0A4
		public unsafe TMP_FontAsset dropdownItemFont
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_dropdownItemFont);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_FontAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_dropdownItemFont), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BB6 RID: 2998
		// (get) Token: 0x06003DBE RID: 15806 RVA: 0x0014DECC File Offset: 0x0014C0CC
		// (set) Token: 0x06003DBF RID: 15807 RVA: 0x0014DEF4 File Offset: 0x0014C0F4
		public unsafe UIManager.EnumNPublicSealedvaBACU3v1 dropdownThemeType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_dropdownThemeType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_dropdownThemeType)) = value;
			}
		}

		// Token: 0x17000BB7 RID: 2999
		// (get) Token: 0x06003DC0 RID: 15808 RVA: 0x0014DF18 File Offset: 0x0014C118
		// (set) Token: 0x06003DC1 RID: 15809 RVA: 0x0014DF40 File Offset: 0x0014C140
		public unsafe UIManager.EnumNPublicSealedvaFASLST4vUnique dropdownAnimationType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_dropdownAnimationType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_dropdownAnimationType)) = value;
			}
		}

		// Token: 0x17000BB8 RID: 3000
		// (get) Token: 0x06003DC2 RID: 15810 RVA: 0x0014DF64 File Offset: 0x0014C164
		// (set) Token: 0x06003DC3 RID: 15811 RVA: 0x0014DF98 File Offset: 0x0014C198
		public unsafe TMP_FontAsset dropdownFont
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_dropdownFont);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_FontAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_dropdownFont), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BB9 RID: 3001
		// (get) Token: 0x06003DC4 RID: 15812 RVA: 0x0014DFC0 File Offset: 0x0014C1C0
		// (set) Token: 0x06003DC5 RID: 15813 RVA: 0x0014DFE8 File Offset: 0x0014C1E8
		public unsafe Color dropdownColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_dropdownColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_dropdownColor)) = value;
			}
		}

		// Token: 0x17000BBA RID: 3002
		// (get) Token: 0x06003DC6 RID: 15814 RVA: 0x0014E00C File Offset: 0x0014C20C
		// (set) Token: 0x06003DC7 RID: 15815 RVA: 0x0014E034 File Offset: 0x0014C234
		public unsafe Color dropdownTextColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_dropdownTextColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_dropdownTextColor)) = value;
			}
		}

		// Token: 0x17000BBB RID: 3003
		// (get) Token: 0x06003DC8 RID: 15816 RVA: 0x0014E058 File Offset: 0x0014C258
		// (set) Token: 0x06003DC9 RID: 15817 RVA: 0x0014E080 File Offset: 0x0014C280
		public unsafe Color dropdownIconColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_dropdownIconColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_dropdownIconColor)) = value;
			}
		}

		// Token: 0x17000BBC RID: 3004
		// (get) Token: 0x06003DCA RID: 15818 RVA: 0x0014E0A4 File Offset: 0x0014C2A4
		// (set) Token: 0x06003DCB RID: 15819 RVA: 0x0014E0CC File Offset: 0x0014C2CC
		public unsafe Color dropdownItemColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_dropdownItemColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_dropdownItemColor)) = value;
			}
		}

		// Token: 0x17000BBD RID: 3005
		// (get) Token: 0x06003DCC RID: 15820 RVA: 0x0014E0F0 File Offset: 0x0014C2F0
		// (set) Token: 0x06003DCD RID: 15821 RVA: 0x0014E118 File Offset: 0x0014C318
		public unsafe Color dropdownItemTextColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_dropdownItemTextColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_dropdownItemTextColor)) = value;
			}
		}

		// Token: 0x17000BBE RID: 3006
		// (get) Token: 0x06003DCE RID: 15822 RVA: 0x0014E13C File Offset: 0x0014C33C
		// (set) Token: 0x06003DCF RID: 15823 RVA: 0x0014E164 File Offset: 0x0014C364
		public unsafe Color dropdownItemIconColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_dropdownItemIconColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_dropdownItemIconColor)) = value;
			}
		}

		// Token: 0x17000BBF RID: 3007
		// (get) Token: 0x06003DD0 RID: 15824 RVA: 0x0014E188 File Offset: 0x0014C388
		// (set) Token: 0x06003DD1 RID: 15825 RVA: 0x0014E1BC File Offset: 0x0014C3BC
		public unsafe TMP_FontAsset selectorFont
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_selectorFont);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_FontAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_selectorFont), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BC0 RID: 3008
		// (get) Token: 0x06003DD2 RID: 15826 RVA: 0x0014E1E4 File Offset: 0x0014C3E4
		// (set) Token: 0x06003DD3 RID: 15827 RVA: 0x0014E20C File Offset: 0x0014C40C
		public unsafe Color selectorColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_selectorColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_selectorColor)) = value;
			}
		}

		// Token: 0x17000BC1 RID: 3009
		// (get) Token: 0x06003DD4 RID: 15828 RVA: 0x0014E230 File Offset: 0x0014C430
		// (set) Token: 0x06003DD5 RID: 15829 RVA: 0x0014E258 File Offset: 0x0014C458
		public unsafe Color selectorHighlightedColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_selectorHighlightedColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_selectorHighlightedColor)) = value;
			}
		}

		// Token: 0x17000BC2 RID: 3010
		// (get) Token: 0x06003DD6 RID: 15830 RVA: 0x0014E27C File Offset: 0x0014C47C
		// (set) Token: 0x06003DD7 RID: 15831 RVA: 0x0014E2A4 File Offset: 0x0014C4A4
		public unsafe bool hSelectorInvertAnimation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_hSelectorInvertAnimation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_hSelectorInvertAnimation)) = value;
			}
		}

		// Token: 0x17000BC3 RID: 3011
		// (get) Token: 0x06003DD8 RID: 15832 RVA: 0x0014E2C8 File Offset: 0x0014C4C8
		// (set) Token: 0x06003DD9 RID: 15833 RVA: 0x0014E2F0 File Offset: 0x0014C4F0
		public unsafe bool hSelectorLoopSelection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_hSelectorLoopSelection);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_hSelectorLoopSelection)) = value;
			}
		}

		// Token: 0x17000BC4 RID: 3012
		// (get) Token: 0x06003DDA RID: 15834 RVA: 0x0014E314 File Offset: 0x0014C514
		// (set) Token: 0x06003DDB RID: 15835 RVA: 0x0014E348 File Offset: 0x0014C548
		public unsafe TMP_FontAsset inputFieldFont
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_inputFieldFont);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_FontAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_inputFieldFont), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BC5 RID: 3013
		// (get) Token: 0x06003DDC RID: 15836 RVA: 0x0014E370 File Offset: 0x0014C570
		// (set) Token: 0x06003DDD RID: 15837 RVA: 0x0014E398 File Offset: 0x0014C598
		public unsafe Color inputFieldColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_inputFieldColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_inputFieldColor)) = value;
			}
		}

		// Token: 0x17000BC6 RID: 3014
		// (get) Token: 0x06003DDE RID: 15838 RVA: 0x0014E3BC File Offset: 0x0014C5BC
		// (set) Token: 0x06003DDF RID: 15839 RVA: 0x0014E3F0 File Offset: 0x0014C5F0
		public unsafe TMP_FontAsset modalWindowTitleFont
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_modalWindowTitleFont);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_FontAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_modalWindowTitleFont), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BC7 RID: 3015
		// (get) Token: 0x06003DE0 RID: 15840 RVA: 0x0014E418 File Offset: 0x0014C618
		// (set) Token: 0x06003DE1 RID: 15841 RVA: 0x0014E44C File Offset: 0x0014C64C
		public unsafe TMP_FontAsset modalWindowContentFont
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_modalWindowContentFont);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_FontAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_modalWindowContentFont), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BC8 RID: 3016
		// (get) Token: 0x06003DE2 RID: 15842 RVA: 0x0014E474 File Offset: 0x0014C674
		// (set) Token: 0x06003DE3 RID: 15843 RVA: 0x0014E49C File Offset: 0x0014C69C
		public unsafe UIManager.EnumNPublicSealedvaBACU3v1 modalThemeType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_modalThemeType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_modalThemeType)) = value;
			}
		}

		// Token: 0x17000BC9 RID: 3017
		// (get) Token: 0x06003DE4 RID: 15844 RVA: 0x0014E4C0 File Offset: 0x0014C6C0
		// (set) Token: 0x06003DE5 RID: 15845 RVA: 0x0014E4E8 File Offset: 0x0014C6E8
		public unsafe Color modalWindowTitleColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_modalWindowTitleColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_modalWindowTitleColor)) = value;
			}
		}

		// Token: 0x17000BCA RID: 3018
		// (get) Token: 0x06003DE6 RID: 15846 RVA: 0x0014E50C File Offset: 0x0014C70C
		// (set) Token: 0x06003DE7 RID: 15847 RVA: 0x0014E534 File Offset: 0x0014C734
		public unsafe Color modalWindowDescriptionColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_modalWindowDescriptionColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_modalWindowDescriptionColor)) = value;
			}
		}

		// Token: 0x17000BCB RID: 3019
		// (get) Token: 0x06003DE8 RID: 15848 RVA: 0x0014E558 File Offset: 0x0014C758
		// (set) Token: 0x06003DE9 RID: 15849 RVA: 0x0014E580 File Offset: 0x0014C780
		public unsafe Color modalWindowIconColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_modalWindowIconColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_modalWindowIconColor)) = value;
			}
		}

		// Token: 0x17000BCC RID: 3020
		// (get) Token: 0x06003DEA RID: 15850 RVA: 0x0014E5A4 File Offset: 0x0014C7A4
		// (set) Token: 0x06003DEB RID: 15851 RVA: 0x0014E5CC File Offset: 0x0014C7CC
		public unsafe Color modalWindowBackgroundColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_modalWindowBackgroundColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_modalWindowBackgroundColor)) = value;
			}
		}

		// Token: 0x17000BCD RID: 3021
		// (get) Token: 0x06003DEC RID: 15852 RVA: 0x0014E5F0 File Offset: 0x0014C7F0
		// (set) Token: 0x06003DED RID: 15853 RVA: 0x0014E618 File Offset: 0x0014C818
		public unsafe Color modalWindowContentPanelColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_modalWindowContentPanelColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_modalWindowContentPanelColor)) = value;
			}
		}

		// Token: 0x17000BCE RID: 3022
		// (get) Token: 0x06003DEE RID: 15854 RVA: 0x0014E63C File Offset: 0x0014C83C
		// (set) Token: 0x06003DEF RID: 15855 RVA: 0x0014E670 File Offset: 0x0014C870
		public unsafe TMP_FontAsset notificationTitleFont
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_notificationTitleFont);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_FontAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_notificationTitleFont), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BCF RID: 3023
		// (get) Token: 0x06003DF0 RID: 15856 RVA: 0x0014E698 File Offset: 0x0014C898
		// (set) Token: 0x06003DF1 RID: 15857 RVA: 0x0014E6CC File Offset: 0x0014C8CC
		public unsafe TMP_FontAsset notificationDescriptionFont
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_notificationDescriptionFont);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_FontAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_notificationDescriptionFont), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BD0 RID: 3024
		// (get) Token: 0x06003DF2 RID: 15858 RVA: 0x0014E6F4 File Offset: 0x0014C8F4
		// (set) Token: 0x06003DF3 RID: 15859 RVA: 0x0014E71C File Offset: 0x0014C91C
		public unsafe UIManager.EnumNPublicSealedvaBACU3v3 notificationThemeType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_notificationThemeType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_notificationThemeType)) = value;
			}
		}

		// Token: 0x17000BD1 RID: 3025
		// (get) Token: 0x06003DF4 RID: 15860 RVA: 0x0014E740 File Offset: 0x0014C940
		// (set) Token: 0x06003DF5 RID: 15861 RVA: 0x0014E768 File Offset: 0x0014C968
		public unsafe Color notificationBackgroundColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_notificationBackgroundColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_notificationBackgroundColor)) = value;
			}
		}

		// Token: 0x17000BD2 RID: 3026
		// (get) Token: 0x06003DF6 RID: 15862 RVA: 0x0014E78C File Offset: 0x0014C98C
		// (set) Token: 0x06003DF7 RID: 15863 RVA: 0x0014E7B4 File Offset: 0x0014C9B4
		public unsafe Color notificationTitleColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_notificationTitleColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_notificationTitleColor)) = value;
			}
		}

		// Token: 0x17000BD3 RID: 3027
		// (get) Token: 0x06003DF8 RID: 15864 RVA: 0x0014E7D8 File Offset: 0x0014C9D8
		// (set) Token: 0x06003DF9 RID: 15865 RVA: 0x0014E800 File Offset: 0x0014CA00
		public unsafe Color notificationDescriptionColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_notificationDescriptionColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_notificationDescriptionColor)) = value;
			}
		}

		// Token: 0x17000BD4 RID: 3028
		// (get) Token: 0x06003DFA RID: 15866 RVA: 0x0014E824 File Offset: 0x0014CA24
		// (set) Token: 0x06003DFB RID: 15867 RVA: 0x0014E84C File Offset: 0x0014CA4C
		public unsafe Color notificationIconColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_notificationIconColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_notificationIconColor)) = value;
			}
		}

		// Token: 0x17000BD5 RID: 3029
		// (get) Token: 0x06003DFC RID: 15868 RVA: 0x0014E870 File Offset: 0x0014CA70
		// (set) Token: 0x06003DFD RID: 15869 RVA: 0x0014E8A4 File Offset: 0x0014CAA4
		public unsafe TMP_FontAsset progressBarLabelFont
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_progressBarLabelFont);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_FontAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_progressBarLabelFont), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BD6 RID: 3030
		// (get) Token: 0x06003DFE RID: 15870 RVA: 0x0014E8CC File Offset: 0x0014CACC
		// (set) Token: 0x06003DFF RID: 15871 RVA: 0x0014E8F4 File Offset: 0x0014CAF4
		public unsafe Color progressBarColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_progressBarColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_progressBarColor)) = value;
			}
		}

		// Token: 0x17000BD7 RID: 3031
		// (get) Token: 0x06003E00 RID: 15872 RVA: 0x0014E918 File Offset: 0x0014CB18
		// (set) Token: 0x06003E01 RID: 15873 RVA: 0x0014E940 File Offset: 0x0014CB40
		public unsafe Color progressBarBackgroundColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_progressBarBackgroundColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_progressBarBackgroundColor)) = value;
			}
		}

		// Token: 0x17000BD8 RID: 3032
		// (get) Token: 0x06003E02 RID: 15874 RVA: 0x0014E964 File Offset: 0x0014CB64
		// (set) Token: 0x06003E03 RID: 15875 RVA: 0x0014E98C File Offset: 0x0014CB8C
		public unsafe Color progressBarLoopBackgroundColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_progressBarLoopBackgroundColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_progressBarLoopBackgroundColor)) = value;
			}
		}

		// Token: 0x17000BD9 RID: 3033
		// (get) Token: 0x06003E04 RID: 15876 RVA: 0x0014E9B0 File Offset: 0x0014CBB0
		// (set) Token: 0x06003E05 RID: 15877 RVA: 0x0014E9D8 File Offset: 0x0014CBD8
		public unsafe Color progressBarLabelColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_progressBarLabelColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_progressBarLabelColor)) = value;
			}
		}

		// Token: 0x17000BDA RID: 3034
		// (get) Token: 0x06003E06 RID: 15878 RVA: 0x0014E9FC File Offset: 0x0014CBFC
		// (set) Token: 0x06003E07 RID: 15879 RVA: 0x0014EA24 File Offset: 0x0014CC24
		public unsafe Color scrollbarColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_scrollbarColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_scrollbarColor)) = value;
			}
		}

		// Token: 0x17000BDB RID: 3035
		// (get) Token: 0x06003E08 RID: 15880 RVA: 0x0014EA48 File Offset: 0x0014CC48
		// (set) Token: 0x06003E09 RID: 15881 RVA: 0x0014EA70 File Offset: 0x0014CC70
		public unsafe Color scrollbarBackgroundColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_scrollbarBackgroundColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_scrollbarBackgroundColor)) = value;
			}
		}

		// Token: 0x17000BDC RID: 3036
		// (get) Token: 0x06003E0A RID: 15882 RVA: 0x0014EA94 File Offset: 0x0014CC94
		// (set) Token: 0x06003E0B RID: 15883 RVA: 0x0014EAC8 File Offset: 0x0014CCC8
		public unsafe TMP_FontAsset sliderLabelFont
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_sliderLabelFont);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_FontAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_sliderLabelFont), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BDD RID: 3037
		// (get) Token: 0x06003E0C RID: 15884 RVA: 0x0014EAF0 File Offset: 0x0014CCF0
		// (set) Token: 0x06003E0D RID: 15885 RVA: 0x0014EB18 File Offset: 0x0014CD18
		public unsafe UIManager.EnumNPublicSealedvaBACU3v4 sliderThemeType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_sliderThemeType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_sliderThemeType)) = value;
			}
		}

		// Token: 0x17000BDE RID: 3038
		// (get) Token: 0x06003E0E RID: 15886 RVA: 0x0014EB3C File Offset: 0x0014CD3C
		// (set) Token: 0x06003E0F RID: 15887 RVA: 0x0014EB64 File Offset: 0x0014CD64
		public unsafe Color sliderColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_sliderColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_sliderColor)) = value;
			}
		}

		// Token: 0x17000BDF RID: 3039
		// (get) Token: 0x06003E10 RID: 15888 RVA: 0x0014EB88 File Offset: 0x0014CD88
		// (set) Token: 0x06003E11 RID: 15889 RVA: 0x0014EBB0 File Offset: 0x0014CDB0
		public unsafe Color sliderBackgroundColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_sliderBackgroundColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_sliderBackgroundColor)) = value;
			}
		}

		// Token: 0x17000BE0 RID: 3040
		// (get) Token: 0x06003E12 RID: 15890 RVA: 0x0014EBD4 File Offset: 0x0014CDD4
		// (set) Token: 0x06003E13 RID: 15891 RVA: 0x0014EBFC File Offset: 0x0014CDFC
		public unsafe Color sliderLabelColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_sliderLabelColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_sliderLabelColor)) = value;
			}
		}

		// Token: 0x17000BE1 RID: 3041
		// (get) Token: 0x06003E14 RID: 15892 RVA: 0x0014EC20 File Offset: 0x0014CE20
		// (set) Token: 0x06003E15 RID: 15893 RVA: 0x0014EC48 File Offset: 0x0014CE48
		public unsafe Color sliderPopupLabelColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_sliderPopupLabelColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_sliderPopupLabelColor)) = value;
			}
		}

		// Token: 0x17000BE2 RID: 3042
		// (get) Token: 0x06003E16 RID: 15894 RVA: 0x0014EC6C File Offset: 0x0014CE6C
		// (set) Token: 0x06003E17 RID: 15895 RVA: 0x0014EC94 File Offset: 0x0014CE94
		public unsafe Color sliderHandleColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_sliderHandleColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_sliderHandleColor)) = value;
			}
		}

		// Token: 0x17000BE3 RID: 3043
		// (get) Token: 0x06003E18 RID: 15896 RVA: 0x0014ECB8 File Offset: 0x0014CEB8
		// (set) Token: 0x06003E19 RID: 15897 RVA: 0x0014ECE0 File Offset: 0x0014CEE0
		public unsafe Color switchBorderColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_switchBorderColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_switchBorderColor)) = value;
			}
		}

		// Token: 0x17000BE4 RID: 3044
		// (get) Token: 0x06003E1A RID: 15898 RVA: 0x0014ED04 File Offset: 0x0014CF04
		// (set) Token: 0x06003E1B RID: 15899 RVA: 0x0014ED2C File Offset: 0x0014CF2C
		public unsafe Color switchBackgroundColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_switchBackgroundColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_switchBackgroundColor)) = value;
			}
		}

		// Token: 0x17000BE5 RID: 3045
		// (get) Token: 0x06003E1C RID: 15900 RVA: 0x0014ED50 File Offset: 0x0014CF50
		// (set) Token: 0x06003E1D RID: 15901 RVA: 0x0014ED78 File Offset: 0x0014CF78
		public unsafe Color switchHandleOnColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_switchHandleOnColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_switchHandleOnColor)) = value;
			}
		}

		// Token: 0x17000BE6 RID: 3046
		// (get) Token: 0x06003E1E RID: 15902 RVA: 0x0014ED9C File Offset: 0x0014CF9C
		// (set) Token: 0x06003E1F RID: 15903 RVA: 0x0014EDC4 File Offset: 0x0014CFC4
		public unsafe Color switchHandleOffColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_switchHandleOffColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_switchHandleOffColor)) = value;
			}
		}

		// Token: 0x17000BE7 RID: 3047
		// (get) Token: 0x06003E20 RID: 15904 RVA: 0x0014EDE8 File Offset: 0x0014CFE8
		// (set) Token: 0x06003E21 RID: 15905 RVA: 0x0014EE1C File Offset: 0x0014D01C
		public unsafe TMP_FontAsset toggleFont
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_toggleFont);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_FontAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_toggleFont), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BE8 RID: 3048
		// (get) Token: 0x06003E22 RID: 15906 RVA: 0x0014EE44 File Offset: 0x0014D044
		// (set) Token: 0x06003E23 RID: 15907 RVA: 0x0014EE6C File Offset: 0x0014D06C
		public unsafe UIManager.EnumNPublicSealedvaBACU3v5 toggleThemeType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_toggleThemeType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_toggleThemeType)) = value;
			}
		}

		// Token: 0x17000BE9 RID: 3049
		// (get) Token: 0x06003E24 RID: 15908 RVA: 0x0014EE90 File Offset: 0x0014D090
		// (set) Token: 0x06003E25 RID: 15909 RVA: 0x0014EEB8 File Offset: 0x0014D0B8
		public unsafe Color toggleTextColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_toggleTextColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_toggleTextColor)) = value;
			}
		}

		// Token: 0x17000BEA RID: 3050
		// (get) Token: 0x06003E26 RID: 15910 RVA: 0x0014EEDC File Offset: 0x0014D0DC
		// (set) Token: 0x06003E27 RID: 15911 RVA: 0x0014EF04 File Offset: 0x0014D104
		public unsafe Color toggleBorderColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_toggleBorderColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_toggleBorderColor)) = value;
			}
		}

		// Token: 0x17000BEB RID: 3051
		// (get) Token: 0x06003E28 RID: 15912 RVA: 0x0014EF28 File Offset: 0x0014D128
		// (set) Token: 0x06003E29 RID: 15913 RVA: 0x0014EF50 File Offset: 0x0014D150
		public unsafe Color toggleBackgroundColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_toggleBackgroundColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_toggleBackgroundColor)) = value;
			}
		}

		// Token: 0x17000BEC RID: 3052
		// (get) Token: 0x06003E2A RID: 15914 RVA: 0x0014EF74 File Offset: 0x0014D174
		// (set) Token: 0x06003E2B RID: 15915 RVA: 0x0014EF9C File Offset: 0x0014D19C
		public unsafe Color toggleCheckColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_toggleCheckColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_toggleCheckColor)) = value;
			}
		}

		// Token: 0x17000BED RID: 3053
		// (get) Token: 0x06003E2C RID: 15916 RVA: 0x0014EFC0 File Offset: 0x0014D1C0
		// (set) Token: 0x06003E2D RID: 15917 RVA: 0x0014EFF4 File Offset: 0x0014D1F4
		public unsafe TMP_FontAsset tooltipFont
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_tooltipFont);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_FontAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_tooltipFont), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BEE RID: 3054
		// (get) Token: 0x06003E2E RID: 15918 RVA: 0x0014F01C File Offset: 0x0014D21C
		// (set) Token: 0x06003E2F RID: 15919 RVA: 0x0014F044 File Offset: 0x0014D244
		public unsafe Color tooltipTextColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_tooltipTextColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_tooltipTextColor)) = value;
			}
		}

		// Token: 0x17000BEF RID: 3055
		// (get) Token: 0x06003E30 RID: 15920 RVA: 0x0014F068 File Offset: 0x0014D268
		// (set) Token: 0x06003E31 RID: 15921 RVA: 0x0014F090 File Offset: 0x0014D290
		public unsafe Color tooltipBackgroundColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_tooltipBackgroundColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIManager.NativeFieldInfoPtr_tooltipBackgroundColor)) = value;
			}
		}

		// Token: 0x04003292 RID: 12946
		private static readonly IntPtr NativeFieldInfoPtr_enableDynamicUpdate;

		// Token: 0x04003293 RID: 12947
		private static readonly IntPtr NativeFieldInfoPtr_enableExtendedColorPicker;

		// Token: 0x04003294 RID: 12948
		private static readonly IntPtr NativeFieldInfoPtr_editorHints;

		// Token: 0x04003295 RID: 12949
		private static readonly IntPtr NativeFieldInfoPtr_animatedIconColor;

		// Token: 0x04003296 RID: 12950
		private static readonly IntPtr NativeFieldInfoPtr_buttonThemeType;

		// Token: 0x04003297 RID: 12951
		private static readonly IntPtr NativeFieldInfoPtr_buttonFont;

		// Token: 0x04003298 RID: 12952
		private static readonly IntPtr NativeFieldInfoPtr_buttonFontSize;

		// Token: 0x04003299 RID: 12953
		private static readonly IntPtr NativeFieldInfoPtr_buttonBorderColor;

		// Token: 0x0400329A RID: 12954
		private static readonly IntPtr NativeFieldInfoPtr_buttonFilledColor;

		// Token: 0x0400329B RID: 12955
		private static readonly IntPtr NativeFieldInfoPtr_buttonTextBasicColor;

		// Token: 0x0400329C RID: 12956
		private static readonly IntPtr NativeFieldInfoPtr_buttonTextColor;

		// Token: 0x0400329D RID: 12957
		private static readonly IntPtr NativeFieldInfoPtr_buttonTextHighlightedColor;

		// Token: 0x0400329E RID: 12958
		private static readonly IntPtr NativeFieldInfoPtr_buttonIconBasicColor;

		// Token: 0x0400329F RID: 12959
		private static readonly IntPtr NativeFieldInfoPtr_buttonIconColor;

		// Token: 0x040032A0 RID: 12960
		private static readonly IntPtr NativeFieldInfoPtr_buttonIconHighlightedColor;

		// Token: 0x040032A1 RID: 12961
		private static readonly IntPtr NativeFieldInfoPtr_dropdownItemFont;

		// Token: 0x040032A2 RID: 12962
		private static readonly IntPtr NativeFieldInfoPtr_dropdownThemeType;

		// Token: 0x040032A3 RID: 12963
		private static readonly IntPtr NativeFieldInfoPtr_dropdownAnimationType;

		// Token: 0x040032A4 RID: 12964
		private static readonly IntPtr NativeFieldInfoPtr_dropdownFont;

		// Token: 0x040032A5 RID: 12965
		private static readonly IntPtr NativeFieldInfoPtr_dropdownColor;

		// Token: 0x040032A6 RID: 12966
		private static readonly IntPtr NativeFieldInfoPtr_dropdownTextColor;

		// Token: 0x040032A7 RID: 12967
		private static readonly IntPtr NativeFieldInfoPtr_dropdownIconColor;

		// Token: 0x040032A8 RID: 12968
		private static readonly IntPtr NativeFieldInfoPtr_dropdownItemColor;

		// Token: 0x040032A9 RID: 12969
		private static readonly IntPtr NativeFieldInfoPtr_dropdownItemTextColor;

		// Token: 0x040032AA RID: 12970
		private static readonly IntPtr NativeFieldInfoPtr_dropdownItemIconColor;

		// Token: 0x040032AB RID: 12971
		private static readonly IntPtr NativeFieldInfoPtr_selectorFont;

		// Token: 0x040032AC RID: 12972
		private static readonly IntPtr NativeFieldInfoPtr_selectorColor;

		// Token: 0x040032AD RID: 12973
		private static readonly IntPtr NativeFieldInfoPtr_selectorHighlightedColor;

		// Token: 0x040032AE RID: 12974
		private static readonly IntPtr NativeFieldInfoPtr_hSelectorInvertAnimation;

		// Token: 0x040032AF RID: 12975
		private static readonly IntPtr NativeFieldInfoPtr_hSelectorLoopSelection;

		// Token: 0x040032B0 RID: 12976
		private static readonly IntPtr NativeFieldInfoPtr_inputFieldFont;

		// Token: 0x040032B1 RID: 12977
		private static readonly IntPtr NativeFieldInfoPtr_inputFieldColor;

		// Token: 0x040032B2 RID: 12978
		private static readonly IntPtr NativeFieldInfoPtr_modalWindowTitleFont;

		// Token: 0x040032B3 RID: 12979
		private static readonly IntPtr NativeFieldInfoPtr_modalWindowContentFont;

		// Token: 0x040032B4 RID: 12980
		private static readonly IntPtr NativeFieldInfoPtr_modalThemeType;

		// Token: 0x040032B5 RID: 12981
		private static readonly IntPtr NativeFieldInfoPtr_modalWindowTitleColor;

		// Token: 0x040032B6 RID: 12982
		private static readonly IntPtr NativeFieldInfoPtr_modalWindowDescriptionColor;

		// Token: 0x040032B7 RID: 12983
		private static readonly IntPtr NativeFieldInfoPtr_modalWindowIconColor;

		// Token: 0x040032B8 RID: 12984
		private static readonly IntPtr NativeFieldInfoPtr_modalWindowBackgroundColor;

		// Token: 0x040032B9 RID: 12985
		private static readonly IntPtr NativeFieldInfoPtr_modalWindowContentPanelColor;

		// Token: 0x040032BA RID: 12986
		private static readonly IntPtr NativeFieldInfoPtr_notificationTitleFont;

		// Token: 0x040032BB RID: 12987
		private static readonly IntPtr NativeFieldInfoPtr_notificationDescriptionFont;

		// Token: 0x040032BC RID: 12988
		private static readonly IntPtr NativeFieldInfoPtr_notificationThemeType;

		// Token: 0x040032BD RID: 12989
		private static readonly IntPtr NativeFieldInfoPtr_notificationBackgroundColor;

		// Token: 0x040032BE RID: 12990
		private static readonly IntPtr NativeFieldInfoPtr_notificationTitleColor;

		// Token: 0x040032BF RID: 12991
		private static readonly IntPtr NativeFieldInfoPtr_notificationDescriptionColor;

		// Token: 0x040032C0 RID: 12992
		private static readonly IntPtr NativeFieldInfoPtr_notificationIconColor;

		// Token: 0x040032C1 RID: 12993
		private static readonly IntPtr NativeFieldInfoPtr_progressBarLabelFont;

		// Token: 0x040032C2 RID: 12994
		private static readonly IntPtr NativeFieldInfoPtr_progressBarColor;

		// Token: 0x040032C3 RID: 12995
		private static readonly IntPtr NativeFieldInfoPtr_progressBarBackgroundColor;

		// Token: 0x040032C4 RID: 12996
		private static readonly IntPtr NativeFieldInfoPtr_progressBarLoopBackgroundColor;

		// Token: 0x040032C5 RID: 12997
		private static readonly IntPtr NativeFieldInfoPtr_progressBarLabelColor;

		// Token: 0x040032C6 RID: 12998
		private static readonly IntPtr NativeFieldInfoPtr_scrollbarColor;

		// Token: 0x040032C7 RID: 12999
		private static readonly IntPtr NativeFieldInfoPtr_scrollbarBackgroundColor;

		// Token: 0x040032C8 RID: 13000
		private static readonly IntPtr NativeFieldInfoPtr_sliderLabelFont;

		// Token: 0x040032C9 RID: 13001
		private static readonly IntPtr NativeFieldInfoPtr_sliderThemeType;

		// Token: 0x040032CA RID: 13002
		private static readonly IntPtr NativeFieldInfoPtr_sliderColor;

		// Token: 0x040032CB RID: 13003
		private static readonly IntPtr NativeFieldInfoPtr_sliderBackgroundColor;

		// Token: 0x040032CC RID: 13004
		private static readonly IntPtr NativeFieldInfoPtr_sliderLabelColor;

		// Token: 0x040032CD RID: 13005
		private static readonly IntPtr NativeFieldInfoPtr_sliderPopupLabelColor;

		// Token: 0x040032CE RID: 13006
		private static readonly IntPtr NativeFieldInfoPtr_sliderHandleColor;

		// Token: 0x040032CF RID: 13007
		private static readonly IntPtr NativeFieldInfoPtr_switchBorderColor;

		// Token: 0x040032D0 RID: 13008
		private static readonly IntPtr NativeFieldInfoPtr_switchBackgroundColor;

		// Token: 0x040032D1 RID: 13009
		private static readonly IntPtr NativeFieldInfoPtr_switchHandleOnColor;

		// Token: 0x040032D2 RID: 13010
		private static readonly IntPtr NativeFieldInfoPtr_switchHandleOffColor;

		// Token: 0x040032D3 RID: 13011
		private static readonly IntPtr NativeFieldInfoPtr_toggleFont;

		// Token: 0x040032D4 RID: 13012
		private static readonly IntPtr NativeFieldInfoPtr_toggleThemeType;

		// Token: 0x040032D5 RID: 13013
		private static readonly IntPtr NativeFieldInfoPtr_toggleTextColor;

		// Token: 0x040032D6 RID: 13014
		private static readonly IntPtr NativeFieldInfoPtr_toggleBorderColor;

		// Token: 0x040032D7 RID: 13015
		private static readonly IntPtr NativeFieldInfoPtr_toggleBackgroundColor;

		// Token: 0x040032D8 RID: 13016
		private static readonly IntPtr NativeFieldInfoPtr_toggleCheckColor;

		// Token: 0x040032D9 RID: 13017
		private static readonly IntPtr NativeFieldInfoPtr_tooltipFont;

		// Token: 0x040032DA RID: 13018
		private static readonly IntPtr NativeFieldInfoPtr_tooltipTextColor;

		// Token: 0x040032DB RID: 13019
		private static readonly IntPtr NativeFieldInfoPtr_tooltipBackgroundColor;

		// Token: 0x040032DC RID: 13020
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200013E RID: 318
		[ObfuscatedName("Michsky.UI.ModernUIPack.UIManager/AONLGDBLEIC")]
		public enum EnumNPublicSealedvaBACU3v0
		{
			// Token: 0x040032DE RID: 13022
			EnumValue0,
			// Token: 0x040032DF RID: 13023
			EnumValue1
		}

		// Token: 0x0200013F RID: 319
		[ObfuscatedName("Michsky.UI.ModernUIPack.UIManager/HDHENDFIMBC")]
		public enum EnumNPublicSealedvaBACU3v1
		{
			// Token: 0x040032E1 RID: 13025
			EnumValue0,
			// Token: 0x040032E2 RID: 13026
			EnumValue1
		}

		// Token: 0x02000140 RID: 320
		[ObfuscatedName("Michsky.UI.ModernUIPack.UIManager/FIBFIJEOIPI")]
		public enum EnumNPublicSealedvaFASLST4vUnique
		{
			// Token: 0x040032E4 RID: 13028
			EnumValue0,
			// Token: 0x040032E5 RID: 13029
			EnumValue1,
			// Token: 0x040032E6 RID: 13030
			EnumValue2
		}

		// Token: 0x02000141 RID: 321
		[ObfuscatedName("Michsky.UI.ModernUIPack.UIManager/OEGKOCCFOHB")]
		public enum EnumNPublicSealedvaBACU3v2
		{
			// Token: 0x040032E8 RID: 13032
			EnumValue0,
			// Token: 0x040032E9 RID: 13033
			EnumValue1
		}

		// Token: 0x02000142 RID: 322
		[ObfuscatedName("Michsky.UI.ModernUIPack.UIManager/FMBCEANHFFB")]
		public enum EnumNPublicSealedvaBACU3v3
		{
			// Token: 0x040032EB RID: 13035
			EnumValue0,
			// Token: 0x040032EC RID: 13036
			EnumValue1
		}

		// Token: 0x02000143 RID: 323
		[ObfuscatedName("Michsky.UI.ModernUIPack.UIManager/ECDANJBGOJP")]
		public enum EnumNPublicSealedvaBACU3v4
		{
			// Token: 0x040032EE RID: 13038
			EnumValue0,
			// Token: 0x040032EF RID: 13039
			EnumValue1
		}

		// Token: 0x02000144 RID: 324
		[ObfuscatedName("Michsky.UI.ModernUIPack.UIManager/AFKBMINAGIE")]
		public enum EnumNPublicSealedvaBACU3v5
		{
			// Token: 0x040032F1 RID: 13041
			EnumValue0,
			// Token: 0x040032F2 RID: 13042
			EnumValue1
		}
	}
}
