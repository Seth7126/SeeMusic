using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000132 RID: 306
	public class ButtonStripField : BaseField<int>
	{
		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x06000FF8 RID: 4088 RVA: 0x00050250 File Offset: 0x0004E450
		public unsafe List<Button> buttons
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 639326, RefRangeEnd = 639331, XrefRangeStart = 639315, XrefRangeEnd = 639326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ButtonStripField.NativeMethodInfoPtr_get_buttons_Private_get_List_1_Button_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<Button>>(intPtr3) : null;
			}
		}

		// Token: 0x06000FF9 RID: 4089 RVA: 0x000502A8 File Offset: 0x0004E4A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 639331, XrefRangeEnd = 639345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ButtonStripField()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ButtonStripField>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ButtonStripField.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FFA RID: 4090 RVA: 0x000502F4 File Offset: 0x0004E4F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 639345, XrefRangeEnd = 639364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetValueWithoutNotify(int newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref newValue;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ButtonStripField.NativeMethodInfoPtr_SetValueWithoutNotify_Public_Virtual_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FFB RID: 4091 RVA: 0x00050354 File Offset: 0x0004E554
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 639364, XrefRangeEnd = 639377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RefreshButtonsState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ButtonStripField.NativeMethodInfoPtr_RefreshButtonsState_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FFC RID: 4092 RVA: 0x00050398 File Offset: 0x0004E598
		// Note: this type is marked as 'beforefieldinit'.
		static ButtonStripField()
		{
			Il2CppClassPointerStore<ButtonStripField>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "ButtonStripField");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ButtonStripField>.NativeClassPtr);
			ButtonStripField.NativeFieldInfoPtr_m_Buttons = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ButtonStripField>.NativeClassPtr, "m_Buttons");
			ButtonStripField.NativeMethodInfoPtr_get_buttons_Private_get_List_1_Button_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ButtonStripField>.NativeClassPtr, 100665263);
			ButtonStripField.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ButtonStripField>.NativeClassPtr, 100665264);
			ButtonStripField.NativeMethodInfoPtr_SetValueWithoutNotify_Public_Virtual_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ButtonStripField>.NativeClassPtr, 100665265);
			ButtonStripField.NativeMethodInfoPtr_RefreshButtonsState_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ButtonStripField>.NativeClassPtr, 100665266);
		}

		// Token: 0x06000FFD RID: 4093 RVA: 0x0005042C File Offset: 0x0004E62C
		public ButtonStripField(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x06000FFE RID: 4094 RVA: 0x00050438 File Offset: 0x0004E638
		// (set) Token: 0x06000FFF RID: 4095 RVA: 0x0005046C File Offset: 0x0004E66C
		public unsafe List<Button> m_Buttons
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ButtonStripField.NativeFieldInfoPtr_m_Buttons);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Button>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ButtonStripField.NativeFieldInfoPtr_m_Buttons), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06001000 RID: 4096 RVA: 0x00050494 File Offset: 0x0004E694
		public void AddButton(string text, [Optional] string name)
		{
			Button button = this.CreateButton(name);
			button.text = text;
			base.Add(button);
		}

		// Token: 0x06001001 RID: 4097 RVA: 0x000504BC File Offset: 0x0004E6BC
		public void AddButton(Background icon, [Optional] string name)
		{
			Button button = this.CreateButton(name);
			VisualElement visualElement = new VisualElement();
			visualElement.AddToClassList("unity-button-strip-field__button-icon");
			visualElement.style.backgroundImage = icon;
			button.Add(visualElement);
			base.Add(button);
		}

		// Token: 0x06001002 RID: 4098 RVA: 0x00003789 File Offset: 0x00001989
		public Button CreateButton(string name)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001003 RID: 4099 RVA: 0x00050508 File Offset: 0x0004E708
		public void OnButtonDetachFromPanel(DetachFromPanelEvent evt)
		{
			VisualElement visualElement = evt.currentTarget.TryCast<VisualElement>();
			ButtonStripField buttonStripField;
			bool flag;
			if (visualElement != null)
			{
				buttonStripField = visualElement.parent.TryCast<ButtonStripField>();
				flag = buttonStripField != null;
			}
			else
			{
				flag = false;
			}
			bool flag2 = flag;
			if (flag2)
			{
				buttonStripField.RefreshButtonsStyling();
				buttonStripField.EnsureValueIsValid();
			}
		}

		// Token: 0x06001004 RID: 4100 RVA: 0x00003789 File Offset: 0x00001989
		public void RefreshButtonsStyling()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001005 RID: 4101 RVA: 0x00003789 File Offset: 0x00001989
		public void EnsureValueIsValid()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x04000B83 RID: 2947
		private static readonly IntPtr NativeFieldInfoPtr_m_Buttons;

		// Token: 0x04000B84 RID: 2948
		private static readonly IntPtr NativeMethodInfoPtr_get_buttons_Private_get_List_1_Button_0;

		// Token: 0x04000B85 RID: 2949
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000B86 RID: 2950
		private static readonly IntPtr NativeMethodInfoPtr_SetValueWithoutNotify_Public_Virtual_Void_Int32_0;

		// Token: 0x04000B87 RID: 2951
		private static readonly IntPtr NativeMethodInfoPtr_RefreshButtonsState_Private_Void_0;

		// Token: 0x02000133 RID: 307
		public new class UxmlFactory : UxmlFactory<ButtonStripField, ButtonStripField.UxmlTraits>
		{
			// Token: 0x06001006 RID: 4102 RVA: 0x0005054C File Offset: 0x0004E74C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 639311, RefRangeEnd = 639312, XrefRangeStart = 639308, XrefRangeEnd = 639311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlFactory()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ButtonStripField.UxmlFactory>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ButtonStripField.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001007 RID: 4103 RVA: 0x00050597 File Offset: 0x0004E797
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlFactory()
			{
				Il2CppClassPointerStore<ButtonStripField.UxmlFactory>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ButtonStripField>.NativeClassPtr, "UxmlFactory");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ButtonStripField.UxmlFactory>.NativeClassPtr);
				ButtonStripField.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ButtonStripField.UxmlFactory>.NativeClassPtr, 100665267);
			}

			// Token: 0x06001008 RID: 4104 RVA: 0x000505CB File Offset: 0x0004E7CB
			public UxmlFactory(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000B88 RID: 2952
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000134 RID: 308
		public new class UxmlTraits : BaseField<int>.UxmlTraits
		{
			// Token: 0x06001009 RID: 4105 RVA: 0x000505D4 File Offset: 0x0004E7D4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 639312, XrefRangeEnd = 639315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlTraits()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ButtonStripField.UxmlTraits>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ButtonStripField.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600100A RID: 4106 RVA: 0x0005061F File Offset: 0x0004E81F
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlTraits()
			{
				Il2CppClassPointerStore<ButtonStripField.UxmlTraits>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ButtonStripField>.NativeClassPtr, "UxmlTraits");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ButtonStripField.UxmlTraits>.NativeClassPtr);
				ButtonStripField.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ButtonStripField.UxmlTraits>.NativeClassPtr, 100665268);
			}

			// Token: 0x0600100B RID: 4107 RVA: 0x00050653 File Offset: 0x0004E853
			public UxmlTraits(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000B89 RID: 2953
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000135 RID: 309
		public sealed class <>c__DisplayClass14_0
		{
		}
	}
}
