using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000170 RID: 368
	public class Scroller : VisualElement
	{
		// Token: 0x06001302 RID: 4866 RVA: 0x0005C578 File Offset: 0x0005A778
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 642542, RefRangeEnd = 642543, XrefRangeStart = 642537, XrefRangeEnd = 642542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_valueChanged(Action<float> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scroller.NativeMethodInfoPtr_add_valueChanged_Public_add_Void_Action_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001303 RID: 4867 RVA: 0x0005C5D4 File Offset: 0x0005A7D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642543, XrefRangeEnd = 642548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_valueChanged(Action<float> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scroller.NativeMethodInfoPtr_remove_valueChanged_Public_rem_Void_Action_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x06001304 RID: 4868 RVA: 0x0005C630 File Offset: 0x0005A830
		// (set) Token: 0x06001305 RID: 4869 RVA: 0x0005C688 File Offset: 0x0005A888
		public unsafe Slider slider
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scroller.NativeMethodInfoPtr_get_slider_Public_get_Slider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Slider>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scroller.NativeMethodInfoPtr_set_slider_Private_set_Void_Slider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x06001306 RID: 4870 RVA: 0x0005C6E4 File Offset: 0x0005A8E4
		// (set) Token: 0x06001307 RID: 4871 RVA: 0x0005C73C File Offset: 0x0005A93C
		public unsafe RepeatButton lowButton
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scroller.NativeMethodInfoPtr_get_lowButton_Public_get_RepeatButton_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RepeatButton>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scroller.NativeMethodInfoPtr_set_lowButton_Private_set_Void_RepeatButton_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x06001308 RID: 4872 RVA: 0x0005C798 File Offset: 0x0005A998
		// (set) Token: 0x06001309 RID: 4873 RVA: 0x0005C7F0 File Offset: 0x0005A9F0
		public unsafe RepeatButton highButton
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scroller.NativeMethodInfoPtr_get_highButton_Public_get_RepeatButton_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RepeatButton>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 631618, RefRangeEnd = 631619, XrefRangeStart = 631618, XrefRangeEnd = 631619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scroller.NativeMethodInfoPtr_set_highButton_Private_set_Void_RepeatButton_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x0600130A RID: 4874 RVA: 0x0005C84C File Offset: 0x0005AA4C
		// (set) Token: 0x0600130B RID: 4875 RVA: 0x0005C89C File Offset: 0x0005AA9C
		public unsafe float value
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 642549, RefRangeEnd = 642551, XrefRangeStart = 642548, XrefRangeEnd = 642549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scroller.NativeMethodInfoPtr_get_value_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 642552, RefRangeEnd = 642554, XrefRangeStart = 642551, XrefRangeEnd = 642552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scroller.NativeMethodInfoPtr_set_value_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x0600130C RID: 4876 RVA: 0x0005C8F0 File Offset: 0x0005AAF0
		// (set) Token: 0x0600130D RID: 4877 RVA: 0x0005C940 File Offset: 0x0005AB40
		public unsafe float lowValue
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642554, XrefRangeEnd = 642558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scroller.NativeMethodInfoPtr_get_lowValue_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642558, XrefRangeEnd = 642562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scroller.NativeMethodInfoPtr_set_lowValue_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x0600130E RID: 4878 RVA: 0x0005C994 File Offset: 0x0005AB94
		// (set) Token: 0x0600130F RID: 4879 RVA: 0x0005C9E4 File Offset: 0x0005ABE4
		public unsafe float highValue
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 642566, RefRangeEnd = 642568, XrefRangeStart = 642562, XrefRangeEnd = 642566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scroller.NativeMethodInfoPtr_get_highValue_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642568, XrefRangeEnd = 642572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scroller.NativeMethodInfoPtr_set_highValue_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x0600132F RID: 4911 RVA: 0x0005D2D8 File Offset: 0x0005B4D8
		// (set) Token: 0x06001310 RID: 4880 RVA: 0x0005CA38 File Offset: 0x0005AC38
		public unsafe SliderDirection direction
		{
			get
			{
				return (base.resolvedStyle.flexDirection == FlexDirection.Row) ? SliderDirection.Horizontal : SliderDirection.Vertical;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 642589, RefRangeEnd = 642591, XrefRangeStart = 642572, XrefRangeEnd = 642589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scroller.NativeMethodInfoPtr_set_direction_Public_set_Void_SliderDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001311 RID: 4881 RVA: 0x0005CA8C File Offset: 0x0005AC8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642591, XrefRangeEnd = 642592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Scroller()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Scroller>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scroller.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001312 RID: 4882 RVA: 0x0005CAD8 File Offset: 0x0005ACD8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 642662, RefRangeEnd = 642665, XrefRangeStart = 642592, XrefRangeEnd = 642662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Scroller(float lowValue, float highValue, Action<float> valueChanged, SliderDirection direction = SliderDirection.Vertical)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Scroller>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lowValue;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref highValue;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(valueChanged);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref direction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scroller.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Action_1_Single_SliderDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001313 RID: 4883 RVA: 0x0005CB74 File Offset: 0x0005AD74
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 642670, RefRangeEnd = 642672, XrefRangeStart = 642665, XrefRangeEnd = 642670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Adjust(float factor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref factor;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scroller.NativeMethodInfoPtr_Adjust_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001314 RID: 4884 RVA: 0x0005CBC8 File Offset: 0x0005ADC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642672, XrefRangeEnd = 642675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnSliderValueChange(ChangeEvent<float> evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scroller.NativeMethodInfoPtr_OnSliderValueChange_Private_Void_ChangeEvent_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001315 RID: 4885 RVA: 0x0005CC24 File Offset: 0x0005AE24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642675, XrefRangeEnd = 642725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ScrollPageUp()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scroller.NativeMethodInfoPtr_ScrollPageUp_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001316 RID: 4886 RVA: 0x0005CC68 File Offset: 0x0005AE68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642725, XrefRangeEnd = 642733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ScrollPageDown()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scroller.NativeMethodInfoPtr_ScrollPageDown_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001317 RID: 4887 RVA: 0x0005CCAC File Offset: 0x0005AEAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642733, XrefRangeEnd = 642741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ScrollPageUp(float factor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref factor;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scroller.NativeMethodInfoPtr_ScrollPageUp_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001318 RID: 4888 RVA: 0x0005CD00 File Offset: 0x0005AF00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642741, XrefRangeEnd = 642749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ScrollPageDown(float factor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref factor;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scroller.NativeMethodInfoPtr_ScrollPageDown_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001319 RID: 4889 RVA: 0x0005CD54 File Offset: 0x0005AF54
		// Note: this type is marked as 'beforefieldinit'.
		static Scroller()
		{
			Il2CppClassPointerStore<Scroller>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "Scroller");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Scroller>.NativeClassPtr);
			Scroller.NativeFieldInfoPtr_valueChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Scroller>.NativeClassPtr, "valueChanged");
			Scroller.NativeFieldInfoPtr_field_Private_Slider_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Scroller>.NativeClassPtr, "<slider>k__BackingField");
			Scroller.NativeFieldInfoPtr_field_Private_RepeatButton_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Scroller>.NativeClassPtr, "<lowButton>k__BackingField");
			Scroller.NativeFieldInfoPtr_field_Private_RepeatButton_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Scroller>.NativeClassPtr, "<highButton>k__BackingField");
			Scroller.NativeFieldInfoPtr_ussClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Scroller>.NativeClassPtr, "ussClassName");
			Scroller.NativeFieldInfoPtr_horizontalVariantUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Scroller>.NativeClassPtr, "horizontalVariantUssClassName");
			Scroller.NativeFieldInfoPtr_verticalVariantUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Scroller>.NativeClassPtr, "verticalVariantUssClassName");
			Scroller.NativeFieldInfoPtr_sliderUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Scroller>.NativeClassPtr, "sliderUssClassName");
			Scroller.NativeFieldInfoPtr_lowButtonUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Scroller>.NativeClassPtr, "lowButtonUssClassName");
			Scroller.NativeFieldInfoPtr_highButtonUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Scroller>.NativeClassPtr, "highButtonUssClassName");
			Scroller.NativeMethodInfoPtr_add_valueChanged_Public_add_Void_Action_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scroller>.NativeClassPtr, 100665518);
			Scroller.NativeMethodInfoPtr_remove_valueChanged_Public_rem_Void_Action_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scroller>.NativeClassPtr, 100665519);
			Scroller.NativeMethodInfoPtr_get_slider_Public_get_Slider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scroller>.NativeClassPtr, 100665520);
			Scroller.NativeMethodInfoPtr_set_slider_Private_set_Void_Slider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scroller>.NativeClassPtr, 100665521);
			Scroller.NativeMethodInfoPtr_get_lowButton_Public_get_RepeatButton_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scroller>.NativeClassPtr, 100665522);
			Scroller.NativeMethodInfoPtr_set_lowButton_Private_set_Void_RepeatButton_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scroller>.NativeClassPtr, 100665523);
			Scroller.NativeMethodInfoPtr_get_highButton_Public_get_RepeatButton_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scroller>.NativeClassPtr, 100665524);
			Scroller.NativeMethodInfoPtr_set_highButton_Private_set_Void_RepeatButton_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scroller>.NativeClassPtr, 100665525);
			Scroller.NativeMethodInfoPtr_get_value_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scroller>.NativeClassPtr, 100665526);
			Scroller.NativeMethodInfoPtr_set_value_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scroller>.NativeClassPtr, 100665527);
			Scroller.NativeMethodInfoPtr_get_lowValue_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scroller>.NativeClassPtr, 100665528);
			Scroller.NativeMethodInfoPtr_set_lowValue_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scroller>.NativeClassPtr, 100665529);
			Scroller.NativeMethodInfoPtr_get_highValue_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scroller>.NativeClassPtr, 100665530);
			Scroller.NativeMethodInfoPtr_set_highValue_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scroller>.NativeClassPtr, 100665531);
			Scroller.NativeMethodInfoPtr_set_direction_Public_set_Void_SliderDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scroller>.NativeClassPtr, 100665532);
			Scroller.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scroller>.NativeClassPtr, 100665533);
			Scroller.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Action_1_Single_SliderDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scroller>.NativeClassPtr, 100665534);
			Scroller.NativeMethodInfoPtr_Adjust_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scroller>.NativeClassPtr, 100665535);
			Scroller.NativeMethodInfoPtr_OnSliderValueChange_Private_Void_ChangeEvent_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scroller>.NativeClassPtr, 100665536);
			Scroller.NativeMethodInfoPtr_ScrollPageUp_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scroller>.NativeClassPtr, 100665537);
			Scroller.NativeMethodInfoPtr_ScrollPageDown_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scroller>.NativeClassPtr, 100665538);
			Scroller.NativeMethodInfoPtr_ScrollPageUp_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scroller>.NativeClassPtr, 100665539);
			Scroller.NativeMethodInfoPtr_ScrollPageDown_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scroller>.NativeClassPtr, 100665540);
		}

		// Token: 0x0600131A RID: 4890 RVA: 0x00003CDC File Offset: 0x00001EDC
		public Scroller(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x0600131B RID: 4891 RVA: 0x0005D018 File Offset: 0x0005B218
		// (set) Token: 0x0600131C RID: 4892 RVA: 0x0005D04C File Offset: 0x0005B24C
		public unsafe Action<float> valueChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Scroller.NativeFieldInfoPtr_valueChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Scroller.NativeFieldInfoPtr_valueChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x0600131D RID: 4893 RVA: 0x0005D074 File Offset: 0x0005B274
		// (set) Token: 0x0600131E RID: 4894 RVA: 0x0005D0A8 File Offset: 0x0005B2A8
		public unsafe Slider field_Private_Slider_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Scroller.NativeFieldInfoPtr_field_Private_Slider_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Slider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Scroller.NativeFieldInfoPtr_field_Private_Slider_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x0600131F RID: 4895 RVA: 0x0005D0D0 File Offset: 0x0005B2D0
		// (set) Token: 0x06001320 RID: 4896 RVA: 0x0005D104 File Offset: 0x0005B304
		public unsafe RepeatButton field_Private_RepeatButton_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Scroller.NativeFieldInfoPtr_field_Private_RepeatButton_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RepeatButton>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Scroller.NativeFieldInfoPtr_field_Private_RepeatButton_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x06001321 RID: 4897 RVA: 0x0005D12C File Offset: 0x0005B32C
		// (set) Token: 0x06001322 RID: 4898 RVA: 0x0005D160 File Offset: 0x0005B360
		public unsafe RepeatButton field_Private_RepeatButton_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Scroller.NativeFieldInfoPtr_field_Private_RepeatButton_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RepeatButton>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Scroller.NativeFieldInfoPtr_field_Private_RepeatButton_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x06001323 RID: 4899 RVA: 0x0005D188 File Offset: 0x0005B388
		// (set) Token: 0x06001324 RID: 4900 RVA: 0x0005D1A8 File Offset: 0x0005B3A8
		public unsafe static string ussClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Scroller.NativeFieldInfoPtr_ussClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Scroller.NativeFieldInfoPtr_ussClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x06001325 RID: 4901 RVA: 0x0005D1C0 File Offset: 0x0005B3C0
		// (set) Token: 0x06001326 RID: 4902 RVA: 0x0005D1E0 File Offset: 0x0005B3E0
		public unsafe static string horizontalVariantUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Scroller.NativeFieldInfoPtr_horizontalVariantUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Scroller.NativeFieldInfoPtr_horizontalVariantUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x06001327 RID: 4903 RVA: 0x0005D1F8 File Offset: 0x0005B3F8
		// (set) Token: 0x06001328 RID: 4904 RVA: 0x0005D218 File Offset: 0x0005B418
		public unsafe static string verticalVariantUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Scroller.NativeFieldInfoPtr_verticalVariantUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Scroller.NativeFieldInfoPtr_verticalVariantUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x06001329 RID: 4905 RVA: 0x0005D230 File Offset: 0x0005B430
		// (set) Token: 0x0600132A RID: 4906 RVA: 0x0005D250 File Offset: 0x0005B450
		public unsafe static string sliderUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Scroller.NativeFieldInfoPtr_sliderUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Scroller.NativeFieldInfoPtr_sliderUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x0600132B RID: 4907 RVA: 0x0005D268 File Offset: 0x0005B468
		// (set) Token: 0x0600132C RID: 4908 RVA: 0x0005D288 File Offset: 0x0005B488
		public unsafe static string lowButtonUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Scroller.NativeFieldInfoPtr_lowButtonUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Scroller.NativeFieldInfoPtr_lowButtonUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x0600132D RID: 4909 RVA: 0x0005D2A0 File Offset: 0x0005B4A0
		// (set) Token: 0x0600132E RID: 4910 RVA: 0x0005D2C0 File Offset: 0x0005B4C0
		public unsafe static string highButtonUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Scroller.NativeFieldInfoPtr_highButtonUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Scroller.NativeFieldInfoPtr_highButtonUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000D48 RID: 3400
		private static readonly IntPtr NativeFieldInfoPtr_valueChanged;

		// Token: 0x04000D49 RID: 3401
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Slider_0;

		// Token: 0x04000D4A RID: 3402
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_RepeatButton_0;

		// Token: 0x04000D4B RID: 3403
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_RepeatButton_1;

		// Token: 0x04000D4C RID: 3404
		private static readonly IntPtr NativeFieldInfoPtr_ussClassName;

		// Token: 0x04000D4D RID: 3405
		private static readonly IntPtr NativeFieldInfoPtr_horizontalVariantUssClassName;

		// Token: 0x04000D4E RID: 3406
		private static readonly IntPtr NativeFieldInfoPtr_verticalVariantUssClassName;

		// Token: 0x04000D4F RID: 3407
		private static readonly IntPtr NativeFieldInfoPtr_sliderUssClassName;

		// Token: 0x04000D50 RID: 3408
		private static readonly IntPtr NativeFieldInfoPtr_lowButtonUssClassName;

		// Token: 0x04000D51 RID: 3409
		private static readonly IntPtr NativeFieldInfoPtr_highButtonUssClassName;

		// Token: 0x04000D52 RID: 3410
		private static readonly IntPtr NativeMethodInfoPtr_add_valueChanged_Public_add_Void_Action_1_Single_0;

		// Token: 0x04000D53 RID: 3411
		private static readonly IntPtr NativeMethodInfoPtr_remove_valueChanged_Public_rem_Void_Action_1_Single_0;

		// Token: 0x04000D54 RID: 3412
		private static readonly IntPtr NativeMethodInfoPtr_get_slider_Public_get_Slider_0;

		// Token: 0x04000D55 RID: 3413
		private static readonly IntPtr NativeMethodInfoPtr_set_slider_Private_set_Void_Slider_0;

		// Token: 0x04000D56 RID: 3414
		private static readonly IntPtr NativeMethodInfoPtr_get_lowButton_Public_get_RepeatButton_0;

		// Token: 0x04000D57 RID: 3415
		private static readonly IntPtr NativeMethodInfoPtr_set_lowButton_Private_set_Void_RepeatButton_0;

		// Token: 0x04000D58 RID: 3416
		private static readonly IntPtr NativeMethodInfoPtr_get_highButton_Public_get_RepeatButton_0;

		// Token: 0x04000D59 RID: 3417
		private static readonly IntPtr NativeMethodInfoPtr_set_highButton_Private_set_Void_RepeatButton_0;

		// Token: 0x04000D5A RID: 3418
		private static readonly IntPtr NativeMethodInfoPtr_get_value_Public_get_Single_0;

		// Token: 0x04000D5B RID: 3419
		private static readonly IntPtr NativeMethodInfoPtr_set_value_Public_set_Void_Single_0;

		// Token: 0x04000D5C RID: 3420
		private static readonly IntPtr NativeMethodInfoPtr_get_lowValue_Public_get_Single_0;

		// Token: 0x04000D5D RID: 3421
		private static readonly IntPtr NativeMethodInfoPtr_set_lowValue_Public_set_Void_Single_0;

		// Token: 0x04000D5E RID: 3422
		private static readonly IntPtr NativeMethodInfoPtr_get_highValue_Public_get_Single_0;

		// Token: 0x04000D5F RID: 3423
		private static readonly IntPtr NativeMethodInfoPtr_set_highValue_Public_set_Void_Single_0;

		// Token: 0x04000D60 RID: 3424
		private static readonly IntPtr NativeMethodInfoPtr_set_direction_Public_set_Void_SliderDirection_0;

		// Token: 0x04000D61 RID: 3425
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000D62 RID: 3426
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Action_1_Single_SliderDirection_0;

		// Token: 0x04000D63 RID: 3427
		private static readonly IntPtr NativeMethodInfoPtr_Adjust_Public_Void_Single_0;

		// Token: 0x04000D64 RID: 3428
		private static readonly IntPtr NativeMethodInfoPtr_OnSliderValueChange_Private_Void_ChangeEvent_1_Single_0;

		// Token: 0x04000D65 RID: 3429
		private static readonly IntPtr NativeMethodInfoPtr_ScrollPageUp_Public_Void_0;

		// Token: 0x04000D66 RID: 3430
		private static readonly IntPtr NativeMethodInfoPtr_ScrollPageDown_Public_Void_0;

		// Token: 0x04000D67 RID: 3431
		private static readonly IntPtr NativeMethodInfoPtr_ScrollPageUp_Public_Void_Single_0;

		// Token: 0x04000D68 RID: 3432
		private static readonly IntPtr NativeMethodInfoPtr_ScrollPageDown_Public_Void_Single_0;

		// Token: 0x02000171 RID: 369
		public new class UxmlFactory : UxmlFactory<Scroller, Scroller.UxmlTraits>
		{
			// Token: 0x06001330 RID: 4912 RVA: 0x0005D2FC File Offset: 0x0005B4FC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 642467, RefRangeEnd = 642468, XrefRangeStart = 642464, XrefRangeEnd = 642467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlFactory()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Scroller.UxmlFactory>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scroller.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001331 RID: 4913 RVA: 0x0005D347 File Offset: 0x0005B547
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlFactory()
			{
				Il2CppClassPointerStore<Scroller.UxmlFactory>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Scroller>.NativeClassPtr, "UxmlFactory");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Scroller.UxmlFactory>.NativeClassPtr);
				Scroller.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scroller.UxmlFactory>.NativeClassPtr, 100665542);
			}

			// Token: 0x06001332 RID: 4914 RVA: 0x0005D37B File Offset: 0x0005B57B
			public UxmlFactory(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000D69 RID: 3433
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000172 RID: 370
		public new class UxmlTraits : VisualElement.UxmlTraits
		{
			// Token: 0x06001333 RID: 4915 RVA: 0x0005D384 File Offset: 0x0005B584
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642468, XrefRangeEnd = 642480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Scroller.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001334 RID: 4916 RVA: 0x0005D420 File Offset: 0x0005B620
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642480, XrefRangeEnd = 642537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlTraits()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Scroller.UxmlTraits>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Scroller.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001335 RID: 4917 RVA: 0x0005D46C File Offset: 0x0005B66C
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlTraits()
			{
				Il2CppClassPointerStore<Scroller.UxmlTraits>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Scroller>.NativeClassPtr, "UxmlTraits");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Scroller.UxmlTraits>.NativeClassPtr);
				Scroller.UxmlTraits.NativeFieldInfoPtr_m_LowValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Scroller.UxmlTraits>.NativeClassPtr, "m_LowValue");
				Scroller.UxmlTraits.NativeFieldInfoPtr_m_HighValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Scroller.UxmlTraits>.NativeClassPtr, "m_HighValue");
				Scroller.UxmlTraits.NativeFieldInfoPtr_m_Direction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Scroller.UxmlTraits>.NativeClassPtr, "m_Direction");
				Scroller.UxmlTraits.NativeFieldInfoPtr_m_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Scroller.UxmlTraits>.NativeClassPtr, "m_Value");
				Scroller.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scroller.UxmlTraits>.NativeClassPtr, 100665543);
				Scroller.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Scroller.UxmlTraits>.NativeClassPtr, 100665544);
			}

			// Token: 0x06001336 RID: 4918 RVA: 0x00003F6B File Offset: 0x0000216B
			public UxmlTraits(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170005B0 RID: 1456
			// (get) Token: 0x06001337 RID: 4919 RVA: 0x0005D510 File Offset: 0x0005B710
			// (set) Token: 0x06001338 RID: 4920 RVA: 0x0005D544 File Offset: 0x0005B744
			public unsafe UxmlFloatAttributeDescription m_LowValue
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Scroller.UxmlTraits.NativeFieldInfoPtr_m_LowValue);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlFloatAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Scroller.UxmlTraits.NativeFieldInfoPtr_m_LowValue), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170005B1 RID: 1457
			// (get) Token: 0x06001339 RID: 4921 RVA: 0x0005D56C File Offset: 0x0005B76C
			// (set) Token: 0x0600133A RID: 4922 RVA: 0x0005D5A0 File Offset: 0x0005B7A0
			public unsafe UxmlFloatAttributeDescription m_HighValue
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Scroller.UxmlTraits.NativeFieldInfoPtr_m_HighValue);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlFloatAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Scroller.UxmlTraits.NativeFieldInfoPtr_m_HighValue), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170005B2 RID: 1458
			// (get) Token: 0x0600133B RID: 4923 RVA: 0x0005D5C8 File Offset: 0x0005B7C8
			// (set) Token: 0x0600133C RID: 4924 RVA: 0x0005D5FC File Offset: 0x0005B7FC
			public unsafe UxmlEnumAttributeDescription<SliderDirection> m_Direction
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Scroller.UxmlTraits.NativeFieldInfoPtr_m_Direction);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlEnumAttributeDescription<SliderDirection>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Scroller.UxmlTraits.NativeFieldInfoPtr_m_Direction), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170005B3 RID: 1459
			// (get) Token: 0x0600133D RID: 4925 RVA: 0x0005D624 File Offset: 0x0005B824
			// (set) Token: 0x0600133E RID: 4926 RVA: 0x0005D658 File Offset: 0x0005B858
			public unsafe UxmlFloatAttributeDescription m_Value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Scroller.UxmlTraits.NativeFieldInfoPtr_m_Value);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlFloatAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Scroller.UxmlTraits.NativeFieldInfoPtr_m_Value), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000D6A RID: 3434
			private static readonly IntPtr NativeFieldInfoPtr_m_LowValue;

			// Token: 0x04000D6B RID: 3435
			private static readonly IntPtr NativeFieldInfoPtr_m_HighValue;

			// Token: 0x04000D6C RID: 3436
			private static readonly IntPtr NativeFieldInfoPtr_m_Direction;

			// Token: 0x04000D6D RID: 3437
			private static readonly IntPtr NativeFieldInfoPtr_m_Value;

			// Token: 0x04000D6E RID: 3438
			private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0;

			// Token: 0x04000D6F RID: 3439
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x02000173 RID: 371
			public sealed class <get_uxmlChildElementsDescription>d__5
			{
			}
		}
	}
}
