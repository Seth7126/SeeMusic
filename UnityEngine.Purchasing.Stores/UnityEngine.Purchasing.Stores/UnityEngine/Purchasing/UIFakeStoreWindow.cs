using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200009B RID: 155
	public class UIFakeStoreWindow : MonoBehaviour
	{
		// Token: 0x060005D7 RID: 1495 RVA: 0x0001C224 File Offset: 0x0001A424
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1067530, XrefRangeEnd = 1067549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnGUI()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIFakeStoreWindow.NativeMethodInfoPtr_OnGUI_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x0001C268 File Offset: 0x0001A468
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1067549, XrefRangeEnd = 1067554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Rect CreateCenteredWindowRect()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIFakeStoreWindow.NativeMethodInfoPtr_CreateCenteredWindowRect_Private_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x0001C2B8 File Offset: 0x0001A4B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1067554, XrefRangeEnd = 1067581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoMainGUI(int windowID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref windowID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIFakeStoreWindow.NativeMethodInfoPtr_DoMainGUI_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x0001C30C File Offset: 0x0001A50C
		[CallerCount(0)]
		public unsafe void DoDropDown()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIFakeStoreWindow.NativeMethodInfoPtr_DoDropDown_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x0001C350 File Offset: 0x0001A550
		[CallerCount(0)]
		public unsafe void OnOkClicked()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIFakeStoreWindow.NativeMethodInfoPtr_OnOkClicked_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x0001C394 File Offset: 0x0001A594
		[CallerCount(0)]
		public unsafe void OnCancelClicked()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIFakeStoreWindow.NativeMethodInfoPtr_OnCancelClicked_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x0001C3D8 File Offset: 0x0001A5D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1067581, XrefRangeEnd = 1067584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConfigureMainDialogText(string queryText, string okText, string cancelText)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(queryText);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(okText);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(cancelText);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIFakeStoreWindow.NativeMethodInfoPtr_ConfigureMainDialogText_Internal_Void_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x0001C464 File Offset: 0x0001A664
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1067584, XrefRangeEnd = 1067603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConfigureDropdownOptions(List<string> options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(options);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIFakeStoreWindow.NativeMethodInfoPtr_ConfigureDropdownOptions_Internal_Void_List_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x0001C4C0 File Offset: 0x0001A6C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1067603, XrefRangeEnd = 1067604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDropdown(int index, string selectionText)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(selectionText);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIFakeStoreWindow.NativeMethodInfoPtr_OnDropdown_Private_Void_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x0001C52C File Offset: 0x0001A72C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1067604, XrefRangeEnd = 1067607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AssignCallbacks(Action onOk, Action onCancel, Action<int> onDropdown)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(onOk);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onCancel);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onDropdown);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIFakeStoreWindow.NativeMethodInfoPtr_AssignCallbacks_Internal_Void_Action_Action_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x0001C5B8 File Offset: 0x0001A7B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1067607, XrefRangeEnd = 1067614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UIFakeStoreWindow()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UIFakeStoreWindow>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIFakeStoreWindow.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x0001C604 File Offset: 0x0001A804
		// Note: this type is marked as 'beforefieldinit'.
		static UIFakeStoreWindow()
		{
			Il2CppClassPointerStore<UIFakeStoreWindow>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "UIFakeStoreWindow");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UIFakeStoreWindow>.NativeClassPtr);
			UIFakeStoreWindow.NativeFieldInfoPtr_m_QueryText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIFakeStoreWindow>.NativeClassPtr, "m_QueryText");
			UIFakeStoreWindow.NativeFieldInfoPtr_m_OkText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIFakeStoreWindow>.NativeClassPtr, "m_OkText");
			UIFakeStoreWindow.NativeFieldInfoPtr_m_CancelText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIFakeStoreWindow>.NativeClassPtr, "m_CancelText");
			UIFakeStoreWindow.NativeFieldInfoPtr_m_LastSelectedOptionText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIFakeStoreWindow>.NativeClassPtr, "m_LastSelectedOptionText");
			UIFakeStoreWindow.NativeFieldInfoPtr_m_OnOk = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIFakeStoreWindow>.NativeClassPtr, "m_OnOk");
			UIFakeStoreWindow.NativeFieldInfoPtr_m_OnCancel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIFakeStoreWindow>.NativeClassPtr, "m_OnCancel");
			UIFakeStoreWindow.NativeFieldInfoPtr_m_OnDropdown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIFakeStoreWindow>.NativeClassPtr, "m_OnDropdown");
			UIFakeStoreWindow.NativeFieldInfoPtr_m_CancelEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIFakeStoreWindow>.NativeClassPtr, "m_CancelEnabled");
			UIFakeStoreWindow.NativeFieldInfoPtr_m_DropdownEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIFakeStoreWindow>.NativeClassPtr, "m_DropdownEnabled");
			UIFakeStoreWindow.NativeFieldInfoPtr_m_DoDropdown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIFakeStoreWindow>.NativeClassPtr, "m_DoDropdown");
			UIFakeStoreWindow.NativeFieldInfoPtr_m_Dropdown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIFakeStoreWindow>.NativeClassPtr, "m_Dropdown");
			UIFakeStoreWindow.NativeFieldInfoPtr_scrollPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIFakeStoreWindow>.NativeClassPtr, "scrollPosition");
			UIFakeStoreWindow.NativeFieldInfoPtr_k_MenuScreenRatio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIFakeStoreWindow>.NativeClassPtr, "k_MenuScreenRatio");
			UIFakeStoreWindow.NativeMethodInfoPtr_OnGUI_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIFakeStoreWindow>.NativeClassPtr, 100663849);
			UIFakeStoreWindow.NativeMethodInfoPtr_CreateCenteredWindowRect_Private_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIFakeStoreWindow>.NativeClassPtr, 100663850);
			UIFakeStoreWindow.NativeMethodInfoPtr_DoMainGUI_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIFakeStoreWindow>.NativeClassPtr, 100663851);
			UIFakeStoreWindow.NativeMethodInfoPtr_DoDropDown_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIFakeStoreWindow>.NativeClassPtr, 100663852);
			UIFakeStoreWindow.NativeMethodInfoPtr_OnOkClicked_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIFakeStoreWindow>.NativeClassPtr, 100663853);
			UIFakeStoreWindow.NativeMethodInfoPtr_OnCancelClicked_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIFakeStoreWindow>.NativeClassPtr, 100663854);
			UIFakeStoreWindow.NativeMethodInfoPtr_ConfigureMainDialogText_Internal_Void_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIFakeStoreWindow>.NativeClassPtr, 100663855);
			UIFakeStoreWindow.NativeMethodInfoPtr_ConfigureDropdownOptions_Internal_Void_List_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIFakeStoreWindow>.NativeClassPtr, 100663856);
			UIFakeStoreWindow.NativeMethodInfoPtr_OnDropdown_Private_Void_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIFakeStoreWindow>.NativeClassPtr, 100663857);
			UIFakeStoreWindow.NativeMethodInfoPtr_AssignCallbacks_Internal_Void_Action_Action_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIFakeStoreWindow>.NativeClassPtr, 100663858);
			UIFakeStoreWindow.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIFakeStoreWindow>.NativeClassPtr, 100663859);
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x0001B078 File Offset: 0x00019278
		public UIFakeStoreWindow(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060005E4 RID: 1508 RVA: 0x0001C814 File Offset: 0x0001AA14
		// (set) Token: 0x060005E5 RID: 1509 RVA: 0x0001C83D File Offset: 0x0001AA3D
		public unsafe string m_QueryText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStoreWindow.NativeFieldInfoPtr_m_QueryText);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStoreWindow.NativeFieldInfoPtr_m_QueryText), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060005E6 RID: 1510 RVA: 0x0001C864 File Offset: 0x0001AA64
		// (set) Token: 0x060005E7 RID: 1511 RVA: 0x0001C88D File Offset: 0x0001AA8D
		public unsafe string m_OkText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStoreWindow.NativeFieldInfoPtr_m_OkText);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStoreWindow.NativeFieldInfoPtr_m_OkText), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060005E8 RID: 1512 RVA: 0x0001C8B4 File Offset: 0x0001AAB4
		// (set) Token: 0x060005E9 RID: 1513 RVA: 0x0001C8DD File Offset: 0x0001AADD
		public unsafe string m_CancelText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStoreWindow.NativeFieldInfoPtr_m_CancelText);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStoreWindow.NativeFieldInfoPtr_m_CancelText), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060005EA RID: 1514 RVA: 0x0001C904 File Offset: 0x0001AB04
		// (set) Token: 0x060005EB RID: 1515 RVA: 0x0001C92D File Offset: 0x0001AB2D
		public unsafe string m_LastSelectedOptionText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStoreWindow.NativeFieldInfoPtr_m_LastSelectedOptionText);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStoreWindow.NativeFieldInfoPtr_m_LastSelectedOptionText), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060005EC RID: 1516 RVA: 0x0001C954 File Offset: 0x0001AB54
		// (set) Token: 0x060005ED RID: 1517 RVA: 0x0001C988 File Offset: 0x0001AB88
		public unsafe Action m_OnOk
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStoreWindow.NativeFieldInfoPtr_m_OnOk);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStoreWindow.NativeFieldInfoPtr_m_OnOk), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060005EE RID: 1518 RVA: 0x0001C9B0 File Offset: 0x0001ABB0
		// (set) Token: 0x060005EF RID: 1519 RVA: 0x0001C9E4 File Offset: 0x0001ABE4
		public unsafe Action m_OnCancel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStoreWindow.NativeFieldInfoPtr_m_OnCancel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStoreWindow.NativeFieldInfoPtr_m_OnCancel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060005F0 RID: 1520 RVA: 0x0001CA0C File Offset: 0x0001AC0C
		// (set) Token: 0x060005F1 RID: 1521 RVA: 0x0001CA40 File Offset: 0x0001AC40
		public unsafe Action<int> m_OnDropdown
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStoreWindow.NativeFieldInfoPtr_m_OnDropdown);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStoreWindow.NativeFieldInfoPtr_m_OnDropdown), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060005F2 RID: 1522 RVA: 0x0001CA68 File Offset: 0x0001AC68
		// (set) Token: 0x060005F3 RID: 1523 RVA: 0x0001CA90 File Offset: 0x0001AC90
		public unsafe bool m_CancelEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStoreWindow.NativeFieldInfoPtr_m_CancelEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStoreWindow.NativeFieldInfoPtr_m_CancelEnabled)) = value;
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060005F4 RID: 1524 RVA: 0x0001CAB4 File Offset: 0x0001ACB4
		// (set) Token: 0x060005F5 RID: 1525 RVA: 0x0001CADC File Offset: 0x0001ACDC
		public unsafe bool m_DropdownEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStoreWindow.NativeFieldInfoPtr_m_DropdownEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStoreWindow.NativeFieldInfoPtr_m_DropdownEnabled)) = value;
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060005F6 RID: 1526 RVA: 0x0001CB00 File Offset: 0x0001AD00
		// (set) Token: 0x060005F7 RID: 1527 RVA: 0x0001CB28 File Offset: 0x0001AD28
		public unsafe bool m_DoDropdown
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStoreWindow.NativeFieldInfoPtr_m_DoDropdown);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStoreWindow.NativeFieldInfoPtr_m_DoDropdown)) = value;
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060005F8 RID: 1528 RVA: 0x0001CB4C File Offset: 0x0001AD4C
		// (set) Token: 0x060005F9 RID: 1529 RVA: 0x0001CB80 File Offset: 0x0001AD80
		public unsafe UIFakeStoreDropdown m_Dropdown
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStoreWindow.NativeFieldInfoPtr_m_Dropdown);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UIFakeStoreDropdown>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStoreWindow.NativeFieldInfoPtr_m_Dropdown), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060005FA RID: 1530 RVA: 0x0001CBA8 File Offset: 0x0001ADA8
		// (set) Token: 0x060005FB RID: 1531 RVA: 0x0001CBD0 File Offset: 0x0001ADD0
		public unsafe Vector2 scrollPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStoreWindow.NativeFieldInfoPtr_scrollPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStoreWindow.NativeFieldInfoPtr_scrollPosition)) = value;
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060005FC RID: 1532 RVA: 0x0001CBF4 File Offset: 0x0001ADF4
		// (set) Token: 0x060005FD RID: 1533 RVA: 0x0001CC12 File Offset: 0x0001AE12
		public unsafe static float k_MenuScreenRatio
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(UIFakeStoreWindow.NativeFieldInfoPtr_k_MenuScreenRatio, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIFakeStoreWindow.NativeFieldInfoPtr_k_MenuScreenRatio, (void*)(&value));
			}
		}

		// Token: 0x04000389 RID: 905
		private static readonly IntPtr NativeFieldInfoPtr_m_QueryText;

		// Token: 0x0400038A RID: 906
		private static readonly IntPtr NativeFieldInfoPtr_m_OkText;

		// Token: 0x0400038B RID: 907
		private static readonly IntPtr NativeFieldInfoPtr_m_CancelText;

		// Token: 0x0400038C RID: 908
		private static readonly IntPtr NativeFieldInfoPtr_m_LastSelectedOptionText;

		// Token: 0x0400038D RID: 909
		private static readonly IntPtr NativeFieldInfoPtr_m_OnOk;

		// Token: 0x0400038E RID: 910
		private static readonly IntPtr NativeFieldInfoPtr_m_OnCancel;

		// Token: 0x0400038F RID: 911
		private static readonly IntPtr NativeFieldInfoPtr_m_OnDropdown;

		// Token: 0x04000390 RID: 912
		private static readonly IntPtr NativeFieldInfoPtr_m_CancelEnabled;

		// Token: 0x04000391 RID: 913
		private static readonly IntPtr NativeFieldInfoPtr_m_DropdownEnabled;

		// Token: 0x04000392 RID: 914
		private static readonly IntPtr NativeFieldInfoPtr_m_DoDropdown;

		// Token: 0x04000393 RID: 915
		private static readonly IntPtr NativeFieldInfoPtr_m_Dropdown;

		// Token: 0x04000394 RID: 916
		private static readonly IntPtr NativeFieldInfoPtr_scrollPosition;

		// Token: 0x04000395 RID: 917
		private static readonly IntPtr NativeFieldInfoPtr_k_MenuScreenRatio;

		// Token: 0x04000396 RID: 918
		private static readonly IntPtr NativeMethodInfoPtr_OnGUI_Private_Void_0;

		// Token: 0x04000397 RID: 919
		private static readonly IntPtr NativeMethodInfoPtr_CreateCenteredWindowRect_Private_Rect_0;

		// Token: 0x04000398 RID: 920
		private static readonly IntPtr NativeMethodInfoPtr_DoMainGUI_Private_Void_Int32_0;

		// Token: 0x04000399 RID: 921
		private static readonly IntPtr NativeMethodInfoPtr_DoDropDown_Private_Void_0;

		// Token: 0x0400039A RID: 922
		private static readonly IntPtr NativeMethodInfoPtr_OnOkClicked_Private_Void_0;

		// Token: 0x0400039B RID: 923
		private static readonly IntPtr NativeMethodInfoPtr_OnCancelClicked_Private_Void_0;

		// Token: 0x0400039C RID: 924
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureMainDialogText_Internal_Void_String_String_String_0;

		// Token: 0x0400039D RID: 925
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureDropdownOptions_Internal_Void_List_1_String_0;

		// Token: 0x0400039E RID: 926
		private static readonly IntPtr NativeMethodInfoPtr_OnDropdown_Private_Void_Int32_String_0;

		// Token: 0x0400039F RID: 927
		private static readonly IntPtr NativeMethodInfoPtr_AssignCallbacks_Internal_Void_Action_Action_Action_1_Int32_0;

		// Token: 0x040003A0 RID: 928
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
