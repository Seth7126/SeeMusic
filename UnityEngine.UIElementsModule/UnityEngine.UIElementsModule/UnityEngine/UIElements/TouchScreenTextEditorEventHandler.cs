using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x02000191 RID: 401
	public class TouchScreenTextEditorEventHandler : TextEditorEventHandler
	{
		// Token: 0x06001591 RID: 5521 RVA: 0x00067A90 File Offset: 0x00065C90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645427, XrefRangeEnd = 645435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TouchScreenTextEditorEventHandler(TextEditorEngine editorEngine, ITextInputField textInputField)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TouchScreenTextEditorEventHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(editorEngine);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(textInputField);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TouchScreenTextEditorEventHandler.NativeMethodInfoPtr__ctor_Public_Void_TextEditorEngine_ITextInputField_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001592 RID: 5522 RVA: 0x00067B0C File Offset: 0x00065D0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645435, XrefRangeEnd = 645457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PollTouchScreenKeyboard()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TouchScreenTextEditorEventHandler.NativeMethodInfoPtr_PollTouchScreenKeyboard_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001593 RID: 5523 RVA: 0x00067B50 File Offset: 0x00065D50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645457, XrefRangeEnd = 645469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoPollTouchScreenKeyboard()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TouchScreenTextEditorEventHandler.NativeMethodInfoPtr_DoPollTouchScreenKeyboard_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001594 RID: 5524 RVA: 0x00067B94 File Offset: 0x00065D94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645469, XrefRangeEnd = 645529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ExecuteDefaultActionAtTarget(EventBase evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TouchScreenTextEditorEventHandler.NativeMethodInfoPtr_ExecuteDefaultActionAtTarget_Public_Virtual_Void_EventBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001595 RID: 5525 RVA: 0x00067BF8 File Offset: 0x00065DF8
		// Note: this type is marked as 'beforefieldinit'.
		static TouchScreenTextEditorEventHandler()
		{
			Il2CppClassPointerStore<TouchScreenTextEditorEventHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "TouchScreenTextEditorEventHandler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TouchScreenTextEditorEventHandler>.NativeClassPtr);
			TouchScreenTextEditorEventHandler.NativeFieldInfoPtr_m_TouchKeyboardPoller = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TouchScreenTextEditorEventHandler>.NativeClassPtr, "m_TouchKeyboardPoller");
			TouchScreenTextEditorEventHandler.NativeFieldInfoPtr_m_LastPointerDownTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TouchScreenTextEditorEventHandler>.NativeClassPtr, "m_LastPointerDownTarget");
			TouchScreenTextEditorEventHandler.NativeMethodInfoPtr__ctor_Public_Void_TextEditorEngine_ITextInputField_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TouchScreenTextEditorEventHandler>.NativeClassPtr, 100665797);
			TouchScreenTextEditorEventHandler.NativeMethodInfoPtr_PollTouchScreenKeyboard_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TouchScreenTextEditorEventHandler>.NativeClassPtr, 100665798);
			TouchScreenTextEditorEventHandler.NativeMethodInfoPtr_DoPollTouchScreenKeyboard_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TouchScreenTextEditorEventHandler>.NativeClassPtr, 100665799);
			TouchScreenTextEditorEventHandler.NativeMethodInfoPtr_ExecuteDefaultActionAtTarget_Public_Virtual_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TouchScreenTextEditorEventHandler>.NativeClassPtr, 100665800);
		}

		// Token: 0x06001596 RID: 5526 RVA: 0x00056388 File Offset: 0x00054588
		public TouchScreenTextEditorEventHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x06001597 RID: 5527 RVA: 0x00067CA0 File Offset: 0x00065EA0
		// (set) Token: 0x06001598 RID: 5528 RVA: 0x00067CD4 File Offset: 0x00065ED4
		public unsafe IVisualElementScheduledItem m_TouchKeyboardPoller
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TouchScreenTextEditorEventHandler.NativeFieldInfoPtr_m_TouchKeyboardPoller);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IVisualElementScheduledItem>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TouchScreenTextEditorEventHandler.NativeFieldInfoPtr_m_TouchKeyboardPoller), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x06001599 RID: 5529 RVA: 0x00067CFC File Offset: 0x00065EFC
		// (set) Token: 0x0600159A RID: 5530 RVA: 0x00067D30 File Offset: 0x00065F30
		public unsafe VisualElement m_LastPointerDownTarget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TouchScreenTextEditorEventHandler.NativeFieldInfoPtr_m_LastPointerDownTarget);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TouchScreenTextEditorEventHandler.NativeFieldInfoPtr_m_LastPointerDownTarget), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000EFC RID: 3836
		private static readonly IntPtr NativeFieldInfoPtr_m_TouchKeyboardPoller;

		// Token: 0x04000EFD RID: 3837
		private static readonly IntPtr NativeFieldInfoPtr_m_LastPointerDownTarget;

		// Token: 0x04000EFE RID: 3838
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TextEditorEngine_ITextInputField_0;

		// Token: 0x04000EFF RID: 3839
		private static readonly IntPtr NativeMethodInfoPtr_PollTouchScreenKeyboard_Private_Void_0;

		// Token: 0x04000F00 RID: 3840
		private static readonly IntPtr NativeMethodInfoPtr_DoPollTouchScreenKeyboard_Private_Void_0;

		// Token: 0x04000F01 RID: 3841
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteDefaultActionAtTarget_Public_Virtual_Void_EventBase_0;
	}
}
