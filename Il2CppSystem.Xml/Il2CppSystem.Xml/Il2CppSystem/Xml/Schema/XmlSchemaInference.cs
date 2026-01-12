using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x020001CB RID: 459
	public sealed class XmlSchemaInference : Object
	{
		// Token: 0x17000B08 RID: 2824
		// (get) Token: 0x0600211E RID: 8478 RVA: 0x000B5364 File Offset: 0x000B3564
		// (set) Token: 0x0600211D RID: 8477 RVA: 0x000B5310 File Offset: 0x000B3510
		public unsafe XmlSchemaInference.InferenceOption Occurrence
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 75131, RefRangeEnd = 75134, XrefRangeStart = 75131, XrefRangeEnd = 75134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInference.NativeMethodInfoPtr_get_Occurrence_Public_get_InferenceOption_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInference.NativeMethodInfoPtr_set_Occurrence_Public_set_Void_InferenceOption_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B09 RID: 2825
		// (set) Token: 0x0600211F RID: 8479 RVA: 0x000B53B4 File Offset: 0x000B35B4
		public unsafe XmlSchemaInference.InferenceOption TypeInference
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInference.NativeMethodInfoPtr_set_TypeInference_Public_set_Void_InferenceOption_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002120 RID: 8480 RVA: 0x000B5408 File Offset: 0x000B3608
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 528079, RefRangeEnd = 528080, XrefRangeStart = 528048, XrefRangeEnd = 528079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaInference()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInference.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002121 RID: 8481 RVA: 0x000B5454 File Offset: 0x000B3654
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 528086, RefRangeEnd = 528087, XrefRangeStart = 528080, XrefRangeEnd = 528086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaSet InferSchema(XmlReader instanceDocument)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instanceDocument);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInference.NativeMethodInfoPtr_InferSchema_Public_XmlSchemaSet_XmlReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaSet>(intPtr3) : null;
			}
		}

		// Token: 0x06002122 RID: 8482 RVA: 0x000B54C4 File Offset: 0x000B36C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 528160, RefRangeEnd = 528161, XrefRangeStart = 528087, XrefRangeEnd = 528160, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaSet InferSchema1(XmlReader instanceDocument, XmlSchemaSet schemas)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instanceDocument);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schemas);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInference.NativeMethodInfoPtr_InferSchema1_Internal_XmlSchemaSet_XmlReader_XmlSchemaSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaSet>(intPtr3) : null;
		}

		// Token: 0x06002123 RID: 8483 RVA: 0x000B554C File Offset: 0x000B374C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 528257, RefRangeEnd = 528258, XrefRangeStart = 528161, XrefRangeEnd = 528257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaAttribute AddAttribute(string localName, string prefix, string childURI, string attrValue, bool bCreatingNewType, XmlSchema parentSchema, XmlSchemaObjectCollection addLocation, XmlSchemaObjectTable compiledAttributes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(localName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(childURI);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(attrValue);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bCreatingNewType;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parentSchema);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(addLocation);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(compiledAttributes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInference.NativeMethodInfoPtr_AddAttribute_Private_XmlSchemaAttribute_String_String_String_String_Boolean_XmlSchema_XmlSchemaObjectCollection_XmlSchemaObjectTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaAttribute>(intPtr3) : null;
		}

		// Token: 0x06002124 RID: 8484 RVA: 0x000B565C File Offset: 0x000B385C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 528258, XrefRangeEnd = 528264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchema CreateXmlSchema(string targetNS)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(targetNS);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInference.NativeMethodInfoPtr_CreateXmlSchema_Private_XmlSchema_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchema>(intPtr3) : null;
			}
		}

		// Token: 0x06002125 RID: 8485 RVA: 0x000B56CC File Offset: 0x000B38CC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 528339, RefRangeEnd = 528343, XrefRangeStart = 528264, XrefRangeEnd = 528339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaElement AddElement(string localName, string prefix, string childURI, XmlSchema parentSchema, XmlSchemaObjectCollection addLocation, int positionWithinCollection)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(localName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(childURI);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parentSchema);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(addLocation);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref positionWithinCollection;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInference.NativeMethodInfoPtr_AddElement_Private_XmlSchemaElement_String_String_String_XmlSchema_XmlSchemaObjectCollection_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaElement>(intPtr3) : null;
		}

		// Token: 0x06002126 RID: 8486 RVA: 0x000B57AC File Offset: 0x000B39AC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 528531, RefRangeEnd = 528536, XrefRangeStart = 528343, XrefRangeEnd = 528531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InferElement(XmlSchemaElement xse, bool bCreatingNewType, XmlSchema parentSchema)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xse);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bCreatingNewType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parentSchema);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInference.NativeMethodInfoPtr_InferElement_Internal_Void_XmlSchemaElement_Boolean_XmlSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002127 RID: 8487 RVA: 0x000B5830 File Offset: 0x000B3A30
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 528540, RefRangeEnd = 528545, XrefRangeStart = 528536, XrefRangeEnd = 528540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaSimpleContentExtension CheckSimpleContentExtension(XmlSchemaComplexType ct)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ct);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInference.NativeMethodInfoPtr_CheckSimpleContentExtension_Private_XmlSchemaSimpleContentExtension_XmlSchemaComplexType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaSimpleContentExtension>(intPtr3) : null;
			}
		}

		// Token: 0x06002128 RID: 8488 RVA: 0x000B58A0 File Offset: 0x000B3AA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 528545, XrefRangeEnd = 528556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaType GetEffectiveSchemaType(XmlSchemaElement elem, bool bCreatingNewType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elem);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bCreatingNewType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInference.NativeMethodInfoPtr_GetEffectiveSchemaType_Private_XmlSchemaType_XmlSchemaElement_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaType>(intPtr3) : null;
		}

		// Token: 0x06002129 RID: 8489 RVA: 0x000B5920 File Offset: 0x000B3B20
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 528639, RefRangeEnd = 528640, XrefRangeStart = 528556, XrefRangeEnd = 528639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaElement FindMatchingElement(bool bCreatingNewType, XmlReader xtr, XmlSchemaComplexType ct, ref int lastUsedSeqItem, ref bool bParticleChanged, XmlSchema parentSchema, bool setMaxoccurs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bCreatingNewType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(xtr);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ct);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lastUsedSeqItem;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &bParticleChanged;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parentSchema);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref setMaxoccurs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInference.NativeMethodInfoPtr_FindMatchingElement_Internal_XmlSchemaElement_Boolean_XmlReader_XmlSchemaComplexType_byref_Int32_byref_Boolean_XmlSchema_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaElement>(intPtr3) : null;
		}

		// Token: 0x0600212A RID: 8490 RVA: 0x000B5A0C File Offset: 0x000B3C0C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 528710, RefRangeEnd = 528711, XrefRangeStart = 528640, XrefRangeEnd = 528710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessAttributes(ref XmlSchemaElement xse, XmlSchemaType effectiveSchemaType, bool bCreatingNewType, XmlSchema parentSchema)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(xse);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(effectiveSchemaType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bCreatingNewType;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parentSchema);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInference.NativeMethodInfoPtr_ProcessAttributes_Internal_Void_byref_XmlSchemaElement_XmlSchemaType_Boolean_XmlSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			xse = ((intPtr4 == 0) ? null : new XmlSchemaElement(intPtr4));
		}

		// Token: 0x0600212B RID: 8491 RVA: 0x000B5AC8 File Offset: 0x000B3CC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 528711, XrefRangeEnd = 528715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveAttributes(XmlSchemaSimpleContentExtension scExtension, XmlSchemaComplexType ct)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(scExtension);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ct);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInference.NativeMethodInfoPtr_MoveAttributes_Private_Void_XmlSchemaSimpleContentExtension_XmlSchemaComplexType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600212C RID: 8492 RVA: 0x000B5B3C File Offset: 0x000B3D3C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 528747, RefRangeEnd = 528749, XrefRangeStart = 528715, XrefRangeEnd = 528747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveAttributes(XmlSchemaComplexType ct, XmlSchemaSimpleContentExtension simpleContentExtension, bool bCreatingNewType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ct);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(simpleContentExtension);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bCreatingNewType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInference.NativeMethodInfoPtr_MoveAttributes_Private_Void_XmlSchemaComplexType_XmlSchemaSimpleContentExtension_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600212D RID: 8493 RVA: 0x000B5BC0 File Offset: 0x000B3DC0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 528767, RefRangeEnd = 528771, XrefRangeStart = 528749, XrefRangeEnd = 528767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaAttribute FindAttribute(ICollection attributes, string attrName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributes);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(attrName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInference.NativeMethodInfoPtr_FindAttribute_Internal_XmlSchemaAttribute_ICollection_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaAttribute>(intPtr3) : null;
		}

		// Token: 0x0600212E RID: 8494 RVA: 0x000B5C48 File Offset: 0x000B3E48
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 528790, RefRangeEnd = 528793, XrefRangeStart = 528771, XrefRangeEnd = 528790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaElement FindGlobalElement(string namespaceURI, string localName, out XmlSchema parentSchema)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(namespaceURI);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(localName);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInference.NativeMethodInfoPtr_FindGlobalElement_Internal_XmlSchemaElement_String_String_byref_XmlSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			parentSchema = ((intPtr4 == 0) ? null : new XmlSchema(intPtr4));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<XmlSchemaElement>(intPtr5) : null;
		}

		// Token: 0x0600212F RID: 8495 RVA: 0x000B5CFC File Offset: 0x000B3EFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 528802, RefRangeEnd = 528803, XrefRangeStart = 528793, XrefRangeEnd = 528802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaElement FindElement(XmlSchemaObjectCollection elements, string elementName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elements);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(elementName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInference.NativeMethodInfoPtr_FindElement_Internal_XmlSchemaElement_XmlSchemaObjectCollection_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaElement>(intPtr3) : null;
		}

		// Token: 0x06002130 RID: 8496 RVA: 0x000B5D84 File Offset: 0x000B3F84
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 528822, RefRangeEnd = 528827, XrefRangeStart = 528803, XrefRangeEnd = 528822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaAttribute FindAttributeRef(ICollection attributes, string attributeName, string nsURI)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributes);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(attributeName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(nsURI);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInference.NativeMethodInfoPtr_FindAttributeRef_Internal_XmlSchemaAttribute_ICollection_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaAttribute>(intPtr3) : null;
		}

		// Token: 0x06002131 RID: 8497 RVA: 0x000B5E24 File Offset: 0x000B4024
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 528827, XrefRangeEnd = 528837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaElement FindElementRef(XmlSchemaObjectCollection elements, string elementName, string nsURI)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elements);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(elementName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(nsURI);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInference.NativeMethodInfoPtr_FindElementRef_Internal_XmlSchemaElement_XmlSchemaObjectCollection_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaElement>(intPtr3) : null;
		}

		// Token: 0x06002132 RID: 8498 RVA: 0x000B5EC4 File Offset: 0x000B40C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 528849, RefRangeEnd = 528850, XrefRangeStart = 528837, XrefRangeEnd = 528849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MakeExistingAttributesOptional(XmlSchemaComplexType ct, XmlSchemaObjectCollection attributesInInstance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ct);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributesInInstance);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInference.NativeMethodInfoPtr_MakeExistingAttributesOptional_Internal_Void_XmlSchemaComplexType_XmlSchemaObjectCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002133 RID: 8499 RVA: 0x000B5F38 File Offset: 0x000B4138
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 528858, RefRangeEnd = 528860, XrefRangeStart = 528850, XrefRangeEnd = 528858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SwitchUseToOptional(XmlSchemaObjectCollection attributes, XmlSchemaObjectCollection attributesInInstance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributes);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributesInInstance);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInference.NativeMethodInfoPtr_SwitchUseToOptional_Private_Void_XmlSchemaObjectCollection_XmlSchemaObjectCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002134 RID: 8500 RVA: 0x000B5FAC File Offset: 0x000B41AC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 528988, RefRangeEnd = 528996, XrefRangeStart = 528860, XrefRangeEnd = 528988, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlQualifiedName RefineSimpleType(string s, ref int iTypeFlags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &iTypeFlags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInference.NativeMethodInfoPtr_RefineSimpleType_Internal_XmlQualifiedName_String_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr3) : null;
		}

		// Token: 0x06002135 RID: 8501 RVA: 0x000B6030 File Offset: 0x000B4230
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 529111, RefRangeEnd = 529112, XrefRangeStart = 528996, XrefRangeEnd = 529111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int InferSimpleType(string s, ref bool bNeedsRangeCheck)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &bNeedsRangeCheck;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInference.NativeMethodInfoPtr_InferSimpleType_Internal_Static_Int32_String_byref_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002136 RID: 8502 RVA: 0x000B609C File Offset: 0x000B429C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 529116, RefRangeEnd = 529117, XrefRangeStart = 529112, XrefRangeEnd = 529116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int DateTime(string s, bool bDate, bool bTime)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bDate;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInference.NativeMethodInfoPtr_DateTime_Internal_Static_Int32_String_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002137 RID: 8503 RVA: 0x000B611C File Offset: 0x000B431C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 529117, XrefRangeEnd = 529146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaElement CreateNewElementforChoice(XmlSchemaElement copyElement)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(copyElement);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInference.NativeMethodInfoPtr_CreateNewElementforChoice_Private_XmlSchemaElement_XmlSchemaElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaElement>(intPtr3) : null;
			}
		}

		// Token: 0x06002138 RID: 8504 RVA: 0x000B618C File Offset: 0x000B438C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 529266, RefRangeEnd = 529270, XrefRangeStart = 529146, XrefRangeEnd = 529266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetSchemaType(XmlQualifiedName qname)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qname);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInference.NativeMethodInfoPtr_GetSchemaType_Private_Static_Int32_XmlQualifiedName_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002139 RID: 8505 RVA: 0x000B61E4 File Offset: 0x000B43E4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 529279, RefRangeEnd = 529282, XrefRangeStart = 529270, XrefRangeEnd = 529279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetMinMaxOccurs(XmlSchemaElement el, bool setMaxOccurs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(el);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref setMaxOccurs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInference.NativeMethodInfoPtr_SetMinMaxOccurs_Internal_Void_XmlSchemaElement_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600213A RID: 8506 RVA: 0x000B6250 File Offset: 0x000B4450
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSchemaInference()
		{
			Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlSchemaInference");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr);
			XmlSchemaInference.NativeFieldInfoPtr_ST_boolean = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, "ST_boolean");
			XmlSchemaInference.NativeFieldInfoPtr_ST_byte = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, "ST_byte");
			XmlSchemaInference.NativeFieldInfoPtr_ST_unsignedByte = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, "ST_unsignedByte");
			XmlSchemaInference.NativeFieldInfoPtr_ST_short = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, "ST_short");
			XmlSchemaInference.NativeFieldInfoPtr_ST_unsignedShort = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, "ST_unsignedShort");
			XmlSchemaInference.NativeFieldInfoPtr_ST_int = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, "ST_int");
			XmlSchemaInference.NativeFieldInfoPtr_ST_unsignedInt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, "ST_unsignedInt");
			XmlSchemaInference.NativeFieldInfoPtr_ST_long = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, "ST_long");
			XmlSchemaInference.NativeFieldInfoPtr_ST_unsignedLong = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, "ST_unsignedLong");
			XmlSchemaInference.NativeFieldInfoPtr_ST_integer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, "ST_integer");
			XmlSchemaInference.NativeFieldInfoPtr_ST_decimal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, "ST_decimal");
			XmlSchemaInference.NativeFieldInfoPtr_ST_float = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, "ST_float");
			XmlSchemaInference.NativeFieldInfoPtr_ST_double = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, "ST_double");
			XmlSchemaInference.NativeFieldInfoPtr_ST_duration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, "ST_duration");
			XmlSchemaInference.NativeFieldInfoPtr_ST_dateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, "ST_dateTime");
			XmlSchemaInference.NativeFieldInfoPtr_ST_time = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, "ST_time");
			XmlSchemaInference.NativeFieldInfoPtr_ST_date = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, "ST_date");
			XmlSchemaInference.NativeFieldInfoPtr_ST_gYearMonth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, "ST_gYearMonth");
			XmlSchemaInference.NativeFieldInfoPtr_ST_string = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, "ST_string");
			XmlSchemaInference.NativeFieldInfoPtr_ST_anySimpleType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, "ST_anySimpleType");
			XmlSchemaInference.NativeFieldInfoPtr_SimpleTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, "SimpleTypes");
			XmlSchemaInference.NativeFieldInfoPtr_rootSchema = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, "rootSchema");
			XmlSchemaInference.NativeFieldInfoPtr_schemaSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, "schemaSet");
			XmlSchemaInference.NativeFieldInfoPtr_xtr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, "xtr");
			XmlSchemaInference.NativeFieldInfoPtr_nametable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, "nametable");
			XmlSchemaInference.NativeFieldInfoPtr_TargetNamespace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, "TargetNamespace");
			XmlSchemaInference.NativeFieldInfoPtr_NamespaceManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, "NamespaceManager");
			XmlSchemaInference.NativeFieldInfoPtr_schemaList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, "schemaList");
			XmlSchemaInference.NativeFieldInfoPtr_occurrence = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, "occurrence");
			XmlSchemaInference.NativeFieldInfoPtr_typeInference = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, "typeInference");
			XmlSchemaInference.NativeMethodInfoPtr_set_Occurrence_Public_set_Void_InferenceOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, 100667829);
			XmlSchemaInference.NativeMethodInfoPtr_get_Occurrence_Public_get_InferenceOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, 100667830);
			XmlSchemaInference.NativeMethodInfoPtr_set_TypeInference_Public_set_Void_InferenceOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, 100667831);
			XmlSchemaInference.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, 100667832);
			XmlSchemaInference.NativeMethodInfoPtr_InferSchema_Public_XmlSchemaSet_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, 100667833);
			XmlSchemaInference.NativeMethodInfoPtr_InferSchema1_Internal_XmlSchemaSet_XmlReader_XmlSchemaSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, 100667834);
			XmlSchemaInference.NativeMethodInfoPtr_AddAttribute_Private_XmlSchemaAttribute_String_String_String_String_Boolean_XmlSchema_XmlSchemaObjectCollection_XmlSchemaObjectTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, 100667835);
			XmlSchemaInference.NativeMethodInfoPtr_CreateXmlSchema_Private_XmlSchema_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, 100667836);
			XmlSchemaInference.NativeMethodInfoPtr_AddElement_Private_XmlSchemaElement_String_String_String_XmlSchema_XmlSchemaObjectCollection_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, 100667837);
			XmlSchemaInference.NativeMethodInfoPtr_InferElement_Internal_Void_XmlSchemaElement_Boolean_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, 100667838);
			XmlSchemaInference.NativeMethodInfoPtr_CheckSimpleContentExtension_Private_XmlSchemaSimpleContentExtension_XmlSchemaComplexType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, 100667839);
			XmlSchemaInference.NativeMethodInfoPtr_GetEffectiveSchemaType_Private_XmlSchemaType_XmlSchemaElement_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, 100667840);
			XmlSchemaInference.NativeMethodInfoPtr_FindMatchingElement_Internal_XmlSchemaElement_Boolean_XmlReader_XmlSchemaComplexType_byref_Int32_byref_Boolean_XmlSchema_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, 100667841);
			XmlSchemaInference.NativeMethodInfoPtr_ProcessAttributes_Internal_Void_byref_XmlSchemaElement_XmlSchemaType_Boolean_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, 100667842);
			XmlSchemaInference.NativeMethodInfoPtr_MoveAttributes_Private_Void_XmlSchemaSimpleContentExtension_XmlSchemaComplexType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, 100667843);
			XmlSchemaInference.NativeMethodInfoPtr_MoveAttributes_Private_Void_XmlSchemaComplexType_XmlSchemaSimpleContentExtension_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, 100667844);
			XmlSchemaInference.NativeMethodInfoPtr_FindAttribute_Internal_XmlSchemaAttribute_ICollection_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, 100667845);
			XmlSchemaInference.NativeMethodInfoPtr_FindGlobalElement_Internal_XmlSchemaElement_String_String_byref_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, 100667846);
			XmlSchemaInference.NativeMethodInfoPtr_FindElement_Internal_XmlSchemaElement_XmlSchemaObjectCollection_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, 100667847);
			XmlSchemaInference.NativeMethodInfoPtr_FindAttributeRef_Internal_XmlSchemaAttribute_ICollection_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, 100667848);
			XmlSchemaInference.NativeMethodInfoPtr_FindElementRef_Internal_XmlSchemaElement_XmlSchemaObjectCollection_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, 100667849);
			XmlSchemaInference.NativeMethodInfoPtr_MakeExistingAttributesOptional_Internal_Void_XmlSchemaComplexType_XmlSchemaObjectCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, 100667850);
			XmlSchemaInference.NativeMethodInfoPtr_SwitchUseToOptional_Private_Void_XmlSchemaObjectCollection_XmlSchemaObjectCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, 100667851);
			XmlSchemaInference.NativeMethodInfoPtr_RefineSimpleType_Internal_XmlQualifiedName_String_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, 100667852);
			XmlSchemaInference.NativeMethodInfoPtr_InferSimpleType_Internal_Static_Int32_String_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, 100667853);
			XmlSchemaInference.NativeMethodInfoPtr_DateTime_Internal_Static_Int32_String_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, 100667854);
			XmlSchemaInference.NativeMethodInfoPtr_CreateNewElementforChoice_Private_XmlSchemaElement_XmlSchemaElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, 100667855);
			XmlSchemaInference.NativeMethodInfoPtr_GetSchemaType_Private_Static_Int32_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, 100667856);
			XmlSchemaInference.NativeMethodInfoPtr_SetMinMaxOccurs_Internal_Void_XmlSchemaElement_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInference>.NativeClassPtr, 100667857);
		}

		// Token: 0x0600213B RID: 8507 RVA: 0x000021EC File Offset: 0x000003EC
		public XmlSchemaInference(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000AEA RID: 2794
		// (get) Token: 0x0600213C RID: 8508 RVA: 0x000B671C File Offset: 0x000B491C
		// (set) Token: 0x0600213D RID: 8509 RVA: 0x000B6747 File Offset: 0x000B4947
		public unsafe static XmlQualifiedName ST_boolean
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSchemaInference.NativeFieldInfoPtr_ST_boolean, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSchemaInference.NativeFieldInfoPtr_ST_boolean, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AEB RID: 2795
		// (get) Token: 0x0600213E RID: 8510 RVA: 0x000B675C File Offset: 0x000B495C
		// (set) Token: 0x0600213F RID: 8511 RVA: 0x000B6787 File Offset: 0x000B4987
		public unsafe static XmlQualifiedName ST_byte
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSchemaInference.NativeFieldInfoPtr_ST_byte, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSchemaInference.NativeFieldInfoPtr_ST_byte, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AEC RID: 2796
		// (get) Token: 0x06002140 RID: 8512 RVA: 0x000B679C File Offset: 0x000B499C
		// (set) Token: 0x06002141 RID: 8513 RVA: 0x000B67C7 File Offset: 0x000B49C7
		public unsafe static XmlQualifiedName ST_unsignedByte
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSchemaInference.NativeFieldInfoPtr_ST_unsignedByte, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSchemaInference.NativeFieldInfoPtr_ST_unsignedByte, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AED RID: 2797
		// (get) Token: 0x06002142 RID: 8514 RVA: 0x000B67DC File Offset: 0x000B49DC
		// (set) Token: 0x06002143 RID: 8515 RVA: 0x000B6807 File Offset: 0x000B4A07
		public unsafe static XmlQualifiedName ST_short
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSchemaInference.NativeFieldInfoPtr_ST_short, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSchemaInference.NativeFieldInfoPtr_ST_short, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AEE RID: 2798
		// (get) Token: 0x06002144 RID: 8516 RVA: 0x000B681C File Offset: 0x000B4A1C
		// (set) Token: 0x06002145 RID: 8517 RVA: 0x000B6847 File Offset: 0x000B4A47
		public unsafe static XmlQualifiedName ST_unsignedShort
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSchemaInference.NativeFieldInfoPtr_ST_unsignedShort, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSchemaInference.NativeFieldInfoPtr_ST_unsignedShort, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AEF RID: 2799
		// (get) Token: 0x06002146 RID: 8518 RVA: 0x000B685C File Offset: 0x000B4A5C
		// (set) Token: 0x06002147 RID: 8519 RVA: 0x000B6887 File Offset: 0x000B4A87
		public unsafe static XmlQualifiedName ST_int
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSchemaInference.NativeFieldInfoPtr_ST_int, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSchemaInference.NativeFieldInfoPtr_ST_int, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AF0 RID: 2800
		// (get) Token: 0x06002148 RID: 8520 RVA: 0x000B689C File Offset: 0x000B4A9C
		// (set) Token: 0x06002149 RID: 8521 RVA: 0x000B68C7 File Offset: 0x000B4AC7
		public unsafe static XmlQualifiedName ST_unsignedInt
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSchemaInference.NativeFieldInfoPtr_ST_unsignedInt, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSchemaInference.NativeFieldInfoPtr_ST_unsignedInt, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AF1 RID: 2801
		// (get) Token: 0x0600214A RID: 8522 RVA: 0x000B68DC File Offset: 0x000B4ADC
		// (set) Token: 0x0600214B RID: 8523 RVA: 0x000B6907 File Offset: 0x000B4B07
		public unsafe static XmlQualifiedName ST_long
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSchemaInference.NativeFieldInfoPtr_ST_long, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSchemaInference.NativeFieldInfoPtr_ST_long, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AF2 RID: 2802
		// (get) Token: 0x0600214C RID: 8524 RVA: 0x000B691C File Offset: 0x000B4B1C
		// (set) Token: 0x0600214D RID: 8525 RVA: 0x000B6947 File Offset: 0x000B4B47
		public unsafe static XmlQualifiedName ST_unsignedLong
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSchemaInference.NativeFieldInfoPtr_ST_unsignedLong, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSchemaInference.NativeFieldInfoPtr_ST_unsignedLong, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AF3 RID: 2803
		// (get) Token: 0x0600214E RID: 8526 RVA: 0x000B695C File Offset: 0x000B4B5C
		// (set) Token: 0x0600214F RID: 8527 RVA: 0x000B6987 File Offset: 0x000B4B87
		public unsafe static XmlQualifiedName ST_integer
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSchemaInference.NativeFieldInfoPtr_ST_integer, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSchemaInference.NativeFieldInfoPtr_ST_integer, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AF4 RID: 2804
		// (get) Token: 0x06002150 RID: 8528 RVA: 0x000B699C File Offset: 0x000B4B9C
		// (set) Token: 0x06002151 RID: 8529 RVA: 0x000B69C7 File Offset: 0x000B4BC7
		public unsafe static XmlQualifiedName ST_decimal
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSchemaInference.NativeFieldInfoPtr_ST_decimal, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSchemaInference.NativeFieldInfoPtr_ST_decimal, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AF5 RID: 2805
		// (get) Token: 0x06002152 RID: 8530 RVA: 0x000B69DC File Offset: 0x000B4BDC
		// (set) Token: 0x06002153 RID: 8531 RVA: 0x000B6A07 File Offset: 0x000B4C07
		public unsafe static XmlQualifiedName ST_float
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSchemaInference.NativeFieldInfoPtr_ST_float, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSchemaInference.NativeFieldInfoPtr_ST_float, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AF6 RID: 2806
		// (get) Token: 0x06002154 RID: 8532 RVA: 0x000B6A1C File Offset: 0x000B4C1C
		// (set) Token: 0x06002155 RID: 8533 RVA: 0x000B6A47 File Offset: 0x000B4C47
		public unsafe static XmlQualifiedName ST_double
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSchemaInference.NativeFieldInfoPtr_ST_double, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSchemaInference.NativeFieldInfoPtr_ST_double, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AF7 RID: 2807
		// (get) Token: 0x06002156 RID: 8534 RVA: 0x000B6A5C File Offset: 0x000B4C5C
		// (set) Token: 0x06002157 RID: 8535 RVA: 0x000B6A87 File Offset: 0x000B4C87
		public unsafe static XmlQualifiedName ST_duration
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSchemaInference.NativeFieldInfoPtr_ST_duration, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSchemaInference.NativeFieldInfoPtr_ST_duration, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AF8 RID: 2808
		// (get) Token: 0x06002158 RID: 8536 RVA: 0x000B6A9C File Offset: 0x000B4C9C
		// (set) Token: 0x06002159 RID: 8537 RVA: 0x000B6AC7 File Offset: 0x000B4CC7
		public unsafe static XmlQualifiedName ST_dateTime
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSchemaInference.NativeFieldInfoPtr_ST_dateTime, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSchemaInference.NativeFieldInfoPtr_ST_dateTime, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AF9 RID: 2809
		// (get) Token: 0x0600215A RID: 8538 RVA: 0x000B6ADC File Offset: 0x000B4CDC
		// (set) Token: 0x0600215B RID: 8539 RVA: 0x000B6B07 File Offset: 0x000B4D07
		public unsafe static XmlQualifiedName ST_time
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSchemaInference.NativeFieldInfoPtr_ST_time, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSchemaInference.NativeFieldInfoPtr_ST_time, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AFA RID: 2810
		// (get) Token: 0x0600215C RID: 8540 RVA: 0x000B6B1C File Offset: 0x000B4D1C
		// (set) Token: 0x0600215D RID: 8541 RVA: 0x000B6B47 File Offset: 0x000B4D47
		public unsafe static XmlQualifiedName ST_date
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSchemaInference.NativeFieldInfoPtr_ST_date, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSchemaInference.NativeFieldInfoPtr_ST_date, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AFB RID: 2811
		// (get) Token: 0x0600215E RID: 8542 RVA: 0x000B6B5C File Offset: 0x000B4D5C
		// (set) Token: 0x0600215F RID: 8543 RVA: 0x000B6B87 File Offset: 0x000B4D87
		public unsafe static XmlQualifiedName ST_gYearMonth
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSchemaInference.NativeFieldInfoPtr_ST_gYearMonth, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSchemaInference.NativeFieldInfoPtr_ST_gYearMonth, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AFC RID: 2812
		// (get) Token: 0x06002160 RID: 8544 RVA: 0x000B6B9C File Offset: 0x000B4D9C
		// (set) Token: 0x06002161 RID: 8545 RVA: 0x000B6BC7 File Offset: 0x000B4DC7
		public unsafe static XmlQualifiedName ST_string
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSchemaInference.NativeFieldInfoPtr_ST_string, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSchemaInference.NativeFieldInfoPtr_ST_string, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AFD RID: 2813
		// (get) Token: 0x06002162 RID: 8546 RVA: 0x000B6BDC File Offset: 0x000B4DDC
		// (set) Token: 0x06002163 RID: 8547 RVA: 0x000B6C07 File Offset: 0x000B4E07
		public unsafe static XmlQualifiedName ST_anySimpleType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSchemaInference.NativeFieldInfoPtr_ST_anySimpleType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSchemaInference.NativeFieldInfoPtr_ST_anySimpleType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AFE RID: 2814
		// (get) Token: 0x06002164 RID: 8548 RVA: 0x000B6C1C File Offset: 0x000B4E1C
		// (set) Token: 0x06002165 RID: 8549 RVA: 0x000B6C47 File Offset: 0x000B4E47
		public unsafe static Il2CppReferenceArray<XmlQualifiedName> SimpleTypes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSchemaInference.NativeFieldInfoPtr_SimpleTypes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XmlQualifiedName>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSchemaInference.NativeFieldInfoPtr_SimpleTypes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AFF RID: 2815
		// (get) Token: 0x06002166 RID: 8550 RVA: 0x000B6C5C File Offset: 0x000B4E5C
		// (set) Token: 0x06002167 RID: 8551 RVA: 0x000B6C90 File Offset: 0x000B4E90
		public unsafe XmlSchema rootSchema
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaInference.NativeFieldInfoPtr_rootSchema);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchema>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaInference.NativeFieldInfoPtr_rootSchema), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B00 RID: 2816
		// (get) Token: 0x06002168 RID: 8552 RVA: 0x000B6CB8 File Offset: 0x000B4EB8
		// (set) Token: 0x06002169 RID: 8553 RVA: 0x000B6CEC File Offset: 0x000B4EEC
		public unsafe XmlSchemaSet schemaSet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaInference.NativeFieldInfoPtr_schemaSet);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaSet>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaInference.NativeFieldInfoPtr_schemaSet), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B01 RID: 2817
		// (get) Token: 0x0600216A RID: 8554 RVA: 0x000B6D14 File Offset: 0x000B4F14
		// (set) Token: 0x0600216B RID: 8555 RVA: 0x000B6D48 File Offset: 0x000B4F48
		public unsafe XmlReader xtr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaInference.NativeFieldInfoPtr_xtr);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlReader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaInference.NativeFieldInfoPtr_xtr), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B02 RID: 2818
		// (get) Token: 0x0600216C RID: 8556 RVA: 0x000B6D70 File Offset: 0x000B4F70
		// (set) Token: 0x0600216D RID: 8557 RVA: 0x000B6DA4 File Offset: 0x000B4FA4
		public unsafe NameTable nametable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaInference.NativeFieldInfoPtr_nametable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NameTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaInference.NativeFieldInfoPtr_nametable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B03 RID: 2819
		// (get) Token: 0x0600216E RID: 8558 RVA: 0x000B6DCC File Offset: 0x000B4FCC
		// (set) Token: 0x0600216F RID: 8559 RVA: 0x000B6DF5 File Offset: 0x000B4FF5
		public unsafe string TargetNamespace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaInference.NativeFieldInfoPtr_TargetNamespace);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaInference.NativeFieldInfoPtr_TargetNamespace), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000B04 RID: 2820
		// (get) Token: 0x06002170 RID: 8560 RVA: 0x000B6E1C File Offset: 0x000B501C
		// (set) Token: 0x06002171 RID: 8561 RVA: 0x000B6E50 File Offset: 0x000B5050
		public unsafe XmlNamespaceManager NamespaceManager
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaInference.NativeFieldInfoPtr_NamespaceManager);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlNamespaceManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaInference.NativeFieldInfoPtr_NamespaceManager), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B05 RID: 2821
		// (get) Token: 0x06002172 RID: 8562 RVA: 0x000B6E78 File Offset: 0x000B5078
		// (set) Token: 0x06002173 RID: 8563 RVA: 0x000B6EAC File Offset: 0x000B50AC
		public unsafe ArrayList schemaList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaInference.NativeFieldInfoPtr_schemaList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaInference.NativeFieldInfoPtr_schemaList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B06 RID: 2822
		// (get) Token: 0x06002174 RID: 8564 RVA: 0x000B6ED4 File Offset: 0x000B50D4
		// (set) Token: 0x06002175 RID: 8565 RVA: 0x000B6EFC File Offset: 0x000B50FC
		public unsafe XmlSchemaInference.InferenceOption occurrence
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaInference.NativeFieldInfoPtr_occurrence);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaInference.NativeFieldInfoPtr_occurrence)) = value;
			}
		}

		// Token: 0x17000B07 RID: 2823
		// (get) Token: 0x06002176 RID: 8566 RVA: 0x000B6F20 File Offset: 0x000B5120
		// (set) Token: 0x06002177 RID: 8567 RVA: 0x000B6F48 File Offset: 0x000B5148
		public unsafe XmlSchemaInference.InferenceOption typeInference
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaInference.NativeFieldInfoPtr_typeInference);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaInference.NativeFieldInfoPtr_typeInference)) = value;
			}
		}

		// Token: 0x040019F6 RID: 6646
		private static readonly IntPtr NativeFieldInfoPtr_ST_boolean;

		// Token: 0x040019F7 RID: 6647
		private static readonly IntPtr NativeFieldInfoPtr_ST_byte;

		// Token: 0x040019F8 RID: 6648
		private static readonly IntPtr NativeFieldInfoPtr_ST_unsignedByte;

		// Token: 0x040019F9 RID: 6649
		private static readonly IntPtr NativeFieldInfoPtr_ST_short;

		// Token: 0x040019FA RID: 6650
		private static readonly IntPtr NativeFieldInfoPtr_ST_unsignedShort;

		// Token: 0x040019FB RID: 6651
		private static readonly IntPtr NativeFieldInfoPtr_ST_int;

		// Token: 0x040019FC RID: 6652
		private static readonly IntPtr NativeFieldInfoPtr_ST_unsignedInt;

		// Token: 0x040019FD RID: 6653
		private static readonly IntPtr NativeFieldInfoPtr_ST_long;

		// Token: 0x040019FE RID: 6654
		private static readonly IntPtr NativeFieldInfoPtr_ST_unsignedLong;

		// Token: 0x040019FF RID: 6655
		private static readonly IntPtr NativeFieldInfoPtr_ST_integer;

		// Token: 0x04001A00 RID: 6656
		private static readonly IntPtr NativeFieldInfoPtr_ST_decimal;

		// Token: 0x04001A01 RID: 6657
		private static readonly IntPtr NativeFieldInfoPtr_ST_float;

		// Token: 0x04001A02 RID: 6658
		private static readonly IntPtr NativeFieldInfoPtr_ST_double;

		// Token: 0x04001A03 RID: 6659
		private static readonly IntPtr NativeFieldInfoPtr_ST_duration;

		// Token: 0x04001A04 RID: 6660
		private static readonly IntPtr NativeFieldInfoPtr_ST_dateTime;

		// Token: 0x04001A05 RID: 6661
		private static readonly IntPtr NativeFieldInfoPtr_ST_time;

		// Token: 0x04001A06 RID: 6662
		private static readonly IntPtr NativeFieldInfoPtr_ST_date;

		// Token: 0x04001A07 RID: 6663
		private static readonly IntPtr NativeFieldInfoPtr_ST_gYearMonth;

		// Token: 0x04001A08 RID: 6664
		private static readonly IntPtr NativeFieldInfoPtr_ST_string;

		// Token: 0x04001A09 RID: 6665
		private static readonly IntPtr NativeFieldInfoPtr_ST_anySimpleType;

		// Token: 0x04001A0A RID: 6666
		private static readonly IntPtr NativeFieldInfoPtr_SimpleTypes;

		// Token: 0x04001A0B RID: 6667
		private static readonly IntPtr NativeFieldInfoPtr_rootSchema;

		// Token: 0x04001A0C RID: 6668
		private static readonly IntPtr NativeFieldInfoPtr_schemaSet;

		// Token: 0x04001A0D RID: 6669
		private static readonly IntPtr NativeFieldInfoPtr_xtr;

		// Token: 0x04001A0E RID: 6670
		private static readonly IntPtr NativeFieldInfoPtr_nametable;

		// Token: 0x04001A0F RID: 6671
		private static readonly IntPtr NativeFieldInfoPtr_TargetNamespace;

		// Token: 0x04001A10 RID: 6672
		private static readonly IntPtr NativeFieldInfoPtr_NamespaceManager;

		// Token: 0x04001A11 RID: 6673
		private static readonly IntPtr NativeFieldInfoPtr_schemaList;

		// Token: 0x04001A12 RID: 6674
		private static readonly IntPtr NativeFieldInfoPtr_occurrence;

		// Token: 0x04001A13 RID: 6675
		private static readonly IntPtr NativeFieldInfoPtr_typeInference;

		// Token: 0x04001A14 RID: 6676
		private static readonly IntPtr NativeMethodInfoPtr_set_Occurrence_Public_set_Void_InferenceOption_0;

		// Token: 0x04001A15 RID: 6677
		private static readonly IntPtr NativeMethodInfoPtr_get_Occurrence_Public_get_InferenceOption_0;

		// Token: 0x04001A16 RID: 6678
		private static readonly IntPtr NativeMethodInfoPtr_set_TypeInference_Public_set_Void_InferenceOption_0;

		// Token: 0x04001A17 RID: 6679
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001A18 RID: 6680
		private static readonly IntPtr NativeMethodInfoPtr_InferSchema_Public_XmlSchemaSet_XmlReader_0;

		// Token: 0x04001A19 RID: 6681
		private static readonly IntPtr NativeMethodInfoPtr_InferSchema1_Internal_XmlSchemaSet_XmlReader_XmlSchemaSet_0;

		// Token: 0x04001A1A RID: 6682
		private static readonly IntPtr NativeMethodInfoPtr_AddAttribute_Private_XmlSchemaAttribute_String_String_String_String_Boolean_XmlSchema_XmlSchemaObjectCollection_XmlSchemaObjectTable_0;

		// Token: 0x04001A1B RID: 6683
		private static readonly IntPtr NativeMethodInfoPtr_CreateXmlSchema_Private_XmlSchema_String_0;

		// Token: 0x04001A1C RID: 6684
		private static readonly IntPtr NativeMethodInfoPtr_AddElement_Private_XmlSchemaElement_String_String_String_XmlSchema_XmlSchemaObjectCollection_Int32_0;

		// Token: 0x04001A1D RID: 6685
		private static readonly IntPtr NativeMethodInfoPtr_InferElement_Internal_Void_XmlSchemaElement_Boolean_XmlSchema_0;

		// Token: 0x04001A1E RID: 6686
		private static readonly IntPtr NativeMethodInfoPtr_CheckSimpleContentExtension_Private_XmlSchemaSimpleContentExtension_XmlSchemaComplexType_0;

		// Token: 0x04001A1F RID: 6687
		private static readonly IntPtr NativeMethodInfoPtr_GetEffectiveSchemaType_Private_XmlSchemaType_XmlSchemaElement_Boolean_0;

		// Token: 0x04001A20 RID: 6688
		private static readonly IntPtr NativeMethodInfoPtr_FindMatchingElement_Internal_XmlSchemaElement_Boolean_XmlReader_XmlSchemaComplexType_byref_Int32_byref_Boolean_XmlSchema_Boolean_0;

		// Token: 0x04001A21 RID: 6689
		private static readonly IntPtr NativeMethodInfoPtr_ProcessAttributes_Internal_Void_byref_XmlSchemaElement_XmlSchemaType_Boolean_XmlSchema_0;

		// Token: 0x04001A22 RID: 6690
		private static readonly IntPtr NativeMethodInfoPtr_MoveAttributes_Private_Void_XmlSchemaSimpleContentExtension_XmlSchemaComplexType_0;

		// Token: 0x04001A23 RID: 6691
		private static readonly IntPtr NativeMethodInfoPtr_MoveAttributes_Private_Void_XmlSchemaComplexType_XmlSchemaSimpleContentExtension_Boolean_0;

		// Token: 0x04001A24 RID: 6692
		private static readonly IntPtr NativeMethodInfoPtr_FindAttribute_Internal_XmlSchemaAttribute_ICollection_String_0;

		// Token: 0x04001A25 RID: 6693
		private static readonly IntPtr NativeMethodInfoPtr_FindGlobalElement_Internal_XmlSchemaElement_String_String_byref_XmlSchema_0;

		// Token: 0x04001A26 RID: 6694
		private static readonly IntPtr NativeMethodInfoPtr_FindElement_Internal_XmlSchemaElement_XmlSchemaObjectCollection_String_0;

		// Token: 0x04001A27 RID: 6695
		private static readonly IntPtr NativeMethodInfoPtr_FindAttributeRef_Internal_XmlSchemaAttribute_ICollection_String_String_0;

		// Token: 0x04001A28 RID: 6696
		private static readonly IntPtr NativeMethodInfoPtr_FindElementRef_Internal_XmlSchemaElement_XmlSchemaObjectCollection_String_String_0;

		// Token: 0x04001A29 RID: 6697
		private static readonly IntPtr NativeMethodInfoPtr_MakeExistingAttributesOptional_Internal_Void_XmlSchemaComplexType_XmlSchemaObjectCollection_0;

		// Token: 0x04001A2A RID: 6698
		private static readonly IntPtr NativeMethodInfoPtr_SwitchUseToOptional_Private_Void_XmlSchemaObjectCollection_XmlSchemaObjectCollection_0;

		// Token: 0x04001A2B RID: 6699
		private static readonly IntPtr NativeMethodInfoPtr_RefineSimpleType_Internal_XmlQualifiedName_String_byref_Int32_0;

		// Token: 0x04001A2C RID: 6700
		private static readonly IntPtr NativeMethodInfoPtr_InferSimpleType_Internal_Static_Int32_String_byref_Boolean_0;

		// Token: 0x04001A2D RID: 6701
		private static readonly IntPtr NativeMethodInfoPtr_DateTime_Internal_Static_Int32_String_Boolean_Boolean_0;

		// Token: 0x04001A2E RID: 6702
		private static readonly IntPtr NativeMethodInfoPtr_CreateNewElementforChoice_Private_XmlSchemaElement_XmlSchemaElement_0;

		// Token: 0x04001A2F RID: 6703
		private static readonly IntPtr NativeMethodInfoPtr_GetSchemaType_Private_Static_Int32_XmlQualifiedName_0;

		// Token: 0x04001A30 RID: 6704
		private static readonly IntPtr NativeMethodInfoPtr_SetMinMaxOccurs_Internal_Void_XmlSchemaElement_Boolean_0;

		// Token: 0x020001CC RID: 460
		public enum InferenceOption
		{
			// Token: 0x04001A32 RID: 6706
			Restricted,
			// Token: 0x04001A33 RID: 6707
			Relaxed
		}
	}
}
