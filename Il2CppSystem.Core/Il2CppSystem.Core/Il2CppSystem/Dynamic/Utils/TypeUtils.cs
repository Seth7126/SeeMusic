using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Dynamic.Utils
{
	// Token: 0x02000362 RID: 866
	public static class TypeUtils : Object
	{
		// Token: 0x06001C87 RID: 7303 RVA: 0x000A005C File Offset: 0x0009E25C
		[CallerCount(52)]
		[CachedScanResults(RefRangeStart = 875679, RefRangeEnd = 875731, XrefRangeStart = 875675, XrefRangeEnd = 875679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetNonNullableType(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_GetNonNullableType_Public_Static_Type_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06001C88 RID: 7304 RVA: 0x000A00BC File Offset: 0x0009E2BC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 875747, RefRangeEnd = 875750, XrefRangeStart = 875731, XrefRangeEnd = 875747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetNullableType(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_GetNullableType_Public_Static_Type_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06001C89 RID: 7305 RVA: 0x000A011C File Offset: 0x0009E31C
		[CallerCount(55)]
		[CachedScanResults(RefRangeStart = 875752, RefRangeEnd = 875807, XrefRangeStart = 875750, XrefRangeEnd = 875752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsNullableType(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_IsNullableType_Public_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C8A RID: 7306 RVA: 0x000A0174 File Offset: 0x0009E374
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 875809, RefRangeEnd = 875811, XrefRangeStart = 875807, XrefRangeEnd = 875809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsNullableOrReferenceType(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_IsNullableOrReferenceType_Public_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C8B RID: 7307 RVA: 0x000A01CC File Offset: 0x0009E3CC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 875827, RefRangeEnd = 875830, XrefRangeStart = 875811, XrefRangeEnd = 875827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsBool(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_IsBool_Public_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C8C RID: 7308 RVA: 0x000A0224 File Offset: 0x0009E424
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 875844, RefRangeEnd = 875847, XrefRangeStart = 875830, XrefRangeEnd = 875844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsNumeric(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_IsNumeric_Public_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C8D RID: 7309 RVA: 0x000A027C File Offset: 0x0009E47C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 875861, RefRangeEnd = 875865, XrefRangeStart = 875847, XrefRangeEnd = 875861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsInteger(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_IsInteger_Public_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C8E RID: 7310 RVA: 0x000A02D4 File Offset: 0x0009E4D4
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 875879, RefRangeEnd = 875886, XrefRangeStart = 875865, XrefRangeEnd = 875879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsArithmetic(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_IsArithmetic_Public_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C8F RID: 7311 RVA: 0x000A032C File Offset: 0x0009E52C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 875900, RefRangeEnd = 875902, XrefRangeStart = 875886, XrefRangeEnd = 875900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsUnsignedInt(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_IsUnsignedInt_Public_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C90 RID: 7312 RVA: 0x000A0384 File Offset: 0x0009E584
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 875916, RefRangeEnd = 875917, XrefRangeStart = 875902, XrefRangeEnd = 875916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsIntegerOrBool(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_IsIntegerOrBool_Public_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C91 RID: 7313 RVA: 0x000A03DC File Offset: 0x0009E5DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 875917, XrefRangeEnd = 875921, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsNumericOrBool(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_IsNumericOrBool_Public_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C92 RID: 7314 RVA: 0x000A0434 File Offset: 0x0009E634
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 875977, RefRangeEnd = 875980, XrefRangeStart = 875921, XrefRangeEnd = 875977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsValidInstanceType(MemberInfo member, Type instanceType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(instanceType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_IsValidInstanceType_Public_Static_Boolean_MemberInfo_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001C93 RID: 7315 RVA: 0x000A04A4 File Offset: 0x0009E6A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 876009, RefRangeEnd = 876010, XrefRangeStart = 875980, XrefRangeEnd = 876009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasIdentityPrimitiveOrNullableConversionTo(this Type source, Type dest)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_HasIdentityPrimitiveOrNullableConversionTo_Public_Static_Boolean_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001C94 RID: 7316 RVA: 0x000A0514 File Offset: 0x0009E714
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 876034, RefRangeEnd = 876035, XrefRangeStart = 876010, XrefRangeEnd = 876034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasReferenceConversionTo(this Type source, Type dest)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_HasReferenceConversionTo_Public_Static_Boolean_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001C95 RID: 7317 RVA: 0x000A0584 File Offset: 0x0009E784
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 876052, RefRangeEnd = 876054, XrefRangeStart = 876035, XrefRangeEnd = 876052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool StrictHasReferenceConversionTo(this Type source, Type dest, bool skipNonArray)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref skipNonArray;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_StrictHasReferenceConversionTo_Private_Static_Boolean_Type_Type_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001C96 RID: 7318 RVA: 0x000A0608 File Offset: 0x0009E808
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 876054, XrefRangeEnd = 876069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasArrayToInterfaceConversion(Type source, Type dest)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_HasArrayToInterfaceConversion_Private_Static_Boolean_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001C97 RID: 7319 RVA: 0x000A0678 File Offset: 0x0009E878
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 876069, XrefRangeEnd = 876084, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasInterfaceToArrayConversion(Type source, Type dest)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_HasInterfaceToArrayConversion_Private_Static_Boolean_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001C98 RID: 7320 RVA: 0x000A06E8 File Offset: 0x0009E8E8
		[CallerCount(0)]
		public unsafe static bool IsCovariant(Type t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_IsCovariant_Private_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C99 RID: 7321 RVA: 0x000A0740 File Offset: 0x0009E940
		[CallerCount(0)]
		public unsafe static bool IsContravariant(Type t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_IsContravariant_Private_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C9A RID: 7322 RVA: 0x000A0798 File Offset: 0x0009E998
		[CallerCount(0)]
		public unsafe static bool IsInvariant(Type t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_IsInvariant_Private_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C9B RID: 7323 RVA: 0x000A07F0 File Offset: 0x0009E9F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 876084, XrefRangeEnd = 876091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsDelegate(Type t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_IsDelegate_Private_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C9C RID: 7324 RVA: 0x000A0848 File Offset: 0x0009EA48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 876126, RefRangeEnd = 876127, XrefRangeStart = 876091, XrefRangeEnd = 876126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsLegalExplicitVariantDelegateConversion(Type source, Type dest)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_IsLegalExplicitVariantDelegateConversion_Public_Static_Boolean_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001C9D RID: 7325 RVA: 0x000A08B8 File Offset: 0x0009EAB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 876127, XrefRangeEnd = 876141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsConvertible(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_IsConvertible_Public_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C9E RID: 7326 RVA: 0x000A0910 File Offset: 0x0009EB10
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 876152, RefRangeEnd = 876154, XrefRangeStart = 876141, XrefRangeEnd = 876152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasReferenceEquality(Type left, Type right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_HasReferenceEquality_Public_Static_Boolean_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001C9F RID: 7327 RVA: 0x000A0980 File Offset: 0x0009EB80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 876154, XrefRangeEnd = 876169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasBuiltInEqualityOperator(Type left, Type right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_HasBuiltInEqualityOperator_Public_Static_Boolean_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001CA0 RID: 7328 RVA: 0x000A09F0 File Offset: 0x0009EBF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 876189, RefRangeEnd = 876190, XrefRangeStart = 876169, XrefRangeEnd = 876189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsImplicitlyConvertibleTo(this Type source, Type destination)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destination);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_IsImplicitlyConvertibleTo_Public_Static_Boolean_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001CA1 RID: 7329 RVA: 0x000A0A60 File Offset: 0x0009EC60
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 876218, RefRangeEnd = 876220, XrefRangeStart = 876190, XrefRangeEnd = 876218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodInfo GetUserDefinedCoercionMethod(Type convertFrom, Type convertToType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(convertFrom);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(convertToType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_GetUserDefinedCoercionMethod_Public_Static_MethodInfo_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr3) : null;
		}

		// Token: 0x06001CA2 RID: 7330 RVA: 0x000A0AD8 File Offset: 0x0009ECD8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 876238, RefRangeEnd = 876240, XrefRangeStart = 876220, XrefRangeEnd = 876238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodInfo FindConversionOperator(Il2CppReferenceArray<MethodInfo> methods, Type typeFrom, Type typeTo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(methods);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeFrom);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeTo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_FindConversionOperator_Private_Static_MethodInfo_Il2CppReferenceArray_1_MethodInfo_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr3) : null;
		}

		// Token: 0x06001CA3 RID: 7331 RVA: 0x000A0B68 File Offset: 0x0009ED68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 876240, XrefRangeEnd = 876254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsImplicitNumericConversion(Type source, Type destination)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destination);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_IsImplicitNumericConversion_Private_Static_Boolean_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001CA4 RID: 7332 RVA: 0x000A0BD8 File Offset: 0x0009EDD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 876254, XrefRangeEnd = 876255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsImplicitReferenceConversion(Type source, Type destination)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destination);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_IsImplicitReferenceConversion_Private_Static_Boolean_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001CA5 RID: 7333 RVA: 0x000A0C48 File Offset: 0x0009EE48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 876255, XrefRangeEnd = 876270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsImplicitBoxingConversion(Type source, Type destination)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destination);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_IsImplicitBoxingConversion_Private_Static_Boolean_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001CA6 RID: 7334 RVA: 0x000A0CB8 File Offset: 0x0009EEB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 876270, XrefRangeEnd = 876274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsImplicitNullableConversion(Type source, Type destination)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destination);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_IsImplicitNullableConversion_Private_Static_Boolean_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001CA7 RID: 7335 RVA: 0x000A0D28 File Offset: 0x0009EF28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 876289, RefRangeEnd = 876290, XrefRangeStart = 876274, XrefRangeEnd = 876289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type FindGenericType(Type definition, Type type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(definition);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_FindGenericType_Public_Static_Type_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x06001CA8 RID: 7336 RVA: 0x000A0DA0 File Offset: 0x0009EFA0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 876318, RefRangeEnd = 876322, XrefRangeStart = 876290, XrefRangeEnd = 876318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodInfo GetBooleanOperator(Type type, string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_GetBooleanOperator_Public_Static_MethodInfo_Type_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr3) : null;
		}

		// Token: 0x06001CA9 RID: 7337 RVA: 0x000A0E18 File Offset: 0x0009F018
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 876322, XrefRangeEnd = 876323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetNonRefType(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_GetNonRefType_Public_Static_Type_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06001CAA RID: 7338 RVA: 0x000A0E78 File Offset: 0x0009F078
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 876327, RefRangeEnd = 876349, XrefRangeStart = 876323, XrefRangeEnd = 876327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool AreEquivalent(Type t1, Type t2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(t2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_AreEquivalent_Public_Static_Boolean_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001CAB RID: 7339 RVA: 0x000A0EE8 File Offset: 0x0009F0E8
		[CallerCount(38)]
		[CachedScanResults(RefRangeStart = 876356, RefRangeEnd = 876394, XrefRangeStart = 876349, XrefRangeEnd = 876356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool AreReferenceAssignable(Type dest, Type src)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(src);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_AreReferenceAssignable_Public_Static_Boolean_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001CAC RID: 7340 RVA: 0x000A0F58 File Offset: 0x0009F158
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 876401, RefRangeEnd = 876402, XrefRangeStart = 876394, XrefRangeEnd = 876401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsSameOrSubclass(Type type, Type subType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(subType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_IsSameOrSubclass_Public_Static_Boolean_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001CAD RID: 7341 RVA: 0x000A0FC8 File Offset: 0x0009F1C8
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 876406, RefRangeEnd = 876419, XrefRangeStart = 876402, XrefRangeEnd = 876406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateType(Type type, string paramName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(paramName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_ValidateType_Public_Static_Void_Type_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CAE RID: 7342 RVA: 0x000A102C File Offset: 0x0009F22C
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 876431, RefRangeEnd = 876442, XrefRangeStart = 876419, XrefRangeEnd = 876431, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateType(Type type, string paramName, bool allowByRef, bool allowPointer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(paramName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowByRef;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowPointer;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_ValidateType_Public_Static_Void_Type_String_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CAF RID: 7343 RVA: 0x000A10B4 File Offset: 0x0009F2B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 876450, RefRangeEnd = 876451, XrefRangeStart = 876442, XrefRangeEnd = 876450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ValidateType(Type type, string paramName, int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(paramName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_ValidateType_Public_Static_Boolean_Type_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001CB0 RID: 7344 RVA: 0x000A1138 File Offset: 0x0009F338
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 876455, RefRangeEnd = 876467, XrefRangeStart = 876451, XrefRangeEnd = 876455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodInfo GetInvokeMethod(this Type delegateType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(delegateType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.NativeMethodInfoPtr_GetInvokeMethod_Public_Static_MethodInfo_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06001CB1 RID: 7345 RVA: 0x000A1198 File Offset: 0x0009F398
		// Note: this type is marked as 'beforefieldinit'.
		static TypeUtils()
		{
			Il2CppClassPointerStore<TypeUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Dynamic.Utils", "TypeUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr);
			TypeUtils.NativeFieldInfoPtr_s_arrayAssignableInterfaces = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, "s_arrayAssignableInterfaces");
			TypeUtils.NativeMethodInfoPtr_GetNonNullableType_Public_Static_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666818);
			TypeUtils.NativeMethodInfoPtr_GetNullableType_Public_Static_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666819);
			TypeUtils.NativeMethodInfoPtr_IsNullableType_Public_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666820);
			TypeUtils.NativeMethodInfoPtr_IsNullableOrReferenceType_Public_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666821);
			TypeUtils.NativeMethodInfoPtr_IsBool_Public_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666822);
			TypeUtils.NativeMethodInfoPtr_IsNumeric_Public_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666823);
			TypeUtils.NativeMethodInfoPtr_IsInteger_Public_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666824);
			TypeUtils.NativeMethodInfoPtr_IsArithmetic_Public_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666825);
			TypeUtils.NativeMethodInfoPtr_IsUnsignedInt_Public_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666826);
			TypeUtils.NativeMethodInfoPtr_IsIntegerOrBool_Public_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666827);
			TypeUtils.NativeMethodInfoPtr_IsNumericOrBool_Public_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666828);
			TypeUtils.NativeMethodInfoPtr_IsValidInstanceType_Public_Static_Boolean_MemberInfo_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666829);
			TypeUtils.NativeMethodInfoPtr_HasIdentityPrimitiveOrNullableConversionTo_Public_Static_Boolean_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666830);
			TypeUtils.NativeMethodInfoPtr_HasReferenceConversionTo_Public_Static_Boolean_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666831);
			TypeUtils.NativeMethodInfoPtr_StrictHasReferenceConversionTo_Private_Static_Boolean_Type_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666832);
			TypeUtils.NativeMethodInfoPtr_HasArrayToInterfaceConversion_Private_Static_Boolean_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666833);
			TypeUtils.NativeMethodInfoPtr_HasInterfaceToArrayConversion_Private_Static_Boolean_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666834);
			TypeUtils.NativeMethodInfoPtr_IsCovariant_Private_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666835);
			TypeUtils.NativeMethodInfoPtr_IsContravariant_Private_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666836);
			TypeUtils.NativeMethodInfoPtr_IsInvariant_Private_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666837);
			TypeUtils.NativeMethodInfoPtr_IsDelegate_Private_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666838);
			TypeUtils.NativeMethodInfoPtr_IsLegalExplicitVariantDelegateConversion_Public_Static_Boolean_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666839);
			TypeUtils.NativeMethodInfoPtr_IsConvertible_Public_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666840);
			TypeUtils.NativeMethodInfoPtr_HasReferenceEquality_Public_Static_Boolean_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666841);
			TypeUtils.NativeMethodInfoPtr_HasBuiltInEqualityOperator_Public_Static_Boolean_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666842);
			TypeUtils.NativeMethodInfoPtr_IsImplicitlyConvertibleTo_Public_Static_Boolean_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666843);
			TypeUtils.NativeMethodInfoPtr_GetUserDefinedCoercionMethod_Public_Static_MethodInfo_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666844);
			TypeUtils.NativeMethodInfoPtr_FindConversionOperator_Private_Static_MethodInfo_Il2CppReferenceArray_1_MethodInfo_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666845);
			TypeUtils.NativeMethodInfoPtr_IsImplicitNumericConversion_Private_Static_Boolean_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666846);
			TypeUtils.NativeMethodInfoPtr_IsImplicitReferenceConversion_Private_Static_Boolean_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666847);
			TypeUtils.NativeMethodInfoPtr_IsImplicitBoxingConversion_Private_Static_Boolean_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666848);
			TypeUtils.NativeMethodInfoPtr_IsImplicitNullableConversion_Private_Static_Boolean_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666849);
			TypeUtils.NativeMethodInfoPtr_FindGenericType_Public_Static_Type_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666850);
			TypeUtils.NativeMethodInfoPtr_GetBooleanOperator_Public_Static_MethodInfo_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666851);
			TypeUtils.NativeMethodInfoPtr_GetNonRefType_Public_Static_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666852);
			TypeUtils.NativeMethodInfoPtr_AreEquivalent_Public_Static_Boolean_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666853);
			TypeUtils.NativeMethodInfoPtr_AreReferenceAssignable_Public_Static_Boolean_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666854);
			TypeUtils.NativeMethodInfoPtr_IsSameOrSubclass_Public_Static_Boolean_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666855);
			TypeUtils.NativeMethodInfoPtr_ValidateType_Public_Static_Void_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666856);
			TypeUtils.NativeMethodInfoPtr_ValidateType_Public_Static_Void_Type_String_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666857);
			TypeUtils.NativeMethodInfoPtr_ValidateType_Public_Static_Boolean_Type_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666858);
			TypeUtils.NativeMethodInfoPtr_GetInvokeMethod_Public_Static_MethodInfo_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, 100666859);
		}

		// Token: 0x06001CB2 RID: 7346 RVA: 0x00002075 File Offset: 0x00000275
		public TypeUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x06001CB3 RID: 7347 RVA: 0x000A1524 File Offset: 0x0009F724
		// (set) Token: 0x06001CB4 RID: 7348 RVA: 0x000A154F File Offset: 0x0009F74F
		public unsafe static Il2CppReferenceArray<Type> s_arrayAssignableInterfaces
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TypeUtils.NativeFieldInfoPtr_s_arrayAssignableInterfaces, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TypeUtils.NativeFieldInfoPtr_s_arrayAssignableInterfaces, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400133D RID: 4925
		private static readonly IntPtr NativeFieldInfoPtr_s_arrayAssignableInterfaces;

		// Token: 0x0400133E RID: 4926
		private static readonly IntPtr NativeMethodInfoPtr_GetNonNullableType_Public_Static_Type_Type_0;

		// Token: 0x0400133F RID: 4927
		private static readonly IntPtr NativeMethodInfoPtr_GetNullableType_Public_Static_Type_Type_0;

		// Token: 0x04001340 RID: 4928
		private static readonly IntPtr NativeMethodInfoPtr_IsNullableType_Public_Static_Boolean_Type_0;

		// Token: 0x04001341 RID: 4929
		private static readonly IntPtr NativeMethodInfoPtr_IsNullableOrReferenceType_Public_Static_Boolean_Type_0;

		// Token: 0x04001342 RID: 4930
		private static readonly IntPtr NativeMethodInfoPtr_IsBool_Public_Static_Boolean_Type_0;

		// Token: 0x04001343 RID: 4931
		private static readonly IntPtr NativeMethodInfoPtr_IsNumeric_Public_Static_Boolean_Type_0;

		// Token: 0x04001344 RID: 4932
		private static readonly IntPtr NativeMethodInfoPtr_IsInteger_Public_Static_Boolean_Type_0;

		// Token: 0x04001345 RID: 4933
		private static readonly IntPtr NativeMethodInfoPtr_IsArithmetic_Public_Static_Boolean_Type_0;

		// Token: 0x04001346 RID: 4934
		private static readonly IntPtr NativeMethodInfoPtr_IsUnsignedInt_Public_Static_Boolean_Type_0;

		// Token: 0x04001347 RID: 4935
		private static readonly IntPtr NativeMethodInfoPtr_IsIntegerOrBool_Public_Static_Boolean_Type_0;

		// Token: 0x04001348 RID: 4936
		private static readonly IntPtr NativeMethodInfoPtr_IsNumericOrBool_Public_Static_Boolean_Type_0;

		// Token: 0x04001349 RID: 4937
		private static readonly IntPtr NativeMethodInfoPtr_IsValidInstanceType_Public_Static_Boolean_MemberInfo_Type_0;

		// Token: 0x0400134A RID: 4938
		private static readonly IntPtr NativeMethodInfoPtr_HasIdentityPrimitiveOrNullableConversionTo_Public_Static_Boolean_Type_Type_0;

		// Token: 0x0400134B RID: 4939
		private static readonly IntPtr NativeMethodInfoPtr_HasReferenceConversionTo_Public_Static_Boolean_Type_Type_0;

		// Token: 0x0400134C RID: 4940
		private static readonly IntPtr NativeMethodInfoPtr_StrictHasReferenceConversionTo_Private_Static_Boolean_Type_Type_Boolean_0;

		// Token: 0x0400134D RID: 4941
		private static readonly IntPtr NativeMethodInfoPtr_HasArrayToInterfaceConversion_Private_Static_Boolean_Type_Type_0;

		// Token: 0x0400134E RID: 4942
		private static readonly IntPtr NativeMethodInfoPtr_HasInterfaceToArrayConversion_Private_Static_Boolean_Type_Type_0;

		// Token: 0x0400134F RID: 4943
		private static readonly IntPtr NativeMethodInfoPtr_IsCovariant_Private_Static_Boolean_Type_0;

		// Token: 0x04001350 RID: 4944
		private static readonly IntPtr NativeMethodInfoPtr_IsContravariant_Private_Static_Boolean_Type_0;

		// Token: 0x04001351 RID: 4945
		private static readonly IntPtr NativeMethodInfoPtr_IsInvariant_Private_Static_Boolean_Type_0;

		// Token: 0x04001352 RID: 4946
		private static readonly IntPtr NativeMethodInfoPtr_IsDelegate_Private_Static_Boolean_Type_0;

		// Token: 0x04001353 RID: 4947
		private static readonly IntPtr NativeMethodInfoPtr_IsLegalExplicitVariantDelegateConversion_Public_Static_Boolean_Type_Type_0;

		// Token: 0x04001354 RID: 4948
		private static readonly IntPtr NativeMethodInfoPtr_IsConvertible_Public_Static_Boolean_Type_0;

		// Token: 0x04001355 RID: 4949
		private static readonly IntPtr NativeMethodInfoPtr_HasReferenceEquality_Public_Static_Boolean_Type_Type_0;

		// Token: 0x04001356 RID: 4950
		private static readonly IntPtr NativeMethodInfoPtr_HasBuiltInEqualityOperator_Public_Static_Boolean_Type_Type_0;

		// Token: 0x04001357 RID: 4951
		private static readonly IntPtr NativeMethodInfoPtr_IsImplicitlyConvertibleTo_Public_Static_Boolean_Type_Type_0;

		// Token: 0x04001358 RID: 4952
		private static readonly IntPtr NativeMethodInfoPtr_GetUserDefinedCoercionMethod_Public_Static_MethodInfo_Type_Type_0;

		// Token: 0x04001359 RID: 4953
		private static readonly IntPtr NativeMethodInfoPtr_FindConversionOperator_Private_Static_MethodInfo_Il2CppReferenceArray_1_MethodInfo_Type_Type_0;

		// Token: 0x0400135A RID: 4954
		private static readonly IntPtr NativeMethodInfoPtr_IsImplicitNumericConversion_Private_Static_Boolean_Type_Type_0;

		// Token: 0x0400135B RID: 4955
		private static readonly IntPtr NativeMethodInfoPtr_IsImplicitReferenceConversion_Private_Static_Boolean_Type_Type_0;

		// Token: 0x0400135C RID: 4956
		private static readonly IntPtr NativeMethodInfoPtr_IsImplicitBoxingConversion_Private_Static_Boolean_Type_Type_0;

		// Token: 0x0400135D RID: 4957
		private static readonly IntPtr NativeMethodInfoPtr_IsImplicitNullableConversion_Private_Static_Boolean_Type_Type_0;

		// Token: 0x0400135E RID: 4958
		private static readonly IntPtr NativeMethodInfoPtr_FindGenericType_Public_Static_Type_Type_Type_0;

		// Token: 0x0400135F RID: 4959
		private static readonly IntPtr NativeMethodInfoPtr_GetBooleanOperator_Public_Static_MethodInfo_Type_String_0;

		// Token: 0x04001360 RID: 4960
		private static readonly IntPtr NativeMethodInfoPtr_GetNonRefType_Public_Static_Type_Type_0;

		// Token: 0x04001361 RID: 4961
		private static readonly IntPtr NativeMethodInfoPtr_AreEquivalent_Public_Static_Boolean_Type_Type_0;

		// Token: 0x04001362 RID: 4962
		private static readonly IntPtr NativeMethodInfoPtr_AreReferenceAssignable_Public_Static_Boolean_Type_Type_0;

		// Token: 0x04001363 RID: 4963
		private static readonly IntPtr NativeMethodInfoPtr_IsSameOrSubclass_Public_Static_Boolean_Type_Type_0;

		// Token: 0x04001364 RID: 4964
		private static readonly IntPtr NativeMethodInfoPtr_ValidateType_Public_Static_Void_Type_String_0;

		// Token: 0x04001365 RID: 4965
		private static readonly IntPtr NativeMethodInfoPtr_ValidateType_Public_Static_Void_Type_String_Boolean_Boolean_0;

		// Token: 0x04001366 RID: 4966
		private static readonly IntPtr NativeMethodInfoPtr_ValidateType_Public_Static_Boolean_Type_String_Int32_0;

		// Token: 0x04001367 RID: 4967
		private static readonly IntPtr NativeMethodInfoPtr_GetInvokeMethod_Public_Static_MethodInfo_Type_0;

		// Token: 0x02000363 RID: 867
		[ObfuscatedName("System.Dynamic.Utils.TypeUtils/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObUnique : Object
		{
			// Token: 0x06001CB5 RID: 7349 RVA: 0x000A1564 File Offset: 0x0009F764
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeUtils.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001CB6 RID: 7350 RVA: 0x000A15B0 File Offset: 0x0009F7B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 875673, XrefRangeEnd = 875674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool __cctor_b__44_0(Type i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(i);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__44_0_Internal_Boolean_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001CB7 RID: 7351 RVA: 0x000A1618 File Offset: 0x0009F818
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 875674, XrefRangeEnd = 875675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Type __cctor_b__44_1(Type i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(i);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeUtils.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__44_1_Internal_Type_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
				}
			}

			// Token: 0x06001CB8 RID: 7352 RVA: 0x000A1688 File Offset: 0x0009F888
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObUnique()
			{
				Il2CppClassPointerStore<TypeUtils.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TypeUtils>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeUtils.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr);
				TypeUtils.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeUtils.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, "<>9");
				TypeUtils.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100666862);
				TypeUtils.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__44_0_Internal_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100666863);
				TypeUtils.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__44_1_Internal_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeUtils.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100666864);
			}

			// Token: 0x06001CB9 RID: 7353 RVA: 0x00002075 File Offset: 0x00000275
			public ObjectCompilerGeneratedNPrivateSealedObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700073A RID: 1850
			// (get) Token: 0x06001CBA RID: 7354 RVA: 0x000A1704 File Offset: 0x0009F904
			// (set) Token: 0x06001CBB RID: 7355 RVA: 0x000A172F File Offset: 0x0009F92F
			public unsafe static TypeUtils.ObjectCompilerGeneratedNPrivateSealedObUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TypeUtils.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeUtils.ObjectCompilerGeneratedNPrivateSealedObUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TypeUtils.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001368 RID: 4968
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04001369 RID: 4969
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400136A RID: 4970
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__44_0_Internal_Boolean_Type_0;

			// Token: 0x0400136B RID: 4971
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__44_1_Internal_Type_Type_0;
		}
	}
}
