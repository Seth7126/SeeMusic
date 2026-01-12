using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x020000B7 RID: 183
	public static class TypeExtensions : Object
	{
		// Token: 0x06000814 RID: 2068 RVA: 0x0002D23C File Offset: 0x0002B43C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 887513, RefRangeEnd = 887515, XrefRangeStart = 887512, XrefRangeEnd = 887513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MemberTypes MemberType(this MemberInfo memberInfo)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(memberInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeExtensions.NativeMethodInfoPtr_MemberType_Public_Static_MemberTypes_MemberInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x0002D294 File Offset: 0x0002B494
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 887515, XrefRangeEnd = 887516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ContainsGenericParameters(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeExtensions.NativeMethodInfoPtr_ContainsGenericParameters_Public_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x0002D2EC File Offset: 0x0002B4EC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 887518, RefRangeEnd = 887521, XrefRangeStart = 887516, XrefRangeEnd = 887518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsInterface(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeExtensions.NativeMethodInfoPtr_IsInterface_Public_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x0002D344 File Offset: 0x0002B544
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 887522, RefRangeEnd = 887526, XrefRangeStart = 887521, XrefRangeEnd = 887522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsGenericType(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeExtensions.NativeMethodInfoPtr_IsGenericType_Public_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x0002D39C File Offset: 0x0002B59C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 887526, XrefRangeEnd = 887527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsGenericTypeDefinition(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeExtensions.NativeMethodInfoPtr_IsGenericTypeDefinition_Public_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x0002D3F4 File Offset: 0x0002B5F4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 887528, RefRangeEnd = 887532, XrefRangeStart = 887527, XrefRangeEnd = 887528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type BaseType(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeExtensions.NativeMethodInfoPtr_BaseType_Public_Static_Type_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x0002D454 File Offset: 0x0002B654
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 887533, RefRangeEnd = 887536, XrefRangeStart = 887532, XrefRangeEnd = 887533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Assembly Assembly(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeExtensions.NativeMethodInfoPtr_Assembly_Public_Static_Assembly_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Assembly>(intPtr3) : null;
			}
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x0002D4B4 File Offset: 0x0002B6B4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 887537, RefRangeEnd = 887540, XrefRangeStart = 887536, XrefRangeEnd = 887537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsEnum(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeExtensions.NativeMethodInfoPtr_IsEnum_Public_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600081C RID: 2076 RVA: 0x0002D50C File Offset: 0x0002B70C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 887540, XrefRangeEnd = 887542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsClass(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeExtensions.NativeMethodInfoPtr_IsClass_Public_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x0002D564 File Offset: 0x0002B764
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 887544, RefRangeEnd = 887549, XrefRangeStart = 887542, XrefRangeEnd = 887544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsSealed(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeExtensions.NativeMethodInfoPtr_IsSealed_Public_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x0002D5BC File Offset: 0x0002B7BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 887549, XrefRangeEnd = 887551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsAbstract(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeExtensions.NativeMethodInfoPtr_IsAbstract_Public_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x0002D614 File Offset: 0x0002B814
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 887553, RefRangeEnd = 887555, XrefRangeStart = 887551, XrefRangeEnd = 887553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsVisible(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeExtensions.NativeMethodInfoPtr_IsVisible_Public_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x0002D66C File Offset: 0x0002B86C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 887557, RefRangeEnd = 887563, XrefRangeStart = 887555, XrefRangeEnd = 887557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsValueType(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeExtensions.NativeMethodInfoPtr_IsValueType_Public_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x0002D6C4 File Offset: 0x0002B8C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 887576, RefRangeEnd = 887577, XrefRangeStart = 887563, XrefRangeEnd = 887576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool AssignableToTypeName(this Type type, string fullTypeName, bool searchInterfaces, out Type match)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(fullTypeName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref searchInterfaces;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TypeExtensions.NativeMethodInfoPtr_AssignableToTypeName_Public_Static_Boolean_Type_String_Boolean_byref_Type_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			match = ((intPtr4 == 0) ? null : new Type(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x0002D778 File Offset: 0x0002B978
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 887578, RefRangeEnd = 887581, XrefRangeStart = 887577, XrefRangeEnd = 887578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool AssignableToTypeName(this Type type, string fullTypeName, bool searchInterfaces)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(fullTypeName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref searchInterfaces;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeExtensions.NativeMethodInfoPtr_AssignableToTypeName_Public_Static_Boolean_Type_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x0002D7FC File Offset: 0x0002B9FC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 887604, RefRangeEnd = 887609, XrefRangeStart = 887581, XrefRangeEnd = 887604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ImplementInterface(this Type type, Type interfaceType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(interfaceType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeExtensions.NativeMethodInfoPtr_ImplementInterface_Public_Static_Boolean_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x0002D86C File Offset: 0x0002BA6C
		// Note: this type is marked as 'beforefieldinit'.
		static TypeExtensions()
		{
			Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Utilities", "TypeExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr);
			TypeExtensions.NativeMethodInfoPtr_MemberType_Public_Static_MemberTypes_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr, 100664317);
			TypeExtensions.NativeMethodInfoPtr_ContainsGenericParameters_Public_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr, 100664318);
			TypeExtensions.NativeMethodInfoPtr_IsInterface_Public_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr, 100664319);
			TypeExtensions.NativeMethodInfoPtr_IsGenericType_Public_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr, 100664320);
			TypeExtensions.NativeMethodInfoPtr_IsGenericTypeDefinition_Public_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr, 100664321);
			TypeExtensions.NativeMethodInfoPtr_BaseType_Public_Static_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr, 100664322);
			TypeExtensions.NativeMethodInfoPtr_Assembly_Public_Static_Assembly_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr, 100664323);
			TypeExtensions.NativeMethodInfoPtr_IsEnum_Public_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr, 100664324);
			TypeExtensions.NativeMethodInfoPtr_IsClass_Public_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr, 100664325);
			TypeExtensions.NativeMethodInfoPtr_IsSealed_Public_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr, 100664326);
			TypeExtensions.NativeMethodInfoPtr_IsAbstract_Public_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr, 100664327);
			TypeExtensions.NativeMethodInfoPtr_IsVisible_Public_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr, 100664328);
			TypeExtensions.NativeMethodInfoPtr_IsValueType_Public_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr, 100664329);
			TypeExtensions.NativeMethodInfoPtr_AssignableToTypeName_Public_Static_Boolean_Type_String_Boolean_byref_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr, 100664330);
			TypeExtensions.NativeMethodInfoPtr_AssignableToTypeName_Public_Static_Boolean_Type_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr, 100664331);
			TypeExtensions.NativeMethodInfoPtr_ImplementInterface_Public_Static_Boolean_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr, 100664332);
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x00002B3B File Offset: 0x00000D3B
		public TypeExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000657 RID: 1623
		private static readonly IntPtr NativeMethodInfoPtr_MemberType_Public_Static_MemberTypes_MemberInfo_0;

		// Token: 0x04000658 RID: 1624
		private static readonly IntPtr NativeMethodInfoPtr_ContainsGenericParameters_Public_Static_Boolean_Type_0;

		// Token: 0x04000659 RID: 1625
		private static readonly IntPtr NativeMethodInfoPtr_IsInterface_Public_Static_Boolean_Type_0;

		// Token: 0x0400065A RID: 1626
		private static readonly IntPtr NativeMethodInfoPtr_IsGenericType_Public_Static_Boolean_Type_0;

		// Token: 0x0400065B RID: 1627
		private static readonly IntPtr NativeMethodInfoPtr_IsGenericTypeDefinition_Public_Static_Boolean_Type_0;

		// Token: 0x0400065C RID: 1628
		private static readonly IntPtr NativeMethodInfoPtr_BaseType_Public_Static_Type_Type_0;

		// Token: 0x0400065D RID: 1629
		private static readonly IntPtr NativeMethodInfoPtr_Assembly_Public_Static_Assembly_Type_0;

		// Token: 0x0400065E RID: 1630
		private static readonly IntPtr NativeMethodInfoPtr_IsEnum_Public_Static_Boolean_Type_0;

		// Token: 0x0400065F RID: 1631
		private static readonly IntPtr NativeMethodInfoPtr_IsClass_Public_Static_Boolean_Type_0;

		// Token: 0x04000660 RID: 1632
		private static readonly IntPtr NativeMethodInfoPtr_IsSealed_Public_Static_Boolean_Type_0;

		// Token: 0x04000661 RID: 1633
		private static readonly IntPtr NativeMethodInfoPtr_IsAbstract_Public_Static_Boolean_Type_0;

		// Token: 0x04000662 RID: 1634
		private static readonly IntPtr NativeMethodInfoPtr_IsVisible_Public_Static_Boolean_Type_0;

		// Token: 0x04000663 RID: 1635
		private static readonly IntPtr NativeMethodInfoPtr_IsValueType_Public_Static_Boolean_Type_0;

		// Token: 0x04000664 RID: 1636
		private static readonly IntPtr NativeMethodInfoPtr_AssignableToTypeName_Public_Static_Boolean_Type_String_Boolean_byref_Type_0;

		// Token: 0x04000665 RID: 1637
		private static readonly IntPtr NativeMethodInfoPtr_AssignableToTypeName_Public_Static_Boolean_Type_String_Boolean_0;

		// Token: 0x04000666 RID: 1638
		private static readonly IntPtr NativeMethodInfoPtr_ImplementInterface_Public_Static_Boolean_Type_Type_0;
	}
}
