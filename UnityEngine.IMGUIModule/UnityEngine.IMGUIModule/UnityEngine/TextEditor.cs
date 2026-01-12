using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine
{
	// Token: 0x02000077 RID: 119
	public class TextEditor : Object
	{
		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000672 RID: 1650 RVA: 0x0001D0FC File Offset: 0x0001B2FC
		// (set) Token: 0x06000673 RID: 1651 RVA: 0x0001D148 File Offset: 0x0001B348
		public unsafe string text
		{
			[CallerCount(15)]
			[CachedScanResults(RefRangeStart = 1090504, RefRangeEnd = 1090519, XrefRangeStart = 1090502, XrefRangeEnd = 1090504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_get_text_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 1090525, RefRangeEnd = 1090532, XrefRangeStart = 1090519, XrefRangeEnd = 1090525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_set_text_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000674 RID: 1652 RVA: 0x0001D1A4 File Offset: 0x0001B3A4
		// (set) Token: 0x06000675 RID: 1653 RVA: 0x0001D1F4 File Offset: 0x0001B3F4
		public unsafe Rect position
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1090532, RefRangeEnd = 1090534, XrefRangeStart = 1090532, XrefRangeEnd = 1090532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_get_position_Public_get_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1090538, RefRangeEnd = 1090540, XrefRangeStart = 1090534, XrefRangeEnd = 1090538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_set_position_Public_set_Void_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000676 RID: 1654 RVA: 0x0001D248 File Offset: 0x0001B448
		public unsafe virtual Rect localPosition
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextEditor.NativeMethodInfoPtr_get_localPosition_Internal_Virtual_New_get_Rect_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000677 RID: 1655 RVA: 0x0001D2A4 File Offset: 0x0001B4A4
		// (set) Token: 0x06000678 RID: 1656 RVA: 0x0001D2F4 File Offset: 0x0001B4F4
		public unsafe int cursorIndex
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1090540, RefRangeEnd = 1090544, XrefRangeStart = 1090540, XrefRangeEnd = 1090540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_get_cursorIndex_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 1090545, RefRangeEnd = 1090552, XrefRangeStart = 1090544, XrefRangeEnd = 1090545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_set_cursorIndex_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000679 RID: 1657 RVA: 0x0001D348 File Offset: 0x0001B548
		// (set) Token: 0x0600067A RID: 1658 RVA: 0x0001D398 File Offset: 0x0001B598
		public unsafe int selectIndex
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1090552, RefRangeEnd = 1090555, XrefRangeStart = 1090552, XrefRangeEnd = 1090552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_get_selectIndex_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 1090556, RefRangeEnd = 1090566, XrefRangeStart = 1090555, XrefRangeEnd = 1090556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_set_selectIndex_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x0001D3EC File Offset: 0x0001B5EC
		[CallerCount(0)]
		public unsafe void ClearCursorPos()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_ClearCursorPos_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x0600067C RID: 1660 RVA: 0x0001D430 File Offset: 0x0001B630
		// (set) Token: 0x0600070C RID: 1804 RVA: 0x00020182 File Offset: 0x0001E382
		public unsafe int altCursorPosition
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1090566, RefRangeEnd = 1090569, XrefRangeStart = 1090566, XrefRangeEnd = 1090566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_get_altCursorPosition_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_iAltCursorPos = value;
			}
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x0001D480 File Offset: 0x0001B680
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1090584, RefRangeEnd = 1090585, XrefRangeStart = 1090569, XrefRangeEnd = 1090584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextEditor()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextEditor>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x0001D4CC File Offset: 0x0001B6CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1090591, RefRangeEnd = 1090592, XrefRangeStart = 1090585, XrefRangeEnd = 1090591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnFocus()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_OnFocus_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x0001D510 File Offset: 0x0001B710
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1090594, RefRangeEnd = 1090596, XrefRangeStart = 1090592, XrefRangeEnd = 1090594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnLostFocus()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_OnLostFocus_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x0001D554 File Offset: 0x0001B754
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1090598, RefRangeEnd = 1090604, XrefRangeStart = 1090596, XrefRangeEnd = 1090598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GrabGraphicalCursorPos()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_GrabGraphicalCursorPos_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x0001D598 File Offset: 0x0001B798
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1090620, RefRangeEnd = 1090622, XrefRangeStart = 1090604, XrefRangeEnd = 1090620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HandleKeyEvent(Event e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_HandleKeyEvent_Public_Boolean_Event_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x0001D600 File Offset: 0x0001B800
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1090638, RefRangeEnd = 1090639, XrefRangeStart = 1090622, XrefRangeEnd = 1090638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HandleKeyEvent(Event e, bool textIsReadOnly)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref textIsReadOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_HandleKeyEvent_Internal_Boolean_Event_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x0001D67C File Offset: 0x0001B87C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1090639, XrefRangeEnd = 1090649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DeleteLineBack()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_DeleteLineBack_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x0001D6CC File Offset: 0x0001B8CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1090649, XrefRangeEnd = 1090658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DeleteWordBack()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_DeleteWordBack_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x0001D71C File Offset: 0x0001B91C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1090658, XrefRangeEnd = 1090660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DeleteWordForward()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_DeleteWordForward_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x0001D76C File Offset: 0x0001B96C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1090660, XrefRangeEnd = 1090668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Delete()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_Delete_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x0001D7BC File Offset: 0x0001B9BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1090670, RefRangeEnd = 1090671, XrefRangeStart = 1090668, XrefRangeEnd = 1090670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanPaste()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_CanPaste_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x0001D80C File Offset: 0x0001BA0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1090671, XrefRangeEnd = 1090680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Backspace()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_Backspace_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x0001D85C File Offset: 0x0001BA5C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1090683, RefRangeEnd = 1090685, XrefRangeStart = 1090680, XrefRangeEnd = 1090683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SelectAll()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_SelectAll_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x0001D8A0 File Offset: 0x0001BAA0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1090686, RefRangeEnd = 1090687, XrefRangeStart = 1090685, XrefRangeEnd = 1090686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SelectNone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_SelectNone_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x0600068B RID: 1675 RVA: 0x0001D8E4 File Offset: 0x0001BAE4
		public unsafe bool hasSelection
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1090687, RefRangeEnd = 1090693, XrefRangeStart = 1090687, XrefRangeEnd = 1090687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_get_hasSelection_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x0600068C RID: 1676 RVA: 0x0001D934 File Offset: 0x0001BB34
		public unsafe string SelectedText
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1090693, XrefRangeEnd = 1090699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_get_SelectedText_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x0001D980 File Offset: 0x0001BB80
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1090717, RefRangeEnd = 1090727, XrefRangeStart = 1090699, XrefRangeEnd = 1090717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DeleteSelection()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_DeleteSelection_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x0001D9D0 File Offset: 0x0001BBD0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1090733, RefRangeEnd = 1090737, XrefRangeStart = 1090727, XrefRangeEnd = 1090733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReplaceSelection(string replace)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(replace);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_ReplaceSelection_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x0001DA2C File Offset: 0x0001BC2C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1090742, RefRangeEnd = 1090744, XrefRangeStart = 1090737, XrefRangeEnd = 1090742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Insert(char c)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_Insert_Public_Void_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x0001DA80 File Offset: 0x0001BC80
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1090759, RefRangeEnd = 1090760, XrefRangeStart = 1090744, XrefRangeEnd = 1090759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveSelectionToAltCursor()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_MoveSelectionToAltCursor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x0001DAC4 File Offset: 0x0001BCC4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1090767, RefRangeEnd = 1090770, XrefRangeStart = 1090760, XrefRangeEnd = 1090767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveRight()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_MoveRight_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x0001DB08 File Offset: 0x0001BD08
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1090777, RefRangeEnd = 1090780, XrefRangeStart = 1090770, XrefRangeEnd = 1090777, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveLeft()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_MoveLeft_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x0001DB4C File Offset: 0x0001BD4C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1090787, RefRangeEnd = 1090788, XrefRangeStart = 1090780, XrefRangeEnd = 1090787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveUp()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_MoveUp_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x0001DB90 File Offset: 0x0001BD90
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1090797, RefRangeEnd = 1090798, XrefRangeStart = 1090788, XrefRangeEnd = 1090797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveDown()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_MoveDown_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x0001DBD4 File Offset: 0x0001BDD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1090798, XrefRangeEnd = 1090805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveLineStart()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_MoveLineStart_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x0001DC18 File Offset: 0x0001BE18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1090805, XrefRangeEnd = 1090810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveLineEnd()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_MoveLineEnd_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x0001DC5C File Offset: 0x0001BE5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1090810, XrefRangeEnd = 1090813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveGraphicalLineStart()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_MoveGraphicalLineStart_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x0001DCA0 File Offset: 0x0001BEA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1090813, XrefRangeEnd = 1090816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveGraphicalLineEnd()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_MoveGraphicalLineEnd_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x0001DCE4 File Offset: 0x0001BEE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1090816, XrefRangeEnd = 1090818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveTextStart()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_MoveTextStart_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x0001DD28 File Offset: 0x0001BF28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1090818, XrefRangeEnd = 1090821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveTextEnd()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_MoveTextEnd_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x0001DD6C File Offset: 0x0001BF6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1090824, RefRangeEnd = 1090825, XrefRangeStart = 1090821, XrefRangeEnd = 1090824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IndexOfEndOfLine(int startIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref startIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_IndexOfEndOfLine_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x0001DDD0 File Offset: 0x0001BFD0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1090832, RefRangeEnd = 1090833, XrefRangeStart = 1090825, XrefRangeEnd = 1090832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveParagraphForward()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_MoveParagraphForward_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x0001DE14 File Offset: 0x0001C014
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1090836, RefRangeEnd = 1090837, XrefRangeStart = 1090833, XrefRangeEnd = 1090836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveParagraphBackward()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_MoveParagraphBackward_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x0001DE58 File Offset: 0x0001C058
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1090843, RefRangeEnd = 1090847, XrefRangeStart = 1090837, XrefRangeEnd = 1090843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveCursorToPosition(Vector2 cursorPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cursorPosition;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_MoveCursorToPosition_Public_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x0001DEAC File Offset: 0x0001C0AC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1090851, RefRangeEnd = 1090855, XrefRangeStart = 1090847, XrefRangeEnd = 1090851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveCursorToPosition_Internal(Vector2 cursorPosition, bool shift)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cursorPosition;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shift;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_MoveCursorToPosition_Internal_FamOrAssem_Void_Vector2_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x0001DF14 File Offset: 0x0001C114
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1090858, RefRangeEnd = 1090860, XrefRangeStart = 1090855, XrefRangeEnd = 1090858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveAltCursorToPosition(Vector2 cursorPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cursorPosition;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_MoveAltCursorToPosition_Public_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x0001DF68 File Offset: 0x0001C168
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1090923, RefRangeEnd = 1090926, XrefRangeStart = 1090860, XrefRangeEnd = 1090923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SelectToPosition(Vector2 cursorPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cursorPosition;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_SelectToPosition_Public_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x0001DFBC File Offset: 0x0001C1BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1090926, XrefRangeEnd = 1090930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SelectLeft()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_SelectLeft_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x0001E000 File Offset: 0x0001C200
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1090930, XrefRangeEnd = 1090934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SelectRight()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_SelectRight_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x0001E044 File Offset: 0x0001C244
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1090934, XrefRangeEnd = 1090937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SelectUp()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_SelectUp_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x0001E088 File Offset: 0x0001C288
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1090937, XrefRangeEnd = 1090941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SelectDown()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_SelectDown_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x0001E0CC File Offset: 0x0001C2CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1090941, XrefRangeEnd = 1090943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SelectTextEnd()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_SelectTextEnd_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x0001E110 File Offset: 0x0001C310
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1090943, XrefRangeEnd = 1090944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SelectTextStart()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_SelectTextStart_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x0001E154 File Offset: 0x0001C354
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1090944, RefRangeEnd = 1090953, XrefRangeStart = 1090944, XrefRangeEnd = 1090944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MouseDragSelectsWholeWords(bool on)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref on;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_MouseDragSelectsWholeWords_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x0001E1A8 File Offset: 0x0001C3A8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 403795, RefRangeEnd = 403801, XrefRangeStart = 403795, XrefRangeEnd = 403801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DblClickSnap(TextEditor.DblClickSnapping snapping)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref snapping;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_DblClickSnap_Public_Void_DblClickSnapping_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x0001E1FC File Offset: 0x0001C3FC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1090957, RefRangeEnd = 1090965, XrefRangeStart = 1090953, XrefRangeEnd = 1090957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetGraphicalLineStart(int p)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref p;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_GetGraphicalLineStart_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x0001E260 File Offset: 0x0001C460
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1090969, RefRangeEnd = 1090977, XrefRangeStart = 1090965, XrefRangeEnd = 1090969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetGraphicalLineEnd(int p)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref p;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_GetGraphicalLineEnd_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006AC RID: 1708 RVA: 0x0001E2C4 File Offset: 0x0001C4C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1090977, XrefRangeEnd = 1090984, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int FindNextSeperator(int startPos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref startPos;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_FindNextSeperator_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x0001E328 File Offset: 0x0001C528
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1090984, XrefRangeEnd = 1090992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int FindPrevSeperator(int startPos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref startPos;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_FindPrevSeperator_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x0001E38C File Offset: 0x0001C58C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1091002, RefRangeEnd = 1091007, XrefRangeStart = 1090992, XrefRangeEnd = 1091002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveWordRight()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_MoveWordRight_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x0001E3D0 File Offset: 0x0001C5D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1091007, XrefRangeEnd = 1091011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveToStartOfNextWord()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_MoveToStartOfNextWord_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x0001E414 File Offset: 0x0001C614
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1091011, XrefRangeEnd = 1091015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveToEndOfPreviousWord()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_MoveToEndOfPreviousWord_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x0001E458 File Offset: 0x0001C658
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1091015, XrefRangeEnd = 1091017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SelectToStartOfNextWord()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_SelectToStartOfNextWord_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x0001E49C File Offset: 0x0001C69C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1091017, XrefRangeEnd = 1091019, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SelectToEndOfPreviousWord()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_SelectToEndOfPreviousWord_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x0001E4E0 File Offset: 0x0001C6E0
		[CallerCount(36)]
		[CachedScanResults(RefRangeStart = 1091030, RefRangeEnd = 1091066, XrefRangeStart = 1091019, XrefRangeEnd = 1091030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextEditor.CharacterType ClassifyChar(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_ClassifyChar_Private_CharacterType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x0001E544 File Offset: 0x0001C744
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1091073, RefRangeEnd = 1091079, XrefRangeStart = 1091066, XrefRangeEnd = 1091073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int FindStartOfNextWord(int p)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref p;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_FindStartOfNextWord_Public_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x0001E5A8 File Offset: 0x0001C7A8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1091088, RefRangeEnd = 1091094, XrefRangeStart = 1091079, XrefRangeEnd = 1091088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int FindEndOfPreviousWord(int p)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref p;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_FindEndOfPreviousWord_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x0001E60C File Offset: 0x0001C80C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1091106, RefRangeEnd = 1091111, XrefRangeStart = 1091094, XrefRangeEnd = 1091106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveWordLeft()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_MoveWordLeft_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x0001E650 File Offset: 0x0001C850
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1091111, XrefRangeEnd = 1091119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SelectWordRight()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_SelectWordRight_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x0001E694 File Offset: 0x0001C894
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1091119, XrefRangeEnd = 1091127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SelectWordLeft()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_SelectWordLeft_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006B9 RID: 1721 RVA: 0x0001E6D8 File Offset: 0x0001C8D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1091127, XrefRangeEnd = 1091133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExpandSelectGraphicalLineStart()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_ExpandSelectGraphicalLineStart_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x0001E71C File Offset: 0x0001C91C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1091133, XrefRangeEnd = 1091139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExpandSelectGraphicalLineEnd()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_ExpandSelectGraphicalLineEnd_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x0001E760 File Offset: 0x0001C960
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1091139, XrefRangeEnd = 1091141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SelectGraphicalLineStart()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_SelectGraphicalLineStart_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x0001E7A4 File Offset: 0x0001C9A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1091141, XrefRangeEnd = 1091143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SelectGraphicalLineEnd()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_SelectGraphicalLineEnd_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x0001E7E8 File Offset: 0x0001C9E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1091143, XrefRangeEnd = 1091149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SelectParagraphForward()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_SelectParagraphForward_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006BE RID: 1726 RVA: 0x0001E82C File Offset: 0x0001CA2C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1091151, RefRangeEnd = 1091152, XrefRangeStart = 1091149, XrefRangeEnd = 1091151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SelectParagraphBackward()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_SelectParagraphBackward_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x0001E870 File Offset: 0x0001CA70
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1091196, RefRangeEnd = 1091199, XrefRangeStart = 1091152, XrefRangeEnd = 1091196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SelectCurrentWord()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_SelectCurrentWord_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x0001E8B4 File Offset: 0x0001CAB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1091199, XrefRangeEnd = 1091215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int FindEndOfClassification(int p, TextEditor.Direction dir)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref p;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dir;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_FindEndOfClassification_Private_Int32_Int32_Direction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x0001E92C File Offset: 0x0001CB2C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1091223, RefRangeEnd = 1091226, XrefRangeStart = 1091215, XrefRangeEnd = 1091223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SelectCurrentParagraph()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_SelectCurrentParagraph_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x0001E970 File Offset: 0x0001CB70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1091229, RefRangeEnd = 1091230, XrefRangeStart = 1091226, XrefRangeEnd = 1091229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateScrollOffsetIfNeeded(Event evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_UpdateScrollOffsetIfNeeded_Public_Void_Event_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x0001E9CC File Offset: 0x0001CBCC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1091263, RefRangeEnd = 1091269, XrefRangeStart = 1091230, XrefRangeEnd = 1091263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateScrollOffset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_UpdateScrollOffset_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x0001EA10 File Offset: 0x0001CC10
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1091309, RefRangeEnd = 1091311, XrefRangeStart = 1091269, XrefRangeEnd = 1091309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawCursor(string newText)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(newText);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_DrawCursor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x0001EA6C File Offset: 0x0001CC6C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1091484, RefRangeEnd = 1091486, XrefRangeStart = 1091311, XrefRangeEnd = 1091484, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool PerformOperation(TextEditor.TextEditOp operation, bool textIsReadOnly)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref operation;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref textIsReadOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_PerformOperation_Private_Boolean_TextEditOp_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x0001EAE4 File Offset: 0x0001CCE4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1091488, RefRangeEnd = 1091490, XrefRangeStart = 1091486, XrefRangeEnd = 1091488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SaveBackup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_SaveBackup_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x0001EB28 File Offset: 0x0001CD28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1091492, RefRangeEnd = 1091493, XrefRangeStart = 1091490, XrefRangeEnd = 1091492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Cut()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_Cut_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x0001EB78 File Offset: 0x0001CD78
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1091496, RefRangeEnd = 1091500, XrefRangeStart = 1091493, XrefRangeEnd = 1091496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Copy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_Copy_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x0001EBBC File Offset: 0x0001CDBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1091500, XrefRangeEnd = 1091508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ReplaceNewlinesWithSpaces(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_ReplaceNewlinesWithSpaces_Private_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x0001EC10 File Offset: 0x0001CE10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1091508, XrefRangeEnd = 1091513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Paste()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_Paste_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x0001EC60 File Offset: 0x0001CE60
		[CallerCount(36)]
		[CachedScanResults(RefRangeStart = 1091520, RefRangeEnd = 1091556, XrefRangeStart = 1091513, XrefRangeEnd = 1091520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MapKey(string key, TextEditor.TextEditOp action)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref action;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_MapKey_Private_Static_Void_String_TextEditOp_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x0001ECC0 File Offset: 0x0001CEC0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1091707, RefRangeEnd = 1091709, XrefRangeStart = 1091556, XrefRangeEnd = 1091707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitKeyActions()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_InitKeyActions_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x0001ED04 File Offset: 0x0001CF04
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 593651, RefRangeEnd = 593653, XrefRangeStart = 593651, XrefRangeEnd = 593653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DetectFocusChange()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_DetectFocusChange_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x0001ED48 File Offset: 0x0001CF48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1091709, XrefRangeEnd = 1091721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnDetectFocusChange()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextEditor.NativeMethodInfoPtr_OnDetectFocusChange_Internal_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x0001ED98 File Offset: 0x0001CF98
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnCursorIndexChange()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextEditor.NativeMethodInfoPtr_OnCursorIndexChange_Internal_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x0001EDE8 File Offset: 0x0001CFE8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnSelectIndexChange()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextEditor.NativeMethodInfoPtr_OnSelectIndexChange_Internal_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x0001EE38 File Offset: 0x0001D038
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1091721, XrefRangeEnd = 1091722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClampTextIndex(ref int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_ClampTextIndex_Private_Void_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x0001EE90 File Offset: 0x0001D090
		[CallerCount(138)]
		[CachedScanResults(RefRangeStart = 1091733, RefRangeEnd = 1091871, XrefRangeStart = 1091722, XrefRangeEnd = 1091733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureValidCodePointIndex(ref int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_EnsureValidCodePointIndex_Private_Void_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x0001EEE8 File Offset: 0x0001D0E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1091871, XrefRangeEnd = 1091879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsValidCodePointIndex(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_IsValidCodePointIndex_Private_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x0001EF4C File Offset: 0x0001D14C
		[CallerCount(26)]
		[CachedScanResults(RefRangeStart = 1091886, RefRangeEnd = 1091912, XrefRangeStart = 1091879, XrefRangeEnd = 1091886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int PreviousCodePointIndex(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_PreviousCodePointIndex_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x0001EFB0 File Offset: 0x0001D1B0
		[CallerCount(27)]
		[CachedScanResults(RefRangeStart = 1091921, RefRangeEnd = 1091948, XrefRangeStart = 1091912, XrefRangeEnd = 1091921, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int NextCodePointIndex(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditor.NativeMethodInfoPtr_NextCodePointIndex_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x0001F014 File Offset: 0x0001D214
		// Note: this type is marked as 'beforefieldinit'.
		static TextEditor()
		{
			Il2CppClassPointerStore<TextEditor>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.IMGUIModule.dll", "UnityEngine", "TextEditor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextEditor>.NativeClassPtr);
			TextEditor.NativeFieldInfoPtr_keyboardOnScreen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, "keyboardOnScreen");
			TextEditor.NativeFieldInfoPtr_controlID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, "controlID");
			TextEditor.NativeFieldInfoPtr_style = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, "style");
			TextEditor.NativeFieldInfoPtr_multiline = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, "multiline");
			TextEditor.NativeFieldInfoPtr_hasHorizontalCursorPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, "hasHorizontalCursorPos");
			TextEditor.NativeFieldInfoPtr_isPasswordField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, "isPasswordField");
			TextEditor.NativeFieldInfoPtr_m_HasFocus = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, "m_HasFocus");
			TextEditor.NativeFieldInfoPtr_scrollOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, "scrollOffset");
			TextEditor.NativeFieldInfoPtr_m_Content = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, "m_Content");
			TextEditor.NativeFieldInfoPtr_m_Position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, "m_Position");
			TextEditor.NativeFieldInfoPtr_m_CursorIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, "m_CursorIndex");
			TextEditor.NativeFieldInfoPtr_m_SelectIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, "m_SelectIndex");
			TextEditor.NativeFieldInfoPtr_m_RevealCursor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, "m_RevealCursor");
			TextEditor.NativeFieldInfoPtr_graphicalCursorPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, "graphicalCursorPos");
			TextEditor.NativeFieldInfoPtr_graphicalSelectCursorPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, "graphicalSelectCursorPos");
			TextEditor.NativeFieldInfoPtr_m_MouseDragSelectsWholeWords = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, "m_MouseDragSelectsWholeWords");
			TextEditor.NativeFieldInfoPtr_m_DblClickInitPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, "m_DblClickInitPos");
			TextEditor.NativeFieldInfoPtr_m_DblClickSnap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, "m_DblClickSnap");
			TextEditor.NativeFieldInfoPtr_m_bJustSelected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, "m_bJustSelected");
			TextEditor.NativeFieldInfoPtr_m_iAltCursorPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, "m_iAltCursorPos");
			TextEditor.NativeFieldInfoPtr_oldText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, "oldText");
			TextEditor.NativeFieldInfoPtr_oldPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, "oldPos");
			TextEditor.NativeFieldInfoPtr_oldSelectPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, "oldSelectPos");
			TextEditor.NativeFieldInfoPtr_s_Keyactions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, "s_Keyactions");
			TextEditor.NativeMethodInfoPtr_get_text_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663922);
			TextEditor.NativeMethodInfoPtr_set_text_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663923);
			TextEditor.NativeMethodInfoPtr_get_position_Public_get_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663924);
			TextEditor.NativeMethodInfoPtr_set_position_Public_set_Void_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663925);
			TextEditor.NativeMethodInfoPtr_get_localPosition_Internal_Virtual_New_get_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663926);
			TextEditor.NativeMethodInfoPtr_get_cursorIndex_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663927);
			TextEditor.NativeMethodInfoPtr_set_cursorIndex_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663928);
			TextEditor.NativeMethodInfoPtr_get_selectIndex_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663929);
			TextEditor.NativeMethodInfoPtr_set_selectIndex_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663930);
			TextEditor.NativeMethodInfoPtr_ClearCursorPos_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663931);
			TextEditor.NativeMethodInfoPtr_get_altCursorPosition_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663932);
			TextEditor.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663933);
			TextEditor.NativeMethodInfoPtr_OnFocus_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663934);
			TextEditor.NativeMethodInfoPtr_OnLostFocus_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663935);
			TextEditor.NativeMethodInfoPtr_GrabGraphicalCursorPos_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663936);
			TextEditor.NativeMethodInfoPtr_HandleKeyEvent_Public_Boolean_Event_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663937);
			TextEditor.NativeMethodInfoPtr_HandleKeyEvent_Internal_Boolean_Event_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663938);
			TextEditor.NativeMethodInfoPtr_DeleteLineBack_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663939);
			TextEditor.NativeMethodInfoPtr_DeleteWordBack_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663940);
			TextEditor.NativeMethodInfoPtr_DeleteWordForward_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663941);
			TextEditor.NativeMethodInfoPtr_Delete_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663942);
			TextEditor.NativeMethodInfoPtr_CanPaste_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663943);
			TextEditor.NativeMethodInfoPtr_Backspace_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663944);
			TextEditor.NativeMethodInfoPtr_SelectAll_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663945);
			TextEditor.NativeMethodInfoPtr_SelectNone_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663946);
			TextEditor.NativeMethodInfoPtr_get_hasSelection_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663947);
			TextEditor.NativeMethodInfoPtr_get_SelectedText_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663948);
			TextEditor.NativeMethodInfoPtr_DeleteSelection_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663949);
			TextEditor.NativeMethodInfoPtr_ReplaceSelection_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663950);
			TextEditor.NativeMethodInfoPtr_Insert_Public_Void_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663951);
			TextEditor.NativeMethodInfoPtr_MoveSelectionToAltCursor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663952);
			TextEditor.NativeMethodInfoPtr_MoveRight_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663953);
			TextEditor.NativeMethodInfoPtr_MoveLeft_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663954);
			TextEditor.NativeMethodInfoPtr_MoveUp_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663955);
			TextEditor.NativeMethodInfoPtr_MoveDown_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663956);
			TextEditor.NativeMethodInfoPtr_MoveLineStart_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663957);
			TextEditor.NativeMethodInfoPtr_MoveLineEnd_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663958);
			TextEditor.NativeMethodInfoPtr_MoveGraphicalLineStart_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663959);
			TextEditor.NativeMethodInfoPtr_MoveGraphicalLineEnd_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663960);
			TextEditor.NativeMethodInfoPtr_MoveTextStart_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663961);
			TextEditor.NativeMethodInfoPtr_MoveTextEnd_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663962);
			TextEditor.NativeMethodInfoPtr_IndexOfEndOfLine_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663963);
			TextEditor.NativeMethodInfoPtr_MoveParagraphForward_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663964);
			TextEditor.NativeMethodInfoPtr_MoveParagraphBackward_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663965);
			TextEditor.NativeMethodInfoPtr_MoveCursorToPosition_Public_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663966);
			TextEditor.NativeMethodInfoPtr_MoveCursorToPosition_Internal_FamOrAssem_Void_Vector2_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663967);
			TextEditor.NativeMethodInfoPtr_MoveAltCursorToPosition_Public_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663968);
			TextEditor.NativeMethodInfoPtr_SelectToPosition_Public_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663969);
			TextEditor.NativeMethodInfoPtr_SelectLeft_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663970);
			TextEditor.NativeMethodInfoPtr_SelectRight_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663971);
			TextEditor.NativeMethodInfoPtr_SelectUp_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663972);
			TextEditor.NativeMethodInfoPtr_SelectDown_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663973);
			TextEditor.NativeMethodInfoPtr_SelectTextEnd_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663974);
			TextEditor.NativeMethodInfoPtr_SelectTextStart_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663975);
			TextEditor.NativeMethodInfoPtr_MouseDragSelectsWholeWords_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663976);
			TextEditor.NativeMethodInfoPtr_DblClickSnap_Public_Void_DblClickSnapping_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663977);
			TextEditor.NativeMethodInfoPtr_GetGraphicalLineStart_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663978);
			TextEditor.NativeMethodInfoPtr_GetGraphicalLineEnd_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663979);
			TextEditor.NativeMethodInfoPtr_FindNextSeperator_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663980);
			TextEditor.NativeMethodInfoPtr_FindPrevSeperator_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663981);
			TextEditor.NativeMethodInfoPtr_MoveWordRight_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663982);
			TextEditor.NativeMethodInfoPtr_MoveToStartOfNextWord_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663983);
			TextEditor.NativeMethodInfoPtr_MoveToEndOfPreviousWord_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663984);
			TextEditor.NativeMethodInfoPtr_SelectToStartOfNextWord_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663985);
			TextEditor.NativeMethodInfoPtr_SelectToEndOfPreviousWord_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663986);
			TextEditor.NativeMethodInfoPtr_ClassifyChar_Private_CharacterType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663987);
			TextEditor.NativeMethodInfoPtr_FindStartOfNextWord_Public_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663988);
			TextEditor.NativeMethodInfoPtr_FindEndOfPreviousWord_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663989);
			TextEditor.NativeMethodInfoPtr_MoveWordLeft_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663990);
			TextEditor.NativeMethodInfoPtr_SelectWordRight_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663991);
			TextEditor.NativeMethodInfoPtr_SelectWordLeft_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663992);
			TextEditor.NativeMethodInfoPtr_ExpandSelectGraphicalLineStart_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663993);
			TextEditor.NativeMethodInfoPtr_ExpandSelectGraphicalLineEnd_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663994);
			TextEditor.NativeMethodInfoPtr_SelectGraphicalLineStart_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663995);
			TextEditor.NativeMethodInfoPtr_SelectGraphicalLineEnd_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663996);
			TextEditor.NativeMethodInfoPtr_SelectParagraphForward_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663997);
			TextEditor.NativeMethodInfoPtr_SelectParagraphBackward_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663998);
			TextEditor.NativeMethodInfoPtr_SelectCurrentWord_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100663999);
			TextEditor.NativeMethodInfoPtr_FindEndOfClassification_Private_Int32_Int32_Direction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100664000);
			TextEditor.NativeMethodInfoPtr_SelectCurrentParagraph_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100664001);
			TextEditor.NativeMethodInfoPtr_UpdateScrollOffsetIfNeeded_Public_Void_Event_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100664002);
			TextEditor.NativeMethodInfoPtr_UpdateScrollOffset_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100664003);
			TextEditor.NativeMethodInfoPtr_DrawCursor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100664004);
			TextEditor.NativeMethodInfoPtr_PerformOperation_Private_Boolean_TextEditOp_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100664005);
			TextEditor.NativeMethodInfoPtr_SaveBackup_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100664006);
			TextEditor.NativeMethodInfoPtr_Cut_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100664007);
			TextEditor.NativeMethodInfoPtr_Copy_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100664008);
			TextEditor.NativeMethodInfoPtr_ReplaceNewlinesWithSpaces_Private_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100664009);
			TextEditor.NativeMethodInfoPtr_Paste_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100664010);
			TextEditor.NativeMethodInfoPtr_MapKey_Private_Static_Void_String_TextEditOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100664011);
			TextEditor.NativeMethodInfoPtr_InitKeyActions_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100664012);
			TextEditor.NativeMethodInfoPtr_DetectFocusChange_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100664013);
			TextEditor.NativeMethodInfoPtr_OnDetectFocusChange_Internal_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100664014);
			TextEditor.NativeMethodInfoPtr_OnCursorIndexChange_Internal_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100664015);
			TextEditor.NativeMethodInfoPtr_OnSelectIndexChange_Internal_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100664016);
			TextEditor.NativeMethodInfoPtr_ClampTextIndex_Private_Void_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100664017);
			TextEditor.NativeMethodInfoPtr_EnsureValidCodePointIndex_Private_Void_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100664018);
			TextEditor.NativeMethodInfoPtr_IsValidCodePointIndex_Private_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100664019);
			TextEditor.NativeMethodInfoPtr_PreviousCodePointIndex_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100664020);
			TextEditor.NativeMethodInfoPtr_NextCodePointIndex_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditor>.NativeClassPtr, 100664021);
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x000036CA File Offset: 0x000018CA
		public TextEditor(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060006D8 RID: 1752 RVA: 0x0001F9F4 File Offset: 0x0001DBF4
		// (set) Token: 0x060006D9 RID: 1753 RVA: 0x0001FA28 File Offset: 0x0001DC28
		public unsafe TouchScreenKeyboard keyboardOnScreen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_keyboardOnScreen);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TouchScreenKeyboard>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_keyboardOnScreen), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060006DA RID: 1754 RVA: 0x0001FA50 File Offset: 0x0001DC50
		// (set) Token: 0x060006DB RID: 1755 RVA: 0x0001FA78 File Offset: 0x0001DC78
		public unsafe int controlID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_controlID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_controlID)) = value;
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060006DC RID: 1756 RVA: 0x0001FA9C File Offset: 0x0001DC9C
		// (set) Token: 0x060006DD RID: 1757 RVA: 0x0001FAD0 File Offset: 0x0001DCD0
		public unsafe GUIStyle style
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_style);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_style), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060006DE RID: 1758 RVA: 0x0001FAF8 File Offset: 0x0001DCF8
		// (set) Token: 0x060006DF RID: 1759 RVA: 0x0001FB20 File Offset: 0x0001DD20
		public unsafe bool multiline
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_multiline);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_multiline)) = value;
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060006E0 RID: 1760 RVA: 0x0001FB44 File Offset: 0x0001DD44
		// (set) Token: 0x060006E1 RID: 1761 RVA: 0x0001FB6C File Offset: 0x0001DD6C
		public unsafe bool hasHorizontalCursorPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_hasHorizontalCursorPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_hasHorizontalCursorPos)) = value;
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060006E2 RID: 1762 RVA: 0x0001FB90 File Offset: 0x0001DD90
		// (set) Token: 0x060006E3 RID: 1763 RVA: 0x0001FBB8 File Offset: 0x0001DDB8
		public unsafe bool isPasswordField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_isPasswordField);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_isPasswordField)) = value;
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060006E4 RID: 1764 RVA: 0x0001FBDC File Offset: 0x0001DDDC
		// (set) Token: 0x060006E5 RID: 1765 RVA: 0x0001FC04 File Offset: 0x0001DE04
		public unsafe bool m_HasFocus
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_m_HasFocus);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_m_HasFocus)) = value;
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060006E6 RID: 1766 RVA: 0x0001FC28 File Offset: 0x0001DE28
		// (set) Token: 0x060006E7 RID: 1767 RVA: 0x0001FC50 File Offset: 0x0001DE50
		public unsafe Vector2 scrollOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_scrollOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_scrollOffset)) = value;
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060006E8 RID: 1768 RVA: 0x0001FC74 File Offset: 0x0001DE74
		// (set) Token: 0x060006E9 RID: 1769 RVA: 0x0001FCA8 File Offset: 0x0001DEA8
		public unsafe GUIContent m_Content
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_m_Content);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIContent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_m_Content), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060006EA RID: 1770 RVA: 0x0001FCD0 File Offset: 0x0001DED0
		// (set) Token: 0x060006EB RID: 1771 RVA: 0x0001FCF8 File Offset: 0x0001DEF8
		public unsafe Rect m_Position
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_m_Position);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_m_Position)) = value;
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060006EC RID: 1772 RVA: 0x0001FD1C File Offset: 0x0001DF1C
		// (set) Token: 0x060006ED RID: 1773 RVA: 0x0001FD44 File Offset: 0x0001DF44
		public unsafe int m_CursorIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_m_CursorIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_m_CursorIndex)) = value;
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060006EE RID: 1774 RVA: 0x0001FD68 File Offset: 0x0001DF68
		// (set) Token: 0x060006EF RID: 1775 RVA: 0x0001FD90 File Offset: 0x0001DF90
		public unsafe int m_SelectIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_m_SelectIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_m_SelectIndex)) = value;
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060006F0 RID: 1776 RVA: 0x0001FDB4 File Offset: 0x0001DFB4
		// (set) Token: 0x060006F1 RID: 1777 RVA: 0x0001FDDC File Offset: 0x0001DFDC
		public unsafe bool m_RevealCursor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_m_RevealCursor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_m_RevealCursor)) = value;
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060006F2 RID: 1778 RVA: 0x0001FE00 File Offset: 0x0001E000
		// (set) Token: 0x060006F3 RID: 1779 RVA: 0x0001FE28 File Offset: 0x0001E028
		public unsafe Vector2 graphicalCursorPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_graphicalCursorPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_graphicalCursorPos)) = value;
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060006F4 RID: 1780 RVA: 0x0001FE4C File Offset: 0x0001E04C
		// (set) Token: 0x060006F5 RID: 1781 RVA: 0x0001FE74 File Offset: 0x0001E074
		public unsafe Vector2 graphicalSelectCursorPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_graphicalSelectCursorPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_graphicalSelectCursorPos)) = value;
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060006F6 RID: 1782 RVA: 0x0001FE98 File Offset: 0x0001E098
		// (set) Token: 0x060006F7 RID: 1783 RVA: 0x0001FEC0 File Offset: 0x0001E0C0
		public unsafe bool m_MouseDragSelectsWholeWords
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_m_MouseDragSelectsWholeWords);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_m_MouseDragSelectsWholeWords)) = value;
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060006F8 RID: 1784 RVA: 0x0001FEE4 File Offset: 0x0001E0E4
		// (set) Token: 0x060006F9 RID: 1785 RVA: 0x0001FF0C File Offset: 0x0001E10C
		public unsafe int m_DblClickInitPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_m_DblClickInitPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_m_DblClickInitPos)) = value;
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060006FA RID: 1786 RVA: 0x0001FF30 File Offset: 0x0001E130
		// (set) Token: 0x060006FB RID: 1787 RVA: 0x0001FF58 File Offset: 0x0001E158
		public unsafe TextEditor.DblClickSnapping m_DblClickSnap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_m_DblClickSnap);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_m_DblClickSnap)) = value;
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060006FC RID: 1788 RVA: 0x0001FF7C File Offset: 0x0001E17C
		// (set) Token: 0x060006FD RID: 1789 RVA: 0x0001FFA4 File Offset: 0x0001E1A4
		public unsafe bool m_bJustSelected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_m_bJustSelected);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_m_bJustSelected)) = value;
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060006FE RID: 1790 RVA: 0x0001FFC8 File Offset: 0x0001E1C8
		// (set) Token: 0x060006FF RID: 1791 RVA: 0x0001FFF0 File Offset: 0x0001E1F0
		public unsafe int m_iAltCursorPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_m_iAltCursorPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_m_iAltCursorPos)) = value;
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000700 RID: 1792 RVA: 0x00020014 File Offset: 0x0001E214
		// (set) Token: 0x06000701 RID: 1793 RVA: 0x0002003D File Offset: 0x0001E23D
		public unsafe string oldText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_oldText);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_oldText), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000702 RID: 1794 RVA: 0x00020064 File Offset: 0x0001E264
		// (set) Token: 0x06000703 RID: 1795 RVA: 0x0002008C File Offset: 0x0001E28C
		public unsafe int oldPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_oldPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_oldPos)) = value;
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000704 RID: 1796 RVA: 0x000200B0 File Offset: 0x0001E2B0
		// (set) Token: 0x06000705 RID: 1797 RVA: 0x000200D8 File Offset: 0x0001E2D8
		public unsafe int oldSelectPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_oldSelectPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditor.NativeFieldInfoPtr_oldSelectPos)) = value;
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000706 RID: 1798 RVA: 0x000200FC File Offset: 0x0001E2FC
		// (set) Token: 0x06000707 RID: 1799 RVA: 0x00020127 File Offset: 0x0001E327
		public unsafe static Dictionary<Event, TextEditor.TextEditOp> s_Keyactions
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextEditor.NativeFieldInfoPtr_s_Keyactions, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Event, TextEditor.TextEditOp>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextEditor.NativeFieldInfoPtr_s_Keyactions, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000708 RID: 1800 RVA: 0x0002013C File Offset: 0x0001E33C
		// (set) Token: 0x06000709 RID: 1801 RVA: 0x00020154 File Offset: 0x0001E354
		public GUIContent content
		{
			get
			{
				return this.m_Content;
			}
			set
			{
				this.m_Content = value;
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x0600070A RID: 1802 RVA: 0x00020160 File Offset: 0x0001E360
		// (set) Token: 0x0600070B RID: 1803 RVA: 0x00020178 File Offset: 0x0001E378
		public TextEditor.DblClickSnapping doubleClickSnapping
		{
			get
			{
				return this.m_DblClickSnap;
			}
			set
			{
				this.m_DblClickSnap = value;
			}
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x0002018C File Offset: 0x0001E38C
		public bool IsOverSelection(Vector2 cursorPosition)
		{
			int cursorStringIndex = this.style.GetCursorStringIndex(this.localPosition, this.m_Content, cursorPosition + this.scrollOffset);
			return cursorStringIndex < Mathf.Max(this.cursorIndex, this.selectIndex) && cursorStringIndex > Mathf.Min(this.cursorIndex, this.selectIndex);
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x000201ED File Offset: 0x0001E3ED
		public void Undo()
		{
			this.m_Content.text = this.oldText;
			this.cursorIndex = this.oldPos;
			this.selectIndex = this.oldSelectPos;
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x0002021C File Offset: 0x0001E41C
		public Il2CppStructArray<Rect> GetHyperlinksRect()
		{
			return this.style.Internal_GetHyperlinksRect(this.localPosition, this.m_Content);
		}

		// Token: 0x040003C6 RID: 966
		private static readonly IntPtr NativeFieldInfoPtr_keyboardOnScreen;

		// Token: 0x040003C7 RID: 967
		private static readonly IntPtr NativeFieldInfoPtr_controlID;

		// Token: 0x040003C8 RID: 968
		private static readonly IntPtr NativeFieldInfoPtr_style;

		// Token: 0x040003C9 RID: 969
		private static readonly IntPtr NativeFieldInfoPtr_multiline;

		// Token: 0x040003CA RID: 970
		private static readonly IntPtr NativeFieldInfoPtr_hasHorizontalCursorPos;

		// Token: 0x040003CB RID: 971
		private static readonly IntPtr NativeFieldInfoPtr_isPasswordField;

		// Token: 0x040003CC RID: 972
		private static readonly IntPtr NativeFieldInfoPtr_m_HasFocus;

		// Token: 0x040003CD RID: 973
		private static readonly IntPtr NativeFieldInfoPtr_scrollOffset;

		// Token: 0x040003CE RID: 974
		private static readonly IntPtr NativeFieldInfoPtr_m_Content;

		// Token: 0x040003CF RID: 975
		private static readonly IntPtr NativeFieldInfoPtr_m_Position;

		// Token: 0x040003D0 RID: 976
		private static readonly IntPtr NativeFieldInfoPtr_m_CursorIndex;

		// Token: 0x040003D1 RID: 977
		private static readonly IntPtr NativeFieldInfoPtr_m_SelectIndex;

		// Token: 0x040003D2 RID: 978
		private static readonly IntPtr NativeFieldInfoPtr_m_RevealCursor;

		// Token: 0x040003D3 RID: 979
		private static readonly IntPtr NativeFieldInfoPtr_graphicalCursorPos;

		// Token: 0x040003D4 RID: 980
		private static readonly IntPtr NativeFieldInfoPtr_graphicalSelectCursorPos;

		// Token: 0x040003D5 RID: 981
		private static readonly IntPtr NativeFieldInfoPtr_m_MouseDragSelectsWholeWords;

		// Token: 0x040003D6 RID: 982
		private static readonly IntPtr NativeFieldInfoPtr_m_DblClickInitPos;

		// Token: 0x040003D7 RID: 983
		private static readonly IntPtr NativeFieldInfoPtr_m_DblClickSnap;

		// Token: 0x040003D8 RID: 984
		private static readonly IntPtr NativeFieldInfoPtr_m_bJustSelected;

		// Token: 0x040003D9 RID: 985
		private static readonly IntPtr NativeFieldInfoPtr_m_iAltCursorPos;

		// Token: 0x040003DA RID: 986
		private static readonly IntPtr NativeFieldInfoPtr_oldText;

		// Token: 0x040003DB RID: 987
		private static readonly IntPtr NativeFieldInfoPtr_oldPos;

		// Token: 0x040003DC RID: 988
		private static readonly IntPtr NativeFieldInfoPtr_oldSelectPos;

		// Token: 0x040003DD RID: 989
		private static readonly IntPtr NativeFieldInfoPtr_s_Keyactions;

		// Token: 0x040003DE RID: 990
		private static readonly IntPtr NativeMethodInfoPtr_get_text_Public_get_String_0;

		// Token: 0x040003DF RID: 991
		private static readonly IntPtr NativeMethodInfoPtr_set_text_Public_set_Void_String_0;

		// Token: 0x040003E0 RID: 992
		private static readonly IntPtr NativeMethodInfoPtr_get_position_Public_get_Rect_0;

		// Token: 0x040003E1 RID: 993
		private static readonly IntPtr NativeMethodInfoPtr_set_position_Public_set_Void_Rect_0;

		// Token: 0x040003E2 RID: 994
		private static readonly IntPtr NativeMethodInfoPtr_get_localPosition_Internal_Virtual_New_get_Rect_0;

		// Token: 0x040003E3 RID: 995
		private static readonly IntPtr NativeMethodInfoPtr_get_cursorIndex_Public_get_Int32_0;

		// Token: 0x040003E4 RID: 996
		private static readonly IntPtr NativeMethodInfoPtr_set_cursorIndex_Public_set_Void_Int32_0;

		// Token: 0x040003E5 RID: 997
		private static readonly IntPtr NativeMethodInfoPtr_get_selectIndex_Public_get_Int32_0;

		// Token: 0x040003E6 RID: 998
		private static readonly IntPtr NativeMethodInfoPtr_set_selectIndex_Public_set_Void_Int32_0;

		// Token: 0x040003E7 RID: 999
		private static readonly IntPtr NativeMethodInfoPtr_ClearCursorPos_Private_Void_0;

		// Token: 0x040003E8 RID: 1000
		private static readonly IntPtr NativeMethodInfoPtr_get_altCursorPosition_Public_get_Int32_0;

		// Token: 0x040003E9 RID: 1001
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040003EA RID: 1002
		private static readonly IntPtr NativeMethodInfoPtr_OnFocus_Public_Void_0;

		// Token: 0x040003EB RID: 1003
		private static readonly IntPtr NativeMethodInfoPtr_OnLostFocus_Public_Void_0;

		// Token: 0x040003EC RID: 1004
		private static readonly IntPtr NativeMethodInfoPtr_GrabGraphicalCursorPos_Private_Void_0;

		// Token: 0x040003ED RID: 1005
		private static readonly IntPtr NativeMethodInfoPtr_HandleKeyEvent_Public_Boolean_Event_0;

		// Token: 0x040003EE RID: 1006
		private static readonly IntPtr NativeMethodInfoPtr_HandleKeyEvent_Internal_Boolean_Event_Boolean_0;

		// Token: 0x040003EF RID: 1007
		private static readonly IntPtr NativeMethodInfoPtr_DeleteLineBack_Public_Boolean_0;

		// Token: 0x040003F0 RID: 1008
		private static readonly IntPtr NativeMethodInfoPtr_DeleteWordBack_Public_Boolean_0;

		// Token: 0x040003F1 RID: 1009
		private static readonly IntPtr NativeMethodInfoPtr_DeleteWordForward_Public_Boolean_0;

		// Token: 0x040003F2 RID: 1010
		private static readonly IntPtr NativeMethodInfoPtr_Delete_Public_Boolean_0;

		// Token: 0x040003F3 RID: 1011
		private static readonly IntPtr NativeMethodInfoPtr_CanPaste_Public_Boolean_0;

		// Token: 0x040003F4 RID: 1012
		private static readonly IntPtr NativeMethodInfoPtr_Backspace_Public_Boolean_0;

		// Token: 0x040003F5 RID: 1013
		private static readonly IntPtr NativeMethodInfoPtr_SelectAll_Public_Void_0;

		// Token: 0x040003F6 RID: 1014
		private static readonly IntPtr NativeMethodInfoPtr_SelectNone_Public_Void_0;

		// Token: 0x040003F7 RID: 1015
		private static readonly IntPtr NativeMethodInfoPtr_get_hasSelection_Public_get_Boolean_0;

		// Token: 0x040003F8 RID: 1016
		private static readonly IntPtr NativeMethodInfoPtr_get_SelectedText_Public_get_String_0;

		// Token: 0x040003F9 RID: 1017
		private static readonly IntPtr NativeMethodInfoPtr_DeleteSelection_Public_Boolean_0;

		// Token: 0x040003FA RID: 1018
		private static readonly IntPtr NativeMethodInfoPtr_ReplaceSelection_Public_Void_String_0;

		// Token: 0x040003FB RID: 1019
		private static readonly IntPtr NativeMethodInfoPtr_Insert_Public_Void_Char_0;

		// Token: 0x040003FC RID: 1020
		private static readonly IntPtr NativeMethodInfoPtr_MoveSelectionToAltCursor_Public_Void_0;

		// Token: 0x040003FD RID: 1021
		private static readonly IntPtr NativeMethodInfoPtr_MoveRight_Public_Void_0;

		// Token: 0x040003FE RID: 1022
		private static readonly IntPtr NativeMethodInfoPtr_MoveLeft_Public_Void_0;

		// Token: 0x040003FF RID: 1023
		private static readonly IntPtr NativeMethodInfoPtr_MoveUp_Public_Void_0;

		// Token: 0x04000400 RID: 1024
		private static readonly IntPtr NativeMethodInfoPtr_MoveDown_Public_Void_0;

		// Token: 0x04000401 RID: 1025
		private static readonly IntPtr NativeMethodInfoPtr_MoveLineStart_Public_Void_0;

		// Token: 0x04000402 RID: 1026
		private static readonly IntPtr NativeMethodInfoPtr_MoveLineEnd_Public_Void_0;

		// Token: 0x04000403 RID: 1027
		private static readonly IntPtr NativeMethodInfoPtr_MoveGraphicalLineStart_Public_Void_0;

		// Token: 0x04000404 RID: 1028
		private static readonly IntPtr NativeMethodInfoPtr_MoveGraphicalLineEnd_Public_Void_0;

		// Token: 0x04000405 RID: 1029
		private static readonly IntPtr NativeMethodInfoPtr_MoveTextStart_Public_Void_0;

		// Token: 0x04000406 RID: 1030
		private static readonly IntPtr NativeMethodInfoPtr_MoveTextEnd_Public_Void_0;

		// Token: 0x04000407 RID: 1031
		private static readonly IntPtr NativeMethodInfoPtr_IndexOfEndOfLine_Private_Int32_Int32_0;

		// Token: 0x04000408 RID: 1032
		private static readonly IntPtr NativeMethodInfoPtr_MoveParagraphForward_Public_Void_0;

		// Token: 0x04000409 RID: 1033
		private static readonly IntPtr NativeMethodInfoPtr_MoveParagraphBackward_Public_Void_0;

		// Token: 0x0400040A RID: 1034
		private static readonly IntPtr NativeMethodInfoPtr_MoveCursorToPosition_Public_Void_Vector2_0;

		// Token: 0x0400040B RID: 1035
		private static readonly IntPtr NativeMethodInfoPtr_MoveCursorToPosition_Internal_FamOrAssem_Void_Vector2_Boolean_0;

		// Token: 0x0400040C RID: 1036
		private static readonly IntPtr NativeMethodInfoPtr_MoveAltCursorToPosition_Public_Void_Vector2_0;

		// Token: 0x0400040D RID: 1037
		private static readonly IntPtr NativeMethodInfoPtr_SelectToPosition_Public_Void_Vector2_0;

		// Token: 0x0400040E RID: 1038
		private static readonly IntPtr NativeMethodInfoPtr_SelectLeft_Public_Void_0;

		// Token: 0x0400040F RID: 1039
		private static readonly IntPtr NativeMethodInfoPtr_SelectRight_Public_Void_0;

		// Token: 0x04000410 RID: 1040
		private static readonly IntPtr NativeMethodInfoPtr_SelectUp_Public_Void_0;

		// Token: 0x04000411 RID: 1041
		private static readonly IntPtr NativeMethodInfoPtr_SelectDown_Public_Void_0;

		// Token: 0x04000412 RID: 1042
		private static readonly IntPtr NativeMethodInfoPtr_SelectTextEnd_Public_Void_0;

		// Token: 0x04000413 RID: 1043
		private static readonly IntPtr NativeMethodInfoPtr_SelectTextStart_Public_Void_0;

		// Token: 0x04000414 RID: 1044
		private static readonly IntPtr NativeMethodInfoPtr_MouseDragSelectsWholeWords_Public_Void_Boolean_0;

		// Token: 0x04000415 RID: 1045
		private static readonly IntPtr NativeMethodInfoPtr_DblClickSnap_Public_Void_DblClickSnapping_0;

		// Token: 0x04000416 RID: 1046
		private static readonly IntPtr NativeMethodInfoPtr_GetGraphicalLineStart_Private_Int32_Int32_0;

		// Token: 0x04000417 RID: 1047
		private static readonly IntPtr NativeMethodInfoPtr_GetGraphicalLineEnd_Private_Int32_Int32_0;

		// Token: 0x04000418 RID: 1048
		private static readonly IntPtr NativeMethodInfoPtr_FindNextSeperator_Private_Int32_Int32_0;

		// Token: 0x04000419 RID: 1049
		private static readonly IntPtr NativeMethodInfoPtr_FindPrevSeperator_Private_Int32_Int32_0;

		// Token: 0x0400041A RID: 1050
		private static readonly IntPtr NativeMethodInfoPtr_MoveWordRight_Public_Void_0;

		// Token: 0x0400041B RID: 1051
		private static readonly IntPtr NativeMethodInfoPtr_MoveToStartOfNextWord_Public_Void_0;

		// Token: 0x0400041C RID: 1052
		private static readonly IntPtr NativeMethodInfoPtr_MoveToEndOfPreviousWord_Public_Void_0;

		// Token: 0x0400041D RID: 1053
		private static readonly IntPtr NativeMethodInfoPtr_SelectToStartOfNextWord_Public_Void_0;

		// Token: 0x0400041E RID: 1054
		private static readonly IntPtr NativeMethodInfoPtr_SelectToEndOfPreviousWord_Public_Void_0;

		// Token: 0x0400041F RID: 1055
		private static readonly IntPtr NativeMethodInfoPtr_ClassifyChar_Private_CharacterType_Int32_0;

		// Token: 0x04000420 RID: 1056
		private static readonly IntPtr NativeMethodInfoPtr_FindStartOfNextWord_Public_Int32_Int32_0;

		// Token: 0x04000421 RID: 1057
		private static readonly IntPtr NativeMethodInfoPtr_FindEndOfPreviousWord_Private_Int32_Int32_0;

		// Token: 0x04000422 RID: 1058
		private static readonly IntPtr NativeMethodInfoPtr_MoveWordLeft_Public_Void_0;

		// Token: 0x04000423 RID: 1059
		private static readonly IntPtr NativeMethodInfoPtr_SelectWordRight_Public_Void_0;

		// Token: 0x04000424 RID: 1060
		private static readonly IntPtr NativeMethodInfoPtr_SelectWordLeft_Public_Void_0;

		// Token: 0x04000425 RID: 1061
		private static readonly IntPtr NativeMethodInfoPtr_ExpandSelectGraphicalLineStart_Public_Void_0;

		// Token: 0x04000426 RID: 1062
		private static readonly IntPtr NativeMethodInfoPtr_ExpandSelectGraphicalLineEnd_Public_Void_0;

		// Token: 0x04000427 RID: 1063
		private static readonly IntPtr NativeMethodInfoPtr_SelectGraphicalLineStart_Public_Void_0;

		// Token: 0x04000428 RID: 1064
		private static readonly IntPtr NativeMethodInfoPtr_SelectGraphicalLineEnd_Public_Void_0;

		// Token: 0x04000429 RID: 1065
		private static readonly IntPtr NativeMethodInfoPtr_SelectParagraphForward_Public_Void_0;

		// Token: 0x0400042A RID: 1066
		private static readonly IntPtr NativeMethodInfoPtr_SelectParagraphBackward_Public_Void_0;

		// Token: 0x0400042B RID: 1067
		private static readonly IntPtr NativeMethodInfoPtr_SelectCurrentWord_Public_Void_0;

		// Token: 0x0400042C RID: 1068
		private static readonly IntPtr NativeMethodInfoPtr_FindEndOfClassification_Private_Int32_Int32_Direction_0;

		// Token: 0x0400042D RID: 1069
		private static readonly IntPtr NativeMethodInfoPtr_SelectCurrentParagraph_Public_Void_0;

		// Token: 0x0400042E RID: 1070
		private static readonly IntPtr NativeMethodInfoPtr_UpdateScrollOffsetIfNeeded_Public_Void_Event_0;

		// Token: 0x0400042F RID: 1071
		private static readonly IntPtr NativeMethodInfoPtr_UpdateScrollOffset_Internal_Void_0;

		// Token: 0x04000430 RID: 1072
		private static readonly IntPtr NativeMethodInfoPtr_DrawCursor_Public_Void_String_0;

		// Token: 0x04000431 RID: 1073
		private static readonly IntPtr NativeMethodInfoPtr_PerformOperation_Private_Boolean_TextEditOp_Boolean_0;

		// Token: 0x04000432 RID: 1074
		private static readonly IntPtr NativeMethodInfoPtr_SaveBackup_Public_Void_0;

		// Token: 0x04000433 RID: 1075
		private static readonly IntPtr NativeMethodInfoPtr_Cut_Public_Boolean_0;

		// Token: 0x04000434 RID: 1076
		private static readonly IntPtr NativeMethodInfoPtr_Copy_Public_Void_0;

		// Token: 0x04000435 RID: 1077
		private static readonly IntPtr NativeMethodInfoPtr_ReplaceNewlinesWithSpaces_Private_Static_String_String_0;

		// Token: 0x04000436 RID: 1078
		private static readonly IntPtr NativeMethodInfoPtr_Paste_Public_Boolean_0;

		// Token: 0x04000437 RID: 1079
		private static readonly IntPtr NativeMethodInfoPtr_MapKey_Private_Static_Void_String_TextEditOp_0;

		// Token: 0x04000438 RID: 1080
		private static readonly IntPtr NativeMethodInfoPtr_InitKeyActions_Private_Void_0;

		// Token: 0x04000439 RID: 1081
		private static readonly IntPtr NativeMethodInfoPtr_DetectFocusChange_Public_Void_0;

		// Token: 0x0400043A RID: 1082
		private static readonly IntPtr NativeMethodInfoPtr_OnDetectFocusChange_Internal_Virtual_New_Void_0;

		// Token: 0x0400043B RID: 1083
		private static readonly IntPtr NativeMethodInfoPtr_OnCursorIndexChange_Internal_Virtual_New_Void_0;

		// Token: 0x0400043C RID: 1084
		private static readonly IntPtr NativeMethodInfoPtr_OnSelectIndexChange_Internal_Virtual_New_Void_0;

		// Token: 0x0400043D RID: 1085
		private static readonly IntPtr NativeMethodInfoPtr_ClampTextIndex_Private_Void_byref_Int32_0;

		// Token: 0x0400043E RID: 1086
		private static readonly IntPtr NativeMethodInfoPtr_EnsureValidCodePointIndex_Private_Void_byref_Int32_0;

		// Token: 0x0400043F RID: 1087
		private static readonly IntPtr NativeMethodInfoPtr_IsValidCodePointIndex_Private_Boolean_Int32_0;

		// Token: 0x04000440 RID: 1088
		private static readonly IntPtr NativeMethodInfoPtr_PreviousCodePointIndex_Private_Int32_Int32_0;

		// Token: 0x04000441 RID: 1089
		private static readonly IntPtr NativeMethodInfoPtr_NextCodePointIndex_Private_Int32_Int32_0;

		// Token: 0x02000078 RID: 120
		public enum DblClickSnapping : byte
		{
			// Token: 0x04000443 RID: 1091
			EnumValue0,
			// Token: 0x04000444 RID: 1092
			EnumValue1
		}

		// Token: 0x02000079 RID: 121
		public enum CharacterType
		{
			// Token: 0x04000446 RID: 1094
			LetterLike,
			// Token: 0x04000447 RID: 1095
			Symbol,
			// Token: 0x04000448 RID: 1096
			Symbol2,
			// Token: 0x04000449 RID: 1097
			WhiteSpace
		}

		// Token: 0x0200007A RID: 122
		public enum Direction
		{
			// Token: 0x0400044B RID: 1099
			Forward,
			// Token: 0x0400044C RID: 1100
			Backward
		}

		// Token: 0x0200007B RID: 123
		public enum TextEditOp
		{
			// Token: 0x0400044E RID: 1102
			MoveLeft,
			// Token: 0x0400044F RID: 1103
			MoveRight,
			// Token: 0x04000450 RID: 1104
			MoveUp,
			// Token: 0x04000451 RID: 1105
			MoveDown,
			// Token: 0x04000452 RID: 1106
			MoveLineStart,
			// Token: 0x04000453 RID: 1107
			MoveLineEnd,
			// Token: 0x04000454 RID: 1108
			MoveTextStart,
			// Token: 0x04000455 RID: 1109
			MoveTextEnd,
			// Token: 0x04000456 RID: 1110
			MovePageUp,
			// Token: 0x04000457 RID: 1111
			MovePageDown,
			// Token: 0x04000458 RID: 1112
			MoveGraphicalLineStart,
			// Token: 0x04000459 RID: 1113
			MoveGraphicalLineEnd,
			// Token: 0x0400045A RID: 1114
			MoveWordLeft,
			// Token: 0x0400045B RID: 1115
			MoveWordRight,
			// Token: 0x0400045C RID: 1116
			MoveParagraphForward,
			// Token: 0x0400045D RID: 1117
			MoveParagraphBackward,
			// Token: 0x0400045E RID: 1118
			MoveToStartOfNextWord,
			// Token: 0x0400045F RID: 1119
			MoveToEndOfPreviousWord,
			// Token: 0x04000460 RID: 1120
			SelectLeft,
			// Token: 0x04000461 RID: 1121
			SelectRight,
			// Token: 0x04000462 RID: 1122
			SelectUp,
			// Token: 0x04000463 RID: 1123
			SelectDown,
			// Token: 0x04000464 RID: 1124
			SelectTextStart,
			// Token: 0x04000465 RID: 1125
			SelectTextEnd,
			// Token: 0x04000466 RID: 1126
			SelectPageUp,
			// Token: 0x04000467 RID: 1127
			SelectPageDown,
			// Token: 0x04000468 RID: 1128
			ExpandSelectGraphicalLineStart,
			// Token: 0x04000469 RID: 1129
			ExpandSelectGraphicalLineEnd,
			// Token: 0x0400046A RID: 1130
			SelectGraphicalLineStart,
			// Token: 0x0400046B RID: 1131
			SelectGraphicalLineEnd,
			// Token: 0x0400046C RID: 1132
			SelectWordLeft,
			// Token: 0x0400046D RID: 1133
			SelectWordRight,
			// Token: 0x0400046E RID: 1134
			SelectToEndOfPreviousWord,
			// Token: 0x0400046F RID: 1135
			SelectToStartOfNextWord,
			// Token: 0x04000470 RID: 1136
			SelectParagraphBackward,
			// Token: 0x04000471 RID: 1137
			SelectParagraphForward,
			// Token: 0x04000472 RID: 1138
			Delete,
			// Token: 0x04000473 RID: 1139
			Backspace,
			// Token: 0x04000474 RID: 1140
			DeleteWordBack,
			// Token: 0x04000475 RID: 1141
			DeleteWordForward,
			// Token: 0x04000476 RID: 1142
			DeleteLineBack,
			// Token: 0x04000477 RID: 1143
			Cut,
			// Token: 0x04000478 RID: 1144
			Copy,
			// Token: 0x04000479 RID: 1145
			Paste,
			// Token: 0x0400047A RID: 1146
			SelectAll,
			// Token: 0x0400047B RID: 1147
			SelectNone,
			// Token: 0x0400047C RID: 1148
			ScrollStart,
			// Token: 0x0400047D RID: 1149
			ScrollEnd,
			// Token: 0x0400047E RID: 1150
			ScrollPageUp,
			// Token: 0x0400047F RID: 1151
			ScrollPageDown
		}
	}
}
