using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x020000B7 RID: 183
	public class TemplateContainer : BindableElement
	{
		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06000942 RID: 2370 RVA: 0x00030980 File Offset: 0x0002EB80
		// (set) Token: 0x06000943 RID: 2371 RVA: 0x000309CC File Offset: 0x0002EBCC
		public unsafe string templateId
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TemplateContainer.NativeMethodInfoPtr_get_templateId_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631607, XrefRangeEnd = 631608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TemplateContainer.NativeMethodInfoPtr_set_templateId_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000951 RID: 2385 RVA: 0x00030DFD File Offset: 0x0002EFFD
		// (set) Token: 0x06000944 RID: 2372 RVA: 0x00030A28 File Offset: 0x0002EC28
		public unsafe VisualTreeAsset templateSource
		{
			get
			{
				return this.m_TemplateSource;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631608, XrefRangeEnd = 631609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TemplateContainer.NativeMethodInfoPtr_set_templateSource_Internal_set_Void_VisualTreeAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x00030A84 File Offset: 0x0002EC84
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 631612, RefRangeEnd = 631613, XrefRangeStart = 631609, XrefRangeEnd = 631612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TemplateContainer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TemplateContainer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TemplateContainer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x00030AD0 File Offset: 0x0002ECD0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 631616, RefRangeEnd = 631617, XrefRangeStart = 631613, XrefRangeEnd = 631616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TemplateContainer(string templateId)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TemplateContainer>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(templateId);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TemplateContainer.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000947 RID: 2375 RVA: 0x00030B34 File Offset: 0x0002ED34
		public unsafe override VisualElement contentContainer
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TemplateContainer.NativeMethodInfoPtr_get_contentContainer_Public_Virtual_get_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
		}

		// Token: 0x06000948 RID: 2376 RVA: 0x00030B98 File Offset: 0x0002ED98
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 631618, RefRangeEnd = 631619, XrefRangeStart = 631617, XrefRangeEnd = 631618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetContentContainer(VisualElement content)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(content);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TemplateContainer.NativeMethodInfoPtr_SetContentContainer_Internal_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000949 RID: 2377 RVA: 0x00030BF4 File Offset: 0x0002EDF4
		// Note: this type is marked as 'beforefieldinit'.
		static TemplateContainer()
		{
			Il2CppClassPointerStore<TemplateContainer>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "TemplateContainer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TemplateContainer>.NativeClassPtr);
			TemplateContainer.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TemplateContainer>.NativeClassPtr, "<templateId>k__BackingField");
			TemplateContainer.NativeFieldInfoPtr_m_ContentContainer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TemplateContainer>.NativeClassPtr, "m_ContentContainer");
			TemplateContainer.NativeFieldInfoPtr_m_TemplateSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TemplateContainer>.NativeClassPtr, "m_TemplateSource");
			TemplateContainer.NativeMethodInfoPtr_get_templateId_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TemplateContainer>.NativeClassPtr, 100664469);
			TemplateContainer.NativeMethodInfoPtr_set_templateId_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TemplateContainer>.NativeClassPtr, 100664470);
			TemplateContainer.NativeMethodInfoPtr_set_templateSource_Internal_set_Void_VisualTreeAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TemplateContainer>.NativeClassPtr, 100664471);
			TemplateContainer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TemplateContainer>.NativeClassPtr, 100664472);
			TemplateContainer.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TemplateContainer>.NativeClassPtr, 100664473);
			TemplateContainer.NativeMethodInfoPtr_get_contentContainer_Public_Virtual_get_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TemplateContainer>.NativeClassPtr, 100664474);
			TemplateContainer.NativeMethodInfoPtr_SetContentContainer_Internal_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TemplateContainer>.NativeClassPtr, 100664475);
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x00030CEC File Offset: 0x0002EEEC
		public TemplateContainer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x0600094B RID: 2379 RVA: 0x00030CF8 File Offset: 0x0002EEF8
		// (set) Token: 0x0600094C RID: 2380 RVA: 0x00030D21 File Offset: 0x0002EF21
		public new unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TemplateContainer.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TemplateContainer.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x0600094D RID: 2381 RVA: 0x00030D48 File Offset: 0x0002EF48
		// (set) Token: 0x0600094E RID: 2382 RVA: 0x00030D7C File Offset: 0x0002EF7C
		public unsafe VisualElement m_ContentContainer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TemplateContainer.NativeFieldInfoPtr_m_ContentContainer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TemplateContainer.NativeFieldInfoPtr_m_ContentContainer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x0600094F RID: 2383 RVA: 0x00030DA4 File Offset: 0x0002EFA4
		// (set) Token: 0x06000950 RID: 2384 RVA: 0x00030DD8 File Offset: 0x0002EFD8
		public unsafe VisualTreeAsset m_TemplateSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TemplateContainer.NativeFieldInfoPtr_m_TemplateSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualTreeAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TemplateContainer.NativeFieldInfoPtr_m_TemplateSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040006CA RID: 1738
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x040006CB RID: 1739
		private static readonly IntPtr NativeFieldInfoPtr_m_ContentContainer;

		// Token: 0x040006CC RID: 1740
		private static readonly IntPtr NativeFieldInfoPtr_m_TemplateSource;

		// Token: 0x040006CD RID: 1741
		private static readonly IntPtr NativeMethodInfoPtr_get_templateId_Public_get_String_0;

		// Token: 0x040006CE RID: 1742
		private static readonly IntPtr NativeMethodInfoPtr_set_templateId_Private_set_Void_String_0;

		// Token: 0x040006CF RID: 1743
		private static readonly IntPtr NativeMethodInfoPtr_set_templateSource_Internal_set_Void_VisualTreeAsset_0;

		// Token: 0x040006D0 RID: 1744
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040006D1 RID: 1745
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x040006D2 RID: 1746
		private static readonly IntPtr NativeMethodInfoPtr_get_contentContainer_Public_Virtual_get_VisualElement_0;

		// Token: 0x040006D3 RID: 1747
		private static readonly IntPtr NativeMethodInfoPtr_SetContentContainer_Internal_Void_VisualElement_0;

		// Token: 0x020000B8 RID: 184
		public new class UxmlFactory : UxmlFactory<TemplateContainer, TemplateContainer.UxmlTraits>
		{
			// Token: 0x170002D4 RID: 724
			// (get) Token: 0x06000952 RID: 2386 RVA: 0x00030E08 File Offset: 0x0002F008
			public unsafe override string uxmlName
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631531, XrefRangeEnd = 631533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TemplateContainer.UxmlFactory.NativeMethodInfoPtr_get_uxmlName_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x170002D5 RID: 725
			// (get) Token: 0x06000953 RID: 2387 RVA: 0x00030E60 File Offset: 0x0002F060
			public unsafe override string uxmlQualifiedName
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631533, XrefRangeEnd = 631536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TemplateContainer.UxmlFactory.NativeMethodInfoPtr_get_uxmlQualifiedName_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06000954 RID: 2388 RVA: 0x00030EB8 File Offset: 0x0002F0B8
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 631539, RefRangeEnd = 631540, XrefRangeStart = 631536, XrefRangeEnd = 631539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlFactory()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TemplateContainer.UxmlFactory>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TemplateContainer.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000955 RID: 2389 RVA: 0x00030F04 File Offset: 0x0002F104
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlFactory()
			{
				Il2CppClassPointerStore<TemplateContainer.UxmlFactory>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TemplateContainer>.NativeClassPtr, "UxmlFactory");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TemplateContainer.UxmlFactory>.NativeClassPtr);
				TemplateContainer.UxmlFactory.NativeMethodInfoPtr_get_uxmlName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TemplateContainer.UxmlFactory>.NativeClassPtr, 100664476);
				TemplateContainer.UxmlFactory.NativeMethodInfoPtr_get_uxmlQualifiedName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TemplateContainer.UxmlFactory>.NativeClassPtr, 100664477);
				TemplateContainer.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TemplateContainer.UxmlFactory>.NativeClassPtr, 100664478);
			}

			// Token: 0x06000956 RID: 2390 RVA: 0x00030F6B File Offset: 0x0002F16B
			public UxmlFactory(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040006D4 RID: 1748
			private static readonly IntPtr NativeMethodInfoPtr_get_uxmlName_Public_Virtual_get_String_0;

			// Token: 0x040006D5 RID: 1749
			private static readonly IntPtr NativeMethodInfoPtr_get_uxmlQualifiedName_Public_Virtual_get_String_0;

			// Token: 0x040006D6 RID: 1750
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000B9 RID: 185
		public new class UxmlTraits : BindableElement.UxmlTraits
		{
			// Token: 0x06000957 RID: 2391 RVA: 0x00030F74 File Offset: 0x0002F174
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631540, XrefRangeEnd = 631597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TemplateContainer.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000958 RID: 2392 RVA: 0x00031010 File Offset: 0x0002F210
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631597, XrefRangeEnd = 631607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlTraits()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TemplateContainer.UxmlTraits>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TemplateContainer.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000959 RID: 2393 RVA: 0x0003105C File Offset: 0x0002F25C
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlTraits()
			{
				Il2CppClassPointerStore<TemplateContainer.UxmlTraits>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TemplateContainer>.NativeClassPtr, "UxmlTraits");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TemplateContainer.UxmlTraits>.NativeClassPtr);
				TemplateContainer.UxmlTraits.NativeFieldInfoPtr_m_Template = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TemplateContainer.UxmlTraits>.NativeClassPtr, "m_Template");
				TemplateContainer.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TemplateContainer.UxmlTraits>.NativeClassPtr, 100664479);
				TemplateContainer.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TemplateContainer.UxmlTraits>.NativeClassPtr, 100664480);
			}

			// Token: 0x0600095A RID: 2394 RVA: 0x000310C3 File Offset: 0x0002F2C3
			public UxmlTraits(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002D6 RID: 726
			// (get) Token: 0x0600095B RID: 2395 RVA: 0x000310CC File Offset: 0x0002F2CC
			// (set) Token: 0x0600095C RID: 2396 RVA: 0x00031100 File Offset: 0x0002F300
			public unsafe UxmlStringAttributeDescription m_Template
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TemplateContainer.UxmlTraits.NativeFieldInfoPtr_m_Template);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlStringAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TemplateContainer.UxmlTraits.NativeFieldInfoPtr_m_Template), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040006D7 RID: 1751
			private static readonly IntPtr NativeFieldInfoPtr_m_Template;

			// Token: 0x040006D8 RID: 1752
			private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0;

			// Token: 0x040006D9 RID: 1753
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x020000BA RID: 186
			public sealed class <get_uxmlChildElementsDescription>d__3
			{
			}
		}
	}
}
