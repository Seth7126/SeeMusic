using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Reflection
{
	// Token: 0x02000611 RID: 1553
	public static class SignatureTypeExtensions : Object
	{
		// Token: 0x0600481F RID: 18463 RVA: 0x00184EC8 File Offset: 0x001830C8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1341790, RefRangeEnd = 1341792, XrefRangeStart = 1341784, XrefRangeEnd = 1341790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool MatchesParameterTypeExactly(this Type pattern, ParameterInfo parameter)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pattern);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameter);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SignatureTypeExtensions.NativeMethodInfoPtr_MatchesParameterTypeExactly_Public_Static_Boolean_Type_ParameterInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004820 RID: 18464 RVA: 0x00184F38 File Offset: 0x00183138
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1341808, RefRangeEnd = 1341809, XrefRangeStart = 1341792, XrefRangeEnd = 1341808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool MatchesExactly(this SignatureType pattern, Type actual)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pattern);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SignatureTypeExtensions.NativeMethodInfoPtr_MatchesExactly_Internal_Static_Boolean_SignatureType_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004821 RID: 18465 RVA: 0x00184FA8 File Offset: 0x001831A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1341811, RefRangeEnd = 1341812, XrefRangeStart = 1341809, XrefRangeEnd = 1341811, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type TryResolveAgainstGenericMethod(this SignatureType signatureType, MethodInfo genericMethod)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(signatureType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(genericMethod);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SignatureTypeExtensions.NativeMethodInfoPtr_TryResolveAgainstGenericMethod_Internal_Static_Type_SignatureType_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x06004822 RID: 18466 RVA: 0x00185020 File Offset: 0x00183220
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1341817, RefRangeEnd = 1341818, XrefRangeStart = 1341812, XrefRangeEnd = 1341817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type TryResolve(this SignatureType signatureType, Il2CppReferenceArray<Type> genericMethodParameters)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(signatureType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(genericMethodParameters);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SignatureTypeExtensions.NativeMethodInfoPtr_TryResolve_Private_Static_Type_SignatureType_Il2CppReferenceArray_1_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x06004823 RID: 18467 RVA: 0x00185098 File Offset: 0x00183298
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1341818, XrefRangeEnd = 1341819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type TryMakeArrayType(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SignatureTypeExtensions.NativeMethodInfoPtr_TryMakeArrayType_Private_Static_Type_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06004824 RID: 18468 RVA: 0x001850F8 File Offset: 0x001832F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1341819, XrefRangeEnd = 1341820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type TryMakeArrayType(this Type type, int rank)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rank;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SignatureTypeExtensions.NativeMethodInfoPtr_TryMakeArrayType_Private_Static_Type_Type_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x06004825 RID: 18469 RVA: 0x0018516C File Offset: 0x0018336C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1341820, XrefRangeEnd = 1341821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type TryMakeByRefType(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SignatureTypeExtensions.NativeMethodInfoPtr_TryMakeByRefType_Private_Static_Type_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06004826 RID: 18470 RVA: 0x001851CC File Offset: 0x001833CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1341821, XrefRangeEnd = 1341822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type TryMakePointerType(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SignatureTypeExtensions.NativeMethodInfoPtr_TryMakePointerType_Private_Static_Type_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06004827 RID: 18471 RVA: 0x0018522C File Offset: 0x0018342C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1341822, XrefRangeEnd = 1341823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type TryMakeGenericType(this Type type, Il2CppReferenceArray<Type> instantiation)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(instantiation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SignatureTypeExtensions.NativeMethodInfoPtr_TryMakeGenericType_Private_Static_Type_Type_Il2CppReferenceArray_1_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x06004828 RID: 18472 RVA: 0x001852A4 File Offset: 0x001834A4
		// Note: this type is marked as 'beforefieldinit'.
		static SignatureTypeExtensions()
		{
			Il2CppClassPointerStore<SignatureTypeExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "SignatureTypeExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SignatureTypeExtensions>.NativeClassPtr);
			SignatureTypeExtensions.NativeMethodInfoPtr_MatchesParameterTypeExactly_Public_Static_Boolean_Type_ParameterInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SignatureTypeExtensions>.NativeClassPtr, 100672898);
			SignatureTypeExtensions.NativeMethodInfoPtr_MatchesExactly_Internal_Static_Boolean_SignatureType_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SignatureTypeExtensions>.NativeClassPtr, 100672899);
			SignatureTypeExtensions.NativeMethodInfoPtr_TryResolveAgainstGenericMethod_Internal_Static_Type_SignatureType_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SignatureTypeExtensions>.NativeClassPtr, 100672900);
			SignatureTypeExtensions.NativeMethodInfoPtr_TryResolve_Private_Static_Type_SignatureType_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SignatureTypeExtensions>.NativeClassPtr, 100672901);
			SignatureTypeExtensions.NativeMethodInfoPtr_TryMakeArrayType_Private_Static_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SignatureTypeExtensions>.NativeClassPtr, 100672902);
			SignatureTypeExtensions.NativeMethodInfoPtr_TryMakeArrayType_Private_Static_Type_Type_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SignatureTypeExtensions>.NativeClassPtr, 100672903);
			SignatureTypeExtensions.NativeMethodInfoPtr_TryMakeByRefType_Private_Static_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SignatureTypeExtensions>.NativeClassPtr, 100672904);
			SignatureTypeExtensions.NativeMethodInfoPtr_TryMakePointerType_Private_Static_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SignatureTypeExtensions>.NativeClassPtr, 100672905);
			SignatureTypeExtensions.NativeMethodInfoPtr_TryMakeGenericType_Private_Static_Type_Type_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SignatureTypeExtensions>.NativeClassPtr, 100672906);
		}

		// Token: 0x06004829 RID: 18473 RVA: 0x0000215C File Offset: 0x0000035C
		public SignatureTypeExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04003C4D RID: 15437
		private static readonly IntPtr NativeMethodInfoPtr_MatchesParameterTypeExactly_Public_Static_Boolean_Type_ParameterInfo_0;

		// Token: 0x04003C4E RID: 15438
		private static readonly IntPtr NativeMethodInfoPtr_MatchesExactly_Internal_Static_Boolean_SignatureType_Type_0;

		// Token: 0x04003C4F RID: 15439
		private static readonly IntPtr NativeMethodInfoPtr_TryResolveAgainstGenericMethod_Internal_Static_Type_SignatureType_MethodInfo_0;

		// Token: 0x04003C50 RID: 15440
		private static readonly IntPtr NativeMethodInfoPtr_TryResolve_Private_Static_Type_SignatureType_Il2CppReferenceArray_1_Type_0;

		// Token: 0x04003C51 RID: 15441
		private static readonly IntPtr NativeMethodInfoPtr_TryMakeArrayType_Private_Static_Type_Type_0;

		// Token: 0x04003C52 RID: 15442
		private static readonly IntPtr NativeMethodInfoPtr_TryMakeArrayType_Private_Static_Type_Type_Int32_0;

		// Token: 0x04003C53 RID: 15443
		private static readonly IntPtr NativeMethodInfoPtr_TryMakeByRefType_Private_Static_Type_Type_0;

		// Token: 0x04003C54 RID: 15444
		private static readonly IntPtr NativeMethodInfoPtr_TryMakePointerType_Private_Static_Type_Type_0;

		// Token: 0x04003C55 RID: 15445
		private static readonly IntPtr NativeMethodInfoPtr_TryMakeGenericType_Private_Static_Type_Type_Il2CppReferenceArray_1_Type_0;
	}
}
