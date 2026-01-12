using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x0200018B RID: 395
	public class TextInputBaseField<TValueType> : BaseField<TValueType>
	{
		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x060014BD RID: 5309 RVA: 0x000640DC File Offset: 0x000622DC
		public unsafe TextInputBaseField<TValueType>.TextInputBase textInputBase
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.NativeMethodInfoPtr_get_textInputBase_FamOrAssem_get_TextInputBase_TValueType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextInputBaseField<TValueType>.TextInputBase>(intPtr3) : null;
			}
		}

		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x060014E5 RID: 5349 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x060014BE RID: 5310 RVA: 0x00064134 File Offset: 0x00062334
		public unsafe ITextHandle iTextHandle
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.NativeMethodInfoPtr_set_iTextHandle_Private_set_Void_ITextHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x060014E6 RID: 5350 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x060014BF RID: 5311 RVA: 0x00064190 File Offset: 0x00062390
		public unsafe string text
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 645207, RefRangeEnd = 645210, XrefRangeStart = 645206, XrefRangeEnd = 645207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.NativeMethodInfoPtr_set_text_Protected_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x060014E9 RID: 5353 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x060014C0 RID: 5312 RVA: 0x000641EC File Offset: 0x000623EC
		public unsafe bool isReadOnly
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.NativeMethodInfoPtr_set_isReadOnly_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x060014EA RID: 5354 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x060014C1 RID: 5313 RVA: 0x00064240 File Offset: 0x00062440
		public unsafe bool isPasswordField
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 645211, RefRangeEnd = 645214, XrefRangeStart = 645210, XrefRangeEnd = 645211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.NativeMethodInfoPtr_set_isPasswordField_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x060014EF RID: 5359 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x060014C2 RID: 5314 RVA: 0x00064294 File Offset: 0x00062494
		public unsafe int maxLength
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645214, XrefRangeEnd = 645215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.NativeMethodInfoPtr_set_maxLength_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x060014C3 RID: 5315 RVA: 0x000642E8 File Offset: 0x000624E8
		// (set) Token: 0x060014C4 RID: 5316 RVA: 0x00064338 File Offset: 0x00062538
		public unsafe bool isDelayed
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 645216, RefRangeEnd = 645217, XrefRangeStart = 645215, XrefRangeEnd = 645216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.NativeMethodInfoPtr_get_isDelayed_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 645218, RefRangeEnd = 645219, XrefRangeStart = 645217, XrefRangeEnd = 645218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.NativeMethodInfoPtr_set_isDelayed_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x060014F4 RID: 5364 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x060014C5 RID: 5317 RVA: 0x0006438C File Offset: 0x0006258C
		public unsafe char maskChar
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645219, XrefRangeEnd = 645220, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.NativeMethodInfoPtr_set_maskChar_Public_set_Void_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060014C6 RID: 5318 RVA: 0x000643E0 File Offset: 0x000625E0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 645249, RefRangeEnd = 645252, XrefRangeStart = 645220, XrefRangeEnd = 645249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextInputBaseField(string label, int maxLength, char maskChar, TextInputBaseField<TValueType>.TextInputBase textInputBase)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextInputBaseField<TValueType>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(label);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxLength;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maskChar;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(textInputBase);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.NativeMethodInfoPtr__ctor_Protected_Void_String_Int32_Char_TextInputBase_TValueType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014C7 RID: 5319 RVA: 0x00064480 File Offset: 0x00062680
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645252, XrefRangeEnd = 645263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void OnAttachToPanel(AttachToPanelEvent e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.NativeMethodInfoPtr_OnAttachToPanel_Private_Void_AttachToPanelEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060014C8 RID: 5320 RVA: 0x000644DC File Offset: 0x000626DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645263, XrefRangeEnd = 645264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnFieldCustomStyleResolved(CustomStyleResolvedEvent e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.NativeMethodInfoPtr_OnFieldCustomStyleResolved_Private_Void_CustomStyleResolvedEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060014C9 RID: 5321 RVA: 0x00064538 File Offset: 0x00062738
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645264, XrefRangeEnd = 645310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ExecuteDefaultActionAtTarget(EventBase evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextInputBaseField<TValueType>.NativeMethodInfoPtr_ExecuteDefaultActionAtTarget_Protected_Virtual_Void_EventBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060014CA RID: 5322 RVA: 0x0006459C File Offset: 0x0006279C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645310, XrefRangeEnd = 645318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpdateMixedValueContent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextInputBaseField<TValueType>.NativeMethodInfoPtr_UpdateMixedValueContent_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014CB RID: 5323 RVA: 0x000645EC File Offset: 0x000627EC
		// Note: this type is marked as 'beforefieldinit'.
		static TextInputBaseField()
		{
			Il2CppClassPointerStore<TextInputBaseField<TValueType>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "TextInputBaseField`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValueType>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextInputBaseField<TValueType>>.NativeClassPtr);
			TextInputBaseField<TValueType>.NativeFieldInfoPtr_s_SelectionColorProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextInputBaseField<TValueType>>.NativeClassPtr, "s_SelectionColorProperty");
			TextInputBaseField<TValueType>.NativeFieldInfoPtr_s_CursorColorProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextInputBaseField<TValueType>>.NativeClassPtr, "s_CursorColorProperty");
			TextInputBaseField<TValueType>.NativeFieldInfoPtr_m_VisualInputTabIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextInputBaseField<TValueType>>.NativeClassPtr, "m_VisualInputTabIndex");
			TextInputBaseField<TValueType>.NativeFieldInfoPtr_m_TextInputBase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextInputBaseField<TValueType>>.NativeClassPtr, "m_TextInputBase");
			TextInputBaseField<TValueType>.NativeFieldInfoPtr_field_Private_ITextHandle_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextInputBaseField<TValueType>>.NativeClassPtr, "<iTextHandle>k__BackingField");
			TextInputBaseField<TValueType>.NativeFieldInfoPtr_ussClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextInputBaseField<TValueType>>.NativeClassPtr, "ussClassName");
			TextInputBaseField<TValueType>.NativeFieldInfoPtr_labelUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextInputBaseField<TValueType>>.NativeClassPtr, "labelUssClassName");
			TextInputBaseField<TValueType>.NativeFieldInfoPtr_inputUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextInputBaseField<TValueType>>.NativeClassPtr, "inputUssClassName");
			TextInputBaseField<TValueType>.NativeFieldInfoPtr_singleLineInputUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextInputBaseField<TValueType>>.NativeClassPtr, "singleLineInputUssClassName");
			TextInputBaseField<TValueType>.NativeFieldInfoPtr_multilineInputUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextInputBaseField<TValueType>>.NativeClassPtr, "multilineInputUssClassName");
			TextInputBaseField<TValueType>.NativeFieldInfoPtr_textInputUssName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextInputBaseField<TValueType>>.NativeClassPtr, "textInputUssName");
			TextInputBaseField<TValueType>.NativeFieldInfoPtr_onIsReadOnlyChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextInputBaseField<TValueType>>.NativeClassPtr, "onIsReadOnlyChanged");
			TextInputBaseField<TValueType>.NativeMethodInfoPtr_get_textInputBase_FamOrAssem_get_TextInputBase_TValueType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>>.NativeClassPtr, 100665702);
			TextInputBaseField<TValueType>.NativeMethodInfoPtr_set_iTextHandle_Private_set_Void_ITextHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>>.NativeClassPtr, 100665703);
			TextInputBaseField<TValueType>.NativeMethodInfoPtr_set_text_Protected_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>>.NativeClassPtr, 100665704);
			TextInputBaseField<TValueType>.NativeMethodInfoPtr_set_isReadOnly_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>>.NativeClassPtr, 100665705);
			TextInputBaseField<TValueType>.NativeMethodInfoPtr_set_isPasswordField_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>>.NativeClassPtr, 100665706);
			TextInputBaseField<TValueType>.NativeMethodInfoPtr_set_maxLength_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>>.NativeClassPtr, 100665707);
			TextInputBaseField<TValueType>.NativeMethodInfoPtr_get_isDelayed_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>>.NativeClassPtr, 100665708);
			TextInputBaseField<TValueType>.NativeMethodInfoPtr_set_isDelayed_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>>.NativeClassPtr, 100665709);
			TextInputBaseField<TValueType>.NativeMethodInfoPtr_set_maskChar_Public_set_Void_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>>.NativeClassPtr, 100665710);
			TextInputBaseField<TValueType>.NativeMethodInfoPtr__ctor_Protected_Void_String_Int32_Char_TextInputBase_TValueType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>>.NativeClassPtr, 100665711);
			TextInputBaseField<TValueType>.NativeMethodInfoPtr_OnAttachToPanel_Private_Void_AttachToPanelEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>>.NativeClassPtr, 100665712);
			TextInputBaseField<TValueType>.NativeMethodInfoPtr_OnFieldCustomStyleResolved_Private_Void_CustomStyleResolvedEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>>.NativeClassPtr, 100665713);
			TextInputBaseField<TValueType>.NativeMethodInfoPtr_ExecuteDefaultActionAtTarget_Protected_Virtual_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>>.NativeClassPtr, 100665714);
			TextInputBaseField<TValueType>.NativeMethodInfoPtr_UpdateMixedValueContent_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>>.NativeClassPtr, 100665715);
		}

		// Token: 0x060014CC RID: 5324 RVA: 0x0004B18F File Offset: 0x0004938F
		public TextInputBaseField(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x060014CD RID: 5325 RVA: 0x00064860 File Offset: 0x00062A60
		// (set) Token: 0x060014CE RID: 5326 RVA: 0x000648A3 File Offset: 0x00062AA3
		public unsafe static CustomStyleProperty<Color> s_SelectionColorProperty
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CustomStyleProperty<Color>>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(TextInputBaseField<TValueType>.NativeFieldInfoPtr_s_SelectionColorProperty, intPtr);
				return new CustomStyleProperty<Color>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CustomStyleProperty<Color>>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextInputBaseField<TValueType>.NativeFieldInfoPtr_s_SelectionColorProperty, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x060014CF RID: 5327 RVA: 0x000648C0 File Offset: 0x00062AC0
		// (set) Token: 0x060014D0 RID: 5328 RVA: 0x00064903 File Offset: 0x00062B03
		public unsafe static CustomStyleProperty<Color> s_CursorColorProperty
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CustomStyleProperty<Color>>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(TextInputBaseField<TValueType>.NativeFieldInfoPtr_s_CursorColorProperty, intPtr);
				return new CustomStyleProperty<Color>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CustomStyleProperty<Color>>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextInputBaseField<TValueType>.NativeFieldInfoPtr_s_CursorColorProperty, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x060014D1 RID: 5329 RVA: 0x00064920 File Offset: 0x00062B20
		// (set) Token: 0x060014D2 RID: 5330 RVA: 0x00064948 File Offset: 0x00062B48
		public unsafe int m_VisualInputTabIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.NativeFieldInfoPtr_m_VisualInputTabIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.NativeFieldInfoPtr_m_VisualInputTabIndex)) = value;
			}
		}

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x060014D3 RID: 5331 RVA: 0x0006496C File Offset: 0x00062B6C
		// (set) Token: 0x060014D4 RID: 5332 RVA: 0x000649A0 File Offset: 0x00062BA0
		public unsafe TextInputBaseField<TValueType>.TextInputBase m_TextInputBase
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.NativeFieldInfoPtr_m_TextInputBase);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextInputBaseField<TValueType>.TextInputBase>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.NativeFieldInfoPtr_m_TextInputBase), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x060014D5 RID: 5333 RVA: 0x000649C8 File Offset: 0x00062BC8
		// (set) Token: 0x060014D6 RID: 5334 RVA: 0x000649FC File Offset: 0x00062BFC
		public unsafe ITextHandle field_Private_ITextHandle_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.NativeFieldInfoPtr_field_Private_ITextHandle_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITextHandle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.NativeFieldInfoPtr_field_Private_ITextHandle_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x060014D7 RID: 5335 RVA: 0x00064A24 File Offset: 0x00062C24
		// (set) Token: 0x060014D8 RID: 5336 RVA: 0x00064A44 File Offset: 0x00062C44
		public new unsafe static string ussClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextInputBaseField<TValueType>.NativeFieldInfoPtr_ussClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextInputBaseField<TValueType>.NativeFieldInfoPtr_ussClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x060014D9 RID: 5337 RVA: 0x00064A5C File Offset: 0x00062C5C
		// (set) Token: 0x060014DA RID: 5338 RVA: 0x00064A7C File Offset: 0x00062C7C
		public new unsafe static string labelUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextInputBaseField<TValueType>.NativeFieldInfoPtr_labelUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextInputBaseField<TValueType>.NativeFieldInfoPtr_labelUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x060014DB RID: 5339 RVA: 0x00064A94 File Offset: 0x00062C94
		// (set) Token: 0x060014DC RID: 5340 RVA: 0x00064AB4 File Offset: 0x00062CB4
		public new unsafe static string inputUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextInputBaseField<TValueType>.NativeFieldInfoPtr_inputUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextInputBaseField<TValueType>.NativeFieldInfoPtr_inputUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x060014DD RID: 5341 RVA: 0x00064ACC File Offset: 0x00062CCC
		// (set) Token: 0x060014DE RID: 5342 RVA: 0x00064AEC File Offset: 0x00062CEC
		public unsafe static string singleLineInputUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextInputBaseField<TValueType>.NativeFieldInfoPtr_singleLineInputUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextInputBaseField<TValueType>.NativeFieldInfoPtr_singleLineInputUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x060014DF RID: 5343 RVA: 0x00064B04 File Offset: 0x00062D04
		// (set) Token: 0x060014E0 RID: 5344 RVA: 0x00064B24 File Offset: 0x00062D24
		public unsafe static string multilineInputUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextInputBaseField<TValueType>.NativeFieldInfoPtr_multilineInputUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextInputBaseField<TValueType>.NativeFieldInfoPtr_multilineInputUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x060014E1 RID: 5345 RVA: 0x00064B3C File Offset: 0x00062D3C
		// (set) Token: 0x060014E2 RID: 5346 RVA: 0x00064B5C File Offset: 0x00062D5C
		public unsafe static string textInputUssName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextInputBaseField<TValueType>.NativeFieldInfoPtr_textInputUssName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextInputBaseField<TValueType>.NativeFieldInfoPtr_textInputUssName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x060014E3 RID: 5347 RVA: 0x00064B74 File Offset: 0x00062D74
		// (set) Token: 0x060014E4 RID: 5348 RVA: 0x00064BA8 File Offset: 0x00062DA8
		public unsafe Action<bool> onIsReadOnlyChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.NativeFieldInfoPtr_onIsReadOnlyChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.NativeFieldInfoPtr_onIsReadOnlyChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x060014E7 RID: 5351 RVA: 0x00003789 File Offset: 0x00001989
		public void add_onIsReadOnlyChanged(Action<bool> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060014E8 RID: 5352 RVA: 0x00003789 File Offset: 0x00001989
		public void remove_onIsReadOnlyChanged(Action<bool> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x060014EB RID: 5355 RVA: 0x00003789 File Offset: 0x00001989
		public Color selectionColor
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x060014EC RID: 5356 RVA: 0x00003789 File Offset: 0x00001989
		public Color cursorColor
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x060014ED RID: 5357 RVA: 0x00003789 File Offset: 0x00001989
		public int cursorIndex
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x060014EE RID: 5358 RVA: 0x00003789 File Offset: 0x00001989
		public int selectIndex
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x060014F0 RID: 5360 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x060014F1 RID: 5361 RVA: 0x00003789 File Offset: 0x00001989
		public bool doubleClickSelectsWord
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x060014F2 RID: 5362 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x060014F3 RID: 5363 RVA: 0x00003789 File Offset: 0x00001989
		public bool tripleClickSelectsLine
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x060014F5 RID: 5365 RVA: 0x00003789 File Offset: 0x00001989
		public Vector2 MeasureTextSize(string textToMeasure, float width, VisualElement.MeasureMode widthMode, float height, VisualElement.MeasureMode heightMode)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x060014F6 RID: 5366 RVA: 0x00003789 File Offset: 0x00001989
		public TextEditorEventHandler editorEventHandler
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x060014F7 RID: 5367 RVA: 0x00003789 File Offset: 0x00001989
		public TextEditorEngine editorEngine
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x060014F8 RID: 5368 RVA: 0x00003789 File Offset: 0x00001989
		public bool hasFocus
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x060014F9 RID: 5369 RVA: 0x00003789 File Offset: 0x00001989
		public void SelectAll()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060014FA RID: 5370 RVA: 0x00003789 File Offset: 0x00001989
		public void SyncTextEngine()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060014FB RID: 5371 RVA: 0x00003789 File Offset: 0x00001989
		public void DrawWithTextSelectionAndCursor(MeshGenerationContext mgc, string newText)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x04000E75 RID: 3701
		private static readonly IntPtr NativeFieldInfoPtr_s_SelectionColorProperty;

		// Token: 0x04000E76 RID: 3702
		private static readonly IntPtr NativeFieldInfoPtr_s_CursorColorProperty;

		// Token: 0x04000E77 RID: 3703
		private static readonly IntPtr NativeFieldInfoPtr_m_VisualInputTabIndex;

		// Token: 0x04000E78 RID: 3704
		private static readonly IntPtr NativeFieldInfoPtr_m_TextInputBase;

		// Token: 0x04000E79 RID: 3705
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ITextHandle_0;

		// Token: 0x04000E7A RID: 3706
		private static readonly IntPtr NativeFieldInfoPtr_ussClassName;

		// Token: 0x04000E7B RID: 3707
		private static readonly IntPtr NativeFieldInfoPtr_labelUssClassName;

		// Token: 0x04000E7C RID: 3708
		private static readonly IntPtr NativeFieldInfoPtr_inputUssClassName;

		// Token: 0x04000E7D RID: 3709
		private static readonly IntPtr NativeFieldInfoPtr_singleLineInputUssClassName;

		// Token: 0x04000E7E RID: 3710
		private static readonly IntPtr NativeFieldInfoPtr_multilineInputUssClassName;

		// Token: 0x04000E7F RID: 3711
		private static readonly IntPtr NativeFieldInfoPtr_textInputUssName;

		// Token: 0x04000E80 RID: 3712
		private static readonly IntPtr NativeFieldInfoPtr_onIsReadOnlyChanged;

		// Token: 0x04000E81 RID: 3713
		private static readonly IntPtr NativeMethodInfoPtr_get_textInputBase_FamOrAssem_get_TextInputBase_TValueType_0;

		// Token: 0x04000E82 RID: 3714
		private static readonly IntPtr NativeMethodInfoPtr_set_iTextHandle_Private_set_Void_ITextHandle_0;

		// Token: 0x04000E83 RID: 3715
		private static readonly IntPtr NativeMethodInfoPtr_set_text_Protected_set_Void_String_0;

		// Token: 0x04000E84 RID: 3716
		private static readonly IntPtr NativeMethodInfoPtr_set_isReadOnly_Public_set_Void_Boolean_0;

		// Token: 0x04000E85 RID: 3717
		private static readonly IntPtr NativeMethodInfoPtr_set_isPasswordField_Public_set_Void_Boolean_0;

		// Token: 0x04000E86 RID: 3718
		private static readonly IntPtr NativeMethodInfoPtr_set_maxLength_Public_set_Void_Int32_0;

		// Token: 0x04000E87 RID: 3719
		private static readonly IntPtr NativeMethodInfoPtr_get_isDelayed_Public_get_Boolean_0;

		// Token: 0x04000E88 RID: 3720
		private static readonly IntPtr NativeMethodInfoPtr_set_isDelayed_Public_set_Void_Boolean_0;

		// Token: 0x04000E89 RID: 3721
		private static readonly IntPtr NativeMethodInfoPtr_set_maskChar_Public_set_Void_Char_0;

		// Token: 0x04000E8A RID: 3722
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_String_Int32_Char_TextInputBase_TValueType_0;

		// Token: 0x04000E8B RID: 3723
		private static readonly IntPtr NativeMethodInfoPtr_OnAttachToPanel_Private_Void_AttachToPanelEvent_0;

		// Token: 0x04000E8C RID: 3724
		private static readonly IntPtr NativeMethodInfoPtr_OnFieldCustomStyleResolved_Private_Void_CustomStyleResolvedEvent_0;

		// Token: 0x04000E8D RID: 3725
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteDefaultActionAtTarget_Protected_Virtual_Void_EventBase_0;

		// Token: 0x04000E8E RID: 3726
		private static readonly IntPtr NativeMethodInfoPtr_UpdateMixedValueContent_Protected_Virtual_Void_0;

		// Token: 0x0200018C RID: 396
		public new class UxmlTraits : BaseFieldTraits<string, UxmlStringAttributeDescription>
		{
			// Token: 0x060014FC RID: 5372 RVA: 0x00064BD0 File Offset: 0x00062DD0
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 644651, RefRangeEnd = 644652, XrefRangeStart = 644625, XrefRangeEnd = 644651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextInputBaseField<TValueType>.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060014FD RID: 5373 RVA: 0x00064C6C File Offset: 0x00062E6C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 644724, RefRangeEnd = 644725, XrefRangeStart = 644652, XrefRangeEnd = 644724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlTraits()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextInputBaseField<TValueType>.UxmlTraits>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060014FE RID: 5374 RVA: 0x00064CB8 File Offset: 0x00062EB8
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlTraits()
			{
				Il2CppClassPointerStore<TextInputBaseField<TValueType>.UxmlTraits>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TextInputBaseField<TValueType>>.NativeClassPtr, "UxmlTraits"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValueType>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextInputBaseField<TValueType>.UxmlTraits>.NativeClassPtr);
				TextInputBaseField<TValueType>.UxmlTraits.NativeFieldInfoPtr_m_MaxLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextInputBaseField<TValueType>.UxmlTraits>.NativeClassPtr, "m_MaxLength");
				TextInputBaseField<TValueType>.UxmlTraits.NativeFieldInfoPtr_m_Password = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextInputBaseField<TValueType>.UxmlTraits>.NativeClassPtr, "m_Password");
				TextInputBaseField<TValueType>.UxmlTraits.NativeFieldInfoPtr_m_MaskCharacter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextInputBaseField<TValueType>.UxmlTraits>.NativeClassPtr, "m_MaskCharacter");
				TextInputBaseField<TValueType>.UxmlTraits.NativeFieldInfoPtr_m_Text = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextInputBaseField<TValueType>.UxmlTraits>.NativeClassPtr, "m_Text");
				TextInputBaseField<TValueType>.UxmlTraits.NativeFieldInfoPtr_m_IsReadOnly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextInputBaseField<TValueType>.UxmlTraits>.NativeClassPtr, "m_IsReadOnly");
				TextInputBaseField<TValueType>.UxmlTraits.NativeFieldInfoPtr_m_IsDelayed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextInputBaseField<TValueType>.UxmlTraits>.NativeClassPtr, "m_IsDelayed");
				TextInputBaseField<TValueType>.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.UxmlTraits>.NativeClassPtr, 100665717);
				TextInputBaseField<TValueType>.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.UxmlTraits>.NativeClassPtr, 100665718);
			}

			// Token: 0x060014FF RID: 5375 RVA: 0x00064DBE File Offset: 0x00062FBE
			public UxmlTraits(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000653 RID: 1619
			// (get) Token: 0x06001500 RID: 5376 RVA: 0x00064DC8 File Offset: 0x00062FC8
			// (set) Token: 0x06001501 RID: 5377 RVA: 0x00064DFC File Offset: 0x00062FFC
			public unsafe UxmlIntAttributeDescription m_MaxLength
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.UxmlTraits.NativeFieldInfoPtr_m_MaxLength);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlIntAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.UxmlTraits.NativeFieldInfoPtr_m_MaxLength), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000654 RID: 1620
			// (get) Token: 0x06001502 RID: 5378 RVA: 0x00064E24 File Offset: 0x00063024
			// (set) Token: 0x06001503 RID: 5379 RVA: 0x00064E58 File Offset: 0x00063058
			public unsafe UxmlBoolAttributeDescription m_Password
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.UxmlTraits.NativeFieldInfoPtr_m_Password);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlBoolAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.UxmlTraits.NativeFieldInfoPtr_m_Password), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000655 RID: 1621
			// (get) Token: 0x06001504 RID: 5380 RVA: 0x00064E80 File Offset: 0x00063080
			// (set) Token: 0x06001505 RID: 5381 RVA: 0x00064EB4 File Offset: 0x000630B4
			public unsafe UxmlStringAttributeDescription m_MaskCharacter
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.UxmlTraits.NativeFieldInfoPtr_m_MaskCharacter);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlStringAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.UxmlTraits.NativeFieldInfoPtr_m_MaskCharacter), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000656 RID: 1622
			// (get) Token: 0x06001506 RID: 5382 RVA: 0x00064EDC File Offset: 0x000630DC
			// (set) Token: 0x06001507 RID: 5383 RVA: 0x00064F10 File Offset: 0x00063110
			public unsafe UxmlStringAttributeDescription m_Text
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.UxmlTraits.NativeFieldInfoPtr_m_Text);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlStringAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.UxmlTraits.NativeFieldInfoPtr_m_Text), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000657 RID: 1623
			// (get) Token: 0x06001508 RID: 5384 RVA: 0x00064F38 File Offset: 0x00063138
			// (set) Token: 0x06001509 RID: 5385 RVA: 0x00064F6C File Offset: 0x0006316C
			public unsafe UxmlBoolAttributeDescription m_IsReadOnly
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.UxmlTraits.NativeFieldInfoPtr_m_IsReadOnly);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlBoolAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.UxmlTraits.NativeFieldInfoPtr_m_IsReadOnly), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000658 RID: 1624
			// (get) Token: 0x0600150A RID: 5386 RVA: 0x00064F94 File Offset: 0x00063194
			// (set) Token: 0x0600150B RID: 5387 RVA: 0x00064FC8 File Offset: 0x000631C8
			public unsafe UxmlBoolAttributeDescription m_IsDelayed
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.UxmlTraits.NativeFieldInfoPtr_m_IsDelayed);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlBoolAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.UxmlTraits.NativeFieldInfoPtr_m_IsDelayed), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000E8F RID: 3727
			private static readonly IntPtr NativeFieldInfoPtr_m_MaxLength;

			// Token: 0x04000E90 RID: 3728
			private static readonly IntPtr NativeFieldInfoPtr_m_Password;

			// Token: 0x04000E91 RID: 3729
			private static readonly IntPtr NativeFieldInfoPtr_m_MaskCharacter;

			// Token: 0x04000E92 RID: 3730
			private static readonly IntPtr NativeFieldInfoPtr_m_Text;

			// Token: 0x04000E93 RID: 3731
			private static readonly IntPtr NativeFieldInfoPtr_m_IsReadOnly;

			// Token: 0x04000E94 RID: 3732
			private static readonly IntPtr NativeFieldInfoPtr_m_IsDelayed;

			// Token: 0x04000E95 RID: 3733
			private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0;

			// Token: 0x04000E96 RID: 3734
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200018D RID: 397
		public class TextInputBase : VisualElement
		{
			// Token: 0x0600150C RID: 5388 RVA: 0x00064FF0 File Offset: 0x000631F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644725, XrefRangeEnd = 644726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void ResetValueAndText()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_ResetValueAndText_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600150D RID: 5389 RVA: 0x00065034 File Offset: 0x00063234
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644726, XrefRangeEnd = 644727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SaveValueAndText()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_SaveValueAndText_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600150E RID: 5390 RVA: 0x00065078 File Offset: 0x00063278
			[CallerCount(0)]
			public unsafe void RestoreValueAndText()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_RestoreValueAndText_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600150F RID: 5391 RVA: 0x000650BC File Offset: 0x000632BC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644727, XrefRangeEnd = 644738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void UpdateText(string value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_UpdateText_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001510 RID: 5392 RVA: 0x00065118 File Offset: 0x00063318
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644738, XrefRangeEnd = 644744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual TValueType StringToValue(string str)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_StringToValue_Protected_Virtual_New_TValueType_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TValueType>(intPtr, false, true);
				}
			}

			// Token: 0x06001511 RID: 5393 RVA: 0x00065188 File Offset: 0x00063388
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644744, XrefRangeEnd = 644748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void UpdateValueFromText()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_UpdateValueFromText_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700066A RID: 1642
			// (get) Token: 0x06001512 RID: 5394 RVA: 0x000651CC File Offset: 0x000633CC
			public unsafe virtual bool UnityEngine.UIElements.ITextInputField.isReadOnly
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_UnityEngine_UIElements_ITextInputField_get_isReadOnly_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x1700066B RID: 1643
			// (get) Token: 0x06001513 RID: 5395 RVA: 0x0006521C File Offset: 0x0006341C
			// (set) Token: 0x06001514 RID: 5396 RVA: 0x0006526C File Offset: 0x0006346C
			public unsafe bool isReadOnly
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_get_isReadOnly_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(0)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_set_isReadOnly_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700066C RID: 1644
			// (get) Token: 0x06001515 RID: 5397 RVA: 0x000652C0 File Offset: 0x000634C0
			// (set) Token: 0x06001516 RID: 5398 RVA: 0x00065310 File Offset: 0x00063510
			public unsafe int maxLength
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_get_maxLength_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(0)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_set_maxLength_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700066D RID: 1645
			// (get) Token: 0x06001517 RID: 5399 RVA: 0x00065364 File Offset: 0x00063564
			// (set) Token: 0x06001518 RID: 5400 RVA: 0x000653B4 File Offset: 0x000635B4
			public unsafe char maskChar
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_get_maskChar_Public_get_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(0)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_set_maskChar_Public_set_Void_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700066E RID: 1646
			// (get) Token: 0x06001519 RID: 5401 RVA: 0x00065408 File Offset: 0x00063608
			// (set) Token: 0x0600151A RID: 5402 RVA: 0x00065464 File Offset: 0x00063664
			public unsafe virtual bool isPasswordField
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_get_isPasswordField_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(0)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_set_isPasswordField_Public_Virtual_New_set_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700066F RID: 1647
			// (get) Token: 0x0600151B RID: 5403 RVA: 0x000654C4 File Offset: 0x000636C4
			// (set) Token: 0x0600151C RID: 5404 RVA: 0x00065514 File Offset: 0x00063714
			public unsafe virtual bool doubleClickSelectsWord
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_get_doubleClickSelectsWord_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(0)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_set_doubleClickSelectsWord_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000670 RID: 1648
			// (get) Token: 0x0600151D RID: 5405 RVA: 0x00065568 File Offset: 0x00063768
			// (set) Token: 0x0600151E RID: 5406 RVA: 0x000655B8 File Offset: 0x000637B8
			public unsafe virtual bool tripleClickSelectsLine
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_get_tripleClickSelectsLine_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(0)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_set_tripleClickSelectsLine_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000671 RID: 1649
			// (get) Token: 0x0600151F RID: 5407 RVA: 0x0006560C File Offset: 0x0006380C
			// (set) Token: 0x06001520 RID: 5408 RVA: 0x0006565C File Offset: 0x0006385C
			public unsafe bool isDelayed
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_get_isDelayed_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(0)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_set_isDelayed_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000672 RID: 1650
			// (get) Token: 0x06001521 RID: 5409 RVA: 0x000656B0 File Offset: 0x000638B0
			public unsafe bool isDragging
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_get_isDragging_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000673 RID: 1651
			// (get) Token: 0x06001522 RID: 5410 RVA: 0x00065700 File Offset: 0x00063900
			public unsafe bool touchScreenTextField
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644748, XrefRangeEnd = 644749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_get_touchScreenTextField_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000674 RID: 1652
			// (get) Token: 0x06001523 RID: 5411 RVA: 0x00065750 File Offset: 0x00063950
			public unsafe bool touchScreenTextFieldChanged
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_get_touchScreenTextFieldChanged_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000675 RID: 1653
			// (get) Token: 0x06001524 RID: 5412 RVA: 0x000657A0 File Offset: 0x000639A0
			public unsafe Color selectionColor
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_get_selectionColor_Public_get_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000676 RID: 1654
			// (get) Token: 0x06001525 RID: 5413 RVA: 0x000657F0 File Offset: 0x000639F0
			public unsafe Color cursorColor
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_get_cursorColor_Public_get_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000677 RID: 1655
			// (get) Token: 0x06001526 RID: 5414 RVA: 0x00065840 File Offset: 0x00063A40
			public unsafe bool hasFocus
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_get_hasFocus_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000678 RID: 1656
			// (get) Token: 0x06001527 RID: 5415 RVA: 0x00065890 File Offset: 0x00063A90
			// (set) Token: 0x06001528 RID: 5416 RVA: 0x000658E8 File Offset: 0x00063AE8
			public unsafe TextEditorEventHandler editorEventHandler
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_get_editorEventHandler_Internal_get_TextEditorEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextEditorEventHandler>(intPtr3) : null;
				}
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644749, XrefRangeEnd = 644750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_set_editorEventHandler_Private_set_Void_TextEditorEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000679 RID: 1657
			// (get) Token: 0x06001529 RID: 5417 RVA: 0x00065944 File Offset: 0x00063B44
			// (set) Token: 0x0600152A RID: 5418 RVA: 0x0006599C File Offset: 0x00063B9C
			public unsafe TextEditorEngine editorEngine
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_get_editorEngine_Internal_get_TextEditorEngine_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextEditorEngine>(intPtr3) : null;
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_set_editorEngine_Private_set_Void_TextEditorEngine_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700067A RID: 1658
			// (get) Token: 0x0600152B RID: 5419 RVA: 0x000659F8 File Offset: 0x00063BF8
			// (set) Token: 0x0600152C RID: 5420 RVA: 0x00065A44 File Offset: 0x00063C44
			public unsafe virtual string text
			{
				[CallerCount(2)]
				[CachedScanResults(RefRangeStart = 644750, RefRangeEnd = 644752, XrefRangeStart = 644750, XrefRangeEnd = 644750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_get_text_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 644756, RefRangeEnd = 644757, XrefRangeStart = 644752, XrefRangeEnd = 644756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_set_text_Public_Virtual_Final_New_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x0600152D RID: 5421 RVA: 0x00065AA0 File Offset: 0x00063CA0
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 644819, RefRangeEnd = 644823, XrefRangeStart = 644757, XrefRangeEnd = 644819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TextInputBase()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600152E RID: 5422 RVA: 0x00065AEC File Offset: 0x00063CEC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644823, XrefRangeEnd = 644828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void InitTextEditorEventHandler()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_InitTextEditorEventHandler_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600152F RID: 5423 RVA: 0x00065B30 File Offset: 0x00063D30
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644828, XrefRangeEnd = 644830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DropdownMenuAction.Status CutActionStatus(DropdownMenuAction a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_CutActionStatus_Private_Status_DropdownMenuAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001530 RID: 5424 RVA: 0x00065B98 File Offset: 0x00063D98
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644830, XrefRangeEnd = 644832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DropdownMenuAction.Status CopyActionStatus(DropdownMenuAction a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_CopyActionStatus_Private_Status_DropdownMenuAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001531 RID: 5425 RVA: 0x00065C00 File Offset: 0x00063E00
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644832, XrefRangeEnd = 644834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DropdownMenuAction.Status PasteActionStatus(DropdownMenuAction a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_PasteActionStatus_Private_Status_DropdownMenuAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001532 RID: 5426 RVA: 0x00065C68 File Offset: 0x00063E68
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644834, XrefRangeEnd = 644844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void ProcessMenuCommand(string command)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(command);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_ProcessMenuCommand_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001533 RID: 5427 RVA: 0x00065CC4 File Offset: 0x00063EC4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644844, XrefRangeEnd = 644846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Cut(DropdownMenuAction a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_Cut_Private_Void_DropdownMenuAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001534 RID: 5428 RVA: 0x00065D20 File Offset: 0x00063F20
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644846, XrefRangeEnd = 644848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Copy(DropdownMenuAction a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_Copy_Private_Void_DropdownMenuAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001535 RID: 5429 RVA: 0x00065D7C File Offset: 0x00063F7C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644848, XrefRangeEnd = 644850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Paste(DropdownMenuAction a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_Paste_Private_Void_DropdownMenuAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001536 RID: 5430 RVA: 0x00065DD8 File Offset: 0x00063FD8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644850, XrefRangeEnd = 644862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void OnInputCustomStyleResolved(CustomStyleResolvedEvent e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_OnInputCustomStyleResolved_Internal_Void_CustomStyleResolvedEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001537 RID: 5431 RVA: 0x00065E34 File Offset: 0x00064034
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644862, XrefRangeEnd = 644874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void OnAttachToPanel(AttachToPanelEvent attachEvent)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(attachEvent);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_OnAttachToPanel_Private_Void_AttachToPanelEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001538 RID: 5432 RVA: 0x00065E90 File Offset: 0x00064090
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 644880, RefRangeEnd = 644881, XrefRangeStart = 644874, XrefRangeEnd = 644880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void SyncTextEngine()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_SyncTextEngine_Internal_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001539 RID: 5433 RVA: 0x00065EE0 File Offset: 0x000640E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644881, XrefRangeEnd = 644882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string CullString(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_CullString_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x0600153A RID: 5434 RVA: 0x00065F44 File Offset: 0x00064144
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644882, XrefRangeEnd = 644895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void OnGenerateVisualContent(MeshGenerationContext mgc)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(mgc);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_OnGenerateVisualContent_Internal_Void_MeshGenerationContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600153B RID: 5435 RVA: 0x00065FA0 File Offset: 0x000641A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644895, XrefRangeEnd = 645004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void DrawWithTextSelectionAndCursor(MeshGenerationContext mgc, string newText, float pixelsPerPoint)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(mgc);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(newText);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pixelsPerPoint;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_DrawWithTextSelectionAndCursor_Internal_Void_MeshGenerationContext_String_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600153C RID: 5436 RVA: 0x00066024 File Offset: 0x00064224
			[CallerCount(0)]
			public unsafe virtual bool AcceptCharacter(char c)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref c;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_AcceptCharacter_Internal_Virtual_New_Boolean_Char_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600153D RID: 5437 RVA: 0x00066094 File Offset: 0x00064294
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645004, XrefRangeEnd = 645036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void BuildContextualMenu(ContextualMenuPopulateEvent evt)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_BuildContextualMenu_Protected_Virtual_New_Void_ContextualMenuPopulateEvent_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600153E RID: 5438 RVA: 0x000660F8 File Offset: 0x000642F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645036, XrefRangeEnd = 645038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void OnDetectFocusChange()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_OnDetectFocusChange_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600153F RID: 5439 RVA: 0x0006613C File Offset: 0x0006433C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645038, XrefRangeEnd = 645040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void OnCursorIndexChange()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_OnCursorIndexChange_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001540 RID: 5440 RVA: 0x00066180 File Offset: 0x00064380
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645040, XrefRangeEnd = 645044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Vector2 DoMeasure(float desiredWidth, VisualElement.MeasureMode widthMode, float desiredHeight, VisualElement.MeasureMode heightMode)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref desiredWidth;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref widthMode;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref desiredHeight;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref heightMode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_DoMeasure_FamOrAssem_Virtual_Vector2_Single_MeasureMode_Single_MeasureMode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001541 RID: 5441 RVA: 0x00066228 File Offset: 0x00064428
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 645046, RefRangeEnd = 645047, XrefRangeStart = 645044, XrefRangeEnd = 645046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void ExecuteDefaultActionDisabledAtTarget(EventBase evt)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_ExecuteDefaultActionDisabledAtTarget_Internal_Virtual_Void_EventBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001542 RID: 5442 RVA: 0x0006628C File Offset: 0x0006448C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 645046, RefRangeEnd = 645047, XrefRangeStart = 645046, XrefRangeEnd = 645047, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void ExecuteDefaultActionAtTarget(EventBase evt)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_ExecuteDefaultActionAtTarget_Protected_Virtual_Void_EventBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001543 RID: 5443 RVA: 0x000662F0 File Offset: 0x000644F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645047, XrefRangeEnd = 645110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void ProcessEventAtTarget(EventBase evt)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_ProcessEventAtTarget_Private_Void_EventBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001544 RID: 5444 RVA: 0x0006634C File Offset: 0x0006454C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 645112, RefRangeEnd = 645113, XrefRangeStart = 645110, XrefRangeEnd = 645112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void ExecuteDefaultAction(EventBase evt)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_ExecuteDefaultAction_Protected_Virtual_Void_EventBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x1700067B RID: 1659
			// (get) Token: 0x06001545 RID: 5445 RVA: 0x000663B0 File Offset: 0x000645B0
			public unsafe virtual bool UnityEngine.UIElements.ITextInputField.hasFocus
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_UnityEngine_UIElements_ITextInputField_get_hasFocus_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001546 RID: 5446 RVA: 0x00066400 File Offset: 0x00064600
			[CallerCount(0)]
			public unsafe virtual void UnityEngine_UIElements_ITextInputField_SyncTextEngine()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_UnityEngine_UIElements_ITextInputField_SyncTextEngine_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001547 RID: 5447 RVA: 0x00066444 File Offset: 0x00064644
			[CallerCount(0)]
			public unsafe virtual bool UnityEngine_UIElements_ITextInputField_AcceptCharacter(char c)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref c;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_UnityEngine_UIElements_ITextInputField_AcceptCharacter_Private_Virtual_Final_New_Boolean_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001548 RID: 5448 RVA: 0x000664A8 File Offset: 0x000646A8
			[CallerCount(0)]
			public unsafe virtual string UnityEngine_UIElements_ITextInputField_CullString(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_UnityEngine_UIElements_ITextInputField_CullString_Private_Virtual_Final_New_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06001549 RID: 5449 RVA: 0x0006650C File Offset: 0x0006470C
			[CallerCount(0)]
			public unsafe virtual void UnityEngine_UIElements_ITextInputField_UpdateText(string value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_UnityEngine_UIElements_ITextInputField_UpdateText_Private_Virtual_Final_New_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x1700067C RID: 1660
			// (get) Token: 0x0600154A RID: 5450 RVA: 0x00066568 File Offset: 0x00064768
			public unsafe virtual TextEditorEngine UnityEngine.UIElements.ITextInputField.editorEngine
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_UnityEngine_UIElements_ITextInputField_get_editorEngine_Private_Virtual_Final_New_get_TextEditorEngine_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextEditorEngine>(intPtr3) : null;
				}
			}

			// Token: 0x1700067D RID: 1661
			// (get) Token: 0x0600154B RID: 5451 RVA: 0x000665C0 File Offset: 0x000647C0
			public unsafe virtual bool UnityEngine.UIElements.ITextInputField.isDelayed
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 645113, RefRangeEnd = 645114, XrefRangeStart = 645113, XrefRangeEnd = 645113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_UnityEngine_UIElements_ITextInputField_get_isDelayed_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600154C RID: 5452 RVA: 0x00066610 File Offset: 0x00064810
			[CallerCount(0)]
			public unsafe virtual void UnityEngine_UIElements_ITextInputField_UpdateValueFromText()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_UnityEngine_UIElements_ITextInputField_UpdateValueFromText_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600154D RID: 5453 RVA: 0x00066654 File Offset: 0x00064854
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645114, XrefRangeEnd = 645122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void DeferGUIStyleRectSync()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_DeferGUIStyleRectSync_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600154E RID: 5454 RVA: 0x00066698 File Offset: 0x00064898
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645122, XrefRangeEnd = 645156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void OnPercentResolved(GeometryChangedEvent evt)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_OnPercentResolved_Private_Void_GeometryChangedEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600154F RID: 5455 RVA: 0x000666F4 File Offset: 0x000648F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645156, XrefRangeEnd = 645192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void SyncGUIStyle(TextInputBaseField<TValueType>.TextInputBase textInput, GUIStyle style)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(textInput);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(style);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_SyncGUIStyle_Private_Static_Void_TextInputBase_TValueType_GUIStyle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001550 RID: 5456 RVA: 0x00066758 File Offset: 0x00064958
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645192, XrefRangeEnd = 645201, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool IsLayoutUsingPercent(VisualElement ve)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_IsLayoutUsingPercent_Private_Static_Boolean_VisualElement_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001551 RID: 5457 RVA: 0x000667B0 File Offset: 0x000649B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645201, XrefRangeEnd = 645206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void AssignRect(RectOffset rect, int left, int top, int right, int bottom)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(rect);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref left;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref top;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref right;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bottom;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_AssignRect_Private_Static_Void_RectOffset_Int32_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001552 RID: 5458 RVA: 0x00066848 File Offset: 0x00064A48
			[CallerCount(0)]
			public unsafe void _ProcessEventAtTarget_b__99_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr__ProcessEventAtTarget_b__99_0_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001553 RID: 5459 RVA: 0x0006688C File Offset: 0x00064A8C
			// Note: this type is marked as 'beforefieldinit'.
			static TextInputBase()
			{
				Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TextInputBaseField<TValueType>>.NativeClassPtr, "TextInputBase"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValueType>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr);
				TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_m_OriginalText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, "m_OriginalText");
				TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, "<isReadOnly>k__BackingField");
				TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, "<maxLength>k__BackingField");
				TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_field_Private_Char_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, "<maskChar>k__BackingField");
				TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, "<isPasswordField>k__BackingField");
				TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_field_Private_Boolean_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, "<doubleClickSelectsWord>k__BackingField");
				TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_field_Private_Boolean_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, "<tripleClickSelectsLine>k__BackingField");
				TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_field_Private_Boolean_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, "<isDelayed>k__BackingField");
				TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_field_Private_Boolean_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, "<isDragging>k__BackingField");
				TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_m_TouchScreenTextFieldInitialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, "m_TouchScreenTextFieldInitialized");
				TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_m_HardwareKeyboardPoller = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, "m_HardwareKeyboardPoller");
				TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_m_SelectionColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, "m_SelectionColor");
				TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_m_CursorColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, "m_CursorColor");
				TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_field_Private_TextEditorEventHandler_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, "<editorEventHandler>k__BackingField");
				TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_field_Private_TextEditorEngine_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, "<editorEngine>k__BackingField");
				TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_m_TextHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, "m_TextHandle");
				TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_m_Text = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, "m_Text");
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_ResetValueAndText_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665719);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_SaveValueAndText_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665720);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_RestoreValueAndText_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665721);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_UpdateText_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665722);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_StringToValue_Protected_Virtual_New_TValueType_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665723);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_UpdateValueFromText_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665724);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_UnityEngine_UIElements_ITextInputField_get_isReadOnly_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665725);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_get_isReadOnly_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665726);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_set_isReadOnly_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665727);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_get_maxLength_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665728);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_set_maxLength_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665729);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_get_maskChar_Public_get_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665730);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_set_maskChar_Public_set_Void_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665731);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_get_isPasswordField_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665732);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_set_isPasswordField_Public_Virtual_New_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665733);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_get_doubleClickSelectsWord_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665734);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_set_doubleClickSelectsWord_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665735);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_get_tripleClickSelectsLine_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665736);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_set_tripleClickSelectsLine_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665737);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_get_isDelayed_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665738);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_set_isDelayed_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665739);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_get_isDragging_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665740);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_get_touchScreenTextField_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665741);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_get_touchScreenTextFieldChanged_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665742);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_get_selectionColor_Public_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665743);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_get_cursorColor_Public_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665744);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_get_hasFocus_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665745);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_get_editorEventHandler_Internal_get_TextEditorEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665746);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_set_editorEventHandler_Private_set_Void_TextEditorEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665747);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_get_editorEngine_Internal_get_TextEditorEngine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665748);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_set_editorEngine_Private_set_Void_TextEditorEngine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665749);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_get_text_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665750);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_set_text_Public_Virtual_Final_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665751);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665752);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_InitTextEditorEventHandler_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665753);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_CutActionStatus_Private_Status_DropdownMenuAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665754);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_CopyActionStatus_Private_Status_DropdownMenuAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665755);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_PasteActionStatus_Private_Status_DropdownMenuAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665756);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_ProcessMenuCommand_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665757);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_Cut_Private_Void_DropdownMenuAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665758);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_Copy_Private_Void_DropdownMenuAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665759);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_Paste_Private_Void_DropdownMenuAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665760);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_OnInputCustomStyleResolved_Internal_Void_CustomStyleResolvedEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665761);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_OnAttachToPanel_Private_Void_AttachToPanelEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665762);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_SyncTextEngine_Internal_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665763);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_CullString_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665764);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_OnGenerateVisualContent_Internal_Void_MeshGenerationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665765);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_DrawWithTextSelectionAndCursor_Internal_Void_MeshGenerationContext_String_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665766);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_AcceptCharacter_Internal_Virtual_New_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665767);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_BuildContextualMenu_Protected_Virtual_New_Void_ContextualMenuPopulateEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665768);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_OnDetectFocusChange_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665769);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_OnCursorIndexChange_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665770);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_DoMeasure_FamOrAssem_Virtual_Vector2_Single_MeasureMode_Single_MeasureMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665771);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_ExecuteDefaultActionDisabledAtTarget_Internal_Virtual_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665772);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_ExecuteDefaultActionAtTarget_Protected_Virtual_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665773);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_ProcessEventAtTarget_Private_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665774);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_ExecuteDefaultAction_Protected_Virtual_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665775);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_UnityEngine_UIElements_ITextInputField_get_hasFocus_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665776);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_UnityEngine_UIElements_ITextInputField_SyncTextEngine_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665777);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_UnityEngine_UIElements_ITextInputField_AcceptCharacter_Private_Virtual_Final_New_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665778);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_UnityEngine_UIElements_ITextInputField_CullString_Private_Virtual_Final_New_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665779);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_UnityEngine_UIElements_ITextInputField_UpdateText_Private_Virtual_Final_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665780);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_UnityEngine_UIElements_ITextInputField_get_editorEngine_Private_Virtual_Final_New_get_TextEditorEngine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665781);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_UnityEngine_UIElements_ITextInputField_get_isDelayed_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665782);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_UnityEngine_UIElements_ITextInputField_UpdateValueFromText_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665783);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_DeferGUIStyleRectSync_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665784);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_OnPercentResolved_Private_Void_GeometryChangedEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665785);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_SyncGUIStyle_Private_Static_Void_TextInputBase_TValueType_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665786);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_IsLayoutUsingPercent_Private_Static_Boolean_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665787);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr_AssignRect_Private_Static_Void_RectOffset_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665788);
				TextInputBaseField<TValueType>.TextInputBase.NativeMethodInfoPtr__ProcessEventAtTarget_b__99_0_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextInputBaseField<TValueType>.TextInputBase>.NativeClassPtr, 100665789);
			}

			// Token: 0x06001554 RID: 5460 RVA: 0x00003CDC File Offset: 0x00001EDC
			public TextInputBase(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000659 RID: 1625
			// (get) Token: 0x06001555 RID: 5461 RVA: 0x00066FD4 File Offset: 0x000651D4
			// (set) Token: 0x06001556 RID: 5462 RVA: 0x00066FFD File Offset: 0x000651FD
			public unsafe string m_OriginalText
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_m_OriginalText);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_m_OriginalText), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700065A RID: 1626
			// (get) Token: 0x06001557 RID: 5463 RVA: 0x00067024 File Offset: 0x00065224
			// (set) Token: 0x06001558 RID: 5464 RVA: 0x0006704C File Offset: 0x0006524C
			public new unsafe bool field_Private_Boolean_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_field_Private_Boolean_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
				}
			}

			// Token: 0x1700065B RID: 1627
			// (get) Token: 0x06001559 RID: 5465 RVA: 0x00067070 File Offset: 0x00065270
			// (set) Token: 0x0600155A RID: 5466 RVA: 0x00067098 File Offset: 0x00065298
			public new unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x1700065C RID: 1628
			// (get) Token: 0x0600155B RID: 5467 RVA: 0x000670BC File Offset: 0x000652BC
			// (set) Token: 0x0600155C RID: 5468 RVA: 0x000670E4 File Offset: 0x000652E4
			public unsafe char field_Private_Char_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_field_Private_Char_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_field_Private_Char_0)) = value;
				}
			}

			// Token: 0x1700065D RID: 1629
			// (get) Token: 0x0600155D RID: 5469 RVA: 0x00067108 File Offset: 0x00065308
			// (set) Token: 0x0600155E RID: 5470 RVA: 0x00067130 File Offset: 0x00065330
			public new unsafe bool field_Private_Boolean_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_field_Private_Boolean_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
				}
			}

			// Token: 0x1700065E RID: 1630
			// (get) Token: 0x0600155F RID: 5471 RVA: 0x00067154 File Offset: 0x00065354
			// (set) Token: 0x06001560 RID: 5472 RVA: 0x0006717C File Offset: 0x0006537C
			public new unsafe bool field_Private_Boolean_2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_field_Private_Boolean_2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_field_Private_Boolean_2)) = value;
				}
			}

			// Token: 0x1700065F RID: 1631
			// (get) Token: 0x06001561 RID: 5473 RVA: 0x000671A0 File Offset: 0x000653A0
			// (set) Token: 0x06001562 RID: 5474 RVA: 0x000671C8 File Offset: 0x000653C8
			public unsafe bool field_Private_Boolean_3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_field_Private_Boolean_3);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_field_Private_Boolean_3)) = value;
				}
			}

			// Token: 0x17000660 RID: 1632
			// (get) Token: 0x06001563 RID: 5475 RVA: 0x000671EC File Offset: 0x000653EC
			// (set) Token: 0x06001564 RID: 5476 RVA: 0x00067214 File Offset: 0x00065414
			public unsafe bool field_Private_Boolean_4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_field_Private_Boolean_4);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_field_Private_Boolean_4)) = value;
				}
			}

			// Token: 0x17000661 RID: 1633
			// (get) Token: 0x06001565 RID: 5477 RVA: 0x00067238 File Offset: 0x00065438
			// (set) Token: 0x06001566 RID: 5478 RVA: 0x00067260 File Offset: 0x00065460
			public unsafe bool field_Private_Boolean_5
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_field_Private_Boolean_5);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_field_Private_Boolean_5)) = value;
				}
			}

			// Token: 0x17000662 RID: 1634
			// (get) Token: 0x06001567 RID: 5479 RVA: 0x00067284 File Offset: 0x00065484
			// (set) Token: 0x06001568 RID: 5480 RVA: 0x000672AC File Offset: 0x000654AC
			public unsafe bool m_TouchScreenTextFieldInitialized
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_m_TouchScreenTextFieldInitialized);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_m_TouchScreenTextFieldInitialized)) = value;
				}
			}

			// Token: 0x17000663 RID: 1635
			// (get) Token: 0x06001569 RID: 5481 RVA: 0x000672D0 File Offset: 0x000654D0
			// (set) Token: 0x0600156A RID: 5482 RVA: 0x00067304 File Offset: 0x00065504
			public unsafe IVisualElementScheduledItem m_HardwareKeyboardPoller
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_m_HardwareKeyboardPoller);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IVisualElementScheduledItem>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_m_HardwareKeyboardPoller), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000664 RID: 1636
			// (get) Token: 0x0600156B RID: 5483 RVA: 0x0006732C File Offset: 0x0006552C
			// (set) Token: 0x0600156C RID: 5484 RVA: 0x00067354 File Offset: 0x00065554
			public unsafe Color m_SelectionColor
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_m_SelectionColor);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_m_SelectionColor)) = value;
				}
			}

			// Token: 0x17000665 RID: 1637
			// (get) Token: 0x0600156D RID: 5485 RVA: 0x00067378 File Offset: 0x00065578
			// (set) Token: 0x0600156E RID: 5486 RVA: 0x000673A0 File Offset: 0x000655A0
			public unsafe Color m_CursorColor
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_m_CursorColor);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_m_CursorColor)) = value;
				}
			}

			// Token: 0x17000666 RID: 1638
			// (get) Token: 0x0600156F RID: 5487 RVA: 0x000673C4 File Offset: 0x000655C4
			// (set) Token: 0x06001570 RID: 5488 RVA: 0x000673F8 File Offset: 0x000655F8
			public unsafe TextEditorEventHandler field_Private_TextEditorEventHandler_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_field_Private_TextEditorEventHandler_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextEditorEventHandler>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_field_Private_TextEditorEventHandler_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000667 RID: 1639
			// (get) Token: 0x06001571 RID: 5489 RVA: 0x00067420 File Offset: 0x00065620
			// (set) Token: 0x06001572 RID: 5490 RVA: 0x00067454 File Offset: 0x00065654
			public unsafe TextEditorEngine field_Private_TextEditorEngine_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_field_Private_TextEditorEngine_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextEditorEngine>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_field_Private_TextEditorEngine_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000668 RID: 1640
			// (get) Token: 0x06001573 RID: 5491 RVA: 0x0006747C File Offset: 0x0006567C
			// (set) Token: 0x06001574 RID: 5492 RVA: 0x000674B0 File Offset: 0x000656B0
			public unsafe ITextHandle m_TextHandle
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_m_TextHandle);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITextHandle>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_m_TextHandle), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000669 RID: 1641
			// (get) Token: 0x06001575 RID: 5493 RVA: 0x000674D8 File Offset: 0x000656D8
			// (set) Token: 0x06001576 RID: 5494 RVA: 0x00067501 File Offset: 0x00065701
			public unsafe string m_Text
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_m_Text);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextInputBaseField<TValueType>.TextInputBase.NativeFieldInfoPtr_m_Text), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000E97 RID: 3735
			private static readonly IntPtr NativeFieldInfoPtr_m_OriginalText;

			// Token: 0x04000E98 RID: 3736
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

			// Token: 0x04000E99 RID: 3737
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04000E9A RID: 3738
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Char_0;

			// Token: 0x04000E9B RID: 3739
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

			// Token: 0x04000E9C RID: 3740
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_2;

			// Token: 0x04000E9D RID: 3741
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_3;

			// Token: 0x04000E9E RID: 3742
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_4;

			// Token: 0x04000E9F RID: 3743
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_5;

			// Token: 0x04000EA0 RID: 3744
			private static readonly IntPtr NativeFieldInfoPtr_m_TouchScreenTextFieldInitialized;

			// Token: 0x04000EA1 RID: 3745
			private static readonly IntPtr NativeFieldInfoPtr_m_HardwareKeyboardPoller;

			// Token: 0x04000EA2 RID: 3746
			private static readonly IntPtr NativeFieldInfoPtr_m_SelectionColor;

			// Token: 0x04000EA3 RID: 3747
			private static readonly IntPtr NativeFieldInfoPtr_m_CursorColor;

			// Token: 0x04000EA4 RID: 3748
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_TextEditorEventHandler_0;

			// Token: 0x04000EA5 RID: 3749
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_TextEditorEngine_0;

			// Token: 0x04000EA6 RID: 3750
			private static readonly IntPtr NativeFieldInfoPtr_m_TextHandle;

			// Token: 0x04000EA7 RID: 3751
			private static readonly IntPtr NativeFieldInfoPtr_m_Text;

			// Token: 0x04000EA8 RID: 3752
			private static readonly IntPtr NativeMethodInfoPtr_ResetValueAndText_Public_Void_0;

			// Token: 0x04000EA9 RID: 3753
			private static readonly IntPtr NativeMethodInfoPtr_SaveValueAndText_Private_Void_0;

			// Token: 0x04000EAA RID: 3754
			private static readonly IntPtr NativeMethodInfoPtr_RestoreValueAndText_Private_Void_0;

			// Token: 0x04000EAB RID: 3755
			private static readonly IntPtr NativeMethodInfoPtr_UpdateText_Private_Void_String_0;

			// Token: 0x04000EAC RID: 3756
			private static readonly IntPtr NativeMethodInfoPtr_StringToValue_Protected_Virtual_New_TValueType_String_0;

			// Token: 0x04000EAD RID: 3757
			private static readonly IntPtr NativeMethodInfoPtr_UpdateValueFromText_Internal_Void_0;

			// Token: 0x04000EAE RID: 3758
			private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_ITextInputField_get_isReadOnly_Private_Virtual_Final_New_get_Boolean_0;

			// Token: 0x04000EAF RID: 3759
			private static readonly IntPtr NativeMethodInfoPtr_get_isReadOnly_Public_get_Boolean_0;

			// Token: 0x04000EB0 RID: 3760
			private static readonly IntPtr NativeMethodInfoPtr_set_isReadOnly_Public_set_Void_Boolean_0;

			// Token: 0x04000EB1 RID: 3761
			private static readonly IntPtr NativeMethodInfoPtr_get_maxLength_Public_get_Int32_0;

			// Token: 0x04000EB2 RID: 3762
			private static readonly IntPtr NativeMethodInfoPtr_set_maxLength_Public_set_Void_Int32_0;

			// Token: 0x04000EB3 RID: 3763
			private static readonly IntPtr NativeMethodInfoPtr_get_maskChar_Public_get_Char_0;

			// Token: 0x04000EB4 RID: 3764
			private static readonly IntPtr NativeMethodInfoPtr_set_maskChar_Public_set_Void_Char_0;

			// Token: 0x04000EB5 RID: 3765
			private static readonly IntPtr NativeMethodInfoPtr_get_isPasswordField_Public_Virtual_New_get_Boolean_0;

			// Token: 0x04000EB6 RID: 3766
			private static readonly IntPtr NativeMethodInfoPtr_set_isPasswordField_Public_Virtual_New_set_Void_Boolean_0;

			// Token: 0x04000EB7 RID: 3767
			private static readonly IntPtr NativeMethodInfoPtr_get_doubleClickSelectsWord_Public_Virtual_Final_New_get_Boolean_0;

			// Token: 0x04000EB8 RID: 3768
			private static readonly IntPtr NativeMethodInfoPtr_set_doubleClickSelectsWord_Public_set_Void_Boolean_0;

			// Token: 0x04000EB9 RID: 3769
			private static readonly IntPtr NativeMethodInfoPtr_get_tripleClickSelectsLine_Public_Virtual_Final_New_get_Boolean_0;

			// Token: 0x04000EBA RID: 3770
			private static readonly IntPtr NativeMethodInfoPtr_set_tripleClickSelectsLine_Public_set_Void_Boolean_0;

			// Token: 0x04000EBB RID: 3771
			private static readonly IntPtr NativeMethodInfoPtr_get_isDelayed_Internal_get_Boolean_0;

			// Token: 0x04000EBC RID: 3772
			private static readonly IntPtr NativeMethodInfoPtr_set_isDelayed_Internal_set_Void_Boolean_0;

			// Token: 0x04000EBD RID: 3773
			private static readonly IntPtr NativeMethodInfoPtr_get_isDragging_Internal_get_Boolean_0;

			// Token: 0x04000EBE RID: 3774
			private static readonly IntPtr NativeMethodInfoPtr_get_touchScreenTextField_Private_get_Boolean_0;

			// Token: 0x04000EBF RID: 3775
			private static readonly IntPtr NativeMethodInfoPtr_get_touchScreenTextFieldChanged_Private_get_Boolean_0;

			// Token: 0x04000EC0 RID: 3776
			private static readonly IntPtr NativeMethodInfoPtr_get_selectionColor_Public_get_Color_0;

			// Token: 0x04000EC1 RID: 3777
			private static readonly IntPtr NativeMethodInfoPtr_get_cursorColor_Public_get_Color_0;

			// Token: 0x04000EC2 RID: 3778
			private static readonly IntPtr NativeMethodInfoPtr_get_hasFocus_Internal_get_Boolean_0;

			// Token: 0x04000EC3 RID: 3779
			private static readonly IntPtr NativeMethodInfoPtr_get_editorEventHandler_Internal_get_TextEditorEventHandler_0;

			// Token: 0x04000EC4 RID: 3780
			private static readonly IntPtr NativeMethodInfoPtr_set_editorEventHandler_Private_set_Void_TextEditorEventHandler_0;

			// Token: 0x04000EC5 RID: 3781
			private static readonly IntPtr NativeMethodInfoPtr_get_editorEngine_Internal_get_TextEditorEngine_0;

			// Token: 0x04000EC6 RID: 3782
			private static readonly IntPtr NativeMethodInfoPtr_set_editorEngine_Private_set_Void_TextEditorEngine_0;

			// Token: 0x04000EC7 RID: 3783
			private static readonly IntPtr NativeMethodInfoPtr_get_text_Public_Virtual_Final_New_get_String_0;

			// Token: 0x04000EC8 RID: 3784
			private static readonly IntPtr NativeMethodInfoPtr_set_text_Public_Virtual_Final_New_set_Void_String_0;

			// Token: 0x04000EC9 RID: 3785
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

			// Token: 0x04000ECA RID: 3786
			private static readonly IntPtr NativeMethodInfoPtr_InitTextEditorEventHandler_Private_Void_0;

			// Token: 0x04000ECB RID: 3787
			private static readonly IntPtr NativeMethodInfoPtr_CutActionStatus_Private_Status_DropdownMenuAction_0;

			// Token: 0x04000ECC RID: 3788
			private static readonly IntPtr NativeMethodInfoPtr_CopyActionStatus_Private_Status_DropdownMenuAction_0;

			// Token: 0x04000ECD RID: 3789
			private static readonly IntPtr NativeMethodInfoPtr_PasteActionStatus_Private_Status_DropdownMenuAction_0;

			// Token: 0x04000ECE RID: 3790
			private static readonly IntPtr NativeMethodInfoPtr_ProcessMenuCommand_Private_Void_String_0;

			// Token: 0x04000ECF RID: 3791
			private static readonly IntPtr NativeMethodInfoPtr_Cut_Private_Void_DropdownMenuAction_0;

			// Token: 0x04000ED0 RID: 3792
			private static readonly IntPtr NativeMethodInfoPtr_Copy_Private_Void_DropdownMenuAction_0;

			// Token: 0x04000ED1 RID: 3793
			private static readonly IntPtr NativeMethodInfoPtr_Paste_Private_Void_DropdownMenuAction_0;

			// Token: 0x04000ED2 RID: 3794
			private static readonly IntPtr NativeMethodInfoPtr_OnInputCustomStyleResolved_Internal_Void_CustomStyleResolvedEvent_0;

			// Token: 0x04000ED3 RID: 3795
			private static readonly IntPtr NativeMethodInfoPtr_OnAttachToPanel_Private_Void_AttachToPanelEvent_0;

			// Token: 0x04000ED4 RID: 3796
			private static readonly IntPtr NativeMethodInfoPtr_SyncTextEngine_Internal_Virtual_New_Void_0;

			// Token: 0x04000ED5 RID: 3797
			private static readonly IntPtr NativeMethodInfoPtr_CullString_Internal_String_String_0;

			// Token: 0x04000ED6 RID: 3798
			private static readonly IntPtr NativeMethodInfoPtr_OnGenerateVisualContent_Internal_Void_MeshGenerationContext_0;

			// Token: 0x04000ED7 RID: 3799
			private static readonly IntPtr NativeMethodInfoPtr_DrawWithTextSelectionAndCursor_Internal_Void_MeshGenerationContext_String_Single_0;

			// Token: 0x04000ED8 RID: 3800
			private static readonly IntPtr NativeMethodInfoPtr_AcceptCharacter_Internal_Virtual_New_Boolean_Char_0;

			// Token: 0x04000ED9 RID: 3801
			private static readonly IntPtr NativeMethodInfoPtr_BuildContextualMenu_Protected_Virtual_New_Void_ContextualMenuPopulateEvent_0;

			// Token: 0x04000EDA RID: 3802
			private static readonly IntPtr NativeMethodInfoPtr_OnDetectFocusChange_Private_Void_0;

			// Token: 0x04000EDB RID: 3803
			private static readonly IntPtr NativeMethodInfoPtr_OnCursorIndexChange_Private_Void_0;

			// Token: 0x04000EDC RID: 3804
			private static readonly IntPtr NativeMethodInfoPtr_DoMeasure_FamOrAssem_Virtual_Vector2_Single_MeasureMode_Single_MeasureMode_0;

			// Token: 0x04000EDD RID: 3805
			private static readonly IntPtr NativeMethodInfoPtr_ExecuteDefaultActionDisabledAtTarget_Internal_Virtual_Void_EventBase_0;

			// Token: 0x04000EDE RID: 3806
			private static readonly IntPtr NativeMethodInfoPtr_ExecuteDefaultActionAtTarget_Protected_Virtual_Void_EventBase_0;

			// Token: 0x04000EDF RID: 3807
			private static readonly IntPtr NativeMethodInfoPtr_ProcessEventAtTarget_Private_Void_EventBase_0;

			// Token: 0x04000EE0 RID: 3808
			private static readonly IntPtr NativeMethodInfoPtr_ExecuteDefaultAction_Protected_Virtual_Void_EventBase_0;

			// Token: 0x04000EE1 RID: 3809
			private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_ITextInputField_get_hasFocus_Private_Virtual_Final_New_get_Boolean_0;

			// Token: 0x04000EE2 RID: 3810
			private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_ITextInputField_SyncTextEngine_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000EE3 RID: 3811
			private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_ITextInputField_AcceptCharacter_Private_Virtual_Final_New_Boolean_Char_0;

			// Token: 0x04000EE4 RID: 3812
			private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_ITextInputField_CullString_Private_Virtual_Final_New_String_String_0;

			// Token: 0x04000EE5 RID: 3813
			private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_ITextInputField_UpdateText_Private_Virtual_Final_New_Void_String_0;

			// Token: 0x04000EE6 RID: 3814
			private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_ITextInputField_get_editorEngine_Private_Virtual_Final_New_get_TextEditorEngine_0;

			// Token: 0x04000EE7 RID: 3815
			private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_ITextInputField_get_isDelayed_Private_Virtual_Final_New_get_Boolean_0;

			// Token: 0x04000EE8 RID: 3816
			private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_ITextInputField_UpdateValueFromText_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000EE9 RID: 3817
			private static readonly IntPtr NativeMethodInfoPtr_DeferGUIStyleRectSync_Private_Void_0;

			// Token: 0x04000EEA RID: 3818
			private static readonly IntPtr NativeMethodInfoPtr_OnPercentResolved_Private_Void_GeometryChangedEvent_0;

			// Token: 0x04000EEB RID: 3819
			private static readonly IntPtr NativeMethodInfoPtr_SyncGUIStyle_Private_Static_Void_TextInputBase_TValueType_GUIStyle_0;

			// Token: 0x04000EEC RID: 3820
			private static readonly IntPtr NativeMethodInfoPtr_IsLayoutUsingPercent_Private_Static_Boolean_VisualElement_0;

			// Token: 0x04000EED RID: 3821
			private static readonly IntPtr NativeMethodInfoPtr_AssignRect_Private_Static_Void_RectOffset_Int32_Int32_Int32_Int32_0;

			// Token: 0x04000EEE RID: 3822
			private static readonly IntPtr NativeMethodInfoPtr__ProcessEventAtTarget_b__99_0_Private_Void_0;
		}
	}
}
