using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x0200015D RID: 349
	public class TypedObject : Object
	{
		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x06001B8F RID: 7055 RVA: 0x00098934 File Offset: 0x00096B34
		public unsafe int Dim
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 124166, RefRangeEnd = 124167, XrefRangeStart = 124166, XrefRangeEnd = 124167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypedObject.NativeMethodInfoPtr_get_Dim_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x06001B90 RID: 7056 RVA: 0x00098984 File Offset: 0x00096B84
		public unsafe bool IsList
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypedObject.NativeMethodInfoPtr_get_IsList_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x06001B91 RID: 7057 RVA: 0x000989D4 File Offset: 0x00096BD4
		public unsafe bool IsDecimal
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypedObject.NativeMethodInfoPtr_get_IsDecimal_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170008EE RID: 2286
		// (get) Token: 0x06001B92 RID: 7058 RVA: 0x00098A24 File Offset: 0x00096C24
		public unsafe Il2CppStructArray<Decimal> Dvalue
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypedObject.NativeMethodInfoPtr_get_Dvalue_Public_get_Il2CppStructArray_1_Decimal_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Decimal>>(intPtr3) : null;
			}
		}

		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x06001B93 RID: 7059 RVA: 0x00098A7C File Offset: 0x00096C7C
		public unsafe Object Value
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypedObject.NativeMethodInfoPtr_get_Value_Public_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x06001B94 RID: 7060 RVA: 0x00098AD4 File Offset: 0x00096CD4
		public unsafe XmlSchemaDatatype Type
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypedObject.NativeMethodInfoPtr_get_Type_Public_get_XmlSchemaDatatype_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaDatatype>(intPtr3) : null;
			}
		}

		// Token: 0x06001B95 RID: 7061 RVA: 0x00098B2C File Offset: 0x00096D2C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 523418, RefRangeEnd = 523423, XrefRangeStart = 523407, XrefRangeEnd = 523418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TypedObject(Object obj, string svalue, XmlSchemaDatatype xsdtype)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypedObject>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(svalue);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(xsdtype);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypedObject.NativeMethodInfoPtr__ctor_Public_Void_Object_String_XmlSchemaDatatype_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B96 RID: 7062 RVA: 0x00098BC0 File Offset: 0x00096DC0
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypedObject.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001B97 RID: 7063 RVA: 0x00098C18 File Offset: 0x00096E18
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 523430, RefRangeEnd = 523433, XrefRangeStart = 523423, XrefRangeEnd = 523430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetDecimal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypedObject.NativeMethodInfoPtr_SetDecimal_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B98 RID: 7064 RVA: 0x00098C5C File Offset: 0x00096E5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 523433, XrefRangeEnd = 523437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ListDValueEquals(TypedObject other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypedObject.NativeMethodInfoPtr_ListDValueEquals_Private_Boolean_TypedObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001B99 RID: 7065 RVA: 0x00098CC4 File Offset: 0x00096EC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 523445, RefRangeEnd = 523446, XrefRangeStart = 523437, XrefRangeEnd = 523445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(TypedObject other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypedObject.NativeMethodInfoPtr_Equals_Public_Boolean_TypedObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001B9A RID: 7066 RVA: 0x00098D2C File Offset: 0x00096F2C
		// Note: this type is marked as 'beforefieldinit'.
		static TypedObject()
		{
			Il2CppClassPointerStore<TypedObject>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "TypedObject");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypedObject>.NativeClassPtr);
			TypedObject.NativeFieldInfoPtr_dstruct = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypedObject>.NativeClassPtr, "dstruct");
			TypedObject.NativeFieldInfoPtr_ovalue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypedObject>.NativeClassPtr, "ovalue");
			TypedObject.NativeFieldInfoPtr_svalue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypedObject>.NativeClassPtr, "svalue");
			TypedObject.NativeFieldInfoPtr_xsdtype = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypedObject>.NativeClassPtr, "xsdtype");
			TypedObject.NativeFieldInfoPtr_dim = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypedObject>.NativeClassPtr, "dim");
			TypedObject.NativeFieldInfoPtr_isList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypedObject>.NativeClassPtr, "isList");
			TypedObject.NativeMethodInfoPtr_get_Dim_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypedObject>.NativeClassPtr, 100667135);
			TypedObject.NativeMethodInfoPtr_get_IsList_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypedObject>.NativeClassPtr, 100667136);
			TypedObject.NativeMethodInfoPtr_get_IsDecimal_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypedObject>.NativeClassPtr, 100667137);
			TypedObject.NativeMethodInfoPtr_get_Dvalue_Public_get_Il2CppStructArray_1_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypedObject>.NativeClassPtr, 100667138);
			TypedObject.NativeMethodInfoPtr_get_Value_Public_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypedObject>.NativeClassPtr, 100667139);
			TypedObject.NativeMethodInfoPtr_get_Type_Public_get_XmlSchemaDatatype_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypedObject>.NativeClassPtr, 100667140);
			TypedObject.NativeMethodInfoPtr__ctor_Public_Void_Object_String_XmlSchemaDatatype_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypedObject>.NativeClassPtr, 100667141);
			TypedObject.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypedObject>.NativeClassPtr, 100667142);
			TypedObject.NativeMethodInfoPtr_SetDecimal_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypedObject>.NativeClassPtr, 100667143);
			TypedObject.NativeMethodInfoPtr_ListDValueEquals_Private_Boolean_TypedObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypedObject>.NativeClassPtr, 100667144);
			TypedObject.NativeMethodInfoPtr_Equals_Public_Boolean_TypedObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypedObject>.NativeClassPtr, 100667145);
		}

		// Token: 0x06001B9B RID: 7067 RVA: 0x000021EC File Offset: 0x000003EC
		public TypedObject(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x06001B9C RID: 7068 RVA: 0x00098EB0 File Offset: 0x000970B0
		// (set) Token: 0x06001B9D RID: 7069 RVA: 0x00098EE4 File Offset: 0x000970E4
		public unsafe TypedObject.DecimalStruct dstruct
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypedObject.NativeFieldInfoPtr_dstruct);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypedObject.DecimalStruct>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypedObject.NativeFieldInfoPtr_dstruct), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008E6 RID: 2278
		// (get) Token: 0x06001B9E RID: 7070 RVA: 0x00098F0C File Offset: 0x0009710C
		// (set) Token: 0x06001B9F RID: 7071 RVA: 0x00098F40 File Offset: 0x00097140
		public unsafe Object ovalue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypedObject.NativeFieldInfoPtr_ovalue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypedObject.NativeFieldInfoPtr_ovalue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x06001BA0 RID: 7072 RVA: 0x00098F68 File Offset: 0x00097168
		// (set) Token: 0x06001BA1 RID: 7073 RVA: 0x00098F91 File Offset: 0x00097191
		public unsafe string svalue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypedObject.NativeFieldInfoPtr_svalue);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypedObject.NativeFieldInfoPtr_svalue), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x06001BA2 RID: 7074 RVA: 0x00098FB8 File Offset: 0x000971B8
		// (set) Token: 0x06001BA3 RID: 7075 RVA: 0x00098FEC File Offset: 0x000971EC
		public unsafe XmlSchemaDatatype xsdtype
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypedObject.NativeFieldInfoPtr_xsdtype);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaDatatype>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypedObject.NativeFieldInfoPtr_xsdtype), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x06001BA4 RID: 7076 RVA: 0x00099014 File Offset: 0x00097214
		// (set) Token: 0x06001BA5 RID: 7077 RVA: 0x0009903C File Offset: 0x0009723C
		public unsafe int dim
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypedObject.NativeFieldInfoPtr_dim);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypedObject.NativeFieldInfoPtr_dim)) = value;
			}
		}

		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x06001BA6 RID: 7078 RVA: 0x00099060 File Offset: 0x00097260
		// (set) Token: 0x06001BA7 RID: 7079 RVA: 0x00099088 File Offset: 0x00097288
		public unsafe bool isList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypedObject.NativeFieldInfoPtr_isList);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypedObject.NativeFieldInfoPtr_isList)) = value;
			}
		}

		// Token: 0x0400163D RID: 5693
		private static readonly IntPtr NativeFieldInfoPtr_dstruct;

		// Token: 0x0400163E RID: 5694
		private static readonly IntPtr NativeFieldInfoPtr_ovalue;

		// Token: 0x0400163F RID: 5695
		private static readonly IntPtr NativeFieldInfoPtr_svalue;

		// Token: 0x04001640 RID: 5696
		private static readonly IntPtr NativeFieldInfoPtr_xsdtype;

		// Token: 0x04001641 RID: 5697
		private static readonly IntPtr NativeFieldInfoPtr_dim;

		// Token: 0x04001642 RID: 5698
		private static readonly IntPtr NativeFieldInfoPtr_isList;

		// Token: 0x04001643 RID: 5699
		private static readonly IntPtr NativeMethodInfoPtr_get_Dim_Public_get_Int32_0;

		// Token: 0x04001644 RID: 5700
		private static readonly IntPtr NativeMethodInfoPtr_get_IsList_Public_get_Boolean_0;

		// Token: 0x04001645 RID: 5701
		private static readonly IntPtr NativeMethodInfoPtr_get_IsDecimal_Public_get_Boolean_0;

		// Token: 0x04001646 RID: 5702
		private static readonly IntPtr NativeMethodInfoPtr_get_Dvalue_Public_get_Il2CppStructArray_1_Decimal_0;

		// Token: 0x04001647 RID: 5703
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_Object_0;

		// Token: 0x04001648 RID: 5704
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_get_XmlSchemaDatatype_0;

		// Token: 0x04001649 RID: 5705
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_String_XmlSchemaDatatype_0;

		// Token: 0x0400164A RID: 5706
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x0400164B RID: 5707
		private static readonly IntPtr NativeMethodInfoPtr_SetDecimal_Public_Void_0;

		// Token: 0x0400164C RID: 5708
		private static readonly IntPtr NativeMethodInfoPtr_ListDValueEquals_Private_Boolean_TypedObject_0;

		// Token: 0x0400164D RID: 5709
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Boolean_TypedObject_0;

		// Token: 0x0200015E RID: 350
		public class DecimalStruct : Object
		{
			// Token: 0x170008F3 RID: 2291
			// (get) Token: 0x06001BA8 RID: 7080 RVA: 0x000990AC File Offset: 0x000972AC
			// (set) Token: 0x06001BA9 RID: 7081 RVA: 0x000990FC File Offset: 0x000972FC
			public unsafe bool IsDecimal
			{
				[CallerCount(8)]
				[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypedObject.DecimalStruct.NativeMethodInfoPtr_get_IsDecimal_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypedObject.DecimalStruct.NativeMethodInfoPtr_set_IsDecimal_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x170008F4 RID: 2292
			// (get) Token: 0x06001BAA RID: 7082 RVA: 0x00099150 File Offset: 0x00097350
			public unsafe Il2CppStructArray<Decimal> Dvalue
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypedObject.DecimalStruct.NativeMethodInfoPtr_get_Dvalue_Public_get_Il2CppStructArray_1_Decimal_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Decimal>>(intPtr3) : null;
				}
			}

			// Token: 0x06001BAB RID: 7083 RVA: 0x000991A8 File Offset: 0x000973A8
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 523401, RefRangeEnd = 523402, XrefRangeStart = 523396, XrefRangeEnd = 523401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DecimalStruct()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypedObject.DecimalStruct>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypedObject.DecimalStruct.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001BAC RID: 7084 RVA: 0x000991F4 File Offset: 0x000973F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 523402, XrefRangeEnd = 523407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DecimalStruct(int dim)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypedObject.DecimalStruct>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref dim;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypedObject.DecimalStruct.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001BAD RID: 7085 RVA: 0x00099254 File Offset: 0x00097454
			// Note: this type is marked as 'beforefieldinit'.
			static DecimalStruct()
			{
				Il2CppClassPointerStore<TypedObject.DecimalStruct>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TypedObject>.NativeClassPtr, "DecimalStruct");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypedObject.DecimalStruct>.NativeClassPtr);
				TypedObject.DecimalStruct.NativeFieldInfoPtr_isDecimal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypedObject.DecimalStruct>.NativeClassPtr, "isDecimal");
				TypedObject.DecimalStruct.NativeFieldInfoPtr_dvalue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypedObject.DecimalStruct>.NativeClassPtr, "dvalue");
				TypedObject.DecimalStruct.NativeMethodInfoPtr_get_IsDecimal_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypedObject.DecimalStruct>.NativeClassPtr, 100667146);
				TypedObject.DecimalStruct.NativeMethodInfoPtr_set_IsDecimal_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypedObject.DecimalStruct>.NativeClassPtr, 100667147);
				TypedObject.DecimalStruct.NativeMethodInfoPtr_get_Dvalue_Public_get_Il2CppStructArray_1_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypedObject.DecimalStruct>.NativeClassPtr, 100667148);
				TypedObject.DecimalStruct.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypedObject.DecimalStruct>.NativeClassPtr, 100667149);
				TypedObject.DecimalStruct.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypedObject.DecimalStruct>.NativeClassPtr, 100667150);
			}

			// Token: 0x06001BAE RID: 7086 RVA: 0x000021EC File Offset: 0x000003EC
			public DecimalStruct(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170008F1 RID: 2289
			// (get) Token: 0x06001BAF RID: 7087 RVA: 0x0009930C File Offset: 0x0009750C
			// (set) Token: 0x06001BB0 RID: 7088 RVA: 0x00099334 File Offset: 0x00097534
			public unsafe bool isDecimal
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypedObject.DecimalStruct.NativeFieldInfoPtr_isDecimal);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypedObject.DecimalStruct.NativeFieldInfoPtr_isDecimal)) = value;
				}
			}

			// Token: 0x170008F2 RID: 2290
			// (get) Token: 0x06001BB1 RID: 7089 RVA: 0x00099358 File Offset: 0x00097558
			// (set) Token: 0x06001BB2 RID: 7090 RVA: 0x0009938C File Offset: 0x0009758C
			public unsafe Il2CppStructArray<Decimal> dvalue
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypedObject.DecimalStruct.NativeFieldInfoPtr_dvalue);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Decimal>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypedObject.DecimalStruct.NativeFieldInfoPtr_dvalue), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400164E RID: 5710
			private static readonly IntPtr NativeFieldInfoPtr_isDecimal;

			// Token: 0x0400164F RID: 5711
			private static readonly IntPtr NativeFieldInfoPtr_dvalue;

			// Token: 0x04001650 RID: 5712
			private static readonly IntPtr NativeMethodInfoPtr_get_IsDecimal_Public_get_Boolean_0;

			// Token: 0x04001651 RID: 5713
			private static readonly IntPtr NativeMethodInfoPtr_set_IsDecimal_Public_set_Void_Boolean_0;

			// Token: 0x04001652 RID: 5714
			private static readonly IntPtr NativeMethodInfoPtr_get_Dvalue_Public_get_Il2CppStructArray_1_Decimal_0;

			// Token: 0x04001653 RID: 5715
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001654 RID: 5716
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;
		}
	}
}
