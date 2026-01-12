using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200009A RID: 154
	public class UIFakeStoreDropdown : Object
	{
		// Token: 0x060005CA RID: 1482 RVA: 0x0001BEA4 File Offset: 0x0001A0A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1067490, XrefRangeEnd = 1067518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoPopup(int windowID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref windowID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIFakeStoreDropdown.NativeMethodInfoPtr_DoPopup_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x0001BEF8 File Offset: 0x0001A0F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1067521, RefRangeEnd = 1067522, XrefRangeStart = 1067518, XrefRangeEnd = 1067521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnOptionSelected(int optionIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref optionIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIFakeStoreDropdown.NativeMethodInfoPtr_OnOptionSelected_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x0001BF4C File Offset: 0x0001A14C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1067522, XrefRangeEnd = 1067530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetOptions(List<string> options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(options);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIFakeStoreDropdown.NativeMethodInfoPtr_SetOptions_Internal_Void_List_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x0001BFA8 File Offset: 0x0001A1A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetSelectionAction(Action<int, string> onDropdown)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(onDropdown);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIFakeStoreDropdown.NativeMethodInfoPtr_SetSelectionAction_Internal_Void_Action_2_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x0001C004 File Offset: 0x0001A204
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UIFakeStoreDropdown()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UIFakeStoreDropdown>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIFakeStoreDropdown.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x0001C050 File Offset: 0x0001A250
		// Note: this type is marked as 'beforefieldinit'.
		static UIFakeStoreDropdown()
		{
			Il2CppClassPointerStore<UIFakeStoreDropdown>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "UIFakeStoreDropdown");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UIFakeStoreDropdown>.NativeClassPtr);
			UIFakeStoreDropdown.NativeFieldInfoPtr_m_Options = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIFakeStoreDropdown>.NativeClassPtr, "m_Options");
			UIFakeStoreDropdown.NativeFieldInfoPtr_m_OnDropdown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIFakeStoreDropdown>.NativeClassPtr, "m_OnDropdown");
			UIFakeStoreDropdown.NativeFieldInfoPtr_scrollPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIFakeStoreDropdown>.NativeClassPtr, "scrollPosition");
			UIFakeStoreDropdown.NativeMethodInfoPtr_DoPopup_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIFakeStoreDropdown>.NativeClassPtr, 100663844);
			UIFakeStoreDropdown.NativeMethodInfoPtr_OnOptionSelected_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIFakeStoreDropdown>.NativeClassPtr, 100663845);
			UIFakeStoreDropdown.NativeMethodInfoPtr_SetOptions_Internal_Void_List_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIFakeStoreDropdown>.NativeClassPtr, 100663846);
			UIFakeStoreDropdown.NativeMethodInfoPtr_SetSelectionAction_Internal_Void_Action_2_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIFakeStoreDropdown>.NativeClassPtr, 100663847);
			UIFakeStoreDropdown.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIFakeStoreDropdown>.NativeClassPtr, 100663848);
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x00002510 File Offset: 0x00000710
		public UIFakeStoreDropdown(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060005D1 RID: 1489 RVA: 0x0001C120 File Offset: 0x0001A320
		// (set) Token: 0x060005D2 RID: 1490 RVA: 0x0001C154 File Offset: 0x0001A354
		public unsafe List<string> m_Options
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStoreDropdown.NativeFieldInfoPtr_m_Options);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStoreDropdown.NativeFieldInfoPtr_m_Options), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060005D3 RID: 1491 RVA: 0x0001C17C File Offset: 0x0001A37C
		// (set) Token: 0x060005D4 RID: 1492 RVA: 0x0001C1B0 File Offset: 0x0001A3B0
		public unsafe Action<int, string> m_OnDropdown
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStoreDropdown.NativeFieldInfoPtr_m_OnDropdown);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int, string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStoreDropdown.NativeFieldInfoPtr_m_OnDropdown), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060005D5 RID: 1493 RVA: 0x0001C1D8 File Offset: 0x0001A3D8
		// (set) Token: 0x060005D6 RID: 1494 RVA: 0x0001C200 File Offset: 0x0001A400
		public unsafe Vector2 scrollPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStoreDropdown.NativeFieldInfoPtr_scrollPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIFakeStoreDropdown.NativeFieldInfoPtr_scrollPosition)) = value;
			}
		}

		// Token: 0x04000381 RID: 897
		private static readonly IntPtr NativeFieldInfoPtr_m_Options;

		// Token: 0x04000382 RID: 898
		private static readonly IntPtr NativeFieldInfoPtr_m_OnDropdown;

		// Token: 0x04000383 RID: 899
		private static readonly IntPtr NativeFieldInfoPtr_scrollPosition;

		// Token: 0x04000384 RID: 900
		private static readonly IntPtr NativeMethodInfoPtr_DoPopup_Public_Void_Int32_0;

		// Token: 0x04000385 RID: 901
		private static readonly IntPtr NativeMethodInfoPtr_OnOptionSelected_Private_Void_Int32_0;

		// Token: 0x04000386 RID: 902
		private static readonly IntPtr NativeMethodInfoPtr_SetOptions_Internal_Void_List_1_String_0;

		// Token: 0x04000387 RID: 903
		private static readonly IntPtr NativeMethodInfoPtr_SetSelectionAction_Internal_Void_Action_2_Int32_String_0;

		// Token: 0x04000388 RID: 904
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
