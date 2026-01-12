using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x0200000A RID: 10
	public class BindableElement : VisualElement
	{
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00003B48 File Offset: 0x00001D48
		// (set) Token: 0x06000068 RID: 104 RVA: 0x00003789 File Offset: 0x00001989
		public unsafe virtual IBinding binding
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindableElement.NativeMethodInfoPtr_get_binding_Public_Virtual_Final_New_get_IBinding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IBinding>(intPtr3) : null;
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000069 RID: 105 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x06000060 RID: 96 RVA: 0x00003BA0 File Offset: 0x00001DA0
		public unsafe virtual string bindingPath
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620618, XrefRangeEnd = 620619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindableElement.NativeMethodInfoPtr_set_bindingPath_Public_Virtual_Final_New_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00003BFC File Offset: 0x00001DFC
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 620623, RefRangeEnd = 620635, XrefRangeStart = 620619, XrefRangeEnd = 620623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BindableElement()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BindableElement>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindableElement.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00003C48 File Offset: 0x00001E48
		// Note: this type is marked as 'beforefieldinit'.
		static BindableElement()
		{
			Il2CppClassPointerStore<BindableElement>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "BindableElement");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BindableElement>.NativeClassPtr);
			BindableElement.NativeFieldInfoPtr_field_Private_IBinding_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BindableElement>.NativeClassPtr, "<binding>k__BackingField");
			BindableElement.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BindableElement>.NativeClassPtr, "<bindingPath>k__BackingField");
			BindableElement.NativeMethodInfoPtr_get_binding_Public_Virtual_Final_New_get_IBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindableElement>.NativeClassPtr, 100663338);
			BindableElement.NativeMethodInfoPtr_set_bindingPath_Public_Virtual_Final_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindableElement>.NativeClassPtr, 100663339);
			BindableElement.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindableElement>.NativeClassPtr, 100663340);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00003CDC File Offset: 0x00001EDC
		public BindableElement(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00003CE8 File Offset: 0x00001EE8
		// (set) Token: 0x06000065 RID: 101 RVA: 0x00003D1C File Offset: 0x00001F1C
		public unsafe IBinding field_Private_IBinding_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindableElement.NativeFieldInfoPtr_field_Private_IBinding_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IBinding>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindableElement.NativeFieldInfoPtr_field_Private_IBinding_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00003D44 File Offset: 0x00001F44
		// (set) Token: 0x06000067 RID: 103 RVA: 0x00003D6D File Offset: 0x00001F6D
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindableElement.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindableElement.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000040 RID: 64
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IBinding_0;

		// Token: 0x04000041 RID: 65
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04000042 RID: 66
		private static readonly IntPtr NativeMethodInfoPtr_get_binding_Public_Virtual_Final_New_get_IBinding_0;

		// Token: 0x04000043 RID: 67
		private static readonly IntPtr NativeMethodInfoPtr_set_bindingPath_Public_Virtual_Final_New_set_Void_String_0;

		// Token: 0x04000044 RID: 68
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200000B RID: 11
		public new class UxmlFactory : UxmlFactory<BindableElement, BindableElement.UxmlTraits>
		{
			// Token: 0x0600006A RID: 106 RVA: 0x00003D94 File Offset: 0x00001F94
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 620586, RefRangeEnd = 620587, XrefRangeStart = 620583, XrefRangeEnd = 620586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlFactory()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BindableElement.UxmlFactory>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindableElement.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600006B RID: 107 RVA: 0x00003DDF File Offset: 0x00001FDF
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlFactory()
			{
				Il2CppClassPointerStore<BindableElement.UxmlFactory>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BindableElement>.NativeClassPtr, "UxmlFactory");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BindableElement.UxmlFactory>.NativeClassPtr);
				BindableElement.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindableElement.UxmlFactory>.NativeClassPtr, 100663341);
			}

			// Token: 0x0600006C RID: 108 RVA: 0x00003E13 File Offset: 0x00002013
			public UxmlFactory(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000045 RID: 69
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200000C RID: 12
		public new class UxmlTraits : VisualElement.UxmlTraits
		{
			// Token: 0x0600006D RID: 109 RVA: 0x00003E1C File Offset: 0x0000201C
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 620597, RefRangeEnd = 620604, XrefRangeStart = 620587, XrefRangeEnd = 620597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlTraits()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BindableElement.UxmlTraits>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindableElement.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600006E RID: 110 RVA: 0x00003E68 File Offset: 0x00002068
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 620611, RefRangeEnd = 620618, XrefRangeStart = 620604, XrefRangeEnd = 620611, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BindableElement.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600006F RID: 111 RVA: 0x00003F04 File Offset: 0x00002104
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlTraits()
			{
				Il2CppClassPointerStore<BindableElement.UxmlTraits>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BindableElement>.NativeClassPtr, "UxmlTraits");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BindableElement.UxmlTraits>.NativeClassPtr);
				BindableElement.UxmlTraits.NativeFieldInfoPtr_m_PropertyPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BindableElement.UxmlTraits>.NativeClassPtr, "m_PropertyPath");
				BindableElement.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindableElement.UxmlTraits>.NativeClassPtr, 100663342);
				BindableElement.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindableElement.UxmlTraits>.NativeClassPtr, 100663343);
			}

			// Token: 0x06000070 RID: 112 RVA: 0x00003F6B File Offset: 0x0000216B
			public UxmlTraits(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700001C RID: 28
			// (get) Token: 0x06000071 RID: 113 RVA: 0x00003F74 File Offset: 0x00002174
			// (set) Token: 0x06000072 RID: 114 RVA: 0x00003FA8 File Offset: 0x000021A8
			public unsafe UxmlStringAttributeDescription m_PropertyPath
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindableElement.UxmlTraits.NativeFieldInfoPtr_m_PropertyPath);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlStringAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindableElement.UxmlTraits.NativeFieldInfoPtr_m_PropertyPath), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000046 RID: 70
			private static readonly IntPtr NativeFieldInfoPtr_m_PropertyPath;

			// Token: 0x04000047 RID: 71
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000048 RID: 72
			private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0;
		}
	}
}
