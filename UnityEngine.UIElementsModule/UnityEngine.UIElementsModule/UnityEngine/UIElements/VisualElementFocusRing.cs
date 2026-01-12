using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x020000F0 RID: 240
	public class VisualElementFocusRing : Object
	{
		// Token: 0x06000B38 RID: 2872 RVA: 0x000393B8 File Offset: 0x000375B8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 633794, RefRangeEnd = 633797, XrefRangeStart = 633784, XrefRangeEnd = 633794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VisualElementFocusRing(VisualElement root, VisualElementFocusRing.DefaultFocusOrder dfo = VisualElementFocusRing.DefaultFocusOrder.ChildOrder)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualElementFocusRing>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(root);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dfo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementFocusRing.NativeMethodInfoPtr__ctor_Public_Void_VisualElement_DefaultFocusOrder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06000B39 RID: 2873 RVA: 0x00039430 File Offset: 0x00037630
		public unsafe FocusController focusController
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementFocusRing.NativeMethodInfoPtr_get_focusController_Private_get_FocusController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FocusController>(intPtr3) : null;
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06000B3A RID: 2874 RVA: 0x00039488 File Offset: 0x00037688
		// (set) Token: 0x06000B3B RID: 2875 RVA: 0x000394D8 File Offset: 0x000376D8
		public unsafe VisualElementFocusRing.DefaultFocusOrder defaultFocusOrder
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementFocusRing.NativeMethodInfoPtr_get_defaultFocusOrder_Public_get_DefaultFocusOrder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementFocusRing.NativeMethodInfoPtr_set_defaultFocusOrder_Public_set_Void_DefaultFocusOrder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000B3C RID: 2876 RVA: 0x0003952C File Offset: 0x0003772C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 633797, XrefRangeEnd = 633840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int FocusRingAutoIndexSort(VisualElementFocusRing.FocusRingRecord a, VisualElementFocusRing.FocusRingRecord b)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(b);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementFocusRing.NativeMethodInfoPtr_FocusRingAutoIndexSort_Private_Int32_FocusRingRecord_FocusRingRecord_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000B3D RID: 2877 RVA: 0x000395AC File Offset: 0x000377AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 633840, XrefRangeEnd = 633841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int FocusRingSort(VisualElementFocusRing.FocusRingRecord a, VisualElementFocusRing.FocusRingRecord b)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(b);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementFocusRing.NativeMethodInfoPtr_FocusRingSort_Private_Int32_FocusRingRecord_FocusRingRecord_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000B3E RID: 2878 RVA: 0x0003962C File Offset: 0x0003782C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 633841, XrefRangeEnd = 633851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementFocusRing.NativeMethodInfoPtr_DoUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B3F RID: 2879 RVA: 0x00039670 File Offset: 0x00037870
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 633882, RefRangeEnd = 633885, XrefRangeStart = 633851, XrefRangeEnd = 633882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BuildRingForScopeRecursive(VisualElement ve, ref int scopeIndex, List<VisualElementFocusRing.FocusRingRecord> scopeList)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &scopeIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(scopeList);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementFocusRing.NativeMethodInfoPtr_BuildRingForScopeRecursive_Private_Void_VisualElement_byref_Int32_List_1_FocusRingRecord_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B40 RID: 2880 RVA: 0x000396F8 File Offset: 0x000378F8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 633917, RefRangeEnd = 633921, XrefRangeStart = 633885, XrefRangeEnd = 633917, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SortAndFlattenScopeLists(List<VisualElementFocusRing.FocusRingRecord> rootScopeList)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rootScopeList);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementFocusRing.NativeMethodInfoPtr_SortAndFlattenScopeLists_Private_Void_List_1_FocusRingRecord_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B41 RID: 2881 RVA: 0x00039754 File Offset: 0x00037954
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 633921, XrefRangeEnd = 633926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetFocusableInternalIndex(Focusable f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(f);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementFocusRing.NativeMethodInfoPtr_GetFocusableInternalIndex_Private_Int32_Focusable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B42 RID: 2882 RVA: 0x000397BC File Offset: 0x000379BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 633926, XrefRangeEnd = 633950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual FocusChangeDirection GetFocusChangeDirection(Focusable currentFocusable, EventBase e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(currentFocusable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementFocusRing.NativeMethodInfoPtr_GetFocusChangeDirection_Public_Virtual_Final_New_FocusChangeDirection_Focusable_EventBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FocusChangeDirection>(intPtr3) : null;
		}

		// Token: 0x06000B43 RID: 2883 RVA: 0x00039844 File Offset: 0x00037A44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 633950, XrefRangeEnd = 633974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static FocusChangeDirection GetKeyDownFocusChangeDirection(EventBase e)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementFocusRing.NativeMethodInfoPtr_GetKeyDownFocusChangeDirection_Internal_Static_FocusChangeDirection_EventBase_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FocusChangeDirection>(intPtr3) : null;
			}
		}

		// Token: 0x06000B44 RID: 2884 RVA: 0x000398A4 File Offset: 0x00037AA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 633974, XrefRangeEnd = 634047, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Focusable GetNextFocusable(Focusable currentFocusable, FocusChangeDirection direction)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(currentFocusable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(direction);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementFocusRing.NativeMethodInfoPtr_GetNextFocusable_Public_Virtual_Final_New_Focusable_Focusable_FocusChangeDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Focusable>(intPtr3) : null;
		}

		// Token: 0x06000B45 RID: 2885 RVA: 0x0003992C File Offset: 0x00037B2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 634047, XrefRangeEnd = 634052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Focusable GetNextFocusableInTree(VisualElement currentFocusable)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(currentFocusable);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementFocusRing.NativeMethodInfoPtr_GetNextFocusableInTree_Internal_Static_Focusable_VisualElement_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Focusable>(intPtr3) : null;
			}
		}

		// Token: 0x06000B46 RID: 2886 RVA: 0x0003998C File Offset: 0x00037B8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 634052, XrefRangeEnd = 634061, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Focusable GetPreviousFocusableInTree(VisualElement currentFocusable)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(currentFocusable);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementFocusRing.NativeMethodInfoPtr_GetPreviousFocusableInTree_Internal_Static_Focusable_VisualElement_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Focusable>(intPtr3) : null;
			}
		}

		// Token: 0x06000B47 RID: 2887 RVA: 0x000399EC File Offset: 0x00037BEC
		// Note: this type is marked as 'beforefieldinit'.
		static VisualElementFocusRing()
		{
			Il2CppClassPointerStore<VisualElementFocusRing>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "VisualElementFocusRing");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualElementFocusRing>.NativeClassPtr);
			VisualElementFocusRing.NativeFieldInfoPtr_root = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementFocusRing>.NativeClassPtr, "root");
			VisualElementFocusRing.NativeFieldInfoPtr_field_Private_DefaultFocusOrder_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementFocusRing>.NativeClassPtr, "<defaultFocusOrder>k__BackingField");
			VisualElementFocusRing.NativeFieldInfoPtr_m_FocusRing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementFocusRing>.NativeClassPtr, "m_FocusRing");
			VisualElementFocusRing.NativeMethodInfoPtr__ctor_Public_Void_VisualElement_DefaultFocusOrder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementFocusRing>.NativeClassPtr, 100664696);
			VisualElementFocusRing.NativeMethodInfoPtr_get_focusController_Private_get_FocusController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementFocusRing>.NativeClassPtr, 100664697);
			VisualElementFocusRing.NativeMethodInfoPtr_get_defaultFocusOrder_Public_get_DefaultFocusOrder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementFocusRing>.NativeClassPtr, 100664698);
			VisualElementFocusRing.NativeMethodInfoPtr_set_defaultFocusOrder_Public_set_Void_DefaultFocusOrder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementFocusRing>.NativeClassPtr, 100664699);
			VisualElementFocusRing.NativeMethodInfoPtr_FocusRingAutoIndexSort_Private_Int32_FocusRingRecord_FocusRingRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementFocusRing>.NativeClassPtr, 100664700);
			VisualElementFocusRing.NativeMethodInfoPtr_FocusRingSort_Private_Int32_FocusRingRecord_FocusRingRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementFocusRing>.NativeClassPtr, 100664701);
			VisualElementFocusRing.NativeMethodInfoPtr_DoUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementFocusRing>.NativeClassPtr, 100664702);
			VisualElementFocusRing.NativeMethodInfoPtr_BuildRingForScopeRecursive_Private_Void_VisualElement_byref_Int32_List_1_FocusRingRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementFocusRing>.NativeClassPtr, 100664703);
			VisualElementFocusRing.NativeMethodInfoPtr_SortAndFlattenScopeLists_Private_Void_List_1_FocusRingRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementFocusRing>.NativeClassPtr, 100664704);
			VisualElementFocusRing.NativeMethodInfoPtr_GetFocusableInternalIndex_Private_Int32_Focusable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementFocusRing>.NativeClassPtr, 100664705);
			VisualElementFocusRing.NativeMethodInfoPtr_GetFocusChangeDirection_Public_Virtual_Final_New_FocusChangeDirection_Focusable_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementFocusRing>.NativeClassPtr, 100664706);
			VisualElementFocusRing.NativeMethodInfoPtr_GetKeyDownFocusChangeDirection_Internal_Static_FocusChangeDirection_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementFocusRing>.NativeClassPtr, 100664707);
			VisualElementFocusRing.NativeMethodInfoPtr_GetNextFocusable_Public_Virtual_Final_New_Focusable_Focusable_FocusChangeDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementFocusRing>.NativeClassPtr, 100664708);
			VisualElementFocusRing.NativeMethodInfoPtr_GetNextFocusableInTree_Internal_Static_Focusable_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementFocusRing>.NativeClassPtr, 100664709);
			VisualElementFocusRing.NativeMethodInfoPtr_GetPreviousFocusableInTree_Internal_Static_Focusable_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementFocusRing>.NativeClassPtr, 100664710);
		}

		// Token: 0x06000B48 RID: 2888 RVA: 0x000022B4 File Offset: 0x000004B4
		public VisualElementFocusRing(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000B49 RID: 2889 RVA: 0x00039B84 File Offset: 0x00037D84
		// (set) Token: 0x06000B4A RID: 2890 RVA: 0x00039BB8 File Offset: 0x00037DB8
		public unsafe VisualElement root
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementFocusRing.NativeFieldInfoPtr_root);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementFocusRing.NativeFieldInfoPtr_root), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06000B4B RID: 2891 RVA: 0x00039BE0 File Offset: 0x00037DE0
		// (set) Token: 0x06000B4C RID: 2892 RVA: 0x00039C08 File Offset: 0x00037E08
		public unsafe VisualElementFocusRing.DefaultFocusOrder field_Private_DefaultFocusOrder_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementFocusRing.NativeFieldInfoPtr_field_Private_DefaultFocusOrder_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementFocusRing.NativeFieldInfoPtr_field_Private_DefaultFocusOrder_0)) = value;
			}
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000B4D RID: 2893 RVA: 0x00039C2C File Offset: 0x00037E2C
		// (set) Token: 0x06000B4E RID: 2894 RVA: 0x00039C60 File Offset: 0x00037E60
		public unsafe List<VisualElementFocusRing.FocusRingRecord> m_FocusRing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementFocusRing.NativeFieldInfoPtr_m_FocusRing);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<VisualElementFocusRing.FocusRingRecord>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementFocusRing.NativeFieldInfoPtr_m_FocusRing), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000831 RID: 2097
		private static readonly IntPtr NativeFieldInfoPtr_root;

		// Token: 0x04000832 RID: 2098
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DefaultFocusOrder_0;

		// Token: 0x04000833 RID: 2099
		private static readonly IntPtr NativeFieldInfoPtr_m_FocusRing;

		// Token: 0x04000834 RID: 2100
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_VisualElement_DefaultFocusOrder_0;

		// Token: 0x04000835 RID: 2101
		private static readonly IntPtr NativeMethodInfoPtr_get_focusController_Private_get_FocusController_0;

		// Token: 0x04000836 RID: 2102
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultFocusOrder_Public_get_DefaultFocusOrder_0;

		// Token: 0x04000837 RID: 2103
		private static readonly IntPtr NativeMethodInfoPtr_set_defaultFocusOrder_Public_set_Void_DefaultFocusOrder_0;

		// Token: 0x04000838 RID: 2104
		private static readonly IntPtr NativeMethodInfoPtr_FocusRingAutoIndexSort_Private_Int32_FocusRingRecord_FocusRingRecord_0;

		// Token: 0x04000839 RID: 2105
		private static readonly IntPtr NativeMethodInfoPtr_FocusRingSort_Private_Int32_FocusRingRecord_FocusRingRecord_0;

		// Token: 0x0400083A RID: 2106
		private static readonly IntPtr NativeMethodInfoPtr_DoUpdate_Private_Void_0;

		// Token: 0x0400083B RID: 2107
		private static readonly IntPtr NativeMethodInfoPtr_BuildRingForScopeRecursive_Private_Void_VisualElement_byref_Int32_List_1_FocusRingRecord_0;

		// Token: 0x0400083C RID: 2108
		private static readonly IntPtr NativeMethodInfoPtr_SortAndFlattenScopeLists_Private_Void_List_1_FocusRingRecord_0;

		// Token: 0x0400083D RID: 2109
		private static readonly IntPtr NativeMethodInfoPtr_GetFocusableInternalIndex_Private_Int32_Focusable_0;

		// Token: 0x0400083E RID: 2110
		private static readonly IntPtr NativeMethodInfoPtr_GetFocusChangeDirection_Public_Virtual_Final_New_FocusChangeDirection_Focusable_EventBase_0;

		// Token: 0x0400083F RID: 2111
		private static readonly IntPtr NativeMethodInfoPtr_GetKeyDownFocusChangeDirection_Internal_Static_FocusChangeDirection_EventBase_0;

		// Token: 0x04000840 RID: 2112
		private static readonly IntPtr NativeMethodInfoPtr_GetNextFocusable_Public_Virtual_Final_New_Focusable_Focusable_FocusChangeDirection_0;

		// Token: 0x04000841 RID: 2113
		private static readonly IntPtr NativeMethodInfoPtr_GetNextFocusableInTree_Internal_Static_Focusable_VisualElement_0;

		// Token: 0x04000842 RID: 2114
		private static readonly IntPtr NativeMethodInfoPtr_GetPreviousFocusableInTree_Internal_Static_Focusable_VisualElement_0;

		// Token: 0x020000F1 RID: 241
		public enum DefaultFocusOrder
		{
			// Token: 0x04000844 RID: 2116
			ChildOrder,
			// Token: 0x04000845 RID: 2117
			PositionXY,
			// Token: 0x04000846 RID: 2118
			PositionYX
		}

		// Token: 0x020000F2 RID: 242
		public class FocusRingRecord : Object
		{
			// Token: 0x06000B4F RID: 2895 RVA: 0x00039C88 File Offset: 0x00037E88
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FocusRingRecord()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualElementFocusRing.FocusRingRecord>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementFocusRing.FocusRingRecord.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B50 RID: 2896 RVA: 0x00039CD4 File Offset: 0x00037ED4
			// Note: this type is marked as 'beforefieldinit'.
			static FocusRingRecord()
			{
				Il2CppClassPointerStore<VisualElementFocusRing.FocusRingRecord>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VisualElementFocusRing>.NativeClassPtr, "FocusRingRecord");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualElementFocusRing.FocusRingRecord>.NativeClassPtr);
				VisualElementFocusRing.FocusRingRecord.NativeFieldInfoPtr_m_AutoIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementFocusRing.FocusRingRecord>.NativeClassPtr, "m_AutoIndex");
				VisualElementFocusRing.FocusRingRecord.NativeFieldInfoPtr_m_Focusable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementFocusRing.FocusRingRecord>.NativeClassPtr, "m_Focusable");
				VisualElementFocusRing.FocusRingRecord.NativeFieldInfoPtr_m_IsSlot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementFocusRing.FocusRingRecord>.NativeClassPtr, "m_IsSlot");
				VisualElementFocusRing.FocusRingRecord.NativeFieldInfoPtr_m_ScopeNavigationOrder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementFocusRing.FocusRingRecord>.NativeClassPtr, "m_ScopeNavigationOrder");
				VisualElementFocusRing.FocusRingRecord.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementFocusRing.FocusRingRecord>.NativeClassPtr, 100664711);
			}

			// Token: 0x06000B51 RID: 2897 RVA: 0x000022B4 File Offset: 0x000004B4
			public FocusRingRecord(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000347 RID: 839
			// (get) Token: 0x06000B52 RID: 2898 RVA: 0x00039D64 File Offset: 0x00037F64
			// (set) Token: 0x06000B53 RID: 2899 RVA: 0x00039D8C File Offset: 0x00037F8C
			public unsafe int m_AutoIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementFocusRing.FocusRingRecord.NativeFieldInfoPtr_m_AutoIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementFocusRing.FocusRingRecord.NativeFieldInfoPtr_m_AutoIndex)) = value;
				}
			}

			// Token: 0x17000348 RID: 840
			// (get) Token: 0x06000B54 RID: 2900 RVA: 0x00039DB0 File Offset: 0x00037FB0
			// (set) Token: 0x06000B55 RID: 2901 RVA: 0x00039DE4 File Offset: 0x00037FE4
			public unsafe Focusable m_Focusable
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementFocusRing.FocusRingRecord.NativeFieldInfoPtr_m_Focusable);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Focusable>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementFocusRing.FocusRingRecord.NativeFieldInfoPtr_m_Focusable), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000349 RID: 841
			// (get) Token: 0x06000B56 RID: 2902 RVA: 0x00039E0C File Offset: 0x0003800C
			// (set) Token: 0x06000B57 RID: 2903 RVA: 0x00039E34 File Offset: 0x00038034
			public unsafe bool m_IsSlot
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementFocusRing.FocusRingRecord.NativeFieldInfoPtr_m_IsSlot);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementFocusRing.FocusRingRecord.NativeFieldInfoPtr_m_IsSlot)) = value;
				}
			}

			// Token: 0x1700034A RID: 842
			// (get) Token: 0x06000B58 RID: 2904 RVA: 0x00039E58 File Offset: 0x00038058
			// (set) Token: 0x06000B59 RID: 2905 RVA: 0x00039E8C File Offset: 0x0003808C
			public unsafe List<VisualElementFocusRing.FocusRingRecord> m_ScopeNavigationOrder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementFocusRing.FocusRingRecord.NativeFieldInfoPtr_m_ScopeNavigationOrder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<VisualElementFocusRing.FocusRingRecord>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementFocusRing.FocusRingRecord.NativeFieldInfoPtr_m_ScopeNavigationOrder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000847 RID: 2119
			private static readonly IntPtr NativeFieldInfoPtr_m_AutoIndex;

			// Token: 0x04000848 RID: 2120
			private static readonly IntPtr NativeFieldInfoPtr_m_Focusable;

			// Token: 0x04000849 RID: 2121
			private static readonly IntPtr NativeFieldInfoPtr_m_IsSlot;

			// Token: 0x0400084A RID: 2122
			private static readonly IntPtr NativeFieldInfoPtr_m_ScopeNavigationOrder;

			// Token: 0x0400084B RID: 2123
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
