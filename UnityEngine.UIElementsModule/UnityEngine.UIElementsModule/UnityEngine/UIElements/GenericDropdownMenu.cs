using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000140 RID: 320
	public class GenericDropdownMenu : Object
	{
		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06001087 RID: 4231 RVA: 0x000523FC File Offset: 0x000505FC
		public unsafe VisualElement contentContainer
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 639864, XrefRangeEnd = 639879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericDropdownMenu.NativeMethodInfoPtr_get_contentContainer_Public_get_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
		}

		// Token: 0x06001088 RID: 4232 RVA: 0x00052454 File Offset: 0x00050654
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 639931, RefRangeEnd = 639932, XrefRangeStart = 639879, XrefRangeEnd = 639931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GenericDropdownMenu()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericDropdownMenu.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001089 RID: 4233 RVA: 0x000524A0 File Offset: 0x000506A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 639932, XrefRangeEnd = 640000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnAttachToPanel(AttachToPanelEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericDropdownMenu.NativeMethodInfoPtr_OnAttachToPanel_Private_Void_AttachToPanelEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600108A RID: 4234 RVA: 0x000524FC File Offset: 0x000506FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 640000, XrefRangeEnd = 640057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDetachFromPanel(DetachFromPanelEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericDropdownMenu.NativeMethodInfoPtr_OnDetachFromPanel_Private_Void_DetachFromPanelEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600108B RID: 4235 RVA: 0x00052558 File Offset: 0x00050758
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 640071, RefRangeEnd = 640075, XrefRangeStart = 640057, XrefRangeEnd = 640071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Hide()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericDropdownMenu.NativeMethodInfoPtr_Hide_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600108C RID: 4236 RVA: 0x0005259C File Offset: 0x0005079C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 640075, XrefRangeEnd = 640078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Apply(KeyboardNavigationOperation op, EventBase sourceEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref op;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sourceEvent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericDropdownMenu.NativeMethodInfoPtr_Apply_Private_Void_KeyboardNavigationOperation_EventBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600108D RID: 4237 RVA: 0x00052608 File Offset: 0x00050808
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 640083, RefRangeEnd = 640084, XrefRangeStart = 640078, XrefRangeEnd = 640083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Apply(KeyboardNavigationOperation op)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref op;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericDropdownMenu.NativeMethodInfoPtr_Apply_Private_Boolean_KeyboardNavigationOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600108E RID: 4238 RVA: 0x0005266C File Offset: 0x0005086C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 640084, XrefRangeEnd = 640101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPointerDown(PointerDownEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericDropdownMenu.NativeMethodInfoPtr_OnPointerDown_Private_Void_PointerDownEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600108F RID: 4239 RVA: 0x000526C8 File Offset: 0x000508C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 640101, XrefRangeEnd = 640118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPointerMove(PointerMoveEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericDropdownMenu.NativeMethodInfoPtr_OnPointerMove_Private_Void_PointerMoveEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001090 RID: 4240 RVA: 0x00052724 File Offset: 0x00050924
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 640118, XrefRangeEnd = 640133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPointerUp(PointerUpEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericDropdownMenu.NativeMethodInfoPtr_OnPointerUp_Private_Void_PointerUpEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001091 RID: 4241 RVA: 0x00052780 File Offset: 0x00050980
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 640133, XrefRangeEnd = 640141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnFocusOut(FocusOutEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericDropdownMenu.NativeMethodInfoPtr_OnFocusOut_Private_Void_FocusOutEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001092 RID: 4242 RVA: 0x000527DC File Offset: 0x000509DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 640141, XrefRangeEnd = 640142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnParentResized(GeometryChangedEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericDropdownMenu.NativeMethodInfoPtr_OnParentResized_Private_Void_GeometryChangedEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001093 RID: 4243 RVA: 0x00052838 File Offset: 0x00050A38
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 640151, RefRangeEnd = 640153, XrefRangeStart = 640142, XrefRangeEnd = 640151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateSelection(VisualElement target)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericDropdownMenu.NativeMethodInfoPtr_UpdateSelection_Private_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001094 RID: 4244 RVA: 0x00052894 File Offset: 0x00050A94
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 640166, RefRangeEnd = 640167, XrefRangeStart = 640153, XrefRangeEnd = 640166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ChangeSelectedIndex(int newIndex, int previousIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref newIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref previousIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericDropdownMenu.NativeMethodInfoPtr_ChangeSelectedIndex_Private_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001095 RID: 4245 RVA: 0x000528FC File Offset: 0x00050AFC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 640173, RefRangeEnd = 640176, XrefRangeStart = 640167, XrefRangeEnd = 640173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetSelectedIndex()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericDropdownMenu.NativeMethodInfoPtr_GetSelectedIndex_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001096 RID: 4246 RVA: 0x0005294C File Offset: 0x00050B4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 640176, XrefRangeEnd = 640178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void AddItem(string itemName, bool isChecked, Action action)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(itemName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isChecked;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(action);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericDropdownMenu.NativeMethodInfoPtr_AddItem_Public_Virtual_Final_New_Void_String_Boolean_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001097 RID: 4247 RVA: 0x000529D0 File Offset: 0x00050BD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 640178, XrefRangeEnd = 640189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void AddSeparator(string path)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericDropdownMenu.NativeMethodInfoPtr_AddSeparator_Public_Virtual_Final_New_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001098 RID: 4248 RVA: 0x00052A2C File Offset: 0x00050C2C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 640250, RefRangeEnd = 640251, XrefRangeStart = 640189, XrefRangeEnd = 640250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GenericDropdownMenu.MenuItem AddItem(string itemName, bool isChecked, bool isEnabled, Object data = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(itemName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isChecked;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isEnabled;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericDropdownMenu.NativeMethodInfoPtr_AddItem_Private_MenuItem_String_Boolean_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GenericDropdownMenu.MenuItem>(intPtr3) : null;
		}

		// Token: 0x06001099 RID: 4249 RVA: 0x00052AD8 File Offset: 0x00050CD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 640251, XrefRangeEnd = 640327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void DropDown(Rect position, VisualElement targetElement = null, bool anchored = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(targetElement);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref anchored;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericDropdownMenu.NativeMethodInfoPtr_DropDown_Public_Virtual_Final_New_Void_Rect_VisualElement_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600109A RID: 4250 RVA: 0x00052B58 File Offset: 0x00050D58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnTargetElementDetachFromPanel(DetachFromPanelEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericDropdownMenu.NativeMethodInfoPtr_OnTargetElementDetachFromPanel_Private_Void_DetachFromPanelEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600109B RID: 4251 RVA: 0x00052BB4 File Offset: 0x00050DB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 640327, XrefRangeEnd = 640328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnContainerGeometryChanged(GeometryChangedEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericDropdownMenu.NativeMethodInfoPtr_OnContainerGeometryChanged_Private_Void_GeometryChangedEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600109C RID: 4252 RVA: 0x00052C10 File Offset: 0x00050E10
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 640385, RefRangeEnd = 640387, XrefRangeStart = 640328, XrefRangeEnd = 640385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureVisibilityInParent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericDropdownMenu.NativeMethodInfoPtr_EnsureVisibilityInParent_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600109D RID: 4253 RVA: 0x00052C54 File Offset: 0x00050E54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 640387, XrefRangeEnd = 640393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _Apply_g__UpdateSelectionDown_27_0(int newIndex, ref GenericDropdownMenu.ValueTypeCompilerGeneratedNPrivateSealedGeInseUnique A_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref newIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(A_2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericDropdownMenu.NativeMethodInfoPtr__Apply_g__UpdateSelectionDown_27_0_Private_Void_Int32_byref_ValueTypeCompilerGeneratedNPrivateSealedGeInseUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600109E RID: 4254 RVA: 0x00052CC4 File Offset: 0x00050EC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 640393, XrefRangeEnd = 640396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _Apply_g__UpdateSelectionUp_27_1(int newIndex, ref GenericDropdownMenu.ValueTypeCompilerGeneratedNPrivateSealedGeInseUnique A_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref newIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(A_2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericDropdownMenu.NativeMethodInfoPtr__Apply_g__UpdateSelectionUp_27_1_Private_Void_Int32_byref_ValueTypeCompilerGeneratedNPrivateSealedGeInseUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600109F RID: 4255 RVA: 0x00052D34 File Offset: 0x00050F34
		// Note: this type is marked as 'beforefieldinit'.
		static GenericDropdownMenu()
		{
			Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "GenericDropdownMenu");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr);
			GenericDropdownMenu.NativeFieldInfoPtr_ussClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, "ussClassName");
			GenericDropdownMenu.NativeFieldInfoPtr_itemUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, "itemUssClassName");
			GenericDropdownMenu.NativeFieldInfoPtr_labelUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, "labelUssClassName");
			GenericDropdownMenu.NativeFieldInfoPtr_containerInnerUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, "containerInnerUssClassName");
			GenericDropdownMenu.NativeFieldInfoPtr_containerOuterUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, "containerOuterUssClassName");
			GenericDropdownMenu.NativeFieldInfoPtr_checkmarkUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, "checkmarkUssClassName");
			GenericDropdownMenu.NativeFieldInfoPtr_separatorUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, "separatorUssClassName");
			GenericDropdownMenu.NativeFieldInfoPtr_m_Items = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, "m_Items");
			GenericDropdownMenu.NativeFieldInfoPtr_m_MenuContainer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, "m_MenuContainer");
			GenericDropdownMenu.NativeFieldInfoPtr_m_OuterContainer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, "m_OuterContainer");
			GenericDropdownMenu.NativeFieldInfoPtr_m_ScrollView = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, "m_ScrollView");
			GenericDropdownMenu.NativeFieldInfoPtr_m_PanelRootVisualContainer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, "m_PanelRootVisualContainer");
			GenericDropdownMenu.NativeFieldInfoPtr_m_TargetElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, "m_TargetElement");
			GenericDropdownMenu.NativeFieldInfoPtr_m_DesiredRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, "m_DesiredRect");
			GenericDropdownMenu.NativeFieldInfoPtr_m_NavigationManipulator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, "m_NavigationManipulator");
			GenericDropdownMenu.NativeFieldInfoPtr_m_MousePosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, "m_MousePosition");
			GenericDropdownMenu.NativeMethodInfoPtr_get_contentContainer_Public_get_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, 100665307);
			GenericDropdownMenu.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, 100665308);
			GenericDropdownMenu.NativeMethodInfoPtr_OnAttachToPanel_Private_Void_AttachToPanelEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, 100665309);
			GenericDropdownMenu.NativeMethodInfoPtr_OnDetachFromPanel_Private_Void_DetachFromPanelEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, 100665310);
			GenericDropdownMenu.NativeMethodInfoPtr_Hide_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, 100665311);
			GenericDropdownMenu.NativeMethodInfoPtr_Apply_Private_Void_KeyboardNavigationOperation_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, 100665312);
			GenericDropdownMenu.NativeMethodInfoPtr_Apply_Private_Boolean_KeyboardNavigationOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, 100665313);
			GenericDropdownMenu.NativeMethodInfoPtr_OnPointerDown_Private_Void_PointerDownEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, 100665314);
			GenericDropdownMenu.NativeMethodInfoPtr_OnPointerMove_Private_Void_PointerMoveEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, 100665315);
			GenericDropdownMenu.NativeMethodInfoPtr_OnPointerUp_Private_Void_PointerUpEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, 100665316);
			GenericDropdownMenu.NativeMethodInfoPtr_OnFocusOut_Private_Void_FocusOutEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, 100665317);
			GenericDropdownMenu.NativeMethodInfoPtr_OnParentResized_Private_Void_GeometryChangedEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, 100665318);
			GenericDropdownMenu.NativeMethodInfoPtr_UpdateSelection_Private_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, 100665319);
			GenericDropdownMenu.NativeMethodInfoPtr_ChangeSelectedIndex_Private_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, 100665320);
			GenericDropdownMenu.NativeMethodInfoPtr_GetSelectedIndex_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, 100665321);
			GenericDropdownMenu.NativeMethodInfoPtr_AddItem_Public_Virtual_Final_New_Void_String_Boolean_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, 100665322);
			GenericDropdownMenu.NativeMethodInfoPtr_AddSeparator_Public_Virtual_Final_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, 100665323);
			GenericDropdownMenu.NativeMethodInfoPtr_AddItem_Private_MenuItem_String_Boolean_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, 100665324);
			GenericDropdownMenu.NativeMethodInfoPtr_DropDown_Public_Virtual_Final_New_Void_Rect_VisualElement_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, 100665325);
			GenericDropdownMenu.NativeMethodInfoPtr_OnTargetElementDetachFromPanel_Private_Void_DetachFromPanelEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, 100665326);
			GenericDropdownMenu.NativeMethodInfoPtr_OnContainerGeometryChanged_Private_Void_GeometryChangedEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, 100665327);
			GenericDropdownMenu.NativeMethodInfoPtr_EnsureVisibilityInParent_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, 100665328);
			GenericDropdownMenu.NativeMethodInfoPtr__Apply_g__UpdateSelectionDown_27_0_Private_Void_Int32_byref_ValueTypeCompilerGeneratedNPrivateSealedGeInseUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, 100665330);
			GenericDropdownMenu.NativeMethodInfoPtr__Apply_g__UpdateSelectionUp_27_1_Private_Void_Int32_byref_ValueTypeCompilerGeneratedNPrivateSealedGeInseUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, 100665331);
		}

		// Token: 0x060010A0 RID: 4256 RVA: 0x000022B4 File Offset: 0x000004B4
		public GenericDropdownMenu(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x060010A1 RID: 4257 RVA: 0x00053084 File Offset: 0x00051284
		// (set) Token: 0x060010A2 RID: 4258 RVA: 0x000530A4 File Offset: 0x000512A4
		public unsafe static string ussClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GenericDropdownMenu.NativeFieldInfoPtr_ussClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GenericDropdownMenu.NativeFieldInfoPtr_ussClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x060010A3 RID: 4259 RVA: 0x000530BC File Offset: 0x000512BC
		// (set) Token: 0x060010A4 RID: 4260 RVA: 0x000530DC File Offset: 0x000512DC
		public unsafe static string itemUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GenericDropdownMenu.NativeFieldInfoPtr_itemUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GenericDropdownMenu.NativeFieldInfoPtr_itemUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x060010A5 RID: 4261 RVA: 0x000530F4 File Offset: 0x000512F4
		// (set) Token: 0x060010A6 RID: 4262 RVA: 0x00053114 File Offset: 0x00051314
		public unsafe static string labelUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GenericDropdownMenu.NativeFieldInfoPtr_labelUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GenericDropdownMenu.NativeFieldInfoPtr_labelUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x060010A7 RID: 4263 RVA: 0x0005312C File Offset: 0x0005132C
		// (set) Token: 0x060010A8 RID: 4264 RVA: 0x0005314C File Offset: 0x0005134C
		public unsafe static string containerInnerUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GenericDropdownMenu.NativeFieldInfoPtr_containerInnerUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GenericDropdownMenu.NativeFieldInfoPtr_containerInnerUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x060010A9 RID: 4265 RVA: 0x00053164 File Offset: 0x00051364
		// (set) Token: 0x060010AA RID: 4266 RVA: 0x00053184 File Offset: 0x00051384
		public unsafe static string containerOuterUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GenericDropdownMenu.NativeFieldInfoPtr_containerOuterUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GenericDropdownMenu.NativeFieldInfoPtr_containerOuterUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x060010AB RID: 4267 RVA: 0x0005319C File Offset: 0x0005139C
		// (set) Token: 0x060010AC RID: 4268 RVA: 0x000531BC File Offset: 0x000513BC
		public unsafe static string checkmarkUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GenericDropdownMenu.NativeFieldInfoPtr_checkmarkUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GenericDropdownMenu.NativeFieldInfoPtr_checkmarkUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x060010AD RID: 4269 RVA: 0x000531D4 File Offset: 0x000513D4
		// (set) Token: 0x060010AE RID: 4270 RVA: 0x000531F4 File Offset: 0x000513F4
		public unsafe static string separatorUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GenericDropdownMenu.NativeFieldInfoPtr_separatorUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GenericDropdownMenu.NativeFieldInfoPtr_separatorUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x060010AF RID: 4271 RVA: 0x0005320C File Offset: 0x0005140C
		// (set) Token: 0x060010B0 RID: 4272 RVA: 0x00053240 File Offset: 0x00051440
		public unsafe List<GenericDropdownMenu.MenuItem> m_Items
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericDropdownMenu.NativeFieldInfoPtr_m_Items);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<GenericDropdownMenu.MenuItem>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericDropdownMenu.NativeFieldInfoPtr_m_Items), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x060010B1 RID: 4273 RVA: 0x00053268 File Offset: 0x00051468
		// (set) Token: 0x060010B2 RID: 4274 RVA: 0x0005329C File Offset: 0x0005149C
		public unsafe VisualElement m_MenuContainer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericDropdownMenu.NativeFieldInfoPtr_m_MenuContainer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericDropdownMenu.NativeFieldInfoPtr_m_MenuContainer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x060010B3 RID: 4275 RVA: 0x000532C4 File Offset: 0x000514C4
		// (set) Token: 0x060010B4 RID: 4276 RVA: 0x000532F8 File Offset: 0x000514F8
		public unsafe VisualElement m_OuterContainer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericDropdownMenu.NativeFieldInfoPtr_m_OuterContainer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericDropdownMenu.NativeFieldInfoPtr_m_OuterContainer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x060010B5 RID: 4277 RVA: 0x00053320 File Offset: 0x00051520
		// (set) Token: 0x060010B6 RID: 4278 RVA: 0x00053354 File Offset: 0x00051554
		public unsafe ScrollView m_ScrollView
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericDropdownMenu.NativeFieldInfoPtr_m_ScrollView);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScrollView>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericDropdownMenu.NativeFieldInfoPtr_m_ScrollView), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x060010B7 RID: 4279 RVA: 0x0005337C File Offset: 0x0005157C
		// (set) Token: 0x060010B8 RID: 4280 RVA: 0x000533B0 File Offset: 0x000515B0
		public unsafe VisualElement m_PanelRootVisualContainer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericDropdownMenu.NativeFieldInfoPtr_m_PanelRootVisualContainer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericDropdownMenu.NativeFieldInfoPtr_m_PanelRootVisualContainer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x060010B9 RID: 4281 RVA: 0x000533D8 File Offset: 0x000515D8
		// (set) Token: 0x060010BA RID: 4282 RVA: 0x0005340C File Offset: 0x0005160C
		public unsafe VisualElement m_TargetElement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericDropdownMenu.NativeFieldInfoPtr_m_TargetElement);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericDropdownMenu.NativeFieldInfoPtr_m_TargetElement), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x060010BB RID: 4283 RVA: 0x00053434 File Offset: 0x00051634
		// (set) Token: 0x060010BC RID: 4284 RVA: 0x0005345C File Offset: 0x0005165C
		public unsafe Rect m_DesiredRect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericDropdownMenu.NativeFieldInfoPtr_m_DesiredRect);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericDropdownMenu.NativeFieldInfoPtr_m_DesiredRect)) = value;
			}
		}

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x060010BD RID: 4285 RVA: 0x00053480 File Offset: 0x00051680
		// (set) Token: 0x060010BE RID: 4286 RVA: 0x000534B4 File Offset: 0x000516B4
		public unsafe KeyboardNavigationManipulator m_NavigationManipulator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericDropdownMenu.NativeFieldInfoPtr_m_NavigationManipulator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<KeyboardNavigationManipulator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericDropdownMenu.NativeFieldInfoPtr_m_NavigationManipulator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x060010BF RID: 4287 RVA: 0x000534DC File Offset: 0x000516DC
		// (set) Token: 0x060010C0 RID: 4288 RVA: 0x00053504 File Offset: 0x00051704
		public unsafe Vector2 m_MousePosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericDropdownMenu.NativeFieldInfoPtr_m_MousePosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericDropdownMenu.NativeFieldInfoPtr_m_MousePosition)) = value;
			}
		}

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x060010C1 RID: 4289 RVA: 0x00053525 File Offset: 0x00051725
		public List<GenericDropdownMenu.MenuItem> items
		{
			get
			{
				return this.m_Items;
			}
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x060010C2 RID: 4290 RVA: 0x0005352D File Offset: 0x0005172D
		public VisualElement menuContainer
		{
			get
			{
				return this.m_MenuContainer;
			}
		}

		// Token: 0x060010C3 RID: 4291 RVA: 0x00053538 File Offset: 0x00051738
		public void AddItem(string itemName, bool isChecked, Action<Object> action, Object data)
		{
			GenericDropdownMenu.MenuItem menuItem = this.AddItem(itemName, isChecked, true, data);
			bool flag = menuItem != null;
			if (flag)
			{
				menuItem.actionUserData = action;
			}
		}

		// Token: 0x060010C4 RID: 4292 RVA: 0x00053563 File Offset: 0x00051763
		public void AddDisabledItem(string itemName, bool isChecked)
		{
			this.AddItem(itemName, isChecked, false, null);
		}

		// Token: 0x04000BCE RID: 3022
		private static readonly IntPtr NativeFieldInfoPtr_ussClassName;

		// Token: 0x04000BCF RID: 3023
		private static readonly IntPtr NativeFieldInfoPtr_itemUssClassName;

		// Token: 0x04000BD0 RID: 3024
		private static readonly IntPtr NativeFieldInfoPtr_labelUssClassName;

		// Token: 0x04000BD1 RID: 3025
		private static readonly IntPtr NativeFieldInfoPtr_containerInnerUssClassName;

		// Token: 0x04000BD2 RID: 3026
		private static readonly IntPtr NativeFieldInfoPtr_containerOuterUssClassName;

		// Token: 0x04000BD3 RID: 3027
		private static readonly IntPtr NativeFieldInfoPtr_checkmarkUssClassName;

		// Token: 0x04000BD4 RID: 3028
		private static readonly IntPtr NativeFieldInfoPtr_separatorUssClassName;

		// Token: 0x04000BD5 RID: 3029
		private static readonly IntPtr NativeFieldInfoPtr_m_Items;

		// Token: 0x04000BD6 RID: 3030
		private static readonly IntPtr NativeFieldInfoPtr_m_MenuContainer;

		// Token: 0x04000BD7 RID: 3031
		private static readonly IntPtr NativeFieldInfoPtr_m_OuterContainer;

		// Token: 0x04000BD8 RID: 3032
		private static readonly IntPtr NativeFieldInfoPtr_m_ScrollView;

		// Token: 0x04000BD9 RID: 3033
		private static readonly IntPtr NativeFieldInfoPtr_m_PanelRootVisualContainer;

		// Token: 0x04000BDA RID: 3034
		private static readonly IntPtr NativeFieldInfoPtr_m_TargetElement;

		// Token: 0x04000BDB RID: 3035
		private static readonly IntPtr NativeFieldInfoPtr_m_DesiredRect;

		// Token: 0x04000BDC RID: 3036
		private static readonly IntPtr NativeFieldInfoPtr_m_NavigationManipulator;

		// Token: 0x04000BDD RID: 3037
		private static readonly IntPtr NativeFieldInfoPtr_m_MousePosition;

		// Token: 0x04000BDE RID: 3038
		private static readonly IntPtr NativeMethodInfoPtr_get_contentContainer_Public_get_VisualElement_0;

		// Token: 0x04000BDF RID: 3039
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000BE0 RID: 3040
		private static readonly IntPtr NativeMethodInfoPtr_OnAttachToPanel_Private_Void_AttachToPanelEvent_0;

		// Token: 0x04000BE1 RID: 3041
		private static readonly IntPtr NativeMethodInfoPtr_OnDetachFromPanel_Private_Void_DetachFromPanelEvent_0;

		// Token: 0x04000BE2 RID: 3042
		private static readonly IntPtr NativeMethodInfoPtr_Hide_Private_Void_0;

		// Token: 0x04000BE3 RID: 3043
		private static readonly IntPtr NativeMethodInfoPtr_Apply_Private_Void_KeyboardNavigationOperation_EventBase_0;

		// Token: 0x04000BE4 RID: 3044
		private static readonly IntPtr NativeMethodInfoPtr_Apply_Private_Boolean_KeyboardNavigationOperation_0;

		// Token: 0x04000BE5 RID: 3045
		private static readonly IntPtr NativeMethodInfoPtr_OnPointerDown_Private_Void_PointerDownEvent_0;

		// Token: 0x04000BE6 RID: 3046
		private static readonly IntPtr NativeMethodInfoPtr_OnPointerMove_Private_Void_PointerMoveEvent_0;

		// Token: 0x04000BE7 RID: 3047
		private static readonly IntPtr NativeMethodInfoPtr_OnPointerUp_Private_Void_PointerUpEvent_0;

		// Token: 0x04000BE8 RID: 3048
		private static readonly IntPtr NativeMethodInfoPtr_OnFocusOut_Private_Void_FocusOutEvent_0;

		// Token: 0x04000BE9 RID: 3049
		private static readonly IntPtr NativeMethodInfoPtr_OnParentResized_Private_Void_GeometryChangedEvent_0;

		// Token: 0x04000BEA RID: 3050
		private static readonly IntPtr NativeMethodInfoPtr_UpdateSelection_Private_Void_VisualElement_0;

		// Token: 0x04000BEB RID: 3051
		private static readonly IntPtr NativeMethodInfoPtr_ChangeSelectedIndex_Private_Void_Int32_Int32_0;

		// Token: 0x04000BEC RID: 3052
		private static readonly IntPtr NativeMethodInfoPtr_GetSelectedIndex_Private_Int32_0;

		// Token: 0x04000BED RID: 3053
		private static readonly IntPtr NativeMethodInfoPtr_AddItem_Public_Virtual_Final_New_Void_String_Boolean_Action_0;

		// Token: 0x04000BEE RID: 3054
		private static readonly IntPtr NativeMethodInfoPtr_AddSeparator_Public_Virtual_Final_New_Void_String_0;

		// Token: 0x04000BEF RID: 3055
		private static readonly IntPtr NativeMethodInfoPtr_AddItem_Private_MenuItem_String_Boolean_Boolean_Object_0;

		// Token: 0x04000BF0 RID: 3056
		private static readonly IntPtr NativeMethodInfoPtr_DropDown_Public_Virtual_Final_New_Void_Rect_VisualElement_Boolean_0;

		// Token: 0x04000BF1 RID: 3057
		private static readonly IntPtr NativeMethodInfoPtr_OnTargetElementDetachFromPanel_Private_Void_DetachFromPanelEvent_0;

		// Token: 0x04000BF2 RID: 3058
		private static readonly IntPtr NativeMethodInfoPtr_OnContainerGeometryChanged_Private_Void_GeometryChangedEvent_0;

		// Token: 0x04000BF3 RID: 3059
		private static readonly IntPtr NativeMethodInfoPtr_EnsureVisibilityInParent_Private_Void_0;

		// Token: 0x04000BF4 RID: 3060
		private static readonly IntPtr NativeMethodInfoPtr__Apply_g__UpdateSelectionDown_27_0_Private_Void_Int32_byref_ValueTypeCompilerGeneratedNPrivateSealedGeInseUnique_0;

		// Token: 0x04000BF5 RID: 3061
		private static readonly IntPtr NativeMethodInfoPtr__Apply_g__UpdateSelectionUp_27_1_Private_Void_Int32_byref_ValueTypeCompilerGeneratedNPrivateSealedGeInseUnique_0;

		// Token: 0x02000141 RID: 321
		public class MenuItem : Object
		{
			// Token: 0x060010C5 RID: 4293 RVA: 0x00053574 File Offset: 0x00051774
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MenuItem()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GenericDropdownMenu.MenuItem>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericDropdownMenu.MenuItem.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060010C6 RID: 4294 RVA: 0x000535C0 File Offset: 0x000517C0
			// Note: this type is marked as 'beforefieldinit'.
			static MenuItem()
			{
				Il2CppClassPointerStore<GenericDropdownMenu.MenuItem>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, "MenuItem");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GenericDropdownMenu.MenuItem>.NativeClassPtr);
				GenericDropdownMenu.MenuItem.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericDropdownMenu.MenuItem>.NativeClassPtr, "name");
				GenericDropdownMenu.MenuItem.NativeFieldInfoPtr_element = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericDropdownMenu.MenuItem>.NativeClassPtr, "element");
				GenericDropdownMenu.MenuItem.NativeFieldInfoPtr_action = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericDropdownMenu.MenuItem>.NativeClassPtr, "action");
				GenericDropdownMenu.MenuItem.NativeFieldInfoPtr_actionUserData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericDropdownMenu.MenuItem>.NativeClassPtr, "actionUserData");
				GenericDropdownMenu.MenuItem.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericDropdownMenu.MenuItem>.NativeClassPtr, 100665332);
			}

			// Token: 0x060010C7 RID: 4295 RVA: 0x000022B4 File Offset: 0x000004B4
			public MenuItem(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004E6 RID: 1254
			// (get) Token: 0x060010C8 RID: 4296 RVA: 0x00053650 File Offset: 0x00051850
			// (set) Token: 0x060010C9 RID: 4297 RVA: 0x00053679 File Offset: 0x00051879
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericDropdownMenu.MenuItem.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericDropdownMenu.MenuItem.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170004E7 RID: 1255
			// (get) Token: 0x060010CA RID: 4298 RVA: 0x000536A0 File Offset: 0x000518A0
			// (set) Token: 0x060010CB RID: 4299 RVA: 0x000536D4 File Offset: 0x000518D4
			public unsafe VisualElement element
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericDropdownMenu.MenuItem.NativeFieldInfoPtr_element);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericDropdownMenu.MenuItem.NativeFieldInfoPtr_element), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004E8 RID: 1256
			// (get) Token: 0x060010CC RID: 4300 RVA: 0x000536FC File Offset: 0x000518FC
			// (set) Token: 0x060010CD RID: 4301 RVA: 0x00053730 File Offset: 0x00051930
			public unsafe Action action
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericDropdownMenu.MenuItem.NativeFieldInfoPtr_action);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericDropdownMenu.MenuItem.NativeFieldInfoPtr_action), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004E9 RID: 1257
			// (get) Token: 0x060010CE RID: 4302 RVA: 0x00053758 File Offset: 0x00051958
			// (set) Token: 0x060010CF RID: 4303 RVA: 0x0005378C File Offset: 0x0005198C
			public unsafe Action<Object> actionUserData
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericDropdownMenu.MenuItem.NativeFieldInfoPtr_actionUserData);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericDropdownMenu.MenuItem.NativeFieldInfoPtr_actionUserData), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000BF6 RID: 3062
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x04000BF7 RID: 3063
			private static readonly IntPtr NativeFieldInfoPtr_element;

			// Token: 0x04000BF8 RID: 3064
			private static readonly IntPtr NativeFieldInfoPtr_action;

			// Token: 0x04000BF9 RID: 3065
			private static readonly IntPtr NativeFieldInfoPtr_actionUserData;

			// Token: 0x04000BFA RID: 3066
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000142 RID: 322
		[ObfuscatedName("UnityEngine.UIElements.GenericDropdownMenu/<>c__DisplayClass27_0")]
		public sealed class ValueTypeCompilerGeneratedNPrivateSealedGeInseUnique : ValueType
		{
			// Token: 0x060010D0 RID: 4304 RVA: 0x000537B4 File Offset: 0x000519B4
			// Note: this type is marked as 'beforefieldinit'.
			static ValueTypeCompilerGeneratedNPrivateSealedGeInseUnique()
			{
				Il2CppClassPointerStore<GenericDropdownMenu.ValueTypeCompilerGeneratedNPrivateSealedGeInseUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GenericDropdownMenu>.NativeClassPtr, "<>c__DisplayClass27_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GenericDropdownMenu.ValueTypeCompilerGeneratedNPrivateSealedGeInseUnique>.NativeClassPtr);
				GenericDropdownMenu.ValueTypeCompilerGeneratedNPrivateSealedGeInseUnique.NativeFieldInfoPtr_field_Public_GenericDropdownMenu_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericDropdownMenu.ValueTypeCompilerGeneratedNPrivateSealedGeInseUnique>.NativeClassPtr, "<>4__this");
				GenericDropdownMenu.ValueTypeCompilerGeneratedNPrivateSealedGeInseUnique.NativeFieldInfoPtr_selectedIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericDropdownMenu.ValueTypeCompilerGeneratedNPrivateSealedGeInseUnique>.NativeClassPtr, "selectedIndex");
			}

			// Token: 0x060010D1 RID: 4305 RVA: 0x0000679C File Offset: 0x0000499C
			public ValueTypeCompilerGeneratedNPrivateSealedGeInseUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060010D2 RID: 4306 RVA: 0x00053807 File Offset: 0x00051A07
			public ValueTypeCompilerGeneratedNPrivateSealedGeInseUnique()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GenericDropdownMenu.ValueTypeCompilerGeneratedNPrivateSealedGeInseUnique>.NativeClassPtr))
			{
			}

			// Token: 0x170004EA RID: 1258
			// (get) Token: 0x060010D3 RID: 4307 RVA: 0x0005381C File Offset: 0x00051A1C
			// (set) Token: 0x060010D4 RID: 4308 RVA: 0x00053850 File Offset: 0x00051A50
			public unsafe GenericDropdownMenu field_Public_GenericDropdownMenu_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericDropdownMenu.ValueTypeCompilerGeneratedNPrivateSealedGeInseUnique.NativeFieldInfoPtr_field_Public_GenericDropdownMenu_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GenericDropdownMenu>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericDropdownMenu.ValueTypeCompilerGeneratedNPrivateSealedGeInseUnique.NativeFieldInfoPtr_field_Public_GenericDropdownMenu_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004EB RID: 1259
			// (get) Token: 0x060010D5 RID: 4309 RVA: 0x00053878 File Offset: 0x00051A78
			// (set) Token: 0x060010D6 RID: 4310 RVA: 0x000538A0 File Offset: 0x00051AA0
			public unsafe int selectedIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericDropdownMenu.ValueTypeCompilerGeneratedNPrivateSealedGeInseUnique.NativeFieldInfoPtr_selectedIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericDropdownMenu.ValueTypeCompilerGeneratedNPrivateSealedGeInseUnique.NativeFieldInfoPtr_selectedIndex)) = value;
				}
			}

			// Token: 0x04000BFB RID: 3067
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_GenericDropdownMenu_0;

			// Token: 0x04000BFC RID: 3068
			private static readonly IntPtr NativeFieldInfoPtr_selectedIndex;
		}
	}
}
