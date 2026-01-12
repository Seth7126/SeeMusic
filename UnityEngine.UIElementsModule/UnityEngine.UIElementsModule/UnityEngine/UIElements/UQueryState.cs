using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x020000D6 RID: 214
	public sealed class UQueryState<T> : ValueType where T : VisualElement
	{
		// Token: 0x06000A79 RID: 2681 RVA: 0x00035E94 File Offset: 0x00034094
		[CallerCount(141)]
		[CachedScanResults(RefRangeStart = 4319, RefRangeEnd = 4460, XrefRangeStart = 4319, XrefRangeEnd = 4460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UQueryState(VisualElement element, List<RuleMatcher> matchers)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UQueryState<T>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(matchers);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryState<T>.NativeMethodInfoPtr__ctor_Internal_Void_VisualElement_List_1_RuleMatcher_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A7A RID: 2682 RVA: 0x00035F14 File Offset: 0x00034114
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 633054, RefRangeEnd = 633062, XrefRangeStart = 633051, XrefRangeEnd = 633054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UQueryState<T> RebuildOn(VisualElement element)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryState<T>.NativeMethodInfoPtr_RebuildOn_Public_UQueryState_1_T_VisualElement_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new UQueryState<T>(intPtr);
			}
		}

		// Token: 0x06000A7B RID: 2683 RVA: 0x00035F7C File Offset: 0x0003417C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 633062, XrefRangeEnd = 633071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T Single(UQuery.SingleQueryMatcher matcher)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(matcher);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryState<T>.NativeMethodInfoPtr_Single_Private_T_SingleQueryMatcher_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x06000A7C RID: 2684 RVA: 0x00035FE8 File Offset: 0x000341E8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 633080, RefRangeEnd = 633085, XrefRangeStart = 633071, XrefRangeEnd = 633080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T First()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryState<T>.NativeMethodInfoPtr_First_Public_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06000A7D RID: 2685 RVA: 0x0003603C File Offset: 0x0003423C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 633130, RefRangeEnd = 633131, XrefRangeStart = 633085, XrefRangeEnd = 633130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ToList(List<T> results)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(results);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryState<T>.NativeMethodInfoPtr_ToList_Public_Void_List_1_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A7E RID: 2686 RVA: 0x0003609C File Offset: 0x0003429C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 633131, XrefRangeEnd = 633133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UQueryState<T>.Enumerator GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryState<T>.NativeMethodInfoPtr_GetEnumerator_Public_Enumerator_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new UQueryState<T>.Enumerator(intPtr);
		}

		// Token: 0x06000A7F RID: 2687 RVA: 0x000360EC File Offset: 0x000342EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 633133, XrefRangeEnd = 633142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator<T> System_Collections_Generic_IEnumerable_T__GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryState<T>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_T__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<T>>(intPtr3) : null;
		}

		// Token: 0x06000A80 RID: 2688 RVA: 0x00036148 File Offset: 0x00034348
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryState<T>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000A81 RID: 2689 RVA: 0x000361A4 File Offset: 0x000343A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 633142, XrefRangeEnd = 633143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(UQueryState<T> other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(other));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryState<T>.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_UQueryState_1_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A82 RID: 2690 RVA: 0x00036218 File Offset: 0x00034418
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 633143, XrefRangeEnd = 633156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryState<T>.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A83 RID: 2691 RVA: 0x00036284 File Offset: 0x00034484
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 633156, XrefRangeEnd = 633162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryState<T>.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A84 RID: 2692 RVA: 0x000362DC File Offset: 0x000344DC
		// Note: this type is marked as 'beforefieldinit'.
		static UQueryState()
		{
			Il2CppClassPointerStore<UQueryState<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "UQueryState`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UQueryState<T>>.NativeClassPtr);
			UQueryState<T>.NativeFieldInfoPtr_s_Action = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UQueryState<T>>.NativeClassPtr, "s_Action");
			UQueryState<T>.NativeFieldInfoPtr_m_Element = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UQueryState<T>>.NativeClassPtr, "m_Element");
			UQueryState<T>.NativeFieldInfoPtr_m_Matchers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UQueryState<T>>.NativeClassPtr, "m_Matchers");
			UQueryState<T>.NativeFieldInfoPtr_s_List = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UQueryState<T>>.NativeClassPtr, "s_List");
			UQueryState<T>.NativeFieldInfoPtr_s_EnumerationList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UQueryState<T>>.NativeClassPtr, "s_EnumerationList");
			UQueryState<T>.NativeMethodInfoPtr__ctor_Internal_Void_VisualElement_List_1_RuleMatcher_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryState<T>>.NativeClassPtr, 100664621);
			UQueryState<T>.NativeMethodInfoPtr_RebuildOn_Public_UQueryState_1_T_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryState<T>>.NativeClassPtr, 100664622);
			UQueryState<T>.NativeMethodInfoPtr_Single_Private_T_SingleQueryMatcher_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryState<T>>.NativeClassPtr, 100664623);
			UQueryState<T>.NativeMethodInfoPtr_First_Public_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryState<T>>.NativeClassPtr, 100664624);
			UQueryState<T>.NativeMethodInfoPtr_ToList_Public_Void_List_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryState<T>>.NativeClassPtr, 100664625);
			UQueryState<T>.NativeMethodInfoPtr_GetEnumerator_Public_Enumerator_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryState<T>>.NativeClassPtr, 100664626);
			UQueryState<T>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_T__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryState<T>>.NativeClassPtr, 100664627);
			UQueryState<T>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryState<T>>.NativeClassPtr, 100664628);
			UQueryState<T>.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_UQueryState_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryState<T>>.NativeClassPtr, 100664629);
			UQueryState<T>.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryState<T>>.NativeClassPtr, 100664630);
			UQueryState<T>.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryState<T>>.NativeClassPtr, 100664631);
		}

		// Token: 0x06000A85 RID: 2693 RVA: 0x0000679C File Offset: 0x0000499C
		public UQueryState(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000A86 RID: 2694 RVA: 0x00036487 File Offset: 0x00034687
		public UQueryState()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UQueryState<T>>.NativeClassPtr))
		{
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000A87 RID: 2695 RVA: 0x0003649C File Offset: 0x0003469C
		// (set) Token: 0x06000A88 RID: 2696 RVA: 0x000364C7 File Offset: 0x000346C7
		public unsafe static UQueryState<T>.ActionQueryMatcher s_Action
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UQueryState<T>.NativeFieldInfoPtr_s_Action, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UQueryState<T>.ActionQueryMatcher>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UQueryState<T>.NativeFieldInfoPtr_s_Action, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06000A89 RID: 2697 RVA: 0x000364DC File Offset: 0x000346DC
		// (set) Token: 0x06000A8A RID: 2698 RVA: 0x00036510 File Offset: 0x00034710
		public unsafe VisualElement m_Element
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UQueryState<T>.NativeFieldInfoPtr_m_Element);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UQueryState<T>.NativeFieldInfoPtr_m_Element), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06000A8B RID: 2699 RVA: 0x00036538 File Offset: 0x00034738
		// (set) Token: 0x06000A8C RID: 2700 RVA: 0x0003656C File Offset: 0x0003476C
		public unsafe List<RuleMatcher> m_Matchers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UQueryState<T>.NativeFieldInfoPtr_m_Matchers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<RuleMatcher>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UQueryState<T>.NativeFieldInfoPtr_m_Matchers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06000A8D RID: 2701 RVA: 0x00036594 File Offset: 0x00034794
		// (set) Token: 0x06000A8E RID: 2702 RVA: 0x000365BF File Offset: 0x000347BF
		public unsafe static UQueryState<T>.ListQueryMatcher<T> s_List
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UQueryState<T>.NativeFieldInfoPtr_s_List, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UQueryState<T>.ListQueryMatcher<T>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UQueryState<T>.NativeFieldInfoPtr_s_List, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06000A8F RID: 2703 RVA: 0x000365D4 File Offset: 0x000347D4
		// (set) Token: 0x06000A90 RID: 2704 RVA: 0x000365FF File Offset: 0x000347FF
		public unsafe static UQueryState<T>.ListQueryMatcher<VisualElement> s_EnumerationList
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UQueryState<T>.NativeFieldInfoPtr_s_EnumerationList, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UQueryState<T>.ListQueryMatcher<VisualElement>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UQueryState<T>.NativeFieldInfoPtr_s_EnumerationList, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000794 RID: 1940
		private static readonly IntPtr NativeFieldInfoPtr_s_Action;

		// Token: 0x04000795 RID: 1941
		private static readonly IntPtr NativeFieldInfoPtr_m_Element;

		// Token: 0x04000796 RID: 1942
		private static readonly IntPtr NativeFieldInfoPtr_m_Matchers;

		// Token: 0x04000797 RID: 1943
		private static readonly IntPtr NativeFieldInfoPtr_s_List;

		// Token: 0x04000798 RID: 1944
		private static readonly IntPtr NativeFieldInfoPtr_s_EnumerationList;

		// Token: 0x04000799 RID: 1945
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_VisualElement_List_1_RuleMatcher_0;

		// Token: 0x0400079A RID: 1946
		private static readonly IntPtr NativeMethodInfoPtr_RebuildOn_Public_UQueryState_1_T_VisualElement_0;

		// Token: 0x0400079B RID: 1947
		private static readonly IntPtr NativeMethodInfoPtr_Single_Private_T_SingleQueryMatcher_0;

		// Token: 0x0400079C RID: 1948
		private static readonly IntPtr NativeMethodInfoPtr_First_Public_T_0;

		// Token: 0x0400079D RID: 1949
		private static readonly IntPtr NativeMethodInfoPtr_ToList_Public_Void_List_1_T_0;

		// Token: 0x0400079E RID: 1950
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Enumerator_T_0;

		// Token: 0x0400079F RID: 1951
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_T__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_T_0;

		// Token: 0x040007A0 RID: 1952
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

		// Token: 0x040007A1 RID: 1953
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_UQueryState_1_T_0;

		// Token: 0x040007A2 RID: 1954
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040007A3 RID: 1955
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x020000D7 RID: 215
		public class ListQueryMatcher<TElement> : UQuery.UQueryMatcher where TElement : VisualElement
		{
			// Token: 0x1700031A RID: 794
			// (get) Token: 0x06000A91 RID: 2705 RVA: 0x00036614 File Offset: 0x00034814
			// (set) Token: 0x06000A92 RID: 2706 RVA: 0x0003666C File Offset: 0x0003486C
			public unsafe List<TElement> matches
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryState<T>.ListQueryMatcher<TElement>.NativeMethodInfoPtr_get_matches_Public_get_List_1_TElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<TElement>>(intPtr3) : null;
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryState<T>.ListQueryMatcher<TElement>.NativeMethodInfoPtr_set_matches_Public_set_Void_List_1_TElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x06000A93 RID: 2707 RVA: 0x000366C8 File Offset: 0x000348C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 632987, XrefRangeEnd = 632991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UQueryState<T>.ListQueryMatcher<TElement>.NativeMethodInfoPtr_OnRuleMatchedElement_Protected_Virtual_Boolean_RuleMatcher_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000A94 RID: 2708 RVA: 0x00036758 File Offset: 0x00034958
			[CallerCount(0)]
			public unsafe void Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryState<T>.ListQueryMatcher<TElement>.NativeMethodInfoPtr_Reset_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A95 RID: 2709 RVA: 0x0003679C File Offset: 0x0003499C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 606438, RefRangeEnd = 606439, XrefRangeStart = 606438, XrefRangeEnd = 606439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ListQueryMatcher()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UQueryState<T>.ListQueryMatcher<TElement>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryState<T>.ListQueryMatcher<TElement>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A96 RID: 2710 RVA: 0x000367E8 File Offset: 0x000349E8
			// Note: this type is marked as 'beforefieldinit'.
			static ListQueryMatcher()
			{
				Il2CppClassPointerStore<UQueryState<T>.ListQueryMatcher<TElement>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UQueryState<T>>.NativeClassPtr, "ListQueryMatcher`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UQueryState<T>.ListQueryMatcher<TElement>>.NativeClassPtr);
				UQueryState<T>.ListQueryMatcher<TElement>.NativeFieldInfoPtr_field_Private_List_1_TElement_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UQueryState<T>.ListQueryMatcher<TElement>>.NativeClassPtr, "<matches>k__BackingField");
				UQueryState<T>.ListQueryMatcher<TElement>.NativeMethodInfoPtr_get_matches_Public_get_List_1_TElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryState<T>.ListQueryMatcher<TElement>>.NativeClassPtr, 100664633);
				UQueryState<T>.ListQueryMatcher<TElement>.NativeMethodInfoPtr_set_matches_Public_set_Void_List_1_TElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryState<T>.ListQueryMatcher<TElement>>.NativeClassPtr, 100664634);
				UQueryState<T>.ListQueryMatcher<TElement>.NativeMethodInfoPtr_OnRuleMatchedElement_Protected_Virtual_Boolean_RuleMatcher_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryState<T>.ListQueryMatcher<TElement>>.NativeClassPtr, 100664635);
				UQueryState<T>.ListQueryMatcher<TElement>.NativeMethodInfoPtr_Reset_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryState<T>.ListQueryMatcher<TElement>>.NativeClassPtr, 100664636);
				UQueryState<T>.ListQueryMatcher<TElement>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryState<T>.ListQueryMatcher<TElement>>.NativeClassPtr, 100664637);
			}

			// Token: 0x06000A97 RID: 2711 RVA: 0x00035C2B File Offset: 0x00033E2B
			public ListQueryMatcher(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000319 RID: 793
			// (get) Token: 0x06000A98 RID: 2712 RVA: 0x000368D8 File Offset: 0x00034AD8
			// (set) Token: 0x06000A99 RID: 2713 RVA: 0x0003690C File Offset: 0x00034B0C
			public unsafe List<TElement> field_Private_List_1_TElement_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UQueryState<T>.ListQueryMatcher<TElement>.NativeFieldInfoPtr_field_Private_List_1_TElement_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TElement>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UQueryState<T>.ListQueryMatcher<TElement>.NativeFieldInfoPtr_field_Private_List_1_TElement_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040007A4 RID: 1956
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_List_1_TElement_0;

			// Token: 0x040007A5 RID: 1957
			private static readonly IntPtr NativeMethodInfoPtr_get_matches_Public_get_List_1_TElement_0;

			// Token: 0x040007A6 RID: 1958
			private static readonly IntPtr NativeMethodInfoPtr_set_matches_Public_set_Void_List_1_TElement_0;

			// Token: 0x040007A7 RID: 1959
			private static readonly IntPtr NativeMethodInfoPtr_OnRuleMatchedElement_Protected_Virtual_Boolean_RuleMatcher_VisualElement_0;

			// Token: 0x040007A8 RID: 1960
			private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Void_0;

			// Token: 0x040007A9 RID: 1961
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000D8 RID: 216
		public class ActionQueryMatcher : UQuery.UQueryMatcher
		{
			// Token: 0x1700031C RID: 796
			// (get) Token: 0x06000A9A RID: 2714 RVA: 0x00036934 File Offset: 0x00034B34
			public unsafe Action<T> callBack
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryState<T>.ActionQueryMatcher.NativeMethodInfoPtr_get_callBack_Internal_get_Action_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Action<T>>(intPtr3) : null;
				}
			}

			// Token: 0x06000A9B RID: 2715 RVA: 0x0003698C File Offset: 0x00034B8C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 632991, XrefRangeEnd = 632995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UQueryState<T>.ActionQueryMatcher.NativeMethodInfoPtr_OnRuleMatchedElement_Protected_Virtual_Boolean_RuleMatcher_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000A9C RID: 2716 RVA: 0x00036A1C File Offset: 0x00034C1C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 606438, RefRangeEnd = 606439, XrefRangeStart = 606438, XrefRangeEnd = 606439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ActionQueryMatcher()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UQueryState<T>.ActionQueryMatcher>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryState<T>.ActionQueryMatcher.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A9D RID: 2717 RVA: 0x00036A68 File Offset: 0x00034C68
			// Note: this type is marked as 'beforefieldinit'.
			static ActionQueryMatcher()
			{
				Il2CppClassPointerStore<UQueryState<T>.ActionQueryMatcher>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UQueryState<T>>.NativeClassPtr, "ActionQueryMatcher"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UQueryState<T>.ActionQueryMatcher>.NativeClassPtr);
				UQueryState<T>.ActionQueryMatcher.NativeFieldInfoPtr_field_Private_Action_1_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UQueryState<T>.ActionQueryMatcher>.NativeClassPtr, "<callBack>k__BackingField");
				UQueryState<T>.ActionQueryMatcher.NativeMethodInfoPtr_get_callBack_Internal_get_Action_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryState<T>.ActionQueryMatcher>.NativeClassPtr, 100664638);
				UQueryState<T>.ActionQueryMatcher.NativeMethodInfoPtr_OnRuleMatchedElement_Protected_Virtual_Boolean_RuleMatcher_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryState<T>.ActionQueryMatcher>.NativeClassPtr, 100664639);
				UQueryState<T>.ActionQueryMatcher.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryState<T>.ActionQueryMatcher>.NativeClassPtr, 100664640);
			}

			// Token: 0x06000A9E RID: 2718 RVA: 0x00035C2B File Offset: 0x00033E2B
			public ActionQueryMatcher(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700031B RID: 795
			// (get) Token: 0x06000A9F RID: 2719 RVA: 0x00036B20 File Offset: 0x00034D20
			// (set) Token: 0x06000AA0 RID: 2720 RVA: 0x00036B54 File Offset: 0x00034D54
			public unsafe Action<T> field_Private_Action_1_T_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UQueryState<T>.ActionQueryMatcher.NativeFieldInfoPtr_field_Private_Action_1_T_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UQueryState<T>.ActionQueryMatcher.NativeFieldInfoPtr_field_Private_Action_1_T_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040007AA RID: 1962
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Action_1_T_0;

			// Token: 0x040007AB RID: 1963
			private static readonly IntPtr NativeMethodInfoPtr_get_callBack_Internal_get_Action_1_T_0;

			// Token: 0x040007AC RID: 1964
			private static readonly IntPtr NativeMethodInfoPtr_OnRuleMatchedElement_Protected_Virtual_Boolean_RuleMatcher_VisualElement_0;

			// Token: 0x040007AD RID: 1965
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000D9 RID: 217
		public sealed class Enumerator : ValueType
		{
			// Token: 0x06000AA1 RID: 2721 RVA: 0x00036B7C File Offset: 0x00034D7C
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 633013, RefRangeEnd = 633016, XrefRangeStart = 632995, XrefRangeEnd = 633013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Enumerator(UQueryState<T> queryState)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UQueryState<T>.Enumerator>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(queryState));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryState<T>.Enumerator.NativeMethodInfoPtr__ctor_Internal_Void_UQueryState_1_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x1700031F RID: 799
			// (get) Token: 0x06000AA2 RID: 2722 RVA: 0x00036BE8 File Offset: 0x00034DE8
			public unsafe T Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 633016, XrefRangeEnd = 633021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryState<T>.Enumerator.NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
				}
			}

			// Token: 0x17000320 RID: 800
			// (get) Token: 0x06000AA3 RID: 2723 RVA: 0x00036C3C File Offset: 0x00034E3C
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 633021, XrefRangeEnd = 633027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryState<T>.Enumerator.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000AA4 RID: 2724 RVA: 0x00036C98 File Offset: 0x00034E98
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 633027, XrefRangeEnd = 633028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryState<T>.Enumerator.NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000AA5 RID: 2725 RVA: 0x00036CF0 File Offset: 0x00034EF0
			[CallerCount(0)]
			public unsafe void Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryState<T>.Enumerator.NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000AA6 RID: 2726 RVA: 0x00036D38 File Offset: 0x00034F38
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 633028, XrefRangeEnd = 633051, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryState<T>.Enumerator.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000AA7 RID: 2727 RVA: 0x00036D80 File Offset: 0x00034F80
			// Note: this type is marked as 'beforefieldinit'.
			static Enumerator()
			{
				Il2CppClassPointerStore<UQueryState<T>.Enumerator>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UQueryState<T>>.NativeClassPtr, "Enumerator"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UQueryState<T>.Enumerator>.NativeClassPtr);
				UQueryState<T>.Enumerator.NativeFieldInfoPtr_iterationList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UQueryState<T>.Enumerator>.NativeClassPtr, "iterationList");
				UQueryState<T>.Enumerator.NativeFieldInfoPtr_currentIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UQueryState<T>.Enumerator>.NativeClassPtr, "currentIndex");
				UQueryState<T>.Enumerator.NativeMethodInfoPtr__ctor_Internal_Void_UQueryState_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryState<T>.Enumerator>.NativeClassPtr, 100664641);
				UQueryState<T>.Enumerator.NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryState<T>.Enumerator>.NativeClassPtr, 100664642);
				UQueryState<T>.Enumerator.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryState<T>.Enumerator>.NativeClassPtr, 100664643);
				UQueryState<T>.Enumerator.NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryState<T>.Enumerator>.NativeClassPtr, 100664644);
				UQueryState<T>.Enumerator.NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryState<T>.Enumerator>.NativeClassPtr, 100664645);
				UQueryState<T>.Enumerator.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryState<T>.Enumerator>.NativeClassPtr, 100664646);
			}

			// Token: 0x06000AA8 RID: 2728 RVA: 0x0000679C File Offset: 0x0000499C
			public Enumerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000AA9 RID: 2729 RVA: 0x00036E86 File Offset: 0x00035086
			public Enumerator()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UQueryState<T>.Enumerator>.NativeClassPtr))
			{
			}

			// Token: 0x1700031D RID: 797
			// (get) Token: 0x06000AAA RID: 2730 RVA: 0x00036E98 File Offset: 0x00035098
			// (set) Token: 0x06000AAB RID: 2731 RVA: 0x00036ECC File Offset: 0x000350CC
			public unsafe List<VisualElement> iterationList
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UQueryState<T>.Enumerator.NativeFieldInfoPtr_iterationList);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<VisualElement>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UQueryState<T>.Enumerator.NativeFieldInfoPtr_iterationList), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700031E RID: 798
			// (get) Token: 0x06000AAC RID: 2732 RVA: 0x00036EF4 File Offset: 0x000350F4
			// (set) Token: 0x06000AAD RID: 2733 RVA: 0x00036F1C File Offset: 0x0003511C
			public unsafe int currentIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UQueryState<T>.Enumerator.NativeFieldInfoPtr_currentIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UQueryState<T>.Enumerator.NativeFieldInfoPtr_currentIndex)) = value;
				}
			}

			// Token: 0x040007AE RID: 1966
			private static readonly IntPtr NativeFieldInfoPtr_iterationList;

			// Token: 0x040007AF RID: 1967
			private static readonly IntPtr NativeFieldInfoPtr_currentIndex;

			// Token: 0x040007B0 RID: 1968
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_UQueryState_1_T_0;

			// Token: 0x040007B1 RID: 1969
			private static readonly IntPtr NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_T_0;

			// Token: 0x040007B2 RID: 1970
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x040007B3 RID: 1971
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0;

			// Token: 0x040007B4 RID: 1972
			private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0;

			// Token: 0x040007B5 RID: 1973
			private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;
		}
	}
}
