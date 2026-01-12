using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000136 RID: 310
	public class DropdownField : BaseField<string>
	{
		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x0600100C RID: 4108 RVA: 0x0005065C File Offset: 0x0004E85C
		public unsafe TextElement textElement
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownField.NativeMethodInfoPtr_get_textElement_Protected_get_TextElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextElement>(intPtr3) : null;
			}
		}

		// Token: 0x0600100D RID: 4109 RVA: 0x000506B4 File Offset: 0x0004E8B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 639422, XrefRangeEnd = 639424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetValueToDisplay()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownField.NativeMethodInfoPtr_GetValueToDisplay_Internal_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600100E RID: 4110 RVA: 0x00050700 File Offset: 0x0004E900
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 639424, XrefRangeEnd = 639428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetListItemToDisplay(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownField.NativeMethodInfoPtr_GetListItemToDisplay_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x0600103C RID: 4156 RVA: 0x00051284 File Offset: 0x0004F484
		// (set) Token: 0x0600100F RID: 4111 RVA: 0x00050764 File Offset: 0x0004E964
		public unsafe int index
		{
			get
			{
				return this.m_Index;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 639428, XrefRangeEnd = 639432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownField.NativeMethodInfoPtr_set_index_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001010 RID: 4112 RVA: 0x000507B8 File Offset: 0x0004E9B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 639432, XrefRangeEnd = 639433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DropdownField()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DropdownField>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownField.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001011 RID: 4113 RVA: 0x00050804 File Offset: 0x0004EA04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 639491, RefRangeEnd = 639492, XrefRangeStart = 639433, XrefRangeEnd = 639491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DropdownField(string label)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DropdownField>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(label);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownField.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001012 RID: 4114 RVA: 0x00050868 File Offset: 0x0004EA68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 639529, RefRangeEnd = 639530, XrefRangeStart = 639492, XrefRangeEnd = 639529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddMenuItems(IGenericMenu menu)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(menu);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownField.NativeMethodInfoPtr_AddMenuItems_Internal_Void_IGenericMenu_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001013 RID: 4115 RVA: 0x000508C4 File Offset: 0x0004EAC4
		[CallerCount(0)]
		public unsafe void ChangeValueFromMenu(string menuItem)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(menuItem);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownField.NativeMethodInfoPtr_ChangeValueFromMenu_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x0600103D RID: 4157 RVA: 0x0005129C File Offset: 0x0004F49C
		// (set) Token: 0x06001014 RID: 4116 RVA: 0x00050920 File Offset: 0x0004EB20
		public unsafe virtual List<string> choices
		{
			get
			{
				return this.m_Choices;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 639530, XrefRangeEnd = 639534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DropdownField.NativeMethodInfoPtr_set_choices_Public_Virtual_New_set_Void_List_1_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06001015 RID: 4117 RVA: 0x00050984 File Offset: 0x0004EB84
		// (set) Token: 0x06001016 RID: 4118 RVA: 0x000509DC File Offset: 0x0004EBDC
		public unsafe override string value
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 639534, XrefRangeEnd = 639537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DropdownField.NativeMethodInfoPtr_get_value_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 639537, XrefRangeEnd = 639544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DropdownField.NativeMethodInfoPtr_set_value_Public_Virtual_set_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001017 RID: 4119 RVA: 0x00050A40 File Offset: 0x0004EC40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 639544, XrefRangeEnd = 639558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetValueWithoutNotify(string newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(newValue);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DropdownField.NativeMethodInfoPtr_SetValueWithoutNotify_Public_Virtual_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001018 RID: 4120 RVA: 0x00050AA4 File Offset: 0x0004ECA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 639558, XrefRangeEnd = 639566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ExecuteDefaultActionAtTarget(EventBase evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DropdownField.NativeMethodInfoPtr_ExecuteDefaultActionAtTarget_Protected_Virtual_Void_EventBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001019 RID: 4121 RVA: 0x00050B08 File Offset: 0x0004ED08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 639566, XrefRangeEnd = 639581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ShowMenu()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownField.NativeMethodInfoPtr_ShowMenu_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600101A RID: 4122 RVA: 0x00050B4C File Offset: 0x0004ED4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 639581, XrefRangeEnd = 639644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpdateMixedValueContent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DropdownField.NativeMethodInfoPtr_UpdateMixedValueContent_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600101B RID: 4123 RVA: 0x00050B9C File Offset: 0x0004ED9C
		// Note: this type is marked as 'beforefieldinit'.
		static DropdownField()
		{
			Il2CppClassPointerStore<DropdownField>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "DropdownField");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DropdownField>.NativeClassPtr);
			DropdownField.NativeFieldInfoPtr_m_Choices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownField>.NativeClassPtr, "m_Choices");
			DropdownField.NativeFieldInfoPtr_m_TextElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownField>.NativeClassPtr, "m_TextElement");
			DropdownField.NativeFieldInfoPtr_m_ArrowElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownField>.NativeClassPtr, "m_ArrowElement");
			DropdownField.NativeFieldInfoPtr_m_FormatSelectedValueCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownField>.NativeClassPtr, "m_FormatSelectedValueCallback");
			DropdownField.NativeFieldInfoPtr_m_FormatListItemCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownField>.NativeClassPtr, "m_FormatListItemCallback");
			DropdownField.NativeFieldInfoPtr_createMenuCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownField>.NativeClassPtr, "createMenuCallback");
			DropdownField.NativeFieldInfoPtr_m_Index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownField>.NativeClassPtr, "m_Index");
			DropdownField.NativeFieldInfoPtr_ussClassNameBasePopupField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownField>.NativeClassPtr, "ussClassNameBasePopupField");
			DropdownField.NativeFieldInfoPtr_textUssClassNameBasePopupField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownField>.NativeClassPtr, "textUssClassNameBasePopupField");
			DropdownField.NativeFieldInfoPtr_arrowUssClassNameBasePopupField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownField>.NativeClassPtr, "arrowUssClassNameBasePopupField");
			DropdownField.NativeFieldInfoPtr_labelUssClassNameBasePopupField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownField>.NativeClassPtr, "labelUssClassNameBasePopupField");
			DropdownField.NativeFieldInfoPtr_inputUssClassNameBasePopupField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownField>.NativeClassPtr, "inputUssClassNameBasePopupField");
			DropdownField.NativeFieldInfoPtr_ussClassNamePopupField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownField>.NativeClassPtr, "ussClassNamePopupField");
			DropdownField.NativeFieldInfoPtr_labelUssClassNamePopupField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownField>.NativeClassPtr, "labelUssClassNamePopupField");
			DropdownField.NativeFieldInfoPtr_inputUssClassNamePopupField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownField>.NativeClassPtr, "inputUssClassNamePopupField");
			DropdownField.NativeMethodInfoPtr_get_textElement_Protected_get_TextElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownField>.NativeClassPtr, 100665269);
			DropdownField.NativeMethodInfoPtr_GetValueToDisplay_Internal_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownField>.NativeClassPtr, 100665270);
			DropdownField.NativeMethodInfoPtr_GetListItemToDisplay_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownField>.NativeClassPtr, 100665271);
			DropdownField.NativeMethodInfoPtr_set_index_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownField>.NativeClassPtr, 100665272);
			DropdownField.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownField>.NativeClassPtr, 100665273);
			DropdownField.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownField>.NativeClassPtr, 100665274);
			DropdownField.NativeMethodInfoPtr_AddMenuItems_Internal_Void_IGenericMenu_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownField>.NativeClassPtr, 100665275);
			DropdownField.NativeMethodInfoPtr_ChangeValueFromMenu_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownField>.NativeClassPtr, 100665276);
			DropdownField.NativeMethodInfoPtr_set_choices_Public_Virtual_New_set_Void_List_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownField>.NativeClassPtr, 100665277);
			DropdownField.NativeMethodInfoPtr_get_value_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownField>.NativeClassPtr, 100665278);
			DropdownField.NativeMethodInfoPtr_set_value_Public_Virtual_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownField>.NativeClassPtr, 100665279);
			DropdownField.NativeMethodInfoPtr_SetValueWithoutNotify_Public_Virtual_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownField>.NativeClassPtr, 100665280);
			DropdownField.NativeMethodInfoPtr_ExecuteDefaultActionAtTarget_Protected_Virtual_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownField>.NativeClassPtr, 100665281);
			DropdownField.NativeMethodInfoPtr_ShowMenu_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownField>.NativeClassPtr, 100665282);
			DropdownField.NativeMethodInfoPtr_UpdateMixedValueContent_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownField>.NativeClassPtr, 100665283);
		}

		// Token: 0x0600101C RID: 4124 RVA: 0x00050E24 File Offset: 0x0004F024
		public DropdownField(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x0600101D RID: 4125 RVA: 0x00050E30 File Offset: 0x0004F030
		// (set) Token: 0x0600101E RID: 4126 RVA: 0x00050E64 File Offset: 0x0004F064
		public unsafe List<string> m_Choices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownField.NativeFieldInfoPtr_m_Choices);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownField.NativeFieldInfoPtr_m_Choices), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x0600101F RID: 4127 RVA: 0x00050E8C File Offset: 0x0004F08C
		// (set) Token: 0x06001020 RID: 4128 RVA: 0x00050EC0 File Offset: 0x0004F0C0
		public unsafe TextElement m_TextElement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownField.NativeFieldInfoPtr_m_TextElement);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownField.NativeFieldInfoPtr_m_TextElement), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x06001021 RID: 4129 RVA: 0x00050EE8 File Offset: 0x0004F0E8
		// (set) Token: 0x06001022 RID: 4130 RVA: 0x00050F1C File Offset: 0x0004F11C
		public unsafe VisualElement m_ArrowElement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownField.NativeFieldInfoPtr_m_ArrowElement);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownField.NativeFieldInfoPtr_m_ArrowElement), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x06001023 RID: 4131 RVA: 0x00050F44 File Offset: 0x0004F144
		// (set) Token: 0x06001024 RID: 4132 RVA: 0x00050F78 File Offset: 0x0004F178
		public unsafe Func<string, string> m_FormatSelectedValueCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownField.NativeFieldInfoPtr_m_FormatSelectedValueCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownField.NativeFieldInfoPtr_m_FormatSelectedValueCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x06001025 RID: 4133 RVA: 0x00050FA0 File Offset: 0x0004F1A0
		// (set) Token: 0x06001026 RID: 4134 RVA: 0x00050FD4 File Offset: 0x0004F1D4
		public unsafe Func<string, string> m_FormatListItemCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownField.NativeFieldInfoPtr_m_FormatListItemCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownField.NativeFieldInfoPtr_m_FormatListItemCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x06001027 RID: 4135 RVA: 0x00050FFC File Offset: 0x0004F1FC
		// (set) Token: 0x06001028 RID: 4136 RVA: 0x00051030 File Offset: 0x0004F230
		public unsafe Func<IGenericMenu> createMenuCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownField.NativeFieldInfoPtr_createMenuCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IGenericMenu>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownField.NativeFieldInfoPtr_createMenuCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x06001029 RID: 4137 RVA: 0x00051058 File Offset: 0x0004F258
		// (set) Token: 0x0600102A RID: 4138 RVA: 0x00051080 File Offset: 0x0004F280
		public unsafe int m_Index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownField.NativeFieldInfoPtr_m_Index);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownField.NativeFieldInfoPtr_m_Index)) = value;
			}
		}

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x0600102B RID: 4139 RVA: 0x000510A4 File Offset: 0x0004F2A4
		// (set) Token: 0x0600102C RID: 4140 RVA: 0x000510C4 File Offset: 0x0004F2C4
		public unsafe static string ussClassNameBasePopupField
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DropdownField.NativeFieldInfoPtr_ussClassNameBasePopupField, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DropdownField.NativeFieldInfoPtr_ussClassNameBasePopupField, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x0600102D RID: 4141 RVA: 0x000510DC File Offset: 0x0004F2DC
		// (set) Token: 0x0600102E RID: 4142 RVA: 0x000510FC File Offset: 0x0004F2FC
		public unsafe static string textUssClassNameBasePopupField
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DropdownField.NativeFieldInfoPtr_textUssClassNameBasePopupField, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DropdownField.NativeFieldInfoPtr_textUssClassNameBasePopupField, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x0600102F RID: 4143 RVA: 0x00051114 File Offset: 0x0004F314
		// (set) Token: 0x06001030 RID: 4144 RVA: 0x00051134 File Offset: 0x0004F334
		public unsafe static string arrowUssClassNameBasePopupField
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DropdownField.NativeFieldInfoPtr_arrowUssClassNameBasePopupField, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DropdownField.NativeFieldInfoPtr_arrowUssClassNameBasePopupField, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x06001031 RID: 4145 RVA: 0x0005114C File Offset: 0x0004F34C
		// (set) Token: 0x06001032 RID: 4146 RVA: 0x0005116C File Offset: 0x0004F36C
		public unsafe static string labelUssClassNameBasePopupField
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DropdownField.NativeFieldInfoPtr_labelUssClassNameBasePopupField, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DropdownField.NativeFieldInfoPtr_labelUssClassNameBasePopupField, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x06001033 RID: 4147 RVA: 0x00051184 File Offset: 0x0004F384
		// (set) Token: 0x06001034 RID: 4148 RVA: 0x000511A4 File Offset: 0x0004F3A4
		public unsafe static string inputUssClassNameBasePopupField
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DropdownField.NativeFieldInfoPtr_inputUssClassNameBasePopupField, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DropdownField.NativeFieldInfoPtr_inputUssClassNameBasePopupField, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x06001035 RID: 4149 RVA: 0x000511BC File Offset: 0x0004F3BC
		// (set) Token: 0x06001036 RID: 4150 RVA: 0x000511DC File Offset: 0x0004F3DC
		public unsafe static string ussClassNamePopupField
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DropdownField.NativeFieldInfoPtr_ussClassNamePopupField, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DropdownField.NativeFieldInfoPtr_ussClassNamePopupField, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06001037 RID: 4151 RVA: 0x000511F4 File Offset: 0x0004F3F4
		// (set) Token: 0x06001038 RID: 4152 RVA: 0x00051214 File Offset: 0x0004F414
		public unsafe static string labelUssClassNamePopupField
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DropdownField.NativeFieldInfoPtr_labelUssClassNamePopupField, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DropdownField.NativeFieldInfoPtr_labelUssClassNamePopupField, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06001039 RID: 4153 RVA: 0x0005122C File Offset: 0x0004F42C
		// (set) Token: 0x0600103A RID: 4154 RVA: 0x0005124C File Offset: 0x0004F44C
		public unsafe static string inputUssClassNamePopupField
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DropdownField.NativeFieldInfoPtr_inputUssClassNamePopupField, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DropdownField.NativeFieldInfoPtr_inputUssClassNamePopupField, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x0600103B RID: 4155 RVA: 0x00051264 File Offset: 0x0004F464
		public string text
		{
			get
			{
				return this.m_TextElement.text;
			}
		}

		// Token: 0x04000B8A RID: 2954
		private static readonly IntPtr NativeFieldInfoPtr_m_Choices;

		// Token: 0x04000B8B RID: 2955
		private static readonly IntPtr NativeFieldInfoPtr_m_TextElement;

		// Token: 0x04000B8C RID: 2956
		private static readonly IntPtr NativeFieldInfoPtr_m_ArrowElement;

		// Token: 0x04000B8D RID: 2957
		private static readonly IntPtr NativeFieldInfoPtr_m_FormatSelectedValueCallback;

		// Token: 0x04000B8E RID: 2958
		private static readonly IntPtr NativeFieldInfoPtr_m_FormatListItemCallback;

		// Token: 0x04000B8F RID: 2959
		private static readonly IntPtr NativeFieldInfoPtr_createMenuCallback;

		// Token: 0x04000B90 RID: 2960
		private static readonly IntPtr NativeFieldInfoPtr_m_Index;

		// Token: 0x04000B91 RID: 2961
		private static readonly IntPtr NativeFieldInfoPtr_ussClassNameBasePopupField;

		// Token: 0x04000B92 RID: 2962
		private static readonly IntPtr NativeFieldInfoPtr_textUssClassNameBasePopupField;

		// Token: 0x04000B93 RID: 2963
		private static readonly IntPtr NativeFieldInfoPtr_arrowUssClassNameBasePopupField;

		// Token: 0x04000B94 RID: 2964
		private static readonly IntPtr NativeFieldInfoPtr_labelUssClassNameBasePopupField;

		// Token: 0x04000B95 RID: 2965
		private static readonly IntPtr NativeFieldInfoPtr_inputUssClassNameBasePopupField;

		// Token: 0x04000B96 RID: 2966
		private static readonly IntPtr NativeFieldInfoPtr_ussClassNamePopupField;

		// Token: 0x04000B97 RID: 2967
		private static readonly IntPtr NativeFieldInfoPtr_labelUssClassNamePopupField;

		// Token: 0x04000B98 RID: 2968
		private static readonly IntPtr NativeFieldInfoPtr_inputUssClassNamePopupField;

		// Token: 0x04000B99 RID: 2969
		private static readonly IntPtr NativeMethodInfoPtr_get_textElement_Protected_get_TextElement_0;

		// Token: 0x04000B9A RID: 2970
		private static readonly IntPtr NativeMethodInfoPtr_GetValueToDisplay_Internal_String_0;

		// Token: 0x04000B9B RID: 2971
		private static readonly IntPtr NativeMethodInfoPtr_GetListItemToDisplay_Internal_String_String_0;

		// Token: 0x04000B9C RID: 2972
		private static readonly IntPtr NativeMethodInfoPtr_set_index_Public_set_Void_Int32_0;

		// Token: 0x04000B9D RID: 2973
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000B9E RID: 2974
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000B9F RID: 2975
		private static readonly IntPtr NativeMethodInfoPtr_AddMenuItems_Internal_Void_IGenericMenu_0;

		// Token: 0x04000BA0 RID: 2976
		private static readonly IntPtr NativeMethodInfoPtr_ChangeValueFromMenu_Private_Void_String_0;

		// Token: 0x04000BA1 RID: 2977
		private static readonly IntPtr NativeMethodInfoPtr_set_choices_Public_Virtual_New_set_Void_List_1_String_0;

		// Token: 0x04000BA2 RID: 2978
		private static readonly IntPtr NativeMethodInfoPtr_get_value_Public_Virtual_get_String_0;

		// Token: 0x04000BA3 RID: 2979
		private static readonly IntPtr NativeMethodInfoPtr_set_value_Public_Virtual_set_Void_String_0;

		// Token: 0x04000BA4 RID: 2980
		private static readonly IntPtr NativeMethodInfoPtr_SetValueWithoutNotify_Public_Virtual_Void_String_0;

		// Token: 0x04000BA5 RID: 2981
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteDefaultActionAtTarget_Protected_Virtual_Void_EventBase_0;

		// Token: 0x04000BA6 RID: 2982
		private static readonly IntPtr NativeMethodInfoPtr_ShowMenu_Private_Void_0;

		// Token: 0x04000BA7 RID: 2983
		private static readonly IntPtr NativeMethodInfoPtr_UpdateMixedValueContent_Protected_Virtual_Void_0;

		// Token: 0x02000137 RID: 311
		public new class UxmlFactory : UxmlFactory<DropdownField, DropdownField.UxmlTraits>
		{
			// Token: 0x0600103E RID: 4158 RVA: 0x000512A4 File Offset: 0x0004F4A4
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 639380, RefRangeEnd = 639381, XrefRangeStart = 639377, XrefRangeEnd = 639380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlFactory()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DropdownField.UxmlFactory>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownField.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600103F RID: 4159 RVA: 0x000512EF File Offset: 0x0004F4EF
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlFactory()
			{
				Il2CppClassPointerStore<DropdownField.UxmlFactory>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DropdownField>.NativeClassPtr, "UxmlFactory");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DropdownField.UxmlFactory>.NativeClassPtr);
				DropdownField.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownField.UxmlFactory>.NativeClassPtr, 100665285);
			}

			// Token: 0x06001040 RID: 4160 RVA: 0x00051323 File Offset: 0x0004F523
			public UxmlFactory(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000BA8 RID: 2984
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000138 RID: 312
		public new class UxmlTraits : BaseField<string>.UxmlTraits
		{
			// Token: 0x06001041 RID: 4161 RVA: 0x0005132C File Offset: 0x0004F52C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 639381, XrefRangeEnd = 639393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DropdownField.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001042 RID: 4162 RVA: 0x000513C8 File Offset: 0x0004F5C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 639393, XrefRangeEnd = 639413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlTraits()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DropdownField.UxmlTraits>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownField.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001043 RID: 4163 RVA: 0x00051414 File Offset: 0x0004F614
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlTraits()
			{
				Il2CppClassPointerStore<DropdownField.UxmlTraits>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DropdownField>.NativeClassPtr, "UxmlTraits");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DropdownField.UxmlTraits>.NativeClassPtr);
				DropdownField.UxmlTraits.NativeFieldInfoPtr_m_Index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownField.UxmlTraits>.NativeClassPtr, "m_Index");
				DropdownField.UxmlTraits.NativeFieldInfoPtr_m_Choices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownField.UxmlTraits>.NativeClassPtr, "m_Choices");
				DropdownField.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownField.UxmlTraits>.NativeClassPtr, 100665286);
				DropdownField.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownField.UxmlTraits>.NativeClassPtr, 100665287);
			}

			// Token: 0x06001044 RID: 4164 RVA: 0x0005148F File Offset: 0x0004F68F
			public UxmlTraits(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004BE RID: 1214
			// (get) Token: 0x06001045 RID: 4165 RVA: 0x00051498 File Offset: 0x0004F698
			// (set) Token: 0x06001046 RID: 4166 RVA: 0x000514CC File Offset: 0x0004F6CC
			public unsafe UxmlIntAttributeDescription m_Index
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownField.UxmlTraits.NativeFieldInfoPtr_m_Index);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlIntAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownField.UxmlTraits.NativeFieldInfoPtr_m_Index), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004BF RID: 1215
			// (get) Token: 0x06001047 RID: 4167 RVA: 0x000514F4 File Offset: 0x0004F6F4
			// (set) Token: 0x06001048 RID: 4168 RVA: 0x00051528 File Offset: 0x0004F728
			public unsafe UxmlStringAttributeDescription m_Choices
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownField.UxmlTraits.NativeFieldInfoPtr_m_Choices);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlStringAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownField.UxmlTraits.NativeFieldInfoPtr_m_Choices), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000BA9 RID: 2985
			private static readonly IntPtr NativeFieldInfoPtr_m_Index;

			// Token: 0x04000BAA RID: 2986
			private static readonly IntPtr NativeFieldInfoPtr_m_Choices;

			// Token: 0x04000BAB RID: 2987
			private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0;

			// Token: 0x04000BAC RID: 2988
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000139 RID: 313
		public class PopupTextElement : TextElement
		{
			// Token: 0x06001049 RID: 4169 RVA: 0x00051550 File Offset: 0x0004F750
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 639413, XrefRangeEnd = 639417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DropdownField.PopupTextElement.NativeMethodInfoPtr_DoMeasure_FamOrAssem_Virtual_Vector2_Single_MeasureMode_Single_MeasureMode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600104A RID: 4170 RVA: 0x000515F8 File Offset: 0x0004F7F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 639417, XrefRangeEnd = 639421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PopupTextElement()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DropdownField.PopupTextElement>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownField.PopupTextElement.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600104B RID: 4171 RVA: 0x00051644 File Offset: 0x0004F844
			// Note: this type is marked as 'beforefieldinit'.
			static PopupTextElement()
			{
				Il2CppClassPointerStore<DropdownField.PopupTextElement>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DropdownField>.NativeClassPtr, "PopupTextElement");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DropdownField.PopupTextElement>.NativeClassPtr);
				DropdownField.PopupTextElement.NativeMethodInfoPtr_DoMeasure_FamOrAssem_Virtual_Vector2_Single_MeasureMode_Single_MeasureMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownField.PopupTextElement>.NativeClassPtr, 100665288);
				DropdownField.PopupTextElement.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownField.PopupTextElement>.NativeClassPtr, 100665289);
			}

			// Token: 0x0600104C RID: 4172 RVA: 0x00050068 File Offset: 0x0004E268
			public PopupTextElement(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000BAD RID: 2989
			private static readonly IntPtr NativeMethodInfoPtr_DoMeasure_FamOrAssem_Virtual_Vector2_Single_MeasureMode_Single_MeasureMode_0;

			// Token: 0x04000BAE RID: 2990
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200013A RID: 314
		[ObfuscatedName("UnityEngine.UIElements.DropdownField/<>c__DisplayClass38_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStitDrUnique : Object
		{
			// Token: 0x0600104D RID: 4173 RVA: 0x00051698 File Offset: 0x0004F898
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStitDrUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DropdownField.ObjectCompilerGeneratedNPrivateSealedStitDrUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownField.ObjectCompilerGeneratedNPrivateSealedStitDrUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600104E RID: 4174 RVA: 0x000516E4 File Offset: 0x0004F8E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 639421, XrefRangeEnd = 639422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AddMenuItems_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownField.ObjectCompilerGeneratedNPrivateSealedStitDrUnique.NativeMethodInfoPtr__AddMenuItems_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600104F RID: 4175 RVA: 0x00051728 File Offset: 0x0004F928
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStitDrUnique()
			{
				Il2CppClassPointerStore<DropdownField.ObjectCompilerGeneratedNPrivateSealedStitDrUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DropdownField>.NativeClassPtr, "<>c__DisplayClass38_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DropdownField.ObjectCompilerGeneratedNPrivateSealedStitDrUnique>.NativeClassPtr);
				DropdownField.ObjectCompilerGeneratedNPrivateSealedStitDrUnique.NativeFieldInfoPtr_item = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownField.ObjectCompilerGeneratedNPrivateSealedStitDrUnique>.NativeClassPtr, "item");
				DropdownField.ObjectCompilerGeneratedNPrivateSealedStitDrUnique.NativeFieldInfoPtr_field_Public_DropdownField_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownField.ObjectCompilerGeneratedNPrivateSealedStitDrUnique>.NativeClassPtr, "<>4__this");
				DropdownField.ObjectCompilerGeneratedNPrivateSealedStitDrUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownField.ObjectCompilerGeneratedNPrivateSealedStitDrUnique>.NativeClassPtr, 100665290);
				DropdownField.ObjectCompilerGeneratedNPrivateSealedStitDrUnique.NativeMethodInfoPtr__AddMenuItems_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownField.ObjectCompilerGeneratedNPrivateSealedStitDrUnique>.NativeClassPtr, 100665291);
			}

			// Token: 0x06001050 RID: 4176 RVA: 0x000022B4 File Offset: 0x000004B4
			public ObjectCompilerGeneratedNPrivateSealedStitDrUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004C0 RID: 1216
			// (get) Token: 0x06001051 RID: 4177 RVA: 0x000517A4 File Offset: 0x0004F9A4
			// (set) Token: 0x06001052 RID: 4178 RVA: 0x000517CD File Offset: 0x0004F9CD
			public unsafe string item
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownField.ObjectCompilerGeneratedNPrivateSealedStitDrUnique.NativeFieldInfoPtr_item);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownField.ObjectCompilerGeneratedNPrivateSealedStitDrUnique.NativeFieldInfoPtr_item), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170004C1 RID: 1217
			// (get) Token: 0x06001053 RID: 4179 RVA: 0x000517F4 File Offset: 0x0004F9F4
			// (set) Token: 0x06001054 RID: 4180 RVA: 0x00051828 File Offset: 0x0004FA28
			public unsafe DropdownField field_Public_DropdownField_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownField.ObjectCompilerGeneratedNPrivateSealedStitDrUnique.NativeFieldInfoPtr_field_Public_DropdownField_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DropdownField>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownField.ObjectCompilerGeneratedNPrivateSealedStitDrUnique.NativeFieldInfoPtr_field_Public_DropdownField_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000BAF RID: 2991
			private static readonly IntPtr NativeFieldInfoPtr_item;

			// Token: 0x04000BB0 RID: 2992
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_DropdownField_0;

			// Token: 0x04000BB1 RID: 2993
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000BB2 RID: 2994
			private static readonly IntPtr NativeMethodInfoPtr__AddMenuItems_b__0_Internal_Void_0;
		}

		// Token: 0x0200013B RID: 315
		public sealed class <>c__DisplayClass38_0
		{
		}
	}
}
