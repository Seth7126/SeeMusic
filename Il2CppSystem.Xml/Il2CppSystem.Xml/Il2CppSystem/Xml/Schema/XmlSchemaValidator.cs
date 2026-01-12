using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Text;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000253 RID: 595
	public sealed class XmlSchemaValidator : Object
	{
		// Token: 0x06002CD4 RID: 11476 RVA: 0x000EFA6C File Offset: 0x000EDC6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 548244, RefRangeEnd = 548245, XrefRangeStart = 548185, XrefRangeEnd = 548244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaValidator(XmlNameTable nameTable, XmlSchemaSet schemas, IXmlNamespaceResolver namespaceResolver, XmlSchemaValidationFlags validationFlags)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(nameTable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schemas);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(namespaceResolver);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref validationFlags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr__ctor_Public_Void_XmlNameTable_XmlSchemaSet_IXmlNamespaceResolver_XmlSchemaValidationFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CD5 RID: 11477 RVA: 0x000EFB14 File Offset: 0x000EDD14
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 548305, RefRangeEnd = 548306, XrefRangeStart = 548245, XrefRangeEnd = 548305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_Init_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CD6 RID: 11478 RVA: 0x000EFB58 File Offset: 0x000EDD58
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 548309, RefRangeEnd = 548312, XrefRangeStart = 548306, XrefRangeEnd = 548309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_Reset_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000F6C RID: 3948
		// (set) Token: 0x06002CD7 RID: 11479 RVA: 0x000EFB9C File Offset: 0x000EDD9C
		public unsafe XmlResolver XmlResolver
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 548312, XrefRangeEnd = 548313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_set_XmlResolver_Public_set_Void_XmlResolver_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F6D RID: 3949
		// (set) Token: 0x06002CD8 RID: 11480 RVA: 0x000EFBF8 File Offset: 0x000EDDF8
		public unsafe IXmlLineInfo LineInfoProvider
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 548314, RefRangeEnd = 548315, XrefRangeStart = 548313, XrefRangeEnd = 548314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_set_LineInfoProvider_Public_set_Void_IXmlLineInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F6E RID: 3950
		// (set) Token: 0x06002CD9 RID: 11481 RVA: 0x000EFC54 File Offset: 0x000EDE54
		public unsafe Uri SourceUri
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 548318, RefRangeEnd = 548319, XrefRangeStart = 548315, XrefRangeEnd = 548318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_set_SourceUri_Public_set_Void_Uri_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F6F RID: 3951
		// (set) Token: 0x06002CDA RID: 11482 RVA: 0x000EFCB0 File Offset: 0x000EDEB0
		public unsafe Object ValidationEventSender
		{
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_set_ValidationEventSender_Public_set_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002CDB RID: 11483 RVA: 0x000EFD0C File Offset: 0x000EDF0C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 548327, RefRangeEnd = 548328, XrefRangeStart = 548319, XrefRangeEnd = 548327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_ValidationEventHandler(ValidationEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_add_ValidationEventHandler_Public_add_Void_ValidationEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002CDC RID: 11484 RVA: 0x000EFD68 File Offset: 0x000EDF68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 548328, XrefRangeEnd = 548336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_ValidationEventHandler(ValidationEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_remove_ValidationEventHandler_Public_rem_Void_ValidationEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002CDD RID: 11485 RVA: 0x000EFDC4 File Offset: 0x000EDFC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 548367, RefRangeEnd = 548368, XrefRangeStart = 548336, XrefRangeEnd = 548367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddSchema(XmlSchema schema)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schema);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_AddSchema_Public_Void_XmlSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002CDE RID: 11486 RVA: 0x000EFE20 File Offset: 0x000EE020
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 548395, RefRangeEnd = 548396, XrefRangeStart = 548368, XrefRangeEnd = 548395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Initialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_Initialize_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CDF RID: 11487 RVA: 0x000EFE64 File Offset: 0x000EE064
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 548396, XrefRangeEnd = 548445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Initialize(XmlSchemaObject partialValidationType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(partialValidationType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_Initialize_Public_Void_XmlSchemaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002CE0 RID: 11488 RVA: 0x000EFEC0 File Offset: 0x000EE0C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 548445, XrefRangeEnd = 548475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ValidateElement(string localName, string namespaceUri, XmlSchemaInfo schemaInfo, string xsiType, string xsiNil, string xsiSchemaLocation, string xsiNoNamespaceSchemaLocation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(localName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(namespaceUri);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schemaInfo);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(xsiType);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(xsiNil);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(xsiSchemaLocation);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(xsiNoNamespaceSchemaLocation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_ValidateElement_Public_Void_String_String_XmlSchemaInfo_String_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CE1 RID: 11489 RVA: 0x000EFFAC File Offset: 0x000EE1AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 548476, RefRangeEnd = 548477, XrefRangeStart = 548475, XrefRangeEnd = 548476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ValidateAttribute(string localName, string namespaceUri, XmlValueGetter attributeValue, XmlSchemaInfo schemaInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(localName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(namespaceUri);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributeValue);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schemaInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_ValidateAttribute_Public_Object_String_String_XmlValueGetter_XmlSchemaInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06002CE2 RID: 11490 RVA: 0x000F0064 File Offset: 0x000EE264
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 548558, RefRangeEnd = 548559, XrefRangeStart = 548477, XrefRangeEnd = 548558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ValidateAttribute(string lName, string ns, XmlValueGetter attributeValueGetter, string attributeStringValue, XmlSchemaInfo schemaInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(lName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributeValueGetter);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(attributeStringValue);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schemaInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_ValidateAttribute_Private_Object_String_String_XmlValueGetter_String_XmlSchemaInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06002CE3 RID: 11491 RVA: 0x000F0134 File Offset: 0x000EE334
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 548559, XrefRangeEnd = 548565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ValidateEndOfAttributes(XmlSchemaInfo schemaInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schemaInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_ValidateEndOfAttributes_Public_Void_XmlSchemaInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002CE4 RID: 11492 RVA: 0x000F0190 File Offset: 0x000EE390
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 548573, RefRangeEnd = 548575, XrefRangeStart = 548565, XrefRangeEnd = 548573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ValidateText(XmlValueGetter elementValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elementValue);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_ValidateText_Public_Void_XmlValueGetter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002CE5 RID: 11493 RVA: 0x000F01EC File Offset: 0x000EE3EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 548608, RefRangeEnd = 548609, XrefRangeStart = 548575, XrefRangeEnd = 548608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ValidateText(string elementStringValue, XmlValueGetter elementValueGetter)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(elementStringValue);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(elementValueGetter);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_ValidateText_Private_Void_String_XmlValueGetter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CE6 RID: 11494 RVA: 0x000F0260 File Offset: 0x000EE460
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 548717, RefRangeEnd = 548719, XrefRangeStart = 548609, XrefRangeEnd = 548717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ValidateWhitespace(XmlValueGetter elementValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elementValue);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_ValidateWhitespace_Public_Void_XmlValueGetter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002CE7 RID: 11495 RVA: 0x000F02BC File Offset: 0x000EE4BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 548735, RefRangeEnd = 548736, XrefRangeStart = 548719, XrefRangeEnd = 548735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ValidateWhitespace(string elementStringValue, XmlValueGetter elementValueGetter)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(elementStringValue);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(elementValueGetter);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_ValidateWhitespace_Private_Void_String_XmlValueGetter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CE8 RID: 11496 RVA: 0x000F0330 File Offset: 0x000EE530
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 548737, RefRangeEnd = 548740, XrefRangeStart = 548736, XrefRangeEnd = 548737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ValidateEndElement(XmlSchemaInfo schemaInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schemaInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_ValidateEndElement_Public_Object_XmlSchemaInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06002CE9 RID: 11497 RVA: 0x000F03A0 File Offset: 0x000EE5A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 548773, RefRangeEnd = 548774, XrefRangeStart = 548740, XrefRangeEnd = 548773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SkipToEndElement(XmlSchemaInfo schemaInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schemaInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_SkipToEndElement_Public_Void_XmlSchemaInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002CEA RID: 11498 RVA: 0x000F03FC File Offset: 0x000EE5FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 548774, XrefRangeEnd = 548798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EndValidation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_EndValidation_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CEB RID: 11499 RVA: 0x000F0440 File Offset: 0x000EE640
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 548858, RefRangeEnd = 548859, XrefRangeStart = 548798, XrefRangeEnd = 548858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetUnspecifiedDefaultAttributes(ArrayList defaultAttributes, bool createNodeData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(defaultAttributes);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref createNodeData;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_GetUnspecifiedDefaultAttributes_Internal_Void_ArrayList_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000F70 RID: 3952
		// (get) Token: 0x06002CEC RID: 11500 RVA: 0x000F04AC File Offset: 0x000EE6AC
		public unsafe XmlSchemaSet SchemaSet
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_get_SchemaSet_Internal_get_XmlSchemaSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaSet>(intPtr3) : null;
			}
		}

		// Token: 0x17000F71 RID: 3953
		// (get) Token: 0x06002CED RID: 11501 RVA: 0x000F0504 File Offset: 0x000EE704
		public unsafe XmlSchemaValidationFlags ValidationFlags
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_get_ValidationFlags_Internal_get_XmlSchemaValidationFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000F72 RID: 3954
		// (get) Token: 0x06002CEE RID: 11502 RVA: 0x000F0554 File Offset: 0x000EE754
		public unsafe XmlSchemaContentType CurrentContentType
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 548859, RefRangeEnd = 548861, XrefRangeStart = 548859, XrefRangeEnd = 548859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_get_CurrentContentType_Internal_get_XmlSchemaContentType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002CEF RID: 11503 RVA: 0x000F05A4 File Offset: 0x000EE7A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 548862, RefRangeEnd = 548863, XrefRangeStart = 548861, XrefRangeEnd = 548862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetDtdSchemaInfo(IDtdInfo dtdSchemaInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dtdSchemaInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_SetDtdSchemaInfo_Internal_Void_IDtdInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000F73 RID: 3955
		// (get) Token: 0x06002CF0 RID: 11504 RVA: 0x000F0600 File Offset: 0x000EE800
		public unsafe bool StrictlyAssessed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_get_StrictlyAssessed_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000F74 RID: 3956
		// (get) Token: 0x06002CF1 RID: 11505 RVA: 0x000F0650 File Offset: 0x000EE850
		public unsafe bool HasSchema
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 548863, XrefRangeEnd = 548864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_get_HasSchema_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002CF2 RID: 11506 RVA: 0x000F06A0 File Offset: 0x000EE8A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 548865, RefRangeEnd = 548866, XrefRangeStart = 548864, XrefRangeEnd = 548865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetConcatenatedValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_GetConcatenatedValue_Internal_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002CF3 RID: 11507 RVA: 0x000F06EC File Offset: 0x000EE8EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 548901, RefRangeEnd = 548902, XrefRangeStart = 548866, XrefRangeEnd = 548901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object InternalValidateEndElement(XmlSchemaInfo schemaInfo, Object typedValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schemaInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typedValue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_InternalValidateEndElement_Private_Object_XmlSchemaInfo_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06002CF4 RID: 11508 RVA: 0x000F0774 File Offset: 0x000EE974
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 548940, RefRangeEnd = 548941, XrefRangeStart = 548902, XrefRangeEnd = 548940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessSchemaLocations(string xsiSchemaLocation, string xsiNoNamespaceSchemaLocation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(xsiSchemaLocation);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(xsiNoNamespaceSchemaLocation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_ProcessSchemaLocations_Private_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CF5 RID: 11509 RVA: 0x000F07E8 File Offset: 0x000EE9E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 548955, RefRangeEnd = 548956, XrefRangeStart = 548941, XrefRangeEnd = 548955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ValidateElementContext(XmlQualifiedName elementName, out bool invalidElementInContext)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elementName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &invalidElementInContext;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_ValidateElementContext_Private_Object_XmlQualifiedName_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06002CF6 RID: 11510 RVA: 0x000F086C File Offset: 0x000EEA6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 548956, XrefRangeEnd = 548972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaElement GetSubstitutionGroupHead(XmlQualifiedName member)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_GetSubstitutionGroupHead_Private_XmlSchemaElement_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaElement>(intPtr3) : null;
			}
		}

		// Token: 0x06002CF7 RID: 11511 RVA: 0x000F08DC File Offset: 0x000EEADC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 549001, RefRangeEnd = 549002, XrefRangeStart = 548972, XrefRangeEnd = 549001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ValidateAtomicValue(string stringValue, out XmlSchemaSimpleType memberType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(stringValue);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_ValidateAtomicValue_Private_Object_String_byref_XmlSchemaSimpleType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			memberType = ((intPtr4 == 0) ? null : new XmlSchemaSimpleType(intPtr4));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<Object>(intPtr5) : null;
		}

		// Token: 0x06002CF8 RID: 11512 RVA: 0x000F0978 File Offset: 0x000EEB78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 549021, RefRangeEnd = 549022, XrefRangeStart = 549002, XrefRangeEnd = 549021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ValidateAtomicValue(Object parsedValue, out XmlSchemaSimpleType memberType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parsedValue);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_ValidateAtomicValue_Private_Object_Object_byref_XmlSchemaSimpleType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			memberType = ((intPtr4 == 0) ? null : new XmlSchemaSimpleType(intPtr4));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<Object>(intPtr5) : null;
		}

		// Token: 0x06002CF9 RID: 11513 RVA: 0x000F0A14 File Offset: 0x000EEC14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 549022, XrefRangeEnd = 549024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetTypeName(SchemaDeclBase decl)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(decl);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_GetTypeName_Private_String_SchemaDeclBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002CFA RID: 11514 RVA: 0x000F0A78 File Offset: 0x000EEC78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 549024, XrefRangeEnd = 549026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SaveTextValue(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_SaveTextValue_Private_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002CFB RID: 11515 RVA: 0x000F0AD4 File Offset: 0x000EECD4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 549044, RefRangeEnd = 549046, XrefRangeStart = 549026, XrefRangeEnd = 549044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(XmlQualifiedName elementName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elementName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_Push_Private_Void_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002CFC RID: 11516 RVA: 0x000F0B30 File Offset: 0x000EED30
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 549055, RefRangeEnd = 549057, XrefRangeStart = 549046, XrefRangeEnd = 549055, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_Pop_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CFD RID: 11517 RVA: 0x000F0B74 File Offset: 0x000EED74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 549066, RefRangeEnd = 549067, XrefRangeStart = 549057, XrefRangeEnd = 549066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SchemaElementDecl FastGetElementDecl(XmlQualifiedName elementName, Object particle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elementName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(particle);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_FastGetElementDecl_Private_SchemaElementDecl_XmlQualifiedName_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SchemaElementDecl>(intPtr3) : null;
		}

		// Token: 0x06002CFE RID: 11518 RVA: 0x000F0BFC File Offset: 0x000EEDFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 549159, RefRangeEnd = 549160, XrefRangeStart = 549067, XrefRangeEnd = 549159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SchemaElementDecl CheckXsiTypeAndNil(SchemaElementDecl elementDecl, string xsiType, string xsiNil, ref bool declFound)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elementDecl);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(xsiType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(xsiNil);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &declFound;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_CheckXsiTypeAndNil_Private_SchemaElementDecl_SchemaElementDecl_String_String_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SchemaElementDecl>(intPtr3) : null;
		}

		// Token: 0x06002CFF RID: 11519 RVA: 0x000F0CB0 File Offset: 0x000EEEB0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 549178, RefRangeEnd = 549179, XrefRangeStart = 549160, XrefRangeEnd = 549178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowDeclNotFoundWarningOrError(bool declFound)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref declFound;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_ThrowDeclNotFoundWarningOrError_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002D00 RID: 11520 RVA: 0x000F0D04 File Offset: 0x000EEF04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 549179, XrefRangeEnd = 549188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckElementProperties()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_CheckElementProperties_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D01 RID: 11521 RVA: 0x000F0D48 File Offset: 0x000EEF48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 549188, XrefRangeEnd = 549190, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ValidateStartElementIdentityConstraints()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_ValidateStartElementIdentityConstraints_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D02 RID: 11522 RVA: 0x000F0D8C File Offset: 0x000EEF8C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 549208, RefRangeEnd = 549211, XrefRangeStart = 549190, XrefRangeEnd = 549208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SchemaAttDef CheckIsXmlAttribute(XmlQualifiedName attQName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attQName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_CheckIsXmlAttribute_Private_SchemaAttDef_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SchemaAttDef>(intPtr3) : null;
			}
		}

		// Token: 0x06002D03 RID: 11523 RVA: 0x000F0DFC File Offset: 0x000EEFFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 549211, XrefRangeEnd = 549225, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddXmlNamespaceSchema()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_AddXmlNamespaceSchema_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D04 RID: 11524 RVA: 0x000F0E40 File Offset: 0x000EF040
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 549225, XrefRangeEnd = 549230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object CheckMixedValueConstraint(string elementValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(elementValue);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_CheckMixedValueConstraint_Internal_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06002D05 RID: 11525 RVA: 0x000F0EB0 File Offset: 0x000EF0B0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 549259, RefRangeEnd = 549261, XrefRangeStart = 549230, XrefRangeEnd = 549259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadSchema(string uri, string url)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(uri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(url);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_LoadSchema_Private_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D06 RID: 11526 RVA: 0x000F0F24 File Offset: 0x000EF124
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 549267, RefRangeEnd = 549272, XrefRangeStart = 549261, XrefRangeEnd = 549267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RecompileSchemaSet()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_RecompileSchemaSet_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D07 RID: 11527 RVA: 0x000F0F68 File Offset: 0x000EF168
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 549286, RefRangeEnd = 549288, XrefRangeStart = 549272, XrefRangeEnd = 549286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessTokenizedType(XmlTokenizedType ttype, string name, bool attrValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ttype;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref attrValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_ProcessTokenizedType_Private_Void_XmlTokenizedType_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D08 RID: 11528 RVA: 0x000F0FE8 File Offset: 0x000EF1E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 549297, RefRangeEnd = 549298, XrefRangeStart = 549288, XrefRangeEnd = 549297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object CheckAttributeValue(Object value, SchemaAttDef attdef)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attdef);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_CheckAttributeValue_Private_Object_Object_SchemaAttDef_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06002D09 RID: 11529 RVA: 0x000F1070 File Offset: 0x000EF270
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 549310, RefRangeEnd = 549311, XrefRangeStart = 549298, XrefRangeEnd = 549310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object CheckElementValue(string stringValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(stringValue);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_CheckElementValue_Private_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06002D0A RID: 11530 RVA: 0x000F10E0 File Offset: 0x000EF2E0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 549320, RefRangeEnd = 549324, XrefRangeStart = 549311, XrefRangeEnd = 549320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckTokenizedTypes(XmlSchemaDatatype dtype, Object typedValue, bool attrValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dtype);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typedValue);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref attrValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_CheckTokenizedTypes_Private_Void_XmlSchemaDatatype_Object_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D0B RID: 11531 RVA: 0x000F1164 File Offset: 0x000EF364
		[CallerCount(0)]
		public unsafe Object FindId(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_FindId_Private_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06002D0C RID: 11532 RVA: 0x000F11D4 File Offset: 0x000EF3D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 549324, XrefRangeEnd = 549334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckForwardRefs()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_CheckForwardRefs_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000F75 RID: 3957
		// (get) Token: 0x06002D0D RID: 11533 RVA: 0x000F1218 File Offset: 0x000EF418
		public unsafe bool HasIdentityConstraints
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 549334, RefRangeEnd = 549335, XrefRangeStart = 549334, XrefRangeEnd = 549334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_get_HasIdentityConstraints_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000F76 RID: 3958
		// (get) Token: 0x06002D0E RID: 11534 RVA: 0x000F1268 File Offset: 0x000EF468
		public unsafe bool ProcessIdentityConstraints
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_get_ProcessIdentityConstraints_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000F77 RID: 3959
		// (get) Token: 0x06002D0F RID: 11535 RVA: 0x000F12B8 File Offset: 0x000EF4B8
		public unsafe bool ReportValidationWarnings
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_get_ReportValidationWarnings_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000F78 RID: 3960
		// (get) Token: 0x06002D10 RID: 11536 RVA: 0x000F1308 File Offset: 0x000EF508
		public unsafe bool ProcessSchemaHints
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 549335, RefRangeEnd = 549336, XrefRangeStart = 549335, XrefRangeEnd = 549335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_get_ProcessSchemaHints_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002D11 RID: 11537 RVA: 0x000F1358 File Offset: 0x000EF558
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 549340, RefRangeEnd = 549348, XrefRangeStart = 549336, XrefRangeEnd = 549340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckStateTransition(ValidatorState toState, string methodName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref toState;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(methodName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_CheckStateTransition_Private_Void_ValidatorState_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D12 RID: 11538 RVA: 0x000F13C4 File Offset: 0x000EF5C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 549348, XrefRangeEnd = 549351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearPSVI()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_ClearPSVI_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D13 RID: 11539 RVA: 0x000F1408 File Offset: 0x000EF608
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 549371, RefRangeEnd = 549373, XrefRangeStart = 549351, XrefRangeEnd = 549371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckRequiredAttributes(SchemaElementDecl currentElementDecl)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(currentElementDecl);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_CheckRequiredAttributes_Private_Void_SchemaElementDecl_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002D14 RID: 11540 RVA: 0x000F1464 File Offset: 0x000EF664
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 549385, RefRangeEnd = 549388, XrefRangeStart = 549373, XrefRangeEnd = 549385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaElement GetSchemaElement()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_GetSchemaElement_Private_XmlSchemaElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaElement>(intPtr3) : null;
		}

		// Token: 0x06002D15 RID: 11541 RVA: 0x000F14BC File Offset: 0x000EF6BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 549413, RefRangeEnd = 549415, XrefRangeStart = 549388, XrefRangeEnd = 549413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetDefaultAttributePrefix(string attributeNS)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(attributeNS);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_GetDefaultAttributePrefix_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002D16 RID: 11542 RVA: 0x000F1520 File Offset: 0x000EF720
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 549453, RefRangeEnd = 549455, XrefRangeStart = 549415, XrefRangeEnd = 549453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddIdentityConstraints()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_AddIdentityConstraints_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D17 RID: 11543 RVA: 0x000F1564 File Offset: 0x000EF764
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 549477, RefRangeEnd = 549479, XrefRangeStart = 549455, XrefRangeEnd = 549477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ElementIdentityConstraints()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_ElementIdentityConstraints_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D18 RID: 11544 RVA: 0x000F15A8 File Offset: 0x000EF7A8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 549500, RefRangeEnd = 549502, XrefRangeStart = 549479, XrefRangeEnd = 549500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AttributeIdentityConstraints(string name, string ns, Object obj, string sobj, XmlSchemaDatatype datatype)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(sobj);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(datatype);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_AttributeIdentityConstraints_Private_Void_String_String_Object_String_XmlSchemaDatatype_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D19 RID: 11545 RVA: 0x000F1664 File Offset: 0x000EF864
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 549598, RefRangeEnd = 549599, XrefRangeStart = 549502, XrefRangeEnd = 549598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EndElementIdentityConstraints(Object typedValue, string stringValue, XmlSchemaDatatype datatype)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typedValue);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(stringValue);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(datatype);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_EndElementIdentityConstraints_Private_Void_Object_String_XmlSchemaDatatype_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D1A RID: 11546 RVA: 0x000F16F0 File Offset: 0x000EF8F0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 549633, RefRangeEnd = 549638, XrefRangeStart = 549599, XrefRangeEnd = 549633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ElementValidationError(XmlQualifiedName name, ValidationState context, ValidationEventHandler eventHandler, Object sender, string sourceUri, int lineNo, int linePos, XmlSchemaSet schemaSet)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventHandler);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sender);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(sourceUri);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lineNo;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref linePos;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schemaSet);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_ElementValidationError_Internal_Static_Void_XmlQualifiedName_ValidationState_ValidationEventHandler_Object_String_Int32_Int32_XmlSchemaSet_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D1B RID: 11547 RVA: 0x000F17D8 File Offset: 0x000EF9D8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 549679, RefRangeEnd = 549683, XrefRangeStart = 549638, XrefRangeEnd = 549679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CompleteValidationError(ValidationState context, ValidationEventHandler eventHandler, Object sender, string sourceUri, int lineNo, int linePos, XmlSchemaSet schemaSet)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventHandler);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sender);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(sourceUri);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lineNo;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref linePos;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schemaSet);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_CompleteValidationError_Internal_Static_Void_ValidationState_ValidationEventHandler_Object_String_Int32_Int32_XmlSchemaSet_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D1C RID: 11548 RVA: 0x000F18A8 File Offset: 0x000EFAA8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 549729, RefRangeEnd = 549733, XrefRangeStart = 549683, XrefRangeEnd = 549729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string PrintExpectedElements(ArrayList expected, bool getParticles)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref getParticles;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_PrintExpectedElements_Internal_Static_String_ArrayList_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002D1D RID: 11549 RVA: 0x000F1910 File Offset: 0x000EFB10
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 549749, RefRangeEnd = 549750, XrefRangeStart = 549733, XrefRangeEnd = 549749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string PrintNames(ArrayList expected)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_PrintNames_Private_Static_String_ArrayList_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002D1E RID: 11550 RVA: 0x000F1964 File Offset: 0x000EFB64
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 549799, RefRangeEnd = 549801, XrefRangeStart = 549750, XrefRangeEnd = 549799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PrintNamesWithNS(ArrayList expected, StringBuilder builder)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(builder);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_PrintNamesWithNS_Private_Static_Void_ArrayList_StringBuilder_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D1F RID: 11551 RVA: 0x000F19C8 File Offset: 0x000EFBC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 549801, XrefRangeEnd = 549835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EnumerateAny(StringBuilder builder, string namespaces)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(namespaces);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_EnumerateAny_Private_Static_Void_StringBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D20 RID: 11552 RVA: 0x000F1A2C File Offset: 0x000EFC2C
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 549838, RefRangeEnd = 549852, XrefRangeStart = 549835, XrefRangeEnd = 549838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string QNameString(string localName, string ns)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(localName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_QNameString_Internal_Static_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002D21 RID: 11553 RVA: 0x000F1A98 File Offset: 0x000EFC98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 549852, XrefRangeEnd = 549857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string BuildElementName(XmlQualifiedName qname)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qname);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_BuildElementName_Internal_Static_String_XmlQualifiedName_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002D22 RID: 11554 RVA: 0x000F1AEC File Offset: 0x000EFCEC
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 549881, RefRangeEnd = 549888, XrefRangeStart = 549857, XrefRangeEnd = 549881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string BuildElementName(string localName, string ns)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(localName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_BuildElementName_Internal_Static_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002D23 RID: 11555 RVA: 0x000F1B58 File Offset: 0x000EFD58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 549888, XrefRangeEnd = 549901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessEntity(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_ProcessEntity_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002D24 RID: 11556 RVA: 0x000F1BB4 File Offset: 0x000EFDB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 549904, RefRangeEnd = 549905, XrefRangeStart = 549901, XrefRangeEnd = 549904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendValidationEvent(string code)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(code);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002D25 RID: 11557 RVA: 0x000F1C10 File Offset: 0x000EFE10
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 549916, RefRangeEnd = 549922, XrefRangeStart = 549905, XrefRangeEnd = 549916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendValidationEvent(string code, Il2CppStringArray args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(code);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D26 RID: 11558 RVA: 0x000F1C84 File Offset: 0x000EFE84
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 549933, RefRangeEnd = 549954, XrefRangeStart = 549922, XrefRangeEnd = 549933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendValidationEvent(string code, string arg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(code);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(arg);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D27 RID: 11559 RVA: 0x000F1CF8 File Offset: 0x000EFEF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 549977, RefRangeEnd = 549978, XrefRangeStart = 549954, XrefRangeEnd = 549977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendValidationEvent(string code, string arg1, string arg2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(code);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(arg1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(arg2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D28 RID: 11560 RVA: 0x000F1D84 File Offset: 0x000EFF84
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 549988, RefRangeEnd = 549989, XrefRangeStart = 549978, XrefRangeEnd = 549988, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendValidationEvent(string code, Il2CppStringArray args, Exception innerException, XmlSeverityType severity)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(code);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(innerException);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref severity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_Il2CppStringArray_Exception_XmlSeverityType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D29 RID: 11561 RVA: 0x000F1E20 File Offset: 0x000F0020
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 550000, RefRangeEnd = 550004, XrefRangeStart = 549989, XrefRangeEnd = 550000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendValidationEvent(string code, Il2CppStringArray args, Exception innerException)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(code);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(innerException);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_Il2CppStringArray_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D2A RID: 11562 RVA: 0x000F1EAC File Offset: 0x000F00AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 550004, XrefRangeEnd = 550005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendValidationEvent(XmlSchemaValidationException e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_SendValidationEvent_Private_Void_XmlSchemaValidationException_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002D2B RID: 11563 RVA: 0x000F1F08 File Offset: 0x000F0108
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 550011, RefRangeEnd = 550013, XrefRangeStart = 550005, XrefRangeEnd = 550011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendValidationEvent(XmlSchemaException e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_SendValidationEvent_Private_Void_XmlSchemaException_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002D2C RID: 11564 RVA: 0x000F1F64 File Offset: 0x000F0164
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 550023, RefRangeEnd = 550029, XrefRangeStart = 550013, XrefRangeEnd = 550023, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendValidationEvent(string code, string msg, XmlSeverityType severity)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(code);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(msg);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref severity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_String_XmlSeverityType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D2D RID: 11565 RVA: 0x000F1FE8 File Offset: 0x000F01E8
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 550033, RefRangeEnd = 550045, XrefRangeStart = 550029, XrefRangeEnd = 550033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendValidationEvent(XmlSchemaValidationException e, XmlSeverityType severity)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref severity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_SendValidationEvent_Private_Void_XmlSchemaValidationException_XmlSeverityType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D2E RID: 11566 RVA: 0x000F2054 File Offset: 0x000F0254
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 550050, RefRangeEnd = 550052, XrefRangeStart = 550045, XrefRangeEnd = 550050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SendValidationEvent(ValidationEventHandler eventHandler, Object sender, XmlSchemaValidationException e, XmlSeverityType severity)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventHandler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sender);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref severity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaValidator.NativeMethodInfoPtr_SendValidationEvent_Internal_Static_Void_ValidationEventHandler_Object_XmlSchemaValidationException_XmlSeverityType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D2F RID: 11567 RVA: 0x000F20E4 File Offset: 0x000F02E4
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSchemaValidator()
		{
			Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlSchemaValidator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr);
			XmlSchemaValidator.NativeFieldInfoPtr_schemaSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "schemaSet");
			XmlSchemaValidator.NativeFieldInfoPtr_validationFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "validationFlags");
			XmlSchemaValidator.NativeFieldInfoPtr_startIDConstraint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "startIDConstraint");
			XmlSchemaValidator.NativeFieldInfoPtr_isRoot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "isRoot");
			XmlSchemaValidator.NativeFieldInfoPtr_rootHasSchema = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "rootHasSchema");
			XmlSchemaValidator.NativeFieldInfoPtr_attrValid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "attrValid");
			XmlSchemaValidator.NativeFieldInfoPtr_checkEntity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "checkEntity");
			XmlSchemaValidator.NativeFieldInfoPtr_compiledSchemaInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "compiledSchemaInfo");
			XmlSchemaValidator.NativeFieldInfoPtr_dtdSchemaInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "dtdSchemaInfo");
			XmlSchemaValidator.NativeFieldInfoPtr_validatedNamespaces = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "validatedNamespaces");
			XmlSchemaValidator.NativeFieldInfoPtr_validationStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "validationStack");
			XmlSchemaValidator.NativeFieldInfoPtr_context = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "context");
			XmlSchemaValidator.NativeFieldInfoPtr_currentState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "currentState");
			XmlSchemaValidator.NativeFieldInfoPtr_attPresence = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "attPresence");
			XmlSchemaValidator.NativeFieldInfoPtr_wildID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "wildID");
			XmlSchemaValidator.NativeFieldInfoPtr_IDs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "IDs");
			XmlSchemaValidator.NativeFieldInfoPtr_idRefListHead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "idRefListHead");
			XmlSchemaValidator.NativeFieldInfoPtr_contextQName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "contextQName");
			XmlSchemaValidator.NativeFieldInfoPtr_NsXs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "NsXs");
			XmlSchemaValidator.NativeFieldInfoPtr_NsXsi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "NsXsi");
			XmlSchemaValidator.NativeFieldInfoPtr_NsXmlNs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "NsXmlNs");
			XmlSchemaValidator.NativeFieldInfoPtr_NsXml = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "NsXml");
			XmlSchemaValidator.NativeFieldInfoPtr_partialValidationType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "partialValidationType");
			XmlSchemaValidator.NativeFieldInfoPtr_textValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "textValue");
			XmlSchemaValidator.NativeFieldInfoPtr_eventHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "eventHandler");
			XmlSchemaValidator.NativeFieldInfoPtr_validationEventSender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "validationEventSender");
			XmlSchemaValidator.NativeFieldInfoPtr_nameTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "nameTable");
			XmlSchemaValidator.NativeFieldInfoPtr_positionInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "positionInfo");
			XmlSchemaValidator.NativeFieldInfoPtr_dummyPositionInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "dummyPositionInfo");
			XmlSchemaValidator.NativeFieldInfoPtr_xmlResolver = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "xmlResolver");
			XmlSchemaValidator.NativeFieldInfoPtr_sourceUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "sourceUri");
			XmlSchemaValidator.NativeFieldInfoPtr_sourceUriString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "sourceUriString");
			XmlSchemaValidator.NativeFieldInfoPtr_nsResolver = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "nsResolver");
			XmlSchemaValidator.NativeFieldInfoPtr_processContents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "processContents");
			XmlSchemaValidator.NativeFieldInfoPtr_xsiTypeString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "xsiTypeString");
			XmlSchemaValidator.NativeFieldInfoPtr_xsiNilString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "xsiNilString");
			XmlSchemaValidator.NativeFieldInfoPtr_xsiSchemaLocationString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "xsiSchemaLocationString");
			XmlSchemaValidator.NativeFieldInfoPtr_xsiNoNamespaceSchemaLocationString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "xsiNoNamespaceSchemaLocationString");
			XmlSchemaValidator.NativeFieldInfoPtr_dtQName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "dtQName");
			XmlSchemaValidator.NativeFieldInfoPtr_dtCDATA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "dtCDATA");
			XmlSchemaValidator.NativeFieldInfoPtr_dtStringArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "dtStringArray");
			XmlSchemaValidator.NativeFieldInfoPtr_EmptyParticleArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "EmptyParticleArray");
			XmlSchemaValidator.NativeFieldInfoPtr_EmptyAttributeArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "EmptyAttributeArray");
			XmlSchemaValidator.NativeFieldInfoPtr_xmlCharType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "xmlCharType");
			XmlSchemaValidator.NativeFieldInfoPtr_ValidStates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "ValidStates");
			XmlSchemaValidator.NativeFieldInfoPtr_MethodNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, "MethodNames");
			XmlSchemaValidator.NativeMethodInfoPtr__ctor_Public_Void_XmlNameTable_XmlSchemaSet_IXmlNamespaceResolver_XmlSchemaValidationFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669191);
			XmlSchemaValidator.NativeMethodInfoPtr_Init_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669192);
			XmlSchemaValidator.NativeMethodInfoPtr_Reset_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669193);
			XmlSchemaValidator.NativeMethodInfoPtr_set_XmlResolver_Public_set_Void_XmlResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669194);
			XmlSchemaValidator.NativeMethodInfoPtr_set_LineInfoProvider_Public_set_Void_IXmlLineInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669195);
			XmlSchemaValidator.NativeMethodInfoPtr_set_SourceUri_Public_set_Void_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669196);
			XmlSchemaValidator.NativeMethodInfoPtr_set_ValidationEventSender_Public_set_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669197);
			XmlSchemaValidator.NativeMethodInfoPtr_add_ValidationEventHandler_Public_add_Void_ValidationEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669198);
			XmlSchemaValidator.NativeMethodInfoPtr_remove_ValidationEventHandler_Public_rem_Void_ValidationEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669199);
			XmlSchemaValidator.NativeMethodInfoPtr_AddSchema_Public_Void_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669200);
			XmlSchemaValidator.NativeMethodInfoPtr_Initialize_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669201);
			XmlSchemaValidator.NativeMethodInfoPtr_Initialize_Public_Void_XmlSchemaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669202);
			XmlSchemaValidator.NativeMethodInfoPtr_ValidateElement_Public_Void_String_String_XmlSchemaInfo_String_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669203);
			XmlSchemaValidator.NativeMethodInfoPtr_ValidateAttribute_Public_Object_String_String_XmlValueGetter_XmlSchemaInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669204);
			XmlSchemaValidator.NativeMethodInfoPtr_ValidateAttribute_Private_Object_String_String_XmlValueGetter_String_XmlSchemaInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669205);
			XmlSchemaValidator.NativeMethodInfoPtr_ValidateEndOfAttributes_Public_Void_XmlSchemaInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669206);
			XmlSchemaValidator.NativeMethodInfoPtr_ValidateText_Public_Void_XmlValueGetter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669207);
			XmlSchemaValidator.NativeMethodInfoPtr_ValidateText_Private_Void_String_XmlValueGetter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669208);
			XmlSchemaValidator.NativeMethodInfoPtr_ValidateWhitespace_Public_Void_XmlValueGetter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669209);
			XmlSchemaValidator.NativeMethodInfoPtr_ValidateWhitespace_Private_Void_String_XmlValueGetter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669210);
			XmlSchemaValidator.NativeMethodInfoPtr_ValidateEndElement_Public_Object_XmlSchemaInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669211);
			XmlSchemaValidator.NativeMethodInfoPtr_SkipToEndElement_Public_Void_XmlSchemaInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669212);
			XmlSchemaValidator.NativeMethodInfoPtr_EndValidation_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669213);
			XmlSchemaValidator.NativeMethodInfoPtr_GetUnspecifiedDefaultAttributes_Internal_Void_ArrayList_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669214);
			XmlSchemaValidator.NativeMethodInfoPtr_get_SchemaSet_Internal_get_XmlSchemaSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669215);
			XmlSchemaValidator.NativeMethodInfoPtr_get_ValidationFlags_Internal_get_XmlSchemaValidationFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669216);
			XmlSchemaValidator.NativeMethodInfoPtr_get_CurrentContentType_Internal_get_XmlSchemaContentType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669217);
			XmlSchemaValidator.NativeMethodInfoPtr_SetDtdSchemaInfo_Internal_Void_IDtdInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669218);
			XmlSchemaValidator.NativeMethodInfoPtr_get_StrictlyAssessed_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669219);
			XmlSchemaValidator.NativeMethodInfoPtr_get_HasSchema_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669220);
			XmlSchemaValidator.NativeMethodInfoPtr_GetConcatenatedValue_Internal_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669221);
			XmlSchemaValidator.NativeMethodInfoPtr_InternalValidateEndElement_Private_Object_XmlSchemaInfo_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669222);
			XmlSchemaValidator.NativeMethodInfoPtr_ProcessSchemaLocations_Private_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669223);
			XmlSchemaValidator.NativeMethodInfoPtr_ValidateElementContext_Private_Object_XmlQualifiedName_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669224);
			XmlSchemaValidator.NativeMethodInfoPtr_GetSubstitutionGroupHead_Private_XmlSchemaElement_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669225);
			XmlSchemaValidator.NativeMethodInfoPtr_ValidateAtomicValue_Private_Object_String_byref_XmlSchemaSimpleType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669226);
			XmlSchemaValidator.NativeMethodInfoPtr_ValidateAtomicValue_Private_Object_Object_byref_XmlSchemaSimpleType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669227);
			XmlSchemaValidator.NativeMethodInfoPtr_GetTypeName_Private_String_SchemaDeclBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669228);
			XmlSchemaValidator.NativeMethodInfoPtr_SaveTextValue_Private_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669229);
			XmlSchemaValidator.NativeMethodInfoPtr_Push_Private_Void_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669230);
			XmlSchemaValidator.NativeMethodInfoPtr_Pop_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669231);
			XmlSchemaValidator.NativeMethodInfoPtr_FastGetElementDecl_Private_SchemaElementDecl_XmlQualifiedName_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669232);
			XmlSchemaValidator.NativeMethodInfoPtr_CheckXsiTypeAndNil_Private_SchemaElementDecl_SchemaElementDecl_String_String_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669233);
			XmlSchemaValidator.NativeMethodInfoPtr_ThrowDeclNotFoundWarningOrError_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669234);
			XmlSchemaValidator.NativeMethodInfoPtr_CheckElementProperties_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669235);
			XmlSchemaValidator.NativeMethodInfoPtr_ValidateStartElementIdentityConstraints_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669236);
			XmlSchemaValidator.NativeMethodInfoPtr_CheckIsXmlAttribute_Private_SchemaAttDef_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669237);
			XmlSchemaValidator.NativeMethodInfoPtr_AddXmlNamespaceSchema_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669238);
			XmlSchemaValidator.NativeMethodInfoPtr_CheckMixedValueConstraint_Internal_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669239);
			XmlSchemaValidator.NativeMethodInfoPtr_LoadSchema_Private_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669240);
			XmlSchemaValidator.NativeMethodInfoPtr_RecompileSchemaSet_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669241);
			XmlSchemaValidator.NativeMethodInfoPtr_ProcessTokenizedType_Private_Void_XmlTokenizedType_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669242);
			XmlSchemaValidator.NativeMethodInfoPtr_CheckAttributeValue_Private_Object_Object_SchemaAttDef_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669243);
			XmlSchemaValidator.NativeMethodInfoPtr_CheckElementValue_Private_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669244);
			XmlSchemaValidator.NativeMethodInfoPtr_CheckTokenizedTypes_Private_Void_XmlSchemaDatatype_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669245);
			XmlSchemaValidator.NativeMethodInfoPtr_FindId_Private_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669246);
			XmlSchemaValidator.NativeMethodInfoPtr_CheckForwardRefs_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669247);
			XmlSchemaValidator.NativeMethodInfoPtr_get_HasIdentityConstraints_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669248);
			XmlSchemaValidator.NativeMethodInfoPtr_get_ProcessIdentityConstraints_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669249);
			XmlSchemaValidator.NativeMethodInfoPtr_get_ReportValidationWarnings_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669250);
			XmlSchemaValidator.NativeMethodInfoPtr_get_ProcessSchemaHints_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669251);
			XmlSchemaValidator.NativeMethodInfoPtr_CheckStateTransition_Private_Void_ValidatorState_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669252);
			XmlSchemaValidator.NativeMethodInfoPtr_ClearPSVI_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669253);
			XmlSchemaValidator.NativeMethodInfoPtr_CheckRequiredAttributes_Private_Void_SchemaElementDecl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669254);
			XmlSchemaValidator.NativeMethodInfoPtr_GetSchemaElement_Private_XmlSchemaElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669255);
			XmlSchemaValidator.NativeMethodInfoPtr_GetDefaultAttributePrefix_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669256);
			XmlSchemaValidator.NativeMethodInfoPtr_AddIdentityConstraints_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669257);
			XmlSchemaValidator.NativeMethodInfoPtr_ElementIdentityConstraints_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669258);
			XmlSchemaValidator.NativeMethodInfoPtr_AttributeIdentityConstraints_Private_Void_String_String_Object_String_XmlSchemaDatatype_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669259);
			XmlSchemaValidator.NativeMethodInfoPtr_EndElementIdentityConstraints_Private_Void_Object_String_XmlSchemaDatatype_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669260);
			XmlSchemaValidator.NativeMethodInfoPtr_ElementValidationError_Internal_Static_Void_XmlQualifiedName_ValidationState_ValidationEventHandler_Object_String_Int32_Int32_XmlSchemaSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669261);
			XmlSchemaValidator.NativeMethodInfoPtr_CompleteValidationError_Internal_Static_Void_ValidationState_ValidationEventHandler_Object_String_Int32_Int32_XmlSchemaSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669262);
			XmlSchemaValidator.NativeMethodInfoPtr_PrintExpectedElements_Internal_Static_String_ArrayList_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669263);
			XmlSchemaValidator.NativeMethodInfoPtr_PrintNames_Private_Static_String_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669264);
			XmlSchemaValidator.NativeMethodInfoPtr_PrintNamesWithNS_Private_Static_Void_ArrayList_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669265);
			XmlSchemaValidator.NativeMethodInfoPtr_EnumerateAny_Private_Static_Void_StringBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669266);
			XmlSchemaValidator.NativeMethodInfoPtr_QNameString_Internal_Static_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669267);
			XmlSchemaValidator.NativeMethodInfoPtr_BuildElementName_Internal_Static_String_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669268);
			XmlSchemaValidator.NativeMethodInfoPtr_BuildElementName_Internal_Static_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669269);
			XmlSchemaValidator.NativeMethodInfoPtr_ProcessEntity_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669270);
			XmlSchemaValidator.NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669271);
			XmlSchemaValidator.NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669272);
			XmlSchemaValidator.NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669273);
			XmlSchemaValidator.NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669274);
			XmlSchemaValidator.NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_Il2CppStringArray_Exception_XmlSeverityType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669275);
			XmlSchemaValidator.NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_Il2CppStringArray_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669276);
			XmlSchemaValidator.NativeMethodInfoPtr_SendValidationEvent_Private_Void_XmlSchemaValidationException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669277);
			XmlSchemaValidator.NativeMethodInfoPtr_SendValidationEvent_Private_Void_XmlSchemaException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669278);
			XmlSchemaValidator.NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_String_XmlSeverityType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669279);
			XmlSchemaValidator.NativeMethodInfoPtr_SendValidationEvent_Private_Void_XmlSchemaValidationException_XmlSeverityType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669280);
			XmlSchemaValidator.NativeMethodInfoPtr_SendValidationEvent_Internal_Static_Void_ValidationEventHandler_Object_XmlSchemaValidationException_XmlSeverityType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaValidator>.NativeClassPtr, 100669281);
		}

		// Token: 0x06002D30 RID: 11568 RVA: 0x000021EC File Offset: 0x000003EC
		public XmlSchemaValidator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000F3E RID: 3902
		// (get) Token: 0x06002D31 RID: 11569 RVA: 0x000F2BC8 File Offset: 0x000F0DC8
		// (set) Token: 0x06002D32 RID: 11570 RVA: 0x000F2BFC File Offset: 0x000F0DFC
		public unsafe XmlSchemaSet schemaSet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_schemaSet);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaSet>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_schemaSet), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F3F RID: 3903
		// (get) Token: 0x06002D33 RID: 11571 RVA: 0x000F2C24 File Offset: 0x000F0E24
		// (set) Token: 0x06002D34 RID: 11572 RVA: 0x000F2C4C File Offset: 0x000F0E4C
		public unsafe XmlSchemaValidationFlags validationFlags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_validationFlags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_validationFlags)) = value;
			}
		}

		// Token: 0x17000F40 RID: 3904
		// (get) Token: 0x06002D35 RID: 11573 RVA: 0x000F2C70 File Offset: 0x000F0E70
		// (set) Token: 0x06002D36 RID: 11574 RVA: 0x000F2C98 File Offset: 0x000F0E98
		public unsafe int startIDConstraint
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_startIDConstraint);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_startIDConstraint)) = value;
			}
		}

		// Token: 0x17000F41 RID: 3905
		// (get) Token: 0x06002D37 RID: 11575 RVA: 0x000F2CBC File Offset: 0x000F0EBC
		// (set) Token: 0x06002D38 RID: 11576 RVA: 0x000F2CE4 File Offset: 0x000F0EE4
		public unsafe bool isRoot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_isRoot);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_isRoot)) = value;
			}
		}

		// Token: 0x17000F42 RID: 3906
		// (get) Token: 0x06002D39 RID: 11577 RVA: 0x000F2D08 File Offset: 0x000F0F08
		// (set) Token: 0x06002D3A RID: 11578 RVA: 0x000F2D30 File Offset: 0x000F0F30
		public unsafe bool rootHasSchema
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_rootHasSchema);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_rootHasSchema)) = value;
			}
		}

		// Token: 0x17000F43 RID: 3907
		// (get) Token: 0x06002D3B RID: 11579 RVA: 0x000F2D54 File Offset: 0x000F0F54
		// (set) Token: 0x06002D3C RID: 11580 RVA: 0x000F2D7C File Offset: 0x000F0F7C
		public unsafe bool attrValid
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_attrValid);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_attrValid)) = value;
			}
		}

		// Token: 0x17000F44 RID: 3908
		// (get) Token: 0x06002D3D RID: 11581 RVA: 0x000F2DA0 File Offset: 0x000F0FA0
		// (set) Token: 0x06002D3E RID: 11582 RVA: 0x000F2DC8 File Offset: 0x000F0FC8
		public unsafe bool checkEntity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_checkEntity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_checkEntity)) = value;
			}
		}

		// Token: 0x17000F45 RID: 3909
		// (get) Token: 0x06002D3F RID: 11583 RVA: 0x000F2DEC File Offset: 0x000F0FEC
		// (set) Token: 0x06002D40 RID: 11584 RVA: 0x000F2E20 File Offset: 0x000F1020
		public unsafe SchemaInfo compiledSchemaInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_compiledSchemaInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SchemaInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_compiledSchemaInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F46 RID: 3910
		// (get) Token: 0x06002D41 RID: 11585 RVA: 0x000F2E48 File Offset: 0x000F1048
		// (set) Token: 0x06002D42 RID: 11586 RVA: 0x000F2E7C File Offset: 0x000F107C
		public unsafe IDtdInfo dtdSchemaInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_dtdSchemaInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDtdInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_dtdSchemaInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F47 RID: 3911
		// (get) Token: 0x06002D43 RID: 11587 RVA: 0x000F2EA4 File Offset: 0x000F10A4
		// (set) Token: 0x06002D44 RID: 11588 RVA: 0x000F2ED8 File Offset: 0x000F10D8
		public unsafe Hashtable validatedNamespaces
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_validatedNamespaces);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_validatedNamespaces), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F48 RID: 3912
		// (get) Token: 0x06002D45 RID: 11589 RVA: 0x000F2F00 File Offset: 0x000F1100
		// (set) Token: 0x06002D46 RID: 11590 RVA: 0x000F2F34 File Offset: 0x000F1134
		public unsafe HWStack validationStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_validationStack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HWStack>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_validationStack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F49 RID: 3913
		// (get) Token: 0x06002D47 RID: 11591 RVA: 0x000F2F5C File Offset: 0x000F115C
		// (set) Token: 0x06002D48 RID: 11592 RVA: 0x000F2F90 File Offset: 0x000F1190
		public unsafe ValidationState context
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_context);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ValidationState>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_context), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F4A RID: 3914
		// (get) Token: 0x06002D49 RID: 11593 RVA: 0x000F2FB8 File Offset: 0x000F11B8
		// (set) Token: 0x06002D4A RID: 11594 RVA: 0x000F2FE0 File Offset: 0x000F11E0
		public unsafe ValidatorState currentState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_currentState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_currentState)) = value;
			}
		}

		// Token: 0x17000F4B RID: 3915
		// (get) Token: 0x06002D4B RID: 11595 RVA: 0x000F3004 File Offset: 0x000F1204
		// (set) Token: 0x06002D4C RID: 11596 RVA: 0x000F3038 File Offset: 0x000F1238
		public unsafe Hashtable attPresence
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_attPresence);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_attPresence), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F4C RID: 3916
		// (get) Token: 0x06002D4D RID: 11597 RVA: 0x000F3060 File Offset: 0x000F1260
		// (set) Token: 0x06002D4E RID: 11598 RVA: 0x000F3094 File Offset: 0x000F1294
		public unsafe SchemaAttDef wildID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_wildID);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SchemaAttDef>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_wildID), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F4D RID: 3917
		// (get) Token: 0x06002D4F RID: 11599 RVA: 0x000F30BC File Offset: 0x000F12BC
		// (set) Token: 0x06002D50 RID: 11600 RVA: 0x000F30F0 File Offset: 0x000F12F0
		public unsafe Hashtable IDs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_IDs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_IDs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F4E RID: 3918
		// (get) Token: 0x06002D51 RID: 11601 RVA: 0x000F3118 File Offset: 0x000F1318
		// (set) Token: 0x06002D52 RID: 11602 RVA: 0x000F314C File Offset: 0x000F134C
		public unsafe IdRefNode idRefListHead
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_idRefListHead);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdRefNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_idRefListHead), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F4F RID: 3919
		// (get) Token: 0x06002D53 RID: 11603 RVA: 0x000F3174 File Offset: 0x000F1374
		// (set) Token: 0x06002D54 RID: 11604 RVA: 0x000F31A8 File Offset: 0x000F13A8
		public unsafe XmlQualifiedName contextQName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_contextQName);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_contextQName), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F50 RID: 3920
		// (get) Token: 0x06002D55 RID: 11605 RVA: 0x000F31D0 File Offset: 0x000F13D0
		// (set) Token: 0x06002D56 RID: 11606 RVA: 0x000F31F9 File Offset: 0x000F13F9
		public unsafe string NsXs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_NsXs);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_NsXs), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F51 RID: 3921
		// (get) Token: 0x06002D57 RID: 11607 RVA: 0x000F3220 File Offset: 0x000F1420
		// (set) Token: 0x06002D58 RID: 11608 RVA: 0x000F3249 File Offset: 0x000F1449
		public unsafe string NsXsi
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_NsXsi);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_NsXsi), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F52 RID: 3922
		// (get) Token: 0x06002D59 RID: 11609 RVA: 0x000F3270 File Offset: 0x000F1470
		// (set) Token: 0x06002D5A RID: 11610 RVA: 0x000F3299 File Offset: 0x000F1499
		public unsafe string NsXmlNs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_NsXmlNs);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_NsXmlNs), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F53 RID: 3923
		// (get) Token: 0x06002D5B RID: 11611 RVA: 0x000F32C0 File Offset: 0x000F14C0
		// (set) Token: 0x06002D5C RID: 11612 RVA: 0x000F32E9 File Offset: 0x000F14E9
		public unsafe string NsXml
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_NsXml);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_NsXml), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F54 RID: 3924
		// (get) Token: 0x06002D5D RID: 11613 RVA: 0x000F3310 File Offset: 0x000F1510
		// (set) Token: 0x06002D5E RID: 11614 RVA: 0x000F3344 File Offset: 0x000F1544
		public unsafe XmlSchemaObject partialValidationType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_partialValidationType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_partialValidationType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F55 RID: 3925
		// (get) Token: 0x06002D5F RID: 11615 RVA: 0x000F336C File Offset: 0x000F156C
		// (set) Token: 0x06002D60 RID: 11616 RVA: 0x000F33A0 File Offset: 0x000F15A0
		public unsafe StringBuilder textValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_textValue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_textValue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F56 RID: 3926
		// (get) Token: 0x06002D61 RID: 11617 RVA: 0x000F33C8 File Offset: 0x000F15C8
		// (set) Token: 0x06002D62 RID: 11618 RVA: 0x000F33FC File Offset: 0x000F15FC
		public unsafe ValidationEventHandler eventHandler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_eventHandler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ValidationEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_eventHandler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F57 RID: 3927
		// (get) Token: 0x06002D63 RID: 11619 RVA: 0x000F3424 File Offset: 0x000F1624
		// (set) Token: 0x06002D64 RID: 11620 RVA: 0x000F3458 File Offset: 0x000F1658
		public unsafe Object validationEventSender
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_validationEventSender);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_validationEventSender), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F58 RID: 3928
		// (get) Token: 0x06002D65 RID: 11621 RVA: 0x000F3480 File Offset: 0x000F1680
		// (set) Token: 0x06002D66 RID: 11622 RVA: 0x000F34B4 File Offset: 0x000F16B4
		public unsafe XmlNameTable nameTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_nameTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlNameTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_nameTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F59 RID: 3929
		// (get) Token: 0x06002D67 RID: 11623 RVA: 0x000F34DC File Offset: 0x000F16DC
		// (set) Token: 0x06002D68 RID: 11624 RVA: 0x000F3510 File Offset: 0x000F1710
		public unsafe IXmlLineInfo positionInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_positionInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IXmlLineInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_positionInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F5A RID: 3930
		// (get) Token: 0x06002D69 RID: 11625 RVA: 0x000F3538 File Offset: 0x000F1738
		// (set) Token: 0x06002D6A RID: 11626 RVA: 0x000F356C File Offset: 0x000F176C
		public unsafe IXmlLineInfo dummyPositionInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_dummyPositionInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IXmlLineInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_dummyPositionInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F5B RID: 3931
		// (get) Token: 0x06002D6B RID: 11627 RVA: 0x000F3594 File Offset: 0x000F1794
		// (set) Token: 0x06002D6C RID: 11628 RVA: 0x000F35C8 File Offset: 0x000F17C8
		public unsafe XmlResolver xmlResolver
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_xmlResolver);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlResolver>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_xmlResolver), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F5C RID: 3932
		// (get) Token: 0x06002D6D RID: 11629 RVA: 0x000F35F0 File Offset: 0x000F17F0
		// (set) Token: 0x06002D6E RID: 11630 RVA: 0x000F3624 File Offset: 0x000F1824
		public unsafe Uri sourceUri
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_sourceUri);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_sourceUri), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F5D RID: 3933
		// (get) Token: 0x06002D6F RID: 11631 RVA: 0x000F364C File Offset: 0x000F184C
		// (set) Token: 0x06002D70 RID: 11632 RVA: 0x000F3675 File Offset: 0x000F1875
		public unsafe string sourceUriString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_sourceUriString);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_sourceUriString), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F5E RID: 3934
		// (get) Token: 0x06002D71 RID: 11633 RVA: 0x000F369C File Offset: 0x000F189C
		// (set) Token: 0x06002D72 RID: 11634 RVA: 0x000F36D0 File Offset: 0x000F18D0
		public unsafe IXmlNamespaceResolver nsResolver
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_nsResolver);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IXmlNamespaceResolver>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_nsResolver), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F5F RID: 3935
		// (get) Token: 0x06002D73 RID: 11635 RVA: 0x000F36F8 File Offset: 0x000F18F8
		// (set) Token: 0x06002D74 RID: 11636 RVA: 0x000F3720 File Offset: 0x000F1920
		public unsafe XmlSchemaContentProcessing processContents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_processContents);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_processContents)) = value;
			}
		}

		// Token: 0x17000F60 RID: 3936
		// (get) Token: 0x06002D75 RID: 11637 RVA: 0x000F3744 File Offset: 0x000F1944
		// (set) Token: 0x06002D76 RID: 11638 RVA: 0x000F376D File Offset: 0x000F196D
		public unsafe string xsiTypeString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_xsiTypeString);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_xsiTypeString), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F61 RID: 3937
		// (get) Token: 0x06002D77 RID: 11639 RVA: 0x000F3794 File Offset: 0x000F1994
		// (set) Token: 0x06002D78 RID: 11640 RVA: 0x000F37BD File Offset: 0x000F19BD
		public unsafe string xsiNilString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_xsiNilString);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_xsiNilString), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F62 RID: 3938
		// (get) Token: 0x06002D79 RID: 11641 RVA: 0x000F37E4 File Offset: 0x000F19E4
		// (set) Token: 0x06002D7A RID: 11642 RVA: 0x000F380D File Offset: 0x000F1A0D
		public unsafe string xsiSchemaLocationString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_xsiSchemaLocationString);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_xsiSchemaLocationString), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F63 RID: 3939
		// (get) Token: 0x06002D7B RID: 11643 RVA: 0x000F3834 File Offset: 0x000F1A34
		// (set) Token: 0x06002D7C RID: 11644 RVA: 0x000F385D File Offset: 0x000F1A5D
		public unsafe string xsiNoNamespaceSchemaLocationString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_xsiNoNamespaceSchemaLocationString);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_xsiNoNamespaceSchemaLocationString), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F64 RID: 3940
		// (get) Token: 0x06002D7D RID: 11645 RVA: 0x000F3884 File Offset: 0x000F1A84
		// (set) Token: 0x06002D7E RID: 11646 RVA: 0x000F38AF File Offset: 0x000F1AAF
		public unsafe static XmlSchemaDatatype dtQName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSchemaValidator.NativeFieldInfoPtr_dtQName, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaDatatype>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSchemaValidator.NativeFieldInfoPtr_dtQName, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F65 RID: 3941
		// (get) Token: 0x06002D7F RID: 11647 RVA: 0x000F38C4 File Offset: 0x000F1AC4
		// (set) Token: 0x06002D80 RID: 11648 RVA: 0x000F38EF File Offset: 0x000F1AEF
		public unsafe static XmlSchemaDatatype dtCDATA
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSchemaValidator.NativeFieldInfoPtr_dtCDATA, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaDatatype>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSchemaValidator.NativeFieldInfoPtr_dtCDATA, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F66 RID: 3942
		// (get) Token: 0x06002D81 RID: 11649 RVA: 0x000F3904 File Offset: 0x000F1B04
		// (set) Token: 0x06002D82 RID: 11650 RVA: 0x000F392F File Offset: 0x000F1B2F
		public unsafe static XmlSchemaDatatype dtStringArray
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSchemaValidator.NativeFieldInfoPtr_dtStringArray, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaDatatype>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSchemaValidator.NativeFieldInfoPtr_dtStringArray, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F67 RID: 3943
		// (get) Token: 0x06002D83 RID: 11651 RVA: 0x000F3944 File Offset: 0x000F1B44
		// (set) Token: 0x06002D84 RID: 11652 RVA: 0x000F396F File Offset: 0x000F1B6F
		public unsafe static Il2CppReferenceArray<XmlSchemaParticle> EmptyParticleArray
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSchemaValidator.NativeFieldInfoPtr_EmptyParticleArray, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XmlSchemaParticle>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSchemaValidator.NativeFieldInfoPtr_EmptyParticleArray, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F68 RID: 3944
		// (get) Token: 0x06002D85 RID: 11653 RVA: 0x000F3984 File Offset: 0x000F1B84
		// (set) Token: 0x06002D86 RID: 11654 RVA: 0x000F39AF File Offset: 0x000F1BAF
		public unsafe static Il2CppReferenceArray<XmlSchemaAttribute> EmptyAttributeArray
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSchemaValidator.NativeFieldInfoPtr_EmptyAttributeArray, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XmlSchemaAttribute>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSchemaValidator.NativeFieldInfoPtr_EmptyAttributeArray, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F69 RID: 3945
		// (get) Token: 0x06002D87 RID: 11655 RVA: 0x000F39C4 File Offset: 0x000F1BC4
		// (set) Token: 0x06002D88 RID: 11656 RVA: 0x000F39F6 File Offset: 0x000F1BF6
		public XmlCharType xmlCharType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_xmlCharType);
				return new XmlCharType(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaValidator.NativeFieldInfoPtr_xmlCharType), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000F6A RID: 3946
		// (get) Token: 0x06002D89 RID: 11657 RVA: 0x000F3A2C File Offset: 0x000F1C2C
		// (set) Token: 0x06002D8A RID: 11658 RVA: 0x000F3A57 File Offset: 0x000F1C57
		public unsafe static Il2CppObjectBase ValidStates
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSchemaValidator.NativeFieldInfoPtr_ValidStates, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppObjectBase>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSchemaValidator.NativeFieldInfoPtr_ValidStates, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F6B RID: 3947
		// (get) Token: 0x06002D8B RID: 11659 RVA: 0x000F3A6C File Offset: 0x000F1C6C
		// (set) Token: 0x06002D8C RID: 11660 RVA: 0x000F3A97 File Offset: 0x000F1C97
		public unsafe static Il2CppStringArray MethodNames
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSchemaValidator.NativeFieldInfoPtr_MethodNames, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSchemaValidator.NativeFieldInfoPtr_MethodNames, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040022F6 RID: 8950
		private static readonly IntPtr NativeFieldInfoPtr_schemaSet;

		// Token: 0x040022F7 RID: 8951
		private static readonly IntPtr NativeFieldInfoPtr_validationFlags;

		// Token: 0x040022F8 RID: 8952
		private static readonly IntPtr NativeFieldInfoPtr_startIDConstraint;

		// Token: 0x040022F9 RID: 8953
		private static readonly IntPtr NativeFieldInfoPtr_isRoot;

		// Token: 0x040022FA RID: 8954
		private static readonly IntPtr NativeFieldInfoPtr_rootHasSchema;

		// Token: 0x040022FB RID: 8955
		private static readonly IntPtr NativeFieldInfoPtr_attrValid;

		// Token: 0x040022FC RID: 8956
		private static readonly IntPtr NativeFieldInfoPtr_checkEntity;

		// Token: 0x040022FD RID: 8957
		private static readonly IntPtr NativeFieldInfoPtr_compiledSchemaInfo;

		// Token: 0x040022FE RID: 8958
		private static readonly IntPtr NativeFieldInfoPtr_dtdSchemaInfo;

		// Token: 0x040022FF RID: 8959
		private static readonly IntPtr NativeFieldInfoPtr_validatedNamespaces;

		// Token: 0x04002300 RID: 8960
		private static readonly IntPtr NativeFieldInfoPtr_validationStack;

		// Token: 0x04002301 RID: 8961
		private static readonly IntPtr NativeFieldInfoPtr_context;

		// Token: 0x04002302 RID: 8962
		private static readonly IntPtr NativeFieldInfoPtr_currentState;

		// Token: 0x04002303 RID: 8963
		private static readonly IntPtr NativeFieldInfoPtr_attPresence;

		// Token: 0x04002304 RID: 8964
		private static readonly IntPtr NativeFieldInfoPtr_wildID;

		// Token: 0x04002305 RID: 8965
		private static readonly IntPtr NativeFieldInfoPtr_IDs;

		// Token: 0x04002306 RID: 8966
		private static readonly IntPtr NativeFieldInfoPtr_idRefListHead;

		// Token: 0x04002307 RID: 8967
		private static readonly IntPtr NativeFieldInfoPtr_contextQName;

		// Token: 0x04002308 RID: 8968
		private static readonly IntPtr NativeFieldInfoPtr_NsXs;

		// Token: 0x04002309 RID: 8969
		private static readonly IntPtr NativeFieldInfoPtr_NsXsi;

		// Token: 0x0400230A RID: 8970
		private static readonly IntPtr NativeFieldInfoPtr_NsXmlNs;

		// Token: 0x0400230B RID: 8971
		private static readonly IntPtr NativeFieldInfoPtr_NsXml;

		// Token: 0x0400230C RID: 8972
		private static readonly IntPtr NativeFieldInfoPtr_partialValidationType;

		// Token: 0x0400230D RID: 8973
		private static readonly IntPtr NativeFieldInfoPtr_textValue;

		// Token: 0x0400230E RID: 8974
		private static readonly IntPtr NativeFieldInfoPtr_eventHandler;

		// Token: 0x0400230F RID: 8975
		private static readonly IntPtr NativeFieldInfoPtr_validationEventSender;

		// Token: 0x04002310 RID: 8976
		private static readonly IntPtr NativeFieldInfoPtr_nameTable;

		// Token: 0x04002311 RID: 8977
		private static readonly IntPtr NativeFieldInfoPtr_positionInfo;

		// Token: 0x04002312 RID: 8978
		private static readonly IntPtr NativeFieldInfoPtr_dummyPositionInfo;

		// Token: 0x04002313 RID: 8979
		private static readonly IntPtr NativeFieldInfoPtr_xmlResolver;

		// Token: 0x04002314 RID: 8980
		private static readonly IntPtr NativeFieldInfoPtr_sourceUri;

		// Token: 0x04002315 RID: 8981
		private static readonly IntPtr NativeFieldInfoPtr_sourceUriString;

		// Token: 0x04002316 RID: 8982
		private static readonly IntPtr NativeFieldInfoPtr_nsResolver;

		// Token: 0x04002317 RID: 8983
		private static readonly IntPtr NativeFieldInfoPtr_processContents;

		// Token: 0x04002318 RID: 8984
		private static readonly IntPtr NativeFieldInfoPtr_xsiTypeString;

		// Token: 0x04002319 RID: 8985
		private static readonly IntPtr NativeFieldInfoPtr_xsiNilString;

		// Token: 0x0400231A RID: 8986
		private static readonly IntPtr NativeFieldInfoPtr_xsiSchemaLocationString;

		// Token: 0x0400231B RID: 8987
		private static readonly IntPtr NativeFieldInfoPtr_xsiNoNamespaceSchemaLocationString;

		// Token: 0x0400231C RID: 8988
		private static readonly IntPtr NativeFieldInfoPtr_dtQName;

		// Token: 0x0400231D RID: 8989
		private static readonly IntPtr NativeFieldInfoPtr_dtCDATA;

		// Token: 0x0400231E RID: 8990
		private static readonly IntPtr NativeFieldInfoPtr_dtStringArray;

		// Token: 0x0400231F RID: 8991
		private static readonly IntPtr NativeFieldInfoPtr_EmptyParticleArray;

		// Token: 0x04002320 RID: 8992
		private static readonly IntPtr NativeFieldInfoPtr_EmptyAttributeArray;

		// Token: 0x04002321 RID: 8993
		private static readonly IntPtr NativeFieldInfoPtr_xmlCharType;

		// Token: 0x04002322 RID: 8994
		private static readonly IntPtr NativeFieldInfoPtr_ValidStates;

		// Token: 0x04002323 RID: 8995
		private static readonly IntPtr NativeFieldInfoPtr_MethodNames;

		// Token: 0x04002324 RID: 8996
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XmlNameTable_XmlSchemaSet_IXmlNamespaceResolver_XmlSchemaValidationFlags_0;

		// Token: 0x04002325 RID: 8997
		private static readonly IntPtr NativeMethodInfoPtr_Init_Private_Void_0;

		// Token: 0x04002326 RID: 8998
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Private_Void_0;

		// Token: 0x04002327 RID: 8999
		private static readonly IntPtr NativeMethodInfoPtr_set_XmlResolver_Public_set_Void_XmlResolver_0;

		// Token: 0x04002328 RID: 9000
		private static readonly IntPtr NativeMethodInfoPtr_set_LineInfoProvider_Public_set_Void_IXmlLineInfo_0;

		// Token: 0x04002329 RID: 9001
		private static readonly IntPtr NativeMethodInfoPtr_set_SourceUri_Public_set_Void_Uri_0;

		// Token: 0x0400232A RID: 9002
		private static readonly IntPtr NativeMethodInfoPtr_set_ValidationEventSender_Public_set_Void_Object_0;

		// Token: 0x0400232B RID: 9003
		private static readonly IntPtr NativeMethodInfoPtr_add_ValidationEventHandler_Public_add_Void_ValidationEventHandler_0;

		// Token: 0x0400232C RID: 9004
		private static readonly IntPtr NativeMethodInfoPtr_remove_ValidationEventHandler_Public_rem_Void_ValidationEventHandler_0;

		// Token: 0x0400232D RID: 9005
		private static readonly IntPtr NativeMethodInfoPtr_AddSchema_Public_Void_XmlSchema_0;

		// Token: 0x0400232E RID: 9006
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Void_0;

		// Token: 0x0400232F RID: 9007
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Void_XmlSchemaObject_0;

		// Token: 0x04002330 RID: 9008
		private static readonly IntPtr NativeMethodInfoPtr_ValidateElement_Public_Void_String_String_XmlSchemaInfo_String_String_String_String_0;

		// Token: 0x04002331 RID: 9009
		private static readonly IntPtr NativeMethodInfoPtr_ValidateAttribute_Public_Object_String_String_XmlValueGetter_XmlSchemaInfo_0;

		// Token: 0x04002332 RID: 9010
		private static readonly IntPtr NativeMethodInfoPtr_ValidateAttribute_Private_Object_String_String_XmlValueGetter_String_XmlSchemaInfo_0;

		// Token: 0x04002333 RID: 9011
		private static readonly IntPtr NativeMethodInfoPtr_ValidateEndOfAttributes_Public_Void_XmlSchemaInfo_0;

		// Token: 0x04002334 RID: 9012
		private static readonly IntPtr NativeMethodInfoPtr_ValidateText_Public_Void_XmlValueGetter_0;

		// Token: 0x04002335 RID: 9013
		private static readonly IntPtr NativeMethodInfoPtr_ValidateText_Private_Void_String_XmlValueGetter_0;

		// Token: 0x04002336 RID: 9014
		private static readonly IntPtr NativeMethodInfoPtr_ValidateWhitespace_Public_Void_XmlValueGetter_0;

		// Token: 0x04002337 RID: 9015
		private static readonly IntPtr NativeMethodInfoPtr_ValidateWhitespace_Private_Void_String_XmlValueGetter_0;

		// Token: 0x04002338 RID: 9016
		private static readonly IntPtr NativeMethodInfoPtr_ValidateEndElement_Public_Object_XmlSchemaInfo_0;

		// Token: 0x04002339 RID: 9017
		private static readonly IntPtr NativeMethodInfoPtr_SkipToEndElement_Public_Void_XmlSchemaInfo_0;

		// Token: 0x0400233A RID: 9018
		private static readonly IntPtr NativeMethodInfoPtr_EndValidation_Public_Void_0;

		// Token: 0x0400233B RID: 9019
		private static readonly IntPtr NativeMethodInfoPtr_GetUnspecifiedDefaultAttributes_Internal_Void_ArrayList_Boolean_0;

		// Token: 0x0400233C RID: 9020
		private static readonly IntPtr NativeMethodInfoPtr_get_SchemaSet_Internal_get_XmlSchemaSet_0;

		// Token: 0x0400233D RID: 9021
		private static readonly IntPtr NativeMethodInfoPtr_get_ValidationFlags_Internal_get_XmlSchemaValidationFlags_0;

		// Token: 0x0400233E RID: 9022
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentContentType_Internal_get_XmlSchemaContentType_0;

		// Token: 0x0400233F RID: 9023
		private static readonly IntPtr NativeMethodInfoPtr_SetDtdSchemaInfo_Internal_Void_IDtdInfo_0;

		// Token: 0x04002340 RID: 9024
		private static readonly IntPtr NativeMethodInfoPtr_get_StrictlyAssessed_Private_get_Boolean_0;

		// Token: 0x04002341 RID: 9025
		private static readonly IntPtr NativeMethodInfoPtr_get_HasSchema_Private_get_Boolean_0;

		// Token: 0x04002342 RID: 9026
		private static readonly IntPtr NativeMethodInfoPtr_GetConcatenatedValue_Internal_String_0;

		// Token: 0x04002343 RID: 9027
		private static readonly IntPtr NativeMethodInfoPtr_InternalValidateEndElement_Private_Object_XmlSchemaInfo_Object_0;

		// Token: 0x04002344 RID: 9028
		private static readonly IntPtr NativeMethodInfoPtr_ProcessSchemaLocations_Private_Void_String_String_0;

		// Token: 0x04002345 RID: 9029
		private static readonly IntPtr NativeMethodInfoPtr_ValidateElementContext_Private_Object_XmlQualifiedName_byref_Boolean_0;

		// Token: 0x04002346 RID: 9030
		private static readonly IntPtr NativeMethodInfoPtr_GetSubstitutionGroupHead_Private_XmlSchemaElement_XmlQualifiedName_0;

		// Token: 0x04002347 RID: 9031
		private static readonly IntPtr NativeMethodInfoPtr_ValidateAtomicValue_Private_Object_String_byref_XmlSchemaSimpleType_0;

		// Token: 0x04002348 RID: 9032
		private static readonly IntPtr NativeMethodInfoPtr_ValidateAtomicValue_Private_Object_Object_byref_XmlSchemaSimpleType_0;

		// Token: 0x04002349 RID: 9033
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeName_Private_String_SchemaDeclBase_0;

		// Token: 0x0400234A RID: 9034
		private static readonly IntPtr NativeMethodInfoPtr_SaveTextValue_Private_Void_Object_0;

		// Token: 0x0400234B RID: 9035
		private static readonly IntPtr NativeMethodInfoPtr_Push_Private_Void_XmlQualifiedName_0;

		// Token: 0x0400234C RID: 9036
		private static readonly IntPtr NativeMethodInfoPtr_Pop_Private_Void_0;

		// Token: 0x0400234D RID: 9037
		private static readonly IntPtr NativeMethodInfoPtr_FastGetElementDecl_Private_SchemaElementDecl_XmlQualifiedName_Object_0;

		// Token: 0x0400234E RID: 9038
		private static readonly IntPtr NativeMethodInfoPtr_CheckXsiTypeAndNil_Private_SchemaElementDecl_SchemaElementDecl_String_String_byref_Boolean_0;

		// Token: 0x0400234F RID: 9039
		private static readonly IntPtr NativeMethodInfoPtr_ThrowDeclNotFoundWarningOrError_Private_Void_Boolean_0;

		// Token: 0x04002350 RID: 9040
		private static readonly IntPtr NativeMethodInfoPtr_CheckElementProperties_Private_Void_0;

		// Token: 0x04002351 RID: 9041
		private static readonly IntPtr NativeMethodInfoPtr_ValidateStartElementIdentityConstraints_Private_Void_0;

		// Token: 0x04002352 RID: 9042
		private static readonly IntPtr NativeMethodInfoPtr_CheckIsXmlAttribute_Private_SchemaAttDef_XmlQualifiedName_0;

		// Token: 0x04002353 RID: 9043
		private static readonly IntPtr NativeMethodInfoPtr_AddXmlNamespaceSchema_Private_Void_0;

		// Token: 0x04002354 RID: 9044
		private static readonly IntPtr NativeMethodInfoPtr_CheckMixedValueConstraint_Internal_Object_String_0;

		// Token: 0x04002355 RID: 9045
		private static readonly IntPtr NativeMethodInfoPtr_LoadSchema_Private_Void_String_String_0;

		// Token: 0x04002356 RID: 9046
		private static readonly IntPtr NativeMethodInfoPtr_RecompileSchemaSet_Internal_Void_0;

		// Token: 0x04002357 RID: 9047
		private static readonly IntPtr NativeMethodInfoPtr_ProcessTokenizedType_Private_Void_XmlTokenizedType_String_Boolean_0;

		// Token: 0x04002358 RID: 9048
		private static readonly IntPtr NativeMethodInfoPtr_CheckAttributeValue_Private_Object_Object_SchemaAttDef_0;

		// Token: 0x04002359 RID: 9049
		private static readonly IntPtr NativeMethodInfoPtr_CheckElementValue_Private_Object_String_0;

		// Token: 0x0400235A RID: 9050
		private static readonly IntPtr NativeMethodInfoPtr_CheckTokenizedTypes_Private_Void_XmlSchemaDatatype_Object_Boolean_0;

		// Token: 0x0400235B RID: 9051
		private static readonly IntPtr NativeMethodInfoPtr_FindId_Private_Object_String_0;

		// Token: 0x0400235C RID: 9052
		private static readonly IntPtr NativeMethodInfoPtr_CheckForwardRefs_Private_Void_0;

		// Token: 0x0400235D RID: 9053
		private static readonly IntPtr NativeMethodInfoPtr_get_HasIdentityConstraints_Private_get_Boolean_0;

		// Token: 0x0400235E RID: 9054
		private static readonly IntPtr NativeMethodInfoPtr_get_ProcessIdentityConstraints_Internal_get_Boolean_0;

		// Token: 0x0400235F RID: 9055
		private static readonly IntPtr NativeMethodInfoPtr_get_ReportValidationWarnings_Internal_get_Boolean_0;

		// Token: 0x04002360 RID: 9056
		private static readonly IntPtr NativeMethodInfoPtr_get_ProcessSchemaHints_Internal_get_Boolean_0;

		// Token: 0x04002361 RID: 9057
		private static readonly IntPtr NativeMethodInfoPtr_CheckStateTransition_Private_Void_ValidatorState_String_0;

		// Token: 0x04002362 RID: 9058
		private static readonly IntPtr NativeMethodInfoPtr_ClearPSVI_Private_Void_0;

		// Token: 0x04002363 RID: 9059
		private static readonly IntPtr NativeMethodInfoPtr_CheckRequiredAttributes_Private_Void_SchemaElementDecl_0;

		// Token: 0x04002364 RID: 9060
		private static readonly IntPtr NativeMethodInfoPtr_GetSchemaElement_Private_XmlSchemaElement_0;

		// Token: 0x04002365 RID: 9061
		private static readonly IntPtr NativeMethodInfoPtr_GetDefaultAttributePrefix_Internal_String_String_0;

		// Token: 0x04002366 RID: 9062
		private static readonly IntPtr NativeMethodInfoPtr_AddIdentityConstraints_Private_Void_0;

		// Token: 0x04002367 RID: 9063
		private static readonly IntPtr NativeMethodInfoPtr_ElementIdentityConstraints_Private_Void_0;

		// Token: 0x04002368 RID: 9064
		private static readonly IntPtr NativeMethodInfoPtr_AttributeIdentityConstraints_Private_Void_String_String_Object_String_XmlSchemaDatatype_0;

		// Token: 0x04002369 RID: 9065
		private static readonly IntPtr NativeMethodInfoPtr_EndElementIdentityConstraints_Private_Void_Object_String_XmlSchemaDatatype_0;

		// Token: 0x0400236A RID: 9066
		private static readonly IntPtr NativeMethodInfoPtr_ElementValidationError_Internal_Static_Void_XmlQualifiedName_ValidationState_ValidationEventHandler_Object_String_Int32_Int32_XmlSchemaSet_0;

		// Token: 0x0400236B RID: 9067
		private static readonly IntPtr NativeMethodInfoPtr_CompleteValidationError_Internal_Static_Void_ValidationState_ValidationEventHandler_Object_String_Int32_Int32_XmlSchemaSet_0;

		// Token: 0x0400236C RID: 9068
		private static readonly IntPtr NativeMethodInfoPtr_PrintExpectedElements_Internal_Static_String_ArrayList_Boolean_0;

		// Token: 0x0400236D RID: 9069
		private static readonly IntPtr NativeMethodInfoPtr_PrintNames_Private_Static_String_ArrayList_0;

		// Token: 0x0400236E RID: 9070
		private static readonly IntPtr NativeMethodInfoPtr_PrintNamesWithNS_Private_Static_Void_ArrayList_StringBuilder_0;

		// Token: 0x0400236F RID: 9071
		private static readonly IntPtr NativeMethodInfoPtr_EnumerateAny_Private_Static_Void_StringBuilder_String_0;

		// Token: 0x04002370 RID: 9072
		private static readonly IntPtr NativeMethodInfoPtr_QNameString_Internal_Static_String_String_String_0;

		// Token: 0x04002371 RID: 9073
		private static readonly IntPtr NativeMethodInfoPtr_BuildElementName_Internal_Static_String_XmlQualifiedName_0;

		// Token: 0x04002372 RID: 9074
		private static readonly IntPtr NativeMethodInfoPtr_BuildElementName_Internal_Static_String_String_String_0;

		// Token: 0x04002373 RID: 9075
		private static readonly IntPtr NativeMethodInfoPtr_ProcessEntity_Private_Void_String_0;

		// Token: 0x04002374 RID: 9076
		private static readonly IntPtr NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_0;

		// Token: 0x04002375 RID: 9077
		private static readonly IntPtr NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_Il2CppStringArray_0;

		// Token: 0x04002376 RID: 9078
		private static readonly IntPtr NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_String_0;

		// Token: 0x04002377 RID: 9079
		private static readonly IntPtr NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_String_String_0;

		// Token: 0x04002378 RID: 9080
		private static readonly IntPtr NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_Il2CppStringArray_Exception_XmlSeverityType_0;

		// Token: 0x04002379 RID: 9081
		private static readonly IntPtr NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_Il2CppStringArray_Exception_0;

		// Token: 0x0400237A RID: 9082
		private static readonly IntPtr NativeMethodInfoPtr_SendValidationEvent_Private_Void_XmlSchemaValidationException_0;

		// Token: 0x0400237B RID: 9083
		private static readonly IntPtr NativeMethodInfoPtr_SendValidationEvent_Private_Void_XmlSchemaException_0;

		// Token: 0x0400237C RID: 9084
		private static readonly IntPtr NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_String_XmlSeverityType_0;

		// Token: 0x0400237D RID: 9085
		private static readonly IntPtr NativeMethodInfoPtr_SendValidationEvent_Private_Void_XmlSchemaValidationException_XmlSeverityType_0;

		// Token: 0x0400237E RID: 9086
		private static readonly IntPtr NativeMethodInfoPtr_SendValidationEvent_Internal_Static_Void_ValidationEventHandler_Object_XmlSchemaValidationException_XmlSeverityType_0;
	}
}
