using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x020000A5 RID: 165
	public static class ReflectionUtils : Object
	{
		// Token: 0x06000757 RID: 1879 RVA: 0x00028B88 File Offset: 0x00026D88
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 886255, RefRangeEnd = 886259, XrefRangeStart = 886249, XrefRangeEnd = 886255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsVirtual(this PropertyInfo propertyInfo)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(propertyInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_IsVirtual_Public_Static_Boolean_PropertyInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x00028BE0 File Offset: 0x00026DE0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 886262, RefRangeEnd = 886264, XrefRangeStart = 886259, XrefRangeEnd = 886262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodInfo GetBaseDefinition(this PropertyInfo propertyInfo)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(propertyInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_GetBaseDefinition_Public_Static_MethodInfo_PropertyInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x00028C40 File Offset: 0x00026E40
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 886270, RefRangeEnd = 886272, XrefRangeStart = 886264, XrefRangeEnd = 886270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsPublic(PropertyInfo property)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(property);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_IsPublic_Public_Static_Boolean_PropertyInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x00028C98 File Offset: 0x00026E98
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 886273, RefRangeEnd = 886274, XrefRangeStart = 886272, XrefRangeEnd = 886273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetObjectType(Object v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(v);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_GetObjectType_Public_Static_Type_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x00028CF8 File Offset: 0x00026EF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 886305, RefRangeEnd = 886306, XrefRangeStart = 886274, XrefRangeEnd = 886305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetTypeName(Type t, TypeNameAssemblyFormatHandling assemblyFormat, ISerializationBinder binder)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref assemblyFormat;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(binder);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_GetTypeName_Public_Static_String_Type_TypeNameAssemblyFormatHandling_ISerializationBinder_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x00028D78 File Offset: 0x00026F78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 886306, XrefRangeEnd = 886309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetFullyQualifiedTypeName(Type t, ISerializationBinder binder)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(binder);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_GetFullyQualifiedTypeName_Private_Static_String_Type_ISerializationBinder_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x00028DE4 File Offset: 0x00026FE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 886309, XrefRangeEnd = 886324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string RemoveAssemblyDetails(string fullyQualifiedTypeName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fullyQualifiedTypeName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_RemoveAssemblyDetails_Private_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x00028E38 File Offset: 0x00027038
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 886335, RefRangeEnd = 886338, XrefRangeStart = 886324, XrefRangeEnd = 886335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasDefaultConstructor(Type t, bool nonPublic)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nonPublic;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_HasDefaultConstructor_Public_Static_Boolean_Type_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x00028EA4 File Offset: 0x000270A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 886338, XrefRangeEnd = 886342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ConstructorInfo GetDefaultConstructor(Type t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_GetDefaultConstructor_Public_Static_ConstructorInfo_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConstructorInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x00028F04 File Offset: 0x00027104
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 886361, RefRangeEnd = 886365, XrefRangeStart = 886342, XrefRangeEnd = 886361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ConstructorInfo GetDefaultConstructor(Type t, bool nonPublic)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nonPublic;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_GetDefaultConstructor_Public_Static_ConstructorInfo_Type_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConstructorInfo>(intPtr3) : null;
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x00028F78 File Offset: 0x00027178
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 886369, RefRangeEnd = 886371, XrefRangeStart = 886365, XrefRangeEnd = 886369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsNullable(Type t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_IsNullable_Public_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x00028FD0 File Offset: 0x000271D0
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 886375, RefRangeEnd = 886393, XrefRangeStart = 886371, XrefRangeEnd = 886375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsNullableType(Type t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_IsNullableType_Public_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x00029028 File Offset: 0x00027228
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 886393, XrefRangeEnd = 886398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type EnsureNotNullableType(Type t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_EnsureNotNullableType_Public_Static_Type_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x00029088 File Offset: 0x00027288
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 886400, RefRangeEnd = 886401, XrefRangeStart = 886398, XrefRangeEnd = 886400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type EnsureNotByRefType(Type t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_EnsureNotByRefType_Public_Static_Type_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x000290E8 File Offset: 0x000272E8
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 886405, RefRangeEnd = 886413, XrefRangeStart = 886401, XrefRangeEnd = 886405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsGenericDefinition(Type type, Type genericInterfaceDefinition)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(genericInterfaceDefinition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_IsGenericDefinition_Public_Static_Boolean_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x00029158 File Offset: 0x00027358
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 886417, RefRangeEnd = 886419, XrefRangeStart = 886413, XrefRangeEnd = 886417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ImplementsGenericDefinition(Type type, Type genericInterfaceDefinition)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(genericInterfaceDefinition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_ImplementsGenericDefinition_Public_Static_Boolean_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x000291C8 File Offset: 0x000273C8
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 886430, RefRangeEnd = 886441, XrefRangeStart = 886419, XrefRangeEnd = 886430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ImplementsGenericDefinition(Type type, Type genericInterfaceDefinition, out Type implementingType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(genericInterfaceDefinition);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_ImplementsGenericDefinition_Public_Static_Boolean_Type_Type_byref_Type_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			implementingType = ((intPtr4 == 0) ? null : new Type(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x00029268 File Offset: 0x00027468
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 886445, RefRangeEnd = 886448, XrefRangeStart = 886441, XrefRangeEnd = 886445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool InheritsGenericDefinition(Type type, Type genericClassDefinition)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(genericClassDefinition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_InheritsGenericDefinition_Public_Static_Boolean_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x000292D8 File Offset: 0x000274D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 886464, RefRangeEnd = 886465, XrefRangeStart = 886448, XrefRangeEnd = 886464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool InheritsGenericDefinition(Type type, Type genericClassDefinition, out Type implementingType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(genericClassDefinition);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_InheritsGenericDefinition_Public_Static_Boolean_Type_Type_byref_Type_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			implementingType = ((intPtr4 == 0) ? null : new Type(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x00029378 File Offset: 0x00027578
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 886465, XrefRangeEnd = 886473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool InheritsGenericDefinitionInternal(Type type, Type genericClassDefinition, out Type implementingType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(genericClassDefinition);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_InheritsGenericDefinitionInternal_Private_Static_Boolean_Type_Type_byref_Type_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			implementingType = ((intPtr4 == 0) ? null : new Type(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x00029418 File Offset: 0x00027618
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 886491, RefRangeEnd = 886493, XrefRangeStart = 886473, XrefRangeEnd = 886491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetCollectionItemType(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_GetCollectionItemType_Public_Static_Type_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x00029478 File Offset: 0x00027678
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 886512, RefRangeEnd = 886513, XrefRangeStart = 886493, XrefRangeEnd = 886512, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetDictionaryKeyValueTypes(Type dictionaryType, out Type keyType, out Type valueType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dictionaryType);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_GetDictionaryKeyValueTypes_Public_Static_Void_Type_byref_Type_byref_Type_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			keyType = ((intPtr5 == 0) ? null : new Type(intPtr5));
			IntPtr intPtr6 = intPtr2;
			valueType = ((intPtr6 == 0) ? null : new Type(intPtr6));
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x00029520 File Offset: 0x00027720
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 886541, RefRangeEnd = 886547, XrefRangeStart = 886513, XrefRangeEnd = 886541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetMemberUnderlyingType(MemberInfo member)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_GetMemberUnderlyingType_Public_Static_Type_MemberInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x00029580 File Offset: 0x00027780
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 886557, RefRangeEnd = 886558, XrefRangeStart = 886547, XrefRangeEnd = 886557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsByRefLikeType(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_IsByRefLikeType_Public_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x000295D8 File Offset: 0x000277D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 886560, RefRangeEnd = 886561, XrefRangeStart = 886558, XrefRangeEnd = 886560, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsIndexedProperty(PropertyInfo property)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(property);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_IsIndexedProperty_Public_Static_Boolean_PropertyInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x00029630 File Offset: 0x00027830
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 886569, RefRangeEnd = 886570, XrefRangeStart = 886561, XrefRangeEnd = 886569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object GetMemberValue(MemberInfo member, Object target)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_GetMemberValue_Public_Static_Object_MemberInfo_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x000296A8 File Offset: 0x000278A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 886578, RefRangeEnd = 886579, XrefRangeStart = 886570, XrefRangeEnd = 886578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetMemberValue(MemberInfo member, Object target, Object value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_SetMemberValue_Public_Static_Void_MemberInfo_Object_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x00029724 File Offset: 0x00027924
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 886583, RefRangeEnd = 886586, XrefRangeStart = 886579, XrefRangeEnd = 886583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CanReadMemberValue(MemberInfo member, bool nonPublic)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nonPublic;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_CanReadMemberValue_Public_Static_Boolean_MemberInfo_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x00029790 File Offset: 0x00027990
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 886592, RefRangeEnd = 886596, XrefRangeStart = 886586, XrefRangeEnd = 886592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CanSetMemberValue(MemberInfo member, bool nonPublic, bool canSetReadOnly)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nonPublic;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref canSetReadOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_CanSetMemberValue_Public_Static_Boolean_MemberInfo_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x00029810 File Offset: 0x00027A10
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 886721, RefRangeEnd = 886723, XrefRangeStart = 886596, XrefRangeEnd = 886721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<MemberInfo> GetFieldsAndProperties(Type type, BindingFlags bindingAttr)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bindingAttr;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_GetFieldsAndProperties_Public_Static_List_1_MemberInfo_Type_BindingFlags_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<MemberInfo>>(intPtr3) : null;
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x00029884 File Offset: 0x00027A84
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 886740, RefRangeEnd = 886741, XrefRangeStart = 886723, XrefRangeEnd = 886740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsOverridenGenericMember(MemberInfo memberInfo, BindingFlags bindingAttr)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(memberInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bindingAttr;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_IsOverridenGenericMember_Private_Static_Boolean_MemberInfo_BindingFlags_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x000298F0 File Offset: 0x00027AF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 886744, RefRangeEnd = 886745, XrefRangeStart = 886741, XrefRangeEnd = 886744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T GetAttribute<T>(Object attributeProvider) where T : Attribute
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributeProvider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.MethodInfoStoreGeneric_GetAttribute_Public_Static_T_Object_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x00029948 File Offset: 0x00027B48
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 886748, RefRangeEnd = 886750, XrefRangeStart = 886745, XrefRangeEnd = 886748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T GetAttribute<T>(Object attributeProvider, bool inherit) where T : Attribute
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributeProvider);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inherit;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.MethodInfoStoreGeneric_GetAttribute_Public_Static_T_Object_Boolean_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x000299B0 File Offset: 0x00027BB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 886750, XrefRangeEnd = 886760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppArrayBase<T> GetAttributes<T>(Object attributeProvider, bool inherit) where T : Attribute
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributeProvider);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inherit;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.MethodInfoStoreGeneric_GetAttributes_Public_Static_Il2CppArrayBase_1_T_Object_Boolean_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x00029A18 File Offset: 0x00027C18
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 886820, RefRangeEnd = 886823, XrefRangeStart = 886760, XrefRangeEnd = 886820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<Attribute> GetAttributes(Object attributeProvider, Type attributeType, bool inherit)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributeProvider);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributeType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inherit;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_GetAttributes_Public_Static_Il2CppReferenceArray_1_Attribute_Object_Type_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Attribute>>(intPtr3) : null;
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x00029AA4 File Offset: 0x00027CA4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 886840, RefRangeEnd = 886842, XrefRangeStart = 886823, XrefRangeEnd = 886840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static StructMultiKey<string, string> SplitFullyQualifiedTypeName(string fullyQualifiedTypeName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fullyQualifiedTypeName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_SplitFullyQualifiedTypeName_Public_Static_StructMultiKey_2_String_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new StructMultiKey<string, string>(intPtr);
			}
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x00029AF8 File Offset: 0x00027CF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 886842, XrefRangeEnd = 886846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Nullable<int> GetAssemblyDelimiterIndex(string fullyQualifiedTypeName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fullyQualifiedTypeName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_GetAssemblyDelimiterIndex_Private_Static_Nullable_1_Int32_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<int>(intPtr);
			}
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x00029B4C File Offset: 0x00027D4C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 886855, RefRangeEnd = 886859, XrefRangeStart = 886846, XrefRangeEnd = 886855, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MemberInfo GetMemberInfoFromType(Type targetType, MemberInfo memberInfo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(targetType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memberInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_GetMemberInfoFromType_Public_Static_MemberInfo_Type_MemberInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MemberInfo>(intPtr3) : null;
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x00029BC4 File Offset: 0x00027DC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 886859, XrefRangeEnd = 886881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<FieldInfo> GetFields(Type targetType, BindingFlags bindingAttr)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(targetType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bindingAttr;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_GetFields_Public_Static_IEnumerable_1_FieldInfo_Type_BindingFlags_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<FieldInfo>>(intPtr3) : null;
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x00029C38 File Offset: 0x00027E38
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 886910, RefRangeEnd = 886912, XrefRangeStart = 886881, XrefRangeEnd = 886910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetChildPrivateFields(IList<MemberInfo> initialFields, Type type, BindingFlags bindingAttr)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(initialFields);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bindingAttr;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_GetChildPrivateFields_Private_Static_Void_IList_1_MemberInfo_Type_BindingFlags_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x00029CB0 File Offset: 0x00027EB0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 886947, RefRangeEnd = 886948, XrefRangeStart = 886912, XrefRangeEnd = 886947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<PropertyInfo> GetProperties(Type targetType, BindingFlags bindingAttr)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(targetType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bindingAttr;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_GetProperties_Public_Static_IEnumerable_1_PropertyInfo_Type_BindingFlags_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<PropertyInfo>>(intPtr3) : null;
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x00029D24 File Offset: 0x00027F24
		[CallerCount(0)]
		public unsafe static BindingFlags RemoveFlag(this BindingFlags bindingAttr, BindingFlags flag)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bindingAttr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flag;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_RemoveFlag_Public_Static_BindingFlags_BindingFlags_BindingFlags_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x00029D8C File Offset: 0x00027F8C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 887009, RefRangeEnd = 887010, XrefRangeStart = 886948, XrefRangeEnd = 887009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetChildPrivateProperties(IList<PropertyInfo> initialProperties, Type type, BindingFlags bindingAttr)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(initialProperties);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bindingAttr;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_GetChildPrivateProperties_Private_Static_Void_IList_1_PropertyInfo_Type_BindingFlags_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x00029E04 File Offset: 0x00028004
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 887026, RefRangeEnd = 887027, XrefRangeStart = 887010, XrefRangeEnd = 887026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsMethodOverridden(Type currentType, Type methodDeclaringType, string method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(currentType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(methodDeclaringType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_IsMethodOverridden_Public_Static_Boolean_Type_Type_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x00029E8C File Offset: 0x0002808C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 887048, RefRangeEnd = 887051, XrefRangeStart = 887027, XrefRangeEnd = 887048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object GetDefaultValue(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.NativeMethodInfoPtr_GetDefaultValue_Public_Static_Object_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x00029EEC File Offset: 0x000280EC
		// Note: this type is marked as 'beforefieldinit'.
		static ReflectionUtils()
		{
			Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Utilities", "ReflectionUtils");
			ReflectionUtils.NativeFieldInfoPtr_EmptyTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, "EmptyTypes");
			ReflectionUtils.NativeMethodInfoPtr_IsVirtual_Public_Static_Boolean_PropertyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664207);
			ReflectionUtils.NativeMethodInfoPtr_GetBaseDefinition_Public_Static_MethodInfo_PropertyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664208);
			ReflectionUtils.NativeMethodInfoPtr_IsPublic_Public_Static_Boolean_PropertyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664209);
			ReflectionUtils.NativeMethodInfoPtr_GetObjectType_Public_Static_Type_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664210);
			ReflectionUtils.NativeMethodInfoPtr_GetTypeName_Public_Static_String_Type_TypeNameAssemblyFormatHandling_ISerializationBinder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664211);
			ReflectionUtils.NativeMethodInfoPtr_GetFullyQualifiedTypeName_Private_Static_String_Type_ISerializationBinder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664212);
			ReflectionUtils.NativeMethodInfoPtr_RemoveAssemblyDetails_Private_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664213);
			ReflectionUtils.NativeMethodInfoPtr_HasDefaultConstructor_Public_Static_Boolean_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664214);
			ReflectionUtils.NativeMethodInfoPtr_GetDefaultConstructor_Public_Static_ConstructorInfo_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664215);
			ReflectionUtils.NativeMethodInfoPtr_GetDefaultConstructor_Public_Static_ConstructorInfo_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664216);
			ReflectionUtils.NativeMethodInfoPtr_IsNullable_Public_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664217);
			ReflectionUtils.NativeMethodInfoPtr_IsNullableType_Public_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664218);
			ReflectionUtils.NativeMethodInfoPtr_EnsureNotNullableType_Public_Static_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664219);
			ReflectionUtils.NativeMethodInfoPtr_EnsureNotByRefType_Public_Static_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664220);
			ReflectionUtils.NativeMethodInfoPtr_IsGenericDefinition_Public_Static_Boolean_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664221);
			ReflectionUtils.NativeMethodInfoPtr_ImplementsGenericDefinition_Public_Static_Boolean_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664222);
			ReflectionUtils.NativeMethodInfoPtr_ImplementsGenericDefinition_Public_Static_Boolean_Type_Type_byref_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664223);
			ReflectionUtils.NativeMethodInfoPtr_InheritsGenericDefinition_Public_Static_Boolean_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664224);
			ReflectionUtils.NativeMethodInfoPtr_InheritsGenericDefinition_Public_Static_Boolean_Type_Type_byref_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664225);
			ReflectionUtils.NativeMethodInfoPtr_InheritsGenericDefinitionInternal_Private_Static_Boolean_Type_Type_byref_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664226);
			ReflectionUtils.NativeMethodInfoPtr_GetCollectionItemType_Public_Static_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664227);
			ReflectionUtils.NativeMethodInfoPtr_GetDictionaryKeyValueTypes_Public_Static_Void_Type_byref_Type_byref_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664228);
			ReflectionUtils.NativeMethodInfoPtr_GetMemberUnderlyingType_Public_Static_Type_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664229);
			ReflectionUtils.NativeMethodInfoPtr_IsByRefLikeType_Public_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664230);
			ReflectionUtils.NativeMethodInfoPtr_IsIndexedProperty_Public_Static_Boolean_PropertyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664231);
			ReflectionUtils.NativeMethodInfoPtr_GetMemberValue_Public_Static_Object_MemberInfo_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664232);
			ReflectionUtils.NativeMethodInfoPtr_SetMemberValue_Public_Static_Void_MemberInfo_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664233);
			ReflectionUtils.NativeMethodInfoPtr_CanReadMemberValue_Public_Static_Boolean_MemberInfo_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664234);
			ReflectionUtils.NativeMethodInfoPtr_CanSetMemberValue_Public_Static_Boolean_MemberInfo_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664235);
			ReflectionUtils.NativeMethodInfoPtr_GetFieldsAndProperties_Public_Static_List_1_MemberInfo_Type_BindingFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664236);
			ReflectionUtils.NativeMethodInfoPtr_IsOverridenGenericMember_Private_Static_Boolean_MemberInfo_BindingFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664237);
			ReflectionUtils.NativeMethodInfoPtr_GetAttribute_Public_Static_T_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664238);
			ReflectionUtils.NativeMethodInfoPtr_GetAttribute_Public_Static_T_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664239);
			ReflectionUtils.NativeMethodInfoPtr_GetAttributes_Public_Static_Il2CppArrayBase_1_T_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664240);
			ReflectionUtils.NativeMethodInfoPtr_GetAttributes_Public_Static_Il2CppReferenceArray_1_Attribute_Object_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664241);
			ReflectionUtils.NativeMethodInfoPtr_SplitFullyQualifiedTypeName_Public_Static_StructMultiKey_2_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664242);
			ReflectionUtils.NativeMethodInfoPtr_GetAssemblyDelimiterIndex_Private_Static_Nullable_1_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664243);
			ReflectionUtils.NativeMethodInfoPtr_GetMemberInfoFromType_Public_Static_MemberInfo_Type_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664244);
			ReflectionUtils.NativeMethodInfoPtr_GetFields_Public_Static_IEnumerable_1_FieldInfo_Type_BindingFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664245);
			ReflectionUtils.NativeMethodInfoPtr_GetChildPrivateFields_Private_Static_Void_IList_1_MemberInfo_Type_BindingFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664246);
			ReflectionUtils.NativeMethodInfoPtr_GetProperties_Public_Static_IEnumerable_1_PropertyInfo_Type_BindingFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664247);
			ReflectionUtils.NativeMethodInfoPtr_RemoveFlag_Public_Static_BindingFlags_BindingFlags_BindingFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664248);
			ReflectionUtils.NativeMethodInfoPtr_GetChildPrivateProperties_Private_Static_Void_IList_1_PropertyInfo_Type_BindingFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664249);
			ReflectionUtils.NativeMethodInfoPtr_IsMethodOverridden_Public_Static_Boolean_Type_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664250);
			ReflectionUtils.NativeMethodInfoPtr_GetDefaultValue_Public_Static_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, 100664251);
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x00002B3B File Offset: 0x00000D3B
		public ReflectionUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000786 RID: 1926 RVA: 0x0002A2AC File Offset: 0x000284AC
		// (set) Token: 0x06000787 RID: 1927 RVA: 0x0002A2D7 File Offset: 0x000284D7
		public unsafe static Il2CppReferenceArray<Type> EmptyTypes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ReflectionUtils.NativeFieldInfoPtr_EmptyTypes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ReflectionUtils.NativeFieldInfoPtr_EmptyTypes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040005CA RID: 1482
		private static readonly IntPtr NativeFieldInfoPtr_EmptyTypes;

		// Token: 0x040005CB RID: 1483
		private static readonly IntPtr NativeMethodInfoPtr_IsVirtual_Public_Static_Boolean_PropertyInfo_0;

		// Token: 0x040005CC RID: 1484
		private static readonly IntPtr NativeMethodInfoPtr_GetBaseDefinition_Public_Static_MethodInfo_PropertyInfo_0;

		// Token: 0x040005CD RID: 1485
		private static readonly IntPtr NativeMethodInfoPtr_IsPublic_Public_Static_Boolean_PropertyInfo_0;

		// Token: 0x040005CE RID: 1486
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectType_Public_Static_Type_Object_0;

		// Token: 0x040005CF RID: 1487
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeName_Public_Static_String_Type_TypeNameAssemblyFormatHandling_ISerializationBinder_0;

		// Token: 0x040005D0 RID: 1488
		private static readonly IntPtr NativeMethodInfoPtr_GetFullyQualifiedTypeName_Private_Static_String_Type_ISerializationBinder_0;

		// Token: 0x040005D1 RID: 1489
		private static readonly IntPtr NativeMethodInfoPtr_RemoveAssemblyDetails_Private_Static_String_String_0;

		// Token: 0x040005D2 RID: 1490
		private static readonly IntPtr NativeMethodInfoPtr_HasDefaultConstructor_Public_Static_Boolean_Type_Boolean_0;

		// Token: 0x040005D3 RID: 1491
		private static readonly IntPtr NativeMethodInfoPtr_GetDefaultConstructor_Public_Static_ConstructorInfo_Type_0;

		// Token: 0x040005D4 RID: 1492
		private static readonly IntPtr NativeMethodInfoPtr_GetDefaultConstructor_Public_Static_ConstructorInfo_Type_Boolean_0;

		// Token: 0x040005D5 RID: 1493
		private static readonly IntPtr NativeMethodInfoPtr_IsNullable_Public_Static_Boolean_Type_0;

		// Token: 0x040005D6 RID: 1494
		private static readonly IntPtr NativeMethodInfoPtr_IsNullableType_Public_Static_Boolean_Type_0;

		// Token: 0x040005D7 RID: 1495
		private static readonly IntPtr NativeMethodInfoPtr_EnsureNotNullableType_Public_Static_Type_Type_0;

		// Token: 0x040005D8 RID: 1496
		private static readonly IntPtr NativeMethodInfoPtr_EnsureNotByRefType_Public_Static_Type_Type_0;

		// Token: 0x040005D9 RID: 1497
		private static readonly IntPtr NativeMethodInfoPtr_IsGenericDefinition_Public_Static_Boolean_Type_Type_0;

		// Token: 0x040005DA RID: 1498
		private static readonly IntPtr NativeMethodInfoPtr_ImplementsGenericDefinition_Public_Static_Boolean_Type_Type_0;

		// Token: 0x040005DB RID: 1499
		private static readonly IntPtr NativeMethodInfoPtr_ImplementsGenericDefinition_Public_Static_Boolean_Type_Type_byref_Type_0;

		// Token: 0x040005DC RID: 1500
		private static readonly IntPtr NativeMethodInfoPtr_InheritsGenericDefinition_Public_Static_Boolean_Type_Type_0;

		// Token: 0x040005DD RID: 1501
		private static readonly IntPtr NativeMethodInfoPtr_InheritsGenericDefinition_Public_Static_Boolean_Type_Type_byref_Type_0;

		// Token: 0x040005DE RID: 1502
		private static readonly IntPtr NativeMethodInfoPtr_InheritsGenericDefinitionInternal_Private_Static_Boolean_Type_Type_byref_Type_0;

		// Token: 0x040005DF RID: 1503
		private static readonly IntPtr NativeMethodInfoPtr_GetCollectionItemType_Public_Static_Type_Type_0;

		// Token: 0x040005E0 RID: 1504
		private static readonly IntPtr NativeMethodInfoPtr_GetDictionaryKeyValueTypes_Public_Static_Void_Type_byref_Type_byref_Type_0;

		// Token: 0x040005E1 RID: 1505
		private static readonly IntPtr NativeMethodInfoPtr_GetMemberUnderlyingType_Public_Static_Type_MemberInfo_0;

		// Token: 0x040005E2 RID: 1506
		private static readonly IntPtr NativeMethodInfoPtr_IsByRefLikeType_Public_Static_Boolean_Type_0;

		// Token: 0x040005E3 RID: 1507
		private static readonly IntPtr NativeMethodInfoPtr_IsIndexedProperty_Public_Static_Boolean_PropertyInfo_0;

		// Token: 0x040005E4 RID: 1508
		private static readonly IntPtr NativeMethodInfoPtr_GetMemberValue_Public_Static_Object_MemberInfo_Object_0;

		// Token: 0x040005E5 RID: 1509
		private static readonly IntPtr NativeMethodInfoPtr_SetMemberValue_Public_Static_Void_MemberInfo_Object_Object_0;

		// Token: 0x040005E6 RID: 1510
		private static readonly IntPtr NativeMethodInfoPtr_CanReadMemberValue_Public_Static_Boolean_MemberInfo_Boolean_0;

		// Token: 0x040005E7 RID: 1511
		private static readonly IntPtr NativeMethodInfoPtr_CanSetMemberValue_Public_Static_Boolean_MemberInfo_Boolean_Boolean_0;

		// Token: 0x040005E8 RID: 1512
		private static readonly IntPtr NativeMethodInfoPtr_GetFieldsAndProperties_Public_Static_List_1_MemberInfo_Type_BindingFlags_0;

		// Token: 0x040005E9 RID: 1513
		private static readonly IntPtr NativeMethodInfoPtr_IsOverridenGenericMember_Private_Static_Boolean_MemberInfo_BindingFlags_0;

		// Token: 0x040005EA RID: 1514
		private static readonly IntPtr NativeMethodInfoPtr_GetAttribute_Public_Static_T_Object_0;

		// Token: 0x040005EB RID: 1515
		private static readonly IntPtr NativeMethodInfoPtr_GetAttribute_Public_Static_T_Object_Boolean_0;

		// Token: 0x040005EC RID: 1516
		private static readonly IntPtr NativeMethodInfoPtr_GetAttributes_Public_Static_Il2CppArrayBase_1_T_Object_Boolean_0;

		// Token: 0x040005ED RID: 1517
		private static readonly IntPtr NativeMethodInfoPtr_GetAttributes_Public_Static_Il2CppReferenceArray_1_Attribute_Object_Type_Boolean_0;

		// Token: 0x040005EE RID: 1518
		private static readonly IntPtr NativeMethodInfoPtr_SplitFullyQualifiedTypeName_Public_Static_StructMultiKey_2_String_String_String_0;

		// Token: 0x040005EF RID: 1519
		private static readonly IntPtr NativeMethodInfoPtr_GetAssemblyDelimiterIndex_Private_Static_Nullable_1_Int32_String_0;

		// Token: 0x040005F0 RID: 1520
		private static readonly IntPtr NativeMethodInfoPtr_GetMemberInfoFromType_Public_Static_MemberInfo_Type_MemberInfo_0;

		// Token: 0x040005F1 RID: 1521
		private static readonly IntPtr NativeMethodInfoPtr_GetFields_Public_Static_IEnumerable_1_FieldInfo_Type_BindingFlags_0;

		// Token: 0x040005F2 RID: 1522
		private static readonly IntPtr NativeMethodInfoPtr_GetChildPrivateFields_Private_Static_Void_IList_1_MemberInfo_Type_BindingFlags_0;

		// Token: 0x040005F3 RID: 1523
		private static readonly IntPtr NativeMethodInfoPtr_GetProperties_Public_Static_IEnumerable_1_PropertyInfo_Type_BindingFlags_0;

		// Token: 0x040005F4 RID: 1524
		private static readonly IntPtr NativeMethodInfoPtr_RemoveFlag_Public_Static_BindingFlags_BindingFlags_BindingFlags_0;

		// Token: 0x040005F5 RID: 1525
		private static readonly IntPtr NativeMethodInfoPtr_GetChildPrivateProperties_Private_Static_Void_IList_1_PropertyInfo_Type_BindingFlags_0;

		// Token: 0x040005F6 RID: 1526
		private static readonly IntPtr NativeMethodInfoPtr_IsMethodOverridden_Public_Static_Boolean_Type_Type_String_0;

		// Token: 0x040005F7 RID: 1527
		private static readonly IntPtr NativeMethodInfoPtr_GetDefaultValue_Public_Static_Object_Type_0;

		// Token: 0x020000A6 RID: 166
		[ObfuscatedName("Newtonsoft.Json.Utilities.ReflectionUtils/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique : Object
		{
			// Token: 0x06000788 RID: 1928 RVA: 0x0002A2EC File Offset: 0x000284EC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000789 RID: 1929 RVA: 0x0002A338 File Offset: 0x00028538
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 886216, XrefRangeEnd = 886219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetDefaultConstructor_b__11_0(ConstructorInfo c)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(c);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique.NativeMethodInfoPtr__GetDefaultConstructor_b__11_0_Internal_Boolean_ConstructorInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600078A RID: 1930 RVA: 0x0002A3A0 File Offset: 0x000285A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 886219, XrefRangeEnd = 886220, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetFieldsAndProperties_b__31_0(MemberInfo m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique.NativeMethodInfoPtr__GetFieldsAndProperties_b__31_0_Internal_String_MemberInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x0600078B RID: 1931 RVA: 0x0002A404 File Offset: 0x00028604
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 886220, XrefRangeEnd = 886221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Type _GetMemberInfoFromType_b__39_0(ParameterInfo p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique.NativeMethodInfoPtr__GetMemberInfoFromType_b__39_0_Internal_Type_ParameterInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
				}
			}

			// Token: 0x0600078C RID: 1932 RVA: 0x0002A474 File Offset: 0x00028674
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 886221, XrefRangeEnd = 886223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetChildPrivateFields_b__41_0(FieldInfo f)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(f);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique.NativeMethodInfoPtr__GetChildPrivateFields_b__41_0_Internal_Boolean_FieldInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600078D RID: 1933 RVA: 0x0002A4DC File Offset: 0x000286DC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique()
			{
				Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique>.NativeClassPtr);
				ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique>.NativeClassPtr, "<>9");
				ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique.NativeFieldInfoPtr___9__11_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique>.NativeClassPtr, "<>9__11_0");
				ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique.NativeFieldInfoPtr___9__31_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique>.NativeClassPtr, "<>9__31_0");
				ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique.NativeFieldInfoPtr___9__39_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique>.NativeClassPtr, "<>9__39_0");
				ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique.NativeFieldInfoPtr___9__41_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique>.NativeClassPtr, "<>9__41_0");
				ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique>.NativeClassPtr, 100664253);
				ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique.NativeMethodInfoPtr__GetDefaultConstructor_b__11_0_Internal_Boolean_ConstructorInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique>.NativeClassPtr, 100664254);
				ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique.NativeMethodInfoPtr__GetFieldsAndProperties_b__31_0_Internal_String_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique>.NativeClassPtr, 100664255);
				ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique.NativeMethodInfoPtr__GetMemberInfoFromType_b__39_0_Internal_Type_ParameterInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique>.NativeClassPtr, 100664256);
				ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique.NativeMethodInfoPtr__GetChildPrivateFields_b__41_0_Internal_Boolean_FieldInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique>.NativeClassPtr, 100664257);
			}

			// Token: 0x0600078E RID: 1934 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000201 RID: 513
			// (get) Token: 0x0600078F RID: 1935 RVA: 0x0002A5D0 File Offset: 0x000287D0
			// (set) Token: 0x06000790 RID: 1936 RVA: 0x0002A5FB File Offset: 0x000287FB
			public unsafe static ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000202 RID: 514
			// (get) Token: 0x06000791 RID: 1937 RVA: 0x0002A610 File Offset: 0x00028810
			// (set) Token: 0x06000792 RID: 1938 RVA: 0x0002A63B File Offset: 0x0002883B
			public unsafe static Func<ConstructorInfo, bool> __9__11_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique.NativeFieldInfoPtr___9__11_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ConstructorInfo, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique.NativeFieldInfoPtr___9__11_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000203 RID: 515
			// (get) Token: 0x06000793 RID: 1939 RVA: 0x0002A650 File Offset: 0x00028850
			// (set) Token: 0x06000794 RID: 1940 RVA: 0x0002A67B File Offset: 0x0002887B
			public unsafe static Func<MemberInfo, string> __9__31_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique.NativeFieldInfoPtr___9__31_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<MemberInfo, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique.NativeFieldInfoPtr___9__31_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000204 RID: 516
			// (get) Token: 0x06000795 RID: 1941 RVA: 0x0002A690 File Offset: 0x00028890
			// (set) Token: 0x06000796 RID: 1942 RVA: 0x0002A6BB File Offset: 0x000288BB
			public unsafe static Func<ParameterInfo, Type> __9__39_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique.NativeFieldInfoPtr___9__39_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ParameterInfo, Type>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique.NativeFieldInfoPtr___9__39_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000205 RID: 517
			// (get) Token: 0x06000797 RID: 1943 RVA: 0x0002A6D0 File Offset: 0x000288D0
			// (set) Token: 0x06000798 RID: 1944 RVA: 0x0002A6FB File Offset: 0x000288FB
			public unsafe static Func<FieldInfo, bool> __9__41_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique.NativeFieldInfoPtr___9__41_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<FieldInfo, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoMeFu2StPaUnique.NativeFieldInfoPtr___9__41_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040005F8 RID: 1528
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040005F9 RID: 1529
			private static readonly IntPtr NativeFieldInfoPtr___9__11_0;

			// Token: 0x040005FA RID: 1530
			private static readonly IntPtr NativeFieldInfoPtr___9__31_0;

			// Token: 0x040005FB RID: 1531
			private static readonly IntPtr NativeFieldInfoPtr___9__39_0;

			// Token: 0x040005FC RID: 1532
			private static readonly IntPtr NativeFieldInfoPtr___9__41_0;

			// Token: 0x040005FD RID: 1533
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040005FE RID: 1534
			private static readonly IntPtr NativeMethodInfoPtr__GetDefaultConstructor_b__11_0_Internal_Boolean_ConstructorInfo_0;

			// Token: 0x040005FF RID: 1535
			private static readonly IntPtr NativeMethodInfoPtr__GetFieldsAndProperties_b__31_0_Internal_String_MemberInfo_0;

			// Token: 0x04000600 RID: 1536
			private static readonly IntPtr NativeMethodInfoPtr__GetMemberInfoFromType_b__39_0_Internal_Type_ParameterInfo_0;

			// Token: 0x04000601 RID: 1537
			private static readonly IntPtr NativeMethodInfoPtr__GetChildPrivateFields_b__41_0_Internal_Boolean_FieldInfo_0;
		}

		// Token: 0x020000A7 RID: 167
		[ObfuscatedName("Newtonsoft.Json.Utilities.ReflectionUtils/<>c__DisplayClass31_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedMemeUnique : Object
		{
			// Token: 0x06000799 RID: 1945 RVA: 0x0002A710 File Offset: 0x00028910
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedMemeUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedMemeUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedMemeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600079A RID: 1946 RVA: 0x0002A75C File Offset: 0x0002895C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 886223, XrefRangeEnd = 886228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetFieldsAndProperties_b__1(MemberInfo m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedMemeUnique.NativeMethodInfoPtr__GetFieldsAndProperties_b__1_Internal_Boolean_MemberInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600079B RID: 1947 RVA: 0x0002A7C4 File Offset: 0x000289C4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedMemeUnique()
			{
				Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedMemeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, "<>c__DisplayClass31_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedMemeUnique>.NativeClassPtr);
				ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedMemeUnique.NativeFieldInfoPtr_memberInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedMemeUnique>.NativeClassPtr, "memberInfo");
				ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedMemeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedMemeUnique>.NativeClassPtr, 100664258);
				ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedMemeUnique.NativeMethodInfoPtr__GetFieldsAndProperties_b__1_Internal_Boolean_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedMemeUnique>.NativeClassPtr, 100664259);
			}

			// Token: 0x0600079C RID: 1948 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedMemeUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000206 RID: 518
			// (get) Token: 0x0600079D RID: 1949 RVA: 0x0002A82C File Offset: 0x00028A2C
			// (set) Token: 0x0600079E RID: 1950 RVA: 0x0002A860 File Offset: 0x00028A60
			public unsafe MemberInfo memberInfo
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedMemeUnique.NativeFieldInfoPtr_memberInfo);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MemberInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedMemeUnique.NativeFieldInfoPtr_memberInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000602 RID: 1538
			private static readonly IntPtr NativeFieldInfoPtr_memberInfo;

			// Token: 0x04000603 RID: 1539
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000604 RID: 1540
			private static readonly IntPtr NativeMethodInfoPtr__GetFieldsAndProperties_b__1_Internal_Boolean_MemberInfo_0;
		}

		// Token: 0x020000A8 RID: 168
		[ObfuscatedName("Newtonsoft.Json.Utilities.ReflectionUtils/<>c__DisplayClass44_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedPrsuUnique : Object
		{
			// Token: 0x0600079F RID: 1951 RVA: 0x0002A888 File Offset: 0x00028A88
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPrsuUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedPrsuUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedPrsuUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060007A0 RID: 1952 RVA: 0x0002A8D4 File Offset: 0x00028AD4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 886228, XrefRangeEnd = 886230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetChildPrivateProperties_b__0(PropertyInfo p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedPrsuUnique.NativeMethodInfoPtr__GetChildPrivateProperties_b__0_Internal_Boolean_PropertyInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060007A1 RID: 1953 RVA: 0x0002A93C File Offset: 0x00028B3C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 886230, XrefRangeEnd = 886232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetChildPrivateProperties_b__1(PropertyInfo p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedPrsuUnique.NativeMethodInfoPtr__GetChildPrivateProperties_b__1_Internal_Boolean_PropertyInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060007A2 RID: 1954 RVA: 0x0002A9A4 File Offset: 0x00028BA4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPrsuUnique()
			{
				Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedPrsuUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, "<>c__DisplayClass44_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedPrsuUnique>.NativeClassPtr);
				ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedPrsuUnique.NativeFieldInfoPtr_subTypeProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedPrsuUnique>.NativeClassPtr, "subTypeProperty");
				ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedPrsuUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedPrsuUnique>.NativeClassPtr, 100664260);
				ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedPrsuUnique.NativeMethodInfoPtr__GetChildPrivateProperties_b__0_Internal_Boolean_PropertyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedPrsuUnique>.NativeClassPtr, 100664261);
				ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedPrsuUnique.NativeMethodInfoPtr__GetChildPrivateProperties_b__1_Internal_Boolean_PropertyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedPrsuUnique>.NativeClassPtr, 100664262);
			}

			// Token: 0x060007A3 RID: 1955 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedPrsuUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000207 RID: 519
			// (get) Token: 0x060007A4 RID: 1956 RVA: 0x0002AA20 File Offset: 0x00028C20
			// (set) Token: 0x060007A5 RID: 1957 RVA: 0x0002AA54 File Offset: 0x00028C54
			public unsafe PropertyInfo subTypeProperty
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedPrsuUnique.NativeFieldInfoPtr_subTypeProperty);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedPrsuUnique.NativeFieldInfoPtr_subTypeProperty), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000605 RID: 1541
			private static readonly IntPtr NativeFieldInfoPtr_subTypeProperty;

			// Token: 0x04000606 RID: 1542
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000607 RID: 1543
			private static readonly IntPtr NativeMethodInfoPtr__GetChildPrivateProperties_b__0_Internal_Boolean_PropertyInfo_0;

			// Token: 0x04000608 RID: 1544
			private static readonly IntPtr NativeMethodInfoPtr__GetChildPrivateProperties_b__1_Internal_Boolean_PropertyInfo_0;
		}

		// Token: 0x020000A9 RID: 169
		[ObfuscatedName("Newtonsoft.Json.Utilities.ReflectionUtils/<>c__DisplayClass44_1")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedTysuObUnique : Object
		{
			// Token: 0x060007A6 RID: 1958 RVA: 0x0002AA7C File Offset: 0x00028C7C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedTysuObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedTysuObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedTysuObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060007A7 RID: 1959 RVA: 0x0002AAC8 File Offset: 0x00028CC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 886232, XrefRangeEnd = 886241, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetChildPrivateProperties_b__2(PropertyInfo p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedTysuObUnique.NativeMethodInfoPtr__GetChildPrivateProperties_b__2_Internal_Boolean_PropertyInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060007A8 RID: 1960 RVA: 0x0002AB30 File Offset: 0x00028D30
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedTysuObUnique()
			{
				Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedTysuObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, "<>c__DisplayClass44_1");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedTysuObUnique>.NativeClassPtr);
				ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedTysuObUnique.NativeFieldInfoPtr_subTypePropertyDeclaringType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedTysuObUnique>.NativeClassPtr, "subTypePropertyDeclaringType");
				ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedTysuObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedPrsuUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedTysuObUnique>.NativeClassPtr, "CS$<>8__locals1");
				ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedTysuObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedTysuObUnique>.NativeClassPtr, 100664263);
				ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedTysuObUnique.NativeMethodInfoPtr__GetChildPrivateProperties_b__2_Internal_Boolean_PropertyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedTysuObUnique>.NativeClassPtr, 100664264);
			}

			// Token: 0x060007A9 RID: 1961 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedTysuObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000208 RID: 520
			// (get) Token: 0x060007AA RID: 1962 RVA: 0x0002ABAC File Offset: 0x00028DAC
			// (set) Token: 0x060007AB RID: 1963 RVA: 0x0002ABE0 File Offset: 0x00028DE0
			public unsafe Type subTypePropertyDeclaringType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedTysuObUnique.NativeFieldInfoPtr_subTypePropertyDeclaringType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedTysuObUnique.NativeFieldInfoPtr_subTypePropertyDeclaringType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000209 RID: 521
			// (get) Token: 0x060007AC RID: 1964 RVA: 0x0002AC08 File Offset: 0x00028E08
			// (set) Token: 0x060007AD RID: 1965 RVA: 0x0002AC3C File Offset: 0x00028E3C
			public unsafe ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedPrsuUnique field_Public_ObjectCompilerGeneratedNPrivateSealedPrsuUnique_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedTysuObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedPrsuUnique_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedPrsuUnique>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedTysuObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedPrsuUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000609 RID: 1545
			private static readonly IntPtr NativeFieldInfoPtr_subTypePropertyDeclaringType;

			// Token: 0x0400060A RID: 1546
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedPrsuUnique_0;

			// Token: 0x0400060B RID: 1547
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400060C RID: 1548
			private static readonly IntPtr NativeMethodInfoPtr__GetChildPrivateProperties_b__2_Internal_Boolean_PropertyInfo_0;
		}

		// Token: 0x020000AA RID: 170
		[ObfuscatedName("Newtonsoft.Json.Utilities.ReflectionUtils/<>c__DisplayClass45_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStmeTymeUnique : Object
		{
			// Token: 0x060007AE RID: 1966 RVA: 0x0002AC64 File Offset: 0x00028E64
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStmeTymeUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedStmeTymeUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedStmeTymeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060007AF RID: 1967 RVA: 0x0002ACB0 File Offset: 0x00028EB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 886241, XrefRangeEnd = 886249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _IsMethodOverridden_b__0(MethodInfo info)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedStmeTymeUnique.NativeMethodInfoPtr__IsMethodOverridden_b__0_Internal_Boolean_MethodInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060007B0 RID: 1968 RVA: 0x0002AD18 File Offset: 0x00028F18
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStmeTymeUnique()
			{
				Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedStmeTymeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr, "<>c__DisplayClass45_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedStmeTymeUnique>.NativeClassPtr);
				ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedStmeTymeUnique.NativeFieldInfoPtr_method = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedStmeTymeUnique>.NativeClassPtr, "method");
				ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedStmeTymeUnique.NativeFieldInfoPtr_methodDeclaringType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedStmeTymeUnique>.NativeClassPtr, "methodDeclaringType");
				ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedStmeTymeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedStmeTymeUnique>.NativeClassPtr, 100664265);
				ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedStmeTymeUnique.NativeMethodInfoPtr__IsMethodOverridden_b__0_Internal_Boolean_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedStmeTymeUnique>.NativeClassPtr, 100664266);
			}

			// Token: 0x060007B1 RID: 1969 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedStmeTymeUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700020A RID: 522
			// (get) Token: 0x060007B2 RID: 1970 RVA: 0x0002AD94 File Offset: 0x00028F94
			// (set) Token: 0x060007B3 RID: 1971 RVA: 0x0002ADBD File Offset: 0x00028FBD
			public unsafe string method
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedStmeTymeUnique.NativeFieldInfoPtr_method);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedStmeTymeUnique.NativeFieldInfoPtr_method), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700020B RID: 523
			// (get) Token: 0x060007B4 RID: 1972 RVA: 0x0002ADE4 File Offset: 0x00028FE4
			// (set) Token: 0x060007B5 RID: 1973 RVA: 0x0002AE18 File Offset: 0x00029018
			public unsafe Type methodDeclaringType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedStmeTymeUnique.NativeFieldInfoPtr_methodDeclaringType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionUtils.ObjectCompilerGeneratedNPrivateSealedStmeTymeUnique.NativeFieldInfoPtr_methodDeclaringType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400060D RID: 1549
			private static readonly IntPtr NativeFieldInfoPtr_method;

			// Token: 0x0400060E RID: 1550
			private static readonly IntPtr NativeFieldInfoPtr_methodDeclaringType;

			// Token: 0x0400060F RID: 1551
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000610 RID: 1552
			private static readonly IntPtr NativeMethodInfoPtr__IsMethodOverridden_b__0_Internal_Boolean_MethodInfo_0;
		}

		// Token: 0x020000AB RID: 171
		private sealed class MethodInfoStoreGeneric_GetAttribute_Public_Static_T_Object_0<T>
		{
			// Token: 0x04000611 RID: 1553
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ReflectionUtils.NativeMethodInfoPtr_GetAttribute_Public_Static_T_Object_0, Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000AC RID: 172
		private sealed class MethodInfoStoreGeneric_GetAttribute_Public_Static_T_Object_Boolean_0<T>
		{
			// Token: 0x04000612 RID: 1554
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ReflectionUtils.NativeMethodInfoPtr_GetAttribute_Public_Static_T_Object_Boolean_0, Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000AD RID: 173
		private sealed class MethodInfoStoreGeneric_GetAttributes_Public_Static_Il2CppArrayBase_1_T_Object_Boolean_0<T>
		{
			// Token: 0x04000613 RID: 1555
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ReflectionUtils.NativeMethodInfoPtr_GetAttributes_Public_Static_Il2CppArrayBase_1_T_Object_Boolean_0, Il2CppClassPointerStore<ReflectionUtils>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
