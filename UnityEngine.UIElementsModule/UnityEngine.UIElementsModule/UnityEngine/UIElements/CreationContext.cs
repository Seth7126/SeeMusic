using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x020002F7 RID: 759
	public sealed class CreationContext : ValueType
	{
		// Token: 0x17000C57 RID: 3159
		// (get) Token: 0x060027A3 RID: 10147 RVA: 0x000BA9A8 File Offset: 0x000B8BA8
		// (set) Token: 0x060027A4 RID: 10148 RVA: 0x000BAA04 File Offset: 0x000B8C04
		public unsafe VisualElement target
		{
			[CallerCount(88)]
			[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CreationContext.NativeMethodInfoPtr_get_target_Public_get_VisualElement_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 71319, RefRangeEnd = 71322, XrefRangeStart = 71319, XrefRangeEnd = 71322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CreationContext.NativeMethodInfoPtr_set_target_Private_set_Void_VisualElement_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000C58 RID: 3160
		// (get) Token: 0x060027A5 RID: 10149 RVA: 0x000BAA64 File Offset: 0x000B8C64
		// (set) Token: 0x060027A6 RID: 10150 RVA: 0x000BAAC0 File Offset: 0x000B8CC0
		public unsafe VisualTreeAsset visualTreeAsset
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 71316, RefRangeEnd = 71318, XrefRangeStart = 71316, XrefRangeEnd = 71318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CreationContext.NativeMethodInfoPtr_get_visualTreeAsset_Public_get_VisualTreeAsset_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualTreeAsset>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 71315, RefRangeEnd = 71316, XrefRangeStart = 71315, XrefRangeEnd = 71316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CreationContext.NativeMethodInfoPtr_set_visualTreeAsset_Private_set_Void_VisualTreeAsset_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000C59 RID: 3161
		// (get) Token: 0x060027A7 RID: 10151 RVA: 0x000BAB20 File Offset: 0x000B8D20
		// (set) Token: 0x060027A8 RID: 10152 RVA: 0x000BAB7C File Offset: 0x000B8D7C
		public unsafe Dictionary<string, VisualElement> slotInsertionPoints
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CreationContext.NativeMethodInfoPtr_get_slotInsertionPoints_Public_get_Dictionary_2_String_VisualElement_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, VisualElement>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CreationContext.NativeMethodInfoPtr_set_slotInsertionPoints_Private_set_Void_Dictionary_2_String_VisualElement_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000C5A RID: 3162
		// (get) Token: 0x060027A9 RID: 10153 RVA: 0x000BABDC File Offset: 0x000B8DDC
		// (set) Token: 0x060027AA RID: 10154 RVA: 0x000BAC38 File Offset: 0x000B8E38
		public unsafe List<TemplateAsset.AttributeOverride> attributeOverrides
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CreationContext.NativeMethodInfoPtr_get_attributeOverrides_Internal_get_List_1_AttributeOverride_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<TemplateAsset.AttributeOverride>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CreationContext.NativeMethodInfoPtr_set_attributeOverrides_Private_set_Void_List_1_AttributeOverride_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060027AB RID: 10155 RVA: 0x000BAC98 File Offset: 0x000B8E98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 664924, XrefRangeEnd = 664931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CreationContext(Dictionary<string, VisualElement> slotInsertionPoints, List<TemplateAsset.AttributeOverride> attributeOverrides, VisualTreeAsset vta, VisualElement target)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CreationContext>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(slotInsertionPoints);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributeOverrides);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(vta);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CreationContext.NativeMethodInfoPtr__ctor_Internal_Void_Dictionary_2_String_VisualElement_List_1_AttributeOverride_VisualTreeAsset_VisualElement_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060027AC RID: 10156 RVA: 0x000BAD48 File Offset: 0x000B8F48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 664931, XrefRangeEnd = 664937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CreationContext.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060027AD RID: 10157 RVA: 0x000BADB4 File Offset: 0x000B8FB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 664954, RefRangeEnd = 664955, XrefRangeStart = 664937, XrefRangeEnd = 664954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(CreationContext other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(other));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CreationContext.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_CreationContext_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060027AE RID: 10158 RVA: 0x000BAE28 File Offset: 0x000B9028
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 664955, XrefRangeEnd = 664967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CreationContext.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060027AF RID: 10159 RVA: 0x000BAE80 File Offset: 0x000B9080
		// Note: this type is marked as 'beforefieldinit'.
		static CreationContext()
		{
			Il2CppClassPointerStore<CreationContext>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "CreationContext");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CreationContext>.NativeClassPtr);
			CreationContext.NativeFieldInfoPtr_Default = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CreationContext>.NativeClassPtr, "Default");
			CreationContext.NativeFieldInfoPtr_field_Private_VisualElement_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CreationContext>.NativeClassPtr, "<target>k__BackingField");
			CreationContext.NativeFieldInfoPtr_field_Private_VisualTreeAsset_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CreationContext>.NativeClassPtr, "<visualTreeAsset>k__BackingField");
			CreationContext.NativeFieldInfoPtr_field_Private_Dictionary_2_String_VisualElement_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CreationContext>.NativeClassPtr, "<slotInsertionPoints>k__BackingField");
			CreationContext.NativeFieldInfoPtr_field_Private_List_1_AttributeOverride_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CreationContext>.NativeClassPtr, "<attributeOverrides>k__BackingField");
			CreationContext.NativeMethodInfoPtr_get_target_Public_get_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CreationContext>.NativeClassPtr, 100667918);
			CreationContext.NativeMethodInfoPtr_set_target_Private_set_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CreationContext>.NativeClassPtr, 100667919);
			CreationContext.NativeMethodInfoPtr_get_visualTreeAsset_Public_get_VisualTreeAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CreationContext>.NativeClassPtr, 100667920);
			CreationContext.NativeMethodInfoPtr_set_visualTreeAsset_Private_set_Void_VisualTreeAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CreationContext>.NativeClassPtr, 100667921);
			CreationContext.NativeMethodInfoPtr_get_slotInsertionPoints_Public_get_Dictionary_2_String_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CreationContext>.NativeClassPtr, 100667922);
			CreationContext.NativeMethodInfoPtr_set_slotInsertionPoints_Private_set_Void_Dictionary_2_String_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CreationContext>.NativeClassPtr, 100667923);
			CreationContext.NativeMethodInfoPtr_get_attributeOverrides_Internal_get_List_1_AttributeOverride_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CreationContext>.NativeClassPtr, 100667924);
			CreationContext.NativeMethodInfoPtr_set_attributeOverrides_Private_set_Void_List_1_AttributeOverride_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CreationContext>.NativeClassPtr, 100667925);
			CreationContext.NativeMethodInfoPtr__ctor_Internal_Void_Dictionary_2_String_VisualElement_List_1_AttributeOverride_VisualTreeAsset_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CreationContext>.NativeClassPtr, 100667926);
			CreationContext.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CreationContext>.NativeClassPtr, 100667927);
			CreationContext.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CreationContext>.NativeClassPtr, 100667928);
			CreationContext.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CreationContext>.NativeClassPtr, 100667929);
		}

		// Token: 0x060027B0 RID: 10160 RVA: 0x0000679C File Offset: 0x0000499C
		public CreationContext(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060027B1 RID: 10161 RVA: 0x000BB004 File Offset: 0x000B9204
		public CreationContext()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CreationContext>.NativeClassPtr))
		{
		}

		// Token: 0x17000C52 RID: 3154
		// (get) Token: 0x060027B2 RID: 10162 RVA: 0x000BB018 File Offset: 0x000B9218
		// (set) Token: 0x060027B3 RID: 10163 RVA: 0x000BB05B File Offset: 0x000B925B
		public unsafe static CreationContext Default
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CreationContext>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(CreationContext.NativeFieldInfoPtr_Default, intPtr);
				return new CreationContext(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CreationContext>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CreationContext.NativeFieldInfoPtr_Default, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x17000C53 RID: 3155
		// (get) Token: 0x060027B4 RID: 10164 RVA: 0x000BB078 File Offset: 0x000B9278
		// (set) Token: 0x060027B5 RID: 10165 RVA: 0x000BB0AC File Offset: 0x000B92AC
		public unsafe VisualElement field_Private_VisualElement_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CreationContext.NativeFieldInfoPtr_field_Private_VisualElement_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CreationContext.NativeFieldInfoPtr_field_Private_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C54 RID: 3156
		// (get) Token: 0x060027B6 RID: 10166 RVA: 0x000BB0D4 File Offset: 0x000B92D4
		// (set) Token: 0x060027B7 RID: 10167 RVA: 0x000BB108 File Offset: 0x000B9308
		public unsafe VisualTreeAsset field_Private_VisualTreeAsset_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CreationContext.NativeFieldInfoPtr_field_Private_VisualTreeAsset_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualTreeAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CreationContext.NativeFieldInfoPtr_field_Private_VisualTreeAsset_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C55 RID: 3157
		// (get) Token: 0x060027B8 RID: 10168 RVA: 0x000BB130 File Offset: 0x000B9330
		// (set) Token: 0x060027B9 RID: 10169 RVA: 0x000BB164 File Offset: 0x000B9364
		public unsafe Dictionary<string, VisualElement> field_Private_Dictionary_2_String_VisualElement_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CreationContext.NativeFieldInfoPtr_field_Private_Dictionary_2_String_VisualElement_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, VisualElement>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CreationContext.NativeFieldInfoPtr_field_Private_Dictionary_2_String_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C56 RID: 3158
		// (get) Token: 0x060027BA RID: 10170 RVA: 0x000BB18C File Offset: 0x000B938C
		// (set) Token: 0x060027BB RID: 10171 RVA: 0x000BB1C0 File Offset: 0x000B93C0
		public unsafe List<TemplateAsset.AttributeOverride> field_Private_List_1_AttributeOverride_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CreationContext.NativeFieldInfoPtr_field_Private_List_1_AttributeOverride_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TemplateAsset.AttributeOverride>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CreationContext.NativeFieldInfoPtr_field_Private_List_1_AttributeOverride_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x060027BC RID: 10172 RVA: 0x000BB1E8 File Offset: 0x000B93E8
		public static bool operator ==(CreationContext context1, CreationContext context2)
		{
			return context1.Equals(context2);
		}

		// Token: 0x060027BD RID: 10173 RVA: 0x000BB204 File Offset: 0x000B9404
		public static bool operator !=(CreationContext context1, CreationContext context2)
		{
			return !(context1 == context2);
		}

		// Token: 0x04001B9E RID: 7070
		private static readonly IntPtr NativeFieldInfoPtr_Default;

		// Token: 0x04001B9F RID: 7071
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_VisualElement_0;

		// Token: 0x04001BA0 RID: 7072
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_VisualTreeAsset_0;

		// Token: 0x04001BA1 RID: 7073
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Dictionary_2_String_VisualElement_0;

		// Token: 0x04001BA2 RID: 7074
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_List_1_AttributeOverride_0;

		// Token: 0x04001BA3 RID: 7075
		private static readonly IntPtr NativeMethodInfoPtr_get_target_Public_get_VisualElement_0;

		// Token: 0x04001BA4 RID: 7076
		private static readonly IntPtr NativeMethodInfoPtr_set_target_Private_set_Void_VisualElement_0;

		// Token: 0x04001BA5 RID: 7077
		private static readonly IntPtr NativeMethodInfoPtr_get_visualTreeAsset_Public_get_VisualTreeAsset_0;

		// Token: 0x04001BA6 RID: 7078
		private static readonly IntPtr NativeMethodInfoPtr_set_visualTreeAsset_Private_set_Void_VisualTreeAsset_0;

		// Token: 0x04001BA7 RID: 7079
		private static readonly IntPtr NativeMethodInfoPtr_get_slotInsertionPoints_Public_get_Dictionary_2_String_VisualElement_0;

		// Token: 0x04001BA8 RID: 7080
		private static readonly IntPtr NativeMethodInfoPtr_set_slotInsertionPoints_Private_set_Void_Dictionary_2_String_VisualElement_0;

		// Token: 0x04001BA9 RID: 7081
		private static readonly IntPtr NativeMethodInfoPtr_get_attributeOverrides_Internal_get_List_1_AttributeOverride_0;

		// Token: 0x04001BAA RID: 7082
		private static readonly IntPtr NativeMethodInfoPtr_set_attributeOverrides_Private_set_Void_List_1_AttributeOverride_0;

		// Token: 0x04001BAB RID: 7083
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Dictionary_2_String_VisualElement_List_1_AttributeOverride_VisualTreeAsset_VisualElement_0;

		// Token: 0x04001BAC RID: 7084
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001BAD RID: 7085
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_CreationContext_0;

		// Token: 0x04001BAE RID: 7086
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;
	}
}
