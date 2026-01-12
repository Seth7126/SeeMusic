using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem
{
	// Token: 0x020000B6 RID: 182
	public static class SecurityUtils : Object
	{
		// Token: 0x0600074D RID: 1869 RVA: 0x0002684C File Offset: 0x00024A4C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DemandReflectionAccess(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityUtils.NativeMethodInfoPtr_DemandReflectionAccess_Private_Static_Void_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x00026898 File Offset: 0x00024A98
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DemandGrantSet(Assembly assembly)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(assembly);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityUtils.NativeMethodInfoPtr_DemandGrantSet_Private_Static_Void_Assembly_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x000268E4 File Offset: 0x00024AE4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 567541, RefRangeEnd = 567544, XrefRangeStart = 567541, XrefRangeEnd = 567541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasReflectionPermission(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityUtils.NativeMethodInfoPtr_HasReflectionPermission_Private_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x0002693C File Offset: 0x00024B3C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 567545, RefRangeEnd = 567547, XrefRangeStart = 567544, XrefRangeEnd = 567545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object SecureCreateInstance(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityUtils.NativeMethodInfoPtr_SecureCreateInstance_Internal_Static_Object_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x0002699C File Offset: 0x00024B9C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 567554, RefRangeEnd = 567556, XrefRangeStart = 567547, XrefRangeEnd = 567554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object SecureCreateInstance(Type type, Il2CppReferenceArray<Object> args, bool allowNonPublic)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowNonPublic;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityUtils.NativeMethodInfoPtr_SecureCreateInstance_Internal_Static_Object_Type_Il2CppReferenceArray_1_Object_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x00026A28 File Offset: 0x00024C28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 567557, RefRangeEnd = 567558, XrefRangeStart = 567556, XrefRangeEnd = 567557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object SecureCreateInstance(Type type, Il2CppReferenceArray<Object> args)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityUtils.NativeMethodInfoPtr_SecureCreateInstance_Internal_Static_Object_Type_Il2CppReferenceArray_1_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x00026AA0 File Offset: 0x00024CA0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 567570, RefRangeEnd = 567573, XrefRangeStart = 567558, XrefRangeEnd = 567570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object SecureConstructorInvoke(Type type, Il2CppReferenceArray<Type> argTypes, Il2CppReferenceArray<Object> args, bool allowNonPublic)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(argTypes);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowNonPublic;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityUtils.NativeMethodInfoPtr_SecureConstructorInvoke_Internal_Static_Object_Type_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_Object_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x00026B44 File Offset: 0x00024D44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 567584, RefRangeEnd = 567585, XrefRangeStart = 567573, XrefRangeEnd = 567584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object SecureConstructorInvoke(Type type, Il2CppReferenceArray<Type> argTypes, Il2CppReferenceArray<Object> args, bool allowNonPublic, BindingFlags extraFlags)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(argTypes);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowNonPublic;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref extraFlags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityUtils.NativeMethodInfoPtr_SecureConstructorInvoke_Internal_Static_Object_Type_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_Object_Boolean_BindingFlags_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x00026BF8 File Offset: 0x00024DF8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 567587, RefRangeEnd = 567589, XrefRangeStart = 567585, XrefRangeEnd = 567587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GenericArgumentsAreVisible(MethodInfo method)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityUtils.NativeMethodInfoPtr_GenericArgumentsAreVisible_Private_Static_Boolean_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x00026C50 File Offset: 0x00024E50
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 567601, RefRangeEnd = 567607, XrefRangeStart = 567589, XrefRangeEnd = 567601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object MethodInfoInvoke(MethodInfo method, Object target, Il2CppReferenceArray<Object> args)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecurityUtils.NativeMethodInfoPtr_MethodInfoInvoke_Internal_Static_Object_MethodInfo_Object_Il2CppReferenceArray_1_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x00026CE0 File Offset: 0x00024EE0
		// Note: this type is marked as 'beforefieldinit'.
		static SecurityUtils()
		{
			Il2CppClassPointerStore<SecurityUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System", "SecurityUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SecurityUtils>.NativeClassPtr);
			SecurityUtils.NativeMethodInfoPtr_DemandReflectionAccess_Private_Static_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityUtils>.NativeClassPtr, 100664184);
			SecurityUtils.NativeMethodInfoPtr_DemandGrantSet_Private_Static_Void_Assembly_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityUtils>.NativeClassPtr, 100664185);
			SecurityUtils.NativeMethodInfoPtr_HasReflectionPermission_Private_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityUtils>.NativeClassPtr, 100664186);
			SecurityUtils.NativeMethodInfoPtr_SecureCreateInstance_Internal_Static_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityUtils>.NativeClassPtr, 100664187);
			SecurityUtils.NativeMethodInfoPtr_SecureCreateInstance_Internal_Static_Object_Type_Il2CppReferenceArray_1_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityUtils>.NativeClassPtr, 100664188);
			SecurityUtils.NativeMethodInfoPtr_SecureCreateInstance_Internal_Static_Object_Type_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityUtils>.NativeClassPtr, 100664189);
			SecurityUtils.NativeMethodInfoPtr_SecureConstructorInvoke_Internal_Static_Object_Type_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityUtils>.NativeClassPtr, 100664190);
			SecurityUtils.NativeMethodInfoPtr_SecureConstructorInvoke_Internal_Static_Object_Type_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_Object_Boolean_BindingFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityUtils>.NativeClassPtr, 100664191);
			SecurityUtils.NativeMethodInfoPtr_GenericArgumentsAreVisible_Private_Static_Boolean_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityUtils>.NativeClassPtr, 100664192);
			SecurityUtils.NativeMethodInfoPtr_MethodInfoInvoke_Internal_Static_Object_MethodInfo_Object_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecurityUtils>.NativeClassPtr, 100664193);
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x0000257C File Offset: 0x0000077C
		public SecurityUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400057B RID: 1403
		private static readonly IntPtr NativeMethodInfoPtr_DemandReflectionAccess_Private_Static_Void_Type_0;

		// Token: 0x0400057C RID: 1404
		private static readonly IntPtr NativeMethodInfoPtr_DemandGrantSet_Private_Static_Void_Assembly_0;

		// Token: 0x0400057D RID: 1405
		private static readonly IntPtr NativeMethodInfoPtr_HasReflectionPermission_Private_Static_Boolean_Type_0;

		// Token: 0x0400057E RID: 1406
		private static readonly IntPtr NativeMethodInfoPtr_SecureCreateInstance_Internal_Static_Object_Type_0;

		// Token: 0x0400057F RID: 1407
		private static readonly IntPtr NativeMethodInfoPtr_SecureCreateInstance_Internal_Static_Object_Type_Il2CppReferenceArray_1_Object_Boolean_0;

		// Token: 0x04000580 RID: 1408
		private static readonly IntPtr NativeMethodInfoPtr_SecureCreateInstance_Internal_Static_Object_Type_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04000581 RID: 1409
		private static readonly IntPtr NativeMethodInfoPtr_SecureConstructorInvoke_Internal_Static_Object_Type_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_Object_Boolean_0;

		// Token: 0x04000582 RID: 1410
		private static readonly IntPtr NativeMethodInfoPtr_SecureConstructorInvoke_Internal_Static_Object_Type_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_Object_Boolean_BindingFlags_0;

		// Token: 0x04000583 RID: 1411
		private static readonly IntPtr NativeMethodInfoPtr_GenericArgumentsAreVisible_Private_Static_Boolean_MethodInfo_0;

		// Token: 0x04000584 RID: 1412
		private static readonly IntPtr NativeMethodInfoPtr_MethodInfoInvoke_Internal_Static_Object_MethodInfo_Object_Il2CppReferenceArray_1_Object_0;
	}
}
