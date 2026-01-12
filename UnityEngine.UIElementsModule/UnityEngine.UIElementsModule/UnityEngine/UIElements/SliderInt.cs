using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x0200017F RID: 383
	public class SliderInt : BaseSlider<int>
	{
		// Token: 0x06001438 RID: 5176 RVA: 0x00061A5C File Offset: 0x0005FC5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644172, XrefRangeEnd = 644192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SliderInt()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SliderInt>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliderInt.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001439 RID: 5177 RVA: 0x00061AA8 File Offset: 0x0005FCA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644192, XrefRangeEnd = 644212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SliderInt(string label, int start = 0, int end = 10, SliderDirection direction = SliderDirection.Horizontal, float pageSize = 0f)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SliderInt>.NativeClassPtr))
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliderInt.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_SliderDirection_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x0600143A RID: 5178 RVA: 0x00061B58 File Offset: 0x0005FD58
		// (set) Token: 0x0600143B RID: 5179 RVA: 0x00061BB4 File Offset: 0x0005FDB4
		public unsafe override float pageSize
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644212, XrefRangeEnd = 644215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SliderInt.NativeMethodInfoPtr_get_pageSize_Public_Virtual_get_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644215, XrefRangeEnd = 644219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SliderInt.NativeMethodInfoPtr_set_pageSize_Public_Virtual_set_Void_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600143C RID: 5180 RVA: 0x00061C14 File Offset: 0x0005FE14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644219, XrefRangeEnd = 644220, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int SliderLerpUnclamped(int a, int b, float interpolant)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SliderInt.NativeMethodInfoPtr_SliderLerpUnclamped_Internal_Virtual_Int32_Int32_Int32_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600143D RID: 5181 RVA: 0x00061CA8 File Offset: 0x0005FEA8
		[CallerCount(0)]
		public unsafe override float SliderNormalizeValue(int currentValue, int lowerValue, int higherValue)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SliderInt.NativeMethodInfoPtr_SliderNormalizeValue_Internal_Virtual_Single_Int32_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600143E RID: 5182 RVA: 0x00061D3C File Offset: 0x0005FF3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644220, XrefRangeEnd = 644221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int ParseStringToValue(string stringValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(stringValue);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SliderInt.NativeMethodInfoPtr_ParseStringToValue_Internal_Virtual_Int32_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600143F RID: 5183 RVA: 0x00061DB0 File Offset: 0x0005FFB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644221, XrefRangeEnd = 644252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ComputeValueAndDirectionFromClick(float sliderLength, float dragElementLength, float dragElementPos, float dragElementLastPos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sliderLength;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dragElementLength;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dragElementPos;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dragElementLastPos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SliderInt.NativeMethodInfoPtr_ComputeValueAndDirectionFromClick_Internal_Virtual_Void_Single_Single_Single_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001440 RID: 5184 RVA: 0x00061E48 File Offset: 0x00060048
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644252, XrefRangeEnd = 644277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ComputeValueFromKey(BaseSlider<int>.SliderKey sliderKey, bool isShift)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SliderInt.NativeMethodInfoPtr_ComputeValueFromKey_Internal_Virtual_Void_SliderKey_Int32_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001441 RID: 5185 RVA: 0x00061EBC File Offset: 0x000600BC
		// Note: this type is marked as 'beforefieldinit'.
		static SliderInt()
		{
			Il2CppClassPointerStore<SliderInt>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "SliderInt");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SliderInt>.NativeClassPtr);
			SliderInt.NativeFieldInfoPtr_ussClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliderInt>.NativeClassPtr, "ussClassName");
			SliderInt.NativeFieldInfoPtr_labelUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliderInt>.NativeClassPtr, "labelUssClassName");
			SliderInt.NativeFieldInfoPtr_inputUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliderInt>.NativeClassPtr, "inputUssClassName");
			SliderInt.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderInt>.NativeClassPtr, 100665638);
			SliderInt.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_SliderDirection_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderInt>.NativeClassPtr, 100665639);
			SliderInt.NativeMethodInfoPtr_get_pageSize_Public_Virtual_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderInt>.NativeClassPtr, 100665640);
			SliderInt.NativeMethodInfoPtr_set_pageSize_Public_Virtual_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderInt>.NativeClassPtr, 100665641);
			SliderInt.NativeMethodInfoPtr_SliderLerpUnclamped_Internal_Virtual_Int32_Int32_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderInt>.NativeClassPtr, 100665642);
			SliderInt.NativeMethodInfoPtr_SliderNormalizeValue_Internal_Virtual_Single_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderInt>.NativeClassPtr, 100665643);
			SliderInt.NativeMethodInfoPtr_ParseStringToValue_Internal_Virtual_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderInt>.NativeClassPtr, 100665644);
			SliderInt.NativeMethodInfoPtr_ComputeValueAndDirectionFromClick_Internal_Virtual_Void_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderInt>.NativeClassPtr, 100665645);
			SliderInt.NativeMethodInfoPtr_ComputeValueFromKey_Internal_Virtual_Void_SliderKey_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderInt>.NativeClassPtr, 100665646);
		}

		// Token: 0x06001442 RID: 5186 RVA: 0x00061FDC File Offset: 0x000601DC
		public SliderInt(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x06001443 RID: 5187 RVA: 0x00061FE8 File Offset: 0x000601E8
		// (set) Token: 0x06001444 RID: 5188 RVA: 0x00062008 File Offset: 0x00060208
		public new unsafe static string ussClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SliderInt.NativeFieldInfoPtr_ussClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SliderInt.NativeFieldInfoPtr_ussClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x06001445 RID: 5189 RVA: 0x00062020 File Offset: 0x00060220
		// (set) Token: 0x06001446 RID: 5190 RVA: 0x00062040 File Offset: 0x00060240
		public new unsafe static string labelUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SliderInt.NativeFieldInfoPtr_labelUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SliderInt.NativeFieldInfoPtr_labelUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x06001447 RID: 5191 RVA: 0x00062058 File Offset: 0x00060258
		// (set) Token: 0x06001448 RID: 5192 RVA: 0x00062078 File Offset: 0x00060278
		public new unsafe static string inputUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SliderInt.NativeFieldInfoPtr_inputUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SliderInt.NativeFieldInfoPtr_inputUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x06001449 RID: 5193 RVA: 0x00003789 File Offset: 0x00001989
		public override int SliderRange()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x04000E25 RID: 3621
		private static readonly IntPtr NativeFieldInfoPtr_ussClassName;

		// Token: 0x04000E26 RID: 3622
		private static readonly IntPtr NativeFieldInfoPtr_labelUssClassName;

		// Token: 0x04000E27 RID: 3623
		private static readonly IntPtr NativeFieldInfoPtr_inputUssClassName;

		// Token: 0x04000E28 RID: 3624
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000E29 RID: 3625
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_SliderDirection_Single_0;

		// Token: 0x04000E2A RID: 3626
		private static readonly IntPtr NativeMethodInfoPtr_get_pageSize_Public_Virtual_get_Single_0;

		// Token: 0x04000E2B RID: 3627
		private static readonly IntPtr NativeMethodInfoPtr_set_pageSize_Public_Virtual_set_Void_Single_0;

		// Token: 0x04000E2C RID: 3628
		private static readonly IntPtr NativeMethodInfoPtr_SliderLerpUnclamped_Internal_Virtual_Int32_Int32_Int32_Single_0;

		// Token: 0x04000E2D RID: 3629
		private static readonly IntPtr NativeMethodInfoPtr_SliderNormalizeValue_Internal_Virtual_Single_Int32_Int32_Int32_0;

		// Token: 0x04000E2E RID: 3630
		private static readonly IntPtr NativeMethodInfoPtr_ParseStringToValue_Internal_Virtual_Int32_String_0;

		// Token: 0x04000E2F RID: 3631
		private static readonly IntPtr NativeMethodInfoPtr_ComputeValueAndDirectionFromClick_Internal_Virtual_Void_Single_Single_Single_Single_0;

		// Token: 0x04000E30 RID: 3632
		private static readonly IntPtr NativeMethodInfoPtr_ComputeValueFromKey_Internal_Virtual_Void_SliderKey_Int32_Boolean_0;

		// Token: 0x02000180 RID: 384
		public new class UxmlFactory : UxmlFactory<SliderInt, SliderInt.UxmlTraits>
		{
			// Token: 0x0600144A RID: 5194 RVA: 0x00062090 File Offset: 0x00060290
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 644099, RefRangeEnd = 644100, XrefRangeStart = 644096, XrefRangeEnd = 644099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlFactory()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SliderInt.UxmlFactory>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliderInt.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600144B RID: 5195 RVA: 0x000620DB File Offset: 0x000602DB
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlFactory()
			{
				Il2CppClassPointerStore<SliderInt.UxmlFactory>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SliderInt>.NativeClassPtr, "UxmlFactory");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SliderInt.UxmlFactory>.NativeClassPtr);
				SliderInt.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderInt.UxmlFactory>.NativeClassPtr, 100665648);
			}

			// Token: 0x0600144C RID: 5196 RVA: 0x0006210F File Offset: 0x0006030F
			public UxmlFactory(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000E31 RID: 3633
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000181 RID: 385
		public new class UxmlTraits : BaseFieldTraits<int, UxmlIntAttributeDescription>
		{
			// Token: 0x0600144D RID: 5197 RVA: 0x00062118 File Offset: 0x00060318
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644100, XrefRangeEnd = 644118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SliderInt.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600144E RID: 5198 RVA: 0x000621B4 File Offset: 0x000603B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 644118, XrefRangeEnd = 644172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlTraits()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SliderInt.UxmlTraits>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliderInt.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600144F RID: 5199 RVA: 0x00062200 File Offset: 0x00060400
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlTraits()
			{
				Il2CppClassPointerStore<SliderInt.UxmlTraits>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SliderInt>.NativeClassPtr, "UxmlTraits");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SliderInt.UxmlTraits>.NativeClassPtr);
				SliderInt.UxmlTraits.NativeFieldInfoPtr_m_LowValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliderInt.UxmlTraits>.NativeClassPtr, "m_LowValue");
				SliderInt.UxmlTraits.NativeFieldInfoPtr_m_HighValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliderInt.UxmlTraits>.NativeClassPtr, "m_HighValue");
				SliderInt.UxmlTraits.NativeFieldInfoPtr_m_PageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliderInt.UxmlTraits>.NativeClassPtr, "m_PageSize");
				SliderInt.UxmlTraits.NativeFieldInfoPtr_m_ShowInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliderInt.UxmlTraits>.NativeClassPtr, "m_ShowInputField");
				SliderInt.UxmlTraits.NativeFieldInfoPtr_m_Direction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliderInt.UxmlTraits>.NativeClassPtr, "m_Direction");
				SliderInt.UxmlTraits.NativeFieldInfoPtr_m_Inverted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliderInt.UxmlTraits>.NativeClassPtr, "m_Inverted");
				SliderInt.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderInt.UxmlTraits>.NativeClassPtr, 100665649);
				SliderInt.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderInt.UxmlTraits>.NativeClassPtr, 100665650);
			}

			// Token: 0x06001450 RID: 5200 RVA: 0x0005BFF3 File Offset: 0x0005A1F3
			public UxmlTraits(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000617 RID: 1559
			// (get) Token: 0x06001451 RID: 5201 RVA: 0x000622CC File Offset: 0x000604CC
			// (set) Token: 0x06001452 RID: 5202 RVA: 0x00062300 File Offset: 0x00060500
			public unsafe UxmlIntAttributeDescription m_LowValue
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliderInt.UxmlTraits.NativeFieldInfoPtr_m_LowValue);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlIntAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliderInt.UxmlTraits.NativeFieldInfoPtr_m_LowValue), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000618 RID: 1560
			// (get) Token: 0x06001453 RID: 5203 RVA: 0x00062328 File Offset: 0x00060528
			// (set) Token: 0x06001454 RID: 5204 RVA: 0x0006235C File Offset: 0x0006055C
			public unsafe UxmlIntAttributeDescription m_HighValue
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliderInt.UxmlTraits.NativeFieldInfoPtr_m_HighValue);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlIntAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliderInt.UxmlTraits.NativeFieldInfoPtr_m_HighValue), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000619 RID: 1561
			// (get) Token: 0x06001455 RID: 5205 RVA: 0x00062384 File Offset: 0x00060584
			// (set) Token: 0x06001456 RID: 5206 RVA: 0x000623B8 File Offset: 0x000605B8
			public unsafe UxmlIntAttributeDescription m_PageSize
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliderInt.UxmlTraits.NativeFieldInfoPtr_m_PageSize);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlIntAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliderInt.UxmlTraits.NativeFieldInfoPtr_m_PageSize), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700061A RID: 1562
			// (get) Token: 0x06001457 RID: 5207 RVA: 0x000623E0 File Offset: 0x000605E0
			// (set) Token: 0x06001458 RID: 5208 RVA: 0x00062414 File Offset: 0x00060614
			public unsafe UxmlBoolAttributeDescription m_ShowInputField
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliderInt.UxmlTraits.NativeFieldInfoPtr_m_ShowInputField);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlBoolAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliderInt.UxmlTraits.NativeFieldInfoPtr_m_ShowInputField), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700061B RID: 1563
			// (get) Token: 0x06001459 RID: 5209 RVA: 0x0006243C File Offset: 0x0006063C
			// (set) Token: 0x0600145A RID: 5210 RVA: 0x00062470 File Offset: 0x00060670
			public unsafe UxmlEnumAttributeDescription<SliderDirection> m_Direction
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliderInt.UxmlTraits.NativeFieldInfoPtr_m_Direction);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlEnumAttributeDescription<SliderDirection>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliderInt.UxmlTraits.NativeFieldInfoPtr_m_Direction), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700061C RID: 1564
			// (get) Token: 0x0600145B RID: 5211 RVA: 0x00062498 File Offset: 0x00060698
			// (set) Token: 0x0600145C RID: 5212 RVA: 0x000624CC File Offset: 0x000606CC
			public unsafe UxmlBoolAttributeDescription m_Inverted
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliderInt.UxmlTraits.NativeFieldInfoPtr_m_Inverted);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlBoolAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliderInt.UxmlTraits.NativeFieldInfoPtr_m_Inverted), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000E32 RID: 3634
			private static readonly IntPtr NativeFieldInfoPtr_m_LowValue;

			// Token: 0x04000E33 RID: 3635
			private static readonly IntPtr NativeFieldInfoPtr_m_HighValue;

			// Token: 0x04000E34 RID: 3636
			private static readonly IntPtr NativeFieldInfoPtr_m_PageSize;

			// Token: 0x04000E35 RID: 3637
			private static readonly IntPtr NativeFieldInfoPtr_m_ShowInputField;

			// Token: 0x04000E36 RID: 3638
			private static readonly IntPtr NativeFieldInfoPtr_m_Direction;

			// Token: 0x04000E37 RID: 3639
			private static readonly IntPtr NativeFieldInfoPtr_m_Inverted;

			// Token: 0x04000E38 RID: 3640
			private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0;

			// Token: 0x04000E39 RID: 3641
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
