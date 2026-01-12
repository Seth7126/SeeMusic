using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Xml;

namespace Il2CppSystem.Data
{
	// Token: 0x02000092 RID: 146
	public sealed class XDRSchema : XMLSchema
	{
		// Token: 0x06000BDA RID: 3034 RVA: 0x00045E20 File Offset: 0x00044020
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 698052, RefRangeEnd = 698053, XrefRangeStart = 698044, XrefRangeEnd = 698052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XDRSchema(DataSet ds, bool fInline)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XDRSchema>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ds);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fInline;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XDRSchema.NativeMethodInfoPtr__ctor_Internal_Void_DataSet_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BDB RID: 3035 RVA: 0x00045E98 File Offset: 0x00044098
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 698216, RefRangeEnd = 698217, XrefRangeStart = 698053, XrefRangeEnd = 698216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadSchema(XmlElement schemaRoot, DataSet ds)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schemaRoot);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ds);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XDRSchema.NativeMethodInfoPtr_LoadSchema_Internal_Void_XmlElement_DataSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BDC RID: 3036 RVA: 0x00045F0C File Offset: 0x0004410C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 698229, RefRangeEnd = 698231, XrefRangeStart = 698217, XrefRangeEnd = 698229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlElement FindTypeNode(XmlElement node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XDRSchema.NativeMethodInfoPtr_FindTypeNode_Internal_XmlElement_XmlElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlElement>(intPtr3) : null;
			}
		}

		// Token: 0x06000BDD RID: 3037 RVA: 0x00045F7C File Offset: 0x0004417C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 698231, XrefRangeEnd = 698250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsTextOnlyContent(XmlElement node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XDRSchema.NativeMethodInfoPtr_IsTextOnlyContent_Internal_Boolean_XmlElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000BDE RID: 3038 RVA: 0x00045FE4 File Offset: 0x000441E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 698288, RefRangeEnd = 698289, XrefRangeStart = 698250, XrefRangeEnd = 698288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsXDRField(XmlElement node, XmlElement typeNode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeNode);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XDRSchema.NativeMethodInfoPtr_IsXDRField_Internal_Boolean_XmlElement_XmlElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x00046064 File Offset: 0x00044264
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 698306, RefRangeEnd = 698307, XrefRangeStart = 698289, XrefRangeEnd = 698306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataTable HandleTable(XmlElement node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XDRSchema.NativeMethodInfoPtr_HandleTable_Internal_DataTable_XmlElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr3) : null;
			}
		}

		// Token: 0x06000BE0 RID: 3040 RVA: 0x000460D4 File Offset: 0x000442D4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 698315, RefRangeEnd = 698317, XrefRangeStart = 698307, XrefRangeEnd = 698315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XDRSchema.NameType FindNameType(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XDRSchema.NativeMethodInfoPtr_FindNameType_Private_Static_NameType_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XDRSchema.NameType>(intPtr3) : null;
			}
		}

		// Token: 0x06000BE1 RID: 3041 RVA: 0x00046134 File Offset: 0x00044334
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 698317, XrefRangeEnd = 698326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Type ParseDataType(string dt, string dtValues)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(dt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(dtValues);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XDRSchema.NativeMethodInfoPtr_ParseDataType_Private_Type_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x06000BE2 RID: 3042 RVA: 0x000461BC File Offset: 0x000443BC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 698342, RefRangeEnd = 698345, XrefRangeStart = 698326, XrefRangeEnd = 698342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetInstanceName(XmlElement node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XDRSchema.NativeMethodInfoPtr_GetInstanceName_Internal_String_XmlElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000BE3 RID: 3043 RVA: 0x00046220 File Offset: 0x00044420
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 698486, RefRangeEnd = 698489, XrefRangeStart = 698345, XrefRangeEnd = 698486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleColumn(XmlElement node, DataTable table)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(table);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XDRSchema.NativeMethodInfoPtr_HandleColumn_Internal_Void_XmlElement_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BE4 RID: 3044 RVA: 0x00046294 File Offset: 0x00044494
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 698489, XrefRangeEnd = 698490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetMinMax(XmlElement elNode, ref int minOccurs, ref int maxOccurs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elNode);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &minOccurs;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &maxOccurs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XDRSchema.NativeMethodInfoPtr_GetMinMax_Internal_Void_XmlElement_byref_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BE5 RID: 3045 RVA: 0x00046318 File Offset: 0x00044518
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 698520, RefRangeEnd = 698527, XrefRangeStart = 698490, XrefRangeEnd = 698520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetMinMax(XmlElement elNode, bool isAttribute, ref int minOccurs, ref int maxOccurs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elNode);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isAttribute;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &minOccurs;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &maxOccurs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XDRSchema.NativeMethodInfoPtr_GetMinMax_Internal_Void_XmlElement_Boolean_byref_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x000463AC File Offset: 0x000445AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 698546, RefRangeEnd = 698547, XrefRangeStart = 698527, XrefRangeEnd = 698546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleTypeNode(XmlElement typeNode, DataTable table, ArrayList tableChildren)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeNode);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(table);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tableChildren);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XDRSchema.NativeMethodInfoPtr_HandleTypeNode_Internal_Void_XmlElement_DataTable_ArrayList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BE7 RID: 3047 RVA: 0x00046438 File Offset: 0x00044638
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 698604, RefRangeEnd = 698605, XrefRangeStart = 698547, XrefRangeEnd = 698604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataTable InstantiateTable(DataSet dataSet, XmlElement node, XmlElement typeNode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dataSet);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(node);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeNode);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XDRSchema.NativeMethodInfoPtr_InstantiateTable_Internal_DataTable_DataSet_XmlElement_XmlElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr3) : null;
		}

		// Token: 0x06000BE8 RID: 3048 RVA: 0x000464D8 File Offset: 0x000446D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 698630, RefRangeEnd = 698631, XrefRangeStart = 698605, XrefRangeEnd = 698630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataTable InstantiateSimpleTable(DataSet dataSet, XmlElement node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dataSet);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(node);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XDRSchema.NativeMethodInfoPtr_InstantiateSimpleTable_Internal_DataTable_DataSet_XmlElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr3) : null;
		}

		// Token: 0x06000BE9 RID: 3049 RVA: 0x00046560 File Offset: 0x00044760
		// Note: this type is marked as 'beforefieldinit'.
		static XDRSchema()
		{
			Il2CppClassPointerStore<XDRSchema>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "XDRSchema");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XDRSchema>.NativeClassPtr);
			XDRSchema.NativeFieldInfoPtr__schemaName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XDRSchema>.NativeClassPtr, "_schemaName");
			XDRSchema.NativeFieldInfoPtr__schemaUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XDRSchema>.NativeClassPtr, "_schemaUri");
			XDRSchema.NativeFieldInfoPtr__schemaRoot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XDRSchema>.NativeClassPtr, "_schemaRoot");
			XDRSchema.NativeFieldInfoPtr__ds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XDRSchema>.NativeClassPtr, "_ds");
			XDRSchema.NativeFieldInfoPtr_s_colonArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XDRSchema>.NativeClassPtr, "s_colonArray");
			XDRSchema.NativeFieldInfoPtr_s_mapNameTypeXdr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XDRSchema>.NativeClassPtr, "s_mapNameTypeXdr");
			XDRSchema.NativeFieldInfoPtr_s_enumerationNameType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XDRSchema>.NativeClassPtr, "s_enumerationNameType");
			XDRSchema.NativeMethodInfoPtr__ctor_Internal_Void_DataSet_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XDRSchema>.NativeClassPtr, 100665124);
			XDRSchema.NativeMethodInfoPtr_LoadSchema_Internal_Void_XmlElement_DataSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XDRSchema>.NativeClassPtr, 100665125);
			XDRSchema.NativeMethodInfoPtr_FindTypeNode_Internal_XmlElement_XmlElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XDRSchema>.NativeClassPtr, 100665126);
			XDRSchema.NativeMethodInfoPtr_IsTextOnlyContent_Internal_Boolean_XmlElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XDRSchema>.NativeClassPtr, 100665127);
			XDRSchema.NativeMethodInfoPtr_IsXDRField_Internal_Boolean_XmlElement_XmlElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XDRSchema>.NativeClassPtr, 100665128);
			XDRSchema.NativeMethodInfoPtr_HandleTable_Internal_DataTable_XmlElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XDRSchema>.NativeClassPtr, 100665129);
			XDRSchema.NativeMethodInfoPtr_FindNameType_Private_Static_NameType_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XDRSchema>.NativeClassPtr, 100665130);
			XDRSchema.NativeMethodInfoPtr_ParseDataType_Private_Type_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XDRSchema>.NativeClassPtr, 100665131);
			XDRSchema.NativeMethodInfoPtr_GetInstanceName_Internal_String_XmlElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XDRSchema>.NativeClassPtr, 100665132);
			XDRSchema.NativeMethodInfoPtr_HandleColumn_Internal_Void_XmlElement_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XDRSchema>.NativeClassPtr, 100665133);
			XDRSchema.NativeMethodInfoPtr_GetMinMax_Internal_Void_XmlElement_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XDRSchema>.NativeClassPtr, 100665134);
			XDRSchema.NativeMethodInfoPtr_GetMinMax_Internal_Void_XmlElement_Boolean_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XDRSchema>.NativeClassPtr, 100665135);
			XDRSchema.NativeMethodInfoPtr_HandleTypeNode_Internal_Void_XmlElement_DataTable_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XDRSchema>.NativeClassPtr, 100665136);
			XDRSchema.NativeMethodInfoPtr_InstantiateTable_Internal_DataTable_DataSet_XmlElement_XmlElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XDRSchema>.NativeClassPtr, 100665137);
			XDRSchema.NativeMethodInfoPtr_InstantiateSimpleTable_Internal_DataTable_DataSet_XmlElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XDRSchema>.NativeClassPtr, 100665138);
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x00046748 File Offset: 0x00044948
		public XDRSchema(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000BEB RID: 3051 RVA: 0x00046754 File Offset: 0x00044954
		// (set) Token: 0x06000BEC RID: 3052 RVA: 0x0004677D File Offset: 0x0004497D
		public unsafe string _schemaName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XDRSchema.NativeFieldInfoPtr__schemaName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XDRSchema.NativeFieldInfoPtr__schemaName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06000BED RID: 3053 RVA: 0x000467A4 File Offset: 0x000449A4
		// (set) Token: 0x06000BEE RID: 3054 RVA: 0x000467CD File Offset: 0x000449CD
		public unsafe string _schemaUri
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XDRSchema.NativeFieldInfoPtr__schemaUri);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XDRSchema.NativeFieldInfoPtr__schemaUri), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000BEF RID: 3055 RVA: 0x000467F4 File Offset: 0x000449F4
		// (set) Token: 0x06000BF0 RID: 3056 RVA: 0x00046828 File Offset: 0x00044A28
		public unsafe XmlElement _schemaRoot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XDRSchema.NativeFieldInfoPtr__schemaRoot);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XDRSchema.NativeFieldInfoPtr__schemaRoot), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000BF1 RID: 3057 RVA: 0x00046850 File Offset: 0x00044A50
		// (set) Token: 0x06000BF2 RID: 3058 RVA: 0x00046884 File Offset: 0x00044A84
		public unsafe DataSet _ds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XDRSchema.NativeFieldInfoPtr__ds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataSet>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XDRSchema.NativeFieldInfoPtr__ds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000BF3 RID: 3059 RVA: 0x000468AC File Offset: 0x00044AAC
		// (set) Token: 0x06000BF4 RID: 3060 RVA: 0x000468D7 File Offset: 0x00044AD7
		public unsafe static Il2CppStructArray<char> s_colonArray
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XDRSchema.NativeFieldInfoPtr_s_colonArray, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XDRSchema.NativeFieldInfoPtr_s_colonArray, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000BF5 RID: 3061 RVA: 0x000468EC File Offset: 0x00044AEC
		// (set) Token: 0x06000BF6 RID: 3062 RVA: 0x00046917 File Offset: 0x00044B17
		public unsafe static Il2CppReferenceArray<XDRSchema.NameType> s_mapNameTypeXdr
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XDRSchema.NativeFieldInfoPtr_s_mapNameTypeXdr, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XDRSchema.NameType>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XDRSchema.NativeFieldInfoPtr_s_mapNameTypeXdr, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000BF7 RID: 3063 RVA: 0x0004692C File Offset: 0x00044B2C
		// (set) Token: 0x06000BF8 RID: 3064 RVA: 0x00046957 File Offset: 0x00044B57
		public unsafe static XDRSchema.NameType s_enumerationNameType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XDRSchema.NativeFieldInfoPtr_s_enumerationNameType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XDRSchema.NameType>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XDRSchema.NativeFieldInfoPtr_s_enumerationNameType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040009E0 RID: 2528
		private static readonly IntPtr NativeFieldInfoPtr__schemaName;

		// Token: 0x040009E1 RID: 2529
		private static readonly IntPtr NativeFieldInfoPtr__schemaUri;

		// Token: 0x040009E2 RID: 2530
		private static readonly IntPtr NativeFieldInfoPtr__schemaRoot;

		// Token: 0x040009E3 RID: 2531
		private static readonly IntPtr NativeFieldInfoPtr__ds;

		// Token: 0x040009E4 RID: 2532
		private static readonly IntPtr NativeFieldInfoPtr_s_colonArray;

		// Token: 0x040009E5 RID: 2533
		private static readonly IntPtr NativeFieldInfoPtr_s_mapNameTypeXdr;

		// Token: 0x040009E6 RID: 2534
		private static readonly IntPtr NativeFieldInfoPtr_s_enumerationNameType;

		// Token: 0x040009E7 RID: 2535
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_DataSet_Boolean_0;

		// Token: 0x040009E8 RID: 2536
		private static readonly IntPtr NativeMethodInfoPtr_LoadSchema_Internal_Void_XmlElement_DataSet_0;

		// Token: 0x040009E9 RID: 2537
		private static readonly IntPtr NativeMethodInfoPtr_FindTypeNode_Internal_XmlElement_XmlElement_0;

		// Token: 0x040009EA RID: 2538
		private static readonly IntPtr NativeMethodInfoPtr_IsTextOnlyContent_Internal_Boolean_XmlElement_0;

		// Token: 0x040009EB RID: 2539
		private static readonly IntPtr NativeMethodInfoPtr_IsXDRField_Internal_Boolean_XmlElement_XmlElement_0;

		// Token: 0x040009EC RID: 2540
		private static readonly IntPtr NativeMethodInfoPtr_HandleTable_Internal_DataTable_XmlElement_0;

		// Token: 0x040009ED RID: 2541
		private static readonly IntPtr NativeMethodInfoPtr_FindNameType_Private_Static_NameType_String_0;

		// Token: 0x040009EE RID: 2542
		private static readonly IntPtr NativeMethodInfoPtr_ParseDataType_Private_Type_String_String_0;

		// Token: 0x040009EF RID: 2543
		private static readonly IntPtr NativeMethodInfoPtr_GetInstanceName_Internal_String_XmlElement_0;

		// Token: 0x040009F0 RID: 2544
		private static readonly IntPtr NativeMethodInfoPtr_HandleColumn_Internal_Void_XmlElement_DataTable_0;

		// Token: 0x040009F1 RID: 2545
		private static readonly IntPtr NativeMethodInfoPtr_GetMinMax_Internal_Void_XmlElement_byref_Int32_byref_Int32_0;

		// Token: 0x040009F2 RID: 2546
		private static readonly IntPtr NativeMethodInfoPtr_GetMinMax_Internal_Void_XmlElement_Boolean_byref_Int32_byref_Int32_0;

		// Token: 0x040009F3 RID: 2547
		private static readonly IntPtr NativeMethodInfoPtr_HandleTypeNode_Internal_Void_XmlElement_DataTable_ArrayList_0;

		// Token: 0x040009F4 RID: 2548
		private static readonly IntPtr NativeMethodInfoPtr_InstantiateTable_Internal_DataTable_DataSet_XmlElement_XmlElement_0;

		// Token: 0x040009F5 RID: 2549
		private static readonly IntPtr NativeMethodInfoPtr_InstantiateSimpleTable_Internal_DataTable_DataSet_XmlElement_0;

		// Token: 0x02000093 RID: 147
		public sealed class NameType : Object
		{
			// Token: 0x06000BF9 RID: 3065 RVA: 0x0004696C File Offset: 0x00044B6C
			[CallerCount(45)]
			[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NameType(string n, Type t)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XDRSchema.NameType>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(n);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XDRSchema.NameType.NativeMethodInfoPtr__ctor_Public_Void_String_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000BFA RID: 3066 RVA: 0x000469E8 File Offset: 0x00044BE8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 698040, XrefRangeEnd = 698044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int CompareTo(Object obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XDRSchema.NameType.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000BFB RID: 3067 RVA: 0x00046A50 File Offset: 0x00044C50
			// Note: this type is marked as 'beforefieldinit'.
			static NameType()
			{
				Il2CppClassPointerStore<XDRSchema.NameType>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XDRSchema>.NativeClassPtr, "NameType");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XDRSchema.NameType>.NativeClassPtr);
				XDRSchema.NameType.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XDRSchema.NameType>.NativeClassPtr, "name");
				XDRSchema.NameType.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XDRSchema.NameType>.NativeClassPtr, "type");
				XDRSchema.NameType.NativeMethodInfoPtr__ctor_Public_Void_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XDRSchema.NameType>.NativeClassPtr, 100665140);
				XDRSchema.NameType.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XDRSchema.NameType>.NativeClassPtr, 100665141);
			}

			// Token: 0x06000BFC RID: 3068 RVA: 0x000022B0 File Offset: 0x000004B0
			public NameType(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002F8 RID: 760
			// (get) Token: 0x06000BFD RID: 3069 RVA: 0x00046ACC File Offset: 0x00044CCC
			// (set) Token: 0x06000BFE RID: 3070 RVA: 0x00046AF5 File Offset: 0x00044CF5
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XDRSchema.NameType.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XDRSchema.NameType.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170002F9 RID: 761
			// (get) Token: 0x06000BFF RID: 3071 RVA: 0x00046B1C File Offset: 0x00044D1C
			// (set) Token: 0x06000C00 RID: 3072 RVA: 0x00046B50 File Offset: 0x00044D50
			public unsafe Type type
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XDRSchema.NameType.NativeFieldInfoPtr_type);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XDRSchema.NameType.NativeFieldInfoPtr_type), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040009F6 RID: 2550
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x040009F7 RID: 2551
			private static readonly IntPtr NativeFieldInfoPtr_type;

			// Token: 0x040009F8 RID: 2552
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Type_0;

			// Token: 0x040009F9 RID: 2553
			private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0;
		}
	}
}
