using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x0200015B RID: 347
	public class MinMaxSlider : BaseField<Vector2>
	{
		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x06001211 RID: 4625 RVA: 0x00058738 File Offset: 0x00056938
		// (set) Token: 0x06001212 RID: 4626 RVA: 0x00058790 File Offset: 0x00056990
		public unsafe VisualElement dragElement
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinMaxSlider.NativeMethodInfoPtr_get_dragElement_Internal_get_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinMaxSlider.NativeMethodInfoPtr_set_dragElement_Private_set_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x06001213 RID: 4627 RVA: 0x000587EC File Offset: 0x000569EC
		// (set) Token: 0x06001214 RID: 4628 RVA: 0x00058844 File Offset: 0x00056A44
		public unsafe VisualElement dragMinThumb
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinMaxSlider.NativeMethodInfoPtr_get_dragMinThumb_Internal_get_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinMaxSlider.NativeMethodInfoPtr_set_dragMinThumb_Private_set_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x06001215 RID: 4629 RVA: 0x000588A0 File Offset: 0x00056AA0
		// (set) Token: 0x06001216 RID: 4630 RVA: 0x000588F8 File Offset: 0x00056AF8
		public unsafe VisualElement dragMaxThumb
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinMaxSlider.NativeMethodInfoPtr_get_dragMaxThumb_Internal_get_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinMaxSlider.NativeMethodInfoPtr_set_dragMaxThumb_Private_set_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x06001217 RID: 4631 RVA: 0x00058954 File Offset: 0x00056B54
		// (set) Token: 0x06001218 RID: 4632 RVA: 0x000589AC File Offset: 0x00056BAC
		public unsafe ClampedDragger<float> clampedDragger
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinMaxSlider.NativeMethodInfoPtr_get_clampedDragger_Internal_get_ClampedDragger_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ClampedDragger<float>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinMaxSlider.NativeMethodInfoPtr_set_clampedDragger_Private_set_Void_ClampedDragger_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x06001219 RID: 4633 RVA: 0x00058A08 File Offset: 0x00056C08
		// (set) Token: 0x0600121A RID: 4634 RVA: 0x00058A58 File Offset: 0x00056C58
		public unsafe float minValue
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinMaxSlider.NativeMethodInfoPtr_get_minValue_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 641504, RefRangeEnd = 641505, XrefRangeStart = 641497, XrefRangeEnd = 641504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinMaxSlider.NativeMethodInfoPtr_set_minValue_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x0600121B RID: 4635 RVA: 0x00058AAC File Offset: 0x00056CAC
		// (set) Token: 0x0600121C RID: 4636 RVA: 0x00058AFC File Offset: 0x00056CFC
		public unsafe float maxValue
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinMaxSlider.NativeMethodInfoPtr_get_maxValue_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 641512, RefRangeEnd = 641513, XrefRangeStart = 641505, XrefRangeEnd = 641512, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinMaxSlider.NativeMethodInfoPtr_set_maxValue_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x0600121D RID: 4637 RVA: 0x00058B50 File Offset: 0x00056D50
		// (set) Token: 0x0600121E RID: 4638 RVA: 0x00058BAC File Offset: 0x00056DAC
		public unsafe override Vector2 value
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 641513, XrefRangeEnd = 641516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MinMaxSlider.NativeMethodInfoPtr_get_value_Public_Virtual_get_Vector2_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 641516, XrefRangeEnd = 641520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MinMaxSlider.NativeMethodInfoPtr_set_value_Public_Virtual_set_Void_Vector2_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600121F RID: 4639 RVA: 0x00058C0C File Offset: 0x00056E0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 641520, XrefRangeEnd = 641525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetValueWithoutNotify(Vector2 newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref newValue;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MinMaxSlider.NativeMethodInfoPtr_SetValueWithoutNotify_Public_Virtual_Void_Vector2_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x06001220 RID: 4640 RVA: 0x00058C6C File Offset: 0x00056E6C
		// (set) Token: 0x06001221 RID: 4641 RVA: 0x00058CBC File Offset: 0x00056EBC
		public unsafe float lowLimit
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinMaxSlider.NativeMethodInfoPtr_get_lowLimit_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 641533, RefRangeEnd = 641534, XrefRangeStart = 641525, XrefRangeEnd = 641533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinMaxSlider.NativeMethodInfoPtr_set_lowLimit_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x06001222 RID: 4642 RVA: 0x00058D10 File Offset: 0x00056F10
		// (set) Token: 0x06001223 RID: 4643 RVA: 0x00058D60 File Offset: 0x00056F60
		public unsafe float highLimit
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinMaxSlider.NativeMethodInfoPtr_get_highLimit_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 641542, RefRangeEnd = 641543, XrefRangeStart = 641534, XrefRangeEnd = 641542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinMaxSlider.NativeMethodInfoPtr_set_highLimit_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001224 RID: 4644 RVA: 0x00058DB4 File Offset: 0x00056FB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 641543, XrefRangeEnd = 641544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MinMaxSlider()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinMaxSlider.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001225 RID: 4645 RVA: 0x00058E00 File Offset: 0x00057000
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 641689, RefRangeEnd = 641690, XrefRangeStart = 641544, XrefRangeEnd = 641689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MinMaxSlider(string label, float minValue = 0f, float maxValue = 10f, float minLimit = -3.4028235E+38f, float maxLimit = 3.4028235E+38f)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(label);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minValue;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxValue;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minLimit;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxLimit;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinMaxSlider.NativeMethodInfoPtr__ctor_Public_Void_String_Single_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001226 RID: 4646 RVA: 0x00058EB0 File Offset: 0x000570B0
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 641691, RefRangeEnd = 641698, XrefRangeStart = 641690, XrefRangeEnd = 641691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 ClampValues(Vector2 valueToClamp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref valueToClamp;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinMaxSlider.NativeMethodInfoPtr_ClampValues_Private_Vector2_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001227 RID: 4647 RVA: 0x00058F14 File Offset: 0x00057114
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 641698, XrefRangeEnd = 641701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateDragElementPosition(GeometryChangedEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinMaxSlider.NativeMethodInfoPtr_UpdateDragElementPosition_Private_Void_GeometryChangedEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001228 RID: 4648 RVA: 0x00058F70 File Offset: 0x00057170
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 641837, RefRangeEnd = 641845, XrefRangeStart = 641701, XrefRangeEnd = 641837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateDragElementPosition()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinMaxSlider.NativeMethodInfoPtr_UpdateDragElementPosition_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001229 RID: 4649 RVA: 0x00058FB4 File Offset: 0x000571B4
		[CallerCount(0)]
		public unsafe float SliderLerpUnclamped(float a, float b, float interpolant)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinMaxSlider.NativeMethodInfoPtr_SliderLerpUnclamped_Internal_Single_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600122A RID: 4650 RVA: 0x0005903C File Offset: 0x0005723C
		[CallerCount(0)]
		public unsafe float SliderNormalizeValue(float currentValue, float lowerValue, float higherValue)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinMaxSlider.NativeMethodInfoPtr_SliderNormalizeValue_Internal_Single_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600122B RID: 4651 RVA: 0x000590C4 File Offset: 0x000572C4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 641857, RefRangeEnd = 641860, XrefRangeStart = 641845, XrefRangeEnd = 641857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float ComputeValueFromPosition(float positionToConvert)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref positionToConvert;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinMaxSlider.NativeMethodInfoPtr_ComputeValueFromPosition_Private_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600122C RID: 4652 RVA: 0x00059128 File Offset: 0x00057328
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 641860, XrefRangeEnd = 641872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ExecuteDefaultAction(EventBase evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MinMaxSlider.NativeMethodInfoPtr_ExecuteDefaultAction_Protected_Virtual_Void_EventBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600122D RID: 4653 RVA: 0x0005918C File Offset: 0x0005738C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 641872, XrefRangeEnd = 641877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetSliderValueFromDrag()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinMaxSlider.NativeMethodInfoPtr_SetSliderValueFromDrag_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600122E RID: 4654 RVA: 0x000591D0 File Offset: 0x000573D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 641877, XrefRangeEnd = 641888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetSliderValueFromClick()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinMaxSlider.NativeMethodInfoPtr_SetSliderValueFromClick_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600122F RID: 4655 RVA: 0x00059214 File Offset: 0x00057414
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 641888, XrefRangeEnd = 641891, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ComputeValueDragStateNoThumb(float lowLimitPosition, float highLimitPosition, float dragElementPos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lowLimitPosition;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref highLimitPosition;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dragElementPos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinMaxSlider.NativeMethodInfoPtr_ComputeValueDragStateNoThumb_Private_Void_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001230 RID: 4656 RVA: 0x00059290 File Offset: 0x00057490
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 641898, RefRangeEnd = 641899, XrefRangeStart = 641891, XrefRangeEnd = 641898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ComputeValueFromDraggingThumb(float dragElementStartPos, float dragElementEndPos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dragElementStartPos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dragElementEndPos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinMaxSlider.NativeMethodInfoPtr_ComputeValueFromDraggingThumb_Private_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001231 RID: 4657 RVA: 0x000592F8 File Offset: 0x000574F8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpdateMixedValueContent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MinMaxSlider.NativeMethodInfoPtr_UpdateMixedValueContent_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001232 RID: 4658 RVA: 0x00059348 File Offset: 0x00057548
		// Note: this type is marked as 'beforefieldinit'.
		static MinMaxSlider()
		{
			Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "MinMaxSlider");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr);
			MinMaxSlider.NativeFieldInfoPtr_field_Private_VisualElement_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, "<dragElement>k__BackingField");
			MinMaxSlider.NativeFieldInfoPtr_field_Private_VisualElement_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, "<dragMinThumb>k__BackingField");
			MinMaxSlider.NativeFieldInfoPtr_field_Private_VisualElement_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, "<dragMaxThumb>k__BackingField");
			MinMaxSlider.NativeFieldInfoPtr_field_Private_ClampedDragger_1_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, "<clampedDragger>k__BackingField");
			MinMaxSlider.NativeFieldInfoPtr_m_DragElementStartPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, "m_DragElementStartPos");
			MinMaxSlider.NativeFieldInfoPtr_m_ValueStartPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, "m_ValueStartPos");
			MinMaxSlider.NativeFieldInfoPtr_m_DragMinThumbRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, "m_DragMinThumbRect");
			MinMaxSlider.NativeFieldInfoPtr_m_DragMaxThumbRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, "m_DragMaxThumbRect");
			MinMaxSlider.NativeFieldInfoPtr_m_DragState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, "m_DragState");
			MinMaxSlider.NativeFieldInfoPtr_m_MinLimit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, "m_MinLimit");
			MinMaxSlider.NativeFieldInfoPtr_m_MaxLimit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, "m_MaxLimit");
			MinMaxSlider.NativeFieldInfoPtr_ussClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, "ussClassName");
			MinMaxSlider.NativeFieldInfoPtr_labelUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, "labelUssClassName");
			MinMaxSlider.NativeFieldInfoPtr_inputUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, "inputUssClassName");
			MinMaxSlider.NativeFieldInfoPtr_trackerUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, "trackerUssClassName");
			MinMaxSlider.NativeFieldInfoPtr_draggerUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, "draggerUssClassName");
			MinMaxSlider.NativeFieldInfoPtr_minThumbUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, "minThumbUssClassName");
			MinMaxSlider.NativeFieldInfoPtr_maxThumbUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, "maxThumbUssClassName");
			MinMaxSlider.NativeMethodInfoPtr_get_dragElement_Internal_get_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, 100665428);
			MinMaxSlider.NativeMethodInfoPtr_set_dragElement_Private_set_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, 100665429);
			MinMaxSlider.NativeMethodInfoPtr_get_dragMinThumb_Internal_get_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, 100665430);
			MinMaxSlider.NativeMethodInfoPtr_set_dragMinThumb_Private_set_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, 100665431);
			MinMaxSlider.NativeMethodInfoPtr_get_dragMaxThumb_Internal_get_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, 100665432);
			MinMaxSlider.NativeMethodInfoPtr_set_dragMaxThumb_Private_set_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, 100665433);
			MinMaxSlider.NativeMethodInfoPtr_get_clampedDragger_Internal_get_ClampedDragger_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, 100665434);
			MinMaxSlider.NativeMethodInfoPtr_set_clampedDragger_Private_set_Void_ClampedDragger_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, 100665435);
			MinMaxSlider.NativeMethodInfoPtr_get_minValue_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, 100665436);
			MinMaxSlider.NativeMethodInfoPtr_set_minValue_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, 100665437);
			MinMaxSlider.NativeMethodInfoPtr_get_maxValue_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, 100665438);
			MinMaxSlider.NativeMethodInfoPtr_set_maxValue_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, 100665439);
			MinMaxSlider.NativeMethodInfoPtr_get_value_Public_Virtual_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, 100665440);
			MinMaxSlider.NativeMethodInfoPtr_set_value_Public_Virtual_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, 100665441);
			MinMaxSlider.NativeMethodInfoPtr_SetValueWithoutNotify_Public_Virtual_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, 100665442);
			MinMaxSlider.NativeMethodInfoPtr_get_lowLimit_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, 100665443);
			MinMaxSlider.NativeMethodInfoPtr_set_lowLimit_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, 100665444);
			MinMaxSlider.NativeMethodInfoPtr_get_highLimit_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, 100665445);
			MinMaxSlider.NativeMethodInfoPtr_set_highLimit_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, 100665446);
			MinMaxSlider.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, 100665447);
			MinMaxSlider.NativeMethodInfoPtr__ctor_Public_Void_String_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, 100665448);
			MinMaxSlider.NativeMethodInfoPtr_ClampValues_Private_Vector2_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, 100665449);
			MinMaxSlider.NativeMethodInfoPtr_UpdateDragElementPosition_Private_Void_GeometryChangedEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, 100665450);
			MinMaxSlider.NativeMethodInfoPtr_UpdateDragElementPosition_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, 100665451);
			MinMaxSlider.NativeMethodInfoPtr_SliderLerpUnclamped_Internal_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, 100665452);
			MinMaxSlider.NativeMethodInfoPtr_SliderNormalizeValue_Internal_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, 100665453);
			MinMaxSlider.NativeMethodInfoPtr_ComputeValueFromPosition_Private_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, 100665454);
			MinMaxSlider.NativeMethodInfoPtr_ExecuteDefaultAction_Protected_Virtual_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, 100665455);
			MinMaxSlider.NativeMethodInfoPtr_SetSliderValueFromDrag_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, 100665456);
			MinMaxSlider.NativeMethodInfoPtr_SetSliderValueFromClick_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, 100665457);
			MinMaxSlider.NativeMethodInfoPtr_ComputeValueDragStateNoThumb_Private_Void_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, 100665458);
			MinMaxSlider.NativeMethodInfoPtr_ComputeValueFromDraggingThumb_Private_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, 100665459);
			MinMaxSlider.NativeMethodInfoPtr_UpdateMixedValueContent_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, 100665460);
		}

		// Token: 0x06001233 RID: 4659 RVA: 0x00059774 File Offset: 0x00057974
		public MinMaxSlider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x06001234 RID: 4660 RVA: 0x00059780 File Offset: 0x00057980
		// (set) Token: 0x06001235 RID: 4661 RVA: 0x000597B4 File Offset: 0x000579B4
		public unsafe VisualElement field_Private_VisualElement_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxSlider.NativeFieldInfoPtr_field_Private_VisualElement_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxSlider.NativeFieldInfoPtr_field_Private_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x06001236 RID: 4662 RVA: 0x000597DC File Offset: 0x000579DC
		// (set) Token: 0x06001237 RID: 4663 RVA: 0x00059810 File Offset: 0x00057A10
		public unsafe VisualElement field_Private_VisualElement_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxSlider.NativeFieldInfoPtr_field_Private_VisualElement_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxSlider.NativeFieldInfoPtr_field_Private_VisualElement_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x06001238 RID: 4664 RVA: 0x00059838 File Offset: 0x00057A38
		// (set) Token: 0x06001239 RID: 4665 RVA: 0x0005986C File Offset: 0x00057A6C
		public unsafe VisualElement field_Private_VisualElement_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxSlider.NativeFieldInfoPtr_field_Private_VisualElement_2);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxSlider.NativeFieldInfoPtr_field_Private_VisualElement_2), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x0600123A RID: 4666 RVA: 0x00059894 File Offset: 0x00057A94
		// (set) Token: 0x0600123B RID: 4667 RVA: 0x000598C8 File Offset: 0x00057AC8
		public unsafe ClampedDragger<float> field_Private_ClampedDragger_1_Single_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxSlider.NativeFieldInfoPtr_field_Private_ClampedDragger_1_Single_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ClampedDragger<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxSlider.NativeFieldInfoPtr_field_Private_ClampedDragger_1_Single_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x0600123C RID: 4668 RVA: 0x000598F0 File Offset: 0x00057AF0
		// (set) Token: 0x0600123D RID: 4669 RVA: 0x00059918 File Offset: 0x00057B18
		public unsafe Vector2 m_DragElementStartPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxSlider.NativeFieldInfoPtr_m_DragElementStartPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxSlider.NativeFieldInfoPtr_m_DragElementStartPos)) = value;
			}
		}

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x0600123E RID: 4670 RVA: 0x0005993C File Offset: 0x00057B3C
		// (set) Token: 0x0600123F RID: 4671 RVA: 0x00059964 File Offset: 0x00057B64
		public unsafe Vector2 m_ValueStartPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxSlider.NativeFieldInfoPtr_m_ValueStartPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxSlider.NativeFieldInfoPtr_m_ValueStartPos)) = value;
			}
		}

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x06001240 RID: 4672 RVA: 0x00059988 File Offset: 0x00057B88
		// (set) Token: 0x06001241 RID: 4673 RVA: 0x000599B0 File Offset: 0x00057BB0
		public unsafe Rect m_DragMinThumbRect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxSlider.NativeFieldInfoPtr_m_DragMinThumbRect);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxSlider.NativeFieldInfoPtr_m_DragMinThumbRect)) = value;
			}
		}

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x06001242 RID: 4674 RVA: 0x000599D4 File Offset: 0x00057BD4
		// (set) Token: 0x06001243 RID: 4675 RVA: 0x000599FC File Offset: 0x00057BFC
		public unsafe Rect m_DragMaxThumbRect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxSlider.NativeFieldInfoPtr_m_DragMaxThumbRect);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxSlider.NativeFieldInfoPtr_m_DragMaxThumbRect)) = value;
			}
		}

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x06001244 RID: 4676 RVA: 0x00059A20 File Offset: 0x00057C20
		// (set) Token: 0x06001245 RID: 4677 RVA: 0x00059A48 File Offset: 0x00057C48
		public unsafe MinMaxSlider.DragState m_DragState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxSlider.NativeFieldInfoPtr_m_DragState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxSlider.NativeFieldInfoPtr_m_DragState)) = value;
			}
		}

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x06001246 RID: 4678 RVA: 0x00059A6C File Offset: 0x00057C6C
		// (set) Token: 0x06001247 RID: 4679 RVA: 0x00059A94 File Offset: 0x00057C94
		public unsafe float m_MinLimit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxSlider.NativeFieldInfoPtr_m_MinLimit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxSlider.NativeFieldInfoPtr_m_MinLimit)) = value;
			}
		}

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x06001248 RID: 4680 RVA: 0x00059AB8 File Offset: 0x00057CB8
		// (set) Token: 0x06001249 RID: 4681 RVA: 0x00059AE0 File Offset: 0x00057CE0
		public unsafe float m_MaxLimit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxSlider.NativeFieldInfoPtr_m_MaxLimit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxSlider.NativeFieldInfoPtr_m_MaxLimit)) = value;
			}
		}

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x0600124A RID: 4682 RVA: 0x00059B04 File Offset: 0x00057D04
		// (set) Token: 0x0600124B RID: 4683 RVA: 0x00059B24 File Offset: 0x00057D24
		public new unsafe static string ussClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MinMaxSlider.NativeFieldInfoPtr_ussClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MinMaxSlider.NativeFieldInfoPtr_ussClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x0600124C RID: 4684 RVA: 0x00059B3C File Offset: 0x00057D3C
		// (set) Token: 0x0600124D RID: 4685 RVA: 0x00059B5C File Offset: 0x00057D5C
		public new unsafe static string labelUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MinMaxSlider.NativeFieldInfoPtr_labelUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MinMaxSlider.NativeFieldInfoPtr_labelUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x0600124E RID: 4686 RVA: 0x00059B74 File Offset: 0x00057D74
		// (set) Token: 0x0600124F RID: 4687 RVA: 0x00059B94 File Offset: 0x00057D94
		public new unsafe static string inputUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MinMaxSlider.NativeFieldInfoPtr_inputUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MinMaxSlider.NativeFieldInfoPtr_inputUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x06001250 RID: 4688 RVA: 0x00059BAC File Offset: 0x00057DAC
		// (set) Token: 0x06001251 RID: 4689 RVA: 0x00059BCC File Offset: 0x00057DCC
		public unsafe static string trackerUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MinMaxSlider.NativeFieldInfoPtr_trackerUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MinMaxSlider.NativeFieldInfoPtr_trackerUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x06001252 RID: 4690 RVA: 0x00059BE4 File Offset: 0x00057DE4
		// (set) Token: 0x06001253 RID: 4691 RVA: 0x00059C04 File Offset: 0x00057E04
		public unsafe static string draggerUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MinMaxSlider.NativeFieldInfoPtr_draggerUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MinMaxSlider.NativeFieldInfoPtr_draggerUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x06001254 RID: 4692 RVA: 0x00059C1C File Offset: 0x00057E1C
		// (set) Token: 0x06001255 RID: 4693 RVA: 0x00059C3C File Offset: 0x00057E3C
		public unsafe static string minThumbUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MinMaxSlider.NativeFieldInfoPtr_minThumbUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MinMaxSlider.NativeFieldInfoPtr_minThumbUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x06001256 RID: 4694 RVA: 0x00059C54 File Offset: 0x00057E54
		// (set) Token: 0x06001257 RID: 4695 RVA: 0x00059C74 File Offset: 0x00057E74
		public unsafe static string maxThumbUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MinMaxSlider.NativeFieldInfoPtr_maxThumbUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MinMaxSlider.NativeFieldInfoPtr_maxThumbUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x06001258 RID: 4696 RVA: 0x00059C8C File Offset: 0x00057E8C
		public float range
		{
			get
			{
				return Math.Abs(this.highLimit - this.lowLimit);
			}
		}

		// Token: 0x04000CB5 RID: 3253
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_VisualElement_0;

		// Token: 0x04000CB6 RID: 3254
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_VisualElement_1;

		// Token: 0x04000CB7 RID: 3255
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_VisualElement_2;

		// Token: 0x04000CB8 RID: 3256
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ClampedDragger_1_Single_0;

		// Token: 0x04000CB9 RID: 3257
		private static readonly IntPtr NativeFieldInfoPtr_m_DragElementStartPos;

		// Token: 0x04000CBA RID: 3258
		private static readonly IntPtr NativeFieldInfoPtr_m_ValueStartPos;

		// Token: 0x04000CBB RID: 3259
		private static readonly IntPtr NativeFieldInfoPtr_m_DragMinThumbRect;

		// Token: 0x04000CBC RID: 3260
		private static readonly IntPtr NativeFieldInfoPtr_m_DragMaxThumbRect;

		// Token: 0x04000CBD RID: 3261
		private static readonly IntPtr NativeFieldInfoPtr_m_DragState;

		// Token: 0x04000CBE RID: 3262
		private static readonly IntPtr NativeFieldInfoPtr_m_MinLimit;

		// Token: 0x04000CBF RID: 3263
		private static readonly IntPtr NativeFieldInfoPtr_m_MaxLimit;

		// Token: 0x04000CC0 RID: 3264
		private static readonly IntPtr NativeFieldInfoPtr_ussClassName;

		// Token: 0x04000CC1 RID: 3265
		private static readonly IntPtr NativeFieldInfoPtr_labelUssClassName;

		// Token: 0x04000CC2 RID: 3266
		private static readonly IntPtr NativeFieldInfoPtr_inputUssClassName;

		// Token: 0x04000CC3 RID: 3267
		private static readonly IntPtr NativeFieldInfoPtr_trackerUssClassName;

		// Token: 0x04000CC4 RID: 3268
		private static readonly IntPtr NativeFieldInfoPtr_draggerUssClassName;

		// Token: 0x04000CC5 RID: 3269
		private static readonly IntPtr NativeFieldInfoPtr_minThumbUssClassName;

		// Token: 0x04000CC6 RID: 3270
		private static readonly IntPtr NativeFieldInfoPtr_maxThumbUssClassName;

		// Token: 0x04000CC7 RID: 3271
		private static readonly IntPtr NativeMethodInfoPtr_get_dragElement_Internal_get_VisualElement_0;

		// Token: 0x04000CC8 RID: 3272
		private static readonly IntPtr NativeMethodInfoPtr_set_dragElement_Private_set_Void_VisualElement_0;

		// Token: 0x04000CC9 RID: 3273
		private static readonly IntPtr NativeMethodInfoPtr_get_dragMinThumb_Internal_get_VisualElement_0;

		// Token: 0x04000CCA RID: 3274
		private static readonly IntPtr NativeMethodInfoPtr_set_dragMinThumb_Private_set_Void_VisualElement_0;

		// Token: 0x04000CCB RID: 3275
		private static readonly IntPtr NativeMethodInfoPtr_get_dragMaxThumb_Internal_get_VisualElement_0;

		// Token: 0x04000CCC RID: 3276
		private static readonly IntPtr NativeMethodInfoPtr_set_dragMaxThumb_Private_set_Void_VisualElement_0;

		// Token: 0x04000CCD RID: 3277
		private static readonly IntPtr NativeMethodInfoPtr_get_clampedDragger_Internal_get_ClampedDragger_1_Single_0;

		// Token: 0x04000CCE RID: 3278
		private static readonly IntPtr NativeMethodInfoPtr_set_clampedDragger_Private_set_Void_ClampedDragger_1_Single_0;

		// Token: 0x04000CCF RID: 3279
		private static readonly IntPtr NativeMethodInfoPtr_get_minValue_Public_get_Single_0;

		// Token: 0x04000CD0 RID: 3280
		private static readonly IntPtr NativeMethodInfoPtr_set_minValue_Public_set_Void_Single_0;

		// Token: 0x04000CD1 RID: 3281
		private static readonly IntPtr NativeMethodInfoPtr_get_maxValue_Public_get_Single_0;

		// Token: 0x04000CD2 RID: 3282
		private static readonly IntPtr NativeMethodInfoPtr_set_maxValue_Public_set_Void_Single_0;

		// Token: 0x04000CD3 RID: 3283
		private static readonly IntPtr NativeMethodInfoPtr_get_value_Public_Virtual_get_Vector2_0;

		// Token: 0x04000CD4 RID: 3284
		private static readonly IntPtr NativeMethodInfoPtr_set_value_Public_Virtual_set_Void_Vector2_0;

		// Token: 0x04000CD5 RID: 3285
		private static readonly IntPtr NativeMethodInfoPtr_SetValueWithoutNotify_Public_Virtual_Void_Vector2_0;

		// Token: 0x04000CD6 RID: 3286
		private static readonly IntPtr NativeMethodInfoPtr_get_lowLimit_Public_get_Single_0;

		// Token: 0x04000CD7 RID: 3287
		private static readonly IntPtr NativeMethodInfoPtr_set_lowLimit_Public_set_Void_Single_0;

		// Token: 0x04000CD8 RID: 3288
		private static readonly IntPtr NativeMethodInfoPtr_get_highLimit_Public_get_Single_0;

		// Token: 0x04000CD9 RID: 3289
		private static readonly IntPtr NativeMethodInfoPtr_set_highLimit_Public_set_Void_Single_0;

		// Token: 0x04000CDA RID: 3290
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000CDB RID: 3291
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Single_Single_Single_Single_0;

		// Token: 0x04000CDC RID: 3292
		private static readonly IntPtr NativeMethodInfoPtr_ClampValues_Private_Vector2_Vector2_0;

		// Token: 0x04000CDD RID: 3293
		private static readonly IntPtr NativeMethodInfoPtr_UpdateDragElementPosition_Private_Void_GeometryChangedEvent_0;

		// Token: 0x04000CDE RID: 3294
		private static readonly IntPtr NativeMethodInfoPtr_UpdateDragElementPosition_Private_Void_0;

		// Token: 0x04000CDF RID: 3295
		private static readonly IntPtr NativeMethodInfoPtr_SliderLerpUnclamped_Internal_Single_Single_Single_Single_0;

		// Token: 0x04000CE0 RID: 3296
		private static readonly IntPtr NativeMethodInfoPtr_SliderNormalizeValue_Internal_Single_Single_Single_Single_0;

		// Token: 0x04000CE1 RID: 3297
		private static readonly IntPtr NativeMethodInfoPtr_ComputeValueFromPosition_Private_Single_Single_0;

		// Token: 0x04000CE2 RID: 3298
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteDefaultAction_Protected_Virtual_Void_EventBase_0;

		// Token: 0x04000CE3 RID: 3299
		private static readonly IntPtr NativeMethodInfoPtr_SetSliderValueFromDrag_Private_Void_0;

		// Token: 0x04000CE4 RID: 3300
		private static readonly IntPtr NativeMethodInfoPtr_SetSliderValueFromClick_Private_Void_0;

		// Token: 0x04000CE5 RID: 3301
		private static readonly IntPtr NativeMethodInfoPtr_ComputeValueDragStateNoThumb_Private_Void_Single_Single_Single_0;

		// Token: 0x04000CE6 RID: 3302
		private static readonly IntPtr NativeMethodInfoPtr_ComputeValueFromDraggingThumb_Private_Void_Single_Single_0;

		// Token: 0x04000CE7 RID: 3303
		private static readonly IntPtr NativeMethodInfoPtr_UpdateMixedValueContent_Protected_Virtual_Void_0;

		// Token: 0x0200015C RID: 348
		public new class UxmlFactory : UxmlFactory<MinMaxSlider, MinMaxSlider.UxmlTraits>
		{
			// Token: 0x06001259 RID: 4697 RVA: 0x00059CB0 File Offset: 0x00057EB0
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 641451, RefRangeEnd = 641452, XrefRangeStart = 641448, XrefRangeEnd = 641451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlFactory()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MinMaxSlider.UxmlFactory>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinMaxSlider.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600125A RID: 4698 RVA: 0x00059CFB File Offset: 0x00057EFB
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlFactory()
			{
				Il2CppClassPointerStore<MinMaxSlider.UxmlFactory>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, "UxmlFactory");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MinMaxSlider.UxmlFactory>.NativeClassPtr);
				MinMaxSlider.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinMaxSlider.UxmlFactory>.NativeClassPtr, 100665462);
			}

			// Token: 0x0600125B RID: 4699 RVA: 0x00059D2F File Offset: 0x00057F2F
			public UxmlFactory(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000CE8 RID: 3304
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200015D RID: 349
		public new class UxmlTraits : BaseField<Vector2>.UxmlTraits
		{
			// Token: 0x0600125C RID: 4700 RVA: 0x00059D38 File Offset: 0x00057F38
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 641452, XrefRangeEnd = 641463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MinMaxSlider.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600125D RID: 4701 RVA: 0x00059DD4 File Offset: 0x00057FD4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 641463, XrefRangeEnd = 641497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlTraits()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MinMaxSlider.UxmlTraits>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinMaxSlider.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600125E RID: 4702 RVA: 0x00059E20 File Offset: 0x00058020
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlTraits()
			{
				Il2CppClassPointerStore<MinMaxSlider.UxmlTraits>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MinMaxSlider>.NativeClassPtr, "UxmlTraits");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MinMaxSlider.UxmlTraits>.NativeClassPtr);
				MinMaxSlider.UxmlTraits.NativeFieldInfoPtr_m_MinValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinMaxSlider.UxmlTraits>.NativeClassPtr, "m_MinValue");
				MinMaxSlider.UxmlTraits.NativeFieldInfoPtr_m_MaxValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinMaxSlider.UxmlTraits>.NativeClassPtr, "m_MaxValue");
				MinMaxSlider.UxmlTraits.NativeFieldInfoPtr_m_LowLimit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinMaxSlider.UxmlTraits>.NativeClassPtr, "m_LowLimit");
				MinMaxSlider.UxmlTraits.NativeFieldInfoPtr_m_HighLimit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinMaxSlider.UxmlTraits>.NativeClassPtr, "m_HighLimit");
				MinMaxSlider.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinMaxSlider.UxmlTraits>.NativeClassPtr, 100665463);
				MinMaxSlider.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinMaxSlider.UxmlTraits>.NativeClassPtr, 100665464);
			}

			// Token: 0x0600125F RID: 4703 RVA: 0x00059EC3 File Offset: 0x000580C3
			public UxmlTraits(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000570 RID: 1392
			// (get) Token: 0x06001260 RID: 4704 RVA: 0x00059ECC File Offset: 0x000580CC
			// (set) Token: 0x06001261 RID: 4705 RVA: 0x00059F00 File Offset: 0x00058100
			public unsafe UxmlFloatAttributeDescription m_MinValue
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxSlider.UxmlTraits.NativeFieldInfoPtr_m_MinValue);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlFloatAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxSlider.UxmlTraits.NativeFieldInfoPtr_m_MinValue), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000571 RID: 1393
			// (get) Token: 0x06001262 RID: 4706 RVA: 0x00059F28 File Offset: 0x00058128
			// (set) Token: 0x06001263 RID: 4707 RVA: 0x00059F5C File Offset: 0x0005815C
			public unsafe UxmlFloatAttributeDescription m_MaxValue
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxSlider.UxmlTraits.NativeFieldInfoPtr_m_MaxValue);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlFloatAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxSlider.UxmlTraits.NativeFieldInfoPtr_m_MaxValue), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000572 RID: 1394
			// (get) Token: 0x06001264 RID: 4708 RVA: 0x00059F84 File Offset: 0x00058184
			// (set) Token: 0x06001265 RID: 4709 RVA: 0x00059FB8 File Offset: 0x000581B8
			public unsafe UxmlFloatAttributeDescription m_LowLimit
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxSlider.UxmlTraits.NativeFieldInfoPtr_m_LowLimit);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlFloatAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxSlider.UxmlTraits.NativeFieldInfoPtr_m_LowLimit), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000573 RID: 1395
			// (get) Token: 0x06001266 RID: 4710 RVA: 0x00059FE0 File Offset: 0x000581E0
			// (set) Token: 0x06001267 RID: 4711 RVA: 0x0005A014 File Offset: 0x00058214
			public unsafe UxmlFloatAttributeDescription m_HighLimit
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxSlider.UxmlTraits.NativeFieldInfoPtr_m_HighLimit);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlFloatAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxSlider.UxmlTraits.NativeFieldInfoPtr_m_HighLimit), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000CE9 RID: 3305
			private static readonly IntPtr NativeFieldInfoPtr_m_MinValue;

			// Token: 0x04000CEA RID: 3306
			private static readonly IntPtr NativeFieldInfoPtr_m_MaxValue;

			// Token: 0x04000CEB RID: 3307
			private static readonly IntPtr NativeFieldInfoPtr_m_LowLimit;

			// Token: 0x04000CEC RID: 3308
			private static readonly IntPtr NativeFieldInfoPtr_m_HighLimit;

			// Token: 0x04000CED RID: 3309
			private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0;

			// Token: 0x04000CEE RID: 3310
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200015E RID: 350
		public enum DragState
		{
			// Token: 0x04000CF0 RID: 3312
			NoThumb,
			// Token: 0x04000CF1 RID: 3313
			MinThumb,
			// Token: 0x04000CF2 RID: 3314
			MiddleThumb,
			// Token: 0x04000CF3 RID: 3315
			MaxThumb
		}
	}
}
