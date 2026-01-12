using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000231 RID: 561
	public class XmlSchemaInfo : Object
	{
		// Token: 0x06002AC6 RID: 10950 RVA: 0x000E5374 File Offset: 0x000E3574
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 545263, RefRangeEnd = 545266, XrefRangeStart = 545258, XrefRangeEnd = 545263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaInfo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaInfo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInfo.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002AC7 RID: 10951 RVA: 0x000E53C0 File Offset: 0x000E35C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 545266, XrefRangeEnd = 545271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaInfo(XmlSchemaValidity validity)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaInfo>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref validity;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInfo.NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaValidity_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000E81 RID: 3713
		// (get) Token: 0x06002AC8 RID: 10952 RVA: 0x000E5420 File Offset: 0x000E3620
		// (set) Token: 0x06002AC9 RID: 10953 RVA: 0x000E5470 File Offset: 0x000E3670
		public unsafe virtual XmlSchemaValidity Validity
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInfo.NativeMethodInfoPtr_get_Validity_Public_Virtual_Final_New_get_XmlSchemaValidity_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInfo.NativeMethodInfoPtr_set_Validity_Public_set_Void_XmlSchemaValidity_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000E82 RID: 3714
		// (get) Token: 0x06002ACA RID: 10954 RVA: 0x000E54C4 File Offset: 0x000E36C4
		// (set) Token: 0x06002ACB RID: 10955 RVA: 0x000E5514 File Offset: 0x000E3714
		public unsafe virtual bool IsDefault
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInfo.NativeMethodInfoPtr_get_IsDefault_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInfo.NativeMethodInfoPtr_set_IsDefault_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000E83 RID: 3715
		// (get) Token: 0x06002ACC RID: 10956 RVA: 0x000E5568 File Offset: 0x000E3768
		// (set) Token: 0x06002ACD RID: 10957 RVA: 0x000E55B8 File Offset: 0x000E37B8
		public unsafe virtual bool IsNil
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52573, RefRangeEnd = 52581, XrefRangeStart = 52573, XrefRangeEnd = 52581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInfo.NativeMethodInfoPtr_get_IsNil_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInfo.NativeMethodInfoPtr_set_IsNil_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000E84 RID: 3716
		// (get) Token: 0x06002ACE RID: 10958 RVA: 0x000E560C File Offset: 0x000E380C
		// (set) Token: 0x06002ACF RID: 10959 RVA: 0x000E5664 File Offset: 0x000E3864
		public unsafe virtual XmlSchemaSimpleType MemberType
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInfo.NativeMethodInfoPtr_get_MemberType_Public_Virtual_Final_New_get_XmlSchemaSimpleType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaSimpleType>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInfo.NativeMethodInfoPtr_set_MemberType_Public_set_Void_XmlSchemaSimpleType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000E85 RID: 3717
		// (get) Token: 0x06002AD0 RID: 10960 RVA: 0x000E56C0 File Offset: 0x000E38C0
		// (set) Token: 0x06002AD1 RID: 10961 RVA: 0x000E5718 File Offset: 0x000E3918
		public unsafe virtual XmlSchemaType SchemaType
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInfo.NativeMethodInfoPtr_get_SchemaType_Public_Virtual_Final_New_get_XmlSchemaType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaType>(intPtr3) : null;
			}
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 545272, RefRangeEnd = 545278, XrefRangeStart = 545271, XrefRangeEnd = 545272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInfo.NativeMethodInfoPtr_set_SchemaType_Public_set_Void_XmlSchemaType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000E86 RID: 3718
		// (get) Token: 0x06002AD2 RID: 10962 RVA: 0x000E5774 File Offset: 0x000E3974
		// (set) Token: 0x06002AD3 RID: 10963 RVA: 0x000E57CC File Offset: 0x000E39CC
		public unsafe virtual XmlSchemaElement SchemaElement
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInfo.NativeMethodInfoPtr_get_SchemaElement_Public_Virtual_Final_New_get_XmlSchemaElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaElement>(intPtr3) : null;
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 545280, RefRangeEnd = 545283, XrefRangeStart = 545278, XrefRangeEnd = 545280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInfo.NativeMethodInfoPtr_set_SchemaElement_Public_set_Void_XmlSchemaElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000E87 RID: 3719
		// (get) Token: 0x06002AD4 RID: 10964 RVA: 0x000E5828 File Offset: 0x000E3A28
		// (set) Token: 0x06002AD5 RID: 10965 RVA: 0x000E5880 File Offset: 0x000E3A80
		public unsafe virtual XmlSchemaAttribute SchemaAttribute
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInfo.NativeMethodInfoPtr_get_SchemaAttribute_Public_Virtual_Final_New_get_XmlSchemaAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaAttribute>(intPtr3) : null;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 545285, RefRangeEnd = 545287, XrefRangeStart = 545283, XrefRangeEnd = 545285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInfo.NativeMethodInfoPtr_set_SchemaAttribute_Public_set_Void_XmlSchemaAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000E88 RID: 3720
		// (get) Token: 0x06002AD6 RID: 10966 RVA: 0x000E58DC File Offset: 0x000E3ADC
		public unsafe XmlSchemaContentType ContentType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInfo.NativeMethodInfoPtr_get_ContentType_Public_get_XmlSchemaContentType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E89 RID: 3721
		// (get) Token: 0x06002AD7 RID: 10967 RVA: 0x000E592C File Offset: 0x000E3B2C
		public unsafe XmlSchemaType XmlType
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 545287, RefRangeEnd = 545290, XrefRangeStart = 545287, XrefRangeEnd = 545287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInfo.NativeMethodInfoPtr_get_XmlType_Internal_get_XmlSchemaType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaType>(intPtr3) : null;
			}
		}

		// Token: 0x17000E8A RID: 3722
		// (get) Token: 0x06002AD8 RID: 10968 RVA: 0x000E5984 File Offset: 0x000E3B84
		public unsafe bool HasDefaultValue
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 545290, RefRangeEnd = 545291, XrefRangeStart = 545290, XrefRangeEnd = 545290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInfo.NativeMethodInfoPtr_get_HasDefaultValue_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E8B RID: 3723
		// (get) Token: 0x06002AD9 RID: 10969 RVA: 0x000E59D4 File Offset: 0x000E3BD4
		public unsafe bool IsUnionType
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 545291, RefRangeEnd = 545295, XrefRangeStart = 545291, XrefRangeEnd = 545291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInfo.NativeMethodInfoPtr_get_IsUnionType_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002ADA RID: 10970 RVA: 0x000E5A24 File Offset: 0x000E3C24
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 545299, RefRangeEnd = 545301, XrefRangeStart = 545295, XrefRangeEnd = 545299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaInfo.NativeMethodInfoPtr_Clear_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002ADB RID: 10971 RVA: 0x000E5A68 File Offset: 0x000E3C68
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSchemaInfo()
		{
			Il2CppClassPointerStore<XmlSchemaInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlSchemaInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaInfo>.NativeClassPtr);
			XmlSchemaInfo.NativeFieldInfoPtr_isDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaInfo>.NativeClassPtr, "isDefault");
			XmlSchemaInfo.NativeFieldInfoPtr_isNil = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaInfo>.NativeClassPtr, "isNil");
			XmlSchemaInfo.NativeFieldInfoPtr_schemaElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaInfo>.NativeClassPtr, "schemaElement");
			XmlSchemaInfo.NativeFieldInfoPtr_schemaAttribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaInfo>.NativeClassPtr, "schemaAttribute");
			XmlSchemaInfo.NativeFieldInfoPtr_schemaType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaInfo>.NativeClassPtr, "schemaType");
			XmlSchemaInfo.NativeFieldInfoPtr_memberType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaInfo>.NativeClassPtr, "memberType");
			XmlSchemaInfo.NativeFieldInfoPtr_validity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaInfo>.NativeClassPtr, "validity");
			XmlSchemaInfo.NativeFieldInfoPtr_contentType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaInfo>.NativeClassPtr, "contentType");
			XmlSchemaInfo.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInfo>.NativeClassPtr, 100668920);
			XmlSchemaInfo.NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaValidity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInfo>.NativeClassPtr, 100668921);
			XmlSchemaInfo.NativeMethodInfoPtr_get_Validity_Public_Virtual_Final_New_get_XmlSchemaValidity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInfo>.NativeClassPtr, 100668922);
			XmlSchemaInfo.NativeMethodInfoPtr_set_Validity_Public_set_Void_XmlSchemaValidity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInfo>.NativeClassPtr, 100668923);
			XmlSchemaInfo.NativeMethodInfoPtr_get_IsDefault_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInfo>.NativeClassPtr, 100668924);
			XmlSchemaInfo.NativeMethodInfoPtr_set_IsDefault_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInfo>.NativeClassPtr, 100668925);
			XmlSchemaInfo.NativeMethodInfoPtr_get_IsNil_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInfo>.NativeClassPtr, 100668926);
			XmlSchemaInfo.NativeMethodInfoPtr_set_IsNil_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInfo>.NativeClassPtr, 100668927);
			XmlSchemaInfo.NativeMethodInfoPtr_get_MemberType_Public_Virtual_Final_New_get_XmlSchemaSimpleType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInfo>.NativeClassPtr, 100668928);
			XmlSchemaInfo.NativeMethodInfoPtr_set_MemberType_Public_set_Void_XmlSchemaSimpleType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInfo>.NativeClassPtr, 100668929);
			XmlSchemaInfo.NativeMethodInfoPtr_get_SchemaType_Public_Virtual_Final_New_get_XmlSchemaType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInfo>.NativeClassPtr, 100668930);
			XmlSchemaInfo.NativeMethodInfoPtr_set_SchemaType_Public_set_Void_XmlSchemaType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInfo>.NativeClassPtr, 100668931);
			XmlSchemaInfo.NativeMethodInfoPtr_get_SchemaElement_Public_Virtual_Final_New_get_XmlSchemaElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInfo>.NativeClassPtr, 100668932);
			XmlSchemaInfo.NativeMethodInfoPtr_set_SchemaElement_Public_set_Void_XmlSchemaElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInfo>.NativeClassPtr, 100668933);
			XmlSchemaInfo.NativeMethodInfoPtr_get_SchemaAttribute_Public_Virtual_Final_New_get_XmlSchemaAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInfo>.NativeClassPtr, 100668934);
			XmlSchemaInfo.NativeMethodInfoPtr_set_SchemaAttribute_Public_set_Void_XmlSchemaAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInfo>.NativeClassPtr, 100668935);
			XmlSchemaInfo.NativeMethodInfoPtr_get_ContentType_Public_get_XmlSchemaContentType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInfo>.NativeClassPtr, 100668936);
			XmlSchemaInfo.NativeMethodInfoPtr_get_XmlType_Internal_get_XmlSchemaType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInfo>.NativeClassPtr, 100668937);
			XmlSchemaInfo.NativeMethodInfoPtr_get_HasDefaultValue_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInfo>.NativeClassPtr, 100668938);
			XmlSchemaInfo.NativeMethodInfoPtr_get_IsUnionType_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInfo>.NativeClassPtr, 100668939);
			XmlSchemaInfo.NativeMethodInfoPtr_Clear_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaInfo>.NativeClassPtr, 100668940);
		}

		// Token: 0x06002ADC RID: 10972 RVA: 0x000021EC File Offset: 0x000003EC
		public XmlSchemaInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E79 RID: 3705
		// (get) Token: 0x06002ADD RID: 10973 RVA: 0x000E5CDC File Offset: 0x000E3EDC
		// (set) Token: 0x06002ADE RID: 10974 RVA: 0x000E5D04 File Offset: 0x000E3F04
		public unsafe bool isDefault
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaInfo.NativeFieldInfoPtr_isDefault);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaInfo.NativeFieldInfoPtr_isDefault)) = value;
			}
		}

		// Token: 0x17000E7A RID: 3706
		// (get) Token: 0x06002ADF RID: 10975 RVA: 0x000E5D28 File Offset: 0x000E3F28
		// (set) Token: 0x06002AE0 RID: 10976 RVA: 0x000E5D50 File Offset: 0x000E3F50
		public unsafe bool isNil
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaInfo.NativeFieldInfoPtr_isNil);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaInfo.NativeFieldInfoPtr_isNil)) = value;
			}
		}

		// Token: 0x17000E7B RID: 3707
		// (get) Token: 0x06002AE1 RID: 10977 RVA: 0x000E5D74 File Offset: 0x000E3F74
		// (set) Token: 0x06002AE2 RID: 10978 RVA: 0x000E5DA8 File Offset: 0x000E3FA8
		public unsafe XmlSchemaElement schemaElement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaInfo.NativeFieldInfoPtr_schemaElement);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaInfo.NativeFieldInfoPtr_schemaElement), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E7C RID: 3708
		// (get) Token: 0x06002AE3 RID: 10979 RVA: 0x000E5DD0 File Offset: 0x000E3FD0
		// (set) Token: 0x06002AE4 RID: 10980 RVA: 0x000E5E04 File Offset: 0x000E4004
		public unsafe XmlSchemaAttribute schemaAttribute
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaInfo.NativeFieldInfoPtr_schemaAttribute);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaAttribute>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaInfo.NativeFieldInfoPtr_schemaAttribute), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E7D RID: 3709
		// (get) Token: 0x06002AE5 RID: 10981 RVA: 0x000E5E2C File Offset: 0x000E402C
		// (set) Token: 0x06002AE6 RID: 10982 RVA: 0x000E5E60 File Offset: 0x000E4060
		public unsafe XmlSchemaType schemaType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaInfo.NativeFieldInfoPtr_schemaType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaInfo.NativeFieldInfoPtr_schemaType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E7E RID: 3710
		// (get) Token: 0x06002AE7 RID: 10983 RVA: 0x000E5E88 File Offset: 0x000E4088
		// (set) Token: 0x06002AE8 RID: 10984 RVA: 0x000E5EBC File Offset: 0x000E40BC
		public unsafe XmlSchemaSimpleType memberType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaInfo.NativeFieldInfoPtr_memberType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaSimpleType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaInfo.NativeFieldInfoPtr_memberType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E7F RID: 3711
		// (get) Token: 0x06002AE9 RID: 10985 RVA: 0x000E5EE4 File Offset: 0x000E40E4
		// (set) Token: 0x06002AEA RID: 10986 RVA: 0x000E5F0C File Offset: 0x000E410C
		public unsafe XmlSchemaValidity validity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaInfo.NativeFieldInfoPtr_validity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaInfo.NativeFieldInfoPtr_validity)) = value;
			}
		}

		// Token: 0x17000E80 RID: 3712
		// (get) Token: 0x06002AEB RID: 10987 RVA: 0x000E5F30 File Offset: 0x000E4130
		// (set) Token: 0x06002AEC RID: 10988 RVA: 0x000E5F58 File Offset: 0x000E4158
		public unsafe XmlSchemaContentType contentType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaInfo.NativeFieldInfoPtr_contentType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaInfo.NativeFieldInfoPtr_contentType)) = value;
			}
		}

		// Token: 0x04002166 RID: 8550
		private static readonly IntPtr NativeFieldInfoPtr_isDefault;

		// Token: 0x04002167 RID: 8551
		private static readonly IntPtr NativeFieldInfoPtr_isNil;

		// Token: 0x04002168 RID: 8552
		private static readonly IntPtr NativeFieldInfoPtr_schemaElement;

		// Token: 0x04002169 RID: 8553
		private static readonly IntPtr NativeFieldInfoPtr_schemaAttribute;

		// Token: 0x0400216A RID: 8554
		private static readonly IntPtr NativeFieldInfoPtr_schemaType;

		// Token: 0x0400216B RID: 8555
		private static readonly IntPtr NativeFieldInfoPtr_memberType;

		// Token: 0x0400216C RID: 8556
		private static readonly IntPtr NativeFieldInfoPtr_validity;

		// Token: 0x0400216D RID: 8557
		private static readonly IntPtr NativeFieldInfoPtr_contentType;

		// Token: 0x0400216E RID: 8558
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400216F RID: 8559
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaValidity_0;

		// Token: 0x04002170 RID: 8560
		private static readonly IntPtr NativeMethodInfoPtr_get_Validity_Public_Virtual_Final_New_get_XmlSchemaValidity_0;

		// Token: 0x04002171 RID: 8561
		private static readonly IntPtr NativeMethodInfoPtr_set_Validity_Public_set_Void_XmlSchemaValidity_0;

		// Token: 0x04002172 RID: 8562
		private static readonly IntPtr NativeMethodInfoPtr_get_IsDefault_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04002173 RID: 8563
		private static readonly IntPtr NativeMethodInfoPtr_set_IsDefault_Public_set_Void_Boolean_0;

		// Token: 0x04002174 RID: 8564
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNil_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04002175 RID: 8565
		private static readonly IntPtr NativeMethodInfoPtr_set_IsNil_Public_set_Void_Boolean_0;

		// Token: 0x04002176 RID: 8566
		private static readonly IntPtr NativeMethodInfoPtr_get_MemberType_Public_Virtual_Final_New_get_XmlSchemaSimpleType_0;

		// Token: 0x04002177 RID: 8567
		private static readonly IntPtr NativeMethodInfoPtr_set_MemberType_Public_set_Void_XmlSchemaSimpleType_0;

		// Token: 0x04002178 RID: 8568
		private static readonly IntPtr NativeMethodInfoPtr_get_SchemaType_Public_Virtual_Final_New_get_XmlSchemaType_0;

		// Token: 0x04002179 RID: 8569
		private static readonly IntPtr NativeMethodInfoPtr_set_SchemaType_Public_set_Void_XmlSchemaType_0;

		// Token: 0x0400217A RID: 8570
		private static readonly IntPtr NativeMethodInfoPtr_get_SchemaElement_Public_Virtual_Final_New_get_XmlSchemaElement_0;

		// Token: 0x0400217B RID: 8571
		private static readonly IntPtr NativeMethodInfoPtr_set_SchemaElement_Public_set_Void_XmlSchemaElement_0;

		// Token: 0x0400217C RID: 8572
		private static readonly IntPtr NativeMethodInfoPtr_get_SchemaAttribute_Public_Virtual_Final_New_get_XmlSchemaAttribute_0;

		// Token: 0x0400217D RID: 8573
		private static readonly IntPtr NativeMethodInfoPtr_set_SchemaAttribute_Public_set_Void_XmlSchemaAttribute_0;

		// Token: 0x0400217E RID: 8574
		private static readonly IntPtr NativeMethodInfoPtr_get_ContentType_Public_get_XmlSchemaContentType_0;

		// Token: 0x0400217F RID: 8575
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlType_Internal_get_XmlSchemaType_0;

		// Token: 0x04002180 RID: 8576
		private static readonly IntPtr NativeMethodInfoPtr_get_HasDefaultValue_Internal_get_Boolean_0;

		// Token: 0x04002181 RID: 8577
		private static readonly IntPtr NativeMethodInfoPtr_get_IsUnionType_Internal_get_Boolean_0;

		// Token: 0x04002182 RID: 8578
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Internal_Void_0;
	}
}
