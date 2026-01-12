using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x020001D5 RID: 469
	public sealed class SchemaAttDef : SchemaDeclBase
	{
		// Token: 0x06002230 RID: 8752 RVA: 0x000BAC3C File Offset: 0x000B8E3C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 531942, RefRangeEnd = 531945, XrefRangeStart = 531941, XrefRangeEnd = 531942, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SchemaAttDef(XmlQualifiedName name, string prefix)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaAttDef.NativeMethodInfoPtr__ctor_Public_Void_XmlQualifiedName_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002231 RID: 8753 RVA: 0x000BACB8 File Offset: 0x000B8EB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 531946, RefRangeEnd = 531947, XrefRangeStart = 531945, XrefRangeEnd = 531946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SchemaAttDef(XmlQualifiedName name)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaAttDef.NativeMethodInfoPtr__ctor_Public_Void_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002232 RID: 8754 RVA: 0x000BAD1C File Offset: 0x000B8F1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 531947, XrefRangeEnd = 531948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SchemaAttDef()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaAttDef.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000B4A RID: 2890
		// (get) Token: 0x06002233 RID: 8755 RVA: 0x000BAD68 File Offset: 0x000B8F68
		public unsafe string System.Xml.IDtdAttributeInfo.Prefix
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 531948, XrefRangeEnd = 531949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaAttDef.NativeMethodInfoPtr_System_Xml_IDtdAttributeInfo_get_Prefix_Private_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000B4B RID: 2891
		// (get) Token: 0x06002234 RID: 8756 RVA: 0x000BADB4 File Offset: 0x000B8FB4
		public unsafe string System.Xml.IDtdAttributeInfo.LocalName
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 531949, RefRangeEnd = 531952, XrefRangeStart = 531949, XrefRangeEnd = 531949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaAttDef.NativeMethodInfoPtr_System_Xml_IDtdAttributeInfo_get_LocalName_Private_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000B4C RID: 2892
		// (get) Token: 0x06002235 RID: 8757 RVA: 0x000BAE00 File Offset: 0x000B9000
		public unsafe int System.Xml.IDtdAttributeInfo.LineNumber
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaAttDef.NativeMethodInfoPtr_System_Xml_IDtdAttributeInfo_get_LineNumber_Private_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000B4D RID: 2893
		// (get) Token: 0x06002236 RID: 8758 RVA: 0x000BAE50 File Offset: 0x000B9050
		public unsafe int System.Xml.IDtdAttributeInfo.LinePosition
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaAttDef.NativeMethodInfoPtr_System_Xml_IDtdAttributeInfo_get_LinePosition_Private_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000B4E RID: 2894
		// (get) Token: 0x06002237 RID: 8759 RVA: 0x000BAEA0 File Offset: 0x000B90A0
		public unsafe bool System.Xml.IDtdAttributeInfo.IsNonCDataType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaAttDef.NativeMethodInfoPtr_System_Xml_IDtdAttributeInfo_get_IsNonCDataType_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000B4F RID: 2895
		// (get) Token: 0x06002238 RID: 8760 RVA: 0x000BAEF0 File Offset: 0x000B90F0
		public unsafe bool System.Xml.IDtdAttributeInfo.IsDeclaredInExternal
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaAttDef.NativeMethodInfoPtr_System_Xml_IDtdAttributeInfo_get_IsDeclaredInExternal_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000B50 RID: 2896
		// (get) Token: 0x06002239 RID: 8761 RVA: 0x000BAF40 File Offset: 0x000B9140
		public unsafe bool System.Xml.IDtdAttributeInfo.IsXmlAttribute
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaAttDef.NativeMethodInfoPtr_System_Xml_IDtdAttributeInfo_get_IsXmlAttribute_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000B51 RID: 2897
		// (get) Token: 0x0600223A RID: 8762 RVA: 0x000BAF90 File Offset: 0x000B9190
		public unsafe string System.Xml.IDtdDefaultAttributeInfo.DefaultValueExpanded
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 531952, XrefRangeEnd = 531954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaAttDef.NativeMethodInfoPtr_System_Xml_IDtdDefaultAttributeInfo_get_DefaultValueExpanded_Private_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000B52 RID: 2898
		// (get) Token: 0x0600223B RID: 8763 RVA: 0x000BAFDC File Offset: 0x000B91DC
		public unsafe Object System.Xml.IDtdDefaultAttributeInfo.DefaultValueTyped
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaAttDef.NativeMethodInfoPtr_System_Xml_IDtdDefaultAttributeInfo_get_DefaultValueTyped_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x17000B53 RID: 2899
		// (get) Token: 0x0600223C RID: 8764 RVA: 0x000BB034 File Offset: 0x000B9234
		public unsafe int System.Xml.IDtdDefaultAttributeInfo.ValueLineNumber
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 498374, RefRangeEnd = 498375, XrefRangeStart = 498374, XrefRangeEnd = 498375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaAttDef.NativeMethodInfoPtr_System_Xml_IDtdDefaultAttributeInfo_get_ValueLineNumber_Private_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000B54 RID: 2900
		// (get) Token: 0x0600223D RID: 8765 RVA: 0x000BB084 File Offset: 0x000B9284
		public unsafe int System.Xml.IDtdDefaultAttributeInfo.ValueLinePosition
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 498375, RefRangeEnd = 498376, XrefRangeStart = 498375, XrefRangeEnd = 498376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaAttDef.NativeMethodInfoPtr_System_Xml_IDtdDefaultAttributeInfo_get_ValueLinePosition_Private_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000B55 RID: 2901
		// (get) Token: 0x0600223E RID: 8766 RVA: 0x000BB0D4 File Offset: 0x000B92D4
		// (set) Token: 0x0600223F RID: 8767 RVA: 0x000BB124 File Offset: 0x000B9324
		public unsafe int LinePosition
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaAttDef.NativeMethodInfoPtr_get_LinePosition_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaAttDef.NativeMethodInfoPtr_set_LinePosition_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B56 RID: 2902
		// (get) Token: 0x06002240 RID: 8768 RVA: 0x000BB178 File Offset: 0x000B9378
		// (set) Token: 0x06002241 RID: 8769 RVA: 0x000BB1C8 File Offset: 0x000B93C8
		public unsafe int LineNumber
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaAttDef.NativeMethodInfoPtr_get_LineNumber_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 521105, RefRangeEnd = 521116, XrefRangeStart = 521105, XrefRangeEnd = 521116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaAttDef.NativeMethodInfoPtr_set_LineNumber_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B57 RID: 2903
		// (get) Token: 0x06002242 RID: 8770 RVA: 0x000BB21C File Offset: 0x000B941C
		// (set) Token: 0x06002243 RID: 8771 RVA: 0x000BB26C File Offset: 0x000B946C
		public unsafe int ValueLinePosition
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 498375, RefRangeEnd = 498376, XrefRangeStart = 498375, XrefRangeEnd = 498376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaAttDef.NativeMethodInfoPtr_get_ValueLinePosition_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaAttDef.NativeMethodInfoPtr_set_ValueLinePosition_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B58 RID: 2904
		// (get) Token: 0x06002244 RID: 8772 RVA: 0x000BB2C0 File Offset: 0x000B94C0
		// (set) Token: 0x06002245 RID: 8773 RVA: 0x000BB310 File Offset: 0x000B9510
		public unsafe int ValueLineNumber
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 498374, RefRangeEnd = 498375, XrefRangeStart = 498374, XrefRangeEnd = 498375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaAttDef.NativeMethodInfoPtr_get_ValueLineNumber_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaAttDef.NativeMethodInfoPtr_set_ValueLineNumber_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B59 RID: 2905
		// (get) Token: 0x06002246 RID: 8774 RVA: 0x000BB364 File Offset: 0x000B9564
		// (set) Token: 0x06002247 RID: 8775 RVA: 0x000BB3B0 File Offset: 0x000B95B0
		public unsafe string DefaultValueExpanded
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 531956, RefRangeEnd = 531959, XrefRangeStart = 531954, XrefRangeEnd = 531956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaAttDef.NativeMethodInfoPtr_get_DefaultValueExpanded_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaAttDef.NativeMethodInfoPtr_set_DefaultValueExpanded_Internal_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B5A RID: 2906
		// (get) Token: 0x06002248 RID: 8776 RVA: 0x000BB40C File Offset: 0x000B960C
		// (set) Token: 0x06002249 RID: 8777 RVA: 0x000BB45C File Offset: 0x000B965C
		public unsafe XmlTokenizedType TokenizedType
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 531960, RefRangeEnd = 531962, XrefRangeStart = 531959, XrefRangeEnd = 531960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaAttDef.NativeMethodInfoPtr_get_TokenizedType_Internal_get_XmlTokenizedType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 531964, RefRangeEnd = 531965, XrefRangeStart = 531962, XrefRangeEnd = 531964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaAttDef.NativeMethodInfoPtr_set_TokenizedType_Internal_set_Void_XmlTokenizedType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B5B RID: 2907
		// (get) Token: 0x0600224A RID: 8778 RVA: 0x000BB4B0 File Offset: 0x000B96B0
		// (set) Token: 0x0600224B RID: 8779 RVA: 0x000BB500 File Offset: 0x000B9700
		public unsafe SchemaAttDef.Reserve Reserved
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaAttDef.NativeMethodInfoPtr_get_Reserved_Internal_get_Reserve_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaAttDef.NativeMethodInfoPtr_set_Reserved_Internal_set_Void_Reserve_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B5C RID: 2908
		// (get) Token: 0x0600224C RID: 8780 RVA: 0x000BB554 File Offset: 0x000B9754
		public unsafe bool DefaultValueChecked
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaAttDef.NativeMethodInfoPtr_get_DefaultValueChecked_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000B5D RID: 2909
		// (get) Token: 0x0600224D RID: 8781 RVA: 0x000BB5A4 File Offset: 0x000B97A4
		// (set) Token: 0x0600224E RID: 8782 RVA: 0x000BB5FC File Offset: 0x000B97FC
		public unsafe XmlSchemaAttribute SchemaAttribute
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaAttDef.NativeMethodInfoPtr_get_SchemaAttribute_Internal_get_XmlSchemaAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaAttribute>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaAttDef.NativeMethodInfoPtr_set_SchemaAttribute_Internal_set_Void_XmlSchemaAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600224F RID: 8783 RVA: 0x000BB658 File Offset: 0x000B9858
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 531979, RefRangeEnd = 531981, XrefRangeStart = 531965, XrefRangeEnd = 531979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckXmlSpace(IValidationEventHandling validationEventHandling)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(validationEventHandling);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaAttDef.NativeMethodInfoPtr_CheckXmlSpace_Internal_Void_IValidationEventHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002250 RID: 8784 RVA: 0x000BB6B4 File Offset: 0x000B98B4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 531984, RefRangeEnd = 531988, XrefRangeStart = 531981, XrefRangeEnd = 531984, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SchemaAttDef Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaAttDef.NativeMethodInfoPtr_Clone_Internal_SchemaAttDef_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SchemaAttDef>(intPtr3) : null;
		}

		// Token: 0x06002251 RID: 8785 RVA: 0x000BB70C File Offset: 0x000B990C
		// Note: this type is marked as 'beforefieldinit'.
		static SchemaAttDef()
		{
			Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "SchemaAttDef");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr);
			SchemaAttDef.NativeFieldInfoPtr_defExpanded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, "defExpanded");
			SchemaAttDef.NativeFieldInfoPtr_lineNum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, "lineNum");
			SchemaAttDef.NativeFieldInfoPtr_linePos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, "linePos");
			SchemaAttDef.NativeFieldInfoPtr_valueLineNum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, "valueLineNum");
			SchemaAttDef.NativeFieldInfoPtr_valueLinePos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, "valueLinePos");
			SchemaAttDef.NativeFieldInfoPtr_reserved = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, "reserved");
			SchemaAttDef.NativeFieldInfoPtr_defaultValueChecked = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, "defaultValueChecked");
			SchemaAttDef.NativeFieldInfoPtr_schemaAttribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, "schemaAttribute");
			SchemaAttDef.NativeFieldInfoPtr_Empty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, "Empty");
			SchemaAttDef.NativeMethodInfoPtr__ctor_Public_Void_XmlQualifiedName_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, 100667943);
			SchemaAttDef.NativeMethodInfoPtr__ctor_Public_Void_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, 100667944);
			SchemaAttDef.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, 100667945);
			SchemaAttDef.NativeMethodInfoPtr_System_Xml_IDtdAttributeInfo_get_Prefix_Private_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, 100667946);
			SchemaAttDef.NativeMethodInfoPtr_System_Xml_IDtdAttributeInfo_get_LocalName_Private_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, 100667947);
			SchemaAttDef.NativeMethodInfoPtr_System_Xml_IDtdAttributeInfo_get_LineNumber_Private_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, 100667948);
			SchemaAttDef.NativeMethodInfoPtr_System_Xml_IDtdAttributeInfo_get_LinePosition_Private_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, 100667949);
			SchemaAttDef.NativeMethodInfoPtr_System_Xml_IDtdAttributeInfo_get_IsNonCDataType_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, 100667950);
			SchemaAttDef.NativeMethodInfoPtr_System_Xml_IDtdAttributeInfo_get_IsDeclaredInExternal_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, 100667951);
			SchemaAttDef.NativeMethodInfoPtr_System_Xml_IDtdAttributeInfo_get_IsXmlAttribute_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, 100667952);
			SchemaAttDef.NativeMethodInfoPtr_System_Xml_IDtdDefaultAttributeInfo_get_DefaultValueExpanded_Private_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, 100667953);
			SchemaAttDef.NativeMethodInfoPtr_System_Xml_IDtdDefaultAttributeInfo_get_DefaultValueTyped_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, 100667954);
			SchemaAttDef.NativeMethodInfoPtr_System_Xml_IDtdDefaultAttributeInfo_get_ValueLineNumber_Private_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, 100667955);
			SchemaAttDef.NativeMethodInfoPtr_System_Xml_IDtdDefaultAttributeInfo_get_ValueLinePosition_Private_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, 100667956);
			SchemaAttDef.NativeMethodInfoPtr_get_LinePosition_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, 100667957);
			SchemaAttDef.NativeMethodInfoPtr_set_LinePosition_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, 100667958);
			SchemaAttDef.NativeMethodInfoPtr_get_LineNumber_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, 100667959);
			SchemaAttDef.NativeMethodInfoPtr_set_LineNumber_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, 100667960);
			SchemaAttDef.NativeMethodInfoPtr_get_ValueLinePosition_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, 100667961);
			SchemaAttDef.NativeMethodInfoPtr_set_ValueLinePosition_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, 100667962);
			SchemaAttDef.NativeMethodInfoPtr_get_ValueLineNumber_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, 100667963);
			SchemaAttDef.NativeMethodInfoPtr_set_ValueLineNumber_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, 100667964);
			SchemaAttDef.NativeMethodInfoPtr_get_DefaultValueExpanded_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, 100667965);
			SchemaAttDef.NativeMethodInfoPtr_set_DefaultValueExpanded_Internal_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, 100667966);
			SchemaAttDef.NativeMethodInfoPtr_get_TokenizedType_Internal_get_XmlTokenizedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, 100667967);
			SchemaAttDef.NativeMethodInfoPtr_set_TokenizedType_Internal_set_Void_XmlTokenizedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, 100667968);
			SchemaAttDef.NativeMethodInfoPtr_get_Reserved_Internal_get_Reserve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, 100667969);
			SchemaAttDef.NativeMethodInfoPtr_set_Reserved_Internal_set_Void_Reserve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, 100667970);
			SchemaAttDef.NativeMethodInfoPtr_get_DefaultValueChecked_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, 100667971);
			SchemaAttDef.NativeMethodInfoPtr_get_SchemaAttribute_Internal_get_XmlSchemaAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, 100667972);
			SchemaAttDef.NativeMethodInfoPtr_set_SchemaAttribute_Internal_set_Void_XmlSchemaAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, 100667973);
			SchemaAttDef.NativeMethodInfoPtr_CheckXmlSpace_Internal_Void_IValidationEventHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, 100667974);
			SchemaAttDef.NativeMethodInfoPtr_Clone_Internal_SchemaAttDef_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaAttDef>.NativeClassPtr, 100667975);
		}

		// Token: 0x06002252 RID: 8786 RVA: 0x000BBA84 File Offset: 0x000B9C84
		public SchemaAttDef(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B41 RID: 2881
		// (get) Token: 0x06002253 RID: 8787 RVA: 0x000BBA90 File Offset: 0x000B9C90
		// (set) Token: 0x06002254 RID: 8788 RVA: 0x000BBAB9 File Offset: 0x000B9CB9
		public unsafe string defExpanded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaAttDef.NativeFieldInfoPtr_defExpanded);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaAttDef.NativeFieldInfoPtr_defExpanded), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000B42 RID: 2882
		// (get) Token: 0x06002255 RID: 8789 RVA: 0x000BBAE0 File Offset: 0x000B9CE0
		// (set) Token: 0x06002256 RID: 8790 RVA: 0x000BBB08 File Offset: 0x000B9D08
		public unsafe int lineNum
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaAttDef.NativeFieldInfoPtr_lineNum);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaAttDef.NativeFieldInfoPtr_lineNum)) = value;
			}
		}

		// Token: 0x17000B43 RID: 2883
		// (get) Token: 0x06002257 RID: 8791 RVA: 0x000BBB2C File Offset: 0x000B9D2C
		// (set) Token: 0x06002258 RID: 8792 RVA: 0x000BBB54 File Offset: 0x000B9D54
		public unsafe int linePos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaAttDef.NativeFieldInfoPtr_linePos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaAttDef.NativeFieldInfoPtr_linePos)) = value;
			}
		}

		// Token: 0x17000B44 RID: 2884
		// (get) Token: 0x06002259 RID: 8793 RVA: 0x000BBB78 File Offset: 0x000B9D78
		// (set) Token: 0x0600225A RID: 8794 RVA: 0x000BBBA0 File Offset: 0x000B9DA0
		public unsafe int valueLineNum
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaAttDef.NativeFieldInfoPtr_valueLineNum);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaAttDef.NativeFieldInfoPtr_valueLineNum)) = value;
			}
		}

		// Token: 0x17000B45 RID: 2885
		// (get) Token: 0x0600225B RID: 8795 RVA: 0x000BBBC4 File Offset: 0x000B9DC4
		// (set) Token: 0x0600225C RID: 8796 RVA: 0x000BBBEC File Offset: 0x000B9DEC
		public unsafe int valueLinePos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaAttDef.NativeFieldInfoPtr_valueLinePos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaAttDef.NativeFieldInfoPtr_valueLinePos)) = value;
			}
		}

		// Token: 0x17000B46 RID: 2886
		// (get) Token: 0x0600225D RID: 8797 RVA: 0x000BBC10 File Offset: 0x000B9E10
		// (set) Token: 0x0600225E RID: 8798 RVA: 0x000BBC38 File Offset: 0x000B9E38
		public unsafe SchemaAttDef.Reserve reserved
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaAttDef.NativeFieldInfoPtr_reserved);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaAttDef.NativeFieldInfoPtr_reserved)) = value;
			}
		}

		// Token: 0x17000B47 RID: 2887
		// (get) Token: 0x0600225F RID: 8799 RVA: 0x000BBC5C File Offset: 0x000B9E5C
		// (set) Token: 0x06002260 RID: 8800 RVA: 0x000BBC84 File Offset: 0x000B9E84
		public unsafe bool defaultValueChecked
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaAttDef.NativeFieldInfoPtr_defaultValueChecked);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaAttDef.NativeFieldInfoPtr_defaultValueChecked)) = value;
			}
		}

		// Token: 0x17000B48 RID: 2888
		// (get) Token: 0x06002261 RID: 8801 RVA: 0x000BBCA8 File Offset: 0x000B9EA8
		// (set) Token: 0x06002262 RID: 8802 RVA: 0x000BBCDC File Offset: 0x000B9EDC
		public unsafe XmlSchemaAttribute schemaAttribute
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaAttDef.NativeFieldInfoPtr_schemaAttribute);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaAttribute>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaAttDef.NativeFieldInfoPtr_schemaAttribute), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B49 RID: 2889
		// (get) Token: 0x06002263 RID: 8803 RVA: 0x000BBD04 File Offset: 0x000B9F04
		// (set) Token: 0x06002264 RID: 8804 RVA: 0x000BBD2F File Offset: 0x000B9F2F
		public unsafe static SchemaAttDef Empty
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SchemaAttDef.NativeFieldInfoPtr_Empty, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SchemaAttDef>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SchemaAttDef.NativeFieldInfoPtr_Empty, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001ABD RID: 6845
		private static readonly IntPtr NativeFieldInfoPtr_defExpanded;

		// Token: 0x04001ABE RID: 6846
		private static readonly IntPtr NativeFieldInfoPtr_lineNum;

		// Token: 0x04001ABF RID: 6847
		private static readonly IntPtr NativeFieldInfoPtr_linePos;

		// Token: 0x04001AC0 RID: 6848
		private static readonly IntPtr NativeFieldInfoPtr_valueLineNum;

		// Token: 0x04001AC1 RID: 6849
		private static readonly IntPtr NativeFieldInfoPtr_valueLinePos;

		// Token: 0x04001AC2 RID: 6850
		private static readonly IntPtr NativeFieldInfoPtr_reserved;

		// Token: 0x04001AC3 RID: 6851
		private static readonly IntPtr NativeFieldInfoPtr_defaultValueChecked;

		// Token: 0x04001AC4 RID: 6852
		private static readonly IntPtr NativeFieldInfoPtr_schemaAttribute;

		// Token: 0x04001AC5 RID: 6853
		private static readonly IntPtr NativeFieldInfoPtr_Empty;

		// Token: 0x04001AC6 RID: 6854
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XmlQualifiedName_String_0;

		// Token: 0x04001AC7 RID: 6855
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XmlQualifiedName_0;

		// Token: 0x04001AC8 RID: 6856
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04001AC9 RID: 6857
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdAttributeInfo_get_Prefix_Private_Virtual_Final_New_get_String_0;

		// Token: 0x04001ACA RID: 6858
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdAttributeInfo_get_LocalName_Private_Virtual_Final_New_get_String_0;

		// Token: 0x04001ACB RID: 6859
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdAttributeInfo_get_LineNumber_Private_Virtual_Final_New_get_Int32_0;

		// Token: 0x04001ACC RID: 6860
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdAttributeInfo_get_LinePosition_Private_Virtual_Final_New_get_Int32_0;

		// Token: 0x04001ACD RID: 6861
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdAttributeInfo_get_IsNonCDataType_Private_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04001ACE RID: 6862
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdAttributeInfo_get_IsDeclaredInExternal_Private_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04001ACF RID: 6863
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdAttributeInfo_get_IsXmlAttribute_Private_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04001AD0 RID: 6864
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdDefaultAttributeInfo_get_DefaultValueExpanded_Private_Virtual_Final_New_get_String_0;

		// Token: 0x04001AD1 RID: 6865
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdDefaultAttributeInfo_get_DefaultValueTyped_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x04001AD2 RID: 6866
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdDefaultAttributeInfo_get_ValueLineNumber_Private_Virtual_Final_New_get_Int32_0;

		// Token: 0x04001AD3 RID: 6867
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdDefaultAttributeInfo_get_ValueLinePosition_Private_Virtual_Final_New_get_Int32_0;

		// Token: 0x04001AD4 RID: 6868
		private static readonly IntPtr NativeMethodInfoPtr_get_LinePosition_Internal_get_Int32_0;

		// Token: 0x04001AD5 RID: 6869
		private static readonly IntPtr NativeMethodInfoPtr_set_LinePosition_Internal_set_Void_Int32_0;

		// Token: 0x04001AD6 RID: 6870
		private static readonly IntPtr NativeMethodInfoPtr_get_LineNumber_Internal_get_Int32_0;

		// Token: 0x04001AD7 RID: 6871
		private static readonly IntPtr NativeMethodInfoPtr_set_LineNumber_Internal_set_Void_Int32_0;

		// Token: 0x04001AD8 RID: 6872
		private static readonly IntPtr NativeMethodInfoPtr_get_ValueLinePosition_Internal_get_Int32_0;

		// Token: 0x04001AD9 RID: 6873
		private static readonly IntPtr NativeMethodInfoPtr_set_ValueLinePosition_Internal_set_Void_Int32_0;

		// Token: 0x04001ADA RID: 6874
		private static readonly IntPtr NativeMethodInfoPtr_get_ValueLineNumber_Internal_get_Int32_0;

		// Token: 0x04001ADB RID: 6875
		private static readonly IntPtr NativeMethodInfoPtr_set_ValueLineNumber_Internal_set_Void_Int32_0;

		// Token: 0x04001ADC RID: 6876
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultValueExpanded_Internal_get_String_0;

		// Token: 0x04001ADD RID: 6877
		private static readonly IntPtr NativeMethodInfoPtr_set_DefaultValueExpanded_Internal_set_Void_String_0;

		// Token: 0x04001ADE RID: 6878
		private static readonly IntPtr NativeMethodInfoPtr_get_TokenizedType_Internal_get_XmlTokenizedType_0;

		// Token: 0x04001ADF RID: 6879
		private static readonly IntPtr NativeMethodInfoPtr_set_TokenizedType_Internal_set_Void_XmlTokenizedType_0;

		// Token: 0x04001AE0 RID: 6880
		private static readonly IntPtr NativeMethodInfoPtr_get_Reserved_Internal_get_Reserve_0;

		// Token: 0x04001AE1 RID: 6881
		private static readonly IntPtr NativeMethodInfoPtr_set_Reserved_Internal_set_Void_Reserve_0;

		// Token: 0x04001AE2 RID: 6882
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultValueChecked_Internal_get_Boolean_0;

		// Token: 0x04001AE3 RID: 6883
		private static readonly IntPtr NativeMethodInfoPtr_get_SchemaAttribute_Internal_get_XmlSchemaAttribute_0;

		// Token: 0x04001AE4 RID: 6884
		private static readonly IntPtr NativeMethodInfoPtr_set_SchemaAttribute_Internal_set_Void_XmlSchemaAttribute_0;

		// Token: 0x04001AE5 RID: 6885
		private static readonly IntPtr NativeMethodInfoPtr_CheckXmlSpace_Internal_Void_IValidationEventHandling_0;

		// Token: 0x04001AE6 RID: 6886
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Internal_SchemaAttDef_0;

		// Token: 0x020001D6 RID: 470
		public enum Reserve
		{
			// Token: 0x04001AE8 RID: 6888
			None,
			// Token: 0x04001AE9 RID: 6889
			XmlSpace,
			// Token: 0x04001AEA RID: 6890
			XmlLang
		}
	}
}
