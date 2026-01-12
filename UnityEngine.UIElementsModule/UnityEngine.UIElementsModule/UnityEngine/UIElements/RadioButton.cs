using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x02000167 RID: 359
	public class RadioButton : BaseBoolField
	{
		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x060012B1 RID: 4785 RVA: 0x0005B0E0 File Offset: 0x000592E0
		// (set) Token: 0x060012B2 RID: 4786 RVA: 0x0005B13C File Offset: 0x0005933C
		public unsafe override bool value
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642134, XrefRangeEnd = 642137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RadioButton.NativeMethodInfoPtr_get_value_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642137, XrefRangeEnd = 642150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RadioButton.NativeMethodInfoPtr_set_value_Public_Virtual_set_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060012B3 RID: 4787 RVA: 0x0005B19C File Offset: 0x0005939C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642150, XrefRangeEnd = 642151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RadioButton()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RadioButton>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadioButton.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012B4 RID: 4788 RVA: 0x0005B1E8 File Offset: 0x000593E8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 642187, RefRangeEnd = 642189, XrefRangeStart = 642151, XrefRangeEnd = 642187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RadioButton(string label)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RadioButton>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(label);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadioButton.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060012B5 RID: 4789 RVA: 0x0005B24C File Offset: 0x0005944C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642189, XrefRangeEnd = 642196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void InitLabel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RadioButton.NativeMethodInfoPtr_InitLabel_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012B6 RID: 4790 RVA: 0x0005B29C File Offset: 0x0005949C
		[CallerCount(0)]
		public unsafe override void ToggleValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RadioButton.NativeMethodInfoPtr_ToggleValue_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012B7 RID: 4791 RVA: 0x0005B2EC File Offset: 0x000594EC
		[CallerCount(0)]
		public unsafe virtual void SetSelected(bool selected)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref selected;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadioButton.NativeMethodInfoPtr_SetSelected_Public_Virtual_Final_New_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060012B8 RID: 4792 RVA: 0x0005B340 File Offset: 0x00059540
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642196, XrefRangeEnd = 642198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetValueWithoutNotify(bool newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref newValue;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RadioButton.NativeMethodInfoPtr_SetValueWithoutNotify_Public_Virtual_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060012B9 RID: 4793 RVA: 0x0005B3A0 File Offset: 0x000595A0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 642206, RefRangeEnd = 642209, XrefRangeStart = 642198, XrefRangeEnd = 642206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateCheckmark()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadioButton.NativeMethodInfoPtr_UpdateCheckmark_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012BA RID: 4794 RVA: 0x0005B3E4 File Offset: 0x000595E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642209, XrefRangeEnd = 642216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpdateMixedValueContent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RadioButton.NativeMethodInfoPtr_UpdateMixedValueContent_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012BB RID: 4795 RVA: 0x0005B434 File Offset: 0x00059634
		// Note: this type is marked as 'beforefieldinit'.
		static RadioButton()
		{
			Il2CppClassPointerStore<RadioButton>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "RadioButton");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RadioButton>.NativeClassPtr);
			RadioButton.NativeFieldInfoPtr_ussClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadioButton>.NativeClassPtr, "ussClassName");
			RadioButton.NativeFieldInfoPtr_labelUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadioButton>.NativeClassPtr, "labelUssClassName");
			RadioButton.NativeFieldInfoPtr_inputUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadioButton>.NativeClassPtr, "inputUssClassName");
			RadioButton.NativeFieldInfoPtr_checkmarkBackgroundUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadioButton>.NativeClassPtr, "checkmarkBackgroundUssClassName");
			RadioButton.NativeFieldInfoPtr_checkmarkUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadioButton>.NativeClassPtr, "checkmarkUssClassName");
			RadioButton.NativeFieldInfoPtr_textUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadioButton>.NativeClassPtr, "textUssClassName");
			RadioButton.NativeFieldInfoPtr_m_CheckmarkBackground = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadioButton>.NativeClassPtr, "m_CheckmarkBackground");
			RadioButton.NativeMethodInfoPtr_get_value_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadioButton>.NativeClassPtr, 100665487);
			RadioButton.NativeMethodInfoPtr_set_value_Public_Virtual_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadioButton>.NativeClassPtr, 100665488);
			RadioButton.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadioButton>.NativeClassPtr, 100665489);
			RadioButton.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadioButton>.NativeClassPtr, 100665490);
			RadioButton.NativeMethodInfoPtr_InitLabel_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadioButton>.NativeClassPtr, 100665491);
			RadioButton.NativeMethodInfoPtr_ToggleValue_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadioButton>.NativeClassPtr, 100665492);
			RadioButton.NativeMethodInfoPtr_SetSelected_Public_Virtual_Final_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadioButton>.NativeClassPtr, 100665493);
			RadioButton.NativeMethodInfoPtr_SetValueWithoutNotify_Public_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadioButton>.NativeClassPtr, 100665494);
			RadioButton.NativeMethodInfoPtr_UpdateCheckmark_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadioButton>.NativeClassPtr, 100665495);
			RadioButton.NativeMethodInfoPtr_UpdateMixedValueContent_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadioButton>.NativeClassPtr, 100665496);
		}

		// Token: 0x060012BC RID: 4796 RVA: 0x0005B5B8 File Offset: 0x000597B8
		public RadioButton(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x060012BD RID: 4797 RVA: 0x0005B5C4 File Offset: 0x000597C4
		// (set) Token: 0x060012BE RID: 4798 RVA: 0x0005B5E4 File Offset: 0x000597E4
		public new unsafe static string ussClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RadioButton.NativeFieldInfoPtr_ussClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RadioButton.NativeFieldInfoPtr_ussClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x060012BF RID: 4799 RVA: 0x0005B5FC File Offset: 0x000597FC
		// (set) Token: 0x060012C0 RID: 4800 RVA: 0x0005B61C File Offset: 0x0005981C
		public new unsafe static string labelUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RadioButton.NativeFieldInfoPtr_labelUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RadioButton.NativeFieldInfoPtr_labelUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x060012C1 RID: 4801 RVA: 0x0005B634 File Offset: 0x00059834
		// (set) Token: 0x060012C2 RID: 4802 RVA: 0x0005B654 File Offset: 0x00059854
		public new unsafe static string inputUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RadioButton.NativeFieldInfoPtr_inputUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RadioButton.NativeFieldInfoPtr_inputUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x060012C3 RID: 4803 RVA: 0x0005B66C File Offset: 0x0005986C
		// (set) Token: 0x060012C4 RID: 4804 RVA: 0x0005B68C File Offset: 0x0005988C
		public unsafe static string checkmarkBackgroundUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RadioButton.NativeFieldInfoPtr_checkmarkBackgroundUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RadioButton.NativeFieldInfoPtr_checkmarkBackgroundUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x060012C5 RID: 4805 RVA: 0x0005B6A4 File Offset: 0x000598A4
		// (set) Token: 0x060012C6 RID: 4806 RVA: 0x0005B6C4 File Offset: 0x000598C4
		public unsafe static string checkmarkUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RadioButton.NativeFieldInfoPtr_checkmarkUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RadioButton.NativeFieldInfoPtr_checkmarkUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x060012C7 RID: 4807 RVA: 0x0005B6DC File Offset: 0x000598DC
		// (set) Token: 0x060012C8 RID: 4808 RVA: 0x0005B6FC File Offset: 0x000598FC
		public unsafe static string textUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RadioButton.NativeFieldInfoPtr_textUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RadioButton.NativeFieldInfoPtr_textUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x060012C9 RID: 4809 RVA: 0x0005B714 File Offset: 0x00059914
		// (set) Token: 0x060012CA RID: 4810 RVA: 0x0005B748 File Offset: 0x00059948
		public unsafe VisualElement m_CheckmarkBackground
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadioButton.NativeFieldInfoPtr_m_CheckmarkBackground);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadioButton.NativeFieldInfoPtr_m_CheckmarkBackground), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000D1B RID: 3355
		private static readonly IntPtr NativeFieldInfoPtr_ussClassName;

		// Token: 0x04000D1C RID: 3356
		private static readonly IntPtr NativeFieldInfoPtr_labelUssClassName;

		// Token: 0x04000D1D RID: 3357
		private static readonly IntPtr NativeFieldInfoPtr_inputUssClassName;

		// Token: 0x04000D1E RID: 3358
		private static readonly IntPtr NativeFieldInfoPtr_checkmarkBackgroundUssClassName;

		// Token: 0x04000D1F RID: 3359
		private static readonly IntPtr NativeFieldInfoPtr_checkmarkUssClassName;

		// Token: 0x04000D20 RID: 3360
		private static readonly IntPtr NativeFieldInfoPtr_textUssClassName;

		// Token: 0x04000D21 RID: 3361
		private static readonly IntPtr NativeFieldInfoPtr_m_CheckmarkBackground;

		// Token: 0x04000D22 RID: 3362
		private static readonly IntPtr NativeMethodInfoPtr_get_value_Public_Virtual_get_Boolean_0;

		// Token: 0x04000D23 RID: 3363
		private static readonly IntPtr NativeMethodInfoPtr_set_value_Public_Virtual_set_Void_Boolean_0;

		// Token: 0x04000D24 RID: 3364
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000D25 RID: 3365
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000D26 RID: 3366
		private static readonly IntPtr NativeMethodInfoPtr_InitLabel_Protected_Virtual_Void_0;

		// Token: 0x04000D27 RID: 3367
		private static readonly IntPtr NativeMethodInfoPtr_ToggleValue_Protected_Virtual_Void_0;

		// Token: 0x04000D28 RID: 3368
		private static readonly IntPtr NativeMethodInfoPtr_SetSelected_Public_Virtual_Final_New_Void_Boolean_0;

		// Token: 0x04000D29 RID: 3369
		private static readonly IntPtr NativeMethodInfoPtr_SetValueWithoutNotify_Public_Virtual_Void_Boolean_0;

		// Token: 0x04000D2A RID: 3370
		private static readonly IntPtr NativeMethodInfoPtr_UpdateCheckmark_Private_Void_0;

		// Token: 0x04000D2B RID: 3371
		private static readonly IntPtr NativeMethodInfoPtr_UpdateMixedValueContent_Protected_Virtual_Void_0;

		// Token: 0x02000168 RID: 360
		public new class UxmlFactory : UxmlFactory<RadioButton, RadioButton.UxmlTraits>
		{
			// Token: 0x060012CB RID: 4811 RVA: 0x0005B770 File Offset: 0x00059970
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 642113, RefRangeEnd = 642114, XrefRangeStart = 642110, XrefRangeEnd = 642113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlFactory()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RadioButton.UxmlFactory>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadioButton.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060012CC RID: 4812 RVA: 0x0005B7BB File Offset: 0x000599BB
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlFactory()
			{
				Il2CppClassPointerStore<RadioButton.UxmlFactory>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RadioButton>.NativeClassPtr, "UxmlFactory");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RadioButton.UxmlFactory>.NativeClassPtr);
				RadioButton.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadioButton.UxmlFactory>.NativeClassPtr, 100665498);
			}

			// Token: 0x060012CD RID: 4813 RVA: 0x0005B7EF File Offset: 0x000599EF
			public UxmlFactory(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000D2C RID: 3372
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000169 RID: 361
		public new class UxmlTraits : BaseFieldTraits<bool, UxmlBoolAttributeDescription>
		{
			// Token: 0x060012CE RID: 4814 RVA: 0x0005B7F8 File Offset: 0x000599F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642114, XrefRangeEnd = 642122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RadioButton.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060012CF RID: 4815 RVA: 0x0005B894 File Offset: 0x00059A94
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642122, XrefRangeEnd = 642134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlTraits()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RadioButton.UxmlTraits>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadioButton.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060012D0 RID: 4816 RVA: 0x0005B8E0 File Offset: 0x00059AE0
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlTraits()
			{
				Il2CppClassPointerStore<RadioButton.UxmlTraits>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RadioButton>.NativeClassPtr, "UxmlTraits");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RadioButton.UxmlTraits>.NativeClassPtr);
				RadioButton.UxmlTraits.NativeFieldInfoPtr_m_Text = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadioButton.UxmlTraits>.NativeClassPtr, "m_Text");
				RadioButton.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadioButton.UxmlTraits>.NativeClassPtr, 100665499);
				RadioButton.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadioButton.UxmlTraits>.NativeClassPtr, 100665500);
			}

			// Token: 0x060012D1 RID: 4817 RVA: 0x0005B947 File Offset: 0x00059B47
			public UxmlTraits(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000594 RID: 1428
			// (get) Token: 0x060012D2 RID: 4818 RVA: 0x0005B950 File Offset: 0x00059B50
			// (set) Token: 0x060012D3 RID: 4819 RVA: 0x0005B984 File Offset: 0x00059B84
			public unsafe UxmlStringAttributeDescription m_Text
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadioButton.UxmlTraits.NativeFieldInfoPtr_m_Text);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlStringAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadioButton.UxmlTraits.NativeFieldInfoPtr_m_Text), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000D2D RID: 3373
			private static readonly IntPtr NativeFieldInfoPtr_m_Text;

			// Token: 0x04000D2E RID: 3374
			private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0;

			// Token: 0x04000D2F RID: 3375
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
