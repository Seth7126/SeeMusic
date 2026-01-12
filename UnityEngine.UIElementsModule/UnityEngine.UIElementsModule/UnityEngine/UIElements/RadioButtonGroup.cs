using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x0200016A RID: 362
	public class RadioButtonGroup : BaseField<int>
	{
		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x060012E4 RID: 4836 RVA: 0x0005BE11 File Offset: 0x0005A011
		// (set) Token: 0x060012D4 RID: 4820 RVA: 0x0005B9AC File Offset: 0x00059BAC
		public unsafe IEnumerable<string> choices
		{
			get
			{
				return this.m_Choices;
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 642298, RefRangeEnd = 642301, XrefRangeStart = 642243, XrefRangeEnd = 642298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadioButtonGroup.NativeMethodInfoPtr_set_choices_Public_set_Void_IEnumerable_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060012D5 RID: 4821 RVA: 0x0005BA08 File Offset: 0x00059C08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642301, XrefRangeEnd = 642332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RadioButtonGroup()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RadioButtonGroup>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadioButtonGroup.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012D6 RID: 4822 RVA: 0x0005BA54 File Offset: 0x00059C54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642332, XrefRangeEnd = 642363, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RadioButtonGroup(string label, List<string> radioButtonChoices = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RadioButtonGroup>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(label);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(radioButtonChoices);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadioButtonGroup.NativeMethodInfoPtr__ctor_Public_Void_String_List_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012D7 RID: 4823 RVA: 0x0005BAD0 File Offset: 0x00059CD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642363, XrefRangeEnd = 642373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RadioButtonValueChangedCallback(ChangeEvent<bool> evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadioButtonGroup.NativeMethodInfoPtr_RadioButtonValueChangedCallback_Private_Void_ChangeEvent_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060012D8 RID: 4824 RVA: 0x0005BB2C File Offset: 0x00059D2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642373, XrefRangeEnd = 642377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetValueWithoutNotify(int newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref newValue;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RadioButtonGroup.NativeMethodInfoPtr_SetValueWithoutNotify_Public_Virtual_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060012D9 RID: 4825 RVA: 0x0005BB8C File Offset: 0x00059D8C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 642397, RefRangeEnd = 642399, XrefRangeStart = 642377, XrefRangeEnd = 642397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateRadioButtons()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadioButtonGroup.NativeMethodInfoPtr_UpdateRadioButtons_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012DA RID: 4826 RVA: 0x0005BBD0 File Offset: 0x00059DD0
		// Note: this type is marked as 'beforefieldinit'.
		static RadioButtonGroup()
		{
			Il2CppClassPointerStore<RadioButtonGroup>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "RadioButtonGroup");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RadioButtonGroup>.NativeClassPtr);
			RadioButtonGroup.NativeFieldInfoPtr_ussClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadioButtonGroup>.NativeClassPtr, "ussClassName");
			RadioButtonGroup.NativeFieldInfoPtr_m_Choices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadioButtonGroup>.NativeClassPtr, "m_Choices");
			RadioButtonGroup.NativeFieldInfoPtr_m_RadioButtons = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadioButtonGroup>.NativeClassPtr, "m_RadioButtons");
			RadioButtonGroup.NativeFieldInfoPtr_m_RadioButtonValueChangedCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadioButtonGroup>.NativeClassPtr, "m_RadioButtonValueChangedCallback");
			RadioButtonGroup.NativeMethodInfoPtr_set_choices_Public_set_Void_IEnumerable_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadioButtonGroup>.NativeClassPtr, 100665501);
			RadioButtonGroup.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadioButtonGroup>.NativeClassPtr, 100665502);
			RadioButtonGroup.NativeMethodInfoPtr__ctor_Public_Void_String_List_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadioButtonGroup>.NativeClassPtr, 100665503);
			RadioButtonGroup.NativeMethodInfoPtr_RadioButtonValueChangedCallback_Private_Void_ChangeEvent_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadioButtonGroup>.NativeClassPtr, 100665504);
			RadioButtonGroup.NativeMethodInfoPtr_SetValueWithoutNotify_Public_Virtual_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadioButtonGroup>.NativeClassPtr, 100665505);
			RadioButtonGroup.NativeMethodInfoPtr_UpdateRadioButtons_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadioButtonGroup>.NativeClassPtr, 100665506);
		}

		// Token: 0x060012DB RID: 4827 RVA: 0x0005042C File Offset: 0x0004E62C
		public RadioButtonGroup(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x060012DC RID: 4828 RVA: 0x0005BCC8 File Offset: 0x00059EC8
		// (set) Token: 0x060012DD RID: 4829 RVA: 0x0005BCE8 File Offset: 0x00059EE8
		public new unsafe static string ussClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RadioButtonGroup.NativeFieldInfoPtr_ussClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RadioButtonGroup.NativeFieldInfoPtr_ussClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x060012DE RID: 4830 RVA: 0x0005BD00 File Offset: 0x00059F00
		// (set) Token: 0x060012DF RID: 4831 RVA: 0x0005BD34 File Offset: 0x00059F34
		public unsafe IEnumerable<string> m_Choices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadioButtonGroup.NativeFieldInfoPtr_m_Choices);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadioButtonGroup.NativeFieldInfoPtr_m_Choices), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x060012E0 RID: 4832 RVA: 0x0005BD5C File Offset: 0x00059F5C
		// (set) Token: 0x060012E1 RID: 4833 RVA: 0x0005BD90 File Offset: 0x00059F90
		public unsafe List<RadioButton> m_RadioButtons
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadioButtonGroup.NativeFieldInfoPtr_m_RadioButtons);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<RadioButton>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadioButtonGroup.NativeFieldInfoPtr_m_RadioButtons), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x060012E2 RID: 4834 RVA: 0x0005BDB8 File Offset: 0x00059FB8
		// (set) Token: 0x060012E3 RID: 4835 RVA: 0x0005BDEC File Offset: 0x00059FEC
		public unsafe EventCallback<ChangeEvent<bool>> m_RadioButtonValueChangedCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadioButtonGroup.NativeFieldInfoPtr_m_RadioButtonValueChangedCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventCallback<ChangeEvent<bool>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadioButtonGroup.NativeFieldInfoPtr_m_RadioButtonValueChangedCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000D30 RID: 3376
		private static readonly IntPtr NativeFieldInfoPtr_ussClassName;

		// Token: 0x04000D31 RID: 3377
		private static readonly IntPtr NativeFieldInfoPtr_m_Choices;

		// Token: 0x04000D32 RID: 3378
		private static readonly IntPtr NativeFieldInfoPtr_m_RadioButtons;

		// Token: 0x04000D33 RID: 3379
		private static readonly IntPtr NativeFieldInfoPtr_m_RadioButtonValueChangedCallback;

		// Token: 0x04000D34 RID: 3380
		private static readonly IntPtr NativeMethodInfoPtr_set_choices_Public_set_Void_IEnumerable_1_String_0;

		// Token: 0x04000D35 RID: 3381
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000D36 RID: 3382
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_List_1_String_0;

		// Token: 0x04000D37 RID: 3383
		private static readonly IntPtr NativeMethodInfoPtr_RadioButtonValueChangedCallback_Private_Void_ChangeEvent_1_Boolean_0;

		// Token: 0x04000D38 RID: 3384
		private static readonly IntPtr NativeMethodInfoPtr_SetValueWithoutNotify_Public_Virtual_Void_Int32_0;

		// Token: 0x04000D39 RID: 3385
		private static readonly IntPtr NativeMethodInfoPtr_UpdateRadioButtons_Private_Void_0;

		// Token: 0x0200016B RID: 363
		public new class UxmlFactory : UxmlFactory<RadioButtonGroup, RadioButtonGroup.UxmlTraits>
		{
			// Token: 0x060012E5 RID: 4837 RVA: 0x0005BE1C File Offset: 0x0005A01C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 642219, RefRangeEnd = 642220, XrefRangeStart = 642216, XrefRangeEnd = 642219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlFactory()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RadioButtonGroup.UxmlFactory>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadioButtonGroup.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060012E6 RID: 4838 RVA: 0x0005BE67 File Offset: 0x0005A067
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlFactory()
			{
				Il2CppClassPointerStore<RadioButtonGroup.UxmlFactory>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RadioButtonGroup>.NativeClassPtr, "UxmlFactory");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RadioButtonGroup.UxmlFactory>.NativeClassPtr);
				RadioButtonGroup.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadioButtonGroup.UxmlFactory>.NativeClassPtr, 100665508);
			}

			// Token: 0x060012E7 RID: 4839 RVA: 0x0005BE9B File Offset: 0x0005A09B
			public UxmlFactory(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000D3A RID: 3386
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200016C RID: 364
		public new class UxmlTraits : BaseFieldTraits<int, UxmlIntAttributeDescription>
		{
			// Token: 0x060012E8 RID: 4840 RVA: 0x0005BEA4 File Offset: 0x0005A0A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642220, XrefRangeEnd = 642231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bag);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cc));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RadioButtonGroup.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060012E9 RID: 4841 RVA: 0x0005BF40 File Offset: 0x0005A140
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642231, XrefRangeEnd = 642243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlTraits()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RadioButtonGroup.UxmlTraits>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadioButtonGroup.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060012EA RID: 4842 RVA: 0x0005BF8C File Offset: 0x0005A18C
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlTraits()
			{
				Il2CppClassPointerStore<RadioButtonGroup.UxmlTraits>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RadioButtonGroup>.NativeClassPtr, "UxmlTraits");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RadioButtonGroup.UxmlTraits>.NativeClassPtr);
				RadioButtonGroup.UxmlTraits.NativeFieldInfoPtr_m_Choices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadioButtonGroup.UxmlTraits>.NativeClassPtr, "m_Choices");
				RadioButtonGroup.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadioButtonGroup.UxmlTraits>.NativeClassPtr, 100665509);
				RadioButtonGroup.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadioButtonGroup.UxmlTraits>.NativeClassPtr, 100665510);
			}

			// Token: 0x060012EB RID: 4843 RVA: 0x0005BFF3 File Offset: 0x0005A1F3
			public UxmlTraits(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700059A RID: 1434
			// (get) Token: 0x060012EC RID: 4844 RVA: 0x0005BFFC File Offset: 0x0005A1FC
			// (set) Token: 0x060012ED RID: 4845 RVA: 0x0005C030 File Offset: 0x0005A230
			public unsafe UxmlStringAttributeDescription m_Choices
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadioButtonGroup.UxmlTraits.NativeFieldInfoPtr_m_Choices);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlStringAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadioButtonGroup.UxmlTraits.NativeFieldInfoPtr_m_Choices), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000D3B RID: 3387
			private static readonly IntPtr NativeFieldInfoPtr_m_Choices;

			// Token: 0x04000D3C RID: 3388
			private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0;

			// Token: 0x04000D3D RID: 3389
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
