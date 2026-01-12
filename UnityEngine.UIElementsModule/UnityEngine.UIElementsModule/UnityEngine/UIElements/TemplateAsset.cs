using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x020002C6 RID: 710
	[Serializable]
	public class TemplateAsset : VisualElementAsset
	{
		// Token: 0x17000BC9 RID: 3017
		// (get) Token: 0x060025F4 RID: 9716 RVA: 0x000B35C4 File Offset: 0x000B17C4
		// (set) Token: 0x06002600 RID: 9728 RVA: 0x000B383E File Offset: 0x000B1A3E
		public unsafe List<TemplateAsset.AttributeOverride> attributeOverrides
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 663034, RefRangeEnd = 663035, XrefRangeStart = 663027, XrefRangeEnd = 663034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TemplateAsset.NativeMethodInfoPtr_get_attributeOverrides_Public_get_List_1_AttributeOverride_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<TemplateAsset.AttributeOverride>>(intPtr3) : null;
			}
			set
			{
				this.m_AttributeOverrides = value;
			}
		}

		// Token: 0x17000BCA RID: 3018
		// (get) Token: 0x060025F5 RID: 9717 RVA: 0x000B361C File Offset: 0x000B181C
		// (set) Token: 0x06002601 RID: 9729 RVA: 0x000B3848 File Offset: 0x000B1A48
		public unsafe List<VisualTreeAsset.SlotUsageEntry> slotUsages
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TemplateAsset.NativeMethodInfoPtr_get_slotUsages_Internal_get_List_1_SlotUsageEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<VisualTreeAsset.SlotUsageEntry>>(intPtr3) : null;
			}
			set
			{
				this.m_SlotUsages = value;
			}
		}

		// Token: 0x060025F6 RID: 9718 RVA: 0x000B3674 File Offset: 0x000B1874
		// Note: this type is marked as 'beforefieldinit'.
		static TemplateAsset()
		{
			Il2CppClassPointerStore<TemplateAsset>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "TemplateAsset");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TemplateAsset>.NativeClassPtr);
			TemplateAsset.NativeFieldInfoPtr_m_TemplateAlias = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TemplateAsset>.NativeClassPtr, "m_TemplateAlias");
			TemplateAsset.NativeFieldInfoPtr_m_AttributeOverrides = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TemplateAsset>.NativeClassPtr, "m_AttributeOverrides");
			TemplateAsset.NativeFieldInfoPtr_m_SlotUsages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TemplateAsset>.NativeClassPtr, "m_SlotUsages");
			TemplateAsset.NativeMethodInfoPtr_get_attributeOverrides_Public_get_List_1_AttributeOverride_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TemplateAsset>.NativeClassPtr, 100667761);
			TemplateAsset.NativeMethodInfoPtr_get_slotUsages_Internal_get_List_1_SlotUsageEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TemplateAsset>.NativeClassPtr, 100667762);
		}

		// Token: 0x060025F7 RID: 9719 RVA: 0x000B3708 File Offset: 0x000B1908
		public TemplateAsset(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000BC6 RID: 3014
		// (get) Token: 0x060025F8 RID: 9720 RVA: 0x000B3714 File Offset: 0x000B1914
		// (set) Token: 0x060025F9 RID: 9721 RVA: 0x000B373D File Offset: 0x000B193D
		public unsafe string m_TemplateAlias
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TemplateAsset.NativeFieldInfoPtr_m_TemplateAlias);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TemplateAsset.NativeFieldInfoPtr_m_TemplateAlias), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000BC7 RID: 3015
		// (get) Token: 0x060025FA RID: 9722 RVA: 0x000B3764 File Offset: 0x000B1964
		// (set) Token: 0x060025FB RID: 9723 RVA: 0x000B3798 File Offset: 0x000B1998
		public unsafe List<TemplateAsset.AttributeOverride> m_AttributeOverrides
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TemplateAsset.NativeFieldInfoPtr_m_AttributeOverrides);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TemplateAsset.AttributeOverride>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TemplateAsset.NativeFieldInfoPtr_m_AttributeOverrides), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BC8 RID: 3016
		// (get) Token: 0x060025FC RID: 9724 RVA: 0x000B37C0 File Offset: 0x000B19C0
		// (set) Token: 0x060025FD RID: 9725 RVA: 0x000B37F4 File Offset: 0x000B19F4
		public unsafe List<VisualTreeAsset.SlotUsageEntry> m_SlotUsages
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TemplateAsset.NativeFieldInfoPtr_m_SlotUsages);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<VisualTreeAsset.SlotUsageEntry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TemplateAsset.NativeFieldInfoPtr_m_SlotUsages), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BCB RID: 3019
		// (get) Token: 0x060025FE RID: 9726 RVA: 0x000B381C File Offset: 0x000B1A1C
		// (set) Token: 0x060025FF RID: 9727 RVA: 0x000B3834 File Offset: 0x000B1A34
		public string templateAlias
		{
			get
			{
				return this.m_TemplateAlias;
			}
			set
			{
				this.m_TemplateAlias = value;
			}
		}

		// Token: 0x06002602 RID: 9730 RVA: 0x00003789 File Offset: 0x00001989
		public void AddSlotUsage(string slotName, int resId)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x04001AAC RID: 6828
		private static readonly IntPtr NativeFieldInfoPtr_m_TemplateAlias;

		// Token: 0x04001AAD RID: 6829
		private static readonly IntPtr NativeFieldInfoPtr_m_AttributeOverrides;

		// Token: 0x04001AAE RID: 6830
		private static readonly IntPtr NativeFieldInfoPtr_m_SlotUsages;

		// Token: 0x04001AAF RID: 6831
		private static readonly IntPtr NativeMethodInfoPtr_get_attributeOverrides_Public_get_List_1_AttributeOverride_0;

		// Token: 0x04001AB0 RID: 6832
		private static readonly IntPtr NativeMethodInfoPtr_get_slotUsages_Internal_get_List_1_SlotUsageEntry_0;

		// Token: 0x020002C7 RID: 711
		[Serializable]
		public sealed class AttributeOverride : ValueType
		{
			// Token: 0x06002603 RID: 9731 RVA: 0x000B3854 File Offset: 0x000B1A54
			// Note: this type is marked as 'beforefieldinit'.
			static AttributeOverride()
			{
				Il2CppClassPointerStore<TemplateAsset.AttributeOverride>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TemplateAsset>.NativeClassPtr, "AttributeOverride");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TemplateAsset.AttributeOverride>.NativeClassPtr);
				TemplateAsset.AttributeOverride.NativeFieldInfoPtr_m_ElementName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TemplateAsset.AttributeOverride>.NativeClassPtr, "m_ElementName");
				TemplateAsset.AttributeOverride.NativeFieldInfoPtr_m_AttributeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TemplateAsset.AttributeOverride>.NativeClassPtr, "m_AttributeName");
				TemplateAsset.AttributeOverride.NativeFieldInfoPtr_m_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TemplateAsset.AttributeOverride>.NativeClassPtr, "m_Value");
			}

			// Token: 0x06002604 RID: 9732 RVA: 0x0000679C File Offset: 0x0000499C
			public AttributeOverride(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06002605 RID: 9733 RVA: 0x000B38BB File Offset: 0x000B1ABB
			public AttributeOverride()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TemplateAsset.AttributeOverride>.NativeClassPtr))
			{
			}

			// Token: 0x17000BCC RID: 3020
			// (get) Token: 0x06002606 RID: 9734 RVA: 0x000B38D0 File Offset: 0x000B1AD0
			// (set) Token: 0x06002607 RID: 9735 RVA: 0x000B38F9 File Offset: 0x000B1AF9
			public unsafe string m_ElementName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TemplateAsset.AttributeOverride.NativeFieldInfoPtr_m_ElementName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TemplateAsset.AttributeOverride.NativeFieldInfoPtr_m_ElementName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000BCD RID: 3021
			// (get) Token: 0x06002608 RID: 9736 RVA: 0x000B3920 File Offset: 0x000B1B20
			// (set) Token: 0x06002609 RID: 9737 RVA: 0x000B3949 File Offset: 0x000B1B49
			public unsafe string m_AttributeName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TemplateAsset.AttributeOverride.NativeFieldInfoPtr_m_AttributeName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TemplateAsset.AttributeOverride.NativeFieldInfoPtr_m_AttributeName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000BCE RID: 3022
			// (get) Token: 0x0600260A RID: 9738 RVA: 0x000B3970 File Offset: 0x000B1B70
			// (set) Token: 0x0600260B RID: 9739 RVA: 0x000B3999 File Offset: 0x000B1B99
			public unsafe string m_Value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TemplateAsset.AttributeOverride.NativeFieldInfoPtr_m_Value);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TemplateAsset.AttributeOverride.NativeFieldInfoPtr_m_Value), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04001AB1 RID: 6833
			private static readonly IntPtr NativeFieldInfoPtr_m_ElementName;

			// Token: 0x04001AB2 RID: 6834
			private static readonly IntPtr NativeFieldInfoPtr_m_AttributeName;

			// Token: 0x04001AB3 RID: 6835
			private static readonly IntPtr NativeFieldInfoPtr_m_Value;
		}
	}
}
