using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace UnityEngine.UIElements
{
	// Token: 0x020000DA RID: 218
	public sealed class UQueryBuilder<T> : ValueType where T : VisualElement
	{
		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06000AAE RID: 2734 RVA: 0x00036F40 File Offset: 0x00035140
		public unsafe List<StyleSelector> styleSelectors
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 633162, XrefRangeEnd = 633169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryBuilder<T>.NativeMethodInfoPtr_get_styleSelectors_Private_get_List_1_StyleSelector_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<StyleSelector>>(intPtr3) : null;
			}
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06000AAF RID: 2735 RVA: 0x00036F9C File Offset: 0x0003519C
		public unsafe List<StyleSelectorPart> parts
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 633176, RefRangeEnd = 633177, XrefRangeStart = 633169, XrefRangeEnd = 633176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryBuilder<T>.NativeMethodInfoPtr_get_parts_Private_get_List_1_StyleSelectorPart_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<StyleSelectorPart>>(intPtr3) : null;
			}
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x00036FF8 File Offset: 0x000351F8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 633187, RefRangeEnd = 633190, XrefRangeStart = 633177, XrefRangeEnd = 633187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UQueryBuilder(VisualElement visualElement)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UQueryBuilder<T>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(visualElement);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryBuilder<T>.NativeMethodInfoPtr__ctor_Public_Void_VisualElement_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x00037060 File Offset: 0x00035260
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 633190, XrefRangeEnd = 633196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UQueryBuilder<T> Class(string classname)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(classname);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryBuilder<T>.NativeMethodInfoPtr_Class_Public_UQueryBuilder_1_T_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new UQueryBuilder<T>(intPtr);
			}
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x000370C8 File Offset: 0x000352C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 633196, XrefRangeEnd = 633202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UQueryBuilder<T> Name(string id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryBuilder<T>.NativeMethodInfoPtr_Name_Public_UQueryBuilder_1_T_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new UQueryBuilder<T>(intPtr);
			}
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x00037130 File Offset: 0x00035330
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 633211, RefRangeEnd = 633212, XrefRangeStart = 633202, XrefRangeEnd = 633211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UQueryBuilder<T2> OfType<T2>(string name = null, string className = null) where T2 : VisualElement
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(className);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryBuilder<T2>.MethodInfoStoreGeneric_OfType_Public_UQueryBuilder_1_T2_String_String_0.Pointer, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new UQueryBuilder<T2>(intPtr);
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x000371B0 File Offset: 0x000353B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 633212, XrefRangeEnd = 633224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UQueryBuilder<T> SingleBaseType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryBuilder<T>.NativeMethodInfoPtr_SingleBaseType_Internal_UQueryBuilder_1_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new UQueryBuilder<T>(intPtr);
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x00037200 File Offset: 0x00035400
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 633229, RefRangeEnd = 633230, XrefRangeStart = 633224, XrefRangeEnd = 633229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddClass(string c)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(c);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryBuilder<T>.NativeMethodInfoPtr_AddClass_Private_Void_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x00037260 File Offset: 0x00035460
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 633235, RefRangeEnd = 633236, XrefRangeStart = 633230, XrefRangeEnd = 633235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddName(string id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryBuilder<T>.NativeMethodInfoPtr_AddName_Private_Void_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x000372C0 File Offset: 0x000354C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 633251, RefRangeEnd = 633252, XrefRangeStart = 633236, XrefRangeEnd = 633251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddType<T2>() where T2 : VisualElement
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryBuilder<T2>.MethodInfoStoreGeneric_AddType_Private_Void_0.Pointer, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x00037308 File Offset: 0x00035508
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 633252, XrefRangeEnd = 633256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UQueryBuilder<T2> AddRelationship<T2>(StyleSelectorRelationship relationship) where T2 : VisualElement
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref relationship;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryBuilder<T2>.MethodInfoStoreGeneric_AddRelationship_Private_UQueryBuilder_1_T2_StyleSelectorRelationship_0.Pointer, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new UQueryBuilder<T2>(intPtr);
			}
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x0003736C File Offset: 0x0003556C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 633256, XrefRangeEnd = 633261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddPseudoStatesRuleIfNecessasy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryBuilder<T>.NativeMethodInfoPtr_AddPseudoStatesRuleIfNecessasy_Private_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x000373B4 File Offset: 0x000355B4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 633283, RefRangeEnd = 633285, XrefRangeStart = 633261, XrefRangeEnd = 633283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FinishSelector()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryBuilder<T>.NativeMethodInfoPtr_FinishSelector_Private_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x000373FC File Offset: 0x000355FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 633285, XrefRangeEnd = 633288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CurrentSelectorEmpty()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryBuilder<T>.NativeMethodInfoPtr_CurrentSelectorEmpty_Private_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x00037454 File Offset: 0x00035654
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 633309, RefRangeEnd = 633310, XrefRangeStart = 633288, XrefRangeEnd = 633309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FinishCurrentSelector()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryBuilder<T>.NativeMethodInfoPtr_FinishCurrentSelector_Private_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x0003749C File Offset: 0x0003569C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 633325, RefRangeEnd = 633326, XrefRangeStart = 633310, XrefRangeEnd = 633325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UQueryState<T> Build()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryBuilder<T>.NativeMethodInfoPtr_Build_Public_UQueryState_1_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new UQueryState<T>(intPtr);
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x000374EC File Offset: 0x000356EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 633333, RefRangeEnd = 633334, XrefRangeStart = 633326, XrefRangeEnd = 633333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ToList(List<T> results)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(results);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryBuilder<T>.NativeMethodInfoPtr_ToList_Public_Void_List_1_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x0003754C File Offset: 0x0003574C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 633356, RefRangeEnd = 633357, XrefRangeStart = 633334, XrefRangeEnd = 633356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(UQueryBuilder<T> other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(other));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryBuilder<T>.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_UQueryBuilder_1_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x000375C0 File Offset: 0x000357C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 633357, XrefRangeEnd = 633365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryBuilder<T>.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x0003762C File Offset: 0x0003582C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 633365, XrefRangeEnd = 633388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UQueryBuilder<T>.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x00037684 File Offset: 0x00035884
		// Note: this type is marked as 'beforefieldinit'.
		static UQueryBuilder()
		{
			Il2CppClassPointerStore<UQueryBuilder<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "UQueryBuilder`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UQueryBuilder<T>>.NativeClassPtr);
			UQueryBuilder<T>.NativeFieldInfoPtr_m_StyleSelectors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UQueryBuilder<T>>.NativeClassPtr, "m_StyleSelectors");
			UQueryBuilder<T>.NativeFieldInfoPtr_m_Parts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UQueryBuilder<T>>.NativeClassPtr, "m_Parts");
			UQueryBuilder<T>.NativeFieldInfoPtr_m_Element = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UQueryBuilder<T>>.NativeClassPtr, "m_Element");
			UQueryBuilder<T>.NativeFieldInfoPtr_m_Matchers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UQueryBuilder<T>>.NativeClassPtr, "m_Matchers");
			UQueryBuilder<T>.NativeFieldInfoPtr_m_Relationship = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UQueryBuilder<T>>.NativeClassPtr, "m_Relationship");
			UQueryBuilder<T>.NativeFieldInfoPtr_pseudoStatesMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UQueryBuilder<T>>.NativeClassPtr, "pseudoStatesMask");
			UQueryBuilder<T>.NativeFieldInfoPtr_negatedPseudoStatesMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UQueryBuilder<T>>.NativeClassPtr, "negatedPseudoStatesMask");
			UQueryBuilder<T>.NativeMethodInfoPtr_get_styleSelectors_Private_get_List_1_StyleSelector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryBuilder<T>>.NativeClassPtr, 100664647);
			UQueryBuilder<T>.NativeMethodInfoPtr_get_parts_Private_get_List_1_StyleSelectorPart_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryBuilder<T>>.NativeClassPtr, 100664648);
			UQueryBuilder<T>.NativeMethodInfoPtr__ctor_Public_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryBuilder<T>>.NativeClassPtr, 100664649);
			UQueryBuilder<T>.NativeMethodInfoPtr_Class_Public_UQueryBuilder_1_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryBuilder<T>>.NativeClassPtr, 100664650);
			UQueryBuilder<T>.NativeMethodInfoPtr_Name_Public_UQueryBuilder_1_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryBuilder<T>>.NativeClassPtr, 100664651);
			UQueryBuilder<T>.NativeMethodInfoPtr_OfType_Public_UQueryBuilder_1_T2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryBuilder<T>>.NativeClassPtr, 100664652);
			UQueryBuilder<T>.NativeMethodInfoPtr_SingleBaseType_Internal_UQueryBuilder_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryBuilder<T>>.NativeClassPtr, 100664653);
			UQueryBuilder<T>.NativeMethodInfoPtr_AddClass_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryBuilder<T>>.NativeClassPtr, 100664654);
			UQueryBuilder<T>.NativeMethodInfoPtr_AddName_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryBuilder<T>>.NativeClassPtr, 100664655);
			UQueryBuilder<T>.NativeMethodInfoPtr_AddType_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryBuilder<T>>.NativeClassPtr, 100664656);
			UQueryBuilder<T>.NativeMethodInfoPtr_AddRelationship_Private_UQueryBuilder_1_T2_StyleSelectorRelationship_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryBuilder<T>>.NativeClassPtr, 100664657);
			UQueryBuilder<T>.NativeMethodInfoPtr_AddPseudoStatesRuleIfNecessasy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryBuilder<T>>.NativeClassPtr, 100664658);
			UQueryBuilder<T>.NativeMethodInfoPtr_FinishSelector_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryBuilder<T>>.NativeClassPtr, 100664659);
			UQueryBuilder<T>.NativeMethodInfoPtr_CurrentSelectorEmpty_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryBuilder<T>>.NativeClassPtr, 100664660);
			UQueryBuilder<T>.NativeMethodInfoPtr_FinishCurrentSelector_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryBuilder<T>>.NativeClassPtr, 100664661);
			UQueryBuilder<T>.NativeMethodInfoPtr_Build_Public_UQueryState_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryBuilder<T>>.NativeClassPtr, 100664662);
			UQueryBuilder<T>.NativeMethodInfoPtr_ToList_Public_Void_List_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryBuilder<T>>.NativeClassPtr, 100664663);
			UQueryBuilder<T>.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_UQueryBuilder_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryBuilder<T>>.NativeClassPtr, 100664664);
			UQueryBuilder<T>.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryBuilder<T>>.NativeClassPtr, 100664665);
			UQueryBuilder<T>.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UQueryBuilder<T>>.NativeClassPtr, 100664666);
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x0000679C File Offset: 0x0000499C
		public UQueryBuilder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x0003790B File Offset: 0x00035B0B
		public UQueryBuilder()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UQueryBuilder<T>>.NativeClassPtr))
		{
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06000AC5 RID: 2757 RVA: 0x00037920 File Offset: 0x00035B20
		// (set) Token: 0x06000AC6 RID: 2758 RVA: 0x00037954 File Offset: 0x00035B54
		public unsafe List<StyleSelector> m_StyleSelectors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UQueryBuilder<T>.NativeFieldInfoPtr_m_StyleSelectors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<StyleSelector>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UQueryBuilder<T>.NativeFieldInfoPtr_m_StyleSelectors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06000AC7 RID: 2759 RVA: 0x0003797C File Offset: 0x00035B7C
		// (set) Token: 0x06000AC8 RID: 2760 RVA: 0x000379B0 File Offset: 0x00035BB0
		public unsafe List<StyleSelectorPart> m_Parts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UQueryBuilder<T>.NativeFieldInfoPtr_m_Parts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<StyleSelectorPart>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UQueryBuilder<T>.NativeFieldInfoPtr_m_Parts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06000AC9 RID: 2761 RVA: 0x000379D8 File Offset: 0x00035BD8
		// (set) Token: 0x06000ACA RID: 2762 RVA: 0x00037A0C File Offset: 0x00035C0C
		public unsafe VisualElement m_Element
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UQueryBuilder<T>.NativeFieldInfoPtr_m_Element);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UQueryBuilder<T>.NativeFieldInfoPtr_m_Element), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000ACB RID: 2763 RVA: 0x00037A34 File Offset: 0x00035C34
		// (set) Token: 0x06000ACC RID: 2764 RVA: 0x00037A68 File Offset: 0x00035C68
		public unsafe List<RuleMatcher> m_Matchers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UQueryBuilder<T>.NativeFieldInfoPtr_m_Matchers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<RuleMatcher>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UQueryBuilder<T>.NativeFieldInfoPtr_m_Matchers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000ACD RID: 2765 RVA: 0x00037A90 File Offset: 0x00035C90
		// (set) Token: 0x06000ACE RID: 2766 RVA: 0x00037AB8 File Offset: 0x00035CB8
		public unsafe StyleSelectorRelationship m_Relationship
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UQueryBuilder<T>.NativeFieldInfoPtr_m_Relationship);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UQueryBuilder<T>.NativeFieldInfoPtr_m_Relationship)) = value;
			}
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000ACF RID: 2767 RVA: 0x00037ADC File Offset: 0x00035CDC
		// (set) Token: 0x06000AD0 RID: 2768 RVA: 0x00037B04 File Offset: 0x00035D04
		public unsafe int pseudoStatesMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UQueryBuilder<T>.NativeFieldInfoPtr_pseudoStatesMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UQueryBuilder<T>.NativeFieldInfoPtr_pseudoStatesMask)) = value;
			}
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06000AD1 RID: 2769 RVA: 0x00037B28 File Offset: 0x00035D28
		// (set) Token: 0x06000AD2 RID: 2770 RVA: 0x00037B50 File Offset: 0x00035D50
		public unsafe int negatedPseudoStatesMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UQueryBuilder<T>.NativeFieldInfoPtr_negatedPseudoStatesMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UQueryBuilder<T>.NativeFieldInfoPtr_negatedPseudoStatesMask)) = value;
			}
		}

		// Token: 0x06000AD3 RID: 2771 RVA: 0x00003789 File Offset: 0x00001989
		public void AddClasses(Il2CppStringArray classes)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000AD4 RID: 2772 RVA: 0x00037B71 File Offset: 0x00035D71
		public void AddClasses(params string[] classes)
		{
			this.AddClasses(new Il2CppStringArray(classes));
		}

		// Token: 0x040007B6 RID: 1974
		private static readonly IntPtr NativeFieldInfoPtr_m_StyleSelectors;

		// Token: 0x040007B7 RID: 1975
		private static readonly IntPtr NativeFieldInfoPtr_m_Parts;

		// Token: 0x040007B8 RID: 1976
		private static readonly IntPtr NativeFieldInfoPtr_m_Element;

		// Token: 0x040007B9 RID: 1977
		private static readonly IntPtr NativeFieldInfoPtr_m_Matchers;

		// Token: 0x040007BA RID: 1978
		private static readonly IntPtr NativeFieldInfoPtr_m_Relationship;

		// Token: 0x040007BB RID: 1979
		private static readonly IntPtr NativeFieldInfoPtr_pseudoStatesMask;

		// Token: 0x040007BC RID: 1980
		private static readonly IntPtr NativeFieldInfoPtr_negatedPseudoStatesMask;

		// Token: 0x040007BD RID: 1981
		private static readonly IntPtr NativeMethodInfoPtr_get_styleSelectors_Private_get_List_1_StyleSelector_0;

		// Token: 0x040007BE RID: 1982
		private static readonly IntPtr NativeMethodInfoPtr_get_parts_Private_get_List_1_StyleSelectorPart_0;

		// Token: 0x040007BF RID: 1983
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_VisualElement_0;

		// Token: 0x040007C0 RID: 1984
		private static readonly IntPtr NativeMethodInfoPtr_Class_Public_UQueryBuilder_1_T_String_0;

		// Token: 0x040007C1 RID: 1985
		private static readonly IntPtr NativeMethodInfoPtr_Name_Public_UQueryBuilder_1_T_String_0;

		// Token: 0x040007C2 RID: 1986
		private static readonly IntPtr NativeMethodInfoPtr_OfType_Public_UQueryBuilder_1_T2_String_String_0;

		// Token: 0x040007C3 RID: 1987
		private static readonly IntPtr NativeMethodInfoPtr_SingleBaseType_Internal_UQueryBuilder_1_T_0;

		// Token: 0x040007C4 RID: 1988
		private static readonly IntPtr NativeMethodInfoPtr_AddClass_Private_Void_String_0;

		// Token: 0x040007C5 RID: 1989
		private static readonly IntPtr NativeMethodInfoPtr_AddName_Private_Void_String_0;

		// Token: 0x040007C6 RID: 1990
		private static readonly IntPtr NativeMethodInfoPtr_AddType_Private_Void_0;

		// Token: 0x040007C7 RID: 1991
		private static readonly IntPtr NativeMethodInfoPtr_AddRelationship_Private_UQueryBuilder_1_T2_StyleSelectorRelationship_0;

		// Token: 0x040007C8 RID: 1992
		private static readonly IntPtr NativeMethodInfoPtr_AddPseudoStatesRuleIfNecessasy_Private_Void_0;

		// Token: 0x040007C9 RID: 1993
		private static readonly IntPtr NativeMethodInfoPtr_FinishSelector_Private_Void_0;

		// Token: 0x040007CA RID: 1994
		private static readonly IntPtr NativeMethodInfoPtr_CurrentSelectorEmpty_Private_Boolean_0;

		// Token: 0x040007CB RID: 1995
		private static readonly IntPtr NativeMethodInfoPtr_FinishCurrentSelector_Private_Void_0;

		// Token: 0x040007CC RID: 1996
		private static readonly IntPtr NativeMethodInfoPtr_Build_Public_UQueryState_1_T_0;

		// Token: 0x040007CD RID: 1997
		private static readonly IntPtr NativeMethodInfoPtr_ToList_Public_Void_List_1_T_0;

		// Token: 0x040007CE RID: 1998
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_UQueryBuilder_1_T_0;

		// Token: 0x040007CF RID: 1999
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040007D0 RID: 2000
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x020000DB RID: 219
		private sealed class MethodInfoStoreGeneric_OfType_Public_UQueryBuilder_1_T2_String_String_0
		{
			// Token: 0x040007D1 RID: 2001
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(UQueryBuilder<T2>.NativeMethodInfoPtr_OfType_Public_UQueryBuilder_1_T2_String_String_0, Il2CppClassPointerStore<UQueryBuilder<T2>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T2>.NativeClassPtr)) }))));
		}

		// Token: 0x020000DC RID: 220
		private sealed class MethodInfoStoreGeneric_AddType_Private_Void_0
		{
			// Token: 0x040007D2 RID: 2002
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(UQueryBuilder<T2>.NativeMethodInfoPtr_AddType_Private_Void_0, Il2CppClassPointerStore<UQueryBuilder<T2>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T2>.NativeClassPtr)) }))));
		}

		// Token: 0x020000DD RID: 221
		private sealed class MethodInfoStoreGeneric_AddRelationship_Private_UQueryBuilder_1_T2_StyleSelectorRelationship_0
		{
			// Token: 0x040007D3 RID: 2003
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(UQueryBuilder<T2>.NativeMethodInfoPtr_AddRelationship_Private_UQueryBuilder_1_T2_StyleSelectorRelationship_0, Il2CppClassPointerStore<UQueryBuilder<T2>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T2>.NativeClassPtr)) }))));
		}
	}
}
