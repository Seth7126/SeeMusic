using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000121 RID: 289
	public class BaseSlider<TValueType> : BaseField<TValueType>
	{
		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06000E7F RID: 3711 RVA: 0x000491D8 File Offset: 0x000473D8
		// (set) Token: 0x06000E80 RID: 3712 RVA: 0x00049230 File Offset: 0x00047430
		public unsafe VisualElement dragContainer
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_get_dragContainer_Internal_get_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 637897, XrefRangeEnd = 637898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_set_dragContainer_Private_set_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x06000E81 RID: 3713 RVA: 0x0004928C File Offset: 0x0004748C
		// (set) Token: 0x06000E82 RID: 3714 RVA: 0x000492E4 File Offset: 0x000474E4
		public unsafe VisualElement dragElement
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_get_dragElement_Internal_get_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 637898, XrefRangeEnd = 637900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_set_dragElement_Private_set_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x06000E83 RID: 3715 RVA: 0x00049340 File Offset: 0x00047540
		// (set) Token: 0x06000E84 RID: 3716 RVA: 0x00049398 File Offset: 0x00047598
		public unsafe VisualElement dragBorderElement
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_get_dragBorderElement_Internal_get_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 637900, XrefRangeEnd = 637901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_set_dragBorderElement_Private_set_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x06000E85 RID: 3717 RVA: 0x000493F4 File Offset: 0x000475F4
		// (set) Token: 0x06000E86 RID: 3718 RVA: 0x0004944C File Offset: 0x0004764C
		public unsafe TextField inputTextField
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_get_inputTextField_Internal_get_TextField_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextField>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 637901, XrefRangeEnd = 637902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_set_inputTextField_Private_set_Void_TextField_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x06000E87 RID: 3719 RVA: 0x000494A8 File Offset: 0x000476A8
		// (set) Token: 0x06000E88 RID: 3720 RVA: 0x000494F8 File Offset: 0x000476F8
		public unsafe TValueType lowValue
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 637902, RefRangeEnd = 637906, XrefRangeStart = 637902, XrefRangeEnd = 637902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_get_lowValue_Public_get_TValueType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TValueType>(intPtr, false, true);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 637907, RefRangeEnd = 637908, XrefRangeStart = 637906, XrefRangeEnd = 637907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(TValueType).IsValueType)
					{
						TValueType tvalueType = value;
						intPtr = ((tvalueType is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalueType as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalueType as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref value;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_set_lowValue_Public_set_Void_TValueType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				}
			}
		}

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x06000E89 RID: 3721 RVA: 0x00049590 File Offset: 0x00047790
		// (set) Token: 0x06000E8A RID: 3722 RVA: 0x000495E0 File Offset: 0x000477E0
		public unsafe TValueType highValue
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 637908, RefRangeEnd = 637912, XrefRangeStart = 637908, XrefRangeEnd = 637908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_get_highValue_Public_get_TValueType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TValueType>(intPtr, false, true);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 637913, RefRangeEnd = 637914, XrefRangeStart = 637912, XrefRangeEnd = 637913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(TValueType).IsValueType)
					{
						TValueType tvalueType = value;
						intPtr = ((tvalueType is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalueType as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalueType as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref value;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_set_highValue_Public_set_Void_TValueType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				}
			}
		}

		// Token: 0x06000E8B RID: 3723 RVA: 0x00049678 File Offset: 0x00047878
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 637914, XrefRangeEnd = 637941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetHighValueWithoutNotify(TValueType newHighValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TValueType).IsValueType)
				{
					TValueType tvalueType = newHighValue;
					intPtr = ((tvalueType is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalueType as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalueType as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref newHighValue;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_SetHighValueWithoutNotify_Internal_Void_TValueType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x06000E8C RID: 3724 RVA: 0x00049710 File Offset: 0x00047910
		// (set) Token: 0x06000E8D RID: 3725 RVA: 0x0004976C File Offset: 0x0004796C
		public unsafe virtual float pageSize
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 637941, RefRangeEnd = 637942, XrefRangeStart = 637941, XrefRangeEnd = 637941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseSlider<TValueType>.NativeMethodInfoPtr_get_pageSize_Public_Virtual_New_get_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 637942, RefRangeEnd = 637943, XrefRangeStart = 637942, XrefRangeEnd = 637942, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseSlider<TValueType>.NativeMethodInfoPtr_set_pageSize_Public_Virtual_New_set_Void_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x06000E8E RID: 3726 RVA: 0x000497CC File Offset: 0x000479CC
		// (set) Token: 0x06000E8F RID: 3727 RVA: 0x00049828 File Offset: 0x00047A28
		public unsafe virtual bool showInputField
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseSlider<TValueType>.NativeMethodInfoPtr_get_showInputField_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseSlider<TValueType>.NativeMethodInfoPtr_set_showInputField_Public_Virtual_New_set_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x06000E90 RID: 3728 RVA: 0x00049888 File Offset: 0x00047A88
		// (set) Token: 0x06000E91 RID: 3729 RVA: 0x000498D8 File Offset: 0x00047AD8
		public unsafe bool clamped
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_get_clamped_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_set_clamped_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x06000E92 RID: 3730 RVA: 0x0004992C File Offset: 0x00047B2C
		// (set) Token: 0x06000E93 RID: 3731 RVA: 0x00049984 File Offset: 0x00047B84
		public unsafe ClampedDragger<TValueType> clampedDragger
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_get_clampedDragger_Internal_get_ClampedDragger_1_TValueType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ClampedDragger<TValueType>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 637943, XrefRangeEnd = 637944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_set_clampedDragger_Private_set_Void_ClampedDragger_1_TValueType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000E94 RID: 3732 RVA: 0x000499E0 File Offset: 0x00047BE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 637944, XrefRangeEnd = 637946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TValueType Clamp(TValueType value, TValueType lowBound, TValueType highBound)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TValueType).IsValueType)
				{
					TValueType tvalueType = value;
					intPtr = ((tvalueType is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalueType as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalueType as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(TValueType).IsValueType)
			{
				TValueType tvalueType2 = lowBound;
				intPtr2 = ((tvalueType2 is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalueType2 as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalueType2 as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref lowBound;
			}
			ptr3 = intPtr2;
			ref IntPtr ptr4 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr3;
			if (!typeof(TValueType).IsValueType)
			{
				TValueType tvalueType3 = highBound;
				intPtr3 = ((tvalueType3 is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalueType3 as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalueType3 as Il2CppObjectBase));
			}
			else
			{
				intPtr3 = ref highBound;
			}
			ptr4 = intPtr3;
			IntPtr intPtr5;
			IntPtr intPtr4 = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_Clamp_Private_TValueType_TValueType_TValueType_TValueType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr5);
			Il2CppException.RaiseExceptionIfNecessary(intPtr5);
			return IL2CPP.PointerToValueGeneric<TValueType>(intPtr4, false, true);
		}

		// Token: 0x06000E95 RID: 3733 RVA: 0x00049B30 File Offset: 0x00047D30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 637946, XrefRangeEnd = 637948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TValueType GetClampedValue(TValueType newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TValueType).IsValueType)
				{
					TValueType tvalueType = newValue;
					intPtr = ((tvalueType is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalueType as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalueType as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref newValue;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_GetClampedValue_Private_TValueType_TValueType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return IL2CPP.PointerToValueGeneric<TValueType>(intPtr2, false, true);
			}
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x06000E96 RID: 3734 RVA: 0x00049BD4 File Offset: 0x00047DD4
		// (set) Token: 0x06000E97 RID: 3735 RVA: 0x00049C2C File Offset: 0x00047E2C
		public unsafe override TValueType value
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 637948, XrefRangeEnd = 637950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseSlider<TValueType>.NativeMethodInfoPtr_get_value_Public_Virtual_get_TValueType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TValueType>(intPtr, false, true);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 637950, XrefRangeEnd = 637951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(TValueType).IsValueType)
					{
						TValueType tvalueType = value;
						intPtr = ((tvalueType is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalueType as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalueType as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref value;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseSlider<TValueType>.NativeMethodInfoPtr_set_value_Public_Virtual_set_Void_TValueType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				}
			}
		}

		// Token: 0x06000E98 RID: 3736 RVA: 0x00049CD0 File Offset: 0x00047ED0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 637951, XrefRangeEnd = 637952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetValueWithoutNotify(TValueType newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TValueType).IsValueType)
				{
					TValueType tvalueType = newValue;
					intPtr = ((tvalueType is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalueType as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalueType as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref newValue;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseSlider<TValueType>.NativeMethodInfoPtr_SetValueWithoutNotify_Public_Virtual_Void_TValueType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x06000E99 RID: 3737 RVA: 0x00049D74 File Offset: 0x00047F74
		// (set) Token: 0x06000E9A RID: 3738 RVA: 0x00049DC4 File Offset: 0x00047FC4
		public unsafe SliderDirection direction
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 637952, RefRangeEnd = 637953, XrefRangeStart = 637952, XrefRangeEnd = 637952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_get_direction_Public_get_SliderDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 637965, RefRangeEnd = 637968, XrefRangeStart = 637953, XrefRangeEnd = 637965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_set_direction_Public_set_Void_SliderDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x06000E9B RID: 3739 RVA: 0x00049E18 File Offset: 0x00048018
		// (set) Token: 0x06000E9C RID: 3740 RVA: 0x00049E68 File Offset: 0x00048068
		public unsafe bool inverted
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 637968, RefRangeEnd = 637973, XrefRangeStart = 637968, XrefRangeEnd = 637968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_get_inverted_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 637973, RefRangeEnd = 637976, XrefRangeStart = 637973, XrefRangeEnd = 637973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_set_inverted_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000E9D RID: 3741 RVA: 0x00049EBC File Offset: 0x000480BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 638048, RefRangeEnd = 638050, XrefRangeStart = 637976, XrefRangeEnd = 638048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BaseSlider(string label, TValueType start, TValueType end, SliderDirection direction = SliderDirection.Horizontal, float pageSize = 0f)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(label);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(TValueType).IsValueType)
			{
				TValueType tvalueType = start;
				intPtr = ((tvalueType is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalueType as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalueType as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref start;
			}
			ptr2 = intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(TValueType).IsValueType)
			{
				TValueType tvalueType2 = end;
				intPtr2 = ((tvalueType2 is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalueType2 as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalueType2 as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref end;
			}
			ptr3 = intPtr2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref direction;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pageSize;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr__ctor_Internal_Void_String_TValueType_TValueType_SliderDirection_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
		}

		// Token: 0x06000E9E RID: 3742 RVA: 0x00049FF0 File Offset: 0x000481F0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 638053, RefRangeEnd = 638055, XrefRangeStart = 638050, XrefRangeEnd = 638053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float GetClosestPowerOfTen(float positiveNumber)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref positiveNumber;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_GetClosestPowerOfTen_Protected_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E9F RID: 3743 RVA: 0x0004A044 File Offset: 0x00048244
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 638056, RefRangeEnd = 638058, XrefRangeStart = 638055, XrefRangeEnd = 638056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float RoundToMultipleOf(float value, float roundingValue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref roundingValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_RoundToMultipleOf_Protected_Static_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000EA0 RID: 3744 RVA: 0x0004A0AC File Offset: 0x000482AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 638058, XrefRangeEnd = 638059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClampValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_ClampValue_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EA1 RID: 3745 RVA: 0x0004A0F0 File Offset: 0x000482F0
		[CallerCount(0)]
		public unsafe virtual TValueType SliderLerpUnclamped(TValueType a, TValueType b, float interpolant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TValueType).IsValueType)
				{
					TValueType tvalueType = a;
					intPtr = ((tvalueType is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalueType as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalueType as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref a;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(TValueType).IsValueType)
			{
				TValueType tvalueType2 = b;
				intPtr2 = ((tvalueType2 is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalueType2 as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalueType2 as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref b;
			}
			ptr3 = intPtr2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref interpolant;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseSlider<TValueType>.NativeMethodInfoPtr_SliderLerpUnclamped_Internal_Abstract_Virtual_New_TValueType_TValueType_TValueType_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			return IL2CPP.PointerToValueGeneric<TValueType>(intPtr3, false, true);
		}

		// Token: 0x06000EA2 RID: 3746 RVA: 0x0004A208 File Offset: 0x00048408
		[CallerCount(0)]
		public unsafe virtual float SliderNormalizeValue(TValueType currentValue, TValueType lowerValue, TValueType higherValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TValueType).IsValueType)
				{
					TValueType tvalueType = currentValue;
					intPtr = ((tvalueType is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalueType as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalueType as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref currentValue;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(TValueType).IsValueType)
			{
				TValueType tvalueType2 = lowerValue;
				intPtr2 = ((tvalueType2 is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalueType2 as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalueType2 as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref lowerValue;
			}
			ptr3 = intPtr2;
			ref IntPtr ptr4 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr3;
			if (!typeof(TValueType).IsValueType)
			{
				TValueType tvalueType3 = higherValue;
				intPtr3 = ((tvalueType3 is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalueType3 as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalueType3 as Il2CppObjectBase));
			}
			else
			{
				intPtr3 = ref higherValue;
			}
			ptr4 = intPtr3;
			IntPtr intPtr5;
			IntPtr intPtr4 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseSlider<TValueType>.NativeMethodInfoPtr_SliderNormalizeValue_Internal_Abstract_Virtual_New_Single_TValueType_TValueType_TValueType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr5);
			Il2CppException.RaiseExceptionIfNecessary(intPtr5);
			return *IL2CPP.il2cpp_object_unbox(intPtr4);
		}

		// Token: 0x06000EA3 RID: 3747 RVA: 0x0004A364 File Offset: 0x00048564
		[CallerCount(0)]
		public unsafe virtual TValueType ParseStringToValue(string stringValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(stringValue);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseSlider<TValueType>.NativeMethodInfoPtr_ParseStringToValue_Internal_Abstract_Virtual_New_TValueType_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TValueType>(intPtr, false, true);
			}
		}

		// Token: 0x06000EA4 RID: 3748 RVA: 0x0004A3D4 File Offset: 0x000485D4
		[CallerCount(0)]
		public unsafe virtual void ComputeValueFromKey(BaseSlider<TValueType>.SliderKey sliderKey, bool isShift)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseSlider<TValueType>.NativeMethodInfoPtr_ComputeValueFromKey_Internal_Abstract_Virtual_New_Void_SliderKey_TValueType_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EA5 RID: 3749 RVA: 0x0004A448 File Offset: 0x00048648
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 638059, XrefRangeEnd = 638061, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TValueType SliderLerpDirectionalUnclamped(TValueType a, TValueType b, float positionInterpolant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TValueType).IsValueType)
				{
					TValueType tvalueType = a;
					intPtr = ((tvalueType is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalueType as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalueType as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref a;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(TValueType).IsValueType)
			{
				TValueType tvalueType2 = b;
				intPtr2 = ((tvalueType2 is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalueType2 as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalueType2 as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref b;
			}
			ptr3 = intPtr2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref positionInterpolant;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_SliderLerpDirectionalUnclamped_Private_TValueType_TValueType_TValueType_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			return IL2CPP.PointerToValueGeneric<TValueType>(intPtr3, false, true);
		}

		// Token: 0x06000EA6 RID: 3750 RVA: 0x0004A554 File Offset: 0x00048754
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 638061, XrefRangeEnd = 638069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetSliderValueFromDrag()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_SetSliderValueFromDrag_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EA7 RID: 3751 RVA: 0x0004A598 File Offset: 0x00048798
		[CallerCount(0)]
		public unsafe void ComputeValueAndDirectionFromDrag(float sliderLength, float dragElementLength, float dragElementPos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sliderLength;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dragElementLength;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dragElementPos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_ComputeValueAndDirectionFromDrag_Private_Void_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EA8 RID: 3752 RVA: 0x0004A614 File Offset: 0x00048814
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 638069, XrefRangeEnd = 638094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetSliderValueFromClick()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_SetSliderValueFromClick_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EA9 RID: 3753 RVA: 0x0004A658 File Offset: 0x00048858
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 638094, XrefRangeEnd = 638105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnKeyDown(KeyDownEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_OnKeyDown_Private_Void_KeyDownEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000EAA RID: 3754 RVA: 0x0004A6B4 File Offset: 0x000488B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 638105, XrefRangeEnd = 638106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ComputeValueAndDirectionFromClick(float sliderLength, float dragElementLength, float dragElementPos, float dragElementLastPos)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseSlider<TValueType>.NativeMethodInfoPtr_ComputeValueAndDirectionFromClick_Internal_Virtual_New_Void_Single_Single_Single_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EAB RID: 3755 RVA: 0x0004A74C File Offset: 0x0004894C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 638106, XrefRangeEnd = 638151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AdjustDragElement(float factor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref factor;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_AdjustDragElement_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000EAC RID: 3756 RVA: 0x0004A7A0 File Offset: 0x000489A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 638151, XrefRangeEnd = 638153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateDragElementPosition(GeometryChangedEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_UpdateDragElementPosition_Private_Void_GeometryChangedEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000EAD RID: 3757 RVA: 0x0004A7FC File Offset: 0x000489FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 638153, XrefRangeEnd = 638154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnViewDataReady()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseSlider<TValueType>.NativeMethodInfoPtr_OnViewDataReady_Internal_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EAE RID: 3758 RVA: 0x0004A84C File Offset: 0x00048A4C
		[CallerCount(0)]
		public unsafe bool SameValues(float a, float b, float epsilon)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref epsilon;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_SameValues_Private_Boolean_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000EAF RID: 3759 RVA: 0x0004A8D4 File Offset: 0x00048AD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 638154, XrefRangeEnd = 638175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateDragElementPosition()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_UpdateDragElementPosition_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EB0 RID: 3760 RVA: 0x0004A918 File Offset: 0x00048B18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 638175, XrefRangeEnd = 638184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ExecuteDefaultAction(EventBase evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseSlider<TValueType>.NativeMethodInfoPtr_ExecuteDefaultAction_Protected_Virtual_Void_EventBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000EB1 RID: 3761 RVA: 0x0004A97C File Offset: 0x00048B7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 638184, XrefRangeEnd = 638205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateTextFieldVisibility()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_UpdateTextFieldVisibility_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EB2 RID: 3762 RVA: 0x0004A9C0 File Offset: 0x00048BC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 638205, XrefRangeEnd = 638219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateTextFieldValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_UpdateTextFieldValue_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EB3 RID: 3763 RVA: 0x0004AA04 File Offset: 0x00048C04
		[CallerCount(0)]
		public unsafe void OnTextFieldFocusOut(FocusOutEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_OnTextFieldFocusOut_Private_Void_FocusOutEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000EB4 RID: 3764 RVA: 0x0004AA60 File Offset: 0x00048C60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 638219, XrefRangeEnd = 638221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnTextFieldValueChange(ChangeEvent<string> evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseSlider<TValueType>.NativeMethodInfoPtr_OnTextFieldValueChange_Private_Void_ChangeEvent_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000EB5 RID: 3765 RVA: 0x0004AABC File Offset: 0x00048CBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 638221, XrefRangeEnd = 638222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpdateMixedValueContent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseSlider<TValueType>.NativeMethodInfoPtr_UpdateMixedValueContent_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EB6 RID: 3766 RVA: 0x0004AB0C File Offset: 0x00048D0C
		// Note: this type is marked as 'beforefieldinit'.
		static BaseSlider()
		{
			Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "BaseSlider`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValueType>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr);
			BaseSlider<TValueType>.NativeFieldInfoPtr_field_Private_VisualElement_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, "<dragContainer>k__BackingField");
			BaseSlider<TValueType>.NativeFieldInfoPtr_field_Private_VisualElement_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, "<dragElement>k__BackingField");
			BaseSlider<TValueType>.NativeFieldInfoPtr_field_Private_VisualElement_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, "<dragBorderElement>k__BackingField");
			BaseSlider<TValueType>.NativeFieldInfoPtr_field_Private_TextField_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, "<inputTextField>k__BackingField");
			BaseSlider<TValueType>.NativeFieldInfoPtr_m_LowValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, "m_LowValue");
			BaseSlider<TValueType>.NativeFieldInfoPtr_m_HighValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, "m_HighValue");
			BaseSlider<TValueType>.NativeFieldInfoPtr_m_PageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, "m_PageSize");
			BaseSlider<TValueType>.NativeFieldInfoPtr_m_ShowInputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, "m_ShowInputField");
			BaseSlider<TValueType>.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, "<clamped>k__BackingField");
			BaseSlider<TValueType>.NativeFieldInfoPtr_field_Private_ClampedDragger_1_TValueType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, "<clampedDragger>k__BackingField");
			BaseSlider<TValueType>.NativeFieldInfoPtr_m_DragElementStartPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, "m_DragElementStartPos");
			BaseSlider<TValueType>.NativeFieldInfoPtr_m_Direction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, "m_Direction");
			BaseSlider<TValueType>.NativeFieldInfoPtr_m_Inverted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, "m_Inverted");
			BaseSlider<TValueType>.NativeFieldInfoPtr_ussClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, "ussClassName");
			BaseSlider<TValueType>.NativeFieldInfoPtr_labelUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, "labelUssClassName");
			BaseSlider<TValueType>.NativeFieldInfoPtr_inputUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, "inputUssClassName");
			BaseSlider<TValueType>.NativeFieldInfoPtr_horizontalVariantUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, "horizontalVariantUssClassName");
			BaseSlider<TValueType>.NativeFieldInfoPtr_verticalVariantUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, "verticalVariantUssClassName");
			BaseSlider<TValueType>.NativeFieldInfoPtr_dragContainerUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, "dragContainerUssClassName");
			BaseSlider<TValueType>.NativeFieldInfoPtr_trackerUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, "trackerUssClassName");
			BaseSlider<TValueType>.NativeFieldInfoPtr_draggerUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, "draggerUssClassName");
			BaseSlider<TValueType>.NativeFieldInfoPtr_draggerBorderUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, "draggerBorderUssClassName");
			BaseSlider<TValueType>.NativeFieldInfoPtr_textFieldClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, "textFieldClassName");
			BaseSlider<TValueType>.NativeMethodInfoPtr_get_dragContainer_Internal_get_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665090);
			BaseSlider<TValueType>.NativeMethodInfoPtr_set_dragContainer_Private_set_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665091);
			BaseSlider<TValueType>.NativeMethodInfoPtr_get_dragElement_Internal_get_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665092);
			BaseSlider<TValueType>.NativeMethodInfoPtr_set_dragElement_Private_set_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665093);
			BaseSlider<TValueType>.NativeMethodInfoPtr_get_dragBorderElement_Internal_get_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665094);
			BaseSlider<TValueType>.NativeMethodInfoPtr_set_dragBorderElement_Private_set_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665095);
			BaseSlider<TValueType>.NativeMethodInfoPtr_get_inputTextField_Internal_get_TextField_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665096);
			BaseSlider<TValueType>.NativeMethodInfoPtr_set_inputTextField_Private_set_Void_TextField_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665097);
			BaseSlider<TValueType>.NativeMethodInfoPtr_get_lowValue_Public_get_TValueType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665098);
			BaseSlider<TValueType>.NativeMethodInfoPtr_set_lowValue_Public_set_Void_TValueType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665099);
			BaseSlider<TValueType>.NativeMethodInfoPtr_get_highValue_Public_get_TValueType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665100);
			BaseSlider<TValueType>.NativeMethodInfoPtr_set_highValue_Public_set_Void_TValueType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665101);
			BaseSlider<TValueType>.NativeMethodInfoPtr_SetHighValueWithoutNotify_Internal_Void_TValueType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665102);
			BaseSlider<TValueType>.NativeMethodInfoPtr_get_pageSize_Public_Virtual_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665103);
			BaseSlider<TValueType>.NativeMethodInfoPtr_set_pageSize_Public_Virtual_New_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665104);
			BaseSlider<TValueType>.NativeMethodInfoPtr_get_showInputField_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665105);
			BaseSlider<TValueType>.NativeMethodInfoPtr_set_showInputField_Public_Virtual_New_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665106);
			BaseSlider<TValueType>.NativeMethodInfoPtr_get_clamped_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665107);
			BaseSlider<TValueType>.NativeMethodInfoPtr_set_clamped_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665108);
			BaseSlider<TValueType>.NativeMethodInfoPtr_get_clampedDragger_Internal_get_ClampedDragger_1_TValueType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665109);
			BaseSlider<TValueType>.NativeMethodInfoPtr_set_clampedDragger_Private_set_Void_ClampedDragger_1_TValueType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665110);
			BaseSlider<TValueType>.NativeMethodInfoPtr_Clamp_Private_TValueType_TValueType_TValueType_TValueType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665111);
			BaseSlider<TValueType>.NativeMethodInfoPtr_GetClampedValue_Private_TValueType_TValueType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665112);
			BaseSlider<TValueType>.NativeMethodInfoPtr_get_value_Public_Virtual_get_TValueType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665113);
			BaseSlider<TValueType>.NativeMethodInfoPtr_set_value_Public_Virtual_set_Void_TValueType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665114);
			BaseSlider<TValueType>.NativeMethodInfoPtr_SetValueWithoutNotify_Public_Virtual_Void_TValueType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665115);
			BaseSlider<TValueType>.NativeMethodInfoPtr_get_direction_Public_get_SliderDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665116);
			BaseSlider<TValueType>.NativeMethodInfoPtr_set_direction_Public_set_Void_SliderDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665117);
			BaseSlider<TValueType>.NativeMethodInfoPtr_get_inverted_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665118);
			BaseSlider<TValueType>.NativeMethodInfoPtr_set_inverted_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665119);
			BaseSlider<TValueType>.NativeMethodInfoPtr__ctor_Internal_Void_String_TValueType_TValueType_SliderDirection_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665120);
			BaseSlider<TValueType>.NativeMethodInfoPtr_GetClosestPowerOfTen_Protected_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665121);
			BaseSlider<TValueType>.NativeMethodInfoPtr_RoundToMultipleOf_Protected_Static_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665122);
			BaseSlider<TValueType>.NativeMethodInfoPtr_ClampValue_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665123);
			BaseSlider<TValueType>.NativeMethodInfoPtr_SliderLerpUnclamped_Internal_Abstract_Virtual_New_TValueType_TValueType_TValueType_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665124);
			BaseSlider<TValueType>.NativeMethodInfoPtr_SliderNormalizeValue_Internal_Abstract_Virtual_New_Single_TValueType_TValueType_TValueType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665125);
			BaseSlider<TValueType>.NativeMethodInfoPtr_ParseStringToValue_Internal_Abstract_Virtual_New_TValueType_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665126);
			BaseSlider<TValueType>.NativeMethodInfoPtr_ComputeValueFromKey_Internal_Abstract_Virtual_New_Void_SliderKey_TValueType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665127);
			BaseSlider<TValueType>.NativeMethodInfoPtr_SliderLerpDirectionalUnclamped_Private_TValueType_TValueType_TValueType_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665128);
			BaseSlider<TValueType>.NativeMethodInfoPtr_SetSliderValueFromDrag_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665129);
			BaseSlider<TValueType>.NativeMethodInfoPtr_ComputeValueAndDirectionFromDrag_Private_Void_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665130);
			BaseSlider<TValueType>.NativeMethodInfoPtr_SetSliderValueFromClick_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665131);
			BaseSlider<TValueType>.NativeMethodInfoPtr_OnKeyDown_Private_Void_KeyDownEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665132);
			BaseSlider<TValueType>.NativeMethodInfoPtr_ComputeValueAndDirectionFromClick_Internal_Virtual_New_Void_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665133);
			BaseSlider<TValueType>.NativeMethodInfoPtr_AdjustDragElement_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665134);
			BaseSlider<TValueType>.NativeMethodInfoPtr_UpdateDragElementPosition_Private_Void_GeometryChangedEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665135);
			BaseSlider<TValueType>.NativeMethodInfoPtr_OnViewDataReady_Internal_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665136);
			BaseSlider<TValueType>.NativeMethodInfoPtr_SameValues_Private_Boolean_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665137);
			BaseSlider<TValueType>.NativeMethodInfoPtr_UpdateDragElementPosition_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665138);
			BaseSlider<TValueType>.NativeMethodInfoPtr_ExecuteDefaultAction_Protected_Virtual_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665139);
			BaseSlider<TValueType>.NativeMethodInfoPtr_UpdateTextFieldVisibility_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665140);
			BaseSlider<TValueType>.NativeMethodInfoPtr_UpdateTextFieldValue_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665141);
			BaseSlider<TValueType>.NativeMethodInfoPtr_OnTextFieldFocusOut_Private_Void_FocusOutEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665142);
			BaseSlider<TValueType>.NativeMethodInfoPtr_OnTextFieldValueChange_Private_Void_ChangeEvent_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665143);
			BaseSlider<TValueType>.NativeMethodInfoPtr_UpdateMixedValueContent_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseSlider<TValueType>>.NativeClassPtr, 100665144);
		}

		// Token: 0x06000EB7 RID: 3767 RVA: 0x0004B18F File Offset: 0x0004938F
		public BaseSlider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06000EB8 RID: 3768 RVA: 0x0004B198 File Offset: 0x00049398
		// (set) Token: 0x06000EB9 RID: 3769 RVA: 0x0004B1CC File Offset: 0x000493CC
		public unsafe VisualElement field_Private_VisualElement_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseSlider<TValueType>.NativeFieldInfoPtr_field_Private_VisualElement_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseSlider<TValueType>.NativeFieldInfoPtr_field_Private_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x06000EBA RID: 3770 RVA: 0x0004B1F4 File Offset: 0x000493F4
		// (set) Token: 0x06000EBB RID: 3771 RVA: 0x0004B228 File Offset: 0x00049428
		public unsafe VisualElement field_Private_VisualElement_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseSlider<TValueType>.NativeFieldInfoPtr_field_Private_VisualElement_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseSlider<TValueType>.NativeFieldInfoPtr_field_Private_VisualElement_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x06000EBC RID: 3772 RVA: 0x0004B250 File Offset: 0x00049450
		// (set) Token: 0x06000EBD RID: 3773 RVA: 0x0004B284 File Offset: 0x00049484
		public unsafe VisualElement field_Private_VisualElement_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseSlider<TValueType>.NativeFieldInfoPtr_field_Private_VisualElement_2);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseSlider<TValueType>.NativeFieldInfoPtr_field_Private_VisualElement_2), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x06000EBE RID: 3774 RVA: 0x0004B2AC File Offset: 0x000494AC
		// (set) Token: 0x06000EBF RID: 3775 RVA: 0x0004B2E0 File Offset: 0x000494E0
		public unsafe TextField field_Private_TextField_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseSlider<TValueType>.NativeFieldInfoPtr_field_Private_TextField_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextField>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseSlider<TValueType>.NativeFieldInfoPtr_field_Private_TextField_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x06000EC0 RID: 3776 RVA: 0x0004B308 File Offset: 0x00049508
		// (set) Token: 0x06000EC1 RID: 3777 RVA: 0x0004B334 File Offset: 0x00049534
		public unsafe TValueType m_LowValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseSlider<TValueType>.NativeFieldInfoPtr_m_LowValue);
				return IL2CPP.PointerToValueGeneric<TValueType>(intPtr, true, false);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseSlider<TValueType>.NativeFieldInfoPtr_m_LowValue);
				Type typeFromHandle = typeof(TValueType);
				if (!typeFromHandle.IsValueType)
				{
					if (!string.Equals(typeFromHandle.FullName, "System.String"))
					{
						IntPtr intPtr4;
						IntPtr intPtr3 = (intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase));
						if (intPtr3 != 0)
						{
							intPtr4 = intPtr3;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
							{
								IntPtr intPtr5 = intPtr3;
								cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
								return;
							}
						}
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
					}
					else
					{
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
					}
				}
				else
				{
					*intPtr2 = value;
				}
			}
		}

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x06000EC2 RID: 3778 RVA: 0x0004B3F0 File Offset: 0x000495F0
		// (set) Token: 0x06000EC3 RID: 3779 RVA: 0x0004B41C File Offset: 0x0004961C
		public unsafe TValueType m_HighValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseSlider<TValueType>.NativeFieldInfoPtr_m_HighValue);
				return IL2CPP.PointerToValueGeneric<TValueType>(intPtr, true, false);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseSlider<TValueType>.NativeFieldInfoPtr_m_HighValue);
				Type typeFromHandle = typeof(TValueType);
				if (!typeFromHandle.IsValueType)
				{
					if (!string.Equals(typeFromHandle.FullName, "System.String"))
					{
						IntPtr intPtr4;
						IntPtr intPtr3 = (intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase));
						if (intPtr3 != 0)
						{
							intPtr4 = intPtr3;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
							{
								IntPtr intPtr5 = intPtr3;
								cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
								return;
							}
						}
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
					}
					else
					{
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
					}
				}
				else
				{
					*intPtr2 = value;
				}
			}
		}

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06000EC4 RID: 3780 RVA: 0x0004B4D8 File Offset: 0x000496D8
		// (set) Token: 0x06000EC5 RID: 3781 RVA: 0x0004B500 File Offset: 0x00049700
		public unsafe float m_PageSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseSlider<TValueType>.NativeFieldInfoPtr_m_PageSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseSlider<TValueType>.NativeFieldInfoPtr_m_PageSize)) = value;
			}
		}

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x06000EC6 RID: 3782 RVA: 0x0004B524 File Offset: 0x00049724
		// (set) Token: 0x06000EC7 RID: 3783 RVA: 0x0004B54C File Offset: 0x0004974C
		public unsafe bool m_ShowInputField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseSlider<TValueType>.NativeFieldInfoPtr_m_ShowInputField);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseSlider<TValueType>.NativeFieldInfoPtr_m_ShowInputField)) = value;
			}
		}

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06000EC8 RID: 3784 RVA: 0x0004B570 File Offset: 0x00049770
		// (set) Token: 0x06000EC9 RID: 3785 RVA: 0x0004B598 File Offset: 0x00049798
		public new unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseSlider<TValueType>.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseSlider<TValueType>.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06000ECA RID: 3786 RVA: 0x0004B5BC File Offset: 0x000497BC
		// (set) Token: 0x06000ECB RID: 3787 RVA: 0x0004B5F0 File Offset: 0x000497F0
		public unsafe ClampedDragger<TValueType> field_Private_ClampedDragger_1_TValueType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseSlider<TValueType>.NativeFieldInfoPtr_field_Private_ClampedDragger_1_TValueType_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ClampedDragger<TValueType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseSlider<TValueType>.NativeFieldInfoPtr_field_Private_ClampedDragger_1_TValueType_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06000ECC RID: 3788 RVA: 0x0004B618 File Offset: 0x00049818
		// (set) Token: 0x06000ECD RID: 3789 RVA: 0x0004B640 File Offset: 0x00049840
		public unsafe Rect m_DragElementStartPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseSlider<TValueType>.NativeFieldInfoPtr_m_DragElementStartPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseSlider<TValueType>.NativeFieldInfoPtr_m_DragElementStartPos)) = value;
			}
		}

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x06000ECE RID: 3790 RVA: 0x0004B664 File Offset: 0x00049864
		// (set) Token: 0x06000ECF RID: 3791 RVA: 0x0004B68C File Offset: 0x0004988C
		public unsafe SliderDirection m_Direction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseSlider<TValueType>.NativeFieldInfoPtr_m_Direction);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseSlider<TValueType>.NativeFieldInfoPtr_m_Direction)) = value;
			}
		}

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x06000ED0 RID: 3792 RVA: 0x0004B6B0 File Offset: 0x000498B0
		// (set) Token: 0x06000ED1 RID: 3793 RVA: 0x0004B6D8 File Offset: 0x000498D8
		public unsafe bool m_Inverted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseSlider<TValueType>.NativeFieldInfoPtr_m_Inverted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseSlider<TValueType>.NativeFieldInfoPtr_m_Inverted)) = value;
			}
		}

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x06000ED2 RID: 3794 RVA: 0x0004B6FC File Offset: 0x000498FC
		// (set) Token: 0x06000ED3 RID: 3795 RVA: 0x0004B71C File Offset: 0x0004991C
		public new unsafe static string ussClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseSlider<TValueType>.NativeFieldInfoPtr_ussClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseSlider<TValueType>.NativeFieldInfoPtr_ussClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06000ED4 RID: 3796 RVA: 0x0004B734 File Offset: 0x00049934
		// (set) Token: 0x06000ED5 RID: 3797 RVA: 0x0004B754 File Offset: 0x00049954
		public new unsafe static string labelUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseSlider<TValueType>.NativeFieldInfoPtr_labelUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseSlider<TValueType>.NativeFieldInfoPtr_labelUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06000ED6 RID: 3798 RVA: 0x0004B76C File Offset: 0x0004996C
		// (set) Token: 0x06000ED7 RID: 3799 RVA: 0x0004B78C File Offset: 0x0004998C
		public new unsafe static string inputUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseSlider<TValueType>.NativeFieldInfoPtr_inputUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseSlider<TValueType>.NativeFieldInfoPtr_inputUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x06000ED8 RID: 3800 RVA: 0x0004B7A4 File Offset: 0x000499A4
		// (set) Token: 0x06000ED9 RID: 3801 RVA: 0x0004B7C4 File Offset: 0x000499C4
		public unsafe static string horizontalVariantUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseSlider<TValueType>.NativeFieldInfoPtr_horizontalVariantUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseSlider<TValueType>.NativeFieldInfoPtr_horizontalVariantUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06000EDA RID: 3802 RVA: 0x0004B7DC File Offset: 0x000499DC
		// (set) Token: 0x06000EDB RID: 3803 RVA: 0x0004B7FC File Offset: 0x000499FC
		public unsafe static string verticalVariantUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseSlider<TValueType>.NativeFieldInfoPtr_verticalVariantUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseSlider<TValueType>.NativeFieldInfoPtr_verticalVariantUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06000EDC RID: 3804 RVA: 0x0004B814 File Offset: 0x00049A14
		// (set) Token: 0x06000EDD RID: 3805 RVA: 0x0004B834 File Offset: 0x00049A34
		public unsafe static string dragContainerUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseSlider<TValueType>.NativeFieldInfoPtr_dragContainerUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseSlider<TValueType>.NativeFieldInfoPtr_dragContainerUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06000EDE RID: 3806 RVA: 0x0004B84C File Offset: 0x00049A4C
		// (set) Token: 0x06000EDF RID: 3807 RVA: 0x0004B86C File Offset: 0x00049A6C
		public unsafe static string trackerUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseSlider<TValueType>.NativeFieldInfoPtr_trackerUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseSlider<TValueType>.NativeFieldInfoPtr_trackerUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06000EE0 RID: 3808 RVA: 0x0004B884 File Offset: 0x00049A84
		// (set) Token: 0x06000EE1 RID: 3809 RVA: 0x0004B8A4 File Offset: 0x00049AA4
		public unsafe static string draggerUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseSlider<TValueType>.NativeFieldInfoPtr_draggerUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseSlider<TValueType>.NativeFieldInfoPtr_draggerUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06000EE2 RID: 3810 RVA: 0x0004B8BC File Offset: 0x00049ABC
		// (set) Token: 0x06000EE3 RID: 3811 RVA: 0x0004B8DC File Offset: 0x00049ADC
		public unsafe static string draggerBorderUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseSlider<TValueType>.NativeFieldInfoPtr_draggerBorderUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseSlider<TValueType>.NativeFieldInfoPtr_draggerBorderUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x06000EE4 RID: 3812 RVA: 0x0004B8F4 File Offset: 0x00049AF4
		// (set) Token: 0x06000EE5 RID: 3813 RVA: 0x0004B914 File Offset: 0x00049B14
		public unsafe static string textFieldClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseSlider<TValueType>.NativeFieldInfoPtr_textFieldClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseSlider<TValueType>.NativeFieldInfoPtr_textFieldClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000A7A RID: 2682
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_VisualElement_0;

		// Token: 0x04000A7B RID: 2683
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_VisualElement_1;

		// Token: 0x04000A7C RID: 2684
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_VisualElement_2;

		// Token: 0x04000A7D RID: 2685
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_TextField_0;

		// Token: 0x04000A7E RID: 2686
		private static readonly IntPtr NativeFieldInfoPtr_m_LowValue;

		// Token: 0x04000A7F RID: 2687
		private static readonly IntPtr NativeFieldInfoPtr_m_HighValue;

		// Token: 0x04000A80 RID: 2688
		private static readonly IntPtr NativeFieldInfoPtr_m_PageSize;

		// Token: 0x04000A81 RID: 2689
		private static readonly IntPtr NativeFieldInfoPtr_m_ShowInputField;

		// Token: 0x04000A82 RID: 2690
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04000A83 RID: 2691
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ClampedDragger_1_TValueType_0;

		// Token: 0x04000A84 RID: 2692
		private static readonly IntPtr NativeFieldInfoPtr_m_DragElementStartPos;

		// Token: 0x04000A85 RID: 2693
		private static readonly IntPtr NativeFieldInfoPtr_m_Direction;

		// Token: 0x04000A86 RID: 2694
		private static readonly IntPtr NativeFieldInfoPtr_m_Inverted;

		// Token: 0x04000A87 RID: 2695
		private static readonly IntPtr NativeFieldInfoPtr_ussClassName;

		// Token: 0x04000A88 RID: 2696
		private static readonly IntPtr NativeFieldInfoPtr_labelUssClassName;

		// Token: 0x04000A89 RID: 2697
		private static readonly IntPtr NativeFieldInfoPtr_inputUssClassName;

		// Token: 0x04000A8A RID: 2698
		private static readonly IntPtr NativeFieldInfoPtr_horizontalVariantUssClassName;

		// Token: 0x04000A8B RID: 2699
		private static readonly IntPtr NativeFieldInfoPtr_verticalVariantUssClassName;

		// Token: 0x04000A8C RID: 2700
		private static readonly IntPtr NativeFieldInfoPtr_dragContainerUssClassName;

		// Token: 0x04000A8D RID: 2701
		private static readonly IntPtr NativeFieldInfoPtr_trackerUssClassName;

		// Token: 0x04000A8E RID: 2702
		private static readonly IntPtr NativeFieldInfoPtr_draggerUssClassName;

		// Token: 0x04000A8F RID: 2703
		private static readonly IntPtr NativeFieldInfoPtr_draggerBorderUssClassName;

		// Token: 0x04000A90 RID: 2704
		private static readonly IntPtr NativeFieldInfoPtr_textFieldClassName;

		// Token: 0x04000A91 RID: 2705
		private static readonly IntPtr NativeMethodInfoPtr_get_dragContainer_Internal_get_VisualElement_0;

		// Token: 0x04000A92 RID: 2706
		private static readonly IntPtr NativeMethodInfoPtr_set_dragContainer_Private_set_Void_VisualElement_0;

		// Token: 0x04000A93 RID: 2707
		private static readonly IntPtr NativeMethodInfoPtr_get_dragElement_Internal_get_VisualElement_0;

		// Token: 0x04000A94 RID: 2708
		private static readonly IntPtr NativeMethodInfoPtr_set_dragElement_Private_set_Void_VisualElement_0;

		// Token: 0x04000A95 RID: 2709
		private static readonly IntPtr NativeMethodInfoPtr_get_dragBorderElement_Internal_get_VisualElement_0;

		// Token: 0x04000A96 RID: 2710
		private static readonly IntPtr NativeMethodInfoPtr_set_dragBorderElement_Private_set_Void_VisualElement_0;

		// Token: 0x04000A97 RID: 2711
		private static readonly IntPtr NativeMethodInfoPtr_get_inputTextField_Internal_get_TextField_0;

		// Token: 0x04000A98 RID: 2712
		private static readonly IntPtr NativeMethodInfoPtr_set_inputTextField_Private_set_Void_TextField_0;

		// Token: 0x04000A99 RID: 2713
		private static readonly IntPtr NativeMethodInfoPtr_get_lowValue_Public_get_TValueType_0;

		// Token: 0x04000A9A RID: 2714
		private static readonly IntPtr NativeMethodInfoPtr_set_lowValue_Public_set_Void_TValueType_0;

		// Token: 0x04000A9B RID: 2715
		private static readonly IntPtr NativeMethodInfoPtr_get_highValue_Public_get_TValueType_0;

		// Token: 0x04000A9C RID: 2716
		private static readonly IntPtr NativeMethodInfoPtr_set_highValue_Public_set_Void_TValueType_0;

		// Token: 0x04000A9D RID: 2717
		private static readonly IntPtr NativeMethodInfoPtr_SetHighValueWithoutNotify_Internal_Void_TValueType_0;

		// Token: 0x04000A9E RID: 2718
		private static readonly IntPtr NativeMethodInfoPtr_get_pageSize_Public_Virtual_New_get_Single_0;

		// Token: 0x04000A9F RID: 2719
		private static readonly IntPtr NativeMethodInfoPtr_set_pageSize_Public_Virtual_New_set_Void_Single_0;

		// Token: 0x04000AA0 RID: 2720
		private static readonly IntPtr NativeMethodInfoPtr_get_showInputField_Public_Virtual_New_get_Boolean_0;

		// Token: 0x04000AA1 RID: 2721
		private static readonly IntPtr NativeMethodInfoPtr_set_showInputField_Public_Virtual_New_set_Void_Boolean_0;

		// Token: 0x04000AA2 RID: 2722
		private static readonly IntPtr NativeMethodInfoPtr_get_clamped_Internal_get_Boolean_0;

		// Token: 0x04000AA3 RID: 2723
		private static readonly IntPtr NativeMethodInfoPtr_set_clamped_Internal_set_Void_Boolean_0;

		// Token: 0x04000AA4 RID: 2724
		private static readonly IntPtr NativeMethodInfoPtr_get_clampedDragger_Internal_get_ClampedDragger_1_TValueType_0;

		// Token: 0x04000AA5 RID: 2725
		private static readonly IntPtr NativeMethodInfoPtr_set_clampedDragger_Private_set_Void_ClampedDragger_1_TValueType_0;

		// Token: 0x04000AA6 RID: 2726
		private static readonly IntPtr NativeMethodInfoPtr_Clamp_Private_TValueType_TValueType_TValueType_TValueType_0;

		// Token: 0x04000AA7 RID: 2727
		private static readonly IntPtr NativeMethodInfoPtr_GetClampedValue_Private_TValueType_TValueType_0;

		// Token: 0x04000AA8 RID: 2728
		private static readonly IntPtr NativeMethodInfoPtr_get_value_Public_Virtual_get_TValueType_0;

		// Token: 0x04000AA9 RID: 2729
		private static readonly IntPtr NativeMethodInfoPtr_set_value_Public_Virtual_set_Void_TValueType_0;

		// Token: 0x04000AAA RID: 2730
		private static readonly IntPtr NativeMethodInfoPtr_SetValueWithoutNotify_Public_Virtual_Void_TValueType_0;

		// Token: 0x04000AAB RID: 2731
		private static readonly IntPtr NativeMethodInfoPtr_get_direction_Public_get_SliderDirection_0;

		// Token: 0x04000AAC RID: 2732
		private static readonly IntPtr NativeMethodInfoPtr_set_direction_Public_set_Void_SliderDirection_0;

		// Token: 0x04000AAD RID: 2733
		private static readonly IntPtr NativeMethodInfoPtr_get_inverted_Public_get_Boolean_0;

		// Token: 0x04000AAE RID: 2734
		private static readonly IntPtr NativeMethodInfoPtr_set_inverted_Public_set_Void_Boolean_0;

		// Token: 0x04000AAF RID: 2735
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_TValueType_TValueType_SliderDirection_Single_0;

		// Token: 0x04000AB0 RID: 2736
		private static readonly IntPtr NativeMethodInfoPtr_GetClosestPowerOfTen_Protected_Static_Single_Single_0;

		// Token: 0x04000AB1 RID: 2737
		private static readonly IntPtr NativeMethodInfoPtr_RoundToMultipleOf_Protected_Static_Single_Single_Single_0;

		// Token: 0x04000AB2 RID: 2738
		private static readonly IntPtr NativeMethodInfoPtr_ClampValue_Private_Void_0;

		// Token: 0x04000AB3 RID: 2739
		private static readonly IntPtr NativeMethodInfoPtr_SliderLerpUnclamped_Internal_Abstract_Virtual_New_TValueType_TValueType_TValueType_Single_0;

		// Token: 0x04000AB4 RID: 2740
		private static readonly IntPtr NativeMethodInfoPtr_SliderNormalizeValue_Internal_Abstract_Virtual_New_Single_TValueType_TValueType_TValueType_0;

		// Token: 0x04000AB5 RID: 2741
		private static readonly IntPtr NativeMethodInfoPtr_ParseStringToValue_Internal_Abstract_Virtual_New_TValueType_String_0;

		// Token: 0x04000AB6 RID: 2742
		private static readonly IntPtr NativeMethodInfoPtr_ComputeValueFromKey_Internal_Abstract_Virtual_New_Void_SliderKey_TValueType_Boolean_0;

		// Token: 0x04000AB7 RID: 2743
		private static readonly IntPtr NativeMethodInfoPtr_SliderLerpDirectionalUnclamped_Private_TValueType_TValueType_TValueType_Single_0;

		// Token: 0x04000AB8 RID: 2744
		private static readonly IntPtr NativeMethodInfoPtr_SetSliderValueFromDrag_Private_Void_0;

		// Token: 0x04000AB9 RID: 2745
		private static readonly IntPtr NativeMethodInfoPtr_ComputeValueAndDirectionFromDrag_Private_Void_Single_Single_Single_0;

		// Token: 0x04000ABA RID: 2746
		private static readonly IntPtr NativeMethodInfoPtr_SetSliderValueFromClick_Private_Void_0;

		// Token: 0x04000ABB RID: 2747
		private static readonly IntPtr NativeMethodInfoPtr_OnKeyDown_Private_Void_KeyDownEvent_0;

		// Token: 0x04000ABC RID: 2748
		private static readonly IntPtr NativeMethodInfoPtr_ComputeValueAndDirectionFromClick_Internal_Virtual_New_Void_Single_Single_Single_Single_0;

		// Token: 0x04000ABD RID: 2749
		private static readonly IntPtr NativeMethodInfoPtr_AdjustDragElement_Public_Void_Single_0;

		// Token: 0x04000ABE RID: 2750
		private static readonly IntPtr NativeMethodInfoPtr_UpdateDragElementPosition_Private_Void_GeometryChangedEvent_0;

		// Token: 0x04000ABF RID: 2751
		private static readonly IntPtr NativeMethodInfoPtr_OnViewDataReady_Internal_Virtual_Void_0;

		// Token: 0x04000AC0 RID: 2752
		private static readonly IntPtr NativeMethodInfoPtr_SameValues_Private_Boolean_Single_Single_Single_0;

		// Token: 0x04000AC1 RID: 2753
		private static readonly IntPtr NativeMethodInfoPtr_UpdateDragElementPosition_Private_Void_0;

		// Token: 0x04000AC2 RID: 2754
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteDefaultAction_Protected_Virtual_Void_EventBase_0;

		// Token: 0x04000AC3 RID: 2755
		private static readonly IntPtr NativeMethodInfoPtr_UpdateTextFieldVisibility_Private_Void_0;

		// Token: 0x04000AC4 RID: 2756
		private static readonly IntPtr NativeMethodInfoPtr_UpdateTextFieldValue_Private_Void_0;

		// Token: 0x04000AC5 RID: 2757
		private static readonly IntPtr NativeMethodInfoPtr_OnTextFieldFocusOut_Private_Void_FocusOutEvent_0;

		// Token: 0x04000AC6 RID: 2758
		private static readonly IntPtr NativeMethodInfoPtr_OnTextFieldValueChange_Private_Void_ChangeEvent_1_String_0;

		// Token: 0x04000AC7 RID: 2759
		private static readonly IntPtr NativeMethodInfoPtr_UpdateMixedValueContent_Protected_Virtual_Void_0;

		// Token: 0x02000122 RID: 290
		public enum SliderKey
		{
			// Token: 0x04000AC9 RID: 2761
			None,
			// Token: 0x04000ACA RID: 2762
			Lowest,
			// Token: 0x04000ACB RID: 2763
			LowerPage,
			// Token: 0x04000ACC RID: 2764
			Lower,
			// Token: 0x04000ACD RID: 2765
			Higher,
			// Token: 0x04000ACE RID: 2766
			HigherPage,
			// Token: 0x04000ACF RID: 2767
			Highest
		}
	}
}
