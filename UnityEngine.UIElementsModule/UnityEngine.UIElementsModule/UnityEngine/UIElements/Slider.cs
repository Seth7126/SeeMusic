using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x0200017C RID: 380
	public class Slider : BaseSlider<float>
	{
		// Token: 0x06001415 RID: 5141 RVA: 0x000610A0 File Offset: 0x0005F2A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644010, XrefRangeEnd = 644011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Slider()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Slider>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001416 RID: 5142 RVA: 0x000610EC File Offset: 0x0005F2EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644011, XrefRangeEnd = 644012, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Slider(float start, float end, SliderDirection direction = SliderDirection.Horizontal, float pageSize = 0f)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Slider>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref start;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref direction;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pageSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_SliderDirection_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001417 RID: 5143 RVA: 0x00061184 File Offset: 0x0005F384
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 644032, RefRangeEnd = 644035, XrefRangeStart = 644012, XrefRangeEnd = 644032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Slider(string label, float start = 0f, float end = 10f, SliderDirection direction = SliderDirection.Horizontal, float pageSize = 0f)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Slider>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(label);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref direction;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pageSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider.NativeMethodInfoPtr__ctor_Public_Void_String_Single_Single_SliderDirection_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001418 RID: 5144 RVA: 0x00061234 File Offset: 0x0005F434
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644035, XrefRangeEnd = 644062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override float SliderLerpUnclamped(float a, float b, float interpolant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref interpolant;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider.NativeMethodInfoPtr_SliderLerpUnclamped_Internal_Virtual_Single_Single_Single_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001419 RID: 5145 RVA: 0x000612C8 File Offset: 0x0005F4C8
		[CallerCount(0)]
		public unsafe override float SliderNormalizeValue(float currentValue, float lowerValue, float higherValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref currentValue;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerValue;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref higherValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider.NativeMethodInfoPtr_SliderNormalizeValue_Internal_Virtual_Single_Single_Single_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600141A RID: 5146 RVA: 0x0006135C File Offset: 0x0005F55C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644062, XrefRangeEnd = 644072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override float ParseStringToValue(string stringValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(stringValue);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider.NativeMethodInfoPtr_ParseStringToValue_Internal_Virtual_Single_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600141B RID: 5147 RVA: 0x000613D0 File Offset: 0x0005F5D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644072, XrefRangeEnd = 644096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ComputeValueFromKey(BaseSlider<float>.SliderKey sliderKey, bool isShift)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sliderKey;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isShift;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider.NativeMethodInfoPtr_ComputeValueFromKey_Internal_Virtual_Void_SliderKey_Single_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600141C RID: 5148 RVA: 0x00061444 File Offset: 0x0005F644
		// Note: this type is marked as 'beforefieldinit'.
		static Slider()
		{
			Il2CppClassPointerStore<Slider>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "Slider");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Slider>.NativeClassPtr);
			Slider.NativeFieldInfoPtr_ussClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Slider>.NativeClassPtr, "ussClassName");
			Slider.NativeFieldInfoPtr_labelUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Slider>.NativeClassPtr, "labelUssClassName");
			Slider.NativeFieldInfoPtr_inputUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Slider>.NativeClassPtr, "inputUssClassName");
			Slider.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider>.NativeClassPtr, 100665627);
			Slider.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_SliderDirection_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider>.NativeClassPtr, 100665628);
			Slider.NativeMethodInfoPtr__ctor_Public_Void_String_Single_Single_SliderDirection_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider>.NativeClassPtr, 100665629);
			Slider.NativeMethodInfoPtr_SliderLerpUnclamped_Internal_Virtual_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider>.NativeClassPtr, 100665630);
			Slider.NativeMethodInfoPtr_SliderNormalizeValue_Internal_Virtual_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider>.NativeClassPtr, 100665631);
			Slider.NativeMethodInfoPtr_ParseStringToValue_Internal_Virtual_Single_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider>.NativeClassPtr, 100665632);
			Slider.NativeMethodInfoPtr_ComputeValueFromKey_Internal_Virtual_Void_SliderKey_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider>.NativeClassPtr, 100665633);
		}

		// Token: 0x0600141D RID: 5149 RVA: 0x0006153C File Offset: 0x0005F73C
		public Slider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x0600141E RID: 5150 RVA: 0x00061548 File Offset: 0x0005F748
		// (set) Token: 0x0600141F RID: 5151 RVA: 0x00061568 File Offset: 0x0005F768
		public new unsafe static string ussClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Slider.NativeFieldInfoPtr_ussClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Slider.NativeFieldInfoPtr_ussClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x06001420 RID: 5152 RVA: 0x00061580 File Offset: 0x0005F780
		// (set) Token: 0x06001421 RID: 5153 RVA: 0x000615A0 File Offset: 0x0005F7A0
		public new unsafe static string labelUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Slider.NativeFieldInfoPtr_labelUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Slider.NativeFieldInfoPtr_labelUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x06001422 RID: 5154 RVA: 0x000615B8 File Offset: 0x0005F7B8
		// (set) Token: 0x06001423 RID: 5155 RVA: 0x000615D8 File Offset: 0x0005F7D8
		public new unsafe static string inputUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Slider.NativeFieldInfoPtr_inputUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Slider.NativeFieldInfoPtr_inputUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x06001424 RID: 5156 RVA: 0x00003789 File Offset: 0x00001989
		public override float SliderRange()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x04000E12 RID: 3602
		private static readonly IntPtr NativeFieldInfoPtr_ussClassName;

		// Token: 0x04000E13 RID: 3603
		private static readonly IntPtr NativeFieldInfoPtr_labelUssClassName;

		// Token: 0x04000E14 RID: 3604
		private static readonly IntPtr NativeFieldInfoPtr_inputUssClassName;

		// Token: 0x04000E15 RID: 3605
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000E16 RID: 3606
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_Single_SliderDirection_Single_0;

		// Token: 0x04000E17 RID: 3607
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Single_Single_SliderDirection_Single_0;

		// Token: 0x04000E18 RID: 3608
		private static readonly IntPtr NativeMethodInfoPtr_SliderLerpUnclamped_Internal_Virtual_Single_Single_Single_Single_0;

		// Token: 0x04000E19 RID: 3609
		private static readonly IntPtr NativeMethodInfoPtr_SliderNormalizeValue_Internal_Virtual_Single_Single_Single_Single_0;

		// Token: 0x04000E1A RID: 3610
		private static readonly IntPtr NativeMethodInfoPtr_ParseStringToValue_Internal_Virtual_Single_String_0;

		// Token: 0x04000E1B RID: 3611
		private static readonly IntPtr NativeMethodInfoPtr_ComputeValueFromKey_Internal_Virtual_Void_SliderKey_Single_Boolean_0;

		// Token: 0x0200017D RID: 381
		public new class UxmlFactory : UxmlFactory<Slider, Slider.UxmlTraits>
		{
			// Token: 0x06001425 RID: 5157 RVA: 0x000615F0 File Offset: 0x0005F7F0
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 643937, RefRangeEnd = 643938, XrefRangeStart = 643934, XrefRangeEnd = 643937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlFactory()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Slider.UxmlFactory>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001426 RID: 5158 RVA: 0x0006163B File Offset: 0x0005F83B
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlFactory()
			{
				Il2CppClassPointerStore<Slider.UxmlFactory>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Slider>.NativeClassPtr, "UxmlFactory");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Slider.UxmlFactory>.NativeClassPtr);
				Slider.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider.UxmlFactory>.NativeClassPtr, 100665635);
			}

			// Token: 0x06001427 RID: 5159 RVA: 0x0006166F File Offset: 0x0005F86F
			public UxmlFactory(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000E1C RID: 3612
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200017E RID: 382
		public new class UxmlTraits : BaseFieldTraits<float, UxmlFloatAttributeDescription>
		{
			// Token: 0x06001428 RID: 5160 RVA: 0x00061678 File Offset: 0x0005F878
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 643938, XrefRangeEnd = 643956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001429 RID: 5161 RVA: 0x00061714 File Offset: 0x0005F914
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 643956, XrefRangeEnd = 644010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlTraits()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Slider.UxmlTraits>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600142A RID: 5162 RVA: 0x00061760 File Offset: 0x0005F960
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlTraits()
			{
				Il2CppClassPointerStore<Slider.UxmlTraits>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Slider>.NativeClassPtr, "UxmlTraits");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Slider.UxmlTraits>.NativeClassPtr);
				Slider.UxmlTraits.NativeFieldInfoPtr_m_LowValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Slider.UxmlTraits>.NativeClassPtr, "m_LowValue");
				Slider.UxmlTraits.NativeFieldInfoPtr_m_HighValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Slider.UxmlTraits>.NativeClassPtr, "m_HighValue");
				Slider.UxmlTraits.NativeFieldInfoPtr_m_PageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Slider.UxmlTraits>.NativeClassPtr, "m_PageSize");
				Slider.UxmlTraits.NativeFieldInfoPtr_m_ShowInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Slider.UxmlTraits>.NativeClassPtr, "m_ShowInputField");
				Slider.UxmlTraits.NativeFieldInfoPtr_m_Direction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Slider.UxmlTraits>.NativeClassPtr, "m_Direction");
				Slider.UxmlTraits.NativeFieldInfoPtr_m_Inverted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Slider.UxmlTraits>.NativeClassPtr, "m_Inverted");
				Slider.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider.UxmlTraits>.NativeClassPtr, 100665636);
				Slider.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider.UxmlTraits>.NativeClassPtr, 100665637);
			}

			// Token: 0x0600142B RID: 5163 RVA: 0x0006182B File Offset: 0x0005FA2B
			public UxmlTraits(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700060D RID: 1549
			// (get) Token: 0x0600142C RID: 5164 RVA: 0x00061834 File Offset: 0x0005FA34
			// (set) Token: 0x0600142D RID: 5165 RVA: 0x00061868 File Offset: 0x0005FA68
			public unsafe UxmlFloatAttributeDescription m_LowValue
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Slider.UxmlTraits.NativeFieldInfoPtr_m_LowValue);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlFloatAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Slider.UxmlTraits.NativeFieldInfoPtr_m_LowValue), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700060E RID: 1550
			// (get) Token: 0x0600142E RID: 5166 RVA: 0x00061890 File Offset: 0x0005FA90
			// (set) Token: 0x0600142F RID: 5167 RVA: 0x000618C4 File Offset: 0x0005FAC4
			public unsafe UxmlFloatAttributeDescription m_HighValue
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Slider.UxmlTraits.NativeFieldInfoPtr_m_HighValue);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlFloatAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Slider.UxmlTraits.NativeFieldInfoPtr_m_HighValue), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700060F RID: 1551
			// (get) Token: 0x06001430 RID: 5168 RVA: 0x000618EC File Offset: 0x0005FAEC
			// (set) Token: 0x06001431 RID: 5169 RVA: 0x00061920 File Offset: 0x0005FB20
			public unsafe UxmlFloatAttributeDescription m_PageSize
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Slider.UxmlTraits.NativeFieldInfoPtr_m_PageSize);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlFloatAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Slider.UxmlTraits.NativeFieldInfoPtr_m_PageSize), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000610 RID: 1552
			// (get) Token: 0x06001432 RID: 5170 RVA: 0x00061948 File Offset: 0x0005FB48
			// (set) Token: 0x06001433 RID: 5171 RVA: 0x0006197C File Offset: 0x0005FB7C
			public unsafe UxmlBoolAttributeDescription m_ShowInputField
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Slider.UxmlTraits.NativeFieldInfoPtr_m_ShowInputField);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlBoolAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Slider.UxmlTraits.NativeFieldInfoPtr_m_ShowInputField), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000611 RID: 1553
			// (get) Token: 0x06001434 RID: 5172 RVA: 0x000619A4 File Offset: 0x0005FBA4
			// (set) Token: 0x06001435 RID: 5173 RVA: 0x000619D8 File Offset: 0x0005FBD8
			public unsafe UxmlEnumAttributeDescription<SliderDirection> m_Direction
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Slider.UxmlTraits.NativeFieldInfoPtr_m_Direction);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlEnumAttributeDescription<SliderDirection>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Slider.UxmlTraits.NativeFieldInfoPtr_m_Direction), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000612 RID: 1554
			// (get) Token: 0x06001436 RID: 5174 RVA: 0x00061A00 File Offset: 0x0005FC00
			// (set) Token: 0x06001437 RID: 5175 RVA: 0x00061A34 File Offset: 0x0005FC34
			public unsafe UxmlBoolAttributeDescription m_Inverted
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Slider.UxmlTraits.NativeFieldInfoPtr_m_Inverted);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlBoolAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Slider.UxmlTraits.NativeFieldInfoPtr_m_Inverted), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000E1D RID: 3613
			private static readonly IntPtr NativeFieldInfoPtr_m_LowValue;

			// Token: 0x04000E1E RID: 3614
			private static readonly IntPtr NativeFieldInfoPtr_m_HighValue;

			// Token: 0x04000E1F RID: 3615
			private static readonly IntPtr NativeFieldInfoPtr_m_PageSize;

			// Token: 0x04000E20 RID: 3616
			private static readonly IntPtr NativeFieldInfoPtr_m_ShowInputField;

			// Token: 0x04000E21 RID: 3617
			private static readonly IntPtr NativeFieldInfoPtr_m_Direction;

			// Token: 0x04000E22 RID: 3618
			private static readonly IntPtr NativeFieldInfoPtr_m_Inverted;

			// Token: 0x04000E23 RID: 3619
			private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0;

			// Token: 0x04000E24 RID: 3620
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
