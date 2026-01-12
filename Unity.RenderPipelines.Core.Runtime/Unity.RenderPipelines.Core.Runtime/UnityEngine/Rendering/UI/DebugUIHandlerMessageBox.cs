using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine.UI;

namespace UnityEngine.Rendering.UI
{
	// Token: 0x020001B8 RID: 440
	public class DebugUIHandlerMessageBox : DebugUIHandlerWidget
	{
		// Token: 0x06001484 RID: 5252 RVA: 0x00064438 File Offset: 0x00062638
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 940676, XrefRangeEnd = 940688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetWidget(DebugUI.Widget widget)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(widget);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUIHandlerMessageBox.NativeMethodInfoPtr_SetWidget_Internal_Virtual_Void_Widget_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001485 RID: 5253 RVA: 0x0006449C File Offset: 0x0006269C
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fromNext;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(previous);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUIHandlerMessageBox.NativeMethodInfoPtr_OnSelection_Public_Virtual_Boolean_Boolean_DebugUIHandlerWidget_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001486 RID: 5254 RVA: 0x00064524 File Offset: 0x00062724
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebugUIHandlerMessageBox()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUIHandlerMessageBox>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerMessageBox.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001487 RID: 5255 RVA: 0x00064570 File Offset: 0x00062770
		// Note: this type is marked as 'beforefieldinit'.
		static DebugUIHandlerMessageBox()
		{
			Il2CppClassPointerStore<DebugUIHandlerMessageBox>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering.UI", "DebugUIHandlerMessageBox");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUIHandlerMessageBox>.NativeClassPtr);
			DebugUIHandlerMessageBox.NativeFieldInfoPtr_nameLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerMessageBox>.NativeClassPtr, "nameLabel");
			DebugUIHandlerMessageBox.NativeFieldInfoPtr_m_Field = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerMessageBox>.NativeClassPtr, "m_Field");
			DebugUIHandlerMessageBox.NativeFieldInfoPtr_k_WarningBackgroundColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerMessageBox>.NativeClassPtr, "k_WarningBackgroundColor");
			DebugUIHandlerMessageBox.NativeFieldInfoPtr_k_WarningTextColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerMessageBox>.NativeClassPtr, "k_WarningTextColor");
			DebugUIHandlerMessageBox.NativeFieldInfoPtr_k_ErrorBackgroundColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerMessageBox>.NativeClassPtr, "k_ErrorBackgroundColor");
			DebugUIHandlerMessageBox.NativeFieldInfoPtr_k_ErrorTextColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerMessageBox>.NativeClassPtr, "k_ErrorTextColor");
			DebugUIHandlerMessageBox.NativeMethodInfoPtr_SetWidget_Internal_Virtual_Void_Widget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerMessageBox>.NativeClassPtr, 100665522);
			DebugUIHandlerMessageBox.NativeMethodInfoPtr_OnSelection_Public_Virtual_Boolean_Boolean_DebugUIHandlerWidget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerMessageBox>.NativeClassPtr, 100665523);
			DebugUIHandlerMessageBox.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerMessageBox>.NativeClassPtr, 100665524);
		}

		// Token: 0x06001488 RID: 5256 RVA: 0x0005ED8C File Offset: 0x0005CF8C
		public DebugUIHandlerMessageBox(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x06001489 RID: 5257 RVA: 0x00064654 File Offset: 0x00062854
		// (set) Token: 0x0600148A RID: 5258 RVA: 0x00064688 File Offset: 0x00062888
		public unsafe Text nameLabel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerMessageBox.NativeFieldInfoPtr_nameLabel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Text>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerMessageBox.NativeFieldInfoPtr_nameLabel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x0600148B RID: 5259 RVA: 0x000646B0 File Offset: 0x000628B0
		// (set) Token: 0x0600148C RID: 5260 RVA: 0x000646E4 File Offset: 0x000628E4
		public unsafe DebugUI.MessageBox m_Field
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerMessageBox.NativeFieldInfoPtr_m_Field);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugUI.MessageBox>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerMessageBox.NativeFieldInfoPtr_m_Field), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x0600148D RID: 5261 RVA: 0x0006470C File Offset: 0x0006290C
		// (set) Token: 0x0600148E RID: 5262 RVA: 0x0006472A File Offset: 0x0006292A
		public unsafe static Color32 k_WarningBackgroundColor
		{
			get
			{
				Color32 color;
				IL2CPP.il2cpp_field_static_get_value(DebugUIHandlerMessageBox.NativeFieldInfoPtr_k_WarningBackgroundColor, (void*)(&color));
				return color;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugUIHandlerMessageBox.NativeFieldInfoPtr_k_WarningBackgroundColor, (void*)(&value));
			}
		}

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x0600148F RID: 5263 RVA: 0x0006473C File Offset: 0x0006293C
		// (set) Token: 0x06001490 RID: 5264 RVA: 0x0006475A File Offset: 0x0006295A
		public unsafe static Color32 k_WarningTextColor
		{
			get
			{
				Color32 color;
				IL2CPP.il2cpp_field_static_get_value(DebugUIHandlerMessageBox.NativeFieldInfoPtr_k_WarningTextColor, (void*)(&color));
				return color;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugUIHandlerMessageBox.NativeFieldInfoPtr_k_WarningTextColor, (void*)(&value));
			}
		}

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x06001491 RID: 5265 RVA: 0x0006476C File Offset: 0x0006296C
		// (set) Token: 0x06001492 RID: 5266 RVA: 0x0006478A File Offset: 0x0006298A
		public unsafe static Color32 k_ErrorBackgroundColor
		{
			get
			{
				Color32 color;
				IL2CPP.il2cpp_field_static_get_value(DebugUIHandlerMessageBox.NativeFieldInfoPtr_k_ErrorBackgroundColor, (void*)(&color));
				return color;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugUIHandlerMessageBox.NativeFieldInfoPtr_k_ErrorBackgroundColor, (void*)(&value));
			}
		}

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x06001493 RID: 5267 RVA: 0x0006479C File Offset: 0x0006299C
		// (set) Token: 0x06001494 RID: 5268 RVA: 0x000647BA File Offset: 0x000629BA
		public unsafe static Color32 k_ErrorTextColor
		{
			get
			{
				Color32 color;
				IL2CPP.il2cpp_field_static_get_value(DebugUIHandlerMessageBox.NativeFieldInfoPtr_k_ErrorTextColor, (void*)(&color));
				return color;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugUIHandlerMessageBox.NativeFieldInfoPtr_k_ErrorTextColor, (void*)(&value));
			}
		}

		// Token: 0x04000ED4 RID: 3796
		private static readonly IntPtr NativeFieldInfoPtr_nameLabel;

		// Token: 0x04000ED5 RID: 3797
		private static readonly IntPtr NativeFieldInfoPtr_m_Field;

		// Token: 0x04000ED6 RID: 3798
		private static readonly IntPtr NativeFieldInfoPtr_k_WarningBackgroundColor;

		// Token: 0x04000ED7 RID: 3799
		private static readonly IntPtr NativeFieldInfoPtr_k_WarningTextColor;

		// Token: 0x04000ED8 RID: 3800
		private static readonly IntPtr NativeFieldInfoPtr_k_ErrorBackgroundColor;

		// Token: 0x04000ED9 RID: 3801
		private static readonly IntPtr NativeFieldInfoPtr_k_ErrorTextColor;

		// Token: 0x04000EDA RID: 3802
		private static readonly IntPtr NativeMethodInfoPtr_SetWidget_Internal_Virtual_Void_Widget_0;

		// Token: 0x04000EDB RID: 3803
		private static readonly IntPtr NativeMethodInfoPtr_OnSelection_Public_Virtual_Boolean_Boolean_DebugUIHandlerWidget_0;

		// Token: 0x04000EDC RID: 3804
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
