using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x02000104 RID: 260
	public class TypeTranslator : Object
	{
		// Token: 0x0600157F RID: 5503 RVA: 0x00079220 File Offset: 0x00077420
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 514854, RefRangeEnd = 514870, XrefRangeStart = 514850, XrefRangeEnd = 514854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeData GetTypeData(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeTranslator.NativeMethodInfoPtr_GetTypeData_Public_Static_TypeData_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeData>(intPtr3) : null;
			}
		}

		// Token: 0x06001580 RID: 5504 RVA: 0x00079280 File Offset: 0x00077480
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 514910, RefRangeEnd = 514920, XrefRangeStart = 514870, XrefRangeEnd = 514910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeData GetTypeData(Type runtimeType, string xmlDataType, bool underlyingEnumType = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(runtimeType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(xmlDataType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref underlyingEnumType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeTranslator.NativeMethodInfoPtr_GetTypeData_Public_Static_TypeData_Type_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeData>(intPtr3) : null;
		}

		// Token: 0x06001581 RID: 5505 RVA: 0x0007930C File Offset: 0x0007750C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 514924, RefRangeEnd = 514925, XrefRangeStart = 514920, XrefRangeEnd = 514924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeData GetPrimitiveTypeData(string typeName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(typeName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeTranslator.NativeMethodInfoPtr_GetPrimitiveTypeData_Public_Static_TypeData_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeData>(intPtr3) : null;
			}
		}

		// Token: 0x06001582 RID: 5506 RVA: 0x0007936C File Offset: 0x0007756C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 514932, RefRangeEnd = 514934, XrefRangeStart = 514925, XrefRangeEnd = 514932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeData GetPrimitiveTypeData(string typeName, bool nullable)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(typeName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nullable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeTranslator.NativeMethodInfoPtr_GetPrimitiveTypeData_Public_Static_TypeData_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeData>(intPtr3) : null;
		}

		// Token: 0x06001583 RID: 5507 RVA: 0x000793E0 File Offset: 0x000775E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 514940, RefRangeEnd = 514941, XrefRangeStart = 514934, XrefRangeEnd = 514940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeData FindPrimitiveTypeData(string typeName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(typeName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeTranslator.NativeMethodInfoPtr_FindPrimitiveTypeData_Public_Static_TypeData_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeData>(intPtr3) : null;
			}
		}

		// Token: 0x06001584 RID: 5508 RVA: 0x00079440 File Offset: 0x00077640
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 514955, RefRangeEnd = 514959, XrefRangeStart = 514941, XrefRangeEnd = 514955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetArrayName(string elemName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(elemName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeTranslator.NativeMethodInfoPtr_GetArrayName_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001585 RID: 5509 RVA: 0x00079494 File Offset: 0x00077694
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 515590, RefRangeEnd = 515593, XrefRangeStart = 514959, XrefRangeEnd = 515590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ParseArrayType(string arrayType, out string type, out string ns, out string dimensions)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(arrayType);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			ref IntPtr ptr4 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr3 = 0;
			ptr4 = &intPtr3;
			IntPtr intPtr5;
			IntPtr intPtr4 = IL2CPP.il2cpp_runtime_invoke(TypeTranslator.NativeMethodInfoPtr_ParseArrayType_Public_Static_Void_String_byref_String_byref_String_byref_String_0, 0, (void**)ptr, ref intPtr5);
			Il2CppException.RaiseExceptionIfNecessary(intPtr5);
			type = IL2CPP.Il2CppStringToManaged(intPtr);
			ns = IL2CPP.Il2CppStringToManaged(intPtr2);
			dimensions = IL2CPP.Il2CppStringToManaged(intPtr3);
		}

		// Token: 0x06001586 RID: 5510 RVA: 0x00079554 File Offset: 0x00077754
		// Note: this type is marked as 'beforefieldinit'.
		static TypeTranslator()
		{
			Il2CppClassPointerStore<TypeTranslator>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "TypeTranslator");
			TypeTranslator.NativeFieldInfoPtr_nameCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeTranslator>.NativeClassPtr, "nameCache");
			TypeTranslator.NativeFieldInfoPtr_primitiveTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeTranslator>.NativeClassPtr, "primitiveTypes");
			TypeTranslator.NativeFieldInfoPtr_primitiveArrayTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeTranslator>.NativeClassPtr, "primitiveArrayTypes");
			TypeTranslator.NativeFieldInfoPtr_nullableTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeTranslator>.NativeClassPtr, "nullableTypes");
			TypeTranslator.NativeMethodInfoPtr_GetTypeData_Public_Static_TypeData_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeTranslator>.NativeClassPtr, 100666410);
			TypeTranslator.NativeMethodInfoPtr_GetTypeData_Public_Static_TypeData_Type_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeTranslator>.NativeClassPtr, 100666411);
			TypeTranslator.NativeMethodInfoPtr_GetPrimitiveTypeData_Public_Static_TypeData_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeTranslator>.NativeClassPtr, 100666412);
			TypeTranslator.NativeMethodInfoPtr_GetPrimitiveTypeData_Public_Static_TypeData_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeTranslator>.NativeClassPtr, 100666413);
			TypeTranslator.NativeMethodInfoPtr_FindPrimitiveTypeData_Public_Static_TypeData_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeTranslator>.NativeClassPtr, 100666414);
			TypeTranslator.NativeMethodInfoPtr_GetArrayName_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeTranslator>.NativeClassPtr, 100666415);
			TypeTranslator.NativeMethodInfoPtr_ParseArrayType_Public_Static_Void_String_byref_String_byref_String_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeTranslator>.NativeClassPtr, 100666416);
		}

		// Token: 0x06001587 RID: 5511 RVA: 0x000021EC File Offset: 0x000003EC
		public TypeTranslator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x06001588 RID: 5512 RVA: 0x00079658 File Offset: 0x00077858
		// (set) Token: 0x06001589 RID: 5513 RVA: 0x00079683 File Offset: 0x00077883
		public unsafe static Hashtable nameCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TypeTranslator.NativeFieldInfoPtr_nameCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TypeTranslator.NativeFieldInfoPtr_nameCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x0600158A RID: 5514 RVA: 0x00079698 File Offset: 0x00077898
		// (set) Token: 0x0600158B RID: 5515 RVA: 0x000796C3 File Offset: 0x000778C3
		public unsafe static Hashtable primitiveTypes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TypeTranslator.NativeFieldInfoPtr_primitiveTypes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TypeTranslator.NativeFieldInfoPtr_primitiveTypes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x0600158C RID: 5516 RVA: 0x000796D8 File Offset: 0x000778D8
		// (set) Token: 0x0600158D RID: 5517 RVA: 0x00079703 File Offset: 0x00077903
		public unsafe static Hashtable primitiveArrayTypes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TypeTranslator.NativeFieldInfoPtr_primitiveArrayTypes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TypeTranslator.NativeFieldInfoPtr_primitiveArrayTypes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x0600158E RID: 5518 RVA: 0x00079718 File Offset: 0x00077918
		// (set) Token: 0x0600158F RID: 5519 RVA: 0x00079743 File Offset: 0x00077943
		public unsafe static Hashtable nullableTypes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TypeTranslator.NativeFieldInfoPtr_nullableTypes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TypeTranslator.NativeFieldInfoPtr_nullableTypes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001225 RID: 4645
		private static readonly IntPtr NativeFieldInfoPtr_nameCache;

		// Token: 0x04001226 RID: 4646
		private static readonly IntPtr NativeFieldInfoPtr_primitiveTypes;

		// Token: 0x04001227 RID: 4647
		private static readonly IntPtr NativeFieldInfoPtr_primitiveArrayTypes;

		// Token: 0x04001228 RID: 4648
		private static readonly IntPtr NativeFieldInfoPtr_nullableTypes;

		// Token: 0x04001229 RID: 4649
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeData_Public_Static_TypeData_Type_0;

		// Token: 0x0400122A RID: 4650
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeData_Public_Static_TypeData_Type_String_Boolean_0;

		// Token: 0x0400122B RID: 4651
		private static readonly IntPtr NativeMethodInfoPtr_GetPrimitiveTypeData_Public_Static_TypeData_String_0;

		// Token: 0x0400122C RID: 4652
		private static readonly IntPtr NativeMethodInfoPtr_GetPrimitiveTypeData_Public_Static_TypeData_String_Boolean_0;

		// Token: 0x0400122D RID: 4653
		private static readonly IntPtr NativeMethodInfoPtr_FindPrimitiveTypeData_Public_Static_TypeData_String_0;

		// Token: 0x0400122E RID: 4654
		private static readonly IntPtr NativeMethodInfoPtr_GetArrayName_Public_Static_String_String_0;

		// Token: 0x0400122F RID: 4655
		private static readonly IntPtr NativeMethodInfoPtr_ParseArrayType_Public_Static_Void_String_byref_String_byref_String_byref_String_0;
	}
}
