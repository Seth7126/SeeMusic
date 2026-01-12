using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x02000144 RID: 324
	public class XmlTypeMapping : XmlMapping
	{
		// Token: 0x060019B0 RID: 6576 RVA: 0x0008F360 File Offset: 0x0008D560
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 521227, RefRangeEnd = 521229, XrefRangeStart = 521217, XrefRangeEnd = 521227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTypeMapping(string elementName, string ns, TypeData typeData, string xmlType, string xmlTypeNamespace)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlTypeMapping>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(elementName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeData);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(xmlType);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(xmlTypeNamespace);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapping.NativeMethodInfoPtr__ctor_Internal_Void_String_String_TypeData_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x060019B1 RID: 6577 RVA: 0x0008F424 File Offset: 0x0008D624
		public unsafe string TypeFullName
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 521229, RefRangeEnd = 521230, XrefRangeStart = 521229, XrefRangeEnd = 521229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapping.NativeMethodInfoPtr_get_TypeFullName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x060019B2 RID: 6578 RVA: 0x0008F470 File Offset: 0x0008D670
		public unsafe TypeData TypeData
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapping.NativeMethodInfoPtr_get_TypeData_Internal_get_TypeData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeData>(intPtr3) : null;
			}
		}

		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x060019B3 RID: 6579 RVA: 0x0008F4C8 File Offset: 0x0008D6C8
		// (set) Token: 0x060019B4 RID: 6580 RVA: 0x0008F514 File Offset: 0x0008D714
		public unsafe string XmlType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapping.NativeMethodInfoPtr_get_XmlType_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapping.NativeMethodInfoPtr_set_XmlType_Internal_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x060019B5 RID: 6581 RVA: 0x0008F570 File Offset: 0x0008D770
		// (set) Token: 0x060019B6 RID: 6582 RVA: 0x0008F5BC File Offset: 0x0008D7BC
		public unsafe string XmlTypeNamespace
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 521232, RefRangeEnd = 521244, XrefRangeStart = 521230, XrefRangeEnd = 521232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapping.NativeMethodInfoPtr_get_XmlTypeNamespace_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapping.NativeMethodInfoPtr_set_XmlTypeNamespace_Internal_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x060019B7 RID: 6583 RVA: 0x0008F618 File Offset: 0x0008D818
		public unsafe bool HasXmlTypeNamespace
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 521244, RefRangeEnd = 521245, XrefRangeStart = 521244, XrefRangeEnd = 521244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapping.NativeMethodInfoPtr_get_HasXmlTypeNamespace_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x060019B8 RID: 6584 RVA: 0x0008F668 File Offset: 0x0008D868
		public unsafe ArrayList DerivedTypes
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapping.NativeMethodInfoPtr_get_DerivedTypes_Internal_get_ArrayList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr3) : null;
			}
		}

		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x060019B9 RID: 6585 RVA: 0x0008F6C0 File Offset: 0x0008D8C0
		public unsafe bool MultiReferenceType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapping.NativeMethodInfoPtr_get_MultiReferenceType_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x060019BA RID: 6586 RVA: 0x0008F710 File Offset: 0x0008D910
		// (set) Token: 0x060019BB RID: 6587 RVA: 0x0008F768 File Offset: 0x0008D968
		public unsafe XmlTypeMapping BaseMap
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapping.NativeMethodInfoPtr_get_BaseMap_Internal_get_XmlTypeMapping_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTypeMapping>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapping.NativeMethodInfoPtr_set_BaseMap_Internal_set_Void_XmlTypeMapping_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700083B RID: 2107
		// (set) Token: 0x060019BC RID: 6588 RVA: 0x0008F7C4 File Offset: 0x0008D9C4
		public unsafe bool IncludeInSchema
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapping.NativeMethodInfoPtr_set_IncludeInSchema_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x060019BD RID: 6589 RVA: 0x0008F818 File Offset: 0x0008DA18
		// (set) Token: 0x060019BE RID: 6590 RVA: 0x0008F868 File Offset: 0x0008DA68
		public unsafe bool IsNullable
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapping.NativeMethodInfoPtr_get_IsNullable_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapping.NativeMethodInfoPtr_set_IsNullable_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x060019BF RID: 6591 RVA: 0x0008F8BC File Offset: 0x0008DABC
		// (set) Token: 0x060019C0 RID: 6592 RVA: 0x0008F90C File Offset: 0x0008DB0C
		public unsafe bool IsAny
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapping.NativeMethodInfoPtr_get_IsAny_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapping.NativeMethodInfoPtr_set_IsAny_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060019C1 RID: 6593 RVA: 0x0008F960 File Offset: 0x0008DB60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 521245, XrefRangeEnd = 521255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTypeMapping GetRealTypeMap(Type objectType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapping.NativeMethodInfoPtr_GetRealTypeMap_Internal_XmlTypeMapping_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTypeMapping>(intPtr3) : null;
			}
		}

		// Token: 0x060019C2 RID: 6594 RVA: 0x0008F9D0 File Offset: 0x0008DBD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 521255, XrefRangeEnd = 521274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTypeMapping GetRealElementMap(string name, string ens)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ens);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapping.NativeMethodInfoPtr_GetRealElementMap_Internal_XmlTypeMapping_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTypeMapping>(intPtr3) : null;
		}

		// Token: 0x060019C3 RID: 6595 RVA: 0x0008FA58 File Offset: 0x0008DC58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 521274, XrefRangeEnd = 521280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateRoot(XmlQualifiedName qname)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qname);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapping.NativeMethodInfoPtr_UpdateRoot_Internal_Void_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060019C4 RID: 6596 RVA: 0x0008FAB4 File Offset: 0x0008DCB4
		// Note: this type is marked as 'beforefieldinit'.
		static XmlTypeMapping()
		{
			Il2CppClassPointerStore<XmlTypeMapping>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlTypeMapping");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlTypeMapping>.NativeClassPtr);
			XmlTypeMapping.NativeFieldInfoPtr_xmlType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTypeMapping>.NativeClassPtr, "xmlType");
			XmlTypeMapping.NativeFieldInfoPtr_xmlTypeNamespace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTypeMapping>.NativeClassPtr, "xmlTypeNamespace");
			XmlTypeMapping.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTypeMapping>.NativeClassPtr, "type");
			XmlTypeMapping.NativeFieldInfoPtr_baseMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTypeMapping>.NativeClassPtr, "baseMap");
			XmlTypeMapping.NativeFieldInfoPtr_multiReferenceType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTypeMapping>.NativeClassPtr, "multiReferenceType");
			XmlTypeMapping.NativeFieldInfoPtr_includeInSchema = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTypeMapping>.NativeClassPtr, "includeInSchema");
			XmlTypeMapping.NativeFieldInfoPtr_isNullable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTypeMapping>.NativeClassPtr, "isNullable");
			XmlTypeMapping.NativeFieldInfoPtr_isAny = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTypeMapping>.NativeClassPtr, "isAny");
			XmlTypeMapping.NativeFieldInfoPtr__derivedTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTypeMapping>.NativeClassPtr, "_derivedTypes");
			XmlTypeMapping.NativeMethodInfoPtr__ctor_Internal_Void_String_String_TypeData_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapping>.NativeClassPtr, 100666932);
			XmlTypeMapping.NativeMethodInfoPtr_get_TypeFullName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapping>.NativeClassPtr, 100666933);
			XmlTypeMapping.NativeMethodInfoPtr_get_TypeData_Internal_get_TypeData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapping>.NativeClassPtr, 100666934);
			XmlTypeMapping.NativeMethodInfoPtr_get_XmlType_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapping>.NativeClassPtr, 100666935);
			XmlTypeMapping.NativeMethodInfoPtr_set_XmlType_Internal_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapping>.NativeClassPtr, 100666936);
			XmlTypeMapping.NativeMethodInfoPtr_get_XmlTypeNamespace_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapping>.NativeClassPtr, 100666937);
			XmlTypeMapping.NativeMethodInfoPtr_set_XmlTypeNamespace_Internal_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapping>.NativeClassPtr, 100666938);
			XmlTypeMapping.NativeMethodInfoPtr_get_HasXmlTypeNamespace_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapping>.NativeClassPtr, 100666939);
			XmlTypeMapping.NativeMethodInfoPtr_get_DerivedTypes_Internal_get_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapping>.NativeClassPtr, 100666940);
			XmlTypeMapping.NativeMethodInfoPtr_get_MultiReferenceType_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapping>.NativeClassPtr, 100666941);
			XmlTypeMapping.NativeMethodInfoPtr_get_BaseMap_Internal_get_XmlTypeMapping_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapping>.NativeClassPtr, 100666942);
			XmlTypeMapping.NativeMethodInfoPtr_set_BaseMap_Internal_set_Void_XmlTypeMapping_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapping>.NativeClassPtr, 100666943);
			XmlTypeMapping.NativeMethodInfoPtr_set_IncludeInSchema_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapping>.NativeClassPtr, 100666944);
			XmlTypeMapping.NativeMethodInfoPtr_get_IsNullable_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapping>.NativeClassPtr, 100666945);
			XmlTypeMapping.NativeMethodInfoPtr_set_IsNullable_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapping>.NativeClassPtr, 100666946);
			XmlTypeMapping.NativeMethodInfoPtr_get_IsAny_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapping>.NativeClassPtr, 100666947);
			XmlTypeMapping.NativeMethodInfoPtr_set_IsAny_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapping>.NativeClassPtr, 100666948);
			XmlTypeMapping.NativeMethodInfoPtr_GetRealTypeMap_Internal_XmlTypeMapping_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapping>.NativeClassPtr, 100666949);
			XmlTypeMapping.NativeMethodInfoPtr_GetRealElementMap_Internal_XmlTypeMapping_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapping>.NativeClassPtr, 100666950);
			XmlTypeMapping.NativeMethodInfoPtr_UpdateRoot_Internal_Void_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapping>.NativeClassPtr, 100666951);
		}

		// Token: 0x060019C5 RID: 6597 RVA: 0x0007DF48 File Offset: 0x0007C148
		public XmlTypeMapping(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x060019C6 RID: 6598 RVA: 0x0008FD28 File Offset: 0x0008DF28
		// (set) Token: 0x060019C7 RID: 6599 RVA: 0x0008FD51 File Offset: 0x0008DF51
		public unsafe string xmlType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapping.NativeFieldInfoPtr_xmlType);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapping.NativeFieldInfoPtr_xmlType), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700082B RID: 2091
		// (get) Token: 0x060019C8 RID: 6600 RVA: 0x0008FD78 File Offset: 0x0008DF78
		// (set) Token: 0x060019C9 RID: 6601 RVA: 0x0008FDA1 File Offset: 0x0008DFA1
		public unsafe string xmlTypeNamespace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapping.NativeFieldInfoPtr_xmlTypeNamespace);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapping.NativeFieldInfoPtr_xmlTypeNamespace), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700082C RID: 2092
		// (get) Token: 0x060019CA RID: 6602 RVA: 0x0008FDC8 File Offset: 0x0008DFC8
		// (set) Token: 0x060019CB RID: 6603 RVA: 0x0008FDFC File Offset: 0x0008DFFC
		public unsafe TypeData type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapping.NativeFieldInfoPtr_type);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapping.NativeFieldInfoPtr_type), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700082D RID: 2093
		// (get) Token: 0x060019CC RID: 6604 RVA: 0x0008FE24 File Offset: 0x0008E024
		// (set) Token: 0x060019CD RID: 6605 RVA: 0x0008FE58 File Offset: 0x0008E058
		public unsafe XmlTypeMapping baseMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapping.NativeFieldInfoPtr_baseMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlTypeMapping>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapping.NativeFieldInfoPtr_baseMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700082E RID: 2094
		// (get) Token: 0x060019CE RID: 6606 RVA: 0x0008FE80 File Offset: 0x0008E080
		// (set) Token: 0x060019CF RID: 6607 RVA: 0x0008FEA8 File Offset: 0x0008E0A8
		public unsafe bool multiReferenceType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapping.NativeFieldInfoPtr_multiReferenceType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapping.NativeFieldInfoPtr_multiReferenceType)) = value;
			}
		}

		// Token: 0x1700082F RID: 2095
		// (get) Token: 0x060019D0 RID: 6608 RVA: 0x0008FECC File Offset: 0x0008E0CC
		// (set) Token: 0x060019D1 RID: 6609 RVA: 0x0008FEF4 File Offset: 0x0008E0F4
		public unsafe bool includeInSchema
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapping.NativeFieldInfoPtr_includeInSchema);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapping.NativeFieldInfoPtr_includeInSchema)) = value;
			}
		}

		// Token: 0x17000830 RID: 2096
		// (get) Token: 0x060019D2 RID: 6610 RVA: 0x0008FF18 File Offset: 0x0008E118
		// (set) Token: 0x060019D3 RID: 6611 RVA: 0x0008FF40 File Offset: 0x0008E140
		public unsafe bool isNullable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapping.NativeFieldInfoPtr_isNullable);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapping.NativeFieldInfoPtr_isNullable)) = value;
			}
		}

		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x060019D4 RID: 6612 RVA: 0x0008FF64 File Offset: 0x0008E164
		// (set) Token: 0x060019D5 RID: 6613 RVA: 0x0008FF8C File Offset: 0x0008E18C
		public unsafe bool isAny
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapping.NativeFieldInfoPtr_isAny);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapping.NativeFieldInfoPtr_isAny)) = value;
			}
		}

		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x060019D6 RID: 6614 RVA: 0x0008FFB0 File Offset: 0x0008E1B0
		// (set) Token: 0x060019D7 RID: 6615 RVA: 0x0008FFE4 File Offset: 0x0008E1E4
		public unsafe ArrayList _derivedTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapping.NativeFieldInfoPtr__derivedTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapping.NativeFieldInfoPtr__derivedTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040014FD RID: 5373
		private static readonly IntPtr NativeFieldInfoPtr_xmlType;

		// Token: 0x040014FE RID: 5374
		private static readonly IntPtr NativeFieldInfoPtr_xmlTypeNamespace;

		// Token: 0x040014FF RID: 5375
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x04001500 RID: 5376
		private static readonly IntPtr NativeFieldInfoPtr_baseMap;

		// Token: 0x04001501 RID: 5377
		private static readonly IntPtr NativeFieldInfoPtr_multiReferenceType;

		// Token: 0x04001502 RID: 5378
		private static readonly IntPtr NativeFieldInfoPtr_includeInSchema;

		// Token: 0x04001503 RID: 5379
		private static readonly IntPtr NativeFieldInfoPtr_isNullable;

		// Token: 0x04001504 RID: 5380
		private static readonly IntPtr NativeFieldInfoPtr_isAny;

		// Token: 0x04001505 RID: 5381
		private static readonly IntPtr NativeFieldInfoPtr__derivedTypes;

		// Token: 0x04001506 RID: 5382
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_String_TypeData_String_String_0;

		// Token: 0x04001507 RID: 5383
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeFullName_Public_get_String_0;

		// Token: 0x04001508 RID: 5384
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeData_Internal_get_TypeData_0;

		// Token: 0x04001509 RID: 5385
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlType_Internal_get_String_0;

		// Token: 0x0400150A RID: 5386
		private static readonly IntPtr NativeMethodInfoPtr_set_XmlType_Internal_set_Void_String_0;

		// Token: 0x0400150B RID: 5387
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlTypeNamespace_Internal_get_String_0;

		// Token: 0x0400150C RID: 5388
		private static readonly IntPtr NativeMethodInfoPtr_set_XmlTypeNamespace_Internal_set_Void_String_0;

		// Token: 0x0400150D RID: 5389
		private static readonly IntPtr NativeMethodInfoPtr_get_HasXmlTypeNamespace_Internal_get_Boolean_0;

		// Token: 0x0400150E RID: 5390
		private static readonly IntPtr NativeMethodInfoPtr_get_DerivedTypes_Internal_get_ArrayList_0;

		// Token: 0x0400150F RID: 5391
		private static readonly IntPtr NativeMethodInfoPtr_get_MultiReferenceType_Internal_get_Boolean_0;

		// Token: 0x04001510 RID: 5392
		private static readonly IntPtr NativeMethodInfoPtr_get_BaseMap_Internal_get_XmlTypeMapping_0;

		// Token: 0x04001511 RID: 5393
		private static readonly IntPtr NativeMethodInfoPtr_set_BaseMap_Internal_set_Void_XmlTypeMapping_0;

		// Token: 0x04001512 RID: 5394
		private static readonly IntPtr NativeMethodInfoPtr_set_IncludeInSchema_Internal_set_Void_Boolean_0;

		// Token: 0x04001513 RID: 5395
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNullable_Internal_get_Boolean_0;

		// Token: 0x04001514 RID: 5396
		private static readonly IntPtr NativeMethodInfoPtr_set_IsNullable_Internal_set_Void_Boolean_0;

		// Token: 0x04001515 RID: 5397
		private static readonly IntPtr NativeMethodInfoPtr_get_IsAny_Internal_get_Boolean_0;

		// Token: 0x04001516 RID: 5398
		private static readonly IntPtr NativeMethodInfoPtr_set_IsAny_Internal_set_Void_Boolean_0;

		// Token: 0x04001517 RID: 5399
		private static readonly IntPtr NativeMethodInfoPtr_GetRealTypeMap_Internal_XmlTypeMapping_Type_0;

		// Token: 0x04001518 RID: 5400
		private static readonly IntPtr NativeMethodInfoPtr_GetRealElementMap_Internal_XmlTypeMapping_String_String_0;

		// Token: 0x04001519 RID: 5401
		private static readonly IntPtr NativeMethodInfoPtr_UpdateRoot_Internal_Void_XmlQualifiedName_0;
	}
}
