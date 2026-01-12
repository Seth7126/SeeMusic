using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Xml;
using Il2CppSystem.Xml.Schema;

namespace Il2CppSystem.Data
{
	// Token: 0x02000097 RID: 151
	public sealed class XSDSchema : XMLSchema
	{
		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000C23 RID: 3107 RVA: 0x000477CC File Offset: 0x000459CC
		// (set) Token: 0x06000C24 RID: 3108 RVA: 0x0004781C File Offset: 0x00045A1C
		public unsafe bool FromInference
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_get_FromInference_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_set_FromInference_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000C25 RID: 3109 RVA: 0x00047870 File Offset: 0x00045A70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 699063, RefRangeEnd = 699064, XrefRangeStart = 699057, XrefRangeEnd = 699063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CollectElementsAnnotations(XmlSchema schema)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schema);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_CollectElementsAnnotations_Private_Void_XmlSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C26 RID: 3110 RVA: 0x000478CC File Offset: 0x00045ACC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 699134, RefRangeEnd = 699136, XrefRangeStart = 699064, XrefRangeEnd = 699134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CollectElementsAnnotations(XmlSchema schema, ArrayList schemaList)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schema);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schemaList);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_CollectElementsAnnotations_Private_Void_XmlSchema_ArrayList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C27 RID: 3111 RVA: 0x00047940 File Offset: 0x00045B40
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 699138, RefRangeEnd = 699140, XrefRangeStart = 699136, XrefRangeEnd = 699138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string QualifiedName(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_QualifiedName_Internal_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000C28 RID: 3112 RVA: 0x00047994 File Offset: 0x00045B94
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 699208, RefRangeEnd = 699216, XrefRangeStart = 699140, XrefRangeEnd = 699208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetProperties(Object instance, Il2CppReferenceArray<XmlAttribute> attrs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attrs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_SetProperties_Internal_Static_Void_Object_Il2CppReferenceArray_1_XmlAttribute_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C29 RID: 3113 RVA: 0x000479F8 File Offset: 0x00045BF8
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 699249, RefRangeEnd = 699265, XrefRangeStart = 699216, XrefRangeEnd = 699249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetExtProperties(Object instance, Il2CppReferenceArray<XmlAttribute> attrs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attrs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_SetExtProperties_Private_Static_Void_Object_Il2CppReferenceArray_1_XmlAttribute_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C2A RID: 3114 RVA: 0x00047A5C File Offset: 0x00045C5C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 699279, RefRangeEnd = 699283, XrefRangeStart = 699265, XrefRangeEnd = 699279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleColumnExpression(Object instance, Il2CppReferenceArray<XmlAttribute> attrs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attrs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_HandleColumnExpression_Private_Void_Object_Il2CppReferenceArray_1_XmlAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C2B RID: 3115 RVA: 0x00047AD0 File Offset: 0x00045CD0
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 699288, RefRangeEnd = 699312, XrefRangeStart = 699283, XrefRangeEnd = 699288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetMsdataAttribute(XmlSchemaAnnotated node, string ln)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ln);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_GetMsdataAttribute_Internal_Static_String_XmlSchemaAnnotated_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000C2C RID: 3116 RVA: 0x00047B3C File Offset: 0x00045D3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 699332, RefRangeEnd = 699333, XrefRangeStart = 699312, XrefRangeEnd = 699332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetExtProperties(Object instance, XmlAttributeCollection attrs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attrs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_SetExtProperties_Private_Static_Void_Object_XmlAttributeCollection_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C2D RID: 3117 RVA: 0x00047BA0 File Offset: 0x00045DA0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 699345, RefRangeEnd = 699346, XrefRangeStart = 699333, XrefRangeEnd = 699345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleRefTableProperties(ArrayList RefTables, XmlSchemaElement element)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(RefTables);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(element);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_HandleRefTableProperties_Internal_Void_ArrayList_XmlSchemaElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C2E RID: 3118 RVA: 0x00047C14 File Offset: 0x00045E14
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 699422, RefRangeEnd = 699423, XrefRangeStart = 699346, XrefRangeEnd = 699422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleRelation(XmlElement node, bool fNested)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fNested;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_HandleRelation_Internal_Void_XmlElement_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C2F RID: 3119 RVA: 0x00047C80 File Offset: 0x00045E80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 699423, XrefRangeEnd = 699447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasAttributes(XmlSchemaObjectCollection attributes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_HasAttributes_Private_Boolean_XmlSchemaObjectCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C30 RID: 3120 RVA: 0x00047CE8 File Offset: 0x00045EE8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 699502, RefRangeEnd = 699503, XrefRangeStart = 699447, XrefRangeEnd = 699502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsDatasetParticle(XmlSchemaParticle pt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_IsDatasetParticle_Private_Boolean_XmlSchemaParticle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C31 RID: 3121 RVA: 0x00047D50 File Offset: 0x00045F50
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 699523, RefRangeEnd = 699524, XrefRangeStart = 699503, XrefRangeEnd = 699523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int DatasetElementCount(XmlSchemaObjectCollection elements)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elements);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_DatasetElementCount_Private_Int32_XmlSchemaObjectCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C32 RID: 3122 RVA: 0x00047DB8 File Offset: 0x00045FB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 699542, RefRangeEnd = 699543, XrefRangeStart = 699524, XrefRangeEnd = 699542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaElement FindDatasetElement(XmlSchemaObjectCollection elements)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elements);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_FindDatasetElement_Private_XmlSchemaElement_XmlSchemaObjectCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaElement>(intPtr3) : null;
			}
		}

		// Token: 0x06000C33 RID: 3123 RVA: 0x00047E28 File Offset: 0x00046028
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 699544, RefRangeEnd = 699545, XrefRangeStart = 699543, XrefRangeEnd = 699544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadSchema(XmlSchemaSet schemaSet, DataTable dt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schemaSet);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dt);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_LoadSchema_Public_Void_XmlSchemaSet_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C34 RID: 3124 RVA: 0x00047E9C File Offset: 0x0004609C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 699847, RefRangeEnd = 699850, XrefRangeStart = 699545, XrefRangeEnd = 699847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadSchema(XmlSchemaSet schemaSet, DataSet ds)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schemaSet);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ds);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_LoadSchema_Public_Void_XmlSchemaSet_DataSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C35 RID: 3125 RVA: 0x00047F10 File Offset: 0x00046110
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 699875, RefRangeEnd = 699877, XrefRangeStart = 699850, XrefRangeEnd = 699875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleRelations(XmlSchemaAnnotation ann, bool fNested)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ann);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fNested;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_HandleRelations_Private_Void_XmlSchemaAnnotation_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C36 RID: 3126 RVA: 0x00047F7C File Offset: 0x0004617C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 699895, RefRangeEnd = 699899, XrefRangeStart = 699877, XrefRangeEnd = 699895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaObjectCollection GetParticleItems(XmlSchemaParticle pt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_GetParticleItems_Internal_XmlSchemaObjectCollection_XmlSchemaParticle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectCollection>(intPtr3) : null;
			}
		}

		// Token: 0x06000C37 RID: 3127 RVA: 0x00047FEC File Offset: 0x000461EC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 700013, RefRangeEnd = 700017, XrefRangeStart = 699899, XrefRangeEnd = 700013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleParticle(XmlSchemaParticle pt, DataTable table, ArrayList tableChildren, bool isBase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(table);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tableChildren);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isBase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_HandleParticle_Internal_Void_XmlSchemaParticle_DataTable_ArrayList_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C38 RID: 3128 RVA: 0x00048088 File Offset: 0x00046288
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 700041, RefRangeEnd = 700047, XrefRangeStart = 700017, XrefRangeEnd = 700041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleAttributes(XmlSchemaObjectCollection attributes, DataTable table, bool isBase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributes);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(table);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isBase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_HandleAttributes_Internal_Void_XmlSchemaObjectCollection_DataTable_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C39 RID: 3129 RVA: 0x0004810C File Offset: 0x0004630C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 700079, RefRangeEnd = 700081, XrefRangeStart = 700047, XrefRangeEnd = 700079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleAttributeGroup(XmlSchemaAttributeGroup attributeGroup, DataTable table, bool isBase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributeGroup);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(table);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isBase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_HandleAttributeGroup_Private_Void_XmlSchemaAttributeGroup_DataTable_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C3A RID: 3130 RVA: 0x00048190 File Offset: 0x00046390
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 700144, RefRangeEnd = 700147, XrefRangeStart = 700081, XrefRangeEnd = 700144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleComplexType(XmlSchemaComplexType ct, DataTable table, ArrayList tableChildren, bool isNillable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ct);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(table);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tableChildren);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isNillable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_HandleComplexType_Internal_Void_XmlSchemaComplexType_DataTable_ArrayList_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C3B RID: 3131 RVA: 0x0004822C File Offset: 0x0004642C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 700147, XrefRangeEnd = 700150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaParticle GetParticle(XmlSchemaComplexType ct)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ct);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_GetParticle_Internal_XmlSchemaParticle_XmlSchemaComplexType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaParticle>(intPtr3) : null;
			}
		}

		// Token: 0x06000C3C RID: 3132 RVA: 0x0004829C File Offset: 0x0004649C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 700160, RefRangeEnd = 700161, XrefRangeStart = 700150, XrefRangeEnd = 700160, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataColumn FindField(DataTable table, string field)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(field);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_FindField_Internal_DataColumn_DataTable_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataColumn>(intPtr3) : null;
		}

		// Token: 0x06000C3D RID: 3133 RVA: 0x00048324 File Offset: 0x00046524
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 700185, RefRangeEnd = 700190, XrefRangeStart = 700161, XrefRangeEnd = 700185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<DataColumn> BuildKey(XmlSchemaIdentityConstraint keyNode, DataTable table)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(keyNode);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(table);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_BuildKey_Internal_Il2CppReferenceArray_1_DataColumn_XmlSchemaIdentityConstraint_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataColumn>>(intPtr3) : null;
		}

		// Token: 0x06000C3E RID: 3134 RVA: 0x000483AC File Offset: 0x000465AC
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 700206, RefRangeEnd = 700217, XrefRangeStart = 700190, XrefRangeEnd = 700206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetBooleanAttribute(XmlSchemaAnnotated element, string attrName, bool defVal)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(attrName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defVal;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_GetBooleanAttribute_Internal_Boolean_XmlSchemaAnnotated_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C3F RID: 3135 RVA: 0x00048440 File Offset: 0x00046640
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 700221, RefRangeEnd = 700231, XrefRangeStart = 700217, XrefRangeEnd = 700221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetStringAttribute(XmlSchemaAnnotated element, string attrName, string defVal)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(attrName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defVal);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_GetStringAttribute_Internal_String_XmlSchemaAnnotated_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000C40 RID: 3136 RVA: 0x000484D4 File Offset: 0x000466D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 700231, XrefRangeEnd = 700237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AcceptRejectRule TranslateAcceptRejectRule(string strRule)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(strRule);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_TranslateAcceptRejectRule_Internal_Static_AcceptRejectRule_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C41 RID: 3137 RVA: 0x0004852C File Offset: 0x0004672C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 700249, RefRangeEnd = 700251, XrefRangeStart = 700237, XrefRangeEnd = 700249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Rule TranslateRule(string strRule)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(strRule);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_TranslateRule_Internal_Static_Rule_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C42 RID: 3138 RVA: 0x00048584 File Offset: 0x00046784
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 700344, RefRangeEnd = 700347, XrefRangeStart = 700251, XrefRangeEnd = 700344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleKeyref(XmlSchemaKeyref keyref)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(keyref);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_HandleKeyref_Internal_Void_XmlSchemaKeyref_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C43 RID: 3139 RVA: 0x000485E0 File Offset: 0x000467E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 700347, XrefRangeEnd = 700392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleConstraint(XmlSchemaIdentityConstraint keyNode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(keyNode);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_HandleConstraint_Internal_Void_XmlSchemaIdentityConstraint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C44 RID: 3140 RVA: 0x0004863C File Offset: 0x0004683C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 700542, RefRangeEnd = 700543, XrefRangeStart = 700392, XrefRangeEnd = 700542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataTable InstantiateSimpleTable(XmlSchemaElement node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_InstantiateSimpleTable_Internal_DataTable_XmlSchemaElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr3) : null;
			}
		}

		// Token: 0x06000C45 RID: 3141 RVA: 0x000486AC File Offset: 0x000468AC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 700546, RefRangeEnd = 700552, XrefRangeStart = 700543, XrefRangeEnd = 700546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetInstanceName(XmlSchemaAnnotated node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_GetInstanceName_Internal_String_XmlSchemaAnnotated_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000C46 RID: 3142 RVA: 0x00048710 File Offset: 0x00046910
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 700884, RefRangeEnd = 700885, XrefRangeStart = 700552, XrefRangeEnd = 700884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataTable InstantiateTable(XmlSchemaElement node, XmlSchemaComplexType typeNode, bool isRef)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeNode);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isRef;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_InstantiateTable_Internal_DataTable_XmlSchemaElement_XmlSchemaComplexType_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr3) : null;
		}

		// Token: 0x06000C47 RID: 3143 RVA: 0x000487A8 File Offset: 0x000469A8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 700893, RefRangeEnd = 700895, XrefRangeStart = 700885, XrefRangeEnd = 700893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type XsdtoClr(string xsdTypeName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(xsdTypeName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_XsdtoClr_Public_Static_Type_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06000C48 RID: 3144 RVA: 0x00048808 File Offset: 0x00046A08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 700895, XrefRangeEnd = 700903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XSDSchema.NameType FindNameType(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_FindNameType_Private_Static_NameType_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XSDSchema.NameType>(intPtr3) : null;
			}
		}

		// Token: 0x06000C49 RID: 3145 RVA: 0x00048868 File Offset: 0x00046A68
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 700929, RefRangeEnd = 700942, XrefRangeStart = 700903, XrefRangeEnd = 700929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Type ParseDataType(string dt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(dt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_ParseDataType_Private_Type_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06000C4A RID: 3146 RVA: 0x000488D8 File Offset: 0x00046AD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 700947, RefRangeEnd = 700948, XrefRangeStart = 700942, XrefRangeEnd = 700947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsXsdType(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_IsXsdType_Internal_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C4B RID: 3147 RVA: 0x00048930 File Offset: 0x00046B30
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 700971, RefRangeEnd = 700980, XrefRangeStart = 700948, XrefRangeEnd = 700971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaAnnotated FindTypeNode(XmlSchemaAnnotated node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_FindTypeNode_Internal_XmlSchemaAnnotated_XmlSchemaAnnotated_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaAnnotated>(intPtr3) : null;
			}
		}

		// Token: 0x06000C4C RID: 3148 RVA: 0x000489A0 File Offset: 0x00046BA0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 701090, RefRangeEnd = 701091, XrefRangeStart = 700980, XrefRangeEnd = 701090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleSimpleTypeSimpleContentColumn(XmlSchemaSimpleType typeNode, string strType, DataTable table, bool isBase, Il2CppReferenceArray<XmlAttribute> attrs, bool isNillable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeNode);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(strType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(table);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isBase;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attrs);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isNillable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_HandleSimpleTypeSimpleContentColumn_Internal_Void_XmlSchemaSimpleType_String_DataTable_Boolean_Il2CppReferenceArray_1_XmlAttribute_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C4D RID: 3149 RVA: 0x00048A68 File Offset: 0x00046C68
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 701167, RefRangeEnd = 701169, XrefRangeStart = 701091, XrefRangeEnd = 701167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleSimpleContentColumn(string strType, DataTable table, bool isBase, Il2CppReferenceArray<XmlAttribute> attrs, bool isNillable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(strType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(table);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isBase;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attrs);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isNillable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_HandleSimpleContentColumn_Internal_Void_String_DataTable_Boolean_Il2CppReferenceArray_1_XmlAttribute_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C4E RID: 3150 RVA: 0x00048B18 File Offset: 0x00046D18
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 701286, RefRangeEnd = 701288, XrefRangeStart = 701169, XrefRangeEnd = 701286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleAttributeColumn(XmlSchemaAttribute attrib, DataTable table, bool isBase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attrib);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(table);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isBase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_HandleAttributeColumn_Internal_Void_XmlSchemaAttribute_DataTable_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C4F RID: 3151 RVA: 0x00048B9C File Offset: 0x00046D9C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 701458, RefRangeEnd = 701460, XrefRangeStart = 701288, XrefRangeEnd = 701458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleElementColumn(XmlSchemaElement elem, DataTable table, bool isBase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elem);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(table);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isBase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_HandleElementColumn_Internal_Void_XmlSchemaElement_DataTable_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C50 RID: 3152 RVA: 0x00048C20 File Offset: 0x00046E20
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 701639, RefRangeEnd = 701640, XrefRangeStart = 701460, XrefRangeEnd = 701639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleDataSet(XmlSchemaElement node, bool isNewDataSet)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isNewDataSet;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_HandleDataSet_Internal_Void_XmlSchemaElement_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C51 RID: 3153 RVA: 0x00048C8C File Offset: 0x00046E8C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 701664, RefRangeEnd = 701666, XrefRangeStart = 701640, XrefRangeEnd = 701664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddTablesToList(List<DataTable> tableList, DataTable dt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tableList);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dt);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_AddTablesToList_Private_Void_List_1_DataTable_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C52 RID: 3154 RVA: 0x00048D00 File Offset: 0x00046F00
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 701686, RefRangeEnd = 701693, XrefRangeStart = 701666, XrefRangeEnd = 701686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetPrefix(string ns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(ns);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_GetPrefix_Private_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000C53 RID: 3155 RVA: 0x00048D64 File Offset: 0x00046F64
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 701713, RefRangeEnd = 701716, XrefRangeStart = 701693, XrefRangeEnd = 701713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetNamespaceFromPrefix(string prefix)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_GetNamespaceFromPrefix_Private_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000C54 RID: 3156 RVA: 0x00048DC8 File Offset: 0x00046FC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 701716, XrefRangeEnd = 701726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetTableNamespace(XmlSchemaIdentityConstraint key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_GetTableNamespace_Private_String_XmlSchemaIdentityConstraint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000C55 RID: 3157 RVA: 0x00048E2C File Offset: 0x0004702C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 701739, RefRangeEnd = 701741, XrefRangeStart = 701726, XrefRangeEnd = 701739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetTableName(XmlSchemaIdentityConstraint key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_GetTableName_Private_String_XmlSchemaIdentityConstraint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000C56 RID: 3158 RVA: 0x00048E90 File Offset: 0x00047090
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 701762, RefRangeEnd = 701764, XrefRangeStart = 701741, XrefRangeEnd = 701762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsTable(XmlSchemaElement node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_IsTable_Internal_Boolean_XmlSchemaElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C57 RID: 3159 RVA: 0x00048EF8 File Offset: 0x000470F8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 701780, RefRangeEnd = 701785, XrefRangeStart = 701764, XrefRangeEnd = 701780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataTable HandleTable(XmlSchemaElement node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr_HandleTable_Internal_DataTable_XmlSchemaElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr3) : null;
			}
		}

		// Token: 0x06000C58 RID: 3160 RVA: 0x00048F68 File Offset: 0x00047168
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XSDSchema()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C59 RID: 3161 RVA: 0x00048FB4 File Offset: 0x000471B4
		// Note: this type is marked as 'beforefieldinit'.
		static XSDSchema()
		{
			Il2CppClassPointerStore<XSDSchema>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "XSDSchema");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr);
			XSDSchema.NativeFieldInfoPtr__schemaSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, "_schemaSet");
			XSDSchema.NativeFieldInfoPtr__dsElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, "_dsElement");
			XSDSchema.NativeFieldInfoPtr__ds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, "_ds");
			XSDSchema.NativeFieldInfoPtr__schemaName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, "_schemaName");
			XSDSchema.NativeFieldInfoPtr__columnExpressions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, "_columnExpressions");
			XSDSchema.NativeFieldInfoPtr__constraintNodes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, "_constraintNodes");
			XSDSchema.NativeFieldInfoPtr__refTables = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, "_refTables");
			XSDSchema.NativeFieldInfoPtr__complexTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, "_complexTypes");
			XSDSchema.NativeFieldInfoPtr__annotations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, "_annotations");
			XSDSchema.NativeFieldInfoPtr__elements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, "_elements");
			XSDSchema.NativeFieldInfoPtr__attributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, "_attributes");
			XSDSchema.NativeFieldInfoPtr__elementsTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, "_elementsTable");
			XSDSchema.NativeFieldInfoPtr__attributeGroups = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, "_attributeGroups");
			XSDSchema.NativeFieldInfoPtr__schemaTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, "_schemaTypes");
			XSDSchema.NativeFieldInfoPtr__expressions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, "_expressions");
			XSDSchema.NativeFieldInfoPtr__tableDictionary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, "_tableDictionary");
			XSDSchema.NativeFieldInfoPtr__udSimpleTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, "_udSimpleTypes");
			XSDSchema.NativeFieldInfoPtr__existingSimpleTypeMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, "_existingSimpleTypeMap");
			XSDSchema.NativeFieldInfoPtr__fromInference = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, "_fromInference");
			XSDSchema.NativeFieldInfoPtr_s_mapNameTypeXsd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, "s_mapNameTypeXsd");
			XSDSchema.NativeMethodInfoPtr_get_FromInference_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665160);
			XSDSchema.NativeMethodInfoPtr_set_FromInference_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665161);
			XSDSchema.NativeMethodInfoPtr_CollectElementsAnnotations_Private_Void_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665162);
			XSDSchema.NativeMethodInfoPtr_CollectElementsAnnotations_Private_Void_XmlSchema_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665163);
			XSDSchema.NativeMethodInfoPtr_QualifiedName_Internal_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665164);
			XSDSchema.NativeMethodInfoPtr_SetProperties_Internal_Static_Void_Object_Il2CppReferenceArray_1_XmlAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665165);
			XSDSchema.NativeMethodInfoPtr_SetExtProperties_Private_Static_Void_Object_Il2CppReferenceArray_1_XmlAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665166);
			XSDSchema.NativeMethodInfoPtr_HandleColumnExpression_Private_Void_Object_Il2CppReferenceArray_1_XmlAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665167);
			XSDSchema.NativeMethodInfoPtr_GetMsdataAttribute_Internal_Static_String_XmlSchemaAnnotated_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665168);
			XSDSchema.NativeMethodInfoPtr_SetExtProperties_Private_Static_Void_Object_XmlAttributeCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665169);
			XSDSchema.NativeMethodInfoPtr_HandleRefTableProperties_Internal_Void_ArrayList_XmlSchemaElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665170);
			XSDSchema.NativeMethodInfoPtr_HandleRelation_Internal_Void_XmlElement_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665171);
			XSDSchema.NativeMethodInfoPtr_HasAttributes_Private_Boolean_XmlSchemaObjectCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665172);
			XSDSchema.NativeMethodInfoPtr_IsDatasetParticle_Private_Boolean_XmlSchemaParticle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665173);
			XSDSchema.NativeMethodInfoPtr_DatasetElementCount_Private_Int32_XmlSchemaObjectCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665174);
			XSDSchema.NativeMethodInfoPtr_FindDatasetElement_Private_XmlSchemaElement_XmlSchemaObjectCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665175);
			XSDSchema.NativeMethodInfoPtr_LoadSchema_Public_Void_XmlSchemaSet_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665176);
			XSDSchema.NativeMethodInfoPtr_LoadSchema_Public_Void_XmlSchemaSet_DataSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665177);
			XSDSchema.NativeMethodInfoPtr_HandleRelations_Private_Void_XmlSchemaAnnotation_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665178);
			XSDSchema.NativeMethodInfoPtr_GetParticleItems_Internal_XmlSchemaObjectCollection_XmlSchemaParticle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665179);
			XSDSchema.NativeMethodInfoPtr_HandleParticle_Internal_Void_XmlSchemaParticle_DataTable_ArrayList_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665180);
			XSDSchema.NativeMethodInfoPtr_HandleAttributes_Internal_Void_XmlSchemaObjectCollection_DataTable_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665181);
			XSDSchema.NativeMethodInfoPtr_HandleAttributeGroup_Private_Void_XmlSchemaAttributeGroup_DataTable_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665182);
			XSDSchema.NativeMethodInfoPtr_HandleComplexType_Internal_Void_XmlSchemaComplexType_DataTable_ArrayList_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665183);
			XSDSchema.NativeMethodInfoPtr_GetParticle_Internal_XmlSchemaParticle_XmlSchemaComplexType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665184);
			XSDSchema.NativeMethodInfoPtr_FindField_Internal_DataColumn_DataTable_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665185);
			XSDSchema.NativeMethodInfoPtr_BuildKey_Internal_Il2CppReferenceArray_1_DataColumn_XmlSchemaIdentityConstraint_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665186);
			XSDSchema.NativeMethodInfoPtr_GetBooleanAttribute_Internal_Boolean_XmlSchemaAnnotated_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665187);
			XSDSchema.NativeMethodInfoPtr_GetStringAttribute_Internal_String_XmlSchemaAnnotated_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665188);
			XSDSchema.NativeMethodInfoPtr_TranslateAcceptRejectRule_Internal_Static_AcceptRejectRule_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665189);
			XSDSchema.NativeMethodInfoPtr_TranslateRule_Internal_Static_Rule_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665190);
			XSDSchema.NativeMethodInfoPtr_HandleKeyref_Internal_Void_XmlSchemaKeyref_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665191);
			XSDSchema.NativeMethodInfoPtr_HandleConstraint_Internal_Void_XmlSchemaIdentityConstraint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665192);
			XSDSchema.NativeMethodInfoPtr_InstantiateSimpleTable_Internal_DataTable_XmlSchemaElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665193);
			XSDSchema.NativeMethodInfoPtr_GetInstanceName_Internal_String_XmlSchemaAnnotated_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665194);
			XSDSchema.NativeMethodInfoPtr_InstantiateTable_Internal_DataTable_XmlSchemaElement_XmlSchemaComplexType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665195);
			XSDSchema.NativeMethodInfoPtr_XsdtoClr_Public_Static_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665196);
			XSDSchema.NativeMethodInfoPtr_FindNameType_Private_Static_NameType_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665197);
			XSDSchema.NativeMethodInfoPtr_ParseDataType_Private_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665198);
			XSDSchema.NativeMethodInfoPtr_IsXsdType_Internal_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665199);
			XSDSchema.NativeMethodInfoPtr_FindTypeNode_Internal_XmlSchemaAnnotated_XmlSchemaAnnotated_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665200);
			XSDSchema.NativeMethodInfoPtr_HandleSimpleTypeSimpleContentColumn_Internal_Void_XmlSchemaSimpleType_String_DataTable_Boolean_Il2CppReferenceArray_1_XmlAttribute_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665201);
			XSDSchema.NativeMethodInfoPtr_HandleSimpleContentColumn_Internal_Void_String_DataTable_Boolean_Il2CppReferenceArray_1_XmlAttribute_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665202);
			XSDSchema.NativeMethodInfoPtr_HandleAttributeColumn_Internal_Void_XmlSchemaAttribute_DataTable_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665203);
			XSDSchema.NativeMethodInfoPtr_HandleElementColumn_Internal_Void_XmlSchemaElement_DataTable_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665204);
			XSDSchema.NativeMethodInfoPtr_HandleDataSet_Internal_Void_XmlSchemaElement_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665205);
			XSDSchema.NativeMethodInfoPtr_AddTablesToList_Private_Void_List_1_DataTable_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665206);
			XSDSchema.NativeMethodInfoPtr_GetPrefix_Private_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665207);
			XSDSchema.NativeMethodInfoPtr_GetNamespaceFromPrefix_Private_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665208);
			XSDSchema.NativeMethodInfoPtr_GetTableNamespace_Private_String_XmlSchemaIdentityConstraint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665209);
			XSDSchema.NativeMethodInfoPtr_GetTableName_Private_String_XmlSchemaIdentityConstraint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665210);
			XSDSchema.NativeMethodInfoPtr_IsTable_Internal_Boolean_XmlSchemaElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665211);
			XSDSchema.NativeMethodInfoPtr_HandleTable_Internal_DataTable_XmlSchemaElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665212);
			XSDSchema.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, 100665213);
		}

		// Token: 0x06000C5A RID: 3162 RVA: 0x00046748 File Offset: 0x00044948
		public XSDSchema(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000C5B RID: 3163 RVA: 0x000495AC File Offset: 0x000477AC
		// (set) Token: 0x06000C5C RID: 3164 RVA: 0x000495E0 File Offset: 0x000477E0
		public unsafe XmlSchemaSet _schemaSet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NativeFieldInfoPtr__schemaSet);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaSet>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NativeFieldInfoPtr__schemaSet), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000C5D RID: 3165 RVA: 0x00049608 File Offset: 0x00047808
		// (set) Token: 0x06000C5E RID: 3166 RVA: 0x0004963C File Offset: 0x0004783C
		public unsafe XmlSchemaElement _dsElement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NativeFieldInfoPtr__dsElement);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NativeFieldInfoPtr__dsElement), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000C5F RID: 3167 RVA: 0x00049664 File Offset: 0x00047864
		// (set) Token: 0x06000C60 RID: 3168 RVA: 0x00049698 File Offset: 0x00047898
		public unsafe DataSet _ds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NativeFieldInfoPtr__ds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataSet>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NativeFieldInfoPtr__ds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000C61 RID: 3169 RVA: 0x000496C0 File Offset: 0x000478C0
		// (set) Token: 0x06000C62 RID: 3170 RVA: 0x000496E9 File Offset: 0x000478E9
		public unsafe string _schemaName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NativeFieldInfoPtr__schemaName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NativeFieldInfoPtr__schemaName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000C63 RID: 3171 RVA: 0x00049710 File Offset: 0x00047910
		// (set) Token: 0x06000C64 RID: 3172 RVA: 0x00049744 File Offset: 0x00047944
		public unsafe ArrayList _columnExpressions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NativeFieldInfoPtr__columnExpressions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NativeFieldInfoPtr__columnExpressions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000C65 RID: 3173 RVA: 0x0004976C File Offset: 0x0004796C
		// (set) Token: 0x06000C66 RID: 3174 RVA: 0x000497A0 File Offset: 0x000479A0
		public unsafe Hashtable _constraintNodes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NativeFieldInfoPtr__constraintNodes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NativeFieldInfoPtr__constraintNodes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000C67 RID: 3175 RVA: 0x000497C8 File Offset: 0x000479C8
		// (set) Token: 0x06000C68 RID: 3176 RVA: 0x000497FC File Offset: 0x000479FC
		public unsafe ArrayList _refTables
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NativeFieldInfoPtr__refTables);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NativeFieldInfoPtr__refTables), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000C69 RID: 3177 RVA: 0x00049824 File Offset: 0x00047A24
		// (set) Token: 0x06000C6A RID: 3178 RVA: 0x00049858 File Offset: 0x00047A58
		public unsafe ArrayList _complexTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NativeFieldInfoPtr__complexTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NativeFieldInfoPtr__complexTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000C6B RID: 3179 RVA: 0x00049880 File Offset: 0x00047A80
		// (set) Token: 0x06000C6C RID: 3180 RVA: 0x000498B4 File Offset: 0x00047AB4
		public unsafe XmlSchemaObjectCollection _annotations
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NativeFieldInfoPtr__annotations);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NativeFieldInfoPtr__annotations), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000C6D RID: 3181 RVA: 0x000498DC File Offset: 0x00047ADC
		// (set) Token: 0x06000C6E RID: 3182 RVA: 0x00049910 File Offset: 0x00047B10
		public unsafe XmlSchemaObjectCollection _elements
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NativeFieldInfoPtr__elements);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NativeFieldInfoPtr__elements), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000C6F RID: 3183 RVA: 0x00049938 File Offset: 0x00047B38
		// (set) Token: 0x06000C70 RID: 3184 RVA: 0x0004996C File Offset: 0x00047B6C
		public unsafe Hashtable _attributes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NativeFieldInfoPtr__attributes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NativeFieldInfoPtr__attributes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000C71 RID: 3185 RVA: 0x00049994 File Offset: 0x00047B94
		// (set) Token: 0x06000C72 RID: 3186 RVA: 0x000499C8 File Offset: 0x00047BC8
		public unsafe Hashtable _elementsTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NativeFieldInfoPtr__elementsTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NativeFieldInfoPtr__elementsTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000C73 RID: 3187 RVA: 0x000499F0 File Offset: 0x00047BF0
		// (set) Token: 0x06000C74 RID: 3188 RVA: 0x00049A24 File Offset: 0x00047C24
		public unsafe Hashtable _attributeGroups
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NativeFieldInfoPtr__attributeGroups);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NativeFieldInfoPtr__attributeGroups), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000C75 RID: 3189 RVA: 0x00049A4C File Offset: 0x00047C4C
		// (set) Token: 0x06000C76 RID: 3190 RVA: 0x00049A80 File Offset: 0x00047C80
		public unsafe Hashtable _schemaTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NativeFieldInfoPtr__schemaTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NativeFieldInfoPtr__schemaTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000C77 RID: 3191 RVA: 0x00049AA8 File Offset: 0x00047CA8
		// (set) Token: 0x06000C78 RID: 3192 RVA: 0x00049ADC File Offset: 0x00047CDC
		public unsafe Hashtable _expressions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NativeFieldInfoPtr__expressions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NativeFieldInfoPtr__expressions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000C79 RID: 3193 RVA: 0x00049B04 File Offset: 0x00047D04
		// (set) Token: 0x06000C7A RID: 3194 RVA: 0x00049B38 File Offset: 0x00047D38
		public unsafe Dictionary<DataTable, List<DataTable>> _tableDictionary
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NativeFieldInfoPtr__tableDictionary);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<DataTable, List<DataTable>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NativeFieldInfoPtr__tableDictionary), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000C7B RID: 3195 RVA: 0x00049B60 File Offset: 0x00047D60
		// (set) Token: 0x06000C7C RID: 3196 RVA: 0x00049B94 File Offset: 0x00047D94
		public unsafe Hashtable _udSimpleTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NativeFieldInfoPtr__udSimpleTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NativeFieldInfoPtr__udSimpleTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000C7D RID: 3197 RVA: 0x00049BBC File Offset: 0x00047DBC
		// (set) Token: 0x06000C7E RID: 3198 RVA: 0x00049BF0 File Offset: 0x00047DF0
		public unsafe Hashtable _existingSimpleTypeMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NativeFieldInfoPtr__existingSimpleTypeMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NativeFieldInfoPtr__existingSimpleTypeMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000C7F RID: 3199 RVA: 0x00049C18 File Offset: 0x00047E18
		// (set) Token: 0x06000C80 RID: 3200 RVA: 0x00049C40 File Offset: 0x00047E40
		public unsafe bool _fromInference
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NativeFieldInfoPtr__fromInference);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NativeFieldInfoPtr__fromInference)) = value;
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000C81 RID: 3201 RVA: 0x00049C64 File Offset: 0x00047E64
		// (set) Token: 0x06000C82 RID: 3202 RVA: 0x00049C8F File Offset: 0x00047E8F
		public unsafe static Il2CppReferenceArray<XSDSchema.NameType> s_mapNameTypeXsd
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XSDSchema.NativeFieldInfoPtr_s_mapNameTypeXsd, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XSDSchema.NameType>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XSDSchema.NativeFieldInfoPtr_s_mapNameTypeXsd, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000A11 RID: 2577
		private static readonly IntPtr NativeFieldInfoPtr__schemaSet;

		// Token: 0x04000A12 RID: 2578
		private static readonly IntPtr NativeFieldInfoPtr__dsElement;

		// Token: 0x04000A13 RID: 2579
		private static readonly IntPtr NativeFieldInfoPtr__ds;

		// Token: 0x04000A14 RID: 2580
		private static readonly IntPtr NativeFieldInfoPtr__schemaName;

		// Token: 0x04000A15 RID: 2581
		private static readonly IntPtr NativeFieldInfoPtr__columnExpressions;

		// Token: 0x04000A16 RID: 2582
		private static readonly IntPtr NativeFieldInfoPtr__constraintNodes;

		// Token: 0x04000A17 RID: 2583
		private static readonly IntPtr NativeFieldInfoPtr__refTables;

		// Token: 0x04000A18 RID: 2584
		private static readonly IntPtr NativeFieldInfoPtr__complexTypes;

		// Token: 0x04000A19 RID: 2585
		private static readonly IntPtr NativeFieldInfoPtr__annotations;

		// Token: 0x04000A1A RID: 2586
		private static readonly IntPtr NativeFieldInfoPtr__elements;

		// Token: 0x04000A1B RID: 2587
		private static readonly IntPtr NativeFieldInfoPtr__attributes;

		// Token: 0x04000A1C RID: 2588
		private static readonly IntPtr NativeFieldInfoPtr__elementsTable;

		// Token: 0x04000A1D RID: 2589
		private static readonly IntPtr NativeFieldInfoPtr__attributeGroups;

		// Token: 0x04000A1E RID: 2590
		private static readonly IntPtr NativeFieldInfoPtr__schemaTypes;

		// Token: 0x04000A1F RID: 2591
		private static readonly IntPtr NativeFieldInfoPtr__expressions;

		// Token: 0x04000A20 RID: 2592
		private static readonly IntPtr NativeFieldInfoPtr__tableDictionary;

		// Token: 0x04000A21 RID: 2593
		private static readonly IntPtr NativeFieldInfoPtr__udSimpleTypes;

		// Token: 0x04000A22 RID: 2594
		private static readonly IntPtr NativeFieldInfoPtr__existingSimpleTypeMap;

		// Token: 0x04000A23 RID: 2595
		private static readonly IntPtr NativeFieldInfoPtr__fromInference;

		// Token: 0x04000A24 RID: 2596
		private static readonly IntPtr NativeFieldInfoPtr_s_mapNameTypeXsd;

		// Token: 0x04000A25 RID: 2597
		private static readonly IntPtr NativeMethodInfoPtr_get_FromInference_Internal_get_Boolean_0;

		// Token: 0x04000A26 RID: 2598
		private static readonly IntPtr NativeMethodInfoPtr_set_FromInference_Internal_set_Void_Boolean_0;

		// Token: 0x04000A27 RID: 2599
		private static readonly IntPtr NativeMethodInfoPtr_CollectElementsAnnotations_Private_Void_XmlSchema_0;

		// Token: 0x04000A28 RID: 2600
		private static readonly IntPtr NativeMethodInfoPtr_CollectElementsAnnotations_Private_Void_XmlSchema_ArrayList_0;

		// Token: 0x04000A29 RID: 2601
		private static readonly IntPtr NativeMethodInfoPtr_QualifiedName_Internal_Static_String_String_0;

		// Token: 0x04000A2A RID: 2602
		private static readonly IntPtr NativeMethodInfoPtr_SetProperties_Internal_Static_Void_Object_Il2CppReferenceArray_1_XmlAttribute_0;

		// Token: 0x04000A2B RID: 2603
		private static readonly IntPtr NativeMethodInfoPtr_SetExtProperties_Private_Static_Void_Object_Il2CppReferenceArray_1_XmlAttribute_0;

		// Token: 0x04000A2C RID: 2604
		private static readonly IntPtr NativeMethodInfoPtr_HandleColumnExpression_Private_Void_Object_Il2CppReferenceArray_1_XmlAttribute_0;

		// Token: 0x04000A2D RID: 2605
		private static readonly IntPtr NativeMethodInfoPtr_GetMsdataAttribute_Internal_Static_String_XmlSchemaAnnotated_String_0;

		// Token: 0x04000A2E RID: 2606
		private static readonly IntPtr NativeMethodInfoPtr_SetExtProperties_Private_Static_Void_Object_XmlAttributeCollection_0;

		// Token: 0x04000A2F RID: 2607
		private static readonly IntPtr NativeMethodInfoPtr_HandleRefTableProperties_Internal_Void_ArrayList_XmlSchemaElement_0;

		// Token: 0x04000A30 RID: 2608
		private static readonly IntPtr NativeMethodInfoPtr_HandleRelation_Internal_Void_XmlElement_Boolean_0;

		// Token: 0x04000A31 RID: 2609
		private static readonly IntPtr NativeMethodInfoPtr_HasAttributes_Private_Boolean_XmlSchemaObjectCollection_0;

		// Token: 0x04000A32 RID: 2610
		private static readonly IntPtr NativeMethodInfoPtr_IsDatasetParticle_Private_Boolean_XmlSchemaParticle_0;

		// Token: 0x04000A33 RID: 2611
		private static readonly IntPtr NativeMethodInfoPtr_DatasetElementCount_Private_Int32_XmlSchemaObjectCollection_0;

		// Token: 0x04000A34 RID: 2612
		private static readonly IntPtr NativeMethodInfoPtr_FindDatasetElement_Private_XmlSchemaElement_XmlSchemaObjectCollection_0;

		// Token: 0x04000A35 RID: 2613
		private static readonly IntPtr NativeMethodInfoPtr_LoadSchema_Public_Void_XmlSchemaSet_DataTable_0;

		// Token: 0x04000A36 RID: 2614
		private static readonly IntPtr NativeMethodInfoPtr_LoadSchema_Public_Void_XmlSchemaSet_DataSet_0;

		// Token: 0x04000A37 RID: 2615
		private static readonly IntPtr NativeMethodInfoPtr_HandleRelations_Private_Void_XmlSchemaAnnotation_Boolean_0;

		// Token: 0x04000A38 RID: 2616
		private static readonly IntPtr NativeMethodInfoPtr_GetParticleItems_Internal_XmlSchemaObjectCollection_XmlSchemaParticle_0;

		// Token: 0x04000A39 RID: 2617
		private static readonly IntPtr NativeMethodInfoPtr_HandleParticle_Internal_Void_XmlSchemaParticle_DataTable_ArrayList_Boolean_0;

		// Token: 0x04000A3A RID: 2618
		private static readonly IntPtr NativeMethodInfoPtr_HandleAttributes_Internal_Void_XmlSchemaObjectCollection_DataTable_Boolean_0;

		// Token: 0x04000A3B RID: 2619
		private static readonly IntPtr NativeMethodInfoPtr_HandleAttributeGroup_Private_Void_XmlSchemaAttributeGroup_DataTable_Boolean_0;

		// Token: 0x04000A3C RID: 2620
		private static readonly IntPtr NativeMethodInfoPtr_HandleComplexType_Internal_Void_XmlSchemaComplexType_DataTable_ArrayList_Boolean_0;

		// Token: 0x04000A3D RID: 2621
		private static readonly IntPtr NativeMethodInfoPtr_GetParticle_Internal_XmlSchemaParticle_XmlSchemaComplexType_0;

		// Token: 0x04000A3E RID: 2622
		private static readonly IntPtr NativeMethodInfoPtr_FindField_Internal_DataColumn_DataTable_String_0;

		// Token: 0x04000A3F RID: 2623
		private static readonly IntPtr NativeMethodInfoPtr_BuildKey_Internal_Il2CppReferenceArray_1_DataColumn_XmlSchemaIdentityConstraint_DataTable_0;

		// Token: 0x04000A40 RID: 2624
		private static readonly IntPtr NativeMethodInfoPtr_GetBooleanAttribute_Internal_Boolean_XmlSchemaAnnotated_String_Boolean_0;

		// Token: 0x04000A41 RID: 2625
		private static readonly IntPtr NativeMethodInfoPtr_GetStringAttribute_Internal_String_XmlSchemaAnnotated_String_String_0;

		// Token: 0x04000A42 RID: 2626
		private static readonly IntPtr NativeMethodInfoPtr_TranslateAcceptRejectRule_Internal_Static_AcceptRejectRule_String_0;

		// Token: 0x04000A43 RID: 2627
		private static readonly IntPtr NativeMethodInfoPtr_TranslateRule_Internal_Static_Rule_String_0;

		// Token: 0x04000A44 RID: 2628
		private static readonly IntPtr NativeMethodInfoPtr_HandleKeyref_Internal_Void_XmlSchemaKeyref_0;

		// Token: 0x04000A45 RID: 2629
		private static readonly IntPtr NativeMethodInfoPtr_HandleConstraint_Internal_Void_XmlSchemaIdentityConstraint_0;

		// Token: 0x04000A46 RID: 2630
		private static readonly IntPtr NativeMethodInfoPtr_InstantiateSimpleTable_Internal_DataTable_XmlSchemaElement_0;

		// Token: 0x04000A47 RID: 2631
		private static readonly IntPtr NativeMethodInfoPtr_GetInstanceName_Internal_String_XmlSchemaAnnotated_0;

		// Token: 0x04000A48 RID: 2632
		private static readonly IntPtr NativeMethodInfoPtr_InstantiateTable_Internal_DataTable_XmlSchemaElement_XmlSchemaComplexType_Boolean_0;

		// Token: 0x04000A49 RID: 2633
		private static readonly IntPtr NativeMethodInfoPtr_XsdtoClr_Public_Static_Type_String_0;

		// Token: 0x04000A4A RID: 2634
		private static readonly IntPtr NativeMethodInfoPtr_FindNameType_Private_Static_NameType_String_0;

		// Token: 0x04000A4B RID: 2635
		private static readonly IntPtr NativeMethodInfoPtr_ParseDataType_Private_Type_String_0;

		// Token: 0x04000A4C RID: 2636
		private static readonly IntPtr NativeMethodInfoPtr_IsXsdType_Internal_Static_Boolean_String_0;

		// Token: 0x04000A4D RID: 2637
		private static readonly IntPtr NativeMethodInfoPtr_FindTypeNode_Internal_XmlSchemaAnnotated_XmlSchemaAnnotated_0;

		// Token: 0x04000A4E RID: 2638
		private static readonly IntPtr NativeMethodInfoPtr_HandleSimpleTypeSimpleContentColumn_Internal_Void_XmlSchemaSimpleType_String_DataTable_Boolean_Il2CppReferenceArray_1_XmlAttribute_Boolean_0;

		// Token: 0x04000A4F RID: 2639
		private static readonly IntPtr NativeMethodInfoPtr_HandleSimpleContentColumn_Internal_Void_String_DataTable_Boolean_Il2CppReferenceArray_1_XmlAttribute_Boolean_0;

		// Token: 0x04000A50 RID: 2640
		private static readonly IntPtr NativeMethodInfoPtr_HandleAttributeColumn_Internal_Void_XmlSchemaAttribute_DataTable_Boolean_0;

		// Token: 0x04000A51 RID: 2641
		private static readonly IntPtr NativeMethodInfoPtr_HandleElementColumn_Internal_Void_XmlSchemaElement_DataTable_Boolean_0;

		// Token: 0x04000A52 RID: 2642
		private static readonly IntPtr NativeMethodInfoPtr_HandleDataSet_Internal_Void_XmlSchemaElement_Boolean_0;

		// Token: 0x04000A53 RID: 2643
		private static readonly IntPtr NativeMethodInfoPtr_AddTablesToList_Private_Void_List_1_DataTable_DataTable_0;

		// Token: 0x04000A54 RID: 2644
		private static readonly IntPtr NativeMethodInfoPtr_GetPrefix_Private_String_String_0;

		// Token: 0x04000A55 RID: 2645
		private static readonly IntPtr NativeMethodInfoPtr_GetNamespaceFromPrefix_Private_String_String_0;

		// Token: 0x04000A56 RID: 2646
		private static readonly IntPtr NativeMethodInfoPtr_GetTableNamespace_Private_String_XmlSchemaIdentityConstraint_0;

		// Token: 0x04000A57 RID: 2647
		private static readonly IntPtr NativeMethodInfoPtr_GetTableName_Private_String_XmlSchemaIdentityConstraint_0;

		// Token: 0x04000A58 RID: 2648
		private static readonly IntPtr NativeMethodInfoPtr_IsTable_Internal_Boolean_XmlSchemaElement_0;

		// Token: 0x04000A59 RID: 2649
		private static readonly IntPtr NativeMethodInfoPtr_HandleTable_Internal_DataTable_XmlSchemaElement_0;

		// Token: 0x04000A5A RID: 2650
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000098 RID: 152
		public sealed class NameType : Object
		{
			// Token: 0x06000C83 RID: 3203 RVA: 0x00049CA4 File Offset: 0x00047EA4
			[CallerCount(45)]
			[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NameType(string n, Type t)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XSDSchema.NameType>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(n);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NameType.NativeMethodInfoPtr__ctor_Public_Void_String_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000C84 RID: 3204 RVA: 0x00049D20 File Offset: 0x00047F20
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 699053, XrefRangeEnd = 699057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int CompareTo(Object obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XSDSchema.NameType.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000C85 RID: 3205 RVA: 0x00049D88 File Offset: 0x00047F88
			// Note: this type is marked as 'beforefieldinit'.
			static NameType()
			{
				Il2CppClassPointerStore<XSDSchema.NameType>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XSDSchema>.NativeClassPtr, "NameType");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XSDSchema.NameType>.NativeClassPtr);
				XSDSchema.NameType.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XSDSchema.NameType>.NativeClassPtr, "name");
				XSDSchema.NameType.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XSDSchema.NameType>.NativeClassPtr, "type");
				XSDSchema.NameType.NativeMethodInfoPtr__ctor_Public_Void_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema.NameType>.NativeClassPtr, 100665215);
				XSDSchema.NameType.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XSDSchema.NameType>.NativeClassPtr, 100665216);
			}

			// Token: 0x06000C86 RID: 3206 RVA: 0x000022B0 File Offset: 0x000004B0
			public NameType(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000314 RID: 788
			// (get) Token: 0x06000C87 RID: 3207 RVA: 0x00049E04 File Offset: 0x00048004
			// (set) Token: 0x06000C88 RID: 3208 RVA: 0x00049E2D File Offset: 0x0004802D
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NameType.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NameType.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000315 RID: 789
			// (get) Token: 0x06000C89 RID: 3209 RVA: 0x00049E54 File Offset: 0x00048054
			// (set) Token: 0x06000C8A RID: 3210 RVA: 0x00049E88 File Offset: 0x00048088
			public unsafe Type type
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NameType.NativeFieldInfoPtr_type);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XSDSchema.NameType.NativeFieldInfoPtr_type), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000A5B RID: 2651
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x04000A5C RID: 2652
			private static readonly IntPtr NativeFieldInfoPtr_type;

			// Token: 0x04000A5D RID: 2653
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Type_0;

			// Token: 0x04000A5E RID: 2654
			private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0;
		}
	}
}
