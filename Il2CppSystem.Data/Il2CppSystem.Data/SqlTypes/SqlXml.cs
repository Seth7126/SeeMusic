using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;
using Il2CppSystem.Reflection;
using Il2CppSystem.Xml;
using Il2CppSystem.Xml.Schema;

namespace Il2CppSystem.Data.SqlTypes
{
	// Token: 0x020000BF RID: 191
	[Serializable]
	public sealed class SqlXml : Object
	{
		// Token: 0x06001131 RID: 4401 RVA: 0x00061B14 File Offset: 0x0005FD14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710896, XrefRangeEnd = 710898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlXml()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SqlXml>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlXml.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001132 RID: 4402 RVA: 0x00061B60 File Offset: 0x0005FD60
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 710915, RefRangeEnd = 710916, XrefRangeStart = 710898, XrefRangeEnd = 710915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlReader CreateReader()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlXml.NativeMethodInfoPtr_CreateReader_Public_XmlReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlReader>(intPtr3) : null;
		}

		// Token: 0x06001133 RID: 4403 RVA: 0x00061BB8 File Offset: 0x0005FDB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 710926, RefRangeEnd = 710927, XrefRangeStart = 710916, XrefRangeEnd = 710926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XmlReader CreateSqlXmlReader(Stream stream, bool closeInput = false, bool throwTargetInvocationExceptions = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref closeInput;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref throwTargetInvocationExceptions;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlXml.NativeMethodInfoPtr_CreateSqlXmlReader_Internal_Static_XmlReader_Stream_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlReader>(intPtr3) : null;
		}

		// Token: 0x06001134 RID: 4404 RVA: 0x00061C3C File Offset: 0x0005FE3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710927, XrefRangeEnd = 710939, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Func<Stream, XmlReaderSettings, XmlParserContext, XmlReader> CreateSqlReaderDelegate()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlXml.NativeMethodInfoPtr_CreateSqlReaderDelegate_Private_Static_Func_4_Stream_XmlReaderSettings_XmlParserContext_XmlReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<Stream, XmlReaderSettings, XmlParserContext, XmlReader>>(intPtr3) : null;
		}

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x06001135 RID: 4405 RVA: 0x00061C84 File Offset: 0x0005FE84
		public unsafe static MethodInfo CreateSqlReaderMethodInfo
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 710961, RefRangeEnd = 710964, XrefRangeStart = 710939, XrefRangeEnd = 710961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlXml.NativeMethodInfoPtr_get_CreateSqlReaderMethodInfo_Private_Static_get_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr3) : null;
			}
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x06001136 RID: 4406 RVA: 0x00061CCC File Offset: 0x0005FECC
		public unsafe bool IsNull
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 710609, RefRangeEnd = 710614, XrefRangeStart = 710609, XrefRangeEnd = 710614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlXml.NativeMethodInfoPtr_get_IsNull_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001137 RID: 4407 RVA: 0x00061D1C File Offset: 0x0005FF1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710964, XrefRangeEnd = 710965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetNull()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlXml.NativeMethodInfoPtr_SetNull_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001138 RID: 4408 RVA: 0x00061D60 File Offset: 0x0005FF60
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchema System_Xml_Serialization_IXmlSerializable_GetSchema()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlXml.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchema>(intPtr3) : null;
		}

		// Token: 0x06001139 RID: 4409 RVA: 0x00061DB8 File Offset: 0x0005FFB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710965, XrefRangeEnd = 710976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Xml_Serialization_IXmlSerializable_ReadXml(XmlReader r)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlXml.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600113A RID: 4410 RVA: 0x00061E14 File Offset: 0x00060014
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710976, XrefRangeEnd = 711025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Xml_Serialization_IXmlSerializable_WriteXml(XmlWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlXml.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600113B RID: 4411 RVA: 0x00061E70 File Offset: 0x00060070
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 711025, XrefRangeEnd = 711033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schemaSet);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlXml.NativeMethodInfoPtr_GetXsdType_Public_Static_XmlQualifiedName_XmlSchemaSet_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr3) : null;
			}
		}

		// Token: 0x0600113C RID: 4412 RVA: 0x00061ED0 File Offset: 0x000600D0
		// Note: this type is marked as 'beforefieldinit'.
		static SqlXml()
		{
			Il2CppClassPointerStore<SqlXml>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data.SqlTypes", "SqlXml");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SqlXml>.NativeClassPtr);
			SqlXml.NativeFieldInfoPtr_s_sqlReaderDelegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlXml>.NativeClassPtr, "s_sqlReaderDelegate");
			SqlXml.NativeFieldInfoPtr_s_defaultXmlReaderSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlXml>.NativeClassPtr, "s_defaultXmlReaderSettings");
			SqlXml.NativeFieldInfoPtr_s_defaultXmlReaderSettingsCloseInput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlXml>.NativeClassPtr, "s_defaultXmlReaderSettingsCloseInput");
			SqlXml.NativeFieldInfoPtr_s_createSqlReaderMethodInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlXml>.NativeClassPtr, "s_createSqlReaderMethodInfo");
			SqlXml.NativeFieldInfoPtr__createSqlReaderMethodInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlXml>.NativeClassPtr, "_createSqlReaderMethodInfo");
			SqlXml.NativeFieldInfoPtr__fNotNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlXml>.NativeClassPtr, "_fNotNull");
			SqlXml.NativeFieldInfoPtr__stream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlXml>.NativeClassPtr, "_stream");
			SqlXml.NativeFieldInfoPtr__firstCreateReader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlXml>.NativeClassPtr, "_firstCreateReader");
			SqlXml.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlXml>.NativeClassPtr, 100665901);
			SqlXml.NativeMethodInfoPtr_CreateReader_Public_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlXml>.NativeClassPtr, 100665902);
			SqlXml.NativeMethodInfoPtr_CreateSqlXmlReader_Internal_Static_XmlReader_Stream_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlXml>.NativeClassPtr, 100665903);
			SqlXml.NativeMethodInfoPtr_CreateSqlReaderDelegate_Private_Static_Func_4_Stream_XmlReaderSettings_XmlParserContext_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlXml>.NativeClassPtr, 100665904);
			SqlXml.NativeMethodInfoPtr_get_CreateSqlReaderMethodInfo_Private_Static_get_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlXml>.NativeClassPtr, 100665905);
			SqlXml.NativeMethodInfoPtr_get_IsNull_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlXml>.NativeClassPtr, 100665906);
			SqlXml.NativeMethodInfoPtr_SetNull_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlXml>.NativeClassPtr, 100665907);
			SqlXml.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlXml>.NativeClassPtr, 100665908);
			SqlXml.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlXml>.NativeClassPtr, 100665909);
			SqlXml.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlXml>.NativeClassPtr, 100665910);
			SqlXml.NativeMethodInfoPtr_GetXsdType_Public_Static_XmlQualifiedName_XmlSchemaSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlXml>.NativeClassPtr, 100665911);
		}

		// Token: 0x0600113D RID: 4413 RVA: 0x000022B0 File Offset: 0x000004B0
		public SqlXml(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x0600113E RID: 4414 RVA: 0x0006207C File Offset: 0x0006027C
		// (set) Token: 0x0600113F RID: 4415 RVA: 0x000620A7 File Offset: 0x000602A7
		public unsafe static Func<Stream, XmlReaderSettings, XmlParserContext, XmlReader> s_sqlReaderDelegate
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SqlXml.NativeFieldInfoPtr_s_sqlReaderDelegate, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Stream, XmlReaderSettings, XmlParserContext, XmlReader>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlXml.NativeFieldInfoPtr_s_sqlReaderDelegate, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x06001140 RID: 4416 RVA: 0x000620BC File Offset: 0x000602BC
		// (set) Token: 0x06001141 RID: 4417 RVA: 0x000620E7 File Offset: 0x000602E7
		public unsafe static XmlReaderSettings s_defaultXmlReaderSettings
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SqlXml.NativeFieldInfoPtr_s_defaultXmlReaderSettings, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlReaderSettings>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlXml.NativeFieldInfoPtr_s_defaultXmlReaderSettings, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06001142 RID: 4418 RVA: 0x000620FC File Offset: 0x000602FC
		// (set) Token: 0x06001143 RID: 4419 RVA: 0x00062127 File Offset: 0x00060327
		public unsafe static XmlReaderSettings s_defaultXmlReaderSettingsCloseInput
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SqlXml.NativeFieldInfoPtr_s_defaultXmlReaderSettingsCloseInput, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlReaderSettings>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlXml.NativeFieldInfoPtr_s_defaultXmlReaderSettingsCloseInput, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06001144 RID: 4420 RVA: 0x0006213C File Offset: 0x0006033C
		// (set) Token: 0x06001145 RID: 4421 RVA: 0x00062167 File Offset: 0x00060367
		public unsafe static MethodInfo s_createSqlReaderMethodInfo
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SqlXml.NativeFieldInfoPtr_s_createSqlReaderMethodInfo, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlXml.NativeFieldInfoPtr_s_createSqlReaderMethodInfo, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06001146 RID: 4422 RVA: 0x0006217C File Offset: 0x0006037C
		// (set) Token: 0x06001147 RID: 4423 RVA: 0x000621B0 File Offset: 0x000603B0
		public unsafe MethodInfo _createSqlReaderMethodInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SqlXml.NativeFieldInfoPtr__createSqlReaderMethodInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SqlXml.NativeFieldInfoPtr__createSqlReaderMethodInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06001148 RID: 4424 RVA: 0x000621D8 File Offset: 0x000603D8
		// (set) Token: 0x06001149 RID: 4425 RVA: 0x00062200 File Offset: 0x00060400
		public unsafe bool _fNotNull
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SqlXml.NativeFieldInfoPtr__fNotNull);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SqlXml.NativeFieldInfoPtr__fNotNull)) = value;
			}
		}

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x0600114A RID: 4426 RVA: 0x00062224 File Offset: 0x00060424
		// (set) Token: 0x0600114B RID: 4427 RVA: 0x00062258 File Offset: 0x00060458
		public unsafe Stream _stream
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SqlXml.NativeFieldInfoPtr__stream);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SqlXml.NativeFieldInfoPtr__stream), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x0600114C RID: 4428 RVA: 0x00062280 File Offset: 0x00060480
		// (set) Token: 0x0600114D RID: 4429 RVA: 0x000622A8 File Offset: 0x000604A8
		public unsafe bool _firstCreateReader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SqlXml.NativeFieldInfoPtr__firstCreateReader);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SqlXml.NativeFieldInfoPtr__firstCreateReader)) = value;
			}
		}

		// Token: 0x04000E39 RID: 3641
		private static readonly IntPtr NativeFieldInfoPtr_s_sqlReaderDelegate;

		// Token: 0x04000E3A RID: 3642
		private static readonly IntPtr NativeFieldInfoPtr_s_defaultXmlReaderSettings;

		// Token: 0x04000E3B RID: 3643
		private static readonly IntPtr NativeFieldInfoPtr_s_defaultXmlReaderSettingsCloseInput;

		// Token: 0x04000E3C RID: 3644
		private static readonly IntPtr NativeFieldInfoPtr_s_createSqlReaderMethodInfo;

		// Token: 0x04000E3D RID: 3645
		private static readonly IntPtr NativeFieldInfoPtr__createSqlReaderMethodInfo;

		// Token: 0x04000E3E RID: 3646
		private static readonly IntPtr NativeFieldInfoPtr__fNotNull;

		// Token: 0x04000E3F RID: 3647
		private static readonly IntPtr NativeFieldInfoPtr__stream;

		// Token: 0x04000E40 RID: 3648
		private static readonly IntPtr NativeFieldInfoPtr__firstCreateReader;

		// Token: 0x04000E41 RID: 3649
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000E42 RID: 3650
		private static readonly IntPtr NativeMethodInfoPtr_CreateReader_Public_XmlReader_0;

		// Token: 0x04000E43 RID: 3651
		private static readonly IntPtr NativeMethodInfoPtr_CreateSqlXmlReader_Internal_Static_XmlReader_Stream_Boolean_Boolean_0;

		// Token: 0x04000E44 RID: 3652
		private static readonly IntPtr NativeMethodInfoPtr_CreateSqlReaderDelegate_Private_Static_Func_4_Stream_XmlReaderSettings_XmlParserContext_XmlReader_0;

		// Token: 0x04000E45 RID: 3653
		private static readonly IntPtr NativeMethodInfoPtr_get_CreateSqlReaderMethodInfo_Private_Static_get_MethodInfo_0;

		// Token: 0x04000E46 RID: 3654
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNull_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000E47 RID: 3655
		private static readonly IntPtr NativeMethodInfoPtr_SetNull_Private_Void_0;

		// Token: 0x04000E48 RID: 3656
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0;

		// Token: 0x04000E49 RID: 3657
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0;

		// Token: 0x04000E4A RID: 3658
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0;

		// Token: 0x04000E4B RID: 3659
		private static readonly IntPtr NativeMethodInfoPtr_GetXsdType_Public_Static_XmlQualifiedName_XmlSchemaSet_0;
	}
}
