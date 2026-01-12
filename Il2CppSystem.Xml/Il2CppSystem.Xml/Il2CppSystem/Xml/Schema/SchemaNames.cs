using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x020001E1 RID: 481
	public sealed class SchemaNames : Object
	{
		// Token: 0x060023EA RID: 9194 RVA: 0x000C4910 File Offset: 0x000C2B10
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 537441, RefRangeEnd = 537446, XrefRangeStart = 536658, XrefRangeEnd = 537441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SchemaNames(XmlNameTable nameTable)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(nameTable);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaNames.NativeMethodInfoPtr__ctor_Public_Void_XmlNameTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060023EB RID: 9195 RVA: 0x000C4974 File Offset: 0x000C2B74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 537944, RefRangeEnd = 537945, XrefRangeStart = 537446, XrefRangeEnd = 537944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateTokenToQNameTable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaNames.NativeMethodInfoPtr_CreateTokenToQNameTable_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060023EC RID: 9196 RVA: 0x000C49B8 File Offset: 0x000C2BB8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 537947, RefRangeEnd = 537949, XrefRangeStart = 537945, XrefRangeEnd = 537947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SchemaType SchemaTypeFromRoot(string localName, string ns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(localName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaNames.NativeMethodInfoPtr_SchemaTypeFromRoot_Public_SchemaType_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060023ED RID: 9197 RVA: 0x000C4A38 File Offset: 0x000C2C38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 537949, XrefRangeEnd = 537950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsXSDRoot(string localName, string ns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(localName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaNames.NativeMethodInfoPtr_IsXSDRoot_Public_Boolean_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060023EE RID: 9198 RVA: 0x000C4AB8 File Offset: 0x000C2CB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 537951, RefRangeEnd = 537952, XrefRangeStart = 537950, XrefRangeEnd = 537951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsXDRRoot(string localName, string ns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(localName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaNames.NativeMethodInfoPtr_IsXDRRoot_Public_Boolean_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060023EF RID: 9199 RVA: 0x000C4B38 File Offset: 0x000C2D38
		// Note: this type is marked as 'beforefieldinit'.
		static SchemaNames()
		{
			Il2CppClassPointerStore<SchemaNames>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "SchemaNames");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr);
			SchemaNames.NativeFieldInfoPtr_nameTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "nameTable");
			SchemaNames.NativeFieldInfoPtr_NsDataType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "NsDataType");
			SchemaNames.NativeFieldInfoPtr_NsDataTypeAlias = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "NsDataTypeAlias");
			SchemaNames.NativeFieldInfoPtr_NsDataTypeOld = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "NsDataTypeOld");
			SchemaNames.NativeFieldInfoPtr_NsXml = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "NsXml");
			SchemaNames.NativeFieldInfoPtr_NsXmlNs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "NsXmlNs");
			SchemaNames.NativeFieldInfoPtr_NsXdr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "NsXdr");
			SchemaNames.NativeFieldInfoPtr_NsXdrAlias = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "NsXdrAlias");
			SchemaNames.NativeFieldInfoPtr_NsXs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "NsXs");
			SchemaNames.NativeFieldInfoPtr_NsXsi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "NsXsi");
			SchemaNames.NativeFieldInfoPtr_XsiType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "XsiType");
			SchemaNames.NativeFieldInfoPtr_XsiNil = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "XsiNil");
			SchemaNames.NativeFieldInfoPtr_XsiSchemaLocation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "XsiSchemaLocation");
			SchemaNames.NativeFieldInfoPtr_XsiNoNamespaceSchemaLocation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "XsiNoNamespaceSchemaLocation");
			SchemaNames.NativeFieldInfoPtr_XsdSchema = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "XsdSchema");
			SchemaNames.NativeFieldInfoPtr_XdrSchema = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "XdrSchema");
			SchemaNames.NativeFieldInfoPtr_QnPCData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnPCData");
			SchemaNames.NativeFieldInfoPtr_QnXml = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXml");
			SchemaNames.NativeFieldInfoPtr_QnXmlNs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXmlNs");
			SchemaNames.NativeFieldInfoPtr_QnDtDt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnDtDt");
			SchemaNames.NativeFieldInfoPtr_QnXmlLang = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXmlLang");
			SchemaNames.NativeFieldInfoPtr_QnName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnName");
			SchemaNames.NativeFieldInfoPtr_QnType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnType");
			SchemaNames.NativeFieldInfoPtr_QnMaxOccurs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnMaxOccurs");
			SchemaNames.NativeFieldInfoPtr_QnMinOccurs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnMinOccurs");
			SchemaNames.NativeFieldInfoPtr_QnInfinite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnInfinite");
			SchemaNames.NativeFieldInfoPtr_QnModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnModel");
			SchemaNames.NativeFieldInfoPtr_QnOpen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnOpen");
			SchemaNames.NativeFieldInfoPtr_QnClosed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnClosed");
			SchemaNames.NativeFieldInfoPtr_QnContent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnContent");
			SchemaNames.NativeFieldInfoPtr_QnMixed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnMixed");
			SchemaNames.NativeFieldInfoPtr_QnEmpty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnEmpty");
			SchemaNames.NativeFieldInfoPtr_QnEltOnly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnEltOnly");
			SchemaNames.NativeFieldInfoPtr_QnTextOnly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnTextOnly");
			SchemaNames.NativeFieldInfoPtr_QnOrder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnOrder");
			SchemaNames.NativeFieldInfoPtr_QnSeq = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnSeq");
			SchemaNames.NativeFieldInfoPtr_QnOne = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnOne");
			SchemaNames.NativeFieldInfoPtr_QnMany = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnMany");
			SchemaNames.NativeFieldInfoPtr_QnRequired = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnRequired");
			SchemaNames.NativeFieldInfoPtr_QnYes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnYes");
			SchemaNames.NativeFieldInfoPtr_QnNo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnNo");
			SchemaNames.NativeFieldInfoPtr_QnString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnString");
			SchemaNames.NativeFieldInfoPtr_QnID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnID");
			SchemaNames.NativeFieldInfoPtr_QnIDRef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnIDRef");
			SchemaNames.NativeFieldInfoPtr_QnIDRefs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnIDRefs");
			SchemaNames.NativeFieldInfoPtr_QnEntity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnEntity");
			SchemaNames.NativeFieldInfoPtr_QnEntities = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnEntities");
			SchemaNames.NativeFieldInfoPtr_QnNmToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnNmToken");
			SchemaNames.NativeFieldInfoPtr_QnNmTokens = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnNmTokens");
			SchemaNames.NativeFieldInfoPtr_QnEnumeration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnEnumeration");
			SchemaNames.NativeFieldInfoPtr_QnDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnDefault");
			SchemaNames.NativeFieldInfoPtr_QnXdrSchema = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXdrSchema");
			SchemaNames.NativeFieldInfoPtr_QnXdrElementType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXdrElementType");
			SchemaNames.NativeFieldInfoPtr_QnXdrElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXdrElement");
			SchemaNames.NativeFieldInfoPtr_QnXdrGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXdrGroup");
			SchemaNames.NativeFieldInfoPtr_QnXdrAttributeType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXdrAttributeType");
			SchemaNames.NativeFieldInfoPtr_QnXdrAttribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXdrAttribute");
			SchemaNames.NativeFieldInfoPtr_QnXdrDataType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXdrDataType");
			SchemaNames.NativeFieldInfoPtr_QnXdrDescription = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXdrDescription");
			SchemaNames.NativeFieldInfoPtr_QnXdrExtends = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXdrExtends");
			SchemaNames.NativeFieldInfoPtr_QnXdrAliasSchema = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXdrAliasSchema");
			SchemaNames.NativeFieldInfoPtr_QnDtType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnDtType");
			SchemaNames.NativeFieldInfoPtr_QnDtValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnDtValues");
			SchemaNames.NativeFieldInfoPtr_QnDtMaxLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnDtMaxLength");
			SchemaNames.NativeFieldInfoPtr_QnDtMinLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnDtMinLength");
			SchemaNames.NativeFieldInfoPtr_QnDtMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnDtMax");
			SchemaNames.NativeFieldInfoPtr_QnDtMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnDtMin");
			SchemaNames.NativeFieldInfoPtr_QnDtMinExclusive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnDtMinExclusive");
			SchemaNames.NativeFieldInfoPtr_QnDtMaxExclusive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnDtMaxExclusive");
			SchemaNames.NativeFieldInfoPtr_QnTargetNamespace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnTargetNamespace");
			SchemaNames.NativeFieldInfoPtr_QnVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnVersion");
			SchemaNames.NativeFieldInfoPtr_QnFinalDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnFinalDefault");
			SchemaNames.NativeFieldInfoPtr_QnBlockDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnBlockDefault");
			SchemaNames.NativeFieldInfoPtr_QnFixed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnFixed");
			SchemaNames.NativeFieldInfoPtr_QnAbstract = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnAbstract");
			SchemaNames.NativeFieldInfoPtr_QnBlock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnBlock");
			SchemaNames.NativeFieldInfoPtr_QnSubstitutionGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnSubstitutionGroup");
			SchemaNames.NativeFieldInfoPtr_QnFinal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnFinal");
			SchemaNames.NativeFieldInfoPtr_QnNillable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnNillable");
			SchemaNames.NativeFieldInfoPtr_QnRef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnRef");
			SchemaNames.NativeFieldInfoPtr_QnBase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnBase");
			SchemaNames.NativeFieldInfoPtr_QnDerivedBy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnDerivedBy");
			SchemaNames.NativeFieldInfoPtr_QnNamespace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnNamespace");
			SchemaNames.NativeFieldInfoPtr_QnProcessContents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnProcessContents");
			SchemaNames.NativeFieldInfoPtr_QnRefer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnRefer");
			SchemaNames.NativeFieldInfoPtr_QnPublic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnPublic");
			SchemaNames.NativeFieldInfoPtr_QnSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnSystem");
			SchemaNames.NativeFieldInfoPtr_QnSchemaLocation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnSchemaLocation");
			SchemaNames.NativeFieldInfoPtr_QnValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnValue");
			SchemaNames.NativeFieldInfoPtr_QnUse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnUse");
			SchemaNames.NativeFieldInfoPtr_QnForm = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnForm");
			SchemaNames.NativeFieldInfoPtr_QnElementFormDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnElementFormDefault");
			SchemaNames.NativeFieldInfoPtr_QnAttributeFormDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnAttributeFormDefault");
			SchemaNames.NativeFieldInfoPtr_QnItemType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnItemType");
			SchemaNames.NativeFieldInfoPtr_QnMemberTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnMemberTypes");
			SchemaNames.NativeFieldInfoPtr_QnXPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXPath");
			SchemaNames.NativeFieldInfoPtr_QnXsdSchema = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdSchema");
			SchemaNames.NativeFieldInfoPtr_QnXsdAnnotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdAnnotation");
			SchemaNames.NativeFieldInfoPtr_QnXsdInclude = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdInclude");
			SchemaNames.NativeFieldInfoPtr_QnXsdImport = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdImport");
			SchemaNames.NativeFieldInfoPtr_QnXsdElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdElement");
			SchemaNames.NativeFieldInfoPtr_QnXsdAttribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdAttribute");
			SchemaNames.NativeFieldInfoPtr_QnXsdAttributeGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdAttributeGroup");
			SchemaNames.NativeFieldInfoPtr_QnXsdAnyAttribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdAnyAttribute");
			SchemaNames.NativeFieldInfoPtr_QnXsdGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdGroup");
			SchemaNames.NativeFieldInfoPtr_QnXsdAll = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdAll");
			SchemaNames.NativeFieldInfoPtr_QnXsdChoice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdChoice");
			SchemaNames.NativeFieldInfoPtr_QnXsdSequence = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdSequence");
			SchemaNames.NativeFieldInfoPtr_QnXsdAny = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdAny");
			SchemaNames.NativeFieldInfoPtr_QnXsdNotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdNotation");
			SchemaNames.NativeFieldInfoPtr_QnXsdSimpleType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdSimpleType");
			SchemaNames.NativeFieldInfoPtr_QnXsdComplexType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdComplexType");
			SchemaNames.NativeFieldInfoPtr_QnXsdUnique = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdUnique");
			SchemaNames.NativeFieldInfoPtr_QnXsdKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdKey");
			SchemaNames.NativeFieldInfoPtr_QnXsdKeyRef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdKeyRef");
			SchemaNames.NativeFieldInfoPtr_QnXsdSelector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdSelector");
			SchemaNames.NativeFieldInfoPtr_QnXsdField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdField");
			SchemaNames.NativeFieldInfoPtr_QnXsdMinExclusive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdMinExclusive");
			SchemaNames.NativeFieldInfoPtr_QnXsdMinInclusive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdMinInclusive");
			SchemaNames.NativeFieldInfoPtr_QnXsdMaxInclusive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdMaxInclusive");
			SchemaNames.NativeFieldInfoPtr_QnXsdMaxExclusive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdMaxExclusive");
			SchemaNames.NativeFieldInfoPtr_QnXsdTotalDigits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdTotalDigits");
			SchemaNames.NativeFieldInfoPtr_QnXsdFractionDigits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdFractionDigits");
			SchemaNames.NativeFieldInfoPtr_QnXsdLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdLength");
			SchemaNames.NativeFieldInfoPtr_QnXsdMinLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdMinLength");
			SchemaNames.NativeFieldInfoPtr_QnXsdMaxLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdMaxLength");
			SchemaNames.NativeFieldInfoPtr_QnXsdEnumeration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdEnumeration");
			SchemaNames.NativeFieldInfoPtr_QnXsdPattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdPattern");
			SchemaNames.NativeFieldInfoPtr_QnXsdDocumentation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdDocumentation");
			SchemaNames.NativeFieldInfoPtr_QnXsdAppinfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdAppinfo");
			SchemaNames.NativeFieldInfoPtr_QnSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnSource");
			SchemaNames.NativeFieldInfoPtr_QnXsdComplexContent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdComplexContent");
			SchemaNames.NativeFieldInfoPtr_QnXsdSimpleContent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdSimpleContent");
			SchemaNames.NativeFieldInfoPtr_QnXsdRestriction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdRestriction");
			SchemaNames.NativeFieldInfoPtr_QnXsdExtension = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdExtension");
			SchemaNames.NativeFieldInfoPtr_QnXsdUnion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdUnion");
			SchemaNames.NativeFieldInfoPtr_QnXsdList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdList");
			SchemaNames.NativeFieldInfoPtr_QnXsdWhiteSpace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdWhiteSpace");
			SchemaNames.NativeFieldInfoPtr_QnXsdRedefine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdRedefine");
			SchemaNames.NativeFieldInfoPtr_QnXsdAnyType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "QnXsdAnyType");
			SchemaNames.NativeFieldInfoPtr_TokenToQName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, "TokenToQName");
			SchemaNames.NativeMethodInfoPtr__ctor_Public_Void_XmlNameTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, 100668217);
			SchemaNames.NativeMethodInfoPtr_CreateTokenToQNameTable_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, 100668218);
			SchemaNames.NativeMethodInfoPtr_SchemaTypeFromRoot_Public_SchemaType_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, 100668219);
			SchemaNames.NativeMethodInfoPtr_IsXSDRoot_Public_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, 100668220);
			SchemaNames.NativeMethodInfoPtr_IsXDRRoot_Public_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaNames>.NativeClassPtr, 100668221);
		}

		// Token: 0x060023F0 RID: 9200 RVA: 0x000021EC File Offset: 0x000003EC
		public SchemaNames(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000BE6 RID: 3046
		// (get) Token: 0x060023F1 RID: 9201 RVA: 0x000C56D0 File Offset: 0x000C38D0
		// (set) Token: 0x060023F2 RID: 9202 RVA: 0x000C5704 File Offset: 0x000C3904
		public unsafe XmlNameTable nameTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_nameTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlNameTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_nameTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BE7 RID: 3047
		// (get) Token: 0x060023F3 RID: 9203 RVA: 0x000C572C File Offset: 0x000C392C
		// (set) Token: 0x060023F4 RID: 9204 RVA: 0x000C5755 File Offset: 0x000C3955
		public unsafe string NsDataType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_NsDataType);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_NsDataType), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000BE8 RID: 3048
		// (get) Token: 0x060023F5 RID: 9205 RVA: 0x000C577C File Offset: 0x000C397C
		// (set) Token: 0x060023F6 RID: 9206 RVA: 0x000C57A5 File Offset: 0x000C39A5
		public unsafe string NsDataTypeAlias
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_NsDataTypeAlias);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_NsDataTypeAlias), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000BE9 RID: 3049
		// (get) Token: 0x060023F7 RID: 9207 RVA: 0x000C57CC File Offset: 0x000C39CC
		// (set) Token: 0x060023F8 RID: 9208 RVA: 0x000C57F5 File Offset: 0x000C39F5
		public unsafe string NsDataTypeOld
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_NsDataTypeOld);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_NsDataTypeOld), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000BEA RID: 3050
		// (get) Token: 0x060023F9 RID: 9209 RVA: 0x000C581C File Offset: 0x000C3A1C
		// (set) Token: 0x060023FA RID: 9210 RVA: 0x000C5845 File Offset: 0x000C3A45
		public unsafe string NsXml
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_NsXml);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_NsXml), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000BEB RID: 3051
		// (get) Token: 0x060023FB RID: 9211 RVA: 0x000C586C File Offset: 0x000C3A6C
		// (set) Token: 0x060023FC RID: 9212 RVA: 0x000C5895 File Offset: 0x000C3A95
		public unsafe string NsXmlNs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_NsXmlNs);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_NsXmlNs), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000BEC RID: 3052
		// (get) Token: 0x060023FD RID: 9213 RVA: 0x000C58BC File Offset: 0x000C3ABC
		// (set) Token: 0x060023FE RID: 9214 RVA: 0x000C58E5 File Offset: 0x000C3AE5
		public unsafe string NsXdr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_NsXdr);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_NsXdr), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000BED RID: 3053
		// (get) Token: 0x060023FF RID: 9215 RVA: 0x000C590C File Offset: 0x000C3B0C
		// (set) Token: 0x06002400 RID: 9216 RVA: 0x000C5935 File Offset: 0x000C3B35
		public unsafe string NsXdrAlias
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_NsXdrAlias);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_NsXdrAlias), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000BEE RID: 3054
		// (get) Token: 0x06002401 RID: 9217 RVA: 0x000C595C File Offset: 0x000C3B5C
		// (set) Token: 0x06002402 RID: 9218 RVA: 0x000C5985 File Offset: 0x000C3B85
		public unsafe string NsXs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_NsXs);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_NsXs), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000BEF RID: 3055
		// (get) Token: 0x06002403 RID: 9219 RVA: 0x000C59AC File Offset: 0x000C3BAC
		// (set) Token: 0x06002404 RID: 9220 RVA: 0x000C59D5 File Offset: 0x000C3BD5
		public unsafe string NsXsi
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_NsXsi);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_NsXsi), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000BF0 RID: 3056
		// (get) Token: 0x06002405 RID: 9221 RVA: 0x000C59FC File Offset: 0x000C3BFC
		// (set) Token: 0x06002406 RID: 9222 RVA: 0x000C5A25 File Offset: 0x000C3C25
		public unsafe string XsiType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_XsiType);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_XsiType), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000BF1 RID: 3057
		// (get) Token: 0x06002407 RID: 9223 RVA: 0x000C5A4C File Offset: 0x000C3C4C
		// (set) Token: 0x06002408 RID: 9224 RVA: 0x000C5A75 File Offset: 0x000C3C75
		public unsafe string XsiNil
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_XsiNil);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_XsiNil), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000BF2 RID: 3058
		// (get) Token: 0x06002409 RID: 9225 RVA: 0x000C5A9C File Offset: 0x000C3C9C
		// (set) Token: 0x0600240A RID: 9226 RVA: 0x000C5AC5 File Offset: 0x000C3CC5
		public unsafe string XsiSchemaLocation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_XsiSchemaLocation);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_XsiSchemaLocation), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000BF3 RID: 3059
		// (get) Token: 0x0600240B RID: 9227 RVA: 0x000C5AEC File Offset: 0x000C3CEC
		// (set) Token: 0x0600240C RID: 9228 RVA: 0x000C5B15 File Offset: 0x000C3D15
		public unsafe string XsiNoNamespaceSchemaLocation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_XsiNoNamespaceSchemaLocation);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_XsiNoNamespaceSchemaLocation), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000BF4 RID: 3060
		// (get) Token: 0x0600240D RID: 9229 RVA: 0x000C5B3C File Offset: 0x000C3D3C
		// (set) Token: 0x0600240E RID: 9230 RVA: 0x000C5B65 File Offset: 0x000C3D65
		public unsafe string XsdSchema
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_XsdSchema);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_XsdSchema), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000BF5 RID: 3061
		// (get) Token: 0x0600240F RID: 9231 RVA: 0x000C5B8C File Offset: 0x000C3D8C
		// (set) Token: 0x06002410 RID: 9232 RVA: 0x000C5BB5 File Offset: 0x000C3DB5
		public unsafe string XdrSchema
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_XdrSchema);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_XdrSchema), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000BF6 RID: 3062
		// (get) Token: 0x06002411 RID: 9233 RVA: 0x000C5BDC File Offset: 0x000C3DDC
		// (set) Token: 0x06002412 RID: 9234 RVA: 0x000C5C10 File Offset: 0x000C3E10
		public unsafe XmlQualifiedName QnPCData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnPCData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnPCData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BF7 RID: 3063
		// (get) Token: 0x06002413 RID: 9235 RVA: 0x000C5C38 File Offset: 0x000C3E38
		// (set) Token: 0x06002414 RID: 9236 RVA: 0x000C5C6C File Offset: 0x000C3E6C
		public unsafe XmlQualifiedName QnXml
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXml);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXml), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BF8 RID: 3064
		// (get) Token: 0x06002415 RID: 9237 RVA: 0x000C5C94 File Offset: 0x000C3E94
		// (set) Token: 0x06002416 RID: 9238 RVA: 0x000C5CC8 File Offset: 0x000C3EC8
		public unsafe XmlQualifiedName QnXmlNs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXmlNs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXmlNs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BF9 RID: 3065
		// (get) Token: 0x06002417 RID: 9239 RVA: 0x000C5CF0 File Offset: 0x000C3EF0
		// (set) Token: 0x06002418 RID: 9240 RVA: 0x000C5D24 File Offset: 0x000C3F24
		public unsafe XmlQualifiedName QnDtDt
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnDtDt);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnDtDt), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BFA RID: 3066
		// (get) Token: 0x06002419 RID: 9241 RVA: 0x000C5D4C File Offset: 0x000C3F4C
		// (set) Token: 0x0600241A RID: 9242 RVA: 0x000C5D80 File Offset: 0x000C3F80
		public unsafe XmlQualifiedName QnXmlLang
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXmlLang);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXmlLang), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BFB RID: 3067
		// (get) Token: 0x0600241B RID: 9243 RVA: 0x000C5DA8 File Offset: 0x000C3FA8
		// (set) Token: 0x0600241C RID: 9244 RVA: 0x000C5DDC File Offset: 0x000C3FDC
		public unsafe XmlQualifiedName QnName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnName);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnName), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BFC RID: 3068
		// (get) Token: 0x0600241D RID: 9245 RVA: 0x000C5E04 File Offset: 0x000C4004
		// (set) Token: 0x0600241E RID: 9246 RVA: 0x000C5E38 File Offset: 0x000C4038
		public unsafe XmlQualifiedName QnType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BFD RID: 3069
		// (get) Token: 0x0600241F RID: 9247 RVA: 0x000C5E60 File Offset: 0x000C4060
		// (set) Token: 0x06002420 RID: 9248 RVA: 0x000C5E94 File Offset: 0x000C4094
		public unsafe XmlQualifiedName QnMaxOccurs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnMaxOccurs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnMaxOccurs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BFE RID: 3070
		// (get) Token: 0x06002421 RID: 9249 RVA: 0x000C5EBC File Offset: 0x000C40BC
		// (set) Token: 0x06002422 RID: 9250 RVA: 0x000C5EF0 File Offset: 0x000C40F0
		public unsafe XmlQualifiedName QnMinOccurs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnMinOccurs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnMinOccurs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BFF RID: 3071
		// (get) Token: 0x06002423 RID: 9251 RVA: 0x000C5F18 File Offset: 0x000C4118
		// (set) Token: 0x06002424 RID: 9252 RVA: 0x000C5F4C File Offset: 0x000C414C
		public unsafe XmlQualifiedName QnInfinite
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnInfinite);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnInfinite), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C00 RID: 3072
		// (get) Token: 0x06002425 RID: 9253 RVA: 0x000C5F74 File Offset: 0x000C4174
		// (set) Token: 0x06002426 RID: 9254 RVA: 0x000C5FA8 File Offset: 0x000C41A8
		public unsafe XmlQualifiedName QnModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C01 RID: 3073
		// (get) Token: 0x06002427 RID: 9255 RVA: 0x000C5FD0 File Offset: 0x000C41D0
		// (set) Token: 0x06002428 RID: 9256 RVA: 0x000C6004 File Offset: 0x000C4204
		public unsafe XmlQualifiedName QnOpen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnOpen);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnOpen), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C02 RID: 3074
		// (get) Token: 0x06002429 RID: 9257 RVA: 0x000C602C File Offset: 0x000C422C
		// (set) Token: 0x0600242A RID: 9258 RVA: 0x000C6060 File Offset: 0x000C4260
		public unsafe XmlQualifiedName QnClosed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnClosed);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnClosed), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C03 RID: 3075
		// (get) Token: 0x0600242B RID: 9259 RVA: 0x000C6088 File Offset: 0x000C4288
		// (set) Token: 0x0600242C RID: 9260 RVA: 0x000C60BC File Offset: 0x000C42BC
		public unsafe XmlQualifiedName QnContent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnContent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnContent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C04 RID: 3076
		// (get) Token: 0x0600242D RID: 9261 RVA: 0x000C60E4 File Offset: 0x000C42E4
		// (set) Token: 0x0600242E RID: 9262 RVA: 0x000C6118 File Offset: 0x000C4318
		public unsafe XmlQualifiedName QnMixed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnMixed);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnMixed), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C05 RID: 3077
		// (get) Token: 0x0600242F RID: 9263 RVA: 0x000C6140 File Offset: 0x000C4340
		// (set) Token: 0x06002430 RID: 9264 RVA: 0x000C6174 File Offset: 0x000C4374
		public unsafe XmlQualifiedName QnEmpty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnEmpty);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnEmpty), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C06 RID: 3078
		// (get) Token: 0x06002431 RID: 9265 RVA: 0x000C619C File Offset: 0x000C439C
		// (set) Token: 0x06002432 RID: 9266 RVA: 0x000C61D0 File Offset: 0x000C43D0
		public unsafe XmlQualifiedName QnEltOnly
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnEltOnly);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnEltOnly), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C07 RID: 3079
		// (get) Token: 0x06002433 RID: 9267 RVA: 0x000C61F8 File Offset: 0x000C43F8
		// (set) Token: 0x06002434 RID: 9268 RVA: 0x000C622C File Offset: 0x000C442C
		public unsafe XmlQualifiedName QnTextOnly
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnTextOnly);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnTextOnly), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C08 RID: 3080
		// (get) Token: 0x06002435 RID: 9269 RVA: 0x000C6254 File Offset: 0x000C4454
		// (set) Token: 0x06002436 RID: 9270 RVA: 0x000C6288 File Offset: 0x000C4488
		public unsafe XmlQualifiedName QnOrder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnOrder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnOrder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C09 RID: 3081
		// (get) Token: 0x06002437 RID: 9271 RVA: 0x000C62B0 File Offset: 0x000C44B0
		// (set) Token: 0x06002438 RID: 9272 RVA: 0x000C62E4 File Offset: 0x000C44E4
		public unsafe XmlQualifiedName QnSeq
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnSeq);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnSeq), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C0A RID: 3082
		// (get) Token: 0x06002439 RID: 9273 RVA: 0x000C630C File Offset: 0x000C450C
		// (set) Token: 0x0600243A RID: 9274 RVA: 0x000C6340 File Offset: 0x000C4540
		public unsafe XmlQualifiedName QnOne
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnOne);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnOne), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C0B RID: 3083
		// (get) Token: 0x0600243B RID: 9275 RVA: 0x000C6368 File Offset: 0x000C4568
		// (set) Token: 0x0600243C RID: 9276 RVA: 0x000C639C File Offset: 0x000C459C
		public unsafe XmlQualifiedName QnMany
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnMany);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnMany), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C0C RID: 3084
		// (get) Token: 0x0600243D RID: 9277 RVA: 0x000C63C4 File Offset: 0x000C45C4
		// (set) Token: 0x0600243E RID: 9278 RVA: 0x000C63F8 File Offset: 0x000C45F8
		public unsafe XmlQualifiedName QnRequired
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnRequired);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnRequired), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C0D RID: 3085
		// (get) Token: 0x0600243F RID: 9279 RVA: 0x000C6420 File Offset: 0x000C4620
		// (set) Token: 0x06002440 RID: 9280 RVA: 0x000C6454 File Offset: 0x000C4654
		public unsafe XmlQualifiedName QnYes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnYes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnYes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C0E RID: 3086
		// (get) Token: 0x06002441 RID: 9281 RVA: 0x000C647C File Offset: 0x000C467C
		// (set) Token: 0x06002442 RID: 9282 RVA: 0x000C64B0 File Offset: 0x000C46B0
		public unsafe XmlQualifiedName QnNo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnNo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnNo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C0F RID: 3087
		// (get) Token: 0x06002443 RID: 9283 RVA: 0x000C64D8 File Offset: 0x000C46D8
		// (set) Token: 0x06002444 RID: 9284 RVA: 0x000C650C File Offset: 0x000C470C
		public unsafe XmlQualifiedName QnString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnString);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnString), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C10 RID: 3088
		// (get) Token: 0x06002445 RID: 9285 RVA: 0x000C6534 File Offset: 0x000C4734
		// (set) Token: 0x06002446 RID: 9286 RVA: 0x000C6568 File Offset: 0x000C4768
		public unsafe XmlQualifiedName QnID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnID);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnID), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C11 RID: 3089
		// (get) Token: 0x06002447 RID: 9287 RVA: 0x000C6590 File Offset: 0x000C4790
		// (set) Token: 0x06002448 RID: 9288 RVA: 0x000C65C4 File Offset: 0x000C47C4
		public unsafe XmlQualifiedName QnIDRef
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnIDRef);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnIDRef), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C12 RID: 3090
		// (get) Token: 0x06002449 RID: 9289 RVA: 0x000C65EC File Offset: 0x000C47EC
		// (set) Token: 0x0600244A RID: 9290 RVA: 0x000C6620 File Offset: 0x000C4820
		public unsafe XmlQualifiedName QnIDRefs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnIDRefs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnIDRefs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C13 RID: 3091
		// (get) Token: 0x0600244B RID: 9291 RVA: 0x000C6648 File Offset: 0x000C4848
		// (set) Token: 0x0600244C RID: 9292 RVA: 0x000C667C File Offset: 0x000C487C
		public unsafe XmlQualifiedName QnEntity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnEntity);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnEntity), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C14 RID: 3092
		// (get) Token: 0x0600244D RID: 9293 RVA: 0x000C66A4 File Offset: 0x000C48A4
		// (set) Token: 0x0600244E RID: 9294 RVA: 0x000C66D8 File Offset: 0x000C48D8
		public unsafe XmlQualifiedName QnEntities
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnEntities);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnEntities), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C15 RID: 3093
		// (get) Token: 0x0600244F RID: 9295 RVA: 0x000C6700 File Offset: 0x000C4900
		// (set) Token: 0x06002450 RID: 9296 RVA: 0x000C6734 File Offset: 0x000C4934
		public unsafe XmlQualifiedName QnNmToken
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnNmToken);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnNmToken), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C16 RID: 3094
		// (get) Token: 0x06002451 RID: 9297 RVA: 0x000C675C File Offset: 0x000C495C
		// (set) Token: 0x06002452 RID: 9298 RVA: 0x000C6790 File Offset: 0x000C4990
		public unsafe XmlQualifiedName QnNmTokens
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnNmTokens);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnNmTokens), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C17 RID: 3095
		// (get) Token: 0x06002453 RID: 9299 RVA: 0x000C67B8 File Offset: 0x000C49B8
		// (set) Token: 0x06002454 RID: 9300 RVA: 0x000C67EC File Offset: 0x000C49EC
		public unsafe XmlQualifiedName QnEnumeration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnEnumeration);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnEnumeration), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C18 RID: 3096
		// (get) Token: 0x06002455 RID: 9301 RVA: 0x000C6814 File Offset: 0x000C4A14
		// (set) Token: 0x06002456 RID: 9302 RVA: 0x000C6848 File Offset: 0x000C4A48
		public unsafe XmlQualifiedName QnDefault
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnDefault);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnDefault), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C19 RID: 3097
		// (get) Token: 0x06002457 RID: 9303 RVA: 0x000C6870 File Offset: 0x000C4A70
		// (set) Token: 0x06002458 RID: 9304 RVA: 0x000C68A4 File Offset: 0x000C4AA4
		public unsafe XmlQualifiedName QnXdrSchema
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXdrSchema);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXdrSchema), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C1A RID: 3098
		// (get) Token: 0x06002459 RID: 9305 RVA: 0x000C68CC File Offset: 0x000C4ACC
		// (set) Token: 0x0600245A RID: 9306 RVA: 0x000C6900 File Offset: 0x000C4B00
		public unsafe XmlQualifiedName QnXdrElementType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXdrElementType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXdrElementType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C1B RID: 3099
		// (get) Token: 0x0600245B RID: 9307 RVA: 0x000C6928 File Offset: 0x000C4B28
		// (set) Token: 0x0600245C RID: 9308 RVA: 0x000C695C File Offset: 0x000C4B5C
		public unsafe XmlQualifiedName QnXdrElement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXdrElement);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXdrElement), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C1C RID: 3100
		// (get) Token: 0x0600245D RID: 9309 RVA: 0x000C6984 File Offset: 0x000C4B84
		// (set) Token: 0x0600245E RID: 9310 RVA: 0x000C69B8 File Offset: 0x000C4BB8
		public unsafe XmlQualifiedName QnXdrGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXdrGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXdrGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C1D RID: 3101
		// (get) Token: 0x0600245F RID: 9311 RVA: 0x000C69E0 File Offset: 0x000C4BE0
		// (set) Token: 0x06002460 RID: 9312 RVA: 0x000C6A14 File Offset: 0x000C4C14
		public unsafe XmlQualifiedName QnXdrAttributeType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXdrAttributeType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXdrAttributeType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C1E RID: 3102
		// (get) Token: 0x06002461 RID: 9313 RVA: 0x000C6A3C File Offset: 0x000C4C3C
		// (set) Token: 0x06002462 RID: 9314 RVA: 0x000C6A70 File Offset: 0x000C4C70
		public unsafe XmlQualifiedName QnXdrAttribute
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXdrAttribute);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXdrAttribute), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C1F RID: 3103
		// (get) Token: 0x06002463 RID: 9315 RVA: 0x000C6A98 File Offset: 0x000C4C98
		// (set) Token: 0x06002464 RID: 9316 RVA: 0x000C6ACC File Offset: 0x000C4CCC
		public unsafe XmlQualifiedName QnXdrDataType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXdrDataType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXdrDataType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C20 RID: 3104
		// (get) Token: 0x06002465 RID: 9317 RVA: 0x000C6AF4 File Offset: 0x000C4CF4
		// (set) Token: 0x06002466 RID: 9318 RVA: 0x000C6B28 File Offset: 0x000C4D28
		public unsafe XmlQualifiedName QnXdrDescription
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXdrDescription);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXdrDescription), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C21 RID: 3105
		// (get) Token: 0x06002467 RID: 9319 RVA: 0x000C6B50 File Offset: 0x000C4D50
		// (set) Token: 0x06002468 RID: 9320 RVA: 0x000C6B84 File Offset: 0x000C4D84
		public unsafe XmlQualifiedName QnXdrExtends
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXdrExtends);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXdrExtends), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C22 RID: 3106
		// (get) Token: 0x06002469 RID: 9321 RVA: 0x000C6BAC File Offset: 0x000C4DAC
		// (set) Token: 0x0600246A RID: 9322 RVA: 0x000C6BE0 File Offset: 0x000C4DE0
		public unsafe XmlQualifiedName QnXdrAliasSchema
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXdrAliasSchema);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXdrAliasSchema), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C23 RID: 3107
		// (get) Token: 0x0600246B RID: 9323 RVA: 0x000C6C08 File Offset: 0x000C4E08
		// (set) Token: 0x0600246C RID: 9324 RVA: 0x000C6C3C File Offset: 0x000C4E3C
		public unsafe XmlQualifiedName QnDtType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnDtType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnDtType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C24 RID: 3108
		// (get) Token: 0x0600246D RID: 9325 RVA: 0x000C6C64 File Offset: 0x000C4E64
		// (set) Token: 0x0600246E RID: 9326 RVA: 0x000C6C98 File Offset: 0x000C4E98
		public unsafe XmlQualifiedName QnDtValues
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnDtValues);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnDtValues), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C25 RID: 3109
		// (get) Token: 0x0600246F RID: 9327 RVA: 0x000C6CC0 File Offset: 0x000C4EC0
		// (set) Token: 0x06002470 RID: 9328 RVA: 0x000C6CF4 File Offset: 0x000C4EF4
		public unsafe XmlQualifiedName QnDtMaxLength
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnDtMaxLength);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnDtMaxLength), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C26 RID: 3110
		// (get) Token: 0x06002471 RID: 9329 RVA: 0x000C6D1C File Offset: 0x000C4F1C
		// (set) Token: 0x06002472 RID: 9330 RVA: 0x000C6D50 File Offset: 0x000C4F50
		public unsafe XmlQualifiedName QnDtMinLength
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnDtMinLength);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnDtMinLength), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C27 RID: 3111
		// (get) Token: 0x06002473 RID: 9331 RVA: 0x000C6D78 File Offset: 0x000C4F78
		// (set) Token: 0x06002474 RID: 9332 RVA: 0x000C6DAC File Offset: 0x000C4FAC
		public unsafe XmlQualifiedName QnDtMax
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnDtMax);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnDtMax), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C28 RID: 3112
		// (get) Token: 0x06002475 RID: 9333 RVA: 0x000C6DD4 File Offset: 0x000C4FD4
		// (set) Token: 0x06002476 RID: 9334 RVA: 0x000C6E08 File Offset: 0x000C5008
		public unsafe XmlQualifiedName QnDtMin
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnDtMin);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnDtMin), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C29 RID: 3113
		// (get) Token: 0x06002477 RID: 9335 RVA: 0x000C6E30 File Offset: 0x000C5030
		// (set) Token: 0x06002478 RID: 9336 RVA: 0x000C6E64 File Offset: 0x000C5064
		public unsafe XmlQualifiedName QnDtMinExclusive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnDtMinExclusive);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnDtMinExclusive), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C2A RID: 3114
		// (get) Token: 0x06002479 RID: 9337 RVA: 0x000C6E8C File Offset: 0x000C508C
		// (set) Token: 0x0600247A RID: 9338 RVA: 0x000C6EC0 File Offset: 0x000C50C0
		public unsafe XmlQualifiedName QnDtMaxExclusive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnDtMaxExclusive);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnDtMaxExclusive), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C2B RID: 3115
		// (get) Token: 0x0600247B RID: 9339 RVA: 0x000C6EE8 File Offset: 0x000C50E8
		// (set) Token: 0x0600247C RID: 9340 RVA: 0x000C6F1C File Offset: 0x000C511C
		public unsafe XmlQualifiedName QnTargetNamespace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnTargetNamespace);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnTargetNamespace), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C2C RID: 3116
		// (get) Token: 0x0600247D RID: 9341 RVA: 0x000C6F44 File Offset: 0x000C5144
		// (set) Token: 0x0600247E RID: 9342 RVA: 0x000C6F78 File Offset: 0x000C5178
		public unsafe XmlQualifiedName QnVersion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnVersion);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnVersion), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C2D RID: 3117
		// (get) Token: 0x0600247F RID: 9343 RVA: 0x000C6FA0 File Offset: 0x000C51A0
		// (set) Token: 0x06002480 RID: 9344 RVA: 0x000C6FD4 File Offset: 0x000C51D4
		public unsafe XmlQualifiedName QnFinalDefault
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnFinalDefault);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnFinalDefault), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C2E RID: 3118
		// (get) Token: 0x06002481 RID: 9345 RVA: 0x000C6FFC File Offset: 0x000C51FC
		// (set) Token: 0x06002482 RID: 9346 RVA: 0x000C7030 File Offset: 0x000C5230
		public unsafe XmlQualifiedName QnBlockDefault
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnBlockDefault);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnBlockDefault), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C2F RID: 3119
		// (get) Token: 0x06002483 RID: 9347 RVA: 0x000C7058 File Offset: 0x000C5258
		// (set) Token: 0x06002484 RID: 9348 RVA: 0x000C708C File Offset: 0x000C528C
		public unsafe XmlQualifiedName QnFixed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnFixed);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnFixed), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C30 RID: 3120
		// (get) Token: 0x06002485 RID: 9349 RVA: 0x000C70B4 File Offset: 0x000C52B4
		// (set) Token: 0x06002486 RID: 9350 RVA: 0x000C70E8 File Offset: 0x000C52E8
		public unsafe XmlQualifiedName QnAbstract
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnAbstract);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnAbstract), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C31 RID: 3121
		// (get) Token: 0x06002487 RID: 9351 RVA: 0x000C7110 File Offset: 0x000C5310
		// (set) Token: 0x06002488 RID: 9352 RVA: 0x000C7144 File Offset: 0x000C5344
		public unsafe XmlQualifiedName QnBlock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnBlock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnBlock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C32 RID: 3122
		// (get) Token: 0x06002489 RID: 9353 RVA: 0x000C716C File Offset: 0x000C536C
		// (set) Token: 0x0600248A RID: 9354 RVA: 0x000C71A0 File Offset: 0x000C53A0
		public unsafe XmlQualifiedName QnSubstitutionGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnSubstitutionGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnSubstitutionGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C33 RID: 3123
		// (get) Token: 0x0600248B RID: 9355 RVA: 0x000C71C8 File Offset: 0x000C53C8
		// (set) Token: 0x0600248C RID: 9356 RVA: 0x000C71FC File Offset: 0x000C53FC
		public unsafe XmlQualifiedName QnFinal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnFinal);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnFinal), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C34 RID: 3124
		// (get) Token: 0x0600248D RID: 9357 RVA: 0x000C7224 File Offset: 0x000C5424
		// (set) Token: 0x0600248E RID: 9358 RVA: 0x000C7258 File Offset: 0x000C5458
		public unsafe XmlQualifiedName QnNillable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnNillable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnNillable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C35 RID: 3125
		// (get) Token: 0x0600248F RID: 9359 RVA: 0x000C7280 File Offset: 0x000C5480
		// (set) Token: 0x06002490 RID: 9360 RVA: 0x000C72B4 File Offset: 0x000C54B4
		public unsafe XmlQualifiedName QnRef
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnRef);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnRef), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C36 RID: 3126
		// (get) Token: 0x06002491 RID: 9361 RVA: 0x000C72DC File Offset: 0x000C54DC
		// (set) Token: 0x06002492 RID: 9362 RVA: 0x000C7310 File Offset: 0x000C5510
		public unsafe XmlQualifiedName QnBase
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnBase);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnBase), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C37 RID: 3127
		// (get) Token: 0x06002493 RID: 9363 RVA: 0x000C7338 File Offset: 0x000C5538
		// (set) Token: 0x06002494 RID: 9364 RVA: 0x000C736C File Offset: 0x000C556C
		public unsafe XmlQualifiedName QnDerivedBy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnDerivedBy);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnDerivedBy), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C38 RID: 3128
		// (get) Token: 0x06002495 RID: 9365 RVA: 0x000C7394 File Offset: 0x000C5594
		// (set) Token: 0x06002496 RID: 9366 RVA: 0x000C73C8 File Offset: 0x000C55C8
		public unsafe XmlQualifiedName QnNamespace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnNamespace);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnNamespace), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C39 RID: 3129
		// (get) Token: 0x06002497 RID: 9367 RVA: 0x000C73F0 File Offset: 0x000C55F0
		// (set) Token: 0x06002498 RID: 9368 RVA: 0x000C7424 File Offset: 0x000C5624
		public unsafe XmlQualifiedName QnProcessContents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnProcessContents);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnProcessContents), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C3A RID: 3130
		// (get) Token: 0x06002499 RID: 9369 RVA: 0x000C744C File Offset: 0x000C564C
		// (set) Token: 0x0600249A RID: 9370 RVA: 0x000C7480 File Offset: 0x000C5680
		public unsafe XmlQualifiedName QnRefer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnRefer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnRefer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C3B RID: 3131
		// (get) Token: 0x0600249B RID: 9371 RVA: 0x000C74A8 File Offset: 0x000C56A8
		// (set) Token: 0x0600249C RID: 9372 RVA: 0x000C74DC File Offset: 0x000C56DC
		public unsafe XmlQualifiedName QnPublic
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnPublic);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnPublic), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C3C RID: 3132
		// (get) Token: 0x0600249D RID: 9373 RVA: 0x000C7504 File Offset: 0x000C5704
		// (set) Token: 0x0600249E RID: 9374 RVA: 0x000C7538 File Offset: 0x000C5738
		public unsafe XmlQualifiedName QnSystem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnSystem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnSystem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C3D RID: 3133
		// (get) Token: 0x0600249F RID: 9375 RVA: 0x000C7560 File Offset: 0x000C5760
		// (set) Token: 0x060024A0 RID: 9376 RVA: 0x000C7594 File Offset: 0x000C5794
		public unsafe XmlQualifiedName QnSchemaLocation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnSchemaLocation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnSchemaLocation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C3E RID: 3134
		// (get) Token: 0x060024A1 RID: 9377 RVA: 0x000C75BC File Offset: 0x000C57BC
		// (set) Token: 0x060024A2 RID: 9378 RVA: 0x000C75F0 File Offset: 0x000C57F0
		public unsafe XmlQualifiedName QnValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnValue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnValue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C3F RID: 3135
		// (get) Token: 0x060024A3 RID: 9379 RVA: 0x000C7618 File Offset: 0x000C5818
		// (set) Token: 0x060024A4 RID: 9380 RVA: 0x000C764C File Offset: 0x000C584C
		public unsafe XmlQualifiedName QnUse
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnUse);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnUse), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C40 RID: 3136
		// (get) Token: 0x060024A5 RID: 9381 RVA: 0x000C7674 File Offset: 0x000C5874
		// (set) Token: 0x060024A6 RID: 9382 RVA: 0x000C76A8 File Offset: 0x000C58A8
		public unsafe XmlQualifiedName QnForm
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnForm);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnForm), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C41 RID: 3137
		// (get) Token: 0x060024A7 RID: 9383 RVA: 0x000C76D0 File Offset: 0x000C58D0
		// (set) Token: 0x060024A8 RID: 9384 RVA: 0x000C7704 File Offset: 0x000C5904
		public unsafe XmlQualifiedName QnElementFormDefault
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnElementFormDefault);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnElementFormDefault), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C42 RID: 3138
		// (get) Token: 0x060024A9 RID: 9385 RVA: 0x000C772C File Offset: 0x000C592C
		// (set) Token: 0x060024AA RID: 9386 RVA: 0x000C7760 File Offset: 0x000C5960
		public unsafe XmlQualifiedName QnAttributeFormDefault
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnAttributeFormDefault);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnAttributeFormDefault), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C43 RID: 3139
		// (get) Token: 0x060024AB RID: 9387 RVA: 0x000C7788 File Offset: 0x000C5988
		// (set) Token: 0x060024AC RID: 9388 RVA: 0x000C77BC File Offset: 0x000C59BC
		public unsafe XmlQualifiedName QnItemType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnItemType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnItemType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C44 RID: 3140
		// (get) Token: 0x060024AD RID: 9389 RVA: 0x000C77E4 File Offset: 0x000C59E4
		// (set) Token: 0x060024AE RID: 9390 RVA: 0x000C7818 File Offset: 0x000C5A18
		public unsafe XmlQualifiedName QnMemberTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnMemberTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnMemberTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C45 RID: 3141
		// (get) Token: 0x060024AF RID: 9391 RVA: 0x000C7840 File Offset: 0x000C5A40
		// (set) Token: 0x060024B0 RID: 9392 RVA: 0x000C7874 File Offset: 0x000C5A74
		public unsafe XmlQualifiedName QnXPath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXPath);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXPath), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C46 RID: 3142
		// (get) Token: 0x060024B1 RID: 9393 RVA: 0x000C789C File Offset: 0x000C5A9C
		// (set) Token: 0x060024B2 RID: 9394 RVA: 0x000C78D0 File Offset: 0x000C5AD0
		public unsafe XmlQualifiedName QnXsdSchema
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdSchema);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdSchema), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C47 RID: 3143
		// (get) Token: 0x060024B3 RID: 9395 RVA: 0x000C78F8 File Offset: 0x000C5AF8
		// (set) Token: 0x060024B4 RID: 9396 RVA: 0x000C792C File Offset: 0x000C5B2C
		public unsafe XmlQualifiedName QnXsdAnnotation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdAnnotation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdAnnotation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C48 RID: 3144
		// (get) Token: 0x060024B5 RID: 9397 RVA: 0x000C7954 File Offset: 0x000C5B54
		// (set) Token: 0x060024B6 RID: 9398 RVA: 0x000C7988 File Offset: 0x000C5B88
		public unsafe XmlQualifiedName QnXsdInclude
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdInclude);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdInclude), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C49 RID: 3145
		// (get) Token: 0x060024B7 RID: 9399 RVA: 0x000C79B0 File Offset: 0x000C5BB0
		// (set) Token: 0x060024B8 RID: 9400 RVA: 0x000C79E4 File Offset: 0x000C5BE4
		public unsafe XmlQualifiedName QnXsdImport
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdImport);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdImport), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C4A RID: 3146
		// (get) Token: 0x060024B9 RID: 9401 RVA: 0x000C7A0C File Offset: 0x000C5C0C
		// (set) Token: 0x060024BA RID: 9402 RVA: 0x000C7A40 File Offset: 0x000C5C40
		public unsafe XmlQualifiedName QnXsdElement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdElement);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdElement), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C4B RID: 3147
		// (get) Token: 0x060024BB RID: 9403 RVA: 0x000C7A68 File Offset: 0x000C5C68
		// (set) Token: 0x060024BC RID: 9404 RVA: 0x000C7A9C File Offset: 0x000C5C9C
		public unsafe XmlQualifiedName QnXsdAttribute
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdAttribute);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdAttribute), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C4C RID: 3148
		// (get) Token: 0x060024BD RID: 9405 RVA: 0x000C7AC4 File Offset: 0x000C5CC4
		// (set) Token: 0x060024BE RID: 9406 RVA: 0x000C7AF8 File Offset: 0x000C5CF8
		public unsafe XmlQualifiedName QnXsdAttributeGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdAttributeGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdAttributeGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C4D RID: 3149
		// (get) Token: 0x060024BF RID: 9407 RVA: 0x000C7B20 File Offset: 0x000C5D20
		// (set) Token: 0x060024C0 RID: 9408 RVA: 0x000C7B54 File Offset: 0x000C5D54
		public unsafe XmlQualifiedName QnXsdAnyAttribute
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdAnyAttribute);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdAnyAttribute), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C4E RID: 3150
		// (get) Token: 0x060024C1 RID: 9409 RVA: 0x000C7B7C File Offset: 0x000C5D7C
		// (set) Token: 0x060024C2 RID: 9410 RVA: 0x000C7BB0 File Offset: 0x000C5DB0
		public unsafe XmlQualifiedName QnXsdGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C4F RID: 3151
		// (get) Token: 0x060024C3 RID: 9411 RVA: 0x000C7BD8 File Offset: 0x000C5DD8
		// (set) Token: 0x060024C4 RID: 9412 RVA: 0x000C7C0C File Offset: 0x000C5E0C
		public unsafe XmlQualifiedName QnXsdAll
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdAll);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdAll), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C50 RID: 3152
		// (get) Token: 0x060024C5 RID: 9413 RVA: 0x000C7C34 File Offset: 0x000C5E34
		// (set) Token: 0x060024C6 RID: 9414 RVA: 0x000C7C68 File Offset: 0x000C5E68
		public unsafe XmlQualifiedName QnXsdChoice
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdChoice);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdChoice), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C51 RID: 3153
		// (get) Token: 0x060024C7 RID: 9415 RVA: 0x000C7C90 File Offset: 0x000C5E90
		// (set) Token: 0x060024C8 RID: 9416 RVA: 0x000C7CC4 File Offset: 0x000C5EC4
		public unsafe XmlQualifiedName QnXsdSequence
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdSequence);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdSequence), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C52 RID: 3154
		// (get) Token: 0x060024C9 RID: 9417 RVA: 0x000C7CEC File Offset: 0x000C5EEC
		// (set) Token: 0x060024CA RID: 9418 RVA: 0x000C7D20 File Offset: 0x000C5F20
		public unsafe XmlQualifiedName QnXsdAny
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdAny);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdAny), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C53 RID: 3155
		// (get) Token: 0x060024CB RID: 9419 RVA: 0x000C7D48 File Offset: 0x000C5F48
		// (set) Token: 0x060024CC RID: 9420 RVA: 0x000C7D7C File Offset: 0x000C5F7C
		public unsafe XmlQualifiedName QnXsdNotation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdNotation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdNotation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C54 RID: 3156
		// (get) Token: 0x060024CD RID: 9421 RVA: 0x000C7DA4 File Offset: 0x000C5FA4
		// (set) Token: 0x060024CE RID: 9422 RVA: 0x000C7DD8 File Offset: 0x000C5FD8
		public unsafe XmlQualifiedName QnXsdSimpleType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdSimpleType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdSimpleType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C55 RID: 3157
		// (get) Token: 0x060024CF RID: 9423 RVA: 0x000C7E00 File Offset: 0x000C6000
		// (set) Token: 0x060024D0 RID: 9424 RVA: 0x000C7E34 File Offset: 0x000C6034
		public unsafe XmlQualifiedName QnXsdComplexType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdComplexType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdComplexType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C56 RID: 3158
		// (get) Token: 0x060024D1 RID: 9425 RVA: 0x000C7E5C File Offset: 0x000C605C
		// (set) Token: 0x060024D2 RID: 9426 RVA: 0x000C7E90 File Offset: 0x000C6090
		public unsafe XmlQualifiedName QnXsdUnique
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdUnique);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdUnique), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C57 RID: 3159
		// (get) Token: 0x060024D3 RID: 9427 RVA: 0x000C7EB8 File Offset: 0x000C60B8
		// (set) Token: 0x060024D4 RID: 9428 RVA: 0x000C7EEC File Offset: 0x000C60EC
		public unsafe XmlQualifiedName QnXsdKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdKey);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdKey), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C58 RID: 3160
		// (get) Token: 0x060024D5 RID: 9429 RVA: 0x000C7F14 File Offset: 0x000C6114
		// (set) Token: 0x060024D6 RID: 9430 RVA: 0x000C7F48 File Offset: 0x000C6148
		public unsafe XmlQualifiedName QnXsdKeyRef
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdKeyRef);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdKeyRef), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C59 RID: 3161
		// (get) Token: 0x060024D7 RID: 9431 RVA: 0x000C7F70 File Offset: 0x000C6170
		// (set) Token: 0x060024D8 RID: 9432 RVA: 0x000C7FA4 File Offset: 0x000C61A4
		public unsafe XmlQualifiedName QnXsdSelector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdSelector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdSelector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C5A RID: 3162
		// (get) Token: 0x060024D9 RID: 9433 RVA: 0x000C7FCC File Offset: 0x000C61CC
		// (set) Token: 0x060024DA RID: 9434 RVA: 0x000C8000 File Offset: 0x000C6200
		public unsafe XmlQualifiedName QnXsdField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C5B RID: 3163
		// (get) Token: 0x060024DB RID: 9435 RVA: 0x000C8028 File Offset: 0x000C6228
		// (set) Token: 0x060024DC RID: 9436 RVA: 0x000C805C File Offset: 0x000C625C
		public unsafe XmlQualifiedName QnXsdMinExclusive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdMinExclusive);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdMinExclusive), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C5C RID: 3164
		// (get) Token: 0x060024DD RID: 9437 RVA: 0x000C8084 File Offset: 0x000C6284
		// (set) Token: 0x060024DE RID: 9438 RVA: 0x000C80B8 File Offset: 0x000C62B8
		public unsafe XmlQualifiedName QnXsdMinInclusive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdMinInclusive);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdMinInclusive), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C5D RID: 3165
		// (get) Token: 0x060024DF RID: 9439 RVA: 0x000C80E0 File Offset: 0x000C62E0
		// (set) Token: 0x060024E0 RID: 9440 RVA: 0x000C8114 File Offset: 0x000C6314
		public unsafe XmlQualifiedName QnXsdMaxInclusive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdMaxInclusive);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdMaxInclusive), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C5E RID: 3166
		// (get) Token: 0x060024E1 RID: 9441 RVA: 0x000C813C File Offset: 0x000C633C
		// (set) Token: 0x060024E2 RID: 9442 RVA: 0x000C8170 File Offset: 0x000C6370
		public unsafe XmlQualifiedName QnXsdMaxExclusive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdMaxExclusive);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdMaxExclusive), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C5F RID: 3167
		// (get) Token: 0x060024E3 RID: 9443 RVA: 0x000C8198 File Offset: 0x000C6398
		// (set) Token: 0x060024E4 RID: 9444 RVA: 0x000C81CC File Offset: 0x000C63CC
		public unsafe XmlQualifiedName QnXsdTotalDigits
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdTotalDigits);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdTotalDigits), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C60 RID: 3168
		// (get) Token: 0x060024E5 RID: 9445 RVA: 0x000C81F4 File Offset: 0x000C63F4
		// (set) Token: 0x060024E6 RID: 9446 RVA: 0x000C8228 File Offset: 0x000C6428
		public unsafe XmlQualifiedName QnXsdFractionDigits
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdFractionDigits);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdFractionDigits), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C61 RID: 3169
		// (get) Token: 0x060024E7 RID: 9447 RVA: 0x000C8250 File Offset: 0x000C6450
		// (set) Token: 0x060024E8 RID: 9448 RVA: 0x000C8284 File Offset: 0x000C6484
		public unsafe XmlQualifiedName QnXsdLength
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdLength);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdLength), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C62 RID: 3170
		// (get) Token: 0x060024E9 RID: 9449 RVA: 0x000C82AC File Offset: 0x000C64AC
		// (set) Token: 0x060024EA RID: 9450 RVA: 0x000C82E0 File Offset: 0x000C64E0
		public unsafe XmlQualifiedName QnXsdMinLength
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdMinLength);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdMinLength), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C63 RID: 3171
		// (get) Token: 0x060024EB RID: 9451 RVA: 0x000C8308 File Offset: 0x000C6508
		// (set) Token: 0x060024EC RID: 9452 RVA: 0x000C833C File Offset: 0x000C653C
		public unsafe XmlQualifiedName QnXsdMaxLength
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdMaxLength);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdMaxLength), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C64 RID: 3172
		// (get) Token: 0x060024ED RID: 9453 RVA: 0x000C8364 File Offset: 0x000C6564
		// (set) Token: 0x060024EE RID: 9454 RVA: 0x000C8398 File Offset: 0x000C6598
		public unsafe XmlQualifiedName QnXsdEnumeration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdEnumeration);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdEnumeration), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C65 RID: 3173
		// (get) Token: 0x060024EF RID: 9455 RVA: 0x000C83C0 File Offset: 0x000C65C0
		// (set) Token: 0x060024F0 RID: 9456 RVA: 0x000C83F4 File Offset: 0x000C65F4
		public unsafe XmlQualifiedName QnXsdPattern
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdPattern);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdPattern), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C66 RID: 3174
		// (get) Token: 0x060024F1 RID: 9457 RVA: 0x000C841C File Offset: 0x000C661C
		// (set) Token: 0x060024F2 RID: 9458 RVA: 0x000C8450 File Offset: 0x000C6650
		public unsafe XmlQualifiedName QnXsdDocumentation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdDocumentation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdDocumentation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C67 RID: 3175
		// (get) Token: 0x060024F3 RID: 9459 RVA: 0x000C8478 File Offset: 0x000C6678
		// (set) Token: 0x060024F4 RID: 9460 RVA: 0x000C84AC File Offset: 0x000C66AC
		public unsafe XmlQualifiedName QnXsdAppinfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdAppinfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdAppinfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C68 RID: 3176
		// (get) Token: 0x060024F5 RID: 9461 RVA: 0x000C84D4 File Offset: 0x000C66D4
		// (set) Token: 0x060024F6 RID: 9462 RVA: 0x000C8508 File Offset: 0x000C6708
		public unsafe XmlQualifiedName QnSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C69 RID: 3177
		// (get) Token: 0x060024F7 RID: 9463 RVA: 0x000C8530 File Offset: 0x000C6730
		// (set) Token: 0x060024F8 RID: 9464 RVA: 0x000C8564 File Offset: 0x000C6764
		public unsafe XmlQualifiedName QnXsdComplexContent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdComplexContent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdComplexContent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C6A RID: 3178
		// (get) Token: 0x060024F9 RID: 9465 RVA: 0x000C858C File Offset: 0x000C678C
		// (set) Token: 0x060024FA RID: 9466 RVA: 0x000C85C0 File Offset: 0x000C67C0
		public unsafe XmlQualifiedName QnXsdSimpleContent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdSimpleContent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdSimpleContent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C6B RID: 3179
		// (get) Token: 0x060024FB RID: 9467 RVA: 0x000C85E8 File Offset: 0x000C67E8
		// (set) Token: 0x060024FC RID: 9468 RVA: 0x000C861C File Offset: 0x000C681C
		public unsafe XmlQualifiedName QnXsdRestriction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdRestriction);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdRestriction), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C6C RID: 3180
		// (get) Token: 0x060024FD RID: 9469 RVA: 0x000C8644 File Offset: 0x000C6844
		// (set) Token: 0x060024FE RID: 9470 RVA: 0x000C8678 File Offset: 0x000C6878
		public unsafe XmlQualifiedName QnXsdExtension
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdExtension);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdExtension), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C6D RID: 3181
		// (get) Token: 0x060024FF RID: 9471 RVA: 0x000C86A0 File Offset: 0x000C68A0
		// (set) Token: 0x06002500 RID: 9472 RVA: 0x000C86D4 File Offset: 0x000C68D4
		public unsafe XmlQualifiedName QnXsdUnion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdUnion);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdUnion), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C6E RID: 3182
		// (get) Token: 0x06002501 RID: 9473 RVA: 0x000C86FC File Offset: 0x000C68FC
		// (set) Token: 0x06002502 RID: 9474 RVA: 0x000C8730 File Offset: 0x000C6930
		public unsafe XmlQualifiedName QnXsdList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C6F RID: 3183
		// (get) Token: 0x06002503 RID: 9475 RVA: 0x000C8758 File Offset: 0x000C6958
		// (set) Token: 0x06002504 RID: 9476 RVA: 0x000C878C File Offset: 0x000C698C
		public unsafe XmlQualifiedName QnXsdWhiteSpace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdWhiteSpace);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdWhiteSpace), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C70 RID: 3184
		// (get) Token: 0x06002505 RID: 9477 RVA: 0x000C87B4 File Offset: 0x000C69B4
		// (set) Token: 0x06002506 RID: 9478 RVA: 0x000C87E8 File Offset: 0x000C69E8
		public unsafe XmlQualifiedName QnXsdRedefine
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdRedefine);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdRedefine), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C71 RID: 3185
		// (get) Token: 0x06002507 RID: 9479 RVA: 0x000C8810 File Offset: 0x000C6A10
		// (set) Token: 0x06002508 RID: 9480 RVA: 0x000C8844 File Offset: 0x000C6A44
		public unsafe XmlQualifiedName QnXsdAnyType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdAnyType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_QnXsdAnyType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C72 RID: 3186
		// (get) Token: 0x06002509 RID: 9481 RVA: 0x000C886C File Offset: 0x000C6A6C
		// (set) Token: 0x0600250A RID: 9482 RVA: 0x000C88A0 File Offset: 0x000C6AA0
		public unsafe Il2CppReferenceArray<XmlQualifiedName> TokenToQName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_TokenToQName);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XmlQualifiedName>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaNames.NativeFieldInfoPtr_TokenToQName), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001C33 RID: 7219
		private static readonly IntPtr NativeFieldInfoPtr_nameTable;

		// Token: 0x04001C34 RID: 7220
		private static readonly IntPtr NativeFieldInfoPtr_NsDataType;

		// Token: 0x04001C35 RID: 7221
		private static readonly IntPtr NativeFieldInfoPtr_NsDataTypeAlias;

		// Token: 0x04001C36 RID: 7222
		private static readonly IntPtr NativeFieldInfoPtr_NsDataTypeOld;

		// Token: 0x04001C37 RID: 7223
		private static readonly IntPtr NativeFieldInfoPtr_NsXml;

		// Token: 0x04001C38 RID: 7224
		private static readonly IntPtr NativeFieldInfoPtr_NsXmlNs;

		// Token: 0x04001C39 RID: 7225
		private static readonly IntPtr NativeFieldInfoPtr_NsXdr;

		// Token: 0x04001C3A RID: 7226
		private static readonly IntPtr NativeFieldInfoPtr_NsXdrAlias;

		// Token: 0x04001C3B RID: 7227
		private static readonly IntPtr NativeFieldInfoPtr_NsXs;

		// Token: 0x04001C3C RID: 7228
		private static readonly IntPtr NativeFieldInfoPtr_NsXsi;

		// Token: 0x04001C3D RID: 7229
		private static readonly IntPtr NativeFieldInfoPtr_XsiType;

		// Token: 0x04001C3E RID: 7230
		private static readonly IntPtr NativeFieldInfoPtr_XsiNil;

		// Token: 0x04001C3F RID: 7231
		private static readonly IntPtr NativeFieldInfoPtr_XsiSchemaLocation;

		// Token: 0x04001C40 RID: 7232
		private static readonly IntPtr NativeFieldInfoPtr_XsiNoNamespaceSchemaLocation;

		// Token: 0x04001C41 RID: 7233
		private static readonly IntPtr NativeFieldInfoPtr_XsdSchema;

		// Token: 0x04001C42 RID: 7234
		private static readonly IntPtr NativeFieldInfoPtr_XdrSchema;

		// Token: 0x04001C43 RID: 7235
		private static readonly IntPtr NativeFieldInfoPtr_QnPCData;

		// Token: 0x04001C44 RID: 7236
		private static readonly IntPtr NativeFieldInfoPtr_QnXml;

		// Token: 0x04001C45 RID: 7237
		private static readonly IntPtr NativeFieldInfoPtr_QnXmlNs;

		// Token: 0x04001C46 RID: 7238
		private static readonly IntPtr NativeFieldInfoPtr_QnDtDt;

		// Token: 0x04001C47 RID: 7239
		private static readonly IntPtr NativeFieldInfoPtr_QnXmlLang;

		// Token: 0x04001C48 RID: 7240
		private static readonly IntPtr NativeFieldInfoPtr_QnName;

		// Token: 0x04001C49 RID: 7241
		private static readonly IntPtr NativeFieldInfoPtr_QnType;

		// Token: 0x04001C4A RID: 7242
		private static readonly IntPtr NativeFieldInfoPtr_QnMaxOccurs;

		// Token: 0x04001C4B RID: 7243
		private static readonly IntPtr NativeFieldInfoPtr_QnMinOccurs;

		// Token: 0x04001C4C RID: 7244
		private static readonly IntPtr NativeFieldInfoPtr_QnInfinite;

		// Token: 0x04001C4D RID: 7245
		private static readonly IntPtr NativeFieldInfoPtr_QnModel;

		// Token: 0x04001C4E RID: 7246
		private static readonly IntPtr NativeFieldInfoPtr_QnOpen;

		// Token: 0x04001C4F RID: 7247
		private static readonly IntPtr NativeFieldInfoPtr_QnClosed;

		// Token: 0x04001C50 RID: 7248
		private static readonly IntPtr NativeFieldInfoPtr_QnContent;

		// Token: 0x04001C51 RID: 7249
		private static readonly IntPtr NativeFieldInfoPtr_QnMixed;

		// Token: 0x04001C52 RID: 7250
		private static readonly IntPtr NativeFieldInfoPtr_QnEmpty;

		// Token: 0x04001C53 RID: 7251
		private static readonly IntPtr NativeFieldInfoPtr_QnEltOnly;

		// Token: 0x04001C54 RID: 7252
		private static readonly IntPtr NativeFieldInfoPtr_QnTextOnly;

		// Token: 0x04001C55 RID: 7253
		private static readonly IntPtr NativeFieldInfoPtr_QnOrder;

		// Token: 0x04001C56 RID: 7254
		private static readonly IntPtr NativeFieldInfoPtr_QnSeq;

		// Token: 0x04001C57 RID: 7255
		private static readonly IntPtr NativeFieldInfoPtr_QnOne;

		// Token: 0x04001C58 RID: 7256
		private static readonly IntPtr NativeFieldInfoPtr_QnMany;

		// Token: 0x04001C59 RID: 7257
		private static readonly IntPtr NativeFieldInfoPtr_QnRequired;

		// Token: 0x04001C5A RID: 7258
		private static readonly IntPtr NativeFieldInfoPtr_QnYes;

		// Token: 0x04001C5B RID: 7259
		private static readonly IntPtr NativeFieldInfoPtr_QnNo;

		// Token: 0x04001C5C RID: 7260
		private static readonly IntPtr NativeFieldInfoPtr_QnString;

		// Token: 0x04001C5D RID: 7261
		private static readonly IntPtr NativeFieldInfoPtr_QnID;

		// Token: 0x04001C5E RID: 7262
		private static readonly IntPtr NativeFieldInfoPtr_QnIDRef;

		// Token: 0x04001C5F RID: 7263
		private static readonly IntPtr NativeFieldInfoPtr_QnIDRefs;

		// Token: 0x04001C60 RID: 7264
		private static readonly IntPtr NativeFieldInfoPtr_QnEntity;

		// Token: 0x04001C61 RID: 7265
		private static readonly IntPtr NativeFieldInfoPtr_QnEntities;

		// Token: 0x04001C62 RID: 7266
		private static readonly IntPtr NativeFieldInfoPtr_QnNmToken;

		// Token: 0x04001C63 RID: 7267
		private static readonly IntPtr NativeFieldInfoPtr_QnNmTokens;

		// Token: 0x04001C64 RID: 7268
		private static readonly IntPtr NativeFieldInfoPtr_QnEnumeration;

		// Token: 0x04001C65 RID: 7269
		private static readonly IntPtr NativeFieldInfoPtr_QnDefault;

		// Token: 0x04001C66 RID: 7270
		private static readonly IntPtr NativeFieldInfoPtr_QnXdrSchema;

		// Token: 0x04001C67 RID: 7271
		private static readonly IntPtr NativeFieldInfoPtr_QnXdrElementType;

		// Token: 0x04001C68 RID: 7272
		private static readonly IntPtr NativeFieldInfoPtr_QnXdrElement;

		// Token: 0x04001C69 RID: 7273
		private static readonly IntPtr NativeFieldInfoPtr_QnXdrGroup;

		// Token: 0x04001C6A RID: 7274
		private static readonly IntPtr NativeFieldInfoPtr_QnXdrAttributeType;

		// Token: 0x04001C6B RID: 7275
		private static readonly IntPtr NativeFieldInfoPtr_QnXdrAttribute;

		// Token: 0x04001C6C RID: 7276
		private static readonly IntPtr NativeFieldInfoPtr_QnXdrDataType;

		// Token: 0x04001C6D RID: 7277
		private static readonly IntPtr NativeFieldInfoPtr_QnXdrDescription;

		// Token: 0x04001C6E RID: 7278
		private static readonly IntPtr NativeFieldInfoPtr_QnXdrExtends;

		// Token: 0x04001C6F RID: 7279
		private static readonly IntPtr NativeFieldInfoPtr_QnXdrAliasSchema;

		// Token: 0x04001C70 RID: 7280
		private static readonly IntPtr NativeFieldInfoPtr_QnDtType;

		// Token: 0x04001C71 RID: 7281
		private static readonly IntPtr NativeFieldInfoPtr_QnDtValues;

		// Token: 0x04001C72 RID: 7282
		private static readonly IntPtr NativeFieldInfoPtr_QnDtMaxLength;

		// Token: 0x04001C73 RID: 7283
		private static readonly IntPtr NativeFieldInfoPtr_QnDtMinLength;

		// Token: 0x04001C74 RID: 7284
		private static readonly IntPtr NativeFieldInfoPtr_QnDtMax;

		// Token: 0x04001C75 RID: 7285
		private static readonly IntPtr NativeFieldInfoPtr_QnDtMin;

		// Token: 0x04001C76 RID: 7286
		private static readonly IntPtr NativeFieldInfoPtr_QnDtMinExclusive;

		// Token: 0x04001C77 RID: 7287
		private static readonly IntPtr NativeFieldInfoPtr_QnDtMaxExclusive;

		// Token: 0x04001C78 RID: 7288
		private static readonly IntPtr NativeFieldInfoPtr_QnTargetNamespace;

		// Token: 0x04001C79 RID: 7289
		private static readonly IntPtr NativeFieldInfoPtr_QnVersion;

		// Token: 0x04001C7A RID: 7290
		private static readonly IntPtr NativeFieldInfoPtr_QnFinalDefault;

		// Token: 0x04001C7B RID: 7291
		private static readonly IntPtr NativeFieldInfoPtr_QnBlockDefault;

		// Token: 0x04001C7C RID: 7292
		private static readonly IntPtr NativeFieldInfoPtr_QnFixed;

		// Token: 0x04001C7D RID: 7293
		private static readonly IntPtr NativeFieldInfoPtr_QnAbstract;

		// Token: 0x04001C7E RID: 7294
		private static readonly IntPtr NativeFieldInfoPtr_QnBlock;

		// Token: 0x04001C7F RID: 7295
		private static readonly IntPtr NativeFieldInfoPtr_QnSubstitutionGroup;

		// Token: 0x04001C80 RID: 7296
		private static readonly IntPtr NativeFieldInfoPtr_QnFinal;

		// Token: 0x04001C81 RID: 7297
		private static readonly IntPtr NativeFieldInfoPtr_QnNillable;

		// Token: 0x04001C82 RID: 7298
		private static readonly IntPtr NativeFieldInfoPtr_QnRef;

		// Token: 0x04001C83 RID: 7299
		private static readonly IntPtr NativeFieldInfoPtr_QnBase;

		// Token: 0x04001C84 RID: 7300
		private static readonly IntPtr NativeFieldInfoPtr_QnDerivedBy;

		// Token: 0x04001C85 RID: 7301
		private static readonly IntPtr NativeFieldInfoPtr_QnNamespace;

		// Token: 0x04001C86 RID: 7302
		private static readonly IntPtr NativeFieldInfoPtr_QnProcessContents;

		// Token: 0x04001C87 RID: 7303
		private static readonly IntPtr NativeFieldInfoPtr_QnRefer;

		// Token: 0x04001C88 RID: 7304
		private static readonly IntPtr NativeFieldInfoPtr_QnPublic;

		// Token: 0x04001C89 RID: 7305
		private static readonly IntPtr NativeFieldInfoPtr_QnSystem;

		// Token: 0x04001C8A RID: 7306
		private static readonly IntPtr NativeFieldInfoPtr_QnSchemaLocation;

		// Token: 0x04001C8B RID: 7307
		private static readonly IntPtr NativeFieldInfoPtr_QnValue;

		// Token: 0x04001C8C RID: 7308
		private static readonly IntPtr NativeFieldInfoPtr_QnUse;

		// Token: 0x04001C8D RID: 7309
		private static readonly IntPtr NativeFieldInfoPtr_QnForm;

		// Token: 0x04001C8E RID: 7310
		private static readonly IntPtr NativeFieldInfoPtr_QnElementFormDefault;

		// Token: 0x04001C8F RID: 7311
		private static readonly IntPtr NativeFieldInfoPtr_QnAttributeFormDefault;

		// Token: 0x04001C90 RID: 7312
		private static readonly IntPtr NativeFieldInfoPtr_QnItemType;

		// Token: 0x04001C91 RID: 7313
		private static readonly IntPtr NativeFieldInfoPtr_QnMemberTypes;

		// Token: 0x04001C92 RID: 7314
		private static readonly IntPtr NativeFieldInfoPtr_QnXPath;

		// Token: 0x04001C93 RID: 7315
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdSchema;

		// Token: 0x04001C94 RID: 7316
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdAnnotation;

		// Token: 0x04001C95 RID: 7317
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdInclude;

		// Token: 0x04001C96 RID: 7318
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdImport;

		// Token: 0x04001C97 RID: 7319
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdElement;

		// Token: 0x04001C98 RID: 7320
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdAttribute;

		// Token: 0x04001C99 RID: 7321
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdAttributeGroup;

		// Token: 0x04001C9A RID: 7322
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdAnyAttribute;

		// Token: 0x04001C9B RID: 7323
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdGroup;

		// Token: 0x04001C9C RID: 7324
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdAll;

		// Token: 0x04001C9D RID: 7325
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdChoice;

		// Token: 0x04001C9E RID: 7326
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdSequence;

		// Token: 0x04001C9F RID: 7327
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdAny;

		// Token: 0x04001CA0 RID: 7328
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdNotation;

		// Token: 0x04001CA1 RID: 7329
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdSimpleType;

		// Token: 0x04001CA2 RID: 7330
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdComplexType;

		// Token: 0x04001CA3 RID: 7331
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdUnique;

		// Token: 0x04001CA4 RID: 7332
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdKey;

		// Token: 0x04001CA5 RID: 7333
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdKeyRef;

		// Token: 0x04001CA6 RID: 7334
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdSelector;

		// Token: 0x04001CA7 RID: 7335
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdField;

		// Token: 0x04001CA8 RID: 7336
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdMinExclusive;

		// Token: 0x04001CA9 RID: 7337
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdMinInclusive;

		// Token: 0x04001CAA RID: 7338
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdMaxInclusive;

		// Token: 0x04001CAB RID: 7339
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdMaxExclusive;

		// Token: 0x04001CAC RID: 7340
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdTotalDigits;

		// Token: 0x04001CAD RID: 7341
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdFractionDigits;

		// Token: 0x04001CAE RID: 7342
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdLength;

		// Token: 0x04001CAF RID: 7343
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdMinLength;

		// Token: 0x04001CB0 RID: 7344
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdMaxLength;

		// Token: 0x04001CB1 RID: 7345
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdEnumeration;

		// Token: 0x04001CB2 RID: 7346
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdPattern;

		// Token: 0x04001CB3 RID: 7347
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdDocumentation;

		// Token: 0x04001CB4 RID: 7348
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdAppinfo;

		// Token: 0x04001CB5 RID: 7349
		private static readonly IntPtr NativeFieldInfoPtr_QnSource;

		// Token: 0x04001CB6 RID: 7350
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdComplexContent;

		// Token: 0x04001CB7 RID: 7351
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdSimpleContent;

		// Token: 0x04001CB8 RID: 7352
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdRestriction;

		// Token: 0x04001CB9 RID: 7353
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdExtension;

		// Token: 0x04001CBA RID: 7354
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdUnion;

		// Token: 0x04001CBB RID: 7355
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdList;

		// Token: 0x04001CBC RID: 7356
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdWhiteSpace;

		// Token: 0x04001CBD RID: 7357
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdRedefine;

		// Token: 0x04001CBE RID: 7358
		private static readonly IntPtr NativeFieldInfoPtr_QnXsdAnyType;

		// Token: 0x04001CBF RID: 7359
		private static readonly IntPtr NativeFieldInfoPtr_TokenToQName;

		// Token: 0x04001CC0 RID: 7360
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XmlNameTable_0;

		// Token: 0x04001CC1 RID: 7361
		private static readonly IntPtr NativeMethodInfoPtr_CreateTokenToQNameTable_Public_Void_0;

		// Token: 0x04001CC2 RID: 7362
		private static readonly IntPtr NativeMethodInfoPtr_SchemaTypeFromRoot_Public_SchemaType_String_String_0;

		// Token: 0x04001CC3 RID: 7363
		private static readonly IntPtr NativeMethodInfoPtr_IsXSDRoot_Public_Boolean_String_String_0;

		// Token: 0x04001CC4 RID: 7364
		private static readonly IntPtr NativeMethodInfoPtr_IsXDRRoot_Public_Boolean_String_String_0;

		// Token: 0x020001E2 RID: 482
		public enum Token
		{
			// Token: 0x04001CC6 RID: 7366
			Empty,
			// Token: 0x04001CC7 RID: 7367
			SchemaName,
			// Token: 0x04001CC8 RID: 7368
			SchemaType,
			// Token: 0x04001CC9 RID: 7369
			SchemaMaxOccurs,
			// Token: 0x04001CCA RID: 7370
			SchemaMinOccurs,
			// Token: 0x04001CCB RID: 7371
			SchemaInfinite,
			// Token: 0x04001CCC RID: 7372
			SchemaModel,
			// Token: 0x04001CCD RID: 7373
			SchemaOpen,
			// Token: 0x04001CCE RID: 7374
			SchemaClosed,
			// Token: 0x04001CCF RID: 7375
			SchemaContent,
			// Token: 0x04001CD0 RID: 7376
			SchemaMixed,
			// Token: 0x04001CD1 RID: 7377
			SchemaEmpty,
			// Token: 0x04001CD2 RID: 7378
			SchemaElementOnly,
			// Token: 0x04001CD3 RID: 7379
			SchemaTextOnly,
			// Token: 0x04001CD4 RID: 7380
			SchemaOrder,
			// Token: 0x04001CD5 RID: 7381
			SchemaSeq,
			// Token: 0x04001CD6 RID: 7382
			SchemaOne,
			// Token: 0x04001CD7 RID: 7383
			SchemaMany,
			// Token: 0x04001CD8 RID: 7384
			SchemaRequired,
			// Token: 0x04001CD9 RID: 7385
			SchemaYes,
			// Token: 0x04001CDA RID: 7386
			SchemaNo,
			// Token: 0x04001CDB RID: 7387
			SchemaString,
			// Token: 0x04001CDC RID: 7388
			SchemaId,
			// Token: 0x04001CDD RID: 7389
			SchemaIdref,
			// Token: 0x04001CDE RID: 7390
			SchemaIdrefs,
			// Token: 0x04001CDF RID: 7391
			SchemaEntity,
			// Token: 0x04001CE0 RID: 7392
			SchemaEntities,
			// Token: 0x04001CE1 RID: 7393
			SchemaNmtoken,
			// Token: 0x04001CE2 RID: 7394
			SchemaNmtokens,
			// Token: 0x04001CE3 RID: 7395
			SchemaEnumeration,
			// Token: 0x04001CE4 RID: 7396
			SchemaDefault,
			// Token: 0x04001CE5 RID: 7397
			XdrRoot,
			// Token: 0x04001CE6 RID: 7398
			XdrElementType,
			// Token: 0x04001CE7 RID: 7399
			XdrElement,
			// Token: 0x04001CE8 RID: 7400
			XdrGroup,
			// Token: 0x04001CE9 RID: 7401
			XdrAttributeType,
			// Token: 0x04001CEA RID: 7402
			XdrAttribute,
			// Token: 0x04001CEB RID: 7403
			XdrDatatype,
			// Token: 0x04001CEC RID: 7404
			XdrDescription,
			// Token: 0x04001CED RID: 7405
			XdrExtends,
			// Token: 0x04001CEE RID: 7406
			SchemaXdrRootAlias,
			// Token: 0x04001CEF RID: 7407
			SchemaDtType,
			// Token: 0x04001CF0 RID: 7408
			SchemaDtValues,
			// Token: 0x04001CF1 RID: 7409
			SchemaDtMaxLength,
			// Token: 0x04001CF2 RID: 7410
			SchemaDtMinLength,
			// Token: 0x04001CF3 RID: 7411
			SchemaDtMax,
			// Token: 0x04001CF4 RID: 7412
			SchemaDtMin,
			// Token: 0x04001CF5 RID: 7413
			SchemaDtMinExclusive,
			// Token: 0x04001CF6 RID: 7414
			SchemaDtMaxExclusive,
			// Token: 0x04001CF7 RID: 7415
			SchemaTargetNamespace,
			// Token: 0x04001CF8 RID: 7416
			SchemaVersion,
			// Token: 0x04001CF9 RID: 7417
			SchemaFinalDefault,
			// Token: 0x04001CFA RID: 7418
			SchemaBlockDefault,
			// Token: 0x04001CFB RID: 7419
			SchemaFixed,
			// Token: 0x04001CFC RID: 7420
			SchemaAbstract,
			// Token: 0x04001CFD RID: 7421
			SchemaBlock,
			// Token: 0x04001CFE RID: 7422
			SchemaSubstitutionGroup,
			// Token: 0x04001CFF RID: 7423
			SchemaFinal,
			// Token: 0x04001D00 RID: 7424
			SchemaNillable,
			// Token: 0x04001D01 RID: 7425
			SchemaRef,
			// Token: 0x04001D02 RID: 7426
			SchemaBase,
			// Token: 0x04001D03 RID: 7427
			SchemaDerivedBy,
			// Token: 0x04001D04 RID: 7428
			SchemaNamespace,
			// Token: 0x04001D05 RID: 7429
			SchemaProcessContents,
			// Token: 0x04001D06 RID: 7430
			SchemaRefer,
			// Token: 0x04001D07 RID: 7431
			SchemaPublic,
			// Token: 0x04001D08 RID: 7432
			SchemaSystem,
			// Token: 0x04001D09 RID: 7433
			SchemaSchemaLocation,
			// Token: 0x04001D0A RID: 7434
			SchemaValue,
			// Token: 0x04001D0B RID: 7435
			SchemaSource,
			// Token: 0x04001D0C RID: 7436
			SchemaAttributeFormDefault,
			// Token: 0x04001D0D RID: 7437
			SchemaElementFormDefault,
			// Token: 0x04001D0E RID: 7438
			SchemaUse,
			// Token: 0x04001D0F RID: 7439
			SchemaForm,
			// Token: 0x04001D10 RID: 7440
			XsdSchema,
			// Token: 0x04001D11 RID: 7441
			XsdAnnotation,
			// Token: 0x04001D12 RID: 7442
			XsdInclude,
			// Token: 0x04001D13 RID: 7443
			XsdImport,
			// Token: 0x04001D14 RID: 7444
			XsdElement,
			// Token: 0x04001D15 RID: 7445
			XsdAttribute,
			// Token: 0x04001D16 RID: 7446
			xsdAttributeGroup,
			// Token: 0x04001D17 RID: 7447
			XsdAnyAttribute,
			// Token: 0x04001D18 RID: 7448
			XsdGroup,
			// Token: 0x04001D19 RID: 7449
			XsdAll,
			// Token: 0x04001D1A RID: 7450
			XsdChoice,
			// Token: 0x04001D1B RID: 7451
			XsdSequence,
			// Token: 0x04001D1C RID: 7452
			XsdAny,
			// Token: 0x04001D1D RID: 7453
			XsdNotation,
			// Token: 0x04001D1E RID: 7454
			XsdSimpleType,
			// Token: 0x04001D1F RID: 7455
			XsdComplexType,
			// Token: 0x04001D20 RID: 7456
			XsdUnique,
			// Token: 0x04001D21 RID: 7457
			XsdKey,
			// Token: 0x04001D22 RID: 7458
			XsdKeyref,
			// Token: 0x04001D23 RID: 7459
			XsdSelector,
			// Token: 0x04001D24 RID: 7460
			XsdField,
			// Token: 0x04001D25 RID: 7461
			XsdMinExclusive,
			// Token: 0x04001D26 RID: 7462
			XsdMinInclusive,
			// Token: 0x04001D27 RID: 7463
			XsdMaxExclusive,
			// Token: 0x04001D28 RID: 7464
			XsdMaxInclusive,
			// Token: 0x04001D29 RID: 7465
			XsdTotalDigits,
			// Token: 0x04001D2A RID: 7466
			XsdFractionDigits,
			// Token: 0x04001D2B RID: 7467
			XsdLength,
			// Token: 0x04001D2C RID: 7468
			XsdMinLength,
			// Token: 0x04001D2D RID: 7469
			XsdMaxLength,
			// Token: 0x04001D2E RID: 7470
			XsdEnumeration,
			// Token: 0x04001D2F RID: 7471
			XsdPattern,
			// Token: 0x04001D30 RID: 7472
			XsdDocumentation,
			// Token: 0x04001D31 RID: 7473
			XsdAppInfo,
			// Token: 0x04001D32 RID: 7474
			XsdComplexContent,
			// Token: 0x04001D33 RID: 7475
			XsdComplexContentExtension,
			// Token: 0x04001D34 RID: 7476
			XsdComplexContentRestriction,
			// Token: 0x04001D35 RID: 7477
			XsdSimpleContent,
			// Token: 0x04001D36 RID: 7478
			XsdSimpleContentExtension,
			// Token: 0x04001D37 RID: 7479
			XsdSimpleContentRestriction,
			// Token: 0x04001D38 RID: 7480
			XsdSimpleTypeList,
			// Token: 0x04001D39 RID: 7481
			XsdSimpleTypeRestriction,
			// Token: 0x04001D3A RID: 7482
			XsdSimpleTypeUnion,
			// Token: 0x04001D3B RID: 7483
			XsdWhitespace,
			// Token: 0x04001D3C RID: 7484
			XsdRedefine,
			// Token: 0x04001D3D RID: 7485
			SchemaItemType,
			// Token: 0x04001D3E RID: 7486
			SchemaMemberTypes,
			// Token: 0x04001D3F RID: 7487
			SchemaXPath,
			// Token: 0x04001D40 RID: 7488
			XmlLang
		}
	}
}
