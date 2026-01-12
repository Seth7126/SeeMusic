using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;
using Il2CppSystem.Xml.Schema;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x02000102 RID: 258
	public class TypeData : Object
	{
		// Token: 0x06001543 RID: 5443 RVA: 0x00077FE4 File Offset: 0x000761E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 514481, XrefRangeEnd = 514482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TypeData(Type type, string elementName, bool isPrimitive)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeData>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(elementName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isPrimitive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeData.NativeMethodInfoPtr__ctor_Public_Void_Type_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001544 RID: 5444 RVA: 0x00078074 File Offset: 0x00076274
		[CallerCount(54)]
		[CachedScanResults(RefRangeStart = 514550, RefRangeEnd = 514604, XrefRangeStart = 514482, XrefRangeEnd = 514550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TypeData(Type type, string elementName, bool isPrimitive, TypeData mappedType, XmlSchemaPatternFacet facet)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeData>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(elementName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isPrimitive;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mappedType);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(facet);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeData.NativeMethodInfoPtr__ctor_Public_Void_Type_String_Boolean_TypeData_XmlSchemaPatternFacet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001545 RID: 5445 RVA: 0x00078134 File Offset: 0x00076334
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 514604, XrefRangeEnd = 514610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LookupTypeConvertor()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeData.NativeMethodInfoPtr_LookupTypeConvertor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001546 RID: 5446 RVA: 0x00078178 File Offset: 0x00076378
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 514618, RefRangeEnd = 514619, XrefRangeStart = 514610, XrefRangeEnd = 514618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConvertForAssignment(ref Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(value);
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TypeData.NativeMethodInfoPtr_ConvertForAssignment_Internal_Void_byref_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				value = ((intPtr4 == 0) ? null : new Object(intPtr4));
			}
		}

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x06001547 RID: 5447 RVA: 0x000781F4 File Offset: 0x000763F4
		public unsafe string TypeName
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeData.NativeMethodInfoPtr_get_TypeName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x06001548 RID: 5448 RVA: 0x00078240 File Offset: 0x00076440
		public unsafe string XmlType
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeData.NativeMethodInfoPtr_get_XmlType_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x06001549 RID: 5449 RVA: 0x0007828C File Offset: 0x0007648C
		public unsafe Type Type
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeData.NativeMethodInfoPtr_get_Type_Public_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x0600154A RID: 5450 RVA: 0x000782E4 File Offset: 0x000764E4
		public unsafe string FullTypeName
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeData.NativeMethodInfoPtr_get_FullTypeName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x0600154B RID: 5451 RVA: 0x00078330 File Offset: 0x00076530
		public unsafe SchemaTypes SchemaType
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeData.NativeMethodInfoPtr_get_SchemaType_Public_get_SchemaTypes_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x0600154C RID: 5452 RVA: 0x00078380 File Offset: 0x00076580
		public unsafe bool IsListType
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 514619, RefRangeEnd = 514621, XrefRangeStart = 514619, XrefRangeEnd = 514619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeData.NativeMethodInfoPtr_get_IsListType_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x0600154D RID: 5453 RVA: 0x000783D0 File Offset: 0x000765D0
		public unsafe bool IsComplexType
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 514621, RefRangeEnd = 514627, XrefRangeStart = 514621, XrefRangeEnd = 514621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeData.NativeMethodInfoPtr_get_IsComplexType_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x0600154E RID: 5454 RVA: 0x00078420 File Offset: 0x00076620
		public unsafe bool IsValueType
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 514631, RefRangeEnd = 514632, XrefRangeStart = 514627, XrefRangeEnd = 514631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeData.NativeMethodInfoPtr_get_IsValueType_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x0600154F RID: 5455 RVA: 0x00078470 File Offset: 0x00076670
		// (set) Token: 0x06001550 RID: 5456 RVA: 0x000784C0 File Offset: 0x000766C0
		public unsafe bool IsNullable
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 514640, RefRangeEnd = 514645, XrefRangeStart = 514632, XrefRangeEnd = 514640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeData.NativeMethodInfoPtr_get_IsNullable_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeData.NativeMethodInfoPtr_set_IsNullable_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x06001551 RID: 5457 RVA: 0x00078514 File Offset: 0x00076714
		public unsafe TypeData ListItemTypeData
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 514658, RefRangeEnd = 514660, XrefRangeStart = 514645, XrefRangeEnd = 514658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeData.NativeMethodInfoPtr_get_ListItemTypeData_Public_get_TypeData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeData>(intPtr3) : null;
			}
		}

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x06001552 RID: 5458 RVA: 0x0007856C File Offset: 0x0007676C
		public unsafe Type ListItemType
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 514744, RefRangeEnd = 514750, XrefRangeStart = 514660, XrefRangeEnd = 514744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeData.NativeMethodInfoPtr_get_ListItemType_Public_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x06001553 RID: 5459 RVA: 0x000785C4 File Offset: 0x000767C4
		public unsafe bool IsXsdType
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 514750, RefRangeEnd = 514753, XrefRangeStart = 514750, XrefRangeEnd = 514750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeData.NativeMethodInfoPtr_get_IsXsdType_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x06001554 RID: 5460 RVA: 0x00078614 File Offset: 0x00076814
		public unsafe bool HasPublicConstructor
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeData.NativeMethodInfoPtr_get_HasPublicConstructor_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001555 RID: 5461 RVA: 0x00078664 File Offset: 0x00076864
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 514761, RefRangeEnd = 514762, XrefRangeStart = 514753, XrefRangeEnd = 514761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PropertyInfo GetIndexerProperty(Type collectionType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(collectionType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeData.NativeMethodInfoPtr_GetIndexerProperty_Public_Static_PropertyInfo_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06001556 RID: 5462 RVA: 0x000786C4 File Offset: 0x000768C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 514762, XrefRangeEnd = 514773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static InvalidOperationException CreateMissingAddMethodException(Type type, string inheritFrom, Type argumentType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(inheritFrom);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(argumentType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeData.NativeMethodInfoPtr_CreateMissingAddMethodException_Private_Static_InvalidOperationException_Type_String_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<InvalidOperationException>(intPtr3) : null;
		}

		// Token: 0x06001557 RID: 5463 RVA: 0x00078754 File Offset: 0x00076954
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 514784, RefRangeEnd = 514786, XrefRangeStart = 514773, XrefRangeEnd = 514784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetGenericListItemType(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeData.NativeMethodInfoPtr_GetGenericListItemType_Internal_Static_Type_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06001558 RID: 5464 RVA: 0x000787B4 File Offset: 0x000769B4
		// Note: this type is marked as 'beforefieldinit'.
		static TypeData()
		{
			Il2CppClassPointerStore<TypeData>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "TypeData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeData>.NativeClassPtr);
			TypeData.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeData>.NativeClassPtr, "type");
			TypeData.NativeFieldInfoPtr_elementName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeData>.NativeClassPtr, "elementName");
			TypeData.NativeFieldInfoPtr_sType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeData>.NativeClassPtr, "sType");
			TypeData.NativeFieldInfoPtr_listItemType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeData>.NativeClassPtr, "listItemType");
			TypeData.NativeFieldInfoPtr_typeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeData>.NativeClassPtr, "typeName");
			TypeData.NativeFieldInfoPtr_fullTypeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeData>.NativeClassPtr, "fullTypeName");
			TypeData.NativeFieldInfoPtr_listItemTypeData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeData>.NativeClassPtr, "listItemTypeData");
			TypeData.NativeFieldInfoPtr_mappedType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeData>.NativeClassPtr, "mappedType");
			TypeData.NativeFieldInfoPtr_facet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeData>.NativeClassPtr, "facet");
			TypeData.NativeFieldInfoPtr_typeConvertor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeData>.NativeClassPtr, "typeConvertor");
			TypeData.NativeFieldInfoPtr_hasPublicConstructor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeData>.NativeClassPtr, "hasPublicConstructor");
			TypeData.NativeFieldInfoPtr_nullableOverride = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeData>.NativeClassPtr, "nullableOverride");
			TypeData.NativeFieldInfoPtr_keywords = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeData>.NativeClassPtr, "keywords");
			TypeData.NativeMethodInfoPtr__ctor_Public_Void_Type_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeData>.NativeClassPtr, 100666382);
			TypeData.NativeMethodInfoPtr__ctor_Public_Void_Type_String_Boolean_TypeData_XmlSchemaPatternFacet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeData>.NativeClassPtr, 100666383);
			TypeData.NativeMethodInfoPtr_LookupTypeConvertor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeData>.NativeClassPtr, 100666384);
			TypeData.NativeMethodInfoPtr_ConvertForAssignment_Internal_Void_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeData>.NativeClassPtr, 100666385);
			TypeData.NativeMethodInfoPtr_get_TypeName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeData>.NativeClassPtr, 100666386);
			TypeData.NativeMethodInfoPtr_get_XmlType_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeData>.NativeClassPtr, 100666387);
			TypeData.NativeMethodInfoPtr_get_Type_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeData>.NativeClassPtr, 100666388);
			TypeData.NativeMethodInfoPtr_get_FullTypeName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeData>.NativeClassPtr, 100666389);
			TypeData.NativeMethodInfoPtr_get_SchemaType_Public_get_SchemaTypes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeData>.NativeClassPtr, 100666390);
			TypeData.NativeMethodInfoPtr_get_IsListType_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeData>.NativeClassPtr, 100666391);
			TypeData.NativeMethodInfoPtr_get_IsComplexType_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeData>.NativeClassPtr, 100666392);
			TypeData.NativeMethodInfoPtr_get_IsValueType_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeData>.NativeClassPtr, 100666393);
			TypeData.NativeMethodInfoPtr_get_IsNullable_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeData>.NativeClassPtr, 100666394);
			TypeData.NativeMethodInfoPtr_set_IsNullable_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeData>.NativeClassPtr, 100666395);
			TypeData.NativeMethodInfoPtr_get_ListItemTypeData_Public_get_TypeData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeData>.NativeClassPtr, 100666396);
			TypeData.NativeMethodInfoPtr_get_ListItemType_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeData>.NativeClassPtr, 100666397);
			TypeData.NativeMethodInfoPtr_get_IsXsdType_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeData>.NativeClassPtr, 100666398);
			TypeData.NativeMethodInfoPtr_get_HasPublicConstructor_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeData>.NativeClassPtr, 100666399);
			TypeData.NativeMethodInfoPtr_GetIndexerProperty_Public_Static_PropertyInfo_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeData>.NativeClassPtr, 100666400);
			TypeData.NativeMethodInfoPtr_CreateMissingAddMethodException_Private_Static_InvalidOperationException_Type_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeData>.NativeClassPtr, 100666401);
			TypeData.NativeMethodInfoPtr_GetGenericListItemType_Internal_Static_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeData>.NativeClassPtr, 100666402);
		}

		// Token: 0x06001559 RID: 5465 RVA: 0x000021EC File Offset: 0x000003EC
		public TypeData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x0600155A RID: 5466 RVA: 0x00078A8C File Offset: 0x00076C8C
		// (set) Token: 0x0600155B RID: 5467 RVA: 0x00078AC0 File Offset: 0x00076CC0
		public unsafe Type type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeData.NativeFieldInfoPtr_type);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeData.NativeFieldInfoPtr_type), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x0600155C RID: 5468 RVA: 0x00078AE8 File Offset: 0x00076CE8
		// (set) Token: 0x0600155D RID: 5469 RVA: 0x00078B11 File Offset: 0x00076D11
		public unsafe string elementName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeData.NativeFieldInfoPtr_elementName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeData.NativeFieldInfoPtr_elementName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x0600155E RID: 5470 RVA: 0x00078B38 File Offset: 0x00076D38
		// (set) Token: 0x0600155F RID: 5471 RVA: 0x00078B60 File Offset: 0x00076D60
		public unsafe SchemaTypes sType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeData.NativeFieldInfoPtr_sType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeData.NativeFieldInfoPtr_sType)) = value;
			}
		}

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x06001560 RID: 5472 RVA: 0x00078B84 File Offset: 0x00076D84
		// (set) Token: 0x06001561 RID: 5473 RVA: 0x00078BB8 File Offset: 0x00076DB8
		public unsafe Type listItemType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeData.NativeFieldInfoPtr_listItemType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeData.NativeFieldInfoPtr_listItemType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x06001562 RID: 5474 RVA: 0x00078BE0 File Offset: 0x00076DE0
		// (set) Token: 0x06001563 RID: 5475 RVA: 0x00078C09 File Offset: 0x00076E09
		public unsafe string typeName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeData.NativeFieldInfoPtr_typeName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeData.NativeFieldInfoPtr_typeName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x06001564 RID: 5476 RVA: 0x00078C30 File Offset: 0x00076E30
		// (set) Token: 0x06001565 RID: 5477 RVA: 0x00078C59 File Offset: 0x00076E59
		public unsafe string fullTypeName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeData.NativeFieldInfoPtr_fullTypeName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeData.NativeFieldInfoPtr_fullTypeName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x06001566 RID: 5478 RVA: 0x00078C80 File Offset: 0x00076E80
		// (set) Token: 0x06001567 RID: 5479 RVA: 0x00078CB4 File Offset: 0x00076EB4
		public unsafe TypeData listItemTypeData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeData.NativeFieldInfoPtr_listItemTypeData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeData.NativeFieldInfoPtr_listItemTypeData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x06001568 RID: 5480 RVA: 0x00078CDC File Offset: 0x00076EDC
		// (set) Token: 0x06001569 RID: 5481 RVA: 0x00078D10 File Offset: 0x00076F10
		public unsafe TypeData mappedType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeData.NativeFieldInfoPtr_mappedType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeData.NativeFieldInfoPtr_mappedType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x0600156A RID: 5482 RVA: 0x00078D38 File Offset: 0x00076F38
		// (set) Token: 0x0600156B RID: 5483 RVA: 0x00078D6C File Offset: 0x00076F6C
		public unsafe XmlSchemaPatternFacet facet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeData.NativeFieldInfoPtr_facet);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaPatternFacet>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeData.NativeFieldInfoPtr_facet), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x0600156C RID: 5484 RVA: 0x00078D94 File Offset: 0x00076F94
		// (set) Token: 0x0600156D RID: 5485 RVA: 0x00078DC8 File Offset: 0x00076FC8
		public unsafe MethodInfo typeConvertor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeData.NativeFieldInfoPtr_typeConvertor);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeData.NativeFieldInfoPtr_typeConvertor), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x0600156E RID: 5486 RVA: 0x00078DF0 File Offset: 0x00076FF0
		// (set) Token: 0x0600156F RID: 5487 RVA: 0x00078E18 File Offset: 0x00077018
		public unsafe bool hasPublicConstructor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeData.NativeFieldInfoPtr_hasPublicConstructor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeData.NativeFieldInfoPtr_hasPublicConstructor)) = value;
			}
		}

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x06001570 RID: 5488 RVA: 0x00078E3C File Offset: 0x0007703C
		// (set) Token: 0x06001571 RID: 5489 RVA: 0x00078E64 File Offset: 0x00077064
		public unsafe bool nullableOverride
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeData.NativeFieldInfoPtr_nullableOverride);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeData.NativeFieldInfoPtr_nullableOverride)) = value;
			}
		}

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x06001572 RID: 5490 RVA: 0x00078E88 File Offset: 0x00077088
		// (set) Token: 0x06001573 RID: 5491 RVA: 0x00078EB3 File Offset: 0x000770B3
		public unsafe static Il2CppStringArray keywords
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TypeData.NativeFieldInfoPtr_keywords, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TypeData.NativeFieldInfoPtr_keywords, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040011FC RID: 4604
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x040011FD RID: 4605
		private static readonly IntPtr NativeFieldInfoPtr_elementName;

		// Token: 0x040011FE RID: 4606
		private static readonly IntPtr NativeFieldInfoPtr_sType;

		// Token: 0x040011FF RID: 4607
		private static readonly IntPtr NativeFieldInfoPtr_listItemType;

		// Token: 0x04001200 RID: 4608
		private static readonly IntPtr NativeFieldInfoPtr_typeName;

		// Token: 0x04001201 RID: 4609
		private static readonly IntPtr NativeFieldInfoPtr_fullTypeName;

		// Token: 0x04001202 RID: 4610
		private static readonly IntPtr NativeFieldInfoPtr_listItemTypeData;

		// Token: 0x04001203 RID: 4611
		private static readonly IntPtr NativeFieldInfoPtr_mappedType;

		// Token: 0x04001204 RID: 4612
		private static readonly IntPtr NativeFieldInfoPtr_facet;

		// Token: 0x04001205 RID: 4613
		private static readonly IntPtr NativeFieldInfoPtr_typeConvertor;

		// Token: 0x04001206 RID: 4614
		private static readonly IntPtr NativeFieldInfoPtr_hasPublicConstructor;

		// Token: 0x04001207 RID: 4615
		private static readonly IntPtr NativeFieldInfoPtr_nullableOverride;

		// Token: 0x04001208 RID: 4616
		private static readonly IntPtr NativeFieldInfoPtr_keywords;

		// Token: 0x04001209 RID: 4617
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_String_Boolean_0;

		// Token: 0x0400120A RID: 4618
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_String_Boolean_TypeData_XmlSchemaPatternFacet_0;

		// Token: 0x0400120B RID: 4619
		private static readonly IntPtr NativeMethodInfoPtr_LookupTypeConvertor_Private_Void_0;

		// Token: 0x0400120C RID: 4620
		private static readonly IntPtr NativeMethodInfoPtr_ConvertForAssignment_Internal_Void_byref_Object_0;

		// Token: 0x0400120D RID: 4621
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeName_Public_get_String_0;

		// Token: 0x0400120E RID: 4622
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlType_Public_get_String_0;

		// Token: 0x0400120F RID: 4623
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_get_Type_0;

		// Token: 0x04001210 RID: 4624
		private static readonly IntPtr NativeMethodInfoPtr_get_FullTypeName_Public_get_String_0;

		// Token: 0x04001211 RID: 4625
		private static readonly IntPtr NativeMethodInfoPtr_get_SchemaType_Public_get_SchemaTypes_0;

		// Token: 0x04001212 RID: 4626
		private static readonly IntPtr NativeMethodInfoPtr_get_IsListType_Public_get_Boolean_0;

		// Token: 0x04001213 RID: 4627
		private static readonly IntPtr NativeMethodInfoPtr_get_IsComplexType_Public_get_Boolean_0;

		// Token: 0x04001214 RID: 4628
		private static readonly IntPtr NativeMethodInfoPtr_get_IsValueType_Public_get_Boolean_0;

		// Token: 0x04001215 RID: 4629
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNullable_Public_get_Boolean_0;

		// Token: 0x04001216 RID: 4630
		private static readonly IntPtr NativeMethodInfoPtr_set_IsNullable_Public_set_Void_Boolean_0;

		// Token: 0x04001217 RID: 4631
		private static readonly IntPtr NativeMethodInfoPtr_get_ListItemTypeData_Public_get_TypeData_0;

		// Token: 0x04001218 RID: 4632
		private static readonly IntPtr NativeMethodInfoPtr_get_ListItemType_Public_get_Type_0;

		// Token: 0x04001219 RID: 4633
		private static readonly IntPtr NativeMethodInfoPtr_get_IsXsdType_Public_get_Boolean_0;

		// Token: 0x0400121A RID: 4634
		private static readonly IntPtr NativeMethodInfoPtr_get_HasPublicConstructor_Public_get_Boolean_0;

		// Token: 0x0400121B RID: 4635
		private static readonly IntPtr NativeMethodInfoPtr_GetIndexerProperty_Public_Static_PropertyInfo_Type_0;

		// Token: 0x0400121C RID: 4636
		private static readonly IntPtr NativeMethodInfoPtr_CreateMissingAddMethodException_Private_Static_InvalidOperationException_Type_String_Type_0;

		// Token: 0x0400121D RID: 4637
		private static readonly IntPtr NativeMethodInfoPtr_GetGenericListItemType_Internal_Static_Type_Type_0;
	}
}
