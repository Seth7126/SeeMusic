using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000182 RID: 386
	public class TextEditorEventHandler : Object
	{
		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x0600145D RID: 5213 RVA: 0x000624F4 File Offset: 0x000606F4
		// (set) Token: 0x0600145E RID: 5214 RVA: 0x0006254C File Offset: 0x0006074C
		public unsafe TextEditorEngine editorEngine
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditorEventHandler.NativeMethodInfoPtr_get_editorEngine_Protected_get_TextEditorEngine_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextEditorEngine>(intPtr3) : null;
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditorEventHandler.NativeMethodInfoPtr_set_editorEngine_Private_set_Void_TextEditorEngine_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x0600145F RID: 5215 RVA: 0x000625A8 File Offset: 0x000607A8
		// (set) Token: 0x06001460 RID: 5216 RVA: 0x00062600 File Offset: 0x00060800
		public unsafe ITextInputField textInputField
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditorEventHandler.NativeMethodInfoPtr_get_textInputField_Protected_get_ITextInputField_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ITextInputField>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditorEventHandler.NativeMethodInfoPtr_set_textInputField_Private_set_Void_ITextInputField_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001461 RID: 5217 RVA: 0x0006265C File Offset: 0x0006085C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 644284, RefRangeEnd = 644285, XrefRangeStart = 644277, XrefRangeEnd = 644284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextEditorEventHandler(TextEditorEngine editorEngine, ITextInputField textInputField)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextEditorEventHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(editorEngine);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(textInputField);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextEditorEventHandler.NativeMethodInfoPtr__ctor_Protected_Void_TextEditorEngine_ITextInputField_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001462 RID: 5218 RVA: 0x000626D8 File Offset: 0x000608D8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ExecuteDefaultActionAtTarget(EventBase evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextEditorEventHandler.NativeMethodInfoPtr_ExecuteDefaultActionAtTarget_Public_Virtual_New_Void_EventBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001463 RID: 5219 RVA: 0x0006273C File Offset: 0x0006093C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644285, XrefRangeEnd = 644299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ExecuteDefaultAction(EventBase evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextEditorEventHandler.NativeMethodInfoPtr_ExecuteDefaultAction_Public_Virtual_New_Void_EventBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001464 RID: 5220 RVA: 0x000627A0 File Offset: 0x000609A0
		// Note: this type is marked as 'beforefieldinit'.
		static TextEditorEventHandler()
		{
			Il2CppClassPointerStore<TextEditorEventHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "TextEditorEventHandler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextEditorEventHandler>.NativeClassPtr);
			TextEditorEventHandler.NativeFieldInfoPtr_field_Private_TextEditorEngine_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextEditorEventHandler>.NativeClassPtr, "<editorEngine>k__BackingField");
			TextEditorEventHandler.NativeFieldInfoPtr_field_Private_ITextInputField_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextEditorEventHandler>.NativeClassPtr, "<textInputField>k__BackingField");
			TextEditorEventHandler.NativeMethodInfoPtr_get_editorEngine_Protected_get_TextEditorEngine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditorEventHandler>.NativeClassPtr, 100665651);
			TextEditorEventHandler.NativeMethodInfoPtr_set_editorEngine_Private_set_Void_TextEditorEngine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditorEventHandler>.NativeClassPtr, 100665652);
			TextEditorEventHandler.NativeMethodInfoPtr_get_textInputField_Protected_get_ITextInputField_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditorEventHandler>.NativeClassPtr, 100665653);
			TextEditorEventHandler.NativeMethodInfoPtr_set_textInputField_Private_set_Void_ITextInputField_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditorEventHandler>.NativeClassPtr, 100665654);
			TextEditorEventHandler.NativeMethodInfoPtr__ctor_Protected_Void_TextEditorEngine_ITextInputField_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditorEventHandler>.NativeClassPtr, 100665655);
			TextEditorEventHandler.NativeMethodInfoPtr_ExecuteDefaultActionAtTarget_Public_Virtual_New_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditorEventHandler>.NativeClassPtr, 100665656);
			TextEditorEventHandler.NativeMethodInfoPtr_ExecuteDefaultAction_Public_Virtual_New_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextEditorEventHandler>.NativeClassPtr, 100665657);
		}

		// Token: 0x06001465 RID: 5221 RVA: 0x000022B4 File Offset: 0x000004B4
		public TextEditorEventHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x06001466 RID: 5222 RVA: 0x00062884 File Offset: 0x00060A84
		// (set) Token: 0x06001467 RID: 5223 RVA: 0x000628B8 File Offset: 0x00060AB8
		public unsafe TextEditorEngine field_Private_TextEditorEngine_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditorEventHandler.NativeFieldInfoPtr_field_Private_TextEditorEngine_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextEditorEngine>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditorEventHandler.NativeFieldInfoPtr_field_Private_TextEditorEngine_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x06001468 RID: 5224 RVA: 0x000628E0 File Offset: 0x00060AE0
		// (set) Token: 0x06001469 RID: 5225 RVA: 0x00062914 File Offset: 0x00060B14
		public unsafe ITextInputField field_Private_ITextInputField_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditorEventHandler.NativeFieldInfoPtr_field_Private_ITextInputField_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITextInputField>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextEditorEventHandler.NativeFieldInfoPtr_field_Private_ITextInputField_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000E3A RID: 3642
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_TextEditorEngine_0;

		// Token: 0x04000E3B RID: 3643
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ITextInputField_0;

		// Token: 0x04000E3C RID: 3644
		private static readonly IntPtr NativeMethodInfoPtr_get_editorEngine_Protected_get_TextEditorEngine_0;

		// Token: 0x04000E3D RID: 3645
		private static readonly IntPtr NativeMethodInfoPtr_set_editorEngine_Private_set_Void_TextEditorEngine_0;

		// Token: 0x04000E3E RID: 3646
		private static readonly IntPtr NativeMethodInfoPtr_get_textInputField_Protected_get_ITextInputField_0;

		// Token: 0x04000E3F RID: 3647
		private static readonly IntPtr NativeMethodInfoPtr_set_textInputField_Private_set_Void_ITextInputField_0;

		// Token: 0x04000E40 RID: 3648
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_TextEditorEngine_ITextInputField_0;

		// Token: 0x04000E41 RID: 3649
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteDefaultActionAtTarget_Public_Virtual_New_Void_EventBase_0;

		// Token: 0x04000E42 RID: 3650
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteDefaultAction_Public_Virtual_New_Void_EventBase_0;
	}
}
