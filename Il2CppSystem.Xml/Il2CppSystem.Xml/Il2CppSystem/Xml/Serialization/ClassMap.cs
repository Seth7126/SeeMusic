using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x02000146 RID: 326
	public class ClassMap : ObjectMap
	{
		// Token: 0x060019E1 RID: 6625 RVA: 0x00090288 File Offset: 0x0008E488
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 521408, RefRangeEnd = 521409, XrefRangeStart = 521373, XrefRangeEnd = 521408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddMember(XmlTypeMapMember member)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClassMap.NativeMethodInfoPtr_AddMember_Public_Void_XmlTypeMapMember_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060019E2 RID: 6626 RVA: 0x000902E4 File Offset: 0x0008E4E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 521409, XrefRangeEnd = 521415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterFlatList(XmlTypeMapMemberExpandable member)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClassMap.NativeMethodInfoPtr_RegisterFlatList_Private_Void_XmlTypeMapMemberExpandable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060019E3 RID: 6627 RVA: 0x00090340 File Offset: 0x0008E540
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 521427, RefRangeEnd = 521428, XrefRangeStart = 521415, XrefRangeEnd = 521427, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTypeMapMemberAttribute GetAttribute(string name, string ns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClassMap.NativeMethodInfoPtr_GetAttribute_Public_XmlTypeMapMemberAttribute_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTypeMapMemberAttribute>(intPtr3) : null;
		}

		// Token: 0x060019E4 RID: 6628 RVA: 0x000903C8 File Offset: 0x0008E5C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 521428, XrefRangeEnd = 521454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTypeMapElementInfo GetElement(string name, string ns, int minimalOrder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minimalOrder;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClassMap.NativeMethodInfoPtr_GetElement_Public_XmlTypeMapElementInfo_String_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTypeMapElementInfo>(intPtr3) : null;
		}

		// Token: 0x060019E5 RID: 6629 RVA: 0x00090460 File Offset: 0x0008E660
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 521454, XrefRangeEnd = 521481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTypeMapElementInfo GetElement(string name, string ns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClassMap.NativeMethodInfoPtr_GetElement_Public_XmlTypeMapElementInfo_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTypeMapElementInfo>(intPtr3) : null;
		}

		// Token: 0x060019E6 RID: 6630 RVA: 0x000904E8 File Offset: 0x0008E6E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 521481, XrefRangeEnd = 521491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string BuildKey(string name, string ns, int explicitOrder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref explicitOrder;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClassMap.NativeMethodInfoPtr_BuildKey_Private_String_String_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x060019E7 RID: 6631 RVA: 0x00090578 File Offset: 0x0008E778
		public unsafe bool IsOrderDependentMap
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 521491, XrefRangeEnd = 521525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClassMap.NativeMethodInfoPtr_get_IsOrderDependentMap_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x060019E8 RID: 6632 RVA: 0x000905C8 File Offset: 0x0008E7C8
		public unsafe XmlTypeMapMemberAnyElement DefaultAnyElementMember
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClassMap.NativeMethodInfoPtr_get_DefaultAnyElementMember_Public_get_XmlTypeMapMemberAnyElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTypeMapMemberAnyElement>(intPtr3) : null;
			}
		}

		// Token: 0x17000853 RID: 2131
		// (get) Token: 0x060019E9 RID: 6633 RVA: 0x00090620 File Offset: 0x0008E820
		public unsafe XmlTypeMapMemberAnyAttribute DefaultAnyAttributeMember
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClassMap.NativeMethodInfoPtr_get_DefaultAnyAttributeMember_Public_get_XmlTypeMapMemberAnyAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTypeMapMemberAnyAttribute>(intPtr3) : null;
			}
		}

		// Token: 0x17000854 RID: 2132
		// (get) Token: 0x060019EA RID: 6634 RVA: 0x00090678 File Offset: 0x0008E878
		public unsafe XmlTypeMapMemberNamespaces NamespaceDeclarations
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClassMap.NativeMethodInfoPtr_get_NamespaceDeclarations_Public_get_XmlTypeMapMemberNamespaces_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTypeMapMemberNamespaces>(intPtr3) : null;
			}
		}

		// Token: 0x17000855 RID: 2133
		// (get) Token: 0x060019EB RID: 6635 RVA: 0x000906D0 File Offset: 0x0008E8D0
		public unsafe ICollection AttributeMembers
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 521554, RefRangeEnd = 521555, XrefRangeStart = 521525, XrefRangeEnd = 521554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClassMap.NativeMethodInfoPtr_get_AttributeMembers_Public_get_ICollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection>(intPtr3) : null;
			}
		}

		// Token: 0x17000856 RID: 2134
		// (get) Token: 0x060019EC RID: 6636 RVA: 0x00090728 File Offset: 0x0008E928
		public unsafe ICollection ElementMembers
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClassMap.NativeMethodInfoPtr_get_ElementMembers_Public_get_ICollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection>(intPtr3) : null;
			}
		}

		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x060019ED RID: 6637 RVA: 0x00090780 File Offset: 0x0008E980
		public unsafe ArrayList AllMembers
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClassMap.NativeMethodInfoPtr_get_AllMembers_Public_get_ArrayList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr3) : null;
			}
		}

		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x060019EE RID: 6638 RVA: 0x000907D8 File Offset: 0x0008E9D8
		public unsafe ArrayList FlatLists
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClassMap.NativeMethodInfoPtr_get_FlatLists_Public_get_ArrayList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr3) : null;
			}
		}

		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x060019EF RID: 6639 RVA: 0x00090830 File Offset: 0x0008EA30
		public unsafe ArrayList ListMembers
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClassMap.NativeMethodInfoPtr_get_ListMembers_Public_get_ArrayList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr3) : null;
			}
		}

		// Token: 0x1700085A RID: 2138
		// (get) Token: 0x060019F0 RID: 6640 RVA: 0x00090888 File Offset: 0x0008EA88
		public unsafe XmlTypeMapMember XmlTextCollector
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClassMap.NativeMethodInfoPtr_get_XmlTextCollector_Public_get_XmlTypeMapMember_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTypeMapMember>(intPtr3) : null;
			}
		}

		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x060019F1 RID: 6641 RVA: 0x000908E0 File Offset: 0x0008EAE0
		public unsafe XmlTypeMapMember ReturnMember
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClassMap.NativeMethodInfoPtr_get_ReturnMember_Public_get_XmlTypeMapMember_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTypeMapMember>(intPtr3) : null;
			}
		}

		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x060019F2 RID: 6642 RVA: 0x00090938 File Offset: 0x0008EB38
		public unsafe XmlQualifiedName SimpleContentBaseType
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 521567, RefRangeEnd = 521568, XrefRangeStart = 521555, XrefRangeEnd = 521567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClassMap.NativeMethodInfoPtr_get_SimpleContentBaseType_Public_get_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr3) : null;
			}
		}

		// Token: 0x060019F3 RID: 6643 RVA: 0x00090990 File Offset: 0x0008EB90
		[CallerCount(0)]
		public unsafe void SetCanBeSimpleType(bool can)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref can;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClassMap.NativeMethodInfoPtr_SetCanBeSimpleType_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x060019F4 RID: 6644 RVA: 0x000909E4 File Offset: 0x0008EBE4
		public unsafe bool HasSimpleContent
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 521573, RefRangeEnd = 521576, XrefRangeStart = 521568, XrefRangeEnd = 521573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClassMap.NativeMethodInfoPtr_get_HasSimpleContent_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060019F5 RID: 6645 RVA: 0x00090A34 File Offset: 0x0008EC34
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 521588, RefRangeEnd = 521589, XrefRangeStart = 521576, XrefRangeEnd = 521588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ClassMap()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ClassMap>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClassMap.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060019F6 RID: 6646 RVA: 0x00090A80 File Offset: 0x0008EC80
		// Note: this type is marked as 'beforefieldinit'.
		static ClassMap()
		{
			Il2CppClassPointerStore<ClassMap>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "ClassMap");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ClassMap>.NativeClassPtr);
			ClassMap.NativeFieldInfoPtr__elements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClassMap>.NativeClassPtr, "_elements");
			ClassMap.NativeFieldInfoPtr__elementMembers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClassMap>.NativeClassPtr, "_elementMembers");
			ClassMap.NativeFieldInfoPtr__attributeMembers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClassMap>.NativeClassPtr, "_attributeMembers");
			ClassMap.NativeFieldInfoPtr__attributeMembersArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClassMap>.NativeClassPtr, "_attributeMembersArray");
			ClassMap.NativeFieldInfoPtr__flatLists = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClassMap>.NativeClassPtr, "_flatLists");
			ClassMap.NativeFieldInfoPtr__allMembers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClassMap>.NativeClassPtr, "_allMembers");
			ClassMap.NativeFieldInfoPtr__membersWithDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClassMap>.NativeClassPtr, "_membersWithDefault");
			ClassMap.NativeFieldInfoPtr__listMembers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClassMap>.NativeClassPtr, "_listMembers");
			ClassMap.NativeFieldInfoPtr__defaultAnyElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClassMap>.NativeClassPtr, "_defaultAnyElement");
			ClassMap.NativeFieldInfoPtr__defaultAnyAttribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClassMap>.NativeClassPtr, "_defaultAnyAttribute");
			ClassMap.NativeFieldInfoPtr__namespaceDeclarations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClassMap>.NativeClassPtr, "_namespaceDeclarations");
			ClassMap.NativeFieldInfoPtr__xmlTextCollector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClassMap>.NativeClassPtr, "_xmlTextCollector");
			ClassMap.NativeFieldInfoPtr__returnMember = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClassMap>.NativeClassPtr, "_returnMember");
			ClassMap.NativeFieldInfoPtr__ignoreMemberNamespace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClassMap>.NativeClassPtr, "_ignoreMemberNamespace");
			ClassMap.NativeFieldInfoPtr__canBeSimpleType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClassMap>.NativeClassPtr, "_canBeSimpleType");
			ClassMap.NativeFieldInfoPtr__isOrderDependentMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClassMap>.NativeClassPtr, "_isOrderDependentMap");
			ClassMap.NativeMethodInfoPtr_AddMember_Public_Void_XmlTypeMapMember_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClassMap>.NativeClassPtr, 100666953);
			ClassMap.NativeMethodInfoPtr_RegisterFlatList_Private_Void_XmlTypeMapMemberExpandable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClassMap>.NativeClassPtr, 100666954);
			ClassMap.NativeMethodInfoPtr_GetAttribute_Public_XmlTypeMapMemberAttribute_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClassMap>.NativeClassPtr, 100666955);
			ClassMap.NativeMethodInfoPtr_GetElement_Public_XmlTypeMapElementInfo_String_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClassMap>.NativeClassPtr, 100666956);
			ClassMap.NativeMethodInfoPtr_GetElement_Public_XmlTypeMapElementInfo_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClassMap>.NativeClassPtr, 100666957);
			ClassMap.NativeMethodInfoPtr_BuildKey_Private_String_String_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClassMap>.NativeClassPtr, 100666958);
			ClassMap.NativeMethodInfoPtr_get_IsOrderDependentMap_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClassMap>.NativeClassPtr, 100666959);
			ClassMap.NativeMethodInfoPtr_get_DefaultAnyElementMember_Public_get_XmlTypeMapMemberAnyElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClassMap>.NativeClassPtr, 100666960);
			ClassMap.NativeMethodInfoPtr_get_DefaultAnyAttributeMember_Public_get_XmlTypeMapMemberAnyAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClassMap>.NativeClassPtr, 100666961);
			ClassMap.NativeMethodInfoPtr_get_NamespaceDeclarations_Public_get_XmlTypeMapMemberNamespaces_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClassMap>.NativeClassPtr, 100666962);
			ClassMap.NativeMethodInfoPtr_get_AttributeMembers_Public_get_ICollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClassMap>.NativeClassPtr, 100666963);
			ClassMap.NativeMethodInfoPtr_get_ElementMembers_Public_get_ICollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClassMap>.NativeClassPtr, 100666964);
			ClassMap.NativeMethodInfoPtr_get_AllMembers_Public_get_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClassMap>.NativeClassPtr, 100666965);
			ClassMap.NativeMethodInfoPtr_get_FlatLists_Public_get_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClassMap>.NativeClassPtr, 100666966);
			ClassMap.NativeMethodInfoPtr_get_ListMembers_Public_get_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClassMap>.NativeClassPtr, 100666967);
			ClassMap.NativeMethodInfoPtr_get_XmlTextCollector_Public_get_XmlTypeMapMember_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClassMap>.NativeClassPtr, 100666968);
			ClassMap.NativeMethodInfoPtr_get_ReturnMember_Public_get_XmlTypeMapMember_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClassMap>.NativeClassPtr, 100666969);
			ClassMap.NativeMethodInfoPtr_get_SimpleContentBaseType_Public_get_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClassMap>.NativeClassPtr, 100666970);
			ClassMap.NativeMethodInfoPtr_SetCanBeSimpleType_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClassMap>.NativeClassPtr, 100666971);
			ClassMap.NativeMethodInfoPtr_get_HasSimpleContent_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClassMap>.NativeClassPtr, 100666972);
			ClassMap.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClassMap>.NativeClassPtr, 100666973);
		}

		// Token: 0x060019F7 RID: 6647 RVA: 0x00090D94 File Offset: 0x0008EF94
		public ClassMap(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x060019F8 RID: 6648 RVA: 0x00090DA0 File Offset: 0x0008EFA0
		// (set) Token: 0x060019F9 RID: 6649 RVA: 0x00090DD4 File Offset: 0x0008EFD4
		public unsafe Hashtable _elements
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClassMap.NativeFieldInfoPtr__elements);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClassMap.NativeFieldInfoPtr__elements), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x060019FA RID: 6650 RVA: 0x00090DFC File Offset: 0x0008EFFC
		// (set) Token: 0x060019FB RID: 6651 RVA: 0x00090E30 File Offset: 0x0008F030
		public unsafe ArrayList _elementMembers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClassMap.NativeFieldInfoPtr__elementMembers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClassMap.NativeFieldInfoPtr__elementMembers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x060019FC RID: 6652 RVA: 0x00090E58 File Offset: 0x0008F058
		// (set) Token: 0x060019FD RID: 6653 RVA: 0x00090E8C File Offset: 0x0008F08C
		public unsafe Hashtable _attributeMembers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClassMap.NativeFieldInfoPtr__attributeMembers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClassMap.NativeFieldInfoPtr__attributeMembers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x060019FE RID: 6654 RVA: 0x00090EB4 File Offset: 0x0008F0B4
		// (set) Token: 0x060019FF RID: 6655 RVA: 0x00090EE8 File Offset: 0x0008F0E8
		public unsafe Il2CppReferenceArray<XmlTypeMapMemberAttribute> _attributeMembersArray
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClassMap.NativeFieldInfoPtr__attributeMembersArray);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XmlTypeMapMemberAttribute>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClassMap.NativeFieldInfoPtr__attributeMembersArray), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x06001A00 RID: 6656 RVA: 0x00090F10 File Offset: 0x0008F110
		// (set) Token: 0x06001A01 RID: 6657 RVA: 0x00090F44 File Offset: 0x0008F144
		public unsafe ArrayList _flatLists
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClassMap.NativeFieldInfoPtr__flatLists);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClassMap.NativeFieldInfoPtr__flatLists), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x06001A02 RID: 6658 RVA: 0x00090F6C File Offset: 0x0008F16C
		// (set) Token: 0x06001A03 RID: 6659 RVA: 0x00090FA0 File Offset: 0x0008F1A0
		public unsafe ArrayList _allMembers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClassMap.NativeFieldInfoPtr__allMembers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClassMap.NativeFieldInfoPtr__allMembers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x06001A04 RID: 6660 RVA: 0x00090FC8 File Offset: 0x0008F1C8
		// (set) Token: 0x06001A05 RID: 6661 RVA: 0x00090FFC File Offset: 0x0008F1FC
		public unsafe ArrayList _membersWithDefault
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClassMap.NativeFieldInfoPtr__membersWithDefault);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClassMap.NativeFieldInfoPtr__membersWithDefault), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x06001A06 RID: 6662 RVA: 0x00091024 File Offset: 0x0008F224
		// (set) Token: 0x06001A07 RID: 6663 RVA: 0x00091058 File Offset: 0x0008F258
		public unsafe ArrayList _listMembers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClassMap.NativeFieldInfoPtr__listMembers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClassMap.NativeFieldInfoPtr__listMembers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000849 RID: 2121
		// (get) Token: 0x06001A08 RID: 6664 RVA: 0x00091080 File Offset: 0x0008F280
		// (set) Token: 0x06001A09 RID: 6665 RVA: 0x000910B4 File Offset: 0x0008F2B4
		public unsafe XmlTypeMapMemberAnyElement _defaultAnyElement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClassMap.NativeFieldInfoPtr__defaultAnyElement);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlTypeMapMemberAnyElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClassMap.NativeFieldInfoPtr__defaultAnyElement), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700084A RID: 2122
		// (get) Token: 0x06001A0A RID: 6666 RVA: 0x000910DC File Offset: 0x0008F2DC
		// (set) Token: 0x06001A0B RID: 6667 RVA: 0x00091110 File Offset: 0x0008F310
		public unsafe XmlTypeMapMemberAnyAttribute _defaultAnyAttribute
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClassMap.NativeFieldInfoPtr__defaultAnyAttribute);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlTypeMapMemberAnyAttribute>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClassMap.NativeFieldInfoPtr__defaultAnyAttribute), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x06001A0C RID: 6668 RVA: 0x00091138 File Offset: 0x0008F338
		// (set) Token: 0x06001A0D RID: 6669 RVA: 0x0009116C File Offset: 0x0008F36C
		public unsafe XmlTypeMapMemberNamespaces _namespaceDeclarations
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClassMap.NativeFieldInfoPtr__namespaceDeclarations);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlTypeMapMemberNamespaces>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClassMap.NativeFieldInfoPtr__namespaceDeclarations), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x06001A0E RID: 6670 RVA: 0x00091194 File Offset: 0x0008F394
		// (set) Token: 0x06001A0F RID: 6671 RVA: 0x000911C8 File Offset: 0x0008F3C8
		public unsafe XmlTypeMapMember _xmlTextCollector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClassMap.NativeFieldInfoPtr__xmlTextCollector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlTypeMapMember>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClassMap.NativeFieldInfoPtr__xmlTextCollector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x06001A10 RID: 6672 RVA: 0x000911F0 File Offset: 0x0008F3F0
		// (set) Token: 0x06001A11 RID: 6673 RVA: 0x00091224 File Offset: 0x0008F424
		public unsafe XmlTypeMapMember _returnMember
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClassMap.NativeFieldInfoPtr__returnMember);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlTypeMapMember>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClassMap.NativeFieldInfoPtr__returnMember), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x06001A12 RID: 6674 RVA: 0x0009124C File Offset: 0x0008F44C
		// (set) Token: 0x06001A13 RID: 6675 RVA: 0x00091274 File Offset: 0x0008F474
		public unsafe bool _ignoreMemberNamespace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClassMap.NativeFieldInfoPtr__ignoreMemberNamespace);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClassMap.NativeFieldInfoPtr__ignoreMemberNamespace)) = value;
			}
		}

		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x06001A14 RID: 6676 RVA: 0x00091298 File Offset: 0x0008F498
		// (set) Token: 0x06001A15 RID: 6677 RVA: 0x000912C0 File Offset: 0x0008F4C0
		public unsafe bool _canBeSimpleType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClassMap.NativeFieldInfoPtr__canBeSimpleType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClassMap.NativeFieldInfoPtr__canBeSimpleType)) = value;
			}
		}

		// Token: 0x17000850 RID: 2128
		// (get) Token: 0x06001A16 RID: 6678 RVA: 0x000912E4 File Offset: 0x0008F4E4
		// (set) Token: 0x06001A17 RID: 6679 RVA: 0x00091316 File Offset: 0x0008F516
		public Nullable<bool> _isOrderDependentMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClassMap.NativeFieldInfoPtr__isOrderDependentMap);
				return new Nullable<bool>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<bool>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClassMap.NativeFieldInfoPtr__isOrderDependentMap), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<bool>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x0400151E RID: 5406
		private static readonly IntPtr NativeFieldInfoPtr__elements;

		// Token: 0x0400151F RID: 5407
		private static readonly IntPtr NativeFieldInfoPtr__elementMembers;

		// Token: 0x04001520 RID: 5408
		private static readonly IntPtr NativeFieldInfoPtr__attributeMembers;

		// Token: 0x04001521 RID: 5409
		private static readonly IntPtr NativeFieldInfoPtr__attributeMembersArray;

		// Token: 0x04001522 RID: 5410
		private static readonly IntPtr NativeFieldInfoPtr__flatLists;

		// Token: 0x04001523 RID: 5411
		private static readonly IntPtr NativeFieldInfoPtr__allMembers;

		// Token: 0x04001524 RID: 5412
		private static readonly IntPtr NativeFieldInfoPtr__membersWithDefault;

		// Token: 0x04001525 RID: 5413
		private static readonly IntPtr NativeFieldInfoPtr__listMembers;

		// Token: 0x04001526 RID: 5414
		private static readonly IntPtr NativeFieldInfoPtr__defaultAnyElement;

		// Token: 0x04001527 RID: 5415
		private static readonly IntPtr NativeFieldInfoPtr__defaultAnyAttribute;

		// Token: 0x04001528 RID: 5416
		private static readonly IntPtr NativeFieldInfoPtr__namespaceDeclarations;

		// Token: 0x04001529 RID: 5417
		private static readonly IntPtr NativeFieldInfoPtr__xmlTextCollector;

		// Token: 0x0400152A RID: 5418
		private static readonly IntPtr NativeFieldInfoPtr__returnMember;

		// Token: 0x0400152B RID: 5419
		private static readonly IntPtr NativeFieldInfoPtr__ignoreMemberNamespace;

		// Token: 0x0400152C RID: 5420
		private static readonly IntPtr NativeFieldInfoPtr__canBeSimpleType;

		// Token: 0x0400152D RID: 5421
		private static readonly IntPtr NativeFieldInfoPtr__isOrderDependentMap;

		// Token: 0x0400152E RID: 5422
		private static readonly IntPtr NativeMethodInfoPtr_AddMember_Public_Void_XmlTypeMapMember_0;

		// Token: 0x0400152F RID: 5423
		private static readonly IntPtr NativeMethodInfoPtr_RegisterFlatList_Private_Void_XmlTypeMapMemberExpandable_0;

		// Token: 0x04001530 RID: 5424
		private static readonly IntPtr NativeMethodInfoPtr_GetAttribute_Public_XmlTypeMapMemberAttribute_String_String_0;

		// Token: 0x04001531 RID: 5425
		private static readonly IntPtr NativeMethodInfoPtr_GetElement_Public_XmlTypeMapElementInfo_String_String_Int32_0;

		// Token: 0x04001532 RID: 5426
		private static readonly IntPtr NativeMethodInfoPtr_GetElement_Public_XmlTypeMapElementInfo_String_String_0;

		// Token: 0x04001533 RID: 5427
		private static readonly IntPtr NativeMethodInfoPtr_BuildKey_Private_String_String_String_Int32_0;

		// Token: 0x04001534 RID: 5428
		private static readonly IntPtr NativeMethodInfoPtr_get_IsOrderDependentMap_Public_get_Boolean_0;

		// Token: 0x04001535 RID: 5429
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultAnyElementMember_Public_get_XmlTypeMapMemberAnyElement_0;

		// Token: 0x04001536 RID: 5430
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultAnyAttributeMember_Public_get_XmlTypeMapMemberAnyAttribute_0;

		// Token: 0x04001537 RID: 5431
		private static readonly IntPtr NativeMethodInfoPtr_get_NamespaceDeclarations_Public_get_XmlTypeMapMemberNamespaces_0;

		// Token: 0x04001538 RID: 5432
		private static readonly IntPtr NativeMethodInfoPtr_get_AttributeMembers_Public_get_ICollection_0;

		// Token: 0x04001539 RID: 5433
		private static readonly IntPtr NativeMethodInfoPtr_get_ElementMembers_Public_get_ICollection_0;

		// Token: 0x0400153A RID: 5434
		private static readonly IntPtr NativeMethodInfoPtr_get_AllMembers_Public_get_ArrayList_0;

		// Token: 0x0400153B RID: 5435
		private static readonly IntPtr NativeMethodInfoPtr_get_FlatLists_Public_get_ArrayList_0;

		// Token: 0x0400153C RID: 5436
		private static readonly IntPtr NativeMethodInfoPtr_get_ListMembers_Public_get_ArrayList_0;

		// Token: 0x0400153D RID: 5437
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlTextCollector_Public_get_XmlTypeMapMember_0;

		// Token: 0x0400153E RID: 5438
		private static readonly IntPtr NativeMethodInfoPtr_get_ReturnMember_Public_get_XmlTypeMapMember_0;

		// Token: 0x0400153F RID: 5439
		private static readonly IntPtr NativeMethodInfoPtr_get_SimpleContentBaseType_Public_get_XmlQualifiedName_0;

		// Token: 0x04001540 RID: 5440
		private static readonly IntPtr NativeMethodInfoPtr_SetCanBeSimpleType_Public_Void_Boolean_0;

		// Token: 0x04001541 RID: 5441
		private static readonly IntPtr NativeMethodInfoPtr_get_HasSimpleContent_Public_get_Boolean_0;

		// Token: 0x04001542 RID: 5442
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
