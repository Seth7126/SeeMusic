using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;
using UnityEngine.EventSystems;

namespace AdvancedColorPicker
{
	// Token: 0x020000E4 RID: 228
	public class ColorComponent : UIBehaviour
	{
		// Token: 0x0600267C RID: 9852 RVA: 0x000D7B10 File Offset: 0x000D5D10
		[CallerCount(0)]
		public unsafe virtual void Method_Protected_Abstract_Virtual_New_Void_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ColorComponent.NativeMethodInfoPtr_Method_Protected_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600267D RID: 9853 RVA: 0x000D7B60 File Offset: 0x000D5D60
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 105420, RefRangeEnd = 105424, XrefRangeStart = 105406, XrefRangeEnd = 105420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ColorComponent.NativeMethodInfoPtr_OnDisable_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170006BB RID: 1723
		// (get) Token: 0x06002681 RID: 9857 RVA: 0x000D7CB0 File Offset: 0x000D5EB0
		// (set) Token: 0x0600267E RID: 9854 RVA: 0x000D7BB0 File Offset: 0x000D5DB0
		public unsafe ColorPicker prop_ColorPicker_0
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorComponent.NativeMethodInfoPtr_get_Picker_Public_get_ColorPicker_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ColorPicker>(intPtr3) : null;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 105451, RefRangeEnd = 105453, XrefRangeStart = 105424, XrefRangeEnd = 105451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorComponent.NativeMethodInfoPtr_set_Picker_Public_set_Void_ColorPicker_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600267F RID: 9855 RVA: 0x000D7C0C File Offset: 0x000D5E0C
		[CallerCount(0)]
		public unsafe void OnColorChanged(Color param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorComponent.NativeMethodInfoPtr_OnColorChanged_Public_Void_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002680 RID: 9856 RVA: 0x000D7C60 File Offset: 0x000D5E60
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 105467, RefRangeEnd = 105471, XrefRangeStart = 105453, XrefRangeEnd = 105467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ColorComponent.NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x06002682 RID: 9858 RVA: 0x000D7D08 File Offset: 0x000D5F08
		public unsafe RectTransform prop_RectTransform_0
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 105471, XrefRangeEnd = 105473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorComponent.NativeMethodInfoPtr_get_rectTransform_Public_get_RectTransform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
			}
		}

		// Token: 0x06002683 RID: 9859 RVA: 0x000D7D60 File Offset: 0x000D5F60
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 105474, RefRangeEnd = 105482, XrefRangeStart = 105473, XrefRangeEnd = 105474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ColorComponent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ColorComponent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorComponent.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002684 RID: 9860 RVA: 0x000D7DAC File Offset: 0x000D5FAC
		// Note: this type is marked as 'beforefieldinit'.
		static ColorComponent()
		{
			Il2CppClassPointerStore<ColorComponent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "AdvancedColorPicker", "ColorComponent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ColorComponent>.NativeClassPtr);
			ColorComponent.NativeFieldInfoPtr_picker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorComponent>.NativeClassPtr, "picker");
			ColorComponent.NativeMethodInfoPtr_Method_Protected_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorComponent>.NativeClassPtr, 100669828);
			ColorComponent.NativeMethodInfoPtr_OnDisable_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorComponent>.NativeClassPtr, 100669829);
			ColorComponent.NativeMethodInfoPtr_set_Picker_Public_set_Void_ColorPicker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorComponent>.NativeClassPtr, 100669830);
			ColorComponent.NativeMethodInfoPtr_OnColorChanged_Public_Void_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorComponent>.NativeClassPtr, 100669831);
			ColorComponent.NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorComponent>.NativeClassPtr, 100669832);
			ColorComponent.NativeMethodInfoPtr_get_Picker_Public_get_ColorPicker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorComponent>.NativeClassPtr, 100669833);
			ColorComponent.NativeMethodInfoPtr_get_rectTransform_Public_get_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorComponent>.NativeClassPtr, 100669834);
			ColorComponent.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorComponent>.NativeClassPtr, 100669835);
		}

		// Token: 0x06002685 RID: 9861 RVA: 0x000D7E90 File Offset: 0x000D6090
		public ColorComponent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170006BA RID: 1722
		// (get) Token: 0x06002686 RID: 9862 RVA: 0x000D7E9C File Offset: 0x000D609C
		// (set) Token: 0x06002687 RID: 9863 RVA: 0x000D7ED0 File Offset: 0x000D60D0
		public unsafe ColorPicker picker
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorComponent.NativeFieldInfoPtr_picker);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ColorPicker>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorComponent.NativeFieldInfoPtr_picker), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001FE5 RID: 8165
		private static readonly IntPtr NativeFieldInfoPtr_picker;

		// Token: 0x04001FE6 RID: 8166
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Abstract_Virtual_New_Void_0;

		// Token: 0x04001FE7 RID: 8167
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Protected_Virtual_Void_0;

		// Token: 0x04001FE8 RID: 8168
		private static readonly IntPtr NativeMethodInfoPtr_set_Picker_Public_set_Void_ColorPicker_0;

		// Token: 0x04001FE9 RID: 8169
		private static readonly IntPtr NativeMethodInfoPtr_OnColorChanged_Public_Void_Color_0;

		// Token: 0x04001FEA RID: 8170
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0;

		// Token: 0x04001FEB RID: 8171
		private static readonly IntPtr NativeMethodInfoPtr_get_Picker_Public_get_ColorPicker_0;

		// Token: 0x04001FEC RID: 8172
		private static readonly IntPtr NativeMethodInfoPtr_get_rectTransform_Public_get_RectTransform_0;

		// Token: 0x04001FED RID: 8173
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
