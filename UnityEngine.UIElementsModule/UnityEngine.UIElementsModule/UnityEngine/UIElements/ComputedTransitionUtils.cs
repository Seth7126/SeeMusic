using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using UnityEngine.UIElements.StyleSheets;

namespace UnityEngine.UIElements
{
	// Token: 0x02000267 RID: 615
	public static class ComputedTransitionUtils : Object
	{
		// Token: 0x06002059 RID: 8281 RVA: 0x00098AC0 File Offset: 0x00096CC0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 658535, RefRangeEnd = 658540, XrefRangeStart = 658504, XrefRangeEnd = 658535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UpdateComputedTransitions(ref ComputedStyle computedStyle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(computedStyle);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedTransitionUtils.NativeMethodInfoPtr_UpdateComputedTransitions_Internal_Static_Void_byref_ComputedStyle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600205A RID: 8282 RVA: 0x00098B0C File Offset: 0x00096D0C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 658544, RefRangeEnd = 658545, XrefRangeStart = 658540, XrefRangeEnd = 658544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasTransitionProperty(this ComputedStyle computedStyle, UnityEngine.UIElements.StyleSheets.StylePropertyId id)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(computedStyle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedTransitionUtils.NativeMethodInfoPtr_HasTransitionProperty_Internal_Static_Boolean_byref_ComputedStyle_StylePropertyId_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600205B RID: 8283 RVA: 0x00098B78 File Offset: 0x00096D78
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 658549, RefRangeEnd = 658552, XrefRangeStart = 658545, XrefRangeEnd = 658549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetTransitionProperty(this ComputedStyle computedStyle, UnityEngine.UIElements.StyleSheets.StylePropertyId id, out ComputedTransitionProperty result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(computedStyle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ComputedTransitionUtils.NativeMethodInfoPtr_GetTransitionProperty_Internal_Static_Boolean_byref_ComputedStyle_StylePropertyId_byref_ComputedTransitionProperty_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			result = ((intPtr4 == 0) ? null : new ComputedTransitionProperty(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600205C RID: 8284 RVA: 0x00098C14 File Offset: 0x00096E14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 658552, XrefRangeEnd = 658579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<ComputedTransitionProperty> GetOrComputeTransitionPropertyData(ref ComputedStyle computedStyle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(computedStyle);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedTransitionUtils.NativeMethodInfoPtr_GetOrComputeTransitionPropertyData_Private_Static_Il2CppReferenceArray_1_ComputedTransitionProperty_byref_ComputedStyle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ComputedTransitionProperty>>(intPtr3) : null;
			}
		}

		// Token: 0x0600205D RID: 8285 RVA: 0x00098C74 File Offset: 0x00096E74
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 658638, RefRangeEnd = 658640, XrefRangeStart = 658579, XrefRangeEnd = 658638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetTransitionHashCode(ref ComputedStyle cs)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(cs);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedTransitionUtils.NativeMethodInfoPtr_GetTransitionHashCode_Private_Static_Int32_byref_ComputedStyle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600205E RID: 8286 RVA: 0x00098CD0 File Offset: 0x00096ED0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 658664, RefRangeEnd = 658666, XrefRangeStart = 658640, XrefRangeEnd = 658664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SameTransitionProperty(ref ComputedStyle x, ref ComputedStyle y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(x);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(y);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedTransitionUtils.NativeMethodInfoPtr_SameTransitionProperty_Internal_Static_Boolean_byref_ComputedStyle_byref_ComputedStyle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600205F RID: 8287 RVA: 0x00098D44 File Offset: 0x00096F44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 658666, XrefRangeEnd = 658673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SameTransitionProperty(List<StylePropertyName> a, List<StylePropertyName> b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(b);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedTransitionUtils.NativeMethodInfoPtr_SameTransitionProperty_Private_Static_Boolean_List_1_StylePropertyName_List_1_StylePropertyName_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002060 RID: 8288 RVA: 0x00098DB4 File Offset: 0x00096FB4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 658680, RefRangeEnd = 658682, XrefRangeStart = 658673, XrefRangeEnd = 658680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SameTransitionProperty(List<TimeValue> a, List<TimeValue> b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(b);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedTransitionUtils.NativeMethodInfoPtr_SameTransitionProperty_Private_Static_Boolean_List_1_TimeValue_List_1_TimeValue_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002061 RID: 8289 RVA: 0x00098E24 File Offset: 0x00097024
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 658716, RefRangeEnd = 658718, XrefRangeStart = 658682, XrefRangeEnd = 658716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ComputeTransitionPropertyData(ref ComputedStyle computedStyle, List<ComputedTransitionProperty> outData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(computedStyle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(outData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedTransitionUtils.NativeMethodInfoPtr_ComputeTransitionPropertyData_Private_Static_Void_byref_ComputedStyle_List_1_ComputedTransitionProperty_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002062 RID: 8290 RVA: 0x00098E88 File Offset: 0x00097088
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 658718, RefRangeEnd = 658719, XrefRangeStart = 658718, XrefRangeEnd = 658718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T GetWrappingTransitionData<T>(List<T> list, int i, T defaultValue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = defaultValue;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref defaultValue;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ComputedTransitionUtils.MethodInfoStoreGeneric_GetWrappingTransitionData_Private_Static_T_List_1_T_Int32_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return IL2CPP.PointerToValueGeneric<T>(intPtr2, false, true);
		}

		// Token: 0x06002063 RID: 8291 RVA: 0x00098F48 File Offset: 0x00097148
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 658719, XrefRangeEnd = 658720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ConvertTransitionTime(TimeValue time)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedTransitionUtils.NativeMethodInfoPtr_ConvertTransitionTime_Private_Static_Int32_TimeValue_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002064 RID: 8292 RVA: 0x00098F9C File Offset: 0x0009719C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 659021, RefRangeEnd = 659022, XrefRangeStart = 658720, XrefRangeEnd = 659021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Func<float, float> ConvertTransitionFunction(EasingMode mode)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedTransitionUtils.NativeMethodInfoPtr_ConvertTransitionFunction_Private_Static_Func_2_Single_Single_EasingMode_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<float, float>>(intPtr3) : null;
			}
		}

		// Token: 0x06002065 RID: 8293 RVA: 0x00098FF8 File Offset: 0x000971F8
		// Note: this type is marked as 'beforefieldinit'.
		static ComputedTransitionUtils()
		{
			Il2CppClassPointerStore<ComputedTransitionUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "ComputedTransitionUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ComputedTransitionUtils>.NativeClassPtr);
			ComputedTransitionUtils.NativeFieldInfoPtr_s_ComputedTransitionsBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedTransitionUtils>.NativeClassPtr, "s_ComputedTransitionsBuffer");
			ComputedTransitionUtils.NativeMethodInfoPtr_UpdateComputedTransitions_Internal_Static_Void_byref_ComputedStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedTransitionUtils>.NativeClassPtr, 100667068);
			ComputedTransitionUtils.NativeMethodInfoPtr_HasTransitionProperty_Internal_Static_Boolean_byref_ComputedStyle_StylePropertyId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedTransitionUtils>.NativeClassPtr, 100667069);
			ComputedTransitionUtils.NativeMethodInfoPtr_GetTransitionProperty_Internal_Static_Boolean_byref_ComputedStyle_StylePropertyId_byref_ComputedTransitionProperty_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedTransitionUtils>.NativeClassPtr, 100667070);
			ComputedTransitionUtils.NativeMethodInfoPtr_GetOrComputeTransitionPropertyData_Private_Static_Il2CppReferenceArray_1_ComputedTransitionProperty_byref_ComputedStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedTransitionUtils>.NativeClassPtr, 100667071);
			ComputedTransitionUtils.NativeMethodInfoPtr_GetTransitionHashCode_Private_Static_Int32_byref_ComputedStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedTransitionUtils>.NativeClassPtr, 100667072);
			ComputedTransitionUtils.NativeMethodInfoPtr_SameTransitionProperty_Internal_Static_Boolean_byref_ComputedStyle_byref_ComputedStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedTransitionUtils>.NativeClassPtr, 100667073);
			ComputedTransitionUtils.NativeMethodInfoPtr_SameTransitionProperty_Private_Static_Boolean_List_1_StylePropertyName_List_1_StylePropertyName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedTransitionUtils>.NativeClassPtr, 100667074);
			ComputedTransitionUtils.NativeMethodInfoPtr_SameTransitionProperty_Private_Static_Boolean_List_1_TimeValue_List_1_TimeValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedTransitionUtils>.NativeClassPtr, 100667075);
			ComputedTransitionUtils.NativeMethodInfoPtr_ComputeTransitionPropertyData_Private_Static_Void_byref_ComputedStyle_List_1_ComputedTransitionProperty_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedTransitionUtils>.NativeClassPtr, 100667076);
			ComputedTransitionUtils.NativeMethodInfoPtr_GetWrappingTransitionData_Private_Static_T_List_1_T_Int32_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedTransitionUtils>.NativeClassPtr, 100667077);
			ComputedTransitionUtils.NativeMethodInfoPtr_ConvertTransitionTime_Private_Static_Int32_TimeValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedTransitionUtils>.NativeClassPtr, 100667078);
			ComputedTransitionUtils.NativeMethodInfoPtr_ConvertTransitionFunction_Private_Static_Func_2_Single_Single_EasingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedTransitionUtils>.NativeClassPtr, 100667079);
		}

		// Token: 0x06002066 RID: 8294 RVA: 0x000022B4 File Offset: 0x000004B4
		public ComputedTransitionUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000A00 RID: 2560
		// (get) Token: 0x06002067 RID: 8295 RVA: 0x0009912C File Offset: 0x0009732C
		// (set) Token: 0x06002068 RID: 8296 RVA: 0x00099157 File Offset: 0x00097357
		public unsafe static List<ComputedTransitionProperty> s_ComputedTransitionsBuffer
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ComputedTransitionUtils.NativeFieldInfoPtr_s_ComputedTransitionsBuffer, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ComputedTransitionProperty>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ComputedTransitionUtils.NativeFieldInfoPtr_s_ComputedTransitionsBuffer, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001652 RID: 5714
		private static readonly IntPtr NativeFieldInfoPtr_s_ComputedTransitionsBuffer;

		// Token: 0x04001653 RID: 5715
		private static readonly IntPtr NativeMethodInfoPtr_UpdateComputedTransitions_Internal_Static_Void_byref_ComputedStyle_0;

		// Token: 0x04001654 RID: 5716
		private static readonly IntPtr NativeMethodInfoPtr_HasTransitionProperty_Internal_Static_Boolean_byref_ComputedStyle_StylePropertyId_0;

		// Token: 0x04001655 RID: 5717
		private static readonly IntPtr NativeMethodInfoPtr_GetTransitionProperty_Internal_Static_Boolean_byref_ComputedStyle_StylePropertyId_byref_ComputedTransitionProperty_0;

		// Token: 0x04001656 RID: 5718
		private static readonly IntPtr NativeMethodInfoPtr_GetOrComputeTransitionPropertyData_Private_Static_Il2CppReferenceArray_1_ComputedTransitionProperty_byref_ComputedStyle_0;

		// Token: 0x04001657 RID: 5719
		private static readonly IntPtr NativeMethodInfoPtr_GetTransitionHashCode_Private_Static_Int32_byref_ComputedStyle_0;

		// Token: 0x04001658 RID: 5720
		private static readonly IntPtr NativeMethodInfoPtr_SameTransitionProperty_Internal_Static_Boolean_byref_ComputedStyle_byref_ComputedStyle_0;

		// Token: 0x04001659 RID: 5721
		private static readonly IntPtr NativeMethodInfoPtr_SameTransitionProperty_Private_Static_Boolean_List_1_StylePropertyName_List_1_StylePropertyName_0;

		// Token: 0x0400165A RID: 5722
		private static readonly IntPtr NativeMethodInfoPtr_SameTransitionProperty_Private_Static_Boolean_List_1_TimeValue_List_1_TimeValue_0;

		// Token: 0x0400165B RID: 5723
		private static readonly IntPtr NativeMethodInfoPtr_ComputeTransitionPropertyData_Private_Static_Void_byref_ComputedStyle_List_1_ComputedTransitionProperty_0;

		// Token: 0x0400165C RID: 5724
		private static readonly IntPtr NativeMethodInfoPtr_GetWrappingTransitionData_Private_Static_T_List_1_T_Int32_T_0;

		// Token: 0x0400165D RID: 5725
		private static readonly IntPtr NativeMethodInfoPtr_ConvertTransitionTime_Private_Static_Int32_TimeValue_0;

		// Token: 0x0400165E RID: 5726
		private static readonly IntPtr NativeMethodInfoPtr_ConvertTransitionFunction_Private_Static_Func_2_Single_Single_EasingMode_0;

		// Token: 0x02000268 RID: 616
		[ObfuscatedName("UnityEngine.UIElements.ComputedTransitionUtils/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique : Object
		{
			// Token: 0x06002069 RID: 8297 RVA: 0x0009916C File Offset: 0x0009736C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600206A RID: 8298 RVA: 0x000991B8 File Offset: 0x000973B8
			[CallerCount(0)]
			public unsafe float _ConvertTransitionFunction_b__12_0(float t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_0_Internal_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600206B RID: 8299 RVA: 0x0009921C File Offset: 0x0009741C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 658474, XrefRangeEnd = 658475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _ConvertTransitionFunction_b__12_1(float t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_1_Internal_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600206C RID: 8300 RVA: 0x00099280 File Offset: 0x00097480
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 658475, XrefRangeEnd = 658476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _ConvertTransitionFunction_b__12_2(float t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_2_Internal_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600206D RID: 8301 RVA: 0x000992E4 File Offset: 0x000974E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 658476, XrefRangeEnd = 658477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _ConvertTransitionFunction_b__12_3(float t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_3_Internal_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600206E RID: 8302 RVA: 0x00099348 File Offset: 0x00097548
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 658477, XrefRangeEnd = 658478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _ConvertTransitionFunction_b__12_4(float t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_4_Internal_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600206F RID: 8303 RVA: 0x000993AC File Offset: 0x000975AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 658478, XrefRangeEnd = 658479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _ConvertTransitionFunction_b__12_5(float t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_5_Internal_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002070 RID: 8304 RVA: 0x00099410 File Offset: 0x00097610
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 658479, XrefRangeEnd = 658480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _ConvertTransitionFunction_b__12_6(float t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_6_Internal_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002071 RID: 8305 RVA: 0x00099474 File Offset: 0x00097674
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 658480, XrefRangeEnd = 658481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _ConvertTransitionFunction_b__12_7(float t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_7_Internal_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002072 RID: 8306 RVA: 0x000994D8 File Offset: 0x000976D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 658481, XrefRangeEnd = 658482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _ConvertTransitionFunction_b__12_8(float t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_8_Internal_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002073 RID: 8307 RVA: 0x0009953C File Offset: 0x0009773C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 658482, XrefRangeEnd = 658491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _ConvertTransitionFunction_b__12_9(float t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_9_Internal_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002074 RID: 8308 RVA: 0x000995A0 File Offset: 0x000977A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 658491, XrefRangeEnd = 658492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _ConvertTransitionFunction_b__12_10(float t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_10_Internal_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002075 RID: 8309 RVA: 0x00099604 File Offset: 0x00097804
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 658492, XrefRangeEnd = 658493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _ConvertTransitionFunction_b__12_11(float t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_11_Internal_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002076 RID: 8310 RVA: 0x00099668 File Offset: 0x00097868
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 658493, XrefRangeEnd = 658494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _ConvertTransitionFunction_b__12_12(float t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_12_Internal_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002077 RID: 8311 RVA: 0x000996CC File Offset: 0x000978CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 658494, XrefRangeEnd = 658495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _ConvertTransitionFunction_b__12_13(float t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_13_Internal_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002078 RID: 8312 RVA: 0x00099730 File Offset: 0x00097930
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 658495, XrefRangeEnd = 658496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _ConvertTransitionFunction_b__12_14(float t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_14_Internal_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002079 RID: 8313 RVA: 0x00099794 File Offset: 0x00097994
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 658496, XrefRangeEnd = 658497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _ConvertTransitionFunction_b__12_15(float t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_15_Internal_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600207A RID: 8314 RVA: 0x000997F8 File Offset: 0x000979F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 658497, XrefRangeEnd = 658498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _ConvertTransitionFunction_b__12_16(float t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_16_Internal_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600207B RID: 8315 RVA: 0x0009985C File Offset: 0x00097A5C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 658498, XrefRangeEnd = 658499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _ConvertTransitionFunction_b__12_17(float t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_17_Internal_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600207C RID: 8316 RVA: 0x000998C0 File Offset: 0x00097AC0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 658499, XrefRangeEnd = 658500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _ConvertTransitionFunction_b__12_18(float t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_18_Internal_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600207D RID: 8317 RVA: 0x00099924 File Offset: 0x00097B24
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 658500, XrefRangeEnd = 658501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _ConvertTransitionFunction_b__12_19(float t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_19_Internal_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600207E RID: 8318 RVA: 0x00099988 File Offset: 0x00097B88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 658501, XrefRangeEnd = 658502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _ConvertTransitionFunction_b__12_20(float t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_20_Internal_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600207F RID: 8319 RVA: 0x000999EC File Offset: 0x00097BEC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 658502, XrefRangeEnd = 658503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _ConvertTransitionFunction_b__12_21(float t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_21_Internal_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002080 RID: 8320 RVA: 0x00099A50 File Offset: 0x00097C50
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 658503, XrefRangeEnd = 658504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _ConvertTransitionFunction_b__12_22(float t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_22_Internal_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002081 RID: 8321 RVA: 0x00099AB4 File Offset: 0x00097CB4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique()
			{
				Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ComputedTransitionUtils>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr);
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, "<>9");
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, "<>9__12_0");
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, "<>9__12_1");
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, "<>9__12_2");
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, "<>9__12_3");
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, "<>9__12_4");
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, "<>9__12_5");
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, "<>9__12_6");
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, "<>9__12_7");
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, "<>9__12_8");
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, "<>9__12_9");
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, "<>9__12_10");
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, "<>9__12_11");
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, "<>9__12_12");
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, "<>9__12_13");
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, "<>9__12_14");
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_15 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, "<>9__12_15");
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, "<>9__12_16");
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_17 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, "<>9__12_17");
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_18 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, "<>9__12_18");
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_19 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, "<>9__12_19");
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_20 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, "<>9__12_20");
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_21 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, "<>9__12_21");
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_22 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, "<>9__12_22");
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, 100667082);
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_0_Internal_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, 100667083);
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_1_Internal_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, 100667084);
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_2_Internal_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, 100667085);
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_3_Internal_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, 100667086);
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_4_Internal_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, 100667087);
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_5_Internal_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, 100667088);
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_6_Internal_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, 100667089);
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_7_Internal_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, 100667090);
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_8_Internal_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, 100667091);
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_9_Internal_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, 100667092);
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_10_Internal_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, 100667093);
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_11_Internal_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, 100667094);
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_12_Internal_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, 100667095);
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_13_Internal_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, 100667096);
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_14_Internal_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, 100667097);
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_15_Internal_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, 100667098);
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_16_Internal_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, 100667099);
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_17_Internal_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, 100667100);
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_18_Internal_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, 100667101);
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_19_Internal_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, 100667102);
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_20_Internal_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, 100667103);
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_21_Internal_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, 100667104);
				ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeMethodInfoPtr__ConvertTransitionFunction_b__12_22_Internal_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>.NativeClassPtr, 100667105);
			}

			// Token: 0x06002082 RID: 8322 RVA: 0x000022B4 File Offset: 0x000004B4
			public ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000A01 RID: 2561
			// (get) Token: 0x06002083 RID: 8323 RVA: 0x00099EA0 File Offset: 0x000980A0
			// (set) Token: 0x06002084 RID: 8324 RVA: 0x00099ECB File Offset: 0x000980CB
			public unsafe static ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A02 RID: 2562
			// (get) Token: 0x06002085 RID: 8325 RVA: 0x00099EE0 File Offset: 0x000980E0
			// (set) Token: 0x06002086 RID: 8326 RVA: 0x00099F0B File Offset: 0x0009810B
			public unsafe static Func<float, float> __9__12_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A03 RID: 2563
			// (get) Token: 0x06002087 RID: 8327 RVA: 0x00099F20 File Offset: 0x00098120
			// (set) Token: 0x06002088 RID: 8328 RVA: 0x00099F4B File Offset: 0x0009814B
			public unsafe static Func<float, float> __9__12_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A04 RID: 2564
			// (get) Token: 0x06002089 RID: 8329 RVA: 0x00099F60 File Offset: 0x00098160
			// (set) Token: 0x0600208A RID: 8330 RVA: 0x00099F8B File Offset: 0x0009818B
			public unsafe static Func<float, float> __9__12_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A05 RID: 2565
			// (get) Token: 0x0600208B RID: 8331 RVA: 0x00099FA0 File Offset: 0x000981A0
			// (set) Token: 0x0600208C RID: 8332 RVA: 0x00099FCB File Offset: 0x000981CB
			public unsafe static Func<float, float> __9__12_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A06 RID: 2566
			// (get) Token: 0x0600208D RID: 8333 RVA: 0x00099FE0 File Offset: 0x000981E0
			// (set) Token: 0x0600208E RID: 8334 RVA: 0x0009A00B File Offset: 0x0009820B
			public unsafe static Func<float, float> __9__12_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A07 RID: 2567
			// (get) Token: 0x0600208F RID: 8335 RVA: 0x0009A020 File Offset: 0x00098220
			// (set) Token: 0x06002090 RID: 8336 RVA: 0x0009A04B File Offset: 0x0009824B
			public unsafe static Func<float, float> __9__12_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A08 RID: 2568
			// (get) Token: 0x06002091 RID: 8337 RVA: 0x0009A060 File Offset: 0x00098260
			// (set) Token: 0x06002092 RID: 8338 RVA: 0x0009A08B File Offset: 0x0009828B
			public unsafe static Func<float, float> __9__12_6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A09 RID: 2569
			// (get) Token: 0x06002093 RID: 8339 RVA: 0x0009A0A0 File Offset: 0x000982A0
			// (set) Token: 0x06002094 RID: 8340 RVA: 0x0009A0CB File Offset: 0x000982CB
			public unsafe static Func<float, float> __9__12_7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A0A RID: 2570
			// (get) Token: 0x06002095 RID: 8341 RVA: 0x0009A0E0 File Offset: 0x000982E0
			// (set) Token: 0x06002096 RID: 8342 RVA: 0x0009A10B File Offset: 0x0009830B
			public unsafe static Func<float, float> __9__12_8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A0B RID: 2571
			// (get) Token: 0x06002097 RID: 8343 RVA: 0x0009A120 File Offset: 0x00098320
			// (set) Token: 0x06002098 RID: 8344 RVA: 0x0009A14B File Offset: 0x0009834B
			public unsafe static Func<float, float> __9__12_9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A0C RID: 2572
			// (get) Token: 0x06002099 RID: 8345 RVA: 0x0009A160 File Offset: 0x00098360
			// (set) Token: 0x0600209A RID: 8346 RVA: 0x0009A18B File Offset: 0x0009838B
			public unsafe static Func<float, float> __9__12_10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A0D RID: 2573
			// (get) Token: 0x0600209B RID: 8347 RVA: 0x0009A1A0 File Offset: 0x000983A0
			// (set) Token: 0x0600209C RID: 8348 RVA: 0x0009A1CB File Offset: 0x000983CB
			public unsafe static Func<float, float> __9__12_11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A0E RID: 2574
			// (get) Token: 0x0600209D RID: 8349 RVA: 0x0009A1E0 File Offset: 0x000983E0
			// (set) Token: 0x0600209E RID: 8350 RVA: 0x0009A20B File Offset: 0x0009840B
			public unsafe static Func<float, float> __9__12_12
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_12, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_12, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A0F RID: 2575
			// (get) Token: 0x0600209F RID: 8351 RVA: 0x0009A220 File Offset: 0x00098420
			// (set) Token: 0x060020A0 RID: 8352 RVA: 0x0009A24B File Offset: 0x0009844B
			public unsafe static Func<float, float> __9__12_13
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_13, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_13, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A10 RID: 2576
			// (get) Token: 0x060020A1 RID: 8353 RVA: 0x0009A260 File Offset: 0x00098460
			// (set) Token: 0x060020A2 RID: 8354 RVA: 0x0009A28B File Offset: 0x0009848B
			public unsafe static Func<float, float> __9__12_14
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_14, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_14, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A11 RID: 2577
			// (get) Token: 0x060020A3 RID: 8355 RVA: 0x0009A2A0 File Offset: 0x000984A0
			// (set) Token: 0x060020A4 RID: 8356 RVA: 0x0009A2CB File Offset: 0x000984CB
			public unsafe static Func<float, float> __9__12_15
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_15, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_15, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A12 RID: 2578
			// (get) Token: 0x060020A5 RID: 8357 RVA: 0x0009A2E0 File Offset: 0x000984E0
			// (set) Token: 0x060020A6 RID: 8358 RVA: 0x0009A30B File Offset: 0x0009850B
			public unsafe static Func<float, float> __9__12_16
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_16, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_16, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A13 RID: 2579
			// (get) Token: 0x060020A7 RID: 8359 RVA: 0x0009A320 File Offset: 0x00098520
			// (set) Token: 0x060020A8 RID: 8360 RVA: 0x0009A34B File Offset: 0x0009854B
			public unsafe static Func<float, float> __9__12_17
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_17, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_17, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A14 RID: 2580
			// (get) Token: 0x060020A9 RID: 8361 RVA: 0x0009A360 File Offset: 0x00098560
			// (set) Token: 0x060020AA RID: 8362 RVA: 0x0009A38B File Offset: 0x0009858B
			public unsafe static Func<float, float> __9__12_18
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_18, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_18, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A15 RID: 2581
			// (get) Token: 0x060020AB RID: 8363 RVA: 0x0009A3A0 File Offset: 0x000985A0
			// (set) Token: 0x060020AC RID: 8364 RVA: 0x0009A3CB File Offset: 0x000985CB
			public unsafe static Func<float, float> __9__12_19
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_19, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_19, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A16 RID: 2582
			// (get) Token: 0x060020AD RID: 8365 RVA: 0x0009A3E0 File Offset: 0x000985E0
			// (set) Token: 0x060020AE RID: 8366 RVA: 0x0009A40B File Offset: 0x0009860B
			public unsafe static Func<float, float> __9__12_20
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_20, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_20, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A17 RID: 2583
			// (get) Token: 0x060020AF RID: 8367 RVA: 0x0009A420 File Offset: 0x00098620
			// (set) Token: 0x060020B0 RID: 8368 RVA: 0x0009A44B File Offset: 0x0009864B
			public unsafe static Func<float, float> __9__12_21
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_21, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_21, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A18 RID: 2584
			// (get) Token: 0x060020B1 RID: 8369 RVA: 0x0009A460 File Offset: 0x00098660
			// (set) Token: 0x060020B2 RID: 8370 RVA: 0x0009A48B File Offset: 0x0009868B
			public unsafe static Func<float, float> __9__12_22
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_22, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ComputedTransitionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2SiSiFu2SiFu2Unique.NativeFieldInfoPtr___9__12_22, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400165F RID: 5727
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04001660 RID: 5728
			private static readonly IntPtr NativeFieldInfoPtr___9__12_0;

			// Token: 0x04001661 RID: 5729
			private static readonly IntPtr NativeFieldInfoPtr___9__12_1;

			// Token: 0x04001662 RID: 5730
			private static readonly IntPtr NativeFieldInfoPtr___9__12_2;

			// Token: 0x04001663 RID: 5731
			private static readonly IntPtr NativeFieldInfoPtr___9__12_3;

			// Token: 0x04001664 RID: 5732
			private static readonly IntPtr NativeFieldInfoPtr___9__12_4;

			// Token: 0x04001665 RID: 5733
			private static readonly IntPtr NativeFieldInfoPtr___9__12_5;

			// Token: 0x04001666 RID: 5734
			private static readonly IntPtr NativeFieldInfoPtr___9__12_6;

			// Token: 0x04001667 RID: 5735
			private static readonly IntPtr NativeFieldInfoPtr___9__12_7;

			// Token: 0x04001668 RID: 5736
			private static readonly IntPtr NativeFieldInfoPtr___9__12_8;

			// Token: 0x04001669 RID: 5737
			private static readonly IntPtr NativeFieldInfoPtr___9__12_9;

			// Token: 0x0400166A RID: 5738
			private static readonly IntPtr NativeFieldInfoPtr___9__12_10;

			// Token: 0x0400166B RID: 5739
			private static readonly IntPtr NativeFieldInfoPtr___9__12_11;

			// Token: 0x0400166C RID: 5740
			private static readonly IntPtr NativeFieldInfoPtr___9__12_12;

			// Token: 0x0400166D RID: 5741
			private static readonly IntPtr NativeFieldInfoPtr___9__12_13;

			// Token: 0x0400166E RID: 5742
			private static readonly IntPtr NativeFieldInfoPtr___9__12_14;

			// Token: 0x0400166F RID: 5743
			private static readonly IntPtr NativeFieldInfoPtr___9__12_15;

			// Token: 0x04001670 RID: 5744
			private static readonly IntPtr NativeFieldInfoPtr___9__12_16;

			// Token: 0x04001671 RID: 5745
			private static readonly IntPtr NativeFieldInfoPtr___9__12_17;

			// Token: 0x04001672 RID: 5746
			private static readonly IntPtr NativeFieldInfoPtr___9__12_18;

			// Token: 0x04001673 RID: 5747
			private static readonly IntPtr NativeFieldInfoPtr___9__12_19;

			// Token: 0x04001674 RID: 5748
			private static readonly IntPtr NativeFieldInfoPtr___9__12_20;

			// Token: 0x04001675 RID: 5749
			private static readonly IntPtr NativeFieldInfoPtr___9__12_21;

			// Token: 0x04001676 RID: 5750
			private static readonly IntPtr NativeFieldInfoPtr___9__12_22;

			// Token: 0x04001677 RID: 5751
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001678 RID: 5752
			private static readonly IntPtr NativeMethodInfoPtr__ConvertTransitionFunction_b__12_0_Internal_Single_Single_0;

			// Token: 0x04001679 RID: 5753
			private static readonly IntPtr NativeMethodInfoPtr__ConvertTransitionFunction_b__12_1_Internal_Single_Single_0;

			// Token: 0x0400167A RID: 5754
			private static readonly IntPtr NativeMethodInfoPtr__ConvertTransitionFunction_b__12_2_Internal_Single_Single_0;

			// Token: 0x0400167B RID: 5755
			private static readonly IntPtr NativeMethodInfoPtr__ConvertTransitionFunction_b__12_3_Internal_Single_Single_0;

			// Token: 0x0400167C RID: 5756
			private static readonly IntPtr NativeMethodInfoPtr__ConvertTransitionFunction_b__12_4_Internal_Single_Single_0;

			// Token: 0x0400167D RID: 5757
			private static readonly IntPtr NativeMethodInfoPtr__ConvertTransitionFunction_b__12_5_Internal_Single_Single_0;

			// Token: 0x0400167E RID: 5758
			private static readonly IntPtr NativeMethodInfoPtr__ConvertTransitionFunction_b__12_6_Internal_Single_Single_0;

			// Token: 0x0400167F RID: 5759
			private static readonly IntPtr NativeMethodInfoPtr__ConvertTransitionFunction_b__12_7_Internal_Single_Single_0;

			// Token: 0x04001680 RID: 5760
			private static readonly IntPtr NativeMethodInfoPtr__ConvertTransitionFunction_b__12_8_Internal_Single_Single_0;

			// Token: 0x04001681 RID: 5761
			private static readonly IntPtr NativeMethodInfoPtr__ConvertTransitionFunction_b__12_9_Internal_Single_Single_0;

			// Token: 0x04001682 RID: 5762
			private static readonly IntPtr NativeMethodInfoPtr__ConvertTransitionFunction_b__12_10_Internal_Single_Single_0;

			// Token: 0x04001683 RID: 5763
			private static readonly IntPtr NativeMethodInfoPtr__ConvertTransitionFunction_b__12_11_Internal_Single_Single_0;

			// Token: 0x04001684 RID: 5764
			private static readonly IntPtr NativeMethodInfoPtr__ConvertTransitionFunction_b__12_12_Internal_Single_Single_0;

			// Token: 0x04001685 RID: 5765
			private static readonly IntPtr NativeMethodInfoPtr__ConvertTransitionFunction_b__12_13_Internal_Single_Single_0;

			// Token: 0x04001686 RID: 5766
			private static readonly IntPtr NativeMethodInfoPtr__ConvertTransitionFunction_b__12_14_Internal_Single_Single_0;

			// Token: 0x04001687 RID: 5767
			private static readonly IntPtr NativeMethodInfoPtr__ConvertTransitionFunction_b__12_15_Internal_Single_Single_0;

			// Token: 0x04001688 RID: 5768
			private static readonly IntPtr NativeMethodInfoPtr__ConvertTransitionFunction_b__12_16_Internal_Single_Single_0;

			// Token: 0x04001689 RID: 5769
			private static readonly IntPtr NativeMethodInfoPtr__ConvertTransitionFunction_b__12_17_Internal_Single_Single_0;

			// Token: 0x0400168A RID: 5770
			private static readonly IntPtr NativeMethodInfoPtr__ConvertTransitionFunction_b__12_18_Internal_Single_Single_0;

			// Token: 0x0400168B RID: 5771
			private static readonly IntPtr NativeMethodInfoPtr__ConvertTransitionFunction_b__12_19_Internal_Single_Single_0;

			// Token: 0x0400168C RID: 5772
			private static readonly IntPtr NativeMethodInfoPtr__ConvertTransitionFunction_b__12_20_Internal_Single_Single_0;

			// Token: 0x0400168D RID: 5773
			private static readonly IntPtr NativeMethodInfoPtr__ConvertTransitionFunction_b__12_21_Internal_Single_Single_0;

			// Token: 0x0400168E RID: 5774
			private static readonly IntPtr NativeMethodInfoPtr__ConvertTransitionFunction_b__12_22_Internal_Single_Single_0;
		}

		// Token: 0x02000269 RID: 617
		private sealed class MethodInfoStoreGeneric_GetWrappingTransitionData_Private_Static_T_List_1_T_Int32_T_0<T>
		{
			// Token: 0x0400168F RID: 5775
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ComputedTransitionUtils.NativeMethodInfoPtr_GetWrappingTransitionData_Private_Static_T_List_1_T_Int32_T_0, Il2CppClassPointerStore<ComputedTransitionUtils>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200026A RID: 618
		[Serializable]
		public sealed class <>c
		{
		}
	}
}
