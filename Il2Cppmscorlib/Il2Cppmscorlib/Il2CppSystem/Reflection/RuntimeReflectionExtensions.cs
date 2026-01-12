using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Reflection
{
	// Token: 0x02000619 RID: 1561
	public static class RuntimeReflectionExtensions : Object
	{
		// Token: 0x0600487C RID: 18556 RVA: 0x00187674 File Offset: 0x00185874
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1341935, RefRangeEnd = 1341936, XrefRangeStart = 1341923, XrefRangeEnd = 1341935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<FieldInfo> GetRuntimeFields(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeReflectionExtensions.NativeMethodInfoPtr_GetRuntimeFields_Public_Static_IEnumerable_1_FieldInfo_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<FieldInfo>>(intPtr3) : null;
			}
		}

		// Token: 0x0600487D RID: 18557 RVA: 0x001876D4 File Offset: 0x001858D4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1341948, RefRangeEnd = 1341953, XrefRangeStart = 1341936, XrefRangeEnd = 1341948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<MethodInfo> GetRuntimeMethods(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeReflectionExtensions.NativeMethodInfoPtr_GetRuntimeMethods_Public_Static_IEnumerable_1_MethodInfo_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<MethodInfo>>(intPtr3) : null;
			}
		}

		// Token: 0x0600487E RID: 18558 RVA: 0x00187734 File Offset: 0x00185934
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1341965, RefRangeEnd = 1341970, XrefRangeStart = 1341953, XrefRangeEnd = 1341965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<PropertyInfo> GetRuntimeProperties(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeReflectionExtensions.NativeMethodInfoPtr_GetRuntimeProperties_Public_Static_IEnumerable_1_PropertyInfo_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<PropertyInfo>>(intPtr3) : null;
			}
		}

		// Token: 0x0600487F RID: 18559 RVA: 0x00187794 File Offset: 0x00185994
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1341983, RefRangeEnd = 1341986, XrefRangeStart = 1341970, XrefRangeEnd = 1341983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static FieldInfo GetRuntimeField(this Type type, string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeReflectionExtensions.NativeMethodInfoPtr_GetRuntimeField_Public_Static_FieldInfo_Type_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FieldInfo>(intPtr3) : null;
		}

		// Token: 0x06004880 RID: 18560 RVA: 0x0018780C File Offset: 0x00185A0C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1341999, RefRangeEnd = 1342004, XrefRangeStart = 1341986, XrefRangeEnd = 1341999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodInfo GetRuntimeMethod(this Type type, string name, Il2CppReferenceArray<Type> parameters)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameters);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeReflectionExtensions.NativeMethodInfoPtr_GetRuntimeMethod_Public_Static_MethodInfo_Type_String_Il2CppReferenceArray_1_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr3) : null;
		}

		// Token: 0x06004881 RID: 18561 RVA: 0x0018789C File Offset: 0x00185A9C
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1342017, RefRangeEnd = 1342025, XrefRangeStart = 1342004, XrefRangeEnd = 1342017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PropertyInfo GetRuntimeProperty(this Type type, string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeReflectionExtensions.NativeMethodInfoPtr_GetRuntimeProperty_Public_Static_PropertyInfo_Type_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyInfo>(intPtr3) : null;
		}

		// Token: 0x06004882 RID: 18562 RVA: 0x00187914 File Offset: 0x00185B14
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1342032, RefRangeEnd = 1342034, XrefRangeStart = 1342025, XrefRangeEnd = 1342032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodInfo GetRuntimeBaseDefinition(this MethodInfo method)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeReflectionExtensions.NativeMethodInfoPtr_GetRuntimeBaseDefinition_Public_Static_MethodInfo_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06004883 RID: 18563 RVA: 0x00187974 File Offset: 0x00185B74
		// Note: this type is marked as 'beforefieldinit'.
		static RuntimeReflectionExtensions()
		{
			Il2CppClassPointerStore<RuntimeReflectionExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "RuntimeReflectionExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RuntimeReflectionExtensions>.NativeClassPtr);
			RuntimeReflectionExtensions.NativeMethodInfoPtr_GetRuntimeFields_Public_Static_IEnumerable_1_FieldInfo_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeReflectionExtensions>.NativeClassPtr, 100672970);
			RuntimeReflectionExtensions.NativeMethodInfoPtr_GetRuntimeMethods_Public_Static_IEnumerable_1_MethodInfo_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeReflectionExtensions>.NativeClassPtr, 100672971);
			RuntimeReflectionExtensions.NativeMethodInfoPtr_GetRuntimeProperties_Public_Static_IEnumerable_1_PropertyInfo_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeReflectionExtensions>.NativeClassPtr, 100672972);
			RuntimeReflectionExtensions.NativeMethodInfoPtr_GetRuntimeField_Public_Static_FieldInfo_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeReflectionExtensions>.NativeClassPtr, 100672973);
			RuntimeReflectionExtensions.NativeMethodInfoPtr_GetRuntimeMethod_Public_Static_MethodInfo_Type_String_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeReflectionExtensions>.NativeClassPtr, 100672974);
			RuntimeReflectionExtensions.NativeMethodInfoPtr_GetRuntimeProperty_Public_Static_PropertyInfo_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeReflectionExtensions>.NativeClassPtr, 100672975);
			RuntimeReflectionExtensions.NativeMethodInfoPtr_GetRuntimeBaseDefinition_Public_Static_MethodInfo_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeReflectionExtensions>.NativeClassPtr, 100672976);
		}

		// Token: 0x06004884 RID: 18564 RVA: 0x0000215C File Offset: 0x0000035C
		public RuntimeReflectionExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04003CB8 RID: 15544
		private static readonly IntPtr NativeMethodInfoPtr_GetRuntimeFields_Public_Static_IEnumerable_1_FieldInfo_Type_0;

		// Token: 0x04003CB9 RID: 15545
		private static readonly IntPtr NativeMethodInfoPtr_GetRuntimeMethods_Public_Static_IEnumerable_1_MethodInfo_Type_0;

		// Token: 0x04003CBA RID: 15546
		private static readonly IntPtr NativeMethodInfoPtr_GetRuntimeProperties_Public_Static_IEnumerable_1_PropertyInfo_Type_0;

		// Token: 0x04003CBB RID: 15547
		private static readonly IntPtr NativeMethodInfoPtr_GetRuntimeField_Public_Static_FieldInfo_Type_String_0;

		// Token: 0x04003CBC RID: 15548
		private static readonly IntPtr NativeMethodInfoPtr_GetRuntimeMethod_Public_Static_MethodInfo_Type_String_Il2CppReferenceArray_1_Type_0;

		// Token: 0x04003CBD RID: 15549
		private static readonly IntPtr NativeMethodInfoPtr_GetRuntimeProperty_Public_Static_PropertyInfo_Type_String_0;

		// Token: 0x04003CBE RID: 15550
		private static readonly IntPtr NativeMethodInfoPtr_GetRuntimeBaseDefinition_Public_Static_MethodInfo_MethodInfo_0;
	}
}
