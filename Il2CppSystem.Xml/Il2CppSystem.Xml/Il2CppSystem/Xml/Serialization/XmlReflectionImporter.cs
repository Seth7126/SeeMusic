using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x0200011C RID: 284
	public class XmlReflectionImporter : Object
	{
		// Token: 0x0600169F RID: 5791 RVA: 0x0007E080 File Offset: 0x0007C280
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 516371, RefRangeEnd = 516372, XrefRangeStart = 516345, XrefRangeEnd = 516371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlReflectionImporter(XmlAttributeOverrides attributeOverrides, string defaultNamespace)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlReflectionImporter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributeOverrides);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultNamespace);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlReflectionImporter.NativeMethodInfoPtr__ctor_Public_Void_XmlAttributeOverrides_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060016A0 RID: 5792 RVA: 0x0007E0FC File Offset: 0x0007C2FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 516372, XrefRangeEnd = 516373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTypeMapping ImportTypeMapping(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlReflectionImporter.NativeMethodInfoPtr_ImportTypeMapping_Public_XmlTypeMapping_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTypeMapping>(intPtr3) : null;
			}
		}

		// Token: 0x060016A1 RID: 5793 RVA: 0x0007E16C File Offset: 0x0007C36C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 516373, XrefRangeEnd = 516374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTypeMapping ImportTypeMapping(Type type, string defaultNamespace)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultNamespace);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlReflectionImporter.NativeMethodInfoPtr_ImportTypeMapping_Public_XmlTypeMapping_Type_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTypeMapping>(intPtr3) : null;
		}

		// Token: 0x060016A2 RID: 5794 RVA: 0x0007E1F4 File Offset: 0x0007C3F4
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 516407, RefRangeEnd = 516425, XrefRangeStart = 516374, XrefRangeEnd = 516407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTypeMapping ImportTypeMapping(Type type, XmlRootAttribute root, string defaultNamespace)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(root);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultNamespace);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlReflectionImporter.NativeMethodInfoPtr_ImportTypeMapping_Public_XmlTypeMapping_Type_XmlRootAttribute_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTypeMapping>(intPtr3) : null;
		}

		// Token: 0x060016A3 RID: 5795 RVA: 0x0007E294 File Offset: 0x0007C494
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 516461, RefRangeEnd = 516462, XrefRangeStart = 516425, XrefRangeEnd = 516461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTypeMapping ImportTypeMapping(TypeData typeData, XmlRootAttribute root, string defaultNamespace)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(root);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultNamespace);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlReflectionImporter.NativeMethodInfoPtr_ImportTypeMapping_Private_XmlTypeMapping_TypeData_XmlRootAttribute_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTypeMapping>(intPtr3) : null;
		}

		// Token: 0x060016A4 RID: 5796 RVA: 0x0007E334 File Offset: 0x0007C534
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 516514, RefRangeEnd = 516521, XrefRangeStart = 516462, XrefRangeEnd = 516514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTypeMapping CreateTypeMapping(TypeData typeData, XmlRootAttribute root, string defaultXmlType, string defaultNamespace)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(root);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultXmlType);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultNamespace);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlReflectionImporter.NativeMethodInfoPtr_CreateTypeMapping_Private_XmlTypeMapping_TypeData_XmlRootAttribute_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTypeMapping>(intPtr3) : null;
		}

		// Token: 0x060016A5 RID: 5797 RVA: 0x0007E3EC File Offset: 0x0007C5EC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 516526, RefRangeEnd = 516528, XrefRangeStart = 516521, XrefRangeEnd = 516526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTypeMapping ImportClassMapping(Type type, XmlRootAttribute root, string defaultNamespace, bool isBaseType = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(root);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultNamespace);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isBaseType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlReflectionImporter.NativeMethodInfoPtr_ImportClassMapping_Private_XmlTypeMapping_Type_XmlRootAttribute_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTypeMapping>(intPtr3) : null;
		}

		// Token: 0x060016A6 RID: 5798 RVA: 0x0007E49C File Offset: 0x0007C69C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 516700, RefRangeEnd = 516702, XrefRangeStart = 516528, XrefRangeEnd = 516700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTypeMapping ImportClassMapping(TypeData typeData, XmlRootAttribute root, string defaultNamespace, bool isBaseType = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(root);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultNamespace);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isBaseType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlReflectionImporter.NativeMethodInfoPtr_ImportClassMapping_Private_XmlTypeMapping_TypeData_XmlRootAttribute_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTypeMapping>(intPtr3) : null;
		}

		// Token: 0x060016A7 RID: 5799 RVA: 0x0007E54C File Offset: 0x0007C74C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 516710, RefRangeEnd = 516713, XrefRangeStart = 516702, XrefRangeEnd = 516710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterDerivedMap(XmlTypeMapping map, XmlTypeMapping derivedMap)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(map);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(derivedMap);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlReflectionImporter.NativeMethodInfoPtr_RegisterDerivedMap_Private_Void_XmlTypeMapping_XmlTypeMapping_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060016A8 RID: 5800 RVA: 0x0007E5C0 File Offset: 0x0007C7C0
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 516724, RefRangeEnd = 516731, XrefRangeStart = 516713, XrefRangeEnd = 516724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetTypeNamespace(TypeData typeData, XmlRootAttribute root, string defaultNamespace)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(root);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultNamespace);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlReflectionImporter.NativeMethodInfoPtr_GetTypeNamespace_Private_String_TypeData_XmlRootAttribute_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060016A9 RID: 5801 RVA: 0x0007E654 File Offset: 0x0007C854
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 516736, RefRangeEnd = 516739, XrefRangeStart = 516731, XrefRangeEnd = 516736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTypeMapping ImportListMapping(Type type, XmlRootAttribute root, string defaultNamespace, XmlAttributes atts, int nestingLevel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(root);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultNamespace);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(atts);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nestingLevel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlReflectionImporter.NativeMethodInfoPtr_ImportListMapping_Private_XmlTypeMapping_Type_XmlRootAttribute_String_XmlAttributes_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTypeMapping>(intPtr3) : null;
		}

		// Token: 0x060016AA RID: 5802 RVA: 0x0007E71C File Offset: 0x0007C91C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 516873, RefRangeEnd = 516875, XrefRangeStart = 516739, XrefRangeEnd = 516873, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTypeMapping ImportListMapping(TypeData typeData, XmlRootAttribute root, string defaultNamespace, XmlAttributes atts, int nestingLevel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(root);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultNamespace);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(atts);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nestingLevel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlReflectionImporter.NativeMethodInfoPtr_ImportListMapping_Private_XmlTypeMapping_TypeData_XmlRootAttribute_String_XmlAttributes_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTypeMapping>(intPtr3) : null;
		}

		// Token: 0x060016AB RID: 5803 RVA: 0x0007E7E4 File Offset: 0x0007C9E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 516901, RefRangeEnd = 516902, XrefRangeStart = 516875, XrefRangeEnd = 516901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTypeMapping ImportXmlNodeMapping(TypeData typeData, XmlRootAttribute root, string defaultNamespace)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(root);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultNamespace);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlReflectionImporter.NativeMethodInfoPtr_ImportXmlNodeMapping_Private_XmlTypeMapping_TypeData_XmlRootAttribute_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTypeMapping>(intPtr3) : null;
		}

		// Token: 0x060016AC RID: 5804 RVA: 0x0007E884 File Offset: 0x0007CA84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 516902, XrefRangeEnd = 516907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTypeMapping ImportPrimitiveMapping(TypeData typeData, XmlRootAttribute root, string defaultNamespace)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(root);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultNamespace);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlReflectionImporter.NativeMethodInfoPtr_ImportPrimitiveMapping_Private_XmlTypeMapping_TypeData_XmlRootAttribute_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTypeMapping>(intPtr3) : null;
		}

		// Token: 0x060016AD RID: 5805 RVA: 0x0007E924 File Offset: 0x0007CB24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 516976, RefRangeEnd = 516977, XrefRangeStart = 516907, XrefRangeEnd = 516976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTypeMapping ImportEnumMapping(TypeData typeData, XmlRootAttribute root, string defaultNamespace)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(root);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultNamespace);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlReflectionImporter.NativeMethodInfoPtr_ImportEnumMapping_Private_XmlTypeMapping_TypeData_XmlRootAttribute_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTypeMapping>(intPtr3) : null;
		}

		// Token: 0x060016AE RID: 5806 RVA: 0x0007E9C4 File Offset: 0x0007CBC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 516977, XrefRangeEnd = 516986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTypeMapping ImportXmlSerializableMapping(TypeData typeData, XmlRootAttribute root, string defaultNamespace)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(root);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultNamespace);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlReflectionImporter.NativeMethodInfoPtr_ImportXmlSerializableMapping_Private_XmlTypeMapping_TypeData_XmlRootAttribute_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTypeMapping>(intPtr3) : null;
		}

		// Token: 0x060016AF RID: 5807 RVA: 0x0007EA64 File Offset: 0x0007CC64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 516986, XrefRangeEnd = 516997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ImportIncludedTypes(Type type, string defaultNamespace)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultNamespace);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlReflectionImporter.NativeMethodInfoPtr_ImportIncludedTypes_Private_Void_Type_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060016B0 RID: 5808 RVA: 0x0007EAD8 File Offset: 0x0007CCD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 517103, RefRangeEnd = 517104, XrefRangeStart = 516997, XrefRangeEnd = 517103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<XmlReflectionMember> GetReflectionMembers(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlReflectionImporter.NativeMethodInfoPtr_GetReflectionMembers_Private_List_1_XmlReflectionMember_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<XmlReflectionMember>>(intPtr3) : null;
			}
		}

		// Token: 0x060016B1 RID: 5809 RVA: 0x0007EB48 File Offset: 0x0007CD48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 517249, RefRangeEnd = 517250, XrefRangeStart = 517104, XrefRangeEnd = 517249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTypeMapMember CreateMapMember(Type declaringType, XmlReflectionMember rmember, string defaultNamespace)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(declaringType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rmember);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultNamespace);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlReflectionImporter.NativeMethodInfoPtr_CreateMapMember_Private_XmlTypeMapMember_Type_XmlReflectionMember_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTypeMapMember>(intPtr3) : null;
		}

		// Token: 0x060016B2 RID: 5810 RVA: 0x0007EBE8 File Offset: 0x0007CDE8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 517353, RefRangeEnd = 517355, XrefRangeStart = 517250, XrefRangeEnd = 517353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTypeMapElementInfoList ImportElementInfo(Type cls, string defaultName, string defaultNamespace, Type defaultType, XmlTypeMapMemberElement member, XmlAttributes atts)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cls);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultNamespace);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(defaultType);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(atts);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlReflectionImporter.NativeMethodInfoPtr_ImportElementInfo_Private_XmlTypeMapElementInfoList_Type_String_String_Type_XmlTypeMapMemberElement_XmlAttributes_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTypeMapElementInfoList>(intPtr3) : null;
		}

		// Token: 0x060016B3 RID: 5811 RVA: 0x0007ECD0 File Offset: 0x0007CED0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 517407, RefRangeEnd = 517408, XrefRangeStart = 517355, XrefRangeEnd = 517407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTypeMapElementInfoList ImportAnyElementInfo(string defaultNamespace, XmlReflectionMember rmember, XmlTypeMapMemberElement member, XmlAttributes atts)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(defaultNamespace);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rmember);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(atts);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlReflectionImporter.NativeMethodInfoPtr_ImportAnyElementInfo_Private_XmlTypeMapElementInfoList_String_XmlReflectionMember_XmlTypeMapMemberElement_XmlAttributes_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTypeMapElementInfoList>(intPtr3) : null;
		}

		// Token: 0x060016B4 RID: 5812 RVA: 0x0007ED88 File Offset: 0x0007CF88
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 517443, RefRangeEnd = 517445, XrefRangeStart = 517408, XrefRangeEnd = 517443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ImportTextElementInfo(XmlTypeMapElementInfoList list, Type defaultType, XmlTypeMapMemberElement member, XmlAttributes atts, string defaultNamespace)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(defaultType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(atts);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultNamespace);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlReflectionImporter.NativeMethodInfoPtr_ImportTextElementInfo_Private_Void_XmlTypeMapElementInfoList_Type_XmlTypeMapMemberElement_XmlAttributes_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060016B5 RID: 5813 RVA: 0x0007EE44 File Offset: 0x0007D044
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 517445, XrefRangeEnd = 517446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanBeNull(TypeData type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlReflectionImporter.NativeMethodInfoPtr_CanBeNull_Private_Boolean_TypeData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060016B6 RID: 5814 RVA: 0x0007EEAC File Offset: 0x0007D0AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 517483, RefRangeEnd = 517484, XrefRangeStart = 517446, XrefRangeEnd = 517483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void IncludeType(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlReflectionImporter.NativeMethodInfoPtr_IncludeType_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060016B7 RID: 5815 RVA: 0x0007EF08 File Offset: 0x0007D108
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 517484, XrefRangeEnd = 517498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetDefaultValue(TypeData typeData, Object defaultValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(defaultValue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlReflectionImporter.NativeMethodInfoPtr_GetDefaultValue_Private_Object_TypeData_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060016B8 RID: 5816 RVA: 0x0007EF90 File Offset: 0x0007D190
		// Note: this type is marked as 'beforefieldinit'.
		static XmlReflectionImporter()
		{
			Il2CppClassPointerStore<XmlReflectionImporter>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlReflectionImporter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlReflectionImporter>.NativeClassPtr);
			XmlReflectionImporter.NativeFieldInfoPtr_initialDefaultNamespace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlReflectionImporter>.NativeClassPtr, "initialDefaultNamespace");
			XmlReflectionImporter.NativeFieldInfoPtr_attributeOverrides = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlReflectionImporter>.NativeClassPtr, "attributeOverrides");
			XmlReflectionImporter.NativeFieldInfoPtr_includedTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlReflectionImporter>.NativeClassPtr, "includedTypes");
			XmlReflectionImporter.NativeFieldInfoPtr_helper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlReflectionImporter>.NativeClassPtr, "helper");
			XmlReflectionImporter.NativeFieldInfoPtr_arrayChoiceCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlReflectionImporter>.NativeClassPtr, "arrayChoiceCount");
			XmlReflectionImporter.NativeFieldInfoPtr_relatedMaps = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlReflectionImporter>.NativeClassPtr, "relatedMaps");
			XmlReflectionImporter.NativeFieldInfoPtr_allowPrivateTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlReflectionImporter>.NativeClassPtr, "allowPrivateTypes");
			XmlReflectionImporter.NativeFieldInfoPtr_errSimple = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlReflectionImporter>.NativeClassPtr, "errSimple");
			XmlReflectionImporter.NativeFieldInfoPtr_errSimple2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlReflectionImporter>.NativeClassPtr, "errSimple2");
			XmlReflectionImporter.NativeMethodInfoPtr__ctor_Public_Void_XmlAttributeOverrides_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlReflectionImporter>.NativeClassPtr, 100666524);
			XmlReflectionImporter.NativeMethodInfoPtr_ImportTypeMapping_Public_XmlTypeMapping_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlReflectionImporter>.NativeClassPtr, 100666525);
			XmlReflectionImporter.NativeMethodInfoPtr_ImportTypeMapping_Public_XmlTypeMapping_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlReflectionImporter>.NativeClassPtr, 100666526);
			XmlReflectionImporter.NativeMethodInfoPtr_ImportTypeMapping_Public_XmlTypeMapping_Type_XmlRootAttribute_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlReflectionImporter>.NativeClassPtr, 100666527);
			XmlReflectionImporter.NativeMethodInfoPtr_ImportTypeMapping_Private_XmlTypeMapping_TypeData_XmlRootAttribute_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlReflectionImporter>.NativeClassPtr, 100666528);
			XmlReflectionImporter.NativeMethodInfoPtr_CreateTypeMapping_Private_XmlTypeMapping_TypeData_XmlRootAttribute_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlReflectionImporter>.NativeClassPtr, 100666529);
			XmlReflectionImporter.NativeMethodInfoPtr_ImportClassMapping_Private_XmlTypeMapping_Type_XmlRootAttribute_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlReflectionImporter>.NativeClassPtr, 100666530);
			XmlReflectionImporter.NativeMethodInfoPtr_ImportClassMapping_Private_XmlTypeMapping_TypeData_XmlRootAttribute_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlReflectionImporter>.NativeClassPtr, 100666531);
			XmlReflectionImporter.NativeMethodInfoPtr_RegisterDerivedMap_Private_Void_XmlTypeMapping_XmlTypeMapping_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlReflectionImporter>.NativeClassPtr, 100666532);
			XmlReflectionImporter.NativeMethodInfoPtr_GetTypeNamespace_Private_String_TypeData_XmlRootAttribute_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlReflectionImporter>.NativeClassPtr, 100666533);
			XmlReflectionImporter.NativeMethodInfoPtr_ImportListMapping_Private_XmlTypeMapping_Type_XmlRootAttribute_String_XmlAttributes_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlReflectionImporter>.NativeClassPtr, 100666534);
			XmlReflectionImporter.NativeMethodInfoPtr_ImportListMapping_Private_XmlTypeMapping_TypeData_XmlRootAttribute_String_XmlAttributes_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlReflectionImporter>.NativeClassPtr, 100666535);
			XmlReflectionImporter.NativeMethodInfoPtr_ImportXmlNodeMapping_Private_XmlTypeMapping_TypeData_XmlRootAttribute_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlReflectionImporter>.NativeClassPtr, 100666536);
			XmlReflectionImporter.NativeMethodInfoPtr_ImportPrimitiveMapping_Private_XmlTypeMapping_TypeData_XmlRootAttribute_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlReflectionImporter>.NativeClassPtr, 100666537);
			XmlReflectionImporter.NativeMethodInfoPtr_ImportEnumMapping_Private_XmlTypeMapping_TypeData_XmlRootAttribute_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlReflectionImporter>.NativeClassPtr, 100666538);
			XmlReflectionImporter.NativeMethodInfoPtr_ImportXmlSerializableMapping_Private_XmlTypeMapping_TypeData_XmlRootAttribute_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlReflectionImporter>.NativeClassPtr, 100666539);
			XmlReflectionImporter.NativeMethodInfoPtr_ImportIncludedTypes_Private_Void_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlReflectionImporter>.NativeClassPtr, 100666540);
			XmlReflectionImporter.NativeMethodInfoPtr_GetReflectionMembers_Private_List_1_XmlReflectionMember_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlReflectionImporter>.NativeClassPtr, 100666541);
			XmlReflectionImporter.NativeMethodInfoPtr_CreateMapMember_Private_XmlTypeMapMember_Type_XmlReflectionMember_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlReflectionImporter>.NativeClassPtr, 100666542);
			XmlReflectionImporter.NativeMethodInfoPtr_ImportElementInfo_Private_XmlTypeMapElementInfoList_Type_String_String_Type_XmlTypeMapMemberElement_XmlAttributes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlReflectionImporter>.NativeClassPtr, 100666543);
			XmlReflectionImporter.NativeMethodInfoPtr_ImportAnyElementInfo_Private_XmlTypeMapElementInfoList_String_XmlReflectionMember_XmlTypeMapMemberElement_XmlAttributes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlReflectionImporter>.NativeClassPtr, 100666544);
			XmlReflectionImporter.NativeMethodInfoPtr_ImportTextElementInfo_Private_Void_XmlTypeMapElementInfoList_Type_XmlTypeMapMemberElement_XmlAttributes_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlReflectionImporter>.NativeClassPtr, 100666545);
			XmlReflectionImporter.NativeMethodInfoPtr_CanBeNull_Private_Boolean_TypeData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlReflectionImporter>.NativeClassPtr, 100666546);
			XmlReflectionImporter.NativeMethodInfoPtr_IncludeType_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlReflectionImporter>.NativeClassPtr, 100666547);
			XmlReflectionImporter.NativeMethodInfoPtr_GetDefaultValue_Private_Object_TypeData_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlReflectionImporter>.NativeClassPtr, 100666548);
		}

		// Token: 0x060016B9 RID: 5817 RVA: 0x000021EC File Offset: 0x000003EC
		public XmlReflectionImporter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x060016BA RID: 5818 RVA: 0x0007F268 File Offset: 0x0007D468
		// (set) Token: 0x060016BB RID: 5819 RVA: 0x0007F291 File Offset: 0x0007D491
		public unsafe string initialDefaultNamespace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlReflectionImporter.NativeFieldInfoPtr_initialDefaultNamespace);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlReflectionImporter.NativeFieldInfoPtr_initialDefaultNamespace), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x060016BC RID: 5820 RVA: 0x0007F2B8 File Offset: 0x0007D4B8
		// (set) Token: 0x060016BD RID: 5821 RVA: 0x0007F2EC File Offset: 0x0007D4EC
		public unsafe XmlAttributeOverrides attributeOverrides
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlReflectionImporter.NativeFieldInfoPtr_attributeOverrides);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlAttributeOverrides>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlReflectionImporter.NativeFieldInfoPtr_attributeOverrides), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x060016BE RID: 5822 RVA: 0x0007F314 File Offset: 0x0007D514
		// (set) Token: 0x060016BF RID: 5823 RVA: 0x0007F348 File Offset: 0x0007D548
		public unsafe ArrayList includedTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlReflectionImporter.NativeFieldInfoPtr_includedTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlReflectionImporter.NativeFieldInfoPtr_includedTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x060016C0 RID: 5824 RVA: 0x0007F370 File Offset: 0x0007D570
		// (set) Token: 0x060016C1 RID: 5825 RVA: 0x0007F3A4 File Offset: 0x0007D5A4
		public unsafe ReflectionHelper helper
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlReflectionImporter.NativeFieldInfoPtr_helper);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReflectionHelper>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlReflectionImporter.NativeFieldInfoPtr_helper), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x060016C2 RID: 5826 RVA: 0x0007F3CC File Offset: 0x0007D5CC
		// (set) Token: 0x060016C3 RID: 5827 RVA: 0x0007F3F4 File Offset: 0x0007D5F4
		public unsafe int arrayChoiceCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlReflectionImporter.NativeFieldInfoPtr_arrayChoiceCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlReflectionImporter.NativeFieldInfoPtr_arrayChoiceCount)) = value;
			}
		}

		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x060016C4 RID: 5828 RVA: 0x0007F418 File Offset: 0x0007D618
		// (set) Token: 0x060016C5 RID: 5829 RVA: 0x0007F44C File Offset: 0x0007D64C
		public unsafe ArrayList relatedMaps
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlReflectionImporter.NativeFieldInfoPtr_relatedMaps);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlReflectionImporter.NativeFieldInfoPtr_relatedMaps), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x060016C6 RID: 5830 RVA: 0x0007F474 File Offset: 0x0007D674
		// (set) Token: 0x060016C7 RID: 5831 RVA: 0x0007F49C File Offset: 0x0007D69C
		public unsafe bool allowPrivateTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlReflectionImporter.NativeFieldInfoPtr_allowPrivateTypes);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlReflectionImporter.NativeFieldInfoPtr_allowPrivateTypes)) = value;
			}
		}

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x060016C8 RID: 5832 RVA: 0x0007F4C0 File Offset: 0x0007D6C0
		// (set) Token: 0x060016C9 RID: 5833 RVA: 0x0007F4E0 File Offset: 0x0007D6E0
		public unsafe static string errSimple
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlReflectionImporter.NativeFieldInfoPtr_errSimple, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlReflectionImporter.NativeFieldInfoPtr_errSimple, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x060016CA RID: 5834 RVA: 0x0007F4F8 File Offset: 0x0007D6F8
		// (set) Token: 0x060016CB RID: 5835 RVA: 0x0007F518 File Offset: 0x0007D718
		public unsafe static string errSimple2
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlReflectionImporter.NativeFieldInfoPtr_errSimple2, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlReflectionImporter.NativeFieldInfoPtr_errSimple2, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040012D9 RID: 4825
		private static readonly IntPtr NativeFieldInfoPtr_initialDefaultNamespace;

		// Token: 0x040012DA RID: 4826
		private static readonly IntPtr NativeFieldInfoPtr_attributeOverrides;

		// Token: 0x040012DB RID: 4827
		private static readonly IntPtr NativeFieldInfoPtr_includedTypes;

		// Token: 0x040012DC RID: 4828
		private static readonly IntPtr NativeFieldInfoPtr_helper;

		// Token: 0x040012DD RID: 4829
		private static readonly IntPtr NativeFieldInfoPtr_arrayChoiceCount;

		// Token: 0x040012DE RID: 4830
		private static readonly IntPtr NativeFieldInfoPtr_relatedMaps;

		// Token: 0x040012DF RID: 4831
		private static readonly IntPtr NativeFieldInfoPtr_allowPrivateTypes;

		// Token: 0x040012E0 RID: 4832
		private static readonly IntPtr NativeFieldInfoPtr_errSimple;

		// Token: 0x040012E1 RID: 4833
		private static readonly IntPtr NativeFieldInfoPtr_errSimple2;

		// Token: 0x040012E2 RID: 4834
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XmlAttributeOverrides_String_0;

		// Token: 0x040012E3 RID: 4835
		private static readonly IntPtr NativeMethodInfoPtr_ImportTypeMapping_Public_XmlTypeMapping_Type_0;

		// Token: 0x040012E4 RID: 4836
		private static readonly IntPtr NativeMethodInfoPtr_ImportTypeMapping_Public_XmlTypeMapping_Type_String_0;

		// Token: 0x040012E5 RID: 4837
		private static readonly IntPtr NativeMethodInfoPtr_ImportTypeMapping_Public_XmlTypeMapping_Type_XmlRootAttribute_String_0;

		// Token: 0x040012E6 RID: 4838
		private static readonly IntPtr NativeMethodInfoPtr_ImportTypeMapping_Private_XmlTypeMapping_TypeData_XmlRootAttribute_String_0;

		// Token: 0x040012E7 RID: 4839
		private static readonly IntPtr NativeMethodInfoPtr_CreateTypeMapping_Private_XmlTypeMapping_TypeData_XmlRootAttribute_String_String_0;

		// Token: 0x040012E8 RID: 4840
		private static readonly IntPtr NativeMethodInfoPtr_ImportClassMapping_Private_XmlTypeMapping_Type_XmlRootAttribute_String_Boolean_0;

		// Token: 0x040012E9 RID: 4841
		private static readonly IntPtr NativeMethodInfoPtr_ImportClassMapping_Private_XmlTypeMapping_TypeData_XmlRootAttribute_String_Boolean_0;

		// Token: 0x040012EA RID: 4842
		private static readonly IntPtr NativeMethodInfoPtr_RegisterDerivedMap_Private_Void_XmlTypeMapping_XmlTypeMapping_0;

		// Token: 0x040012EB RID: 4843
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeNamespace_Private_String_TypeData_XmlRootAttribute_String_0;

		// Token: 0x040012EC RID: 4844
		private static readonly IntPtr NativeMethodInfoPtr_ImportListMapping_Private_XmlTypeMapping_Type_XmlRootAttribute_String_XmlAttributes_Int32_0;

		// Token: 0x040012ED RID: 4845
		private static readonly IntPtr NativeMethodInfoPtr_ImportListMapping_Private_XmlTypeMapping_TypeData_XmlRootAttribute_String_XmlAttributes_Int32_0;

		// Token: 0x040012EE RID: 4846
		private static readonly IntPtr NativeMethodInfoPtr_ImportXmlNodeMapping_Private_XmlTypeMapping_TypeData_XmlRootAttribute_String_0;

		// Token: 0x040012EF RID: 4847
		private static readonly IntPtr NativeMethodInfoPtr_ImportPrimitiveMapping_Private_XmlTypeMapping_TypeData_XmlRootAttribute_String_0;

		// Token: 0x040012F0 RID: 4848
		private static readonly IntPtr NativeMethodInfoPtr_ImportEnumMapping_Private_XmlTypeMapping_TypeData_XmlRootAttribute_String_0;

		// Token: 0x040012F1 RID: 4849
		private static readonly IntPtr NativeMethodInfoPtr_ImportXmlSerializableMapping_Private_XmlTypeMapping_TypeData_XmlRootAttribute_String_0;

		// Token: 0x040012F2 RID: 4850
		private static readonly IntPtr NativeMethodInfoPtr_ImportIncludedTypes_Private_Void_Type_String_0;

		// Token: 0x040012F3 RID: 4851
		private static readonly IntPtr NativeMethodInfoPtr_GetReflectionMembers_Private_List_1_XmlReflectionMember_Type_0;

		// Token: 0x040012F4 RID: 4852
		private static readonly IntPtr NativeMethodInfoPtr_CreateMapMember_Private_XmlTypeMapMember_Type_XmlReflectionMember_String_0;

		// Token: 0x040012F5 RID: 4853
		private static readonly IntPtr NativeMethodInfoPtr_ImportElementInfo_Private_XmlTypeMapElementInfoList_Type_String_String_Type_XmlTypeMapMemberElement_XmlAttributes_0;

		// Token: 0x040012F6 RID: 4854
		private static readonly IntPtr NativeMethodInfoPtr_ImportAnyElementInfo_Private_XmlTypeMapElementInfoList_String_XmlReflectionMember_XmlTypeMapMemberElement_XmlAttributes_0;

		// Token: 0x040012F7 RID: 4855
		private static readonly IntPtr NativeMethodInfoPtr_ImportTextElementInfo_Private_Void_XmlTypeMapElementInfoList_Type_XmlTypeMapMemberElement_XmlAttributes_String_0;

		// Token: 0x040012F8 RID: 4856
		private static readonly IntPtr NativeMethodInfoPtr_CanBeNull_Private_Boolean_TypeData_0;

		// Token: 0x040012F9 RID: 4857
		private static readonly IntPtr NativeMethodInfoPtr_IncludeType_Public_Void_Type_0;

		// Token: 0x040012FA RID: 4858
		private static readonly IntPtr NativeMethodInfoPtr_GetDefaultValue_Private_Object_TypeData_Object_0;

		// Token: 0x0200011D RID: 285
		[ObfuscatedName("System.Xml.Serialization.XmlReflectionImporter/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObCo1XmUnique : Object
		{
			// Token: 0x060016CC RID: 5836 RVA: 0x0007F530 File Offset: 0x0007D730
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObCo1XmUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlReflectionImporter.ObjectCompilerGeneratedNPrivateSealedObCo1XmUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlReflectionImporter.ObjectCompilerGeneratedNPrivateSealedObCo1XmUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060016CD RID: 5837 RVA: 0x0007F57C File Offset: 0x0007D77C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 516341, XrefRangeEnd = 516345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _ImportClassMapping_b__28_0(XmlReflectionMember m1, XmlReflectionMember m2)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(m1);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(m2);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlReflectionImporter.ObjectCompilerGeneratedNPrivateSealedObCo1XmUnique.NativeMethodInfoPtr__ImportClassMapping_b__28_0_Internal_Int32_XmlReflectionMember_XmlReflectionMember_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060016CE RID: 5838 RVA: 0x0007F5FC File Offset: 0x0007D7FC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObCo1XmUnique()
			{
				Il2CppClassPointerStore<XmlReflectionImporter.ObjectCompilerGeneratedNPrivateSealedObCo1XmUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlReflectionImporter>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlReflectionImporter.ObjectCompilerGeneratedNPrivateSealedObCo1XmUnique>.NativeClassPtr);
				XmlReflectionImporter.ObjectCompilerGeneratedNPrivateSealedObCo1XmUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlReflectionImporter.ObjectCompilerGeneratedNPrivateSealedObCo1XmUnique>.NativeClassPtr, "<>9");
				XmlReflectionImporter.ObjectCompilerGeneratedNPrivateSealedObCo1XmUnique.NativeFieldInfoPtr___9__28_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlReflectionImporter.ObjectCompilerGeneratedNPrivateSealedObCo1XmUnique>.NativeClassPtr, "<>9__28_0");
				XmlReflectionImporter.ObjectCompilerGeneratedNPrivateSealedObCo1XmUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlReflectionImporter.ObjectCompilerGeneratedNPrivateSealedObCo1XmUnique>.NativeClassPtr, 100666551);
				XmlReflectionImporter.ObjectCompilerGeneratedNPrivateSealedObCo1XmUnique.NativeMethodInfoPtr__ImportClassMapping_b__28_0_Internal_Int32_XmlReflectionMember_XmlReflectionMember_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlReflectionImporter.ObjectCompilerGeneratedNPrivateSealedObCo1XmUnique>.NativeClassPtr, 100666552);
			}

			// Token: 0x060016CF RID: 5839 RVA: 0x000021EC File Offset: 0x000003EC
			public ObjectCompilerGeneratedNPrivateSealedObCo1XmUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000761 RID: 1889
			// (get) Token: 0x060016D0 RID: 5840 RVA: 0x0007F678 File Offset: 0x0007D878
			// (set) Token: 0x060016D1 RID: 5841 RVA: 0x0007F6A3 File Offset: 0x0007D8A3
			public unsafe static XmlReflectionImporter.ObjectCompilerGeneratedNPrivateSealedObCo1XmUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlReflectionImporter.ObjectCompilerGeneratedNPrivateSealedObCo1XmUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlReflectionImporter.ObjectCompilerGeneratedNPrivateSealedObCo1XmUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlReflectionImporter.ObjectCompilerGeneratedNPrivateSealedObCo1XmUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000762 RID: 1890
			// (get) Token: 0x060016D2 RID: 5842 RVA: 0x0007F6B8 File Offset: 0x0007D8B8
			// (set) Token: 0x060016D3 RID: 5843 RVA: 0x0007F6E3 File Offset: 0x0007D8E3
			public unsafe static Comparison<XmlReflectionMember> __9__28_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlReflectionImporter.ObjectCompilerGeneratedNPrivateSealedObCo1XmUnique.NativeFieldInfoPtr___9__28_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Comparison<XmlReflectionMember>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlReflectionImporter.ObjectCompilerGeneratedNPrivateSealedObCo1XmUnique.NativeFieldInfoPtr___9__28_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040012FB RID: 4859
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040012FC RID: 4860
			private static readonly IntPtr NativeFieldInfoPtr___9__28_0;

			// Token: 0x040012FD RID: 4861
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040012FE RID: 4862
			private static readonly IntPtr NativeMethodInfoPtr__ImportClassMapping_b__28_0_Internal_Int32_XmlReflectionMember_XmlReflectionMember_0;
		}
	}
}
