using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using UnityEngine.Pool;
using UnityEngine.UIElements.StyleSheets;

namespace UnityEngine.UIElements
{
	// Token: 0x02000099 RID: 153
	public class StylePropertyAnimationSystem : Object
	{
		// Token: 0x060007E2 RID: 2018 RVA: 0x00028E5C File Offset: 0x0002705C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 631096, RefRangeEnd = 631097, XrefRangeStart = 631077, XrefRangeEnd = 631096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StylePropertyAnimationSystem()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x00028EA8 File Offset: 0x000270A8
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 631098, RefRangeEnd = 631110, XrefRangeStart = 631097, XrefRangeEnd = 631098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T GetOrCreate<T>(ref T values) where T : new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(values);
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.MethodInfoStoreGeneric_GetOrCreate_Private_T_byref_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				values = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr4, false, false));
				return IL2CPP.PointerToValueGeneric<T>(intPtr2, false, true);
			}
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x00028F30 File Offset: 0x00027130
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 631114, RefRangeEnd = 631115, XrefRangeStart = 631110, XrefRangeEnd = 631114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool StartTransition<T>(VisualElement owner, UnityEngine.UIElements.StyleSheets.StylePropertyId prop, T startValue, T endValue, int durationMs, int delayMs, Func<float, float> easingCurve, StylePropertyAnimationSystem.Values<T> values)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(owner);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref prop;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = startValue;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref startValue;
			}
			ptr2 = intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(T).IsValueType)
			{
				T t2 = endValue;
				intPtr2 = ((t2 is string) ? IL2CPP.ManagedStringToIl2Cpp(t2 as string) : IL2CPP.Il2CppObjectBaseToPtr(t2 as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref endValue;
			}
			ptr3 = intPtr2;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationMs;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delayMs;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(easingCurve);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.MethodInfoStoreGeneric_StartTransition_Private_Boolean_VisualElement_StylePropertyId_T_T_Int32_Int32_Func_2_Single_Single_Values_1_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x000290AC File Offset: 0x000272AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631115, XrefRangeEnd = 631121, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool StartTransition(VisualElement owner, UnityEngine.UIElements.StyleSheets.StylePropertyId prop, float startValue, float endValue, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(owner);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref prop;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startValue;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endValue;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationMs;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delayMs;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(easingCurve);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.NativeMethodInfoPtr_StartTransition_Public_Virtual_Final_New_Boolean_VisualElement_StylePropertyId_Single_Single_Int32_Int32_Func_2_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x0002918C File Offset: 0x0002738C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631121, XrefRangeEnd = 631127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool StartTransition(VisualElement owner, UnityEngine.UIElements.StyleSheets.StylePropertyId prop, int startValue, int endValue, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(owner);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref prop;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startValue;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endValue;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationMs;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delayMs;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(easingCurve);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.NativeMethodInfoPtr_StartTransition_Public_Virtual_Final_New_Boolean_VisualElement_StylePropertyId_Int32_Int32_Int32_Int32_Func_2_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x0002926C File Offset: 0x0002746C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631127, XrefRangeEnd = 631133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool StartTransition(VisualElement owner, UnityEngine.UIElements.StyleSheets.StylePropertyId prop, Length startValue, Length endValue, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(owner);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref prop;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startValue;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endValue;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationMs;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delayMs;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(easingCurve);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.NativeMethodInfoPtr_StartTransition_Public_Virtual_Final_New_Boolean_VisualElement_StylePropertyId_Length_Length_Int32_Int32_Func_2_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x0002934C File Offset: 0x0002754C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631133, XrefRangeEnd = 631139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool StartTransition(VisualElement owner, UnityEngine.UIElements.StyleSheets.StylePropertyId prop, Color startValue, Color endValue, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(owner);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref prop;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startValue;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endValue;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationMs;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delayMs;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(easingCurve);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.NativeMethodInfoPtr_StartTransition_Public_Virtual_Final_New_Boolean_VisualElement_StylePropertyId_Color_Color_Int32_Int32_Func_2_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007E9 RID: 2025 RVA: 0x0002942C File Offset: 0x0002762C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631139, XrefRangeEnd = 631145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool StartTransition(VisualElement owner, UnityEngine.UIElements.StyleSheets.StylePropertyId prop, Background startValue, Background endValue, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(owner);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref prop;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(startValue));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(endValue));
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationMs;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delayMs;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(easingCurve);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.NativeMethodInfoPtr_StartTransition_Public_Virtual_Final_New_Boolean_VisualElement_StylePropertyId_Background_Background_Int32_Int32_Func_2_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x00029520 File Offset: 0x00027720
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631145, XrefRangeEnd = 631151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool StartTransition(VisualElement owner, UnityEngine.UIElements.StyleSheets.StylePropertyId prop, FontDefinition startValue, FontDefinition endValue, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(owner);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref prop;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(startValue));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(endValue));
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationMs;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delayMs;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(easingCurve);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.NativeMethodInfoPtr_StartTransition_Public_Virtual_Final_New_Boolean_VisualElement_StylePropertyId_FontDefinition_FontDefinition_Int32_Int32_Func_2_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007EB RID: 2027 RVA: 0x00029614 File Offset: 0x00027814
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631151, XrefRangeEnd = 631157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool StartTransition(VisualElement owner, UnityEngine.UIElements.StyleSheets.StylePropertyId prop, Font startValue, Font endValue, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(owner);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref prop;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(startValue);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(endValue);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationMs;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delayMs;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(easingCurve);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.NativeMethodInfoPtr_StartTransition_Public_Virtual_Final_New_Boolean_VisualElement_StylePropertyId_Font_Font_Int32_Int32_Func_2_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x000296FC File Offset: 0x000278FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631157, XrefRangeEnd = 631163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool StartTransition(VisualElement owner, UnityEngine.UIElements.StyleSheets.StylePropertyId prop, TextShadow startValue, TextShadow endValue, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(owner);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref prop;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startValue;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endValue;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationMs;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delayMs;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(easingCurve);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.NativeMethodInfoPtr_StartTransition_Public_Virtual_Final_New_Boolean_VisualElement_StylePropertyId_TextShadow_TextShadow_Int32_Int32_Func_2_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x000297DC File Offset: 0x000279DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631163, XrefRangeEnd = 631169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool StartTransition(VisualElement owner, UnityEngine.UIElements.StyleSheets.StylePropertyId prop, Scale startValue, Scale endValue, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(owner);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref prop;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startValue;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endValue;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationMs;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delayMs;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(easingCurve);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.NativeMethodInfoPtr_StartTransition_Public_Virtual_Final_New_Boolean_VisualElement_StylePropertyId_Scale_Scale_Int32_Int32_Func_2_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x000298BC File Offset: 0x00027ABC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631169, XrefRangeEnd = 631175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool StartTransition(VisualElement owner, UnityEngine.UIElements.StyleSheets.StylePropertyId prop, Rotate startValue, Rotate endValue, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(owner);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref prop;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startValue;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endValue;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationMs;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delayMs;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(easingCurve);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.NativeMethodInfoPtr_StartTransition_Public_Virtual_Final_New_Boolean_VisualElement_StylePropertyId_Rotate_Rotate_Int32_Int32_Func_2_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x0002999C File Offset: 0x00027B9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631175, XrefRangeEnd = 631181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool StartTransition(VisualElement owner, UnityEngine.UIElements.StyleSheets.StylePropertyId prop, Translate startValue, Translate endValue, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(owner);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref prop;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startValue;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endValue;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationMs;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delayMs;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(easingCurve);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.NativeMethodInfoPtr_StartTransition_Public_Virtual_Final_New_Boolean_VisualElement_StylePropertyId_Translate_Translate_Int32_Int32_Func_2_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x00029A7C File Offset: 0x00027C7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631181, XrefRangeEnd = 631187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool StartTransition(VisualElement owner, UnityEngine.UIElements.StyleSheets.StylePropertyId prop, TransformOrigin startValue, TransformOrigin endValue, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(owner);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref prop;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startValue;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endValue;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationMs;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delayMs;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(easingCurve);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.NativeMethodInfoPtr_StartTransition_Public_Virtual_Final_New_Boolean_VisualElement_StylePropertyId_TransformOrigin_TransformOrigin_Int32_Int32_Func_2_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007F1 RID: 2033 RVA: 0x00029B5C File Offset: 0x00027D5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631187, XrefRangeEnd = 631201, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void CancelAllAnimations()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.NativeMethodInfoPtr_CancelAllAnimations_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x00029BA0 File Offset: 0x00027DA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631201, XrefRangeEnd = 631225, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void CancelAllAnimations(VisualElement owner)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(owner);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.NativeMethodInfoPtr_CancelAllAnimations_Public_Virtual_Final_New_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x00029BFC File Offset: 0x00027DFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631225, XrefRangeEnd = 631228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void CancelAnimation(VisualElement owner, UnityEngine.UIElements.StyleSheets.StylePropertyId id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(owner);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.NativeMethodInfoPtr_CancelAnimation_Public_Virtual_Final_New_Void_VisualElement_StylePropertyId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x00029C68 File Offset: 0x00027E68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631228, XrefRangeEnd = 631231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UpdateAnimation(VisualElement owner, UnityEngine.UIElements.StyleSheets.StylePropertyId id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(owner);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.NativeMethodInfoPtr_UpdateAnimation_Public_Virtual_Final_New_Void_VisualElement_StylePropertyId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x00029CD4 File Offset: 0x00027ED4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631231, XrefRangeEnd = 631245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void GetAllAnimations(VisualElement owner, List<UnityEngine.UIElements.StyleSheets.StylePropertyId> propertyIds)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(owner);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(propertyIds);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.NativeMethodInfoPtr_GetAllAnimations_Public_Virtual_Final_New_Void_VisualElement_List_1_StylePropertyId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x00029D48 File Offset: 0x00027F48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631245, XrefRangeEnd = 631251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateTracking<T>(StylePropertyAnimationSystem.Values<T> values)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(values);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.MethodInfoStoreGeneric_UpdateTracking_Private_Void_Values_1_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x00029DA4 File Offset: 0x00027FA4
		[CallerCount(169)]
		[CachedScanResults(RefRangeStart = 621782, RefRangeEnd = 621951, XrefRangeStart = 621782, XrefRangeEnd = 621951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe long CurrentTimeMs()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.NativeMethodInfoPtr_CurrentTimeMs_Private_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x00029DF4 File Offset: 0x00027FF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631251, XrefRangeEnd = 631259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.NativeMethodInfoPtr_Update_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x00029E38 File Offset: 0x00028038
		// Note: this type is marked as 'beforefieldinit'.
		static StylePropertyAnimationSystem()
		{
			Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "StylePropertyAnimationSystem");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr);
			StylePropertyAnimationSystem.NativeFieldInfoPtr_m_CurrentTimeMs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, "m_CurrentTimeMs");
			StylePropertyAnimationSystem.NativeFieldInfoPtr_m_Floats = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, "m_Floats");
			StylePropertyAnimationSystem.NativeFieldInfoPtr_m_Ints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, "m_Ints");
			StylePropertyAnimationSystem.NativeFieldInfoPtr_m_Lengths = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, "m_Lengths");
			StylePropertyAnimationSystem.NativeFieldInfoPtr_m_Colors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, "m_Colors");
			StylePropertyAnimationSystem.NativeFieldInfoPtr_m_Backgrounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, "m_Backgrounds");
			StylePropertyAnimationSystem.NativeFieldInfoPtr_m_FontDefinitions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, "m_FontDefinitions");
			StylePropertyAnimationSystem.NativeFieldInfoPtr_m_Fonts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, "m_Fonts");
			StylePropertyAnimationSystem.NativeFieldInfoPtr_m_TextShadows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, "m_TextShadows");
			StylePropertyAnimationSystem.NativeFieldInfoPtr_m_Scale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, "m_Scale");
			StylePropertyAnimationSystem.NativeFieldInfoPtr_m_Rotate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, "m_Rotate");
			StylePropertyAnimationSystem.NativeFieldInfoPtr_m_Translate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, "m_Translate");
			StylePropertyAnimationSystem.NativeFieldInfoPtr_m_TransformOrigin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, "m_TransformOrigin");
			StylePropertyAnimationSystem.NativeFieldInfoPtr_m_AllValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, "m_AllValues");
			StylePropertyAnimationSystem.NativeFieldInfoPtr_m_PropertyToValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, "m_PropertyToValues");
			StylePropertyAnimationSystem.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, 100664292);
			StylePropertyAnimationSystem.NativeMethodInfoPtr_GetOrCreate_Private_T_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, 100664293);
			StylePropertyAnimationSystem.NativeMethodInfoPtr_StartTransition_Private_Boolean_VisualElement_StylePropertyId_T_T_Int32_Int32_Func_2_Single_Single_Values_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, 100664294);
			StylePropertyAnimationSystem.NativeMethodInfoPtr_StartTransition_Public_Virtual_Final_New_Boolean_VisualElement_StylePropertyId_Single_Single_Int32_Int32_Func_2_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, 100664295);
			StylePropertyAnimationSystem.NativeMethodInfoPtr_StartTransition_Public_Virtual_Final_New_Boolean_VisualElement_StylePropertyId_Int32_Int32_Int32_Int32_Func_2_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, 100664296);
			StylePropertyAnimationSystem.NativeMethodInfoPtr_StartTransition_Public_Virtual_Final_New_Boolean_VisualElement_StylePropertyId_Length_Length_Int32_Int32_Func_2_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, 100664297);
			StylePropertyAnimationSystem.NativeMethodInfoPtr_StartTransition_Public_Virtual_Final_New_Boolean_VisualElement_StylePropertyId_Color_Color_Int32_Int32_Func_2_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, 100664298);
			StylePropertyAnimationSystem.NativeMethodInfoPtr_StartTransition_Public_Virtual_Final_New_Boolean_VisualElement_StylePropertyId_Background_Background_Int32_Int32_Func_2_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, 100664299);
			StylePropertyAnimationSystem.NativeMethodInfoPtr_StartTransition_Public_Virtual_Final_New_Boolean_VisualElement_StylePropertyId_FontDefinition_FontDefinition_Int32_Int32_Func_2_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, 100664300);
			StylePropertyAnimationSystem.NativeMethodInfoPtr_StartTransition_Public_Virtual_Final_New_Boolean_VisualElement_StylePropertyId_Font_Font_Int32_Int32_Func_2_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, 100664301);
			StylePropertyAnimationSystem.NativeMethodInfoPtr_StartTransition_Public_Virtual_Final_New_Boolean_VisualElement_StylePropertyId_TextShadow_TextShadow_Int32_Int32_Func_2_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, 100664302);
			StylePropertyAnimationSystem.NativeMethodInfoPtr_StartTransition_Public_Virtual_Final_New_Boolean_VisualElement_StylePropertyId_Scale_Scale_Int32_Int32_Func_2_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, 100664303);
			StylePropertyAnimationSystem.NativeMethodInfoPtr_StartTransition_Public_Virtual_Final_New_Boolean_VisualElement_StylePropertyId_Rotate_Rotate_Int32_Int32_Func_2_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, 100664304);
			StylePropertyAnimationSystem.NativeMethodInfoPtr_StartTransition_Public_Virtual_Final_New_Boolean_VisualElement_StylePropertyId_Translate_Translate_Int32_Int32_Func_2_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, 100664305);
			StylePropertyAnimationSystem.NativeMethodInfoPtr_StartTransition_Public_Virtual_Final_New_Boolean_VisualElement_StylePropertyId_TransformOrigin_TransformOrigin_Int32_Int32_Func_2_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, 100664306);
			StylePropertyAnimationSystem.NativeMethodInfoPtr_CancelAllAnimations_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, 100664307);
			StylePropertyAnimationSystem.NativeMethodInfoPtr_CancelAllAnimations_Public_Virtual_Final_New_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, 100664308);
			StylePropertyAnimationSystem.NativeMethodInfoPtr_CancelAnimation_Public_Virtual_Final_New_Void_VisualElement_StylePropertyId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, 100664309);
			StylePropertyAnimationSystem.NativeMethodInfoPtr_UpdateAnimation_Public_Virtual_Final_New_Void_VisualElement_StylePropertyId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, 100664310);
			StylePropertyAnimationSystem.NativeMethodInfoPtr_GetAllAnimations_Public_Virtual_Final_New_Void_VisualElement_List_1_StylePropertyId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, 100664311);
			StylePropertyAnimationSystem.NativeMethodInfoPtr_UpdateTracking_Private_Void_Values_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, 100664312);
			StylePropertyAnimationSystem.NativeMethodInfoPtr_CurrentTimeMs_Private_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, 100664313);
			StylePropertyAnimationSystem.NativeMethodInfoPtr_Update_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, 100664314);
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x000022B4 File Offset: 0x000004B4
		public StylePropertyAnimationSystem(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x060007FB RID: 2043 RVA: 0x0002A160 File Offset: 0x00028360
		// (set) Token: 0x060007FC RID: 2044 RVA: 0x0002A188 File Offset: 0x00028388
		public unsafe long m_CurrentTimeMs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.NativeFieldInfoPtr_m_CurrentTimeMs);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.NativeFieldInfoPtr_m_CurrentTimeMs)) = value;
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x060007FD RID: 2045 RVA: 0x0002A1AC File Offset: 0x000283AC
		// (set) Token: 0x060007FE RID: 2046 RVA: 0x0002A1E0 File Offset: 0x000283E0
		public unsafe StylePropertyAnimationSystem.ValuesFloat m_Floats
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.NativeFieldInfoPtr_m_Floats);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StylePropertyAnimationSystem.ValuesFloat>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.NativeFieldInfoPtr_m_Floats), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x060007FF RID: 2047 RVA: 0x0002A208 File Offset: 0x00028408
		// (set) Token: 0x06000800 RID: 2048 RVA: 0x0002A23C File Offset: 0x0002843C
		public unsafe StylePropertyAnimationSystem.ValuesInt m_Ints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.NativeFieldInfoPtr_m_Ints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StylePropertyAnimationSystem.ValuesInt>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.NativeFieldInfoPtr_m_Ints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06000801 RID: 2049 RVA: 0x0002A264 File Offset: 0x00028464
		// (set) Token: 0x06000802 RID: 2050 RVA: 0x0002A298 File Offset: 0x00028498
		public unsafe StylePropertyAnimationSystem.ValuesLength m_Lengths
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.NativeFieldInfoPtr_m_Lengths);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StylePropertyAnimationSystem.ValuesLength>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.NativeFieldInfoPtr_m_Lengths), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06000803 RID: 2051 RVA: 0x0002A2C0 File Offset: 0x000284C0
		// (set) Token: 0x06000804 RID: 2052 RVA: 0x0002A2F4 File Offset: 0x000284F4
		public unsafe StylePropertyAnimationSystem.ValuesColor m_Colors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.NativeFieldInfoPtr_m_Colors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StylePropertyAnimationSystem.ValuesColor>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.NativeFieldInfoPtr_m_Colors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06000805 RID: 2053 RVA: 0x0002A31C File Offset: 0x0002851C
		// (set) Token: 0x06000806 RID: 2054 RVA: 0x0002A350 File Offset: 0x00028550
		public unsafe StylePropertyAnimationSystem.ValuesBackground m_Backgrounds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.NativeFieldInfoPtr_m_Backgrounds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StylePropertyAnimationSystem.ValuesBackground>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.NativeFieldInfoPtr_m_Backgrounds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000807 RID: 2055 RVA: 0x0002A378 File Offset: 0x00028578
		// (set) Token: 0x06000808 RID: 2056 RVA: 0x0002A3AC File Offset: 0x000285AC
		public unsafe StylePropertyAnimationSystem.ValuesFontDefinition m_FontDefinitions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.NativeFieldInfoPtr_m_FontDefinitions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StylePropertyAnimationSystem.ValuesFontDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.NativeFieldInfoPtr_m_FontDefinitions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000809 RID: 2057 RVA: 0x0002A3D4 File Offset: 0x000285D4
		// (set) Token: 0x0600080A RID: 2058 RVA: 0x0002A408 File Offset: 0x00028608
		public unsafe StylePropertyAnimationSystem.ValuesFont m_Fonts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.NativeFieldInfoPtr_m_Fonts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StylePropertyAnimationSystem.ValuesFont>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.NativeFieldInfoPtr_m_Fonts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x0600080B RID: 2059 RVA: 0x0002A430 File Offset: 0x00028630
		// (set) Token: 0x0600080C RID: 2060 RVA: 0x0002A464 File Offset: 0x00028664
		public unsafe StylePropertyAnimationSystem.ValuesTextShadow m_TextShadows
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.NativeFieldInfoPtr_m_TextShadows);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StylePropertyAnimationSystem.ValuesTextShadow>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.NativeFieldInfoPtr_m_TextShadows), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x0600080D RID: 2061 RVA: 0x0002A48C File Offset: 0x0002868C
		// (set) Token: 0x0600080E RID: 2062 RVA: 0x0002A4C0 File Offset: 0x000286C0
		public unsafe StylePropertyAnimationSystem.ValuesScale m_Scale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.NativeFieldInfoPtr_m_Scale);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StylePropertyAnimationSystem.ValuesScale>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.NativeFieldInfoPtr_m_Scale), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x0600080F RID: 2063 RVA: 0x0002A4E8 File Offset: 0x000286E8
		// (set) Token: 0x06000810 RID: 2064 RVA: 0x0002A51C File Offset: 0x0002871C
		public unsafe StylePropertyAnimationSystem.ValuesRotate m_Rotate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.NativeFieldInfoPtr_m_Rotate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StylePropertyAnimationSystem.ValuesRotate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.NativeFieldInfoPtr_m_Rotate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000811 RID: 2065 RVA: 0x0002A544 File Offset: 0x00028744
		// (set) Token: 0x06000812 RID: 2066 RVA: 0x0002A578 File Offset: 0x00028778
		public unsafe StylePropertyAnimationSystem.ValuesTranslate m_Translate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.NativeFieldInfoPtr_m_Translate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StylePropertyAnimationSystem.ValuesTranslate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.NativeFieldInfoPtr_m_Translate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000813 RID: 2067 RVA: 0x0002A5A0 File Offset: 0x000287A0
		// (set) Token: 0x06000814 RID: 2068 RVA: 0x0002A5D4 File Offset: 0x000287D4
		public unsafe StylePropertyAnimationSystem.ValuesTransformOrigin m_TransformOrigin
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.NativeFieldInfoPtr_m_TransformOrigin);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StylePropertyAnimationSystem.ValuesTransformOrigin>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.NativeFieldInfoPtr_m_TransformOrigin), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000815 RID: 2069 RVA: 0x0002A5FC File Offset: 0x000287FC
		// (set) Token: 0x06000816 RID: 2070 RVA: 0x0002A630 File Offset: 0x00028830
		public unsafe List<StylePropertyAnimationSystem.Values> m_AllValues
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.NativeFieldInfoPtr_m_AllValues);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<StylePropertyAnimationSystem.Values>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.NativeFieldInfoPtr_m_AllValues), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000817 RID: 2071 RVA: 0x0002A658 File Offset: 0x00028858
		// (set) Token: 0x06000818 RID: 2072 RVA: 0x0002A68C File Offset: 0x0002888C
		public unsafe Dictionary<UnityEngine.UIElements.StyleSheets.StylePropertyId, StylePropertyAnimationSystem.Values> m_PropertyToValues
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.NativeFieldInfoPtr_m_PropertyToValues);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<UnityEngine.UIElements.StyleSheets.StylePropertyId, StylePropertyAnimationSystem.Values>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.NativeFieldInfoPtr_m_PropertyToValues), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x00003789 File Offset: 0x00001989
		public bool HasRunningAnimation(VisualElement owner, UnityEngine.UIElements.StyleSheets.StylePropertyId id)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x040005D9 RID: 1497
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentTimeMs;

		// Token: 0x040005DA RID: 1498
		private static readonly IntPtr NativeFieldInfoPtr_m_Floats;

		// Token: 0x040005DB RID: 1499
		private static readonly IntPtr NativeFieldInfoPtr_m_Ints;

		// Token: 0x040005DC RID: 1500
		private static readonly IntPtr NativeFieldInfoPtr_m_Lengths;

		// Token: 0x040005DD RID: 1501
		private static readonly IntPtr NativeFieldInfoPtr_m_Colors;

		// Token: 0x040005DE RID: 1502
		private static readonly IntPtr NativeFieldInfoPtr_m_Backgrounds;

		// Token: 0x040005DF RID: 1503
		private static readonly IntPtr NativeFieldInfoPtr_m_FontDefinitions;

		// Token: 0x040005E0 RID: 1504
		private static readonly IntPtr NativeFieldInfoPtr_m_Fonts;

		// Token: 0x040005E1 RID: 1505
		private static readonly IntPtr NativeFieldInfoPtr_m_TextShadows;

		// Token: 0x040005E2 RID: 1506
		private static readonly IntPtr NativeFieldInfoPtr_m_Scale;

		// Token: 0x040005E3 RID: 1507
		private static readonly IntPtr NativeFieldInfoPtr_m_Rotate;

		// Token: 0x040005E4 RID: 1508
		private static readonly IntPtr NativeFieldInfoPtr_m_Translate;

		// Token: 0x040005E5 RID: 1509
		private static readonly IntPtr NativeFieldInfoPtr_m_TransformOrigin;

		// Token: 0x040005E6 RID: 1510
		private static readonly IntPtr NativeFieldInfoPtr_m_AllValues;

		// Token: 0x040005E7 RID: 1511
		private static readonly IntPtr NativeFieldInfoPtr_m_PropertyToValues;

		// Token: 0x040005E8 RID: 1512
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040005E9 RID: 1513
		private static readonly IntPtr NativeMethodInfoPtr_GetOrCreate_Private_T_byref_T_0;

		// Token: 0x040005EA RID: 1514
		private static readonly IntPtr NativeMethodInfoPtr_StartTransition_Private_Boolean_VisualElement_StylePropertyId_T_T_Int32_Int32_Func_2_Single_Single_Values_1_T_0;

		// Token: 0x040005EB RID: 1515
		private static readonly IntPtr NativeMethodInfoPtr_StartTransition_Public_Virtual_Final_New_Boolean_VisualElement_StylePropertyId_Single_Single_Int32_Int32_Func_2_Single_Single_0;

		// Token: 0x040005EC RID: 1516
		private static readonly IntPtr NativeMethodInfoPtr_StartTransition_Public_Virtual_Final_New_Boolean_VisualElement_StylePropertyId_Int32_Int32_Int32_Int32_Func_2_Single_Single_0;

		// Token: 0x040005ED RID: 1517
		private static readonly IntPtr NativeMethodInfoPtr_StartTransition_Public_Virtual_Final_New_Boolean_VisualElement_StylePropertyId_Length_Length_Int32_Int32_Func_2_Single_Single_0;

		// Token: 0x040005EE RID: 1518
		private static readonly IntPtr NativeMethodInfoPtr_StartTransition_Public_Virtual_Final_New_Boolean_VisualElement_StylePropertyId_Color_Color_Int32_Int32_Func_2_Single_Single_0;

		// Token: 0x040005EF RID: 1519
		private static readonly IntPtr NativeMethodInfoPtr_StartTransition_Public_Virtual_Final_New_Boolean_VisualElement_StylePropertyId_Background_Background_Int32_Int32_Func_2_Single_Single_0;

		// Token: 0x040005F0 RID: 1520
		private static readonly IntPtr NativeMethodInfoPtr_StartTransition_Public_Virtual_Final_New_Boolean_VisualElement_StylePropertyId_FontDefinition_FontDefinition_Int32_Int32_Func_2_Single_Single_0;

		// Token: 0x040005F1 RID: 1521
		private static readonly IntPtr NativeMethodInfoPtr_StartTransition_Public_Virtual_Final_New_Boolean_VisualElement_StylePropertyId_Font_Font_Int32_Int32_Func_2_Single_Single_0;

		// Token: 0x040005F2 RID: 1522
		private static readonly IntPtr NativeMethodInfoPtr_StartTransition_Public_Virtual_Final_New_Boolean_VisualElement_StylePropertyId_TextShadow_TextShadow_Int32_Int32_Func_2_Single_Single_0;

		// Token: 0x040005F3 RID: 1523
		private static readonly IntPtr NativeMethodInfoPtr_StartTransition_Public_Virtual_Final_New_Boolean_VisualElement_StylePropertyId_Scale_Scale_Int32_Int32_Func_2_Single_Single_0;

		// Token: 0x040005F4 RID: 1524
		private static readonly IntPtr NativeMethodInfoPtr_StartTransition_Public_Virtual_Final_New_Boolean_VisualElement_StylePropertyId_Rotate_Rotate_Int32_Int32_Func_2_Single_Single_0;

		// Token: 0x040005F5 RID: 1525
		private static readonly IntPtr NativeMethodInfoPtr_StartTransition_Public_Virtual_Final_New_Boolean_VisualElement_StylePropertyId_Translate_Translate_Int32_Int32_Func_2_Single_Single_0;

		// Token: 0x040005F6 RID: 1526
		private static readonly IntPtr NativeMethodInfoPtr_StartTransition_Public_Virtual_Final_New_Boolean_VisualElement_StylePropertyId_TransformOrigin_TransformOrigin_Int32_Int32_Func_2_Single_Single_0;

		// Token: 0x040005F7 RID: 1527
		private static readonly IntPtr NativeMethodInfoPtr_CancelAllAnimations_Public_Virtual_Final_New_Void_0;

		// Token: 0x040005F8 RID: 1528
		private static readonly IntPtr NativeMethodInfoPtr_CancelAllAnimations_Public_Virtual_Final_New_Void_VisualElement_0;

		// Token: 0x040005F9 RID: 1529
		private static readonly IntPtr NativeMethodInfoPtr_CancelAnimation_Public_Virtual_Final_New_Void_VisualElement_StylePropertyId_0;

		// Token: 0x040005FA RID: 1530
		private static readonly IntPtr NativeMethodInfoPtr_UpdateAnimation_Public_Virtual_Final_New_Void_VisualElement_StylePropertyId_0;

		// Token: 0x040005FB RID: 1531
		private static readonly IntPtr NativeMethodInfoPtr_GetAllAnimations_Public_Virtual_Final_New_Void_VisualElement_List_1_StylePropertyId_0;

		// Token: 0x040005FC RID: 1532
		private static readonly IntPtr NativeMethodInfoPtr_UpdateTracking_Private_Void_Values_1_T_0;

		// Token: 0x040005FD RID: 1533
		private static readonly IntPtr NativeMethodInfoPtr_CurrentTimeMs_Private_Int64_0;

		// Token: 0x040005FE RID: 1534
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Virtual_Final_New_Void_0;

		// Token: 0x0200009A RID: 154
		[Flags]
		public enum TransitionState
		{
			// Token: 0x04000600 RID: 1536
			None = 0,
			// Token: 0x04000601 RID: 1537
			Running = 1,
			// Token: 0x04000602 RID: 1538
			Started = 2,
			// Token: 0x04000603 RID: 1539
			Ended = 4,
			// Token: 0x04000604 RID: 1540
			Canceled = 8
		}

		// Token: 0x0200009B RID: 155
		public sealed class AnimationDataSet<TTimingData, TStyleData> : ValueType
		{
			// Token: 0x17000299 RID: 665
			// (get) Token: 0x0600081A RID: 2074 RVA: 0x0002A6B4 File Offset: 0x000288B4
			// (set) Token: 0x0600081B RID: 2075 RVA: 0x0002A70C File Offset: 0x0002890C
			public unsafe int capacity
			{
				[CallerCount(22)]
				[CachedScanResults(RefRangeStart = 629950, RefRangeEnd = 629972, XrefRangeStart = 629950, XrefRangeEnd = 629950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeMethodInfoPtr_get_capacity_Private_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629972, XrefRangeEnd = 630227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeMethodInfoPtr_set_capacity_Private_set_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x0600081C RID: 2076 RVA: 0x0002A768 File Offset: 0x00028968
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 630277, RefRangeEnd = 630278, XrefRangeStart = 630227, XrefRangeEnd = 630277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void LocalInit()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeMethodInfoPtr_LocalInit_Private_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600081D RID: 2077 RVA: 0x0002A7B0 File Offset: 0x000289B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630278, XrefRangeEnd = 630280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData> Create()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeMethodInfoPtr_Create_Public_Static_AnimationDataSet_2_TTimingData_TStyleData_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>(intPtr);
			}

			// Token: 0x0600081E RID: 2078 RVA: 0x0002A7EC File Offset: 0x000289EC
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 630284, RefRangeEnd = 630286, XrefRangeStart = 630280, XrefRangeEnd = 630284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool IndexOf(VisualElement ve, UnityEngine.UIElements.StyleSheets.StylePropertyId prop, out int index)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref prop;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeMethodInfoPtr_IndexOf_Public_Boolean_VisualElement_StylePropertyId_byref_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600081F RID: 2079 RVA: 0x0002A880 File Offset: 0x00028A80
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 630297, RefRangeEnd = 630298, XrefRangeStart = 630286, XrefRangeEnd = 630297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Add(VisualElement owner, UnityEngine.UIElements.StyleSheets.StylePropertyId prop, TTimingData timingData, TStyleData styleData)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(owner);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref prop;
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr;
				if (!typeof(TTimingData).IsValueType)
				{
					TTimingData ttimingData = timingData;
					intPtr = ((ttimingData is string) ? IL2CPP.ManagedStringToIl2Cpp(ttimingData as string) : IL2CPP.Il2CppObjectBaseToPtr(ttimingData as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref timingData;
				}
				ptr2 = intPtr;
				ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr2;
				if (!typeof(TStyleData).IsValueType)
				{
					TStyleData tstyleData = styleData;
					intPtr2 = ((tstyleData is string) ? IL2CPP.ManagedStringToIl2Cpp(tstyleData as string) : IL2CPP.Il2CppObjectBaseToPtr(tstyleData as Il2CppObjectBase));
				}
				else
				{
					intPtr2 = ref styleData;
				}
				ptr3 = intPtr2;
				IntPtr intPtr4;
				IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeMethodInfoPtr_Add_Public_Void_VisualElement_StylePropertyId_TTimingData_TStyleData_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr4);
				Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			}

			// Token: 0x06000820 RID: 2080 RVA: 0x0002A9A0 File Offset: 0x00028BA0
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 630330, RefRangeEnd = 630333, XrefRangeStart = 630298, XrefRangeEnd = 630330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Remove(int cancelledIndex)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref cancelledIndex;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeMethodInfoPtr_Remove_Public_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000821 RID: 2081 RVA: 0x0002A9FC File Offset: 0x00028BFC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630333, XrefRangeEnd = 630336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Replace(int index, TTimingData timingData, TStyleData styleData)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
				}
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr;
				if (!typeof(TTimingData).IsValueType)
				{
					TTimingData ttimingData = timingData;
					intPtr = ((ttimingData is string) ? IL2CPP.ManagedStringToIl2Cpp(ttimingData as string) : IL2CPP.Il2CppObjectBaseToPtr(ttimingData as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref timingData;
				}
				ptr2 = intPtr;
				ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr2;
				if (!typeof(TStyleData).IsValueType)
				{
					TStyleData tstyleData = styleData;
					intPtr2 = ((tstyleData is string) ? IL2CPP.ManagedStringToIl2Cpp(tstyleData as string) : IL2CPP.Il2CppObjectBaseToPtr(tstyleData as Il2CppObjectBase));
				}
				else
				{
					intPtr2 = ref styleData;
				}
				ptr3 = intPtr2;
				IntPtr intPtr4;
				IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeMethodInfoPtr_Replace_Public_Void_Int32_TTimingData_TStyleData_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr4);
				Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			}

			// Token: 0x06000822 RID: 2082 RVA: 0x0002AB04 File Offset: 0x00028D04
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 630338, RefRangeEnd = 630339, XrefRangeStart = 630336, XrefRangeEnd = 630338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void RemoveAll(VisualElement ve)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeMethodInfoPtr_RemoveAll_Public_Void_VisualElement_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000823 RID: 2083 RVA: 0x0002AB64 File Offset: 0x00028D64
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 630352, RefRangeEnd = 630353, XrefRangeStart = 630339, XrefRangeEnd = 630352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void RemoveAll()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeMethodInfoPtr_RemoveAll_Public_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000824 RID: 2084 RVA: 0x0002ABAC File Offset: 0x00028DAC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 630356, RefRangeEnd = 630357, XrefRangeStart = 630353, XrefRangeEnd = 630356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void GetActivePropertiesForElement(VisualElement ve, List<UnityEngine.UIElements.StyleSheets.StylePropertyId> outProperties)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(outProperties);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeMethodInfoPtr_GetActivePropertiesForElement_Public_Void_VisualElement_List_1_StylePropertyId_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000825 RID: 2085 RVA: 0x0002AC24 File Offset: 0x00028E24
			// Note: this type is marked as 'beforefieldinit'.
			static AnimationDataSet()
			{
				Il2CppClassPointerStore<StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, "AnimationDataSet`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TTimingData>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TStyleData>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>>.NativeClassPtr);
				StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeFieldInfoPtr_elements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>>.NativeClassPtr, "elements");
				StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeFieldInfoPtr_properties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>>.NativeClassPtr, "properties");
				StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeFieldInfoPtr_timing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>>.NativeClassPtr, "timing");
				StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeFieldInfoPtr_style = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>>.NativeClassPtr, "style");
				StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeFieldInfoPtr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>>.NativeClassPtr, "count");
				StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeFieldInfoPtr_indices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>>.NativeClassPtr, "indices");
				StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeMethodInfoPtr_get_capacity_Private_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>>.NativeClassPtr, 100664315);
				StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeMethodInfoPtr_set_capacity_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>>.NativeClassPtr, 100664316);
				StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeMethodInfoPtr_LocalInit_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>>.NativeClassPtr, 100664317);
				StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeMethodInfoPtr_Create_Public_Static_AnimationDataSet_2_TTimingData_TStyleData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>>.NativeClassPtr, 100664318);
				StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeMethodInfoPtr_IndexOf_Public_Boolean_VisualElement_StylePropertyId_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>>.NativeClassPtr, 100664319);
				StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeMethodInfoPtr_Add_Public_Void_VisualElement_StylePropertyId_TTimingData_TStyleData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>>.NativeClassPtr, 100664320);
				StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeMethodInfoPtr_Remove_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>>.NativeClassPtr, 100664321);
				StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeMethodInfoPtr_Replace_Public_Void_Int32_TTimingData_TStyleData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>>.NativeClassPtr, 100664322);
				StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeMethodInfoPtr_RemoveAll_Public_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>>.NativeClassPtr, 100664323);
				StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeMethodInfoPtr_RemoveAll_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>>.NativeClassPtr, 100664324);
				StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeMethodInfoPtr_GetActivePropertiesForElement_Public_Void_VisualElement_List_1_StylePropertyId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>>.NativeClassPtr, 100664325);
			}

			// Token: 0x06000826 RID: 2086 RVA: 0x0000679C File Offset: 0x0000499C
			public AnimationDataSet(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000827 RID: 2087 RVA: 0x0002ADF0 File Offset: 0x00028FF0
			public AnimationDataSet()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>>.NativeClassPtr))
			{
			}

			// Token: 0x17000293 RID: 659
			// (get) Token: 0x06000828 RID: 2088 RVA: 0x0002AE04 File Offset: 0x00029004
			// (set) Token: 0x06000829 RID: 2089 RVA: 0x0002AE38 File Offset: 0x00029038
			public unsafe Il2CppReferenceArray<VisualElement> elements
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeFieldInfoPtr_elements);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<VisualElement>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeFieldInfoPtr_elements), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000294 RID: 660
			// (get) Token: 0x0600082A RID: 2090 RVA: 0x0002AE60 File Offset: 0x00029060
			// (set) Token: 0x0600082B RID: 2091 RVA: 0x0002AE94 File Offset: 0x00029094
			public unsafe Il2CppStructArray<UnityEngine.UIElements.StyleSheets.StylePropertyId> properties
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeFieldInfoPtr_properties);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<UnityEngine.UIElements.StyleSheets.StylePropertyId>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeFieldInfoPtr_properties), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000295 RID: 661
			// (get) Token: 0x0600082C RID: 2092 RVA: 0x0002AEBC File Offset: 0x000290BC
			// (set) Token: 0x0600082D RID: 2093 RVA: 0x0002AEE5 File Offset: 0x000290E5
			public unsafe Il2CppArrayBase<TTimingData> timing
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeFieldInfoPtr_timing);
					return Il2CppArrayBase<TTimingData>.WrapNativeGenericArrayPointer(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeFieldInfoPtr_timing), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000296 RID: 662
			// (get) Token: 0x0600082E RID: 2094 RVA: 0x0002AF0C File Offset: 0x0002910C
			// (set) Token: 0x0600082F RID: 2095 RVA: 0x0002AF35 File Offset: 0x00029135
			public unsafe Il2CppArrayBase<TStyleData> style
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeFieldInfoPtr_style);
					return Il2CppArrayBase<TStyleData>.WrapNativeGenericArrayPointer(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeFieldInfoPtr_style), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000297 RID: 663
			// (get) Token: 0x06000830 RID: 2096 RVA: 0x0002AF5C File Offset: 0x0002915C
			// (set) Token: 0x06000831 RID: 2097 RVA: 0x0002AF84 File Offset: 0x00029184
			public unsafe int count
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeFieldInfoPtr_count);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeFieldInfoPtr_count)) = value;
				}
			}

			// Token: 0x17000298 RID: 664
			// (get) Token: 0x06000832 RID: 2098 RVA: 0x0002AFA8 File Offset: 0x000291A8
			// (set) Token: 0x06000833 RID: 2099 RVA: 0x0002AFDC File Offset: 0x000291DC
			public unsafe Dictionary<StylePropertyAnimationSystem.ElementPropertyPair, int> indices
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeFieldInfoPtr_indices);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<StylePropertyAnimationSystem.ElementPropertyPair, int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.AnimationDataSet<TTimingData, TStyleData>.NativeFieldInfoPtr_indices), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000605 RID: 1541
			private static readonly IntPtr NativeFieldInfoPtr_elements;

			// Token: 0x04000606 RID: 1542
			private static readonly IntPtr NativeFieldInfoPtr_properties;

			// Token: 0x04000607 RID: 1543
			private static readonly IntPtr NativeFieldInfoPtr_timing;

			// Token: 0x04000608 RID: 1544
			private static readonly IntPtr NativeFieldInfoPtr_style;

			// Token: 0x04000609 RID: 1545
			private static readonly IntPtr NativeFieldInfoPtr_count;

			// Token: 0x0400060A RID: 1546
			private static readonly IntPtr NativeFieldInfoPtr_indices;

			// Token: 0x0400060B RID: 1547
			private static readonly IntPtr NativeMethodInfoPtr_get_capacity_Private_get_Int32_0;

			// Token: 0x0400060C RID: 1548
			private static readonly IntPtr NativeMethodInfoPtr_set_capacity_Private_set_Void_Int32_0;

			// Token: 0x0400060D RID: 1549
			private static readonly IntPtr NativeMethodInfoPtr_LocalInit_Private_Void_0;

			// Token: 0x0400060E RID: 1550
			private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_AnimationDataSet_2_TTimingData_TStyleData_0;

			// Token: 0x0400060F RID: 1551
			private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Public_Boolean_VisualElement_StylePropertyId_byref_Int32_0;

			// Token: 0x04000610 RID: 1552
			private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Void_VisualElement_StylePropertyId_TTimingData_TStyleData_0;

			// Token: 0x04000611 RID: 1553
			private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Void_Int32_0;

			// Token: 0x04000612 RID: 1554
			private static readonly IntPtr NativeMethodInfoPtr_Replace_Public_Void_Int32_TTimingData_TStyleData_0;

			// Token: 0x04000613 RID: 1555
			private static readonly IntPtr NativeMethodInfoPtr_RemoveAll_Public_Void_VisualElement_0;

			// Token: 0x04000614 RID: 1556
			private static readonly IntPtr NativeMethodInfoPtr_RemoveAll_Public_Void_0;

			// Token: 0x04000615 RID: 1557
			private static readonly IntPtr NativeMethodInfoPtr_GetActivePropertiesForElement_Public_Void_VisualElement_List_1_StylePropertyId_0;
		}

		// Token: 0x0200009C RID: 156
		public sealed class ElementPropertyPair : ValueType
		{
			// Token: 0x06000834 RID: 2100 RVA: 0x0002B004 File Offset: 0x00029204
			[CallerCount(24)]
			[CachedScanResults(RefRangeStart = 560081, RefRangeEnd = 560105, XrefRangeStart = 560081, XrefRangeEnd = 560105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ElementPropertyPair(VisualElement element, UnityEngine.UIElements.StyleSheets.StylePropertyId property)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StylePropertyAnimationSystem.ElementPropertyPair>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref property;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ElementPropertyPair.NativeMethodInfoPtr__ctor_Public_Void_VisualElement_StylePropertyId_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000835 RID: 2101 RVA: 0x0002B080 File Offset: 0x00029280
			// Note: this type is marked as 'beforefieldinit'.
			static ElementPropertyPair()
			{
				Il2CppClassPointerStore<StylePropertyAnimationSystem.ElementPropertyPair>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, "ElementPropertyPair");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StylePropertyAnimationSystem.ElementPropertyPair>.NativeClassPtr);
				StylePropertyAnimationSystem.ElementPropertyPair.NativeFieldInfoPtr_Comparer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.ElementPropertyPair>.NativeClassPtr, "Comparer");
				StylePropertyAnimationSystem.ElementPropertyPair.NativeFieldInfoPtr_element = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.ElementPropertyPair>.NativeClassPtr, "element");
				StylePropertyAnimationSystem.ElementPropertyPair.NativeFieldInfoPtr_property = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.ElementPropertyPair>.NativeClassPtr, "property");
				StylePropertyAnimationSystem.ElementPropertyPair.NativeMethodInfoPtr__ctor_Public_Void_VisualElement_StylePropertyId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ElementPropertyPair>.NativeClassPtr, 100664326);
			}

			// Token: 0x06000836 RID: 2102 RVA: 0x0000679C File Offset: 0x0000499C
			public ElementPropertyPair(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000837 RID: 2103 RVA: 0x0002B0FB File Offset: 0x000292FB
			public ElementPropertyPair()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StylePropertyAnimationSystem.ElementPropertyPair>.NativeClassPtr))
			{
			}

			// Token: 0x1700029A RID: 666
			// (get) Token: 0x06000838 RID: 2104 RVA: 0x0002B110 File Offset: 0x00029310
			// (set) Token: 0x06000839 RID: 2105 RVA: 0x0002B13B File Offset: 0x0002933B
			public unsafe static IEqualityComparer<StylePropertyAnimationSystem.ElementPropertyPair> Comparer
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(StylePropertyAnimationSystem.ElementPropertyPair.NativeFieldInfoPtr_Comparer, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEqualityComparer<StylePropertyAnimationSystem.ElementPropertyPair>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(StylePropertyAnimationSystem.ElementPropertyPair.NativeFieldInfoPtr_Comparer, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700029B RID: 667
			// (get) Token: 0x0600083A RID: 2106 RVA: 0x0002B150 File Offset: 0x00029350
			// (set) Token: 0x0600083B RID: 2107 RVA: 0x0002B184 File Offset: 0x00029384
			public unsafe VisualElement element
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.ElementPropertyPair.NativeFieldInfoPtr_element);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.ElementPropertyPair.NativeFieldInfoPtr_element), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700029C RID: 668
			// (get) Token: 0x0600083C RID: 2108 RVA: 0x0002B1AC File Offset: 0x000293AC
			// (set) Token: 0x0600083D RID: 2109 RVA: 0x0002B1D4 File Offset: 0x000293D4
			public unsafe UnityEngine.UIElements.StyleSheets.StylePropertyId property
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.ElementPropertyPair.NativeFieldInfoPtr_property);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.ElementPropertyPair.NativeFieldInfoPtr_property)) = value;
				}
			}

			// Token: 0x04000616 RID: 1558
			private static readonly IntPtr NativeFieldInfoPtr_Comparer;

			// Token: 0x04000617 RID: 1559
			private static readonly IntPtr NativeFieldInfoPtr_element;

			// Token: 0x04000618 RID: 1560
			private static readonly IntPtr NativeFieldInfoPtr_property;

			// Token: 0x04000619 RID: 1561
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_VisualElement_StylePropertyId_0;

			// Token: 0x0200009D RID: 157
			public class EqualityComparer : Object
			{
				// Token: 0x0600083E RID: 2110 RVA: 0x0002B1F8 File Offset: 0x000293F8
				[CallerCount(0)]
				public unsafe virtual bool Equals(StylePropertyAnimationSystem.ElementPropertyPair x, StylePropertyAnimationSystem.ElementPropertyPair y)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(x));
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(y));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ElementPropertyPair.EqualityComparer.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ElementPropertyPair_ElementPropertyPair_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600083F RID: 2111 RVA: 0x0002B284 File Offset: 0x00029484
				[CallerCount(0)]
				public unsafe virtual int GetHashCode(StylePropertyAnimationSystem.ElementPropertyPair obj)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(obj));
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ElementPropertyPair.EqualityComparer.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_ElementPropertyPair_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x06000840 RID: 2112 RVA: 0x0002B2F0 File Offset: 0x000294F0
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe EqualityComparer()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StylePropertyAnimationSystem.ElementPropertyPair.EqualityComparer>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ElementPropertyPair.EqualityComparer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000841 RID: 2113 RVA: 0x0002B33C File Offset: 0x0002953C
				// Note: this type is marked as 'beforefieldinit'.
				static EqualityComparer()
				{
					Il2CppClassPointerStore<StylePropertyAnimationSystem.ElementPropertyPair.EqualityComparer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StylePropertyAnimationSystem.ElementPropertyPair>.NativeClassPtr, "EqualityComparer");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StylePropertyAnimationSystem.ElementPropertyPair.EqualityComparer>.NativeClassPtr);
					StylePropertyAnimationSystem.ElementPropertyPair.EqualityComparer.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ElementPropertyPair_ElementPropertyPair_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ElementPropertyPair.EqualityComparer>.NativeClassPtr, 100664328);
					StylePropertyAnimationSystem.ElementPropertyPair.EqualityComparer.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_ElementPropertyPair_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ElementPropertyPair.EqualityComparer>.NativeClassPtr, 100664329);
					StylePropertyAnimationSystem.ElementPropertyPair.EqualityComparer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ElementPropertyPair.EqualityComparer>.NativeClassPtr, 100664330);
				}

				// Token: 0x06000842 RID: 2114 RVA: 0x000022B4 File Offset: 0x000004B4
				public EqualityComparer(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x0400061A RID: 1562
				private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ElementPropertyPair_ElementPropertyPair_0;

				// Token: 0x0400061B RID: 1563
				private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_ElementPropertyPair_0;

				// Token: 0x0400061C RID: 1564
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
			}
		}

		// Token: 0x0200009E RID: 158
		public class Values : Object
		{
			// Token: 0x06000843 RID: 2115 RVA: 0x0002B3A4 File Offset: 0x000295A4
			[CallerCount(0)]
			public unsafe virtual void CancelAllAnimations()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StylePropertyAnimationSystem.Values.NativeMethodInfoPtr_CancelAllAnimations_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000844 RID: 2116 RVA: 0x0002B3F4 File Offset: 0x000295F4
			[CallerCount(0)]
			public unsafe virtual void CancelAllAnimations(VisualElement ve)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StylePropertyAnimationSystem.Values.NativeMethodInfoPtr_CancelAllAnimations_Public_Abstract_Virtual_New_Void_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000845 RID: 2117 RVA: 0x0002B458 File Offset: 0x00029658
			[CallerCount(0)]
			public unsafe virtual void CancelAnimation(VisualElement ve, UnityEngine.UIElements.StyleSheets.StylePropertyId id)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StylePropertyAnimationSystem.Values.NativeMethodInfoPtr_CancelAnimation_Public_Abstract_Virtual_New_Void_VisualElement_StylePropertyId_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000846 RID: 2118 RVA: 0x0002B4D0 File Offset: 0x000296D0
			[CallerCount(0)]
			public unsafe virtual void UpdateAnimation(VisualElement ve, UnityEngine.UIElements.StyleSheets.StylePropertyId id)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StylePropertyAnimationSystem.Values.NativeMethodInfoPtr_UpdateAnimation_Public_Abstract_Virtual_New_Void_VisualElement_StylePropertyId_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000847 RID: 2119 RVA: 0x0002B548 File Offset: 0x00029748
			[CallerCount(0)]
			public unsafe virtual void GetAllAnimations(VisualElement ve, List<UnityEngine.UIElements.StyleSheets.StylePropertyId> outPropertyIds)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(outPropertyIds);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StylePropertyAnimationSystem.Values.NativeMethodInfoPtr_GetAllAnimations_Public_Abstract_Virtual_New_Void_VisualElement_List_1_StylePropertyId_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000848 RID: 2120 RVA: 0x0002B5C4 File Offset: 0x000297C4
			[CallerCount(0)]
			public unsafe virtual void Update(long currentTimeMs)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref currentTimeMs;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StylePropertyAnimationSystem.Values.NativeMethodInfoPtr_Update_Public_Abstract_Virtual_New_Void_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000849 RID: 2121 RVA: 0x0002B624 File Offset: 0x00029824
			[CallerCount(0)]
			public unsafe virtual void UpdateValues()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StylePropertyAnimationSystem.Values.NativeMethodInfoPtr_UpdateValues_Protected_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600084A RID: 2122 RVA: 0x0002B674 File Offset: 0x00029874
			[CallerCount(0)]
			public unsafe virtual void UpdateComputedStyle()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StylePropertyAnimationSystem.Values.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600084B RID: 2123 RVA: 0x0002B6C4 File Offset: 0x000298C4
			[CallerCount(0)]
			public unsafe virtual void UpdateComputedStyle(int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref i;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StylePropertyAnimationSystem.Values.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Abstract_Virtual_New_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600084C RID: 2124 RVA: 0x0002B724 File Offset: 0x00029924
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Values()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.Values.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600084D RID: 2125 RVA: 0x0002B770 File Offset: 0x00029970
			// Note: this type is marked as 'beforefieldinit'.
			static Values()
			{
				Il2CppClassPointerStore<StylePropertyAnimationSystem.Values>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, "Values");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values>.NativeClassPtr);
				StylePropertyAnimationSystem.Values.NativeMethodInfoPtr_CancelAllAnimations_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values>.NativeClassPtr, 100664331);
				StylePropertyAnimationSystem.Values.NativeMethodInfoPtr_CancelAllAnimations_Public_Abstract_Virtual_New_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values>.NativeClassPtr, 100664332);
				StylePropertyAnimationSystem.Values.NativeMethodInfoPtr_CancelAnimation_Public_Abstract_Virtual_New_Void_VisualElement_StylePropertyId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values>.NativeClassPtr, 100664333);
				StylePropertyAnimationSystem.Values.NativeMethodInfoPtr_UpdateAnimation_Public_Abstract_Virtual_New_Void_VisualElement_StylePropertyId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values>.NativeClassPtr, 100664334);
				StylePropertyAnimationSystem.Values.NativeMethodInfoPtr_GetAllAnimations_Public_Abstract_Virtual_New_Void_VisualElement_List_1_StylePropertyId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values>.NativeClassPtr, 100664335);
				StylePropertyAnimationSystem.Values.NativeMethodInfoPtr_Update_Public_Abstract_Virtual_New_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values>.NativeClassPtr, 100664336);
				StylePropertyAnimationSystem.Values.NativeMethodInfoPtr_UpdateValues_Protected_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values>.NativeClassPtr, 100664337);
				StylePropertyAnimationSystem.Values.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values>.NativeClassPtr, 100664338);
				StylePropertyAnimationSystem.Values.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Abstract_Virtual_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values>.NativeClassPtr, 100664339);
				StylePropertyAnimationSystem.Values.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values>.NativeClassPtr, 100664340);
			}

			// Token: 0x0600084E RID: 2126 RVA: 0x000022B4 File Offset: 0x000004B4
			public Values(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400061D RID: 1565
			private static readonly IntPtr NativeMethodInfoPtr_CancelAllAnimations_Public_Abstract_Virtual_New_Void_0;

			// Token: 0x0400061E RID: 1566
			private static readonly IntPtr NativeMethodInfoPtr_CancelAllAnimations_Public_Abstract_Virtual_New_Void_VisualElement_0;

			// Token: 0x0400061F RID: 1567
			private static readonly IntPtr NativeMethodInfoPtr_CancelAnimation_Public_Abstract_Virtual_New_Void_VisualElement_StylePropertyId_0;

			// Token: 0x04000620 RID: 1568
			private static readonly IntPtr NativeMethodInfoPtr_UpdateAnimation_Public_Abstract_Virtual_New_Void_VisualElement_StylePropertyId_0;

			// Token: 0x04000621 RID: 1569
			private static readonly IntPtr NativeMethodInfoPtr_GetAllAnimations_Public_Abstract_Virtual_New_Void_VisualElement_List_1_StylePropertyId_0;

			// Token: 0x04000622 RID: 1570
			private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Abstract_Virtual_New_Void_Int64_0;

			// Token: 0x04000623 RID: 1571
			private static readonly IntPtr NativeMethodInfoPtr_UpdateValues_Protected_Abstract_Virtual_New_Void_0;

			// Token: 0x04000624 RID: 1572
			private static readonly IntPtr NativeMethodInfoPtr_UpdateComputedStyle_Protected_Abstract_Virtual_New_Void_0;

			// Token: 0x04000625 RID: 1573
			private static readonly IntPtr NativeMethodInfoPtr_UpdateComputedStyle_Protected_Abstract_Virtual_New_Void_Int32_0;

			// Token: 0x04000626 RID: 1574
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
		}

		// Token: 0x0200009F RID: 159
		public class Values<T> : StylePropertyAnimationSystem.Values
		{
			// Token: 0x170002A2 RID: 674
			// (get) Token: 0x0600084F RID: 2127 RVA: 0x0002B864 File Offset: 0x00029A64
			public unsafe bool isEmpty
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_get_isEmpty_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170002A3 RID: 675
			// (get) Token: 0x06000850 RID: 2128 RVA: 0x0002B8B4 File Offset: 0x00029AB4
			public unsafe virtual Func<T, T, bool> SameFunc
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_get_SameFunc_Public_Abstract_Virtual_New_get_Func_3_T_T_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<T, T, bool>>(intPtr3) : null;
				}
			}

			// Token: 0x06000851 RID: 2129 RVA: 0x0002B918 File Offset: 0x00029B18
			[CallerCount(0)]
			public unsafe virtual bool ConvertUnits(VisualElement owner, UnityEngine.UIElements.StyleSheets.StylePropertyId prop, ref T a, ref T b)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(owner);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref prop;
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(a);
				ptr2 = &intPtr;
				ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(b);
				ptr3 = &intPtr2;
				IntPtr intPtr4;
				IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_ConvertUnits_Protected_Virtual_New_Boolean_VisualElement_StylePropertyId_byref_T_byref_T_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
				Il2CppException.RaiseExceptionIfNecessary(intPtr4);
				IntPtr intPtr5 = intPtr;
				a = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr5, false, false));
				IntPtr intPtr6 = intPtr2;
				b = ((intPtr6 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr6, false, false));
				return *IL2CPP.il2cpp_object_unbox(intPtr3);
			}

			// Token: 0x06000852 RID: 2130 RVA: 0x0002BA14 File Offset: 0x00029C14
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630533, XrefRangeEnd = 630546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Values()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000853 RID: 2131 RVA: 0x0002BA60 File Offset: 0x00029C60
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630546, XrefRangeEnd = 630549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SwapFrameStates()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_SwapFrameStates_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000854 RID: 2132 RVA: 0x0002BAA4 File Offset: 0x00029CA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630549, XrefRangeEnd = 630563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void QueueEvent(EventBase evt, StylePropertyAnimationSystem.ElementPropertyPair epp)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(epp));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_QueueEvent_Private_Void_EventBase_ElementPropertyPair_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000855 RID: 2133 RVA: 0x0002BB1C File Offset: 0x00029D1C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630563, XrefRangeEnd = 630571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void ClearEventQueue(StylePropertyAnimationSystem.ElementPropertyPair epp)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(epp));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_ClearEventQueue_Private_Void_ElementPropertyPair_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000856 RID: 2134 RVA: 0x0002BB7C File Offset: 0x00029D7C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630571, XrefRangeEnd = 630592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void QueueTransitionRunEvent(VisualElement ve, int runningIndex)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref runningIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_QueueTransitionRunEvent_Private_Void_VisualElement_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000857 RID: 2135 RVA: 0x0002BBE8 File Offset: 0x00029DE8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630592, XrefRangeEnd = 630613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void QueueTransitionStartEvent(VisualElement ve, int runningIndex)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref runningIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_QueueTransitionStartEvent_Private_Void_VisualElement_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000858 RID: 2136 RVA: 0x0002BC54 File Offset: 0x00029E54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630613, XrefRangeEnd = 630634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void QueueTransitionEndEvent(VisualElement ve, int runningIndex)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref runningIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_QueueTransitionEndEvent_Private_Void_VisualElement_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000859 RID: 2137 RVA: 0x0002BCC0 File Offset: 0x00029EC0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630634, XrefRangeEnd = 630651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void QueueTransitionCancelEvent(VisualElement ve, int runningIndex, long panelElapsedMs)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref runningIndex;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref panelElapsedMs;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_QueueTransitionCancelEvent_Private_Void_VisualElement_Int32_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600085A RID: 2138 RVA: 0x0002BD40 File Offset: 0x00029F40
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630651, XrefRangeEnd = 630663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SendTransitionCancelEvent(VisualElement ve, int runningIndex, long panelElapsedMs)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref runningIndex;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref panelElapsedMs;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_SendTransitionCancelEvent_Private_Void_VisualElement_Int32_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600085B RID: 2139 RVA: 0x0002BDC0 File Offset: 0x00029FC0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630663, XrefRangeEnd = 630687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void CancelAllAnimations()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_CancelAllAnimations_Public_Virtual_Final_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600085C RID: 2140 RVA: 0x0002BE04 File Offset: 0x0002A004
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630687, XrefRangeEnd = 630709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void CancelAllAnimations(VisualElement ve)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_CancelAllAnimations_Public_Virtual_Final_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600085D RID: 2141 RVA: 0x0002BE60 File Offset: 0x0002A060
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630709, XrefRangeEnd = 630724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void CancelAnimation(VisualElement ve, UnityEngine.UIElements.StyleSheets.StylePropertyId id)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_CancelAnimation_Public_Virtual_Final_Void_VisualElement_StylePropertyId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600085E RID: 2142 RVA: 0x0002BECC File Offset: 0x0002A0CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630724, XrefRangeEnd = 630725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void UpdateAnimation(VisualElement ve, UnityEngine.UIElements.StyleSheets.StylePropertyId id)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_UpdateAnimation_Public_Virtual_Final_Void_VisualElement_StylePropertyId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600085F RID: 2143 RVA: 0x0002BF38 File Offset: 0x0002A138
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630725, XrefRangeEnd = 630735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void GetAllAnimations(VisualElement ve, List<UnityEngine.UIElements.StyleSheets.StylePropertyId> outPropertyIds)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(outPropertyIds);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_GetAllAnimations_Public_Virtual_Final_Void_VisualElement_List_1_StylePropertyId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000860 RID: 2144 RVA: 0x0002BFAC File Offset: 0x0002A1AC
			[CallerCount(0)]
			public unsafe float ComputeReversingShorteningFactor(int oldIndex)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref oldIndex;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_ComputeReversingShorteningFactor_Private_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000861 RID: 2145 RVA: 0x0002C010 File Offset: 0x0002A210
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630735, XrefRangeEnd = 630736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int ComputeReversingDuration(int newTransitionDurationMs, float newReversingShorteningFactor)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref newTransitionDurationMs;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newReversingShorteningFactor;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_ComputeReversingDuration_Private_Int32_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000862 RID: 2146 RVA: 0x0002C088 File Offset: 0x0002A288
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630736, XrefRangeEnd = 630737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int ComputeReversingDelay(int delayMs, float newReversingShorteningFactor)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref delayMs;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newReversingShorteningFactor;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_ComputeReversingDelay_Private_Int32_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000863 RID: 2147 RVA: 0x0002C100 File Offset: 0x0002A300
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630737, XrefRangeEnd = 630771, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool StartTransition(VisualElement owner, UnityEngine.UIElements.StyleSheets.StylePropertyId prop, T startValue, T endValue, int durationMs, int delayMs, Func<float, float> easingCurve, long currentTimeMs)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(owner);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref prop;
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = startValue;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref startValue;
				}
				ptr2 = intPtr;
				ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr2;
				if (!typeof(T).IsValueType)
				{
					T t2 = endValue;
					intPtr2 = ((t2 is string) ? IL2CPP.ManagedStringToIl2Cpp(t2 as string) : IL2CPP.Il2CppObjectBaseToPtr(t2 as Il2CppObjectBase));
				}
				else
				{
					intPtr2 = ref endValue;
				}
				ptr3 = intPtr2;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationMs;
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delayMs;
				ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(easingCurve);
				ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref currentTimeMs;
				IntPtr intPtr4;
				IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_StartTransition_Public_Boolean_VisualElement_StylePropertyId_T_T_Int32_Int32_Func_2_Single_Single_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
				Il2CppException.RaiseExceptionIfNecessary(intPtr4);
				return *IL2CPP.il2cpp_object_unbox(intPtr3);
			}

			// Token: 0x06000864 RID: 2148 RVA: 0x0002C278 File Offset: 0x0002A478
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630771, XrefRangeEnd = 630784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void ForceComputedStyleEndValue(int runningIndex)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref runningIndex;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_ForceComputedStyleEndValue_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000865 RID: 2149 RVA: 0x0002C2CC File Offset: 0x0002A4CC
			[CallerCount(0)]
			public unsafe override void Update(long currentTimeMs)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref currentTimeMs;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_Update_Public_Virtual_Final_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000866 RID: 2150 RVA: 0x0002C320 File Offset: 0x0002A520
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630784, XrefRangeEnd = 630812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void ProcessEventQueue()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_ProcessEventQueue_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000867 RID: 2151 RVA: 0x0002C364 File Offset: 0x0002A564
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630812, XrefRangeEnd = 630831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void UpdateProgress(long currentTimeMs)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref currentTimeMs;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_UpdateProgress_Private_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000868 RID: 2152 RVA: 0x0002C3B8 File Offset: 0x0002A5B8
			// Note: this type is marked as 'beforefieldinit'.
			static Values()
			{
				Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, "Values`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>>.NativeClassPtr);
				StylePropertyAnimationSystem.Values<T>.NativeFieldInfoPtr_m_CurrentTimeMs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>>.NativeClassPtr, "m_CurrentTimeMs");
				StylePropertyAnimationSystem.Values<T>.NativeFieldInfoPtr_m_CurrentFrameEventsState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>>.NativeClassPtr, "m_CurrentFrameEventsState");
				StylePropertyAnimationSystem.Values<T>.NativeFieldInfoPtr_m_NextFrameEventsState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>>.NativeClassPtr, "m_NextFrameEventsState");
				StylePropertyAnimationSystem.Values<T>.NativeFieldInfoPtr_running = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>>.NativeClassPtr, "running");
				StylePropertyAnimationSystem.Values<T>.NativeFieldInfoPtr_completed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>>.NativeClassPtr, "completed");
				StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_get_isEmpty_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>>.NativeClassPtr, 100664341);
				StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_get_SameFunc_Public_Abstract_Virtual_New_get_Func_3_T_T_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>>.NativeClassPtr, 100664342);
				StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_ConvertUnits_Protected_Virtual_New_Boolean_VisualElement_StylePropertyId_byref_T_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>>.NativeClassPtr, 100664343);
				StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>>.NativeClassPtr, 100664344);
				StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_SwapFrameStates_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>>.NativeClassPtr, 100664345);
				StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_QueueEvent_Private_Void_EventBase_ElementPropertyPair_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>>.NativeClassPtr, 100664346);
				StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_ClearEventQueue_Private_Void_ElementPropertyPair_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>>.NativeClassPtr, 100664347);
				StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_QueueTransitionRunEvent_Private_Void_VisualElement_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>>.NativeClassPtr, 100664348);
				StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_QueueTransitionStartEvent_Private_Void_VisualElement_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>>.NativeClassPtr, 100664349);
				StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_QueueTransitionEndEvent_Private_Void_VisualElement_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>>.NativeClassPtr, 100664350);
				StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_QueueTransitionCancelEvent_Private_Void_VisualElement_Int32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>>.NativeClassPtr, 100664351);
				StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_SendTransitionCancelEvent_Private_Void_VisualElement_Int32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>>.NativeClassPtr, 100664352);
				StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_CancelAllAnimations_Public_Virtual_Final_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>>.NativeClassPtr, 100664353);
				StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_CancelAllAnimations_Public_Virtual_Final_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>>.NativeClassPtr, 100664354);
				StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_CancelAnimation_Public_Virtual_Final_Void_VisualElement_StylePropertyId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>>.NativeClassPtr, 100664355);
				StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_UpdateAnimation_Public_Virtual_Final_Void_VisualElement_StylePropertyId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>>.NativeClassPtr, 100664356);
				StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_GetAllAnimations_Public_Virtual_Final_Void_VisualElement_List_1_StylePropertyId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>>.NativeClassPtr, 100664357);
				StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_ComputeReversingShorteningFactor_Private_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>>.NativeClassPtr, 100664358);
				StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_ComputeReversingDuration_Private_Int32_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>>.NativeClassPtr, 100664359);
				StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_ComputeReversingDelay_Private_Int32_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>>.NativeClassPtr, 100664360);
				StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_StartTransition_Public_Boolean_VisualElement_StylePropertyId_T_T_Int32_Int32_Func_2_Single_Single_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>>.NativeClassPtr, 100664361);
				StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_ForceComputedStyleEndValue_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>>.NativeClassPtr, 100664362);
				StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_Update_Public_Virtual_Final_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>>.NativeClassPtr, 100664363);
				StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_ProcessEventQueue_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>>.NativeClassPtr, 100664364);
				StylePropertyAnimationSystem.Values<T>.NativeMethodInfoPtr_UpdateProgress_Private_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>>.NativeClassPtr, 100664365);
			}

			// Token: 0x06000869 RID: 2153 RVA: 0x0002C676 File Offset: 0x0002A876
			public Values(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700029D RID: 669
			// (get) Token: 0x0600086A RID: 2154 RVA: 0x0002C680 File Offset: 0x0002A880
			// (set) Token: 0x0600086B RID: 2155 RVA: 0x0002C6A8 File Offset: 0x0002A8A8
			public unsafe long m_CurrentTimeMs
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.NativeFieldInfoPtr_m_CurrentTimeMs);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.NativeFieldInfoPtr_m_CurrentTimeMs)) = value;
				}
			}

			// Token: 0x1700029E RID: 670
			// (get) Token: 0x0600086C RID: 2156 RVA: 0x0002C6CC File Offset: 0x0002A8CC
			// (set) Token: 0x0600086D RID: 2157 RVA: 0x0002C700 File Offset: 0x0002A900
			public unsafe StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState m_CurrentFrameEventsState
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.NativeFieldInfoPtr_m_CurrentFrameEventsState);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.NativeFieldInfoPtr_m_CurrentFrameEventsState), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700029F RID: 671
			// (get) Token: 0x0600086E RID: 2158 RVA: 0x0002C728 File Offset: 0x0002A928
			// (set) Token: 0x0600086F RID: 2159 RVA: 0x0002C75C File Offset: 0x0002A95C
			public unsafe StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState m_NextFrameEventsState
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.NativeFieldInfoPtr_m_NextFrameEventsState);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.NativeFieldInfoPtr_m_NextFrameEventsState), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002A0 RID: 672
			// (get) Token: 0x06000870 RID: 2160 RVA: 0x0002C784 File Offset: 0x0002A984
			// (set) Token: 0x06000871 RID: 2161 RVA: 0x0002C7B6 File Offset: 0x0002A9B6
			public StylePropertyAnimationSystem.AnimationDataSet<StylePropertyAnimationSystem.Values<T>.TimingData, StylePropertyAnimationSystem.Values<T>.StyleData> running
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.NativeFieldInfoPtr_running);
					return new StylePropertyAnimationSystem.AnimationDataSet<StylePropertyAnimationSystem.Values<T>.TimingData, StylePropertyAnimationSystem.Values<T>.StyleData>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StylePropertyAnimationSystem.AnimationDataSet<StylePropertyAnimationSystem.Values<T>.TimingData, StylePropertyAnimationSystem.Values<T>.StyleData>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.NativeFieldInfoPtr_running), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<StylePropertyAnimationSystem.AnimationDataSet<StylePropertyAnimationSystem.Values<T>.TimingData, StylePropertyAnimationSystem.Values<T>.StyleData>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170002A1 RID: 673
			// (get) Token: 0x06000872 RID: 2162 RVA: 0x0002C7EC File Offset: 0x0002A9EC
			// (set) Token: 0x06000873 RID: 2163 RVA: 0x0002C81E File Offset: 0x0002AA1E
			public StylePropertyAnimationSystem.AnimationDataSet<StylePropertyAnimationSystem.Values<T>.EmptyData, T> completed
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.NativeFieldInfoPtr_completed);
					return new StylePropertyAnimationSystem.AnimationDataSet<StylePropertyAnimationSystem.Values<T>.EmptyData, T>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StylePropertyAnimationSystem.AnimationDataSet<StylePropertyAnimationSystem.Values<T>.EmptyData, T>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.NativeFieldInfoPtr_completed), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<StylePropertyAnimationSystem.AnimationDataSet<StylePropertyAnimationSystem.Values<T>.EmptyData, T>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04000627 RID: 1575
			private static readonly IntPtr NativeFieldInfoPtr_m_CurrentTimeMs;

			// Token: 0x04000628 RID: 1576
			private static readonly IntPtr NativeFieldInfoPtr_m_CurrentFrameEventsState;

			// Token: 0x04000629 RID: 1577
			private static readonly IntPtr NativeFieldInfoPtr_m_NextFrameEventsState;

			// Token: 0x0400062A RID: 1578
			private static readonly IntPtr NativeFieldInfoPtr_running;

			// Token: 0x0400062B RID: 1579
			private static readonly IntPtr NativeFieldInfoPtr_completed;

			// Token: 0x0400062C RID: 1580
			private static readonly IntPtr NativeMethodInfoPtr_get_isEmpty_Public_get_Boolean_0;

			// Token: 0x0400062D RID: 1581
			private static readonly IntPtr NativeMethodInfoPtr_get_SameFunc_Public_Abstract_Virtual_New_get_Func_3_T_T_Boolean_0;

			// Token: 0x0400062E RID: 1582
			private static readonly IntPtr NativeMethodInfoPtr_ConvertUnits_Protected_Virtual_New_Boolean_VisualElement_StylePropertyId_byref_T_byref_T_0;

			// Token: 0x0400062F RID: 1583
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

			// Token: 0x04000630 RID: 1584
			private static readonly IntPtr NativeMethodInfoPtr_SwapFrameStates_Private_Void_0;

			// Token: 0x04000631 RID: 1585
			private static readonly IntPtr NativeMethodInfoPtr_QueueEvent_Private_Void_EventBase_ElementPropertyPair_0;

			// Token: 0x04000632 RID: 1586
			private static readonly IntPtr NativeMethodInfoPtr_ClearEventQueue_Private_Void_ElementPropertyPair_0;

			// Token: 0x04000633 RID: 1587
			private static readonly IntPtr NativeMethodInfoPtr_QueueTransitionRunEvent_Private_Void_VisualElement_Int32_0;

			// Token: 0x04000634 RID: 1588
			private static readonly IntPtr NativeMethodInfoPtr_QueueTransitionStartEvent_Private_Void_VisualElement_Int32_0;

			// Token: 0x04000635 RID: 1589
			private static readonly IntPtr NativeMethodInfoPtr_QueueTransitionEndEvent_Private_Void_VisualElement_Int32_0;

			// Token: 0x04000636 RID: 1590
			private static readonly IntPtr NativeMethodInfoPtr_QueueTransitionCancelEvent_Private_Void_VisualElement_Int32_Int64_0;

			// Token: 0x04000637 RID: 1591
			private static readonly IntPtr NativeMethodInfoPtr_SendTransitionCancelEvent_Private_Void_VisualElement_Int32_Int64_0;

			// Token: 0x04000638 RID: 1592
			private static readonly IntPtr NativeMethodInfoPtr_CancelAllAnimations_Public_Virtual_Final_Void_0;

			// Token: 0x04000639 RID: 1593
			private static readonly IntPtr NativeMethodInfoPtr_CancelAllAnimations_Public_Virtual_Final_Void_VisualElement_0;

			// Token: 0x0400063A RID: 1594
			private static readonly IntPtr NativeMethodInfoPtr_CancelAnimation_Public_Virtual_Final_Void_VisualElement_StylePropertyId_0;

			// Token: 0x0400063B RID: 1595
			private static readonly IntPtr NativeMethodInfoPtr_UpdateAnimation_Public_Virtual_Final_Void_VisualElement_StylePropertyId_0;

			// Token: 0x0400063C RID: 1596
			private static readonly IntPtr NativeMethodInfoPtr_GetAllAnimations_Public_Virtual_Final_Void_VisualElement_List_1_StylePropertyId_0;

			// Token: 0x0400063D RID: 1597
			private static readonly IntPtr NativeMethodInfoPtr_ComputeReversingShorteningFactor_Private_Single_Int32_0;

			// Token: 0x0400063E RID: 1598
			private static readonly IntPtr NativeMethodInfoPtr_ComputeReversingDuration_Private_Int32_Int32_Single_0;

			// Token: 0x0400063F RID: 1599
			private static readonly IntPtr NativeMethodInfoPtr_ComputeReversingDelay_Private_Int32_Int32_Single_0;

			// Token: 0x04000640 RID: 1600
			private static readonly IntPtr NativeMethodInfoPtr_StartTransition_Public_Boolean_VisualElement_StylePropertyId_T_T_Int32_Int32_Func_2_Single_Single_Int64_0;

			// Token: 0x04000641 RID: 1601
			private static readonly IntPtr NativeMethodInfoPtr_ForceComputedStyleEndValue_Private_Void_Int32_0;

			// Token: 0x04000642 RID: 1602
			private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Virtual_Final_Void_Int64_0;

			// Token: 0x04000643 RID: 1603
			private static readonly IntPtr NativeMethodInfoPtr_ProcessEventQueue_Private_Void_0;

			// Token: 0x04000644 RID: 1604
			private static readonly IntPtr NativeMethodInfoPtr_UpdateProgress_Private_Void_Int64_0;

			// Token: 0x020000A0 RID: 160
			public class TransitionEventsFrameState : Object
			{
				// Token: 0x06000874 RID: 2164 RVA: 0x0002C854 File Offset: 0x0002AA54
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630363, XrefRangeEnd = 630372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe static Queue<EventBase> GetPooledQueue()
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.NativeMethodInfoPtr_GetPooledQueue_Public_Static_Queue_1_EventBase_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Queue<EventBase>>(intPtr3) : null;
				}

				// Token: 0x06000875 RID: 2165 RVA: 0x0002C89C File Offset: 0x0002AA9C
				[CallerCount(0)]
				public unsafe void RegisterChange()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.NativeMethodInfoPtr_RegisterChange_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000876 RID: 2166 RVA: 0x0002C8E0 File Offset: 0x0002AAE0
				[CallerCount(3)]
				[CachedScanResults(RefRangeStart = 630372, RefRangeEnd = 630375, XrefRangeStart = 630372, XrefRangeEnd = 630372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void UnregisterChange()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.NativeMethodInfoPtr_UnregisterChange_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000877 RID: 2167 RVA: 0x0002C924 File Offset: 0x0002AB24
				[CallerCount(0)]
				public unsafe bool StateChanged()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.NativeMethodInfoPtr_StateChanged_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000878 RID: 2168 RVA: 0x0002C974 File Offset: 0x0002AB74
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630375, XrefRangeEnd = 630407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void Clear()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000879 RID: 2169 RVA: 0x0002C9B8 File Offset: 0x0002ABB8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630407, XrefRangeEnd = 630533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe TransitionEventsFrameState()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600087A RID: 2170 RVA: 0x0002CA04 File Offset: 0x0002AC04
				// Note: this type is marked as 'beforefieldinit'.
				static TransitionEventsFrameState()
				{
					Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>>.NativeClassPtr, "TransitionEventsFrameState"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState>.NativeClassPtr);
					StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.NativeFieldInfoPtr_k_EventQueuePool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState>.NativeClassPtr, "k_EventQueuePool");
					StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.NativeFieldInfoPtr_elementPropertyStateDelta = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState>.NativeClassPtr, "elementPropertyStateDelta");
					StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.NativeFieldInfoPtr_elementPropertyQueuedEvents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState>.NativeClassPtr, "elementPropertyQueuedEvents");
					StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.NativeFieldInfoPtr_panel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState>.NativeClassPtr, "panel");
					StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.NativeFieldInfoPtr_m_ChangesCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState>.NativeClassPtr, "m_ChangesCount");
					StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.NativeMethodInfoPtr_GetPooledQueue_Public_Static_Queue_1_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState>.NativeClassPtr, 100664366);
					StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.NativeMethodInfoPtr_RegisterChange_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState>.NativeClassPtr, 100664367);
					StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.NativeMethodInfoPtr_UnregisterChange_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState>.NativeClassPtr, 100664368);
					StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.NativeMethodInfoPtr_StateChanged_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState>.NativeClassPtr, 100664369);
					StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState>.NativeClassPtr, 100664370);
					StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState>.NativeClassPtr, 100664371);
				}

				// Token: 0x0600087B RID: 2171 RVA: 0x000022B4 File Offset: 0x000004B4
				public TransitionEventsFrameState(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170002A4 RID: 676
				// (get) Token: 0x0600087C RID: 2172 RVA: 0x0002CB48 File Offset: 0x0002AD48
				// (set) Token: 0x0600087D RID: 2173 RVA: 0x0002CB73 File Offset: 0x0002AD73
				public unsafe static ObjectPool<Queue<EventBase>> k_EventQueuePool
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.NativeFieldInfoPtr_k_EventQueuePool, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPool<Queue<EventBase>>>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.NativeFieldInfoPtr_k_EventQueuePool, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170002A5 RID: 677
				// (get) Token: 0x0600087E RID: 2174 RVA: 0x0002CB88 File Offset: 0x0002AD88
				// (set) Token: 0x0600087F RID: 2175 RVA: 0x0002CBBC File Offset: 0x0002ADBC
				public unsafe Dictionary<StylePropertyAnimationSystem.ElementPropertyPair, StylePropertyAnimationSystem.TransitionState> elementPropertyStateDelta
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.NativeFieldInfoPtr_elementPropertyStateDelta);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<StylePropertyAnimationSystem.ElementPropertyPair, StylePropertyAnimationSystem.TransitionState>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.NativeFieldInfoPtr_elementPropertyStateDelta), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170002A6 RID: 678
				// (get) Token: 0x06000880 RID: 2176 RVA: 0x0002CBE4 File Offset: 0x0002ADE4
				// (set) Token: 0x06000881 RID: 2177 RVA: 0x0002CC18 File Offset: 0x0002AE18
				public unsafe Dictionary<StylePropertyAnimationSystem.ElementPropertyPair, Queue<EventBase>> elementPropertyQueuedEvents
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.NativeFieldInfoPtr_elementPropertyQueuedEvents);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<StylePropertyAnimationSystem.ElementPropertyPair, Queue<EventBase>>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.NativeFieldInfoPtr_elementPropertyQueuedEvents), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170002A7 RID: 679
				// (get) Token: 0x06000882 RID: 2178 RVA: 0x0002CC40 File Offset: 0x0002AE40
				// (set) Token: 0x06000883 RID: 2179 RVA: 0x0002CC74 File Offset: 0x0002AE74
				public unsafe IPanel panel
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.NativeFieldInfoPtr_panel);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IPanel>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.NativeFieldInfoPtr_panel), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170002A8 RID: 680
				// (get) Token: 0x06000884 RID: 2180 RVA: 0x0002CC9C File Offset: 0x0002AE9C
				// (set) Token: 0x06000885 RID: 2181 RVA: 0x0002CCC4 File Offset: 0x0002AEC4
				public unsafe int m_ChangesCount
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.NativeFieldInfoPtr_m_ChangesCount);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.NativeFieldInfoPtr_m_ChangesCount)) = value;
					}
				}

				// Token: 0x04000645 RID: 1605
				private static readonly IntPtr NativeFieldInfoPtr_k_EventQueuePool;

				// Token: 0x04000646 RID: 1606
				private static readonly IntPtr NativeFieldInfoPtr_elementPropertyStateDelta;

				// Token: 0x04000647 RID: 1607
				private static readonly IntPtr NativeFieldInfoPtr_elementPropertyQueuedEvents;

				// Token: 0x04000648 RID: 1608
				private static readonly IntPtr NativeFieldInfoPtr_panel;

				// Token: 0x04000649 RID: 1609
				private static readonly IntPtr NativeFieldInfoPtr_m_ChangesCount;

				// Token: 0x0400064A RID: 1610
				private static readonly IntPtr NativeMethodInfoPtr_GetPooledQueue_Public_Static_Queue_1_EventBase_0;

				// Token: 0x0400064B RID: 1611
				private static readonly IntPtr NativeMethodInfoPtr_RegisterChange_Public_Void_0;

				// Token: 0x0400064C RID: 1612
				private static readonly IntPtr NativeMethodInfoPtr_UnregisterChange_Public_Void_0;

				// Token: 0x0400064D RID: 1613
				private static readonly IntPtr NativeMethodInfoPtr_StateChanged_Public_Boolean_0;

				// Token: 0x0400064E RID: 1614
				private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

				// Token: 0x0400064F RID: 1615
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x020000A1 RID: 161
				[ObfuscatedName("UnityEngine.UIElements.StylePropertyAnimationSystem/Values`1/TransitionEventsFrameState/<>c")]
				[Serializable]
				public sealed class ObjectCompilerGeneratedNPrivateSealed1TUnique : Object
				{
					// Token: 0x06000886 RID: 2182 RVA: 0x0002CCE8 File Offset: 0x0002AEE8
					[CallerCount(2066)]
					[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					public unsafe ObjectCompilerGeneratedNPrivateSealed1TUnique()
						: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.ObjectCompilerGeneratedNPrivateSealed1TUnique>.NativeClassPtr))
					{
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.ObjectCompilerGeneratedNPrivateSealed1TUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}

					// Token: 0x06000887 RID: 2183 RVA: 0x0002CD34 File Offset: 0x0002AF34
					[CallerCount(0)]
					[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630357, XrefRangeEnd = 630363, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					public unsafe Queue<EventBase> __cctor_b__11_0()
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.ObjectCompilerGeneratedNPrivateSealed1TUnique.NativeMethodInfoPtr___cctor_b__11_0_Internal_Queue_1_EventBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<Queue<EventBase>>(intPtr3) : null;
					}

					// Token: 0x06000888 RID: 2184 RVA: 0x0002CD8C File Offset: 0x0002AF8C
					// Note: this type is marked as 'beforefieldinit'.
					static ObjectCompilerGeneratedNPrivateSealed1TUnique()
					{
						Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.ObjectCompilerGeneratedNPrivateSealed1TUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState>.NativeClassPtr, "<>c"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
						IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.ObjectCompilerGeneratedNPrivateSealed1TUnique>.NativeClassPtr);
						StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.ObjectCompilerGeneratedNPrivateSealed1TUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.ObjectCompilerGeneratedNPrivateSealed1TUnique>.NativeClassPtr, "<>9");
						StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.ObjectCompilerGeneratedNPrivateSealed1TUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.ObjectCompilerGeneratedNPrivateSealed1TUnique>.NativeClassPtr, 100664374);
						StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.ObjectCompilerGeneratedNPrivateSealed1TUnique.NativeMethodInfoPtr___cctor_b__11_0_Internal_Queue_1_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.ObjectCompilerGeneratedNPrivateSealed1TUnique>.NativeClassPtr, 100664375);
					}

					// Token: 0x06000889 RID: 2185 RVA: 0x000022B4 File Offset: 0x000004B4
					public ObjectCompilerGeneratedNPrivateSealed1TUnique(IntPtr pointer)
						: base(pointer)
					{
					}

					// Token: 0x170002A9 RID: 681
					// (get) Token: 0x0600088A RID: 2186 RVA: 0x0002CE30 File Offset: 0x0002B030
					// (set) Token: 0x0600088B RID: 2187 RVA: 0x0002CE5B File Offset: 0x0002B05B
					public unsafe static StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.ObjectCompilerGeneratedNPrivateSealed1TUnique __9
					{
						get
						{
							IntPtr intPtr;
							IL2CPP.il2cpp_field_static_get_value(StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.ObjectCompilerGeneratedNPrivateSealed1TUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
							IntPtr intPtr2 = intPtr;
							return (intPtr2 != 0) ? Il2CppObjectPool.Get<StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.ObjectCompilerGeneratedNPrivateSealed1TUnique>(intPtr2) : null;
						}
						set
						{
							IL2CPP.il2cpp_field_static_set_value(StylePropertyAnimationSystem.Values<T>.TransitionEventsFrameState.ObjectCompilerGeneratedNPrivateSealed1TUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
						}
					}

					// Token: 0x04000650 RID: 1616
					private static readonly IntPtr NativeFieldInfoPtr___9;

					// Token: 0x04000651 RID: 1617
					private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

					// Token: 0x04000652 RID: 1618
					private static readonly IntPtr NativeMethodInfoPtr___cctor_b__11_0_Internal_Queue_1_EventBase_0;
				}
			}

			// Token: 0x020000A2 RID: 162
			public sealed class TimingData : ValueType
			{
				// Token: 0x0600088C RID: 2188 RVA: 0x0002CE70 File Offset: 0x0002B070
				// Note: this type is marked as 'beforefieldinit'.
				static TimingData()
				{
					Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.TimingData>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>>.NativeClassPtr, "TimingData"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.TimingData>.NativeClassPtr);
					StylePropertyAnimationSystem.Values<T>.TimingData.NativeFieldInfoPtr_startTimeMs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.TimingData>.NativeClassPtr, "startTimeMs");
					StylePropertyAnimationSystem.Values<T>.TimingData.NativeFieldInfoPtr_durationMs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.TimingData>.NativeClassPtr, "durationMs");
					StylePropertyAnimationSystem.Values<T>.TimingData.NativeFieldInfoPtr_easingCurve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.TimingData>.NativeClassPtr, "easingCurve");
					StylePropertyAnimationSystem.Values<T>.TimingData.NativeFieldInfoPtr_easedProgress = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.TimingData>.NativeClassPtr, "easedProgress");
					StylePropertyAnimationSystem.Values<T>.TimingData.NativeFieldInfoPtr_reversingShorteningFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.TimingData>.NativeClassPtr, "reversingShorteningFactor");
					StylePropertyAnimationSystem.Values<T>.TimingData.NativeFieldInfoPtr_isStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.TimingData>.NativeClassPtr, "isStarted");
					StylePropertyAnimationSystem.Values<T>.TimingData.NativeFieldInfoPtr_delayMs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.TimingData>.NativeClassPtr, "delayMs");
				}

				// Token: 0x0600088D RID: 2189 RVA: 0x0000679C File Offset: 0x0000499C
				public TimingData(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x0600088E RID: 2190 RVA: 0x0002CF62 File Offset: 0x0002B162
				public TimingData()
					: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.TimingData>.NativeClassPtr))
				{
				}

				// Token: 0x170002AA RID: 682
				// (get) Token: 0x0600088F RID: 2191 RVA: 0x0002CF74 File Offset: 0x0002B174
				// (set) Token: 0x06000890 RID: 2192 RVA: 0x0002CF9C File Offset: 0x0002B19C
				public unsafe long startTimeMs
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.TimingData.NativeFieldInfoPtr_startTimeMs);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.TimingData.NativeFieldInfoPtr_startTimeMs)) = value;
					}
				}

				// Token: 0x170002AB RID: 683
				// (get) Token: 0x06000891 RID: 2193 RVA: 0x0002CFC0 File Offset: 0x0002B1C0
				// (set) Token: 0x06000892 RID: 2194 RVA: 0x0002CFE8 File Offset: 0x0002B1E8
				public unsafe int durationMs
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.TimingData.NativeFieldInfoPtr_durationMs);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.TimingData.NativeFieldInfoPtr_durationMs)) = value;
					}
				}

				// Token: 0x170002AC RID: 684
				// (get) Token: 0x06000893 RID: 2195 RVA: 0x0002D00C File Offset: 0x0002B20C
				// (set) Token: 0x06000894 RID: 2196 RVA: 0x0002D040 File Offset: 0x0002B240
				public unsafe Func<float, float> easingCurve
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.TimingData.NativeFieldInfoPtr_easingCurve);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<float, float>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.TimingData.NativeFieldInfoPtr_easingCurve), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170002AD RID: 685
				// (get) Token: 0x06000895 RID: 2197 RVA: 0x0002D068 File Offset: 0x0002B268
				// (set) Token: 0x06000896 RID: 2198 RVA: 0x0002D090 File Offset: 0x0002B290
				public unsafe float easedProgress
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.TimingData.NativeFieldInfoPtr_easedProgress);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.TimingData.NativeFieldInfoPtr_easedProgress)) = value;
					}
				}

				// Token: 0x170002AE RID: 686
				// (get) Token: 0x06000897 RID: 2199 RVA: 0x0002D0B4 File Offset: 0x0002B2B4
				// (set) Token: 0x06000898 RID: 2200 RVA: 0x0002D0DC File Offset: 0x0002B2DC
				public unsafe float reversingShorteningFactor
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.TimingData.NativeFieldInfoPtr_reversingShorteningFactor);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.TimingData.NativeFieldInfoPtr_reversingShorteningFactor)) = value;
					}
				}

				// Token: 0x170002AF RID: 687
				// (get) Token: 0x06000899 RID: 2201 RVA: 0x0002D100 File Offset: 0x0002B300
				// (set) Token: 0x0600089A RID: 2202 RVA: 0x0002D128 File Offset: 0x0002B328
				public unsafe bool isStarted
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.TimingData.NativeFieldInfoPtr_isStarted);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.TimingData.NativeFieldInfoPtr_isStarted)) = value;
					}
				}

				// Token: 0x170002B0 RID: 688
				// (get) Token: 0x0600089B RID: 2203 RVA: 0x0002D14C File Offset: 0x0002B34C
				// (set) Token: 0x0600089C RID: 2204 RVA: 0x0002D174 File Offset: 0x0002B374
				public unsafe int delayMs
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.TimingData.NativeFieldInfoPtr_delayMs);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.TimingData.NativeFieldInfoPtr_delayMs)) = value;
					}
				}

				// Token: 0x04000653 RID: 1619
				private static readonly IntPtr NativeFieldInfoPtr_startTimeMs;

				// Token: 0x04000654 RID: 1620
				private static readonly IntPtr NativeFieldInfoPtr_durationMs;

				// Token: 0x04000655 RID: 1621
				private static readonly IntPtr NativeFieldInfoPtr_easingCurve;

				// Token: 0x04000656 RID: 1622
				private static readonly IntPtr NativeFieldInfoPtr_easedProgress;

				// Token: 0x04000657 RID: 1623
				private static readonly IntPtr NativeFieldInfoPtr_reversingShorteningFactor;

				// Token: 0x04000658 RID: 1624
				private static readonly IntPtr NativeFieldInfoPtr_isStarted;

				// Token: 0x04000659 RID: 1625
				private static readonly IntPtr NativeFieldInfoPtr_delayMs;
			}

			// Token: 0x020000A3 RID: 163
			public sealed class StyleData : ValueType
			{
				// Token: 0x0600089D RID: 2205 RVA: 0x0002D198 File Offset: 0x0002B398
				// Note: this type is marked as 'beforefieldinit'.
				static StyleData()
				{
					Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.StyleData>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>>.NativeClassPtr, "StyleData"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.StyleData>.NativeClassPtr);
					StylePropertyAnimationSystem.Values<T>.StyleData.NativeFieldInfoPtr_startValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.StyleData>.NativeClassPtr, "startValue");
					StylePropertyAnimationSystem.Values<T>.StyleData.NativeFieldInfoPtr_endValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.StyleData>.NativeClassPtr, "endValue");
					StylePropertyAnimationSystem.Values<T>.StyleData.NativeFieldInfoPtr_reversingAdjustedStartValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.StyleData>.NativeClassPtr, "reversingAdjustedStartValue");
					StylePropertyAnimationSystem.Values<T>.StyleData.NativeFieldInfoPtr_currentValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.StyleData>.NativeClassPtr, "currentValue");
				}

				// Token: 0x0600089E RID: 2206 RVA: 0x0000679C File Offset: 0x0000499C
				public StyleData(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x0600089F RID: 2207 RVA: 0x0002D24E File Offset: 0x0002B44E
				public StyleData()
					: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.StyleData>.NativeClassPtr))
				{
				}

				// Token: 0x170002B1 RID: 689
				// (get) Token: 0x060008A0 RID: 2208 RVA: 0x0002D260 File Offset: 0x0002B460
				// (set) Token: 0x060008A1 RID: 2209 RVA: 0x0002D28C File Offset: 0x0002B48C
				public unsafe T startValue
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.StyleData.NativeFieldInfoPtr_startValue);
						return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.StyleData.NativeFieldInfoPtr_startValue);
						Type typeFromHandle = typeof(T);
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

				// Token: 0x170002B2 RID: 690
				// (get) Token: 0x060008A2 RID: 2210 RVA: 0x0002D348 File Offset: 0x0002B548
				// (set) Token: 0x060008A3 RID: 2211 RVA: 0x0002D374 File Offset: 0x0002B574
				public unsafe T endValue
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.StyleData.NativeFieldInfoPtr_endValue);
						return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.StyleData.NativeFieldInfoPtr_endValue);
						Type typeFromHandle = typeof(T);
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

				// Token: 0x170002B3 RID: 691
				// (get) Token: 0x060008A4 RID: 2212 RVA: 0x0002D430 File Offset: 0x0002B630
				// (set) Token: 0x060008A5 RID: 2213 RVA: 0x0002D45C File Offset: 0x0002B65C
				public unsafe T reversingAdjustedStartValue
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.StyleData.NativeFieldInfoPtr_reversingAdjustedStartValue);
						return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.StyleData.NativeFieldInfoPtr_reversingAdjustedStartValue);
						Type typeFromHandle = typeof(T);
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

				// Token: 0x170002B4 RID: 692
				// (get) Token: 0x060008A6 RID: 2214 RVA: 0x0002D518 File Offset: 0x0002B718
				// (set) Token: 0x060008A7 RID: 2215 RVA: 0x0002D544 File Offset: 0x0002B744
				public unsafe T currentValue
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.StyleData.NativeFieldInfoPtr_currentValue);
						return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.Values<T>.StyleData.NativeFieldInfoPtr_currentValue);
						Type typeFromHandle = typeof(T);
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

				// Token: 0x0400065A RID: 1626
				private static readonly IntPtr NativeFieldInfoPtr_startValue;

				// Token: 0x0400065B RID: 1627
				private static readonly IntPtr NativeFieldInfoPtr_endValue;

				// Token: 0x0400065C RID: 1628
				private static readonly IntPtr NativeFieldInfoPtr_reversingAdjustedStartValue;

				// Token: 0x0400065D RID: 1629
				private static readonly IntPtr NativeFieldInfoPtr_currentValue;
			}

			// Token: 0x020000A4 RID: 164
			public sealed class EmptyData : ValueType
			{
				// Token: 0x060008A8 RID: 2216 RVA: 0x0002D600 File Offset: 0x0002B800
				// Note: this type is marked as 'beforefieldinit'.
				static EmptyData()
				{
					Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.EmptyData>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>>.NativeClassPtr, "EmptyData"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.EmptyData>.NativeClassPtr);
					StylePropertyAnimationSystem.Values<T>.EmptyData.NativeFieldInfoPtr_Default = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.EmptyData>.NativeClassPtr, "Default");
				}

				// Token: 0x060008A9 RID: 2217 RVA: 0x0000679C File Offset: 0x0000499C
				public EmptyData(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x060008AA RID: 2218 RVA: 0x0002D67A File Offset: 0x0002B87A
				public EmptyData()
					: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.EmptyData>.NativeClassPtr))
				{
				}

				// Token: 0x170002B5 RID: 693
				// (get) Token: 0x060008AB RID: 2219 RVA: 0x0002D68C File Offset: 0x0002B88C
				// (set) Token: 0x060008AC RID: 2220 RVA: 0x0002D6CF File Offset: 0x0002B8CF
				public unsafe static StylePropertyAnimationSystem.Values<T>.EmptyData Default
				{
					get
					{
						IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.EmptyData>.NativeClassPtr, (UIntPtr)0)];
						IL2CPP.il2cpp_field_static_get_value(StylePropertyAnimationSystem.Values<T>.EmptyData.NativeFieldInfoPtr_Default, intPtr);
						return new StylePropertyAnimationSystem.Values<T>.EmptyData(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StylePropertyAnimationSystem.Values<T>.EmptyData>.NativeClassPtr, intPtr));
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(StylePropertyAnimationSystem.Values<T>.EmptyData.NativeFieldInfoPtr_Default, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
					}
				}

				// Token: 0x0400065E RID: 1630
				private static readonly IntPtr NativeFieldInfoPtr_Default;
			}
		}

		// Token: 0x020000A5 RID: 165
		public class ValuesFloat : StylePropertyAnimationSystem.Values<float>
		{
			// Token: 0x170002B7 RID: 695
			// (get) Token: 0x060008AD RID: 2221 RVA: 0x0002D6EC File Offset: 0x0002B8EC
			public unsafe override Func<float, float, bool> SameFunc
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StylePropertyAnimationSystem.ValuesFloat.NativeMethodInfoPtr_get_SameFunc_Public_Virtual_get_Func_3_Single_Single_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<float, float, bool>>(intPtr3) : null;
				}
			}

			// Token: 0x060008AE RID: 2222 RVA: 0x0002D750 File Offset: 0x0002B950
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630831, XrefRangeEnd = 630832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool IsSame(float a, float b)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref a;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesFloat.NativeMethodInfoPtr_IsSame_Private_Static_Boolean_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060008AF RID: 2223 RVA: 0x0002D7B8 File Offset: 0x0002B9B8
			[CallerCount(0)]
			public unsafe static float Lerp(float a, float b, float t)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref a;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesFloat.NativeMethodInfoPtr_Lerp_Private_Static_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060008B0 RID: 2224 RVA: 0x0002D834 File Offset: 0x0002BA34
			[CallerCount(0)]
			public unsafe override void UpdateValues()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesFloat.NativeMethodInfoPtr_UpdateValues_Protected_Virtual_Final_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008B1 RID: 2225 RVA: 0x0002D878 File Offset: 0x0002BA78
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630832, XrefRangeEnd = 630833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void UpdateComputedStyle()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesFloat.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008B2 RID: 2226 RVA: 0x0002D8BC File Offset: 0x0002BABC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630833, XrefRangeEnd = 630834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void UpdateComputedStyle(int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref i;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesFloat.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060008B3 RID: 2227 RVA: 0x0002D910 File Offset: 0x0002BB10
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630834, XrefRangeEnd = 630845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ValuesFloat()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesFloat>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesFloat.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008B4 RID: 2228 RVA: 0x0002D95C File Offset: 0x0002BB5C
			// Note: this type is marked as 'beforefieldinit'.
			static ValuesFloat()
			{
				Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesFloat>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, "ValuesFloat");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesFloat>.NativeClassPtr);
				StylePropertyAnimationSystem.ValuesFloat.NativeFieldInfoPtr_field_Private_Func_3_Single_Single_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesFloat>.NativeClassPtr, "<SameFunc>k__BackingField");
				StylePropertyAnimationSystem.ValuesFloat.NativeMethodInfoPtr_get_SameFunc_Public_Virtual_get_Func_3_Single_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesFloat>.NativeClassPtr, 100664377);
				StylePropertyAnimationSystem.ValuesFloat.NativeMethodInfoPtr_IsSame_Private_Static_Boolean_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesFloat>.NativeClassPtr, 100664378);
				StylePropertyAnimationSystem.ValuesFloat.NativeMethodInfoPtr_Lerp_Private_Static_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesFloat>.NativeClassPtr, 100664379);
				StylePropertyAnimationSystem.ValuesFloat.NativeMethodInfoPtr_UpdateValues_Protected_Virtual_Final_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesFloat>.NativeClassPtr, 100664380);
				StylePropertyAnimationSystem.ValuesFloat.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesFloat>.NativeClassPtr, 100664381);
				StylePropertyAnimationSystem.ValuesFloat.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesFloat>.NativeClassPtr, 100664382);
				StylePropertyAnimationSystem.ValuesFloat.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesFloat>.NativeClassPtr, 100664383);
			}

			// Token: 0x060008B5 RID: 2229 RVA: 0x0002DA27 File Offset: 0x0002BC27
			public ValuesFloat(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002B6 RID: 694
			// (get) Token: 0x060008B6 RID: 2230 RVA: 0x0002DA30 File Offset: 0x0002BC30
			// (set) Token: 0x060008B7 RID: 2231 RVA: 0x0002DA64 File Offset: 0x0002BC64
			public unsafe Func<float, float, bool> field_Private_Func_3_Single_Single_Boolean_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.ValuesFloat.NativeFieldInfoPtr_field_Private_Func_3_Single_Single_Boolean_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<float, float, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.ValuesFloat.NativeFieldInfoPtr_field_Private_Func_3_Single_Single_Boolean_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400065F RID: 1631
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Func_3_Single_Single_Boolean_0;

			// Token: 0x04000660 RID: 1632
			private static readonly IntPtr NativeMethodInfoPtr_get_SameFunc_Public_Virtual_get_Func_3_Single_Single_Boolean_0;

			// Token: 0x04000661 RID: 1633
			private static readonly IntPtr NativeMethodInfoPtr_IsSame_Private_Static_Boolean_Single_Single_0;

			// Token: 0x04000662 RID: 1634
			private static readonly IntPtr NativeMethodInfoPtr_Lerp_Private_Static_Single_Single_Single_Single_0;

			// Token: 0x04000663 RID: 1635
			private static readonly IntPtr NativeMethodInfoPtr_UpdateValues_Protected_Virtual_Final_Void_0;

			// Token: 0x04000664 RID: 1636
			private static readonly IntPtr NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_0;

			// Token: 0x04000665 RID: 1637
			private static readonly IntPtr NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_Int32_0;

			// Token: 0x04000666 RID: 1638
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000A6 RID: 166
		public class ValuesInt : StylePropertyAnimationSystem.Values<int>
		{
			// Token: 0x170002B9 RID: 697
			// (get) Token: 0x060008B8 RID: 2232 RVA: 0x0002DA8C File Offset: 0x0002BC8C
			public unsafe override Func<int, int, bool> SameFunc
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StylePropertyAnimationSystem.ValuesInt.NativeMethodInfoPtr_get_SameFunc_Public_Virtual_get_Func_3_Int32_Int32_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<int, int, bool>>(intPtr3) : null;
				}
			}

			// Token: 0x060008B9 RID: 2233 RVA: 0x0002DAF0 File Offset: 0x0002BCF0
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 141888, RefRangeEnd = 141895, XrefRangeStart = 141888, XrefRangeEnd = 141895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool IsSame(int a, int b)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref a;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesInt.NativeMethodInfoPtr_IsSame_Private_Static_Boolean_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060008BA RID: 2234 RVA: 0x0002DB58 File Offset: 0x0002BD58
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630845, XrefRangeEnd = 630849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static int Lerp(int a, int b, float t)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref a;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesInt.NativeMethodInfoPtr_Lerp_Private_Static_Int32_Int32_Int32_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060008BB RID: 2235 RVA: 0x0002DBD4 File Offset: 0x0002BDD4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630849, XrefRangeEnd = 630858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void UpdateValues()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesInt.NativeMethodInfoPtr_UpdateValues_Protected_Virtual_Final_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008BC RID: 2236 RVA: 0x0002DC18 File Offset: 0x0002BE18
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630858, XrefRangeEnd = 630859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void UpdateComputedStyle()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesInt.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008BD RID: 2237 RVA: 0x0002DC5C File Offset: 0x0002BE5C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630859, XrefRangeEnd = 630860, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void UpdateComputedStyle(int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref i;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesInt.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060008BE RID: 2238 RVA: 0x0002DCB0 File Offset: 0x0002BEB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630860, XrefRangeEnd = 630871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ValuesInt()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesInt>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesInt.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008BF RID: 2239 RVA: 0x0002DCFC File Offset: 0x0002BEFC
			// Note: this type is marked as 'beforefieldinit'.
			static ValuesInt()
			{
				Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesInt>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, "ValuesInt");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesInt>.NativeClassPtr);
				StylePropertyAnimationSystem.ValuesInt.NativeFieldInfoPtr_field_Private_Func_3_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesInt>.NativeClassPtr, "<SameFunc>k__BackingField");
				StylePropertyAnimationSystem.ValuesInt.NativeMethodInfoPtr_get_SameFunc_Public_Virtual_get_Func_3_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesInt>.NativeClassPtr, 100664384);
				StylePropertyAnimationSystem.ValuesInt.NativeMethodInfoPtr_IsSame_Private_Static_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesInt>.NativeClassPtr, 100664385);
				StylePropertyAnimationSystem.ValuesInt.NativeMethodInfoPtr_Lerp_Private_Static_Int32_Int32_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesInt>.NativeClassPtr, 100664386);
				StylePropertyAnimationSystem.ValuesInt.NativeMethodInfoPtr_UpdateValues_Protected_Virtual_Final_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesInt>.NativeClassPtr, 100664387);
				StylePropertyAnimationSystem.ValuesInt.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesInt>.NativeClassPtr, 100664388);
				StylePropertyAnimationSystem.ValuesInt.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesInt>.NativeClassPtr, 100664389);
				StylePropertyAnimationSystem.ValuesInt.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesInt>.NativeClassPtr, 100664390);
			}

			// Token: 0x060008C0 RID: 2240 RVA: 0x0002DDC7 File Offset: 0x0002BFC7
			public ValuesInt(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002B8 RID: 696
			// (get) Token: 0x060008C1 RID: 2241 RVA: 0x0002DDD0 File Offset: 0x0002BFD0
			// (set) Token: 0x060008C2 RID: 2242 RVA: 0x0002DE04 File Offset: 0x0002C004
			public unsafe Func<int, int, bool> field_Private_Func_3_Int32_Int32_Boolean_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.ValuesInt.NativeFieldInfoPtr_field_Private_Func_3_Int32_Int32_Boolean_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.ValuesInt.NativeFieldInfoPtr_field_Private_Func_3_Int32_Int32_Boolean_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000667 RID: 1639
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Func_3_Int32_Int32_Boolean_0;

			// Token: 0x04000668 RID: 1640
			private static readonly IntPtr NativeMethodInfoPtr_get_SameFunc_Public_Virtual_get_Func_3_Int32_Int32_Boolean_0;

			// Token: 0x04000669 RID: 1641
			private static readonly IntPtr NativeMethodInfoPtr_IsSame_Private_Static_Boolean_Int32_Int32_0;

			// Token: 0x0400066A RID: 1642
			private static readonly IntPtr NativeMethodInfoPtr_Lerp_Private_Static_Int32_Int32_Int32_Single_0;

			// Token: 0x0400066B RID: 1643
			private static readonly IntPtr NativeMethodInfoPtr_UpdateValues_Protected_Virtual_Final_Void_0;

			// Token: 0x0400066C RID: 1644
			private static readonly IntPtr NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_0;

			// Token: 0x0400066D RID: 1645
			private static readonly IntPtr NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_Int32_0;

			// Token: 0x0400066E RID: 1646
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000A7 RID: 167
		public class ValuesLength : StylePropertyAnimationSystem.Values<Length>
		{
			// Token: 0x170002BB RID: 699
			// (get) Token: 0x060008C3 RID: 2243 RVA: 0x0002DE2C File Offset: 0x0002C02C
			public unsafe override Func<Length, Length, bool> SameFunc
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StylePropertyAnimationSystem.ValuesLength.NativeMethodInfoPtr_get_SameFunc_Public_Virtual_get_Func_3_Length_Length_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<Length, Length, bool>>(intPtr3) : null;
				}
			}

			// Token: 0x060008C4 RID: 2244 RVA: 0x0002DE90 File Offset: 0x0002C090
			[CallerCount(0)]
			public unsafe static bool IsSame(Length a, Length b)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref a;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesLength.NativeMethodInfoPtr_IsSame_Private_Static_Boolean_Length_Length_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060008C5 RID: 2245 RVA: 0x0002DEF8 File Offset: 0x0002C0F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630871, XrefRangeEnd = 630873, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool ConvertUnits(VisualElement owner, UnityEngine.UIElements.StyleSheets.StylePropertyId prop, ref Length a, ref Length b)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(owner);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref prop;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &a;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &b;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesLength.NativeMethodInfoPtr_ConvertUnits_Protected_Virtual_Final_Boolean_VisualElement_StylePropertyId_byref_Length_byref_Length_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060008C6 RID: 2246 RVA: 0x0002DF9C File Offset: 0x0002C19C
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 630874, RefRangeEnd = 630882, XrefRangeStart = 630873, XrefRangeEnd = 630874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static Length Lerp(Length a, Length b, float t)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref a;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesLength.NativeMethodInfoPtr_Lerp_Internal_Static_Length_Length_Length_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060008C7 RID: 2247 RVA: 0x0002E018 File Offset: 0x0002C218
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630882, XrefRangeEnd = 630883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void UpdateValues()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesLength.NativeMethodInfoPtr_UpdateValues_Protected_Virtual_Final_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008C8 RID: 2248 RVA: 0x0002E05C File Offset: 0x0002C25C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630883, XrefRangeEnd = 630884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void UpdateComputedStyle()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesLength.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008C9 RID: 2249 RVA: 0x0002E0A0 File Offset: 0x0002C2A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630884, XrefRangeEnd = 630885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void UpdateComputedStyle(int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref i;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesLength.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060008CA RID: 2250 RVA: 0x0002E0F4 File Offset: 0x0002C2F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630885, XrefRangeEnd = 630896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ValuesLength()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesLength>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesLength.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008CB RID: 2251 RVA: 0x0002E140 File Offset: 0x0002C340
			// Note: this type is marked as 'beforefieldinit'.
			static ValuesLength()
			{
				Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesLength>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, "ValuesLength");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesLength>.NativeClassPtr);
				StylePropertyAnimationSystem.ValuesLength.NativeFieldInfoPtr_field_Private_Func_3_Length_Length_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesLength>.NativeClassPtr, "<SameFunc>k__BackingField");
				StylePropertyAnimationSystem.ValuesLength.NativeMethodInfoPtr_get_SameFunc_Public_Virtual_get_Func_3_Length_Length_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesLength>.NativeClassPtr, 100664391);
				StylePropertyAnimationSystem.ValuesLength.NativeMethodInfoPtr_IsSame_Private_Static_Boolean_Length_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesLength>.NativeClassPtr, 100664392);
				StylePropertyAnimationSystem.ValuesLength.NativeMethodInfoPtr_ConvertUnits_Protected_Virtual_Final_Boolean_VisualElement_StylePropertyId_byref_Length_byref_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesLength>.NativeClassPtr, 100664393);
				StylePropertyAnimationSystem.ValuesLength.NativeMethodInfoPtr_Lerp_Internal_Static_Length_Length_Length_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesLength>.NativeClassPtr, 100664394);
				StylePropertyAnimationSystem.ValuesLength.NativeMethodInfoPtr_UpdateValues_Protected_Virtual_Final_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesLength>.NativeClassPtr, 100664395);
				StylePropertyAnimationSystem.ValuesLength.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesLength>.NativeClassPtr, 100664396);
				StylePropertyAnimationSystem.ValuesLength.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesLength>.NativeClassPtr, 100664397);
				StylePropertyAnimationSystem.ValuesLength.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesLength>.NativeClassPtr, 100664398);
			}

			// Token: 0x060008CC RID: 2252 RVA: 0x0002E21F File Offset: 0x0002C41F
			public ValuesLength(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002BA RID: 698
			// (get) Token: 0x060008CD RID: 2253 RVA: 0x0002E228 File Offset: 0x0002C428
			// (set) Token: 0x060008CE RID: 2254 RVA: 0x0002E25C File Offset: 0x0002C45C
			public unsafe Func<Length, Length, bool> field_Private_Func_3_Length_Length_Boolean_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.ValuesLength.NativeFieldInfoPtr_field_Private_Func_3_Length_Length_Boolean_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Length, Length, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.ValuesLength.NativeFieldInfoPtr_field_Private_Func_3_Length_Length_Boolean_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400066F RID: 1647
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Func_3_Length_Length_Boolean_0;

			// Token: 0x04000670 RID: 1648
			private static readonly IntPtr NativeMethodInfoPtr_get_SameFunc_Public_Virtual_get_Func_3_Length_Length_Boolean_0;

			// Token: 0x04000671 RID: 1649
			private static readonly IntPtr NativeMethodInfoPtr_IsSame_Private_Static_Boolean_Length_Length_0;

			// Token: 0x04000672 RID: 1650
			private static readonly IntPtr NativeMethodInfoPtr_ConvertUnits_Protected_Virtual_Final_Boolean_VisualElement_StylePropertyId_byref_Length_byref_Length_0;

			// Token: 0x04000673 RID: 1651
			private static readonly IntPtr NativeMethodInfoPtr_Lerp_Internal_Static_Length_Length_Length_Single_0;

			// Token: 0x04000674 RID: 1652
			private static readonly IntPtr NativeMethodInfoPtr_UpdateValues_Protected_Virtual_Final_Void_0;

			// Token: 0x04000675 RID: 1653
			private static readonly IntPtr NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_0;

			// Token: 0x04000676 RID: 1654
			private static readonly IntPtr NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_Int32_0;

			// Token: 0x04000677 RID: 1655
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000A8 RID: 168
		public class ValuesColor : StylePropertyAnimationSystem.Values<Color>
		{
			// Token: 0x170002BD RID: 701
			// (get) Token: 0x060008CF RID: 2255 RVA: 0x0002E284 File Offset: 0x0002C484
			public unsafe override Func<Color, Color, bool> SameFunc
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StylePropertyAnimationSystem.ValuesColor.NativeMethodInfoPtr_get_SameFunc_Public_Virtual_get_Func_3_Color_Color_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<Color, Color, bool>>(intPtr3) : null;
				}
			}

			// Token: 0x060008D0 RID: 2256 RVA: 0x0002E2E8 File Offset: 0x0002C4E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630896, XrefRangeEnd = 630900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool IsSame(Color c, Color d)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref c;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref d;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesColor.NativeMethodInfoPtr_IsSame_Private_Static_Boolean_Color_Color_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060008D1 RID: 2257 RVA: 0x0002E350 File Offset: 0x0002C550
			[CallerCount(0)]
			public unsafe static Color Lerp(Color a, Color b, float t)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref a;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesColor.NativeMethodInfoPtr_Lerp_Private_Static_Color_Color_Color_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060008D2 RID: 2258 RVA: 0x0002E3CC File Offset: 0x0002C5CC
			[CallerCount(0)]
			public unsafe override void UpdateValues()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesColor.NativeMethodInfoPtr_UpdateValues_Protected_Virtual_Final_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008D3 RID: 2259 RVA: 0x0002E410 File Offset: 0x0002C610
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630900, XrefRangeEnd = 630901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void UpdateComputedStyle()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesColor.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008D4 RID: 2260 RVA: 0x0002E454 File Offset: 0x0002C654
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630901, XrefRangeEnd = 630902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void UpdateComputedStyle(int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref i;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesColor.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060008D5 RID: 2261 RVA: 0x0002E4A8 File Offset: 0x0002C6A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630902, XrefRangeEnd = 630913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ValuesColor()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesColor>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesColor.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008D6 RID: 2262 RVA: 0x0002E4F4 File Offset: 0x0002C6F4
			// Note: this type is marked as 'beforefieldinit'.
			static ValuesColor()
			{
				Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesColor>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, "ValuesColor");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesColor>.NativeClassPtr);
				StylePropertyAnimationSystem.ValuesColor.NativeFieldInfoPtr_field_Private_Func_3_Color_Color_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesColor>.NativeClassPtr, "<SameFunc>k__BackingField");
				StylePropertyAnimationSystem.ValuesColor.NativeMethodInfoPtr_get_SameFunc_Public_Virtual_get_Func_3_Color_Color_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesColor>.NativeClassPtr, 100664399);
				StylePropertyAnimationSystem.ValuesColor.NativeMethodInfoPtr_IsSame_Private_Static_Boolean_Color_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesColor>.NativeClassPtr, 100664400);
				StylePropertyAnimationSystem.ValuesColor.NativeMethodInfoPtr_Lerp_Private_Static_Color_Color_Color_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesColor>.NativeClassPtr, 100664401);
				StylePropertyAnimationSystem.ValuesColor.NativeMethodInfoPtr_UpdateValues_Protected_Virtual_Final_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesColor>.NativeClassPtr, 100664402);
				StylePropertyAnimationSystem.ValuesColor.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesColor>.NativeClassPtr, 100664403);
				StylePropertyAnimationSystem.ValuesColor.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesColor>.NativeClassPtr, 100664404);
				StylePropertyAnimationSystem.ValuesColor.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesColor>.NativeClassPtr, 100664405);
			}

			// Token: 0x060008D7 RID: 2263 RVA: 0x0002E5BF File Offset: 0x0002C7BF
			public ValuesColor(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002BC RID: 700
			// (get) Token: 0x060008D8 RID: 2264 RVA: 0x0002E5C8 File Offset: 0x0002C7C8
			// (set) Token: 0x060008D9 RID: 2265 RVA: 0x0002E5FC File Offset: 0x0002C7FC
			public unsafe Func<Color, Color, bool> field_Private_Func_3_Color_Color_Boolean_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.ValuesColor.NativeFieldInfoPtr_field_Private_Func_3_Color_Color_Boolean_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Color, Color, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.ValuesColor.NativeFieldInfoPtr_field_Private_Func_3_Color_Color_Boolean_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000678 RID: 1656
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Func_3_Color_Color_Boolean_0;

			// Token: 0x04000679 RID: 1657
			private static readonly IntPtr NativeMethodInfoPtr_get_SameFunc_Public_Virtual_get_Func_3_Color_Color_Boolean_0;

			// Token: 0x0400067A RID: 1658
			private static readonly IntPtr NativeMethodInfoPtr_IsSame_Private_Static_Boolean_Color_Color_0;

			// Token: 0x0400067B RID: 1659
			private static readonly IntPtr NativeMethodInfoPtr_Lerp_Private_Static_Color_Color_Color_Single_0;

			// Token: 0x0400067C RID: 1660
			private static readonly IntPtr NativeMethodInfoPtr_UpdateValues_Protected_Virtual_Final_Void_0;

			// Token: 0x0400067D RID: 1661
			private static readonly IntPtr NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_0;

			// Token: 0x0400067E RID: 1662
			private static readonly IntPtr NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_Int32_0;

			// Token: 0x0400067F RID: 1663
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000A9 RID: 169
		public class ValuesDiscrete<T> : StylePropertyAnimationSystem.Values<T>
		{
			// Token: 0x170002BF RID: 703
			// (get) Token: 0x060008DA RID: 2266 RVA: 0x0002E624 File Offset: 0x0002C824
			public unsafe override Func<T, T, bool> SameFunc
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StylePropertyAnimationSystem.ValuesDiscrete<T>.NativeMethodInfoPtr_get_SameFunc_Public_Virtual_get_Func_3_T_T_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<T, T, bool>>(intPtr3) : null;
				}
			}

			// Token: 0x060008DB RID: 2267 RVA: 0x0002E688 File Offset: 0x0002C888
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630913, XrefRangeEnd = 630915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool IsSame(T a, T b)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = a;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref a;
					}
					ptr2 = intPtr;
				}
				ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr2;
				if (!typeof(T).IsValueType)
				{
					T t2 = b;
					intPtr2 = ((t2 is string) ? IL2CPP.ManagedStringToIl2Cpp(t2 as string) : IL2CPP.Il2CppObjectBaseToPtr(t2 as Il2CppObjectBase));
				}
				else
				{
					intPtr2 = ref b;
				}
				ptr3 = intPtr2;
				IntPtr intPtr4;
				IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesDiscrete<T>.NativeMethodInfoPtr_IsSame_Private_Static_Boolean_T_T_0, 0, (void**)ptr, ref intPtr4);
				Il2CppException.RaiseExceptionIfNecessary(intPtr4);
				return *IL2CPP.il2cpp_object_unbox(intPtr3);
			}

			// Token: 0x060008DC RID: 2268 RVA: 0x0002E774 File Offset: 0x0002C974
			[CallerCount(0)]
			public unsafe static T Lerp(T a, T b, float t)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t2 = a;
						intPtr = ((t2 is string) ? IL2CPP.ManagedStringToIl2Cpp(t2 as string) : IL2CPP.Il2CppObjectBaseToPtr(t2 as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref a;
					}
					ptr2 = intPtr;
				}
				ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr2;
				if (!typeof(T).IsValueType)
				{
					T t3 = b;
					intPtr2 = ((t3 is string) ? IL2CPP.ManagedStringToIl2Cpp(t3 as string) : IL2CPP.Il2CppObjectBaseToPtr(t3 as Il2CppObjectBase));
				}
				else
				{
					intPtr2 = ref b;
				}
				ptr3 = intPtr2;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t;
				IntPtr intPtr4;
				IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesDiscrete<T>.NativeMethodInfoPtr_Lerp_Private_Static_T_T_T_Single_0, 0, (void**)ptr, ref intPtr4);
				Il2CppException.RaiseExceptionIfNecessary(intPtr4);
				return IL2CPP.PointerToValueGeneric<T>(intPtr3, false, true);
			}

			// Token: 0x060008DD RID: 2269 RVA: 0x0002E870 File Offset: 0x0002CA70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630915, XrefRangeEnd = 630916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void UpdateValues()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesDiscrete<T>.NativeMethodInfoPtr_UpdateValues_Protected_Virtual_Final_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008DE RID: 2270 RVA: 0x0002E8B4 File Offset: 0x0002CAB4
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 630944, RefRangeEnd = 630947, XrefRangeStart = 630916, XrefRangeEnd = 630944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ValuesDiscrete()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesDiscrete<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesDiscrete<T>.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008DF RID: 2271 RVA: 0x0002E900 File Offset: 0x0002CB00
			// Note: this type is marked as 'beforefieldinit'.
			static ValuesDiscrete()
			{
				Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesDiscrete<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, "ValuesDiscrete`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesDiscrete<T>>.NativeClassPtr);
				StylePropertyAnimationSystem.ValuesDiscrete<T>.NativeFieldInfoPtr_field_Private_Func_3_T_T_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesDiscrete<T>>.NativeClassPtr, "<SameFunc>k__BackingField");
				StylePropertyAnimationSystem.ValuesDiscrete<T>.NativeMethodInfoPtr_get_SameFunc_Public_Virtual_get_Func_3_T_T_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesDiscrete<T>>.NativeClassPtr, 100664406);
				StylePropertyAnimationSystem.ValuesDiscrete<T>.NativeMethodInfoPtr_IsSame_Private_Static_Boolean_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesDiscrete<T>>.NativeClassPtr, 100664407);
				StylePropertyAnimationSystem.ValuesDiscrete<T>.NativeMethodInfoPtr_Lerp_Private_Static_T_T_T_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesDiscrete<T>>.NativeClassPtr, 100664408);
				StylePropertyAnimationSystem.ValuesDiscrete<T>.NativeMethodInfoPtr_UpdateValues_Protected_Virtual_Final_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesDiscrete<T>>.NativeClassPtr, 100664409);
				StylePropertyAnimationSystem.ValuesDiscrete<T>.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesDiscrete<T>>.NativeClassPtr, 100664410);
			}

			// Token: 0x060008E0 RID: 2272 RVA: 0x0002E9DE File Offset: 0x0002CBDE
			public ValuesDiscrete(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002BE RID: 702
			// (get) Token: 0x060008E1 RID: 2273 RVA: 0x0002E9E8 File Offset: 0x0002CBE8
			// (set) Token: 0x060008E2 RID: 2274 RVA: 0x0002EA1C File Offset: 0x0002CC1C
			public unsafe Func<T, T, bool> field_Private_Func_3_T_T_Boolean_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.ValuesDiscrete<T>.NativeFieldInfoPtr_field_Private_Func_3_T_T_Boolean_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T, T, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.ValuesDiscrete<T>.NativeFieldInfoPtr_field_Private_Func_3_T_T_Boolean_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000680 RID: 1664
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Func_3_T_T_Boolean_0;

			// Token: 0x04000681 RID: 1665
			private static readonly IntPtr NativeMethodInfoPtr_get_SameFunc_Public_Virtual_get_Func_3_T_T_Boolean_0;

			// Token: 0x04000682 RID: 1666
			private static readonly IntPtr NativeMethodInfoPtr_IsSame_Private_Static_Boolean_T_T_0;

			// Token: 0x04000683 RID: 1667
			private static readonly IntPtr NativeMethodInfoPtr_Lerp_Private_Static_T_T_T_Single_0;

			// Token: 0x04000684 RID: 1668
			private static readonly IntPtr NativeMethodInfoPtr_UpdateValues_Protected_Virtual_Final_Void_0;

			// Token: 0x04000685 RID: 1669
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
		}

		// Token: 0x020000AA RID: 170
		public class ValuesBackground : StylePropertyAnimationSystem.ValuesDiscrete<Background>
		{
			// Token: 0x060008E3 RID: 2275 RVA: 0x0002EA44 File Offset: 0x0002CC44
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630947, XrefRangeEnd = 630949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void UpdateComputedStyle()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesBackground.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008E4 RID: 2276 RVA: 0x0002EA88 File Offset: 0x0002CC88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630949, XrefRangeEnd = 630951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void UpdateComputedStyle(int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref i;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesBackground.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060008E5 RID: 2277 RVA: 0x0002EADC File Offset: 0x0002CCDC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630951, XrefRangeEnd = 630954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ValuesBackground()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesBackground>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesBackground.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008E6 RID: 2278 RVA: 0x0002EB28 File Offset: 0x0002CD28
			// Note: this type is marked as 'beforefieldinit'.
			static ValuesBackground()
			{
				Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesBackground>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, "ValuesBackground");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesBackground>.NativeClassPtr);
				StylePropertyAnimationSystem.ValuesBackground.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesBackground>.NativeClassPtr, 100664411);
				StylePropertyAnimationSystem.ValuesBackground.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesBackground>.NativeClassPtr, 100664412);
				StylePropertyAnimationSystem.ValuesBackground.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesBackground>.NativeClassPtr, 100664413);
			}

			// Token: 0x060008E7 RID: 2279 RVA: 0x0002EB8F File Offset: 0x0002CD8F
			public ValuesBackground(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000686 RID: 1670
			private static readonly IntPtr NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_0;

			// Token: 0x04000687 RID: 1671
			private static readonly IntPtr NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_Int32_0;

			// Token: 0x04000688 RID: 1672
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000AB RID: 171
		public class ValuesFontDefinition : StylePropertyAnimationSystem.ValuesDiscrete<FontDefinition>
		{
			// Token: 0x060008E8 RID: 2280 RVA: 0x0002EB98 File Offset: 0x0002CD98
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630954, XrefRangeEnd = 630956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void UpdateComputedStyle()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesFontDefinition.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008E9 RID: 2281 RVA: 0x0002EBDC File Offset: 0x0002CDDC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630956, XrefRangeEnd = 630958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void UpdateComputedStyle(int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref i;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesFontDefinition.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060008EA RID: 2282 RVA: 0x0002EC30 File Offset: 0x0002CE30
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630958, XrefRangeEnd = 630961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ValuesFontDefinition()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesFontDefinition>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesFontDefinition.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008EB RID: 2283 RVA: 0x0002EC7C File Offset: 0x0002CE7C
			// Note: this type is marked as 'beforefieldinit'.
			static ValuesFontDefinition()
			{
				Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesFontDefinition>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, "ValuesFontDefinition");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesFontDefinition>.NativeClassPtr);
				StylePropertyAnimationSystem.ValuesFontDefinition.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesFontDefinition>.NativeClassPtr, 100664414);
				StylePropertyAnimationSystem.ValuesFontDefinition.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesFontDefinition>.NativeClassPtr, 100664415);
				StylePropertyAnimationSystem.ValuesFontDefinition.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesFontDefinition>.NativeClassPtr, 100664416);
			}

			// Token: 0x060008EC RID: 2284 RVA: 0x0002ECE3 File Offset: 0x0002CEE3
			public ValuesFontDefinition(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000689 RID: 1673
			private static readonly IntPtr NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_0;

			// Token: 0x0400068A RID: 1674
			private static readonly IntPtr NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_Int32_0;

			// Token: 0x0400068B RID: 1675
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000AC RID: 172
		public class ValuesFont : StylePropertyAnimationSystem.ValuesDiscrete<Font>
		{
			// Token: 0x060008ED RID: 2285 RVA: 0x0002ECEC File Offset: 0x0002CEEC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630961, XrefRangeEnd = 630963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void UpdateComputedStyle()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesFont.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008EE RID: 2286 RVA: 0x0002ED30 File Offset: 0x0002CF30
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630963, XrefRangeEnd = 630965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void UpdateComputedStyle(int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref i;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesFont.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060008EF RID: 2287 RVA: 0x0002ED84 File Offset: 0x0002CF84
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630965, XrefRangeEnd = 630968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ValuesFont()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesFont>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesFont.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008F0 RID: 2288 RVA: 0x0002EDD0 File Offset: 0x0002CFD0
			// Note: this type is marked as 'beforefieldinit'.
			static ValuesFont()
			{
				Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesFont>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, "ValuesFont");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesFont>.NativeClassPtr);
				StylePropertyAnimationSystem.ValuesFont.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesFont>.NativeClassPtr, 100664417);
				StylePropertyAnimationSystem.ValuesFont.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesFont>.NativeClassPtr, 100664418);
				StylePropertyAnimationSystem.ValuesFont.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesFont>.NativeClassPtr, 100664419);
			}

			// Token: 0x060008F1 RID: 2289 RVA: 0x0002EE37 File Offset: 0x0002D037
			public ValuesFont(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400068C RID: 1676
			private static readonly IntPtr NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_0;

			// Token: 0x0400068D RID: 1677
			private static readonly IntPtr NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_Int32_0;

			// Token: 0x0400068E RID: 1678
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000AD RID: 173
		public class ValuesTextShadow : StylePropertyAnimationSystem.Values<TextShadow>
		{
			// Token: 0x170002C1 RID: 705
			// (get) Token: 0x060008F2 RID: 2290 RVA: 0x0002EE40 File Offset: 0x0002D040
			public unsafe override Func<TextShadow, TextShadow, bool> SameFunc
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StylePropertyAnimationSystem.ValuesTextShadow.NativeMethodInfoPtr_get_SameFunc_Public_Virtual_get_Func_3_TextShadow_TextShadow_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<TextShadow, TextShadow, bool>>(intPtr3) : null;
				}
			}

			// Token: 0x060008F3 RID: 2291 RVA: 0x0002EEA4 File Offset: 0x0002D0A4
			[CallerCount(0)]
			public unsafe static bool IsSame(TextShadow a, TextShadow b)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref a;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesTextShadow.NativeMethodInfoPtr_IsSame_Private_Static_Boolean_TextShadow_TextShadow_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060008F4 RID: 2292 RVA: 0x0002EF0C File Offset: 0x0002D10C
			[CallerCount(0)]
			public unsafe static TextShadow Lerp(TextShadow a, TextShadow b, float t)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref a;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesTextShadow.NativeMethodInfoPtr_Lerp_Private_Static_TextShadow_TextShadow_TextShadow_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060008F5 RID: 2293 RVA: 0x0002EF88 File Offset: 0x0002D188
			[CallerCount(0)]
			public unsafe override void UpdateValues()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesTextShadow.NativeMethodInfoPtr_UpdateValues_Protected_Virtual_Final_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008F6 RID: 2294 RVA: 0x0002EFCC File Offset: 0x0002D1CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630968, XrefRangeEnd = 630970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void UpdateComputedStyle()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesTextShadow.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008F7 RID: 2295 RVA: 0x0002F010 File Offset: 0x0002D210
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630970, XrefRangeEnd = 630972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void UpdateComputedStyle(int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref i;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesTextShadow.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060008F8 RID: 2296 RVA: 0x0002F064 File Offset: 0x0002D264
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630972, XrefRangeEnd = 630983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ValuesTextShadow()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesTextShadow>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesTextShadow.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008F9 RID: 2297 RVA: 0x0002F0B0 File Offset: 0x0002D2B0
			// Note: this type is marked as 'beforefieldinit'.
			static ValuesTextShadow()
			{
				Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesTextShadow>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, "ValuesTextShadow");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesTextShadow>.NativeClassPtr);
				StylePropertyAnimationSystem.ValuesTextShadow.NativeFieldInfoPtr_field_Private_Func_3_TextShadow_TextShadow_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesTextShadow>.NativeClassPtr, "<SameFunc>k__BackingField");
				StylePropertyAnimationSystem.ValuesTextShadow.NativeMethodInfoPtr_get_SameFunc_Public_Virtual_get_Func_3_TextShadow_TextShadow_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesTextShadow>.NativeClassPtr, 100664420);
				StylePropertyAnimationSystem.ValuesTextShadow.NativeMethodInfoPtr_IsSame_Private_Static_Boolean_TextShadow_TextShadow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesTextShadow>.NativeClassPtr, 100664421);
				StylePropertyAnimationSystem.ValuesTextShadow.NativeMethodInfoPtr_Lerp_Private_Static_TextShadow_TextShadow_TextShadow_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesTextShadow>.NativeClassPtr, 100664422);
				StylePropertyAnimationSystem.ValuesTextShadow.NativeMethodInfoPtr_UpdateValues_Protected_Virtual_Final_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesTextShadow>.NativeClassPtr, 100664423);
				StylePropertyAnimationSystem.ValuesTextShadow.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesTextShadow>.NativeClassPtr, 100664424);
				StylePropertyAnimationSystem.ValuesTextShadow.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesTextShadow>.NativeClassPtr, 100664425);
				StylePropertyAnimationSystem.ValuesTextShadow.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesTextShadow>.NativeClassPtr, 100664426);
			}

			// Token: 0x060008FA RID: 2298 RVA: 0x0002F17B File Offset: 0x0002D37B
			public ValuesTextShadow(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002C0 RID: 704
			// (get) Token: 0x060008FB RID: 2299 RVA: 0x0002F184 File Offset: 0x0002D384
			// (set) Token: 0x060008FC RID: 2300 RVA: 0x0002F1B8 File Offset: 0x0002D3B8
			public unsafe Func<TextShadow, TextShadow, bool> field_Private_Func_3_TextShadow_TextShadow_Boolean_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.ValuesTextShadow.NativeFieldInfoPtr_field_Private_Func_3_TextShadow_TextShadow_Boolean_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TextShadow, TextShadow, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.ValuesTextShadow.NativeFieldInfoPtr_field_Private_Func_3_TextShadow_TextShadow_Boolean_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400068F RID: 1679
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Func_3_TextShadow_TextShadow_Boolean_0;

			// Token: 0x04000690 RID: 1680
			private static readonly IntPtr NativeMethodInfoPtr_get_SameFunc_Public_Virtual_get_Func_3_TextShadow_TextShadow_Boolean_0;

			// Token: 0x04000691 RID: 1681
			private static readonly IntPtr NativeMethodInfoPtr_IsSame_Private_Static_Boolean_TextShadow_TextShadow_0;

			// Token: 0x04000692 RID: 1682
			private static readonly IntPtr NativeMethodInfoPtr_Lerp_Private_Static_TextShadow_TextShadow_TextShadow_Single_0;

			// Token: 0x04000693 RID: 1683
			private static readonly IntPtr NativeMethodInfoPtr_UpdateValues_Protected_Virtual_Final_Void_0;

			// Token: 0x04000694 RID: 1684
			private static readonly IntPtr NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_0;

			// Token: 0x04000695 RID: 1685
			private static readonly IntPtr NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_Int32_0;

			// Token: 0x04000696 RID: 1686
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000AE RID: 174
		public class ValuesScale : StylePropertyAnimationSystem.Values<Scale>
		{
			// Token: 0x170002C3 RID: 707
			// (get) Token: 0x060008FD RID: 2301 RVA: 0x0002F1E0 File Offset: 0x0002D3E0
			public unsafe override Func<Scale, Scale, bool> SameFunc
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StylePropertyAnimationSystem.ValuesScale.NativeMethodInfoPtr_get_SameFunc_Public_Virtual_get_Func_3_Scale_Scale_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<Scale, Scale, bool>>(intPtr3) : null;
				}
			}

			// Token: 0x060008FE RID: 2302 RVA: 0x0002F244 File Offset: 0x0002D444
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630983, XrefRangeEnd = 630984, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool IsSame(Scale a, Scale b)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref a;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesScale.NativeMethodInfoPtr_IsSame_Private_Static_Boolean_Scale_Scale_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060008FF RID: 2303 RVA: 0x0002F2AC File Offset: 0x0002D4AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630984, XrefRangeEnd = 630986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void UpdateComputedStyle()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesScale.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000900 RID: 2304 RVA: 0x0002F2F0 File Offset: 0x0002D4F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630986, XrefRangeEnd = 630988, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void UpdateComputedStyle(int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref i;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesScale.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000901 RID: 2305 RVA: 0x0002F344 File Offset: 0x0002D544
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630988, XrefRangeEnd = 630989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static Scale Lerp(Scale a, Scale b, float t)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref a;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesScale.NativeMethodInfoPtr_Lerp_Private_Static_Scale_Scale_Scale_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000902 RID: 2306 RVA: 0x0002F3C0 File Offset: 0x0002D5C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630989, XrefRangeEnd = 630990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void UpdateValues()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesScale.NativeMethodInfoPtr_UpdateValues_Protected_Virtual_Final_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000903 RID: 2307 RVA: 0x0002F404 File Offset: 0x0002D604
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 630990, XrefRangeEnd = 631001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ValuesScale()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesScale>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesScale.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000904 RID: 2308 RVA: 0x0002F450 File Offset: 0x0002D650
			// Note: this type is marked as 'beforefieldinit'.
			static ValuesScale()
			{
				Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesScale>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, "ValuesScale");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesScale>.NativeClassPtr);
				StylePropertyAnimationSystem.ValuesScale.NativeFieldInfoPtr_field_Private_Func_3_Scale_Scale_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesScale>.NativeClassPtr, "<SameFunc>k__BackingField");
				StylePropertyAnimationSystem.ValuesScale.NativeMethodInfoPtr_get_SameFunc_Public_Virtual_get_Func_3_Scale_Scale_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesScale>.NativeClassPtr, 100664427);
				StylePropertyAnimationSystem.ValuesScale.NativeMethodInfoPtr_IsSame_Private_Static_Boolean_Scale_Scale_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesScale>.NativeClassPtr, 100664428);
				StylePropertyAnimationSystem.ValuesScale.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesScale>.NativeClassPtr, 100664429);
				StylePropertyAnimationSystem.ValuesScale.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesScale>.NativeClassPtr, 100664430);
				StylePropertyAnimationSystem.ValuesScale.NativeMethodInfoPtr_Lerp_Private_Static_Scale_Scale_Scale_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesScale>.NativeClassPtr, 100664431);
				StylePropertyAnimationSystem.ValuesScale.NativeMethodInfoPtr_UpdateValues_Protected_Virtual_Final_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesScale>.NativeClassPtr, 100664432);
				StylePropertyAnimationSystem.ValuesScale.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesScale>.NativeClassPtr, 100664433);
			}

			// Token: 0x06000905 RID: 2309 RVA: 0x0002F51B File Offset: 0x0002D71B
			public ValuesScale(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002C2 RID: 706
			// (get) Token: 0x06000906 RID: 2310 RVA: 0x0002F524 File Offset: 0x0002D724
			// (set) Token: 0x06000907 RID: 2311 RVA: 0x0002F558 File Offset: 0x0002D758
			public unsafe Func<Scale, Scale, bool> field_Private_Func_3_Scale_Scale_Boolean_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.ValuesScale.NativeFieldInfoPtr_field_Private_Func_3_Scale_Scale_Boolean_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Scale, Scale, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.ValuesScale.NativeFieldInfoPtr_field_Private_Func_3_Scale_Scale_Boolean_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000697 RID: 1687
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Func_3_Scale_Scale_Boolean_0;

			// Token: 0x04000698 RID: 1688
			private static readonly IntPtr NativeMethodInfoPtr_get_SameFunc_Public_Virtual_get_Func_3_Scale_Scale_Boolean_0;

			// Token: 0x04000699 RID: 1689
			private static readonly IntPtr NativeMethodInfoPtr_IsSame_Private_Static_Boolean_Scale_Scale_0;

			// Token: 0x0400069A RID: 1690
			private static readonly IntPtr NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_0;

			// Token: 0x0400069B RID: 1691
			private static readonly IntPtr NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_Int32_0;

			// Token: 0x0400069C RID: 1692
			private static readonly IntPtr NativeMethodInfoPtr_Lerp_Private_Static_Scale_Scale_Scale_Single_0;

			// Token: 0x0400069D RID: 1693
			private static readonly IntPtr NativeMethodInfoPtr_UpdateValues_Protected_Virtual_Final_Void_0;

			// Token: 0x0400069E RID: 1694
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000AF RID: 175
		public class ValuesRotate : StylePropertyAnimationSystem.Values<Rotate>
		{
			// Token: 0x170002C5 RID: 709
			// (get) Token: 0x06000908 RID: 2312 RVA: 0x0002F580 File Offset: 0x0002D780
			public unsafe override Func<Rotate, Rotate, bool> SameFunc
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StylePropertyAnimationSystem.ValuesRotate.NativeMethodInfoPtr_get_SameFunc_Public_Virtual_get_Func_3_Rotate_Rotate_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<Rotate, Rotate, bool>>(intPtr3) : null;
				}
			}

			// Token: 0x06000909 RID: 2313 RVA: 0x0002F5E4 File Offset: 0x0002D7E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631001, XrefRangeEnd = 631002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool IsSame(Rotate a, Rotate b)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref a;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesRotate.NativeMethodInfoPtr_IsSame_Private_Static_Boolean_Rotate_Rotate_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600090A RID: 2314 RVA: 0x0002F64C File Offset: 0x0002D84C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631002, XrefRangeEnd = 631004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void UpdateComputedStyle()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesRotate.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600090B RID: 2315 RVA: 0x0002F690 File Offset: 0x0002D890
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631004, XrefRangeEnd = 631006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void UpdateComputedStyle(int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref i;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesRotate.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600090C RID: 2316 RVA: 0x0002F6E4 File Offset: 0x0002D8E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631006, XrefRangeEnd = 631010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static Rotate Lerp(Rotate a, Rotate b, float t)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref a;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesRotate.NativeMethodInfoPtr_Lerp_Private_Static_Rotate_Rotate_Rotate_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600090D RID: 2317 RVA: 0x0002F760 File Offset: 0x0002D960
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631010, XrefRangeEnd = 631014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void UpdateValues()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesRotate.NativeMethodInfoPtr_UpdateValues_Protected_Virtual_Final_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600090E RID: 2318 RVA: 0x0002F7A4 File Offset: 0x0002D9A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631014, XrefRangeEnd = 631025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ValuesRotate()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesRotate>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesRotate.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600090F RID: 2319 RVA: 0x0002F7F0 File Offset: 0x0002D9F0
			// Note: this type is marked as 'beforefieldinit'.
			static ValuesRotate()
			{
				Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesRotate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, "ValuesRotate");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesRotate>.NativeClassPtr);
				StylePropertyAnimationSystem.ValuesRotate.NativeFieldInfoPtr_field_Private_Func_3_Rotate_Rotate_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesRotate>.NativeClassPtr, "<SameFunc>k__BackingField");
				StylePropertyAnimationSystem.ValuesRotate.NativeMethodInfoPtr_get_SameFunc_Public_Virtual_get_Func_3_Rotate_Rotate_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesRotate>.NativeClassPtr, 100664434);
				StylePropertyAnimationSystem.ValuesRotate.NativeMethodInfoPtr_IsSame_Private_Static_Boolean_Rotate_Rotate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesRotate>.NativeClassPtr, 100664435);
				StylePropertyAnimationSystem.ValuesRotate.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesRotate>.NativeClassPtr, 100664436);
				StylePropertyAnimationSystem.ValuesRotate.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesRotate>.NativeClassPtr, 100664437);
				StylePropertyAnimationSystem.ValuesRotate.NativeMethodInfoPtr_Lerp_Private_Static_Rotate_Rotate_Rotate_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesRotate>.NativeClassPtr, 100664438);
				StylePropertyAnimationSystem.ValuesRotate.NativeMethodInfoPtr_UpdateValues_Protected_Virtual_Final_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesRotate>.NativeClassPtr, 100664439);
				StylePropertyAnimationSystem.ValuesRotate.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesRotate>.NativeClassPtr, 100664440);
			}

			// Token: 0x06000910 RID: 2320 RVA: 0x0002F8BB File Offset: 0x0002DABB
			public ValuesRotate(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002C4 RID: 708
			// (get) Token: 0x06000911 RID: 2321 RVA: 0x0002F8C4 File Offset: 0x0002DAC4
			// (set) Token: 0x06000912 RID: 2322 RVA: 0x0002F8F8 File Offset: 0x0002DAF8
			public unsafe Func<Rotate, Rotate, bool> field_Private_Func_3_Rotate_Rotate_Boolean_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.ValuesRotate.NativeFieldInfoPtr_field_Private_Func_3_Rotate_Rotate_Boolean_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Rotate, Rotate, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.ValuesRotate.NativeFieldInfoPtr_field_Private_Func_3_Rotate_Rotate_Boolean_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400069F RID: 1695
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Func_3_Rotate_Rotate_Boolean_0;

			// Token: 0x040006A0 RID: 1696
			private static readonly IntPtr NativeMethodInfoPtr_get_SameFunc_Public_Virtual_get_Func_3_Rotate_Rotate_Boolean_0;

			// Token: 0x040006A1 RID: 1697
			private static readonly IntPtr NativeMethodInfoPtr_IsSame_Private_Static_Boolean_Rotate_Rotate_0;

			// Token: 0x040006A2 RID: 1698
			private static readonly IntPtr NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_0;

			// Token: 0x040006A3 RID: 1699
			private static readonly IntPtr NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_Int32_0;

			// Token: 0x040006A4 RID: 1700
			private static readonly IntPtr NativeMethodInfoPtr_Lerp_Private_Static_Rotate_Rotate_Rotate_Single_0;

			// Token: 0x040006A5 RID: 1701
			private static readonly IntPtr NativeMethodInfoPtr_UpdateValues_Protected_Virtual_Final_Void_0;

			// Token: 0x040006A6 RID: 1702
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000B0 RID: 176
		public class ValuesTranslate : StylePropertyAnimationSystem.Values<Translate>
		{
			// Token: 0x170002C7 RID: 711
			// (get) Token: 0x06000913 RID: 2323 RVA: 0x0002F920 File Offset: 0x0002DB20
			public unsafe override Func<Translate, Translate, bool> SameFunc
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StylePropertyAnimationSystem.ValuesTranslate.NativeMethodInfoPtr_get_SameFunc_Public_Virtual_get_Func_3_Translate_Translate_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<Translate, Translate, bool>>(intPtr3) : null;
				}
			}

			// Token: 0x06000914 RID: 2324 RVA: 0x0002F984 File Offset: 0x0002DB84
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631025, XrefRangeEnd = 631026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool IsSame(Translate a, Translate b)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref a;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesTranslate.NativeMethodInfoPtr_IsSame_Private_Static_Boolean_Translate_Translate_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000915 RID: 2325 RVA: 0x0002F9EC File Offset: 0x0002DBEC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631026, XrefRangeEnd = 631028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool ConvertUnits(VisualElement owner, UnityEngine.UIElements.StyleSheets.StylePropertyId prop, ref Translate a, ref Translate b)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(owner);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref prop;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &a;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &b;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesTranslate.NativeMethodInfoPtr_ConvertUnits_Protected_Virtual_Final_Boolean_VisualElement_StylePropertyId_byref_Translate_byref_Translate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000916 RID: 2326 RVA: 0x0002FA90 File Offset: 0x0002DC90
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631028, XrefRangeEnd = 631030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void UpdateComputedStyle()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesTranslate.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000917 RID: 2327 RVA: 0x0002FAD4 File Offset: 0x0002DCD4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631030, XrefRangeEnd = 631032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void UpdateComputedStyle(int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref i;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesTranslate.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000918 RID: 2328 RVA: 0x0002FB28 File Offset: 0x0002DD28
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631032, XrefRangeEnd = 631036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static Translate Lerp(Translate a, Translate b, float t)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref a;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesTranslate.NativeMethodInfoPtr_Lerp_Private_Static_Translate_Translate_Translate_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000919 RID: 2329 RVA: 0x0002FBA4 File Offset: 0x0002DDA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631036, XrefRangeEnd = 631040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void UpdateValues()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesTranslate.NativeMethodInfoPtr_UpdateValues_Protected_Virtual_Final_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600091A RID: 2330 RVA: 0x0002FBE8 File Offset: 0x0002DDE8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631040, XrefRangeEnd = 631051, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ValuesTranslate()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesTranslate>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesTranslate.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600091B RID: 2331 RVA: 0x0002FC34 File Offset: 0x0002DE34
			// Note: this type is marked as 'beforefieldinit'.
			static ValuesTranslate()
			{
				Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesTranslate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, "ValuesTranslate");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesTranslate>.NativeClassPtr);
				StylePropertyAnimationSystem.ValuesTranslate.NativeFieldInfoPtr_field_Private_Func_3_Translate_Translate_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesTranslate>.NativeClassPtr, "<SameFunc>k__BackingField");
				StylePropertyAnimationSystem.ValuesTranslate.NativeMethodInfoPtr_get_SameFunc_Public_Virtual_get_Func_3_Translate_Translate_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesTranslate>.NativeClassPtr, 100664441);
				StylePropertyAnimationSystem.ValuesTranslate.NativeMethodInfoPtr_IsSame_Private_Static_Boolean_Translate_Translate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesTranslate>.NativeClassPtr, 100664442);
				StylePropertyAnimationSystem.ValuesTranslate.NativeMethodInfoPtr_ConvertUnits_Protected_Virtual_Final_Boolean_VisualElement_StylePropertyId_byref_Translate_byref_Translate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesTranslate>.NativeClassPtr, 100664443);
				StylePropertyAnimationSystem.ValuesTranslate.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesTranslate>.NativeClassPtr, 100664444);
				StylePropertyAnimationSystem.ValuesTranslate.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesTranslate>.NativeClassPtr, 100664445);
				StylePropertyAnimationSystem.ValuesTranslate.NativeMethodInfoPtr_Lerp_Private_Static_Translate_Translate_Translate_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesTranslate>.NativeClassPtr, 100664446);
				StylePropertyAnimationSystem.ValuesTranslate.NativeMethodInfoPtr_UpdateValues_Protected_Virtual_Final_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesTranslate>.NativeClassPtr, 100664447);
				StylePropertyAnimationSystem.ValuesTranslate.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesTranslate>.NativeClassPtr, 100664448);
			}

			// Token: 0x0600091C RID: 2332 RVA: 0x0002FD13 File Offset: 0x0002DF13
			public ValuesTranslate(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002C6 RID: 710
			// (get) Token: 0x0600091D RID: 2333 RVA: 0x0002FD1C File Offset: 0x0002DF1C
			// (set) Token: 0x0600091E RID: 2334 RVA: 0x0002FD50 File Offset: 0x0002DF50
			public unsafe Func<Translate, Translate, bool> field_Private_Func_3_Translate_Translate_Boolean_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.ValuesTranslate.NativeFieldInfoPtr_field_Private_Func_3_Translate_Translate_Boolean_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Translate, Translate, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.ValuesTranslate.NativeFieldInfoPtr_field_Private_Func_3_Translate_Translate_Boolean_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040006A7 RID: 1703
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Func_3_Translate_Translate_Boolean_0;

			// Token: 0x040006A8 RID: 1704
			private static readonly IntPtr NativeMethodInfoPtr_get_SameFunc_Public_Virtual_get_Func_3_Translate_Translate_Boolean_0;

			// Token: 0x040006A9 RID: 1705
			private static readonly IntPtr NativeMethodInfoPtr_IsSame_Private_Static_Boolean_Translate_Translate_0;

			// Token: 0x040006AA RID: 1706
			private static readonly IntPtr NativeMethodInfoPtr_ConvertUnits_Protected_Virtual_Final_Boolean_VisualElement_StylePropertyId_byref_Translate_byref_Translate_0;

			// Token: 0x040006AB RID: 1707
			private static readonly IntPtr NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_0;

			// Token: 0x040006AC RID: 1708
			private static readonly IntPtr NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_Int32_0;

			// Token: 0x040006AD RID: 1709
			private static readonly IntPtr NativeMethodInfoPtr_Lerp_Private_Static_Translate_Translate_Translate_Single_0;

			// Token: 0x040006AE RID: 1710
			private static readonly IntPtr NativeMethodInfoPtr_UpdateValues_Protected_Virtual_Final_Void_0;

			// Token: 0x040006AF RID: 1711
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000B1 RID: 177
		public class ValuesTransformOrigin : StylePropertyAnimationSystem.Values<TransformOrigin>
		{
			// Token: 0x170002C9 RID: 713
			// (get) Token: 0x0600091F RID: 2335 RVA: 0x0002FD78 File Offset: 0x0002DF78
			public unsafe override Func<TransformOrigin, TransformOrigin, bool> SameFunc
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StylePropertyAnimationSystem.ValuesTransformOrigin.NativeMethodInfoPtr_get_SameFunc_Public_Virtual_get_Func_3_TransformOrigin_TransformOrigin_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<TransformOrigin, TransformOrigin, bool>>(intPtr3) : null;
				}
			}

			// Token: 0x06000920 RID: 2336 RVA: 0x0002FDDC File Offset: 0x0002DFDC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631051, XrefRangeEnd = 631052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool IsSame(TransformOrigin a, TransformOrigin b)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref a;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesTransformOrigin.NativeMethodInfoPtr_IsSame_Private_Static_Boolean_TransformOrigin_TransformOrigin_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000921 RID: 2337 RVA: 0x0002FE44 File Offset: 0x0002E044
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631052, XrefRangeEnd = 631054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool ConvertUnits(VisualElement owner, UnityEngine.UIElements.StyleSheets.StylePropertyId prop, ref TransformOrigin a, ref TransformOrigin b)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(owner);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref prop;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &a;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &b;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesTransformOrigin.NativeMethodInfoPtr_ConvertUnits_Protected_Virtual_Final_Boolean_VisualElement_StylePropertyId_byref_TransformOrigin_byref_TransformOrigin_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000922 RID: 2338 RVA: 0x0002FEE8 File Offset: 0x0002E0E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631054, XrefRangeEnd = 631056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void UpdateComputedStyle()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesTransformOrigin.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000923 RID: 2339 RVA: 0x0002FF2C File Offset: 0x0002E12C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631056, XrefRangeEnd = 631058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void UpdateComputedStyle(int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref i;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesTransformOrigin.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000924 RID: 2340 RVA: 0x0002FF80 File Offset: 0x0002E180
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631058, XrefRangeEnd = 631062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static TransformOrigin Lerp(TransformOrigin a, TransformOrigin b, float t)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref a;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesTransformOrigin.NativeMethodInfoPtr_Lerp_Private_Static_TransformOrigin_TransformOrigin_TransformOrigin_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000925 RID: 2341 RVA: 0x0002FFFC File Offset: 0x0002E1FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631062, XrefRangeEnd = 631066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void UpdateValues()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesTransformOrigin.NativeMethodInfoPtr_UpdateValues_Protected_Virtual_Final_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000926 RID: 2342 RVA: 0x00030040 File Offset: 0x0002E240
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631066, XrefRangeEnd = 631077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ValuesTransformOrigin()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesTransformOrigin>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyAnimationSystem.ValuesTransformOrigin.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000927 RID: 2343 RVA: 0x0003008C File Offset: 0x0002E28C
			// Note: this type is marked as 'beforefieldinit'.
			static ValuesTransformOrigin()
			{
				Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesTransformOrigin>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr, "ValuesTransformOrigin");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesTransformOrigin>.NativeClassPtr);
				StylePropertyAnimationSystem.ValuesTransformOrigin.NativeFieldInfoPtr_field_Private_Func_3_TransformOrigin_TransformOrigin_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesTransformOrigin>.NativeClassPtr, "<SameFunc>k__BackingField");
				StylePropertyAnimationSystem.ValuesTransformOrigin.NativeMethodInfoPtr_get_SameFunc_Public_Virtual_get_Func_3_TransformOrigin_TransformOrigin_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesTransformOrigin>.NativeClassPtr, 100664449);
				StylePropertyAnimationSystem.ValuesTransformOrigin.NativeMethodInfoPtr_IsSame_Private_Static_Boolean_TransformOrigin_TransformOrigin_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesTransformOrigin>.NativeClassPtr, 100664450);
				StylePropertyAnimationSystem.ValuesTransformOrigin.NativeMethodInfoPtr_ConvertUnits_Protected_Virtual_Final_Boolean_VisualElement_StylePropertyId_byref_TransformOrigin_byref_TransformOrigin_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesTransformOrigin>.NativeClassPtr, 100664451);
				StylePropertyAnimationSystem.ValuesTransformOrigin.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesTransformOrigin>.NativeClassPtr, 100664452);
				StylePropertyAnimationSystem.ValuesTransformOrigin.NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesTransformOrigin>.NativeClassPtr, 100664453);
				StylePropertyAnimationSystem.ValuesTransformOrigin.NativeMethodInfoPtr_Lerp_Private_Static_TransformOrigin_TransformOrigin_TransformOrigin_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesTransformOrigin>.NativeClassPtr, 100664454);
				StylePropertyAnimationSystem.ValuesTransformOrigin.NativeMethodInfoPtr_UpdateValues_Protected_Virtual_Final_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesTransformOrigin>.NativeClassPtr, 100664455);
				StylePropertyAnimationSystem.ValuesTransformOrigin.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyAnimationSystem.ValuesTransformOrigin>.NativeClassPtr, 100664456);
			}

			// Token: 0x06000928 RID: 2344 RVA: 0x0003016B File Offset: 0x0002E36B
			public ValuesTransformOrigin(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002C8 RID: 712
			// (get) Token: 0x06000929 RID: 2345 RVA: 0x00030174 File Offset: 0x0002E374
			// (set) Token: 0x0600092A RID: 2346 RVA: 0x000301A8 File Offset: 0x0002E3A8
			public unsafe Func<TransformOrigin, TransformOrigin, bool> field_Private_Func_3_TransformOrigin_TransformOrigin_Boolean_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.ValuesTransformOrigin.NativeFieldInfoPtr_field_Private_Func_3_TransformOrigin_TransformOrigin_Boolean_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TransformOrigin, TransformOrigin, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyAnimationSystem.ValuesTransformOrigin.NativeFieldInfoPtr_field_Private_Func_3_TransformOrigin_TransformOrigin_Boolean_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040006B0 RID: 1712
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Func_3_TransformOrigin_TransformOrigin_Boolean_0;

			// Token: 0x040006B1 RID: 1713
			private static readonly IntPtr NativeMethodInfoPtr_get_SameFunc_Public_Virtual_get_Func_3_TransformOrigin_TransformOrigin_Boolean_0;

			// Token: 0x040006B2 RID: 1714
			private static readonly IntPtr NativeMethodInfoPtr_IsSame_Private_Static_Boolean_TransformOrigin_TransformOrigin_0;

			// Token: 0x040006B3 RID: 1715
			private static readonly IntPtr NativeMethodInfoPtr_ConvertUnits_Protected_Virtual_Final_Boolean_VisualElement_StylePropertyId_byref_TransformOrigin_byref_TransformOrigin_0;

			// Token: 0x040006B4 RID: 1716
			private static readonly IntPtr NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_0;

			// Token: 0x040006B5 RID: 1717
			private static readonly IntPtr NativeMethodInfoPtr_UpdateComputedStyle_Protected_Virtual_Final_Void_Int32_0;

			// Token: 0x040006B6 RID: 1718
			private static readonly IntPtr NativeMethodInfoPtr_Lerp_Private_Static_TransformOrigin_TransformOrigin_TransformOrigin_Single_0;

			// Token: 0x040006B7 RID: 1719
			private static readonly IntPtr NativeMethodInfoPtr_UpdateValues_Protected_Virtual_Final_Void_0;

			// Token: 0x040006B8 RID: 1720
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000B2 RID: 178
		private sealed class MethodInfoStoreGeneric_GetOrCreate_Private_T_byref_T_0<T>
		{
			// Token: 0x040006B9 RID: 1721
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(StylePropertyAnimationSystem.NativeMethodInfoPtr_GetOrCreate_Private_T_byref_T_0, Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000B3 RID: 179
		private sealed class MethodInfoStoreGeneric_StartTransition_Private_Boolean_VisualElement_StylePropertyId_T_T_Int32_Int32_Func_2_Single_Single_Values_1_T_0<T>
		{
			// Token: 0x040006BA RID: 1722
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(StylePropertyAnimationSystem.NativeMethodInfoPtr_StartTransition_Private_Boolean_VisualElement_StylePropertyId_T_T_Int32_Int32_Func_2_Single_Single_Values_1_T_0, Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000B4 RID: 180
		private sealed class MethodInfoStoreGeneric_UpdateTracking_Private_Void_Values_1_T_0<T>
		{
			// Token: 0x040006BB RID: 1723
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(StylePropertyAnimationSystem.NativeMethodInfoPtr_UpdateTracking_Private_Void_Values_1_T_0, Il2CppClassPointerStore<StylePropertyAnimationSystem>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000B5 RID: 181
		public class ValuesEnum : StylePropertyAnimationSystem.ValuesDiscrete<int>
		{
		}
	}
}
