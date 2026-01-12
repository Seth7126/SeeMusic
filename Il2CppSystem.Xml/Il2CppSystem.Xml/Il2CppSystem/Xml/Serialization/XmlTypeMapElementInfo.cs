using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Xml.Schema;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x02000139 RID: 313
	public class XmlTypeMapElementInfo : Object
	{
		// Token: 0x06001907 RID: 6407 RVA: 0x0008C0C8 File Offset: 0x0008A2C8
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 520902, RefRangeEnd = 520909, XrefRangeStart = 520893, XrefRangeEnd = 520902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTypeMapElementInfo(XmlTypeMapMember member, TypeData type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapElementInfo.NativeMethodInfoPtr__ctor_Public_Void_XmlTypeMapMember_TypeData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x06001908 RID: 6408 RVA: 0x0008C144 File Offset: 0x0008A344
		public unsafe TypeData TypeData
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapElementInfo.NativeMethodInfoPtr_get_TypeData_Public_get_TypeData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeData>(intPtr3) : null;
			}
		}

		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x06001909 RID: 6409 RVA: 0x0008C19C File Offset: 0x0008A39C
		// (set) Token: 0x0600190A RID: 6410 RVA: 0x0008C1F4 File Offset: 0x0008A3F4
		public unsafe Object ChoiceValue
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapElementInfo.NativeMethodInfoPtr_get_ChoiceValue_Public_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapElementInfo.NativeMethodInfoPtr_set_ChoiceValue_Public_set_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x0600190B RID: 6411 RVA: 0x0008C250 File Offset: 0x0008A450
		// (set) Token: 0x0600190C RID: 6412 RVA: 0x0008C29C File Offset: 0x0008A49C
		public unsafe string ElementName
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapElementInfo.NativeMethodInfoPtr_get_ElementName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapElementInfo.NativeMethodInfoPtr_set_ElementName_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x0600190D RID: 6413 RVA: 0x0008C2F8 File Offset: 0x0008A4F8
		// (set) Token: 0x0600190E RID: 6414 RVA: 0x0008C344 File Offset: 0x0008A544
		public unsafe string Namespace
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapElementInfo.NativeMethodInfoPtr_get_Namespace_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapElementInfo.NativeMethodInfoPtr_set_Namespace_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x0600190F RID: 6415 RVA: 0x0008C3A0 File Offset: 0x0008A5A0
		public unsafe string DataTypeNamespace
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 520912, RefRangeEnd = 520915, XrefRangeStart = 520909, XrefRangeEnd = 520912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapElementInfo.NativeMethodInfoPtr_get_DataTypeNamespace_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x06001910 RID: 6416 RVA: 0x0008C3EC File Offset: 0x0008A5EC
		public unsafe string DataTypeName
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapElementInfo.NativeMethodInfoPtr_get_DataTypeName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x06001911 RID: 6417 RVA: 0x0008C438 File Offset: 0x0008A638
		// (set) Token: 0x06001912 RID: 6418 RVA: 0x0008C488 File Offset: 0x0008A688
		public unsafe XmlSchemaForm Form
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapElementInfo.NativeMethodInfoPtr_get_Form_Public_get_XmlSchemaForm_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapElementInfo.NativeMethodInfoPtr_set_Form_Public_set_Void_XmlSchemaForm_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x06001913 RID: 6419 RVA: 0x0008C4DC File Offset: 0x0008A6DC
		// (set) Token: 0x06001914 RID: 6420 RVA: 0x0008C534 File Offset: 0x0008A734
		public unsafe XmlTypeMapping MappedType
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapElementInfo.NativeMethodInfoPtr_get_MappedType_Public_get_XmlTypeMapping_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTypeMapping>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapElementInfo.NativeMethodInfoPtr_set_MappedType_Public_set_Void_XmlTypeMapping_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x06001915 RID: 6421 RVA: 0x0008C590 File Offset: 0x0008A790
		// (set) Token: 0x06001916 RID: 6422 RVA: 0x0008C5E0 File Offset: 0x0008A7E0
		public unsafe bool IsNullable
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapElementInfo.NativeMethodInfoPtr_get_IsNullable_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapElementInfo.NativeMethodInfoPtr_set_IsNullable_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170007FD RID: 2045
		// (get) Token: 0x06001917 RID: 6423 RVA: 0x0008C634 File Offset: 0x0008A834
		public unsafe XmlTypeMapMember Member
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapElementInfo.NativeMethodInfoPtr_get_Member_Public_get_XmlTypeMapMember_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTypeMapMember>(intPtr3) : null;
			}
		}

		// Token: 0x170007FE RID: 2046
		// (set) Token: 0x06001918 RID: 6424 RVA: 0x0008C68C File Offset: 0x0008A88C
		public unsafe int NestingLevel
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 173242, RefRangeEnd = 173254, XrefRangeStart = 173242, XrefRangeEnd = 173254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapElementInfo.NativeMethodInfoPtr_set_NestingLevel_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170007FF RID: 2047
		// (get) Token: 0x06001919 RID: 6425 RVA: 0x0008C6E0 File Offset: 0x0008A8E0
		public unsafe bool MultiReferenceType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapElementInfo.NativeMethodInfoPtr_get_MultiReferenceType_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000800 RID: 2048
		// (get) Token: 0x0600191A RID: 6426 RVA: 0x0008C730 File Offset: 0x0008A930
		// (set) Token: 0x0600191B RID: 6427 RVA: 0x0008C780 File Offset: 0x0008A980
		public unsafe bool WrappedElement
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapElementInfo.NativeMethodInfoPtr_get_WrappedElement_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapElementInfo.NativeMethodInfoPtr_set_WrappedElement_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000801 RID: 2049
		// (get) Token: 0x0600191C RID: 6428 RVA: 0x0008C7D4 File Offset: 0x0008A9D4
		// (set) Token: 0x0600191D RID: 6429 RVA: 0x0008C824 File Offset: 0x0008AA24
		public unsafe bool IsTextElement
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 520918, RefRangeEnd = 520919, XrefRangeStart = 520915, XrefRangeEnd = 520918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapElementInfo.NativeMethodInfoPtr_get_IsTextElement_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 520932, RefRangeEnd = 520933, XrefRangeStart = 520919, XrefRangeEnd = 520932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapElementInfo.NativeMethodInfoPtr_set_IsTextElement_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000802 RID: 2050
		// (get) Token: 0x0600191E RID: 6430 RVA: 0x0008C878 File Offset: 0x0008AA78
		// (set) Token: 0x0600191F RID: 6431 RVA: 0x0008C8C8 File Offset: 0x0008AAC8
		public unsafe bool IsUnnamedAnyElement
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520933, XrefRangeEnd = 520936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapElementInfo.NativeMethodInfoPtr_get_IsUnnamedAnyElement_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 520948, RefRangeEnd = 520949, XrefRangeStart = 520936, XrefRangeEnd = 520948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapElementInfo.NativeMethodInfoPtr_set_IsUnnamedAnyElement_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x06001920 RID: 6432 RVA: 0x0008C91C File Offset: 0x0008AB1C
		// (set) Token: 0x06001921 RID: 6433 RVA: 0x0008C96C File Offset: 0x0008AB6C
		public unsafe int ExplicitOrder
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 72326, RefRangeEnd = 72331, XrefRangeStart = 72326, XrefRangeEnd = 72331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapElementInfo.NativeMethodInfoPtr_get_ExplicitOrder_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapElementInfo.NativeMethodInfoPtr_set_ExplicitOrder_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001922 RID: 6434 RVA: 0x0008C9C0 File Offset: 0x0008ABC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 520949, XrefRangeEnd = 520954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTypeMapElementInfo.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001923 RID: 6435 RVA: 0x0008CA34 File Offset: 0x0008AC34
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 520955, RefRangeEnd = 520966, XrefRangeStart = 520954, XrefRangeEnd = 520955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTypeMapElementInfo.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001924 RID: 6436 RVA: 0x0008CA90 File Offset: 0x0008AC90
		// Note: this type is marked as 'beforefieldinit'.
		static XmlTypeMapElementInfo()
		{
			Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlTypeMapElementInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr);
			XmlTypeMapElementInfo.NativeFieldInfoPtr__elementName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, "_elementName");
			XmlTypeMapElementInfo.NativeFieldInfoPtr__namespace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, "_namespace");
			XmlTypeMapElementInfo.NativeFieldInfoPtr__form = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, "_form");
			XmlTypeMapElementInfo.NativeFieldInfoPtr__member = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, "_member");
			XmlTypeMapElementInfo.NativeFieldInfoPtr__choiceValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, "_choiceValue");
			XmlTypeMapElementInfo.NativeFieldInfoPtr__isNullable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, "_isNullable");
			XmlTypeMapElementInfo.NativeFieldInfoPtr__nestingLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, "_nestingLevel");
			XmlTypeMapElementInfo.NativeFieldInfoPtr__mappedType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, "_mappedType");
			XmlTypeMapElementInfo.NativeFieldInfoPtr__type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, "_type");
			XmlTypeMapElementInfo.NativeFieldInfoPtr__wrappedElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, "_wrappedElement");
			XmlTypeMapElementInfo.NativeFieldInfoPtr__explicitOrder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, "_explicitOrder");
			XmlTypeMapElementInfo.NativeMethodInfoPtr__ctor_Public_Void_XmlTypeMapMember_TypeData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, 100666847);
			XmlTypeMapElementInfo.NativeMethodInfoPtr_get_TypeData_Public_get_TypeData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, 100666848);
			XmlTypeMapElementInfo.NativeMethodInfoPtr_get_ChoiceValue_Public_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, 100666849);
			XmlTypeMapElementInfo.NativeMethodInfoPtr_set_ChoiceValue_Public_set_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, 100666850);
			XmlTypeMapElementInfo.NativeMethodInfoPtr_get_ElementName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, 100666851);
			XmlTypeMapElementInfo.NativeMethodInfoPtr_set_ElementName_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, 100666852);
			XmlTypeMapElementInfo.NativeMethodInfoPtr_get_Namespace_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, 100666853);
			XmlTypeMapElementInfo.NativeMethodInfoPtr_set_Namespace_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, 100666854);
			XmlTypeMapElementInfo.NativeMethodInfoPtr_get_DataTypeNamespace_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, 100666855);
			XmlTypeMapElementInfo.NativeMethodInfoPtr_get_DataTypeName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, 100666856);
			XmlTypeMapElementInfo.NativeMethodInfoPtr_get_Form_Public_get_XmlSchemaForm_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, 100666857);
			XmlTypeMapElementInfo.NativeMethodInfoPtr_set_Form_Public_set_Void_XmlSchemaForm_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, 100666858);
			XmlTypeMapElementInfo.NativeMethodInfoPtr_get_MappedType_Public_get_XmlTypeMapping_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, 100666859);
			XmlTypeMapElementInfo.NativeMethodInfoPtr_set_MappedType_Public_set_Void_XmlTypeMapping_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, 100666860);
			XmlTypeMapElementInfo.NativeMethodInfoPtr_get_IsNullable_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, 100666861);
			XmlTypeMapElementInfo.NativeMethodInfoPtr_set_IsNullable_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, 100666862);
			XmlTypeMapElementInfo.NativeMethodInfoPtr_get_Member_Public_get_XmlTypeMapMember_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, 100666863);
			XmlTypeMapElementInfo.NativeMethodInfoPtr_set_NestingLevel_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, 100666864);
			XmlTypeMapElementInfo.NativeMethodInfoPtr_get_MultiReferenceType_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, 100666865);
			XmlTypeMapElementInfo.NativeMethodInfoPtr_get_WrappedElement_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, 100666866);
			XmlTypeMapElementInfo.NativeMethodInfoPtr_set_WrappedElement_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, 100666867);
			XmlTypeMapElementInfo.NativeMethodInfoPtr_get_IsTextElement_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, 100666868);
			XmlTypeMapElementInfo.NativeMethodInfoPtr_set_IsTextElement_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, 100666869);
			XmlTypeMapElementInfo.NativeMethodInfoPtr_get_IsUnnamedAnyElement_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, 100666870);
			XmlTypeMapElementInfo.NativeMethodInfoPtr_set_IsUnnamedAnyElement_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, 100666871);
			XmlTypeMapElementInfo.NativeMethodInfoPtr_get_ExplicitOrder_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, 100666872);
			XmlTypeMapElementInfo.NativeMethodInfoPtr_set_ExplicitOrder_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, 100666873);
			XmlTypeMapElementInfo.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, 100666874);
			XmlTypeMapElementInfo.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapElementInfo>.NativeClassPtr, 100666875);
		}

		// Token: 0x06001925 RID: 6437 RVA: 0x000021EC File Offset: 0x000003EC
		public XmlTypeMapElementInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x06001926 RID: 6438 RVA: 0x0008CDE0 File Offset: 0x0008AFE0
		// (set) Token: 0x06001927 RID: 6439 RVA: 0x0008CE09 File Offset: 0x0008B009
		public unsafe string _elementName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapElementInfo.NativeFieldInfoPtr__elementName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapElementInfo.NativeFieldInfoPtr__elementName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x06001928 RID: 6440 RVA: 0x0008CE30 File Offset: 0x0008B030
		// (set) Token: 0x06001929 RID: 6441 RVA: 0x0008CE59 File Offset: 0x0008B059
		public unsafe string _namespace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapElementInfo.NativeFieldInfoPtr__namespace);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapElementInfo.NativeFieldInfoPtr__namespace), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x0600192A RID: 6442 RVA: 0x0008CE80 File Offset: 0x0008B080
		// (set) Token: 0x0600192B RID: 6443 RVA: 0x0008CEA8 File Offset: 0x0008B0A8
		public unsafe XmlSchemaForm _form
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapElementInfo.NativeFieldInfoPtr__form);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapElementInfo.NativeFieldInfoPtr__form)) = value;
			}
		}

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x0600192C RID: 6444 RVA: 0x0008CECC File Offset: 0x0008B0CC
		// (set) Token: 0x0600192D RID: 6445 RVA: 0x0008CF00 File Offset: 0x0008B100
		public unsafe XmlTypeMapMember _member
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapElementInfo.NativeFieldInfoPtr__member);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlTypeMapMember>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapElementInfo.NativeFieldInfoPtr__member), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x0600192E RID: 6446 RVA: 0x0008CF28 File Offset: 0x0008B128
		// (set) Token: 0x0600192F RID: 6447 RVA: 0x0008CF5C File Offset: 0x0008B15C
		public unsafe Object _choiceValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapElementInfo.NativeFieldInfoPtr__choiceValue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapElementInfo.NativeFieldInfoPtr__choiceValue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x06001930 RID: 6448 RVA: 0x0008CF84 File Offset: 0x0008B184
		// (set) Token: 0x06001931 RID: 6449 RVA: 0x0008CFAC File Offset: 0x0008B1AC
		public unsafe bool _isNullable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapElementInfo.NativeFieldInfoPtr__isNullable);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapElementInfo.NativeFieldInfoPtr__isNullable)) = value;
			}
		}

		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x06001932 RID: 6450 RVA: 0x0008CFD0 File Offset: 0x0008B1D0
		// (set) Token: 0x06001933 RID: 6451 RVA: 0x0008CFF8 File Offset: 0x0008B1F8
		public unsafe int _nestingLevel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapElementInfo.NativeFieldInfoPtr__nestingLevel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapElementInfo.NativeFieldInfoPtr__nestingLevel)) = value;
			}
		}

		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x06001934 RID: 6452 RVA: 0x0008D01C File Offset: 0x0008B21C
		// (set) Token: 0x06001935 RID: 6453 RVA: 0x0008D050 File Offset: 0x0008B250
		public unsafe XmlTypeMapping _mappedType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapElementInfo.NativeFieldInfoPtr__mappedType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlTypeMapping>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapElementInfo.NativeFieldInfoPtr__mappedType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x06001936 RID: 6454 RVA: 0x0008D078 File Offset: 0x0008B278
		// (set) Token: 0x06001937 RID: 6455 RVA: 0x0008D0AC File Offset: 0x0008B2AC
		public unsafe TypeData _type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapElementInfo.NativeFieldInfoPtr__type);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapElementInfo.NativeFieldInfoPtr__type), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x06001938 RID: 6456 RVA: 0x0008D0D4 File Offset: 0x0008B2D4
		// (set) Token: 0x06001939 RID: 6457 RVA: 0x0008D0FC File Offset: 0x0008B2FC
		public unsafe bool _wrappedElement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapElementInfo.NativeFieldInfoPtr__wrappedElement);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapElementInfo.NativeFieldInfoPtr__wrappedElement)) = value;
			}
		}

		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x0600193A RID: 6458 RVA: 0x0008D120 File Offset: 0x0008B320
		// (set) Token: 0x0600193B RID: 6459 RVA: 0x0008D148 File Offset: 0x0008B348
		public unsafe int _explicitOrder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapElementInfo.NativeFieldInfoPtr__explicitOrder);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapElementInfo.NativeFieldInfoPtr__explicitOrder)) = value;
			}
		}

		// Token: 0x04001489 RID: 5257
		private static readonly IntPtr NativeFieldInfoPtr__elementName;

		// Token: 0x0400148A RID: 5258
		private static readonly IntPtr NativeFieldInfoPtr__namespace;

		// Token: 0x0400148B RID: 5259
		private static readonly IntPtr NativeFieldInfoPtr__form;

		// Token: 0x0400148C RID: 5260
		private static readonly IntPtr NativeFieldInfoPtr__member;

		// Token: 0x0400148D RID: 5261
		private static readonly IntPtr NativeFieldInfoPtr__choiceValue;

		// Token: 0x0400148E RID: 5262
		private static readonly IntPtr NativeFieldInfoPtr__isNullable;

		// Token: 0x0400148F RID: 5263
		private static readonly IntPtr NativeFieldInfoPtr__nestingLevel;

		// Token: 0x04001490 RID: 5264
		private static readonly IntPtr NativeFieldInfoPtr__mappedType;

		// Token: 0x04001491 RID: 5265
		private static readonly IntPtr NativeFieldInfoPtr__type;

		// Token: 0x04001492 RID: 5266
		private static readonly IntPtr NativeFieldInfoPtr__wrappedElement;

		// Token: 0x04001493 RID: 5267
		private static readonly IntPtr NativeFieldInfoPtr__explicitOrder;

		// Token: 0x04001494 RID: 5268
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XmlTypeMapMember_TypeData_0;

		// Token: 0x04001495 RID: 5269
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeData_Public_get_TypeData_0;

		// Token: 0x04001496 RID: 5270
		private static readonly IntPtr NativeMethodInfoPtr_get_ChoiceValue_Public_get_Object_0;

		// Token: 0x04001497 RID: 5271
		private static readonly IntPtr NativeMethodInfoPtr_set_ChoiceValue_Public_set_Void_Object_0;

		// Token: 0x04001498 RID: 5272
		private static readonly IntPtr NativeMethodInfoPtr_get_ElementName_Public_get_String_0;

		// Token: 0x04001499 RID: 5273
		private static readonly IntPtr NativeMethodInfoPtr_set_ElementName_Public_set_Void_String_0;

		// Token: 0x0400149A RID: 5274
		private static readonly IntPtr NativeMethodInfoPtr_get_Namespace_Public_get_String_0;

		// Token: 0x0400149B RID: 5275
		private static readonly IntPtr NativeMethodInfoPtr_set_Namespace_Public_set_Void_String_0;

		// Token: 0x0400149C RID: 5276
		private static readonly IntPtr NativeMethodInfoPtr_get_DataTypeNamespace_Public_get_String_0;

		// Token: 0x0400149D RID: 5277
		private static readonly IntPtr NativeMethodInfoPtr_get_DataTypeName_Public_get_String_0;

		// Token: 0x0400149E RID: 5278
		private static readonly IntPtr NativeMethodInfoPtr_get_Form_Public_get_XmlSchemaForm_0;

		// Token: 0x0400149F RID: 5279
		private static readonly IntPtr NativeMethodInfoPtr_set_Form_Public_set_Void_XmlSchemaForm_0;

		// Token: 0x040014A0 RID: 5280
		private static readonly IntPtr NativeMethodInfoPtr_get_MappedType_Public_get_XmlTypeMapping_0;

		// Token: 0x040014A1 RID: 5281
		private static readonly IntPtr NativeMethodInfoPtr_set_MappedType_Public_set_Void_XmlTypeMapping_0;

		// Token: 0x040014A2 RID: 5282
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNullable_Public_get_Boolean_0;

		// Token: 0x040014A3 RID: 5283
		private static readonly IntPtr NativeMethodInfoPtr_set_IsNullable_Public_set_Void_Boolean_0;

		// Token: 0x040014A4 RID: 5284
		private static readonly IntPtr NativeMethodInfoPtr_get_Member_Public_get_XmlTypeMapMember_0;

		// Token: 0x040014A5 RID: 5285
		private static readonly IntPtr NativeMethodInfoPtr_set_NestingLevel_Public_set_Void_Int32_0;

		// Token: 0x040014A6 RID: 5286
		private static readonly IntPtr NativeMethodInfoPtr_get_MultiReferenceType_Public_get_Boolean_0;

		// Token: 0x040014A7 RID: 5287
		private static readonly IntPtr NativeMethodInfoPtr_get_WrappedElement_Public_get_Boolean_0;

		// Token: 0x040014A8 RID: 5288
		private static readonly IntPtr NativeMethodInfoPtr_set_WrappedElement_Public_set_Void_Boolean_0;

		// Token: 0x040014A9 RID: 5289
		private static readonly IntPtr NativeMethodInfoPtr_get_IsTextElement_Public_get_Boolean_0;

		// Token: 0x040014AA RID: 5290
		private static readonly IntPtr NativeMethodInfoPtr_set_IsTextElement_Public_set_Void_Boolean_0;

		// Token: 0x040014AB RID: 5291
		private static readonly IntPtr NativeMethodInfoPtr_get_IsUnnamedAnyElement_Public_get_Boolean_0;

		// Token: 0x040014AC RID: 5292
		private static readonly IntPtr NativeMethodInfoPtr_set_IsUnnamedAnyElement_Public_set_Void_Boolean_0;

		// Token: 0x040014AD RID: 5293
		private static readonly IntPtr NativeMethodInfoPtr_get_ExplicitOrder_Public_get_Int32_0;

		// Token: 0x040014AE RID: 5294
		private static readonly IntPtr NativeMethodInfoPtr_set_ExplicitOrder_Public_set_Void_Int32_0;

		// Token: 0x040014AF RID: 5295
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040014B0 RID: 5296
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;
	}
}
