using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x02000186 RID: 390
	public class TextField : TextInputBaseField<string>
	{
		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x06001483 RID: 5251 RVA: 0x00062EC4 File Offset: 0x000610C4
		public unsafe TextField.TextInput textInput
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644462, XrefRangeEnd = 644465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextField.NativeMethodInfoPtr_get_textInput_Private_get_TextInput_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextField.TextInput>(intPtr3) : null;
			}
		}

		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x06001494 RID: 5268 RVA: 0x00063414 File Offset: 0x00061614
		// (set) Token: 0x06001484 RID: 5252 RVA: 0x00062F1C File Offset: 0x0006111C
		public unsafe bool multiline
		{
			get
			{
				return this.textInput.multiline;
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 644471, RefRangeEnd = 644475, XrefRangeStart = 644465, XrefRangeEnd = 644471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextField.NativeMethodInfoPtr_set_multiline_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001485 RID: 5253 RVA: 0x00062F70 File Offset: 0x00061170
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 644507, RefRangeEnd = 644508, XrefRangeStart = 644475, XrefRangeEnd = 644507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextField()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextField>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextField.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001486 RID: 5254 RVA: 0x00062FBC File Offset: 0x000611BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644508, XrefRangeEnd = 644540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextField(string label)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextField>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(label);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextField.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001487 RID: 5255 RVA: 0x00063020 File Offset: 0x00061220
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644540, XrefRangeEnd = 644572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextField(string label, int maxLength, bool multiline, bool isPasswordField, char maskChar)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextField>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(label);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxLength;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref multiline;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isPasswordField;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maskChar;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextField.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Boolean_Boolean_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x06001488 RID: 5256 RVA: 0x000630D0 File Offset: 0x000612D0
		// (set) Token: 0x06001489 RID: 5257 RVA: 0x00063128 File Offset: 0x00061328
		public unsafe override string value
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644572, XrefRangeEnd = 644575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextField.NativeMethodInfoPtr_get_value_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644575, XrefRangeEnd = 644584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextField.NativeMethodInfoPtr_set_value_Public_Virtual_set_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600148A RID: 5258 RVA: 0x0006318C File Offset: 0x0006138C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644584, XrefRangeEnd = 644614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetValueWithoutNotify(string newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(newValue);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextField.NativeMethodInfoPtr_SetValueWithoutNotify_Public_Virtual_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600148B RID: 5259 RVA: 0x000631F0 File Offset: 0x000613F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644614, XrefRangeEnd = 644625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnViewDataReady()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextField.NativeMethodInfoPtr_OnViewDataReady_Internal_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600148C RID: 5260 RVA: 0x00063240 File Offset: 0x00061440
		// Note: this type is marked as 'beforefieldinit'.
		static TextField()
		{
			Il2CppClassPointerStore<TextField>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "TextField");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextField>.NativeClassPtr);
			TextField.NativeFieldInfoPtr_ussClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextField>.NativeClassPtr, "ussClassName");
			TextField.NativeFieldInfoPtr_labelUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextField>.NativeClassPtr, "labelUssClassName");
			TextField.NativeFieldInfoPtr_inputUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextField>.NativeClassPtr, "inputUssClassName");
			TextField.NativeMethodInfoPtr_get_textInput_Private_get_TextInput_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextField>.NativeClassPtr, 100665667);
			TextField.NativeMethodInfoPtr_set_multiline_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextField>.NativeClassPtr, 100665668);
			TextField.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextField>.NativeClassPtr, 100665669);
			TextField.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextField>.NativeClassPtr, 100665670);
			TextField.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Boolean_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextField>.NativeClassPtr, 100665671);
			TextField.NativeMethodInfoPtr_get_value_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextField>.NativeClassPtr, 100665672);
			TextField.NativeMethodInfoPtr_set_value_Public_Virtual_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextField>.NativeClassPtr, 100665673);
			TextField.NativeMethodInfoPtr_SetValueWithoutNotify_Public_Virtual_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextField>.NativeClassPtr, 100665674);
			TextField.NativeMethodInfoPtr_OnViewDataReady_Internal_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextField>.NativeClassPtr, 100665675);
		}

		// Token: 0x0600148D RID: 5261 RVA: 0x00063360 File Offset: 0x00061560
		public TextField(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x0600148E RID: 5262 RVA: 0x0006336C File Offset: 0x0006156C
		// (set) Token: 0x0600148F RID: 5263 RVA: 0x0006338C File Offset: 0x0006158C
		public new unsafe static string ussClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextField.NativeFieldInfoPtr_ussClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextField.NativeFieldInfoPtr_ussClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x06001490 RID: 5264 RVA: 0x000633A4 File Offset: 0x000615A4
		// (set) Token: 0x06001491 RID: 5265 RVA: 0x000633C4 File Offset: 0x000615C4
		public new unsafe static string labelUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextField.NativeFieldInfoPtr_labelUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextField.NativeFieldInfoPtr_labelUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x06001492 RID: 5266 RVA: 0x000633DC File Offset: 0x000615DC
		// (set) Token: 0x06001493 RID: 5267 RVA: 0x000633FC File Offset: 0x000615FC
		public new unsafe static string inputUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextField.NativeFieldInfoPtr_inputUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextField.NativeFieldInfoPtr_inputUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x06001495 RID: 5269 RVA: 0x00063431 File Offset: 0x00061631
		public void SelectRange(int rangeCursorIndex, int selectionIndex)
		{
			this.textInput.SelectRange(rangeCursorIndex, selectionIndex);
		}

		// Token: 0x06001496 RID: 5270 RVA: 0x00063442 File Offset: 0x00061642
		public override string ValueToString(string value)
		{
			return value;
		}

		// Token: 0x06001497 RID: 5271 RVA: 0x00063442 File Offset: 0x00061642
		public override string StringToValue(string str)
		{
			return str;
		}

		// Token: 0x04000E4E RID: 3662
		private static readonly IntPtr NativeFieldInfoPtr_ussClassName;

		// Token: 0x04000E4F RID: 3663
		private static readonly IntPtr NativeFieldInfoPtr_labelUssClassName;

		// Token: 0x04000E50 RID: 3664
		private static readonly IntPtr NativeFieldInfoPtr_inputUssClassName;

		// Token: 0x04000E51 RID: 3665
		private static readonly IntPtr NativeMethodInfoPtr_get_textInput_Private_get_TextInput_0;

		// Token: 0x04000E52 RID: 3666
		private static readonly IntPtr NativeMethodInfoPtr_set_multiline_Public_set_Void_Boolean_0;

		// Token: 0x04000E53 RID: 3667
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000E54 RID: 3668
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000E55 RID: 3669
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Boolean_Boolean_Char_0;

		// Token: 0x04000E56 RID: 3670
		private static readonly IntPtr NativeMethodInfoPtr_get_value_Public_Virtual_get_String_0;

		// Token: 0x04000E57 RID: 3671
		private static readonly IntPtr NativeMethodInfoPtr_set_value_Public_Virtual_set_Void_String_0;

		// Token: 0x04000E58 RID: 3672
		private static readonly IntPtr NativeMethodInfoPtr_SetValueWithoutNotify_Public_Virtual_Void_String_0;

		// Token: 0x04000E59 RID: 3673
		private static readonly IntPtr NativeMethodInfoPtr_OnViewDataReady_Internal_Virtual_Void_0;

		// Token: 0x02000187 RID: 391
		public new class UxmlFactory : UxmlFactory<TextField, TextField.UxmlTraits>
		{
			// Token: 0x06001498 RID: 5272 RVA: 0x00063448 File Offset: 0x00061648
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 644313, RefRangeEnd = 644314, XrefRangeStart = 644310, XrefRangeEnd = 644313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlFactory()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextField.UxmlFactory>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextField.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001499 RID: 5273 RVA: 0x00063493 File Offset: 0x00061693
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlFactory()
			{
				Il2CppClassPointerStore<TextField.UxmlFactory>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TextField>.NativeClassPtr, "UxmlFactory");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextField.UxmlFactory>.NativeClassPtr);
				TextField.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextField.UxmlFactory>.NativeClassPtr, 100665677);
			}

			// Token: 0x0600149A RID: 5274 RVA: 0x000634C7 File Offset: 0x000616C7
			public UxmlFactory(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000E5A RID: 3674
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000188 RID: 392
		public new class UxmlTraits : TextInputBaseField<string>.UxmlTraits
		{
			// Token: 0x0600149B RID: 5275 RVA: 0x000634D0 File Offset: 0x000616D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644314, XrefRangeEnd = 644321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextField.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600149C RID: 5276 RVA: 0x0006356C File Offset: 0x0006176C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644321, XrefRangeEnd = 644333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlTraits()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextField.UxmlTraits>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextField.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600149D RID: 5277 RVA: 0x000635B8 File Offset: 0x000617B8
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlTraits()
			{
				Il2CppClassPointerStore<TextField.UxmlTraits>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TextField>.NativeClassPtr, "UxmlTraits");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextField.UxmlTraits>.NativeClassPtr);
				TextField.UxmlTraits.NativeFieldInfoPtr_m_Multiline = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextField.UxmlTraits>.NativeClassPtr, "m_Multiline");
				TextField.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextField.UxmlTraits>.NativeClassPtr, 100665678);
				TextField.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextField.UxmlTraits>.NativeClassPtr, 100665679);
			}

			// Token: 0x0600149E RID: 5278 RVA: 0x0006361F File Offset: 0x0006181F
			public UxmlTraits(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700062A RID: 1578
			// (get) Token: 0x0600149F RID: 5279 RVA: 0x00063628 File Offset: 0x00061828
			// (set) Token: 0x060014A0 RID: 5280 RVA: 0x0006365C File Offset: 0x0006185C
			public unsafe UxmlBoolAttributeDescription m_Multiline
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextField.UxmlTraits.NativeFieldInfoPtr_m_Multiline);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlBoolAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextField.UxmlTraits.NativeFieldInfoPtr_m_Multiline), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000E5B RID: 3675
			private static readonly IntPtr NativeFieldInfoPtr_m_Multiline;

			// Token: 0x04000E5C RID: 3676
			private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0;

			// Token: 0x04000E5D RID: 3677
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000189 RID: 393
		public class TextInput : TextInputBaseField<string>.TextInputBase
		{
			// Token: 0x1700062C RID: 1580
			// (get) Token: 0x060014A1 RID: 5281 RVA: 0x00063684 File Offset: 0x00061884
			public unsafe TextField parentTextField
			{
				[CallerCount(3)]
				[CachedScanResults(RefRangeStart = 644336, RefRangeEnd = 644339, XrefRangeStart = 644333, XrefRangeEnd = 644336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextField.TextInput.NativeMethodInfoPtr_get_parentTextField_Private_get_TextField_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextField>(intPtr3) : null;
				}
			}

			// Token: 0x1700062D RID: 1581
			// (get) Token: 0x060014A2 RID: 5282 RVA: 0x000636DC File Offset: 0x000618DC
			// (set) Token: 0x060014A3 RID: 5283 RVA: 0x0006372C File Offset: 0x0006192C
			public unsafe bool multiline
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextField.TextInput.NativeMethodInfoPtr_get_multiline_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(2)]
				[CachedScanResults(RefRangeStart = 644362, RefRangeEnd = 644364, XrefRangeStart = 644339, XrefRangeEnd = 644362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextField.TextInput.NativeMethodInfoPtr_set_multiline_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x060014A4 RID: 5284 RVA: 0x00063780 File Offset: 0x00061980
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644364, XrefRangeEnd = 644376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetTextAlign()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextField.TextInput.NativeMethodInfoPtr_SetTextAlign_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700062E RID: 1582
			// (set) Token: 0x060014A5 RID: 5285 RVA: 0x000637C4 File Offset: 0x000619C4
			public unsafe override bool isPasswordField
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644376, XrefRangeEnd = 644378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextField.TextInput.NativeMethodInfoPtr_set_isPasswordField_Public_Virtual_set_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x060014A6 RID: 5286 RVA: 0x00063824 File Offset: 0x00061A24
			[CallerCount(0)]
			public unsafe override string StringToValue(string str)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextField.TextInput.NativeMethodInfoPtr_StringToValue_Protected_Virtual_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060014A7 RID: 5287 RVA: 0x00063894 File Offset: 0x00061A94
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644378, XrefRangeEnd = 644384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void SyncTextEngine()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextField.TextInput.NativeMethodInfoPtr_SyncTextEngine_Internal_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060014A8 RID: 5288 RVA: 0x000638E4 File Offset: 0x00061AE4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644384, XrefRangeEnd = 644436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void ExecuteDefaultActionAtTarget(EventBase evt)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextField.TextInput.NativeMethodInfoPtr_ExecuteDefaultActionAtTarget_Protected_Virtual_Void_EventBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060014A9 RID: 5289 RVA: 0x00063948 File Offset: 0x00061B48
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644436, XrefRangeEnd = 644459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void ExecuteDefaultAction(EventBase evt)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextField.TextInput.NativeMethodInfoPtr_ExecuteDefaultAction_Protected_Virtual_Void_EventBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060014AA RID: 5290 RVA: 0x000639AC File Offset: 0x00061BAC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644459, XrefRangeEnd = 644462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TextInput()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextField.TextInput>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextField.TextInput.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060014AB RID: 5291 RVA: 0x000639F8 File Offset: 0x00061BF8
			// Note: this type is marked as 'beforefieldinit'.
			static TextInput()
			{
				Il2CppClassPointerStore<TextField.TextInput>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TextField>.NativeClassPtr, "TextInput");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextField.TextInput>.NativeClassPtr);
				TextField.TextInput.NativeFieldInfoPtr_m_Multiline = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextField.TextInput>.NativeClassPtr, "m_Multiline");
				TextField.TextInput.NativeMethodInfoPtr_get_parentTextField_Private_get_TextField_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextField.TextInput>.NativeClassPtr, 100665680);
				TextField.TextInput.NativeMethodInfoPtr_get_multiline_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextField.TextInput>.NativeClassPtr, 100665681);
				TextField.TextInput.NativeMethodInfoPtr_set_multiline_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextField.TextInput>.NativeClassPtr, 100665682);
				TextField.TextInput.NativeMethodInfoPtr_SetTextAlign_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextField.TextInput>.NativeClassPtr, 100665683);
				TextField.TextInput.NativeMethodInfoPtr_set_isPasswordField_Public_Virtual_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextField.TextInput>.NativeClassPtr, 100665684);
				TextField.TextInput.NativeMethodInfoPtr_StringToValue_Protected_Virtual_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextField.TextInput>.NativeClassPtr, 100665685);
				TextField.TextInput.NativeMethodInfoPtr_SyncTextEngine_Internal_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextField.TextInput>.NativeClassPtr, 100665686);
				TextField.TextInput.NativeMethodInfoPtr_ExecuteDefaultActionAtTarget_Protected_Virtual_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextField.TextInput>.NativeClassPtr, 100665687);
				TextField.TextInput.NativeMethodInfoPtr_ExecuteDefaultAction_Protected_Virtual_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextField.TextInput>.NativeClassPtr, 100665688);
				TextField.TextInput.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextField.TextInput>.NativeClassPtr, 100665689);
			}

			// Token: 0x060014AC RID: 5292 RVA: 0x00063AFF File Offset: 0x00061CFF
			public TextInput(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700062B RID: 1579
			// (get) Token: 0x060014AD RID: 5293 RVA: 0x00063B08 File Offset: 0x00061D08
			// (set) Token: 0x060014AE RID: 5294 RVA: 0x00063B30 File Offset: 0x00061D30
			public unsafe bool m_Multiline
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextField.TextInput.NativeFieldInfoPtr_m_Multiline);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextField.TextInput.NativeFieldInfoPtr_m_Multiline)) = value;
				}
			}

			// Token: 0x04000E5E RID: 3678
			private static readonly IntPtr NativeFieldInfoPtr_m_Multiline;

			// Token: 0x04000E5F RID: 3679
			private static readonly IntPtr NativeMethodInfoPtr_get_parentTextField_Private_get_TextField_0;

			// Token: 0x04000E60 RID: 3680
			private static readonly IntPtr NativeMethodInfoPtr_get_multiline_Public_get_Boolean_0;

			// Token: 0x04000E61 RID: 3681
			private static readonly IntPtr NativeMethodInfoPtr_set_multiline_Public_set_Void_Boolean_0;

			// Token: 0x04000E62 RID: 3682
			private static readonly IntPtr NativeMethodInfoPtr_SetTextAlign_Private_Void_0;

			// Token: 0x04000E63 RID: 3683
			private static readonly IntPtr NativeMethodInfoPtr_set_isPasswordField_Public_Virtual_set_Void_Boolean_0;

			// Token: 0x04000E64 RID: 3684
			private static readonly IntPtr NativeMethodInfoPtr_StringToValue_Protected_Virtual_String_String_0;

			// Token: 0x04000E65 RID: 3685
			private static readonly IntPtr NativeMethodInfoPtr_SyncTextEngine_Internal_Virtual_Void_0;

			// Token: 0x04000E66 RID: 3686
			private static readonly IntPtr NativeMethodInfoPtr_ExecuteDefaultActionAtTarget_Protected_Virtual_Void_EventBase_0;

			// Token: 0x04000E67 RID: 3687
			private static readonly IntPtr NativeMethodInfoPtr_ExecuteDefaultAction_Protected_Virtual_Void_EventBase_0;

			// Token: 0x04000E68 RID: 3688
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
