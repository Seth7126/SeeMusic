using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Syntax;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder
{
	// Token: 0x02000025 RID: 37
	public static class SymbolTable : Object
	{
		// Token: 0x0600018D RID: 397 RVA: 0x0000BB44 File Offset: 0x00009D44
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 962523, RefRangeEnd = 962541, XrefRangeStart = 962471, XrefRangeEnd = 962523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PopulateSymbolTableWithName(string name, IEnumerable<Type> typeArguments, Type callingType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArguments);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callingType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_PopulateSymbolTableWithName_Internal_Static_Void_String_IEnumerable_1_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600018E RID: 398 RVA: 0x0000BBC0 File Offset: 0x00009DC0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 962562, RefRangeEnd = 962566, XrefRangeStart = 962541, XrefRangeEnd = 962562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SymWithType LookupMember(string name, Expr callingObject, ParentSymbol context, int arity, MemberLookup mem, bool allowSpecialNames, bool requireInvocable)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callingObject);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arity;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mem);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowSpecialNames;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref requireInvocable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_LookupMember_Internal_Static_SymWithType_String_Expr_ParentSymbol_Int32_MemberLookup_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SymWithType>(intPtr3) : null;
		}

		// Token: 0x0600018F RID: 399 RVA: 0x0000BCA0 File Offset: 0x00009EA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 962566, XrefRangeEnd = 962571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddParameterConversions(MethodBase method)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_AddParameterConversions_Private_Static_Void_MethodBase_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0000BCEC File Offset: 0x00009EEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 962571, XrefRangeEnd = 962576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddNamesOnType(SymbolTable.NameHashKey key)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(key));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_AddNamesOnType_Private_Static_Void_NameHashKey_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000191 RID: 401 RVA: 0x0000BD3C File Offset: 0x00009F3C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 962741, RefRangeEnd = 962743, XrefRangeStart = 962576, XrefRangeEnd = 962741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddNamesInInheritanceHierarchy(string name, List<Type> inheritance)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(inheritance);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_AddNamesInInheritanceHierarchy_Private_Static_Void_String_List_1_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000192 RID: 402 RVA: 0x0000BDA0 File Offset: 0x00009FA0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 962809, RefRangeEnd = 962811, XrefRangeStart = 962743, XrefRangeEnd = 962809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<Type> CreateInheritanceHierarchyList(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_CreateInheritanceHierarchyList_Private_Static_List_1_Type_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<Type>>(intPtr3) : null;
			}
		}

		// Token: 0x06000193 RID: 403 RVA: 0x0000BE00 File Offset: 0x0000A000
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 962811, XrefRangeEnd = 962817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Name GetName(string p)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(p);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_GetName_Private_Static_Name_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Name>(intPtr3) : null;
			}
		}

		// Token: 0x06000194 RID: 404 RVA: 0x0000BE60 File Offset: 0x0000A060
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 962826, RefRangeEnd = 962830, XrefRangeStart = 962817, XrefRangeEnd = 962826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Name GetName(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_GetName_Private_Static_Name_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Name>(intPtr3) : null;
			}
		}

		// Token: 0x06000195 RID: 405 RVA: 0x0000BEC0 File Offset: 0x0000A0C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 962830, XrefRangeEnd = 962837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeArray GetMethodTypeParameters(MethodInfo method, MethodSymbol parent)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_GetMethodTypeParameters_Private_Static_TypeArray_MethodInfo_MethodSymbol_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr3) : null;
		}

		// Token: 0x06000196 RID: 406 RVA: 0x0000BF38 File Offset: 0x0000A138
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 962848, RefRangeEnd = 962849, XrefRangeStart = 962837, XrefRangeEnd = 962848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeArray GetAggregateTypeParameters(Type type, AggregateSymbol agg)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(agg);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_GetAggregateTypeParameters_Private_Static_TypeArray_Type_AggregateSymbol_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr3) : null;
		}

		// Token: 0x06000197 RID: 407 RVA: 0x0000BFB0 File Offset: 0x0000A1B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 962869, RefRangeEnd = 962870, XrefRangeStart = 962849, XrefRangeEnd = 962869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeParameterType LoadClassTypeParameter(AggregateSymbol parent, Type t)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(t);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_LoadClassTypeParameter_Private_Static_TypeParameterType_AggregateSymbol_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeParameterType>(intPtr3) : null;
		}

		// Token: 0x06000198 RID: 408 RVA: 0x0000C028 File Offset: 0x0000A228
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 962882, RefRangeEnd = 962884, XrefRangeStart = 962870, XrefRangeEnd = 962882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool AreTypeParametersEquivalent(Type t1, Type t2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(t2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_AreTypeParametersEquivalent_Private_Static_Boolean_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000199 RID: 409 RVA: 0x0000C098 File Offset: 0x0000A298
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 962892, RefRangeEnd = 962894, XrefRangeStart = 962884, XrefRangeEnd = 962892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetOriginalTypeParameterType(Type t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_GetOriginalTypeParameterType_Private_Static_Type_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x0600019A RID: 410 RVA: 0x0000C0F8 File Offset: 0x0000A2F8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 962903, RefRangeEnd = 962905, XrefRangeStart = 962894, XrefRangeEnd = 962903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeParameterType LoadMethodTypeParameter(MethodSymbol parent, Type t)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(t);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_LoadMethodTypeParameter_Private_Static_TypeParameterType_MethodSymbol_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeParameterType>(intPtr3) : null;
		}

		// Token: 0x0600019B RID: 411 RVA: 0x0000C170 File Offset: 0x0000A370
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 962919, RefRangeEnd = 962921, XrefRangeStart = 962905, XrefRangeEnd = 962919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeParameterType AddTypeParameterToSymbolTable(AggregateSymbol agg, MethodSymbol meth, Type t, bool bIsAggregate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(agg);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(meth);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(t);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bIsAggregate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_AddTypeParameterToSymbolTable_Private_Static_TypeParameterType_AggregateSymbol_MethodSymbol_Type_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeParameterType>(intPtr3) : null;
		}

		// Token: 0x0600019C RID: 412 RVA: 0x0000C214 File Offset: 0x0000A414
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 963019, RefRangeEnd = 963028, XrefRangeStart = 962921, XrefRangeEnd = 963019, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CType LoadSymbolsFromType(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_LoadSymbolsFromType_Private_Static_CType_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
			}
		}

		// Token: 0x0600019D RID: 413 RVA: 0x0000C274 File Offset: 0x0000A474
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 963028, XrefRangeEnd = 963038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeParameterType ProcessMethodTypeParameter(MethodInfo methinfo, Type t, AggregateSymbol parent)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(methinfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(t);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_ProcessMethodTypeParameter_Private_Static_TypeParameterType_MethodInfo_Type_AggregateSymbol_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeParameterType>(intPtr3) : null;
		}

		// Token: 0x0600019E RID: 414 RVA: 0x0000C304 File Offset: 0x0000A504
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 963038, XrefRangeEnd = 963065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CType GetConstructedType(Type type, AggregateSymbol agg)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(agg);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_GetConstructedType_Private_Static_CType_Type_AggregateSymbol_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
		}

		// Token: 0x0600019F RID: 415 RVA: 0x0000C37C File Offset: 0x0000A57C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 963065, XrefRangeEnd = 963071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CType ProcessSpecialTypeInChain(NamespaceOrAggregateSymbol parent, Type t)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(t);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_ProcessSpecialTypeInChain_Private_Static_CType_NamespaceOrAggregateSymbol_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0000C3F4 File Offset: 0x0000A5F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 963128, RefRangeEnd = 963129, XrefRangeStart = 963071, XrefRangeEnd = 963128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<Object> BuildDeclarationChain(Type callingType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callingType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_BuildDeclarationChain_Private_Static_List_1_Object_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<Object>>(intPtr3) : null;
			}
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0000C454 File Offset: 0x0000A654
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 963129, XrefRangeEnd = 963133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AggregateSymbol FindSymForType(Symbol sym, Type t)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sym);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(t);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_FindSymForType_Private_Static_AggregateSymbol_Symbol_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateSymbol>(intPtr3) : null;
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x0000C4CC File Offset: 0x0000A6CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 963149, RefRangeEnd = 963150, XrefRangeStart = 963133, XrefRangeEnd = 963149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static NamespaceSymbol AddNamespaceToSymbolTable(NamespaceOrAggregateSymbol parent, string sz)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(sz);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_AddNamespaceToSymbolTable_Private_Static_NamespaceSymbol_NamespaceOrAggregateSymbol_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<NamespaceSymbol>(intPtr3) : null;
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x0000C544 File Offset: 0x0000A744
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 963161, RefRangeEnd = 963165, XrefRangeStart = 963150, XrefRangeEnd = 963161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<CType> GetCTypeArrayFromTypes(Il2CppReferenceArray<Type> types)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(types);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_GetCTypeArrayFromTypes_Internal_Static_Il2CppReferenceArray_1_CType_Il2CppReferenceArray_1_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CType>>(intPtr3) : null;
			}
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x0000C5A4 File Offset: 0x0000A7A4
		[CallerCount(35)]
		[CachedScanResults(RefRangeStart = 963178, RefRangeEnd = 963213, XrefRangeStart = 963165, XrefRangeEnd = 963178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CType GetCTypeFromType(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_GetCTypeFromType_Internal_Static_CType_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
			}
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0000C604 File Offset: 0x0000A804
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 963330, RefRangeEnd = 963331, XrefRangeStart = 963213, XrefRangeEnd = 963330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AggregateSymbol AddAggregateToSymbolTable(NamespaceOrAggregateSymbol parent, Type type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_AddAggregateToSymbolTable_Private_Static_AggregateSymbol_NamespaceOrAggregateSymbol_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateSymbol>(intPtr3) : null;
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x0000C67C File Offset: 0x0000A87C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 963331, XrefRangeEnd = 963342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetInterfacesOnAggregate(AggregateSymbol aggregate, Type type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(aggregate);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_SetInterfacesOnAggregate_Private_Static_Void_AggregateSymbol_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x0000C6E0 File Offset: 0x0000A8E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 963342, XrefRangeEnd = 963357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static FieldSymbol AddFieldToSymbolTable(FieldInfo fieldInfo, AggregateSymbol aggregate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fieldInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(aggregate);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_AddFieldToSymbolTable_Private_Static_FieldSymbol_FieldInfo_AggregateSymbol_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FieldSymbol>(intPtr3) : null;
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x0000C758 File Offset: 0x0000A958
		public unsafe static Type EventRegistrationTokenType
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 963364, RefRangeEnd = 963365, XrefRangeStart = 963357, XrefRangeEnd = 963364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_get_EventRegistrationTokenType_Internal_Static_get_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x0000C7A0 File Offset: 0x0000A9A0
		public unsafe static Type WindowsRuntimeMarshalType
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 963372, RefRangeEnd = 963373, XrefRangeStart = 963365, XrefRangeEnd = 963372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_get_WindowsRuntimeMarshalType_Internal_Static_get_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060001AA RID: 426 RVA: 0x0000C7E8 File Offset: 0x0000A9E8
		public unsafe static Type EventRegistrationTokenTableType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 963373, XrefRangeEnd = 963380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_get_EventRegistrationTokenTableType_Private_Static_get_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x060001AB RID: 427 RVA: 0x0000C830 File Offset: 0x0000AA30
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 963396, RefRangeEnd = 963402, XrefRangeStart = 963380, XrefRangeEnd = 963396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetTypeByName(ref Type cachedResult, string name)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(cachedResult);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_GetTypeByName_Private_Static_Type_byref_Type_String_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			cachedResult = ((intPtr4 == 0) ? null : new Type(intPtr4));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<Type>(intPtr5) : null;
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0000C8C8 File Offset: 0x0000AAC8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 963472, RefRangeEnd = 963473, XrefRangeStart = 963402, XrefRangeEnd = 963472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddEventToSymbolTable(EventInfo eventInfo, AggregateSymbol aggregate, FieldSymbol addedField)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(aggregate);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(addedField);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_AddEventToSymbolTable_Private_Static_Void_EventInfo_AggregateSymbol_FieldSymbol_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0000C944 File Offset: 0x0000AB44
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 963510, RefRangeEnd = 963512, XrefRangeStart = 963473, XrefRangeEnd = 963510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddPredefinedPropertyToSymbolTable(AggregateSymbol type, Name property)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(property);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_AddPredefinedPropertyToSymbolTable_Internal_Static_Void_AggregateSymbol_Name_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0000C9A8 File Offset: 0x0000ABA8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 963601, RefRangeEnd = 963603, XrefRangeStart = 963512, XrefRangeEnd = 963601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddPropertyToSymbolTable(PropertyInfo property, AggregateSymbol aggregate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(property);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(aggregate);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_AddPropertyToSymbolTable_Private_Static_Void_PropertyInfo_AggregateSymbol_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0000CA0C File Offset: 0x0000AC0C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 963657, RefRangeEnd = 963658, XrefRangeStart = 963603, XrefRangeEnd = 963657, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddPredefinedMethodToSymbolTable(AggregateSymbol type, Name methodName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(methodName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_AddPredefinedMethodToSymbolTable_Internal_Static_Void_AggregateSymbol_Name_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0000CA70 File Offset: 0x0000AC70
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 963668, RefRangeEnd = 963678, XrefRangeStart = 963658, XrefRangeEnd = 963668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodSymbol AddMethodToSymbolTable(MethodBase member, AggregateSymbol callingAggregate, MethodKindEnum kind)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callingAggregate);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref kind;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_AddMethodToSymbolTable_Private_Static_MethodSymbol_MethodBase_AggregateSymbol_MethodKindEnum_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodSymbol>(intPtr3) : null;
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0000CAFC File Offset: 0x0000ACFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 963699, RefRangeEnd = 963700, XrefRangeStart = 963678, XrefRangeEnd = 963699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetParameterDataForMethProp(MethodOrPropertySymbol methProp, Il2CppReferenceArray<ParameterInfo> parameters)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(methProp);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameters);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_SetParameterDataForMethProp_Private_Static_Void_MethodOrPropertySymbol_Il2CppReferenceArray_1_ParameterInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0000CB60 File Offset: 0x0000AD60
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 963835, RefRangeEnd = 963836, XrefRangeStart = 963700, XrefRangeEnd = 963835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetParameterAttributes(MethodOrPropertySymbol methProp, Il2CppReferenceArray<ParameterInfo> parameters, int i)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(methProp);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameters);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_SetParameterAttributes_Private_Static_Void_MethodOrPropertySymbol_Il2CppReferenceArray_1_ParameterInfo_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0000CBD8 File Offset: 0x0000ADD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 963857, RefRangeEnd = 963858, XrefRangeStart = 963836, XrefRangeEnd = 963857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodSymbol FindMatchingMethod(MemberInfo method, AggregateSymbol callingAggregate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callingAggregate);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_FindMatchingMethod_Private_Static_MethodSymbol_MemberInfo_AggregateSymbol_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodSymbol>(intPtr3) : null;
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0000CC50 File Offset: 0x0000AE50
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint GetCountOfModOpts(Il2CppReferenceArray<ParameterInfo> parameters)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parameters);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_GetCountOfModOpts_Private_Static_UInt32_Il2CppReferenceArray_1_ParameterInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0000CCA8 File Offset: 0x0000AEA8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 963887, RefRangeEnd = 963888, XrefRangeStart = 963858, XrefRangeEnd = 963887, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeArray CreateParameterArray(MemberInfo associatedInfo, Il2CppReferenceArray<ParameterInfo> parameters)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(associatedInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameters);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_CreateParameterArray_Private_Static_TypeArray_MemberInfo_Il2CppReferenceArray_1_ParameterInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr3) : null;
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x0000CD20 File Offset: 0x0000AF20
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 963907, RefRangeEnd = 963908, XrefRangeStart = 963888, XrefRangeEnd = 963907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CType GetTypeOfParameter(ParameterInfo p, MemberInfo m)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(m);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_GetTypeOfParameter_Private_Static_CType_ParameterInfo_MemberInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0000CD98 File Offset: 0x0000AF98
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 963911, RefRangeEnd = 963912, XrefRangeStart = 963908, XrefRangeEnd = 963911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool DoesMethodHaveParameterArray(Il2CppReferenceArray<ParameterInfo> parameters)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parameters);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_DoesMethodHaveParameterArray_Private_Static_Boolean_Il2CppReferenceArray_1_ParameterInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x0000CDF0 File Offset: 0x0000AFF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 963912, XrefRangeEnd = 963928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SymWithType GetSlotForOverride(MethodInfo method)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_GetSlotForOverride_Private_Static_SymWithType_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SymWithType>(intPtr3) : null;
			}
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x0000CE50 File Offset: 0x0000B050
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 963949, RefRangeEnd = 963951, XrefRangeStart = 963928, XrefRangeEnd = 963949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodSymbol FindMethodFromMemberInfo(MemberInfo baseMemberInfo)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(baseMemberInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_FindMethodFromMemberInfo_Private_Static_MethodSymbol_MemberInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodSymbol>(intPtr3) : null;
			}
		}

		// Token: 0x060001BA RID: 442 RVA: 0x0000CEB0 File Offset: 0x0000B0B0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 963961, RefRangeEnd = 963963, XrefRangeStart = 963951, XrefRangeEnd = 963961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool AggregateContainsMethod(AggregateSymbol agg, string szName, symbmask_t mask)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(agg);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(szName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_AggregateContainsMethod_Internal_Static_Boolean_AggregateSymbol_String_symbmask_t_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001BB RID: 443 RVA: 0x0000CF34 File Offset: 0x0000B134
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 963976, RefRangeEnd = 963986, XrefRangeStart = 963963, XrefRangeEnd = 963976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddConversionsForType(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_AddConversionsForType_Internal_Static_Void_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0000CF80 File Offset: 0x0000B180
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 964042, RefRangeEnd = 964044, XrefRangeStart = 963986, XrefRangeEnd = 964042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddConversionsForOneType(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_AddConversionsForOneType_Private_Static_Void_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0000CFCC File Offset: 0x0000B1CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 964044, XrefRangeEnd = 964123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsOperator(MethodInfo method)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NativeMethodInfoPtr_IsOperator_Private_Static_Boolean_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0000D024 File Offset: 0x0000B224
		// Note: this type is marked as 'beforefieldinit'.
		static SymbolTable()
		{
			Il2CppClassPointerStore<SymbolTable>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder", "SymbolTable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr);
			SymbolTable.NativeFieldInfoPtr_s_typesWithConversionsLoaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, "s_typesWithConversionsLoaded");
			SymbolTable.NativeFieldInfoPtr_s_namesLoadedForEachType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, "s_namesLoadedForEachType");
			SymbolTable.NativeFieldInfoPtr_s_Sentinel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, "s_Sentinel");
			SymbolTable.NativeFieldInfoPtr_s_EventRegistrationTokenType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, "s_EventRegistrationTokenType");
			SymbolTable.NativeFieldInfoPtr_s_WindowsRuntimeMarshal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, "s_WindowsRuntimeMarshal");
			SymbolTable.NativeFieldInfoPtr_s_EventRegistrationTokenTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, "s_EventRegistrationTokenTable");
			SymbolTable.NativeMethodInfoPtr_PopulateSymbolTableWithName_Internal_Static_Void_String_IEnumerable_1_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663538);
			SymbolTable.NativeMethodInfoPtr_LookupMember_Internal_Static_SymWithType_String_Expr_ParentSymbol_Int32_MemberLookup_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663539);
			SymbolTable.NativeMethodInfoPtr_AddParameterConversions_Private_Static_Void_MethodBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663540);
			SymbolTable.NativeMethodInfoPtr_AddNamesOnType_Private_Static_Void_NameHashKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663541);
			SymbolTable.NativeMethodInfoPtr_AddNamesInInheritanceHierarchy_Private_Static_Void_String_List_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663542);
			SymbolTable.NativeMethodInfoPtr_CreateInheritanceHierarchyList_Private_Static_List_1_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663543);
			SymbolTable.NativeMethodInfoPtr_GetName_Private_Static_Name_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663544);
			SymbolTable.NativeMethodInfoPtr_GetName_Private_Static_Name_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663545);
			SymbolTable.NativeMethodInfoPtr_GetMethodTypeParameters_Private_Static_TypeArray_MethodInfo_MethodSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663546);
			SymbolTable.NativeMethodInfoPtr_GetAggregateTypeParameters_Private_Static_TypeArray_Type_AggregateSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663547);
			SymbolTable.NativeMethodInfoPtr_LoadClassTypeParameter_Private_Static_TypeParameterType_AggregateSymbol_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663548);
			SymbolTable.NativeMethodInfoPtr_AreTypeParametersEquivalent_Private_Static_Boolean_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663549);
			SymbolTable.NativeMethodInfoPtr_GetOriginalTypeParameterType_Private_Static_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663550);
			SymbolTable.NativeMethodInfoPtr_LoadMethodTypeParameter_Private_Static_TypeParameterType_MethodSymbol_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663551);
			SymbolTable.NativeMethodInfoPtr_AddTypeParameterToSymbolTable_Private_Static_TypeParameterType_AggregateSymbol_MethodSymbol_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663552);
			SymbolTable.NativeMethodInfoPtr_LoadSymbolsFromType_Private_Static_CType_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663553);
			SymbolTable.NativeMethodInfoPtr_ProcessMethodTypeParameter_Private_Static_TypeParameterType_MethodInfo_Type_AggregateSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663554);
			SymbolTable.NativeMethodInfoPtr_GetConstructedType_Private_Static_CType_Type_AggregateSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663555);
			SymbolTable.NativeMethodInfoPtr_ProcessSpecialTypeInChain_Private_Static_CType_NamespaceOrAggregateSymbol_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663556);
			SymbolTable.NativeMethodInfoPtr_BuildDeclarationChain_Private_Static_List_1_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663557);
			SymbolTable.NativeMethodInfoPtr_FindSymForType_Private_Static_AggregateSymbol_Symbol_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663558);
			SymbolTable.NativeMethodInfoPtr_AddNamespaceToSymbolTable_Private_Static_NamespaceSymbol_NamespaceOrAggregateSymbol_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663559);
			SymbolTable.NativeMethodInfoPtr_GetCTypeArrayFromTypes_Internal_Static_Il2CppReferenceArray_1_CType_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663560);
			SymbolTable.NativeMethodInfoPtr_GetCTypeFromType_Internal_Static_CType_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663561);
			SymbolTable.NativeMethodInfoPtr_AddAggregateToSymbolTable_Private_Static_AggregateSymbol_NamespaceOrAggregateSymbol_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663562);
			SymbolTable.NativeMethodInfoPtr_SetInterfacesOnAggregate_Private_Static_Void_AggregateSymbol_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663563);
			SymbolTable.NativeMethodInfoPtr_AddFieldToSymbolTable_Private_Static_FieldSymbol_FieldInfo_AggregateSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663564);
			SymbolTable.NativeMethodInfoPtr_get_EventRegistrationTokenType_Internal_Static_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663565);
			SymbolTable.NativeMethodInfoPtr_get_WindowsRuntimeMarshalType_Internal_Static_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663566);
			SymbolTable.NativeMethodInfoPtr_get_EventRegistrationTokenTableType_Private_Static_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663567);
			SymbolTable.NativeMethodInfoPtr_GetTypeByName_Private_Static_Type_byref_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663568);
			SymbolTable.NativeMethodInfoPtr_AddEventToSymbolTable_Private_Static_Void_EventInfo_AggregateSymbol_FieldSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663569);
			SymbolTable.NativeMethodInfoPtr_AddPredefinedPropertyToSymbolTable_Internal_Static_Void_AggregateSymbol_Name_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663570);
			SymbolTable.NativeMethodInfoPtr_AddPropertyToSymbolTable_Private_Static_Void_PropertyInfo_AggregateSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663571);
			SymbolTable.NativeMethodInfoPtr_AddPredefinedMethodToSymbolTable_Internal_Static_Void_AggregateSymbol_Name_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663572);
			SymbolTable.NativeMethodInfoPtr_AddMethodToSymbolTable_Private_Static_MethodSymbol_MethodBase_AggregateSymbol_MethodKindEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663573);
			SymbolTable.NativeMethodInfoPtr_SetParameterDataForMethProp_Private_Static_Void_MethodOrPropertySymbol_Il2CppReferenceArray_1_ParameterInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663574);
			SymbolTable.NativeMethodInfoPtr_SetParameterAttributes_Private_Static_Void_MethodOrPropertySymbol_Il2CppReferenceArray_1_ParameterInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663575);
			SymbolTable.NativeMethodInfoPtr_FindMatchingMethod_Private_Static_MethodSymbol_MemberInfo_AggregateSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663576);
			SymbolTable.NativeMethodInfoPtr_GetCountOfModOpts_Private_Static_UInt32_Il2CppReferenceArray_1_ParameterInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663577);
			SymbolTable.NativeMethodInfoPtr_CreateParameterArray_Private_Static_TypeArray_MemberInfo_Il2CppReferenceArray_1_ParameterInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663578);
			SymbolTable.NativeMethodInfoPtr_GetTypeOfParameter_Private_Static_CType_ParameterInfo_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663579);
			SymbolTable.NativeMethodInfoPtr_DoesMethodHaveParameterArray_Private_Static_Boolean_Il2CppReferenceArray_1_ParameterInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663580);
			SymbolTable.NativeMethodInfoPtr_GetSlotForOverride_Private_Static_SymWithType_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663581);
			SymbolTable.NativeMethodInfoPtr_FindMethodFromMemberInfo_Private_Static_MethodSymbol_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663582);
			SymbolTable.NativeMethodInfoPtr_AggregateContainsMethod_Internal_Static_Boolean_AggregateSymbol_String_symbmask_t_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663583);
			SymbolTable.NativeMethodInfoPtr_AddConversionsForType_Internal_Static_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663584);
			SymbolTable.NativeMethodInfoPtr_AddConversionsForOneType_Private_Static_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663585);
			SymbolTable.NativeMethodInfoPtr_IsOperator_Private_Static_Boolean_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, 100663586);
		}

		// Token: 0x060001BF RID: 447 RVA: 0x000020F4 File Offset: 0x000002F4
		public SymbolTable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001C0 RID: 448 RVA: 0x0000D4A0 File Offset: 0x0000B6A0
		// (set) Token: 0x060001C1 RID: 449 RVA: 0x0000D4CB File Offset: 0x0000B6CB
		public unsafe static HashSet<Type> s_typesWithConversionsLoaded
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SymbolTable.NativeFieldInfoPtr_s_typesWithConversionsLoaded, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<Type>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SymbolTable.NativeFieldInfoPtr_s_typesWithConversionsLoaded, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001C2 RID: 450 RVA: 0x0000D4E0 File Offset: 0x0000B6E0
		// (set) Token: 0x060001C3 RID: 451 RVA: 0x0000D50B File Offset: 0x0000B70B
		public unsafe static HashSet<SymbolTable.NameHashKey> s_namesLoadedForEachType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SymbolTable.NativeFieldInfoPtr_s_namesLoadedForEachType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<SymbolTable.NameHashKey>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SymbolTable.NativeFieldInfoPtr_s_namesLoadedForEachType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001C4 RID: 452 RVA: 0x0000D520 File Offset: 0x0000B720
		// (set) Token: 0x060001C5 RID: 453 RVA: 0x0000D54B File Offset: 0x0000B74B
		public unsafe static Type s_Sentinel
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SymbolTable.NativeFieldInfoPtr_s_Sentinel, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SymbolTable.NativeFieldInfoPtr_s_Sentinel, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x0000D560 File Offset: 0x0000B760
		// (set) Token: 0x060001C7 RID: 455 RVA: 0x0000D58B File Offset: 0x0000B78B
		public unsafe static Type s_EventRegistrationTokenType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SymbolTable.NativeFieldInfoPtr_s_EventRegistrationTokenType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SymbolTable.NativeFieldInfoPtr_s_EventRegistrationTokenType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x0000D5A0 File Offset: 0x0000B7A0
		// (set) Token: 0x060001C9 RID: 457 RVA: 0x0000D5CB File Offset: 0x0000B7CB
		public unsafe static Type s_WindowsRuntimeMarshal
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SymbolTable.NativeFieldInfoPtr_s_WindowsRuntimeMarshal, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SymbolTable.NativeFieldInfoPtr_s_WindowsRuntimeMarshal, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001CA RID: 458 RVA: 0x0000D5E0 File Offset: 0x0000B7E0
		// (set) Token: 0x060001CB RID: 459 RVA: 0x0000D60B File Offset: 0x0000B80B
		public unsafe static Type s_EventRegistrationTokenTable
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SymbolTable.NativeFieldInfoPtr_s_EventRegistrationTokenTable, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SymbolTable.NativeFieldInfoPtr_s_EventRegistrationTokenTable, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000143 RID: 323
		private static readonly IntPtr NativeFieldInfoPtr_s_typesWithConversionsLoaded;

		// Token: 0x04000144 RID: 324
		private static readonly IntPtr NativeFieldInfoPtr_s_namesLoadedForEachType;

		// Token: 0x04000145 RID: 325
		private static readonly IntPtr NativeFieldInfoPtr_s_Sentinel;

		// Token: 0x04000146 RID: 326
		private static readonly IntPtr NativeFieldInfoPtr_s_EventRegistrationTokenType;

		// Token: 0x04000147 RID: 327
		private static readonly IntPtr NativeFieldInfoPtr_s_WindowsRuntimeMarshal;

		// Token: 0x04000148 RID: 328
		private static readonly IntPtr NativeFieldInfoPtr_s_EventRegistrationTokenTable;

		// Token: 0x04000149 RID: 329
		private static readonly IntPtr NativeMethodInfoPtr_PopulateSymbolTableWithName_Internal_Static_Void_String_IEnumerable_1_Type_Type_0;

		// Token: 0x0400014A RID: 330
		private static readonly IntPtr NativeMethodInfoPtr_LookupMember_Internal_Static_SymWithType_String_Expr_ParentSymbol_Int32_MemberLookup_Boolean_Boolean_0;

		// Token: 0x0400014B RID: 331
		private static readonly IntPtr NativeMethodInfoPtr_AddParameterConversions_Private_Static_Void_MethodBase_0;

		// Token: 0x0400014C RID: 332
		private static readonly IntPtr NativeMethodInfoPtr_AddNamesOnType_Private_Static_Void_NameHashKey_0;

		// Token: 0x0400014D RID: 333
		private static readonly IntPtr NativeMethodInfoPtr_AddNamesInInheritanceHierarchy_Private_Static_Void_String_List_1_Type_0;

		// Token: 0x0400014E RID: 334
		private static readonly IntPtr NativeMethodInfoPtr_CreateInheritanceHierarchyList_Private_Static_List_1_Type_Type_0;

		// Token: 0x0400014F RID: 335
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Private_Static_Name_String_0;

		// Token: 0x04000150 RID: 336
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Private_Static_Name_Type_0;

		// Token: 0x04000151 RID: 337
		private static readonly IntPtr NativeMethodInfoPtr_GetMethodTypeParameters_Private_Static_TypeArray_MethodInfo_MethodSymbol_0;

		// Token: 0x04000152 RID: 338
		private static readonly IntPtr NativeMethodInfoPtr_GetAggregateTypeParameters_Private_Static_TypeArray_Type_AggregateSymbol_0;

		// Token: 0x04000153 RID: 339
		private static readonly IntPtr NativeMethodInfoPtr_LoadClassTypeParameter_Private_Static_TypeParameterType_AggregateSymbol_Type_0;

		// Token: 0x04000154 RID: 340
		private static readonly IntPtr NativeMethodInfoPtr_AreTypeParametersEquivalent_Private_Static_Boolean_Type_Type_0;

		// Token: 0x04000155 RID: 341
		private static readonly IntPtr NativeMethodInfoPtr_GetOriginalTypeParameterType_Private_Static_Type_Type_0;

		// Token: 0x04000156 RID: 342
		private static readonly IntPtr NativeMethodInfoPtr_LoadMethodTypeParameter_Private_Static_TypeParameterType_MethodSymbol_Type_0;

		// Token: 0x04000157 RID: 343
		private static readonly IntPtr NativeMethodInfoPtr_AddTypeParameterToSymbolTable_Private_Static_TypeParameterType_AggregateSymbol_MethodSymbol_Type_Boolean_0;

		// Token: 0x04000158 RID: 344
		private static readonly IntPtr NativeMethodInfoPtr_LoadSymbolsFromType_Private_Static_CType_Type_0;

		// Token: 0x04000159 RID: 345
		private static readonly IntPtr NativeMethodInfoPtr_ProcessMethodTypeParameter_Private_Static_TypeParameterType_MethodInfo_Type_AggregateSymbol_0;

		// Token: 0x0400015A RID: 346
		private static readonly IntPtr NativeMethodInfoPtr_GetConstructedType_Private_Static_CType_Type_AggregateSymbol_0;

		// Token: 0x0400015B RID: 347
		private static readonly IntPtr NativeMethodInfoPtr_ProcessSpecialTypeInChain_Private_Static_CType_NamespaceOrAggregateSymbol_Type_0;

		// Token: 0x0400015C RID: 348
		private static readonly IntPtr NativeMethodInfoPtr_BuildDeclarationChain_Private_Static_List_1_Object_Type_0;

		// Token: 0x0400015D RID: 349
		private static readonly IntPtr NativeMethodInfoPtr_FindSymForType_Private_Static_AggregateSymbol_Symbol_Type_0;

		// Token: 0x0400015E RID: 350
		private static readonly IntPtr NativeMethodInfoPtr_AddNamespaceToSymbolTable_Private_Static_NamespaceSymbol_NamespaceOrAggregateSymbol_String_0;

		// Token: 0x0400015F RID: 351
		private static readonly IntPtr NativeMethodInfoPtr_GetCTypeArrayFromTypes_Internal_Static_Il2CppReferenceArray_1_CType_Il2CppReferenceArray_1_Type_0;

		// Token: 0x04000160 RID: 352
		private static readonly IntPtr NativeMethodInfoPtr_GetCTypeFromType_Internal_Static_CType_Type_0;

		// Token: 0x04000161 RID: 353
		private static readonly IntPtr NativeMethodInfoPtr_AddAggregateToSymbolTable_Private_Static_AggregateSymbol_NamespaceOrAggregateSymbol_Type_0;

		// Token: 0x04000162 RID: 354
		private static readonly IntPtr NativeMethodInfoPtr_SetInterfacesOnAggregate_Private_Static_Void_AggregateSymbol_Type_0;

		// Token: 0x04000163 RID: 355
		private static readonly IntPtr NativeMethodInfoPtr_AddFieldToSymbolTable_Private_Static_FieldSymbol_FieldInfo_AggregateSymbol_0;

		// Token: 0x04000164 RID: 356
		private static readonly IntPtr NativeMethodInfoPtr_get_EventRegistrationTokenType_Internal_Static_get_Type_0;

		// Token: 0x04000165 RID: 357
		private static readonly IntPtr NativeMethodInfoPtr_get_WindowsRuntimeMarshalType_Internal_Static_get_Type_0;

		// Token: 0x04000166 RID: 358
		private static readonly IntPtr NativeMethodInfoPtr_get_EventRegistrationTokenTableType_Private_Static_get_Type_0;

		// Token: 0x04000167 RID: 359
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeByName_Private_Static_Type_byref_Type_String_0;

		// Token: 0x04000168 RID: 360
		private static readonly IntPtr NativeMethodInfoPtr_AddEventToSymbolTable_Private_Static_Void_EventInfo_AggregateSymbol_FieldSymbol_0;

		// Token: 0x04000169 RID: 361
		private static readonly IntPtr NativeMethodInfoPtr_AddPredefinedPropertyToSymbolTable_Internal_Static_Void_AggregateSymbol_Name_0;

		// Token: 0x0400016A RID: 362
		private static readonly IntPtr NativeMethodInfoPtr_AddPropertyToSymbolTable_Private_Static_Void_PropertyInfo_AggregateSymbol_0;

		// Token: 0x0400016B RID: 363
		private static readonly IntPtr NativeMethodInfoPtr_AddPredefinedMethodToSymbolTable_Internal_Static_Void_AggregateSymbol_Name_0;

		// Token: 0x0400016C RID: 364
		private static readonly IntPtr NativeMethodInfoPtr_AddMethodToSymbolTable_Private_Static_MethodSymbol_MethodBase_AggregateSymbol_MethodKindEnum_0;

		// Token: 0x0400016D RID: 365
		private static readonly IntPtr NativeMethodInfoPtr_SetParameterDataForMethProp_Private_Static_Void_MethodOrPropertySymbol_Il2CppReferenceArray_1_ParameterInfo_0;

		// Token: 0x0400016E RID: 366
		private static readonly IntPtr NativeMethodInfoPtr_SetParameterAttributes_Private_Static_Void_MethodOrPropertySymbol_Il2CppReferenceArray_1_ParameterInfo_Int32_0;

		// Token: 0x0400016F RID: 367
		private static readonly IntPtr NativeMethodInfoPtr_FindMatchingMethod_Private_Static_MethodSymbol_MemberInfo_AggregateSymbol_0;

		// Token: 0x04000170 RID: 368
		private static readonly IntPtr NativeMethodInfoPtr_GetCountOfModOpts_Private_Static_UInt32_Il2CppReferenceArray_1_ParameterInfo_0;

		// Token: 0x04000171 RID: 369
		private static readonly IntPtr NativeMethodInfoPtr_CreateParameterArray_Private_Static_TypeArray_MemberInfo_Il2CppReferenceArray_1_ParameterInfo_0;

		// Token: 0x04000172 RID: 370
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeOfParameter_Private_Static_CType_ParameterInfo_MemberInfo_0;

		// Token: 0x04000173 RID: 371
		private static readonly IntPtr NativeMethodInfoPtr_DoesMethodHaveParameterArray_Private_Static_Boolean_Il2CppReferenceArray_1_ParameterInfo_0;

		// Token: 0x04000174 RID: 372
		private static readonly IntPtr NativeMethodInfoPtr_GetSlotForOverride_Private_Static_SymWithType_MethodInfo_0;

		// Token: 0x04000175 RID: 373
		private static readonly IntPtr NativeMethodInfoPtr_FindMethodFromMemberInfo_Private_Static_MethodSymbol_MemberInfo_0;

		// Token: 0x04000176 RID: 374
		private static readonly IntPtr NativeMethodInfoPtr_AggregateContainsMethod_Internal_Static_Boolean_AggregateSymbol_String_symbmask_t_0;

		// Token: 0x04000177 RID: 375
		private static readonly IntPtr NativeMethodInfoPtr_AddConversionsForType_Internal_Static_Void_Type_0;

		// Token: 0x04000178 RID: 376
		private static readonly IntPtr NativeMethodInfoPtr_AddConversionsForOneType_Private_Static_Void_Type_0;

		// Token: 0x04000179 RID: 377
		private static readonly IntPtr NativeMethodInfoPtr_IsOperator_Private_Static_Boolean_MethodInfo_0;

		// Token: 0x02000026 RID: 38
		public sealed class NameHashKey : ValueType
		{
			// Token: 0x1700007A RID: 122
			// (get) Token: 0x060001CC RID: 460 RVA: 0x0000D620 File Offset: 0x0000B820
			public unsafe Type Type
			{
				[CallerCount(88)]
				[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NameHashKey.NativeMethodInfoPtr_get_Type_Internal_get_Type_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
				}
			}

			// Token: 0x1700007B RID: 123
			// (get) Token: 0x060001CD RID: 461 RVA: 0x0000D67C File Offset: 0x0000B87C
			public unsafe string Name
			{
				[CallerCount(2)]
				[CachedScanResults(RefRangeStart = 71316, RefRangeEnd = 71318, XrefRangeStart = 71316, XrefRangeEnd = 71318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NameHashKey.NativeMethodInfoPtr_get_Name_Internal_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060001CE RID: 462 RVA: 0x0000D6CC File Offset: 0x0000B8CC
			[CallerCount(141)]
			[CachedScanResults(RefRangeStart = 4319, RefRangeEnd = 4460, XrefRangeStart = 4319, XrefRangeEnd = 4460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NameHashKey(Type type, string name)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SymbolTable.NameHashKey>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NameHashKey.NativeMethodInfoPtr__ctor_Public_Void_Type_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001CF RID: 463 RVA: 0x0000D74C File Offset: 0x0000B94C
			[CallerCount(0)]
			public unsafe bool Equals(SymbolTable.NameHashKey other)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(other));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NameHashKey.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_NameHashKey_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060001D0 RID: 464 RVA: 0x0000D7C0 File Offset: 0x0000B9C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 962458, XrefRangeEnd = 962462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool Equals(Object obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NameHashKey.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060001D1 RID: 465 RVA: 0x0000D82C File Offset: 0x0000BA2C
			[CallerCount(0)]
			public unsafe override int GetHashCode()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.NameHashKey.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060001D2 RID: 466 RVA: 0x0000D884 File Offset: 0x0000BA84
			// Note: this type is marked as 'beforefieldinit'.
			static NameHashKey()
			{
				Il2CppClassPointerStore<SymbolTable.NameHashKey>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, "NameHashKey");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SymbolTable.NameHashKey>.NativeClassPtr);
				SymbolTable.NameHashKey.NativeFieldInfoPtr_field_Private_Type_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymbolTable.NameHashKey>.NativeClassPtr, "<Type>k__BackingField");
				SymbolTable.NameHashKey.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymbolTable.NameHashKey>.NativeClassPtr, "<Name>k__BackingField");
				SymbolTable.NameHashKey.NativeMethodInfoPtr_get_Type_Internal_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable.NameHashKey>.NativeClassPtr, 100663588);
				SymbolTable.NameHashKey.NativeMethodInfoPtr_get_Name_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable.NameHashKey>.NativeClassPtr, 100663589);
				SymbolTable.NameHashKey.NativeMethodInfoPtr__ctor_Public_Void_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable.NameHashKey>.NativeClassPtr, 100663590);
				SymbolTable.NameHashKey.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_NameHashKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable.NameHashKey>.NativeClassPtr, 100663591);
				SymbolTable.NameHashKey.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable.NameHashKey>.NativeClassPtr, 100663592);
				SymbolTable.NameHashKey.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable.NameHashKey>.NativeClassPtr, 100663593);
			}

			// Token: 0x060001D3 RID: 467 RVA: 0x00002218 File Offset: 0x00000418
			public NameHashKey(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060001D4 RID: 468 RVA: 0x0000D94F File Offset: 0x0000BB4F
			public NameHashKey()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SymbolTable.NameHashKey>.NativeClassPtr))
			{
			}

			// Token: 0x17000078 RID: 120
			// (get) Token: 0x060001D5 RID: 469 RVA: 0x0000D964 File Offset: 0x0000BB64
			// (set) Token: 0x060001D6 RID: 470 RVA: 0x0000D998 File Offset: 0x0000BB98
			public unsafe Type field_Private_Type_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymbolTable.NameHashKey.NativeFieldInfoPtr_field_Private_Type_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymbolTable.NameHashKey.NativeFieldInfoPtr_field_Private_Type_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000079 RID: 121
			// (get) Token: 0x060001D7 RID: 471 RVA: 0x0000D9C0 File Offset: 0x0000BBC0
			// (set) Token: 0x060001D8 RID: 472 RVA: 0x0000D9E9 File Offset: 0x0000BBE9
			public unsafe string field_Private_String_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymbolTable.NameHashKey.NativeFieldInfoPtr_field_Private_String_0);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymbolTable.NameHashKey.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x0400017A RID: 378
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Type_0;

			// Token: 0x0400017B RID: 379
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

			// Token: 0x0400017C RID: 380
			private static readonly IntPtr NativeMethodInfoPtr_get_Type_Internal_get_Type_0;

			// Token: 0x0400017D RID: 381
			private static readonly IntPtr NativeMethodInfoPtr_get_Name_Internal_get_String_0;

			// Token: 0x0400017E RID: 382
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_String_0;

			// Token: 0x0400017F RID: 383
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_NameHashKey_0;

			// Token: 0x04000180 RID: 384
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

			// Token: 0x04000181 RID: 385
			private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;
		}

		// Token: 0x02000027 RID: 39
		[ObfuscatedName("Microsoft.CSharp.RuntimeBinder.SymbolTable/<>c__DisplayClass7_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStnaUnique : Object
		{
			// Token: 0x060001D9 RID: 473 RVA: 0x0000DA10 File Offset: 0x0000BC10
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStnaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SymbolTable.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001DA RID: 474 RVA: 0x0000DA5C File Offset: 0x0000BC5C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStnaUnique()
			{
				Il2CppClassPointerStore<SymbolTable.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, "<>c__DisplayClass7_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SymbolTable.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr);
				SymbolTable.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymbolTable.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr, "name");
				SymbolTable.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr, 100663594);
			}

			// Token: 0x060001DB RID: 475 RVA: 0x000020F4 File Offset: 0x000002F4
			public ObjectCompilerGeneratedNPrivateSealedStnaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700007C RID: 124
			// (get) Token: 0x060001DC RID: 476 RVA: 0x0000DAB0 File Offset: 0x0000BCB0
			// (set) Token: 0x060001DD RID: 477 RVA: 0x0000DAD9 File Offset: 0x0000BCD9
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymbolTable.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymbolTable.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000182 RID: 386
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x04000183 RID: 387
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000028 RID: 40
		[ObfuscatedName("Microsoft.CSharp.RuntimeBinder.SymbolTable/<>c__DisplayClass7_1")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedTytyObUnique : Object
		{
			// Token: 0x060001DE RID: 478 RVA: 0x0000DB00 File Offset: 0x0000BD00
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedTytyObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SymbolTable.ObjectCompilerGeneratedNPrivateSealedTytyObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.ObjectCompilerGeneratedNPrivateSealedTytyObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001DF RID: 479 RVA: 0x0000DB4C File Offset: 0x0000BD4C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 962462, XrefRangeEnd = 962466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _AddNamesInInheritanceHierarchy_b__0(MemberInfo member)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.ObjectCompilerGeneratedNPrivateSealedTytyObUnique.NativeMethodInfoPtr__AddNamesInInheritanceHierarchy_b__0_Internal_Boolean_MemberInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060001E0 RID: 480 RVA: 0x0000DBB4 File Offset: 0x0000BDB4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedTytyObUnique()
			{
				Il2CppClassPointerStore<SymbolTable.ObjectCompilerGeneratedNPrivateSealedTytyObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, "<>c__DisplayClass7_1");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SymbolTable.ObjectCompilerGeneratedNPrivateSealedTytyObUnique>.NativeClassPtr);
				SymbolTable.ObjectCompilerGeneratedNPrivateSealedTytyObUnique.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymbolTable.ObjectCompilerGeneratedNPrivateSealedTytyObUnique>.NativeClassPtr, "type");
				SymbolTable.ObjectCompilerGeneratedNPrivateSealedTytyObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedStnaUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymbolTable.ObjectCompilerGeneratedNPrivateSealedTytyObUnique>.NativeClassPtr, "CS$<>8__locals1");
				SymbolTable.ObjectCompilerGeneratedNPrivateSealedTytyObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable.ObjectCompilerGeneratedNPrivateSealedTytyObUnique>.NativeClassPtr, 100663595);
				SymbolTable.ObjectCompilerGeneratedNPrivateSealedTytyObUnique.NativeMethodInfoPtr__AddNamesInInheritanceHierarchy_b__0_Internal_Boolean_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable.ObjectCompilerGeneratedNPrivateSealedTytyObUnique>.NativeClassPtr, 100663596);
			}

			// Token: 0x060001E1 RID: 481 RVA: 0x000020F4 File Offset: 0x000002F4
			public ObjectCompilerGeneratedNPrivateSealedTytyObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700007D RID: 125
			// (get) Token: 0x060001E2 RID: 482 RVA: 0x0000DC30 File Offset: 0x0000BE30
			// (set) Token: 0x060001E3 RID: 483 RVA: 0x0000DC64 File Offset: 0x0000BE64
			public unsafe Type type
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymbolTable.ObjectCompilerGeneratedNPrivateSealedTytyObUnique.NativeFieldInfoPtr_type);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymbolTable.ObjectCompilerGeneratedNPrivateSealedTytyObUnique.NativeFieldInfoPtr_type), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700007E RID: 126
			// (get) Token: 0x060001E4 RID: 484 RVA: 0x0000DC8C File Offset: 0x0000BE8C
			// (set) Token: 0x060001E5 RID: 485 RVA: 0x0000DCC0 File Offset: 0x0000BEC0
			public unsafe SymbolTable.ObjectCompilerGeneratedNPrivateSealedStnaUnique field_Public_ObjectCompilerGeneratedNPrivateSealedStnaUnique_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymbolTable.ObjectCompilerGeneratedNPrivateSealedTytyObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedStnaUnique_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SymbolTable.ObjectCompilerGeneratedNPrivateSealedStnaUnique>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymbolTable.ObjectCompilerGeneratedNPrivateSealedTytyObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedStnaUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000184 RID: 388
			private static readonly IntPtr NativeFieldInfoPtr_type;

			// Token: 0x04000185 RID: 389
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedStnaUnique_0;

			// Token: 0x04000186 RID: 390
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000187 RID: 391
			private static readonly IntPtr NativeMethodInfoPtr__AddNamesInInheritanceHierarchy_b__0_Internal_Boolean_MemberInfo_0;
		}

		// Token: 0x02000029 RID: 41
		[ObfuscatedName("Microsoft.CSharp.RuntimeBinder.SymbolTable/<>c__DisplayClass22_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeUnique : Object
		{
			// Token: 0x060001E6 RID: 486 RVA: 0x0000DCE8 File Offset: 0x0000BEE8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SymbolTable.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001E7 RID: 487 RVA: 0x0000DD34 File Offset: 0x0000BF34
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 962466, XrefRangeEnd = 962467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _BuildDeclarationChain_b__0(MethodInfo m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeUnique.NativeMethodInfoPtr__BuildDeclarationChain_b__0_Internal_Boolean_MethodInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060001E8 RID: 488 RVA: 0x0000DD9C File Offset: 0x0000BF9C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeUnique()
			{
				Il2CppClassPointerStore<SymbolTable.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, "<>c__DisplayClass22_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SymbolTable.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeUnique>.NativeClassPtr);
				SymbolTable.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeUnique.NativeFieldInfoPtr_methodBase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymbolTable.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeUnique>.NativeClassPtr, "methodBase");
				SymbolTable.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeUnique.NativeFieldInfoPtr___9__0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymbolTable.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeUnique>.NativeClassPtr, "<>9__0");
				SymbolTable.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeUnique>.NativeClassPtr, 100663597);
				SymbolTable.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeUnique.NativeMethodInfoPtr__BuildDeclarationChain_b__0_Internal_Boolean_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeUnique>.NativeClassPtr, 100663598);
			}

			// Token: 0x060001E9 RID: 489 RVA: 0x000020F4 File Offset: 0x000002F4
			public ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700007F RID: 127
			// (get) Token: 0x060001EA RID: 490 RVA: 0x0000DE18 File Offset: 0x0000C018
			// (set) Token: 0x060001EB RID: 491 RVA: 0x0000DE4C File Offset: 0x0000C04C
			public unsafe MethodBase methodBase
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymbolTable.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeUnique.NativeFieldInfoPtr_methodBase);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodBase>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymbolTable.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeUnique.NativeFieldInfoPtr_methodBase), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000080 RID: 128
			// (get) Token: 0x060001EC RID: 492 RVA: 0x0000DE74 File Offset: 0x0000C074
			// (set) Token: 0x060001ED RID: 493 RVA: 0x0000DEA8 File Offset: 0x0000C0A8
			public unsafe Func<MethodInfo, bool> __9__0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymbolTable.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeUnique.NativeFieldInfoPtr___9__0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<MethodInfo, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymbolTable.ObjectCompilerGeneratedNPrivateSealedMemeFu2BoMeUnique.NativeFieldInfoPtr___9__0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000188 RID: 392
			private static readonly IntPtr NativeFieldInfoPtr_methodBase;

			// Token: 0x04000189 RID: 393
			private static readonly IntPtr NativeFieldInfoPtr___9__0;

			// Token: 0x0400018A RID: 394
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400018B RID: 395
			private static readonly IntPtr NativeMethodInfoPtr__BuildDeclarationChain_b__0_Internal_Boolean_MethodInfo_0;
		}

		// Token: 0x0200002A RID: 42
		[ObfuscatedName("Microsoft.CSharp.RuntimeBinder.SymbolTable/<>c__DisplayClass42_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedNaprUnique : Object
		{
			// Token: 0x060001EE RID: 494 RVA: 0x0000DED0 File Offset: 0x0000C0D0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedNaprUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SymbolTable.ObjectCompilerGeneratedNPrivateSealedNaprUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.ObjectCompilerGeneratedNPrivateSealedNaprUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001EF RID: 495 RVA: 0x0000DF1C File Offset: 0x0000C11C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 962467, XrefRangeEnd = 962469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _AddPredefinedPropertyToSymbolTable_b__0(PropertyInfo x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.ObjectCompilerGeneratedNPrivateSealedNaprUnique.NativeMethodInfoPtr__AddPredefinedPropertyToSymbolTable_b__0_Internal_Boolean_PropertyInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060001F0 RID: 496 RVA: 0x0000DF84 File Offset: 0x0000C184
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedNaprUnique()
			{
				Il2CppClassPointerStore<SymbolTable.ObjectCompilerGeneratedNPrivateSealedNaprUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, "<>c__DisplayClass42_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SymbolTable.ObjectCompilerGeneratedNPrivateSealedNaprUnique>.NativeClassPtr);
				SymbolTable.ObjectCompilerGeneratedNPrivateSealedNaprUnique.NativeFieldInfoPtr_property = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymbolTable.ObjectCompilerGeneratedNPrivateSealedNaprUnique>.NativeClassPtr, "property");
				SymbolTable.ObjectCompilerGeneratedNPrivateSealedNaprUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable.ObjectCompilerGeneratedNPrivateSealedNaprUnique>.NativeClassPtr, 100663599);
				SymbolTable.ObjectCompilerGeneratedNPrivateSealedNaprUnique.NativeMethodInfoPtr__AddPredefinedPropertyToSymbolTable_b__0_Internal_Boolean_PropertyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable.ObjectCompilerGeneratedNPrivateSealedNaprUnique>.NativeClassPtr, 100663600);
			}

			// Token: 0x060001F1 RID: 497 RVA: 0x000020F4 File Offset: 0x000002F4
			public ObjectCompilerGeneratedNPrivateSealedNaprUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000081 RID: 129
			// (get) Token: 0x060001F2 RID: 498 RVA: 0x0000DFEC File Offset: 0x0000C1EC
			// (set) Token: 0x060001F3 RID: 499 RVA: 0x0000E020 File Offset: 0x0000C220
			public unsafe Name property
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymbolTable.ObjectCompilerGeneratedNPrivateSealedNaprUnique.NativeFieldInfoPtr_property);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Name>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymbolTable.ObjectCompilerGeneratedNPrivateSealedNaprUnique.NativeFieldInfoPtr_property), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400018C RID: 396
			private static readonly IntPtr NativeFieldInfoPtr_property;

			// Token: 0x0400018D RID: 397
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400018E RID: 398
			private static readonly IntPtr NativeMethodInfoPtr__AddPredefinedPropertyToSymbolTable_b__0_Internal_Boolean_PropertyInfo_0;
		}

		// Token: 0x0200002B RID: 43
		[ObfuscatedName("Microsoft.CSharp.RuntimeBinder.SymbolTable/<>c__DisplayClass44_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedNameTytUnique : Object
		{
			// Token: 0x060001F4 RID: 500 RVA: 0x0000E048 File Offset: 0x0000C248
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedNameTytUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SymbolTable.ObjectCompilerGeneratedNPrivateSealedNameTytUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.ObjectCompilerGeneratedNPrivateSealedNameTytUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001F5 RID: 501 RVA: 0x0000E094 File Offset: 0x0000C294
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 962469, XrefRangeEnd = 962471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _AddPredefinedMethodToSymbolTable_b__0(MethodInfo m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolTable.ObjectCompilerGeneratedNPrivateSealedNameTytUnique.NativeMethodInfoPtr__AddPredefinedMethodToSymbolTable_b__0_Internal_Boolean_MethodInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060001F6 RID: 502 RVA: 0x0000E0FC File Offset: 0x0000C2FC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedNameTytUnique()
			{
				Il2CppClassPointerStore<SymbolTable.ObjectCompilerGeneratedNPrivateSealedNameTytUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SymbolTable>.NativeClassPtr, "<>c__DisplayClass44_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SymbolTable.ObjectCompilerGeneratedNPrivateSealedNameTytUnique>.NativeClassPtr);
				SymbolTable.ObjectCompilerGeneratedNPrivateSealedNameTytUnique.NativeFieldInfoPtr_methodName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymbolTable.ObjectCompilerGeneratedNPrivateSealedNameTytUnique>.NativeClassPtr, "methodName");
				SymbolTable.ObjectCompilerGeneratedNPrivateSealedNameTytUnique.NativeFieldInfoPtr_t = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymbolTable.ObjectCompilerGeneratedNPrivateSealedNameTytUnique>.NativeClassPtr, "t");
				SymbolTable.ObjectCompilerGeneratedNPrivateSealedNameTytUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable.ObjectCompilerGeneratedNPrivateSealedNameTytUnique>.NativeClassPtr, 100663601);
				SymbolTable.ObjectCompilerGeneratedNPrivateSealedNameTytUnique.NativeMethodInfoPtr__AddPredefinedMethodToSymbolTable_b__0_Internal_Boolean_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolTable.ObjectCompilerGeneratedNPrivateSealedNameTytUnique>.NativeClassPtr, 100663602);
			}

			// Token: 0x060001F7 RID: 503 RVA: 0x000020F4 File Offset: 0x000002F4
			public ObjectCompilerGeneratedNPrivateSealedNameTytUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000082 RID: 130
			// (get) Token: 0x060001F8 RID: 504 RVA: 0x0000E178 File Offset: 0x0000C378
			// (set) Token: 0x060001F9 RID: 505 RVA: 0x0000E1AC File Offset: 0x0000C3AC
			public unsafe Name methodName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymbolTable.ObjectCompilerGeneratedNPrivateSealedNameTytUnique.NativeFieldInfoPtr_methodName);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Name>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymbolTable.ObjectCompilerGeneratedNPrivateSealedNameTytUnique.NativeFieldInfoPtr_methodName), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000083 RID: 131
			// (get) Token: 0x060001FA RID: 506 RVA: 0x0000E1D4 File Offset: 0x0000C3D4
			// (set) Token: 0x060001FB RID: 507 RVA: 0x0000E208 File Offset: 0x0000C408
			public unsafe Type t
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymbolTable.ObjectCompilerGeneratedNPrivateSealedNameTytUnique.NativeFieldInfoPtr_t);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymbolTable.ObjectCompilerGeneratedNPrivateSealedNameTytUnique.NativeFieldInfoPtr_t), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400018F RID: 399
			private static readonly IntPtr NativeFieldInfoPtr_methodName;

			// Token: 0x04000190 RID: 400
			private static readonly IntPtr NativeFieldInfoPtr_t;

			// Token: 0x04000191 RID: 401
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000192 RID: 402
			private static readonly IntPtr NativeMethodInfoPtr__AddPredefinedMethodToSymbolTable_b__0_Internal_Boolean_MethodInfo_0;
		}
	}
}
