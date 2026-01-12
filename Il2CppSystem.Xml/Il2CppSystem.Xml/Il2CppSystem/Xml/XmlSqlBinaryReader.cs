using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;
using Il2CppSystem.Text;

namespace Il2CppSystem.Xml
{
	// Token: 0x02000012 RID: 18
	public sealed class XmlSqlBinaryReader : XmlReader
	{
		// Token: 0x060000AF RID: 175 RVA: 0x000052E0 File Offset: 0x000034E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 493094, RefRangeEnd = 493095, XrefRangeStart = 493016, XrefRangeEnd = 493094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSqlBinaryReader(Stream stream, Il2CppStructArray<byte> data, int len, string baseUri, bool closeInput, XmlReaderSettings settings)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref len;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(baseUri);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref closeInput;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(settings);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr__ctor_Public_Void_Stream_Il2CppStructArray_1_Byte_Int32_String_Boolean_XmlReaderSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x000053B0 File Offset: 0x000035B0
		public unsafe override XmlReaderSettings Settings
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493095, XrefRangeEnd = 493107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_get_Settings_Public_Virtual_get_XmlReaderSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlReaderSettings>(intPtr3) : null;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x00005408 File Offset: 0x00003608
		public unsafe override XmlNodeType NodeType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_get_NodeType_Public_Virtual_get_XmlNodeType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x00005458 File Offset: 0x00003658
		public unsafe override string LocalName
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_get_LocalName_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x000054A4 File Offset: 0x000036A4
		public unsafe override string NamespaceURI
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_get_NamespaceURI_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x000054F0 File Offset: 0x000036F0
		public unsafe override string Prefix
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_get_Prefix_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x0000553C File Offset: 0x0000373C
		public unsafe override string Value
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493107, XrefRangeEnd = 493145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_get_Value_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00005588 File Offset: 0x00003788
		public unsafe override int Depth
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_get_Depth_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x000055D8 File Offset: 0x000037D8
		public unsafe override string BaseURI
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_get_BaseURI_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x00005624 File Offset: 0x00003824
		public unsafe override bool IsEmptyElement
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_get_IsEmptyElement_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x00005674 File Offset: 0x00003874
		public unsafe override XmlSpace XmlSpace
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_get_XmlSpace_Public_Virtual_get_XmlSpace_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060000BA RID: 186 RVA: 0x000056C4 File Offset: 0x000038C4
		public unsafe override string XmlLang
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493145, XrefRangeEnd = 493147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_get_XmlLang_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00005710 File Offset: 0x00003910
		public unsafe override Type ValueType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_get_ValueType_Public_Virtual_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060000BC RID: 188 RVA: 0x00005768 File Offset: 0x00003968
		public unsafe override int AttributeCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_get_AttributeCount_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000BD RID: 189 RVA: 0x000057B8 File Offset: 0x000039B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493147, XrefRangeEnd = 493151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string GetAttribute(string name, string ns)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_GetAttribute_Public_Virtual_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00005834 File Offset: 0x00003A34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493151, XrefRangeEnd = 493152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string GetAttribute(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_GetAttribute_Public_Virtual_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00005898 File Offset: 0x00003A98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493152, XrefRangeEnd = 493161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string GetAttribute(int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_GetAttribute_Public_Virtual_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x000058F8 File Offset: 0x00003AF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493161, XrefRangeEnd = 493163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool MoveToAttribute(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_MoveToAttribute_Public_Virtual_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00005960 File Offset: 0x00003B60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493163, XrefRangeEnd = 493165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void MoveToAttribute(int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_MoveToAttribute_Public_Virtual_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x000059B4 File Offset: 0x00003BB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493165, XrefRangeEnd = 493166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool MoveToFirstAttribute()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_MoveToFirstAttribute_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00005A04 File Offset: 0x00003C04
		[CallerCount(0)]
		public unsafe override bool MoveToNextAttribute()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_MoveToNextAttribute_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00005A54 File Offset: 0x00003C54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493166, XrefRangeEnd = 493167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool MoveToElement()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_MoveToElement_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00005AA4 File Offset: 0x00003CA4
		public unsafe override bool prop_Boolean_0
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_get_EOF_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00005AF4 File Offset: 0x00003CF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493167, XrefRangeEnd = 493169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool ReadAttributeValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ReadAttributeValue_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00005B44 File Offset: 0x00003D44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493169, XrefRangeEnd = 493172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Close()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_Close_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x00005B88 File Offset: 0x00003D88
		public unsafe override XmlNameTable NameTable
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_get_NameTable_Public_Virtual_get_XmlNameTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlNameTable>(intPtr3) : null;
			}
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00005BE0 File Offset: 0x00003DE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493172, XrefRangeEnd = 493175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string LookupNamespace(string prefix)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_LookupNamespace_Public_Virtual_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00005C44 File Offset: 0x00003E44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493175, XrefRangeEnd = 493181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ResolveEntity()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ResolveEntity_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060000CB RID: 203 RVA: 0x00005C88 File Offset: 0x00003E88
		public unsafe override ReadState ReadState
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493181, XrefRangeEnd = 493185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_get_ReadState_Public_Virtual_get_ReadState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00005CD8 File Offset: 0x00003ED8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493185, XrefRangeEnd = 493192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Read()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_Read_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00005D28 File Offset: 0x00003F28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493192, XrefRangeEnd = 493225, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IDictionary<string, string> System_Xml_IXmlNamespaceResolver_GetNamespacesInScope(XmlNamespaceScope scope)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref scope;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_System_Xml_IXmlNamespaceResolver_GetNamespacesInScope_Private_Virtual_Final_New_IDictionary_2_String_String_XmlNamespaceScope_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, string>>(intPtr3) : null;
			}
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00005D90 File Offset: 0x00003F90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493225, XrefRangeEnd = 493226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string System_Xml_IXmlNamespaceResolver_LookupPrefix(string namespaceName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(namespaceName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_System_Xml_IXmlNamespaceResolver_LookupPrefix_Private_Virtual_Final_New_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00005DF4 File Offset: 0x00003FF4
		[CallerCount(0)]
		public unsafe void VerifyVersion(int requiredVersion, BinXmlToken token)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref requiredVersion;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref token;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_VerifyVersion_Private_Void_Int32_BinXmlToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00005E5C File Offset: 0x0000405C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 493240, RefRangeEnd = 493243, XrefRangeStart = 493226, XrefRangeEnd = 493240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddInitNamespace(string prefix, string uri)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(uri);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_AddInitNamespace_Private_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00005ED0 File Offset: 0x000040D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493243, XrefRangeEnd = 493259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_AddName_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00005F14 File Offset: 0x00004114
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 493280, RefRangeEnd = 493281, XrefRangeStart = 493259, XrefRangeEnd = 493280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddQName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_AddQName_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00005F58 File Offset: 0x00004158
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493281, XrefRangeEnd = 493284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NameFlush()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_NameFlush_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00005F9C File Offset: 0x0000419C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493284, XrefRangeEnd = 493289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SkipExtn()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_SkipExtn_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00005FE0 File Offset: 0x000041E0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 493292, RefRangeEnd = 493294, XrefRangeStart = 493289, XrefRangeEnd = 493292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ReadQNameRef()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ReadQNameRef_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00006030 File Offset: 0x00004230
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 493297, RefRangeEnd = 493302, XrefRangeStart = 493294, XrefRangeEnd = 493297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ReadNameRef()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ReadNameRef_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00006080 File Offset: 0x00004280
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 493311, RefRangeEnd = 493322, XrefRangeStart = 493302, XrefRangeEnd = 493311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool FillAllowEOF()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_FillAllowEOF_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x000060D0 File Offset: 0x000042D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493322, XrefRangeEnd = 493323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Fill_(int require)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref require;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_Fill__Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00006124 File Offset: 0x00004324
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 493324, RefRangeEnd = 493344, XrefRangeStart = 493323, XrefRangeEnd = 493324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Fill(int require)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref require;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_Fill_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00006178 File Offset: 0x00004378
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493344, XrefRangeEnd = 493345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe byte ReadByte()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ReadByte_Private_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000DB RID: 219 RVA: 0x000061C8 File Offset: 0x000043C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493345, XrefRangeEnd = 493346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ushort ReadUShort()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ReadUShort_Private_UInt16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00006218 File Offset: 0x00004418
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 493347, RefRangeEnd = 493348, XrefRangeStart = 493346, XrefRangeEnd = 493347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ParseMB32()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ParseMB32_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00006268 File Offset: 0x00004468
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 493352, RefRangeEnd = 493362, XrefRangeStart = 493348, XrefRangeEnd = 493352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ParseMB32_(byte b)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref b;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ParseMB32__Private_Int32_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000DE RID: 222 RVA: 0x000062CC File Offset: 0x000044CC
		[CallerCount(0)]
		public unsafe int ParseMB32(int pos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ParseMB32_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00006330 File Offset: 0x00004530
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 493347, RefRangeEnd = 493348, XrefRangeStart = 493347, XrefRangeEnd = 493348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ParseMB64()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ParseMB64_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00006380 File Offset: 0x00004580
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 493372, RefRangeEnd = 493385, XrefRangeStart = 493362, XrefRangeEnd = 493372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BinXmlToken PeekToken()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_PeekToken_Private_BinXmlToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x000063D0 File Offset: 0x000045D0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 493395, RefRangeEnd = 493401, XrefRangeStart = 493385, XrefRangeEnd = 493395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BinXmlToken ReadToken()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ReadToken_Private_BinXmlToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00006420 File Offset: 0x00004620
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493401, XrefRangeEnd = 493426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BinXmlToken NextToken2(BinXmlToken token)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref token;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_NextToken2_Private_BinXmlToken_BinXmlToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00006484 File Offset: 0x00004684
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493426, XrefRangeEnd = 493428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BinXmlToken NextToken1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_NextToken1_Private_BinXmlToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x000064D4 File Offset: 0x000046D4
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 493428, RefRangeEnd = 493437, XrefRangeStart = 493428, XrefRangeEnd = 493428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BinXmlToken NextToken()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_NextToken_Private_BinXmlToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00006524 File Offset: 0x00004724
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493437, XrefRangeEnd = 493438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BinXmlToken PeekNextToken()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_PeekNextToken_Private_BinXmlToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00006574 File Offset: 0x00004774
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 493455, RefRangeEnd = 493456, XrefRangeStart = 493438, XrefRangeEnd = 493455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BinXmlToken RescanNextToken()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_RescanNextToken_Private_BinXmlToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x000065C4 File Offset: 0x000047C4
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 493459, RefRangeEnd = 493469, XrefRangeStart = 493456, XrefRangeEnd = 493459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ParseText()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ParseText_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00006610 File Offset: 0x00004810
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 493474, RefRangeEnd = 493483, XrefRangeStart = 493469, XrefRangeEnd = 493474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ScanText(out int start)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &start;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ScanText_Private_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00006674 File Offset: 0x00004874
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 493486, RefRangeEnd = 493491, XrefRangeStart = 493483, XrefRangeEnd = 493486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetString(int pos, int cch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cch;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_GetString_Private_String_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060000EA RID: 234 RVA: 0x000066E4 File Offset: 0x000048E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493491, XrefRangeEnd = 493493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetStringAligned(Il2CppStructArray<byte> data, int offset, int cch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cch;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_GetStringAligned_Private_String_Il2CppStructArray_1_Byte_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060000EB RID: 235 RVA: 0x0000676C File Offset: 0x0000496C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 493500, RefRangeEnd = 493504, XrefRangeStart = 493493, XrefRangeEnd = 493500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetAttributeText(int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_GetAttributeText_Private_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060000EC RID: 236 RVA: 0x000067CC File Offset: 0x000049CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493504, XrefRangeEnd = 493506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int LocateAttribute(string name, string ns)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_LocateAttribute_Private_Int32_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000ED RID: 237 RVA: 0x0000684C File Offset: 0x00004A4C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 493512, RefRangeEnd = 493514, XrefRangeStart = 493506, XrefRangeEnd = 493512, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int LocateAttribute(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_LocateAttribute_Private_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000EE RID: 238 RVA: 0x000068B4 File Offset: 0x00004AB4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 493523, RefRangeEnd = 493526, XrefRangeStart = 493514, XrefRangeEnd = 493523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PositionOnAttribute(int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_PositionOnAttribute_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00006908 File Offset: 0x00004B08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493526, XrefRangeEnd = 493532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GrowElements()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_GrowElements_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x0000694C File Offset: 0x00004B4C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 493538, RefRangeEnd = 493540, XrefRangeStart = 493532, XrefRangeEnd = 493538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GrowAttributes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_GrowAttributes_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00006990 File Offset: 0x00004B90
		[CallerCount(0)]
		public unsafe void ClearAttributes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ClearAttributes_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x000069D4 File Offset: 0x00004BD4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 493561, RefRangeEnd = 493565, XrefRangeStart = 493540, XrefRangeEnd = 493561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PushNamespace(string prefix, string ns, bool implied)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref implied;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_PushNamespace_Private_Void_String_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00006A58 File Offset: 0x00004C58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493565, XrefRangeEnd = 493574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PopNamespaces(XmlSqlBinaryReader.NamespaceDecl firstInScopeChain)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(firstInScopeChain);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_PopNamespaces_Private_Void_NamespaceDecl_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00006AB4 File Offset: 0x00004CB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 493584, RefRangeEnd = 493585, XrefRangeStart = 493574, XrefRangeEnd = 493584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GenerateImpliedXmlnsAttrs()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_GenerateImpliedXmlnsAttrs_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00006AF8 File Offset: 0x00004CF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 493636, RefRangeEnd = 493637, XrefRangeStart = 493585, XrefRangeEnd = 493636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ReadInit(bool skipXmlDecl)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref skipXmlDecl;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ReadInit_Private_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00006B5C File Offset: 0x00004D5C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 493682, RefRangeEnd = 493683, XrefRangeStart = 493637, XrefRangeEnd = 493682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ScanAttributes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ScanAttributes_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00006BA0 File Offset: 0x00004DA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493683, XrefRangeEnd = 493687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SimpleCheckForDuplicateAttributes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_SimpleCheckForDuplicateAttributes_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00006BE4 File Offset: 0x00004DE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 493699, RefRangeEnd = 493700, XrefRangeStart = 493687, XrefRangeEnd = 493699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HashCheckForDuplicateAttributes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_HashCheckForDuplicateAttributes_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00006C28 File Offset: 0x00004E28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493700, XrefRangeEnd = 493713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string XmlDeclValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_XmlDeclValue_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00006C74 File Offset: 0x00004E74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493713, XrefRangeEnd = 493724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string CDATAValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_CDATAValue_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00006CC0 File Offset: 0x00004EC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493724, XrefRangeEnd = 493727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FinishCDATA()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_FinishCDATA_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00006D04 File Offset: 0x00004F04
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 493737, RefRangeEnd = 493739, XrefRangeStart = 493727, XrefRangeEnd = 493737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FinishEndElement()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_FinishEndElement_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00006D48 File Offset: 0x00004F48
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 493779, RefRangeEnd = 493781, XrefRangeStart = 493739, XrefRangeEnd = 493779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ReadDoc()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ReadDoc_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00006D98 File Offset: 0x00004F98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493781, XrefRangeEnd = 493790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ImplReadData(BinXmlToken tokenType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref tokenType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ImplReadData_Private_Void_BinXmlToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00006DEC File Offset: 0x00004FEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493790, XrefRangeEnd = 493817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ImplReadElement()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ImplReadElement_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00006E30 File Offset: 0x00005030
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493817, XrefRangeEnd = 493818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ImplReadEndElement()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ImplReadEndElement_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00006E74 File Offset: 0x00005074
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 493846, RefRangeEnd = 493847, XrefRangeStart = 493818, XrefRangeEnd = 493846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ImplReadDoctype()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ImplReadDoctype_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00006EB8 File Offset: 0x000050B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493847, XrefRangeEnd = 493850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ImplReadPI()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ImplReadPI_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00006EFC File Offset: 0x000050FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493850, XrefRangeEnd = 493851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ImplReadComment()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ImplReadComment_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00006F40 File Offset: 0x00005140
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493851, XrefRangeEnd = 493852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ImplReadCDATA()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ImplReadCDATA_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00006F84 File Offset: 0x00005184
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493852, XrefRangeEnd = 493860, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ImplReadNest()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ImplReadNest_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00006FC8 File Offset: 0x000051C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493860, XrefRangeEnd = 493863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ImplReadEndNest()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ImplReadEndNest_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000107 RID: 263 RVA: 0x0000700C File Offset: 0x0000520C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493863, XrefRangeEnd = 493899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ImplReadXmlText()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ImplReadXmlText_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00007050 File Offset: 0x00005250
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 493903, RefRangeEnd = 493908, XrefRangeStart = 493899, XrefRangeEnd = 493903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateFromTextReader()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_UpdateFromTextReader_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00007094 File Offset: 0x00005294
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493908, XrefRangeEnd = 493909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool UpdateFromTextReader(bool needUpdate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref needUpdate;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_UpdateFromTextReader_Private_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600010A RID: 266 RVA: 0x000070F8 File Offset: 0x000052F8
		[CallerCount(0)]
		public unsafe void CheckAllowContent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_CheckAllowContent_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600010B RID: 267 RVA: 0x0000713C File Offset: 0x0000533C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 494065, RefRangeEnd = 494066, XrefRangeStart = 493909, XrefRangeEnd = 494065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GenerateTokenTypeMap()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_GenerateTokenTypeMap_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00007180 File Offset: 0x00005380
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 494075, RefRangeEnd = 494077, XrefRangeStart = 494066, XrefRangeEnd = 494075, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Type GetValueType(BinXmlToken token)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref token;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_GetValueType_Private_Type_BinXmlToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x0600010D RID: 269 RVA: 0x000071E8 File Offset: 0x000053E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 494077, XrefRangeEnd = 494078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReScanOverValue(BinXmlToken token)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref token;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ReScanOverValue_Private_Void_BinXmlToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600010E RID: 270 RVA: 0x0000723C File Offset: 0x0000543C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 494080, RefRangeEnd = 494086, XrefRangeStart = 494078, XrefRangeEnd = 494080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlNodeType ScanOverValue(BinXmlToken token, bool attr, bool checkChars)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref token;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref attr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref checkChars;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ScanOverValue_Private_XmlNodeType_BinXmlToken_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600010F RID: 271 RVA: 0x000072C4 File Offset: 0x000054C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 494098, RefRangeEnd = 494099, XrefRangeStart = 494086, XrefRangeEnd = 494098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlNodeType ScanOverAnyValue(BinXmlToken token, bool attr, bool checkChars)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref token;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref attr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref checkChars;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ScanOverAnyValue_Private_XmlNodeType_BinXmlToken_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000110 RID: 272 RVA: 0x0000734C File Offset: 0x0000554C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 494099, XrefRangeEnd = 494103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlNodeType CheckText(bool attr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref attr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_CheckText_Private_XmlNodeType_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000111 RID: 273 RVA: 0x000073B0 File Offset: 0x000055B0
		[CallerCount(0)]
		public unsafe XmlNodeType CheckTextIsWS()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_CheckTextIsWS_Private_XmlNodeType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00007400 File Offset: 0x00005600
		[CallerCount(0)]
		public unsafe void CheckValueTokenBounds()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_CheckValueTokenBounds_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00007444 File Offset: 0x00005644
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 494103, XrefRangeEnd = 494105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetXsdKatmaiTokenLength(BinXmlToken token)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref token;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_GetXsdKatmaiTokenLength_Private_Int32_BinXmlToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000114 RID: 276 RVA: 0x000074A8 File Offset: 0x000056A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 494109, RefRangeEnd = 494110, XrefRangeStart = 494105, XrefRangeEnd = 494109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int XsdKatmaiTimeScaleToValueLength(byte scale)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref scale;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_XsdKatmaiTimeScaleToValueLength_Private_Int32_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000115 RID: 277 RVA: 0x0000750C File Offset: 0x0000570C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 494113, RefRangeEnd = 494114, XrefRangeStart = 494110, XrefRangeEnd = 494113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe long ValueAsLong()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ValueAsLong_Private_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000116 RID: 278 RVA: 0x0000755C File Offset: 0x0000575C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 494122, RefRangeEnd = 494123, XrefRangeStart = 494114, XrefRangeEnd = 494122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ulong ValueAsULong()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ValueAsULong_Private_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000117 RID: 279 RVA: 0x000075AC File Offset: 0x000057AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 494123, XrefRangeEnd = 494135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Decimal ValueAsDecimal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ValueAsDecimal_Private_Decimal_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000118 RID: 280 RVA: 0x000075FC File Offset: 0x000057FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 494135, XrefRangeEnd = 494137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe double ValueAsDouble()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ValueAsDouble_Private_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000119 RID: 281 RVA: 0x0000764C File Offset: 0x0000584C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 494160, RefRangeEnd = 494161, XrefRangeStart = 494137, XrefRangeEnd = 494160, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ValueAsDateTimeString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ValueAsDateTimeString_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00007698 File Offset: 0x00005898
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 494226, RefRangeEnd = 494230, XrefRangeStart = 494161, XrefRangeEnd = 494226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ValueAsString(BinXmlToken token)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref token;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ValueAsString_Private_String_BinXmlToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600011B RID: 283 RVA: 0x000076F8 File Offset: 0x000058F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 494230, RefRangeEnd = 494231, XrefRangeStart = 494230, XrefRangeEnd = 494230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe short GetInt16(int pos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_GetInt16_Private_Int16_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600011C RID: 284 RVA: 0x0000775C File Offset: 0x0000595C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 494230, RefRangeEnd = 494231, XrefRangeStart = 494230, XrefRangeEnd = 494231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ushort GetUInt16(int pos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_GetUInt16_Private_UInt16_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600011D RID: 285 RVA: 0x000077C0 File Offset: 0x000059C0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 494231, RefRangeEnd = 494236, XrefRangeStart = 494231, XrefRangeEnd = 494231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetInt32(int pos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_GetInt32_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00007824 File Offset: 0x00005A24
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 494231, RefRangeEnd = 494236, XrefRangeStart = 494231, XrefRangeEnd = 494236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe uint GetUInt32(int pos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_GetUInt32_Private_UInt32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00007888 File Offset: 0x00005A88
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 494236, RefRangeEnd = 494239, XrefRangeStart = 494236, XrefRangeEnd = 494236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe long GetInt64(int pos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_GetInt64_Private_Int64_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000120 RID: 288 RVA: 0x000078EC File Offset: 0x00005AEC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 494236, RefRangeEnd = 494239, XrefRangeStart = 494236, XrefRangeEnd = 494239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ulong GetUInt64(int pos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_GetUInt64_Private_UInt64_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00007950 File Offset: 0x00005B50
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 494239, RefRangeEnd = 494242, XrefRangeStart = 494239, XrefRangeEnd = 494239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetSingle(int offset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref offset;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_GetSingle_Private_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000122 RID: 290 RVA: 0x000079B4 File Offset: 0x00005BB4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 494242, RefRangeEnd = 494244, XrefRangeStart = 494242, XrefRangeEnd = 494242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe double GetDouble(int offset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref offset;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_GetDouble_Private_Double_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00007A18 File Offset: 0x00005C18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 494250, RefRangeEnd = 494251, XrefRangeStart = 494244, XrefRangeEnd = 494250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Exception ThrowUnexpectedToken(BinXmlToken token)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref token;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ThrowUnexpectedToken_Private_Exception_BinXmlToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
			}
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00007A80 File Offset: 0x00005C80
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 494255, RefRangeEnd = 494256, XrefRangeStart = 494251, XrefRangeEnd = 494255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Exception ThrowXmlException(string res)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(res);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ThrowXmlException_Private_Exception_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
			}
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00007AF0 File Offset: 0x00005CF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 494256, XrefRangeEnd = 494267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Exception ThrowXmlException(string res, string arg1, string arg2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(res);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(arg1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(arg2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ThrowXmlException_Private_Exception_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00007B90 File Offset: 0x00005D90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 494267, XrefRangeEnd = 494272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Exception ThrowNotSupported(string res)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(res);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NativeMethodInfoPtr_ThrowNotSupported_Private_Exception_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
			}
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00007C00 File Offset: 0x00005E00
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSqlBinaryReader()
		{
			Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml", "XmlSqlBinaryReader");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr);
			XmlSqlBinaryReader.NativeFieldInfoPtr_TypeOfObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "TypeOfObject");
			XmlSqlBinaryReader.NativeFieldInfoPtr_TypeOfString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "TypeOfString");
			XmlSqlBinaryReader.NativeFieldInfoPtr_TokenTypeMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "TokenTypeMap");
			XmlSqlBinaryReader.NativeFieldInfoPtr_XsdKatmaiTimeScaleToValueLengthMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "XsdKatmaiTimeScaleToValueLengthMap");
			XmlSqlBinaryReader.NativeFieldInfoPtr_ScanState2ReadState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "ScanState2ReadState");
			XmlSqlBinaryReader.NativeFieldInfoPtr_inStrm = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "inStrm");
			XmlSqlBinaryReader.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "data");
			XmlSqlBinaryReader.NativeFieldInfoPtr_pos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "pos");
			XmlSqlBinaryReader.NativeFieldInfoPtr_mark = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "mark");
			XmlSqlBinaryReader.NativeFieldInfoPtr_end = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "end");
			XmlSqlBinaryReader.NativeFieldInfoPtr_offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "offset");
			XmlSqlBinaryReader.NativeFieldInfoPtr_eof = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "eof");
			XmlSqlBinaryReader.NativeFieldInfoPtr_sniffed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "sniffed");
			XmlSqlBinaryReader.NativeFieldInfoPtr_isEmpty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "isEmpty");
			XmlSqlBinaryReader.NativeFieldInfoPtr_docState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "docState");
			XmlSqlBinaryReader.NativeFieldInfoPtr_symbolTables = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "symbolTables");
			XmlSqlBinaryReader.NativeFieldInfoPtr_xnt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "xnt");
			XmlSqlBinaryReader.NativeFieldInfoPtr_xntFromSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "xntFromSettings");
			XmlSqlBinaryReader.NativeFieldInfoPtr_xml = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "xml");
			XmlSqlBinaryReader.NativeFieldInfoPtr_xmlns = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "xmlns");
			XmlSqlBinaryReader.NativeFieldInfoPtr_nsxmlns = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "nsxmlns");
			XmlSqlBinaryReader.NativeFieldInfoPtr_baseUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "baseUri");
			XmlSqlBinaryReader.NativeFieldInfoPtr_state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "state");
			XmlSqlBinaryReader.NativeFieldInfoPtr_nodetype = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "nodetype");
			XmlSqlBinaryReader.NativeFieldInfoPtr_token = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "token");
			XmlSqlBinaryReader.NativeFieldInfoPtr_attrIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "attrIndex");
			XmlSqlBinaryReader.NativeFieldInfoPtr_qnameOther = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "qnameOther");
			XmlSqlBinaryReader.NativeFieldInfoPtr_qnameElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "qnameElement");
			XmlSqlBinaryReader.NativeFieldInfoPtr_parentNodeType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "parentNodeType");
			XmlSqlBinaryReader.NativeFieldInfoPtr_elementStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "elementStack");
			XmlSqlBinaryReader.NativeFieldInfoPtr_elemDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "elemDepth");
			XmlSqlBinaryReader.NativeFieldInfoPtr_attributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "attributes");
			XmlSqlBinaryReader.NativeFieldInfoPtr_attrHashTbl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "attrHashTbl");
			XmlSqlBinaryReader.NativeFieldInfoPtr_attrCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "attrCount");
			XmlSqlBinaryReader.NativeFieldInfoPtr_posAfterAttrs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "posAfterAttrs");
			XmlSqlBinaryReader.NativeFieldInfoPtr_xmlspacePreserve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "xmlspacePreserve");
			XmlSqlBinaryReader.NativeFieldInfoPtr_tokLen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "tokLen");
			XmlSqlBinaryReader.NativeFieldInfoPtr_tokDataPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "tokDataPos");
			XmlSqlBinaryReader.NativeFieldInfoPtr_hasTypedValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "hasTypedValue");
			XmlSqlBinaryReader.NativeFieldInfoPtr_valueType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "valueType");
			XmlSqlBinaryReader.NativeFieldInfoPtr_stringValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "stringValue");
			XmlSqlBinaryReader.NativeFieldInfoPtr_namespaces = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "namespaces");
			XmlSqlBinaryReader.NativeFieldInfoPtr_prevNameInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "prevNameInfo");
			XmlSqlBinaryReader.NativeFieldInfoPtr_textXmlReader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "textXmlReader");
			XmlSqlBinaryReader.NativeFieldInfoPtr_closeInput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "closeInput");
			XmlSqlBinaryReader.NativeFieldInfoPtr_checkCharacters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "checkCharacters");
			XmlSqlBinaryReader.NativeFieldInfoPtr_ignoreWhitespace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "ignoreWhitespace");
			XmlSqlBinaryReader.NativeFieldInfoPtr_ignorePIs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "ignorePIs");
			XmlSqlBinaryReader.NativeFieldInfoPtr_ignoreComments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "ignoreComments");
			XmlSqlBinaryReader.NativeFieldInfoPtr_dtdProcessing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "dtdProcessing");
			XmlSqlBinaryReader.NativeFieldInfoPtr_hasher = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "hasher");
			XmlSqlBinaryReader.NativeFieldInfoPtr_xmlCharType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "xmlCharType");
			XmlSqlBinaryReader.NativeFieldInfoPtr_unicode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "unicode");
			XmlSqlBinaryReader.NativeFieldInfoPtr_version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "version");
			XmlSqlBinaryReader.NativeMethodInfoPtr__ctor_Public_Void_Stream_Il2CppStructArray_1_Byte_Int32_String_Boolean_XmlReaderSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663370);
			XmlSqlBinaryReader.NativeMethodInfoPtr_get_Settings_Public_Virtual_get_XmlReaderSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663371);
			XmlSqlBinaryReader.NativeMethodInfoPtr_get_NodeType_Public_Virtual_get_XmlNodeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663372);
			XmlSqlBinaryReader.NativeMethodInfoPtr_get_LocalName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663373);
			XmlSqlBinaryReader.NativeMethodInfoPtr_get_NamespaceURI_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663374);
			XmlSqlBinaryReader.NativeMethodInfoPtr_get_Prefix_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663375);
			XmlSqlBinaryReader.NativeMethodInfoPtr_get_Value_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663376);
			XmlSqlBinaryReader.NativeMethodInfoPtr_get_Depth_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663377);
			XmlSqlBinaryReader.NativeMethodInfoPtr_get_BaseURI_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663378);
			XmlSqlBinaryReader.NativeMethodInfoPtr_get_IsEmptyElement_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663379);
			XmlSqlBinaryReader.NativeMethodInfoPtr_get_XmlSpace_Public_Virtual_get_XmlSpace_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663380);
			XmlSqlBinaryReader.NativeMethodInfoPtr_get_XmlLang_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663381);
			XmlSqlBinaryReader.NativeMethodInfoPtr_get_ValueType_Public_Virtual_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663382);
			XmlSqlBinaryReader.NativeMethodInfoPtr_get_AttributeCount_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663383);
			XmlSqlBinaryReader.NativeMethodInfoPtr_GetAttribute_Public_Virtual_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663384);
			XmlSqlBinaryReader.NativeMethodInfoPtr_GetAttribute_Public_Virtual_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663385);
			XmlSqlBinaryReader.NativeMethodInfoPtr_GetAttribute_Public_Virtual_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663386);
			XmlSqlBinaryReader.NativeMethodInfoPtr_MoveToAttribute_Public_Virtual_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663387);
			XmlSqlBinaryReader.NativeMethodInfoPtr_MoveToAttribute_Public_Virtual_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663388);
			XmlSqlBinaryReader.NativeMethodInfoPtr_MoveToFirstAttribute_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663389);
			XmlSqlBinaryReader.NativeMethodInfoPtr_MoveToNextAttribute_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663390);
			XmlSqlBinaryReader.NativeMethodInfoPtr_MoveToElement_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663391);
			XmlSqlBinaryReader.NativeMethodInfoPtr_get_EOF_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663392);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ReadAttributeValue_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663393);
			XmlSqlBinaryReader.NativeMethodInfoPtr_Close_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663394);
			XmlSqlBinaryReader.NativeMethodInfoPtr_get_NameTable_Public_Virtual_get_XmlNameTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663395);
			XmlSqlBinaryReader.NativeMethodInfoPtr_LookupNamespace_Public_Virtual_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663396);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ResolveEntity_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663397);
			XmlSqlBinaryReader.NativeMethodInfoPtr_get_ReadState_Public_Virtual_get_ReadState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663398);
			XmlSqlBinaryReader.NativeMethodInfoPtr_Read_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663399);
			XmlSqlBinaryReader.NativeMethodInfoPtr_System_Xml_IXmlNamespaceResolver_GetNamespacesInScope_Private_Virtual_Final_New_IDictionary_2_String_String_XmlNamespaceScope_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663400);
			XmlSqlBinaryReader.NativeMethodInfoPtr_System_Xml_IXmlNamespaceResolver_LookupPrefix_Private_Virtual_Final_New_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663401);
			XmlSqlBinaryReader.NativeMethodInfoPtr_VerifyVersion_Private_Void_Int32_BinXmlToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663402);
			XmlSqlBinaryReader.NativeMethodInfoPtr_AddInitNamespace_Private_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663403);
			XmlSqlBinaryReader.NativeMethodInfoPtr_AddName_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663404);
			XmlSqlBinaryReader.NativeMethodInfoPtr_AddQName_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663405);
			XmlSqlBinaryReader.NativeMethodInfoPtr_NameFlush_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663406);
			XmlSqlBinaryReader.NativeMethodInfoPtr_SkipExtn_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663407);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ReadQNameRef_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663408);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ReadNameRef_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663409);
			XmlSqlBinaryReader.NativeMethodInfoPtr_FillAllowEOF_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663410);
			XmlSqlBinaryReader.NativeMethodInfoPtr_Fill__Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663411);
			XmlSqlBinaryReader.NativeMethodInfoPtr_Fill_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663412);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ReadByte_Private_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663413);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ReadUShort_Private_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663414);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ParseMB32_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663415);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ParseMB32__Private_Int32_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663416);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ParseMB32_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663417);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ParseMB64_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663418);
			XmlSqlBinaryReader.NativeMethodInfoPtr_PeekToken_Private_BinXmlToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663419);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ReadToken_Private_BinXmlToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663420);
			XmlSqlBinaryReader.NativeMethodInfoPtr_NextToken2_Private_BinXmlToken_BinXmlToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663421);
			XmlSqlBinaryReader.NativeMethodInfoPtr_NextToken1_Private_BinXmlToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663422);
			XmlSqlBinaryReader.NativeMethodInfoPtr_NextToken_Private_BinXmlToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663423);
			XmlSqlBinaryReader.NativeMethodInfoPtr_PeekNextToken_Private_BinXmlToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663424);
			XmlSqlBinaryReader.NativeMethodInfoPtr_RescanNextToken_Private_BinXmlToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663425);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ParseText_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663426);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ScanText_Private_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663427);
			XmlSqlBinaryReader.NativeMethodInfoPtr_GetString_Private_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663428);
			XmlSqlBinaryReader.NativeMethodInfoPtr_GetStringAligned_Private_String_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663429);
			XmlSqlBinaryReader.NativeMethodInfoPtr_GetAttributeText_Private_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663430);
			XmlSqlBinaryReader.NativeMethodInfoPtr_LocateAttribute_Private_Int32_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663431);
			XmlSqlBinaryReader.NativeMethodInfoPtr_LocateAttribute_Private_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663432);
			XmlSqlBinaryReader.NativeMethodInfoPtr_PositionOnAttribute_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663433);
			XmlSqlBinaryReader.NativeMethodInfoPtr_GrowElements_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663434);
			XmlSqlBinaryReader.NativeMethodInfoPtr_GrowAttributes_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663435);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ClearAttributes_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663436);
			XmlSqlBinaryReader.NativeMethodInfoPtr_PushNamespace_Private_Void_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663437);
			XmlSqlBinaryReader.NativeMethodInfoPtr_PopNamespaces_Private_Void_NamespaceDecl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663438);
			XmlSqlBinaryReader.NativeMethodInfoPtr_GenerateImpliedXmlnsAttrs_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663439);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ReadInit_Private_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663440);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ScanAttributes_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663441);
			XmlSqlBinaryReader.NativeMethodInfoPtr_SimpleCheckForDuplicateAttributes_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663442);
			XmlSqlBinaryReader.NativeMethodInfoPtr_HashCheckForDuplicateAttributes_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663443);
			XmlSqlBinaryReader.NativeMethodInfoPtr_XmlDeclValue_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663444);
			XmlSqlBinaryReader.NativeMethodInfoPtr_CDATAValue_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663445);
			XmlSqlBinaryReader.NativeMethodInfoPtr_FinishCDATA_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663446);
			XmlSqlBinaryReader.NativeMethodInfoPtr_FinishEndElement_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663447);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ReadDoc_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663448);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ImplReadData_Private_Void_BinXmlToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663449);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ImplReadElement_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663450);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ImplReadEndElement_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663451);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ImplReadDoctype_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663452);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ImplReadPI_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663453);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ImplReadComment_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663454);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ImplReadCDATA_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663455);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ImplReadNest_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663456);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ImplReadEndNest_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663457);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ImplReadXmlText_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663458);
			XmlSqlBinaryReader.NativeMethodInfoPtr_UpdateFromTextReader_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663459);
			XmlSqlBinaryReader.NativeMethodInfoPtr_UpdateFromTextReader_Private_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663460);
			XmlSqlBinaryReader.NativeMethodInfoPtr_CheckAllowContent_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663461);
			XmlSqlBinaryReader.NativeMethodInfoPtr_GenerateTokenTypeMap_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663462);
			XmlSqlBinaryReader.NativeMethodInfoPtr_GetValueType_Private_Type_BinXmlToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663463);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ReScanOverValue_Private_Void_BinXmlToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663464);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ScanOverValue_Private_XmlNodeType_BinXmlToken_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663465);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ScanOverAnyValue_Private_XmlNodeType_BinXmlToken_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663466);
			XmlSqlBinaryReader.NativeMethodInfoPtr_CheckText_Private_XmlNodeType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663467);
			XmlSqlBinaryReader.NativeMethodInfoPtr_CheckTextIsWS_Private_XmlNodeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663468);
			XmlSqlBinaryReader.NativeMethodInfoPtr_CheckValueTokenBounds_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663469);
			XmlSqlBinaryReader.NativeMethodInfoPtr_GetXsdKatmaiTokenLength_Private_Int32_BinXmlToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663470);
			XmlSqlBinaryReader.NativeMethodInfoPtr_XsdKatmaiTimeScaleToValueLength_Private_Int32_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663471);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ValueAsLong_Private_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663472);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ValueAsULong_Private_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663473);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ValueAsDecimal_Private_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663474);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ValueAsDouble_Private_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663475);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ValueAsDateTimeString_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663476);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ValueAsString_Private_String_BinXmlToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663477);
			XmlSqlBinaryReader.NativeMethodInfoPtr_GetInt16_Private_Int16_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663478);
			XmlSqlBinaryReader.NativeMethodInfoPtr_GetUInt16_Private_UInt16_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663479);
			XmlSqlBinaryReader.NativeMethodInfoPtr_GetInt32_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663480);
			XmlSqlBinaryReader.NativeMethodInfoPtr_GetUInt32_Private_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663481);
			XmlSqlBinaryReader.NativeMethodInfoPtr_GetInt64_Private_Int64_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663482);
			XmlSqlBinaryReader.NativeMethodInfoPtr_GetUInt64_Private_UInt64_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663483);
			XmlSqlBinaryReader.NativeMethodInfoPtr_GetSingle_Private_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663484);
			XmlSqlBinaryReader.NativeMethodInfoPtr_GetDouble_Private_Double_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663485);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ThrowUnexpectedToken_Private_Exception_BinXmlToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663486);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ThrowXmlException_Private_Exception_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663487);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ThrowXmlException_Private_Exception_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663488);
			XmlSqlBinaryReader.NativeMethodInfoPtr_ThrowNotSupported_Private_Exception_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, 100663489);
		}

		// Token: 0x06000128 RID: 296 RVA: 0x000089C8 File Offset: 0x00006BC8
		public XmlSqlBinaryReader(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000129 RID: 297 RVA: 0x000089D4 File Offset: 0x00006BD4
		// (set) Token: 0x0600012A RID: 298 RVA: 0x000089FF File Offset: 0x00006BFF
		public unsafe static Type TypeOfObject
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSqlBinaryReader.NativeFieldInfoPtr_TypeOfObject, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSqlBinaryReader.NativeFieldInfoPtr_TypeOfObject, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600012B RID: 299 RVA: 0x00008A14 File Offset: 0x00006C14
		// (set) Token: 0x0600012C RID: 300 RVA: 0x00008A3F File Offset: 0x00006C3F
		public unsafe static Type TypeOfString
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSqlBinaryReader.NativeFieldInfoPtr_TypeOfString, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSqlBinaryReader.NativeFieldInfoPtr_TypeOfString, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600012D RID: 301 RVA: 0x00008A54 File Offset: 0x00006C54
		// (set) Token: 0x0600012E RID: 302 RVA: 0x00008A7F File Offset: 0x00006C7F
		public unsafe static Il2CppReferenceArray<Type> TokenTypeMap
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSqlBinaryReader.NativeFieldInfoPtr_TokenTypeMap, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSqlBinaryReader.NativeFieldInfoPtr_TokenTypeMap, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600012F RID: 303 RVA: 0x00008A94 File Offset: 0x00006C94
		// (set) Token: 0x06000130 RID: 304 RVA: 0x00008ABF File Offset: 0x00006CBF
		public unsafe static Il2CppStructArray<byte> XsdKatmaiTimeScaleToValueLengthMap
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSqlBinaryReader.NativeFieldInfoPtr_XsdKatmaiTimeScaleToValueLengthMap, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSqlBinaryReader.NativeFieldInfoPtr_XsdKatmaiTimeScaleToValueLengthMap, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000131 RID: 305 RVA: 0x00008AD4 File Offset: 0x00006CD4
		// (set) Token: 0x06000132 RID: 306 RVA: 0x00008AFF File Offset: 0x00006CFF
		public unsafe static Il2CppStructArray<ReadState> ScanState2ReadState
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSqlBinaryReader.NativeFieldInfoPtr_ScanState2ReadState, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<ReadState>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSqlBinaryReader.NativeFieldInfoPtr_ScanState2ReadState, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000133 RID: 307 RVA: 0x00008B14 File Offset: 0x00006D14
		// (set) Token: 0x06000134 RID: 308 RVA: 0x00008B48 File Offset: 0x00006D48
		public unsafe Stream inStrm
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_inStrm);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_inStrm), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000135 RID: 309 RVA: 0x00008B70 File Offset: 0x00006D70
		// (set) Token: 0x06000136 RID: 310 RVA: 0x00008BA4 File Offset: 0x00006DA4
		public unsafe Il2CppStructArray<byte> data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_data);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000137 RID: 311 RVA: 0x00008BCC File Offset: 0x00006DCC
		// (set) Token: 0x06000138 RID: 312 RVA: 0x00008BF4 File Offset: 0x00006DF4
		public unsafe int pos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_pos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_pos)) = value;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000139 RID: 313 RVA: 0x00008C18 File Offset: 0x00006E18
		// (set) Token: 0x0600013A RID: 314 RVA: 0x00008C40 File Offset: 0x00006E40
		public unsafe int mark
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_mark);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_mark)) = value;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600013B RID: 315 RVA: 0x00008C64 File Offset: 0x00006E64
		// (set) Token: 0x0600013C RID: 316 RVA: 0x00008C8C File Offset: 0x00006E8C
		public unsafe int end
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_end);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_end)) = value;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600013D RID: 317 RVA: 0x00008CB0 File Offset: 0x00006EB0
		// (set) Token: 0x0600013E RID: 318 RVA: 0x00008CD8 File Offset: 0x00006ED8
		public unsafe long offset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_offset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_offset)) = value;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600013F RID: 319 RVA: 0x00008CFC File Offset: 0x00006EFC
		// (set) Token: 0x06000140 RID: 320 RVA: 0x00008D24 File Offset: 0x00006F24
		public unsafe bool eof
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_eof);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_eof)) = value;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000141 RID: 321 RVA: 0x00008D48 File Offset: 0x00006F48
		// (set) Token: 0x06000142 RID: 322 RVA: 0x00008D70 File Offset: 0x00006F70
		public unsafe bool sniffed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_sniffed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_sniffed)) = value;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000143 RID: 323 RVA: 0x00008D94 File Offset: 0x00006F94
		// (set) Token: 0x06000144 RID: 324 RVA: 0x00008DBC File Offset: 0x00006FBC
		public unsafe bool isEmpty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_isEmpty);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_isEmpty)) = value;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000145 RID: 325 RVA: 0x00008DE0 File Offset: 0x00006FE0
		// (set) Token: 0x06000146 RID: 326 RVA: 0x00008E08 File Offset: 0x00007008
		public unsafe int docState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_docState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_docState)) = value;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000147 RID: 327 RVA: 0x00008E2C File Offset: 0x0000702C
		// (set) Token: 0x06000148 RID: 328 RVA: 0x00008E5E File Offset: 0x0000705E
		public XmlSqlBinaryReader.SymbolTables symbolTables
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_symbolTables);
				return new XmlSqlBinaryReader.SymbolTables(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<XmlSqlBinaryReader.SymbolTables>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_symbolTables), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<XmlSqlBinaryReader.SymbolTables>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000149 RID: 329 RVA: 0x00008E94 File Offset: 0x00007094
		// (set) Token: 0x0600014A RID: 330 RVA: 0x00008EC8 File Offset: 0x000070C8
		public unsafe XmlNameTable xnt
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_xnt);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlNameTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_xnt), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600014B RID: 331 RVA: 0x00008EF0 File Offset: 0x000070F0
		// (set) Token: 0x0600014C RID: 332 RVA: 0x00008F18 File Offset: 0x00007118
		public unsafe bool xntFromSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_xntFromSettings);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_xntFromSettings)) = value;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600014D RID: 333 RVA: 0x00008F3C File Offset: 0x0000713C
		// (set) Token: 0x0600014E RID: 334 RVA: 0x00008F65 File Offset: 0x00007165
		public unsafe string xml
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_xml);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_xml), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600014F RID: 335 RVA: 0x00008F8C File Offset: 0x0000718C
		// (set) Token: 0x06000150 RID: 336 RVA: 0x00008FB5 File Offset: 0x000071B5
		public unsafe string xmlns
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_xmlns);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_xmlns), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000151 RID: 337 RVA: 0x00008FDC File Offset: 0x000071DC
		// (set) Token: 0x06000152 RID: 338 RVA: 0x00009005 File Offset: 0x00007205
		public unsafe string nsxmlns
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_nsxmlns);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_nsxmlns), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000153 RID: 339 RVA: 0x0000902C File Offset: 0x0000722C
		// (set) Token: 0x06000154 RID: 340 RVA: 0x00009055 File Offset: 0x00007255
		public unsafe string baseUri
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_baseUri);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_baseUri), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000155 RID: 341 RVA: 0x0000907C File Offset: 0x0000727C
		// (set) Token: 0x06000156 RID: 342 RVA: 0x000090A4 File Offset: 0x000072A4
		public unsafe XmlSqlBinaryReader.ScanState state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_state);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_state)) = value;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000157 RID: 343 RVA: 0x000090C8 File Offset: 0x000072C8
		// (set) Token: 0x06000158 RID: 344 RVA: 0x000090F0 File Offset: 0x000072F0
		public unsafe XmlNodeType nodetype
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_nodetype);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_nodetype)) = value;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000159 RID: 345 RVA: 0x00009114 File Offset: 0x00007314
		// (set) Token: 0x0600015A RID: 346 RVA: 0x0000913C File Offset: 0x0000733C
		public unsafe BinXmlToken token
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_token);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_token)) = value;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600015B RID: 347 RVA: 0x00009160 File Offset: 0x00007360
		// (set) Token: 0x0600015C RID: 348 RVA: 0x00009188 File Offset: 0x00007388
		public unsafe int attrIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_attrIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_attrIndex)) = value;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600015D RID: 349 RVA: 0x000091AC File Offset: 0x000073AC
		// (set) Token: 0x0600015E RID: 350 RVA: 0x000091DE File Offset: 0x000073DE
		public XmlSqlBinaryReader.QName qnameOther
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_qnameOther);
				return new XmlSqlBinaryReader.QName(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<XmlSqlBinaryReader.QName>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_qnameOther), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<XmlSqlBinaryReader.QName>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600015F RID: 351 RVA: 0x00009214 File Offset: 0x00007414
		// (set) Token: 0x06000160 RID: 352 RVA: 0x00009246 File Offset: 0x00007446
		public XmlSqlBinaryReader.QName qnameElement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_qnameElement);
				return new XmlSqlBinaryReader.QName(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<XmlSqlBinaryReader.QName>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_qnameElement), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<XmlSqlBinaryReader.QName>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000161 RID: 353 RVA: 0x0000927C File Offset: 0x0000747C
		// (set) Token: 0x06000162 RID: 354 RVA: 0x000092A4 File Offset: 0x000074A4
		public unsafe XmlNodeType parentNodeType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_parentNodeType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_parentNodeType)) = value;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000163 RID: 355 RVA: 0x000092C8 File Offset: 0x000074C8
		// (set) Token: 0x06000164 RID: 356 RVA: 0x000092FC File Offset: 0x000074FC
		public unsafe Il2CppReferenceArray<XmlSqlBinaryReader.ElemInfo> elementStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_elementStack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XmlSqlBinaryReader.ElemInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_elementStack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000165 RID: 357 RVA: 0x00009324 File Offset: 0x00007524
		// (set) Token: 0x06000166 RID: 358 RVA: 0x0000934C File Offset: 0x0000754C
		public unsafe int elemDepth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_elemDepth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_elemDepth)) = value;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000167 RID: 359 RVA: 0x00009370 File Offset: 0x00007570
		// (set) Token: 0x06000168 RID: 360 RVA: 0x000093A4 File Offset: 0x000075A4
		public unsafe Il2CppReferenceArray<XmlSqlBinaryReader.AttrInfo> attributes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_attributes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XmlSqlBinaryReader.AttrInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_attributes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000169 RID: 361 RVA: 0x000093CC File Offset: 0x000075CC
		// (set) Token: 0x0600016A RID: 362 RVA: 0x00009400 File Offset: 0x00007600
		public unsafe Il2CppStructArray<int> attrHashTbl
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_attrHashTbl);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_attrHashTbl), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600016B RID: 363 RVA: 0x00009428 File Offset: 0x00007628
		// (set) Token: 0x0600016C RID: 364 RVA: 0x00009450 File Offset: 0x00007650
		public unsafe int attrCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_attrCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_attrCount)) = value;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600016D RID: 365 RVA: 0x00009474 File Offset: 0x00007674
		// (set) Token: 0x0600016E RID: 366 RVA: 0x0000949C File Offset: 0x0000769C
		public unsafe int posAfterAttrs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_posAfterAttrs);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_posAfterAttrs)) = value;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600016F RID: 367 RVA: 0x000094C0 File Offset: 0x000076C0
		// (set) Token: 0x06000170 RID: 368 RVA: 0x000094E8 File Offset: 0x000076E8
		public unsafe bool xmlspacePreserve
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_xmlspacePreserve);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_xmlspacePreserve)) = value;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000171 RID: 369 RVA: 0x0000950C File Offset: 0x0000770C
		// (set) Token: 0x06000172 RID: 370 RVA: 0x00009534 File Offset: 0x00007734
		public unsafe int tokLen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_tokLen);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_tokLen)) = value;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000173 RID: 371 RVA: 0x00009558 File Offset: 0x00007758
		// (set) Token: 0x06000174 RID: 372 RVA: 0x00009580 File Offset: 0x00007780
		public unsafe int tokDataPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_tokDataPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_tokDataPos)) = value;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000175 RID: 373 RVA: 0x000095A4 File Offset: 0x000077A4
		// (set) Token: 0x06000176 RID: 374 RVA: 0x000095CC File Offset: 0x000077CC
		public unsafe bool hasTypedValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_hasTypedValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_hasTypedValue)) = value;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000177 RID: 375 RVA: 0x000095F0 File Offset: 0x000077F0
		// (set) Token: 0x06000178 RID: 376 RVA: 0x00009624 File Offset: 0x00007824
		public unsafe Type valueType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_valueType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_valueType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000179 RID: 377 RVA: 0x0000964C File Offset: 0x0000784C
		// (set) Token: 0x0600017A RID: 378 RVA: 0x00009675 File Offset: 0x00007875
		public unsafe string stringValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_stringValue);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_stringValue), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600017B RID: 379 RVA: 0x0000969C File Offset: 0x0000789C
		// (set) Token: 0x0600017C RID: 380 RVA: 0x000096D0 File Offset: 0x000078D0
		public unsafe Dictionary<string, XmlSqlBinaryReader.NamespaceDecl> namespaces
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_namespaces);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, XmlSqlBinaryReader.NamespaceDecl>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_namespaces), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600017D RID: 381 RVA: 0x000096F8 File Offset: 0x000078F8
		// (set) Token: 0x0600017E RID: 382 RVA: 0x0000972C File Offset: 0x0000792C
		public unsafe XmlSqlBinaryReader.NestedBinXml prevNameInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_prevNameInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSqlBinaryReader.NestedBinXml>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_prevNameInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600017F RID: 383 RVA: 0x00009754 File Offset: 0x00007954
		// (set) Token: 0x06000180 RID: 384 RVA: 0x00009788 File Offset: 0x00007988
		public unsafe XmlReader textXmlReader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_textXmlReader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlReader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_textXmlReader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000181 RID: 385 RVA: 0x000097B0 File Offset: 0x000079B0
		// (set) Token: 0x06000182 RID: 386 RVA: 0x000097D8 File Offset: 0x000079D8
		public unsafe bool closeInput
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_closeInput);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_closeInput)) = value;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000183 RID: 387 RVA: 0x000097FC File Offset: 0x000079FC
		// (set) Token: 0x06000184 RID: 388 RVA: 0x00009824 File Offset: 0x00007A24
		public unsafe bool checkCharacters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_checkCharacters);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_checkCharacters)) = value;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000185 RID: 389 RVA: 0x00009848 File Offset: 0x00007A48
		// (set) Token: 0x06000186 RID: 390 RVA: 0x00009870 File Offset: 0x00007A70
		public unsafe bool ignoreWhitespace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_ignoreWhitespace);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_ignoreWhitespace)) = value;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000187 RID: 391 RVA: 0x00009894 File Offset: 0x00007A94
		// (set) Token: 0x06000188 RID: 392 RVA: 0x000098BC File Offset: 0x00007ABC
		public unsafe bool ignorePIs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_ignorePIs);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_ignorePIs)) = value;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000189 RID: 393 RVA: 0x000098E0 File Offset: 0x00007AE0
		// (set) Token: 0x0600018A RID: 394 RVA: 0x00009908 File Offset: 0x00007B08
		public unsafe bool ignoreComments
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_ignoreComments);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_ignoreComments)) = value;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600018B RID: 395 RVA: 0x0000992C File Offset: 0x00007B2C
		// (set) Token: 0x0600018C RID: 396 RVA: 0x00009954 File Offset: 0x00007B54
		public unsafe DtdProcessing dtdProcessing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_dtdProcessing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_dtdProcessing)) = value;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600018D RID: 397 RVA: 0x00009978 File Offset: 0x00007B78
		// (set) Token: 0x0600018E RID: 398 RVA: 0x000099AC File Offset: 0x00007BAC
		public unsafe SecureStringHasher hasher
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_hasher);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SecureStringHasher>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_hasher), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600018F RID: 399 RVA: 0x000099D4 File Offset: 0x00007BD4
		// (set) Token: 0x06000190 RID: 400 RVA: 0x00009A06 File Offset: 0x00007C06
		public XmlCharType xmlCharType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_xmlCharType);
				return new XmlCharType(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_xmlCharType), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000191 RID: 401 RVA: 0x00009A3C File Offset: 0x00007C3C
		// (set) Token: 0x06000192 RID: 402 RVA: 0x00009A70 File Offset: 0x00007C70
		public unsafe Encoding unicode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_unicode);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_unicode), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000193 RID: 403 RVA: 0x00009A98 File Offset: 0x00007C98
		// (set) Token: 0x06000194 RID: 404 RVA: 0x00009AC0 File Offset: 0x00007CC0
		public unsafe byte version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_version);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NativeFieldInfoPtr_version)) = value;
			}
		}

		// Token: 0x040000C0 RID: 192
		private static readonly IntPtr NativeFieldInfoPtr_TypeOfObject;

		// Token: 0x040000C1 RID: 193
		private static readonly IntPtr NativeFieldInfoPtr_TypeOfString;

		// Token: 0x040000C2 RID: 194
		private static readonly IntPtr NativeFieldInfoPtr_TokenTypeMap;

		// Token: 0x040000C3 RID: 195
		private static readonly IntPtr NativeFieldInfoPtr_XsdKatmaiTimeScaleToValueLengthMap;

		// Token: 0x040000C4 RID: 196
		private static readonly IntPtr NativeFieldInfoPtr_ScanState2ReadState;

		// Token: 0x040000C5 RID: 197
		private static readonly IntPtr NativeFieldInfoPtr_inStrm;

		// Token: 0x040000C6 RID: 198
		private static readonly IntPtr NativeFieldInfoPtr_data;

		// Token: 0x040000C7 RID: 199
		private static readonly IntPtr NativeFieldInfoPtr_pos;

		// Token: 0x040000C8 RID: 200
		private static readonly IntPtr NativeFieldInfoPtr_mark;

		// Token: 0x040000C9 RID: 201
		private static readonly IntPtr NativeFieldInfoPtr_end;

		// Token: 0x040000CA RID: 202
		private static readonly IntPtr NativeFieldInfoPtr_offset;

		// Token: 0x040000CB RID: 203
		private static readonly IntPtr NativeFieldInfoPtr_eof;

		// Token: 0x040000CC RID: 204
		private static readonly IntPtr NativeFieldInfoPtr_sniffed;

		// Token: 0x040000CD RID: 205
		private static readonly IntPtr NativeFieldInfoPtr_isEmpty;

		// Token: 0x040000CE RID: 206
		private static readonly IntPtr NativeFieldInfoPtr_docState;

		// Token: 0x040000CF RID: 207
		private static readonly IntPtr NativeFieldInfoPtr_symbolTables;

		// Token: 0x040000D0 RID: 208
		private static readonly IntPtr NativeFieldInfoPtr_xnt;

		// Token: 0x040000D1 RID: 209
		private static readonly IntPtr NativeFieldInfoPtr_xntFromSettings;

		// Token: 0x040000D2 RID: 210
		private static readonly IntPtr NativeFieldInfoPtr_xml;

		// Token: 0x040000D3 RID: 211
		private static readonly IntPtr NativeFieldInfoPtr_xmlns;

		// Token: 0x040000D4 RID: 212
		private static readonly IntPtr NativeFieldInfoPtr_nsxmlns;

		// Token: 0x040000D5 RID: 213
		private static readonly IntPtr NativeFieldInfoPtr_baseUri;

		// Token: 0x040000D6 RID: 214
		private static readonly IntPtr NativeFieldInfoPtr_state;

		// Token: 0x040000D7 RID: 215
		private static readonly IntPtr NativeFieldInfoPtr_nodetype;

		// Token: 0x040000D8 RID: 216
		private static readonly IntPtr NativeFieldInfoPtr_token;

		// Token: 0x040000D9 RID: 217
		private static readonly IntPtr NativeFieldInfoPtr_attrIndex;

		// Token: 0x040000DA RID: 218
		private static readonly IntPtr NativeFieldInfoPtr_qnameOther;

		// Token: 0x040000DB RID: 219
		private static readonly IntPtr NativeFieldInfoPtr_qnameElement;

		// Token: 0x040000DC RID: 220
		private static readonly IntPtr NativeFieldInfoPtr_parentNodeType;

		// Token: 0x040000DD RID: 221
		private static readonly IntPtr NativeFieldInfoPtr_elementStack;

		// Token: 0x040000DE RID: 222
		private static readonly IntPtr NativeFieldInfoPtr_elemDepth;

		// Token: 0x040000DF RID: 223
		private static readonly IntPtr NativeFieldInfoPtr_attributes;

		// Token: 0x040000E0 RID: 224
		private static readonly IntPtr NativeFieldInfoPtr_attrHashTbl;

		// Token: 0x040000E1 RID: 225
		private static readonly IntPtr NativeFieldInfoPtr_attrCount;

		// Token: 0x040000E2 RID: 226
		private static readonly IntPtr NativeFieldInfoPtr_posAfterAttrs;

		// Token: 0x040000E3 RID: 227
		private static readonly IntPtr NativeFieldInfoPtr_xmlspacePreserve;

		// Token: 0x040000E4 RID: 228
		private static readonly IntPtr NativeFieldInfoPtr_tokLen;

		// Token: 0x040000E5 RID: 229
		private static readonly IntPtr NativeFieldInfoPtr_tokDataPos;

		// Token: 0x040000E6 RID: 230
		private static readonly IntPtr NativeFieldInfoPtr_hasTypedValue;

		// Token: 0x040000E7 RID: 231
		private static readonly IntPtr NativeFieldInfoPtr_valueType;

		// Token: 0x040000E8 RID: 232
		private static readonly IntPtr NativeFieldInfoPtr_stringValue;

		// Token: 0x040000E9 RID: 233
		private static readonly IntPtr NativeFieldInfoPtr_namespaces;

		// Token: 0x040000EA RID: 234
		private static readonly IntPtr NativeFieldInfoPtr_prevNameInfo;

		// Token: 0x040000EB RID: 235
		private static readonly IntPtr NativeFieldInfoPtr_textXmlReader;

		// Token: 0x040000EC RID: 236
		private static readonly IntPtr NativeFieldInfoPtr_closeInput;

		// Token: 0x040000ED RID: 237
		private static readonly IntPtr NativeFieldInfoPtr_checkCharacters;

		// Token: 0x040000EE RID: 238
		private static readonly IntPtr NativeFieldInfoPtr_ignoreWhitespace;

		// Token: 0x040000EF RID: 239
		private static readonly IntPtr NativeFieldInfoPtr_ignorePIs;

		// Token: 0x040000F0 RID: 240
		private static readonly IntPtr NativeFieldInfoPtr_ignoreComments;

		// Token: 0x040000F1 RID: 241
		private static readonly IntPtr NativeFieldInfoPtr_dtdProcessing;

		// Token: 0x040000F2 RID: 242
		private static readonly IntPtr NativeFieldInfoPtr_hasher;

		// Token: 0x040000F3 RID: 243
		private static readonly IntPtr NativeFieldInfoPtr_xmlCharType;

		// Token: 0x040000F4 RID: 244
		private static readonly IntPtr NativeFieldInfoPtr_unicode;

		// Token: 0x040000F5 RID: 245
		private static readonly IntPtr NativeFieldInfoPtr_version;

		// Token: 0x040000F6 RID: 246
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Stream_Il2CppStructArray_1_Byte_Int32_String_Boolean_XmlReaderSettings_0;

		// Token: 0x040000F7 RID: 247
		private static readonly IntPtr NativeMethodInfoPtr_get_Settings_Public_Virtual_get_XmlReaderSettings_0;

		// Token: 0x040000F8 RID: 248
		private static readonly IntPtr NativeMethodInfoPtr_get_NodeType_Public_Virtual_get_XmlNodeType_0;

		// Token: 0x040000F9 RID: 249
		private static readonly IntPtr NativeMethodInfoPtr_get_LocalName_Public_Virtual_get_String_0;

		// Token: 0x040000FA RID: 250
		private static readonly IntPtr NativeMethodInfoPtr_get_NamespaceURI_Public_Virtual_get_String_0;

		// Token: 0x040000FB RID: 251
		private static readonly IntPtr NativeMethodInfoPtr_get_Prefix_Public_Virtual_get_String_0;

		// Token: 0x040000FC RID: 252
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_Virtual_get_String_0;

		// Token: 0x040000FD RID: 253
		private static readonly IntPtr NativeMethodInfoPtr_get_Depth_Public_Virtual_get_Int32_0;

		// Token: 0x040000FE RID: 254
		private static readonly IntPtr NativeMethodInfoPtr_get_BaseURI_Public_Virtual_get_String_0;

		// Token: 0x040000FF RID: 255
		private static readonly IntPtr NativeMethodInfoPtr_get_IsEmptyElement_Public_Virtual_get_Boolean_0;

		// Token: 0x04000100 RID: 256
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlSpace_Public_Virtual_get_XmlSpace_0;

		// Token: 0x04000101 RID: 257
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlLang_Public_Virtual_get_String_0;

		// Token: 0x04000102 RID: 258
		private static readonly IntPtr NativeMethodInfoPtr_get_ValueType_Public_Virtual_get_Type_0;

		// Token: 0x04000103 RID: 259
		private static readonly IntPtr NativeMethodInfoPtr_get_AttributeCount_Public_Virtual_get_Int32_0;

		// Token: 0x04000104 RID: 260
		private static readonly IntPtr NativeMethodInfoPtr_GetAttribute_Public_Virtual_String_String_String_0;

		// Token: 0x04000105 RID: 261
		private static readonly IntPtr NativeMethodInfoPtr_GetAttribute_Public_Virtual_String_String_0;

		// Token: 0x04000106 RID: 262
		private static readonly IntPtr NativeMethodInfoPtr_GetAttribute_Public_Virtual_String_Int32_0;

		// Token: 0x04000107 RID: 263
		private static readonly IntPtr NativeMethodInfoPtr_MoveToAttribute_Public_Virtual_Boolean_String_0;

		// Token: 0x04000108 RID: 264
		private static readonly IntPtr NativeMethodInfoPtr_MoveToAttribute_Public_Virtual_Void_Int32_0;

		// Token: 0x04000109 RID: 265
		private static readonly IntPtr NativeMethodInfoPtr_MoveToFirstAttribute_Public_Virtual_Boolean_0;

		// Token: 0x0400010A RID: 266
		private static readonly IntPtr NativeMethodInfoPtr_MoveToNextAttribute_Public_Virtual_Boolean_0;

		// Token: 0x0400010B RID: 267
		private static readonly IntPtr NativeMethodInfoPtr_MoveToElement_Public_Virtual_Boolean_0;

		// Token: 0x0400010C RID: 268
		private static readonly IntPtr NativeMethodInfoPtr_get_EOF_Public_Virtual_get_Boolean_0;

		// Token: 0x0400010D RID: 269
		private static readonly IntPtr NativeMethodInfoPtr_ReadAttributeValue_Public_Virtual_Boolean_0;

		// Token: 0x0400010E RID: 270
		private static readonly IntPtr NativeMethodInfoPtr_Close_Public_Virtual_Void_0;

		// Token: 0x0400010F RID: 271
		private static readonly IntPtr NativeMethodInfoPtr_get_NameTable_Public_Virtual_get_XmlNameTable_0;

		// Token: 0x04000110 RID: 272
		private static readonly IntPtr NativeMethodInfoPtr_LookupNamespace_Public_Virtual_String_String_0;

		// Token: 0x04000111 RID: 273
		private static readonly IntPtr NativeMethodInfoPtr_ResolveEntity_Public_Virtual_Void_0;

		// Token: 0x04000112 RID: 274
		private static readonly IntPtr NativeMethodInfoPtr_get_ReadState_Public_Virtual_get_ReadState_0;

		// Token: 0x04000113 RID: 275
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Virtual_Boolean_0;

		// Token: 0x04000114 RID: 276
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IXmlNamespaceResolver_GetNamespacesInScope_Private_Virtual_Final_New_IDictionary_2_String_String_XmlNamespaceScope_0;

		// Token: 0x04000115 RID: 277
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IXmlNamespaceResolver_LookupPrefix_Private_Virtual_Final_New_String_String_0;

		// Token: 0x04000116 RID: 278
		private static readonly IntPtr NativeMethodInfoPtr_VerifyVersion_Private_Void_Int32_BinXmlToken_0;

		// Token: 0x04000117 RID: 279
		private static readonly IntPtr NativeMethodInfoPtr_AddInitNamespace_Private_Void_String_String_0;

		// Token: 0x04000118 RID: 280
		private static readonly IntPtr NativeMethodInfoPtr_AddName_Private_Void_0;

		// Token: 0x04000119 RID: 281
		private static readonly IntPtr NativeMethodInfoPtr_AddQName_Private_Void_0;

		// Token: 0x0400011A RID: 282
		private static readonly IntPtr NativeMethodInfoPtr_NameFlush_Private_Void_0;

		// Token: 0x0400011B RID: 283
		private static readonly IntPtr NativeMethodInfoPtr_SkipExtn_Private_Void_0;

		// Token: 0x0400011C RID: 284
		private static readonly IntPtr NativeMethodInfoPtr_ReadQNameRef_Private_Int32_0;

		// Token: 0x0400011D RID: 285
		private static readonly IntPtr NativeMethodInfoPtr_ReadNameRef_Private_Int32_0;

		// Token: 0x0400011E RID: 286
		private static readonly IntPtr NativeMethodInfoPtr_FillAllowEOF_Private_Boolean_0;

		// Token: 0x0400011F RID: 287
		private static readonly IntPtr NativeMethodInfoPtr_Fill__Private_Void_Int32_0;

		// Token: 0x04000120 RID: 288
		private static readonly IntPtr NativeMethodInfoPtr_Fill_Private_Void_Int32_0;

		// Token: 0x04000121 RID: 289
		private static readonly IntPtr NativeMethodInfoPtr_ReadByte_Private_Byte_0;

		// Token: 0x04000122 RID: 290
		private static readonly IntPtr NativeMethodInfoPtr_ReadUShort_Private_UInt16_0;

		// Token: 0x04000123 RID: 291
		private static readonly IntPtr NativeMethodInfoPtr_ParseMB32_Private_Int32_0;

		// Token: 0x04000124 RID: 292
		private static readonly IntPtr NativeMethodInfoPtr_ParseMB32__Private_Int32_Byte_0;

		// Token: 0x04000125 RID: 293
		private static readonly IntPtr NativeMethodInfoPtr_ParseMB32_Private_Int32_Int32_0;

		// Token: 0x04000126 RID: 294
		private static readonly IntPtr NativeMethodInfoPtr_ParseMB64_Private_Int32_0;

		// Token: 0x04000127 RID: 295
		private static readonly IntPtr NativeMethodInfoPtr_PeekToken_Private_BinXmlToken_0;

		// Token: 0x04000128 RID: 296
		private static readonly IntPtr NativeMethodInfoPtr_ReadToken_Private_BinXmlToken_0;

		// Token: 0x04000129 RID: 297
		private static readonly IntPtr NativeMethodInfoPtr_NextToken2_Private_BinXmlToken_BinXmlToken_0;

		// Token: 0x0400012A RID: 298
		private static readonly IntPtr NativeMethodInfoPtr_NextToken1_Private_BinXmlToken_0;

		// Token: 0x0400012B RID: 299
		private static readonly IntPtr NativeMethodInfoPtr_NextToken_Private_BinXmlToken_0;

		// Token: 0x0400012C RID: 300
		private static readonly IntPtr NativeMethodInfoPtr_PeekNextToken_Private_BinXmlToken_0;

		// Token: 0x0400012D RID: 301
		private static readonly IntPtr NativeMethodInfoPtr_RescanNextToken_Private_BinXmlToken_0;

		// Token: 0x0400012E RID: 302
		private static readonly IntPtr NativeMethodInfoPtr_ParseText_Private_String_0;

		// Token: 0x0400012F RID: 303
		private static readonly IntPtr NativeMethodInfoPtr_ScanText_Private_Int32_byref_Int32_0;

		// Token: 0x04000130 RID: 304
		private static readonly IntPtr NativeMethodInfoPtr_GetString_Private_String_Int32_Int32_0;

		// Token: 0x04000131 RID: 305
		private static readonly IntPtr NativeMethodInfoPtr_GetStringAligned_Private_String_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x04000132 RID: 306
		private static readonly IntPtr NativeMethodInfoPtr_GetAttributeText_Private_String_Int32_0;

		// Token: 0x04000133 RID: 307
		private static readonly IntPtr NativeMethodInfoPtr_LocateAttribute_Private_Int32_String_String_0;

		// Token: 0x04000134 RID: 308
		private static readonly IntPtr NativeMethodInfoPtr_LocateAttribute_Private_Int32_String_0;

		// Token: 0x04000135 RID: 309
		private static readonly IntPtr NativeMethodInfoPtr_PositionOnAttribute_Private_Void_Int32_0;

		// Token: 0x04000136 RID: 310
		private static readonly IntPtr NativeMethodInfoPtr_GrowElements_Private_Void_0;

		// Token: 0x04000137 RID: 311
		private static readonly IntPtr NativeMethodInfoPtr_GrowAttributes_Private_Void_0;

		// Token: 0x04000138 RID: 312
		private static readonly IntPtr NativeMethodInfoPtr_ClearAttributes_Private_Void_0;

		// Token: 0x04000139 RID: 313
		private static readonly IntPtr NativeMethodInfoPtr_PushNamespace_Private_Void_String_String_Boolean_0;

		// Token: 0x0400013A RID: 314
		private static readonly IntPtr NativeMethodInfoPtr_PopNamespaces_Private_Void_NamespaceDecl_0;

		// Token: 0x0400013B RID: 315
		private static readonly IntPtr NativeMethodInfoPtr_GenerateImpliedXmlnsAttrs_Private_Void_0;

		// Token: 0x0400013C RID: 316
		private static readonly IntPtr NativeMethodInfoPtr_ReadInit_Private_Boolean_Boolean_0;

		// Token: 0x0400013D RID: 317
		private static readonly IntPtr NativeMethodInfoPtr_ScanAttributes_Private_Void_0;

		// Token: 0x0400013E RID: 318
		private static readonly IntPtr NativeMethodInfoPtr_SimpleCheckForDuplicateAttributes_Private_Void_0;

		// Token: 0x0400013F RID: 319
		private static readonly IntPtr NativeMethodInfoPtr_HashCheckForDuplicateAttributes_Private_Void_0;

		// Token: 0x04000140 RID: 320
		private static readonly IntPtr NativeMethodInfoPtr_XmlDeclValue_Private_String_0;

		// Token: 0x04000141 RID: 321
		private static readonly IntPtr NativeMethodInfoPtr_CDATAValue_Private_String_0;

		// Token: 0x04000142 RID: 322
		private static readonly IntPtr NativeMethodInfoPtr_FinishCDATA_Private_Void_0;

		// Token: 0x04000143 RID: 323
		private static readonly IntPtr NativeMethodInfoPtr_FinishEndElement_Private_Void_0;

		// Token: 0x04000144 RID: 324
		private static readonly IntPtr NativeMethodInfoPtr_ReadDoc_Private_Boolean_0;

		// Token: 0x04000145 RID: 325
		private static readonly IntPtr NativeMethodInfoPtr_ImplReadData_Private_Void_BinXmlToken_0;

		// Token: 0x04000146 RID: 326
		private static readonly IntPtr NativeMethodInfoPtr_ImplReadElement_Private_Void_0;

		// Token: 0x04000147 RID: 327
		private static readonly IntPtr NativeMethodInfoPtr_ImplReadEndElement_Private_Void_0;

		// Token: 0x04000148 RID: 328
		private static readonly IntPtr NativeMethodInfoPtr_ImplReadDoctype_Private_Void_0;

		// Token: 0x04000149 RID: 329
		private static readonly IntPtr NativeMethodInfoPtr_ImplReadPI_Private_Void_0;

		// Token: 0x0400014A RID: 330
		private static readonly IntPtr NativeMethodInfoPtr_ImplReadComment_Private_Void_0;

		// Token: 0x0400014B RID: 331
		private static readonly IntPtr NativeMethodInfoPtr_ImplReadCDATA_Private_Void_0;

		// Token: 0x0400014C RID: 332
		private static readonly IntPtr NativeMethodInfoPtr_ImplReadNest_Private_Void_0;

		// Token: 0x0400014D RID: 333
		private static readonly IntPtr NativeMethodInfoPtr_ImplReadEndNest_Private_Void_0;

		// Token: 0x0400014E RID: 334
		private static readonly IntPtr NativeMethodInfoPtr_ImplReadXmlText_Private_Void_0;

		// Token: 0x0400014F RID: 335
		private static readonly IntPtr NativeMethodInfoPtr_UpdateFromTextReader_Private_Void_0;

		// Token: 0x04000150 RID: 336
		private static readonly IntPtr NativeMethodInfoPtr_UpdateFromTextReader_Private_Boolean_Boolean_0;

		// Token: 0x04000151 RID: 337
		private static readonly IntPtr NativeMethodInfoPtr_CheckAllowContent_Private_Void_0;

		// Token: 0x04000152 RID: 338
		private static readonly IntPtr NativeMethodInfoPtr_GenerateTokenTypeMap_Private_Void_0;

		// Token: 0x04000153 RID: 339
		private static readonly IntPtr NativeMethodInfoPtr_GetValueType_Private_Type_BinXmlToken_0;

		// Token: 0x04000154 RID: 340
		private static readonly IntPtr NativeMethodInfoPtr_ReScanOverValue_Private_Void_BinXmlToken_0;

		// Token: 0x04000155 RID: 341
		private static readonly IntPtr NativeMethodInfoPtr_ScanOverValue_Private_XmlNodeType_BinXmlToken_Boolean_Boolean_0;

		// Token: 0x04000156 RID: 342
		private static readonly IntPtr NativeMethodInfoPtr_ScanOverAnyValue_Private_XmlNodeType_BinXmlToken_Boolean_Boolean_0;

		// Token: 0x04000157 RID: 343
		private static readonly IntPtr NativeMethodInfoPtr_CheckText_Private_XmlNodeType_Boolean_0;

		// Token: 0x04000158 RID: 344
		private static readonly IntPtr NativeMethodInfoPtr_CheckTextIsWS_Private_XmlNodeType_0;

		// Token: 0x04000159 RID: 345
		private static readonly IntPtr NativeMethodInfoPtr_CheckValueTokenBounds_Private_Void_0;

		// Token: 0x0400015A RID: 346
		private static readonly IntPtr NativeMethodInfoPtr_GetXsdKatmaiTokenLength_Private_Int32_BinXmlToken_0;

		// Token: 0x0400015B RID: 347
		private static readonly IntPtr NativeMethodInfoPtr_XsdKatmaiTimeScaleToValueLength_Private_Int32_Byte_0;

		// Token: 0x0400015C RID: 348
		private static readonly IntPtr NativeMethodInfoPtr_ValueAsLong_Private_Int64_0;

		// Token: 0x0400015D RID: 349
		private static readonly IntPtr NativeMethodInfoPtr_ValueAsULong_Private_UInt64_0;

		// Token: 0x0400015E RID: 350
		private static readonly IntPtr NativeMethodInfoPtr_ValueAsDecimal_Private_Decimal_0;

		// Token: 0x0400015F RID: 351
		private static readonly IntPtr NativeMethodInfoPtr_ValueAsDouble_Private_Double_0;

		// Token: 0x04000160 RID: 352
		private static readonly IntPtr NativeMethodInfoPtr_ValueAsDateTimeString_Private_String_0;

		// Token: 0x04000161 RID: 353
		private static readonly IntPtr NativeMethodInfoPtr_ValueAsString_Private_String_BinXmlToken_0;

		// Token: 0x04000162 RID: 354
		private static readonly IntPtr NativeMethodInfoPtr_GetInt16_Private_Int16_Int32_0;

		// Token: 0x04000163 RID: 355
		private static readonly IntPtr NativeMethodInfoPtr_GetUInt16_Private_UInt16_Int32_0;

		// Token: 0x04000164 RID: 356
		private static readonly IntPtr NativeMethodInfoPtr_GetInt32_Private_Int32_Int32_0;

		// Token: 0x04000165 RID: 357
		private static readonly IntPtr NativeMethodInfoPtr_GetUInt32_Private_UInt32_Int32_0;

		// Token: 0x04000166 RID: 358
		private static readonly IntPtr NativeMethodInfoPtr_GetInt64_Private_Int64_Int32_0;

		// Token: 0x04000167 RID: 359
		private static readonly IntPtr NativeMethodInfoPtr_GetUInt64_Private_UInt64_Int32_0;

		// Token: 0x04000168 RID: 360
		private static readonly IntPtr NativeMethodInfoPtr_GetSingle_Private_Single_Int32_0;

		// Token: 0x04000169 RID: 361
		private static readonly IntPtr NativeMethodInfoPtr_GetDouble_Private_Double_Int32_0;

		// Token: 0x0400016A RID: 362
		private static readonly IntPtr NativeMethodInfoPtr_ThrowUnexpectedToken_Private_Exception_BinXmlToken_0;

		// Token: 0x0400016B RID: 363
		private static readonly IntPtr NativeMethodInfoPtr_ThrowXmlException_Private_Exception_String_0;

		// Token: 0x0400016C RID: 364
		private static readonly IntPtr NativeMethodInfoPtr_ThrowXmlException_Private_Exception_String_String_String_0;

		// Token: 0x0400016D RID: 365
		private static readonly IntPtr NativeMethodInfoPtr_ThrowNotSupported_Private_Exception_String_0;

		// Token: 0x02000013 RID: 19
		public enum ScanState
		{
			// Token: 0x0400016F RID: 367
			Doc,
			// Token: 0x04000170 RID: 368
			XmlText,
			// Token: 0x04000171 RID: 369
			Attr,
			// Token: 0x04000172 RID: 370
			AttrVal,
			// Token: 0x04000173 RID: 371
			AttrValPseudoValue,
			// Token: 0x04000174 RID: 372
			Init,
			// Token: 0x04000175 RID: 373
			Error,
			// Token: 0x04000176 RID: 374
			EnumValue7,
			// Token: 0x04000177 RID: 375
			Closed
		}

		// Token: 0x02000014 RID: 20
		public sealed class QName : ValueType
		{
			// Token: 0x06000195 RID: 405 RVA: 0x00009AE4 File Offset: 0x00007CE4
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 492950, RefRangeEnd = 492952, XrefRangeStart = 492947, XrefRangeEnd = 492950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe QName(string prefix, string lname, string nsUri)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSqlBinaryReader.QName>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(lname);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(nsUri);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.QName.NativeMethodInfoPtr__ctor_Public_Void_String_String_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000196 RID: 406 RVA: 0x00009B7C File Offset: 0x00007D7C
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 492950, RefRangeEnd = 492952, XrefRangeStart = 492950, XrefRangeEnd = 492952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Set(string prefix, string lname, string nsUri)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(lname);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(nsUri);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.QName.NativeMethodInfoPtr_Set_Public_Void_String_String_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000197 RID: 407 RVA: 0x00009C0C File Offset: 0x00007E0C
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 492957, RefRangeEnd = 492959, XrefRangeStart = 492952, XrefRangeEnd = 492957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Clear()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.QName.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000198 RID: 408 RVA: 0x00009C54 File Offset: 0x00007E54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 492959, XrefRangeEnd = 492960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MatchNs(string lname, string nsUri)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(lname);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(nsUri);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.QName.NativeMethodInfoPtr_MatchNs_Public_Boolean_String_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000199 RID: 409 RVA: 0x00009CD8 File Offset: 0x00007ED8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 492960, XrefRangeEnd = 492961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MatchPrefix(string prefix, string lname)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(lname);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.QName.NativeMethodInfoPtr_MatchPrefix_Public_Boolean_String_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600019A RID: 410 RVA: 0x00009D5C File Offset: 0x00007F5C
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 492963, RefRangeEnd = 492965, XrefRangeStart = 492961, XrefRangeEnd = 492963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void CheckPrefixNS(string prefix, string namespaceUri)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(namespaceUri);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.QName.NativeMethodInfoPtr_CheckPrefixNS_Public_Void_String_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600019B RID: 411 RVA: 0x00009DD4 File Offset: 0x00007FD4
			[CallerCount(0)]
			public unsafe override int GetHashCode()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.QName.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600019C RID: 412 RVA: 0x00009E2C File Offset: 0x0000802C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 492965, XrefRangeEnd = 492967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int GetNSHashCode(SecureStringHasher hasher)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(hasher);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.QName.NativeMethodInfoPtr_GetNSHashCode_Public_Int32_SecureStringHasher_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600019D RID: 413 RVA: 0x00009E98 File Offset: 0x00008098
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 492967, XrefRangeEnd = 492973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool Equals(Object other)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.QName.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600019E RID: 414 RVA: 0x00009F04 File Offset: 0x00008104
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 492973, XrefRangeEnd = 492976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override string ToString()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.QName.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0600019F RID: 415 RVA: 0x00009F54 File Offset: 0x00008154
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 492976, XrefRangeEnd = 492979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool operator ==(XmlSqlBinaryReader.QName a, XmlSqlBinaryReader.QName b)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(a));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(b));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.QName.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_QName_QName_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060001A0 RID: 416 RVA: 0x00009FD0 File Offset: 0x000081D0
			// Note: this type is marked as 'beforefieldinit'.
			static QName()
			{
				Il2CppClassPointerStore<XmlSqlBinaryReader.QName>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "QName");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSqlBinaryReader.QName>.NativeClassPtr);
				XmlSqlBinaryReader.QName.NativeFieldInfoPtr_prefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader.QName>.NativeClassPtr, "prefix");
				XmlSqlBinaryReader.QName.NativeFieldInfoPtr_localname = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader.QName>.NativeClassPtr, "localname");
				XmlSqlBinaryReader.QName.NativeFieldInfoPtr_namespaceUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader.QName>.NativeClassPtr, "namespaceUri");
				XmlSqlBinaryReader.QName.NativeMethodInfoPtr__ctor_Public_Void_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader.QName>.NativeClassPtr, 100663491);
				XmlSqlBinaryReader.QName.NativeMethodInfoPtr_Set_Public_Void_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader.QName>.NativeClassPtr, 100663492);
				XmlSqlBinaryReader.QName.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader.QName>.NativeClassPtr, 100663493);
				XmlSqlBinaryReader.QName.NativeMethodInfoPtr_MatchNs_Public_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader.QName>.NativeClassPtr, 100663494);
				XmlSqlBinaryReader.QName.NativeMethodInfoPtr_MatchPrefix_Public_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader.QName>.NativeClassPtr, 100663495);
				XmlSqlBinaryReader.QName.NativeMethodInfoPtr_CheckPrefixNS_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader.QName>.NativeClassPtr, 100663496);
				XmlSqlBinaryReader.QName.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader.QName>.NativeClassPtr, 100663497);
				XmlSqlBinaryReader.QName.NativeMethodInfoPtr_GetNSHashCode_Public_Int32_SecureStringHasher_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader.QName>.NativeClassPtr, 100663498);
				XmlSqlBinaryReader.QName.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader.QName>.NativeClassPtr, 100663499);
				XmlSqlBinaryReader.QName.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader.QName>.NativeClassPtr, 100663500);
				XmlSqlBinaryReader.QName.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_QName_QName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader.QName>.NativeClassPtr, 100663501);
			}

			// Token: 0x060001A1 RID: 417 RVA: 0x0000A113 File Offset: 0x00008313
			public QName(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060001A2 RID: 418 RVA: 0x0000A11C File Offset: 0x0000831C
			public QName()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSqlBinaryReader.QName>.NativeClassPtr))
			{
			}

			// Token: 0x1700006D RID: 109
			// (get) Token: 0x060001A3 RID: 419 RVA: 0x0000A130 File Offset: 0x00008330
			// (set) Token: 0x060001A4 RID: 420 RVA: 0x0000A159 File Offset: 0x00008359
			public unsafe string prefix
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.QName.NativeFieldInfoPtr_prefix);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.QName.NativeFieldInfoPtr_prefix), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700006E RID: 110
			// (get) Token: 0x060001A5 RID: 421 RVA: 0x0000A180 File Offset: 0x00008380
			// (set) Token: 0x060001A6 RID: 422 RVA: 0x0000A1A9 File Offset: 0x000083A9
			public unsafe string localname
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.QName.NativeFieldInfoPtr_localname);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.QName.NativeFieldInfoPtr_localname), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700006F RID: 111
			// (get) Token: 0x060001A7 RID: 423 RVA: 0x0000A1D0 File Offset: 0x000083D0
			// (set) Token: 0x060001A8 RID: 424 RVA: 0x0000A1F9 File Offset: 0x000083F9
			public unsafe string namespaceUri
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.QName.NativeFieldInfoPtr_namespaceUri);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.QName.NativeFieldInfoPtr_namespaceUri), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000178 RID: 376
			private static readonly IntPtr NativeFieldInfoPtr_prefix;

			// Token: 0x04000179 RID: 377
			private static readonly IntPtr NativeFieldInfoPtr_localname;

			// Token: 0x0400017A RID: 378
			private static readonly IntPtr NativeFieldInfoPtr_namespaceUri;

			// Token: 0x0400017B RID: 379
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_String_0;

			// Token: 0x0400017C RID: 380
			private static readonly IntPtr NativeMethodInfoPtr_Set_Public_Void_String_String_String_0;

			// Token: 0x0400017D RID: 381
			private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

			// Token: 0x0400017E RID: 382
			private static readonly IntPtr NativeMethodInfoPtr_MatchNs_Public_Boolean_String_String_0;

			// Token: 0x0400017F RID: 383
			private static readonly IntPtr NativeMethodInfoPtr_MatchPrefix_Public_Boolean_String_String_0;

			// Token: 0x04000180 RID: 384
			private static readonly IntPtr NativeMethodInfoPtr_CheckPrefixNS_Public_Void_String_String_0;

			// Token: 0x04000181 RID: 385
			private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

			// Token: 0x04000182 RID: 386
			private static readonly IntPtr NativeMethodInfoPtr_GetNSHashCode_Public_Int32_SecureStringHasher_0;

			// Token: 0x04000183 RID: 387
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

			// Token: 0x04000184 RID: 388
			private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

			// Token: 0x04000185 RID: 389
			private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_QName_QName_0;
		}

		// Token: 0x02000015 RID: 21
		public sealed class ElemInfo : ValueType
		{
			// Token: 0x060001A9 RID: 425 RVA: 0x0000A220 File Offset: 0x00008420
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 492979, XrefRangeEnd = 492981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Set(XmlSqlBinaryReader.QName name, bool xmlspacePreserve)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(name));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref xmlspacePreserve;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.ElemInfo.NativeMethodInfoPtr_Set_Public_Void_QName_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001AA RID: 426 RVA: 0x0000A298 File Offset: 0x00008498
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 492981, XrefRangeEnd = 492982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe XmlSqlBinaryReader.NamespaceDecl Clear()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.ElemInfo.NativeMethodInfoPtr_Clear_Public_NamespaceDecl_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSqlBinaryReader.NamespaceDecl>(intPtr3) : null;
			}

			// Token: 0x060001AB RID: 427 RVA: 0x0000A2F4 File Offset: 0x000084F4
			// Note: this type is marked as 'beforefieldinit'.
			static ElemInfo()
			{
				Il2CppClassPointerStore<XmlSqlBinaryReader.ElemInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "ElemInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSqlBinaryReader.ElemInfo>.NativeClassPtr);
				XmlSqlBinaryReader.ElemInfo.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader.ElemInfo>.NativeClassPtr, "name");
				XmlSqlBinaryReader.ElemInfo.NativeFieldInfoPtr_xmlLang = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader.ElemInfo>.NativeClassPtr, "xmlLang");
				XmlSqlBinaryReader.ElemInfo.NativeFieldInfoPtr_xmlSpace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader.ElemInfo>.NativeClassPtr, "xmlSpace");
				XmlSqlBinaryReader.ElemInfo.NativeFieldInfoPtr_xmlspacePreserve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader.ElemInfo>.NativeClassPtr, "xmlspacePreserve");
				XmlSqlBinaryReader.ElemInfo.NativeFieldInfoPtr_nsdecls = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader.ElemInfo>.NativeClassPtr, "nsdecls");
				XmlSqlBinaryReader.ElemInfo.NativeMethodInfoPtr_Set_Public_Void_QName_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader.ElemInfo>.NativeClassPtr, 100663502);
				XmlSqlBinaryReader.ElemInfo.NativeMethodInfoPtr_Clear_Public_NamespaceDecl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader.ElemInfo>.NativeClassPtr, 100663503);
			}

			// Token: 0x060001AC RID: 428 RVA: 0x0000A113 File Offset: 0x00008313
			public ElemInfo(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060001AD RID: 429 RVA: 0x0000A3AB File Offset: 0x000085AB
			public ElemInfo()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSqlBinaryReader.ElemInfo>.NativeClassPtr))
			{
			}

			// Token: 0x17000070 RID: 112
			// (get) Token: 0x060001AE RID: 430 RVA: 0x0000A3C0 File Offset: 0x000085C0
			// (set) Token: 0x060001AF RID: 431 RVA: 0x0000A3F2 File Offset: 0x000085F2
			public XmlSqlBinaryReader.QName name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.ElemInfo.NativeFieldInfoPtr_name);
					return new XmlSqlBinaryReader.QName(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<XmlSqlBinaryReader.QName>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.ElemInfo.NativeFieldInfoPtr_name), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<XmlSqlBinaryReader.QName>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000071 RID: 113
			// (get) Token: 0x060001B0 RID: 432 RVA: 0x0000A428 File Offset: 0x00008628
			// (set) Token: 0x060001B1 RID: 433 RVA: 0x0000A451 File Offset: 0x00008651
			public unsafe string xmlLang
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.ElemInfo.NativeFieldInfoPtr_xmlLang);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.ElemInfo.NativeFieldInfoPtr_xmlLang), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000072 RID: 114
			// (get) Token: 0x060001B2 RID: 434 RVA: 0x0000A478 File Offset: 0x00008678
			// (set) Token: 0x060001B3 RID: 435 RVA: 0x0000A4A0 File Offset: 0x000086A0
			public unsafe XmlSpace xmlSpace
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.ElemInfo.NativeFieldInfoPtr_xmlSpace);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.ElemInfo.NativeFieldInfoPtr_xmlSpace)) = value;
				}
			}

			// Token: 0x17000073 RID: 115
			// (get) Token: 0x060001B4 RID: 436 RVA: 0x0000A4C4 File Offset: 0x000086C4
			// (set) Token: 0x060001B5 RID: 437 RVA: 0x0000A4EC File Offset: 0x000086EC
			public unsafe bool xmlspacePreserve
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.ElemInfo.NativeFieldInfoPtr_xmlspacePreserve);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.ElemInfo.NativeFieldInfoPtr_xmlspacePreserve)) = value;
				}
			}

			// Token: 0x17000074 RID: 116
			// (get) Token: 0x060001B6 RID: 438 RVA: 0x0000A510 File Offset: 0x00008710
			// (set) Token: 0x060001B7 RID: 439 RVA: 0x0000A544 File Offset: 0x00008744
			public unsafe XmlSqlBinaryReader.NamespaceDecl nsdecls
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.ElemInfo.NativeFieldInfoPtr_nsdecls);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSqlBinaryReader.NamespaceDecl>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.ElemInfo.NativeFieldInfoPtr_nsdecls), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000186 RID: 390
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x04000187 RID: 391
			private static readonly IntPtr NativeFieldInfoPtr_xmlLang;

			// Token: 0x04000188 RID: 392
			private static readonly IntPtr NativeFieldInfoPtr_xmlSpace;

			// Token: 0x04000189 RID: 393
			private static readonly IntPtr NativeFieldInfoPtr_xmlspacePreserve;

			// Token: 0x0400018A RID: 394
			private static readonly IntPtr NativeFieldInfoPtr_nsdecls;

			// Token: 0x0400018B RID: 395
			private static readonly IntPtr NativeMethodInfoPtr_Set_Public_Void_QName_Boolean_0;

			// Token: 0x0400018C RID: 396
			private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_NamespaceDecl_0;
		}

		// Token: 0x02000016 RID: 22
		public sealed class AttrInfo : ValueType
		{
			// Token: 0x060001B8 RID: 440 RVA: 0x0000A56C File Offset: 0x0000876C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 492982, XrefRangeEnd = 492984, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Set(XmlSqlBinaryReader.QName n, string v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(n));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(v);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.AttrInfo.NativeMethodInfoPtr_Set_Public_Void_QName_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001B9 RID: 441 RVA: 0x0000A5E8 File Offset: 0x000087E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 492984, XrefRangeEnd = 492986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Set(XmlSqlBinaryReader.QName n, int pos)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(n));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pos;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.AttrInfo.NativeMethodInfoPtr_Set_Public_Void_QName_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001BA RID: 442 RVA: 0x0000A660 File Offset: 0x00008860
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 492986, XrefRangeEnd = 492988, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void GetLocalnameAndNamespaceUri(out string localname, out string namespaceUri)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				IntPtr intPtr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					intPtr = 0;
					ptr2 = &intPtr;
				}
				ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr2 = 0;
				ptr3 = &intPtr2;
				IntPtr intPtr4;
				IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.AttrInfo.NativeMethodInfoPtr_GetLocalnameAndNamespaceUri_Public_Void_byref_String_byref_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr4);
				Il2CppException.RaiseExceptionIfNecessary(intPtr4);
				localname = IL2CPP.Il2CppStringToManaged(intPtr);
				namespaceUri = IL2CPP.Il2CppStringToManaged(intPtr2);
			}

			// Token: 0x060001BB RID: 443 RVA: 0x0000A6F4 File Offset: 0x000088F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 492988, XrefRangeEnd = 492992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int GetLocalnameAndNamespaceUriAndHash(SecureStringHasher hasher, out string localname, out string namespaceUri)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(hasher);
				}
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr2 = 0;
				ptr3 = &intPtr2;
				IntPtr intPtr4;
				IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.AttrInfo.NativeMethodInfoPtr_GetLocalnameAndNamespaceUriAndHash_Public_Int32_SecureStringHasher_byref_String_byref_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr4);
				Il2CppException.RaiseExceptionIfNecessary(intPtr4);
				localname = IL2CPP.Il2CppStringToManaged(intPtr);
				namespaceUri = IL2CPP.Il2CppStringToManaged(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr3);
			}

			// Token: 0x060001BC RID: 444 RVA: 0x0000A7B0 File Offset: 0x000089B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MatchNS(string localname, string namespaceUri)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(localname);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(namespaceUri);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.AttrInfo.NativeMethodInfoPtr_MatchNS_Public_Boolean_String_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060001BD RID: 445 RVA: 0x0000A834 File Offset: 0x00008A34
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 492993, RefRangeEnd = 492994, XrefRangeStart = 492992, XrefRangeEnd = 492993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MatchHashNS(int hash, string localname, string namespaceUri)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref hash;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(localname);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(namespaceUri);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.AttrInfo.NativeMethodInfoPtr_MatchHashNS_Public_Boolean_Int32_String_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060001BE RID: 446 RVA: 0x0000A8CC File Offset: 0x00008ACC
			[CallerCount(0)]
			public unsafe void AdjustPosition(int adj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref adj;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.AttrInfo.NativeMethodInfoPtr_AdjustPosition_Public_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060001BF RID: 447 RVA: 0x0000A928 File Offset: 0x00008B28
			// Note: this type is marked as 'beforefieldinit'.
			static AttrInfo()
			{
				Il2CppClassPointerStore<XmlSqlBinaryReader.AttrInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "AttrInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSqlBinaryReader.AttrInfo>.NativeClassPtr);
				XmlSqlBinaryReader.AttrInfo.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader.AttrInfo>.NativeClassPtr, "name");
				XmlSqlBinaryReader.AttrInfo.NativeFieldInfoPtr_val = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader.AttrInfo>.NativeClassPtr, "val");
				XmlSqlBinaryReader.AttrInfo.NativeFieldInfoPtr_contentPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader.AttrInfo>.NativeClassPtr, "contentPos");
				XmlSqlBinaryReader.AttrInfo.NativeFieldInfoPtr_hashCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader.AttrInfo>.NativeClassPtr, "hashCode");
				XmlSqlBinaryReader.AttrInfo.NativeFieldInfoPtr_prevHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader.AttrInfo>.NativeClassPtr, "prevHash");
				XmlSqlBinaryReader.AttrInfo.NativeMethodInfoPtr_Set_Public_Void_QName_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader.AttrInfo>.NativeClassPtr, 100663504);
				XmlSqlBinaryReader.AttrInfo.NativeMethodInfoPtr_Set_Public_Void_QName_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader.AttrInfo>.NativeClassPtr, 100663505);
				XmlSqlBinaryReader.AttrInfo.NativeMethodInfoPtr_GetLocalnameAndNamespaceUri_Public_Void_byref_String_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader.AttrInfo>.NativeClassPtr, 100663506);
				XmlSqlBinaryReader.AttrInfo.NativeMethodInfoPtr_GetLocalnameAndNamespaceUriAndHash_Public_Int32_SecureStringHasher_byref_String_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader.AttrInfo>.NativeClassPtr, 100663507);
				XmlSqlBinaryReader.AttrInfo.NativeMethodInfoPtr_MatchNS_Public_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader.AttrInfo>.NativeClassPtr, 100663508);
				XmlSqlBinaryReader.AttrInfo.NativeMethodInfoPtr_MatchHashNS_Public_Boolean_Int32_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader.AttrInfo>.NativeClassPtr, 100663509);
				XmlSqlBinaryReader.AttrInfo.NativeMethodInfoPtr_AdjustPosition_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader.AttrInfo>.NativeClassPtr, 100663510);
			}

			// Token: 0x060001C0 RID: 448 RVA: 0x0000A113 File Offset: 0x00008313
			public AttrInfo(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060001C1 RID: 449 RVA: 0x0000AA43 File Offset: 0x00008C43
			public AttrInfo()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSqlBinaryReader.AttrInfo>.NativeClassPtr))
			{
			}

			// Token: 0x17000075 RID: 117
			// (get) Token: 0x060001C2 RID: 450 RVA: 0x0000AA58 File Offset: 0x00008C58
			// (set) Token: 0x060001C3 RID: 451 RVA: 0x0000AA8A File Offset: 0x00008C8A
			public XmlSqlBinaryReader.QName name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.AttrInfo.NativeFieldInfoPtr_name);
					return new XmlSqlBinaryReader.QName(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<XmlSqlBinaryReader.QName>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.AttrInfo.NativeFieldInfoPtr_name), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<XmlSqlBinaryReader.QName>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000076 RID: 118
			// (get) Token: 0x060001C4 RID: 452 RVA: 0x0000AAC0 File Offset: 0x00008CC0
			// (set) Token: 0x060001C5 RID: 453 RVA: 0x0000AAE9 File Offset: 0x00008CE9
			public unsafe string val
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.AttrInfo.NativeFieldInfoPtr_val);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.AttrInfo.NativeFieldInfoPtr_val), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000077 RID: 119
			// (get) Token: 0x060001C6 RID: 454 RVA: 0x0000AB10 File Offset: 0x00008D10
			// (set) Token: 0x060001C7 RID: 455 RVA: 0x0000AB38 File Offset: 0x00008D38
			public unsafe int contentPos
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.AttrInfo.NativeFieldInfoPtr_contentPos);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.AttrInfo.NativeFieldInfoPtr_contentPos)) = value;
				}
			}

			// Token: 0x17000078 RID: 120
			// (get) Token: 0x060001C8 RID: 456 RVA: 0x0000AB5C File Offset: 0x00008D5C
			// (set) Token: 0x060001C9 RID: 457 RVA: 0x0000AB84 File Offset: 0x00008D84
			public unsafe int hashCode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.AttrInfo.NativeFieldInfoPtr_hashCode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.AttrInfo.NativeFieldInfoPtr_hashCode)) = value;
				}
			}

			// Token: 0x17000079 RID: 121
			// (get) Token: 0x060001CA RID: 458 RVA: 0x0000ABA8 File Offset: 0x00008DA8
			// (set) Token: 0x060001CB RID: 459 RVA: 0x0000ABD0 File Offset: 0x00008DD0
			public unsafe int prevHash
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.AttrInfo.NativeFieldInfoPtr_prevHash);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.AttrInfo.NativeFieldInfoPtr_prevHash)) = value;
				}
			}

			// Token: 0x0400018D RID: 397
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x0400018E RID: 398
			private static readonly IntPtr NativeFieldInfoPtr_val;

			// Token: 0x0400018F RID: 399
			private static readonly IntPtr NativeFieldInfoPtr_contentPos;

			// Token: 0x04000190 RID: 400
			private static readonly IntPtr NativeFieldInfoPtr_hashCode;

			// Token: 0x04000191 RID: 401
			private static readonly IntPtr NativeFieldInfoPtr_prevHash;

			// Token: 0x04000192 RID: 402
			private static readonly IntPtr NativeMethodInfoPtr_Set_Public_Void_QName_String_0;

			// Token: 0x04000193 RID: 403
			private static readonly IntPtr NativeMethodInfoPtr_Set_Public_Void_QName_Int32_0;

			// Token: 0x04000194 RID: 404
			private static readonly IntPtr NativeMethodInfoPtr_GetLocalnameAndNamespaceUri_Public_Void_byref_String_byref_String_0;

			// Token: 0x04000195 RID: 405
			private static readonly IntPtr NativeMethodInfoPtr_GetLocalnameAndNamespaceUriAndHash_Public_Int32_SecureStringHasher_byref_String_byref_String_0;

			// Token: 0x04000196 RID: 406
			private static readonly IntPtr NativeMethodInfoPtr_MatchNS_Public_Boolean_String_String_0;

			// Token: 0x04000197 RID: 407
			private static readonly IntPtr NativeMethodInfoPtr_MatchHashNS_Public_Boolean_Int32_String_String_0;

			// Token: 0x04000198 RID: 408
			private static readonly IntPtr NativeMethodInfoPtr_AdjustPosition_Public_Void_Int32_0;
		}

		// Token: 0x02000017 RID: 23
		public class NamespaceDecl : Object
		{
			// Token: 0x060001CC RID: 460 RVA: 0x0000ABF4 File Offset: 0x00008DF4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 492994, XrefRangeEnd = 492999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NamespaceDecl(string prefix, string nsuri, XmlSqlBinaryReader.NamespaceDecl nextInScope, XmlSqlBinaryReader.NamespaceDecl prevDecl, int scope, bool implied)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSqlBinaryReader.NamespaceDecl>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(nsuri);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nextInScope);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(prevDecl);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scope;
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref implied;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NamespaceDecl.NativeMethodInfoPtr__ctor_Public_Void_String_String_NamespaceDecl_NamespaceDecl_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001CD RID: 461 RVA: 0x0000ACC4 File Offset: 0x00008EC4
			// Note: this type is marked as 'beforefieldinit'.
			static NamespaceDecl()
			{
				Il2CppClassPointerStore<XmlSqlBinaryReader.NamespaceDecl>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "NamespaceDecl");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSqlBinaryReader.NamespaceDecl>.NativeClassPtr);
				XmlSqlBinaryReader.NamespaceDecl.NativeFieldInfoPtr_prefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader.NamespaceDecl>.NativeClassPtr, "prefix");
				XmlSqlBinaryReader.NamespaceDecl.NativeFieldInfoPtr_uri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader.NamespaceDecl>.NativeClassPtr, "uri");
				XmlSqlBinaryReader.NamespaceDecl.NativeFieldInfoPtr_scopeLink = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader.NamespaceDecl>.NativeClassPtr, "scopeLink");
				XmlSqlBinaryReader.NamespaceDecl.NativeFieldInfoPtr_prevLink = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader.NamespaceDecl>.NativeClassPtr, "prevLink");
				XmlSqlBinaryReader.NamespaceDecl.NativeFieldInfoPtr_scope = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader.NamespaceDecl>.NativeClassPtr, "scope");
				XmlSqlBinaryReader.NamespaceDecl.NativeFieldInfoPtr_implied = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader.NamespaceDecl>.NativeClassPtr, "implied");
				XmlSqlBinaryReader.NamespaceDecl.NativeMethodInfoPtr__ctor_Public_Void_String_String_NamespaceDecl_NamespaceDecl_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader.NamespaceDecl>.NativeClassPtr, 100663511);
			}

			// Token: 0x060001CE RID: 462 RVA: 0x000021EC File Offset: 0x000003EC
			public NamespaceDecl(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700007A RID: 122
			// (get) Token: 0x060001CF RID: 463 RVA: 0x0000AD7C File Offset: 0x00008F7C
			// (set) Token: 0x060001D0 RID: 464 RVA: 0x0000ADA5 File Offset: 0x00008FA5
			public unsafe string prefix
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NamespaceDecl.NativeFieldInfoPtr_prefix);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NamespaceDecl.NativeFieldInfoPtr_prefix), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700007B RID: 123
			// (get) Token: 0x060001D1 RID: 465 RVA: 0x0000ADCC File Offset: 0x00008FCC
			// (set) Token: 0x060001D2 RID: 466 RVA: 0x0000ADF5 File Offset: 0x00008FF5
			public unsafe string uri
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NamespaceDecl.NativeFieldInfoPtr_uri);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NamespaceDecl.NativeFieldInfoPtr_uri), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700007C RID: 124
			// (get) Token: 0x060001D3 RID: 467 RVA: 0x0000AE1C File Offset: 0x0000901C
			// (set) Token: 0x060001D4 RID: 468 RVA: 0x0000AE50 File Offset: 0x00009050
			public unsafe XmlSqlBinaryReader.NamespaceDecl scopeLink
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NamespaceDecl.NativeFieldInfoPtr_scopeLink);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSqlBinaryReader.NamespaceDecl>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NamespaceDecl.NativeFieldInfoPtr_scopeLink), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700007D RID: 125
			// (get) Token: 0x060001D5 RID: 469 RVA: 0x0000AE78 File Offset: 0x00009078
			// (set) Token: 0x060001D6 RID: 470 RVA: 0x0000AEAC File Offset: 0x000090AC
			public unsafe XmlSqlBinaryReader.NamespaceDecl prevLink
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NamespaceDecl.NativeFieldInfoPtr_prevLink);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSqlBinaryReader.NamespaceDecl>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NamespaceDecl.NativeFieldInfoPtr_prevLink), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700007E RID: 126
			// (get) Token: 0x060001D7 RID: 471 RVA: 0x0000AED4 File Offset: 0x000090D4
			// (set) Token: 0x060001D8 RID: 472 RVA: 0x0000AEFC File Offset: 0x000090FC
			public unsafe int scope
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NamespaceDecl.NativeFieldInfoPtr_scope);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NamespaceDecl.NativeFieldInfoPtr_scope)) = value;
				}
			}

			// Token: 0x1700007F RID: 127
			// (get) Token: 0x060001D9 RID: 473 RVA: 0x0000AF20 File Offset: 0x00009120
			// (set) Token: 0x060001DA RID: 474 RVA: 0x0000AF48 File Offset: 0x00009148
			public unsafe bool implied
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NamespaceDecl.NativeFieldInfoPtr_implied);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NamespaceDecl.NativeFieldInfoPtr_implied)) = value;
				}
			}

			// Token: 0x04000199 RID: 409
			private static readonly IntPtr NativeFieldInfoPtr_prefix;

			// Token: 0x0400019A RID: 410
			private static readonly IntPtr NativeFieldInfoPtr_uri;

			// Token: 0x0400019B RID: 411
			private static readonly IntPtr NativeFieldInfoPtr_scopeLink;

			// Token: 0x0400019C RID: 412
			private static readonly IntPtr NativeFieldInfoPtr_prevLink;

			// Token: 0x0400019D RID: 413
			private static readonly IntPtr NativeFieldInfoPtr_scope;

			// Token: 0x0400019E RID: 414
			private static readonly IntPtr NativeFieldInfoPtr_implied;

			// Token: 0x0400019F RID: 415
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_NamespaceDecl_NamespaceDecl_Int32_Boolean_0;
		}

		// Token: 0x02000018 RID: 24
		public sealed class SymbolTables : ValueType
		{
			// Token: 0x060001DB RID: 475 RVA: 0x0000AF6C File Offset: 0x0000916C
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 493011, RefRangeEnd = 493013, XrefRangeStart = 492999, XrefRangeEnd = 493011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Init()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.SymbolTables.NativeMethodInfoPtr_Init_Public_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001DC RID: 476 RVA: 0x0000AFB4 File Offset: 0x000091B4
			// Note: this type is marked as 'beforefieldinit'.
			static SymbolTables()
			{
				Il2CppClassPointerStore<XmlSqlBinaryReader.SymbolTables>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "SymbolTables");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSqlBinaryReader.SymbolTables>.NativeClassPtr);
				XmlSqlBinaryReader.SymbolTables.NativeFieldInfoPtr_symtable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader.SymbolTables>.NativeClassPtr, "symtable");
				XmlSqlBinaryReader.SymbolTables.NativeFieldInfoPtr_symCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader.SymbolTables>.NativeClassPtr, "symCount");
				XmlSqlBinaryReader.SymbolTables.NativeFieldInfoPtr_qnametable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader.SymbolTables>.NativeClassPtr, "qnametable");
				XmlSqlBinaryReader.SymbolTables.NativeFieldInfoPtr_qnameCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader.SymbolTables>.NativeClassPtr, "qnameCount");
				XmlSqlBinaryReader.SymbolTables.NativeMethodInfoPtr_Init_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader.SymbolTables>.NativeClassPtr, 100663512);
			}

			// Token: 0x060001DD RID: 477 RVA: 0x0000A113 File Offset: 0x00008313
			public SymbolTables(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060001DE RID: 478 RVA: 0x0000B043 File Offset: 0x00009243
			public SymbolTables()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSqlBinaryReader.SymbolTables>.NativeClassPtr))
			{
			}

			// Token: 0x17000080 RID: 128
			// (get) Token: 0x060001DF RID: 479 RVA: 0x0000B058 File Offset: 0x00009258
			// (set) Token: 0x060001E0 RID: 480 RVA: 0x0000B08C File Offset: 0x0000928C
			public unsafe Il2CppStringArray symtable
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.SymbolTables.NativeFieldInfoPtr_symtable);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.SymbolTables.NativeFieldInfoPtr_symtable), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000081 RID: 129
			// (get) Token: 0x060001E1 RID: 481 RVA: 0x0000B0B4 File Offset: 0x000092B4
			// (set) Token: 0x060001E2 RID: 482 RVA: 0x0000B0DC File Offset: 0x000092DC
			public unsafe int symCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.SymbolTables.NativeFieldInfoPtr_symCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.SymbolTables.NativeFieldInfoPtr_symCount)) = value;
				}
			}

			// Token: 0x17000082 RID: 130
			// (get) Token: 0x060001E3 RID: 483 RVA: 0x0000B100 File Offset: 0x00009300
			// (set) Token: 0x060001E4 RID: 484 RVA: 0x0000B134 File Offset: 0x00009334
			public unsafe Il2CppReferenceArray<XmlSqlBinaryReader.QName> qnametable
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.SymbolTables.NativeFieldInfoPtr_qnametable);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XmlSqlBinaryReader.QName>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.SymbolTables.NativeFieldInfoPtr_qnametable), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000083 RID: 131
			// (get) Token: 0x060001E5 RID: 485 RVA: 0x0000B15C File Offset: 0x0000935C
			// (set) Token: 0x060001E6 RID: 486 RVA: 0x0000B184 File Offset: 0x00009384
			public unsafe int qnameCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.SymbolTables.NativeFieldInfoPtr_qnameCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.SymbolTables.NativeFieldInfoPtr_qnameCount)) = value;
				}
			}

			// Token: 0x040001A0 RID: 416
			private static readonly IntPtr NativeFieldInfoPtr_symtable;

			// Token: 0x040001A1 RID: 417
			private static readonly IntPtr NativeFieldInfoPtr_symCount;

			// Token: 0x040001A2 RID: 418
			private static readonly IntPtr NativeFieldInfoPtr_qnametable;

			// Token: 0x040001A3 RID: 419
			private static readonly IntPtr NativeFieldInfoPtr_qnameCount;

			// Token: 0x040001A4 RID: 420
			private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_0;
		}

		// Token: 0x02000019 RID: 25
		public class NestedBinXml : Object
		{
			// Token: 0x060001E7 RID: 487 RVA: 0x0000B1A8 File Offset: 0x000093A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 493013, XrefRangeEnd = 493016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NestedBinXml(XmlSqlBinaryReader.SymbolTables symbolTables, int docState, XmlSqlBinaryReader.NestedBinXml next)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSqlBinaryReader.NestedBinXml>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(symbolTables));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref docState;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(next);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSqlBinaryReader.NestedBinXml.NativeMethodInfoPtr__ctor_Public_Void_SymbolTables_Int32_NestedBinXml_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001E8 RID: 488 RVA: 0x0000B23C File Offset: 0x0000943C
			// Note: this type is marked as 'beforefieldinit'.
			static NestedBinXml()
			{
				Il2CppClassPointerStore<XmlSqlBinaryReader.NestedBinXml>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlSqlBinaryReader>.NativeClassPtr, "NestedBinXml");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSqlBinaryReader.NestedBinXml>.NativeClassPtr);
				XmlSqlBinaryReader.NestedBinXml.NativeFieldInfoPtr_symbolTables = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader.NestedBinXml>.NativeClassPtr, "symbolTables");
				XmlSqlBinaryReader.NestedBinXml.NativeFieldInfoPtr_docState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader.NestedBinXml>.NativeClassPtr, "docState");
				XmlSqlBinaryReader.NestedBinXml.NativeFieldInfoPtr_next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSqlBinaryReader.NestedBinXml>.NativeClassPtr, "next");
				XmlSqlBinaryReader.NestedBinXml.NativeMethodInfoPtr__ctor_Public_Void_SymbolTables_Int32_NestedBinXml_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSqlBinaryReader.NestedBinXml>.NativeClassPtr, 100663513);
			}

			// Token: 0x060001E9 RID: 489 RVA: 0x000021EC File Offset: 0x000003EC
			public NestedBinXml(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000084 RID: 132
			// (get) Token: 0x060001EA RID: 490 RVA: 0x0000B2B8 File Offset: 0x000094B8
			// (set) Token: 0x060001EB RID: 491 RVA: 0x0000B2EA File Offset: 0x000094EA
			public XmlSqlBinaryReader.SymbolTables symbolTables
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NestedBinXml.NativeFieldInfoPtr_symbolTables);
					return new XmlSqlBinaryReader.SymbolTables(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<XmlSqlBinaryReader.SymbolTables>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NestedBinXml.NativeFieldInfoPtr_symbolTables), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<XmlSqlBinaryReader.SymbolTables>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000085 RID: 133
			// (get) Token: 0x060001EC RID: 492 RVA: 0x0000B320 File Offset: 0x00009520
			// (set) Token: 0x060001ED RID: 493 RVA: 0x0000B348 File Offset: 0x00009548
			public unsafe int docState
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NestedBinXml.NativeFieldInfoPtr_docState);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NestedBinXml.NativeFieldInfoPtr_docState)) = value;
				}
			}

			// Token: 0x17000086 RID: 134
			// (get) Token: 0x060001EE RID: 494 RVA: 0x0000B36C File Offset: 0x0000956C
			// (set) Token: 0x060001EF RID: 495 RVA: 0x0000B3A0 File Offset: 0x000095A0
			public unsafe XmlSqlBinaryReader.NestedBinXml next
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NestedBinXml.NativeFieldInfoPtr_next);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSqlBinaryReader.NestedBinXml>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSqlBinaryReader.NestedBinXml.NativeFieldInfoPtr_next), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040001A5 RID: 421
			private static readonly IntPtr NativeFieldInfoPtr_symbolTables;

			// Token: 0x040001A6 RID: 422
			private static readonly IntPtr NativeFieldInfoPtr_docState;

			// Token: 0x040001A7 RID: 423
			private static readonly IntPtr NativeFieldInfoPtr_next;

			// Token: 0x040001A8 RID: 424
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_SymbolTables_Int32_NestedBinXml_0;
		}
	}
}
