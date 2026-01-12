using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000265 RID: 613
	public sealed class XsdBuilder : SchemaBuilder
	{
		// Token: 0x06002F47 RID: 12103 RVA: 0x000FFA10 File Offset: 0x000FDC10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556198, XrefRangeEnd = 556238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XsdBuilder(XmlReader reader, XmlNamespaceManager curmgr, XmlSchema schema, XmlNameTable nameTable, SchemaNames schemaNames, ValidationEventHandler eventhandler)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(curmgr);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schema);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nameTable);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schemaNames);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventhandler);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr__ctor_Internal_Void_XmlReader_XmlNamespaceManager_XmlSchema_XmlNameTable_SchemaNames_ValidationEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F48 RID: 12104 RVA: 0x000FFAEC File Offset: 0x000FDCEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556238, XrefRangeEnd = 556246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool ProcessElement(string prefix, string name, string ns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_ProcessElement_Internal_Virtual_Boolean_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002F49 RID: 12105 RVA: 0x000FFB84 File Offset: 0x000FDD84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556246, XrefRangeEnd = 556265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ProcessAttribute(string prefix, string name, string ns, string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_ProcessAttribute_Internal_Virtual_Void_String_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F4A RID: 12106 RVA: 0x000FFC28 File Offset: 0x000FDE28
		[CallerCount(0)]
		public unsafe override bool IsContentParsed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_IsContentParsed_Internal_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002F4B RID: 12107 RVA: 0x000FFC78 File Offset: 0x000FDE78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556265, XrefRangeEnd = 556266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ProcessMarkup(Il2CppReferenceArray<XmlNode> markup)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(markup);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_ProcessMarkup_Internal_Virtual_Void_Il2CppReferenceArray_1_XmlNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002F4C RID: 12108 RVA: 0x000FFCD4 File Offset: 0x000FDED4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556266, XrefRangeEnd = 556269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ProcessCData(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_ProcessCData_Internal_Virtual_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002F4D RID: 12109 RVA: 0x000FFD30 File Offset: 0x000FDF30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556269, XrefRangeEnd = 556281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void StartChildren()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_StartChildren_Internal_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F4E RID: 12110 RVA: 0x000FFD74 File Offset: 0x000FDF74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556281, XrefRangeEnd = 556288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void EndChildren()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_EndChildren_Internal_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F4F RID: 12111 RVA: 0x000FFDB8 File Offset: 0x000FDFB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556288, XrefRangeEnd = 556323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_Push_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F50 RID: 12112 RVA: 0x000FFDFC File Offset: 0x000FDFFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556323, XrefRangeEnd = 556330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_Pop_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001017 RID: 4119
		// (get) Token: 0x06002F51 RID: 12113 RVA: 0x000FFE40 File Offset: 0x000FE040
		public unsafe SchemaNames.Token CurrentElement
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_get_CurrentElement_Private_get_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001018 RID: 4120
		// (get) Token: 0x06002F52 RID: 12114 RVA: 0x000FFE90 File Offset: 0x000FE090
		public unsafe SchemaNames.Token ParentElement
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 556333, RefRangeEnd = 556345, XrefRangeStart = 556330, XrefRangeEnd = 556333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_get_ParentElement_Private_get_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001019 RID: 4121
		// (get) Token: 0x06002F53 RID: 12115 RVA: 0x000FFEE0 File Offset: 0x000FE0E0
		public unsafe XmlSchemaObject ParentContainer
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 556347, RefRangeEnd = 556349, XrefRangeStart = 556345, XrefRangeEnd = 556347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_get_ParentContainer_Private_get_XmlSchemaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaObject>(intPtr3) : null;
			}
		}

		// Token: 0x06002F54 RID: 12116 RVA: 0x000FFF38 File Offset: 0x000FE138
		[CallerCount(0)]
		public unsafe XmlSchemaObject GetContainer(XsdBuilder.State state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_GetContainer_Private_XmlSchemaObject_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaObject>(intPtr3) : null;
			}
		}

		// Token: 0x06002F55 RID: 12117 RVA: 0x000FFFA0 File Offset: 0x000FE1A0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 556509, RefRangeEnd = 556511, XrefRangeStart = 556349, XrefRangeEnd = 556509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetContainer(XsdBuilder.State state, Object container)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref state;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(container);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_SetContainer_Private_Void_State_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F56 RID: 12118 RVA: 0x0010000C File Offset: 0x000FE20C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556511, XrefRangeEnd = 556512, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildAnnotated_Id(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildAnnotated_Id_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F57 RID: 12119 RVA: 0x00100070 File Offset: 0x000FE270
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556512, XrefRangeEnd = 556519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildSchema_AttributeFormDefault(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildSchema_AttributeFormDefault_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F58 RID: 12120 RVA: 0x001000D4 File Offset: 0x000FE2D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556519, XrefRangeEnd = 556526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildSchema_ElementFormDefault(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildSchema_ElementFormDefault_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F59 RID: 12121 RVA: 0x00100138 File Offset: 0x000FE338
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556526, XrefRangeEnd = 556528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildSchema_TargetNamespace(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildSchema_TargetNamespace_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F5A RID: 12122 RVA: 0x0010019C File Offset: 0x000FE39C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556528, XrefRangeEnd = 556530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildSchema_Version(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildSchema_Version_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F5B RID: 12123 RVA: 0x00100200 File Offset: 0x000FE400
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556530, XrefRangeEnd = 556533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildSchema_FinalDefault(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildSchema_FinalDefault_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F5C RID: 12124 RVA: 0x00100264 File Offset: 0x000FE464
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556533, XrefRangeEnd = 556536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildSchema_BlockDefault(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildSchema_BlockDefault_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F5D RID: 12125 RVA: 0x001002C8 File Offset: 0x000FE4C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556536, XrefRangeEnd = 556538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitSchema(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_InitSchema_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F5E RID: 12126 RVA: 0x0010032C File Offset: 0x000FE52C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556538, XrefRangeEnd = 556549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitInclude(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_InitInclude_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F5F RID: 12127 RVA: 0x00100390 File Offset: 0x000FE590
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556549, XrefRangeEnd = 556551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildInclude_SchemaLocation(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildInclude_SchemaLocation_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F60 RID: 12128 RVA: 0x001003F4 File Offset: 0x000FE5F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556551, XrefRangeEnd = 556562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitImport(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_InitImport_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F61 RID: 12129 RVA: 0x00100458 File Offset: 0x000FE658
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556562, XrefRangeEnd = 556564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildImport_Namespace(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildImport_Namespace_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F62 RID: 12130 RVA: 0x001004BC File Offset: 0x000FE6BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556564, XrefRangeEnd = 556566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildImport_SchemaLocation(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildImport_SchemaLocation_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F63 RID: 12131 RVA: 0x00100520 File Offset: 0x000FE720
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556566, XrefRangeEnd = 556577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitRedefine(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_InitRedefine_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F64 RID: 12132 RVA: 0x00100584 File Offset: 0x000FE784
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556577, XrefRangeEnd = 556579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildRedefine_SchemaLocation(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildRedefine_SchemaLocation_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F65 RID: 12133 RVA: 0x001005E8 File Offset: 0x000FE7E8
		[CallerCount(0)]
		public unsafe static void EndRedefine(XsdBuilder builder)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_EndRedefine_Private_Static_Void_XsdBuilder_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002F66 RID: 12134 RVA: 0x00100634 File Offset: 0x000FE834
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556579, XrefRangeEnd = 556589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitAttribute(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_InitAttribute_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F67 RID: 12135 RVA: 0x00100698 File Offset: 0x000FE898
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556589, XrefRangeEnd = 556591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildAttribute_Default(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildAttribute_Default_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F68 RID: 12136 RVA: 0x001006FC File Offset: 0x000FE8FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556591, XrefRangeEnd = 556593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildAttribute_Fixed(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildAttribute_Fixed_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F69 RID: 12137 RVA: 0x00100760 File Offset: 0x000FE960
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556593, XrefRangeEnd = 556600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildAttribute_Form(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildAttribute_Form_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F6A RID: 12138 RVA: 0x001007C4 File Offset: 0x000FE9C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556600, XrefRangeEnd = 556607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildAttribute_Use(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildAttribute_Use_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F6B RID: 12139 RVA: 0x00100828 File Offset: 0x000FEA28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556607, XrefRangeEnd = 556612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildAttribute_Ref(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildAttribute_Ref_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F6C RID: 12140 RVA: 0x0010088C File Offset: 0x000FEA8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556612, XrefRangeEnd = 556614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildAttribute_Name(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildAttribute_Name_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F6D RID: 12141 RVA: 0x001008F0 File Offset: 0x000FEAF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556614, XrefRangeEnd = 556619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildAttribute_Type(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildAttribute_Type_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F6E RID: 12142 RVA: 0x00100954 File Offset: 0x000FEB54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556619, XrefRangeEnd = 556627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitElement(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_InitElement_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F6F RID: 12143 RVA: 0x001009B8 File Offset: 0x000FEBB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556627, XrefRangeEnd = 556632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildElement_Abstract(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildElement_Abstract_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F70 RID: 12144 RVA: 0x00100A1C File Offset: 0x000FEC1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556632, XrefRangeEnd = 556635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildElement_Block(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildElement_Block_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F71 RID: 12145 RVA: 0x00100A80 File Offset: 0x000FEC80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556635, XrefRangeEnd = 556637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildElement_Default(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildElement_Default_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F72 RID: 12146 RVA: 0x00100AE4 File Offset: 0x000FECE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556637, XrefRangeEnd = 556644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildElement_Form(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildElement_Form_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F73 RID: 12147 RVA: 0x00100B48 File Offset: 0x000FED48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556644, XrefRangeEnd = 556649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildElement_SubstitutionGroup(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildElement_SubstitutionGroup_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F74 RID: 12148 RVA: 0x00100BAC File Offset: 0x000FEDAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556649, XrefRangeEnd = 556652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildElement_Final(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildElement_Final_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F75 RID: 12149 RVA: 0x00100C10 File Offset: 0x000FEE10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556652, XrefRangeEnd = 556654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildElement_Fixed(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildElement_Fixed_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F76 RID: 12150 RVA: 0x00100C74 File Offset: 0x000FEE74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556654, XrefRangeEnd = 556656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildElement_MaxOccurs(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildElement_MaxOccurs_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F77 RID: 12151 RVA: 0x00100CD8 File Offset: 0x000FEED8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556656, XrefRangeEnd = 556658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildElement_MinOccurs(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildElement_MinOccurs_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F78 RID: 12152 RVA: 0x00100D3C File Offset: 0x000FEF3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556658, XrefRangeEnd = 556660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildElement_Name(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildElement_Name_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F79 RID: 12153 RVA: 0x00100DA0 File Offset: 0x000FEFA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556660, XrefRangeEnd = 556665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildElement_Nillable(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildElement_Nillable_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F7A RID: 12154 RVA: 0x00100E04 File Offset: 0x000FF004
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556665, XrefRangeEnd = 556670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildElement_Ref(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildElement_Ref_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F7B RID: 12155 RVA: 0x00100E68 File Offset: 0x000FF068
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556670, XrefRangeEnd = 556675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildElement_Type(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildElement_Type_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F7C RID: 12156 RVA: 0x00100ECC File Offset: 0x000FF0CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556675, XrefRangeEnd = 556707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitSimpleType(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_InitSimpleType_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F7D RID: 12157 RVA: 0x00100F30 File Offset: 0x000FF130
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556707, XrefRangeEnd = 556709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildSimpleType_Name(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildSimpleType_Name_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F7E RID: 12158 RVA: 0x00100F94 File Offset: 0x000FF194
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556709, XrefRangeEnd = 556712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildSimpleType_Final(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildSimpleType_Final_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F7F RID: 12159 RVA: 0x00100FF8 File Offset: 0x000FF1F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556712, XrefRangeEnd = 556723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitSimpleTypeUnion(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_InitSimpleTypeUnion_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F80 RID: 12160 RVA: 0x0010105C File Offset: 0x000FF25C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556723, XrefRangeEnd = 556731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildSimpleTypeUnion_MemberTypes(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildSimpleTypeUnion_MemberTypes_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F81 RID: 12161 RVA: 0x001010C0 File Offset: 0x000FF2C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556731, XrefRangeEnd = 556742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitSimpleTypeList(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_InitSimpleTypeList_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F82 RID: 12162 RVA: 0x00101124 File Offset: 0x000FF324
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556742, XrefRangeEnd = 556747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildSimpleTypeList_ItemType(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildSimpleTypeList_ItemType_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F83 RID: 12163 RVA: 0x00101188 File Offset: 0x000FF388
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556747, XrefRangeEnd = 556758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitSimpleTypeRestriction(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_InitSimpleTypeRestriction_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F84 RID: 12164 RVA: 0x001011EC File Offset: 0x000FF3EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556758, XrefRangeEnd = 556763, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildSimpleTypeRestriction_Base(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildSimpleTypeRestriction_Base_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F85 RID: 12165 RVA: 0x00101250 File Offset: 0x000FF450
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556763, XrefRangeEnd = 556774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitComplexType(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_InitComplexType_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F86 RID: 12166 RVA: 0x001012B4 File Offset: 0x000FF4B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556774, XrefRangeEnd = 556779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildComplexType_Abstract(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildComplexType_Abstract_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F87 RID: 12167 RVA: 0x00101318 File Offset: 0x000FF518
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556779, XrefRangeEnd = 556782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildComplexType_Block(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildComplexType_Block_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F88 RID: 12168 RVA: 0x0010137C File Offset: 0x000FF57C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556782, XrefRangeEnd = 556785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildComplexType_Final(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildComplexType_Final_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F89 RID: 12169 RVA: 0x001013E0 File Offset: 0x000FF5E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556785, XrefRangeEnd = 556789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildComplexType_Mixed(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildComplexType_Mixed_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F8A RID: 12170 RVA: 0x00101444 File Offset: 0x000FF644
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556789, XrefRangeEnd = 556791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildComplexType_Name(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildComplexType_Name_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F8B RID: 12171 RVA: 0x001014A8 File Offset: 0x000FF6A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556791, XrefRangeEnd = 556806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitComplexContent(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_InitComplexContent_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F8C RID: 12172 RVA: 0x0010150C File Offset: 0x000FF70C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556806, XrefRangeEnd = 556811, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildComplexContent_Mixed(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildComplexContent_Mixed_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F8D RID: 12173 RVA: 0x00101570 File Offset: 0x000FF770
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556811, XrefRangeEnd = 556823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitComplexContentExtension(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_InitComplexContentExtension_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F8E RID: 12174 RVA: 0x001015D4 File Offset: 0x000FF7D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556823, XrefRangeEnd = 556828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildComplexContentExtension_Base(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildComplexContentExtension_Base_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F8F RID: 12175 RVA: 0x00101638 File Offset: 0x000FF838
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556828, XrefRangeEnd = 556835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitComplexContentRestriction(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_InitComplexContentRestriction_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F90 RID: 12176 RVA: 0x0010169C File Offset: 0x000FF89C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556835, XrefRangeEnd = 556840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildComplexContentRestriction_Base(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildComplexContentRestriction_Base_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F91 RID: 12177 RVA: 0x00101700 File Offset: 0x000FF900
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556840, XrefRangeEnd = 556855, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitSimpleContent(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_InitSimpleContent_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F92 RID: 12178 RVA: 0x00101764 File Offset: 0x000FF964
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556855, XrefRangeEnd = 556867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitSimpleContentExtension(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_InitSimpleContentExtension_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F93 RID: 12179 RVA: 0x001017C8 File Offset: 0x000FF9C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556867, XrefRangeEnd = 556872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildSimpleContentExtension_Base(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildSimpleContentExtension_Base_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F94 RID: 12180 RVA: 0x0010182C File Offset: 0x000FFA2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556872, XrefRangeEnd = 556884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitSimpleContentRestriction(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_InitSimpleContentRestriction_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F95 RID: 12181 RVA: 0x00101890 File Offset: 0x000FFA90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556884, XrefRangeEnd = 556889, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildSimpleContentRestriction_Base(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildSimpleContentRestriction_Base_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F96 RID: 12182 RVA: 0x001018F4 File Offset: 0x000FFAF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556889, XrefRangeEnd = 556897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitAttributeGroup(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_InitAttributeGroup_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F97 RID: 12183 RVA: 0x00101958 File Offset: 0x000FFB58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556897, XrefRangeEnd = 556899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildAttributeGroup_Name(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildAttributeGroup_Name_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F98 RID: 12184 RVA: 0x001019BC File Offset: 0x000FFBBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556899, XrefRangeEnd = 556907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitAttributeGroupRef(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_InitAttributeGroupRef_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F99 RID: 12185 RVA: 0x00101A20 File Offset: 0x000FFC20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556907, XrefRangeEnd = 556912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildAttributeGroupRef_Ref(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildAttributeGroupRef_Ref_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F9A RID: 12186 RVA: 0x00101A84 File Offset: 0x000FFC84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556912, XrefRangeEnd = 556926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitAnyAttribute(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_InitAnyAttribute_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F9B RID: 12187 RVA: 0x00101AE8 File Offset: 0x000FFCE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556926, XrefRangeEnd = 556928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildAnyAttribute_Namespace(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildAnyAttribute_Namespace_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F9C RID: 12188 RVA: 0x00101B4C File Offset: 0x000FFD4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556928, XrefRangeEnd = 556935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildAnyAttribute_ProcessContents(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildAnyAttribute_ProcessContents_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F9D RID: 12189 RVA: 0x00101BB0 File Offset: 0x000FFDB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556935, XrefRangeEnd = 556943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitGroup(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_InitGroup_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F9E RID: 12190 RVA: 0x00101C14 File Offset: 0x000FFE14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556943, XrefRangeEnd = 556945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildGroup_Name(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildGroup_Name_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F9F RID: 12191 RVA: 0x00101C78 File Offset: 0x000FFE78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556945, XrefRangeEnd = 556954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitGroupRef(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_InitGroupRef_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FA0 RID: 12192 RVA: 0x00101CDC File Offset: 0x000FFEDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556954, XrefRangeEnd = 556956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildParticle_MaxOccurs(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildParticle_MaxOccurs_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FA1 RID: 12193 RVA: 0x00101D40 File Offset: 0x000FFF40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556956, XrefRangeEnd = 556958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildParticle_MinOccurs(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildParticle_MinOccurs_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FA2 RID: 12194 RVA: 0x00101DA4 File Offset: 0x000FFFA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556958, XrefRangeEnd = 556963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildGroupRef_Ref(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildGroupRef_Ref_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FA3 RID: 12195 RVA: 0x00101E08 File Offset: 0x00100008
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556963, XrefRangeEnd = 556972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitAll(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_InitAll_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FA4 RID: 12196 RVA: 0x00101E6C File Offset: 0x0010006C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556972, XrefRangeEnd = 556981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitChoice(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_InitChoice_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FA5 RID: 12197 RVA: 0x00101ED0 File Offset: 0x001000D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556981, XrefRangeEnd = 556990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitSequence(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_InitSequence_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FA6 RID: 12198 RVA: 0x00101F34 File Offset: 0x00100134
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556990, XrefRangeEnd = 556999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitAny(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_InitAny_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FA7 RID: 12199 RVA: 0x00101F98 File Offset: 0x00100198
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556999, XrefRangeEnd = 557001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildAny_Namespace(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildAny_Namespace_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FA8 RID: 12200 RVA: 0x00101FFC File Offset: 0x001001FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 557001, XrefRangeEnd = 557008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildAny_ProcessContents(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildAny_ProcessContents_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FA9 RID: 12201 RVA: 0x00102060 File Offset: 0x00100260
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 557008, XrefRangeEnd = 557016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitNotation(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_InitNotation_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FAA RID: 12202 RVA: 0x001020C4 File Offset: 0x001002C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 557016, XrefRangeEnd = 557018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildNotation_Name(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildNotation_Name_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FAB RID: 12203 RVA: 0x00102128 File Offset: 0x00100328
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 557018, XrefRangeEnd = 557020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildNotation_Public(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildNotation_Public_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FAC RID: 12204 RVA: 0x0010218C File Offset: 0x0010038C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 557020, XrefRangeEnd = 557022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildNotation_System(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildNotation_System_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FAD RID: 12205 RVA: 0x001021F0 File Offset: 0x001003F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 557022, XrefRangeEnd = 557092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitFacet(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_InitFacet_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FAE RID: 12206 RVA: 0x00102254 File Offset: 0x00100454
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 557092, XrefRangeEnd = 557096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildFacet_Fixed(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildFacet_Fixed_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FAF RID: 12207 RVA: 0x001022B8 File Offset: 0x001004B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 557096, XrefRangeEnd = 557098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildFacet_Value(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildFacet_Value_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FB0 RID: 12208 RVA: 0x0010231C File Offset: 0x0010051C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 557098, XrefRangeEnd = 557121, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitIdentityConstraint(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_InitIdentityConstraint_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FB1 RID: 12209 RVA: 0x00102380 File Offset: 0x00100580
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 557121, XrefRangeEnd = 557123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildIdentityConstraint_Name(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildIdentityConstraint_Name_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FB2 RID: 12210 RVA: 0x001023E4 File Offset: 0x001005E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 557123, XrefRangeEnd = 557137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildIdentityConstraint_Refer(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildIdentityConstraint_Refer_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FB3 RID: 12211 RVA: 0x00102448 File Offset: 0x00100648
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 557137, XrefRangeEnd = 557148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitSelector(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_InitSelector_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FB4 RID: 12212 RVA: 0x001024AC File Offset: 0x001006AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 557148, XrefRangeEnd = 557150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildSelector_XPath(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildSelector_XPath_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FB5 RID: 12213 RVA: 0x00102510 File Offset: 0x00100710
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 557150, XrefRangeEnd = 557161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitField(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_InitField_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FB6 RID: 12214 RVA: 0x00102574 File Offset: 0x00100774
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildField_XPath(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildField_XPath_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FB7 RID: 12215 RVA: 0x001025D8 File Offset: 0x001007D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 557161, XrefRangeEnd = 557174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitAnnotation(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_InitAnnotation_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FB8 RID: 12216 RVA: 0x0010263C File Offset: 0x0010083C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 557174, XrefRangeEnd = 557186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitAppinfo(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_InitAppinfo_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FB9 RID: 12217 RVA: 0x001026A0 File Offset: 0x001008A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 557186, XrefRangeEnd = 557191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildAppinfo_Source(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildAppinfo_Source_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FBA RID: 12218 RVA: 0x00102704 File Offset: 0x00100904
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 557191, XrefRangeEnd = 557193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EndAppinfo(XsdBuilder builder)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_EndAppinfo_Private_Static_Void_XsdBuilder_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002FBB RID: 12219 RVA: 0x00102750 File Offset: 0x00100950
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 557193, XrefRangeEnd = 557205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitDocumentation(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_InitDocumentation_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FBC RID: 12220 RVA: 0x001027B4 File Offset: 0x001009B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 557205, XrefRangeEnd = 557210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildDocumentation_Source(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildDocumentation_Source_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FBD RID: 12221 RVA: 0x00102818 File Offset: 0x00100A18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 557210, XrefRangeEnd = 557214, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildDocumentation_XmlLang(XsdBuilder builder, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_BuildDocumentation_XmlLang_Private_Static_Void_XsdBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FBE RID: 12222 RVA: 0x0010287C File Offset: 0x00100A7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 557214, XrefRangeEnd = 557216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EndDocumentation(XsdBuilder builder)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_EndDocumentation_Private_Static_Void_XsdBuilder_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002FBF RID: 12223 RVA: 0x001028C8 File Offset: 0x00100AC8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 557223, RefRangeEnd = 557225, XrefRangeStart = 557216, XrefRangeEnd = 557223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddAttribute(XmlSchemaObject value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_AddAttribute_Private_Void_XmlSchemaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002FC0 RID: 12224 RVA: 0x00102924 File Offset: 0x00100B24
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 557239, RefRangeEnd = 557244, XrefRangeStart = 557225, XrefRangeEnd = 557239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddParticle(XmlSchemaParticle particle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(particle);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_AddParticle_Private_Void_XmlSchemaParticle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002FC1 RID: 12225 RVA: 0x00102980 File Offset: 0x00100B80
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 557253, RefRangeEnd = 557254, XrefRangeStart = 557244, XrefRangeEnd = 557253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetNextState(XmlQualifiedName qname)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qname);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_GetNextState_Private_Boolean_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FC2 RID: 12226 RVA: 0x001029E8 File Offset: 0x00100BE8
		[CallerCount(0)]
		public unsafe bool IsSkipableElement(XmlQualifiedName qname)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qname);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_IsSkipableElement_Private_Boolean_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FC3 RID: 12227 RVA: 0x00102A50 File Offset: 0x00100C50
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 557258, RefRangeEnd = 557260, XrefRangeStart = 557254, XrefRangeEnd = 557258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetMinOccurs(XmlSchemaParticle particle, string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(particle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_SetMinOccurs_Private_Void_XmlSchemaParticle_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FC4 RID: 12228 RVA: 0x00102AC4 File Offset: 0x00100CC4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 557264, RefRangeEnd = 557266, XrefRangeStart = 557260, XrefRangeEnd = 557264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetMaxOccurs(XmlSchemaParticle particle, string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(particle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_SetMaxOccurs_Private_Void_XmlSchemaParticle_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FC5 RID: 12229 RVA: 0x00102B38 File Offset: 0x00100D38
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 557273, RefRangeEnd = 557279, XrefRangeStart = 557266, XrefRangeEnd = 557273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ParseBoolean(string value, string attributeName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(attributeName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_ParseBoolean_Private_Boolean_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FC6 RID: 12230 RVA: 0x00102BB8 File Offset: 0x00100DB8
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 557283, RefRangeEnd = 557290, XrefRangeStart = 557279, XrefRangeEnd = 557283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ParseEnum(string value, string attributeName, Il2CppStringArray values)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(attributeName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_ParseEnum_Private_Int32_String_String_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FC7 RID: 12231 RVA: 0x00102C50 File Offset: 0x00100E50
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 557301, RefRangeEnd = 557315, XrefRangeStart = 557290, XrefRangeEnd = 557301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlQualifiedName ParseQName(string value, string attributeName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(attributeName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_ParseQName_Private_XmlQualifiedName_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr3) : null;
		}

		// Token: 0x06002FC8 RID: 12232 RVA: 0x00102CD8 File Offset: 0x00100ED8
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 557338, RefRangeEnd = 557345, XrefRangeStart = 557315, XrefRangeEnd = 557338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ParseBlockFinalEnum(string value, string attributeName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(attributeName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_ParseBlockFinalEnum_Private_Int32_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FC9 RID: 12233 RVA: 0x00102D58 File Offset: 0x00100F58
		[CallerCount(941)]
		[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ParseUriReference(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_ParseUriReference_Private_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002FCA RID: 12234 RVA: 0x00102DAC File Offset: 0x00100FAC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 557367, RefRangeEnd = 557370, XrefRangeStart = 557345, XrefRangeEnd = 557367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendValidationEvent(string code, string arg0, string arg1, string arg2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(code);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(arg0);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(arg1);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(arg2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FCB RID: 12235 RVA: 0x00102E50 File Offset: 0x00101050
		[CallerCount(29)]
		[CachedScanResults(RefRangeStart = 557376, RefRangeEnd = 557405, XrefRangeStart = 557370, XrefRangeEnd = 557376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendValidationEvent(string code, string msg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(code);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(msg);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FCC RID: 12236 RVA: 0x00102EC4 File Offset: 0x001010C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 557411, RefRangeEnd = 557412, XrefRangeStart = 557405, XrefRangeEnd = 557411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendValidationEvent(string code, Il2CppStringArray args, XmlSeverityType severity)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(code);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref severity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_Il2CppStringArray_XmlSeverityType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FCD RID: 12237 RVA: 0x00102F48 File Offset: 0x00101148
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 557418, RefRangeEnd = 557419, XrefRangeStart = 557412, XrefRangeEnd = 557418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendValidationEvent(XmlSchemaException e, XmlSeverityType severity)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_SendValidationEvent_Private_Void_XmlSchemaException_XmlSeverityType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FCE RID: 12238 RVA: 0x00102FB4 File Offset: 0x001011B4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 557424, RefRangeEnd = 557428, XrefRangeStart = 557419, XrefRangeEnd = 557424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendValidationEvent(XmlSchemaException e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_SendValidationEvent_Private_Void_XmlSchemaException_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002FCF RID: 12239 RVA: 0x00103010 File Offset: 0x00101210
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 557428, XrefRangeEnd = 557431, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RecordPosition()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.NativeMethodInfoPtr_RecordPosition_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FD0 RID: 12240 RVA: 0x00103054 File Offset: 0x00101254
		// Note: this type is marked as 'beforefieldinit'.
		static XsdBuilder()
		{
			Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XsdBuilder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr);
			XsdBuilder.NativeFieldInfoPtr_SchemaElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "SchemaElement");
			XsdBuilder.NativeFieldInfoPtr_SchemaSubelements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "SchemaSubelements");
			XsdBuilder.NativeFieldInfoPtr_AttributeSubelements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "AttributeSubelements");
			XsdBuilder.NativeFieldInfoPtr_ElementSubelements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "ElementSubelements");
			XsdBuilder.NativeFieldInfoPtr_ComplexTypeSubelements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "ComplexTypeSubelements");
			XsdBuilder.NativeFieldInfoPtr_SimpleContentSubelements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "SimpleContentSubelements");
			XsdBuilder.NativeFieldInfoPtr_SimpleContentExtensionSubelements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "SimpleContentExtensionSubelements");
			XsdBuilder.NativeFieldInfoPtr_SimpleContentRestrictionSubelements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "SimpleContentRestrictionSubelements");
			XsdBuilder.NativeFieldInfoPtr_ComplexContentSubelements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "ComplexContentSubelements");
			XsdBuilder.NativeFieldInfoPtr_ComplexContentExtensionSubelements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "ComplexContentExtensionSubelements");
			XsdBuilder.NativeFieldInfoPtr_ComplexContentRestrictionSubelements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "ComplexContentRestrictionSubelements");
			XsdBuilder.NativeFieldInfoPtr_SimpleTypeSubelements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "SimpleTypeSubelements");
			XsdBuilder.NativeFieldInfoPtr_SimpleTypeRestrictionSubelements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "SimpleTypeRestrictionSubelements");
			XsdBuilder.NativeFieldInfoPtr_SimpleTypeListSubelements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "SimpleTypeListSubelements");
			XsdBuilder.NativeFieldInfoPtr_SimpleTypeUnionSubelements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "SimpleTypeUnionSubelements");
			XsdBuilder.NativeFieldInfoPtr_RedefineSubelements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "RedefineSubelements");
			XsdBuilder.NativeFieldInfoPtr_AttributeGroupSubelements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "AttributeGroupSubelements");
			XsdBuilder.NativeFieldInfoPtr_GroupSubelements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "GroupSubelements");
			XsdBuilder.NativeFieldInfoPtr_AllSubelements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "AllSubelements");
			XsdBuilder.NativeFieldInfoPtr_ChoiceSequenceSubelements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "ChoiceSequenceSubelements");
			XsdBuilder.NativeFieldInfoPtr_IdentityConstraintSubelements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "IdentityConstraintSubelements");
			XsdBuilder.NativeFieldInfoPtr_AnnotationSubelements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "AnnotationSubelements");
			XsdBuilder.NativeFieldInfoPtr_AnnotatedSubelements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "AnnotatedSubelements");
			XsdBuilder.NativeFieldInfoPtr_SchemaAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "SchemaAttributes");
			XsdBuilder.NativeFieldInfoPtr_AttributeAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "AttributeAttributes");
			XsdBuilder.NativeFieldInfoPtr_ElementAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "ElementAttributes");
			XsdBuilder.NativeFieldInfoPtr_ComplexTypeAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "ComplexTypeAttributes");
			XsdBuilder.NativeFieldInfoPtr_SimpleContentAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "SimpleContentAttributes");
			XsdBuilder.NativeFieldInfoPtr_SimpleContentExtensionAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "SimpleContentExtensionAttributes");
			XsdBuilder.NativeFieldInfoPtr_SimpleContentRestrictionAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "SimpleContentRestrictionAttributes");
			XsdBuilder.NativeFieldInfoPtr_ComplexContentAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "ComplexContentAttributes");
			XsdBuilder.NativeFieldInfoPtr_ComplexContentExtensionAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "ComplexContentExtensionAttributes");
			XsdBuilder.NativeFieldInfoPtr_ComplexContentRestrictionAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "ComplexContentRestrictionAttributes");
			XsdBuilder.NativeFieldInfoPtr_SimpleTypeAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "SimpleTypeAttributes");
			XsdBuilder.NativeFieldInfoPtr_SimpleTypeRestrictionAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "SimpleTypeRestrictionAttributes");
			XsdBuilder.NativeFieldInfoPtr_SimpleTypeUnionAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "SimpleTypeUnionAttributes");
			XsdBuilder.NativeFieldInfoPtr_SimpleTypeListAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "SimpleTypeListAttributes");
			XsdBuilder.NativeFieldInfoPtr_AttributeGroupAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "AttributeGroupAttributes");
			XsdBuilder.NativeFieldInfoPtr_AttributeGroupRefAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "AttributeGroupRefAttributes");
			XsdBuilder.NativeFieldInfoPtr_GroupAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "GroupAttributes");
			XsdBuilder.NativeFieldInfoPtr_GroupRefAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "GroupRefAttributes");
			XsdBuilder.NativeFieldInfoPtr_ParticleAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "ParticleAttributes");
			XsdBuilder.NativeFieldInfoPtr_AnyAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "AnyAttributes");
			XsdBuilder.NativeFieldInfoPtr_IdentityConstraintAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "IdentityConstraintAttributes");
			XsdBuilder.NativeFieldInfoPtr_SelectorAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "SelectorAttributes");
			XsdBuilder.NativeFieldInfoPtr_FieldAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "FieldAttributes");
			XsdBuilder.NativeFieldInfoPtr_NotationAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "NotationAttributes");
			XsdBuilder.NativeFieldInfoPtr_IncludeAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "IncludeAttributes");
			XsdBuilder.NativeFieldInfoPtr_ImportAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "ImportAttributes");
			XsdBuilder.NativeFieldInfoPtr_FacetAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "FacetAttributes");
			XsdBuilder.NativeFieldInfoPtr_AnyAttributeAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "AnyAttributeAttributes");
			XsdBuilder.NativeFieldInfoPtr_DocumentationAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "DocumentationAttributes");
			XsdBuilder.NativeFieldInfoPtr_AppinfoAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "AppinfoAttributes");
			XsdBuilder.NativeFieldInfoPtr_RedefineAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "RedefineAttributes");
			XsdBuilder.NativeFieldInfoPtr_AnnotationAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "AnnotationAttributes");
			XsdBuilder.NativeFieldInfoPtr_SchemaEntries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "SchemaEntries");
			XsdBuilder.NativeFieldInfoPtr_DerivationMethodValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "DerivationMethodValues");
			XsdBuilder.NativeFieldInfoPtr_DerivationMethodStrings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "DerivationMethodStrings");
			XsdBuilder.NativeFieldInfoPtr_FormStringValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "FormStringValues");
			XsdBuilder.NativeFieldInfoPtr_UseStringValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "UseStringValues");
			XsdBuilder.NativeFieldInfoPtr_ProcessContentsStringValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "ProcessContentsStringValues");
			XsdBuilder.NativeFieldInfoPtr_reader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "reader");
			XsdBuilder.NativeFieldInfoPtr_positionInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "positionInfo");
			XsdBuilder.NativeFieldInfoPtr_currentEntry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "currentEntry");
			XsdBuilder.NativeFieldInfoPtr_nextEntry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "nextEntry");
			XsdBuilder.NativeFieldInfoPtr_hasChild = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "hasChild");
			XsdBuilder.NativeFieldInfoPtr_stateHistory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "stateHistory");
			XsdBuilder.NativeFieldInfoPtr_containerStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "containerStack");
			XsdBuilder.NativeFieldInfoPtr_nameTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "nameTable");
			XsdBuilder.NativeFieldInfoPtr_schemaNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "schemaNames");
			XsdBuilder.NativeFieldInfoPtr_namespaceManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "namespaceManager");
			XsdBuilder.NativeFieldInfoPtr_canIncludeImport = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "canIncludeImport");
			XsdBuilder.NativeFieldInfoPtr_schema = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "schema");
			XsdBuilder.NativeFieldInfoPtr_xso = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "xso");
			XsdBuilder.NativeFieldInfoPtr_element = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "element");
			XsdBuilder.NativeFieldInfoPtr_anyElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "anyElement");
			XsdBuilder.NativeFieldInfoPtr_attribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "attribute");
			XsdBuilder.NativeFieldInfoPtr_anyAttribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "anyAttribute");
			XsdBuilder.NativeFieldInfoPtr_complexType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "complexType");
			XsdBuilder.NativeFieldInfoPtr_simpleType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "simpleType");
			XsdBuilder.NativeFieldInfoPtr_complexContent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "complexContent");
			XsdBuilder.NativeFieldInfoPtr_complexContentExtension = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "complexContentExtension");
			XsdBuilder.NativeFieldInfoPtr_complexContentRestriction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "complexContentRestriction");
			XsdBuilder.NativeFieldInfoPtr_simpleContent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "simpleContent");
			XsdBuilder.NativeFieldInfoPtr_simpleContentExtension = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "simpleContentExtension");
			XsdBuilder.NativeFieldInfoPtr_simpleContentRestriction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "simpleContentRestriction");
			XsdBuilder.NativeFieldInfoPtr_simpleTypeUnion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "simpleTypeUnion");
			XsdBuilder.NativeFieldInfoPtr_simpleTypeList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "simpleTypeList");
			XsdBuilder.NativeFieldInfoPtr_simpleTypeRestriction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "simpleTypeRestriction");
			XsdBuilder.NativeFieldInfoPtr_group = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "group");
			XsdBuilder.NativeFieldInfoPtr_groupRef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "groupRef");
			XsdBuilder.NativeFieldInfoPtr_all = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "all");
			XsdBuilder.NativeFieldInfoPtr_choice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "choice");
			XsdBuilder.NativeFieldInfoPtr_sequence = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "sequence");
			XsdBuilder.NativeFieldInfoPtr_particle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "particle");
			XsdBuilder.NativeFieldInfoPtr_attributeGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "attributeGroup");
			XsdBuilder.NativeFieldInfoPtr_attributeGroupRef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "attributeGroupRef");
			XsdBuilder.NativeFieldInfoPtr_notation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "notation");
			XsdBuilder.NativeFieldInfoPtr_identityConstraint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "identityConstraint");
			XsdBuilder.NativeFieldInfoPtr_xpath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "xpath");
			XsdBuilder.NativeFieldInfoPtr_include = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "include");
			XsdBuilder.NativeFieldInfoPtr_import = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "import");
			XsdBuilder.NativeFieldInfoPtr_annotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "annotation");
			XsdBuilder.NativeFieldInfoPtr_appInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "appInfo");
			XsdBuilder.NativeFieldInfoPtr_documentation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "documentation");
			XsdBuilder.NativeFieldInfoPtr_facet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "facet");
			XsdBuilder.NativeFieldInfoPtr_markup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "markup");
			XsdBuilder.NativeFieldInfoPtr_redefine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "redefine");
			XsdBuilder.NativeFieldInfoPtr_validationEventHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "validationEventHandler");
			XsdBuilder.NativeFieldInfoPtr_unhandledAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "unhandledAttributes");
			XsdBuilder.NativeFieldInfoPtr_namespaces = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "namespaces");
			XsdBuilder.NativeMethodInfoPtr__ctor_Internal_Void_XmlReader_XmlNamespaceManager_XmlSchema_XmlNameTable_SchemaNames_ValidationEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669616);
			XsdBuilder.NativeMethodInfoPtr_ProcessElement_Internal_Virtual_Boolean_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669617);
			XsdBuilder.NativeMethodInfoPtr_ProcessAttribute_Internal_Virtual_Void_String_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669618);
			XsdBuilder.NativeMethodInfoPtr_IsContentParsed_Internal_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669619);
			XsdBuilder.NativeMethodInfoPtr_ProcessMarkup_Internal_Virtual_Void_Il2CppReferenceArray_1_XmlNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669620);
			XsdBuilder.NativeMethodInfoPtr_ProcessCData_Internal_Virtual_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669621);
			XsdBuilder.NativeMethodInfoPtr_StartChildren_Internal_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669622);
			XsdBuilder.NativeMethodInfoPtr_EndChildren_Internal_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669623);
			XsdBuilder.NativeMethodInfoPtr_Push_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669624);
			XsdBuilder.NativeMethodInfoPtr_Pop_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669625);
			XsdBuilder.NativeMethodInfoPtr_get_CurrentElement_Private_get_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669626);
			XsdBuilder.NativeMethodInfoPtr_get_ParentElement_Private_get_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669627);
			XsdBuilder.NativeMethodInfoPtr_get_ParentContainer_Private_get_XmlSchemaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669628);
			XsdBuilder.NativeMethodInfoPtr_GetContainer_Private_XmlSchemaObject_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669629);
			XsdBuilder.NativeMethodInfoPtr_SetContainer_Private_Void_State_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669630);
			XsdBuilder.NativeMethodInfoPtr_BuildAnnotated_Id_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669631);
			XsdBuilder.NativeMethodInfoPtr_BuildSchema_AttributeFormDefault_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669632);
			XsdBuilder.NativeMethodInfoPtr_BuildSchema_ElementFormDefault_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669633);
			XsdBuilder.NativeMethodInfoPtr_BuildSchema_TargetNamespace_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669634);
			XsdBuilder.NativeMethodInfoPtr_BuildSchema_Version_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669635);
			XsdBuilder.NativeMethodInfoPtr_BuildSchema_FinalDefault_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669636);
			XsdBuilder.NativeMethodInfoPtr_BuildSchema_BlockDefault_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669637);
			XsdBuilder.NativeMethodInfoPtr_InitSchema_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669638);
			XsdBuilder.NativeMethodInfoPtr_InitInclude_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669639);
			XsdBuilder.NativeMethodInfoPtr_BuildInclude_SchemaLocation_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669640);
			XsdBuilder.NativeMethodInfoPtr_InitImport_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669641);
			XsdBuilder.NativeMethodInfoPtr_BuildImport_Namespace_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669642);
			XsdBuilder.NativeMethodInfoPtr_BuildImport_SchemaLocation_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669643);
			XsdBuilder.NativeMethodInfoPtr_InitRedefine_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669644);
			XsdBuilder.NativeMethodInfoPtr_BuildRedefine_SchemaLocation_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669645);
			XsdBuilder.NativeMethodInfoPtr_EndRedefine_Private_Static_Void_XsdBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669646);
			XsdBuilder.NativeMethodInfoPtr_InitAttribute_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669647);
			XsdBuilder.NativeMethodInfoPtr_BuildAttribute_Default_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669648);
			XsdBuilder.NativeMethodInfoPtr_BuildAttribute_Fixed_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669649);
			XsdBuilder.NativeMethodInfoPtr_BuildAttribute_Form_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669650);
			XsdBuilder.NativeMethodInfoPtr_BuildAttribute_Use_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669651);
			XsdBuilder.NativeMethodInfoPtr_BuildAttribute_Ref_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669652);
			XsdBuilder.NativeMethodInfoPtr_BuildAttribute_Name_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669653);
			XsdBuilder.NativeMethodInfoPtr_BuildAttribute_Type_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669654);
			XsdBuilder.NativeMethodInfoPtr_InitElement_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669655);
			XsdBuilder.NativeMethodInfoPtr_BuildElement_Abstract_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669656);
			XsdBuilder.NativeMethodInfoPtr_BuildElement_Block_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669657);
			XsdBuilder.NativeMethodInfoPtr_BuildElement_Default_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669658);
			XsdBuilder.NativeMethodInfoPtr_BuildElement_Form_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669659);
			XsdBuilder.NativeMethodInfoPtr_BuildElement_SubstitutionGroup_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669660);
			XsdBuilder.NativeMethodInfoPtr_BuildElement_Final_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669661);
			XsdBuilder.NativeMethodInfoPtr_BuildElement_Fixed_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669662);
			XsdBuilder.NativeMethodInfoPtr_BuildElement_MaxOccurs_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669663);
			XsdBuilder.NativeMethodInfoPtr_BuildElement_MinOccurs_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669664);
			XsdBuilder.NativeMethodInfoPtr_BuildElement_Name_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669665);
			XsdBuilder.NativeMethodInfoPtr_BuildElement_Nillable_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669666);
			XsdBuilder.NativeMethodInfoPtr_BuildElement_Ref_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669667);
			XsdBuilder.NativeMethodInfoPtr_BuildElement_Type_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669668);
			XsdBuilder.NativeMethodInfoPtr_InitSimpleType_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669669);
			XsdBuilder.NativeMethodInfoPtr_BuildSimpleType_Name_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669670);
			XsdBuilder.NativeMethodInfoPtr_BuildSimpleType_Final_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669671);
			XsdBuilder.NativeMethodInfoPtr_InitSimpleTypeUnion_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669672);
			XsdBuilder.NativeMethodInfoPtr_BuildSimpleTypeUnion_MemberTypes_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669673);
			XsdBuilder.NativeMethodInfoPtr_InitSimpleTypeList_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669674);
			XsdBuilder.NativeMethodInfoPtr_BuildSimpleTypeList_ItemType_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669675);
			XsdBuilder.NativeMethodInfoPtr_InitSimpleTypeRestriction_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669676);
			XsdBuilder.NativeMethodInfoPtr_BuildSimpleTypeRestriction_Base_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669677);
			XsdBuilder.NativeMethodInfoPtr_InitComplexType_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669678);
			XsdBuilder.NativeMethodInfoPtr_BuildComplexType_Abstract_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669679);
			XsdBuilder.NativeMethodInfoPtr_BuildComplexType_Block_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669680);
			XsdBuilder.NativeMethodInfoPtr_BuildComplexType_Final_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669681);
			XsdBuilder.NativeMethodInfoPtr_BuildComplexType_Mixed_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669682);
			XsdBuilder.NativeMethodInfoPtr_BuildComplexType_Name_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669683);
			XsdBuilder.NativeMethodInfoPtr_InitComplexContent_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669684);
			XsdBuilder.NativeMethodInfoPtr_BuildComplexContent_Mixed_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669685);
			XsdBuilder.NativeMethodInfoPtr_InitComplexContentExtension_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669686);
			XsdBuilder.NativeMethodInfoPtr_BuildComplexContentExtension_Base_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669687);
			XsdBuilder.NativeMethodInfoPtr_InitComplexContentRestriction_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669688);
			XsdBuilder.NativeMethodInfoPtr_BuildComplexContentRestriction_Base_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669689);
			XsdBuilder.NativeMethodInfoPtr_InitSimpleContent_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669690);
			XsdBuilder.NativeMethodInfoPtr_InitSimpleContentExtension_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669691);
			XsdBuilder.NativeMethodInfoPtr_BuildSimpleContentExtension_Base_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669692);
			XsdBuilder.NativeMethodInfoPtr_InitSimpleContentRestriction_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669693);
			XsdBuilder.NativeMethodInfoPtr_BuildSimpleContentRestriction_Base_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669694);
			XsdBuilder.NativeMethodInfoPtr_InitAttributeGroup_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669695);
			XsdBuilder.NativeMethodInfoPtr_BuildAttributeGroup_Name_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669696);
			XsdBuilder.NativeMethodInfoPtr_InitAttributeGroupRef_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669697);
			XsdBuilder.NativeMethodInfoPtr_BuildAttributeGroupRef_Ref_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669698);
			XsdBuilder.NativeMethodInfoPtr_InitAnyAttribute_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669699);
			XsdBuilder.NativeMethodInfoPtr_BuildAnyAttribute_Namespace_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669700);
			XsdBuilder.NativeMethodInfoPtr_BuildAnyAttribute_ProcessContents_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669701);
			XsdBuilder.NativeMethodInfoPtr_InitGroup_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669702);
			XsdBuilder.NativeMethodInfoPtr_BuildGroup_Name_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669703);
			XsdBuilder.NativeMethodInfoPtr_InitGroupRef_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669704);
			XsdBuilder.NativeMethodInfoPtr_BuildParticle_MaxOccurs_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669705);
			XsdBuilder.NativeMethodInfoPtr_BuildParticle_MinOccurs_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669706);
			XsdBuilder.NativeMethodInfoPtr_BuildGroupRef_Ref_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669707);
			XsdBuilder.NativeMethodInfoPtr_InitAll_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669708);
			XsdBuilder.NativeMethodInfoPtr_InitChoice_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669709);
			XsdBuilder.NativeMethodInfoPtr_InitSequence_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669710);
			XsdBuilder.NativeMethodInfoPtr_InitAny_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669711);
			XsdBuilder.NativeMethodInfoPtr_BuildAny_Namespace_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669712);
			XsdBuilder.NativeMethodInfoPtr_BuildAny_ProcessContents_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669713);
			XsdBuilder.NativeMethodInfoPtr_InitNotation_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669714);
			XsdBuilder.NativeMethodInfoPtr_BuildNotation_Name_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669715);
			XsdBuilder.NativeMethodInfoPtr_BuildNotation_Public_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669716);
			XsdBuilder.NativeMethodInfoPtr_BuildNotation_System_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669717);
			XsdBuilder.NativeMethodInfoPtr_InitFacet_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669718);
			XsdBuilder.NativeMethodInfoPtr_BuildFacet_Fixed_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669719);
			XsdBuilder.NativeMethodInfoPtr_BuildFacet_Value_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669720);
			XsdBuilder.NativeMethodInfoPtr_InitIdentityConstraint_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669721);
			XsdBuilder.NativeMethodInfoPtr_BuildIdentityConstraint_Name_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669722);
			XsdBuilder.NativeMethodInfoPtr_BuildIdentityConstraint_Refer_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669723);
			XsdBuilder.NativeMethodInfoPtr_InitSelector_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669724);
			XsdBuilder.NativeMethodInfoPtr_BuildSelector_XPath_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669725);
			XsdBuilder.NativeMethodInfoPtr_InitField_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669726);
			XsdBuilder.NativeMethodInfoPtr_BuildField_XPath_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669727);
			XsdBuilder.NativeMethodInfoPtr_InitAnnotation_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669728);
			XsdBuilder.NativeMethodInfoPtr_InitAppinfo_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669729);
			XsdBuilder.NativeMethodInfoPtr_BuildAppinfo_Source_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669730);
			XsdBuilder.NativeMethodInfoPtr_EndAppinfo_Private_Static_Void_XsdBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669731);
			XsdBuilder.NativeMethodInfoPtr_InitDocumentation_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669732);
			XsdBuilder.NativeMethodInfoPtr_BuildDocumentation_Source_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669733);
			XsdBuilder.NativeMethodInfoPtr_BuildDocumentation_XmlLang_Private_Static_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669734);
			XsdBuilder.NativeMethodInfoPtr_EndDocumentation_Private_Static_Void_XsdBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669735);
			XsdBuilder.NativeMethodInfoPtr_AddAttribute_Private_Void_XmlSchemaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669736);
			XsdBuilder.NativeMethodInfoPtr_AddParticle_Private_Void_XmlSchemaParticle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669737);
			XsdBuilder.NativeMethodInfoPtr_GetNextState_Private_Boolean_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669738);
			XsdBuilder.NativeMethodInfoPtr_IsSkipableElement_Private_Boolean_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669739);
			XsdBuilder.NativeMethodInfoPtr_SetMinOccurs_Private_Void_XmlSchemaParticle_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669740);
			XsdBuilder.NativeMethodInfoPtr_SetMaxOccurs_Private_Void_XmlSchemaParticle_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669741);
			XsdBuilder.NativeMethodInfoPtr_ParseBoolean_Private_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669742);
			XsdBuilder.NativeMethodInfoPtr_ParseEnum_Private_Int32_String_String_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669743);
			XsdBuilder.NativeMethodInfoPtr_ParseQName_Private_XmlQualifiedName_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669744);
			XsdBuilder.NativeMethodInfoPtr_ParseBlockFinalEnum_Private_Int32_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669745);
			XsdBuilder.NativeMethodInfoPtr_ParseUriReference_Private_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669746);
			XsdBuilder.NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669747);
			XsdBuilder.NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669748);
			XsdBuilder.NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_Il2CppStringArray_XmlSeverityType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669749);
			XsdBuilder.NativeMethodInfoPtr_SendValidationEvent_Private_Void_XmlSchemaException_XmlSeverityType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669750);
			XsdBuilder.NativeMethodInfoPtr_SendValidationEvent_Private_Void_XmlSchemaException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669751);
			XsdBuilder.NativeMethodInfoPtr_RecordPosition_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, 100669752);
		}

		// Token: 0x06002FD1 RID: 12241 RVA: 0x000CF5B4 File Offset: 0x000CD7B4
		public XsdBuilder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000FA8 RID: 4008
		// (get) Token: 0x06002FD2 RID: 12242 RVA: 0x001043E4 File Offset: 0x001025E4
		// (set) Token: 0x06002FD3 RID: 12243 RVA: 0x0010440F File Offset: 0x0010260F
		public unsafe static Il2CppStructArray<XsdBuilder.State> SchemaElement
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_SchemaElement, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XsdBuilder.State>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_SchemaElement, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FA9 RID: 4009
		// (get) Token: 0x06002FD4 RID: 12244 RVA: 0x00104424 File Offset: 0x00102624
		// (set) Token: 0x06002FD5 RID: 12245 RVA: 0x0010444F File Offset: 0x0010264F
		public unsafe static Il2CppStructArray<XsdBuilder.State> SchemaSubelements
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_SchemaSubelements, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XsdBuilder.State>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_SchemaSubelements, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FAA RID: 4010
		// (get) Token: 0x06002FD6 RID: 12246 RVA: 0x00104464 File Offset: 0x00102664
		// (set) Token: 0x06002FD7 RID: 12247 RVA: 0x0010448F File Offset: 0x0010268F
		public unsafe static Il2CppStructArray<XsdBuilder.State> AttributeSubelements
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_AttributeSubelements, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XsdBuilder.State>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_AttributeSubelements, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FAB RID: 4011
		// (get) Token: 0x06002FD8 RID: 12248 RVA: 0x001044A4 File Offset: 0x001026A4
		// (set) Token: 0x06002FD9 RID: 12249 RVA: 0x001044CF File Offset: 0x001026CF
		public unsafe static Il2CppStructArray<XsdBuilder.State> ElementSubelements
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_ElementSubelements, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XsdBuilder.State>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_ElementSubelements, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FAC RID: 4012
		// (get) Token: 0x06002FDA RID: 12250 RVA: 0x001044E4 File Offset: 0x001026E4
		// (set) Token: 0x06002FDB RID: 12251 RVA: 0x0010450F File Offset: 0x0010270F
		public unsafe static Il2CppStructArray<XsdBuilder.State> ComplexTypeSubelements
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_ComplexTypeSubelements, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XsdBuilder.State>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_ComplexTypeSubelements, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FAD RID: 4013
		// (get) Token: 0x06002FDC RID: 12252 RVA: 0x00104524 File Offset: 0x00102724
		// (set) Token: 0x06002FDD RID: 12253 RVA: 0x0010454F File Offset: 0x0010274F
		public unsafe static Il2CppStructArray<XsdBuilder.State> SimpleContentSubelements
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_SimpleContentSubelements, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XsdBuilder.State>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_SimpleContentSubelements, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FAE RID: 4014
		// (get) Token: 0x06002FDE RID: 12254 RVA: 0x00104564 File Offset: 0x00102764
		// (set) Token: 0x06002FDF RID: 12255 RVA: 0x0010458F File Offset: 0x0010278F
		public unsafe static Il2CppStructArray<XsdBuilder.State> SimpleContentExtensionSubelements
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_SimpleContentExtensionSubelements, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XsdBuilder.State>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_SimpleContentExtensionSubelements, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FAF RID: 4015
		// (get) Token: 0x06002FE0 RID: 12256 RVA: 0x001045A4 File Offset: 0x001027A4
		// (set) Token: 0x06002FE1 RID: 12257 RVA: 0x001045CF File Offset: 0x001027CF
		public unsafe static Il2CppStructArray<XsdBuilder.State> SimpleContentRestrictionSubelements
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_SimpleContentRestrictionSubelements, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XsdBuilder.State>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_SimpleContentRestrictionSubelements, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FB0 RID: 4016
		// (get) Token: 0x06002FE2 RID: 12258 RVA: 0x001045E4 File Offset: 0x001027E4
		// (set) Token: 0x06002FE3 RID: 12259 RVA: 0x0010460F File Offset: 0x0010280F
		public unsafe static Il2CppStructArray<XsdBuilder.State> ComplexContentSubelements
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_ComplexContentSubelements, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XsdBuilder.State>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_ComplexContentSubelements, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FB1 RID: 4017
		// (get) Token: 0x06002FE4 RID: 12260 RVA: 0x00104624 File Offset: 0x00102824
		// (set) Token: 0x06002FE5 RID: 12261 RVA: 0x0010464F File Offset: 0x0010284F
		public unsafe static Il2CppStructArray<XsdBuilder.State> ComplexContentExtensionSubelements
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_ComplexContentExtensionSubelements, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XsdBuilder.State>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_ComplexContentExtensionSubelements, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FB2 RID: 4018
		// (get) Token: 0x06002FE6 RID: 12262 RVA: 0x00104664 File Offset: 0x00102864
		// (set) Token: 0x06002FE7 RID: 12263 RVA: 0x0010468F File Offset: 0x0010288F
		public unsafe static Il2CppStructArray<XsdBuilder.State> ComplexContentRestrictionSubelements
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_ComplexContentRestrictionSubelements, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XsdBuilder.State>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_ComplexContentRestrictionSubelements, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FB3 RID: 4019
		// (get) Token: 0x06002FE8 RID: 12264 RVA: 0x001046A4 File Offset: 0x001028A4
		// (set) Token: 0x06002FE9 RID: 12265 RVA: 0x001046CF File Offset: 0x001028CF
		public unsafe static Il2CppStructArray<XsdBuilder.State> SimpleTypeSubelements
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_SimpleTypeSubelements, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XsdBuilder.State>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_SimpleTypeSubelements, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FB4 RID: 4020
		// (get) Token: 0x06002FEA RID: 12266 RVA: 0x001046E4 File Offset: 0x001028E4
		// (set) Token: 0x06002FEB RID: 12267 RVA: 0x0010470F File Offset: 0x0010290F
		public unsafe static Il2CppStructArray<XsdBuilder.State> SimpleTypeRestrictionSubelements
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_SimpleTypeRestrictionSubelements, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XsdBuilder.State>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_SimpleTypeRestrictionSubelements, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FB5 RID: 4021
		// (get) Token: 0x06002FEC RID: 12268 RVA: 0x00104724 File Offset: 0x00102924
		// (set) Token: 0x06002FED RID: 12269 RVA: 0x0010474F File Offset: 0x0010294F
		public unsafe static Il2CppStructArray<XsdBuilder.State> SimpleTypeListSubelements
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_SimpleTypeListSubelements, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XsdBuilder.State>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_SimpleTypeListSubelements, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FB6 RID: 4022
		// (get) Token: 0x06002FEE RID: 12270 RVA: 0x00104764 File Offset: 0x00102964
		// (set) Token: 0x06002FEF RID: 12271 RVA: 0x0010478F File Offset: 0x0010298F
		public unsafe static Il2CppStructArray<XsdBuilder.State> SimpleTypeUnionSubelements
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_SimpleTypeUnionSubelements, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XsdBuilder.State>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_SimpleTypeUnionSubelements, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FB7 RID: 4023
		// (get) Token: 0x06002FF0 RID: 12272 RVA: 0x001047A4 File Offset: 0x001029A4
		// (set) Token: 0x06002FF1 RID: 12273 RVA: 0x001047CF File Offset: 0x001029CF
		public unsafe static Il2CppStructArray<XsdBuilder.State> RedefineSubelements
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_RedefineSubelements, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XsdBuilder.State>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_RedefineSubelements, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FB8 RID: 4024
		// (get) Token: 0x06002FF2 RID: 12274 RVA: 0x001047E4 File Offset: 0x001029E4
		// (set) Token: 0x06002FF3 RID: 12275 RVA: 0x0010480F File Offset: 0x00102A0F
		public unsafe static Il2CppStructArray<XsdBuilder.State> AttributeGroupSubelements
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_AttributeGroupSubelements, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XsdBuilder.State>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_AttributeGroupSubelements, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FB9 RID: 4025
		// (get) Token: 0x06002FF4 RID: 12276 RVA: 0x00104824 File Offset: 0x00102A24
		// (set) Token: 0x06002FF5 RID: 12277 RVA: 0x0010484F File Offset: 0x00102A4F
		public unsafe static Il2CppStructArray<XsdBuilder.State> GroupSubelements
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_GroupSubelements, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XsdBuilder.State>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_GroupSubelements, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FBA RID: 4026
		// (get) Token: 0x06002FF6 RID: 12278 RVA: 0x00104864 File Offset: 0x00102A64
		// (set) Token: 0x06002FF7 RID: 12279 RVA: 0x0010488F File Offset: 0x00102A8F
		public unsafe static Il2CppStructArray<XsdBuilder.State> AllSubelements
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_AllSubelements, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XsdBuilder.State>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_AllSubelements, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FBB RID: 4027
		// (get) Token: 0x06002FF8 RID: 12280 RVA: 0x001048A4 File Offset: 0x00102AA4
		// (set) Token: 0x06002FF9 RID: 12281 RVA: 0x001048CF File Offset: 0x00102ACF
		public unsafe static Il2CppStructArray<XsdBuilder.State> ChoiceSequenceSubelements
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_ChoiceSequenceSubelements, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XsdBuilder.State>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_ChoiceSequenceSubelements, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FBC RID: 4028
		// (get) Token: 0x06002FFA RID: 12282 RVA: 0x001048E4 File Offset: 0x00102AE4
		// (set) Token: 0x06002FFB RID: 12283 RVA: 0x0010490F File Offset: 0x00102B0F
		public unsafe static Il2CppStructArray<XsdBuilder.State> IdentityConstraintSubelements
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_IdentityConstraintSubelements, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XsdBuilder.State>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_IdentityConstraintSubelements, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FBD RID: 4029
		// (get) Token: 0x06002FFC RID: 12284 RVA: 0x00104924 File Offset: 0x00102B24
		// (set) Token: 0x06002FFD RID: 12285 RVA: 0x0010494F File Offset: 0x00102B4F
		public unsafe static Il2CppStructArray<XsdBuilder.State> AnnotationSubelements
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_AnnotationSubelements, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XsdBuilder.State>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_AnnotationSubelements, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FBE RID: 4030
		// (get) Token: 0x06002FFE RID: 12286 RVA: 0x00104964 File Offset: 0x00102B64
		// (set) Token: 0x06002FFF RID: 12287 RVA: 0x0010498F File Offset: 0x00102B8F
		public unsafe static Il2CppStructArray<XsdBuilder.State> AnnotatedSubelements
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_AnnotatedSubelements, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XsdBuilder.State>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_AnnotatedSubelements, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FBF RID: 4031
		// (get) Token: 0x06003000 RID: 12288 RVA: 0x001049A4 File Offset: 0x00102BA4
		// (set) Token: 0x06003001 RID: 12289 RVA: 0x001049CF File Offset: 0x00102BCF
		public unsafe static Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry> SchemaAttributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_SchemaAttributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_SchemaAttributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FC0 RID: 4032
		// (get) Token: 0x06003002 RID: 12290 RVA: 0x001049E4 File Offset: 0x00102BE4
		// (set) Token: 0x06003003 RID: 12291 RVA: 0x00104A0F File Offset: 0x00102C0F
		public unsafe static Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry> AttributeAttributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_AttributeAttributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_AttributeAttributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FC1 RID: 4033
		// (get) Token: 0x06003004 RID: 12292 RVA: 0x00104A24 File Offset: 0x00102C24
		// (set) Token: 0x06003005 RID: 12293 RVA: 0x00104A4F File Offset: 0x00102C4F
		public unsafe static Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry> ElementAttributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_ElementAttributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_ElementAttributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FC2 RID: 4034
		// (get) Token: 0x06003006 RID: 12294 RVA: 0x00104A64 File Offset: 0x00102C64
		// (set) Token: 0x06003007 RID: 12295 RVA: 0x00104A8F File Offset: 0x00102C8F
		public unsafe static Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry> ComplexTypeAttributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_ComplexTypeAttributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_ComplexTypeAttributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FC3 RID: 4035
		// (get) Token: 0x06003008 RID: 12296 RVA: 0x00104AA4 File Offset: 0x00102CA4
		// (set) Token: 0x06003009 RID: 12297 RVA: 0x00104ACF File Offset: 0x00102CCF
		public unsafe static Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry> SimpleContentAttributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_SimpleContentAttributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_SimpleContentAttributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FC4 RID: 4036
		// (get) Token: 0x0600300A RID: 12298 RVA: 0x00104AE4 File Offset: 0x00102CE4
		// (set) Token: 0x0600300B RID: 12299 RVA: 0x00104B0F File Offset: 0x00102D0F
		public unsafe static Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry> SimpleContentExtensionAttributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_SimpleContentExtensionAttributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_SimpleContentExtensionAttributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FC5 RID: 4037
		// (get) Token: 0x0600300C RID: 12300 RVA: 0x00104B24 File Offset: 0x00102D24
		// (set) Token: 0x0600300D RID: 12301 RVA: 0x00104B4F File Offset: 0x00102D4F
		public unsafe static Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry> SimpleContentRestrictionAttributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_SimpleContentRestrictionAttributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_SimpleContentRestrictionAttributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FC6 RID: 4038
		// (get) Token: 0x0600300E RID: 12302 RVA: 0x00104B64 File Offset: 0x00102D64
		// (set) Token: 0x0600300F RID: 12303 RVA: 0x00104B8F File Offset: 0x00102D8F
		public unsafe static Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry> ComplexContentAttributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_ComplexContentAttributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_ComplexContentAttributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FC7 RID: 4039
		// (get) Token: 0x06003010 RID: 12304 RVA: 0x00104BA4 File Offset: 0x00102DA4
		// (set) Token: 0x06003011 RID: 12305 RVA: 0x00104BCF File Offset: 0x00102DCF
		public unsafe static Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry> ComplexContentExtensionAttributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_ComplexContentExtensionAttributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_ComplexContentExtensionAttributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FC8 RID: 4040
		// (get) Token: 0x06003012 RID: 12306 RVA: 0x00104BE4 File Offset: 0x00102DE4
		// (set) Token: 0x06003013 RID: 12307 RVA: 0x00104C0F File Offset: 0x00102E0F
		public unsafe static Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry> ComplexContentRestrictionAttributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_ComplexContentRestrictionAttributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_ComplexContentRestrictionAttributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FC9 RID: 4041
		// (get) Token: 0x06003014 RID: 12308 RVA: 0x00104C24 File Offset: 0x00102E24
		// (set) Token: 0x06003015 RID: 12309 RVA: 0x00104C4F File Offset: 0x00102E4F
		public unsafe static Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry> SimpleTypeAttributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_SimpleTypeAttributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_SimpleTypeAttributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FCA RID: 4042
		// (get) Token: 0x06003016 RID: 12310 RVA: 0x00104C64 File Offset: 0x00102E64
		// (set) Token: 0x06003017 RID: 12311 RVA: 0x00104C8F File Offset: 0x00102E8F
		public unsafe static Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry> SimpleTypeRestrictionAttributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_SimpleTypeRestrictionAttributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_SimpleTypeRestrictionAttributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FCB RID: 4043
		// (get) Token: 0x06003018 RID: 12312 RVA: 0x00104CA4 File Offset: 0x00102EA4
		// (set) Token: 0x06003019 RID: 12313 RVA: 0x00104CCF File Offset: 0x00102ECF
		public unsafe static Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry> SimpleTypeUnionAttributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_SimpleTypeUnionAttributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_SimpleTypeUnionAttributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FCC RID: 4044
		// (get) Token: 0x0600301A RID: 12314 RVA: 0x00104CE4 File Offset: 0x00102EE4
		// (set) Token: 0x0600301B RID: 12315 RVA: 0x00104D0F File Offset: 0x00102F0F
		public unsafe static Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry> SimpleTypeListAttributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_SimpleTypeListAttributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_SimpleTypeListAttributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FCD RID: 4045
		// (get) Token: 0x0600301C RID: 12316 RVA: 0x00104D24 File Offset: 0x00102F24
		// (set) Token: 0x0600301D RID: 12317 RVA: 0x00104D4F File Offset: 0x00102F4F
		public unsafe static Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry> AttributeGroupAttributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_AttributeGroupAttributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_AttributeGroupAttributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FCE RID: 4046
		// (get) Token: 0x0600301E RID: 12318 RVA: 0x00104D64 File Offset: 0x00102F64
		// (set) Token: 0x0600301F RID: 12319 RVA: 0x00104D8F File Offset: 0x00102F8F
		public unsafe static Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry> AttributeGroupRefAttributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_AttributeGroupRefAttributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_AttributeGroupRefAttributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FCF RID: 4047
		// (get) Token: 0x06003020 RID: 12320 RVA: 0x00104DA4 File Offset: 0x00102FA4
		// (set) Token: 0x06003021 RID: 12321 RVA: 0x00104DCF File Offset: 0x00102FCF
		public unsafe static Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry> GroupAttributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_GroupAttributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_GroupAttributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FD0 RID: 4048
		// (get) Token: 0x06003022 RID: 12322 RVA: 0x00104DE4 File Offset: 0x00102FE4
		// (set) Token: 0x06003023 RID: 12323 RVA: 0x00104E0F File Offset: 0x0010300F
		public unsafe static Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry> GroupRefAttributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_GroupRefAttributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_GroupRefAttributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FD1 RID: 4049
		// (get) Token: 0x06003024 RID: 12324 RVA: 0x00104E24 File Offset: 0x00103024
		// (set) Token: 0x06003025 RID: 12325 RVA: 0x00104E4F File Offset: 0x0010304F
		public unsafe static Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry> ParticleAttributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_ParticleAttributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_ParticleAttributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FD2 RID: 4050
		// (get) Token: 0x06003026 RID: 12326 RVA: 0x00104E64 File Offset: 0x00103064
		// (set) Token: 0x06003027 RID: 12327 RVA: 0x00104E8F File Offset: 0x0010308F
		public unsafe static Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry> AnyAttributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_AnyAttributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_AnyAttributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FD3 RID: 4051
		// (get) Token: 0x06003028 RID: 12328 RVA: 0x00104EA4 File Offset: 0x001030A4
		// (set) Token: 0x06003029 RID: 12329 RVA: 0x00104ECF File Offset: 0x001030CF
		public unsafe static Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry> IdentityConstraintAttributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_IdentityConstraintAttributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_IdentityConstraintAttributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FD4 RID: 4052
		// (get) Token: 0x0600302A RID: 12330 RVA: 0x00104EE4 File Offset: 0x001030E4
		// (set) Token: 0x0600302B RID: 12331 RVA: 0x00104F0F File Offset: 0x0010310F
		public unsafe static Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry> SelectorAttributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_SelectorAttributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_SelectorAttributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FD5 RID: 4053
		// (get) Token: 0x0600302C RID: 12332 RVA: 0x00104F24 File Offset: 0x00103124
		// (set) Token: 0x0600302D RID: 12333 RVA: 0x00104F4F File Offset: 0x0010314F
		public unsafe static Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry> FieldAttributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_FieldAttributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_FieldAttributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FD6 RID: 4054
		// (get) Token: 0x0600302E RID: 12334 RVA: 0x00104F64 File Offset: 0x00103164
		// (set) Token: 0x0600302F RID: 12335 RVA: 0x00104F8F File Offset: 0x0010318F
		public unsafe static Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry> NotationAttributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_NotationAttributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_NotationAttributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FD7 RID: 4055
		// (get) Token: 0x06003030 RID: 12336 RVA: 0x00104FA4 File Offset: 0x001031A4
		// (set) Token: 0x06003031 RID: 12337 RVA: 0x00104FCF File Offset: 0x001031CF
		public unsafe static Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry> IncludeAttributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_IncludeAttributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_IncludeAttributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FD8 RID: 4056
		// (get) Token: 0x06003032 RID: 12338 RVA: 0x00104FE4 File Offset: 0x001031E4
		// (set) Token: 0x06003033 RID: 12339 RVA: 0x0010500F File Offset: 0x0010320F
		public unsafe static Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry> ImportAttributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_ImportAttributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_ImportAttributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FD9 RID: 4057
		// (get) Token: 0x06003034 RID: 12340 RVA: 0x00105024 File Offset: 0x00103224
		// (set) Token: 0x06003035 RID: 12341 RVA: 0x0010504F File Offset: 0x0010324F
		public unsafe static Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry> FacetAttributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_FacetAttributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_FacetAttributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FDA RID: 4058
		// (get) Token: 0x06003036 RID: 12342 RVA: 0x00105064 File Offset: 0x00103264
		// (set) Token: 0x06003037 RID: 12343 RVA: 0x0010508F File Offset: 0x0010328F
		public unsafe static Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry> AnyAttributeAttributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_AnyAttributeAttributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_AnyAttributeAttributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FDB RID: 4059
		// (get) Token: 0x06003038 RID: 12344 RVA: 0x001050A4 File Offset: 0x001032A4
		// (set) Token: 0x06003039 RID: 12345 RVA: 0x001050CF File Offset: 0x001032CF
		public unsafe static Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry> DocumentationAttributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_DocumentationAttributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_DocumentationAttributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FDC RID: 4060
		// (get) Token: 0x0600303A RID: 12346 RVA: 0x001050E4 File Offset: 0x001032E4
		// (set) Token: 0x0600303B RID: 12347 RVA: 0x0010510F File Offset: 0x0010330F
		public unsafe static Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry> AppinfoAttributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_AppinfoAttributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_AppinfoAttributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FDD RID: 4061
		// (get) Token: 0x0600303C RID: 12348 RVA: 0x00105124 File Offset: 0x00103324
		// (set) Token: 0x0600303D RID: 12349 RVA: 0x0010514F File Offset: 0x0010334F
		public unsafe static Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry> RedefineAttributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_RedefineAttributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_RedefineAttributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FDE RID: 4062
		// (get) Token: 0x0600303E RID: 12350 RVA: 0x00105164 File Offset: 0x00103364
		// (set) Token: 0x0600303F RID: 12351 RVA: 0x0010518F File Offset: 0x0010338F
		public unsafe static Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry> AnnotationAttributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_AnnotationAttributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_AnnotationAttributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FDF RID: 4063
		// (get) Token: 0x06003040 RID: 12352 RVA: 0x001051A4 File Offset: 0x001033A4
		// (set) Token: 0x06003041 RID: 12353 RVA: 0x001051CF File Offset: 0x001033CF
		public unsafe static Il2CppReferenceArray<XsdBuilder.XsdEntry> SchemaEntries
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_SchemaEntries, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XsdBuilder.XsdEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_SchemaEntries, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FE0 RID: 4064
		// (get) Token: 0x06003042 RID: 12354 RVA: 0x001051E4 File Offset: 0x001033E4
		// (set) Token: 0x06003043 RID: 12355 RVA: 0x0010520F File Offset: 0x0010340F
		public unsafe static Il2CppStructArray<int> DerivationMethodValues
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_DerivationMethodValues, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_DerivationMethodValues, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FE1 RID: 4065
		// (get) Token: 0x06003044 RID: 12356 RVA: 0x00105224 File Offset: 0x00103424
		// (set) Token: 0x06003045 RID: 12357 RVA: 0x0010524F File Offset: 0x0010344F
		public unsafe static Il2CppStringArray DerivationMethodStrings
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_DerivationMethodStrings, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_DerivationMethodStrings, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FE2 RID: 4066
		// (get) Token: 0x06003046 RID: 12358 RVA: 0x00105264 File Offset: 0x00103464
		// (set) Token: 0x06003047 RID: 12359 RVA: 0x0010528F File Offset: 0x0010348F
		public unsafe static Il2CppStringArray FormStringValues
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_FormStringValues, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_FormStringValues, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FE3 RID: 4067
		// (get) Token: 0x06003048 RID: 12360 RVA: 0x001052A4 File Offset: 0x001034A4
		// (set) Token: 0x06003049 RID: 12361 RVA: 0x001052CF File Offset: 0x001034CF
		public unsafe static Il2CppStringArray UseStringValues
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_UseStringValues, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_UseStringValues, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FE4 RID: 4068
		// (get) Token: 0x0600304A RID: 12362 RVA: 0x001052E4 File Offset: 0x001034E4
		// (set) Token: 0x0600304B RID: 12363 RVA: 0x0010530F File Offset: 0x0010350F
		public unsafe static Il2CppStringArray ProcessContentsStringValues
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdBuilder.NativeFieldInfoPtr_ProcessContentsStringValues, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdBuilder.NativeFieldInfoPtr_ProcessContentsStringValues, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FE5 RID: 4069
		// (get) Token: 0x0600304C RID: 12364 RVA: 0x00105324 File Offset: 0x00103524
		// (set) Token: 0x0600304D RID: 12365 RVA: 0x00105358 File Offset: 0x00103558
		public unsafe XmlReader reader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_reader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlReader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_reader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FE6 RID: 4070
		// (get) Token: 0x0600304E RID: 12366 RVA: 0x00105380 File Offset: 0x00103580
		// (set) Token: 0x0600304F RID: 12367 RVA: 0x001053B4 File Offset: 0x001035B4
		public unsafe PositionInfo positionInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_positionInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PositionInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_positionInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FE7 RID: 4071
		// (get) Token: 0x06003050 RID: 12368 RVA: 0x001053DC File Offset: 0x001035DC
		// (set) Token: 0x06003051 RID: 12369 RVA: 0x00105410 File Offset: 0x00103610
		public unsafe XsdBuilder.XsdEntry currentEntry
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_currentEntry);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XsdBuilder.XsdEntry>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_currentEntry), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FE8 RID: 4072
		// (get) Token: 0x06003052 RID: 12370 RVA: 0x00105438 File Offset: 0x00103638
		// (set) Token: 0x06003053 RID: 12371 RVA: 0x0010546C File Offset: 0x0010366C
		public unsafe XsdBuilder.XsdEntry nextEntry
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_nextEntry);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XsdBuilder.XsdEntry>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_nextEntry), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FE9 RID: 4073
		// (get) Token: 0x06003054 RID: 12372 RVA: 0x00105494 File Offset: 0x00103694
		// (set) Token: 0x06003055 RID: 12373 RVA: 0x001054BC File Offset: 0x001036BC
		public unsafe bool hasChild
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_hasChild);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_hasChild)) = value;
			}
		}

		// Token: 0x17000FEA RID: 4074
		// (get) Token: 0x06003056 RID: 12374 RVA: 0x001054E0 File Offset: 0x001036E0
		// (set) Token: 0x06003057 RID: 12375 RVA: 0x00105514 File Offset: 0x00103714
		public unsafe HWStack stateHistory
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_stateHistory);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HWStack>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_stateHistory), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FEB RID: 4075
		// (get) Token: 0x06003058 RID: 12376 RVA: 0x0010553C File Offset: 0x0010373C
		// (set) Token: 0x06003059 RID: 12377 RVA: 0x00105570 File Offset: 0x00103770
		public unsafe Stack containerStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_containerStack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stack>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_containerStack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FEC RID: 4076
		// (get) Token: 0x0600305A RID: 12378 RVA: 0x00105598 File Offset: 0x00103798
		// (set) Token: 0x0600305B RID: 12379 RVA: 0x001055CC File Offset: 0x001037CC
		public unsafe XmlNameTable nameTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_nameTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlNameTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_nameTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FED RID: 4077
		// (get) Token: 0x0600305C RID: 12380 RVA: 0x001055F4 File Offset: 0x001037F4
		// (set) Token: 0x0600305D RID: 12381 RVA: 0x00105628 File Offset: 0x00103828
		public unsafe SchemaNames schemaNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_schemaNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SchemaNames>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_schemaNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FEE RID: 4078
		// (get) Token: 0x0600305E RID: 12382 RVA: 0x00105650 File Offset: 0x00103850
		// (set) Token: 0x0600305F RID: 12383 RVA: 0x00105684 File Offset: 0x00103884
		public unsafe XmlNamespaceManager namespaceManager
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_namespaceManager);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlNamespaceManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_namespaceManager), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FEF RID: 4079
		// (get) Token: 0x06003060 RID: 12384 RVA: 0x001056AC File Offset: 0x001038AC
		// (set) Token: 0x06003061 RID: 12385 RVA: 0x001056D4 File Offset: 0x001038D4
		public unsafe bool canIncludeImport
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_canIncludeImport);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_canIncludeImport)) = value;
			}
		}

		// Token: 0x17000FF0 RID: 4080
		// (get) Token: 0x06003062 RID: 12386 RVA: 0x001056F8 File Offset: 0x001038F8
		// (set) Token: 0x06003063 RID: 12387 RVA: 0x0010572C File Offset: 0x0010392C
		public unsafe XmlSchema schema
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_schema);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchema>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_schema), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FF1 RID: 4081
		// (get) Token: 0x06003064 RID: 12388 RVA: 0x00105754 File Offset: 0x00103954
		// (set) Token: 0x06003065 RID: 12389 RVA: 0x00105788 File Offset: 0x00103988
		public unsafe XmlSchemaObject xso
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_xso);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_xso), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FF2 RID: 4082
		// (get) Token: 0x06003066 RID: 12390 RVA: 0x001057B0 File Offset: 0x001039B0
		// (set) Token: 0x06003067 RID: 12391 RVA: 0x001057E4 File Offset: 0x001039E4
		public unsafe XmlSchemaElement element
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_element);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_element), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FF3 RID: 4083
		// (get) Token: 0x06003068 RID: 12392 RVA: 0x0010580C File Offset: 0x00103A0C
		// (set) Token: 0x06003069 RID: 12393 RVA: 0x00105840 File Offset: 0x00103A40
		public unsafe XmlSchemaAny anyElement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_anyElement);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaAny>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_anyElement), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FF4 RID: 4084
		// (get) Token: 0x0600306A RID: 12394 RVA: 0x00105868 File Offset: 0x00103A68
		// (set) Token: 0x0600306B RID: 12395 RVA: 0x0010589C File Offset: 0x00103A9C
		public unsafe XmlSchemaAttribute attribute
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_attribute);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaAttribute>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_attribute), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FF5 RID: 4085
		// (get) Token: 0x0600306C RID: 12396 RVA: 0x001058C4 File Offset: 0x00103AC4
		// (set) Token: 0x0600306D RID: 12397 RVA: 0x001058F8 File Offset: 0x00103AF8
		public unsafe XmlSchemaAnyAttribute anyAttribute
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_anyAttribute);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaAnyAttribute>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_anyAttribute), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FF6 RID: 4086
		// (get) Token: 0x0600306E RID: 12398 RVA: 0x00105920 File Offset: 0x00103B20
		// (set) Token: 0x0600306F RID: 12399 RVA: 0x00105954 File Offset: 0x00103B54
		public unsafe XmlSchemaComplexType complexType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_complexType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaComplexType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_complexType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FF7 RID: 4087
		// (get) Token: 0x06003070 RID: 12400 RVA: 0x0010597C File Offset: 0x00103B7C
		// (set) Token: 0x06003071 RID: 12401 RVA: 0x001059B0 File Offset: 0x00103BB0
		public unsafe XmlSchemaSimpleType simpleType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_simpleType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaSimpleType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_simpleType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FF8 RID: 4088
		// (get) Token: 0x06003072 RID: 12402 RVA: 0x001059D8 File Offset: 0x00103BD8
		// (set) Token: 0x06003073 RID: 12403 RVA: 0x00105A0C File Offset: 0x00103C0C
		public unsafe XmlSchemaComplexContent complexContent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_complexContent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaComplexContent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_complexContent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FF9 RID: 4089
		// (get) Token: 0x06003074 RID: 12404 RVA: 0x00105A34 File Offset: 0x00103C34
		// (set) Token: 0x06003075 RID: 12405 RVA: 0x00105A68 File Offset: 0x00103C68
		public unsafe XmlSchemaComplexContentExtension complexContentExtension
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_complexContentExtension);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaComplexContentExtension>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_complexContentExtension), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FFA RID: 4090
		// (get) Token: 0x06003076 RID: 12406 RVA: 0x00105A90 File Offset: 0x00103C90
		// (set) Token: 0x06003077 RID: 12407 RVA: 0x00105AC4 File Offset: 0x00103CC4
		public unsafe XmlSchemaComplexContentRestriction complexContentRestriction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_complexContentRestriction);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaComplexContentRestriction>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_complexContentRestriction), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FFB RID: 4091
		// (get) Token: 0x06003078 RID: 12408 RVA: 0x00105AEC File Offset: 0x00103CEC
		// (set) Token: 0x06003079 RID: 12409 RVA: 0x00105B20 File Offset: 0x00103D20
		public unsafe XmlSchemaSimpleContent simpleContent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_simpleContent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaSimpleContent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_simpleContent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FFC RID: 4092
		// (get) Token: 0x0600307A RID: 12410 RVA: 0x00105B48 File Offset: 0x00103D48
		// (set) Token: 0x0600307B RID: 12411 RVA: 0x00105B7C File Offset: 0x00103D7C
		public unsafe XmlSchemaSimpleContentExtension simpleContentExtension
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_simpleContentExtension);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaSimpleContentExtension>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_simpleContentExtension), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FFD RID: 4093
		// (get) Token: 0x0600307C RID: 12412 RVA: 0x00105BA4 File Offset: 0x00103DA4
		// (set) Token: 0x0600307D RID: 12413 RVA: 0x00105BD8 File Offset: 0x00103DD8
		public unsafe XmlSchemaSimpleContentRestriction simpleContentRestriction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_simpleContentRestriction);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaSimpleContentRestriction>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_simpleContentRestriction), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FFE RID: 4094
		// (get) Token: 0x0600307E RID: 12414 RVA: 0x00105C00 File Offset: 0x00103E00
		// (set) Token: 0x0600307F RID: 12415 RVA: 0x00105C34 File Offset: 0x00103E34
		public unsafe XmlSchemaSimpleTypeUnion simpleTypeUnion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_simpleTypeUnion);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaSimpleTypeUnion>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_simpleTypeUnion), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FFF RID: 4095
		// (get) Token: 0x06003080 RID: 12416 RVA: 0x00105C5C File Offset: 0x00103E5C
		// (set) Token: 0x06003081 RID: 12417 RVA: 0x00105C90 File Offset: 0x00103E90
		public unsafe XmlSchemaSimpleTypeList simpleTypeList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_simpleTypeList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaSimpleTypeList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_simpleTypeList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001000 RID: 4096
		// (get) Token: 0x06003082 RID: 12418 RVA: 0x00105CB8 File Offset: 0x00103EB8
		// (set) Token: 0x06003083 RID: 12419 RVA: 0x00105CEC File Offset: 0x00103EEC
		public unsafe XmlSchemaSimpleTypeRestriction simpleTypeRestriction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_simpleTypeRestriction);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaSimpleTypeRestriction>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_simpleTypeRestriction), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001001 RID: 4097
		// (get) Token: 0x06003084 RID: 12420 RVA: 0x00105D14 File Offset: 0x00103F14
		// (set) Token: 0x06003085 RID: 12421 RVA: 0x00105D48 File Offset: 0x00103F48
		public unsafe XmlSchemaGroup group
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_group);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_group), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001002 RID: 4098
		// (get) Token: 0x06003086 RID: 12422 RVA: 0x00105D70 File Offset: 0x00103F70
		// (set) Token: 0x06003087 RID: 12423 RVA: 0x00105DA4 File Offset: 0x00103FA4
		public unsafe XmlSchemaGroupRef groupRef
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_groupRef);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaGroupRef>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_groupRef), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001003 RID: 4099
		// (get) Token: 0x06003088 RID: 12424 RVA: 0x00105DCC File Offset: 0x00103FCC
		// (set) Token: 0x06003089 RID: 12425 RVA: 0x00105E00 File Offset: 0x00104000
		public unsafe XmlSchemaAll all
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_all);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaAll>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_all), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001004 RID: 4100
		// (get) Token: 0x0600308A RID: 12426 RVA: 0x00105E28 File Offset: 0x00104028
		// (set) Token: 0x0600308B RID: 12427 RVA: 0x00105E5C File Offset: 0x0010405C
		public unsafe XmlSchemaChoice choice
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_choice);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaChoice>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_choice), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001005 RID: 4101
		// (get) Token: 0x0600308C RID: 12428 RVA: 0x00105E84 File Offset: 0x00104084
		// (set) Token: 0x0600308D RID: 12429 RVA: 0x00105EB8 File Offset: 0x001040B8
		public unsafe XmlSchemaSequence sequence
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_sequence);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaSequence>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_sequence), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001006 RID: 4102
		// (get) Token: 0x0600308E RID: 12430 RVA: 0x00105EE0 File Offset: 0x001040E0
		// (set) Token: 0x0600308F RID: 12431 RVA: 0x00105F14 File Offset: 0x00104114
		public unsafe XmlSchemaParticle particle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_particle);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaParticle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_particle), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001007 RID: 4103
		// (get) Token: 0x06003090 RID: 12432 RVA: 0x00105F3C File Offset: 0x0010413C
		// (set) Token: 0x06003091 RID: 12433 RVA: 0x00105F70 File Offset: 0x00104170
		public unsafe XmlSchemaAttributeGroup attributeGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_attributeGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaAttributeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_attributeGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001008 RID: 4104
		// (get) Token: 0x06003092 RID: 12434 RVA: 0x00105F98 File Offset: 0x00104198
		// (set) Token: 0x06003093 RID: 12435 RVA: 0x00105FCC File Offset: 0x001041CC
		public unsafe XmlSchemaAttributeGroupRef attributeGroupRef
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_attributeGroupRef);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaAttributeGroupRef>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_attributeGroupRef), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001009 RID: 4105
		// (get) Token: 0x06003094 RID: 12436 RVA: 0x00105FF4 File Offset: 0x001041F4
		// (set) Token: 0x06003095 RID: 12437 RVA: 0x00106028 File Offset: 0x00104228
		public unsafe XmlSchemaNotation notation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_notation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaNotation>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_notation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700100A RID: 4106
		// (get) Token: 0x06003096 RID: 12438 RVA: 0x00106050 File Offset: 0x00104250
		// (set) Token: 0x06003097 RID: 12439 RVA: 0x00106084 File Offset: 0x00104284
		public unsafe XmlSchemaIdentityConstraint identityConstraint
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_identityConstraint);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaIdentityConstraint>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_identityConstraint), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700100B RID: 4107
		// (get) Token: 0x06003098 RID: 12440 RVA: 0x001060AC File Offset: 0x001042AC
		// (set) Token: 0x06003099 RID: 12441 RVA: 0x001060E0 File Offset: 0x001042E0
		public unsafe XmlSchemaXPath xpath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_xpath);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaXPath>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_xpath), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700100C RID: 4108
		// (get) Token: 0x0600309A RID: 12442 RVA: 0x00106108 File Offset: 0x00104308
		// (set) Token: 0x0600309B RID: 12443 RVA: 0x0010613C File Offset: 0x0010433C
		public unsafe XmlSchemaInclude include
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_include);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaInclude>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_include), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700100D RID: 4109
		// (get) Token: 0x0600309C RID: 12444 RVA: 0x00106164 File Offset: 0x00104364
		// (set) Token: 0x0600309D RID: 12445 RVA: 0x00106198 File Offset: 0x00104398
		public unsafe XmlSchemaImport import
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_import);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaImport>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_import), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700100E RID: 4110
		// (get) Token: 0x0600309E RID: 12446 RVA: 0x001061C0 File Offset: 0x001043C0
		// (set) Token: 0x0600309F RID: 12447 RVA: 0x001061F4 File Offset: 0x001043F4
		public unsafe XmlSchemaAnnotation annotation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_annotation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaAnnotation>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_annotation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700100F RID: 4111
		// (get) Token: 0x060030A0 RID: 12448 RVA: 0x0010621C File Offset: 0x0010441C
		// (set) Token: 0x060030A1 RID: 12449 RVA: 0x00106250 File Offset: 0x00104450
		public unsafe XmlSchemaAppInfo appInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_appInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaAppInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_appInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001010 RID: 4112
		// (get) Token: 0x060030A2 RID: 12450 RVA: 0x00106278 File Offset: 0x00104478
		// (set) Token: 0x060030A3 RID: 12451 RVA: 0x001062AC File Offset: 0x001044AC
		public unsafe XmlSchemaDocumentation documentation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_documentation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaDocumentation>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_documentation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001011 RID: 4113
		// (get) Token: 0x060030A4 RID: 12452 RVA: 0x001062D4 File Offset: 0x001044D4
		// (set) Token: 0x060030A5 RID: 12453 RVA: 0x00106308 File Offset: 0x00104508
		public unsafe XmlSchemaFacet facet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_facet);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaFacet>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_facet), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001012 RID: 4114
		// (get) Token: 0x060030A6 RID: 12454 RVA: 0x00106330 File Offset: 0x00104530
		// (set) Token: 0x060030A7 RID: 12455 RVA: 0x00106364 File Offset: 0x00104564
		public unsafe Il2CppReferenceArray<XmlNode> markup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_markup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XmlNode>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_markup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001013 RID: 4115
		// (get) Token: 0x060030A8 RID: 12456 RVA: 0x0010638C File Offset: 0x0010458C
		// (set) Token: 0x060030A9 RID: 12457 RVA: 0x001063C0 File Offset: 0x001045C0
		public unsafe XmlSchemaRedefine redefine
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_redefine);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaRedefine>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_redefine), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001014 RID: 4116
		// (get) Token: 0x060030AA RID: 12458 RVA: 0x001063E8 File Offset: 0x001045E8
		// (set) Token: 0x060030AB RID: 12459 RVA: 0x0010641C File Offset: 0x0010461C
		public unsafe ValidationEventHandler validationEventHandler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_validationEventHandler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ValidationEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_validationEventHandler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001015 RID: 4117
		// (get) Token: 0x060030AC RID: 12460 RVA: 0x00106444 File Offset: 0x00104644
		// (set) Token: 0x060030AD RID: 12461 RVA: 0x00106478 File Offset: 0x00104678
		public unsafe ArrayList unhandledAttributes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_unhandledAttributes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_unhandledAttributes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001016 RID: 4118
		// (get) Token: 0x060030AE RID: 12462 RVA: 0x001064A0 File Offset: 0x001046A0
		// (set) Token: 0x060030AF RID: 12463 RVA: 0x001064D4 File Offset: 0x001046D4
		public unsafe Hashtable namespaces
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_namespaces);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.NativeFieldInfoPtr_namespaces), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002533 RID: 9523
		private static readonly IntPtr NativeFieldInfoPtr_SchemaElement;

		// Token: 0x04002534 RID: 9524
		private static readonly IntPtr NativeFieldInfoPtr_SchemaSubelements;

		// Token: 0x04002535 RID: 9525
		private static readonly IntPtr NativeFieldInfoPtr_AttributeSubelements;

		// Token: 0x04002536 RID: 9526
		private static readonly IntPtr NativeFieldInfoPtr_ElementSubelements;

		// Token: 0x04002537 RID: 9527
		private static readonly IntPtr NativeFieldInfoPtr_ComplexTypeSubelements;

		// Token: 0x04002538 RID: 9528
		private static readonly IntPtr NativeFieldInfoPtr_SimpleContentSubelements;

		// Token: 0x04002539 RID: 9529
		private static readonly IntPtr NativeFieldInfoPtr_SimpleContentExtensionSubelements;

		// Token: 0x0400253A RID: 9530
		private static readonly IntPtr NativeFieldInfoPtr_SimpleContentRestrictionSubelements;

		// Token: 0x0400253B RID: 9531
		private static readonly IntPtr NativeFieldInfoPtr_ComplexContentSubelements;

		// Token: 0x0400253C RID: 9532
		private static readonly IntPtr NativeFieldInfoPtr_ComplexContentExtensionSubelements;

		// Token: 0x0400253D RID: 9533
		private static readonly IntPtr NativeFieldInfoPtr_ComplexContentRestrictionSubelements;

		// Token: 0x0400253E RID: 9534
		private static readonly IntPtr NativeFieldInfoPtr_SimpleTypeSubelements;

		// Token: 0x0400253F RID: 9535
		private static readonly IntPtr NativeFieldInfoPtr_SimpleTypeRestrictionSubelements;

		// Token: 0x04002540 RID: 9536
		private static readonly IntPtr NativeFieldInfoPtr_SimpleTypeListSubelements;

		// Token: 0x04002541 RID: 9537
		private static readonly IntPtr NativeFieldInfoPtr_SimpleTypeUnionSubelements;

		// Token: 0x04002542 RID: 9538
		private static readonly IntPtr NativeFieldInfoPtr_RedefineSubelements;

		// Token: 0x04002543 RID: 9539
		private static readonly IntPtr NativeFieldInfoPtr_AttributeGroupSubelements;

		// Token: 0x04002544 RID: 9540
		private static readonly IntPtr NativeFieldInfoPtr_GroupSubelements;

		// Token: 0x04002545 RID: 9541
		private static readonly IntPtr NativeFieldInfoPtr_AllSubelements;

		// Token: 0x04002546 RID: 9542
		private static readonly IntPtr NativeFieldInfoPtr_ChoiceSequenceSubelements;

		// Token: 0x04002547 RID: 9543
		private static readonly IntPtr NativeFieldInfoPtr_IdentityConstraintSubelements;

		// Token: 0x04002548 RID: 9544
		private static readonly IntPtr NativeFieldInfoPtr_AnnotationSubelements;

		// Token: 0x04002549 RID: 9545
		private static readonly IntPtr NativeFieldInfoPtr_AnnotatedSubelements;

		// Token: 0x0400254A RID: 9546
		private static readonly IntPtr NativeFieldInfoPtr_SchemaAttributes;

		// Token: 0x0400254B RID: 9547
		private static readonly IntPtr NativeFieldInfoPtr_AttributeAttributes;

		// Token: 0x0400254C RID: 9548
		private static readonly IntPtr NativeFieldInfoPtr_ElementAttributes;

		// Token: 0x0400254D RID: 9549
		private static readonly IntPtr NativeFieldInfoPtr_ComplexTypeAttributes;

		// Token: 0x0400254E RID: 9550
		private static readonly IntPtr NativeFieldInfoPtr_SimpleContentAttributes;

		// Token: 0x0400254F RID: 9551
		private static readonly IntPtr NativeFieldInfoPtr_SimpleContentExtensionAttributes;

		// Token: 0x04002550 RID: 9552
		private static readonly IntPtr NativeFieldInfoPtr_SimpleContentRestrictionAttributes;

		// Token: 0x04002551 RID: 9553
		private static readonly IntPtr NativeFieldInfoPtr_ComplexContentAttributes;

		// Token: 0x04002552 RID: 9554
		private static readonly IntPtr NativeFieldInfoPtr_ComplexContentExtensionAttributes;

		// Token: 0x04002553 RID: 9555
		private static readonly IntPtr NativeFieldInfoPtr_ComplexContentRestrictionAttributes;

		// Token: 0x04002554 RID: 9556
		private static readonly IntPtr NativeFieldInfoPtr_SimpleTypeAttributes;

		// Token: 0x04002555 RID: 9557
		private static readonly IntPtr NativeFieldInfoPtr_SimpleTypeRestrictionAttributes;

		// Token: 0x04002556 RID: 9558
		private static readonly IntPtr NativeFieldInfoPtr_SimpleTypeUnionAttributes;

		// Token: 0x04002557 RID: 9559
		private static readonly IntPtr NativeFieldInfoPtr_SimpleTypeListAttributes;

		// Token: 0x04002558 RID: 9560
		private static readonly IntPtr NativeFieldInfoPtr_AttributeGroupAttributes;

		// Token: 0x04002559 RID: 9561
		private static readonly IntPtr NativeFieldInfoPtr_AttributeGroupRefAttributes;

		// Token: 0x0400255A RID: 9562
		private static readonly IntPtr NativeFieldInfoPtr_GroupAttributes;

		// Token: 0x0400255B RID: 9563
		private static readonly IntPtr NativeFieldInfoPtr_GroupRefAttributes;

		// Token: 0x0400255C RID: 9564
		private static readonly IntPtr NativeFieldInfoPtr_ParticleAttributes;

		// Token: 0x0400255D RID: 9565
		private static readonly IntPtr NativeFieldInfoPtr_AnyAttributes;

		// Token: 0x0400255E RID: 9566
		private static readonly IntPtr NativeFieldInfoPtr_IdentityConstraintAttributes;

		// Token: 0x0400255F RID: 9567
		private static readonly IntPtr NativeFieldInfoPtr_SelectorAttributes;

		// Token: 0x04002560 RID: 9568
		private static readonly IntPtr NativeFieldInfoPtr_FieldAttributes;

		// Token: 0x04002561 RID: 9569
		private static readonly IntPtr NativeFieldInfoPtr_NotationAttributes;

		// Token: 0x04002562 RID: 9570
		private static readonly IntPtr NativeFieldInfoPtr_IncludeAttributes;

		// Token: 0x04002563 RID: 9571
		private static readonly IntPtr NativeFieldInfoPtr_ImportAttributes;

		// Token: 0x04002564 RID: 9572
		private static readonly IntPtr NativeFieldInfoPtr_FacetAttributes;

		// Token: 0x04002565 RID: 9573
		private static readonly IntPtr NativeFieldInfoPtr_AnyAttributeAttributes;

		// Token: 0x04002566 RID: 9574
		private static readonly IntPtr NativeFieldInfoPtr_DocumentationAttributes;

		// Token: 0x04002567 RID: 9575
		private static readonly IntPtr NativeFieldInfoPtr_AppinfoAttributes;

		// Token: 0x04002568 RID: 9576
		private static readonly IntPtr NativeFieldInfoPtr_RedefineAttributes;

		// Token: 0x04002569 RID: 9577
		private static readonly IntPtr NativeFieldInfoPtr_AnnotationAttributes;

		// Token: 0x0400256A RID: 9578
		private static readonly IntPtr NativeFieldInfoPtr_SchemaEntries;

		// Token: 0x0400256B RID: 9579
		private static readonly IntPtr NativeFieldInfoPtr_DerivationMethodValues;

		// Token: 0x0400256C RID: 9580
		private static readonly IntPtr NativeFieldInfoPtr_DerivationMethodStrings;

		// Token: 0x0400256D RID: 9581
		private static readonly IntPtr NativeFieldInfoPtr_FormStringValues;

		// Token: 0x0400256E RID: 9582
		private static readonly IntPtr NativeFieldInfoPtr_UseStringValues;

		// Token: 0x0400256F RID: 9583
		private static readonly IntPtr NativeFieldInfoPtr_ProcessContentsStringValues;

		// Token: 0x04002570 RID: 9584
		private static readonly IntPtr NativeFieldInfoPtr_reader;

		// Token: 0x04002571 RID: 9585
		private static readonly IntPtr NativeFieldInfoPtr_positionInfo;

		// Token: 0x04002572 RID: 9586
		private static readonly IntPtr NativeFieldInfoPtr_currentEntry;

		// Token: 0x04002573 RID: 9587
		private static readonly IntPtr NativeFieldInfoPtr_nextEntry;

		// Token: 0x04002574 RID: 9588
		private static readonly IntPtr NativeFieldInfoPtr_hasChild;

		// Token: 0x04002575 RID: 9589
		private static readonly IntPtr NativeFieldInfoPtr_stateHistory;

		// Token: 0x04002576 RID: 9590
		private static readonly IntPtr NativeFieldInfoPtr_containerStack;

		// Token: 0x04002577 RID: 9591
		private static readonly IntPtr NativeFieldInfoPtr_nameTable;

		// Token: 0x04002578 RID: 9592
		private static readonly IntPtr NativeFieldInfoPtr_schemaNames;

		// Token: 0x04002579 RID: 9593
		private static readonly IntPtr NativeFieldInfoPtr_namespaceManager;

		// Token: 0x0400257A RID: 9594
		private static readonly IntPtr NativeFieldInfoPtr_canIncludeImport;

		// Token: 0x0400257B RID: 9595
		private static readonly IntPtr NativeFieldInfoPtr_schema;

		// Token: 0x0400257C RID: 9596
		private static readonly IntPtr NativeFieldInfoPtr_xso;

		// Token: 0x0400257D RID: 9597
		private static readonly IntPtr NativeFieldInfoPtr_element;

		// Token: 0x0400257E RID: 9598
		private static readonly IntPtr NativeFieldInfoPtr_anyElement;

		// Token: 0x0400257F RID: 9599
		private static readonly IntPtr NativeFieldInfoPtr_attribute;

		// Token: 0x04002580 RID: 9600
		private static readonly IntPtr NativeFieldInfoPtr_anyAttribute;

		// Token: 0x04002581 RID: 9601
		private static readonly IntPtr NativeFieldInfoPtr_complexType;

		// Token: 0x04002582 RID: 9602
		private static readonly IntPtr NativeFieldInfoPtr_simpleType;

		// Token: 0x04002583 RID: 9603
		private static readonly IntPtr NativeFieldInfoPtr_complexContent;

		// Token: 0x04002584 RID: 9604
		private static readonly IntPtr NativeFieldInfoPtr_complexContentExtension;

		// Token: 0x04002585 RID: 9605
		private static readonly IntPtr NativeFieldInfoPtr_complexContentRestriction;

		// Token: 0x04002586 RID: 9606
		private static readonly IntPtr NativeFieldInfoPtr_simpleContent;

		// Token: 0x04002587 RID: 9607
		private static readonly IntPtr NativeFieldInfoPtr_simpleContentExtension;

		// Token: 0x04002588 RID: 9608
		private static readonly IntPtr NativeFieldInfoPtr_simpleContentRestriction;

		// Token: 0x04002589 RID: 9609
		private static readonly IntPtr NativeFieldInfoPtr_simpleTypeUnion;

		// Token: 0x0400258A RID: 9610
		private static readonly IntPtr NativeFieldInfoPtr_simpleTypeList;

		// Token: 0x0400258B RID: 9611
		private static readonly IntPtr NativeFieldInfoPtr_simpleTypeRestriction;

		// Token: 0x0400258C RID: 9612
		private static readonly IntPtr NativeFieldInfoPtr_group;

		// Token: 0x0400258D RID: 9613
		private static readonly IntPtr NativeFieldInfoPtr_groupRef;

		// Token: 0x0400258E RID: 9614
		private static readonly IntPtr NativeFieldInfoPtr_all;

		// Token: 0x0400258F RID: 9615
		private static readonly IntPtr NativeFieldInfoPtr_choice;

		// Token: 0x04002590 RID: 9616
		private static readonly IntPtr NativeFieldInfoPtr_sequence;

		// Token: 0x04002591 RID: 9617
		private static readonly IntPtr NativeFieldInfoPtr_particle;

		// Token: 0x04002592 RID: 9618
		private static readonly IntPtr NativeFieldInfoPtr_attributeGroup;

		// Token: 0x04002593 RID: 9619
		private static readonly IntPtr NativeFieldInfoPtr_attributeGroupRef;

		// Token: 0x04002594 RID: 9620
		private static readonly IntPtr NativeFieldInfoPtr_notation;

		// Token: 0x04002595 RID: 9621
		private static readonly IntPtr NativeFieldInfoPtr_identityConstraint;

		// Token: 0x04002596 RID: 9622
		private static readonly IntPtr NativeFieldInfoPtr_xpath;

		// Token: 0x04002597 RID: 9623
		private static readonly IntPtr NativeFieldInfoPtr_include;

		// Token: 0x04002598 RID: 9624
		private static readonly IntPtr NativeFieldInfoPtr_import;

		// Token: 0x04002599 RID: 9625
		private static readonly IntPtr NativeFieldInfoPtr_annotation;

		// Token: 0x0400259A RID: 9626
		private static readonly IntPtr NativeFieldInfoPtr_appInfo;

		// Token: 0x0400259B RID: 9627
		private static readonly IntPtr NativeFieldInfoPtr_documentation;

		// Token: 0x0400259C RID: 9628
		private static readonly IntPtr NativeFieldInfoPtr_facet;

		// Token: 0x0400259D RID: 9629
		private static readonly IntPtr NativeFieldInfoPtr_markup;

		// Token: 0x0400259E RID: 9630
		private static readonly IntPtr NativeFieldInfoPtr_redefine;

		// Token: 0x0400259F RID: 9631
		private static readonly IntPtr NativeFieldInfoPtr_validationEventHandler;

		// Token: 0x040025A0 RID: 9632
		private static readonly IntPtr NativeFieldInfoPtr_unhandledAttributes;

		// Token: 0x040025A1 RID: 9633
		private static readonly IntPtr NativeFieldInfoPtr_namespaces;

		// Token: 0x040025A2 RID: 9634
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_XmlReader_XmlNamespaceManager_XmlSchema_XmlNameTable_SchemaNames_ValidationEventHandler_0;

		// Token: 0x040025A3 RID: 9635
		private static readonly IntPtr NativeMethodInfoPtr_ProcessElement_Internal_Virtual_Boolean_String_String_String_0;

		// Token: 0x040025A4 RID: 9636
		private static readonly IntPtr NativeMethodInfoPtr_ProcessAttribute_Internal_Virtual_Void_String_String_String_String_0;

		// Token: 0x040025A5 RID: 9637
		private static readonly IntPtr NativeMethodInfoPtr_IsContentParsed_Internal_Virtual_Boolean_0;

		// Token: 0x040025A6 RID: 9638
		private static readonly IntPtr NativeMethodInfoPtr_ProcessMarkup_Internal_Virtual_Void_Il2CppReferenceArray_1_XmlNode_0;

		// Token: 0x040025A7 RID: 9639
		private static readonly IntPtr NativeMethodInfoPtr_ProcessCData_Internal_Virtual_Void_String_0;

		// Token: 0x040025A8 RID: 9640
		private static readonly IntPtr NativeMethodInfoPtr_StartChildren_Internal_Virtual_Void_0;

		// Token: 0x040025A9 RID: 9641
		private static readonly IntPtr NativeMethodInfoPtr_EndChildren_Internal_Virtual_Void_0;

		// Token: 0x040025AA RID: 9642
		private static readonly IntPtr NativeMethodInfoPtr_Push_Private_Void_0;

		// Token: 0x040025AB RID: 9643
		private static readonly IntPtr NativeMethodInfoPtr_Pop_Private_Void_0;

		// Token: 0x040025AC RID: 9644
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentElement_Private_get_Token_0;

		// Token: 0x040025AD RID: 9645
		private static readonly IntPtr NativeMethodInfoPtr_get_ParentElement_Private_get_Token_0;

		// Token: 0x040025AE RID: 9646
		private static readonly IntPtr NativeMethodInfoPtr_get_ParentContainer_Private_get_XmlSchemaObject_0;

		// Token: 0x040025AF RID: 9647
		private static readonly IntPtr NativeMethodInfoPtr_GetContainer_Private_XmlSchemaObject_State_0;

		// Token: 0x040025B0 RID: 9648
		private static readonly IntPtr NativeMethodInfoPtr_SetContainer_Private_Void_State_Object_0;

		// Token: 0x040025B1 RID: 9649
		private static readonly IntPtr NativeMethodInfoPtr_BuildAnnotated_Id_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025B2 RID: 9650
		private static readonly IntPtr NativeMethodInfoPtr_BuildSchema_AttributeFormDefault_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025B3 RID: 9651
		private static readonly IntPtr NativeMethodInfoPtr_BuildSchema_ElementFormDefault_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025B4 RID: 9652
		private static readonly IntPtr NativeMethodInfoPtr_BuildSchema_TargetNamespace_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025B5 RID: 9653
		private static readonly IntPtr NativeMethodInfoPtr_BuildSchema_Version_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025B6 RID: 9654
		private static readonly IntPtr NativeMethodInfoPtr_BuildSchema_FinalDefault_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025B7 RID: 9655
		private static readonly IntPtr NativeMethodInfoPtr_BuildSchema_BlockDefault_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025B8 RID: 9656
		private static readonly IntPtr NativeMethodInfoPtr_InitSchema_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025B9 RID: 9657
		private static readonly IntPtr NativeMethodInfoPtr_InitInclude_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025BA RID: 9658
		private static readonly IntPtr NativeMethodInfoPtr_BuildInclude_SchemaLocation_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025BB RID: 9659
		private static readonly IntPtr NativeMethodInfoPtr_InitImport_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025BC RID: 9660
		private static readonly IntPtr NativeMethodInfoPtr_BuildImport_Namespace_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025BD RID: 9661
		private static readonly IntPtr NativeMethodInfoPtr_BuildImport_SchemaLocation_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025BE RID: 9662
		private static readonly IntPtr NativeMethodInfoPtr_InitRedefine_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025BF RID: 9663
		private static readonly IntPtr NativeMethodInfoPtr_BuildRedefine_SchemaLocation_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025C0 RID: 9664
		private static readonly IntPtr NativeMethodInfoPtr_EndRedefine_Private_Static_Void_XsdBuilder_0;

		// Token: 0x040025C1 RID: 9665
		private static readonly IntPtr NativeMethodInfoPtr_InitAttribute_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025C2 RID: 9666
		private static readonly IntPtr NativeMethodInfoPtr_BuildAttribute_Default_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025C3 RID: 9667
		private static readonly IntPtr NativeMethodInfoPtr_BuildAttribute_Fixed_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025C4 RID: 9668
		private static readonly IntPtr NativeMethodInfoPtr_BuildAttribute_Form_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025C5 RID: 9669
		private static readonly IntPtr NativeMethodInfoPtr_BuildAttribute_Use_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025C6 RID: 9670
		private static readonly IntPtr NativeMethodInfoPtr_BuildAttribute_Ref_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025C7 RID: 9671
		private static readonly IntPtr NativeMethodInfoPtr_BuildAttribute_Name_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025C8 RID: 9672
		private static readonly IntPtr NativeMethodInfoPtr_BuildAttribute_Type_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025C9 RID: 9673
		private static readonly IntPtr NativeMethodInfoPtr_InitElement_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025CA RID: 9674
		private static readonly IntPtr NativeMethodInfoPtr_BuildElement_Abstract_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025CB RID: 9675
		private static readonly IntPtr NativeMethodInfoPtr_BuildElement_Block_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025CC RID: 9676
		private static readonly IntPtr NativeMethodInfoPtr_BuildElement_Default_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025CD RID: 9677
		private static readonly IntPtr NativeMethodInfoPtr_BuildElement_Form_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025CE RID: 9678
		private static readonly IntPtr NativeMethodInfoPtr_BuildElement_SubstitutionGroup_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025CF RID: 9679
		private static readonly IntPtr NativeMethodInfoPtr_BuildElement_Final_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025D0 RID: 9680
		private static readonly IntPtr NativeMethodInfoPtr_BuildElement_Fixed_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025D1 RID: 9681
		private static readonly IntPtr NativeMethodInfoPtr_BuildElement_MaxOccurs_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025D2 RID: 9682
		private static readonly IntPtr NativeMethodInfoPtr_BuildElement_MinOccurs_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025D3 RID: 9683
		private static readonly IntPtr NativeMethodInfoPtr_BuildElement_Name_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025D4 RID: 9684
		private static readonly IntPtr NativeMethodInfoPtr_BuildElement_Nillable_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025D5 RID: 9685
		private static readonly IntPtr NativeMethodInfoPtr_BuildElement_Ref_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025D6 RID: 9686
		private static readonly IntPtr NativeMethodInfoPtr_BuildElement_Type_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025D7 RID: 9687
		private static readonly IntPtr NativeMethodInfoPtr_InitSimpleType_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025D8 RID: 9688
		private static readonly IntPtr NativeMethodInfoPtr_BuildSimpleType_Name_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025D9 RID: 9689
		private static readonly IntPtr NativeMethodInfoPtr_BuildSimpleType_Final_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025DA RID: 9690
		private static readonly IntPtr NativeMethodInfoPtr_InitSimpleTypeUnion_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025DB RID: 9691
		private static readonly IntPtr NativeMethodInfoPtr_BuildSimpleTypeUnion_MemberTypes_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025DC RID: 9692
		private static readonly IntPtr NativeMethodInfoPtr_InitSimpleTypeList_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025DD RID: 9693
		private static readonly IntPtr NativeMethodInfoPtr_BuildSimpleTypeList_ItemType_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025DE RID: 9694
		private static readonly IntPtr NativeMethodInfoPtr_InitSimpleTypeRestriction_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025DF RID: 9695
		private static readonly IntPtr NativeMethodInfoPtr_BuildSimpleTypeRestriction_Base_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025E0 RID: 9696
		private static readonly IntPtr NativeMethodInfoPtr_InitComplexType_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025E1 RID: 9697
		private static readonly IntPtr NativeMethodInfoPtr_BuildComplexType_Abstract_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025E2 RID: 9698
		private static readonly IntPtr NativeMethodInfoPtr_BuildComplexType_Block_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025E3 RID: 9699
		private static readonly IntPtr NativeMethodInfoPtr_BuildComplexType_Final_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025E4 RID: 9700
		private static readonly IntPtr NativeMethodInfoPtr_BuildComplexType_Mixed_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025E5 RID: 9701
		private static readonly IntPtr NativeMethodInfoPtr_BuildComplexType_Name_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025E6 RID: 9702
		private static readonly IntPtr NativeMethodInfoPtr_InitComplexContent_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025E7 RID: 9703
		private static readonly IntPtr NativeMethodInfoPtr_BuildComplexContent_Mixed_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025E8 RID: 9704
		private static readonly IntPtr NativeMethodInfoPtr_InitComplexContentExtension_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025E9 RID: 9705
		private static readonly IntPtr NativeMethodInfoPtr_BuildComplexContentExtension_Base_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025EA RID: 9706
		private static readonly IntPtr NativeMethodInfoPtr_InitComplexContentRestriction_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025EB RID: 9707
		private static readonly IntPtr NativeMethodInfoPtr_BuildComplexContentRestriction_Base_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025EC RID: 9708
		private static readonly IntPtr NativeMethodInfoPtr_InitSimpleContent_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025ED RID: 9709
		private static readonly IntPtr NativeMethodInfoPtr_InitSimpleContentExtension_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025EE RID: 9710
		private static readonly IntPtr NativeMethodInfoPtr_BuildSimpleContentExtension_Base_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025EF RID: 9711
		private static readonly IntPtr NativeMethodInfoPtr_InitSimpleContentRestriction_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025F0 RID: 9712
		private static readonly IntPtr NativeMethodInfoPtr_BuildSimpleContentRestriction_Base_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025F1 RID: 9713
		private static readonly IntPtr NativeMethodInfoPtr_InitAttributeGroup_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025F2 RID: 9714
		private static readonly IntPtr NativeMethodInfoPtr_BuildAttributeGroup_Name_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025F3 RID: 9715
		private static readonly IntPtr NativeMethodInfoPtr_InitAttributeGroupRef_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025F4 RID: 9716
		private static readonly IntPtr NativeMethodInfoPtr_BuildAttributeGroupRef_Ref_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025F5 RID: 9717
		private static readonly IntPtr NativeMethodInfoPtr_InitAnyAttribute_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025F6 RID: 9718
		private static readonly IntPtr NativeMethodInfoPtr_BuildAnyAttribute_Namespace_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025F7 RID: 9719
		private static readonly IntPtr NativeMethodInfoPtr_BuildAnyAttribute_ProcessContents_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025F8 RID: 9720
		private static readonly IntPtr NativeMethodInfoPtr_InitGroup_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025F9 RID: 9721
		private static readonly IntPtr NativeMethodInfoPtr_BuildGroup_Name_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025FA RID: 9722
		private static readonly IntPtr NativeMethodInfoPtr_InitGroupRef_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025FB RID: 9723
		private static readonly IntPtr NativeMethodInfoPtr_BuildParticle_MaxOccurs_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025FC RID: 9724
		private static readonly IntPtr NativeMethodInfoPtr_BuildParticle_MinOccurs_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025FD RID: 9725
		private static readonly IntPtr NativeMethodInfoPtr_BuildGroupRef_Ref_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025FE RID: 9726
		private static readonly IntPtr NativeMethodInfoPtr_InitAll_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x040025FF RID: 9727
		private static readonly IntPtr NativeMethodInfoPtr_InitChoice_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x04002600 RID: 9728
		private static readonly IntPtr NativeMethodInfoPtr_InitSequence_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x04002601 RID: 9729
		private static readonly IntPtr NativeMethodInfoPtr_InitAny_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x04002602 RID: 9730
		private static readonly IntPtr NativeMethodInfoPtr_BuildAny_Namespace_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x04002603 RID: 9731
		private static readonly IntPtr NativeMethodInfoPtr_BuildAny_ProcessContents_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x04002604 RID: 9732
		private static readonly IntPtr NativeMethodInfoPtr_InitNotation_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x04002605 RID: 9733
		private static readonly IntPtr NativeMethodInfoPtr_BuildNotation_Name_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x04002606 RID: 9734
		private static readonly IntPtr NativeMethodInfoPtr_BuildNotation_Public_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x04002607 RID: 9735
		private static readonly IntPtr NativeMethodInfoPtr_BuildNotation_System_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x04002608 RID: 9736
		private static readonly IntPtr NativeMethodInfoPtr_InitFacet_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x04002609 RID: 9737
		private static readonly IntPtr NativeMethodInfoPtr_BuildFacet_Fixed_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x0400260A RID: 9738
		private static readonly IntPtr NativeMethodInfoPtr_BuildFacet_Value_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x0400260B RID: 9739
		private static readonly IntPtr NativeMethodInfoPtr_InitIdentityConstraint_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x0400260C RID: 9740
		private static readonly IntPtr NativeMethodInfoPtr_BuildIdentityConstraint_Name_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x0400260D RID: 9741
		private static readonly IntPtr NativeMethodInfoPtr_BuildIdentityConstraint_Refer_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x0400260E RID: 9742
		private static readonly IntPtr NativeMethodInfoPtr_InitSelector_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x0400260F RID: 9743
		private static readonly IntPtr NativeMethodInfoPtr_BuildSelector_XPath_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x04002610 RID: 9744
		private static readonly IntPtr NativeMethodInfoPtr_InitField_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x04002611 RID: 9745
		private static readonly IntPtr NativeMethodInfoPtr_BuildField_XPath_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x04002612 RID: 9746
		private static readonly IntPtr NativeMethodInfoPtr_InitAnnotation_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x04002613 RID: 9747
		private static readonly IntPtr NativeMethodInfoPtr_InitAppinfo_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x04002614 RID: 9748
		private static readonly IntPtr NativeMethodInfoPtr_BuildAppinfo_Source_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x04002615 RID: 9749
		private static readonly IntPtr NativeMethodInfoPtr_EndAppinfo_Private_Static_Void_XsdBuilder_0;

		// Token: 0x04002616 RID: 9750
		private static readonly IntPtr NativeMethodInfoPtr_InitDocumentation_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x04002617 RID: 9751
		private static readonly IntPtr NativeMethodInfoPtr_BuildDocumentation_Source_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x04002618 RID: 9752
		private static readonly IntPtr NativeMethodInfoPtr_BuildDocumentation_XmlLang_Private_Static_Void_XsdBuilder_String_0;

		// Token: 0x04002619 RID: 9753
		private static readonly IntPtr NativeMethodInfoPtr_EndDocumentation_Private_Static_Void_XsdBuilder_0;

		// Token: 0x0400261A RID: 9754
		private static readonly IntPtr NativeMethodInfoPtr_AddAttribute_Private_Void_XmlSchemaObject_0;

		// Token: 0x0400261B RID: 9755
		private static readonly IntPtr NativeMethodInfoPtr_AddParticle_Private_Void_XmlSchemaParticle_0;

		// Token: 0x0400261C RID: 9756
		private static readonly IntPtr NativeMethodInfoPtr_GetNextState_Private_Boolean_XmlQualifiedName_0;

		// Token: 0x0400261D RID: 9757
		private static readonly IntPtr NativeMethodInfoPtr_IsSkipableElement_Private_Boolean_XmlQualifiedName_0;

		// Token: 0x0400261E RID: 9758
		private static readonly IntPtr NativeMethodInfoPtr_SetMinOccurs_Private_Void_XmlSchemaParticle_String_0;

		// Token: 0x0400261F RID: 9759
		private static readonly IntPtr NativeMethodInfoPtr_SetMaxOccurs_Private_Void_XmlSchemaParticle_String_0;

		// Token: 0x04002620 RID: 9760
		private static readonly IntPtr NativeMethodInfoPtr_ParseBoolean_Private_Boolean_String_String_0;

		// Token: 0x04002621 RID: 9761
		private static readonly IntPtr NativeMethodInfoPtr_ParseEnum_Private_Int32_String_String_Il2CppStringArray_0;

		// Token: 0x04002622 RID: 9762
		private static readonly IntPtr NativeMethodInfoPtr_ParseQName_Private_XmlQualifiedName_String_String_0;

		// Token: 0x04002623 RID: 9763
		private static readonly IntPtr NativeMethodInfoPtr_ParseBlockFinalEnum_Private_Int32_String_String_0;

		// Token: 0x04002624 RID: 9764
		private static readonly IntPtr NativeMethodInfoPtr_ParseUriReference_Private_Static_String_String_0;

		// Token: 0x04002625 RID: 9765
		private static readonly IntPtr NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_String_String_String_0;

		// Token: 0x04002626 RID: 9766
		private static readonly IntPtr NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_String_0;

		// Token: 0x04002627 RID: 9767
		private static readonly IntPtr NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_Il2CppStringArray_XmlSeverityType_0;

		// Token: 0x04002628 RID: 9768
		private static readonly IntPtr NativeMethodInfoPtr_SendValidationEvent_Private_Void_XmlSchemaException_XmlSeverityType_0;

		// Token: 0x04002629 RID: 9769
		private static readonly IntPtr NativeMethodInfoPtr_SendValidationEvent_Private_Void_XmlSchemaException_0;

		// Token: 0x0400262A RID: 9770
		private static readonly IntPtr NativeMethodInfoPtr_RecordPosition_Private_Void_0;

		// Token: 0x02000266 RID: 614
		public enum State
		{
			// Token: 0x0400262C RID: 9772
			Root,
			// Token: 0x0400262D RID: 9773
			Schema,
			// Token: 0x0400262E RID: 9774
			Annotation,
			// Token: 0x0400262F RID: 9775
			Include,
			// Token: 0x04002630 RID: 9776
			Import,
			// Token: 0x04002631 RID: 9777
			Element,
			// Token: 0x04002632 RID: 9778
			Attribute,
			// Token: 0x04002633 RID: 9779
			AttributeGroup,
			// Token: 0x04002634 RID: 9780
			AttributeGroupRef,
			// Token: 0x04002635 RID: 9781
			AnyAttribute,
			// Token: 0x04002636 RID: 9782
			Group,
			// Token: 0x04002637 RID: 9783
			GroupRef,
			// Token: 0x04002638 RID: 9784
			All,
			// Token: 0x04002639 RID: 9785
			Choice,
			// Token: 0x0400263A RID: 9786
			Sequence,
			// Token: 0x0400263B RID: 9787
			Any,
			// Token: 0x0400263C RID: 9788
			Notation,
			// Token: 0x0400263D RID: 9789
			SimpleType,
			// Token: 0x0400263E RID: 9790
			ComplexType,
			// Token: 0x0400263F RID: 9791
			ComplexContent,
			// Token: 0x04002640 RID: 9792
			ComplexContentRestriction,
			// Token: 0x04002641 RID: 9793
			ComplexContentExtension,
			// Token: 0x04002642 RID: 9794
			SimpleContent,
			// Token: 0x04002643 RID: 9795
			SimpleContentExtension,
			// Token: 0x04002644 RID: 9796
			SimpleContentRestriction,
			// Token: 0x04002645 RID: 9797
			SimpleTypeUnion,
			// Token: 0x04002646 RID: 9798
			SimpleTypeList,
			// Token: 0x04002647 RID: 9799
			SimpleTypeRestriction,
			// Token: 0x04002648 RID: 9800
			Unique,
			// Token: 0x04002649 RID: 9801
			Key,
			// Token: 0x0400264A RID: 9802
			KeyRef,
			// Token: 0x0400264B RID: 9803
			Selector,
			// Token: 0x0400264C RID: 9804
			Field,
			// Token: 0x0400264D RID: 9805
			MinExclusive,
			// Token: 0x0400264E RID: 9806
			MinInclusive,
			// Token: 0x0400264F RID: 9807
			MaxExclusive,
			// Token: 0x04002650 RID: 9808
			MaxInclusive,
			// Token: 0x04002651 RID: 9809
			TotalDigits,
			// Token: 0x04002652 RID: 9810
			FractionDigits,
			// Token: 0x04002653 RID: 9811
			Length,
			// Token: 0x04002654 RID: 9812
			MinLength,
			// Token: 0x04002655 RID: 9813
			MaxLength,
			// Token: 0x04002656 RID: 9814
			Enumeration,
			// Token: 0x04002657 RID: 9815
			Pattern,
			// Token: 0x04002658 RID: 9816
			WhiteSpace,
			// Token: 0x04002659 RID: 9817
			AppInfo,
			// Token: 0x0400265A RID: 9818
			Documentation,
			// Token: 0x0400265B RID: 9819
			Redefine
		}

		// Token: 0x02000267 RID: 615
		public sealed class XsdBuildFunction : MulticastDelegate
		{
			// Token: 0x060030B0 RID: 12464 RVA: 0x001064FC File Offset: 0x001046FC
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 540956, RefRangeEnd = 540965, XrefRangeStart = 540956, XrefRangeEnd = 540965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe XsdBuildFunction(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XsdBuilder.XsdBuildFunction>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.XsdBuildFunction.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060030B1 RID: 12465 RVA: 0x00106574 File Offset: 0x00104774
			[CallerCount(0)]
			public unsafe void Invoke(XsdBuilder builder, string value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.XsdBuildFunction.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_XsdBuilder_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060030B2 RID: 12466 RVA: 0x001065E5 File Offset: 0x001047E5
			// Note: this type is marked as 'beforefieldinit'.
			static XsdBuildFunction()
			{
				Il2CppClassPointerStore<XsdBuilder.XsdBuildFunction>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "XsdBuildFunction");
				XsdBuilder.XsdBuildFunction.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder.XsdBuildFunction>.NativeClassPtr, 100669754);
				XsdBuilder.XsdBuildFunction.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder.XsdBuildFunction>.NativeClassPtr, 100669755);
			}

			// Token: 0x060030B3 RID: 12467 RVA: 0x000116F2 File Offset: 0x0000F8F2
			public XsdBuildFunction(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060030B4 RID: 12468 RVA: 0x00106623 File Offset: 0x00104823
			public static implicit operator XsdBuilder.XsdBuildFunction(Action<XsdBuilder, string> A_0)
			{
				return DelegateSupport.ConvertDelegate<XsdBuilder.XsdBuildFunction>(A_0);
			}

			// Token: 0x060030B5 RID: 12469 RVA: 0x0010662B File Offset: 0x0010482B
			public static XsdBuilder.XsdBuildFunction operator +(XsdBuilder.XsdBuildFunction A_0, XsdBuilder.XsdBuildFunction A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<XsdBuilder.XsdBuildFunction>();
			}

			// Token: 0x060030B6 RID: 12470 RVA: 0x00106639 File Offset: 0x00104839
			public static XsdBuilder.XsdBuildFunction operator -(XsdBuilder.XsdBuildFunction A_0, XsdBuilder.XsdBuildFunction A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<XsdBuilder.XsdBuildFunction>();
				}
				return delegate2;
			}

			// Token: 0x0400265C RID: 9820
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400265D RID: 9821
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_XsdBuilder_String_0;
		}

		// Token: 0x02000268 RID: 616
		public sealed class XsdInitFunction : MulticastDelegate
		{
			// Token: 0x060030B7 RID: 12471 RVA: 0x0010664C File Offset: 0x0010484C
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 540956, RefRangeEnd = 540965, XrefRangeStart = 540956, XrefRangeEnd = 540965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe XsdInitFunction(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XsdBuilder.XsdInitFunction>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.XsdInitFunction.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060030B8 RID: 12472 RVA: 0x001066C4 File Offset: 0x001048C4
			[CallerCount(0)]
			public unsafe void Invoke(XsdBuilder builder, string value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.XsdInitFunction.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_XsdBuilder_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060030B9 RID: 12473 RVA: 0x00106735 File Offset: 0x00104935
			// Note: this type is marked as 'beforefieldinit'.
			static XsdInitFunction()
			{
				Il2CppClassPointerStore<XsdBuilder.XsdInitFunction>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "XsdInitFunction");
				XsdBuilder.XsdInitFunction.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder.XsdInitFunction>.NativeClassPtr, 100669756);
				XsdBuilder.XsdInitFunction.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_XsdBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder.XsdInitFunction>.NativeClassPtr, 100669757);
			}

			// Token: 0x060030BA RID: 12474 RVA: 0x000116F2 File Offset: 0x0000F8F2
			public XsdInitFunction(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060030BB RID: 12475 RVA: 0x00106773 File Offset: 0x00104973
			public static implicit operator XsdBuilder.XsdInitFunction(Action<XsdBuilder, string> A_0)
			{
				return DelegateSupport.ConvertDelegate<XsdBuilder.XsdInitFunction>(A_0);
			}

			// Token: 0x060030BC RID: 12476 RVA: 0x0010677B File Offset: 0x0010497B
			public static XsdBuilder.XsdInitFunction operator +(XsdBuilder.XsdInitFunction A_0, XsdBuilder.XsdInitFunction A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<XsdBuilder.XsdInitFunction>();
			}

			// Token: 0x060030BD RID: 12477 RVA: 0x00106789 File Offset: 0x00104989
			public static XsdBuilder.XsdInitFunction operator -(XsdBuilder.XsdInitFunction A_0, XsdBuilder.XsdInitFunction A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<XsdBuilder.XsdInitFunction>();
				}
				return delegate2;
			}

			// Token: 0x0400265E RID: 9822
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400265F RID: 9823
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_XsdBuilder_String_0;
		}

		// Token: 0x02000269 RID: 617
		public sealed class XsdEndChildFunction : MulticastDelegate
		{
			// Token: 0x060030BE RID: 12478 RVA: 0x0010679C File Offset: 0x0010499C
			[CallerCount(34)]
			[CachedScanResults(RefRangeStart = 540972, RefRangeEnd = 541006, XrefRangeStart = 540972, XrefRangeEnd = 541006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe XsdEndChildFunction(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XsdBuilder.XsdEndChildFunction>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.XsdEndChildFunction.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060030BF RID: 12479 RVA: 0x00106814 File Offset: 0x00104A14
			[CallerCount(0)]
			public unsafe void Invoke(XsdBuilder builder)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.XsdEndChildFunction.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_XsdBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060030C0 RID: 12480 RVA: 0x0010686D File Offset: 0x00104A6D
			// Note: this type is marked as 'beforefieldinit'.
			static XsdEndChildFunction()
			{
				Il2CppClassPointerStore<XsdBuilder.XsdEndChildFunction>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "XsdEndChildFunction");
				XsdBuilder.XsdEndChildFunction.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder.XsdEndChildFunction>.NativeClassPtr, 100669758);
				XsdBuilder.XsdEndChildFunction.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_XsdBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder.XsdEndChildFunction>.NativeClassPtr, 100669759);
			}

			// Token: 0x060030C1 RID: 12481 RVA: 0x000116F2 File Offset: 0x0000F8F2
			public XsdEndChildFunction(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060030C2 RID: 12482 RVA: 0x001068AB File Offset: 0x00104AAB
			public static implicit operator XsdBuilder.XsdEndChildFunction(Action<XsdBuilder> A_0)
			{
				return DelegateSupport.ConvertDelegate<XsdBuilder.XsdEndChildFunction>(A_0);
			}

			// Token: 0x060030C3 RID: 12483 RVA: 0x001068B3 File Offset: 0x00104AB3
			public static XsdBuilder.XsdEndChildFunction operator +(XsdBuilder.XsdEndChildFunction A_0, XsdBuilder.XsdEndChildFunction A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<XsdBuilder.XsdEndChildFunction>();
			}

			// Token: 0x060030C4 RID: 12484 RVA: 0x001068C1 File Offset: 0x00104AC1
			public static XsdBuilder.XsdEndChildFunction operator -(XsdBuilder.XsdEndChildFunction A_0, XsdBuilder.XsdEndChildFunction A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<XsdBuilder.XsdEndChildFunction>();
				}
				return delegate2;
			}

			// Token: 0x04002660 RID: 9824
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04002661 RID: 9825
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_XsdBuilder_0;
		}

		// Token: 0x0200026A RID: 618
		public sealed class XsdAttributeEntry : Object
		{
			// Token: 0x060030C5 RID: 12485 RVA: 0x001068D4 File Offset: 0x00104AD4
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 556177, RefRangeEnd = 556179, XrefRangeStart = 556173, XrefRangeEnd = 556177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe XsdAttributeEntry(SchemaNames.Token a, XsdBuilder.XsdBuildFunction build)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XsdBuilder.XsdAttributeEntry>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref a;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(build);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.XsdAttributeEntry.NativeMethodInfoPtr__ctor_Public_Void_Token_XsdBuildFunction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060030C6 RID: 12486 RVA: 0x0010694C File Offset: 0x00104B4C
			// Note: this type is marked as 'beforefieldinit'.
			static XsdAttributeEntry()
			{
				Il2CppClassPointerStore<XsdBuilder.XsdAttributeEntry>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "XsdAttributeEntry");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XsdBuilder.XsdAttributeEntry>.NativeClassPtr);
				XsdBuilder.XsdAttributeEntry.NativeFieldInfoPtr_Attribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder.XsdAttributeEntry>.NativeClassPtr, "Attribute");
				XsdBuilder.XsdAttributeEntry.NativeFieldInfoPtr_BuildFunc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder.XsdAttributeEntry>.NativeClassPtr, "BuildFunc");
				XsdBuilder.XsdAttributeEntry.NativeMethodInfoPtr__ctor_Public_Void_Token_XsdBuildFunction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder.XsdAttributeEntry>.NativeClassPtr, 100669760);
			}

			// Token: 0x060030C7 RID: 12487 RVA: 0x000021EC File Offset: 0x000003EC
			public XsdAttributeEntry(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700101A RID: 4122
			// (get) Token: 0x060030C8 RID: 12488 RVA: 0x001069B4 File Offset: 0x00104BB4
			// (set) Token: 0x060030C9 RID: 12489 RVA: 0x001069DC File Offset: 0x00104BDC
			public unsafe SchemaNames.Token Attribute
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.XsdAttributeEntry.NativeFieldInfoPtr_Attribute);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.XsdAttributeEntry.NativeFieldInfoPtr_Attribute)) = value;
				}
			}

			// Token: 0x1700101B RID: 4123
			// (get) Token: 0x060030CA RID: 12490 RVA: 0x00106A00 File Offset: 0x00104C00
			// (set) Token: 0x060030CB RID: 12491 RVA: 0x00106A34 File Offset: 0x00104C34
			public unsafe XsdBuilder.XsdBuildFunction BuildFunc
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.XsdAttributeEntry.NativeFieldInfoPtr_BuildFunc);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XsdBuilder.XsdBuildFunction>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.XsdAttributeEntry.NativeFieldInfoPtr_BuildFunc), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04002662 RID: 9826
			private static readonly IntPtr NativeFieldInfoPtr_Attribute;

			// Token: 0x04002663 RID: 9827
			private static readonly IntPtr NativeFieldInfoPtr_BuildFunc;

			// Token: 0x04002664 RID: 9828
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Token_XsdBuildFunction_0;
		}

		// Token: 0x0200026B RID: 619
		public sealed class XsdEntry : Object
		{
			// Token: 0x060030CC RID: 12492 RVA: 0x00106A5C File Offset: 0x00104C5C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556179, XrefRangeEnd = 556184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe XsdEntry(SchemaNames.Token n, XsdBuilder.State state, Il2CppStructArray<XsdBuilder.State> nextStates, Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry> attributes, XsdBuilder.XsdInitFunction init, XsdBuilder.XsdEndChildFunction end, bool parseContent)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XsdBuilder.XsdEntry>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref n;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref state;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nextStates);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributes);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(init);
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(end);
				ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref parseContent;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.XsdEntry.NativeMethodInfoPtr__ctor_Public_Void_Token_State_Il2CppStructArray_1_State_Il2CppReferenceArray_1_XsdAttributeEntry_XsdInitFunction_XsdEndChildFunction_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060030CD RID: 12493 RVA: 0x00106B40 File Offset: 0x00104D40
			// Note: this type is marked as 'beforefieldinit'.
			static XsdEntry()
			{
				Il2CppClassPointerStore<XsdBuilder.XsdEntry>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "XsdEntry");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XsdBuilder.XsdEntry>.NativeClassPtr);
				XsdBuilder.XsdEntry.NativeFieldInfoPtr_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder.XsdEntry>.NativeClassPtr, "Name");
				XsdBuilder.XsdEntry.NativeFieldInfoPtr_CurrentState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder.XsdEntry>.NativeClassPtr, "CurrentState");
				XsdBuilder.XsdEntry.NativeFieldInfoPtr_NextStates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder.XsdEntry>.NativeClassPtr, "NextStates");
				XsdBuilder.XsdEntry.NativeFieldInfoPtr_Attributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder.XsdEntry>.NativeClassPtr, "Attributes");
				XsdBuilder.XsdEntry.NativeFieldInfoPtr_InitFunc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder.XsdEntry>.NativeClassPtr, "InitFunc");
				XsdBuilder.XsdEntry.NativeFieldInfoPtr_EndChildFunc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder.XsdEntry>.NativeClassPtr, "EndChildFunc");
				XsdBuilder.XsdEntry.NativeFieldInfoPtr_ParseContent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder.XsdEntry>.NativeClassPtr, "ParseContent");
				XsdBuilder.XsdEntry.NativeMethodInfoPtr__ctor_Public_Void_Token_State_Il2CppStructArray_1_State_Il2CppReferenceArray_1_XsdAttributeEntry_XsdInitFunction_XsdEndChildFunction_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder.XsdEntry>.NativeClassPtr, 100669761);
			}

			// Token: 0x060030CE RID: 12494 RVA: 0x000021EC File Offset: 0x000003EC
			public XsdEntry(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700101C RID: 4124
			// (get) Token: 0x060030CF RID: 12495 RVA: 0x00106C0C File Offset: 0x00104E0C
			// (set) Token: 0x060030D0 RID: 12496 RVA: 0x00106C34 File Offset: 0x00104E34
			public unsafe SchemaNames.Token Name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.XsdEntry.NativeFieldInfoPtr_Name);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.XsdEntry.NativeFieldInfoPtr_Name)) = value;
				}
			}

			// Token: 0x1700101D RID: 4125
			// (get) Token: 0x060030D1 RID: 12497 RVA: 0x00106C58 File Offset: 0x00104E58
			// (set) Token: 0x060030D2 RID: 12498 RVA: 0x00106C80 File Offset: 0x00104E80
			public unsafe XsdBuilder.State CurrentState
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.XsdEntry.NativeFieldInfoPtr_CurrentState);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.XsdEntry.NativeFieldInfoPtr_CurrentState)) = value;
				}
			}

			// Token: 0x1700101E RID: 4126
			// (get) Token: 0x060030D3 RID: 12499 RVA: 0x00106CA4 File Offset: 0x00104EA4
			// (set) Token: 0x060030D4 RID: 12500 RVA: 0x00106CD8 File Offset: 0x00104ED8
			public unsafe Il2CppStructArray<XsdBuilder.State> NextStates
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.XsdEntry.NativeFieldInfoPtr_NextStates);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XsdBuilder.State>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.XsdEntry.NativeFieldInfoPtr_NextStates), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700101F RID: 4127
			// (get) Token: 0x060030D5 RID: 12501 RVA: 0x00106D00 File Offset: 0x00104F00
			// (set) Token: 0x060030D6 RID: 12502 RVA: 0x00106D34 File Offset: 0x00104F34
			public unsafe Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry> Attributes
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.XsdEntry.NativeFieldInfoPtr_Attributes);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XsdBuilder.XsdAttributeEntry>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.XsdEntry.NativeFieldInfoPtr_Attributes), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001020 RID: 4128
			// (get) Token: 0x060030D7 RID: 12503 RVA: 0x00106D5C File Offset: 0x00104F5C
			// (set) Token: 0x060030D8 RID: 12504 RVA: 0x00106D90 File Offset: 0x00104F90
			public unsafe XsdBuilder.XsdInitFunction InitFunc
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.XsdEntry.NativeFieldInfoPtr_InitFunc);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XsdBuilder.XsdInitFunction>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.XsdEntry.NativeFieldInfoPtr_InitFunc), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001021 RID: 4129
			// (get) Token: 0x060030D9 RID: 12505 RVA: 0x00106DB8 File Offset: 0x00104FB8
			// (set) Token: 0x060030DA RID: 12506 RVA: 0x00106DEC File Offset: 0x00104FEC
			public unsafe XsdBuilder.XsdEndChildFunction EndChildFunc
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.XsdEntry.NativeFieldInfoPtr_EndChildFunc);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XsdBuilder.XsdEndChildFunction>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.XsdEntry.NativeFieldInfoPtr_EndChildFunc), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001022 RID: 4130
			// (get) Token: 0x060030DB RID: 12507 RVA: 0x00106E14 File Offset: 0x00105014
			// (set) Token: 0x060030DC RID: 12508 RVA: 0x00106E3C File Offset: 0x0010503C
			public unsafe bool ParseContent
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.XsdEntry.NativeFieldInfoPtr_ParseContent);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.XsdEntry.NativeFieldInfoPtr_ParseContent)) = value;
				}
			}

			// Token: 0x04002665 RID: 9829
			private static readonly IntPtr NativeFieldInfoPtr_Name;

			// Token: 0x04002666 RID: 9830
			private static readonly IntPtr NativeFieldInfoPtr_CurrentState;

			// Token: 0x04002667 RID: 9831
			private static readonly IntPtr NativeFieldInfoPtr_NextStates;

			// Token: 0x04002668 RID: 9832
			private static readonly IntPtr NativeFieldInfoPtr_Attributes;

			// Token: 0x04002669 RID: 9833
			private static readonly IntPtr NativeFieldInfoPtr_InitFunc;

			// Token: 0x0400266A RID: 9834
			private static readonly IntPtr NativeFieldInfoPtr_EndChildFunc;

			// Token: 0x0400266B RID: 9835
			private static readonly IntPtr NativeFieldInfoPtr_ParseContent;

			// Token: 0x0400266C RID: 9836
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Token_State_Il2CppStructArray_1_State_Il2CppReferenceArray_1_XsdAttributeEntry_XsdInitFunction_XsdEndChildFunction_Boolean_0;
		}

		// Token: 0x0200026C RID: 620
		public class BuilderNamespaceManager : XmlNamespaceManager
		{
			// Token: 0x060030DD RID: 12509 RVA: 0x00106E60 File Offset: 0x00105060
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 556197, RefRangeEnd = 556198, XrefRangeStart = 556184, XrefRangeEnd = 556197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe BuilderNamespaceManager(XmlNamespaceManager nsMgr, XmlReader reader)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XsdBuilder.BuilderNamespaceManager>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(nsMgr);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdBuilder.BuilderNamespaceManager.NativeMethodInfoPtr__ctor_Public_Void_XmlNamespaceManager_XmlReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060030DE RID: 12510 RVA: 0x00106EDC File Offset: 0x001050DC
			[CallerCount(0)]
			public unsafe override string LookupNamespace(string prefix)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XsdBuilder.BuilderNamespaceManager.NativeMethodInfoPtr_LookupNamespace_Public_Virtual_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060030DF RID: 12511 RVA: 0x00106F4C File Offset: 0x0010514C
			// Note: this type is marked as 'beforefieldinit'.
			static BuilderNamespaceManager()
			{
				Il2CppClassPointerStore<XsdBuilder.BuilderNamespaceManager>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XsdBuilder>.NativeClassPtr, "BuilderNamespaceManager");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XsdBuilder.BuilderNamespaceManager>.NativeClassPtr);
				XsdBuilder.BuilderNamespaceManager.NativeFieldInfoPtr_nsMgr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder.BuilderNamespaceManager>.NativeClassPtr, "nsMgr");
				XsdBuilder.BuilderNamespaceManager.NativeFieldInfoPtr_reader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdBuilder.BuilderNamespaceManager>.NativeClassPtr, "reader");
				XsdBuilder.BuilderNamespaceManager.NativeMethodInfoPtr__ctor_Public_Void_XmlNamespaceManager_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder.BuilderNamespaceManager>.NativeClassPtr, 100669762);
				XsdBuilder.BuilderNamespaceManager.NativeMethodInfoPtr_LookupNamespace_Public_Virtual_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdBuilder.BuilderNamespaceManager>.NativeClassPtr, 100669763);
			}

			// Token: 0x060030E0 RID: 12512 RVA: 0x00033397 File Offset: 0x00031597
			public BuilderNamespaceManager(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17001023 RID: 4131
			// (get) Token: 0x060030E1 RID: 12513 RVA: 0x00106FC8 File Offset: 0x001051C8
			// (set) Token: 0x060030E2 RID: 12514 RVA: 0x00106FFC File Offset: 0x001051FC
			public unsafe XmlNamespaceManager nsMgr
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.BuilderNamespaceManager.NativeFieldInfoPtr_nsMgr);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlNamespaceManager>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.BuilderNamespaceManager.NativeFieldInfoPtr_nsMgr), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001024 RID: 4132
			// (get) Token: 0x060030E3 RID: 12515 RVA: 0x00107024 File Offset: 0x00105224
			// (set) Token: 0x060030E4 RID: 12516 RVA: 0x00107058 File Offset: 0x00105258
			public unsafe XmlReader reader
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.BuilderNamespaceManager.NativeFieldInfoPtr_reader);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlReader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdBuilder.BuilderNamespaceManager.NativeFieldInfoPtr_reader), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400266D RID: 9837
			private static readonly IntPtr NativeFieldInfoPtr_nsMgr;

			// Token: 0x0400266E RID: 9838
			private static readonly IntPtr NativeFieldInfoPtr_reader;

			// Token: 0x0400266F RID: 9839
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XmlNamespaceManager_XmlReader_0;

			// Token: 0x04002670 RID: 9840
			private static readonly IntPtr NativeMethodInfoPtr_LookupNamespace_Public_Virtual_String_String_0;
		}
	}
}
