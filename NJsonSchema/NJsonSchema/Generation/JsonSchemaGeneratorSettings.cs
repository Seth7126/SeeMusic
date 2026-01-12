using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Namotion.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using NJsonSchema.Generation.TypeMappers;

namespace NJsonSchema.Generation
{
	// Token: 0x02000072 RID: 114
	public class JsonSchemaGeneratorSettings : Object
	{
		// Token: 0x0600058D RID: 1421 RVA: 0x000187AC File Offset: 0x000169AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1079884, XrefRangeEnd = 1079922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonSchemaGeneratorSettings()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x0600058E RID: 1422 RVA: 0x000187F8 File Offset: 0x000169F8
		// (set) Token: 0x0600058F RID: 1423 RVA: 0x00018848 File Offset: 0x00016A48
		public unsafe ReferenceTypeNullHandling DefaultReferenceTypeNullHandling
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 124166, RefRangeEnd = 124167, XrefRangeStart = 124166, XrefRangeEnd = 124167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_DefaultReferenceTypeNullHandling_Public_get_ReferenceTypeNullHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 498370, RefRangeEnd = 498371, XrefRangeStart = 498370, XrefRangeEnd = 498371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_set_DefaultReferenceTypeNullHandling_Public_set_Void_ReferenceTypeNullHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000590 RID: 1424 RVA: 0x0001889C File Offset: 0x00016A9C
		// (set) Token: 0x06000591 RID: 1425 RVA: 0x000188EC File Offset: 0x00016AEC
		public unsafe ReferenceTypeNullHandling DefaultDictionaryValueReferenceTypeNullHandling
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 54349, RefRangeEnd = 54350, XrefRangeStart = 54349, XrefRangeEnd = 54350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_DefaultDictionaryValueReferenceTypeNullHandling_Public_get_ReferenceTypeNullHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_set_DefaultDictionaryValueReferenceTypeNullHandling_Public_set_Void_ReferenceTypeNullHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000592 RID: 1426 RVA: 0x00018940 File Offset: 0x00016B40
		public unsafe bool GenerateAbstractProperties
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_GenerateAbstractProperties_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000593 RID: 1427 RVA: 0x00018990 File Offset: 0x00016B90
		// (set) Token: 0x06000594 RID: 1428 RVA: 0x000189E0 File Offset: 0x00016BE0
		public unsafe bool FlattenInheritanceHierarchy
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_FlattenInheritanceHierarchy_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_set_FlattenInheritanceHierarchy_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000595 RID: 1429 RVA: 0x00018A34 File Offset: 0x00016C34
		// (set) Token: 0x06000596 RID: 1430 RVA: 0x00018A84 File Offset: 0x00016C84
		public unsafe bool GenerateAbstractSchemas
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_GenerateAbstractSchemas_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_set_GenerateAbstractSchemas_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000597 RID: 1431 RVA: 0x00018AD8 File Offset: 0x00016CD8
		public unsafe bool GenerateKnownTypes
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_GenerateKnownTypes_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000598 RID: 1432 RVA: 0x00018B28 File Offset: 0x00016D28
		public unsafe bool GenerateXmlObjects
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_GenerateXmlObjects_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000599 RID: 1433 RVA: 0x00018B78 File Offset: 0x00016D78
		public unsafe bool IgnoreObsoleteProperties
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_IgnoreObsoleteProperties_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x0600059A RID: 1434 RVA: 0x00018BC8 File Offset: 0x00016DC8
		public unsafe bool AllowReferencesWithProperties
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_AllowReferencesWithProperties_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x0600059B RID: 1435 RVA: 0x00018C18 File Offset: 0x00016E18
		public unsafe bool GenerateEnumMappingDescription
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_GenerateEnumMappingDescription_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x0600059C RID: 1436 RVA: 0x00018C68 File Offset: 0x00016E68
		public unsafe bool AlwaysAllowAdditionalObjectProperties
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_AlwaysAllowAdditionalObjectProperties_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x0600059D RID: 1437 RVA: 0x00018CB8 File Offset: 0x00016EB8
		// (set) Token: 0x0600059E RID: 1438 RVA: 0x00018D08 File Offset: 0x00016F08
		public unsafe bool GenerateExamples
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_GenerateExamples_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_set_GenerateExamples_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x00018D5C File Offset: 0x00016F5C
		// (set) Token: 0x060005A0 RID: 1440 RVA: 0x00018DAC File Offset: 0x00016FAC
		public unsafe SchemaType SchemaType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_SchemaType_Public_get_SchemaType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_set_SchemaType_Public_set_Void_SchemaType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x060005A1 RID: 1441 RVA: 0x00018E00 File Offset: 0x00017000
		public unsafe JsonSerializerSettings SerializerSettings
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_SerializerSettings_Public_get_JsonSerializerSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonSerializerSettings>(intPtr3) : null;
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x060005A2 RID: 1442 RVA: 0x00018E58 File Offset: 0x00017058
		public unsafe Object SerializerOptions
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_SerializerOptions_Public_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x060005A3 RID: 1443 RVA: 0x00018EB0 File Offset: 0x000170B0
		// (set) Token: 0x060005A4 RID: 1444 RVA: 0x00018F08 File Offset: 0x00017108
		public unsafe Il2CppStringArray ExcludedTypeNames
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_ExcludedTypeNames_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_set_ExcludedTypeNames_Public_set_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x060005A5 RID: 1445 RVA: 0x00018F64 File Offset: 0x00017164
		// (set) Token: 0x060005A6 RID: 1446 RVA: 0x00018FB4 File Offset: 0x000171B4
		public unsafe virtual bool UseXmlDocumentation
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_UseXmlDocumentation_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_set_UseXmlDocumentation_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x00019008 File Offset: 0x00017208
		// (set) Token: 0x060005A8 RID: 1448 RVA: 0x00019058 File Offset: 0x00017258
		public unsafe virtual bool ResolveExternalXmlDocumentation
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_ResolveExternalXmlDocumentation_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_set_ResolveExternalXmlDocumentation_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x000190AC File Offset: 0x000172AC
		// (set) Token: 0x060005AA RID: 1450 RVA: 0x000190FC File Offset: 0x000172FC
		public unsafe virtual XmlDocsFormattingMode XmlDocumentationFormatting
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 72326, RefRangeEnd = 72331, XrefRangeStart = 72326, XrefRangeEnd = 72331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_XmlDocumentationFormatting_Public_Virtual_Final_New_get_XmlDocsFormattingMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_set_XmlDocumentationFormatting_Public_Virtual_Final_New_set_Void_XmlDocsFormattingMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x00019150 File Offset: 0x00017350
		// (set) Token: 0x060005AC RID: 1452 RVA: 0x000191A8 File Offset: 0x000173A8
		public unsafe ITypeNameGenerator TypeNameGenerator
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_TypeNameGenerator_Public_get_ITypeNameGenerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ITypeNameGenerator>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_set_TypeNameGenerator_Public_set_Void_ITypeNameGenerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x00019204 File Offset: 0x00017404
		// (set) Token: 0x060005AE RID: 1454 RVA: 0x0001925C File Offset: 0x0001745C
		public unsafe ISchemaNameGenerator SchemaNameGenerator
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_SchemaNameGenerator_Public_get_ISchemaNameGenerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISchemaNameGenerator>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_set_SchemaNameGenerator_Public_set_Void_ISchemaNameGenerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x060005AF RID: 1455 RVA: 0x000192B8 File Offset: 0x000174B8
		// (set) Token: 0x060005B0 RID: 1456 RVA: 0x00019310 File Offset: 0x00017510
		public unsafe IReflectionService ReflectionService
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_ReflectionService_Public_get_IReflectionService_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReflectionService>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_set_ReflectionService_Public_set_Void_IReflectionService_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x060005B1 RID: 1457 RVA: 0x0001936C File Offset: 0x0001756C
		public unsafe ICollection<ITypeMapper> TypeMappers
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_TypeMappers_Public_get_ICollection_1_ITypeMapper_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection<ITypeMapper>>(intPtr3) : null;
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x060005B2 RID: 1458 RVA: 0x000193C4 File Offset: 0x000175C4
		public unsafe ICollection<ISchemaProcessor> SchemaProcessors
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_SchemaProcessors_Public_get_ICollection_1_ISchemaProcessor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection<ISchemaProcessor>>(intPtr3) : null;
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x060005B3 RID: 1459 RVA: 0x0001941C File Offset: 0x0001761C
		public unsafe bool GenerateCustomNullableProperties
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_GenerateCustomNullableProperties_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x060005B4 RID: 1460 RVA: 0x0001946C File Offset: 0x0001766C
		// (set) Token: 0x060005B5 RID: 1461 RVA: 0x000194C4 File Offset: 0x000176C4
		public unsafe IContractResolver ContractResolver
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_ContractResolver_Public_get_IContractResolver_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IContractResolver>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1079922, XrefRangeEnd = 1079924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_set_ContractResolver_Public_set_Void_IContractResolver_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x060005B6 RID: 1462 RVA: 0x00019520 File Offset: 0x00017720
		// (set) Token: 0x060005B7 RID: 1463 RVA: 0x00019570 File Offset: 0x00017770
		public unsafe PropertyNameHandling DefaultPropertyNameHandling
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_DefaultPropertyNameHandling_Public_get_PropertyNameHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1079924, XrefRangeEnd = 1079925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_set_DefaultPropertyNameHandling_Public_set_Void_PropertyNameHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x060005B8 RID: 1464 RVA: 0x000195C4 File Offset: 0x000177C4
		// (set) Token: 0x060005B9 RID: 1465 RVA: 0x00019614 File Offset: 0x00017814
		public unsafe EnumHandling DefaultEnumHandling
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_DefaultEnumHandling_Public_get_EnumHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1079925, XrefRangeEnd = 1079926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_set_DefaultEnumHandling_Public_set_Void_EnumHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x060005BA RID: 1466 RVA: 0x00019668 File Offset: 0x00017868
		// (set) Token: 0x060005BB RID: 1467 RVA: 0x000196C0 File Offset: 0x000178C0
		public unsafe IContractResolver ActualContractResolver
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_ActualContractResolver_Public_get_IContractResolver_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IContractResolver>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_set_ActualContractResolver_Internal_set_Void_IContractResolver_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x060005BC RID: 1468 RVA: 0x0001971C File Offset: 0x0001791C
		// (set) Token: 0x060005BD RID: 1469 RVA: 0x00019774 File Offset: 0x00017974
		public unsafe JsonSerializerSettings ActualSerializerSettings
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 365693, RefRangeEnd = 365699, XrefRangeStart = 365693, XrefRangeEnd = 365699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_ActualSerializerSettings_Public_get_JsonSerializerSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonSerializerSettings>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_set_ActualSerializerSettings_Internal_set_Void_JsonSerializerSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x000197D0 File Offset: 0x000179D0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1079930, RefRangeEnd = 1079932, XrefRangeStart = 1079926, XrefRangeEnd = 1079930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonContract ResolveContract(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_ResolveContract_Public_JsonContract_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonContract>(intPtr3) : null;
			}
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x00019840 File Offset: 0x00017A40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1079940, RefRangeEnd = 1079941, XrefRangeStart = 1079932, XrefRangeEnd = 1079940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetActualGenerateAbstractSchema(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_GetActualGenerateAbstractSchema_Public_Boolean_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x000198A8 File Offset: 0x00017AA8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1079949, RefRangeEnd = 1079953, XrefRangeStart = 1079941, XrefRangeEnd = 1079949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetActualFlattenInheritanceHierarchy(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_GetActualFlattenInheritanceHierarchy_Public_Boolean_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x00019910 File Offset: 0x00017B10
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1080028, RefRangeEnd = 1080032, XrefRangeStart = 1079953, XrefRangeEnd = 1080028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateActualContractResolverAndSerializerSettings()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_UpdateActualContractResolverAndSerializerSettings_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x00019954 File Offset: 0x00017B54
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1080072, RefRangeEnd = 1080075, XrefRangeStart = 1080032, XrefRangeEnd = 1080072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateActualSerializerSettings()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGeneratorSettings.NativeMethodInfoPtr_UpdateActualSerializerSettings_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x00019998 File Offset: 0x00017B98
		// Note: this type is marked as 'beforefieldinit'.
		static JsonSchemaGeneratorSettings()
		{
			Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema.Generation", "JsonSchemaGeneratorSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr);
			JsonSchemaGeneratorSettings.NativeFieldInfoPtr__defaultEnumHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, "_defaultEnumHandling");
			JsonSchemaGeneratorSettings.NativeFieldInfoPtr__defaultPropertyNameHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, "_defaultPropertyNameHandling");
			JsonSchemaGeneratorSettings.NativeFieldInfoPtr__contractResolver = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, "_contractResolver");
			JsonSchemaGeneratorSettings.NativeFieldInfoPtr__serializerSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, "_serializerSettings");
			JsonSchemaGeneratorSettings.NativeFieldInfoPtr__serializerOptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, "_serializerOptions");
			JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_ReferenceTypeNullHandling_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, "<DefaultReferenceTypeNullHandling>k__BackingField");
			JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_ReferenceTypeNullHandling_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, "<DefaultDictionaryValueReferenceTypeNullHandling>k__BackingField");
			JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, "<GenerateAbstractProperties>k__BackingField");
			JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, "<FlattenInheritanceHierarchy>k__BackingField");
			JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, "<GenerateAbstractSchemas>k__BackingField");
			JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, "<GenerateKnownTypes>k__BackingField");
			JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, "<GenerateXmlObjects>k__BackingField");
			JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, "<IgnoreObsoleteProperties>k__BackingField");
			JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, "<AllowReferencesWithProperties>k__BackingField");
			JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, "<GenerateEnumMappingDescription>k__BackingField");
			JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, "<AlwaysAllowAdditionalObjectProperties>k__BackingField");
			JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, "<GenerateExamples>k__BackingField");
			JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_SchemaType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, "<SchemaType>k__BackingField");
			JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Il2CppStringArray_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, "<ExcludedTypeNames>k__BackingField");
			JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, "<UseXmlDocumentation>k__BackingField");
			JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, "<ResolveExternalXmlDocumentation>k__BackingField");
			JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_XmlDocsFormattingMode_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, "<XmlDocumentationFormatting>k__BackingField");
			JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_ITypeNameGenerator_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, "<TypeNameGenerator>k__BackingField");
			JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_ISchemaNameGenerator_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, "<SchemaNameGenerator>k__BackingField");
			JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_IReflectionService_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, "<ReflectionService>k__BackingField");
			JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_ICollection_1_ITypeMapper_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, "<TypeMappers>k__BackingField");
			JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_ICollection_1_ISchemaProcessor_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, "<SchemaProcessors>k__BackingField");
			JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, "<GenerateCustomNullableProperties>k__BackingField");
			JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_IContractResolver_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, "<ActualContractResolver>k__BackingField");
			JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_JsonSerializerSettings_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, "<ActualSerializerSettings>k__BackingField");
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663699);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_DefaultReferenceTypeNullHandling_Public_get_ReferenceTypeNullHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663700);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_set_DefaultReferenceTypeNullHandling_Public_set_Void_ReferenceTypeNullHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663701);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_DefaultDictionaryValueReferenceTypeNullHandling_Public_get_ReferenceTypeNullHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663702);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_set_DefaultDictionaryValueReferenceTypeNullHandling_Public_set_Void_ReferenceTypeNullHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663703);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_GenerateAbstractProperties_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663704);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_FlattenInheritanceHierarchy_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663705);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_set_FlattenInheritanceHierarchy_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663706);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_GenerateAbstractSchemas_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663707);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_set_GenerateAbstractSchemas_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663708);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_GenerateKnownTypes_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663709);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_GenerateXmlObjects_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663710);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_IgnoreObsoleteProperties_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663711);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_AllowReferencesWithProperties_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663712);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_GenerateEnumMappingDescription_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663713);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_AlwaysAllowAdditionalObjectProperties_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663714);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_GenerateExamples_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663715);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_set_GenerateExamples_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663716);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_SchemaType_Public_get_SchemaType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663717);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_set_SchemaType_Public_set_Void_SchemaType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663718);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_SerializerSettings_Public_get_JsonSerializerSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663719);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_SerializerOptions_Public_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663720);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_ExcludedTypeNames_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663721);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_set_ExcludedTypeNames_Public_set_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663722);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_UseXmlDocumentation_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663723);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_set_UseXmlDocumentation_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663724);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_ResolveExternalXmlDocumentation_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663725);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_set_ResolveExternalXmlDocumentation_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663726);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_XmlDocumentationFormatting_Public_Virtual_Final_New_get_XmlDocsFormattingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663727);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_set_XmlDocumentationFormatting_Public_Virtual_Final_New_set_Void_XmlDocsFormattingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663728);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_TypeNameGenerator_Public_get_ITypeNameGenerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663729);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_set_TypeNameGenerator_Public_set_Void_ITypeNameGenerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663730);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_SchemaNameGenerator_Public_get_ISchemaNameGenerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663731);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_set_SchemaNameGenerator_Public_set_Void_ISchemaNameGenerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663732);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_ReflectionService_Public_get_IReflectionService_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663733);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_set_ReflectionService_Public_set_Void_IReflectionService_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663734);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_TypeMappers_Public_get_ICollection_1_ITypeMapper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663735);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_SchemaProcessors_Public_get_ICollection_1_ISchemaProcessor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663736);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_GenerateCustomNullableProperties_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663737);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_ContractResolver_Public_get_IContractResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663738);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_set_ContractResolver_Public_set_Void_IContractResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663739);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_DefaultPropertyNameHandling_Public_get_PropertyNameHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663740);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_set_DefaultPropertyNameHandling_Public_set_Void_PropertyNameHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663741);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_DefaultEnumHandling_Public_get_EnumHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663742);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_set_DefaultEnumHandling_Public_set_Void_EnumHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663743);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_ActualContractResolver_Public_get_IContractResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663744);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_set_ActualContractResolver_Internal_set_Void_IContractResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663745);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_get_ActualSerializerSettings_Public_get_JsonSerializerSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663746);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_set_ActualSerializerSettings_Internal_set_Void_JsonSerializerSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663747);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_ResolveContract_Public_JsonContract_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663748);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_GetActualGenerateAbstractSchema_Public_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663749);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_GetActualFlattenInheritanceHierarchy_Public_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663750);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_UpdateActualContractResolverAndSerializerSettings_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663751);
			JsonSchemaGeneratorSettings.NativeMethodInfoPtr_UpdateActualSerializerSettings_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGeneratorSettings>.NativeClassPtr, 100663752);
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x00002344 File Offset: 0x00000544
		public JsonSchemaGeneratorSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x060005C5 RID: 1477 RVA: 0x0001A058 File Offset: 0x00018258
		// (set) Token: 0x060005C6 RID: 1478 RVA: 0x0001A080 File Offset: 0x00018280
		public unsafe EnumHandling _defaultEnumHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr__defaultEnumHandling);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr__defaultEnumHandling)) = value;
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x060005C7 RID: 1479 RVA: 0x0001A0A4 File Offset: 0x000182A4
		// (set) Token: 0x060005C8 RID: 1480 RVA: 0x0001A0CC File Offset: 0x000182CC
		public unsafe PropertyNameHandling _defaultPropertyNameHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr__defaultPropertyNameHandling);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr__defaultPropertyNameHandling)) = value;
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060005C9 RID: 1481 RVA: 0x0001A0F0 File Offset: 0x000182F0
		// (set) Token: 0x060005CA RID: 1482 RVA: 0x0001A124 File Offset: 0x00018324
		public unsafe IContractResolver _contractResolver
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr__contractResolver);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IContractResolver>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr__contractResolver), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x060005CB RID: 1483 RVA: 0x0001A14C File Offset: 0x0001834C
		// (set) Token: 0x060005CC RID: 1484 RVA: 0x0001A180 File Offset: 0x00018380
		public unsafe JsonSerializerSettings _serializerSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr__serializerSettings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonSerializerSettings>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr__serializerSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x060005CD RID: 1485 RVA: 0x0001A1A8 File Offset: 0x000183A8
		// (set) Token: 0x060005CE RID: 1486 RVA: 0x0001A1DC File Offset: 0x000183DC
		public unsafe Object _serializerOptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr__serializerOptions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr__serializerOptions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x060005CF RID: 1487 RVA: 0x0001A204 File Offset: 0x00018404
		// (set) Token: 0x060005D0 RID: 1488 RVA: 0x0001A22C File Offset: 0x0001842C
		public unsafe ReferenceTypeNullHandling field_Private_ReferenceTypeNullHandling_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_ReferenceTypeNullHandling_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_ReferenceTypeNullHandling_0)) = value;
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x060005D1 RID: 1489 RVA: 0x0001A250 File Offset: 0x00018450
		// (set) Token: 0x060005D2 RID: 1490 RVA: 0x0001A278 File Offset: 0x00018478
		public unsafe ReferenceTypeNullHandling field_Private_ReferenceTypeNullHandling_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_ReferenceTypeNullHandling_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_ReferenceTypeNullHandling_1)) = value;
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x060005D3 RID: 1491 RVA: 0x0001A29C File Offset: 0x0001849C
		// (set) Token: 0x060005D4 RID: 1492 RVA: 0x0001A2C4 File Offset: 0x000184C4
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x060005D5 RID: 1493 RVA: 0x0001A2E8 File Offset: 0x000184E8
		// (set) Token: 0x060005D6 RID: 1494 RVA: 0x0001A310 File Offset: 0x00018510
		public unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x060005D7 RID: 1495 RVA: 0x0001A334 File Offset: 0x00018534
		// (set) Token: 0x060005D8 RID: 1496 RVA: 0x0001A35C File Offset: 0x0001855C
		public unsafe bool field_Private_Boolean_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_2)) = value;
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x060005D9 RID: 1497 RVA: 0x0001A380 File Offset: 0x00018580
		// (set) Token: 0x060005DA RID: 1498 RVA: 0x0001A3A8 File Offset: 0x000185A8
		public unsafe bool field_Private_Boolean_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_3)) = value;
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x060005DB RID: 1499 RVA: 0x0001A3CC File Offset: 0x000185CC
		// (set) Token: 0x060005DC RID: 1500 RVA: 0x0001A3F4 File Offset: 0x000185F4
		public unsafe bool field_Private_Boolean_4
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_4);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_4)) = value;
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x060005DD RID: 1501 RVA: 0x0001A418 File Offset: 0x00018618
		// (set) Token: 0x060005DE RID: 1502 RVA: 0x0001A440 File Offset: 0x00018640
		public unsafe bool field_Private_Boolean_5
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_5);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_5)) = value;
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x060005DF RID: 1503 RVA: 0x0001A464 File Offset: 0x00018664
		// (set) Token: 0x060005E0 RID: 1504 RVA: 0x0001A48C File Offset: 0x0001868C
		public unsafe bool field_Private_Boolean_6
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_6);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_6)) = value;
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x060005E1 RID: 1505 RVA: 0x0001A4B0 File Offset: 0x000186B0
		// (set) Token: 0x060005E2 RID: 1506 RVA: 0x0001A4D8 File Offset: 0x000186D8
		public unsafe bool field_Private_Boolean_7
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_7);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_7)) = value;
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x060005E3 RID: 1507 RVA: 0x0001A4FC File Offset: 0x000186FC
		// (set) Token: 0x060005E4 RID: 1508 RVA: 0x0001A524 File Offset: 0x00018724
		public unsafe bool field_Private_Boolean_8
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_8);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_8)) = value;
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x060005E5 RID: 1509 RVA: 0x0001A548 File Offset: 0x00018748
		// (set) Token: 0x060005E6 RID: 1510 RVA: 0x0001A570 File Offset: 0x00018770
		public unsafe bool field_Private_Boolean_9
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_9);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_9)) = value;
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x060005E7 RID: 1511 RVA: 0x0001A594 File Offset: 0x00018794
		// (set) Token: 0x060005E8 RID: 1512 RVA: 0x0001A5BC File Offset: 0x000187BC
		public unsafe SchemaType field_Private_SchemaType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_SchemaType_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_SchemaType_0)) = value;
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x060005E9 RID: 1513 RVA: 0x0001A5E0 File Offset: 0x000187E0
		// (set) Token: 0x060005EA RID: 1514 RVA: 0x0001A614 File Offset: 0x00018814
		public unsafe Il2CppStringArray field_Private_Il2CppStringArray_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Il2CppStringArray_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Il2CppStringArray_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x060005EB RID: 1515 RVA: 0x0001A63C File Offset: 0x0001883C
		// (set) Token: 0x060005EC RID: 1516 RVA: 0x0001A664 File Offset: 0x00018864
		public unsafe bool field_Private_Boolean_10
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_10);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_10)) = value;
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x060005ED RID: 1517 RVA: 0x0001A688 File Offset: 0x00018888
		// (set) Token: 0x060005EE RID: 1518 RVA: 0x0001A6B0 File Offset: 0x000188B0
		public unsafe bool field_Private_Boolean_11
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_11);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_11)) = value;
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x060005EF RID: 1519 RVA: 0x0001A6D4 File Offset: 0x000188D4
		// (set) Token: 0x060005F0 RID: 1520 RVA: 0x0001A6FC File Offset: 0x000188FC
		public unsafe XmlDocsFormattingMode field_Private_XmlDocsFormattingMode_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_XmlDocsFormattingMode_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_XmlDocsFormattingMode_0)) = value;
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x060005F1 RID: 1521 RVA: 0x0001A720 File Offset: 0x00018920
		// (set) Token: 0x060005F2 RID: 1522 RVA: 0x0001A754 File Offset: 0x00018954
		public unsafe ITypeNameGenerator field_Private_ITypeNameGenerator_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_ITypeNameGenerator_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITypeNameGenerator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_ITypeNameGenerator_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x060005F3 RID: 1523 RVA: 0x0001A77C File Offset: 0x0001897C
		// (set) Token: 0x060005F4 RID: 1524 RVA: 0x0001A7B0 File Offset: 0x000189B0
		public unsafe ISchemaNameGenerator field_Private_ISchemaNameGenerator_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_ISchemaNameGenerator_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ISchemaNameGenerator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_ISchemaNameGenerator_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x060005F5 RID: 1525 RVA: 0x0001A7D8 File Offset: 0x000189D8
		// (set) Token: 0x060005F6 RID: 1526 RVA: 0x0001A80C File Offset: 0x00018A0C
		public unsafe IReflectionService field_Private_IReflectionService_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_IReflectionService_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IReflectionService>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_IReflectionService_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x060005F7 RID: 1527 RVA: 0x0001A834 File Offset: 0x00018A34
		// (set) Token: 0x060005F8 RID: 1528 RVA: 0x0001A868 File Offset: 0x00018A68
		public unsafe ICollection<ITypeMapper> field_Private_ICollection_1_ITypeMapper_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_ICollection_1_ITypeMapper_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ICollection<ITypeMapper>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_ICollection_1_ITypeMapper_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x060005F9 RID: 1529 RVA: 0x0001A890 File Offset: 0x00018A90
		// (set) Token: 0x060005FA RID: 1530 RVA: 0x0001A8C4 File Offset: 0x00018AC4
		public unsafe ICollection<ISchemaProcessor> field_Private_ICollection_1_ISchemaProcessor_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_ICollection_1_ISchemaProcessor_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ICollection<ISchemaProcessor>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_ICollection_1_ISchemaProcessor_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x060005FB RID: 1531 RVA: 0x0001A8EC File Offset: 0x00018AEC
		// (set) Token: 0x060005FC RID: 1532 RVA: 0x0001A914 File Offset: 0x00018B14
		public unsafe bool field_Private_Boolean_12
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_12);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_Boolean_12)) = value;
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x060005FD RID: 1533 RVA: 0x0001A938 File Offset: 0x00018B38
		// (set) Token: 0x060005FE RID: 1534 RVA: 0x0001A96C File Offset: 0x00018B6C
		public unsafe IContractResolver field_Private_IContractResolver_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_IContractResolver_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IContractResolver>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_IContractResolver_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x060005FF RID: 1535 RVA: 0x0001A994 File Offset: 0x00018B94
		// (set) Token: 0x06000600 RID: 1536 RVA: 0x0001A9C8 File Offset: 0x00018BC8
		public unsafe JsonSerializerSettings field_Private_JsonSerializerSettings_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_JsonSerializerSettings_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonSerializerSettings>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGeneratorSettings.NativeFieldInfoPtr_field_Private_JsonSerializerSettings_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000351 RID: 849
		private static readonly IntPtr NativeFieldInfoPtr__defaultEnumHandling;

		// Token: 0x04000352 RID: 850
		private static readonly IntPtr NativeFieldInfoPtr__defaultPropertyNameHandling;

		// Token: 0x04000353 RID: 851
		private static readonly IntPtr NativeFieldInfoPtr__contractResolver;

		// Token: 0x04000354 RID: 852
		private static readonly IntPtr NativeFieldInfoPtr__serializerSettings;

		// Token: 0x04000355 RID: 853
		private static readonly IntPtr NativeFieldInfoPtr__serializerOptions;

		// Token: 0x04000356 RID: 854
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ReferenceTypeNullHandling_0;

		// Token: 0x04000357 RID: 855
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ReferenceTypeNullHandling_1;

		// Token: 0x04000358 RID: 856
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04000359 RID: 857
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x0400035A RID: 858
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_2;

		// Token: 0x0400035B RID: 859
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_3;

		// Token: 0x0400035C RID: 860
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_4;

		// Token: 0x0400035D RID: 861
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_5;

		// Token: 0x0400035E RID: 862
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_6;

		// Token: 0x0400035F RID: 863
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_7;

		// Token: 0x04000360 RID: 864
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_8;

		// Token: 0x04000361 RID: 865
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_9;

		// Token: 0x04000362 RID: 866
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_SchemaType_0;

		// Token: 0x04000363 RID: 867
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStringArray_0;

		// Token: 0x04000364 RID: 868
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_10;

		// Token: 0x04000365 RID: 869
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_11;

		// Token: 0x04000366 RID: 870
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_XmlDocsFormattingMode_0;

		// Token: 0x04000367 RID: 871
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ITypeNameGenerator_0;

		// Token: 0x04000368 RID: 872
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ISchemaNameGenerator_0;

		// Token: 0x04000369 RID: 873
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IReflectionService_0;

		// Token: 0x0400036A RID: 874
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ICollection_1_ITypeMapper_0;

		// Token: 0x0400036B RID: 875
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ICollection_1_ISchemaProcessor_0;

		// Token: 0x0400036C RID: 876
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_12;

		// Token: 0x0400036D RID: 877
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IContractResolver_0;

		// Token: 0x0400036E RID: 878
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_JsonSerializerSettings_0;

		// Token: 0x0400036F RID: 879
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000370 RID: 880
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultReferenceTypeNullHandling_Public_get_ReferenceTypeNullHandling_0;

		// Token: 0x04000371 RID: 881
		private static readonly IntPtr NativeMethodInfoPtr_set_DefaultReferenceTypeNullHandling_Public_set_Void_ReferenceTypeNullHandling_0;

		// Token: 0x04000372 RID: 882
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultDictionaryValueReferenceTypeNullHandling_Public_get_ReferenceTypeNullHandling_0;

		// Token: 0x04000373 RID: 883
		private static readonly IntPtr NativeMethodInfoPtr_set_DefaultDictionaryValueReferenceTypeNullHandling_Public_set_Void_ReferenceTypeNullHandling_0;

		// Token: 0x04000374 RID: 884
		private static readonly IntPtr NativeMethodInfoPtr_get_GenerateAbstractProperties_Public_get_Boolean_0;

		// Token: 0x04000375 RID: 885
		private static readonly IntPtr NativeMethodInfoPtr_get_FlattenInheritanceHierarchy_Public_get_Boolean_0;

		// Token: 0x04000376 RID: 886
		private static readonly IntPtr NativeMethodInfoPtr_set_FlattenInheritanceHierarchy_Public_set_Void_Boolean_0;

		// Token: 0x04000377 RID: 887
		private static readonly IntPtr NativeMethodInfoPtr_get_GenerateAbstractSchemas_Public_get_Boolean_0;

		// Token: 0x04000378 RID: 888
		private static readonly IntPtr NativeMethodInfoPtr_set_GenerateAbstractSchemas_Public_set_Void_Boolean_0;

		// Token: 0x04000379 RID: 889
		private static readonly IntPtr NativeMethodInfoPtr_get_GenerateKnownTypes_Public_get_Boolean_0;

		// Token: 0x0400037A RID: 890
		private static readonly IntPtr NativeMethodInfoPtr_get_GenerateXmlObjects_Public_get_Boolean_0;

		// Token: 0x0400037B RID: 891
		private static readonly IntPtr NativeMethodInfoPtr_get_IgnoreObsoleteProperties_Public_get_Boolean_0;

		// Token: 0x0400037C RID: 892
		private static readonly IntPtr NativeMethodInfoPtr_get_AllowReferencesWithProperties_Public_get_Boolean_0;

		// Token: 0x0400037D RID: 893
		private static readonly IntPtr NativeMethodInfoPtr_get_GenerateEnumMappingDescription_Public_get_Boolean_0;

		// Token: 0x0400037E RID: 894
		private static readonly IntPtr NativeMethodInfoPtr_get_AlwaysAllowAdditionalObjectProperties_Public_get_Boolean_0;

		// Token: 0x0400037F RID: 895
		private static readonly IntPtr NativeMethodInfoPtr_get_GenerateExamples_Public_get_Boolean_0;

		// Token: 0x04000380 RID: 896
		private static readonly IntPtr NativeMethodInfoPtr_set_GenerateExamples_Public_set_Void_Boolean_0;

		// Token: 0x04000381 RID: 897
		private static readonly IntPtr NativeMethodInfoPtr_get_SchemaType_Public_get_SchemaType_0;

		// Token: 0x04000382 RID: 898
		private static readonly IntPtr NativeMethodInfoPtr_set_SchemaType_Public_set_Void_SchemaType_0;

		// Token: 0x04000383 RID: 899
		private static readonly IntPtr NativeMethodInfoPtr_get_SerializerSettings_Public_get_JsonSerializerSettings_0;

		// Token: 0x04000384 RID: 900
		private static readonly IntPtr NativeMethodInfoPtr_get_SerializerOptions_Public_get_Object_0;

		// Token: 0x04000385 RID: 901
		private static readonly IntPtr NativeMethodInfoPtr_get_ExcludedTypeNames_Public_get_Il2CppStringArray_0;

		// Token: 0x04000386 RID: 902
		private static readonly IntPtr NativeMethodInfoPtr_set_ExcludedTypeNames_Public_set_Void_Il2CppStringArray_0;

		// Token: 0x04000387 RID: 903
		private static readonly IntPtr NativeMethodInfoPtr_get_UseXmlDocumentation_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000388 RID: 904
		private static readonly IntPtr NativeMethodInfoPtr_set_UseXmlDocumentation_Public_set_Void_Boolean_0;

		// Token: 0x04000389 RID: 905
		private static readonly IntPtr NativeMethodInfoPtr_get_ResolveExternalXmlDocumentation_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x0400038A RID: 906
		private static readonly IntPtr NativeMethodInfoPtr_set_ResolveExternalXmlDocumentation_Public_set_Void_Boolean_0;

		// Token: 0x0400038B RID: 907
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlDocumentationFormatting_Public_Virtual_Final_New_get_XmlDocsFormattingMode_0;

		// Token: 0x0400038C RID: 908
		private static readonly IntPtr NativeMethodInfoPtr_set_XmlDocumentationFormatting_Public_Virtual_Final_New_set_Void_XmlDocsFormattingMode_0;

		// Token: 0x0400038D RID: 909
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeNameGenerator_Public_get_ITypeNameGenerator_0;

		// Token: 0x0400038E RID: 910
		private static readonly IntPtr NativeMethodInfoPtr_set_TypeNameGenerator_Public_set_Void_ITypeNameGenerator_0;

		// Token: 0x0400038F RID: 911
		private static readonly IntPtr NativeMethodInfoPtr_get_SchemaNameGenerator_Public_get_ISchemaNameGenerator_0;

		// Token: 0x04000390 RID: 912
		private static readonly IntPtr NativeMethodInfoPtr_set_SchemaNameGenerator_Public_set_Void_ISchemaNameGenerator_0;

		// Token: 0x04000391 RID: 913
		private static readonly IntPtr NativeMethodInfoPtr_get_ReflectionService_Public_get_IReflectionService_0;

		// Token: 0x04000392 RID: 914
		private static readonly IntPtr NativeMethodInfoPtr_set_ReflectionService_Public_set_Void_IReflectionService_0;

		// Token: 0x04000393 RID: 915
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeMappers_Public_get_ICollection_1_ITypeMapper_0;

		// Token: 0x04000394 RID: 916
		private static readonly IntPtr NativeMethodInfoPtr_get_SchemaProcessors_Public_get_ICollection_1_ISchemaProcessor_0;

		// Token: 0x04000395 RID: 917
		private static readonly IntPtr NativeMethodInfoPtr_get_GenerateCustomNullableProperties_Public_get_Boolean_0;

		// Token: 0x04000396 RID: 918
		private static readonly IntPtr NativeMethodInfoPtr_get_ContractResolver_Public_get_IContractResolver_0;

		// Token: 0x04000397 RID: 919
		private static readonly IntPtr NativeMethodInfoPtr_set_ContractResolver_Public_set_Void_IContractResolver_0;

		// Token: 0x04000398 RID: 920
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultPropertyNameHandling_Public_get_PropertyNameHandling_0;

		// Token: 0x04000399 RID: 921
		private static readonly IntPtr NativeMethodInfoPtr_set_DefaultPropertyNameHandling_Public_set_Void_PropertyNameHandling_0;

		// Token: 0x0400039A RID: 922
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultEnumHandling_Public_get_EnumHandling_0;

		// Token: 0x0400039B RID: 923
		private static readonly IntPtr NativeMethodInfoPtr_set_DefaultEnumHandling_Public_set_Void_EnumHandling_0;

		// Token: 0x0400039C RID: 924
		private static readonly IntPtr NativeMethodInfoPtr_get_ActualContractResolver_Public_get_IContractResolver_0;

		// Token: 0x0400039D RID: 925
		private static readonly IntPtr NativeMethodInfoPtr_set_ActualContractResolver_Internal_set_Void_IContractResolver_0;

		// Token: 0x0400039E RID: 926
		private static readonly IntPtr NativeMethodInfoPtr_get_ActualSerializerSettings_Public_get_JsonSerializerSettings_0;

		// Token: 0x0400039F RID: 927
		private static readonly IntPtr NativeMethodInfoPtr_set_ActualSerializerSettings_Internal_set_Void_JsonSerializerSettings_0;

		// Token: 0x040003A0 RID: 928
		private static readonly IntPtr NativeMethodInfoPtr_ResolveContract_Public_JsonContract_Type_0;

		// Token: 0x040003A1 RID: 929
		private static readonly IntPtr NativeMethodInfoPtr_GetActualGenerateAbstractSchema_Public_Boolean_Type_0;

		// Token: 0x040003A2 RID: 930
		private static readonly IntPtr NativeMethodInfoPtr_GetActualFlattenInheritanceHierarchy_Public_Boolean_Type_0;

		// Token: 0x040003A3 RID: 931
		private static readonly IntPtr NativeMethodInfoPtr_UpdateActualContractResolverAndSerializerSettings_Private_Void_0;

		// Token: 0x040003A4 RID: 932
		private static readonly IntPtr NativeMethodInfoPtr_UpdateActualSerializerSettings_Private_Void_0;
	}
}
