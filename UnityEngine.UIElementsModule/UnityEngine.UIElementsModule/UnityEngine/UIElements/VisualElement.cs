using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using Il2CppSystem.Text;
using Il2CppSystem.Text.RegularExpressions;
using Unity.Profiling;
using UnityEngine.UIElements.Experimental;
using UnityEngine.UIElements.StyleSheets;
using UnityEngine.UIElements.UIR;
using UnityEngine.Yoga;

namespace UnityEngine.UIElements
{
	// Token: 0x0200007E RID: 126
	public class VisualElement : Focusable
	{
		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x0600056D RID: 1389 RVA: 0x0001B408 File Offset: 0x00019608
		public unsafe bool hasRunningAnimations
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 626304, RefRangeEnd = 626306, XrefRangeStart = 626301, XrefRangeEnd = 626304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_hasRunningAnimations_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x0600056E RID: 1390 RVA: 0x0001B458 File Offset: 0x00019658
		public unsafe bool hasCompletedAnimations
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 626309, RefRangeEnd = 626310, XrefRangeStart = 626306, XrefRangeEnd = 626309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_hasCompletedAnimations_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x0600056F RID: 1391 RVA: 0x0001B4A8 File Offset: 0x000196A8
		// (set) Token: 0x06000570 RID: 1392 RVA: 0x0001B4F8 File Offset: 0x000196F8
		public unsafe virtual int UnityEngine.UIElements.IStylePropertyAnimations.runningAnimationCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_get_runningAnimationCount_Private_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_set_runningAnimationCount_Private_Virtual_Final_New_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000571 RID: 1393 RVA: 0x0001B54C File Offset: 0x0001974C
		// (set) Token: 0x06000572 RID: 1394 RVA: 0x0001B59C File Offset: 0x0001979C
		public unsafe virtual int UnityEngine.UIElements.IStylePropertyAnimations.completedAnimationCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_get_completedAnimationCount_Private_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_set_completedAnimationCount_Private_Virtual_Final_New_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x0001B5F0 File Offset: 0x000197F0
		[CallerCount(0)]
		public unsafe IStylePropertyAnimationSystem GetStylePropertyAnimationSystem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_GetStylePropertyAnimationSystem_Private_IStylePropertyAnimationSystem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IStylePropertyAnimationSystem>(intPtr3) : null;
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000574 RID: 1396 RVA: 0x0001B648 File Offset: 0x00019848
		public unsafe IStylePropertyAnimations styleAnimation
		{
			[CallerCount(941)]
			[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_styleAnimation_Internal_get_IStylePropertyAnimations_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IStylePropertyAnimations>(intPtr3) : null;
			}
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x0001B6A0 File Offset: 0x000198A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626310, XrefRangeEnd = 626313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool UnityEngine_UIElements_IStylePropertyAnimations_Start(UnityEngine.UIElements.StyleSheets.StylePropertyId id, float from, float to, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref from;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref to;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationMs;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delayMs;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(easingCurve);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_Start_Private_Virtual_Final_New_Boolean_StylePropertyId_Single_Single_Int32_Int32_Func_2_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x0001B768 File Offset: 0x00019968
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626313, XrefRangeEnd = 626316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool UnityEngine_UIElements_IStylePropertyAnimations_Start(UnityEngine.UIElements.StyleSheets.StylePropertyId id, int from, int to, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref from;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref to;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationMs;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delayMs;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(easingCurve);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_Start_Private_Virtual_Final_New_Boolean_StylePropertyId_Int32_Int32_Int32_Int32_Func_2_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x0001B830 File Offset: 0x00019A30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626316, XrefRangeEnd = 626319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool UnityEngine_UIElements_IStylePropertyAnimations_Start(UnityEngine.UIElements.StyleSheets.StylePropertyId id, Length from, Length to, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref from;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref to;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationMs;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delayMs;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(easingCurve);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_Start_Private_Virtual_Final_New_Boolean_StylePropertyId_Length_Length_Int32_Int32_Func_2_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x0001B8F8 File Offset: 0x00019AF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626319, XrefRangeEnd = 626322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool UnityEngine_UIElements_IStylePropertyAnimations_Start(UnityEngine.UIElements.StyleSheets.StylePropertyId id, Color from, Color to, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref from;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref to;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationMs;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delayMs;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(easingCurve);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_Start_Private_Virtual_Final_New_Boolean_StylePropertyId_Color_Color_Int32_Int32_Func_2_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x0001B9C0 File Offset: 0x00019BC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626322, XrefRangeEnd = 626325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool UnityEngine_UIElements_IStylePropertyAnimations_StartEnum(UnityEngine.UIElements.StyleSheets.StylePropertyId id, int from, int to, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref from;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref to;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationMs;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delayMs;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(easingCurve);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_StartEnum_Private_Virtual_Final_New_Boolean_StylePropertyId_Int32_Int32_Int32_Int32_Func_2_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x0001BA88 File Offset: 0x00019C88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626325, XrefRangeEnd = 626328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool UnityEngine_UIElements_IStylePropertyAnimations_Start(UnityEngine.UIElements.StyleSheets.StylePropertyId id, Background from, Background to, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(from));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(to));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationMs;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delayMs;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(easingCurve);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_Start_Private_Virtual_Final_New_Boolean_StylePropertyId_Background_Background_Int32_Int32_Func_2_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x0001BB64 File Offset: 0x00019D64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626328, XrefRangeEnd = 626331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool UnityEngine_UIElements_IStylePropertyAnimations_Start(UnityEngine.UIElements.StyleSheets.StylePropertyId id, FontDefinition from, FontDefinition to, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(from));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(to));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationMs;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delayMs;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(easingCurve);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_Start_Private_Virtual_Final_New_Boolean_StylePropertyId_FontDefinition_FontDefinition_Int32_Int32_Func_2_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x0001BC40 File Offset: 0x00019E40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626331, XrefRangeEnd = 626334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool UnityEngine_UIElements_IStylePropertyAnimations_Start(UnityEngine.UIElements.StyleSheets.StylePropertyId id, Font from, Font to, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(from);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(to);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationMs;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delayMs;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(easingCurve);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_Start_Private_Virtual_Final_New_Boolean_StylePropertyId_Font_Font_Int32_Int32_Func_2_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x0001BD10 File Offset: 0x00019F10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626334, XrefRangeEnd = 626337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool UnityEngine_UIElements_IStylePropertyAnimations_Start(UnityEngine.UIElements.StyleSheets.StylePropertyId id, TextShadow from, TextShadow to, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref from;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref to;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationMs;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delayMs;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(easingCurve);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_Start_Private_Virtual_Final_New_Boolean_StylePropertyId_TextShadow_TextShadow_Int32_Int32_Func_2_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x0001BDD8 File Offset: 0x00019FD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626337, XrefRangeEnd = 626340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool UnityEngine_UIElements_IStylePropertyAnimations_Start(UnityEngine.UIElements.StyleSheets.StylePropertyId id, Scale from, Scale to, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref from;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref to;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationMs;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delayMs;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(easingCurve);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_Start_Private_Virtual_Final_New_Boolean_StylePropertyId_Scale_Scale_Int32_Int32_Func_2_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x0001BEA0 File Offset: 0x0001A0A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626340, XrefRangeEnd = 626343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool UnityEngine_UIElements_IStylePropertyAnimations_Start(UnityEngine.UIElements.StyleSheets.StylePropertyId id, Translate from, Translate to, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref from;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref to;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationMs;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delayMs;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(easingCurve);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_Start_Private_Virtual_Final_New_Boolean_StylePropertyId_Translate_Translate_Int32_Int32_Func_2_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x0001BF68 File Offset: 0x0001A168
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626343, XrefRangeEnd = 626346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool UnityEngine_UIElements_IStylePropertyAnimations_Start(UnityEngine.UIElements.StyleSheets.StylePropertyId id, Rotate from, Rotate to, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref from;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref to;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationMs;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delayMs;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(easingCurve);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_Start_Private_Virtual_Final_New_Boolean_StylePropertyId_Rotate_Rotate_Int32_Int32_Func_2_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x0001C030 File Offset: 0x0001A230
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626346, XrefRangeEnd = 626349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool UnityEngine_UIElements_IStylePropertyAnimations_Start(UnityEngine.UIElements.StyleSheets.StylePropertyId id, TransformOrigin from, TransformOrigin to, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref from;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref to;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationMs;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delayMs;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(easingCurve);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_Start_Private_Virtual_Final_New_Boolean_StylePropertyId_TransformOrigin_TransformOrigin_Int32_Int32_Func_2_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x0001C0F8 File Offset: 0x0001A2F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626349, XrefRangeEnd = 626352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UnityEngine_UIElements_IStylePropertyAnimations_CancelAnimation(UnityEngine.UIElements.StyleSheets.StylePropertyId id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_CancelAnimation_Private_Virtual_Final_New_Void_StylePropertyId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x0001C14C File Offset: 0x0001A34C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626352, XrefRangeEnd = 626361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UnityEngine_UIElements_IStylePropertyAnimations_CancelAllAnimations()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_CancelAllAnimations_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x0001C190 File Offset: 0x0001A390
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626361, XrefRangeEnd = 626364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UnityEngine_UIElements_IStylePropertyAnimations_UpdateAnimation(UnityEngine.UIElements.StyleSheets.StylePropertyId id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_UpdateAnimation_Private_Virtual_Final_New_Void_StylePropertyId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x0001C1E4 File Offset: 0x0001A3E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626364, XrefRangeEnd = 626373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UnityEngine_UIElements_IStylePropertyAnimations_GetAllAnimations(List<UnityEngine.UIElements.StyleSheets.StylePropertyId> outPropertyIds)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(outPropertyIds);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_GetAllAnimations_Private_Virtual_Final_New_Void_List_1_StylePropertyId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x0001C240 File Offset: 0x0001A440
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 626403, RefRangeEnd = 626408, XrefRangeStart = 626373, XrefRangeEnd = 626403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryConvertLengthUnits(UnityEngine.UIElements.StyleSheets.StylePropertyId id, ref Length from, ref Length to, int subPropertyIndex = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &from;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &to;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref subPropertyIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_TryConvertLengthUnits_Internal_Boolean_StylePropertyId_byref_Length_byref_Length_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x0001C2E0 File Offset: 0x0001A4E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 626410, RefRangeEnd = 626411, XrefRangeStart = 626408, XrefRangeEnd = 626410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryConvertTransformOriginUnits(ref TransformOrigin from, ref TransformOrigin to)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &from;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &to;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_TryConvertTransformOriginUnits_Internal_Boolean_byref_TransformOrigin_byref_TransformOrigin_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x0001C358 File Offset: 0x0001A558
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 626413, RefRangeEnd = 626414, XrefRangeStart = 626411, XrefRangeEnd = 626413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryConvertTranslateUnits(ref Translate from, ref Translate to)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &from;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &to;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_TryConvertTranslateUnits_Internal_Boolean_byref_Translate_byref_Translate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x0001C3D0 File Offset: 0x0001A5D0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 626425, RefRangeEnd = 626427, XrefRangeStart = 626414, XrefRangeEnd = 626425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Nullable<float> GetParentSizeForLengthConversion(UnityEngine.UIElements.StyleSheets.StylePropertyId id, int subPropertyIndex = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref subPropertyIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_GetParentSizeForLengthConversion_Private_Nullable_1_Single_StylePropertyId_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new Nullable<float>(intPtr);
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x0600058A RID: 1418 RVA: 0x0001C440 File Offset: 0x0001A640
		// (set) Token: 0x0600058B RID: 1419 RVA: 0x0001C490 File Offset: 0x0001A690
		public unsafe bool isCompositeRoot
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 626427, RefRangeEnd = 626434, XrefRangeStart = 626427, XrefRangeEnd = 626427, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_isCompositeRoot_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 626434, RefRangeEnd = 626439, XrefRangeStart = 626434, XrefRangeEnd = 626434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_set_isCompositeRoot_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x0600058C RID: 1420 RVA: 0x0001C4E4 File Offset: 0x0001A6E4
		// (set) Token: 0x0600058D RID: 1421 RVA: 0x0001C534 File Offset: 0x0001A734
		public unsafe bool isHierarchyDisplayed
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 626439, RefRangeEnd = 626442, XrefRangeStart = 626439, XrefRangeEnd = 626439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_isHierarchyDisplayed_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 626442, RefRangeEnd = 626443, XrefRangeStart = 626442, XrefRangeEnd = 626442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_set_isHierarchyDisplayed_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x0600058E RID: 1422 RVA: 0x0001C588 File Offset: 0x0001A788
		// (set) Token: 0x0600058F RID: 1423 RVA: 0x0001C5D4 File Offset: 0x0001A7D4
		public unsafe string viewDataKey
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 626443, RefRangeEnd = 626452, XrefRangeStart = 626443, XrefRangeEnd = 626443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_viewDataKey_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 626455, RefRangeEnd = 626461, XrefRangeStart = 626452, XrefRangeEnd = 626455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_set_viewDataKey_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000590 RID: 1424 RVA: 0x0001C630 File Offset: 0x0001A830
		// (set) Token: 0x06000591 RID: 1425 RVA: 0x0001C680 File Offset: 0x0001A880
		public unsafe bool enableViewDataPersistence
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_enableViewDataPersistence_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_set_enableViewDataPersistence_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000592 RID: 1426 RVA: 0x0001C6D4 File Offset: 0x0001A8D4
		// (set) Token: 0x06000593 RID: 1427 RVA: 0x0001C72C File Offset: 0x0001A92C
		public unsafe Object userData
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 626466, RefRangeEnd = 626471, XrefRangeStart = 626461, XrefRangeEnd = 626466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_userData_Public_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 626476, RefRangeEnd = 626479, XrefRangeStart = 626471, XrefRangeEnd = 626476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_set_userData_Public_set_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000594 RID: 1428 RVA: 0x0001C788 File Offset: 0x0001A988
		public unsafe override bool canGrabFocus
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626479, XrefRangeEnd = 626487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VisualElement.NativeMethodInfoPtr_get_canGrabFocus_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000595 RID: 1429 RVA: 0x0001C7E4 File Offset: 0x0001A9E4
		public unsafe override FocusController focusController
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626487, XrefRangeEnd = 626490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VisualElement.NativeMethodInfoPtr_get_focusController_Public_Virtual_get_FocusController_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FocusController>(intPtr3) : null;
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000596 RID: 1430 RVA: 0x0001C848 File Offset: 0x0001AA48
		// (set) Token: 0x06000597 RID: 1431 RVA: 0x0001C898 File Offset: 0x0001AA98
		public unsafe UsageHints usageHints
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 626490, RefRangeEnd = 626491, XrefRangeStart = 626490, XrefRangeEnd = 626490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_usageHints_Public_get_UsageHints_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 626495, RefRangeEnd = 626498, XrefRangeStart = 626491, XrefRangeEnd = 626495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_set_usageHints_Public_set_Void_UsageHints_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000598 RID: 1432 RVA: 0x0001C8EC File Offset: 0x0001AAEC
		// (set) Token: 0x06000599 RID: 1433 RVA: 0x0001C93C File Offset: 0x0001AB3C
		public unsafe RenderHints renderHints
		{
			[CallerCount(23)]
			[CachedScanResults(RefRangeStart = 626498, RefRangeEnd = 626521, XrefRangeStart = 626498, XrefRangeEnd = 626498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_renderHints_Internal_get_RenderHints_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_set_renderHints_Internal_set_Void_RenderHints_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x0001C990 File Offset: 0x0001AB90
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 626521, RefRangeEnd = 626522, XrefRangeStart = 626521, XrefRangeEnd = 626521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MarkRenderHintsClean()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_MarkRenderHintsClean_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x0600059B RID: 1435 RVA: 0x0001C9D4 File Offset: 0x0001ABD4
		public unsafe ITransform transform
		{
			[CallerCount(68)]
			[CachedScanResults(RefRangeStart = 626522, RefRangeEnd = 626590, XrefRangeStart = 626522, XrefRangeEnd = 626522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_transform_Public_get_ITransform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ITransform>(intPtr3) : null;
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x0600059C RID: 1436 RVA: 0x0001CA2C File Offset: 0x0001AC2C
		// (set) Token: 0x0600059D RID: 1437 RVA: 0x0001CA7C File Offset: 0x0001AC7C
		public unsafe virtual Vector3 UnityEngine.UIElements.ITransform.position
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626590, XrefRangeEnd = 626593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_ITransform_get_position_Private_Virtual_Final_New_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626593, XrefRangeEnd = 626601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_ITransform_set_position_Private_Virtual_Final_New_set_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x0600059E RID: 1438 RVA: 0x0001CAD0 File Offset: 0x0001ACD0
		// (set) Token: 0x0600070A RID: 1802 RVA: 0x00024C4F File Offset: 0x00022E4F
		public unsafe virtual Vector3 UnityEngine.UIElements.ITransform.scale
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626601, XrefRangeEnd = 626604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_ITransform_get_scale_Private_Virtual_Final_New_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.style.scale = new Scale(value);
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x0001CB20 File Offset: 0x0001AD20
		// (set) Token: 0x060005A0 RID: 1440 RVA: 0x0001CB70 File Offset: 0x0001AD70
		public unsafe bool isLayoutManual
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_isLayoutManual_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_set_isLayoutManual_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x060005A1 RID: 1441 RVA: 0x0001CBC4 File Offset: 0x0001ADC4
		public unsafe float scaledPixelsPerPoint
		{
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 626606, RefRangeEnd = 626616, XrefRangeStart = 626604, XrefRangeEnd = 626606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_scaledPixelsPerPoint_Internal_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x060005A2 RID: 1442 RVA: 0x0001CC14 File Offset: 0x0001AE14
		// (set) Token: 0x060005A3 RID: 1443 RVA: 0x0001CC64 File Offset: 0x0001AE64
		public unsafe Rect layout
		{
			[CallerCount(120)]
			[CachedScanResults(RefRangeStart = 626624, RefRangeEnd = 626744, XrefRangeStart = 626616, XrefRangeEnd = 626624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_layout_Public_get_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 626812, RefRangeEnd = 626813, XrefRangeStart = 626744, XrefRangeEnd = 626812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_set_layout_Internal_set_Void_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x0001CCB8 File Offset: 0x0001AEB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 626850, RefRangeEnd = 626851, XrefRangeStart = 626813, XrefRangeEnd = 626850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearManualLayout()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_ClearManualLayout_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x060005A5 RID: 1445 RVA: 0x0001CCFC File Offset: 0x0001AEFC
		public unsafe Rect contentRect
		{
			[CallerCount(19)]
			[CachedScanResults(RefRangeStart = 626869, RefRangeEnd = 626888, XrefRangeStart = 626851, XrefRangeEnd = 626869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_contentRect_Public_get_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x060005A6 RID: 1446 RVA: 0x0001CD4C File Offset: 0x0001AF4C
		public unsafe Rect paddingRect
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 626909, RefRangeEnd = 626910, XrefRangeStart = 626888, XrefRangeEnd = 626909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_paddingRect_Protected_get_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x0001CD9C File Offset: 0x0001AF9C
		// (set) Token: 0x060005A8 RID: 1448 RVA: 0x0001CDEC File Offset: 0x0001AFEC
		public unsafe bool isBoundingBoxDirty
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 626910, RefRangeEnd = 626912, XrefRangeStart = 626910, XrefRangeEnd = 626910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_isBoundingBoxDirty_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 626912, RefRangeEnd = 626914, XrefRangeStart = 626912, XrefRangeEnd = 626912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_set_isBoundingBoxDirty_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x0001CE40 File Offset: 0x0001B040
		// (set) Token: 0x060005AA RID: 1450 RVA: 0x0001CE90 File Offset: 0x0001B090
		public unsafe bool isWorldBoundingBoxDirty
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_isWorldBoundingBoxDirty_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 626914, RefRangeEnd = 626917, XrefRangeStart = 626914, XrefRangeEnd = 626914, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_set_isWorldBoundingBoxDirty_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x0001CEE4 File Offset: 0x0001B0E4
		public unsafe Rect boundingBox
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 626918, RefRangeEnd = 626930, XrefRangeStart = 626917, XrefRangeEnd = 626918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_boundingBox_Internal_get_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x060005AC RID: 1452 RVA: 0x0001CF34 File Offset: 0x0001B134
		public unsafe Rect worldBoundingBox
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 626936, RefRangeEnd = 626939, XrefRangeStart = 626930, XrefRangeEnd = 626936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_worldBoundingBox_Internal_get_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x0001CF84 File Offset: 0x0001B184
		public unsafe Rect boundingBoxInParentSpace
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626939, XrefRangeEnd = 626941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_boundingBoxInParentSpace_Private_get_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x0001CFD4 File Offset: 0x0001B1D4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 627001, RefRangeEnd = 627005, XrefRangeStart = 626941, XrefRangeEnd = 627001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateBoundingBox()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UpdateBoundingBox_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x0001D018 File Offset: 0x0001B218
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 627005, XrefRangeEnd = 627011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateWorldBoundingBox()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UpdateWorldBoundingBox_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x060005B0 RID: 1456 RVA: 0x0001D05C File Offset: 0x0001B25C
		public unsafe Rect worldBound
		{
			[CallerCount(36)]
			[CachedScanResults(RefRangeStart = 627023, RefRangeEnd = 627059, XrefRangeStart = 627011, XrefRangeEnd = 627023, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_worldBound_Public_get_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x060005B1 RID: 1457 RVA: 0x0001D0AC File Offset: 0x0001B2AC
		public unsafe Rect localBound
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 627064, RefRangeEnd = 627071, XrefRangeStart = 627059, XrefRangeEnd = 627064, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_localBound_Public_get_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x060005B2 RID: 1458 RVA: 0x0001D0FC File Offset: 0x0001B2FC
		public unsafe Rect rect
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 627075, RefRangeEnd = 627082, XrefRangeStart = 627071, XrefRangeEnd = 627075, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_rect_Internal_get_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x060005B3 RID: 1459 RVA: 0x0001D14C File Offset: 0x0001B34C
		// (set) Token: 0x060005B4 RID: 1460 RVA: 0x0001D19C File Offset: 0x0001B39C
		public unsafe bool isWorldTransformDirty
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 627082, RefRangeEnd = 627084, XrefRangeStart = 627082, XrefRangeEnd = 627082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_isWorldTransformDirty_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 627084, RefRangeEnd = 627085, XrefRangeStart = 627084, XrefRangeEnd = 627084, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_set_isWorldTransformDirty_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x060005B5 RID: 1461 RVA: 0x0001D1F0 File Offset: 0x0001B3F0
		// (set) Token: 0x060005B6 RID: 1462 RVA: 0x0001D240 File Offset: 0x0001B440
		public unsafe bool isWorldTransformInverseDirty
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_isWorldTransformInverseDirty_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_set_isWorldTransformInverseDirty_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x060005B7 RID: 1463 RVA: 0x0001D294 File Offset: 0x0001B494
		public unsafe Matrix4x4 worldTransform
		{
			[CallerCount(19)]
			[CachedScanResults(RefRangeStart = 627086, RefRangeEnd = 627105, XrefRangeStart = 627085, XrefRangeEnd = 627086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_worldTransform_Public_get_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x060005B8 RID: 1464 RVA: 0x0001D2E4 File Offset: 0x0001B4E4
		public unsafe ref Matrix4x4 worldTransformRef
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 627106, RefRangeEnd = 627111, XrefRangeStart = 627105, XrefRangeEnd = 627106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_worldTransformRef_Internal_get_byref_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ref Matrix4x4>(intPtr3) : null;
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x0001D33C File Offset: 0x0001B53C
		public unsafe ref Matrix4x4 worldTransformInverse
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 627111, RefRangeEnd = 627116, XrefRangeStart = 627111, XrefRangeEnd = 627111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_worldTransformInverse_Internal_get_byref_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ref Matrix4x4>(intPtr3) : null;
			}
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x0001D394 File Offset: 0x0001B594
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 627133, RefRangeEnd = 627142, XrefRangeStart = 627116, XrefRangeEnd = 627133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateWorldTransform()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UpdateWorldTransform_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x0001D3D8 File Offset: 0x0001B5D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 627142, XrefRangeEnd = 627144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateWorldTransformInverse()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UpdateWorldTransformInverse_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x060005BC RID: 1468 RVA: 0x0001D41C File Offset: 0x0001B61C
		// (set) Token: 0x060005BD RID: 1469 RVA: 0x0001D46C File Offset: 0x0001B66C
		public unsafe bool isWorldClipDirty
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 627144, RefRangeEnd = 627146, XrefRangeStart = 627144, XrefRangeEnd = 627144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_isWorldClipDirty_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 627146, RefRangeEnd = 627147, XrefRangeStart = 627146, XrefRangeEnd = 627146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_set_isWorldClipDirty_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x060005BE RID: 1470 RVA: 0x0001D4C0 File Offset: 0x0001B6C0
		public unsafe Rect worldClip
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 627148, RefRangeEnd = 627152, XrefRangeStart = 627147, XrefRangeEnd = 627148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_worldClip_Internal_get_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x060005BF RID: 1471 RVA: 0x0001D510 File Offset: 0x0001B710
		public unsafe Rect worldClipMinusGroup
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 627153, RefRangeEnd = 627154, XrefRangeStart = 627152, XrefRangeEnd = 627153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_worldClipMinusGroup_Internal_get_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060005C0 RID: 1472 RVA: 0x0001D560 File Offset: 0x0001B760
		public unsafe bool worldClipIsInfinite
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 627154, XrefRangeEnd = 627155, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_worldClipIsInfinite_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x0001D5B0 File Offset: 0x0001B7B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 627157, RefRangeEnd = 627158, XrefRangeStart = 627155, XrefRangeEnd = 627157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureWorldTransformAndClipUpToDate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_EnsureWorldTransformAndClipUpToDate_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x0001D5F4 File Offset: 0x0001B7F4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 627170, RefRangeEnd = 627174, XrefRangeStart = 627158, XrefRangeEnd = 627170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateWorldClip()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UpdateWorldClip_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x0001D638 File Offset: 0x0001B838
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 627174, XrefRangeEnd = 627183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Rect CombineClipRects(Rect rect, Rect parentRect)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref parentRect;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_CombineClipRects_Private_Rect_Rect_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x0001D6B0 File Offset: 0x0001B8B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 627183, XrefRangeEnd = 627227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Rect SubstractBorderPadding(Rect worldRect)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref worldRect;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_SubstractBorderPadding_Private_Rect_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x0001D714 File Offset: 0x0001B914
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 627244, RefRangeEnd = 627245, XrefRangeStart = 627227, XrefRangeEnd = 627244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Rect ComputeAAAlignedBound(Rect position, Matrix4x4 mat)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mat;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_ComputeAAAlignedBound_Internal_Static_Rect_Rect_Matrix4x4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x060005C6 RID: 1478 RVA: 0x0001D77C File Offset: 0x0001B97C
		// (set) Token: 0x060005C7 RID: 1479 RVA: 0x0001D7CC File Offset: 0x0001B9CC
		public unsafe PseudoStates pseudoStates
		{
			[CallerCount(33)]
			[CachedScanResults(RefRangeStart = 627245, RefRangeEnd = 627278, XrefRangeStart = 627245, XrefRangeEnd = 627245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_pseudoStates_Internal_get_PseudoStates_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(29)]
			[CachedScanResults(RefRangeStart = 627278, RefRangeEnd = 627307, XrefRangeStart = 627278, XrefRangeEnd = 627278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_set_pseudoStates_Internal_set_Void_PseudoStates_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x060005C8 RID: 1480 RVA: 0x0001D820 File Offset: 0x0001BA20
		// (set) Token: 0x060005C9 RID: 1481 RVA: 0x0001D870 File Offset: 0x0001BA70
		public unsafe int containedPointerIds
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_containedPointerIds_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_set_containedPointerIds_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x0001D8C4 File Offset: 0x0001BAC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 627307, XrefRangeEnd = 627315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateHoverPseudoState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UpdateHoverPseudoState_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x060005CB RID: 1483 RVA: 0x0001D908 File Offset: 0x0001BB08
		// (set) Token: 0x060005CC RID: 1484 RVA: 0x0001D958 File Offset: 0x0001BB58
		public unsafe PickingMode pickingMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_pickingMode_Public_get_PickingMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_set_pickingMode_Public_set_Void_PickingMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x060005CD RID: 1485 RVA: 0x0001D9AC File Offset: 0x0001BBAC
		// (set) Token: 0x060005CE RID: 1486 RVA: 0x0001D9F8 File Offset: 0x0001BBF8
		public unsafe string name
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 627315, RefRangeEnd = 627322, XrefRangeStart = 627315, XrefRangeEnd = 627315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(44)]
			[CachedScanResults(RefRangeStart = 627324, RefRangeEnd = 627368, XrefRangeStart = 627322, XrefRangeEnd = 627324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_set_name_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x060005CF RID: 1487 RVA: 0x0001DA54 File Offset: 0x0001BC54
		public unsafe List<string> classList
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 627379, RefRangeEnd = 627380, XrefRangeStart = 627368, XrefRangeEnd = 627379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_classList_Internal_get_List_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr3) : null;
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x060005D0 RID: 1488 RVA: 0x0001DAAC File Offset: 0x0001BCAC
		public unsafe string fullTypeName
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 627383, RefRangeEnd = 627384, XrefRangeStart = 627380, XrefRangeEnd = 627383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_fullTypeName_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x060005D1 RID: 1489 RVA: 0x0001DAF8 File Offset: 0x0001BCF8
		public unsafe string typeName
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 627390, RefRangeEnd = 627392, XrefRangeStart = 627384, XrefRangeEnd = 627390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_typeName_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x060005D2 RID: 1490 RVA: 0x0001DB44 File Offset: 0x0001BD44
		// (set) Token: 0x060005D3 RID: 1491 RVA: 0x0001DB9C File Offset: 0x0001BD9C
		public unsafe YogaNode yogaNode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_yogaNode_Internal_get_YogaNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<YogaNode>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 627392, XrefRangeEnd = 627396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_set_yogaNode_Private_set_Void_YogaNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x060005D4 RID: 1492 RVA: 0x0001DBF8 File Offset: 0x0001BDF8
		public unsafe ref ComputedStyle computedStyle
		{
			[CallerCount(99)]
			[CachedScanResults(RefRangeStart = 627396, RefRangeEnd = 627495, XrefRangeStart = 627396, XrefRangeEnd = 627396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_computedStyle_Internal_get_byref_ComputedStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ref ComputedStyle>(intPtr3) : null;
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060005D5 RID: 1493 RVA: 0x0001DC50 File Offset: 0x0001BE50
		public unsafe bool hasInlineStyle
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 627495, RefRangeEnd = 627498, XrefRangeStart = 627495, XrefRangeEnd = 627495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_hasInlineStyle_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060005D6 RID: 1494 RVA: 0x0001DCA0 File Offset: 0x0001BEA0
		// (set) Token: 0x060005D7 RID: 1495 RVA: 0x0001DCF0 File Offset: 0x0001BEF0
		public unsafe bool styleInitialized
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 627498, RefRangeEnd = 627502, XrefRangeStart = 627498, XrefRangeEnd = 627498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_styleInitialized_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 627502, RefRangeEnd = 627503, XrefRangeStart = 627502, XrefRangeEnd = 627502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_set_styleInitialized_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x0001DD44 File Offset: 0x0001BF44
		[CallerCount(0)]
		public unsafe void ChangeIMGUIContainerCount(int delta)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref delta;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_ChangeIMGUIContainerCount_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x0001DD98 File Offset: 0x0001BF98
		[CallerCount(66)]
		[CachedScanResults(RefRangeStart = 627545, RefRangeEnd = 627611, XrefRangeStart = 627503, XrefRangeEnd = 627545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VisualElement()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualElement>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x0001DDE4 File Offset: 0x0001BFE4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 627679, RefRangeEnd = 627683, XrefRangeStart = 627611, XrefRangeEnd = 627679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ExecuteDefaultAction(EventBase evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VisualElement.NativeMethodInfoPtr_ExecuteDefaultAction_Protected_Virtual_Void_EventBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x0001DE48 File Offset: 0x0001C048
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 627683, XrefRangeEnd = 627684, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Rect GetTooltipRect()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VisualElement.NativeMethodInfoPtr_GetTooltipRect_Internal_Virtual_New_Rect_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x0001DEA4 File Offset: 0x0001C0A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 627684, XrefRangeEnd = 627691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTooltip(TooltipEvent e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_SetTooltip_Private_Void_TooltipEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x0001DF00 File Offset: 0x0001C100
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 627691, XrefRangeEnd = 627692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Focus()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_Focus_Public_Virtual_Final_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x0001DF44 File Offset: 0x0001C144
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 627778, RefRangeEnd = 627783, XrefRangeStart = 627692, XrefRangeEnd = 627778, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetPanel(BaseVisualElementPanel p)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_SetPanel_Internal_Void_BaseVisualElementPanel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x0001DFA0 File Offset: 0x0001C1A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 627800, RefRangeEnd = 627801, XrefRangeStart = 627783, XrefRangeEnd = 627800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WillChangePanel(BaseVisualElementPanel destinationPanel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(destinationPanel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_WillChangePanel_Private_Void_BaseVisualElementPanel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x0001DFFC File Offset: 0x0001C1FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 627824, RefRangeEnd = 627825, XrefRangeStart = 627801, XrefRangeEnd = 627824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HasChangedPanel(BaseVisualElementPanel prevPanel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(prevPanel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_HasChangedPanel_Private_Void_BaseVisualElementPanel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x0001E058 File Offset: 0x0001C258
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 627825, XrefRangeEnd = 627826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SendEvent(EventBase e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_SendEvent_Public_Virtual_Final_Void_EventBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x0001E0B4 File Offset: 0x0001C2B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 627826, XrefRangeEnd = 627827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SendEvent(EventBase e, DispatchMode dispatchMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dispatchMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_SendEvent_Internal_Virtual_Final_Void_EventBase_DispatchMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x0001E120 File Offset: 0x0001C320
		[CallerCount(78)]
		[CachedScanResults(RefRangeStart = 627827, RefRangeEnd = 627905, XrefRangeStart = 627827, XrefRangeEnd = 627827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void IncrementVersion(VersionChangeType changeType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref changeType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_IncrementVersion_Internal_Void_VersionChangeType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x0001E174 File Offset: 0x0001C374
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 627905, XrefRangeEnd = 627906, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InvokeHierarchyChanged(HierarchyChangeType changeType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref changeType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_InvokeHierarchyChanged_Internal_Void_HierarchyChangeType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x0001E1C8 File Offset: 0x0001C3C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 627943, RefRangeEnd = 627944, XrefRangeStart = 627906, XrefRangeEnd = 627943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SetEnabledFromHierarchyPrivate(bool state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_SetEnabledFromHierarchyPrivate_Private_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060005E6 RID: 1510 RVA: 0x0001E22C File Offset: 0x0001C42C
		public unsafe bool isParentEnabledInHierarchy
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_isParentEnabledInHierarchy_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x060005E7 RID: 1511 RVA: 0x0001E27C File Offset: 0x0001C47C
		public unsafe bool enabledInHierarchy
		{
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 627944, RefRangeEnd = 627954, XrefRangeStart = 627944, XrefRangeEnd = 627944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_enabledInHierarchy_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x060005E8 RID: 1512 RVA: 0x0001E2CC File Offset: 0x0001C4CC
		// (set) Token: 0x060005E9 RID: 1513 RVA: 0x0001E31C File Offset: 0x0001C51C
		public unsafe bool enabledSelf
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_enabledSelf_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_set_enabledSelf_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x0001E370 File Offset: 0x0001C570
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 627955, RefRangeEnd = 627959, XrefRangeStart = 627954, XrefRangeEnd = 627955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetEnabled(bool value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_SetEnabled_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x0001E3C4 File Offset: 0x0001C5C4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 627965, RefRangeEnd = 627969, XrefRangeStart = 627959, XrefRangeEnd = 627965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PropagateEnabledToChildren(bool value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_PropagateEnabledToChildren_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x060005EC RID: 1516 RVA: 0x0001E418 File Offset: 0x0001C618
		// (set) Token: 0x060005ED RID: 1517 RVA: 0x0001E468 File Offset: 0x0001C668
		public unsafe bool visible
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 627972, RefRangeEnd = 627977, XrefRangeStart = 627969, XrefRangeEnd = 627972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_visible_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 627986, RefRangeEnd = 627992, XrefRangeStart = 627977, XrefRangeEnd = 627986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_set_visible_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x0001E4BC File Offset: 0x0001C6BC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 627992, RefRangeEnd = 627998, XrefRangeStart = 627992, XrefRangeEnd = 627992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MarkDirtyRepaint()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_MarkDirtyRepaint_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x060005EF RID: 1519 RVA: 0x0001E500 File Offset: 0x0001C700
		// (set) Token: 0x060005F0 RID: 1520 RVA: 0x0001E558 File Offset: 0x0001C758
		public unsafe Action<MeshGenerationContext> generateVisualContent
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_generateVisualContent_Public_get_Action_1_MeshGenerationContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Action<MeshGenerationContext>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 627998, XrefRangeEnd = 627999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_set_generateVisualContent_Public_set_Void_Action_1_MeshGenerationContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x0001E5B4 File Offset: 0x0001C7B4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 628008, RefRangeEnd = 628010, XrefRangeStart = 627999, XrefRangeEnd = 628008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InvokeGenerateVisualContent(MeshGenerationContext mgc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mgc);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_InvokeGenerateVisualContent_Internal_Void_MeshGenerationContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x0001E610 File Offset: 0x0001C810
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 628016, RefRangeEnd = 628018, XrefRangeStart = 628010, XrefRangeEnd = 628016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetFullHierarchicalViewDataKey(StringBuilder key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_GetFullHierarchicalViewDataKey_Internal_Void_StringBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x0001E66C File Offset: 0x0001C86C
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 628029, RefRangeEnd = 628037, XrefRangeStart = 628018, XrefRangeEnd = 628029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetFullHierarchicalViewDataKey()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_GetFullHierarchicalViewDataKey_Internal_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x0001E6B8 File Offset: 0x0001C8B8
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 628055, RefRangeEnd = 628063, XrefRangeStart = 628037, XrefRangeEnd = 628055, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OverwriteFromViewData(Object obj, string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_OverwriteFromViewData_Internal_Void_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x0001E72C File Offset: 0x0001C92C
		[CallerCount(30)]
		[CachedScanResults(RefRangeStart = 628064, RefRangeEnd = 628094, XrefRangeStart = 628063, XrefRangeEnd = 628064, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SaveViewData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_SaveViewData_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x0001E770 File Offset: 0x0001C970
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 628096, RefRangeEnd = 628097, XrefRangeStart = 628094, XrefRangeEnd = 628096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsViewDataPersitenceSupportedOnChildren(bool existingState)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref existingState;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_IsViewDataPersitenceSupportedOnChildren_Internal_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x0001E7D4 File Offset: 0x0001C9D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 628097, RefRangeEnd = 628098, XrefRangeStart = 628097, XrefRangeEnd = 628097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnViewDataReady(bool enablePersistence)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref enablePersistence;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_OnViewDataReady_Internal_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x0001E828 File Offset: 0x0001CA28
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnViewDataReady()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VisualElement.NativeMethodInfoPtr_OnViewDataReady_Internal_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x0001E878 File Offset: 0x0001CA78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 628098, XrefRangeEnd = 628103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool ContainsPoint(Vector2 localPoint)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref localPoint;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VisualElement.NativeMethodInfoPtr_ContainsPoint_Public_Virtual_New_Boolean_Vector2_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x060005FA RID: 1530 RVA: 0x0001E8E8 File Offset: 0x0001CAE8
		// (set) Token: 0x060005FB RID: 1531 RVA: 0x0001E938 File Offset: 0x0001CB38
		public unsafe bool requireMeasureFunction
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_requireMeasureFunction_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 628105, RefRangeEnd = 628109, XrefRangeStart = 628103, XrefRangeEnd = 628105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_set_requireMeasureFunction_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x0001E98C File Offset: 0x0001CB8C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 628117, RefRangeEnd = 628120, XrefRangeStart = 628109, XrefRangeEnd = 628117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AssignMeasureFunction()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_AssignMeasureFunction_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x0001E9D0 File Offset: 0x0001CBD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 628120, XrefRangeEnd = 628122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveMeasureFunction()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_RemoveMeasureFunction_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x0001EA14 File Offset: 0x0001CC14
		[CallerCount(0)]
		public unsafe virtual Vector2 DoMeasure(float desiredWidth, VisualElement.MeasureMode widthMode, float desiredHeight, VisualElement.MeasureMode heightMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref desiredWidth;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref widthMode;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref desiredHeight;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref heightMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VisualElement.NativeMethodInfoPtr_DoMeasure_FamOrAssem_Virtual_New_Vector2_Single_MeasureMode_Single_MeasureMode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x0001EABC File Offset: 0x0001CCBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 628122, XrefRangeEnd = 628134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe YogaSize Measure(YogaNode node, float width, YogaMeasureMode widthMode, float height, YogaMeasureMode heightMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref widthMode;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref heightMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_Measure_Internal_YogaSize_YogaNode_Single_YogaMeasureMode_Single_YogaMeasureMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x0001EB70 File Offset: 0x0001CD70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 628134, XrefRangeEnd = 628139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FinalizeLayout()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_FinalizeLayout_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x0001EBB4 File Offset: 0x0001CDB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 628146, RefRangeEnd = 628147, XrefRangeStart = 628139, XrefRangeEnd = 628146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetInlineRule(StyleSheet sheet, StyleRule rule)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sheet);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rule);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_SetInlineRule_Internal_Void_StyleSheet_StyleRule_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x0001EC28 File Offset: 0x0001CE28
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 628165, RefRangeEnd = 628167, XrefRangeStart = 628147, XrefRangeEnd = 628165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetComputedStyle(ref ComputedStyle newStyle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(newStyle);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_SetComputedStyle_Internal_Void_byref_ComputedStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x0001EC84 File Offset: 0x0001CE84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 628167, XrefRangeEnd = 628198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VisualElement.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x0001ECDC File Offset: 0x0001CEDC
		[CallerCount(41)]
		[CachedScanResults(RefRangeStart = 628198, RefRangeEnd = 628239, XrefRangeStart = 628198, XrefRangeEnd = 628198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<string> GetClassesForIteration()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_GetClassesForIteration_Internal_List_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr3) : null;
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x0001ED34 File Offset: 0x0001CF34
		[CallerCount(188)]
		[CachedScanResults(RefRangeStart = 628266, RefRangeEnd = 628454, XrefRangeStart = 628239, XrefRangeEnd = 628266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddToClassList(string className)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(className);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_AddToClassList_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x0001ED90 File Offset: 0x0001CF90
		[CallerCount(34)]
		[CachedScanResults(RefRangeStart = 628469, RefRangeEnd = 628503, XrefRangeStart = 628454, XrefRangeEnd = 628469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveFromClassList(string className)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(className);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_RemoveFromClassList_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x0001EDEC File Offset: 0x0001CFEC
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 628505, RefRangeEnd = 628515, XrefRangeStart = 628503, XrefRangeEnd = 628505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnableInClassList(string className, bool enable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(className);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref enable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_EnableInClassList_Public_Void_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x0001EE58 File Offset: 0x0001D058
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 628521, RefRangeEnd = 628525, XrefRangeStart = 628515, XrefRangeEnd = 628521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ClassListContains(string cls)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(cls);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_ClassListContains_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x0001EEC0 File Offset: 0x0001D0C0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 628530, RefRangeEnd = 628536, XrefRangeStart = 628525, XrefRangeEnd = 628530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetProperty(PropertyName key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref key;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_GetProperty_Internal_Object_PropertyName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x0001EF28 File Offset: 0x0001D128
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 628541, RefRangeEnd = 628542, XrefRangeStart = 628536, XrefRangeEnd = 628541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetProperty(PropertyName key, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref key;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_SetProperty_Internal_Void_PropertyName_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x0001EF94 File Offset: 0x0001D194
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 628542, XrefRangeEnd = 628547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasProperty(PropertyName key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref key;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_HasProperty_Internal_Boolean_PropertyName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x0001EFF8 File Offset: 0x0001D1F8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 628560, RefRangeEnd = 628566, XrefRangeStart = 628547, XrefRangeEnd = 628560, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetPropertyInternal(PropertyName key, out Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref key;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_TryGetPropertyInternal_Private_Boolean_PropertyName_byref_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			value = ((intPtr4 == 0) ? null : new Object(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x0001F08C File Offset: 0x0001D28C
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 628572, RefRangeEnd = 628580, XrefRangeStart = 628566, XrefRangeEnd = 628572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CheckUserKeyArgument(PropertyName key)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref key;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_CheckUserKeyArgument_Private_Static_Void_PropertyName_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x0001F0D4 File Offset: 0x0001D2D4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 628598, RefRangeEnd = 628602, XrefRangeStart = 628580, XrefRangeEnd = 628598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetPropertyInternal(PropertyName key, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref key;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_SetPropertyInternal_Private_Void_PropertyName_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x0001F140 File Offset: 0x0001D340
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 628602, XrefRangeEnd = 628619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateCursorStyle(long eventType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref eventType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UpdateCursorStyle_Private_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x0001F194 File Offset: 0x0001D394
		// (set) Token: 0x06000717 RID: 1815 RVA: 0x00024DF4 File Offset: 0x00022FF4
		public unsafe VisualElement.RenderTargetMode subRenderTargetMode
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 628619, RefRangeEnd = 628621, XrefRangeStart = 628619, XrefRangeEnd = 628619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_subRenderTargetMode_Internal_get_RenderTargetMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				bool flag = this.m_SubRenderTargetMode == value;
				if (!flag)
				{
					Debug.Assert(Application.isEditor, "subRenderTargetMode is not supported on runtime yet");
					this.m_SubRenderTargetMode = value;
					this.IncrementVersion(VersionChangeType.Repaint);
				}
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000611 RID: 1553 RVA: 0x0001F1E4 File Offset: 0x0001D3E4
		// (set) Token: 0x06000719 RID: 1817 RVA: 0x00024EBC File Offset: 0x000230BC
		public unsafe Material defaultMaterial
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 628621, RefRangeEnd = 628623, XrefRangeStart = 628621, XrefRangeEnd = 628621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_defaultMaterial_Internal_get_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
			}
			set
			{
				bool flag = this.m_defaultMaterial == value;
				if (!flag)
				{
					this.m_defaultMaterial = value;
					this.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Repaint);
				}
			}
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x0001F23C File Offset: 0x0001D43C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 628624, RefRangeEnd = 628630, XrefRangeStart = 628623, XrefRangeEnd = 628624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VisualElementAnimationSystem GetAnimationSystem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_GetAnimationSystem_Private_VisualElementAnimationSystem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElementAnimationSystem>(intPtr3) : null;
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x0001F294 File Offset: 0x0001D494
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 628642, RefRangeEnd = 628643, XrefRangeStart = 628630, XrefRangeEnd = 628642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterAnimation(UnityEngine.UIElements.Experimental.IValueAnimationUpdate anim)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(anim);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_RegisterAnimation_Internal_Void_IValueAnimationUpdate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x0001F2F0 File Offset: 0x0001D4F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 628648, RefRangeEnd = 628649, XrefRangeStart = 628643, XrefRangeEnd = 628648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterAnimation(UnityEngine.UIElements.Experimental.IValueAnimationUpdate anim)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(anim);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnregisterAnimation_Internal_Void_IValueAnimationUpdate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x0001F34C File Offset: 0x0001D54C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 628649, XrefRangeEnd = 628655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterRunningAnimations()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnregisterRunningAnimations_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x0001F390 File Offset: 0x0001D590
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 628655, XrefRangeEnd = 628658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterRunningAnimations()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_RegisterRunningAnimations_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x0001F3D4 File Offset: 0x0001D5D4
		[CallerCount(0)]
		public unsafe static UnityEngine.UIElements.Experimental.ValueAnimation<T> StartAnimation<T>(UnityEngine.UIElements.Experimental.ValueAnimation<T> anim, Func<VisualElement, T> fromValueGetter, T to, int durationMs, Action<VisualElement, T> onValueChanged)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(anim);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fromValueGetter);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = to;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref to;
			}
			ptr2 = intPtr;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationMs;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onValueChanged);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(VisualElement.MethodInfoStoreGeneric_StartAnimation_Private_Static_ValueAnimation_1_T_ValueAnimation_1_T_Func_2_VisualElement_T_T_Int32_Action_2_VisualElement_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr2;
			return (intPtr4 != 0) ? Il2CppObjectPool.Get<UnityEngine.UIElements.Experimental.ValueAnimation<T>>(intPtr4) : null;
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x0001F4CC File Offset: 0x0001D6CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 628658, XrefRangeEnd = 628790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssignStyleValues(VisualElement ve, UnityEngine.UIElements.Experimental.StyleValues src)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(src));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_AssignStyleValues_Private_Static_Void_VisualElement_StyleValues_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x0001F534 File Offset: 0x0001D734
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 628920, RefRangeEnd = 628921, XrefRangeStart = 628790, XrefRangeEnd = 628920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityEngine.UIElements.Experimental.StyleValues ReadCurrentValues(VisualElement ve, UnityEngine.UIElements.Experimental.StyleValues targetValuesToRead)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(targetValuesToRead));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_ReadCurrentValues_Private_StyleValues_VisualElement_StyleValues_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new UnityEngine.UIElements.Experimental.StyleValues(intPtr);
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x0001F5B4 File Offset: 0x0001D7B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 628921, XrefRangeEnd = 628957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual UnityEngine.UIElements.Experimental.ValueAnimation<UnityEngine.UIElements.Experimental.StyleValues> UnityEngine_UIElements_Experimental_ITransitionAnimations_Start(UnityEngine.UIElements.Experimental.StyleValues to, int durationMs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(to));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationMs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_Experimental_ITransitionAnimations_Start_Private_Virtual_Final_New_ValueAnimation_1_StyleValues_StyleValues_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityEngine.UIElements.Experimental.ValueAnimation<UnityEngine.UIElements.Experimental.StyleValues>>(intPtr3) : null;
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x0001F63C File Offset: 0x0001D83C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 628957, XrefRangeEnd = 628981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityEngine.UIElements.Experimental.ValueAnimation<UnityEngine.UIElements.Experimental.StyleValues> Start(Func<VisualElement, UnityEngine.UIElements.Experimental.StyleValues> fromValueGetter, UnityEngine.UIElements.Experimental.StyleValues to, int durationMs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fromValueGetter);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(to));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationMs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_Start_Private_ValueAnimation_1_StyleValues_Func_2_VisualElement_StyleValues_StyleValues_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityEngine.UIElements.Experimental.ValueAnimation<UnityEngine.UIElements.Experimental.StyleValues>>(intPtr3) : null;
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x0600061C RID: 1564 RVA: 0x0001F6DC File Offset: 0x0001D8DC
		public unsafe IExperimentalFeatures experimental
		{
			[CallerCount(68)]
			[CachedScanResults(RefRangeStart = 626522, RefRangeEnd = 626590, XrefRangeStart = 626522, XrefRangeEnd = 626590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_experimental_Public_get_IExperimentalFeatures_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IExperimentalFeatures>(intPtr3) : null;
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x0600061D RID: 1565 RVA: 0x0001F734 File Offset: 0x0001D934
		public unsafe virtual UnityEngine.UIElements.Experimental.ITransitionAnimations UnityEngine.UIElements.IExperimentalFeatures.animation
		{
			[CallerCount(68)]
			[CachedScanResults(RefRangeStart = 626522, RefRangeEnd = 626590, XrefRangeStart = 626522, XrefRangeEnd = 626590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IExperimentalFeatures_get_animation_Private_Virtual_Final_New_get_ITransitionAnimations_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityEngine.UIElements.Experimental.ITransitionAnimations>(intPtr3) : null;
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x0600061E RID: 1566 RVA: 0x0001F78C File Offset: 0x0001D98C
		// (set) Token: 0x0600061F RID: 1567 RVA: 0x0001F7D8 File Offset: 0x0001D9D8
		public unsafe VisualElement.Hierarchy hierarchy
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_hierarchy_Public_get_Hierarchy_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new VisualElement.Hierarchy(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 628981, XrefRangeEnd = 628982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_set_hierarchy_Private_set_Void_Hierarchy_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000620 RID: 1568 RVA: 0x0001F838 File Offset: 0x0001DA38
		// (set) Token: 0x06000621 RID: 1569 RVA: 0x0001F888 File Offset: 0x0001DA88
		public unsafe bool isRootVisualContainer
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_isRootVisualContainer_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_set_isRootVisualContainer_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000622 RID: 1570 RVA: 0x0001F8DC File Offset: 0x0001DADC
		// (set) Token: 0x06000623 RID: 1571 RVA: 0x0001F92C File Offset: 0x0001DB2C
		public unsafe bool disableClipping
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_disableClipping_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 628982, RefRangeEnd = 628984, XrefRangeStart = 628982, XrefRangeEnd = 628982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_set_disableClipping_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x0001F980 File Offset: 0x0001DB80
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 628985, RefRangeEnd = 628988, XrefRangeStart = 628984, XrefRangeEnd = 628985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ShouldClip()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_ShouldClip_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000625 RID: 1573 RVA: 0x0001F9D0 File Offset: 0x0001DBD0
		public unsafe VisualElement parent
		{
			[CallerCount(30)]
			[CachedScanResults(RefRangeStart = 628988, RefRangeEnd = 629018, XrefRangeStart = 628988, XrefRangeEnd = 628988, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_parent_Public_get_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000626 RID: 1574 RVA: 0x0001FA28 File Offset: 0x0001DC28
		// (set) Token: 0x06000627 RID: 1575 RVA: 0x0001FA80 File Offset: 0x0001DC80
		public unsafe BaseVisualElementPanel elementPanel
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_elementPanel_Internal_get_BaseVisualElementPanel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<BaseVisualElementPanel>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629018, XrefRangeEnd = 629019, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_set_elementPanel_Private_set_Void_BaseVisualElementPanel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000628 RID: 1576 RVA: 0x0001FADC File Offset: 0x0001DCDC
		public unsafe IPanel panel
		{
			[CallerCount(78)]
			[CachedScanResults(RefRangeStart = 629019, RefRangeEnd = 629097, XrefRangeStart = 629019, XrefRangeEnd = 629019, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_panel_Public_get_IPanel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPanel>(intPtr3) : null;
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000629 RID: 1577 RVA: 0x0001FB34 File Offset: 0x0001DD34
		public unsafe virtual VisualElement contentContainer
		{
			[CallerCount(68)]
			[CachedScanResults(RefRangeStart = 626522, RefRangeEnd = 626590, XrefRangeStart = 626522, XrefRangeEnd = 626590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VisualElement.NativeMethodInfoPtr_get_contentContainer_Public_Virtual_New_get_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x0600071C RID: 1820 RVA: 0x00024EEF File Offset: 0x000230EF
		// (set) Token: 0x0600062A RID: 1578 RVA: 0x0001FB98 File Offset: 0x0001DD98
		public unsafe VisualTreeAsset visualTreeAssetSource
		{
			get
			{
				return this.m_VisualTreeAssetSource;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629097, XrefRangeEnd = 629098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_set_visualTreeAssetSource_Internal_set_Void_VisualTreeAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x0001FBF4 File Offset: 0x0001DDF4
		[CallerCount(68)]
		[CachedScanResults(RefRangeStart = 629103, RefRangeEnd = 629171, XrefRangeStart = 629098, XrefRangeEnd = 629103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(VisualElement child)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(child);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_Add_Public_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x0001FC50 File Offset: 0x0001DE50
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 629175, RefRangeEnd = 629181, XrefRangeStart = 629171, XrefRangeEnd = 629175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Insert(int index, VisualElement element)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(element);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_Insert_Public_Void_Int32_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x0001FCBC File Offset: 0x0001DEBC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 629182, RefRangeEnd = 629185, XrefRangeStart = 629181, XrefRangeEnd = 629182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x0001FD00 File Offset: 0x0001DF00
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 629186, RefRangeEnd = 629190, XrefRangeStart = 629185, XrefRangeEnd = 629186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VisualElement ElementAt(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_ElementAt_Public_VisualElement_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
		}

		// Token: 0x1700020B RID: 523
		public unsafe VisualElement this[int key]
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 629191, RefRangeEnd = 629197, XrefRangeStart = 629190, XrefRangeEnd = 629191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref key;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_Item_Public_get_VisualElement_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
				}
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000630 RID: 1584 RVA: 0x0001FDD0 File Offset: 0x0001DFD0
		public unsafe int childCount
		{
			[CallerCount(17)]
			[CachedScanResults(RefRangeStart = 629198, RefRangeEnd = 629215, XrefRangeStart = 629197, XrefRangeEnd = 629198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_childCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x0001FE20 File Offset: 0x0001E020
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 629216, RefRangeEnd = 629220, XrefRangeStart = 629215, XrefRangeEnd = 629216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IndexOf(VisualElement element)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_IndexOf_Public_Int32_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x0001FE88 File Offset: 0x0001E088
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629220, XrefRangeEnd = 629242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VisualElement ElementAtTreePath(List<int> childIndexes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(childIndexes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_ElementAtTreePath_Internal_VisualElement_List_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x0001FEF8 File Offset: 0x0001E0F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 629250, RefRangeEnd = 629251, XrefRangeStart = 629242, XrefRangeEnd = 629250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool FindElementInTree(VisualElement element, List<int> outChildIndexes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(outChildIndexes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_FindElementInTree_Internal_Boolean_VisualElement_List_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x0001FF78 File Offset: 0x0001E178
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 629252, RefRangeEnd = 629257, XrefRangeStart = 629251, XrefRangeEnd = 629252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BringToFront()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_BringToFront_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x0001FFBC File Offset: 0x0001E1BC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 629262, RefRangeEnd = 629266, XrefRangeStart = 629257, XrefRangeEnd = 629262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendToBack()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_SendToBack_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x00020000 File Offset: 0x0001E200
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 629267, RefRangeEnd = 629268, XrefRangeStart = 629266, XrefRangeEnd = 629267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlaceBehind(VisualElement sibling)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sibling);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_PlaceBehind_Public_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x0002005C File Offset: 0x0001E25C
		[CallerCount(26)]
		[CachedScanResults(RefRangeStart = 629272, RefRangeEnd = 629298, XrefRangeStart = 629268, XrefRangeEnd = 629272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveFromHierarchy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_RemoveFromHierarchy_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x000200A0 File Offset: 0x0001E2A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 629303, RefRangeEnd = 629304, XrefRangeStart = 629298, XrefRangeEnd = 629303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T GetFirstOfType<T>() where T : class
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.MethodInfoStoreGeneric_GetFirstOfType_Public_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x000200F0 File Offset: 0x0001E2F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629304, XrefRangeEnd = 629309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T GetFirstAncestorOfType<T>() where T : class
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.MethodInfoStoreGeneric_GetFirstAncestorOfType_Public_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x00020140 File Offset: 0x0001E340
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 629309, RefRangeEnd = 629316, XrefRangeStart = 629309, XrefRangeEnd = 629309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Contains(VisualElement child)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(child);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_Contains_Public_Boolean_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x000201A8 File Offset: 0x0001E3A8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 629326, RefRangeEnd = 629328, XrefRangeStart = 629316, XrefRangeEnd = 629326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GatherAllChildren(List<VisualElement> elements)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elements);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_GatherAllChildren_Private_Void_List_1_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x00020204 File Offset: 0x0001E404
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 629328, RefRangeEnd = 629329, XrefRangeStart = 629328, XrefRangeEnd = 629328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VisualElement FindCommonAncestor(VisualElement other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_FindCommonAncestor_Public_VisualElement_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x00020274 File Offset: 0x0001E474
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 629333, RefRangeEnd = 629337, XrefRangeStart = 629329, XrefRangeEnd = 629333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VisualElement GetRoot()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_GetRoot_Internal_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x000202CC File Offset: 0x0001E4CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 629337, RefRangeEnd = 629339, XrefRangeStart = 629337, XrefRangeEnd = 629337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VisualElement GetRootVisualContainer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_GetRootVisualContainer_Internal_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x00020324 File Offset: 0x0001E524
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 629348, RefRangeEnd = 629352, XrefRangeStart = 629339, XrefRangeEnd = 629348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VisualElement GetNextElementDepthFirst()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_GetNextElementDepthFirst_Internal_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x0002037C File Offset: 0x0001E57C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 629362, RefRangeEnd = 629366, XrefRangeStart = 629352, XrefRangeEnd = 629362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VisualElement GetPreviousElementDepthFirst()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_GetPreviousElementDepthFirst_Internal_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x000203D4 File Offset: 0x0001E5D4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 629369, RefRangeEnd = 629371, XrefRangeStart = 629366, XrefRangeEnd = 629369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VisualElement RetargetElement(VisualElement retargetAgainst)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(retargetAgainst);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_RetargetElement_Internal_VisualElement_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000642 RID: 1602 RVA: 0x00020444 File Offset: 0x0001E644
		public unsafe Vector3 positionWithLayout
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 629374, RefRangeEnd = 629375, XrefRangeStart = 629371, XrefRangeEnd = 629374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_positionWithLayout_Private_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x00020494 File Offset: 0x0001E694
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 629411, RefRangeEnd = 629416, XrefRangeStart = 629375, XrefRangeEnd = 629411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetPivotedMatrixWithLayout(out Matrix4x4 result)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &result;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_GetPivotedMatrixWithLayout_Internal_Void_byref_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000644 RID: 1604 RVA: 0x000204EC File Offset: 0x0001E6EC
		public unsafe bool hasDefaultRotationAndScale
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 629420, RefRangeEnd = 629422, XrefRangeStart = 629416, XrefRangeEnd = 629420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_hasDefaultRotationAndScale_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x0002053C File Offset: 0x0001E73C
		[CallerCount(0)]
		public unsafe static float Min(float a, float b, float c, float d)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref c;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref d;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_Min_Internal_Static_Single_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x000205C8 File Offset: 0x0001E7C8
		[CallerCount(0)]
		public unsafe static float Max(float a, float b, float c, float d)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref c;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref d;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_Max_Internal_Static_Single_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x00020654 File Offset: 0x0001E854
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629422, XrefRangeEnd = 629428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TransformAlignedRectToParentSpace(ref Rect rect)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &rect;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_TransformAlignedRectToParentSpace_Private_Void_byref_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x000206AC File Offset: 0x0001E8AC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 629478, RefRangeEnd = 629483, XrefRangeStart = 629428, XrefRangeEnd = 629478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Rect CalculateConservativeRect(ref Matrix4x4 matrix, Rect rect)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &matrix;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rect;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_CalculateConservativeRect_Internal_Static_Rect_byref_Matrix4x4_Rect_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x00020714 File Offset: 0x0001E914
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629483, XrefRangeEnd = 629487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TransformAlignedRect(ref Matrix4x4 matrix, ref Rect rect)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &matrix;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &rect;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_TransformAlignedRect_Internal_Static_Void_byref_Matrix4x4_byref_Rect_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x00020770 File Offset: 0x0001E970
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629487, XrefRangeEnd = 629499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OrderMinMaxRect(ref Rect rect)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &rect;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_OrderMinMaxRect_Internal_Static_Void_byref_Rect_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x000207B8 File Offset: 0x0001E9B8
		[CallerCount(0)]
		public unsafe static Vector2 MultiplyMatrix44Point2(ref Matrix4x4 lhs, Vector2 point)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref point;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_MultiplyMatrix44Point2_Internal_Static_Vector2_byref_Matrix4x4_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x00020820 File Offset: 0x0001EA20
		[CallerCount(0)]
		public unsafe static Vector2 MultiplyVector2(ref Matrix4x4 lhs, Vector2 vector)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref vector;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_MultiplyVector2_Internal_Static_Vector2_byref_Matrix4x4_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x00020888 File Offset: 0x0001EA88
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 629499, RefRangeEnd = 629503, XrefRangeStart = 629499, XrefRangeEnd = 629499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MultiplyMatrix34(ref Matrix4x4 lhs, ref Matrix4x4 rhs, out Matrix4x4 res)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &rhs;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &res;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_MultiplyMatrix34_Internal_Static_Void_byref_Matrix4x4_byref_Matrix4x4_byref_Matrix4x4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x000208F8 File Offset: 0x0001EAF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629503, XrefRangeEnd = 629506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TranslateMatrix34(ref Matrix4x4 lhs, Vector3 rhs, out Matrix4x4 res)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &res;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_TranslateMatrix34_Private_Static_Void_byref_Matrix4x4_Vector3_byref_Matrix4x4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x00020968 File Offset: 0x0001EB68
		[CallerCount(0)]
		public unsafe static void TranslateMatrix34InPlace(ref Matrix4x4 lhs, Vector3 rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_TranslateMatrix34InPlace_Private_Static_Void_byref_Matrix4x4_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000650 RID: 1616 RVA: 0x000209C4 File Offset: 0x0001EBC4
		public unsafe IVisualElementScheduler schedule
		{
			[CallerCount(68)]
			[CachedScanResults(RefRangeStart = 626522, RefRangeEnd = 626590, XrefRangeStart = 626522, XrefRangeEnd = 626590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_schedule_Public_get_IVisualElementScheduler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IVisualElementScheduler>(intPtr3) : null;
			}
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x00020A1C File Offset: 0x0001EC1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629506, XrefRangeEnd = 629518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IVisualElementScheduledItem UnityEngine_UIElements_IVisualElementScheduler_Execute(Action<TimerState> timerUpdateEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(timerUpdateEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IVisualElementScheduler_Execute_Private_Virtual_Final_New_IVisualElementScheduledItem_Action_1_TimerState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IVisualElementScheduledItem>(intPtr3) : null;
			}
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x00020A8C File Offset: 0x0001EC8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629518, XrefRangeEnd = 629530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IVisualElementScheduledItem UnityEngine_UIElements_IVisualElementScheduler_Execute(Action updateEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(updateEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IVisualElementScheduler_Execute_Private_Virtual_Final_New_IVisualElementScheduledItem_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IVisualElementScheduledItem>(intPtr3) : null;
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000653 RID: 1619 RVA: 0x00020AFC File Offset: 0x0001ECFC
		public unsafe IStyle style
		{
			[CallerCount(148)]
			[CachedScanResults(RefRangeStart = 629535, RefRangeEnd = 629683, XrefRangeStart = 629530, XrefRangeEnd = 629535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_style_Public_get_IStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IStyle>(intPtr3) : null;
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000654 RID: 1620 RVA: 0x00020B54 File Offset: 0x0001ED54
		public unsafe ICustomStyle customStyle
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 629689, RefRangeEnd = 629690, XrefRangeStart = 629683, XrefRangeEnd = 629689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_customStyle_Public_get_ICustomStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICustomStyle>(intPtr3) : null;
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000655 RID: 1621 RVA: 0x00020BAC File Offset: 0x0001EDAC
		public unsafe VisualElementStyleSheetSet styleSheets
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 629691, RefRangeEnd = 629694, XrefRangeStart = 629690, XrefRangeEnd = 629691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_styleSheets_Public_get_VisualElementStyleSheetSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new VisualElementStyleSheetSet(intPtr);
			}
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x00020BF8 File Offset: 0x0001EDF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 629720, RefRangeEnd = 629721, XrefRangeStart = 629694, XrefRangeEnd = 629720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddStyleSheetPath(string sheetPath)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sheetPath);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_AddStyleSheetPath_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x00020C54 File Offset: 0x0001EE54
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 629727, RefRangeEnd = 629729, XrefRangeStart = 629721, XrefRangeEnd = 629727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StyleFloat ResolveLengthValue(Length length, bool isRow)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref length;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isRow;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_ResolveLengthValue_Private_StyleFloat_Length_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x00020CCC File Offset: 0x0001EECC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 629754, RefRangeEnd = 629757, XrefRangeStart = 629729, XrefRangeEnd = 629754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector3 ResolveTranslate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_ResolveTranslate_Private_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x00020D1C File Offset: 0x0001EF1C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 629783, RefRangeEnd = 629785, XrefRangeStart = 629757, XrefRangeEnd = 629783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector3 ResolveTransformOrigin()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_ResolveTransformOrigin_Private_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x00020D6C File Offset: 0x0001EF6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629785, XrefRangeEnd = 629800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Quaternion ResolveRotation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_ResolveRotation_Private_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x00020DBC File Offset: 0x0001EFBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629800, XrefRangeEnd = 629813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector3 ResolveScale()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_ResolveScale_Private_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x0600065C RID: 1628 RVA: 0x00020E0C File Offset: 0x0001F00C
		// (set) Token: 0x0600065D RID: 1629 RVA: 0x00020E58 File Offset: 0x0001F058
		public unsafe string tooltip
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 629824, RefRangeEnd = 629828, XrefRangeStart = 629813, XrefRangeEnd = 629824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_tooltip_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 629855, RefRangeEnd = 629858, XrefRangeStart = 629828, XrefRangeEnd = 629855, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_set_tooltip_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x0600065E RID: 1630 RVA: 0x00020EB4 File Offset: 0x0001F0B4
		public unsafe VisualElement.TypeData typeData
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 629883, RefRangeEnd = 629885, XrefRangeStart = 629858, XrefRangeEnd = 629883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_typeData_Private_get_TypeData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement.TypeData>(intPtr3) : null;
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x0600065F RID: 1631 RVA: 0x00020F0C File Offset: 0x0001F10C
		public unsafe IResolvedStyle resolvedStyle
		{
			[CallerCount(941)]
			[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_get_resolvedStyle_Public_get_IResolvedStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IResolvedStyle>(intPtr3) : null;
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000660 RID: 1632 RVA: 0x00020F64 File Offset: 0x0001F164
		public unsafe virtual Color UnityEngine.UIElements.IResolvedStyle.backgroundColor
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629885, XrefRangeEnd = 629886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_backgroundColor_Private_Virtual_Final_New_get_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000661 RID: 1633 RVA: 0x00020FB4 File Offset: 0x0001F1B4
		public unsafe virtual Color UnityEngine.UIElements.IResolvedStyle.borderBottomColor
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629886, XrefRangeEnd = 629887, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_borderBottomColor_Private_Virtual_Final_New_get_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000662 RID: 1634 RVA: 0x00021004 File Offset: 0x0001F204
		public unsafe virtual float UnityEngine.UIElements.IResolvedStyle.borderBottomLeftRadius
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629887, XrefRangeEnd = 629888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_borderBottomLeftRadius_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000663 RID: 1635 RVA: 0x00021054 File Offset: 0x0001F254
		public unsafe virtual float UnityEngine.UIElements.IResolvedStyle.borderBottomRightRadius
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629888, XrefRangeEnd = 629889, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_borderBottomRightRadius_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000664 RID: 1636 RVA: 0x000210A4 File Offset: 0x0001F2A4
		public unsafe virtual float UnityEngine.UIElements.IResolvedStyle.borderBottomWidth
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629889, XrefRangeEnd = 629891, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_borderBottomWidth_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000665 RID: 1637 RVA: 0x000210F4 File Offset: 0x0001F2F4
		public unsafe virtual Color UnityEngine.UIElements.IResolvedStyle.borderLeftColor
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629891, XrefRangeEnd = 629892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_borderLeftColor_Private_Virtual_Final_New_get_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000666 RID: 1638 RVA: 0x00021144 File Offset: 0x0001F344
		public unsafe virtual float UnityEngine.UIElements.IResolvedStyle.borderLeftWidth
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629892, XrefRangeEnd = 629894, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_borderLeftWidth_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000667 RID: 1639 RVA: 0x00021194 File Offset: 0x0001F394
		public unsafe virtual Color UnityEngine.UIElements.IResolvedStyle.borderRightColor
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629894, XrefRangeEnd = 629895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_borderRightColor_Private_Virtual_Final_New_get_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000668 RID: 1640 RVA: 0x000211E4 File Offset: 0x0001F3E4
		public unsafe virtual float UnityEngine.UIElements.IResolvedStyle.borderRightWidth
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629895, XrefRangeEnd = 629897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_borderRightWidth_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000669 RID: 1641 RVA: 0x00021234 File Offset: 0x0001F434
		public unsafe virtual Color UnityEngine.UIElements.IResolvedStyle.borderTopColor
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629897, XrefRangeEnd = 629898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_borderTopColor_Private_Virtual_Final_New_get_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x0600066A RID: 1642 RVA: 0x00021284 File Offset: 0x0001F484
		public unsafe virtual float UnityEngine.UIElements.IResolvedStyle.borderTopLeftRadius
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629898, XrefRangeEnd = 629899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_borderTopLeftRadius_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x0600066B RID: 1643 RVA: 0x000212D4 File Offset: 0x0001F4D4
		public unsafe virtual float UnityEngine.UIElements.IResolvedStyle.borderTopRightRadius
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629899, XrefRangeEnd = 629900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_borderTopRightRadius_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x0600066C RID: 1644 RVA: 0x00021324 File Offset: 0x0001F524
		public unsafe virtual float UnityEngine.UIElements.IResolvedStyle.borderTopWidth
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629900, XrefRangeEnd = 629902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_borderTopWidth_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x0600066D RID: 1645 RVA: 0x00021374 File Offset: 0x0001F574
		public unsafe virtual float UnityEngine.UIElements.IResolvedStyle.bottom
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629902, XrefRangeEnd = 629904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_bottom_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x0600066E RID: 1646 RVA: 0x000213C4 File Offset: 0x0001F5C4
		public unsafe virtual Color UnityEngine.UIElements.IResolvedStyle.color
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629904, XrefRangeEnd = 629905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_color_Private_Virtual_Final_New_get_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x0600066F RID: 1647 RVA: 0x00021414 File Offset: 0x0001F614
		public unsafe virtual DisplayStyle UnityEngine.UIElements.IResolvedStyle.display
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629905, XrefRangeEnd = 629906, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_display_Private_Virtual_Final_New_get_DisplayStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000670 RID: 1648 RVA: 0x00021464 File Offset: 0x0001F664
		public unsafe virtual FlexDirection UnityEngine.UIElements.IResolvedStyle.flexDirection
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629906, XrefRangeEnd = 629907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_flexDirection_Private_Virtual_Final_New_get_FlexDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000671 RID: 1649 RVA: 0x000214B4 File Offset: 0x0001F6B4
		public unsafe virtual float UnityEngine.UIElements.IResolvedStyle.flexGrow
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629907, XrefRangeEnd = 629908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_flexGrow_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000672 RID: 1650 RVA: 0x00021504 File Offset: 0x0001F704
		public unsafe virtual float UnityEngine.UIElements.IResolvedStyle.flexShrink
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629908, XrefRangeEnd = 629909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_flexShrink_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000673 RID: 1651 RVA: 0x00021554 File Offset: 0x0001F754
		public unsafe virtual float UnityEngine.UIElements.IResolvedStyle.height
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629909, XrefRangeEnd = 629911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_height_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000674 RID: 1652 RVA: 0x000215A4 File Offset: 0x0001F7A4
		public unsafe virtual float UnityEngine.UIElements.IResolvedStyle.left
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629911, XrefRangeEnd = 629913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_left_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000675 RID: 1653 RVA: 0x000215F4 File Offset: 0x0001F7F4
		public unsafe virtual float UnityEngine.UIElements.IResolvedStyle.marginBottom
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629913, XrefRangeEnd = 629915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_marginBottom_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000676 RID: 1654 RVA: 0x00021644 File Offset: 0x0001F844
		public unsafe virtual float UnityEngine.UIElements.IResolvedStyle.marginLeft
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629915, XrefRangeEnd = 629917, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_marginLeft_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000677 RID: 1655 RVA: 0x00021694 File Offset: 0x0001F894
		public unsafe virtual float UnityEngine.UIElements.IResolvedStyle.marginRight
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629917, XrefRangeEnd = 629919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_marginRight_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000678 RID: 1656 RVA: 0x000216E4 File Offset: 0x0001F8E4
		public unsafe virtual float UnityEngine.UIElements.IResolvedStyle.marginTop
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629919, XrefRangeEnd = 629921, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_marginTop_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000679 RID: 1657 RVA: 0x00021734 File Offset: 0x0001F934
		public unsafe virtual StyleFloat UnityEngine.UIElements.IResolvedStyle.minHeight
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629921, XrefRangeEnd = 629923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_minHeight_Private_Virtual_Final_New_get_StyleFloat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x0600067A RID: 1658 RVA: 0x00021784 File Offset: 0x0001F984
		public unsafe virtual StyleFloat UnityEngine.UIElements.IResolvedStyle.minWidth
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629923, XrefRangeEnd = 629925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_minWidth_Private_Virtual_Final_New_get_StyleFloat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x0600067B RID: 1659 RVA: 0x000217D4 File Offset: 0x0001F9D4
		public unsafe virtual float UnityEngine.UIElements.IResolvedStyle.opacity
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629925, XrefRangeEnd = 629926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_opacity_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x0600067C RID: 1660 RVA: 0x00021824 File Offset: 0x0001FA24
		public unsafe virtual float UnityEngine.UIElements.IResolvedStyle.paddingBottom
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629926, XrefRangeEnd = 629928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_paddingBottom_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x0600067D RID: 1661 RVA: 0x00021874 File Offset: 0x0001FA74
		public unsafe virtual float UnityEngine.UIElements.IResolvedStyle.paddingLeft
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629928, XrefRangeEnd = 629930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_paddingLeft_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x0600067E RID: 1662 RVA: 0x000218C4 File Offset: 0x0001FAC4
		public unsafe virtual float UnityEngine.UIElements.IResolvedStyle.paddingRight
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629930, XrefRangeEnd = 629932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_paddingRight_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x0600067F RID: 1663 RVA: 0x00021914 File Offset: 0x0001FB14
		public unsafe virtual float UnityEngine.UIElements.IResolvedStyle.paddingTop
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629932, XrefRangeEnd = 629934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_paddingTop_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000680 RID: 1664 RVA: 0x00021964 File Offset: 0x0001FB64
		public unsafe virtual float UnityEngine.UIElements.IResolvedStyle.right
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629934, XrefRangeEnd = 629936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_right_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000681 RID: 1665 RVA: 0x000219B4 File Offset: 0x0001FBB4
		public unsafe virtual Scale UnityEngine.UIElements.IResolvedStyle.scale
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629936, XrefRangeEnd = 629937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_scale_Private_Virtual_Final_New_get_Scale_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000682 RID: 1666 RVA: 0x00021A04 File Offset: 0x0001FC04
		public unsafe virtual float UnityEngine.UIElements.IResolvedStyle.top
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629937, XrefRangeEnd = 629939, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_top_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000683 RID: 1667 RVA: 0x00021A54 File Offset: 0x0001FC54
		public unsafe virtual Vector3 UnityEngine.UIElements.IResolvedStyle.transformOrigin
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629939, XrefRangeEnd = 629940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_transformOrigin_Private_Virtual_Final_New_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000684 RID: 1668 RVA: 0x00021AA4 File Offset: 0x0001FCA4
		public unsafe virtual Vector3 UnityEngine.UIElements.IResolvedStyle.translate
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629940, XrefRangeEnd = 629941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_translate_Private_Virtual_Final_New_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000685 RID: 1669 RVA: 0x00021AF4 File Offset: 0x0001FCF4
		public unsafe virtual Color UnityEngine.UIElements.IResolvedStyle.unityBackgroundImageTintColor
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629941, XrefRangeEnd = 629942, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_unityBackgroundImageTintColor_Private_Virtual_Final_New_get_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000686 RID: 1670 RVA: 0x00021B44 File Offset: 0x0001FD44
		public unsafe virtual int UnityEngine.UIElements.IResolvedStyle.unitySliceLeft
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629942, XrefRangeEnd = 629943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_unitySliceLeft_Private_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000687 RID: 1671 RVA: 0x00021B94 File Offset: 0x0001FD94
		public unsafe virtual int UnityEngine.UIElements.IResolvedStyle.unitySliceRight
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629943, XrefRangeEnd = 629944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_unitySliceRight_Private_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000688 RID: 1672 RVA: 0x00021BE4 File Offset: 0x0001FDE4
		public unsafe virtual Color UnityEngine.UIElements.IResolvedStyle.unityTextOutlineColor
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629944, XrefRangeEnd = 629945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_unityTextOutlineColor_Private_Virtual_Final_New_get_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000689 RID: 1673 RVA: 0x00021C34 File Offset: 0x0001FE34
		public unsafe virtual float UnityEngine.UIElements.IResolvedStyle.unityTextOutlineWidth
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629945, XrefRangeEnd = 629946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_unityTextOutlineWidth_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x0600068A RID: 1674 RVA: 0x00021C84 File Offset: 0x0001FE84
		public unsafe virtual Visibility UnityEngine.UIElements.IResolvedStyle.visibility
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629946, XrefRangeEnd = 629947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_visibility_Private_Virtual_Final_New_get_Visibility_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x0600068B RID: 1675 RVA: 0x00021CD4 File Offset: 0x0001FED4
		public unsafe virtual WhiteSpace UnityEngine.UIElements.IResolvedStyle.whiteSpace
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629947, XrefRangeEnd = 629948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_whiteSpace_Private_Virtual_Final_New_get_WhiteSpace_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x0600068C RID: 1676 RVA: 0x00021D24 File Offset: 0x0001FF24
		public unsafe virtual float UnityEngine.UIElements.IResolvedStyle.width
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 629948, XrefRangeEnd = 629950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_width_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x00021D74 File Offset: 0x0001FF74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe YogaSize _AssignMeasureFunction_b__254_0(YogaNode node, float f, YogaMeasureMode mode, float f1, YogaMeasureMode heightMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref f;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref f1;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref heightMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.NativeMethodInfoPtr__AssignMeasureFunction_b__254_0_Private_YogaSize_YogaNode_Single_YogaMeasureMode_Single_YogaMeasureMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x00021E28 File Offset: 0x00020028
		// Note: this type is marked as 'beforefieldinit'.
		static VisualElement()
		{
			Il2CppClassPointerStore<VisualElement>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "VisualElement");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualElement>.NativeClassPtr);
			VisualElement.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "<UnityEngine.UIElements.IStylePropertyAnimations.runningAnimationCount>k__BackingField");
			VisualElement.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "<UnityEngine.UIElements.IStylePropertyAnimations.completedAnimationCount>k__BackingField");
			VisualElement.NativeFieldInfoPtr_s_NextId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "s_NextId");
			VisualElement.NativeFieldInfoPtr_s_EmptyClassList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "s_EmptyClassList");
			VisualElement.NativeFieldInfoPtr_userDataPropertyKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "userDataPropertyKey");
			VisualElement.NativeFieldInfoPtr_disabledUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "disabledUssClassName");
			VisualElement.NativeFieldInfoPtr_m_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "m_Name");
			VisualElement.NativeFieldInfoPtr_m_ClassList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "m_ClassList");
			VisualElement.NativeFieldInfoPtr_m_PropertyBag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "m_PropertyBag");
			VisualElement.NativeFieldInfoPtr_m_Flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "m_Flags");
			VisualElement.NativeFieldInfoPtr_m_ViewDataKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "m_ViewDataKey");
			VisualElement.NativeFieldInfoPtr_m_RenderHints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "m_RenderHints");
			VisualElement.NativeFieldInfoPtr_lastLayout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "lastLayout");
			VisualElement.NativeFieldInfoPtr_lastPseudoPadding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "lastPseudoPadding");
			VisualElement.NativeFieldInfoPtr_renderChainData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "renderChainData");
			VisualElement.NativeFieldInfoPtr_m_Layout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "m_Layout");
			VisualElement.NativeFieldInfoPtr_m_BoundingBox = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "m_BoundingBox");
			VisualElement.NativeFieldInfoPtr_m_WorldBoundingBox = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "m_WorldBoundingBox");
			VisualElement.NativeFieldInfoPtr_m_WorldTransformCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "m_WorldTransformCache");
			VisualElement.NativeFieldInfoPtr_m_WorldTransformInverseCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "m_WorldTransformInverseCache");
			VisualElement.NativeFieldInfoPtr_m_WorldClip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "m_WorldClip");
			VisualElement.NativeFieldInfoPtr_m_WorldClipMinusGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "m_WorldClipMinusGroup");
			VisualElement.NativeFieldInfoPtr_m_WorldClipIsInfinite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "m_WorldClipIsInfinite");
			VisualElement.NativeFieldInfoPtr_s_InfiniteRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "s_InfiniteRect");
			VisualElement.NativeFieldInfoPtr_triggerPseudoMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "triggerPseudoMask");
			VisualElement.NativeFieldInfoPtr_dependencyPseudoMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "dependencyPseudoMask");
			VisualElement.NativeFieldInfoPtr_m_PseudoStates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "m_PseudoStates");
			VisualElement.NativeFieldInfoPtr_field_Private_Int32_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "<containedPointerIds>k__BackingField");
			VisualElement.NativeFieldInfoPtr_field_Private_PickingMode_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "<pickingMode>k__BackingField");
			VisualElement.NativeFieldInfoPtr_field_Private_YogaNode_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "<yogaNode>k__BackingField");
			VisualElement.NativeFieldInfoPtr_m_Style = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "m_Style");
			VisualElement.NativeFieldInfoPtr_variableContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "variableContext");
			VisualElement.NativeFieldInfoPtr_inheritedStylesHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "inheritedStylesHash");
			VisualElement.NativeFieldInfoPtr_controlid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "controlid");
			VisualElement.NativeFieldInfoPtr_imguiContainerDescendantCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "imguiContainerDescendantCount");
			VisualElement.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "<enabledSelf>k__BackingField");
			VisualElement.NativeFieldInfoPtr_field_Private_Action_1_MeshGenerationContext_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "<generateVisualContent>k__BackingField");
			VisualElement.NativeFieldInfoPtr_k_GenerateVisualContentMarker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "k_GenerateVisualContentMarker");
			VisualElement.NativeFieldInfoPtr_m_SubRenderTargetMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "m_SubRenderTargetMode");
			VisualElement.NativeFieldInfoPtr_s_runtimeMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "s_runtimeMaterial");
			VisualElement.NativeFieldInfoPtr_m_defaultMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "m_defaultMaterial");
			VisualElement.NativeFieldInfoPtr_m_RunningAnimations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "m_RunningAnimations");
			VisualElement.NativeFieldInfoPtr_k_RootVisualContainerName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "k_RootVisualContainerName");
			VisualElement.NativeFieldInfoPtr_field_Private_Hierarchy_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "<hierarchy>k__BackingField");
			VisualElement.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "<isRootVisualContainer>k__BackingField");
			VisualElement.NativeFieldInfoPtr_field_Private_Boolean_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "<cacheAsBitmap>k__BackingField");
			VisualElement.NativeFieldInfoPtr_m_PhysicalParent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "m_PhysicalParent");
			VisualElement.NativeFieldInfoPtr_m_LogicalParent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "m_LogicalParent");
			VisualElement.NativeFieldInfoPtr_s_EmptyList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "s_EmptyList");
			VisualElement.NativeFieldInfoPtr_m_Children = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "m_Children");
			VisualElement.NativeFieldInfoPtr_field_Private_BaseVisualElementPanel_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "<elementPanel>k__BackingField");
			VisualElement.NativeFieldInfoPtr_m_VisualTreeAssetSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "m_VisualTreeAssetSource");
			VisualElement.NativeFieldInfoPtr_s_CustomStyleAccess = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "s_CustomStyleAccess");
			VisualElement.NativeFieldInfoPtr_inlineStyleAccess = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "inlineStyleAccess");
			VisualElement.NativeFieldInfoPtr_styleSheetList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "styleSheetList");
			VisualElement.NativeFieldInfoPtr_s_InternalStyleSheetPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "s_InternalStyleSheetPath");
			VisualElement.NativeFieldInfoPtr_tooltipPropertyKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "tooltipPropertyKey");
			VisualElement.NativeFieldInfoPtr_s_TypeData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "s_TypeData");
			VisualElement.NativeFieldInfoPtr_m_TypeData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "m_TypeData");
			VisualElement.NativeMethodInfoPtr_get_hasRunningAnimations_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663922);
			VisualElement.NativeMethodInfoPtr_get_hasCompletedAnimations_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663923);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_get_runningAnimationCount_Private_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663924);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_set_runningAnimationCount_Private_Virtual_Final_New_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663925);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_get_completedAnimationCount_Private_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663926);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_set_completedAnimationCount_Private_Virtual_Final_New_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663927);
			VisualElement.NativeMethodInfoPtr_GetStylePropertyAnimationSystem_Private_IStylePropertyAnimationSystem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663928);
			VisualElement.NativeMethodInfoPtr_get_styleAnimation_Internal_get_IStylePropertyAnimations_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663929);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_Start_Private_Virtual_Final_New_Boolean_StylePropertyId_Single_Single_Int32_Int32_Func_2_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663930);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_Start_Private_Virtual_Final_New_Boolean_StylePropertyId_Int32_Int32_Int32_Int32_Func_2_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663931);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_Start_Private_Virtual_Final_New_Boolean_StylePropertyId_Length_Length_Int32_Int32_Func_2_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663932);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_Start_Private_Virtual_Final_New_Boolean_StylePropertyId_Color_Color_Int32_Int32_Func_2_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663933);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_StartEnum_Private_Virtual_Final_New_Boolean_StylePropertyId_Int32_Int32_Int32_Int32_Func_2_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663934);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_Start_Private_Virtual_Final_New_Boolean_StylePropertyId_Background_Background_Int32_Int32_Func_2_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663935);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_Start_Private_Virtual_Final_New_Boolean_StylePropertyId_FontDefinition_FontDefinition_Int32_Int32_Func_2_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663936);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_Start_Private_Virtual_Final_New_Boolean_StylePropertyId_Font_Font_Int32_Int32_Func_2_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663937);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_Start_Private_Virtual_Final_New_Boolean_StylePropertyId_TextShadow_TextShadow_Int32_Int32_Func_2_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663938);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_Start_Private_Virtual_Final_New_Boolean_StylePropertyId_Scale_Scale_Int32_Int32_Func_2_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663939);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_Start_Private_Virtual_Final_New_Boolean_StylePropertyId_Translate_Translate_Int32_Int32_Func_2_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663940);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_Start_Private_Virtual_Final_New_Boolean_StylePropertyId_Rotate_Rotate_Int32_Int32_Func_2_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663941);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_Start_Private_Virtual_Final_New_Boolean_StylePropertyId_TransformOrigin_TransformOrigin_Int32_Int32_Func_2_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663942);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_CancelAnimation_Private_Virtual_Final_New_Void_StylePropertyId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663943);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_CancelAllAnimations_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663944);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_UpdateAnimation_Private_Virtual_Final_New_Void_StylePropertyId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663945);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_GetAllAnimations_Private_Virtual_Final_New_Void_List_1_StylePropertyId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663946);
			VisualElement.NativeMethodInfoPtr_TryConvertLengthUnits_Internal_Boolean_StylePropertyId_byref_Length_byref_Length_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663947);
			VisualElement.NativeMethodInfoPtr_TryConvertTransformOriginUnits_Internal_Boolean_byref_TransformOrigin_byref_TransformOrigin_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663948);
			VisualElement.NativeMethodInfoPtr_TryConvertTranslateUnits_Internal_Boolean_byref_Translate_byref_Translate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663949);
			VisualElement.NativeMethodInfoPtr_GetParentSizeForLengthConversion_Private_Nullable_1_Single_StylePropertyId_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663950);
			VisualElement.NativeMethodInfoPtr_get_isCompositeRoot_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663951);
			VisualElement.NativeMethodInfoPtr_set_isCompositeRoot_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663952);
			VisualElement.NativeMethodInfoPtr_get_isHierarchyDisplayed_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663953);
			VisualElement.NativeMethodInfoPtr_set_isHierarchyDisplayed_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663954);
			VisualElement.NativeMethodInfoPtr_get_viewDataKey_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663955);
			VisualElement.NativeMethodInfoPtr_set_viewDataKey_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663956);
			VisualElement.NativeMethodInfoPtr_get_enableViewDataPersistence_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663957);
			VisualElement.NativeMethodInfoPtr_set_enableViewDataPersistence_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663958);
			VisualElement.NativeMethodInfoPtr_get_userData_Public_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663959);
			VisualElement.NativeMethodInfoPtr_set_userData_Public_set_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663960);
			VisualElement.NativeMethodInfoPtr_get_canGrabFocus_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663961);
			VisualElement.NativeMethodInfoPtr_get_focusController_Public_Virtual_get_FocusController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663962);
			VisualElement.NativeMethodInfoPtr_get_usageHints_Public_get_UsageHints_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663963);
			VisualElement.NativeMethodInfoPtr_set_usageHints_Public_set_Void_UsageHints_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663964);
			VisualElement.NativeMethodInfoPtr_get_renderHints_Internal_get_RenderHints_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663965);
			VisualElement.NativeMethodInfoPtr_set_renderHints_Internal_set_Void_RenderHints_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663966);
			VisualElement.NativeMethodInfoPtr_MarkRenderHintsClean_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663967);
			VisualElement.NativeMethodInfoPtr_get_transform_Public_get_ITransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663968);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_ITransform_get_position_Private_Virtual_Final_New_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663969);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_ITransform_set_position_Private_Virtual_Final_New_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663970);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_ITransform_get_scale_Private_Virtual_Final_New_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663971);
			VisualElement.NativeMethodInfoPtr_get_isLayoutManual_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663972);
			VisualElement.NativeMethodInfoPtr_set_isLayoutManual_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663973);
			VisualElement.NativeMethodInfoPtr_get_scaledPixelsPerPoint_Internal_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663974);
			VisualElement.NativeMethodInfoPtr_get_layout_Public_get_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663975);
			VisualElement.NativeMethodInfoPtr_set_layout_Internal_set_Void_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663976);
			VisualElement.NativeMethodInfoPtr_ClearManualLayout_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663977);
			VisualElement.NativeMethodInfoPtr_get_contentRect_Public_get_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663978);
			VisualElement.NativeMethodInfoPtr_get_paddingRect_Protected_get_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663979);
			VisualElement.NativeMethodInfoPtr_get_isBoundingBoxDirty_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663980);
			VisualElement.NativeMethodInfoPtr_set_isBoundingBoxDirty_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663981);
			VisualElement.NativeMethodInfoPtr_get_isWorldBoundingBoxDirty_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663982);
			VisualElement.NativeMethodInfoPtr_set_isWorldBoundingBoxDirty_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663983);
			VisualElement.NativeMethodInfoPtr_get_boundingBox_Internal_get_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663984);
			VisualElement.NativeMethodInfoPtr_get_worldBoundingBox_Internal_get_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663985);
			VisualElement.NativeMethodInfoPtr_get_boundingBoxInParentSpace_Private_get_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663986);
			VisualElement.NativeMethodInfoPtr_UpdateBoundingBox_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663987);
			VisualElement.NativeMethodInfoPtr_UpdateWorldBoundingBox_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663988);
			VisualElement.NativeMethodInfoPtr_get_worldBound_Public_get_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663989);
			VisualElement.NativeMethodInfoPtr_get_localBound_Public_get_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663990);
			VisualElement.NativeMethodInfoPtr_get_rect_Internal_get_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663991);
			VisualElement.NativeMethodInfoPtr_get_isWorldTransformDirty_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663992);
			VisualElement.NativeMethodInfoPtr_set_isWorldTransformDirty_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663993);
			VisualElement.NativeMethodInfoPtr_get_isWorldTransformInverseDirty_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663994);
			VisualElement.NativeMethodInfoPtr_set_isWorldTransformInverseDirty_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663995);
			VisualElement.NativeMethodInfoPtr_get_worldTransform_Public_get_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663996);
			VisualElement.NativeMethodInfoPtr_get_worldTransformRef_Internal_get_byref_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663997);
			VisualElement.NativeMethodInfoPtr_get_worldTransformInverse_Internal_get_byref_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663998);
			VisualElement.NativeMethodInfoPtr_UpdateWorldTransform_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100663999);
			VisualElement.NativeMethodInfoPtr_UpdateWorldTransformInverse_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664000);
			VisualElement.NativeMethodInfoPtr_get_isWorldClipDirty_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664001);
			VisualElement.NativeMethodInfoPtr_set_isWorldClipDirty_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664002);
			VisualElement.NativeMethodInfoPtr_get_worldClip_Internal_get_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664003);
			VisualElement.NativeMethodInfoPtr_get_worldClipMinusGroup_Internal_get_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664004);
			VisualElement.NativeMethodInfoPtr_get_worldClipIsInfinite_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664005);
			VisualElement.NativeMethodInfoPtr_EnsureWorldTransformAndClipUpToDate_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664006);
			VisualElement.NativeMethodInfoPtr_UpdateWorldClip_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664007);
			VisualElement.NativeMethodInfoPtr_CombineClipRects_Private_Rect_Rect_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664008);
			VisualElement.NativeMethodInfoPtr_SubstractBorderPadding_Private_Rect_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664009);
			VisualElement.NativeMethodInfoPtr_ComputeAAAlignedBound_Internal_Static_Rect_Rect_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664010);
			VisualElement.NativeMethodInfoPtr_get_pseudoStates_Internal_get_PseudoStates_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664011);
			VisualElement.NativeMethodInfoPtr_set_pseudoStates_Internal_set_Void_PseudoStates_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664012);
			VisualElement.NativeMethodInfoPtr_get_containedPointerIds_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664013);
			VisualElement.NativeMethodInfoPtr_set_containedPointerIds_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664014);
			VisualElement.NativeMethodInfoPtr_UpdateHoverPseudoState_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664015);
			VisualElement.NativeMethodInfoPtr_get_pickingMode_Public_get_PickingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664016);
			VisualElement.NativeMethodInfoPtr_set_pickingMode_Public_set_Void_PickingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664017);
			VisualElement.NativeMethodInfoPtr_get_name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664018);
			VisualElement.NativeMethodInfoPtr_set_name_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664019);
			VisualElement.NativeMethodInfoPtr_get_classList_Internal_get_List_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664020);
			VisualElement.NativeMethodInfoPtr_get_fullTypeName_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664021);
			VisualElement.NativeMethodInfoPtr_get_typeName_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664022);
			VisualElement.NativeMethodInfoPtr_get_yogaNode_Internal_get_YogaNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664023);
			VisualElement.NativeMethodInfoPtr_set_yogaNode_Private_set_Void_YogaNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664024);
			VisualElement.NativeMethodInfoPtr_get_computedStyle_Internal_get_byref_ComputedStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664025);
			VisualElement.NativeMethodInfoPtr_get_hasInlineStyle_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664026);
			VisualElement.NativeMethodInfoPtr_get_styleInitialized_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664027);
			VisualElement.NativeMethodInfoPtr_set_styleInitialized_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664028);
			VisualElement.NativeMethodInfoPtr_ChangeIMGUIContainerCount_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664029);
			VisualElement.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664030);
			VisualElement.NativeMethodInfoPtr_ExecuteDefaultAction_Protected_Virtual_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664031);
			VisualElement.NativeMethodInfoPtr_GetTooltipRect_Internal_Virtual_New_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664032);
			VisualElement.NativeMethodInfoPtr_SetTooltip_Private_Void_TooltipEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664033);
			VisualElement.NativeMethodInfoPtr_Focus_Public_Virtual_Final_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664034);
			VisualElement.NativeMethodInfoPtr_SetPanel_Internal_Void_BaseVisualElementPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664035);
			VisualElement.NativeMethodInfoPtr_WillChangePanel_Private_Void_BaseVisualElementPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664036);
			VisualElement.NativeMethodInfoPtr_HasChangedPanel_Private_Void_BaseVisualElementPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664037);
			VisualElement.NativeMethodInfoPtr_SendEvent_Public_Virtual_Final_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664038);
			VisualElement.NativeMethodInfoPtr_SendEvent_Internal_Virtual_Final_Void_EventBase_DispatchMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664039);
			VisualElement.NativeMethodInfoPtr_IncrementVersion_Internal_Void_VersionChangeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664040);
			VisualElement.NativeMethodInfoPtr_InvokeHierarchyChanged_Internal_Void_HierarchyChangeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664041);
			VisualElement.NativeMethodInfoPtr_SetEnabledFromHierarchyPrivate_Private_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664042);
			VisualElement.NativeMethodInfoPtr_get_isParentEnabledInHierarchy_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664043);
			VisualElement.NativeMethodInfoPtr_get_enabledInHierarchy_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664044);
			VisualElement.NativeMethodInfoPtr_get_enabledSelf_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664045);
			VisualElement.NativeMethodInfoPtr_set_enabledSelf_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664046);
			VisualElement.NativeMethodInfoPtr_SetEnabled_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664047);
			VisualElement.NativeMethodInfoPtr_PropagateEnabledToChildren_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664048);
			VisualElement.NativeMethodInfoPtr_get_visible_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664049);
			VisualElement.NativeMethodInfoPtr_set_visible_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664050);
			VisualElement.NativeMethodInfoPtr_MarkDirtyRepaint_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664051);
			VisualElement.NativeMethodInfoPtr_get_generateVisualContent_Public_get_Action_1_MeshGenerationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664052);
			VisualElement.NativeMethodInfoPtr_set_generateVisualContent_Public_set_Void_Action_1_MeshGenerationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664053);
			VisualElement.NativeMethodInfoPtr_InvokeGenerateVisualContent_Internal_Void_MeshGenerationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664054);
			VisualElement.NativeMethodInfoPtr_GetFullHierarchicalViewDataKey_Internal_Void_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664055);
			VisualElement.NativeMethodInfoPtr_GetFullHierarchicalViewDataKey_Internal_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664056);
			VisualElement.NativeMethodInfoPtr_OverwriteFromViewData_Internal_Void_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664057);
			VisualElement.NativeMethodInfoPtr_SaveViewData_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664058);
			VisualElement.NativeMethodInfoPtr_IsViewDataPersitenceSupportedOnChildren_Internal_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664059);
			VisualElement.NativeMethodInfoPtr_OnViewDataReady_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664060);
			VisualElement.NativeMethodInfoPtr_OnViewDataReady_Internal_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664061);
			VisualElement.NativeMethodInfoPtr_ContainsPoint_Public_Virtual_New_Boolean_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664062);
			VisualElement.NativeMethodInfoPtr_get_requireMeasureFunction_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664063);
			VisualElement.NativeMethodInfoPtr_set_requireMeasureFunction_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664064);
			VisualElement.NativeMethodInfoPtr_AssignMeasureFunction_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664065);
			VisualElement.NativeMethodInfoPtr_RemoveMeasureFunction_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664066);
			VisualElement.NativeMethodInfoPtr_DoMeasure_FamOrAssem_Virtual_New_Vector2_Single_MeasureMode_Single_MeasureMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664067);
			VisualElement.NativeMethodInfoPtr_Measure_Internal_YogaSize_YogaNode_Single_YogaMeasureMode_Single_YogaMeasureMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664068);
			VisualElement.NativeMethodInfoPtr_FinalizeLayout_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664069);
			VisualElement.NativeMethodInfoPtr_SetInlineRule_Internal_Void_StyleSheet_StyleRule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664070);
			VisualElement.NativeMethodInfoPtr_SetComputedStyle_Internal_Void_byref_ComputedStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664071);
			VisualElement.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664072);
			VisualElement.NativeMethodInfoPtr_GetClassesForIteration_Internal_List_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664073);
			VisualElement.NativeMethodInfoPtr_AddToClassList_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664074);
			VisualElement.NativeMethodInfoPtr_RemoveFromClassList_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664075);
			VisualElement.NativeMethodInfoPtr_EnableInClassList_Public_Void_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664076);
			VisualElement.NativeMethodInfoPtr_ClassListContains_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664077);
			VisualElement.NativeMethodInfoPtr_GetProperty_Internal_Object_PropertyName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664078);
			VisualElement.NativeMethodInfoPtr_SetProperty_Internal_Void_PropertyName_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664079);
			VisualElement.NativeMethodInfoPtr_HasProperty_Internal_Boolean_PropertyName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664080);
			VisualElement.NativeMethodInfoPtr_TryGetPropertyInternal_Private_Boolean_PropertyName_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664081);
			VisualElement.NativeMethodInfoPtr_CheckUserKeyArgument_Private_Static_Void_PropertyName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664082);
			VisualElement.NativeMethodInfoPtr_SetPropertyInternal_Private_Void_PropertyName_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664083);
			VisualElement.NativeMethodInfoPtr_UpdateCursorStyle_Private_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664084);
			VisualElement.NativeMethodInfoPtr_get_subRenderTargetMode_Internal_get_RenderTargetMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664085);
			VisualElement.NativeMethodInfoPtr_get_defaultMaterial_Internal_get_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664086);
			VisualElement.NativeMethodInfoPtr_GetAnimationSystem_Private_VisualElementAnimationSystem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664087);
			VisualElement.NativeMethodInfoPtr_RegisterAnimation_Internal_Void_IValueAnimationUpdate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664088);
			VisualElement.NativeMethodInfoPtr_UnregisterAnimation_Internal_Void_IValueAnimationUpdate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664089);
			VisualElement.NativeMethodInfoPtr_UnregisterRunningAnimations_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664090);
			VisualElement.NativeMethodInfoPtr_RegisterRunningAnimations_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664091);
			VisualElement.NativeMethodInfoPtr_StartAnimation_Private_Static_ValueAnimation_1_T_ValueAnimation_1_T_Func_2_VisualElement_T_T_Int32_Action_2_VisualElement_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664092);
			VisualElement.NativeMethodInfoPtr_AssignStyleValues_Private_Static_Void_VisualElement_StyleValues_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664093);
			VisualElement.NativeMethodInfoPtr_ReadCurrentValues_Private_StyleValues_VisualElement_StyleValues_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664094);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_Experimental_ITransitionAnimations_Start_Private_Virtual_Final_New_ValueAnimation_1_StyleValues_StyleValues_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664095);
			VisualElement.NativeMethodInfoPtr_Start_Private_ValueAnimation_1_StyleValues_Func_2_VisualElement_StyleValues_StyleValues_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664096);
			VisualElement.NativeMethodInfoPtr_get_experimental_Public_get_IExperimentalFeatures_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664097);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IExperimentalFeatures_get_animation_Private_Virtual_Final_New_get_ITransitionAnimations_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664098);
			VisualElement.NativeMethodInfoPtr_get_hierarchy_Public_get_Hierarchy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664099);
			VisualElement.NativeMethodInfoPtr_set_hierarchy_Private_set_Void_Hierarchy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664100);
			VisualElement.NativeMethodInfoPtr_get_isRootVisualContainer_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664101);
			VisualElement.NativeMethodInfoPtr_set_isRootVisualContainer_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664102);
			VisualElement.NativeMethodInfoPtr_get_disableClipping_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664103);
			VisualElement.NativeMethodInfoPtr_set_disableClipping_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664104);
			VisualElement.NativeMethodInfoPtr_ShouldClip_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664105);
			VisualElement.NativeMethodInfoPtr_get_parent_Public_get_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664106);
			VisualElement.NativeMethodInfoPtr_get_elementPanel_Internal_get_BaseVisualElementPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664107);
			VisualElement.NativeMethodInfoPtr_set_elementPanel_Private_set_Void_BaseVisualElementPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664108);
			VisualElement.NativeMethodInfoPtr_get_panel_Public_get_IPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664109);
			VisualElement.NativeMethodInfoPtr_get_contentContainer_Public_Virtual_New_get_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664110);
			VisualElement.NativeMethodInfoPtr_set_visualTreeAssetSource_Internal_set_Void_VisualTreeAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664111);
			VisualElement.NativeMethodInfoPtr_Add_Public_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664112);
			VisualElement.NativeMethodInfoPtr_Insert_Public_Void_Int32_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664113);
			VisualElement.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664114);
			VisualElement.NativeMethodInfoPtr_ElementAt_Public_VisualElement_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664115);
			VisualElement.NativeMethodInfoPtr_get_Item_Public_get_VisualElement_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664116);
			VisualElement.NativeMethodInfoPtr_get_childCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664117);
			VisualElement.NativeMethodInfoPtr_IndexOf_Public_Int32_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664118);
			VisualElement.NativeMethodInfoPtr_ElementAtTreePath_Internal_VisualElement_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664119);
			VisualElement.NativeMethodInfoPtr_FindElementInTree_Internal_Boolean_VisualElement_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664120);
			VisualElement.NativeMethodInfoPtr_BringToFront_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664121);
			VisualElement.NativeMethodInfoPtr_SendToBack_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664122);
			VisualElement.NativeMethodInfoPtr_PlaceBehind_Public_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664123);
			VisualElement.NativeMethodInfoPtr_RemoveFromHierarchy_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664124);
			VisualElement.NativeMethodInfoPtr_GetFirstOfType_Public_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664125);
			VisualElement.NativeMethodInfoPtr_GetFirstAncestorOfType_Public_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664126);
			VisualElement.NativeMethodInfoPtr_Contains_Public_Boolean_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664127);
			VisualElement.NativeMethodInfoPtr_GatherAllChildren_Private_Void_List_1_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664128);
			VisualElement.NativeMethodInfoPtr_FindCommonAncestor_Public_VisualElement_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664129);
			VisualElement.NativeMethodInfoPtr_GetRoot_Internal_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664130);
			VisualElement.NativeMethodInfoPtr_GetRootVisualContainer_Internal_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664131);
			VisualElement.NativeMethodInfoPtr_GetNextElementDepthFirst_Internal_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664132);
			VisualElement.NativeMethodInfoPtr_GetPreviousElementDepthFirst_Internal_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664133);
			VisualElement.NativeMethodInfoPtr_RetargetElement_Internal_VisualElement_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664134);
			VisualElement.NativeMethodInfoPtr_get_positionWithLayout_Private_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664135);
			VisualElement.NativeMethodInfoPtr_GetPivotedMatrixWithLayout_Internal_Void_byref_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664136);
			VisualElement.NativeMethodInfoPtr_get_hasDefaultRotationAndScale_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664137);
			VisualElement.NativeMethodInfoPtr_Min_Internal_Static_Single_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664138);
			VisualElement.NativeMethodInfoPtr_Max_Internal_Static_Single_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664139);
			VisualElement.NativeMethodInfoPtr_TransformAlignedRectToParentSpace_Private_Void_byref_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664140);
			VisualElement.NativeMethodInfoPtr_CalculateConservativeRect_Internal_Static_Rect_byref_Matrix4x4_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664141);
			VisualElement.NativeMethodInfoPtr_TransformAlignedRect_Internal_Static_Void_byref_Matrix4x4_byref_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664142);
			VisualElement.NativeMethodInfoPtr_OrderMinMaxRect_Internal_Static_Void_byref_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664143);
			VisualElement.NativeMethodInfoPtr_MultiplyMatrix44Point2_Internal_Static_Vector2_byref_Matrix4x4_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664144);
			VisualElement.NativeMethodInfoPtr_MultiplyVector2_Internal_Static_Vector2_byref_Matrix4x4_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664145);
			VisualElement.NativeMethodInfoPtr_MultiplyMatrix34_Internal_Static_Void_byref_Matrix4x4_byref_Matrix4x4_byref_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664146);
			VisualElement.NativeMethodInfoPtr_TranslateMatrix34_Private_Static_Void_byref_Matrix4x4_Vector3_byref_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664147);
			VisualElement.NativeMethodInfoPtr_TranslateMatrix34InPlace_Private_Static_Void_byref_Matrix4x4_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664148);
			VisualElement.NativeMethodInfoPtr_get_schedule_Public_get_IVisualElementScheduler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664149);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IVisualElementScheduler_Execute_Private_Virtual_Final_New_IVisualElementScheduledItem_Action_1_TimerState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664150);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IVisualElementScheduler_Execute_Private_Virtual_Final_New_IVisualElementScheduledItem_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664151);
			VisualElement.NativeMethodInfoPtr_get_style_Public_get_IStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664152);
			VisualElement.NativeMethodInfoPtr_get_customStyle_Public_get_ICustomStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664153);
			VisualElement.NativeMethodInfoPtr_get_styleSheets_Public_get_VisualElementStyleSheetSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664154);
			VisualElement.NativeMethodInfoPtr_AddStyleSheetPath_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664155);
			VisualElement.NativeMethodInfoPtr_ResolveLengthValue_Private_StyleFloat_Length_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664156);
			VisualElement.NativeMethodInfoPtr_ResolveTranslate_Private_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664157);
			VisualElement.NativeMethodInfoPtr_ResolveTransformOrigin_Private_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664158);
			VisualElement.NativeMethodInfoPtr_ResolveRotation_Private_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664159);
			VisualElement.NativeMethodInfoPtr_ResolveScale_Private_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664160);
			VisualElement.NativeMethodInfoPtr_get_tooltip_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664161);
			VisualElement.NativeMethodInfoPtr_set_tooltip_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664162);
			VisualElement.NativeMethodInfoPtr_get_typeData_Private_get_TypeData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664163);
			VisualElement.NativeMethodInfoPtr_get_resolvedStyle_Public_get_IResolvedStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664164);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_backgroundColor_Private_Virtual_Final_New_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664165);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_borderBottomColor_Private_Virtual_Final_New_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664166);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_borderBottomLeftRadius_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664167);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_borderBottomRightRadius_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664168);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_borderBottomWidth_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664169);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_borderLeftColor_Private_Virtual_Final_New_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664170);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_borderLeftWidth_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664171);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_borderRightColor_Private_Virtual_Final_New_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664172);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_borderRightWidth_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664173);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_borderTopColor_Private_Virtual_Final_New_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664174);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_borderTopLeftRadius_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664175);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_borderTopRightRadius_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664176);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_borderTopWidth_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664177);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_bottom_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664178);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_color_Private_Virtual_Final_New_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664179);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_display_Private_Virtual_Final_New_get_DisplayStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664180);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_flexDirection_Private_Virtual_Final_New_get_FlexDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664181);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_flexGrow_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664182);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_flexShrink_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664183);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_height_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664184);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_left_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664185);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_marginBottom_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664186);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_marginLeft_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664187);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_marginRight_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664188);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_marginTop_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664189);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_minHeight_Private_Virtual_Final_New_get_StyleFloat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664190);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_minWidth_Private_Virtual_Final_New_get_StyleFloat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664191);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_opacity_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664192);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_paddingBottom_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664193);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_paddingLeft_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664194);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_paddingRight_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664195);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_paddingTop_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664196);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_right_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664197);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_scale_Private_Virtual_Final_New_get_Scale_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664198);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_top_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664199);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_transformOrigin_Private_Virtual_Final_New_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664200);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_translate_Private_Virtual_Final_New_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664201);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_unityBackgroundImageTintColor_Private_Virtual_Final_New_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664202);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_unitySliceLeft_Private_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664203);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_unitySliceRight_Private_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664204);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_unityTextOutlineColor_Private_Virtual_Final_New_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664205);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_unityTextOutlineWidth_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664206);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_visibility_Private_Virtual_Final_New_get_Visibility_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664207);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_whiteSpace_Private_Virtual_Final_New_get_WhiteSpace_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664208);
			VisualElement.NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_width_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664209);
			VisualElement.NativeMethodInfoPtr__AssignMeasureFunction_b__254_0_Private_YogaSize_YogaNode_Single_YogaMeasureMode_Single_YogaMeasureMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, 100664211);
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x00023988 File Offset: 0x00021B88
		public VisualElement(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000690 RID: 1680 RVA: 0x00023994 File Offset: 0x00021B94
		// (set) Token: 0x06000691 RID: 1681 RVA: 0x000239BC File Offset: 0x00021BBC
		public new unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000692 RID: 1682 RVA: 0x000239E0 File Offset: 0x00021BE0
		// (set) Token: 0x06000693 RID: 1683 RVA: 0x00023A08 File Offset: 0x00021C08
		public unsafe int field_Private_Int32_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_field_Private_Int32_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000694 RID: 1684 RVA: 0x00023A2C File Offset: 0x00021C2C
		// (set) Token: 0x06000695 RID: 1685 RVA: 0x00023A4A File Offset: 0x00021C4A
		public unsafe static uint s_NextId
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(VisualElement.NativeFieldInfoPtr_s_NextId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualElement.NativeFieldInfoPtr_s_NextId, (void*)(&value));
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000696 RID: 1686 RVA: 0x00023A5C File Offset: 0x00021C5C
		// (set) Token: 0x06000697 RID: 1687 RVA: 0x00023A87 File Offset: 0x00021C87
		public unsafe static List<string> s_EmptyClassList
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VisualElement.NativeFieldInfoPtr_s_EmptyClassList, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualElement.NativeFieldInfoPtr_s_EmptyClassList, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000698 RID: 1688 RVA: 0x00023A9C File Offset: 0x00021C9C
		// (set) Token: 0x06000699 RID: 1689 RVA: 0x00023ABA File Offset: 0x00021CBA
		public unsafe static PropertyName userDataPropertyKey
		{
			get
			{
				PropertyName propertyName;
				IL2CPP.il2cpp_field_static_get_value(VisualElement.NativeFieldInfoPtr_userDataPropertyKey, (void*)(&propertyName));
				return propertyName;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualElement.NativeFieldInfoPtr_userDataPropertyKey, (void*)(&value));
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x0600069A RID: 1690 RVA: 0x00023ACC File Offset: 0x00021CCC
		// (set) Token: 0x0600069B RID: 1691 RVA: 0x00023AEC File Offset: 0x00021CEC
		public unsafe static string disabledUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VisualElement.NativeFieldInfoPtr_disabledUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualElement.NativeFieldInfoPtr_disabledUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x0600069C RID: 1692 RVA: 0x00023B04 File Offset: 0x00021D04
		// (set) Token: 0x0600069D RID: 1693 RVA: 0x00023B2D File Offset: 0x00021D2D
		public unsafe string m_Name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_Name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_Name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x0600069E RID: 1694 RVA: 0x00023B54 File Offset: 0x00021D54
		// (set) Token: 0x0600069F RID: 1695 RVA: 0x00023B88 File Offset: 0x00021D88
		public unsafe List<string> m_ClassList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_ClassList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_ClassList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060006A0 RID: 1696 RVA: 0x00023BB0 File Offset: 0x00021DB0
		// (set) Token: 0x060006A1 RID: 1697 RVA: 0x00023BE4 File Offset: 0x00021DE4
		public unsafe List<KeyValuePair<PropertyName, Object>> m_PropertyBag
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_PropertyBag);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<KeyValuePair<PropertyName, Object>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_PropertyBag), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x060006A2 RID: 1698 RVA: 0x00023C0C File Offset: 0x00021E0C
		// (set) Token: 0x060006A3 RID: 1699 RVA: 0x00023C34 File Offset: 0x00021E34
		public unsafe VisualElementFlags m_Flags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_Flags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_Flags)) = value;
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x060006A4 RID: 1700 RVA: 0x00023C58 File Offset: 0x00021E58
		// (set) Token: 0x060006A5 RID: 1701 RVA: 0x00023C81 File Offset: 0x00021E81
		public unsafe string m_ViewDataKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_ViewDataKey);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_ViewDataKey), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060006A6 RID: 1702 RVA: 0x00023CA8 File Offset: 0x00021EA8
		// (set) Token: 0x060006A7 RID: 1703 RVA: 0x00023CD0 File Offset: 0x00021ED0
		public unsafe RenderHints m_RenderHints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_RenderHints);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_RenderHints)) = value;
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060006A8 RID: 1704 RVA: 0x00023CF4 File Offset: 0x00021EF4
		// (set) Token: 0x060006A9 RID: 1705 RVA: 0x00023D1C File Offset: 0x00021F1C
		public unsafe Rect lastLayout
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_lastLayout);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_lastLayout)) = value;
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060006AA RID: 1706 RVA: 0x00023D40 File Offset: 0x00021F40
		// (set) Token: 0x060006AB RID: 1707 RVA: 0x00023D68 File Offset: 0x00021F68
		public unsafe Rect lastPseudoPadding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_lastPseudoPadding);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_lastPseudoPadding)) = value;
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060006AC RID: 1708 RVA: 0x00023D8C File Offset: 0x00021F8C
		// (set) Token: 0x060006AD RID: 1709 RVA: 0x00023DBE File Offset: 0x00021FBE
		public UnityEngine.UIElements.UIR.RenderChainVEData renderChainData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_renderChainData);
				return new UnityEngine.UIElements.UIR.RenderChainVEData(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UnityEngine.UIElements.UIR.RenderChainVEData>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_renderChainData), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<UnityEngine.UIElements.UIR.RenderChainVEData>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060006AE RID: 1710 RVA: 0x00023DF4 File Offset: 0x00021FF4
		// (set) Token: 0x060006AF RID: 1711 RVA: 0x00023E1C File Offset: 0x0002201C
		public unsafe Rect m_Layout
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_Layout);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_Layout)) = value;
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060006B0 RID: 1712 RVA: 0x00023E40 File Offset: 0x00022040
		// (set) Token: 0x060006B1 RID: 1713 RVA: 0x00023E68 File Offset: 0x00022068
		public unsafe Rect m_BoundingBox
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_BoundingBox);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_BoundingBox)) = value;
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060006B2 RID: 1714 RVA: 0x00023E8C File Offset: 0x0002208C
		// (set) Token: 0x060006B3 RID: 1715 RVA: 0x00023EB4 File Offset: 0x000220B4
		public unsafe Rect m_WorldBoundingBox
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_WorldBoundingBox);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_WorldBoundingBox)) = value;
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060006B4 RID: 1716 RVA: 0x00023ED8 File Offset: 0x000220D8
		// (set) Token: 0x060006B5 RID: 1717 RVA: 0x00023F00 File Offset: 0x00022100
		public unsafe Matrix4x4 m_WorldTransformCache
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_WorldTransformCache);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_WorldTransformCache)) = value;
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x060006B6 RID: 1718 RVA: 0x00023F24 File Offset: 0x00022124
		// (set) Token: 0x060006B7 RID: 1719 RVA: 0x00023F4C File Offset: 0x0002214C
		public unsafe Matrix4x4 m_WorldTransformInverseCache
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_WorldTransformInverseCache);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_WorldTransformInverseCache)) = value;
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060006B8 RID: 1720 RVA: 0x00023F70 File Offset: 0x00022170
		// (set) Token: 0x060006B9 RID: 1721 RVA: 0x00023F98 File Offset: 0x00022198
		public unsafe Rect m_WorldClip
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_WorldClip);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_WorldClip)) = value;
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060006BA RID: 1722 RVA: 0x00023FBC File Offset: 0x000221BC
		// (set) Token: 0x060006BB RID: 1723 RVA: 0x00023FE4 File Offset: 0x000221E4
		public unsafe Rect m_WorldClipMinusGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_WorldClipMinusGroup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_WorldClipMinusGroup)) = value;
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x060006BC RID: 1724 RVA: 0x00024008 File Offset: 0x00022208
		// (set) Token: 0x060006BD RID: 1725 RVA: 0x00024030 File Offset: 0x00022230
		public unsafe bool m_WorldClipIsInfinite
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_WorldClipIsInfinite);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_WorldClipIsInfinite)) = value;
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060006BE RID: 1726 RVA: 0x00024054 File Offset: 0x00022254
		// (set) Token: 0x060006BF RID: 1727 RVA: 0x00024072 File Offset: 0x00022272
		public unsafe static Rect s_InfiniteRect
		{
			get
			{
				Rect rect;
				IL2CPP.il2cpp_field_static_get_value(VisualElement.NativeFieldInfoPtr_s_InfiniteRect, (void*)(&rect));
				return rect;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualElement.NativeFieldInfoPtr_s_InfiniteRect, (void*)(&value));
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x060006C0 RID: 1728 RVA: 0x00024084 File Offset: 0x00022284
		// (set) Token: 0x060006C1 RID: 1729 RVA: 0x000240AC File Offset: 0x000222AC
		public unsafe PseudoStates triggerPseudoMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_triggerPseudoMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_triggerPseudoMask)) = value;
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060006C2 RID: 1730 RVA: 0x000240D0 File Offset: 0x000222D0
		// (set) Token: 0x060006C3 RID: 1731 RVA: 0x000240F8 File Offset: 0x000222F8
		public unsafe PseudoStates dependencyPseudoMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_dependencyPseudoMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_dependencyPseudoMask)) = value;
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060006C4 RID: 1732 RVA: 0x0002411C File Offset: 0x0002231C
		// (set) Token: 0x060006C5 RID: 1733 RVA: 0x00024144 File Offset: 0x00022344
		public unsafe PseudoStates m_PseudoStates
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_PseudoStates);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_PseudoStates)) = value;
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060006C6 RID: 1734 RVA: 0x00024168 File Offset: 0x00022368
		// (set) Token: 0x060006C7 RID: 1735 RVA: 0x00024190 File Offset: 0x00022390
		public unsafe int field_Private_Int32_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_field_Private_Int32_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_field_Private_Int32_2)) = value;
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060006C8 RID: 1736 RVA: 0x000241B4 File Offset: 0x000223B4
		// (set) Token: 0x060006C9 RID: 1737 RVA: 0x000241DC File Offset: 0x000223DC
		public unsafe PickingMode field_Private_PickingMode_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_field_Private_PickingMode_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_field_Private_PickingMode_0)) = value;
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060006CA RID: 1738 RVA: 0x00024200 File Offset: 0x00022400
		// (set) Token: 0x060006CB RID: 1739 RVA: 0x00024234 File Offset: 0x00022434
		public unsafe YogaNode field_Private_YogaNode_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_field_Private_YogaNode_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<YogaNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_field_Private_YogaNode_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060006CC RID: 1740 RVA: 0x0002425C File Offset: 0x0002245C
		// (set) Token: 0x060006CD RID: 1741 RVA: 0x0002428E File Offset: 0x0002248E
		public ComputedStyle m_Style
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_Style);
				return new ComputedStyle(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_Style), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x060006CE RID: 1742 RVA: 0x000242C4 File Offset: 0x000224C4
		// (set) Token: 0x060006CF RID: 1743 RVA: 0x000242F8 File Offset: 0x000224F8
		public unsafe StyleVariableContext variableContext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_variableContext);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StyleVariableContext>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_variableContext), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x060006D0 RID: 1744 RVA: 0x00024320 File Offset: 0x00022520
		// (set) Token: 0x060006D1 RID: 1745 RVA: 0x00024348 File Offset: 0x00022548
		public unsafe int inheritedStylesHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_inheritedStylesHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_inheritedStylesHash)) = value;
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x060006D2 RID: 1746 RVA: 0x0002436C File Offset: 0x0002256C
		// (set) Token: 0x060006D3 RID: 1747 RVA: 0x00024394 File Offset: 0x00022594
		public unsafe uint controlid
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_controlid);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_controlid)) = value;
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x060006D4 RID: 1748 RVA: 0x000243B8 File Offset: 0x000225B8
		// (set) Token: 0x060006D5 RID: 1749 RVA: 0x000243E0 File Offset: 0x000225E0
		public unsafe int imguiContainerDescendantCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_imguiContainerDescendantCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_imguiContainerDescendantCount)) = value;
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060006D6 RID: 1750 RVA: 0x00024404 File Offset: 0x00022604
		// (set) Token: 0x060006D7 RID: 1751 RVA: 0x0002442C File Offset: 0x0002262C
		public new unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060006D8 RID: 1752 RVA: 0x00024450 File Offset: 0x00022650
		// (set) Token: 0x060006D9 RID: 1753 RVA: 0x00024484 File Offset: 0x00022684
		public unsafe Action<MeshGenerationContext> field_Private_Action_1_MeshGenerationContext_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_field_Private_Action_1_MeshGenerationContext_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MeshGenerationContext>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_field_Private_Action_1_MeshGenerationContext_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060006DA RID: 1754 RVA: 0x000244AC File Offset: 0x000226AC
		// (set) Token: 0x060006DB RID: 1755 RVA: 0x000244D4 File Offset: 0x000226D4
		public unsafe ProfilerMarker k_GenerateVisualContentMarker
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_k_GenerateVisualContentMarker);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_k_GenerateVisualContentMarker)) = value;
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060006DC RID: 1756 RVA: 0x000244F8 File Offset: 0x000226F8
		// (set) Token: 0x060006DD RID: 1757 RVA: 0x00024520 File Offset: 0x00022720
		public unsafe VisualElement.RenderTargetMode m_SubRenderTargetMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_SubRenderTargetMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_SubRenderTargetMode)) = value;
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x060006DE RID: 1758 RVA: 0x00024544 File Offset: 0x00022744
		// (set) Token: 0x060006DF RID: 1759 RVA: 0x0002456F File Offset: 0x0002276F
		public unsafe static Material s_runtimeMaterial
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VisualElement.NativeFieldInfoPtr_s_runtimeMaterial, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualElement.NativeFieldInfoPtr_s_runtimeMaterial, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x060006E0 RID: 1760 RVA: 0x00024584 File Offset: 0x00022784
		// (set) Token: 0x060006E1 RID: 1761 RVA: 0x000245B8 File Offset: 0x000227B8
		public unsafe Material m_defaultMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_defaultMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_defaultMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x060006E2 RID: 1762 RVA: 0x000245E0 File Offset: 0x000227E0
		// (set) Token: 0x060006E3 RID: 1763 RVA: 0x00024614 File Offset: 0x00022814
		public unsafe List<UnityEngine.UIElements.Experimental.IValueAnimationUpdate> m_RunningAnimations
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_RunningAnimations);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<UnityEngine.UIElements.Experimental.IValueAnimationUpdate>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_RunningAnimations), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x060006E4 RID: 1764 RVA: 0x0002463C File Offset: 0x0002283C
		// (set) Token: 0x060006E5 RID: 1765 RVA: 0x0002465C File Offset: 0x0002285C
		public unsafe static string k_RootVisualContainerName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VisualElement.NativeFieldInfoPtr_k_RootVisualContainerName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualElement.NativeFieldInfoPtr_k_RootVisualContainerName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x060006E6 RID: 1766 RVA: 0x00024674 File Offset: 0x00022874
		// (set) Token: 0x060006E7 RID: 1767 RVA: 0x000246A6 File Offset: 0x000228A6
		public VisualElement.Hierarchy field_Private_Hierarchy_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_field_Private_Hierarchy_0);
				return new VisualElement.Hierarchy(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<VisualElement.Hierarchy>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_field_Private_Hierarchy_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<VisualElement.Hierarchy>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x060006E8 RID: 1768 RVA: 0x000246DC File Offset: 0x000228DC
		// (set) Token: 0x060006E9 RID: 1769 RVA: 0x00024704 File Offset: 0x00022904
		public unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x060006EA RID: 1770 RVA: 0x00024728 File Offset: 0x00022928
		// (set) Token: 0x060006EB RID: 1771 RVA: 0x00024750 File Offset: 0x00022950
		public unsafe bool field_Private_Boolean_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_field_Private_Boolean_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_field_Private_Boolean_2)) = value;
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x060006EC RID: 1772 RVA: 0x00024774 File Offset: 0x00022974
		// (set) Token: 0x060006ED RID: 1773 RVA: 0x000247A8 File Offset: 0x000229A8
		public unsafe VisualElement m_PhysicalParent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_PhysicalParent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_PhysicalParent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x060006EE RID: 1774 RVA: 0x000247D0 File Offset: 0x000229D0
		// (set) Token: 0x060006EF RID: 1775 RVA: 0x00024804 File Offset: 0x00022A04
		public unsafe VisualElement m_LogicalParent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_LogicalParent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_LogicalParent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x060006F0 RID: 1776 RVA: 0x0002482C File Offset: 0x00022A2C
		// (set) Token: 0x060006F1 RID: 1777 RVA: 0x00024857 File Offset: 0x00022A57
		public unsafe static List<VisualElement> s_EmptyList
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VisualElement.NativeFieldInfoPtr_s_EmptyList, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<VisualElement>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualElement.NativeFieldInfoPtr_s_EmptyList, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x060006F2 RID: 1778 RVA: 0x0002486C File Offset: 0x00022A6C
		// (set) Token: 0x060006F3 RID: 1779 RVA: 0x000248A0 File Offset: 0x00022AA0
		public unsafe List<VisualElement> m_Children
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_Children);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<VisualElement>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_Children), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x060006F4 RID: 1780 RVA: 0x000248C8 File Offset: 0x00022AC8
		// (set) Token: 0x060006F5 RID: 1781 RVA: 0x000248FC File Offset: 0x00022AFC
		public unsafe BaseVisualElementPanel field_Private_BaseVisualElementPanel_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_field_Private_BaseVisualElementPanel_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BaseVisualElementPanel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_field_Private_BaseVisualElementPanel_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x060006F6 RID: 1782 RVA: 0x00024924 File Offset: 0x00022B24
		// (set) Token: 0x060006F7 RID: 1783 RVA: 0x00024958 File Offset: 0x00022B58
		public unsafe VisualTreeAsset m_VisualTreeAssetSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_VisualTreeAssetSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualTreeAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_VisualTreeAssetSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x060006F8 RID: 1784 RVA: 0x00024980 File Offset: 0x00022B80
		// (set) Token: 0x060006F9 RID: 1785 RVA: 0x000249AB File Offset: 0x00022BAB
		public unsafe static VisualElement.CustomStyleAccess s_CustomStyleAccess
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VisualElement.NativeFieldInfoPtr_s_CustomStyleAccess, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement.CustomStyleAccess>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualElement.NativeFieldInfoPtr_s_CustomStyleAccess, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x060006FA RID: 1786 RVA: 0x000249C0 File Offset: 0x00022BC0
		// (set) Token: 0x060006FB RID: 1787 RVA: 0x000249F4 File Offset: 0x00022BF4
		public unsafe InlineStyleAccess inlineStyleAccess
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_inlineStyleAccess);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InlineStyleAccess>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_inlineStyleAccess), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x060006FC RID: 1788 RVA: 0x00024A1C File Offset: 0x00022C1C
		// (set) Token: 0x060006FD RID: 1789 RVA: 0x00024A50 File Offset: 0x00022C50
		public unsafe List<StyleSheet> styleSheetList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_styleSheetList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<StyleSheet>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_styleSheetList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x060006FE RID: 1790 RVA: 0x00024A78 File Offset: 0x00022C78
		// (set) Token: 0x060006FF RID: 1791 RVA: 0x00024AA3 File Offset: 0x00022CA3
		public unsafe static Regex s_InternalStyleSheetPath
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VisualElement.NativeFieldInfoPtr_s_InternalStyleSheetPath, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Regex>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualElement.NativeFieldInfoPtr_s_InternalStyleSheetPath, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000700 RID: 1792 RVA: 0x00024AB8 File Offset: 0x00022CB8
		// (set) Token: 0x06000701 RID: 1793 RVA: 0x00024AD6 File Offset: 0x00022CD6
		public unsafe static PropertyName tooltipPropertyKey
		{
			get
			{
				PropertyName propertyName;
				IL2CPP.il2cpp_field_static_get_value(VisualElement.NativeFieldInfoPtr_tooltipPropertyKey, (void*)(&propertyName));
				return propertyName;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualElement.NativeFieldInfoPtr_tooltipPropertyKey, (void*)(&value));
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000702 RID: 1794 RVA: 0x00024AE8 File Offset: 0x00022CE8
		// (set) Token: 0x06000703 RID: 1795 RVA: 0x00024B13 File Offset: 0x00022D13
		public unsafe static Dictionary<Type, VisualElement.TypeData> s_TypeData
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VisualElement.NativeFieldInfoPtr_s_TypeData, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Type, VisualElement.TypeData>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualElement.NativeFieldInfoPtr_s_TypeData, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000704 RID: 1796 RVA: 0x00024B28 File Offset: 0x00022D28
		// (set) Token: 0x06000705 RID: 1797 RVA: 0x00024B5C File Offset: 0x00022D5C
		public unsafe VisualElement.TypeData m_TypeData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_TypeData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement.TypeData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.NativeFieldInfoPtr_m_TypeData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x00024B84 File Offset: 0x00022D84
		public bool UnityEngine.UIElements.IStylePropertyAnimations.HasRunningAnimation(UnityEngine.UIElements.StyleSheets.StylePropertyId id)
		{
			return this.hasRunningAnimations && this.GetStylePropertyAnimationSystem().HasRunningAnimation(this, id);
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x00024BB0 File Offset: 0x00022DB0
		public static Rect MultiplyMatrix44Rect2(ref Matrix4x4 lhs, Rect r)
		{
			r.position = VisualElement.MultiplyMatrix44Point2(ref lhs, r.position);
			r.size = VisualElement.MultiplyVector2(ref lhs, r.size);
			return r;
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000708 RID: 1800 RVA: 0x00024BF0 File Offset: 0x00022DF0
		// (set) Token: 0x06000709 RID: 1801 RVA: 0x00024C18 File Offset: 0x00022E18
		public Quaternion UnityEngine.UIElements.ITransform.rotation
		{
			get
			{
				return this.resolvedStyle.rotate.ToQuaternion();
			}
			set
			{
				float num;
				Vector3 vector;
				value.ToAngleAxis(out num, out vector);
				this.style.rotate = new Rotate(num, vector);
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x0600070B RID: 1803 RVA: 0x00024C74 File Offset: 0x00022E74
		public Matrix4x4 UnityEngine.UIElements.ITransform.matrix
		{
			get
			{
				return Matrix4x4.TRS(this.resolvedStyle.translate, this.resolvedStyle.rotate.ToQuaternion(), this.resolvedStyle.scale.value);
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x0600070C RID: 1804 RVA: 0x00024CBC File Offset: 0x00022EBC
		// (set) Token: 0x0600070D RID: 1805 RVA: 0x00024CD9 File Offset: 0x00022ED9
		public float opacity
		{
			get
			{
				return this.resolvedStyle.opacity;
			}
			set
			{
				this.style.opacity = value;
			}
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x00024CF0 File Offset: 0x00022EF0
		public bool SetEnabledFromHierarchy(bool state)
		{
			return this.SetEnabledFromHierarchyPrivate(state);
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x00024D0C File Offset: 0x00022F0C
		public virtual bool Overlaps(Rect rectangle)
		{
			return this.rect.Overlaps(rectangle, true);
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x00024D30 File Offset: 0x00022F30
		public void SetSize(Vector2 size)
		{
			Rect layout = this.layout;
			layout.width = size.x;
			layout.height = size.y;
			this.layout = layout;
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x00003789 File Offset: 0x00001989
		public void UpdateInlineRule(StyleSheet sheet, StyleRule rule)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x00003789 File Offset: 0x00001989
		public void ResetPositionProperties()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x00024D6C File Offset: 0x00022F6C
		public IEnumerable<string> GetClasses()
		{
			return this.m_ClassList;
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x00003789 File Offset: 0x00001989
		public void ClearClassList()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x00024D84 File Offset: 0x00022F84
		public void ToggleInClassList(string className)
		{
			bool flag = this.ClassListContains(className);
			if (flag)
			{
				this.RemoveFromClassList(className);
			}
			else
			{
				this.AddToClassList(className);
			}
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x00024DB0 File Offset: 0x00022FB0
		public Object FindAncestorUserData()
		{
			for (VisualElement visualElement = this.parent; visualElement != null; visualElement = visualElement.parent)
			{
				bool flag = visualElement.userData != null;
				if (flag)
				{
					return visualElement.userData;
				}
			}
			return null;
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x00024E34 File Offset: 0x00023034
		public Material getRuntimeMaterial()
		{
			bool flag = VisualElement.s_runtimeMaterial != null;
			Material material;
			if (flag)
			{
				material = VisualElement.s_runtimeMaterial;
			}
			else
			{
				Shader shader = Shader.Find(UIRUtility.k_DefaultShaderName);
				Debug.Assert(shader != null, "Failed to load UIElements default shader");
				bool flag2 = shader != null;
				if (flag2)
				{
					shader.hideFlags |= HideFlags.DontSaveInEditor;
					Material material2 = new Material(shader);
					material2.hideFlags |= HideFlags.DontSaveInEditor;
					material = (VisualElement.s_runtimeMaterial = material2);
				}
				else
				{
					material = null;
				}
			}
			return material;
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x0600071A RID: 1818 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x0600071B RID: 1819 RVA: 0x00003789 File Offset: 0x00001989
		public bool cacheAsBitmap
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x00024EF8 File Offset: 0x000230F8
		public void Remove(VisualElement element)
		{
			bool flag = this.contentContainer == this;
			if (flag)
			{
				VisualElement.Hierarchy hierarchy = this.hierarchy;
				hierarchy.Remove(element);
			}
			else
			{
				VisualElement contentContainer = this.contentContainer;
				if (contentContainer != null)
				{
					contentContainer.Remove(element);
				}
			}
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x00024F3C File Offset: 0x0002313C
		public void RemoveAt(int index)
		{
			bool flag = this.contentContainer == this;
			if (flag)
			{
				VisualElement.Hierarchy hierarchy = this.hierarchy;
				hierarchy.RemoveAt(index);
			}
			else
			{
				VisualElement contentContainer = this.contentContainer;
				if (contentContainer != null)
				{
					contentContainer.RemoveAt(index);
				}
			}
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x00024F80 File Offset: 0x00023180
		public IEnumerable<VisualElement> Children()
		{
			bool flag = this.contentContainer == this;
			IEnumerable<VisualElement> enumerable;
			if (flag)
			{
				VisualElement.Hierarchy hierarchy = this.hierarchy;
				enumerable = hierarchy.Children();
			}
			else
			{
				VisualElement contentContainer = this.contentContainer;
				enumerable = ((contentContainer != null) ? contentContainer.Children() : null) ?? VisualElement.s_EmptyList;
			}
			return enumerable;
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x00024FCC File Offset: 0x000231CC
		public void Sort(Comparison<VisualElement> comp)
		{
			bool flag = this.contentContainer == this;
			if (flag)
			{
				VisualElement.Hierarchy hierarchy = this.hierarchy;
				hierarchy.Sort(comp);
			}
			else
			{
				VisualElement contentContainer = this.contentContainer;
				if (contentContainer != null)
				{
					contentContainer.Sort(comp);
				}
			}
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x00025010 File Offset: 0x00023210
		public void PlaceInFront(VisualElement sibling)
		{
			bool flag = sibling == null;
			if (flag)
			{
				throw new ArgumentNullException("sibling");
			}
			VisualElement.Hierarchy hierarchy = this.hierarchy;
			bool flag2;
			if (hierarchy.parent != null)
			{
				hierarchy = sibling.hierarchy;
				VisualElement parent = hierarchy.parent;
				hierarchy = this.hierarchy;
				flag2 = parent != hierarchy.parent;
			}
			else
			{
				flag2 = true;
			}
			bool flag3 = flag2;
			if (flag3)
			{
				throw new ArgumentException("VisualElements are not siblings");
			}
			hierarchy = this.hierarchy;
			hierarchy = hierarchy.parent.hierarchy;
			hierarchy.PlaceInFront(this, sibling);
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x00025094 File Offset: 0x00023294
		public bool HasStyleSheetPath(string sheetPath)
		{
			StyleSheet styleSheet = Panel.LoadResource(sheetPath, Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<StyleSheet>()), this.scaledPixelsPerPoint).TryCast<StyleSheet>();
			bool flag = styleSheet == null;
			bool flag2;
			if (flag)
			{
				Debug.LogWarning(string.Format("Style sheet not found for path \"{0}\"", sheetPath));
				flag2 = false;
			}
			else
			{
				VisualElementStyleSheetSet styleSheets = this.styleSheets;
				flag2 = styleSheets.Contains(styleSheet);
			}
			return flag2;
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x000250F4 File Offset: 0x000232F4
		public void RemoveStyleSheetPath(string sheetPath)
		{
			StyleSheet styleSheet = Panel.LoadResource(sheetPath, Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<StyleSheet>()), this.scaledPixelsPerPoint).TryCast<StyleSheet>();
			bool flag = styleSheet == null;
			if (flag)
			{
				Debug.LogWarning(string.Format("Style sheet not found for path \"{0}\"", sheetPath));
			}
			else
			{
				VisualElementStyleSheetSet styleSheets = this.styleSheets;
				styleSheets.Remove(styleSheet);
			}
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x00003789 File Offset: 0x00001989
		public UnityEngine.UIElements.Experimental.ValueAnimation<UnityEngine.UIElements.Experimental.StyleValues> UnityEngine.UIElements.Experimental.ITransitionAnimations.Start(UnityEngine.UIElements.Experimental.StyleValues from, UnityEngine.UIElements.Experimental.StyleValues to, int durationMs)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x00003789 File Offset: 0x00001989
		public UnityEngine.UIElements.Experimental.ValueAnimation<Rect> UnityEngine.UIElements.Experimental.ITransitionAnimations.Layout(Rect to, int durationMs)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x00003789 File Offset: 0x00001989
		public UnityEngine.UIElements.Experimental.ValueAnimation<Vector2> UnityEngine.UIElements.Experimental.ITransitionAnimations.TopLeft(Vector2 to, int durationMs)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x00003789 File Offset: 0x00001989
		public UnityEngine.UIElements.Experimental.ValueAnimation<Vector2> UnityEngine.UIElements.Experimental.ITransitionAnimations.Size(Vector2 to, int durationMs)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x00003789 File Offset: 0x00001989
		public UnityEngine.UIElements.Experimental.ValueAnimation<float> UnityEngine.UIElements.Experimental.ITransitionAnimations.Scale(float to, int durationMs)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x00003789 File Offset: 0x00001989
		public UnityEngine.UIElements.Experimental.ValueAnimation<Vector3> UnityEngine.UIElements.Experimental.ITransitionAnimations.Position(Vector3 to, int durationMs)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x00003789 File Offset: 0x00001989
		public UnityEngine.UIElements.Experimental.ValueAnimation<Quaternion> UnityEngine.UIElements.Experimental.ITransitionAnimations.Rotation(Quaternion to, int durationMs)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x0600072B RID: 1835 RVA: 0x0002514D File Offset: 0x0002334D
		public Align UnityEngine.UIElements.IResolvedStyle.alignContent
		{
			get
			{
				return this.computedStyle.alignContent;
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x0600072C RID: 1836 RVA: 0x0002515A File Offset: 0x0002335A
		public Align UnityEngine.UIElements.IResolvedStyle.alignItems
		{
			get
			{
				return this.computedStyle.alignItems;
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x0600072D RID: 1837 RVA: 0x00025167 File Offset: 0x00023367
		public Align UnityEngine.UIElements.IResolvedStyle.alignSelf
		{
			get
			{
				return this.computedStyle.alignSelf;
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x0600072E RID: 1838 RVA: 0x00025174 File Offset: 0x00023374
		public Background UnityEngine.UIElements.IResolvedStyle.backgroundImage
		{
			get
			{
				return this.computedStyle.backgroundImage;
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x0600072F RID: 1839 RVA: 0x00025181 File Offset: 0x00023381
		public StyleFloat UnityEngine.UIElements.IResolvedStyle.flexBasis
		{
			get
			{
				return new StyleFloat(this.yogaNode.ComputedFlexBasis);
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000730 RID: 1840 RVA: 0x00025193 File Offset: 0x00023393
		public Wrap UnityEngine.UIElements.IResolvedStyle.flexWrap
		{
			get
			{
				return this.computedStyle.flexWrap;
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000731 RID: 1841 RVA: 0x000251A0 File Offset: 0x000233A0
		public float UnityEngine.UIElements.IResolvedStyle.fontSize
		{
			get
			{
				return this.computedStyle.fontSize.value;
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000732 RID: 1842 RVA: 0x000251C0 File Offset: 0x000233C0
		public Justify UnityEngine.UIElements.IResolvedStyle.justifyContent
		{
			get
			{
				return this.computedStyle.justifyContent;
			}
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000733 RID: 1843 RVA: 0x000251D0 File Offset: 0x000233D0
		public float UnityEngine.UIElements.IResolvedStyle.letterSpacing
		{
			get
			{
				return this.computedStyle.letterSpacing.value;
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000734 RID: 1844 RVA: 0x000251F0 File Offset: 0x000233F0
		public StyleFloat UnityEngine.UIElements.IResolvedStyle.maxHeight
		{
			get
			{
				return this.ResolveLengthValue(this.computedStyle.maxHeight, false);
			}
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06000735 RID: 1845 RVA: 0x00025204 File Offset: 0x00023404
		public StyleFloat UnityEngine.UIElements.IResolvedStyle.maxWidth
		{
			get
			{
				return this.ResolveLengthValue(this.computedStyle.maxWidth, true);
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06000736 RID: 1846 RVA: 0x00025218 File Offset: 0x00023418
		public Position UnityEngine.UIElements.IResolvedStyle.position
		{
			get
			{
				return this.computedStyle.position;
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06000737 RID: 1847 RVA: 0x00025225 File Offset: 0x00023425
		public Rotate UnityEngine.UIElements.IResolvedStyle.rotate
		{
			get
			{
				return this.computedStyle.rotate;
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000738 RID: 1848 RVA: 0x00025232 File Offset: 0x00023432
		public TextOverflow UnityEngine.UIElements.IResolvedStyle.textOverflow
		{
			get
			{
				return this.computedStyle.textOverflow;
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x06000739 RID: 1849 RVA: 0x0002523F File Offset: 0x0002343F
		public IEnumerable<TimeValue> UnityEngine.UIElements.IResolvedStyle.transitionDelay
		{
			get
			{
				return this.computedStyle.transitionDelay;
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x0600073A RID: 1850 RVA: 0x0002524C File Offset: 0x0002344C
		public IEnumerable<TimeValue> UnityEngine.UIElements.IResolvedStyle.transitionDuration
		{
			get
			{
				return this.computedStyle.transitionDuration;
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x0600073B RID: 1851 RVA: 0x00025259 File Offset: 0x00023459
		public IEnumerable<StylePropertyName> UnityEngine.UIElements.IResolvedStyle.transitionProperty
		{
			get
			{
				return this.computedStyle.transitionProperty;
			}
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x0600073C RID: 1852 RVA: 0x00025266 File Offset: 0x00023466
		public IEnumerable<EasingFunction> UnityEngine.UIElements.IResolvedStyle.transitionTimingFunction
		{
			get
			{
				return this.computedStyle.transitionTimingFunction;
			}
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x0600073D RID: 1853 RVA: 0x00025273 File Offset: 0x00023473
		public ScaleMode UnityEngine.UIElements.IResolvedStyle.unityBackgroundScaleMode
		{
			get
			{
				return this.computedStyle.unityBackgroundScaleMode;
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x0600073E RID: 1854 RVA: 0x00025280 File Offset: 0x00023480
		public Font UnityEngine.UIElements.IResolvedStyle.unityFont
		{
			get
			{
				return this.computedStyle.unityFont;
			}
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x0600073F RID: 1855 RVA: 0x0002528D File Offset: 0x0002348D
		public FontDefinition UnityEngine.UIElements.IResolvedStyle.unityFontDefinition
		{
			get
			{
				return this.computedStyle.unityFontDefinition;
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000740 RID: 1856 RVA: 0x0002529A File Offset: 0x0002349A
		public FontStyle UnityEngine.UIElements.IResolvedStyle.unityFontStyleAndWeight
		{
			get
			{
				return this.computedStyle.unityFontStyleAndWeight;
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000741 RID: 1857 RVA: 0x000252A8 File Offset: 0x000234A8
		public float UnityEngine.UIElements.IResolvedStyle.unityParagraphSpacing
		{
			get
			{
				return this.computedStyle.unityParagraphSpacing.value;
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06000742 RID: 1858 RVA: 0x000252C8 File Offset: 0x000234C8
		public int UnityEngine.UIElements.IResolvedStyle.unitySliceBottom
		{
			get
			{
				return this.computedStyle.unitySliceBottom;
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06000743 RID: 1859 RVA: 0x000252D5 File Offset: 0x000234D5
		public int UnityEngine.UIElements.IResolvedStyle.unitySliceTop
		{
			get
			{
				return this.computedStyle.unitySliceTop;
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000744 RID: 1860 RVA: 0x000252E2 File Offset: 0x000234E2
		public TextAnchor UnityEngine.UIElements.IResolvedStyle.unityTextAlign
		{
			get
			{
				return this.computedStyle.unityTextAlign;
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000745 RID: 1861 RVA: 0x000252EF File Offset: 0x000234EF
		public TextOverflowPosition UnityEngine.UIElements.IResolvedStyle.unityTextOverflowPosition
		{
			get
			{
				return this.computedStyle.unityTextOverflowPosition;
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000746 RID: 1862 RVA: 0x000252FC File Offset: 0x000234FC
		public float UnityEngine.UIElements.IResolvedStyle.wordSpacing
		{
			get
			{
				return this.computedStyle.wordSpacing.value;
			}
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x0002531C File Offset: 0x0002351C
		public YogaSize <AssignMeasureFunction>b__283_0(YogaNode node, float f, YogaMeasureMode mode, float f1, YogaMeasureMode heightMode)
		{
			return this.Measure(node, f, mode, f1, heightMode);
		}

		// Token: 0x04000409 RID: 1033
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x0400040A RID: 1034
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

		// Token: 0x0400040B RID: 1035
		private static readonly IntPtr NativeFieldInfoPtr_s_NextId;

		// Token: 0x0400040C RID: 1036
		private static readonly IntPtr NativeFieldInfoPtr_s_EmptyClassList;

		// Token: 0x0400040D RID: 1037
		private static readonly IntPtr NativeFieldInfoPtr_userDataPropertyKey;

		// Token: 0x0400040E RID: 1038
		private static readonly IntPtr NativeFieldInfoPtr_disabledUssClassName;

		// Token: 0x0400040F RID: 1039
		private static readonly IntPtr NativeFieldInfoPtr_m_Name;

		// Token: 0x04000410 RID: 1040
		private static readonly IntPtr NativeFieldInfoPtr_m_ClassList;

		// Token: 0x04000411 RID: 1041
		private static readonly IntPtr NativeFieldInfoPtr_m_PropertyBag;

		// Token: 0x04000412 RID: 1042
		private static readonly IntPtr NativeFieldInfoPtr_m_Flags;

		// Token: 0x04000413 RID: 1043
		private static readonly IntPtr NativeFieldInfoPtr_m_ViewDataKey;

		// Token: 0x04000414 RID: 1044
		private static readonly IntPtr NativeFieldInfoPtr_m_RenderHints;

		// Token: 0x04000415 RID: 1045
		private static readonly IntPtr NativeFieldInfoPtr_lastLayout;

		// Token: 0x04000416 RID: 1046
		private static readonly IntPtr NativeFieldInfoPtr_lastPseudoPadding;

		// Token: 0x04000417 RID: 1047
		private static readonly IntPtr NativeFieldInfoPtr_renderChainData;

		// Token: 0x04000418 RID: 1048
		private static readonly IntPtr NativeFieldInfoPtr_m_Layout;

		// Token: 0x04000419 RID: 1049
		private static readonly IntPtr NativeFieldInfoPtr_m_BoundingBox;

		// Token: 0x0400041A RID: 1050
		private static readonly IntPtr NativeFieldInfoPtr_m_WorldBoundingBox;

		// Token: 0x0400041B RID: 1051
		private static readonly IntPtr NativeFieldInfoPtr_m_WorldTransformCache;

		// Token: 0x0400041C RID: 1052
		private static readonly IntPtr NativeFieldInfoPtr_m_WorldTransformInverseCache;

		// Token: 0x0400041D RID: 1053
		private static readonly IntPtr NativeFieldInfoPtr_m_WorldClip;

		// Token: 0x0400041E RID: 1054
		private static readonly IntPtr NativeFieldInfoPtr_m_WorldClipMinusGroup;

		// Token: 0x0400041F RID: 1055
		private static readonly IntPtr NativeFieldInfoPtr_m_WorldClipIsInfinite;

		// Token: 0x04000420 RID: 1056
		private static readonly IntPtr NativeFieldInfoPtr_s_InfiniteRect;

		// Token: 0x04000421 RID: 1057
		private static readonly IntPtr NativeFieldInfoPtr_triggerPseudoMask;

		// Token: 0x04000422 RID: 1058
		private static readonly IntPtr NativeFieldInfoPtr_dependencyPseudoMask;

		// Token: 0x04000423 RID: 1059
		private static readonly IntPtr NativeFieldInfoPtr_m_PseudoStates;

		// Token: 0x04000424 RID: 1060
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_2;

		// Token: 0x04000425 RID: 1061
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_PickingMode_0;

		// Token: 0x04000426 RID: 1062
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_YogaNode_0;

		// Token: 0x04000427 RID: 1063
		private static readonly IntPtr NativeFieldInfoPtr_m_Style;

		// Token: 0x04000428 RID: 1064
		private static readonly IntPtr NativeFieldInfoPtr_variableContext;

		// Token: 0x04000429 RID: 1065
		private static readonly IntPtr NativeFieldInfoPtr_inheritedStylesHash;

		// Token: 0x0400042A RID: 1066
		private static readonly IntPtr NativeFieldInfoPtr_controlid;

		// Token: 0x0400042B RID: 1067
		private static readonly IntPtr NativeFieldInfoPtr_imguiContainerDescendantCount;

		// Token: 0x0400042C RID: 1068
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x0400042D RID: 1069
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Action_1_MeshGenerationContext_0;

		// Token: 0x0400042E RID: 1070
		private static readonly IntPtr NativeFieldInfoPtr_k_GenerateVisualContentMarker;

		// Token: 0x0400042F RID: 1071
		private static readonly IntPtr NativeFieldInfoPtr_m_SubRenderTargetMode;

		// Token: 0x04000430 RID: 1072
		private static readonly IntPtr NativeFieldInfoPtr_s_runtimeMaterial;

		// Token: 0x04000431 RID: 1073
		private static readonly IntPtr NativeFieldInfoPtr_m_defaultMaterial;

		// Token: 0x04000432 RID: 1074
		private static readonly IntPtr NativeFieldInfoPtr_m_RunningAnimations;

		// Token: 0x04000433 RID: 1075
		private static readonly IntPtr NativeFieldInfoPtr_k_RootVisualContainerName;

		// Token: 0x04000434 RID: 1076
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Hierarchy_0;

		// Token: 0x04000435 RID: 1077
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x04000436 RID: 1078
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_2;

		// Token: 0x04000437 RID: 1079
		private static readonly IntPtr NativeFieldInfoPtr_m_PhysicalParent;

		// Token: 0x04000438 RID: 1080
		private static readonly IntPtr NativeFieldInfoPtr_m_LogicalParent;

		// Token: 0x04000439 RID: 1081
		private static readonly IntPtr NativeFieldInfoPtr_s_EmptyList;

		// Token: 0x0400043A RID: 1082
		private static readonly IntPtr NativeFieldInfoPtr_m_Children;

		// Token: 0x0400043B RID: 1083
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_BaseVisualElementPanel_0;

		// Token: 0x0400043C RID: 1084
		private static readonly IntPtr NativeFieldInfoPtr_m_VisualTreeAssetSource;

		// Token: 0x0400043D RID: 1085
		private static readonly IntPtr NativeFieldInfoPtr_s_CustomStyleAccess;

		// Token: 0x0400043E RID: 1086
		private static readonly IntPtr NativeFieldInfoPtr_inlineStyleAccess;

		// Token: 0x0400043F RID: 1087
		private static readonly IntPtr NativeFieldInfoPtr_styleSheetList;

		// Token: 0x04000440 RID: 1088
		private static readonly IntPtr NativeFieldInfoPtr_s_InternalStyleSheetPath;

		// Token: 0x04000441 RID: 1089
		private static readonly IntPtr NativeFieldInfoPtr_tooltipPropertyKey;

		// Token: 0x04000442 RID: 1090
		private static readonly IntPtr NativeFieldInfoPtr_s_TypeData;

		// Token: 0x04000443 RID: 1091
		private static readonly IntPtr NativeFieldInfoPtr_m_TypeData;

		// Token: 0x04000444 RID: 1092
		private static readonly IntPtr NativeMethodInfoPtr_get_hasRunningAnimations_Internal_get_Boolean_0;

		// Token: 0x04000445 RID: 1093
		private static readonly IntPtr NativeMethodInfoPtr_get_hasCompletedAnimations_Internal_get_Boolean_0;

		// Token: 0x04000446 RID: 1094
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_get_runningAnimationCount_Private_Virtual_Final_New_get_Int32_0;

		// Token: 0x04000447 RID: 1095
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_set_runningAnimationCount_Private_Virtual_Final_New_set_Void_Int32_0;

		// Token: 0x04000448 RID: 1096
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_get_completedAnimationCount_Private_Virtual_Final_New_get_Int32_0;

		// Token: 0x04000449 RID: 1097
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_set_completedAnimationCount_Private_Virtual_Final_New_set_Void_Int32_0;

		// Token: 0x0400044A RID: 1098
		private static readonly IntPtr NativeMethodInfoPtr_GetStylePropertyAnimationSystem_Private_IStylePropertyAnimationSystem_0;

		// Token: 0x0400044B RID: 1099
		private static readonly IntPtr NativeMethodInfoPtr_get_styleAnimation_Internal_get_IStylePropertyAnimations_0;

		// Token: 0x0400044C RID: 1100
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_Start_Private_Virtual_Final_New_Boolean_StylePropertyId_Single_Single_Int32_Int32_Func_2_Single_Single_0;

		// Token: 0x0400044D RID: 1101
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_Start_Private_Virtual_Final_New_Boolean_StylePropertyId_Int32_Int32_Int32_Int32_Func_2_Single_Single_0;

		// Token: 0x0400044E RID: 1102
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_Start_Private_Virtual_Final_New_Boolean_StylePropertyId_Length_Length_Int32_Int32_Func_2_Single_Single_0;

		// Token: 0x0400044F RID: 1103
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_Start_Private_Virtual_Final_New_Boolean_StylePropertyId_Color_Color_Int32_Int32_Func_2_Single_Single_0;

		// Token: 0x04000450 RID: 1104
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_StartEnum_Private_Virtual_Final_New_Boolean_StylePropertyId_Int32_Int32_Int32_Int32_Func_2_Single_Single_0;

		// Token: 0x04000451 RID: 1105
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_Start_Private_Virtual_Final_New_Boolean_StylePropertyId_Background_Background_Int32_Int32_Func_2_Single_Single_0;

		// Token: 0x04000452 RID: 1106
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_Start_Private_Virtual_Final_New_Boolean_StylePropertyId_FontDefinition_FontDefinition_Int32_Int32_Func_2_Single_Single_0;

		// Token: 0x04000453 RID: 1107
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_Start_Private_Virtual_Final_New_Boolean_StylePropertyId_Font_Font_Int32_Int32_Func_2_Single_Single_0;

		// Token: 0x04000454 RID: 1108
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_Start_Private_Virtual_Final_New_Boolean_StylePropertyId_TextShadow_TextShadow_Int32_Int32_Func_2_Single_Single_0;

		// Token: 0x04000455 RID: 1109
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_Start_Private_Virtual_Final_New_Boolean_StylePropertyId_Scale_Scale_Int32_Int32_Func_2_Single_Single_0;

		// Token: 0x04000456 RID: 1110
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_Start_Private_Virtual_Final_New_Boolean_StylePropertyId_Translate_Translate_Int32_Int32_Func_2_Single_Single_0;

		// Token: 0x04000457 RID: 1111
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_Start_Private_Virtual_Final_New_Boolean_StylePropertyId_Rotate_Rotate_Int32_Int32_Func_2_Single_Single_0;

		// Token: 0x04000458 RID: 1112
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_Start_Private_Virtual_Final_New_Boolean_StylePropertyId_TransformOrigin_TransformOrigin_Int32_Int32_Func_2_Single_Single_0;

		// Token: 0x04000459 RID: 1113
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_CancelAnimation_Private_Virtual_Final_New_Void_StylePropertyId_0;

		// Token: 0x0400045A RID: 1114
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_CancelAllAnimations_Private_Virtual_Final_New_Void_0;

		// Token: 0x0400045B RID: 1115
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_UpdateAnimation_Private_Virtual_Final_New_Void_StylePropertyId_0;

		// Token: 0x0400045C RID: 1116
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStylePropertyAnimations_GetAllAnimations_Private_Virtual_Final_New_Void_List_1_StylePropertyId_0;

		// Token: 0x0400045D RID: 1117
		private static readonly IntPtr NativeMethodInfoPtr_TryConvertLengthUnits_Internal_Boolean_StylePropertyId_byref_Length_byref_Length_Int32_0;

		// Token: 0x0400045E RID: 1118
		private static readonly IntPtr NativeMethodInfoPtr_TryConvertTransformOriginUnits_Internal_Boolean_byref_TransformOrigin_byref_TransformOrigin_0;

		// Token: 0x0400045F RID: 1119
		private static readonly IntPtr NativeMethodInfoPtr_TryConvertTranslateUnits_Internal_Boolean_byref_Translate_byref_Translate_0;

		// Token: 0x04000460 RID: 1120
		private static readonly IntPtr NativeMethodInfoPtr_GetParentSizeForLengthConversion_Private_Nullable_1_Single_StylePropertyId_Int32_0;

		// Token: 0x04000461 RID: 1121
		private static readonly IntPtr NativeMethodInfoPtr_get_isCompositeRoot_Internal_get_Boolean_0;

		// Token: 0x04000462 RID: 1122
		private static readonly IntPtr NativeMethodInfoPtr_set_isCompositeRoot_Internal_set_Void_Boolean_0;

		// Token: 0x04000463 RID: 1123
		private static readonly IntPtr NativeMethodInfoPtr_get_isHierarchyDisplayed_Internal_get_Boolean_0;

		// Token: 0x04000464 RID: 1124
		private static readonly IntPtr NativeMethodInfoPtr_set_isHierarchyDisplayed_Internal_set_Void_Boolean_0;

		// Token: 0x04000465 RID: 1125
		private static readonly IntPtr NativeMethodInfoPtr_get_viewDataKey_Public_get_String_0;

		// Token: 0x04000466 RID: 1126
		private static readonly IntPtr NativeMethodInfoPtr_set_viewDataKey_Public_set_Void_String_0;

		// Token: 0x04000467 RID: 1127
		private static readonly IntPtr NativeMethodInfoPtr_get_enableViewDataPersistence_Internal_get_Boolean_0;

		// Token: 0x04000468 RID: 1128
		private static readonly IntPtr NativeMethodInfoPtr_set_enableViewDataPersistence_Private_set_Void_Boolean_0;

		// Token: 0x04000469 RID: 1129
		private static readonly IntPtr NativeMethodInfoPtr_get_userData_Public_get_Object_0;

		// Token: 0x0400046A RID: 1130
		private static readonly IntPtr NativeMethodInfoPtr_set_userData_Public_set_Void_Object_0;

		// Token: 0x0400046B RID: 1131
		private static readonly IntPtr NativeMethodInfoPtr_get_canGrabFocus_Public_Virtual_get_Boolean_0;

		// Token: 0x0400046C RID: 1132
		private static readonly IntPtr NativeMethodInfoPtr_get_focusController_Public_Virtual_get_FocusController_0;

		// Token: 0x0400046D RID: 1133
		private static readonly IntPtr NativeMethodInfoPtr_get_usageHints_Public_get_UsageHints_0;

		// Token: 0x0400046E RID: 1134
		private static readonly IntPtr NativeMethodInfoPtr_set_usageHints_Public_set_Void_UsageHints_0;

		// Token: 0x0400046F RID: 1135
		private static readonly IntPtr NativeMethodInfoPtr_get_renderHints_Internal_get_RenderHints_0;

		// Token: 0x04000470 RID: 1136
		private static readonly IntPtr NativeMethodInfoPtr_set_renderHints_Internal_set_Void_RenderHints_0;

		// Token: 0x04000471 RID: 1137
		private static readonly IntPtr NativeMethodInfoPtr_MarkRenderHintsClean_Internal_Void_0;

		// Token: 0x04000472 RID: 1138
		private static readonly IntPtr NativeMethodInfoPtr_get_transform_Public_get_ITransform_0;

		// Token: 0x04000473 RID: 1139
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_ITransform_get_position_Private_Virtual_Final_New_get_Vector3_0;

		// Token: 0x04000474 RID: 1140
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_ITransform_set_position_Private_Virtual_Final_New_set_Void_Vector3_0;

		// Token: 0x04000475 RID: 1141
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_ITransform_get_scale_Private_Virtual_Final_New_get_Vector3_0;

		// Token: 0x04000476 RID: 1142
		private static readonly IntPtr NativeMethodInfoPtr_get_isLayoutManual_Internal_get_Boolean_0;

		// Token: 0x04000477 RID: 1143
		private static readonly IntPtr NativeMethodInfoPtr_set_isLayoutManual_Private_set_Void_Boolean_0;

		// Token: 0x04000478 RID: 1144
		private static readonly IntPtr NativeMethodInfoPtr_get_scaledPixelsPerPoint_Internal_get_Single_0;

		// Token: 0x04000479 RID: 1145
		private static readonly IntPtr NativeMethodInfoPtr_get_layout_Public_get_Rect_0;

		// Token: 0x0400047A RID: 1146
		private static readonly IntPtr NativeMethodInfoPtr_set_layout_Internal_set_Void_Rect_0;

		// Token: 0x0400047B RID: 1147
		private static readonly IntPtr NativeMethodInfoPtr_ClearManualLayout_Internal_Void_0;

		// Token: 0x0400047C RID: 1148
		private static readonly IntPtr NativeMethodInfoPtr_get_contentRect_Public_get_Rect_0;

		// Token: 0x0400047D RID: 1149
		private static readonly IntPtr NativeMethodInfoPtr_get_paddingRect_Protected_get_Rect_0;

		// Token: 0x0400047E RID: 1150
		private static readonly IntPtr NativeMethodInfoPtr_get_isBoundingBoxDirty_Internal_get_Boolean_0;

		// Token: 0x0400047F RID: 1151
		private static readonly IntPtr NativeMethodInfoPtr_set_isBoundingBoxDirty_Internal_set_Void_Boolean_0;

		// Token: 0x04000480 RID: 1152
		private static readonly IntPtr NativeMethodInfoPtr_get_isWorldBoundingBoxDirty_Internal_get_Boolean_0;

		// Token: 0x04000481 RID: 1153
		private static readonly IntPtr NativeMethodInfoPtr_set_isWorldBoundingBoxDirty_Internal_set_Void_Boolean_0;

		// Token: 0x04000482 RID: 1154
		private static readonly IntPtr NativeMethodInfoPtr_get_boundingBox_Internal_get_Rect_0;

		// Token: 0x04000483 RID: 1155
		private static readonly IntPtr NativeMethodInfoPtr_get_worldBoundingBox_Internal_get_Rect_0;

		// Token: 0x04000484 RID: 1156
		private static readonly IntPtr NativeMethodInfoPtr_get_boundingBoxInParentSpace_Private_get_Rect_0;

		// Token: 0x04000485 RID: 1157
		private static readonly IntPtr NativeMethodInfoPtr_UpdateBoundingBox_Internal_Void_0;

		// Token: 0x04000486 RID: 1158
		private static readonly IntPtr NativeMethodInfoPtr_UpdateWorldBoundingBox_Internal_Void_0;

		// Token: 0x04000487 RID: 1159
		private static readonly IntPtr NativeMethodInfoPtr_get_worldBound_Public_get_Rect_0;

		// Token: 0x04000488 RID: 1160
		private static readonly IntPtr NativeMethodInfoPtr_get_localBound_Public_get_Rect_0;

		// Token: 0x04000489 RID: 1161
		private static readonly IntPtr NativeMethodInfoPtr_get_rect_Internal_get_Rect_0;

		// Token: 0x0400048A RID: 1162
		private static readonly IntPtr NativeMethodInfoPtr_get_isWorldTransformDirty_Internal_get_Boolean_0;

		// Token: 0x0400048B RID: 1163
		private static readonly IntPtr NativeMethodInfoPtr_set_isWorldTransformDirty_Internal_set_Void_Boolean_0;

		// Token: 0x0400048C RID: 1164
		private static readonly IntPtr NativeMethodInfoPtr_get_isWorldTransformInverseDirty_Internal_get_Boolean_0;

		// Token: 0x0400048D RID: 1165
		private static readonly IntPtr NativeMethodInfoPtr_set_isWorldTransformInverseDirty_Internal_set_Void_Boolean_0;

		// Token: 0x0400048E RID: 1166
		private static readonly IntPtr NativeMethodInfoPtr_get_worldTransform_Public_get_Matrix4x4_0;

		// Token: 0x0400048F RID: 1167
		private static readonly IntPtr NativeMethodInfoPtr_get_worldTransformRef_Internal_get_byref_Matrix4x4_0;

		// Token: 0x04000490 RID: 1168
		private static readonly IntPtr NativeMethodInfoPtr_get_worldTransformInverse_Internal_get_byref_Matrix4x4_0;

		// Token: 0x04000491 RID: 1169
		private static readonly IntPtr NativeMethodInfoPtr_UpdateWorldTransform_Internal_Void_0;

		// Token: 0x04000492 RID: 1170
		private static readonly IntPtr NativeMethodInfoPtr_UpdateWorldTransformInverse_Internal_Void_0;

		// Token: 0x04000493 RID: 1171
		private static readonly IntPtr NativeMethodInfoPtr_get_isWorldClipDirty_Internal_get_Boolean_0;

		// Token: 0x04000494 RID: 1172
		private static readonly IntPtr NativeMethodInfoPtr_set_isWorldClipDirty_Internal_set_Void_Boolean_0;

		// Token: 0x04000495 RID: 1173
		private static readonly IntPtr NativeMethodInfoPtr_get_worldClip_Internal_get_Rect_0;

		// Token: 0x04000496 RID: 1174
		private static readonly IntPtr NativeMethodInfoPtr_get_worldClipMinusGroup_Internal_get_Rect_0;

		// Token: 0x04000497 RID: 1175
		private static readonly IntPtr NativeMethodInfoPtr_get_worldClipIsInfinite_Internal_get_Boolean_0;

		// Token: 0x04000498 RID: 1176
		private static readonly IntPtr NativeMethodInfoPtr_EnsureWorldTransformAndClipUpToDate_Internal_Void_0;

		// Token: 0x04000499 RID: 1177
		private static readonly IntPtr NativeMethodInfoPtr_UpdateWorldClip_Private_Void_0;

		// Token: 0x0400049A RID: 1178
		private static readonly IntPtr NativeMethodInfoPtr_CombineClipRects_Private_Rect_Rect_Rect_0;

		// Token: 0x0400049B RID: 1179
		private static readonly IntPtr NativeMethodInfoPtr_SubstractBorderPadding_Private_Rect_Rect_0;

		// Token: 0x0400049C RID: 1180
		private static readonly IntPtr NativeMethodInfoPtr_ComputeAAAlignedBound_Internal_Static_Rect_Rect_Matrix4x4_0;

		// Token: 0x0400049D RID: 1181
		private static readonly IntPtr NativeMethodInfoPtr_get_pseudoStates_Internal_get_PseudoStates_0;

		// Token: 0x0400049E RID: 1182
		private static readonly IntPtr NativeMethodInfoPtr_set_pseudoStates_Internal_set_Void_PseudoStates_0;

		// Token: 0x0400049F RID: 1183
		private static readonly IntPtr NativeMethodInfoPtr_get_containedPointerIds_Internal_get_Int32_0;

		// Token: 0x040004A0 RID: 1184
		private static readonly IntPtr NativeMethodInfoPtr_set_containedPointerIds_Private_set_Void_Int32_0;

		// Token: 0x040004A1 RID: 1185
		private static readonly IntPtr NativeMethodInfoPtr_UpdateHoverPseudoState_Private_Void_0;

		// Token: 0x040004A2 RID: 1186
		private static readonly IntPtr NativeMethodInfoPtr_get_pickingMode_Public_get_PickingMode_0;

		// Token: 0x040004A3 RID: 1187
		private static readonly IntPtr NativeMethodInfoPtr_set_pickingMode_Public_set_Void_PickingMode_0;

		// Token: 0x040004A4 RID: 1188
		private static readonly IntPtr NativeMethodInfoPtr_get_name_Public_get_String_0;

		// Token: 0x040004A5 RID: 1189
		private static readonly IntPtr NativeMethodInfoPtr_set_name_Public_set_Void_String_0;

		// Token: 0x040004A6 RID: 1190
		private static readonly IntPtr NativeMethodInfoPtr_get_classList_Internal_get_List_1_String_0;

		// Token: 0x040004A7 RID: 1191
		private static readonly IntPtr NativeMethodInfoPtr_get_fullTypeName_Internal_get_String_0;

		// Token: 0x040004A8 RID: 1192
		private static readonly IntPtr NativeMethodInfoPtr_get_typeName_Internal_get_String_0;

		// Token: 0x040004A9 RID: 1193
		private static readonly IntPtr NativeMethodInfoPtr_get_yogaNode_Internal_get_YogaNode_0;

		// Token: 0x040004AA RID: 1194
		private static readonly IntPtr NativeMethodInfoPtr_set_yogaNode_Private_set_Void_YogaNode_0;

		// Token: 0x040004AB RID: 1195
		private static readonly IntPtr NativeMethodInfoPtr_get_computedStyle_Internal_get_byref_ComputedStyle_0;

		// Token: 0x040004AC RID: 1196
		private static readonly IntPtr NativeMethodInfoPtr_get_hasInlineStyle_Internal_get_Boolean_0;

		// Token: 0x040004AD RID: 1197
		private static readonly IntPtr NativeMethodInfoPtr_get_styleInitialized_Internal_get_Boolean_0;

		// Token: 0x040004AE RID: 1198
		private static readonly IntPtr NativeMethodInfoPtr_set_styleInitialized_Internal_set_Void_Boolean_0;

		// Token: 0x040004AF RID: 1199
		private static readonly IntPtr NativeMethodInfoPtr_ChangeIMGUIContainerCount_Private_Void_Int32_0;

		// Token: 0x040004B0 RID: 1200
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040004B1 RID: 1201
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteDefaultAction_Protected_Virtual_Void_EventBase_0;

		// Token: 0x040004B2 RID: 1202
		private static readonly IntPtr NativeMethodInfoPtr_GetTooltipRect_Internal_Virtual_New_Rect_0;

		// Token: 0x040004B3 RID: 1203
		private static readonly IntPtr NativeMethodInfoPtr_SetTooltip_Private_Void_TooltipEvent_0;

		// Token: 0x040004B4 RID: 1204
		private static readonly IntPtr NativeMethodInfoPtr_Focus_Public_Virtual_Final_Void_0;

		// Token: 0x040004B5 RID: 1205
		private static readonly IntPtr NativeMethodInfoPtr_SetPanel_Internal_Void_BaseVisualElementPanel_0;

		// Token: 0x040004B6 RID: 1206
		private static readonly IntPtr NativeMethodInfoPtr_WillChangePanel_Private_Void_BaseVisualElementPanel_0;

		// Token: 0x040004B7 RID: 1207
		private static readonly IntPtr NativeMethodInfoPtr_HasChangedPanel_Private_Void_BaseVisualElementPanel_0;

		// Token: 0x040004B8 RID: 1208
		private static readonly IntPtr NativeMethodInfoPtr_SendEvent_Public_Virtual_Final_Void_EventBase_0;

		// Token: 0x040004B9 RID: 1209
		private static readonly IntPtr NativeMethodInfoPtr_SendEvent_Internal_Virtual_Final_Void_EventBase_DispatchMode_0;

		// Token: 0x040004BA RID: 1210
		private static readonly IntPtr NativeMethodInfoPtr_IncrementVersion_Internal_Void_VersionChangeType_0;

		// Token: 0x040004BB RID: 1211
		private static readonly IntPtr NativeMethodInfoPtr_InvokeHierarchyChanged_Internal_Void_HierarchyChangeType_0;

		// Token: 0x040004BC RID: 1212
		private static readonly IntPtr NativeMethodInfoPtr_SetEnabledFromHierarchyPrivate_Private_Boolean_Boolean_0;

		// Token: 0x040004BD RID: 1213
		private static readonly IntPtr NativeMethodInfoPtr_get_isParentEnabledInHierarchy_Private_get_Boolean_0;

		// Token: 0x040004BE RID: 1214
		private static readonly IntPtr NativeMethodInfoPtr_get_enabledInHierarchy_Public_get_Boolean_0;

		// Token: 0x040004BF RID: 1215
		private static readonly IntPtr NativeMethodInfoPtr_get_enabledSelf_Public_get_Boolean_0;

		// Token: 0x040004C0 RID: 1216
		private static readonly IntPtr NativeMethodInfoPtr_set_enabledSelf_Private_set_Void_Boolean_0;

		// Token: 0x040004C1 RID: 1217
		private static readonly IntPtr NativeMethodInfoPtr_SetEnabled_Public_Void_Boolean_0;

		// Token: 0x040004C2 RID: 1218
		private static readonly IntPtr NativeMethodInfoPtr_PropagateEnabledToChildren_Private_Void_Boolean_0;

		// Token: 0x040004C3 RID: 1219
		private static readonly IntPtr NativeMethodInfoPtr_get_visible_Public_get_Boolean_0;

		// Token: 0x040004C4 RID: 1220
		private static readonly IntPtr NativeMethodInfoPtr_set_visible_Public_set_Void_Boolean_0;

		// Token: 0x040004C5 RID: 1221
		private static readonly IntPtr NativeMethodInfoPtr_MarkDirtyRepaint_Public_Void_0;

		// Token: 0x040004C6 RID: 1222
		private static readonly IntPtr NativeMethodInfoPtr_get_generateVisualContent_Public_get_Action_1_MeshGenerationContext_0;

		// Token: 0x040004C7 RID: 1223
		private static readonly IntPtr NativeMethodInfoPtr_set_generateVisualContent_Public_set_Void_Action_1_MeshGenerationContext_0;

		// Token: 0x040004C8 RID: 1224
		private static readonly IntPtr NativeMethodInfoPtr_InvokeGenerateVisualContent_Internal_Void_MeshGenerationContext_0;

		// Token: 0x040004C9 RID: 1225
		private static readonly IntPtr NativeMethodInfoPtr_GetFullHierarchicalViewDataKey_Internal_Void_StringBuilder_0;

		// Token: 0x040004CA RID: 1226
		private static readonly IntPtr NativeMethodInfoPtr_GetFullHierarchicalViewDataKey_Internal_String_0;

		// Token: 0x040004CB RID: 1227
		private static readonly IntPtr NativeMethodInfoPtr_OverwriteFromViewData_Internal_Void_Object_String_0;

		// Token: 0x040004CC RID: 1228
		private static readonly IntPtr NativeMethodInfoPtr_SaveViewData_Internal_Void_0;

		// Token: 0x040004CD RID: 1229
		private static readonly IntPtr NativeMethodInfoPtr_IsViewDataPersitenceSupportedOnChildren_Internal_Boolean_Boolean_0;

		// Token: 0x040004CE RID: 1230
		private static readonly IntPtr NativeMethodInfoPtr_OnViewDataReady_Internal_Void_Boolean_0;

		// Token: 0x040004CF RID: 1231
		private static readonly IntPtr NativeMethodInfoPtr_OnViewDataReady_Internal_Virtual_New_Void_0;

		// Token: 0x040004D0 RID: 1232
		private static readonly IntPtr NativeMethodInfoPtr_ContainsPoint_Public_Virtual_New_Boolean_Vector2_0;

		// Token: 0x040004D1 RID: 1233
		private static readonly IntPtr NativeMethodInfoPtr_get_requireMeasureFunction_Internal_get_Boolean_0;

		// Token: 0x040004D2 RID: 1234
		private static readonly IntPtr NativeMethodInfoPtr_set_requireMeasureFunction_Internal_set_Void_Boolean_0;

		// Token: 0x040004D3 RID: 1235
		private static readonly IntPtr NativeMethodInfoPtr_AssignMeasureFunction_Private_Void_0;

		// Token: 0x040004D4 RID: 1236
		private static readonly IntPtr NativeMethodInfoPtr_RemoveMeasureFunction_Private_Void_0;

		// Token: 0x040004D5 RID: 1237
		private static readonly IntPtr NativeMethodInfoPtr_DoMeasure_FamOrAssem_Virtual_New_Vector2_Single_MeasureMode_Single_MeasureMode_0;

		// Token: 0x040004D6 RID: 1238
		private static readonly IntPtr NativeMethodInfoPtr_Measure_Internal_YogaSize_YogaNode_Single_YogaMeasureMode_Single_YogaMeasureMode_0;

		// Token: 0x040004D7 RID: 1239
		private static readonly IntPtr NativeMethodInfoPtr_FinalizeLayout_Private_Void_0;

		// Token: 0x040004D8 RID: 1240
		private static readonly IntPtr NativeMethodInfoPtr_SetInlineRule_Internal_Void_StyleSheet_StyleRule_0;

		// Token: 0x040004D9 RID: 1241
		private static readonly IntPtr NativeMethodInfoPtr_SetComputedStyle_Internal_Void_byref_ComputedStyle_0;

		// Token: 0x040004DA RID: 1242
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040004DB RID: 1243
		private static readonly IntPtr NativeMethodInfoPtr_GetClassesForIteration_Internal_List_1_String_0;

		// Token: 0x040004DC RID: 1244
		private static readonly IntPtr NativeMethodInfoPtr_AddToClassList_Public_Void_String_0;

		// Token: 0x040004DD RID: 1245
		private static readonly IntPtr NativeMethodInfoPtr_RemoveFromClassList_Public_Void_String_0;

		// Token: 0x040004DE RID: 1246
		private static readonly IntPtr NativeMethodInfoPtr_EnableInClassList_Public_Void_String_Boolean_0;

		// Token: 0x040004DF RID: 1247
		private static readonly IntPtr NativeMethodInfoPtr_ClassListContains_Public_Boolean_String_0;

		// Token: 0x040004E0 RID: 1248
		private static readonly IntPtr NativeMethodInfoPtr_GetProperty_Internal_Object_PropertyName_0;

		// Token: 0x040004E1 RID: 1249
		private static readonly IntPtr NativeMethodInfoPtr_SetProperty_Internal_Void_PropertyName_Object_0;

		// Token: 0x040004E2 RID: 1250
		private static readonly IntPtr NativeMethodInfoPtr_HasProperty_Internal_Boolean_PropertyName_0;

		// Token: 0x040004E3 RID: 1251
		private static readonly IntPtr NativeMethodInfoPtr_TryGetPropertyInternal_Private_Boolean_PropertyName_byref_Object_0;

		// Token: 0x040004E4 RID: 1252
		private static readonly IntPtr NativeMethodInfoPtr_CheckUserKeyArgument_Private_Static_Void_PropertyName_0;

		// Token: 0x040004E5 RID: 1253
		private static readonly IntPtr NativeMethodInfoPtr_SetPropertyInternal_Private_Void_PropertyName_Object_0;

		// Token: 0x040004E6 RID: 1254
		private static readonly IntPtr NativeMethodInfoPtr_UpdateCursorStyle_Private_Void_Int64_0;

		// Token: 0x040004E7 RID: 1255
		private static readonly IntPtr NativeMethodInfoPtr_get_subRenderTargetMode_Internal_get_RenderTargetMode_0;

		// Token: 0x040004E8 RID: 1256
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultMaterial_Internal_get_Material_0;

		// Token: 0x040004E9 RID: 1257
		private static readonly IntPtr NativeMethodInfoPtr_GetAnimationSystem_Private_VisualElementAnimationSystem_0;

		// Token: 0x040004EA RID: 1258
		private static readonly IntPtr NativeMethodInfoPtr_RegisterAnimation_Internal_Void_IValueAnimationUpdate_0;

		// Token: 0x040004EB RID: 1259
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterAnimation_Internal_Void_IValueAnimationUpdate_0;

		// Token: 0x040004EC RID: 1260
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterRunningAnimations_Private_Void_0;

		// Token: 0x040004ED RID: 1261
		private static readonly IntPtr NativeMethodInfoPtr_RegisterRunningAnimations_Private_Void_0;

		// Token: 0x040004EE RID: 1262
		private static readonly IntPtr NativeMethodInfoPtr_StartAnimation_Private_Static_ValueAnimation_1_T_ValueAnimation_1_T_Func_2_VisualElement_T_T_Int32_Action_2_VisualElement_T_0;

		// Token: 0x040004EF RID: 1263
		private static readonly IntPtr NativeMethodInfoPtr_AssignStyleValues_Private_Static_Void_VisualElement_StyleValues_0;

		// Token: 0x040004F0 RID: 1264
		private static readonly IntPtr NativeMethodInfoPtr_ReadCurrentValues_Private_StyleValues_VisualElement_StyleValues_0;

		// Token: 0x040004F1 RID: 1265
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_Experimental_ITransitionAnimations_Start_Private_Virtual_Final_New_ValueAnimation_1_StyleValues_StyleValues_Int32_0;

		// Token: 0x040004F2 RID: 1266
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_ValueAnimation_1_StyleValues_Func_2_VisualElement_StyleValues_StyleValues_Int32_0;

		// Token: 0x040004F3 RID: 1267
		private static readonly IntPtr NativeMethodInfoPtr_get_experimental_Public_get_IExperimentalFeatures_0;

		// Token: 0x040004F4 RID: 1268
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IExperimentalFeatures_get_animation_Private_Virtual_Final_New_get_ITransitionAnimations_0;

		// Token: 0x040004F5 RID: 1269
		private static readonly IntPtr NativeMethodInfoPtr_get_hierarchy_Public_get_Hierarchy_0;

		// Token: 0x040004F6 RID: 1270
		private static readonly IntPtr NativeMethodInfoPtr_set_hierarchy_Private_set_Void_Hierarchy_0;

		// Token: 0x040004F7 RID: 1271
		private static readonly IntPtr NativeMethodInfoPtr_get_isRootVisualContainer_Internal_get_Boolean_0;

		// Token: 0x040004F8 RID: 1272
		private static readonly IntPtr NativeMethodInfoPtr_set_isRootVisualContainer_Internal_set_Void_Boolean_0;

		// Token: 0x040004F9 RID: 1273
		private static readonly IntPtr NativeMethodInfoPtr_get_disableClipping_Internal_get_Boolean_0;

		// Token: 0x040004FA RID: 1274
		private static readonly IntPtr NativeMethodInfoPtr_set_disableClipping_Internal_set_Void_Boolean_0;

		// Token: 0x040004FB RID: 1275
		private static readonly IntPtr NativeMethodInfoPtr_ShouldClip_Internal_Boolean_0;

		// Token: 0x040004FC RID: 1276
		private static readonly IntPtr NativeMethodInfoPtr_get_parent_Public_get_VisualElement_0;

		// Token: 0x040004FD RID: 1277
		private static readonly IntPtr NativeMethodInfoPtr_get_elementPanel_Internal_get_BaseVisualElementPanel_0;

		// Token: 0x040004FE RID: 1278
		private static readonly IntPtr NativeMethodInfoPtr_set_elementPanel_Private_set_Void_BaseVisualElementPanel_0;

		// Token: 0x040004FF RID: 1279
		private static readonly IntPtr NativeMethodInfoPtr_get_panel_Public_get_IPanel_0;

		// Token: 0x04000500 RID: 1280
		private static readonly IntPtr NativeMethodInfoPtr_get_contentContainer_Public_Virtual_New_get_VisualElement_0;

		// Token: 0x04000501 RID: 1281
		private static readonly IntPtr NativeMethodInfoPtr_set_visualTreeAssetSource_Internal_set_Void_VisualTreeAsset_0;

		// Token: 0x04000502 RID: 1282
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Void_VisualElement_0;

		// Token: 0x04000503 RID: 1283
		private static readonly IntPtr NativeMethodInfoPtr_Insert_Public_Void_Int32_VisualElement_0;

		// Token: 0x04000504 RID: 1284
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x04000505 RID: 1285
		private static readonly IntPtr NativeMethodInfoPtr_ElementAt_Public_VisualElement_Int32_0;

		// Token: 0x04000506 RID: 1286
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_VisualElement_Int32_0;

		// Token: 0x04000507 RID: 1287
		private static readonly IntPtr NativeMethodInfoPtr_get_childCount_Public_get_Int32_0;

		// Token: 0x04000508 RID: 1288
		private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Public_Int32_VisualElement_0;

		// Token: 0x04000509 RID: 1289
		private static readonly IntPtr NativeMethodInfoPtr_ElementAtTreePath_Internal_VisualElement_List_1_Int32_0;

		// Token: 0x0400050A RID: 1290
		private static readonly IntPtr NativeMethodInfoPtr_FindElementInTree_Internal_Boolean_VisualElement_List_1_Int32_0;

		// Token: 0x0400050B RID: 1291
		private static readonly IntPtr NativeMethodInfoPtr_BringToFront_Public_Void_0;

		// Token: 0x0400050C RID: 1292
		private static readonly IntPtr NativeMethodInfoPtr_SendToBack_Public_Void_0;

		// Token: 0x0400050D RID: 1293
		private static readonly IntPtr NativeMethodInfoPtr_PlaceBehind_Public_Void_VisualElement_0;

		// Token: 0x0400050E RID: 1294
		private static readonly IntPtr NativeMethodInfoPtr_RemoveFromHierarchy_Public_Void_0;

		// Token: 0x0400050F RID: 1295
		private static readonly IntPtr NativeMethodInfoPtr_GetFirstOfType_Public_T_0;

		// Token: 0x04000510 RID: 1296
		private static readonly IntPtr NativeMethodInfoPtr_GetFirstAncestorOfType_Public_T_0;

		// Token: 0x04000511 RID: 1297
		private static readonly IntPtr NativeMethodInfoPtr_Contains_Public_Boolean_VisualElement_0;

		// Token: 0x04000512 RID: 1298
		private static readonly IntPtr NativeMethodInfoPtr_GatherAllChildren_Private_Void_List_1_VisualElement_0;

		// Token: 0x04000513 RID: 1299
		private static readonly IntPtr NativeMethodInfoPtr_FindCommonAncestor_Public_VisualElement_VisualElement_0;

		// Token: 0x04000514 RID: 1300
		private static readonly IntPtr NativeMethodInfoPtr_GetRoot_Internal_VisualElement_0;

		// Token: 0x04000515 RID: 1301
		private static readonly IntPtr NativeMethodInfoPtr_GetRootVisualContainer_Internal_VisualElement_0;

		// Token: 0x04000516 RID: 1302
		private static readonly IntPtr NativeMethodInfoPtr_GetNextElementDepthFirst_Internal_VisualElement_0;

		// Token: 0x04000517 RID: 1303
		private static readonly IntPtr NativeMethodInfoPtr_GetPreviousElementDepthFirst_Internal_VisualElement_0;

		// Token: 0x04000518 RID: 1304
		private static readonly IntPtr NativeMethodInfoPtr_RetargetElement_Internal_VisualElement_VisualElement_0;

		// Token: 0x04000519 RID: 1305
		private static readonly IntPtr NativeMethodInfoPtr_get_positionWithLayout_Private_get_Vector3_0;

		// Token: 0x0400051A RID: 1306
		private static readonly IntPtr NativeMethodInfoPtr_GetPivotedMatrixWithLayout_Internal_Void_byref_Matrix4x4_0;

		// Token: 0x0400051B RID: 1307
		private static readonly IntPtr NativeMethodInfoPtr_get_hasDefaultRotationAndScale_Internal_get_Boolean_0;

		// Token: 0x0400051C RID: 1308
		private static readonly IntPtr NativeMethodInfoPtr_Min_Internal_Static_Single_Single_Single_Single_Single_0;

		// Token: 0x0400051D RID: 1309
		private static readonly IntPtr NativeMethodInfoPtr_Max_Internal_Static_Single_Single_Single_Single_Single_0;

		// Token: 0x0400051E RID: 1310
		private static readonly IntPtr NativeMethodInfoPtr_TransformAlignedRectToParentSpace_Private_Void_byref_Rect_0;

		// Token: 0x0400051F RID: 1311
		private static readonly IntPtr NativeMethodInfoPtr_CalculateConservativeRect_Internal_Static_Rect_byref_Matrix4x4_Rect_0;

		// Token: 0x04000520 RID: 1312
		private static readonly IntPtr NativeMethodInfoPtr_TransformAlignedRect_Internal_Static_Void_byref_Matrix4x4_byref_Rect_0;

		// Token: 0x04000521 RID: 1313
		private static readonly IntPtr NativeMethodInfoPtr_OrderMinMaxRect_Internal_Static_Void_byref_Rect_0;

		// Token: 0x04000522 RID: 1314
		private static readonly IntPtr NativeMethodInfoPtr_MultiplyMatrix44Point2_Internal_Static_Vector2_byref_Matrix4x4_Vector2_0;

		// Token: 0x04000523 RID: 1315
		private static readonly IntPtr NativeMethodInfoPtr_MultiplyVector2_Internal_Static_Vector2_byref_Matrix4x4_Vector2_0;

		// Token: 0x04000524 RID: 1316
		private static readonly IntPtr NativeMethodInfoPtr_MultiplyMatrix34_Internal_Static_Void_byref_Matrix4x4_byref_Matrix4x4_byref_Matrix4x4_0;

		// Token: 0x04000525 RID: 1317
		private static readonly IntPtr NativeMethodInfoPtr_TranslateMatrix34_Private_Static_Void_byref_Matrix4x4_Vector3_byref_Matrix4x4_0;

		// Token: 0x04000526 RID: 1318
		private static readonly IntPtr NativeMethodInfoPtr_TranslateMatrix34InPlace_Private_Static_Void_byref_Matrix4x4_Vector3_0;

		// Token: 0x04000527 RID: 1319
		private static readonly IntPtr NativeMethodInfoPtr_get_schedule_Public_get_IVisualElementScheduler_0;

		// Token: 0x04000528 RID: 1320
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IVisualElementScheduler_Execute_Private_Virtual_Final_New_IVisualElementScheduledItem_Action_1_TimerState_0;

		// Token: 0x04000529 RID: 1321
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IVisualElementScheduler_Execute_Private_Virtual_Final_New_IVisualElementScheduledItem_Action_0;

		// Token: 0x0400052A RID: 1322
		private static readonly IntPtr NativeMethodInfoPtr_get_style_Public_get_IStyle_0;

		// Token: 0x0400052B RID: 1323
		private static readonly IntPtr NativeMethodInfoPtr_get_customStyle_Public_get_ICustomStyle_0;

		// Token: 0x0400052C RID: 1324
		private static readonly IntPtr NativeMethodInfoPtr_get_styleSheets_Public_get_VisualElementStyleSheetSet_0;

		// Token: 0x0400052D RID: 1325
		private static readonly IntPtr NativeMethodInfoPtr_AddStyleSheetPath_Internal_Void_String_0;

		// Token: 0x0400052E RID: 1326
		private static readonly IntPtr NativeMethodInfoPtr_ResolveLengthValue_Private_StyleFloat_Length_Boolean_0;

		// Token: 0x0400052F RID: 1327
		private static readonly IntPtr NativeMethodInfoPtr_ResolveTranslate_Private_Vector3_0;

		// Token: 0x04000530 RID: 1328
		private static readonly IntPtr NativeMethodInfoPtr_ResolveTransformOrigin_Private_Vector3_0;

		// Token: 0x04000531 RID: 1329
		private static readonly IntPtr NativeMethodInfoPtr_ResolveRotation_Private_Quaternion_0;

		// Token: 0x04000532 RID: 1330
		private static readonly IntPtr NativeMethodInfoPtr_ResolveScale_Private_Vector3_0;

		// Token: 0x04000533 RID: 1331
		private static readonly IntPtr NativeMethodInfoPtr_get_tooltip_Public_get_String_0;

		// Token: 0x04000534 RID: 1332
		private static readonly IntPtr NativeMethodInfoPtr_set_tooltip_Public_set_Void_String_0;

		// Token: 0x04000535 RID: 1333
		private static readonly IntPtr NativeMethodInfoPtr_get_typeData_Private_get_TypeData_0;

		// Token: 0x04000536 RID: 1334
		private static readonly IntPtr NativeMethodInfoPtr_get_resolvedStyle_Public_get_IResolvedStyle_0;

		// Token: 0x04000537 RID: 1335
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_backgroundColor_Private_Virtual_Final_New_get_Color_0;

		// Token: 0x04000538 RID: 1336
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_borderBottomColor_Private_Virtual_Final_New_get_Color_0;

		// Token: 0x04000539 RID: 1337
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_borderBottomLeftRadius_Private_Virtual_Final_New_get_Single_0;

		// Token: 0x0400053A RID: 1338
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_borderBottomRightRadius_Private_Virtual_Final_New_get_Single_0;

		// Token: 0x0400053B RID: 1339
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_borderBottomWidth_Private_Virtual_Final_New_get_Single_0;

		// Token: 0x0400053C RID: 1340
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_borderLeftColor_Private_Virtual_Final_New_get_Color_0;

		// Token: 0x0400053D RID: 1341
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_borderLeftWidth_Private_Virtual_Final_New_get_Single_0;

		// Token: 0x0400053E RID: 1342
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_borderRightColor_Private_Virtual_Final_New_get_Color_0;

		// Token: 0x0400053F RID: 1343
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_borderRightWidth_Private_Virtual_Final_New_get_Single_0;

		// Token: 0x04000540 RID: 1344
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_borderTopColor_Private_Virtual_Final_New_get_Color_0;

		// Token: 0x04000541 RID: 1345
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_borderTopLeftRadius_Private_Virtual_Final_New_get_Single_0;

		// Token: 0x04000542 RID: 1346
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_borderTopRightRadius_Private_Virtual_Final_New_get_Single_0;

		// Token: 0x04000543 RID: 1347
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_borderTopWidth_Private_Virtual_Final_New_get_Single_0;

		// Token: 0x04000544 RID: 1348
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_bottom_Private_Virtual_Final_New_get_Single_0;

		// Token: 0x04000545 RID: 1349
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_color_Private_Virtual_Final_New_get_Color_0;

		// Token: 0x04000546 RID: 1350
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_display_Private_Virtual_Final_New_get_DisplayStyle_0;

		// Token: 0x04000547 RID: 1351
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_flexDirection_Private_Virtual_Final_New_get_FlexDirection_0;

		// Token: 0x04000548 RID: 1352
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_flexGrow_Private_Virtual_Final_New_get_Single_0;

		// Token: 0x04000549 RID: 1353
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_flexShrink_Private_Virtual_Final_New_get_Single_0;

		// Token: 0x0400054A RID: 1354
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_height_Private_Virtual_Final_New_get_Single_0;

		// Token: 0x0400054B RID: 1355
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_left_Private_Virtual_Final_New_get_Single_0;

		// Token: 0x0400054C RID: 1356
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_marginBottom_Private_Virtual_Final_New_get_Single_0;

		// Token: 0x0400054D RID: 1357
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_marginLeft_Private_Virtual_Final_New_get_Single_0;

		// Token: 0x0400054E RID: 1358
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_marginRight_Private_Virtual_Final_New_get_Single_0;

		// Token: 0x0400054F RID: 1359
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_marginTop_Private_Virtual_Final_New_get_Single_0;

		// Token: 0x04000550 RID: 1360
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_minHeight_Private_Virtual_Final_New_get_StyleFloat_0;

		// Token: 0x04000551 RID: 1361
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_minWidth_Private_Virtual_Final_New_get_StyleFloat_0;

		// Token: 0x04000552 RID: 1362
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_opacity_Private_Virtual_Final_New_get_Single_0;

		// Token: 0x04000553 RID: 1363
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_paddingBottom_Private_Virtual_Final_New_get_Single_0;

		// Token: 0x04000554 RID: 1364
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_paddingLeft_Private_Virtual_Final_New_get_Single_0;

		// Token: 0x04000555 RID: 1365
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_paddingRight_Private_Virtual_Final_New_get_Single_0;

		// Token: 0x04000556 RID: 1366
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_paddingTop_Private_Virtual_Final_New_get_Single_0;

		// Token: 0x04000557 RID: 1367
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_right_Private_Virtual_Final_New_get_Single_0;

		// Token: 0x04000558 RID: 1368
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_scale_Private_Virtual_Final_New_get_Scale_0;

		// Token: 0x04000559 RID: 1369
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_top_Private_Virtual_Final_New_get_Single_0;

		// Token: 0x0400055A RID: 1370
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_transformOrigin_Private_Virtual_Final_New_get_Vector3_0;

		// Token: 0x0400055B RID: 1371
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_translate_Private_Virtual_Final_New_get_Vector3_0;

		// Token: 0x0400055C RID: 1372
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_unityBackgroundImageTintColor_Private_Virtual_Final_New_get_Color_0;

		// Token: 0x0400055D RID: 1373
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_unitySliceLeft_Private_Virtual_Final_New_get_Int32_0;

		// Token: 0x0400055E RID: 1374
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_unitySliceRight_Private_Virtual_Final_New_get_Int32_0;

		// Token: 0x0400055F RID: 1375
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_unityTextOutlineColor_Private_Virtual_Final_New_get_Color_0;

		// Token: 0x04000560 RID: 1376
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_unityTextOutlineWidth_Private_Virtual_Final_New_get_Single_0;

		// Token: 0x04000561 RID: 1377
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_visibility_Private_Virtual_Final_New_get_Visibility_0;

		// Token: 0x04000562 RID: 1378
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_whiteSpace_Private_Virtual_Final_New_get_WhiteSpace_0;

		// Token: 0x04000563 RID: 1379
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IResolvedStyle_get_width_Private_Virtual_Final_New_get_Single_0;

		// Token: 0x04000564 RID: 1380
		private static readonly IntPtr NativeMethodInfoPtr__AssignMeasureFunction_b__254_0_Private_YogaSize_YogaNode_Single_YogaMeasureMode_Single_YogaMeasureMode_0;

		// Token: 0x0200007F RID: 127
		public class UxmlFactory : UxmlFactory<VisualElement, VisualElement.UxmlTraits>
		{
			// Token: 0x06000748 RID: 1864 RVA: 0x0002532C File Offset: 0x0002352C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 625652, RefRangeEnd = 625653, XrefRangeStart = 625649, XrefRangeEnd = 625652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlFactory()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualElement.UxmlFactory>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000749 RID: 1865 RVA: 0x00025377 File Offset: 0x00023577
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlFactory()
			{
				Il2CppClassPointerStore<VisualElement.UxmlFactory>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "UxmlFactory");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualElement.UxmlFactory>.NativeClassPtr);
				VisualElement.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.UxmlFactory>.NativeClassPtr, 100664212);
			}

			// Token: 0x0600074A RID: 1866 RVA: 0x000253AB File Offset: 0x000235AB
			public UxmlFactory(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000565 RID: 1381
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000080 RID: 128
		public class UxmlTraits : UnityEngine.UIElements.UxmlTraits
		{
			// Token: 0x1700026E RID: 622
			// (get) Token: 0x0600074B RID: 1867 RVA: 0x000253B4 File Offset: 0x000235B4
			public unsafe UxmlIntAttributeDescription focusIndex
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.UxmlTraits.NativeMethodInfoPtr_get_focusIndex_Protected_get_UxmlIntAttributeDescription_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<UxmlIntAttributeDescription>(intPtr3) : null;
				}
			}

			// Token: 0x1700026F RID: 623
			// (get) Token: 0x0600074C RID: 1868 RVA: 0x0002540C File Offset: 0x0002360C
			public unsafe UxmlBoolAttributeDescription focusable
			{
				[CallerCount(2)]
				[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.UxmlTraits.NativeMethodInfoPtr_get_focusable_Protected_get_UxmlBoolAttributeDescription_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<UxmlBoolAttributeDescription>(intPtr3) : null;
				}
			}

			// Token: 0x0600074D RID: 1869 RVA: 0x00025464 File Offset: 0x00023664
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 625688, RefRangeEnd = 625695, XrefRangeStart = 625653, XrefRangeEnd = 625688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VisualElement.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600074E RID: 1870 RVA: 0x00025500 File Offset: 0x00023700
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 625822, RefRangeEnd = 625831, XrefRangeStart = 625695, XrefRangeEnd = 625822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlTraits()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualElement.UxmlTraits>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600074F RID: 1871 RVA: 0x0002554C File Offset: 0x0002374C
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlTraits()
			{
				Il2CppClassPointerStore<VisualElement.UxmlTraits>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "UxmlTraits");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualElement.UxmlTraits>.NativeClassPtr);
				VisualElement.UxmlTraits.NativeFieldInfoPtr_m_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement.UxmlTraits>.NativeClassPtr, "m_Name");
				VisualElement.UxmlTraits.NativeFieldInfoPtr_m_ViewDataKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement.UxmlTraits>.NativeClassPtr, "m_ViewDataKey");
				VisualElement.UxmlTraits.NativeFieldInfoPtr_m_PickingMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement.UxmlTraits>.NativeClassPtr, "m_PickingMode");
				VisualElement.UxmlTraits.NativeFieldInfoPtr_m_Tooltip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement.UxmlTraits>.NativeClassPtr, "m_Tooltip");
				VisualElement.UxmlTraits.NativeFieldInfoPtr_m_UsageHints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement.UxmlTraits>.NativeClassPtr, "m_UsageHints");
				VisualElement.UxmlTraits.NativeFieldInfoPtr_field_Private_UxmlIntAttributeDescription_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement.UxmlTraits>.NativeClassPtr, "<focusIndex>k__BackingField");
				VisualElement.UxmlTraits.NativeFieldInfoPtr_m_TabIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement.UxmlTraits>.NativeClassPtr, "m_TabIndex");
				VisualElement.UxmlTraits.NativeFieldInfoPtr_field_Private_UxmlBoolAttributeDescription_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement.UxmlTraits>.NativeClassPtr, "<focusable>k__BackingField");
				VisualElement.UxmlTraits.NativeFieldInfoPtr_m_Class = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement.UxmlTraits>.NativeClassPtr, "m_Class");
				VisualElement.UxmlTraits.NativeFieldInfoPtr_m_ContentContainer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement.UxmlTraits>.NativeClassPtr, "m_ContentContainer");
				VisualElement.UxmlTraits.NativeFieldInfoPtr_m_Style = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement.UxmlTraits>.NativeClassPtr, "m_Style");
				VisualElement.UxmlTraits.NativeMethodInfoPtr_get_focusIndex_Protected_get_UxmlIntAttributeDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.UxmlTraits>.NativeClassPtr, 100664213);
				VisualElement.UxmlTraits.NativeMethodInfoPtr_get_focusable_Protected_get_UxmlBoolAttributeDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.UxmlTraits>.NativeClassPtr, 100664214);
				VisualElement.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.UxmlTraits>.NativeClassPtr, 100664215);
				VisualElement.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.UxmlTraits>.NativeClassPtr, 100664216);
			}

			// Token: 0x06000750 RID: 1872 RVA: 0x000256A3 File Offset: 0x000238A3
			public UxmlTraits(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000263 RID: 611
			// (get) Token: 0x06000751 RID: 1873 RVA: 0x000256AC File Offset: 0x000238AC
			// (set) Token: 0x06000752 RID: 1874 RVA: 0x000256E0 File Offset: 0x000238E0
			public unsafe UxmlStringAttributeDescription m_Name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.UxmlTraits.NativeFieldInfoPtr_m_Name);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlStringAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.UxmlTraits.NativeFieldInfoPtr_m_Name), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000264 RID: 612
			// (get) Token: 0x06000753 RID: 1875 RVA: 0x00025708 File Offset: 0x00023908
			// (set) Token: 0x06000754 RID: 1876 RVA: 0x0002573C File Offset: 0x0002393C
			public unsafe UxmlStringAttributeDescription m_ViewDataKey
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.UxmlTraits.NativeFieldInfoPtr_m_ViewDataKey);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlStringAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.UxmlTraits.NativeFieldInfoPtr_m_ViewDataKey), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000265 RID: 613
			// (get) Token: 0x06000755 RID: 1877 RVA: 0x00025764 File Offset: 0x00023964
			// (set) Token: 0x06000756 RID: 1878 RVA: 0x00025798 File Offset: 0x00023998
			public unsafe UxmlEnumAttributeDescription<PickingMode> m_PickingMode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.UxmlTraits.NativeFieldInfoPtr_m_PickingMode);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlEnumAttributeDescription<PickingMode>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.UxmlTraits.NativeFieldInfoPtr_m_PickingMode), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000266 RID: 614
			// (get) Token: 0x06000757 RID: 1879 RVA: 0x000257C0 File Offset: 0x000239C0
			// (set) Token: 0x06000758 RID: 1880 RVA: 0x000257F4 File Offset: 0x000239F4
			public unsafe UxmlStringAttributeDescription m_Tooltip
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.UxmlTraits.NativeFieldInfoPtr_m_Tooltip);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlStringAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.UxmlTraits.NativeFieldInfoPtr_m_Tooltip), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000267 RID: 615
			// (get) Token: 0x06000759 RID: 1881 RVA: 0x0002581C File Offset: 0x00023A1C
			// (set) Token: 0x0600075A RID: 1882 RVA: 0x00025850 File Offset: 0x00023A50
			public unsafe UxmlEnumAttributeDescription<UsageHints> m_UsageHints
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.UxmlTraits.NativeFieldInfoPtr_m_UsageHints);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlEnumAttributeDescription<UsageHints>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.UxmlTraits.NativeFieldInfoPtr_m_UsageHints), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000268 RID: 616
			// (get) Token: 0x0600075B RID: 1883 RVA: 0x00025878 File Offset: 0x00023A78
			// (set) Token: 0x0600075C RID: 1884 RVA: 0x000258AC File Offset: 0x00023AAC
			public unsafe UxmlIntAttributeDescription field_Private_UxmlIntAttributeDescription_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.UxmlTraits.NativeFieldInfoPtr_field_Private_UxmlIntAttributeDescription_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlIntAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.UxmlTraits.NativeFieldInfoPtr_field_Private_UxmlIntAttributeDescription_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000269 RID: 617
			// (get) Token: 0x0600075D RID: 1885 RVA: 0x000258D4 File Offset: 0x00023AD4
			// (set) Token: 0x0600075E RID: 1886 RVA: 0x00025908 File Offset: 0x00023B08
			public unsafe UxmlIntAttributeDescription m_TabIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.UxmlTraits.NativeFieldInfoPtr_m_TabIndex);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlIntAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.UxmlTraits.NativeFieldInfoPtr_m_TabIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700026A RID: 618
			// (get) Token: 0x0600075F RID: 1887 RVA: 0x00025930 File Offset: 0x00023B30
			// (set) Token: 0x06000760 RID: 1888 RVA: 0x00025964 File Offset: 0x00023B64
			public unsafe UxmlBoolAttributeDescription field_Private_UxmlBoolAttributeDescription_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.UxmlTraits.NativeFieldInfoPtr_field_Private_UxmlBoolAttributeDescription_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlBoolAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.UxmlTraits.NativeFieldInfoPtr_field_Private_UxmlBoolAttributeDescription_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700026B RID: 619
			// (get) Token: 0x06000761 RID: 1889 RVA: 0x0002598C File Offset: 0x00023B8C
			// (set) Token: 0x06000762 RID: 1890 RVA: 0x000259C0 File Offset: 0x00023BC0
			public unsafe UxmlStringAttributeDescription m_Class
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.UxmlTraits.NativeFieldInfoPtr_m_Class);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlStringAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.UxmlTraits.NativeFieldInfoPtr_m_Class), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700026C RID: 620
			// (get) Token: 0x06000763 RID: 1891 RVA: 0x000259E8 File Offset: 0x00023BE8
			// (set) Token: 0x06000764 RID: 1892 RVA: 0x00025A1C File Offset: 0x00023C1C
			public unsafe UxmlStringAttributeDescription m_ContentContainer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.UxmlTraits.NativeFieldInfoPtr_m_ContentContainer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlStringAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.UxmlTraits.NativeFieldInfoPtr_m_ContentContainer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700026D RID: 621
			// (get) Token: 0x06000765 RID: 1893 RVA: 0x00025A44 File Offset: 0x00023C44
			// (set) Token: 0x06000766 RID: 1894 RVA: 0x00025A78 File Offset: 0x00023C78
			public unsafe UxmlStringAttributeDescription m_Style
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.UxmlTraits.NativeFieldInfoPtr_m_Style);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlStringAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.UxmlTraits.NativeFieldInfoPtr_m_Style), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000566 RID: 1382
			private static readonly IntPtr NativeFieldInfoPtr_m_Name;

			// Token: 0x04000567 RID: 1383
			private static readonly IntPtr NativeFieldInfoPtr_m_ViewDataKey;

			// Token: 0x04000568 RID: 1384
			private static readonly IntPtr NativeFieldInfoPtr_m_PickingMode;

			// Token: 0x04000569 RID: 1385
			private static readonly IntPtr NativeFieldInfoPtr_m_Tooltip;

			// Token: 0x0400056A RID: 1386
			private static readonly IntPtr NativeFieldInfoPtr_m_UsageHints;

			// Token: 0x0400056B RID: 1387
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_UxmlIntAttributeDescription_0;

			// Token: 0x0400056C RID: 1388
			private static readonly IntPtr NativeFieldInfoPtr_m_TabIndex;

			// Token: 0x0400056D RID: 1389
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_UxmlBoolAttributeDescription_0;

			// Token: 0x0400056E RID: 1390
			private static readonly IntPtr NativeFieldInfoPtr_m_Class;

			// Token: 0x0400056F RID: 1391
			private static readonly IntPtr NativeFieldInfoPtr_m_ContentContainer;

			// Token: 0x04000570 RID: 1392
			private static readonly IntPtr NativeFieldInfoPtr_m_Style;

			// Token: 0x04000571 RID: 1393
			private static readonly IntPtr NativeMethodInfoPtr_get_focusIndex_Protected_get_UxmlIntAttributeDescription_0;

			// Token: 0x04000572 RID: 1394
			private static readonly IntPtr NativeMethodInfoPtr_get_focusable_Protected_get_UxmlBoolAttributeDescription_0;

			// Token: 0x04000573 RID: 1395
			private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0;

			// Token: 0x04000574 RID: 1396
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x02000081 RID: 129
			public sealed class <get_uxmlChildElementsDescription>d__18
			{
			}
		}

		// Token: 0x02000082 RID: 130
		public enum MeasureMode
		{
			// Token: 0x04000576 RID: 1398
			Undefined,
			// Token: 0x04000577 RID: 1399
			Exactly,
			// Token: 0x04000578 RID: 1400
			AtMost
		}

		// Token: 0x02000083 RID: 131
		public enum RenderTargetMode
		{
			// Token: 0x0400057A RID: 1402
			None,
			// Token: 0x0400057B RID: 1403
			NoColorConversion,
			// Token: 0x0400057C RID: 1404
			LinearToGamma,
			// Token: 0x0400057D RID: 1405
			GammaToLinear
		}

		// Token: 0x02000084 RID: 132
		public sealed class Hierarchy : ValueType
		{
			// Token: 0x17000272 RID: 626
			// (get) Token: 0x06000767 RID: 1895 RVA: 0x00025AA0 File Offset: 0x00023CA0
			public unsafe VisualElement parent
			{
				[CallerCount(76)]
				[CachedScanResults(RefRangeStart = 625831, RefRangeEnd = 625907, XrefRangeStart = 625831, XrefRangeEnd = 625831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.Hierarchy.NativeMethodInfoPtr_get_parent_Public_get_VisualElement_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
				}
			}

			// Token: 0x06000768 RID: 1896 RVA: 0x00025AFC File Offset: 0x00023CFC
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 71319, RefRangeEnd = 71322, XrefRangeStart = 71319, XrefRangeEnd = 71322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Hierarchy(VisualElement element)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualElement.Hierarchy>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.Hierarchy.NativeMethodInfoPtr__ctor_Internal_Void_VisualElement_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000769 RID: 1897 RVA: 0x00025B64 File Offset: 0x00023D64
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 625917, RefRangeEnd = 625937, XrefRangeStart = 625907, XrefRangeEnd = 625917, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Add(VisualElement child)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(child);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.Hierarchy.NativeMethodInfoPtr_Add_Public_Void_VisualElement_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600076A RID: 1898 RVA: 0x00025BC4 File Offset: 0x00023DC4
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 625959, RefRangeEnd = 625962, XrefRangeStart = 625937, XrefRangeEnd = 625959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Insert(int index, VisualElement child)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(child);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.Hierarchy.NativeMethodInfoPtr_Insert_Public_Void_Int32_VisualElement_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600076B RID: 1899 RVA: 0x00025C38 File Offset: 0x00023E38
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 625962, XrefRangeEnd = 625981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Remove(VisualElement child)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(child);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.Hierarchy.NativeMethodInfoPtr_Remove_Public_Void_VisualElement_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600076C RID: 1900 RVA: 0x00025C98 File Offset: 0x00023E98
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 625993, RefRangeEnd = 625996, XrefRangeStart = 625981, XrefRangeEnd = 625993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void RemoveAt(int index)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.Hierarchy.NativeMethodInfoPtr_RemoveAt_Public_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600076D RID: 1901 RVA: 0x00025CF4 File Offset: 0x00023EF4
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 626026, RefRangeEnd = 626027, XrefRangeStart = 625996, XrefRangeEnd = 626026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Clear()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.Hierarchy.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600076E RID: 1902 RVA: 0x00025D3C File Offset: 0x00023F3C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 626034, RefRangeEnd = 626035, XrefRangeStart = 626027, XrefRangeEnd = 626034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void BringToFront(VisualElement child)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(child);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.Hierarchy.NativeMethodInfoPtr_BringToFront_Internal_Void_VisualElement_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600076F RID: 1903 RVA: 0x00025D9C File Offset: 0x00023F9C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626035, XrefRangeEnd = 626040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SendToBack(VisualElement child)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(child);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.Hierarchy.NativeMethodInfoPtr_SendToBack_Internal_Void_VisualElement_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000770 RID: 1904 RVA: 0x00025DFC File Offset: 0x00023FFC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 626047, RefRangeEnd = 626048, XrefRangeStart = 626040, XrefRangeEnd = 626047, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void PlaceBehind(VisualElement child, VisualElement over)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(child);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(over);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.Hierarchy.NativeMethodInfoPtr_PlaceBehind_Internal_Void_VisualElement_VisualElement_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000771 RID: 1905 RVA: 0x00025E74 File Offset: 0x00024074
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 626052, RefRangeEnd = 626056, XrefRangeStart = 626048, XrefRangeEnd = 626052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveChildElement(VisualElement child, int currentIndex, int nextIndex)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(child);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref currentIndex;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nextIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.Hierarchy.NativeMethodInfoPtr_MoveChildElement_Private_Void_VisualElement_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000273 RID: 627
			// (get) Token: 0x06000772 RID: 1906 RVA: 0x00025EF8 File Offset: 0x000240F8
			public unsafe int childCount
			{
				[CallerCount(26)]
				[CachedScanResults(RefRangeStart = 626057, RefRangeEnd = 626083, XrefRangeStart = 626056, XrefRangeEnd = 626057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.Hierarchy.NativeMethodInfoPtr_get_childCount_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000274 RID: 628
			public unsafe VisualElement this[int key]
			{
				[CallerCount(27)]
				[CachedScanResults(RefRangeStart = 626087, RefRangeEnd = 626114, XrefRangeStart = 626083, XrefRangeEnd = 626087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref key;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.Hierarchy.NativeMethodInfoPtr_get_Item_Public_get_VisualElement_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
					}
				}
			}

			// Token: 0x06000774 RID: 1908 RVA: 0x00025FC0 File Offset: 0x000241C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626114, XrefRangeEnd = 626118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int IndexOf(VisualElement element)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.Hierarchy.NativeMethodInfoPtr_IndexOf_Public_Int32_VisualElement_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000775 RID: 1909 RVA: 0x0002602C File Offset: 0x0002422C
			[CallerCount(27)]
			[CachedScanResults(RefRangeStart = 626087, RefRangeEnd = 626114, XrefRangeStart = 626087, XrefRangeEnd = 626114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe VisualElement ElementAt(int index)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.Hierarchy.NativeMethodInfoPtr_ElementAt_Public_VisualElement_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
				}
			}

			// Token: 0x06000776 RID: 1910 RVA: 0x0002609C File Offset: 0x0002429C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626118, XrefRangeEnd = 626121, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetParent(VisualElement value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.Hierarchy.NativeMethodInfoPtr_SetParent_Private_Void_VisualElement_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000777 RID: 1911 RVA: 0x000260FC File Offset: 0x000242FC
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 626127, RefRangeEnd = 626129, XrefRangeStart = 626121, XrefRangeEnd = 626127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void PutChildAtIndex(VisualElement child, int index)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(child);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.Hierarchy.NativeMethodInfoPtr_PutChildAtIndex_Private_Void_VisualElement_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000778 RID: 1912 RVA: 0x00026170 File Offset: 0x00024370
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 626134, RefRangeEnd = 626136, XrefRangeStart = 626129, XrefRangeEnd = 626134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void RemoveChildAtIndex(int index)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.Hierarchy.NativeMethodInfoPtr_RemoveChildAtIndex_Private_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000779 RID: 1913 RVA: 0x000261CC File Offset: 0x000243CC
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 626148, RefRangeEnd = 626150, XrefRangeStart = 626136, XrefRangeEnd = 626148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void ReleaseChildList()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.Hierarchy.NativeMethodInfoPtr_ReleaseChildList_Private_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600077A RID: 1914 RVA: 0x00026214 File Offset: 0x00024414
			[CallerCount(0)]
			public unsafe bool Equals(VisualElement.Hierarchy other)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(other));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.Hierarchy.NativeMethodInfoPtr_Equals_Public_Boolean_Hierarchy_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600077B RID: 1915 RVA: 0x00026288 File Offset: 0x00024488
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626150, XrefRangeEnd = 626153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool Equals(Object obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.Hierarchy.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600077C RID: 1916 RVA: 0x000262F4 File Offset: 0x000244F4
			[CallerCount(0)]
			public unsafe override int GetHashCode()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.Hierarchy.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600077D RID: 1917 RVA: 0x0002634C File Offset: 0x0002454C
			[CallerCount(0)]
			public unsafe static bool operator ==(VisualElement.Hierarchy x, VisualElement.Hierarchy y)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(x));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(y));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.Hierarchy.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Hierarchy_Hierarchy_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600077E RID: 1918 RVA: 0x000263C8 File Offset: 0x000245C8
			// Note: this type is marked as 'beforefieldinit'.
			static Hierarchy()
			{
				Il2CppClassPointerStore<VisualElement.Hierarchy>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "Hierarchy");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualElement.Hierarchy>.NativeClassPtr);
				VisualElement.Hierarchy.NativeFieldInfoPtr_k_InvalidHierarchyChangeMsg = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement.Hierarchy>.NativeClassPtr, "k_InvalidHierarchyChangeMsg");
				VisualElement.Hierarchy.NativeFieldInfoPtr_m_Owner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement.Hierarchy>.NativeClassPtr, "m_Owner");
				VisualElement.Hierarchy.NativeMethodInfoPtr_get_parent_Public_get_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.Hierarchy>.NativeClassPtr, 100664217);
				VisualElement.Hierarchy.NativeMethodInfoPtr__ctor_Internal_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.Hierarchy>.NativeClassPtr, 100664218);
				VisualElement.Hierarchy.NativeMethodInfoPtr_Add_Public_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.Hierarchy>.NativeClassPtr, 100664219);
				VisualElement.Hierarchy.NativeMethodInfoPtr_Insert_Public_Void_Int32_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.Hierarchy>.NativeClassPtr, 100664220);
				VisualElement.Hierarchy.NativeMethodInfoPtr_Remove_Public_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.Hierarchy>.NativeClassPtr, 100664221);
				VisualElement.Hierarchy.NativeMethodInfoPtr_RemoveAt_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.Hierarchy>.NativeClassPtr, 100664222);
				VisualElement.Hierarchy.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.Hierarchy>.NativeClassPtr, 100664223);
				VisualElement.Hierarchy.NativeMethodInfoPtr_BringToFront_Internal_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.Hierarchy>.NativeClassPtr, 100664224);
				VisualElement.Hierarchy.NativeMethodInfoPtr_SendToBack_Internal_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.Hierarchy>.NativeClassPtr, 100664225);
				VisualElement.Hierarchy.NativeMethodInfoPtr_PlaceBehind_Internal_Void_VisualElement_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.Hierarchy>.NativeClassPtr, 100664226);
				VisualElement.Hierarchy.NativeMethodInfoPtr_MoveChildElement_Private_Void_VisualElement_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.Hierarchy>.NativeClassPtr, 100664227);
				VisualElement.Hierarchy.NativeMethodInfoPtr_get_childCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.Hierarchy>.NativeClassPtr, 100664228);
				VisualElement.Hierarchy.NativeMethodInfoPtr_get_Item_Public_get_VisualElement_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.Hierarchy>.NativeClassPtr, 100664229);
				VisualElement.Hierarchy.NativeMethodInfoPtr_IndexOf_Public_Int32_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.Hierarchy>.NativeClassPtr, 100664230);
				VisualElement.Hierarchy.NativeMethodInfoPtr_ElementAt_Public_VisualElement_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.Hierarchy>.NativeClassPtr, 100664231);
				VisualElement.Hierarchy.NativeMethodInfoPtr_SetParent_Private_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.Hierarchy>.NativeClassPtr, 100664232);
				VisualElement.Hierarchy.NativeMethodInfoPtr_PutChildAtIndex_Private_Void_VisualElement_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.Hierarchy>.NativeClassPtr, 100664233);
				VisualElement.Hierarchy.NativeMethodInfoPtr_RemoveChildAtIndex_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.Hierarchy>.NativeClassPtr, 100664234);
				VisualElement.Hierarchy.NativeMethodInfoPtr_ReleaseChildList_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.Hierarchy>.NativeClassPtr, 100664235);
				VisualElement.Hierarchy.NativeMethodInfoPtr_Equals_Public_Boolean_Hierarchy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.Hierarchy>.NativeClassPtr, 100664236);
				VisualElement.Hierarchy.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.Hierarchy>.NativeClassPtr, 100664237);
				VisualElement.Hierarchy.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.Hierarchy>.NativeClassPtr, 100664238);
				VisualElement.Hierarchy.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Hierarchy_Hierarchy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.Hierarchy>.NativeClassPtr, 100664239);
			}

			// Token: 0x0600077F RID: 1919 RVA: 0x0000679C File Offset: 0x0000499C
			public Hierarchy(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000780 RID: 1920 RVA: 0x000265E7 File Offset: 0x000247E7
			public Hierarchy()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualElement.Hierarchy>.NativeClassPtr))
			{
			}

			// Token: 0x17000270 RID: 624
			// (get) Token: 0x06000781 RID: 1921 RVA: 0x000265FC File Offset: 0x000247FC
			// (set) Token: 0x06000782 RID: 1922 RVA: 0x0002661C File Offset: 0x0002481C
			public unsafe static string k_InvalidHierarchyChangeMsg
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(VisualElement.Hierarchy.NativeFieldInfoPtr_k_InvalidHierarchyChangeMsg, (void*)(&intPtr));
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(VisualElement.Hierarchy.NativeFieldInfoPtr_k_InvalidHierarchyChangeMsg, IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000271 RID: 625
			// (get) Token: 0x06000783 RID: 1923 RVA: 0x00026634 File Offset: 0x00024834
			// (set) Token: 0x06000784 RID: 1924 RVA: 0x00026668 File Offset: 0x00024868
			public unsafe VisualElement m_Owner
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.Hierarchy.NativeFieldInfoPtr_m_Owner);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.Hierarchy.NativeFieldInfoPtr_m_Owner), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400057E RID: 1406
			private static readonly IntPtr NativeFieldInfoPtr_k_InvalidHierarchyChangeMsg;

			// Token: 0x0400057F RID: 1407
			private static readonly IntPtr NativeFieldInfoPtr_m_Owner;

			// Token: 0x04000580 RID: 1408
			private static readonly IntPtr NativeMethodInfoPtr_get_parent_Public_get_VisualElement_0;

			// Token: 0x04000581 RID: 1409
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_VisualElement_0;

			// Token: 0x04000582 RID: 1410
			private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Void_VisualElement_0;

			// Token: 0x04000583 RID: 1411
			private static readonly IntPtr NativeMethodInfoPtr_Insert_Public_Void_Int32_VisualElement_0;

			// Token: 0x04000584 RID: 1412
			private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Void_VisualElement_0;

			// Token: 0x04000585 RID: 1413
			private static readonly IntPtr NativeMethodInfoPtr_RemoveAt_Public_Void_Int32_0;

			// Token: 0x04000586 RID: 1414
			private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

			// Token: 0x04000587 RID: 1415
			private static readonly IntPtr NativeMethodInfoPtr_BringToFront_Internal_Void_VisualElement_0;

			// Token: 0x04000588 RID: 1416
			private static readonly IntPtr NativeMethodInfoPtr_SendToBack_Internal_Void_VisualElement_0;

			// Token: 0x04000589 RID: 1417
			private static readonly IntPtr NativeMethodInfoPtr_PlaceBehind_Internal_Void_VisualElement_VisualElement_0;

			// Token: 0x0400058A RID: 1418
			private static readonly IntPtr NativeMethodInfoPtr_MoveChildElement_Private_Void_VisualElement_Int32_Int32_0;

			// Token: 0x0400058B RID: 1419
			private static readonly IntPtr NativeMethodInfoPtr_get_childCount_Public_get_Int32_0;

			// Token: 0x0400058C RID: 1420
			private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_VisualElement_Int32_0;

			// Token: 0x0400058D RID: 1421
			private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Public_Int32_VisualElement_0;

			// Token: 0x0400058E RID: 1422
			private static readonly IntPtr NativeMethodInfoPtr_ElementAt_Public_VisualElement_Int32_0;

			// Token: 0x0400058F RID: 1423
			private static readonly IntPtr NativeMethodInfoPtr_SetParent_Private_Void_VisualElement_0;

			// Token: 0x04000590 RID: 1424
			private static readonly IntPtr NativeMethodInfoPtr_PutChildAtIndex_Private_Void_VisualElement_Int32_0;

			// Token: 0x04000591 RID: 1425
			private static readonly IntPtr NativeMethodInfoPtr_RemoveChildAtIndex_Private_Void_Int32_0;

			// Token: 0x04000592 RID: 1426
			private static readonly IntPtr NativeMethodInfoPtr_ReleaseChildList_Private_Void_0;

			// Token: 0x04000593 RID: 1427
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Boolean_Hierarchy_0;

			// Token: 0x04000594 RID: 1428
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

			// Token: 0x04000595 RID: 1429
			private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

			// Token: 0x04000596 RID: 1430
			private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Hierarchy_Hierarchy_0;
		}

		// Token: 0x02000085 RID: 133
		public class BaseVisualElementScheduledItem : ScheduledItem
		{
			// Token: 0x17000278 RID: 632
			// (get) Token: 0x06000785 RID: 1925 RVA: 0x00026690 File Offset: 0x00024890
			// (set) Token: 0x06000786 RID: 1926 RVA: 0x000266E8 File Offset: 0x000248E8
			public unsafe virtual VisualElement element
			{
				[CallerCount(12)]
				[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.BaseVisualElementScheduledItem.NativeMethodInfoPtr_get_element_Public_Virtual_Final_New_get_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.BaseVisualElementScheduledItem.NativeMethodInfoPtr_set_element_Private_set_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x06000787 RID: 1927 RVA: 0x00026744 File Offset: 0x00024944
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 626164, RefRangeEnd = 626165, XrefRangeStart = 626153, XrefRangeEnd = 626164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe BaseVisualElementScheduledItem(VisualElement handler)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualElement.BaseVisualElementScheduledItem>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.BaseVisualElementScheduledItem.NativeMethodInfoPtr__ctor_Protected_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000788 RID: 1928 RVA: 0x000267A8 File Offset: 0x000249A8
			[CallerCount(0)]
			public unsafe virtual IVisualElementScheduledItem StartingIn(long delayMs)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref delayMs;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.BaseVisualElementScheduledItem.NativeMethodInfoPtr_StartingIn_Public_Virtual_Final_New_IVisualElementScheduledItem_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IVisualElementScheduledItem>(intPtr3) : null;
				}
			}

			// Token: 0x06000789 RID: 1929 RVA: 0x00026810 File Offset: 0x00024A10
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626165, XrefRangeEnd = 626174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual IVisualElementScheduledItem Every(long intervalMs)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref intervalMs;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.BaseVisualElementScheduledItem.NativeMethodInfoPtr_Every_Public_Virtual_Final_New_IVisualElementScheduledItem_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IVisualElementScheduledItem>(intPtr3) : null;
				}
			}

			// Token: 0x0600078A RID: 1930 RVA: 0x00026878 File Offset: 0x00024A78
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626174, XrefRangeEnd = 626176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void OnItemUnscheduled()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VisualElement.BaseVisualElementScheduledItem.NativeMethodInfoPtr_OnItemUnscheduled_Internal_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600078B RID: 1931 RVA: 0x000268C8 File Offset: 0x00024AC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626176, XrefRangeEnd = 626178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void Resume()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.BaseVisualElementScheduledItem.NativeMethodInfoPtr_Resume_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600078C RID: 1932 RVA: 0x0002690C File Offset: 0x00024B0C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626178, XrefRangeEnd = 626180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void Pause()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.BaseVisualElementScheduledItem.NativeMethodInfoPtr_Pause_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600078D RID: 1933 RVA: 0x00026950 File Offset: 0x00024B50
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626180, XrefRangeEnd = 626182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void ExecuteLater(long delayMs)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref delayMs;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.BaseVisualElementScheduledItem.NativeMethodInfoPtr_ExecuteLater_Public_Virtual_Final_New_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600078E RID: 1934 RVA: 0x000269A4 File Offset: 0x00024BA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626182, XrefRangeEnd = 626186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void OnPanelActivate()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.BaseVisualElementScheduledItem.NativeMethodInfoPtr_OnPanelActivate_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600078F RID: 1935 RVA: 0x000269E8 File Offset: 0x00024BE8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626186, XrefRangeEnd = 626189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void OnPanelDeactivate()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.BaseVisualElementScheduledItem.NativeMethodInfoPtr_OnPanelDeactivate_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000790 RID: 1936 RVA: 0x00026A2C File Offset: 0x00024C2C
			[CallerCount(0)]
			public unsafe virtual bool CanBeActivated()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.BaseVisualElementScheduledItem.NativeMethodInfoPtr_CanBeActivated_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000791 RID: 1937 RVA: 0x00026A7C File Offset: 0x00024C7C
			// Note: this type is marked as 'beforefieldinit'.
			static BaseVisualElementScheduledItem()
			{
				Il2CppClassPointerStore<VisualElement.BaseVisualElementScheduledItem>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "BaseVisualElementScheduledItem");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualElement.BaseVisualElementScheduledItem>.NativeClassPtr);
				VisualElement.BaseVisualElementScheduledItem.NativeFieldInfoPtr_field_Private_VisualElement_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement.BaseVisualElementScheduledItem>.NativeClassPtr, "<element>k__BackingField");
				VisualElement.BaseVisualElementScheduledItem.NativeFieldInfoPtr_isScheduled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement.BaseVisualElementScheduledItem>.NativeClassPtr, "isScheduled");
				VisualElement.BaseVisualElementScheduledItem.NativeFieldInfoPtr_m_Activator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement.BaseVisualElementScheduledItem>.NativeClassPtr, "m_Activator");
				VisualElement.BaseVisualElementScheduledItem.NativeMethodInfoPtr_get_element_Public_Virtual_Final_New_get_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.BaseVisualElementScheduledItem>.NativeClassPtr, 100664240);
				VisualElement.BaseVisualElementScheduledItem.NativeMethodInfoPtr_set_element_Private_set_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.BaseVisualElementScheduledItem>.NativeClassPtr, 100664241);
				VisualElement.BaseVisualElementScheduledItem.NativeMethodInfoPtr__ctor_Protected_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.BaseVisualElementScheduledItem>.NativeClassPtr, 100664242);
				VisualElement.BaseVisualElementScheduledItem.NativeMethodInfoPtr_StartingIn_Public_Virtual_Final_New_IVisualElementScheduledItem_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.BaseVisualElementScheduledItem>.NativeClassPtr, 100664243);
				VisualElement.BaseVisualElementScheduledItem.NativeMethodInfoPtr_Every_Public_Virtual_Final_New_IVisualElementScheduledItem_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.BaseVisualElementScheduledItem>.NativeClassPtr, 100664244);
				VisualElement.BaseVisualElementScheduledItem.NativeMethodInfoPtr_OnItemUnscheduled_Internal_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.BaseVisualElementScheduledItem>.NativeClassPtr, 100664245);
				VisualElement.BaseVisualElementScheduledItem.NativeMethodInfoPtr_Resume_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.BaseVisualElementScheduledItem>.NativeClassPtr, 100664246);
				VisualElement.BaseVisualElementScheduledItem.NativeMethodInfoPtr_Pause_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.BaseVisualElementScheduledItem>.NativeClassPtr, 100664247);
				VisualElement.BaseVisualElementScheduledItem.NativeMethodInfoPtr_ExecuteLater_Public_Virtual_Final_New_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.BaseVisualElementScheduledItem>.NativeClassPtr, 100664248);
				VisualElement.BaseVisualElementScheduledItem.NativeMethodInfoPtr_OnPanelActivate_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.BaseVisualElementScheduledItem>.NativeClassPtr, 100664249);
				VisualElement.BaseVisualElementScheduledItem.NativeMethodInfoPtr_OnPanelDeactivate_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.BaseVisualElementScheduledItem>.NativeClassPtr, 100664250);
				VisualElement.BaseVisualElementScheduledItem.NativeMethodInfoPtr_CanBeActivated_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.BaseVisualElementScheduledItem>.NativeClassPtr, 100664251);
			}

			// Token: 0x06000792 RID: 1938 RVA: 0x00026BD3 File Offset: 0x00024DD3
			public BaseVisualElementScheduledItem(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000275 RID: 629
			// (get) Token: 0x06000793 RID: 1939 RVA: 0x00026BDC File Offset: 0x00024DDC
			// (set) Token: 0x06000794 RID: 1940 RVA: 0x00026C10 File Offset: 0x00024E10
			public unsafe VisualElement field_Private_VisualElement_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.BaseVisualElementScheduledItem.NativeFieldInfoPtr_field_Private_VisualElement_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.BaseVisualElementScheduledItem.NativeFieldInfoPtr_field_Private_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000276 RID: 630
			// (get) Token: 0x06000795 RID: 1941 RVA: 0x00026C38 File Offset: 0x00024E38
			// (set) Token: 0x06000796 RID: 1942 RVA: 0x00026C60 File Offset: 0x00024E60
			public unsafe bool isScheduled
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.BaseVisualElementScheduledItem.NativeFieldInfoPtr_isScheduled);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.BaseVisualElementScheduledItem.NativeFieldInfoPtr_isScheduled)) = value;
				}
			}

			// Token: 0x17000277 RID: 631
			// (get) Token: 0x06000797 RID: 1943 RVA: 0x00026C84 File Offset: 0x00024E84
			// (set) Token: 0x06000798 RID: 1944 RVA: 0x00026CB8 File Offset: 0x00024EB8
			public unsafe VisualElementPanelActivator m_Activator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.BaseVisualElementScheduledItem.NativeFieldInfoPtr_m_Activator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElementPanelActivator>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.BaseVisualElementScheduledItem.NativeFieldInfoPtr_m_Activator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000597 RID: 1431
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_VisualElement_0;

			// Token: 0x04000598 RID: 1432
			private static readonly IntPtr NativeFieldInfoPtr_isScheduled;

			// Token: 0x04000599 RID: 1433
			private static readonly IntPtr NativeFieldInfoPtr_m_Activator;

			// Token: 0x0400059A RID: 1434
			private static readonly IntPtr NativeMethodInfoPtr_get_element_Public_Virtual_Final_New_get_VisualElement_0;

			// Token: 0x0400059B RID: 1435
			private static readonly IntPtr NativeMethodInfoPtr_set_element_Private_set_Void_VisualElement_0;

			// Token: 0x0400059C RID: 1436
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_VisualElement_0;

			// Token: 0x0400059D RID: 1437
			private static readonly IntPtr NativeMethodInfoPtr_StartingIn_Public_Virtual_Final_New_IVisualElementScheduledItem_Int64_0;

			// Token: 0x0400059E RID: 1438
			private static readonly IntPtr NativeMethodInfoPtr_Every_Public_Virtual_Final_New_IVisualElementScheduledItem_Int64_0;

			// Token: 0x0400059F RID: 1439
			private static readonly IntPtr NativeMethodInfoPtr_OnItemUnscheduled_Internal_Virtual_Void_0;

			// Token: 0x040005A0 RID: 1440
			private static readonly IntPtr NativeMethodInfoPtr_Resume_Public_Virtual_Final_New_Void_0;

			// Token: 0x040005A1 RID: 1441
			private static readonly IntPtr NativeMethodInfoPtr_Pause_Public_Virtual_Final_New_Void_0;

			// Token: 0x040005A2 RID: 1442
			private static readonly IntPtr NativeMethodInfoPtr_ExecuteLater_Public_Virtual_Final_New_Void_Int64_0;

			// Token: 0x040005A3 RID: 1443
			private static readonly IntPtr NativeMethodInfoPtr_OnPanelActivate_Public_Virtual_Final_New_Void_0;

			// Token: 0x040005A4 RID: 1444
			private static readonly IntPtr NativeMethodInfoPtr_OnPanelDeactivate_Public_Virtual_Final_New_Void_0;

			// Token: 0x040005A5 RID: 1445
			private static readonly IntPtr NativeMethodInfoPtr_CanBeActivated_Public_Virtual_Final_New_Boolean_0;
		}

		// Token: 0x02000086 RID: 134
		public class VisualElementScheduledItem<ActionType> : VisualElement.BaseVisualElementScheduledItem
		{
			// Token: 0x06000799 RID: 1945 RVA: 0x00026CE0 File Offset: 0x00024EE0
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 626191, RefRangeEnd = 626195, XrefRangeStart = 626189, XrefRangeEnd = 626191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe VisualElementScheduledItem(VisualElement handler, ActionType upEvent)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualElement.VisualElementScheduledItem<ActionType>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
				}
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr;
				if (!typeof(ActionType).IsValueType)
				{
					ActionType actionType = upEvent;
					intPtr = ((actionType is string) ? IL2CPP.ManagedStringToIl2Cpp(actionType as string) : IL2CPP.Il2CppObjectBaseToPtr(actionType as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref upEvent;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(VisualElement.VisualElementScheduledItem<ActionType>.NativeMethodInfoPtr__ctor_Public_Void_VisualElement_ActionType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}

			// Token: 0x0600079A RID: 1946 RVA: 0x00026D98 File Offset: 0x00024F98
			// Note: this type is marked as 'beforefieldinit'.
			static VisualElementScheduledItem()
			{
				Il2CppClassPointerStore<VisualElement.VisualElementScheduledItem<ActionType>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "VisualElementScheduledItem`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<ActionType>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualElement.VisualElementScheduledItem<ActionType>>.NativeClassPtr);
				VisualElement.VisualElementScheduledItem<ActionType>.NativeFieldInfoPtr_updateEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement.VisualElementScheduledItem<ActionType>>.NativeClassPtr, "updateEvent");
				VisualElement.VisualElementScheduledItem<ActionType>.NativeMethodInfoPtr__ctor_Public_Void_VisualElement_ActionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.VisualElementScheduledItem<ActionType>>.NativeClassPtr, 100664252);
			}

			// Token: 0x0600079B RID: 1947 RVA: 0x00026E26 File Offset: 0x00025026
			public VisualElementScheduledItem(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000279 RID: 633
			// (get) Token: 0x0600079C RID: 1948 RVA: 0x00026E30 File Offset: 0x00025030
			// (set) Token: 0x0600079D RID: 1949 RVA: 0x00026E5C File Offset: 0x0002505C
			public unsafe ActionType updateEvent
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.VisualElementScheduledItem<ActionType>.NativeFieldInfoPtr_updateEvent);
					return IL2CPP.PointerToValueGeneric<ActionType>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.VisualElementScheduledItem<ActionType>.NativeFieldInfoPtr_updateEvent);
					Type typeFromHandle = typeof(ActionType);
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

			// Token: 0x040005A6 RID: 1446
			private static readonly IntPtr NativeFieldInfoPtr_updateEvent;

			// Token: 0x040005A7 RID: 1447
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_VisualElement_ActionType_0;
		}

		// Token: 0x02000087 RID: 135
		public class TimerStateScheduledItem : VisualElement.VisualElementScheduledItem<Action<TimerState>>
		{
			// Token: 0x0600079E RID: 1950 RVA: 0x00026F18 File Offset: 0x00025118
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626195, XrefRangeEnd = 626198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TimerStateScheduledItem(VisualElement handler, Action<TimerState> updateEvent)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualElement.TimerStateScheduledItem>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(updateEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.TimerStateScheduledItem.NativeMethodInfoPtr__ctor_Public_Void_VisualElement_Action_1_TimerState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600079F RID: 1951 RVA: 0x00026F94 File Offset: 0x00025194
			[CallerCount(0)]
			public unsafe override void PerformTimerUpdate(TimerState state)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref state;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VisualElement.TimerStateScheduledItem.NativeMethodInfoPtr_PerformTimerUpdate_Public_Virtual_Void_TimerState_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060007A0 RID: 1952 RVA: 0x00026FF4 File Offset: 0x000251F4
			// Note: this type is marked as 'beforefieldinit'.
			static TimerStateScheduledItem()
			{
				Il2CppClassPointerStore<VisualElement.TimerStateScheduledItem>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "TimerStateScheduledItem");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualElement.TimerStateScheduledItem>.NativeClassPtr);
				VisualElement.TimerStateScheduledItem.NativeMethodInfoPtr__ctor_Public_Void_VisualElement_Action_1_TimerState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.TimerStateScheduledItem>.NativeClassPtr, 100664253);
				VisualElement.TimerStateScheduledItem.NativeMethodInfoPtr_PerformTimerUpdate_Public_Virtual_Void_TimerState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.TimerStateScheduledItem>.NativeClassPtr, 100664254);
			}

			// Token: 0x060007A1 RID: 1953 RVA: 0x00027047 File Offset: 0x00025247
			public TimerStateScheduledItem(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040005A8 RID: 1448
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_VisualElement_Action_1_TimerState_0;

			// Token: 0x040005A9 RID: 1449
			private static readonly IntPtr NativeMethodInfoPtr_PerformTimerUpdate_Public_Virtual_Void_TimerState_0;
		}

		// Token: 0x02000088 RID: 136
		public class SimpleScheduledItem : VisualElement.VisualElementScheduledItem<Action>
		{
			// Token: 0x060007A2 RID: 1954 RVA: 0x00027050 File Offset: 0x00025250
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626198, XrefRangeEnd = 626201, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SimpleScheduledItem(VisualElement handler, Action updateEvent)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualElement.SimpleScheduledItem>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(updateEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.SimpleScheduledItem.NativeMethodInfoPtr__ctor_Public_Void_VisualElement_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060007A3 RID: 1955 RVA: 0x000270CC File Offset: 0x000252CC
			[CallerCount(0)]
			public unsafe override void PerformTimerUpdate(TimerState state)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref state;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VisualElement.SimpleScheduledItem.NativeMethodInfoPtr_PerformTimerUpdate_Public_Virtual_Void_TimerState_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060007A4 RID: 1956 RVA: 0x0002712C File Offset: 0x0002532C
			// Note: this type is marked as 'beforefieldinit'.
			static SimpleScheduledItem()
			{
				Il2CppClassPointerStore<VisualElement.SimpleScheduledItem>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "SimpleScheduledItem");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualElement.SimpleScheduledItem>.NativeClassPtr);
				VisualElement.SimpleScheduledItem.NativeMethodInfoPtr__ctor_Public_Void_VisualElement_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.SimpleScheduledItem>.NativeClassPtr, 100664255);
				VisualElement.SimpleScheduledItem.NativeMethodInfoPtr_PerformTimerUpdate_Public_Virtual_Void_TimerState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.SimpleScheduledItem>.NativeClassPtr, 100664256);
			}

			// Token: 0x060007A5 RID: 1957 RVA: 0x0002717F File Offset: 0x0002537F
			public SimpleScheduledItem(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040005AA RID: 1450
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_VisualElement_Action_0;

			// Token: 0x040005AB RID: 1451
			private static readonly IntPtr NativeMethodInfoPtr_PerformTimerUpdate_Public_Virtual_Void_TimerState_0;
		}

		// Token: 0x02000089 RID: 137
		public class CustomStyleAccess : Object
		{
			// Token: 0x060007A6 RID: 1958 RVA: 0x00027188 File Offset: 0x00025388
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626201, XrefRangeEnd = 626202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetContext(Dictionary<string, UnityEngine.UIElements.StyleSheets.StylePropertyValue> customProperties, float dpiScaling)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(customProperties);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dpiScaling;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.CustomStyleAccess.NativeMethodInfoPtr_SetContext_Public_Void_Dictionary_2_String_StylePropertyValue_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060007A7 RID: 1959 RVA: 0x000271F4 File Offset: 0x000253F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626202, XrefRangeEnd = 626208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool TryGetValue(CustomStyleProperty<float> property, out float value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(property));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.CustomStyleAccess.NativeMethodInfoPtr_TryGetValue_Public_Virtual_Final_New_Boolean_CustomStyleProperty_1_Single_byref_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060007A8 RID: 1960 RVA: 0x00027274 File Offset: 0x00025474
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626208, XrefRangeEnd = 626214, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool TryGetValue(CustomStyleProperty<int> property, out int value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(property));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.CustomStyleAccess.NativeMethodInfoPtr_TryGetValue_Public_Virtual_Final_New_Boolean_CustomStyleProperty_1_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060007A9 RID: 1961 RVA: 0x000272F4 File Offset: 0x000254F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626214, XrefRangeEnd = 626221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool TryGetValue(CustomStyleProperty<Color> property, out Color value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(property));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.CustomStyleAccess.NativeMethodInfoPtr_TryGetValue_Public_Virtual_Final_New_Boolean_CustomStyleProperty_1_Color_byref_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060007AA RID: 1962 RVA: 0x00027374 File Offset: 0x00025574
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626221, XrefRangeEnd = 626232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool TryGetValue(CustomStyleProperty<Texture2D> property, out Texture2D value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(property));
				}
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(VisualElement.CustomStyleAccess.NativeMethodInfoPtr_TryGetValue_Public_Virtual_Final_New_Boolean_CustomStyleProperty_1_Texture2D_byref_Texture2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				value = ((intPtr4 == 0) ? null : new Texture2D(intPtr4));
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}

			// Token: 0x060007AB RID: 1963 RVA: 0x00027410 File Offset: 0x00025610
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626232, XrefRangeEnd = 626243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool TryGetValue(CustomStyleProperty<Sprite> property, out Sprite value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(property));
				}
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(VisualElement.CustomStyleAccess.NativeMethodInfoPtr_TryGetValue_Public_Virtual_Final_New_Boolean_CustomStyleProperty_1_Sprite_byref_Sprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				value = ((intPtr4 == 0) ? null : new Sprite(intPtr4));
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}

			// Token: 0x060007AC RID: 1964 RVA: 0x000274AC File Offset: 0x000256AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626243, XrefRangeEnd = 626254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool TryGetValue(CustomStyleProperty<VectorImage> property, out VectorImage value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(property));
				}
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(VisualElement.CustomStyleAccess.NativeMethodInfoPtr_TryGetValue_Public_Virtual_Final_New_Boolean_CustomStyleProperty_1_VectorImage_byref_VectorImage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				value = ((intPtr4 == 0) ? null : new VectorImage(intPtr4));
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}

			// Token: 0x060007AD RID: 1965 RVA: 0x00027548 File Offset: 0x00025748
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626254, XrefRangeEnd = 626263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool TryGetValue(CustomStyleProperty<string> property, out string value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(property));
				}
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(VisualElement.CustomStyleAccess.NativeMethodInfoPtr_TryGetValue_Public_Virtual_Final_New_Boolean_CustomStyleProperty_1_String_byref_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				value = IL2CPP.Il2CppStringToManaged(intPtr);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}

			// Token: 0x060007AE RID: 1966 RVA: 0x000275DC File Offset: 0x000257DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626263, XrefRangeEnd = 626269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool TryGetValue(string propertyName, StyleValueType valueType, out UnityEngine.UIElements.StyleSheets.StylePropertyValue customProp)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(propertyName);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref valueType;
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(VisualElement.CustomStyleAccess.NativeMethodInfoPtr_TryGetValue_Private_Boolean_String_StyleValueType_byref_StylePropertyValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				customProp = ((intPtr4 == 0) ? null : new UnityEngine.UIElements.StyleSheets.StylePropertyValue(intPtr4));
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}

			// Token: 0x060007AF RID: 1967 RVA: 0x00027688 File Offset: 0x00025888
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 626282, RefRangeEnd = 626285, XrefRangeStart = 626269, XrefRangeEnd = 626282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void LogCustomPropertyWarning(string propertyName, StyleValueType valueType, UnityEngine.UIElements.StyleSheets.StylePropertyValue customProp)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(propertyName);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref valueType;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(customProp));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.CustomStyleAccess.NativeMethodInfoPtr_LogCustomPropertyWarning_Private_Static_Void_String_StyleValueType_StylePropertyValue_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060007B0 RID: 1968 RVA: 0x00027704 File Offset: 0x00025904
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CustomStyleAccess()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualElement.CustomStyleAccess>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.CustomStyleAccess.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060007B1 RID: 1969 RVA: 0x00027750 File Offset: 0x00025950
			// Note: this type is marked as 'beforefieldinit'.
			static CustomStyleAccess()
			{
				Il2CppClassPointerStore<VisualElement.CustomStyleAccess>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "CustomStyleAccess");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualElement.CustomStyleAccess>.NativeClassPtr);
				VisualElement.CustomStyleAccess.NativeFieldInfoPtr_m_CustomProperties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement.CustomStyleAccess>.NativeClassPtr, "m_CustomProperties");
				VisualElement.CustomStyleAccess.NativeFieldInfoPtr_m_DpiScaling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement.CustomStyleAccess>.NativeClassPtr, "m_DpiScaling");
				VisualElement.CustomStyleAccess.NativeMethodInfoPtr_SetContext_Public_Void_Dictionary_2_String_StylePropertyValue_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.CustomStyleAccess>.NativeClassPtr, 100664257);
				VisualElement.CustomStyleAccess.NativeMethodInfoPtr_TryGetValue_Public_Virtual_Final_New_Boolean_CustomStyleProperty_1_Single_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.CustomStyleAccess>.NativeClassPtr, 100664258);
				VisualElement.CustomStyleAccess.NativeMethodInfoPtr_TryGetValue_Public_Virtual_Final_New_Boolean_CustomStyleProperty_1_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.CustomStyleAccess>.NativeClassPtr, 100664259);
				VisualElement.CustomStyleAccess.NativeMethodInfoPtr_TryGetValue_Public_Virtual_Final_New_Boolean_CustomStyleProperty_1_Color_byref_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.CustomStyleAccess>.NativeClassPtr, 100664260);
				VisualElement.CustomStyleAccess.NativeMethodInfoPtr_TryGetValue_Public_Virtual_Final_New_Boolean_CustomStyleProperty_1_Texture2D_byref_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.CustomStyleAccess>.NativeClassPtr, 100664261);
				VisualElement.CustomStyleAccess.NativeMethodInfoPtr_TryGetValue_Public_Virtual_Final_New_Boolean_CustomStyleProperty_1_Sprite_byref_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.CustomStyleAccess>.NativeClassPtr, 100664262);
				VisualElement.CustomStyleAccess.NativeMethodInfoPtr_TryGetValue_Public_Virtual_Final_New_Boolean_CustomStyleProperty_1_VectorImage_byref_VectorImage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.CustomStyleAccess>.NativeClassPtr, 100664263);
				VisualElement.CustomStyleAccess.NativeMethodInfoPtr_TryGetValue_Public_Virtual_Final_New_Boolean_CustomStyleProperty_1_String_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.CustomStyleAccess>.NativeClassPtr, 100664264);
				VisualElement.CustomStyleAccess.NativeMethodInfoPtr_TryGetValue_Private_Boolean_String_StyleValueType_byref_StylePropertyValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.CustomStyleAccess>.NativeClassPtr, 100664265);
				VisualElement.CustomStyleAccess.NativeMethodInfoPtr_LogCustomPropertyWarning_Private_Static_Void_String_StyleValueType_StylePropertyValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.CustomStyleAccess>.NativeClassPtr, 100664266);
				VisualElement.CustomStyleAccess.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.CustomStyleAccess>.NativeClassPtr, 100664267);
			}

			// Token: 0x060007B2 RID: 1970 RVA: 0x000022B4 File Offset: 0x000004B4
			public CustomStyleAccess(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700027A RID: 634
			// (get) Token: 0x060007B3 RID: 1971 RVA: 0x00027880 File Offset: 0x00025A80
			// (set) Token: 0x060007B4 RID: 1972 RVA: 0x000278B4 File Offset: 0x00025AB4
			public unsafe Dictionary<string, UnityEngine.UIElements.StyleSheets.StylePropertyValue> m_CustomProperties
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.CustomStyleAccess.NativeFieldInfoPtr_m_CustomProperties);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, UnityEngine.UIElements.StyleSheets.StylePropertyValue>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.CustomStyleAccess.NativeFieldInfoPtr_m_CustomProperties), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700027B RID: 635
			// (get) Token: 0x060007B5 RID: 1973 RVA: 0x000278DC File Offset: 0x00025ADC
			// (set) Token: 0x060007B6 RID: 1974 RVA: 0x00027904 File Offset: 0x00025B04
			public unsafe float m_DpiScaling
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.CustomStyleAccess.NativeFieldInfoPtr_m_DpiScaling);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.CustomStyleAccess.NativeFieldInfoPtr_m_DpiScaling)) = value;
				}
			}

			// Token: 0x040005AC RID: 1452
			private static readonly IntPtr NativeFieldInfoPtr_m_CustomProperties;

			// Token: 0x040005AD RID: 1453
			private static readonly IntPtr NativeFieldInfoPtr_m_DpiScaling;

			// Token: 0x040005AE RID: 1454
			private static readonly IntPtr NativeMethodInfoPtr_SetContext_Public_Void_Dictionary_2_String_StylePropertyValue_Single_0;

			// Token: 0x040005AF RID: 1455
			private static readonly IntPtr NativeMethodInfoPtr_TryGetValue_Public_Virtual_Final_New_Boolean_CustomStyleProperty_1_Single_byref_Single_0;

			// Token: 0x040005B0 RID: 1456
			private static readonly IntPtr NativeMethodInfoPtr_TryGetValue_Public_Virtual_Final_New_Boolean_CustomStyleProperty_1_Int32_byref_Int32_0;

			// Token: 0x040005B1 RID: 1457
			private static readonly IntPtr NativeMethodInfoPtr_TryGetValue_Public_Virtual_Final_New_Boolean_CustomStyleProperty_1_Color_byref_Color_0;

			// Token: 0x040005B2 RID: 1458
			private static readonly IntPtr NativeMethodInfoPtr_TryGetValue_Public_Virtual_Final_New_Boolean_CustomStyleProperty_1_Texture2D_byref_Texture2D_0;

			// Token: 0x040005B3 RID: 1459
			private static readonly IntPtr NativeMethodInfoPtr_TryGetValue_Public_Virtual_Final_New_Boolean_CustomStyleProperty_1_Sprite_byref_Sprite_0;

			// Token: 0x040005B4 RID: 1460
			private static readonly IntPtr NativeMethodInfoPtr_TryGetValue_Public_Virtual_Final_New_Boolean_CustomStyleProperty_1_VectorImage_byref_VectorImage_0;

			// Token: 0x040005B5 RID: 1461
			private static readonly IntPtr NativeMethodInfoPtr_TryGetValue_Public_Virtual_Final_New_Boolean_CustomStyleProperty_1_String_byref_String_0;

			// Token: 0x040005B6 RID: 1462
			private static readonly IntPtr NativeMethodInfoPtr_TryGetValue_Private_Boolean_String_StyleValueType_byref_StylePropertyValue_0;

			// Token: 0x040005B7 RID: 1463
			private static readonly IntPtr NativeMethodInfoPtr_LogCustomPropertyWarning_Private_Static_Void_String_StyleValueType_StylePropertyValue_0;

			// Token: 0x040005B8 RID: 1464
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200008A RID: 138
		public class TypeData : Object
		{
			// Token: 0x1700027F RID: 639
			// (get) Token: 0x060007B7 RID: 1975 RVA: 0x00027928 File Offset: 0x00025B28
			public unsafe Type type
			{
				[CallerCount(55)]
				[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.TypeData.NativeMethodInfoPtr_get_type_Public_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
				}
			}

			// Token: 0x060007B8 RID: 1976 RVA: 0x00027980 File Offset: 0x00025B80
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626285, XrefRangeEnd = 626292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TypeData(Type type)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualElement.TypeData>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.TypeData.NativeMethodInfoPtr__ctor_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x17000280 RID: 640
			// (get) Token: 0x060007B9 RID: 1977 RVA: 0x000279E4 File Offset: 0x00025BE4
			public unsafe string fullTypeName
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626292, XrefRangeEnd = 626294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.TypeData.NativeMethodInfoPtr_get_fullTypeName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x17000281 RID: 641
			// (get) Token: 0x060007BA RID: 1978 RVA: 0x00027A30 File Offset: 0x00025C30
			public unsafe string typeName
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626294, XrefRangeEnd = 626299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.TypeData.NativeMethodInfoPtr_get_typeName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060007BB RID: 1979 RVA: 0x00027A7C File Offset: 0x00025C7C
			// Note: this type is marked as 'beforefieldinit'.
			static TypeData()
			{
				Il2CppClassPointerStore<VisualElement.TypeData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "TypeData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualElement.TypeData>.NativeClassPtr);
				VisualElement.TypeData.NativeFieldInfoPtr_field_Private_Type_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement.TypeData>.NativeClassPtr, "<type>k__BackingField");
				VisualElement.TypeData.NativeFieldInfoPtr_m_FullTypeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement.TypeData>.NativeClassPtr, "m_FullTypeName");
				VisualElement.TypeData.NativeFieldInfoPtr_m_TypeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement.TypeData>.NativeClassPtr, "m_TypeName");
				VisualElement.TypeData.NativeMethodInfoPtr_get_type_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.TypeData>.NativeClassPtr, 100664268);
				VisualElement.TypeData.NativeMethodInfoPtr__ctor_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.TypeData>.NativeClassPtr, 100664269);
				VisualElement.TypeData.NativeMethodInfoPtr_get_fullTypeName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.TypeData>.NativeClassPtr, 100664270);
				VisualElement.TypeData.NativeMethodInfoPtr_get_typeName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.TypeData>.NativeClassPtr, 100664271);
			}

			// Token: 0x060007BC RID: 1980 RVA: 0x000022B4 File Offset: 0x000004B4
			public TypeData(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700027C RID: 636
			// (get) Token: 0x060007BD RID: 1981 RVA: 0x00027B34 File Offset: 0x00025D34
			// (set) Token: 0x060007BE RID: 1982 RVA: 0x00027B68 File Offset: 0x00025D68
			public unsafe Type field_Private_Type_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.TypeData.NativeFieldInfoPtr_field_Private_Type_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.TypeData.NativeFieldInfoPtr_field_Private_Type_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700027D RID: 637
			// (get) Token: 0x060007BF RID: 1983 RVA: 0x00027B90 File Offset: 0x00025D90
			// (set) Token: 0x060007C0 RID: 1984 RVA: 0x00027BB9 File Offset: 0x00025DB9
			public unsafe string m_FullTypeName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.TypeData.NativeFieldInfoPtr_m_FullTypeName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.TypeData.NativeFieldInfoPtr_m_FullTypeName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700027E RID: 638
			// (get) Token: 0x060007C1 RID: 1985 RVA: 0x00027BE0 File Offset: 0x00025DE0
			// (set) Token: 0x060007C2 RID: 1986 RVA: 0x00027C09 File Offset: 0x00025E09
			public unsafe string m_TypeName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.TypeData.NativeFieldInfoPtr_m_TypeName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.TypeData.NativeFieldInfoPtr_m_TypeName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x040005B9 RID: 1465
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Type_0;

			// Token: 0x040005BA RID: 1466
			private static readonly IntPtr NativeFieldInfoPtr_m_FullTypeName;

			// Token: 0x040005BB RID: 1467
			private static readonly IntPtr NativeFieldInfoPtr_m_TypeName;

			// Token: 0x040005BC RID: 1468
			private static readonly IntPtr NativeMethodInfoPtr_get_type_Public_get_Type_0;

			// Token: 0x040005BD RID: 1469
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_0;

			// Token: 0x040005BE RID: 1470
			private static readonly IntPtr NativeMethodInfoPtr_get_fullTypeName_Public_get_String_0;

			// Token: 0x040005BF RID: 1471
			private static readonly IntPtr NativeMethodInfoPtr_get_typeName_Public_get_String_0;
		}

		// Token: 0x0200008B RID: 139
		[ObfuscatedName("UnityEngine.UIElements.VisualElement/<>c__DisplayClass314_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedViSttoUnique : Object
		{
			// Token: 0x060007C3 RID: 1987 RVA: 0x00027C30 File Offset: 0x00025E30
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedViSttoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualElement.ObjectCompilerGeneratedNPrivateSealedViSttoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.ObjectCompilerGeneratedNPrivateSealedViSttoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060007C4 RID: 1988 RVA: 0x00027C7C File Offset: 0x00025E7C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 626299, XrefRangeEnd = 626301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UnityEngine.UIElements.Experimental.StyleValues _UnityEngine_UIElements_Experimental_ITransitionAnimations_Start_b__0(VisualElement e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElement.ObjectCompilerGeneratedNPrivateSealedViSttoUnique.NativeMethodInfoPtr__UnityEngine_UIElements_Experimental_ITransitionAnimations_Start_b__0_Internal_StyleValues_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new UnityEngine.UIElements.Experimental.StyleValues(intPtr);
				}
			}

			// Token: 0x060007C5 RID: 1989 RVA: 0x00027CE0 File Offset: 0x00025EE0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedViSttoUnique()
			{
				Il2CppClassPointerStore<VisualElement.ObjectCompilerGeneratedNPrivateSealedViSttoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VisualElement>.NativeClassPtr, "<>c__DisplayClass314_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualElement.ObjectCompilerGeneratedNPrivateSealedViSttoUnique>.NativeClassPtr);
				VisualElement.ObjectCompilerGeneratedNPrivateSealedViSttoUnique.NativeFieldInfoPtr_field_Public_VisualElement_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement.ObjectCompilerGeneratedNPrivateSealedViSttoUnique>.NativeClassPtr, "<>4__this");
				VisualElement.ObjectCompilerGeneratedNPrivateSealedViSttoUnique.NativeFieldInfoPtr_to = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElement.ObjectCompilerGeneratedNPrivateSealedViSttoUnique>.NativeClassPtr, "to");
				VisualElement.ObjectCompilerGeneratedNPrivateSealedViSttoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.ObjectCompilerGeneratedNPrivateSealedViSttoUnique>.NativeClassPtr, 100664272);
				VisualElement.ObjectCompilerGeneratedNPrivateSealedViSttoUnique.NativeMethodInfoPtr__UnityEngine_UIElements_Experimental_ITransitionAnimations_Start_b__0_Internal_StyleValues_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElement.ObjectCompilerGeneratedNPrivateSealedViSttoUnique>.NativeClassPtr, 100664273);
			}

			// Token: 0x060007C6 RID: 1990 RVA: 0x000022B4 File Offset: 0x000004B4
			public ObjectCompilerGeneratedNPrivateSealedViSttoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000282 RID: 642
			// (get) Token: 0x060007C7 RID: 1991 RVA: 0x00027D5C File Offset: 0x00025F5C
			// (set) Token: 0x060007C8 RID: 1992 RVA: 0x00027D90 File Offset: 0x00025F90
			public unsafe VisualElement field_Public_VisualElement_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.ObjectCompilerGeneratedNPrivateSealedViSttoUnique.NativeFieldInfoPtr_field_Public_VisualElement_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.ObjectCompilerGeneratedNPrivateSealedViSttoUnique.NativeFieldInfoPtr_field_Public_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000283 RID: 643
			// (get) Token: 0x060007C9 RID: 1993 RVA: 0x00027DB8 File Offset: 0x00025FB8
			// (set) Token: 0x060007CA RID: 1994 RVA: 0x00027DEA File Offset: 0x00025FEA
			public UnityEngine.UIElements.Experimental.StyleValues to
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.ObjectCompilerGeneratedNPrivateSealedViSttoUnique.NativeFieldInfoPtr_to);
					return new UnityEngine.UIElements.Experimental.StyleValues(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UnityEngine.UIElements.Experimental.StyleValues>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElement.ObjectCompilerGeneratedNPrivateSealedViSttoUnique.NativeFieldInfoPtr_to), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<UnityEngine.UIElements.Experimental.StyleValues>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x040005C0 RID: 1472
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_VisualElement_0;

			// Token: 0x040005C1 RID: 1473
			private static readonly IntPtr NativeFieldInfoPtr_to;

			// Token: 0x040005C2 RID: 1474
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040005C3 RID: 1475
			private static readonly IntPtr NativeMethodInfoPtr__UnityEngine_UIElements_Experimental_ITransitionAnimations_Start_b__0_Internal_StyleValues_VisualElement_0;
		}

		// Token: 0x0200008C RID: 140
		private sealed class MethodInfoStoreGeneric_StartAnimation_Private_Static_ValueAnimation_1_T_ValueAnimation_1_T_Func_2_VisualElement_T_T_Int32_Action_2_VisualElement_T_0<T>
		{
			// Token: 0x040005C4 RID: 1476
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(VisualElement.NativeMethodInfoPtr_StartAnimation_Private_Static_ValueAnimation_1_T_ValueAnimation_1_T_Func_2_VisualElement_T_T_Int32_Action_2_VisualElement_T_0, Il2CppClassPointerStore<VisualElement>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200008D RID: 141
		private sealed class MethodInfoStoreGeneric_GetFirstOfType_Public_T_0<T>
		{
			// Token: 0x040005C5 RID: 1477
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(VisualElement.NativeMethodInfoPtr_GetFirstOfType_Public_T_0, Il2CppClassPointerStore<VisualElement>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200008E RID: 142
		private sealed class MethodInfoStoreGeneric_GetFirstAncestorOfType_Public_T_0<T>
		{
			// Token: 0x040005C6 RID: 1478
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(VisualElement.NativeMethodInfoPtr_GetFirstAncestorOfType_Public_T_0, Il2CppClassPointerStore<VisualElement>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200008F RID: 143
		public sealed class <>c__DisplayClass421_0
		{
		}

		// Token: 0x02000090 RID: 144
		public sealed class <>c__DisplayClass422_0
		{
		}

		// Token: 0x02000091 RID: 145
		public sealed class <>c__DisplayClass423_0
		{
		}

		// Token: 0x02000092 RID: 146
		public sealed class <>c__DisplayClass424_0
		{
		}

		// Token: 0x02000093 RID: 147
		public sealed class <>c__DisplayClass425_0
		{
		}

		// Token: 0x02000094 RID: 148
		public sealed class <>c__DisplayClass426_0
		{
		}

		// Token: 0x02000095 RID: 149
		public sealed class <>c__DisplayClass427_0
		{
		}

		// Token: 0x02000096 RID: 150
		public sealed class <>c__DisplayClass437_0
		{
		}

		// Token: 0x02000097 RID: 151
		[Serializable]
		public sealed class <>c
		{
		}
	}
}
