using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.UIElements.StyleSheets;

namespace UnityEngine.UIElements
{
	// Token: 0x020000CC RID: 204
	public static class UQuery : Object
	{
		// Token: 0x06000A4B RID: 2635 RVA: 0x00035185 File Offset: 0x00033385
		// Note: this type is marked as 'beforefieldinit'.
		static UQuery()
		{
			Il2CppClassPointerStore<UQuery>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "UQuery");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UQuery>.NativeClassPtr);
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x000022B4 File Offset: 0x000004B4
		public UQuery(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x020000CD RID: 205
		public class IVisualPredicateWrapper : Il2CppObjectBase
		{
			// Token: 0x06000A4D RID: 2637 RVA: 0x000351AC File Offset: 0x000333AC
			[CallerCount(0)]
			public unsafe virtual bool Predicate(Object e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UQuery.IVisualPredicateWrapper.NativeMethodInfoPtr_Predicate_Public_Abstract_Virtual_New_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000A4E RID: 2638 RVA: 0x0003521E File Offset: 0x0003341E
			// Note: this type is marked as 'beforefieldinit'.
			static IVisualPredicateWrapper()
			{
				Il2CppClassPointerStore<UQuery.IVisualPredicateWrapper>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UQuery>.NativeClassPtr, "IVisualPredicateWrapper");
				UQuery.IVisualPredicateWrapper.NativeMethodInfoPtr_Predicate_Public_Abstract_Virtual_New_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQuery.IVisualPredicateWrapper>.NativeClassPtr, 100664598);
			}

			// Token: 0x06000A4F RID: 2639 RVA: 0x000069D2 File Offset: 0x00004BD2
			public IVisualPredicateWrapper(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400077A RID: 1914
			private static readonly IntPtr NativeMethodInfoPtr_Predicate_Public_Abstract_Virtual_New_Boolean_Object_0;
		}

		// Token: 0x020000CE RID: 206
		public class IsOfType<T> : Object where T : VisualElement
		{
			// Token: 0x06000A50 RID: 2640 RVA: 0x00035248 File Offset: 0x00033448
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 632950, XrefRangeEnd = 632952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool Predicate(Object e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQuery.IsOfType<T>.NativeMethodInfoPtr_Predicate_Public_Virtual_Final_New_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000A51 RID: 2641 RVA: 0x000352B0 File Offset: 0x000334B0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IsOfType()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UQuery.IsOfType<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQuery.IsOfType<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A52 RID: 2642 RVA: 0x000352FC File Offset: 0x000334FC
			// Note: this type is marked as 'beforefieldinit'.
			static IsOfType()
			{
				Il2CppClassPointerStore<UQuery.IsOfType<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UQuery>.NativeClassPtr, "IsOfType`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UQuery.IsOfType<T>>.NativeClassPtr);
				UQuery.IsOfType<T>.NativeFieldInfoPtr_s_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UQuery.IsOfType<T>>.NativeClassPtr, "s_Instance");
				UQuery.IsOfType<T>.NativeMethodInfoPtr_Predicate_Public_Virtual_Final_New_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQuery.IsOfType<T>>.NativeClassPtr, 100664599);
				UQuery.IsOfType<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQuery.IsOfType<T>>.NativeClassPtr, 100664600);
			}

			// Token: 0x06000A53 RID: 2643 RVA: 0x000022B4 File Offset: 0x000004B4
			public IsOfType(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700030D RID: 781
			// (get) Token: 0x06000A54 RID: 2644 RVA: 0x000353A0 File Offset: 0x000335A0
			// (set) Token: 0x06000A55 RID: 2645 RVA: 0x000353CB File Offset: 0x000335CB
			public unsafe static UQuery.IsOfType<T> s_Instance
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UQuery.IsOfType<T>.NativeFieldInfoPtr_s_Instance, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UQuery.IsOfType<T>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UQuery.IsOfType<T>.NativeFieldInfoPtr_s_Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400077B RID: 1915
			private static readonly IntPtr NativeFieldInfoPtr_s_Instance;

			// Token: 0x0400077C RID: 1916
			private static readonly IntPtr NativeMethodInfoPtr_Predicate_Public_Virtual_Final_New_Boolean_Object_0;

			// Token: 0x0400077D RID: 1917
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000CF RID: 207
		public class UQueryMatcher : UnityEngine.UIElements.StyleSheets.HierarchyTraversal
		{
			// Token: 0x06000A56 RID: 2646 RVA: 0x000353E0 File Offset: 0x000335E0
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UQueryMatcher()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UQuery.UQueryMatcher>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQuery.UQueryMatcher.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A57 RID: 2647 RVA: 0x0003542C File Offset: 0x0003362C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 632952, XrefRangeEnd = 632953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Traverse(VisualElement element)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UQuery.UQueryMatcher.NativeMethodInfoPtr_Traverse_Public_Virtual_Void_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000A58 RID: 2648 RVA: 0x00035490 File Offset: 0x00033690
			[CallerCount(71)]
			[CachedScanResults(RefRangeStart = 252147, RefRangeEnd = 252218, XrefRangeStart = 252147, XrefRangeEnd = 252218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool OnRuleMatchedElement(RuleMatcher matcher, VisualElement element)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(matcher));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(element);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UQuery.UQueryMatcher.NativeMethodInfoPtr_OnRuleMatchedElement_Protected_Virtual_New_Boolean_RuleMatcher_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000A59 RID: 2649 RVA: 0x00035520 File Offset: 0x00033720
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void NoProcessResult(VisualElement e, UnityEngine.UIElements.StyleSheets.MatchResultInfo i)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQuery.UQueryMatcher.NativeMethodInfoPtr_NoProcessResult_Private_Static_Void_VisualElement_MatchResultInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A5A RID: 2650 RVA: 0x00035580 File Offset: 0x00033780
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 632953, XrefRangeEnd = 632977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void TraverseRecursive(VisualElement element, int depth)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depth;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UQuery.UQueryMatcher.NativeMethodInfoPtr_TraverseRecursive_Public_Virtual_Void_VisualElement_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A5B RID: 2651 RVA: 0x000355F8 File Offset: 0x000337F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 632977, XrefRangeEnd = 632978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void Run(VisualElement root, List<RuleMatcher> matchers)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(root);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(matchers);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UQuery.UQueryMatcher.NativeMethodInfoPtr_Run_Public_Virtual_New_Void_VisualElement_List_1_RuleMatcher_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A5C RID: 2652 RVA: 0x00035674 File Offset: 0x00033874
			// Note: this type is marked as 'beforefieldinit'.
			static UQueryMatcher()
			{
				Il2CppClassPointerStore<UQuery.UQueryMatcher>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UQuery>.NativeClassPtr, "UQueryMatcher");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UQuery.UQueryMatcher>.NativeClassPtr);
				UQuery.UQueryMatcher.NativeFieldInfoPtr_m_Matchers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UQuery.UQueryMatcher>.NativeClassPtr, "m_Matchers");
				UQuery.UQueryMatcher.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQuery.UQueryMatcher>.NativeClassPtr, 100664602);
				UQuery.UQueryMatcher.NativeMethodInfoPtr_Traverse_Public_Virtual_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQuery.UQueryMatcher>.NativeClassPtr, 100664603);
				UQuery.UQueryMatcher.NativeMethodInfoPtr_OnRuleMatchedElement_Protected_Virtual_New_Boolean_RuleMatcher_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQuery.UQueryMatcher>.NativeClassPtr, 100664604);
				UQuery.UQueryMatcher.NativeMethodInfoPtr_NoProcessResult_Private_Static_Void_VisualElement_MatchResultInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQuery.UQueryMatcher>.NativeClassPtr, 100664605);
				UQuery.UQueryMatcher.NativeMethodInfoPtr_TraverseRecursive_Public_Virtual_Void_VisualElement_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQuery.UQueryMatcher>.NativeClassPtr, 100664606);
				UQuery.UQueryMatcher.NativeMethodInfoPtr_Run_Public_Virtual_New_Void_VisualElement_List_1_RuleMatcher_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQuery.UQueryMatcher>.NativeClassPtr, 100664607);
			}

			// Token: 0x06000A5D RID: 2653 RVA: 0x0003572B File Offset: 0x0003392B
			public UQueryMatcher(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700030E RID: 782
			// (get) Token: 0x06000A5E RID: 2654 RVA: 0x00035734 File Offset: 0x00033934
			// (set) Token: 0x06000A5F RID: 2655 RVA: 0x00035768 File Offset: 0x00033968
			public unsafe List<RuleMatcher> m_Matchers
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UQuery.UQueryMatcher.NativeFieldInfoPtr_m_Matchers);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<RuleMatcher>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UQuery.UQueryMatcher.NativeFieldInfoPtr_m_Matchers), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400077E RID: 1918
			private static readonly IntPtr NativeFieldInfoPtr_m_Matchers;

			// Token: 0x0400077F RID: 1919
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

			// Token: 0x04000780 RID: 1920
			private static readonly IntPtr NativeMethodInfoPtr_Traverse_Public_Virtual_Void_VisualElement_0;

			// Token: 0x04000781 RID: 1921
			private static readonly IntPtr NativeMethodInfoPtr_OnRuleMatchedElement_Protected_Virtual_New_Boolean_RuleMatcher_VisualElement_0;

			// Token: 0x04000782 RID: 1922
			private static readonly IntPtr NativeMethodInfoPtr_NoProcessResult_Private_Static_Void_VisualElement_MatchResultInfo_0;

			// Token: 0x04000783 RID: 1923
			private static readonly IntPtr NativeMethodInfoPtr_TraverseRecursive_Public_Virtual_Void_VisualElement_Int32_0;

			// Token: 0x04000784 RID: 1924
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_New_Void_VisualElement_List_1_RuleMatcher_0;

			// Token: 0x020000D0 RID: 208
			[ObfuscatedName("UnityEngine.UIElements.UQuery/UQueryMatcher/<>c")]
			[Serializable]
			public sealed class ObjectCompilerGeneratedNPrivateSealedObAc2ViMaUnique : Object
			{
				// Token: 0x06000A60 RID: 2656 RVA: 0x00035790 File Offset: 0x00033990
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedObAc2ViMaUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UQuery.UQueryMatcher.ObjectCompilerGeneratedNPrivateSealedObAc2ViMaUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQuery.UQueryMatcher.ObjectCompilerGeneratedNPrivateSealedObAc2ViMaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000A61 RID: 2657 RVA: 0x000357DC File Offset: 0x000339DC
				[CallerCount(14744)]
				[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _TraverseRecursive_b__5_0(VisualElement e, UnityEngine.UIElements.StyleSheets.MatchResultInfo i)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQuery.UQueryMatcher.ObjectCompilerGeneratedNPrivateSealedObAc2ViMaUnique.NativeMethodInfoPtr__TraverseRecursive_b__5_0_Internal_Void_VisualElement_MatchResultInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000A62 RID: 2658 RVA: 0x00035848 File Offset: 0x00033A48
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedObAc2ViMaUnique()
				{
					Il2CppClassPointerStore<UQuery.UQueryMatcher.ObjectCompilerGeneratedNPrivateSealedObAc2ViMaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UQuery.UQueryMatcher>.NativeClassPtr, "<>c");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UQuery.UQueryMatcher.ObjectCompilerGeneratedNPrivateSealedObAc2ViMaUnique>.NativeClassPtr);
					UQuery.UQueryMatcher.ObjectCompilerGeneratedNPrivateSealedObAc2ViMaUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UQuery.UQueryMatcher.ObjectCompilerGeneratedNPrivateSealedObAc2ViMaUnique>.NativeClassPtr, "<>9");
					UQuery.UQueryMatcher.ObjectCompilerGeneratedNPrivateSealedObAc2ViMaUnique.NativeFieldInfoPtr___9__5_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UQuery.UQueryMatcher.ObjectCompilerGeneratedNPrivateSealedObAc2ViMaUnique>.NativeClassPtr, "<>9__5_0");
					UQuery.UQueryMatcher.ObjectCompilerGeneratedNPrivateSealedObAc2ViMaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQuery.UQueryMatcher.ObjectCompilerGeneratedNPrivateSealedObAc2ViMaUnique>.NativeClassPtr, 100664609);
					UQuery.UQueryMatcher.ObjectCompilerGeneratedNPrivateSealedObAc2ViMaUnique.NativeMethodInfoPtr__TraverseRecursive_b__5_0_Internal_Void_VisualElement_MatchResultInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQuery.UQueryMatcher.ObjectCompilerGeneratedNPrivateSealedObAc2ViMaUnique>.NativeClassPtr, 100664610);
				}

				// Token: 0x06000A63 RID: 2659 RVA: 0x000022B4 File Offset: 0x000004B4
				public ObjectCompilerGeneratedNPrivateSealedObAc2ViMaUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x1700030F RID: 783
				// (get) Token: 0x06000A64 RID: 2660 RVA: 0x000358C4 File Offset: 0x00033AC4
				// (set) Token: 0x06000A65 RID: 2661 RVA: 0x000358EF File Offset: 0x00033AEF
				public unsafe static UQuery.UQueryMatcher.ObjectCompilerGeneratedNPrivateSealedObAc2ViMaUnique __9
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(UQuery.UQueryMatcher.ObjectCompilerGeneratedNPrivateSealedObAc2ViMaUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<UQuery.UQueryMatcher.ObjectCompilerGeneratedNPrivateSealedObAc2ViMaUnique>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(UQuery.UQueryMatcher.ObjectCompilerGeneratedNPrivateSealedObAc2ViMaUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000310 RID: 784
				// (get) Token: 0x06000A66 RID: 2662 RVA: 0x00035904 File Offset: 0x00033B04
				// (set) Token: 0x06000A67 RID: 2663 RVA: 0x0003592F File Offset: 0x00033B2F
				public unsafe static Action<VisualElement, UnityEngine.UIElements.StyleSheets.MatchResultInfo> __9__5_0
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(UQuery.UQueryMatcher.ObjectCompilerGeneratedNPrivateSealedObAc2ViMaUnique.NativeFieldInfoPtr___9__5_0, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<VisualElement, UnityEngine.UIElements.StyleSheets.MatchResultInfo>>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(UQuery.UQueryMatcher.ObjectCompilerGeneratedNPrivateSealedObAc2ViMaUnique.NativeFieldInfoPtr___9__5_0, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000785 RID: 1925
				private static readonly IntPtr NativeFieldInfoPtr___9;

				// Token: 0x04000786 RID: 1926
				private static readonly IntPtr NativeFieldInfoPtr___9__5_0;

				// Token: 0x04000787 RID: 1927
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x04000788 RID: 1928
				private static readonly IntPtr NativeMethodInfoPtr__TraverseRecursive_b__5_0_Internal_Void_VisualElement_MatchResultInfo_0;
			}

			// Token: 0x020000D1 RID: 209
			[Serializable]
			public sealed class <>c
			{
			}
		}

		// Token: 0x020000D2 RID: 210
		public class SingleQueryMatcher : UQuery.UQueryMatcher
		{
			// Token: 0x17000312 RID: 786
			// (get) Token: 0x06000A68 RID: 2664 RVA: 0x00035944 File Offset: 0x00033B44
			// (set) Token: 0x06000A69 RID: 2665 RVA: 0x0003599C File Offset: 0x00033B9C
			public unsafe VisualElement match
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQuery.SingleQueryMatcher.NativeMethodInfoPtr_get_match_Public_get_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQuery.SingleQueryMatcher.NativeMethodInfoPtr_set_match_Public_set_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x06000A6A RID: 2666 RVA: 0x000359F8 File Offset: 0x00033BF8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 632978, XrefRangeEnd = 632981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Run(VisualElement root, List<RuleMatcher> matchers)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(root);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(matchers);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UQuery.SingleQueryMatcher.NativeMethodInfoPtr_Run_Public_Virtual_Void_VisualElement_List_1_RuleMatcher_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A6B RID: 2667 RVA: 0x00035A74 File Offset: 0x00033C74
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 632981, RefRangeEnd = 632982, XrefRangeStart = 632981, XrefRangeEnd = 632981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool IsInUse()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQuery.SingleQueryMatcher.NativeMethodInfoPtr_IsInUse_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000A6C RID: 2668 RVA: 0x00035AC4 File Offset: 0x00033CC4
			[CallerCount(0)]
			public unsafe virtual UQuery.SingleQueryMatcher CreateNew()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UQuery.SingleQueryMatcher.NativeMethodInfoPtr_CreateNew_Public_Abstract_Virtual_New_SingleQueryMatcher_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UQuery.SingleQueryMatcher>(intPtr3) : null;
			}

			// Token: 0x06000A6D RID: 2669 RVA: 0x00035B28 File Offset: 0x00033D28
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SingleQueryMatcher()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UQuery.SingleQueryMatcher>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQuery.SingleQueryMatcher.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A6E RID: 2670 RVA: 0x00035B74 File Offset: 0x00033D74
			// Note: this type is marked as 'beforefieldinit'.
			static SingleQueryMatcher()
			{
				Il2CppClassPointerStore<UQuery.SingleQueryMatcher>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UQuery>.NativeClassPtr, "SingleQueryMatcher");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UQuery.SingleQueryMatcher>.NativeClassPtr);
				UQuery.SingleQueryMatcher.NativeFieldInfoPtr_field_Private_VisualElement_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UQuery.SingleQueryMatcher>.NativeClassPtr, "<match>k__BackingField");
				UQuery.SingleQueryMatcher.NativeMethodInfoPtr_get_match_Public_get_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQuery.SingleQueryMatcher>.NativeClassPtr, 100664611);
				UQuery.SingleQueryMatcher.NativeMethodInfoPtr_set_match_Public_set_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQuery.SingleQueryMatcher>.NativeClassPtr, 100664612);
				UQuery.SingleQueryMatcher.NativeMethodInfoPtr_Run_Public_Virtual_Void_VisualElement_List_1_RuleMatcher_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQuery.SingleQueryMatcher>.NativeClassPtr, 100664613);
				UQuery.SingleQueryMatcher.NativeMethodInfoPtr_IsInUse_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQuery.SingleQueryMatcher>.NativeClassPtr, 100664614);
				UQuery.SingleQueryMatcher.NativeMethodInfoPtr_CreateNew_Public_Abstract_Virtual_New_SingleQueryMatcher_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQuery.SingleQueryMatcher>.NativeClassPtr, 100664615);
				UQuery.SingleQueryMatcher.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQuery.SingleQueryMatcher>.NativeClassPtr, 100664616);
			}

			// Token: 0x06000A6F RID: 2671 RVA: 0x00035C2B File Offset: 0x00033E2B
			public SingleQueryMatcher(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000311 RID: 785
			// (get) Token: 0x06000A70 RID: 2672 RVA: 0x00035C34 File Offset: 0x00033E34
			// (set) Token: 0x06000A71 RID: 2673 RVA: 0x00035C68 File Offset: 0x00033E68
			public unsafe VisualElement field_Private_VisualElement_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UQuery.SingleQueryMatcher.NativeFieldInfoPtr_field_Private_VisualElement_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UQuery.SingleQueryMatcher.NativeFieldInfoPtr_field_Private_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000789 RID: 1929
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_VisualElement_0;

			// Token: 0x0400078A RID: 1930
			private static readonly IntPtr NativeMethodInfoPtr_get_match_Public_get_VisualElement_0;

			// Token: 0x0400078B RID: 1931
			private static readonly IntPtr NativeMethodInfoPtr_set_match_Public_set_Void_VisualElement_0;

			// Token: 0x0400078C RID: 1932
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Void_VisualElement_List_1_RuleMatcher_0;

			// Token: 0x0400078D RID: 1933
			private static readonly IntPtr NativeMethodInfoPtr_IsInUse_Public_Boolean_0;

			// Token: 0x0400078E RID: 1934
			private static readonly IntPtr NativeMethodInfoPtr_CreateNew_Public_Abstract_Virtual_New_SingleQueryMatcher_0;

			// Token: 0x0400078F RID: 1935
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
		}

		// Token: 0x020000D3 RID: 211
		public class FirstQueryMatcher : UQuery.SingleQueryMatcher
		{
			// Token: 0x06000A72 RID: 2674 RVA: 0x00035C90 File Offset: 0x00033E90
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 632982, XrefRangeEnd = 632983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool OnRuleMatchedElement(RuleMatcher matcher, VisualElement element)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(matcher));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(element);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UQuery.FirstQueryMatcher.NativeMethodInfoPtr_OnRuleMatchedElement_Protected_Virtual_Boolean_RuleMatcher_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000A73 RID: 2675 RVA: 0x00035D20 File Offset: 0x00033F20
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 632983, XrefRangeEnd = 632987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override UQuery.SingleQueryMatcher CreateNew()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UQuery.FirstQueryMatcher.NativeMethodInfoPtr_CreateNew_Public_Virtual_SingleQueryMatcher_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UQuery.SingleQueryMatcher>(intPtr3) : null;
			}

			// Token: 0x06000A74 RID: 2676 RVA: 0x00035D84 File Offset: 0x00033F84
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FirstQueryMatcher()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UQuery.FirstQueryMatcher>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQuery.FirstQueryMatcher.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A75 RID: 2677 RVA: 0x00035DD0 File Offset: 0x00033FD0
			// Note: this type is marked as 'beforefieldinit'.
			static FirstQueryMatcher()
			{
				Il2CppClassPointerStore<UQuery.FirstQueryMatcher>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UQuery>.NativeClassPtr, "FirstQueryMatcher");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UQuery.FirstQueryMatcher>.NativeClassPtr);
				UQuery.FirstQueryMatcher.NativeFieldInfoPtr_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UQuery.FirstQueryMatcher>.NativeClassPtr, "Instance");
				UQuery.FirstQueryMatcher.NativeMethodInfoPtr_OnRuleMatchedElement_Protected_Virtual_Boolean_RuleMatcher_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQuery.FirstQueryMatcher>.NativeClassPtr, 100664617);
				UQuery.FirstQueryMatcher.NativeMethodInfoPtr_CreateNew_Public_Virtual_SingleQueryMatcher_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQuery.FirstQueryMatcher>.NativeClassPtr, 100664618);
				UQuery.FirstQueryMatcher.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQuery.FirstQueryMatcher>.NativeClassPtr, 100664619);
			}

			// Token: 0x06000A76 RID: 2678 RVA: 0x00035E4B File Offset: 0x0003404B
			public FirstQueryMatcher(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000313 RID: 787
			// (get) Token: 0x06000A77 RID: 2679 RVA: 0x00035E54 File Offset: 0x00034054
			// (set) Token: 0x06000A78 RID: 2680 RVA: 0x00035E7F File Offset: 0x0003407F
			public unsafe static UQuery.FirstQueryMatcher Instance
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UQuery.FirstQueryMatcher.NativeFieldInfoPtr_Instance, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UQuery.FirstQueryMatcher>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UQuery.FirstQueryMatcher.NativeFieldInfoPtr_Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000790 RID: 1936
			private static readonly IntPtr NativeFieldInfoPtr_Instance;

			// Token: 0x04000791 RID: 1937
			private static readonly IntPtr NativeMethodInfoPtr_OnRuleMatchedElement_Protected_Virtual_Boolean_RuleMatcher_VisualElement_0;

			// Token: 0x04000792 RID: 1938
			private static readonly IntPtr NativeMethodInfoPtr_CreateNew_Public_Virtual_SingleQueryMatcher_0;

			// Token: 0x04000793 RID: 1939
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000D4 RID: 212
		public class LastQueryMatcher : UQuery.SingleQueryMatcher
		{
		}

		// Token: 0x020000D5 RID: 213
		public class IndexQueryMatcher : UQuery.SingleQueryMatcher
		{
		}
	}
}
