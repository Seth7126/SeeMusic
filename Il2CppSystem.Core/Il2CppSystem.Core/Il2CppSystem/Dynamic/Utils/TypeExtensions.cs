using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Dynamic.Utils
{
	// Token: 0x02000361 RID: 865
	public static class TypeExtensions : Object
	{
		// Token: 0x06001C7E RID: 7294 RVA: 0x0009FD5C File Offset: 0x0009DF5C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 875560, RefRangeEnd = 875564, XrefRangeStart = 875546, XrefRangeEnd = 875560, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodInfo GetAnyStaticMethodValidated(this Type type, string name, Il2CppReferenceArray<Type> types)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(types);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeExtensions.NativeMethodInfoPtr_GetAnyStaticMethodValidated_Public_Static_MethodInfo_Type_String_Il2CppReferenceArray_1_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr3) : null;
		}

		// Token: 0x06001C7F RID: 7295 RVA: 0x0009FDEC File Offset: 0x0009DFEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 875564, XrefRangeEnd = 875575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool MatchesArgumentTypes(this MethodInfo mi, Il2CppReferenceArray<Type> argTypes)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mi);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(argTypes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeExtensions.NativeMethodInfoPtr_MatchesArgumentTypes_Private_Static_Boolean_MethodInfo_Il2CppReferenceArray_1_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001C80 RID: 7296 RVA: 0x0009FE5C File Offset: 0x0009E05C
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 875580, RefRangeEnd = 875588, XrefRangeStart = 875575, XrefRangeEnd = 875580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetReturnType(this MethodBase mi)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mi);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeExtensions.NativeMethodInfoPtr_GetReturnType_Public_Static_Type_MethodBase_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06001C81 RID: 7297 RVA: 0x0009FEBC File Offset: 0x0009E0BC
		[CallerCount(29)]
		[CachedScanResults(RefRangeStart = 875592, RefRangeEnd = 875621, XrefRangeStart = 875588, XrefRangeEnd = 875592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeCode GetTypeCode(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeExtensions.NativeMethodInfoPtr_GetTypeCode_Public_Static_TypeCode_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C82 RID: 7298 RVA: 0x0009FF14 File Offset: 0x0009E114
		[CallerCount(42)]
		[CachedScanResults(RefRangeStart = 875631, RefRangeEnd = 875673, XrefRangeStart = 875621, XrefRangeEnd = 875631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<ParameterInfo> GetParametersCached(this MethodBase method)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeExtensions.NativeMethodInfoPtr_GetParametersCached_Internal_Static_Il2CppReferenceArray_1_ParameterInfo_MethodBase_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParameterInfo>>(intPtr3) : null;
			}
		}

		// Token: 0x06001C83 RID: 7299 RVA: 0x0009FF74 File Offset: 0x0009E174
		// Note: this type is marked as 'beforefieldinit'.
		static TypeExtensions()
		{
			Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Dynamic.Utils", "TypeExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr);
			TypeExtensions.NativeFieldInfoPtr_s_paramInfoCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr, "s_paramInfoCache");
			TypeExtensions.NativeMethodInfoPtr_GetAnyStaticMethodValidated_Public_Static_MethodInfo_Type_String_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr, 100666812);
			TypeExtensions.NativeMethodInfoPtr_MatchesArgumentTypes_Private_Static_Boolean_MethodInfo_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr, 100666813);
			TypeExtensions.NativeMethodInfoPtr_GetReturnType_Public_Static_Type_MethodBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr, 100666814);
			TypeExtensions.NativeMethodInfoPtr_GetTypeCode_Public_Static_TypeCode_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr, 100666815);
			TypeExtensions.NativeMethodInfoPtr_GetParametersCached_Internal_Static_Il2CppReferenceArray_1_ParameterInfo_MethodBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr, 100666816);
		}

		// Token: 0x06001C84 RID: 7300 RVA: 0x00002075 File Offset: 0x00000275
		public TypeExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x06001C85 RID: 7301 RVA: 0x000A001C File Offset: 0x0009E21C
		// (set) Token: 0x06001C86 RID: 7302 RVA: 0x000A0047 File Offset: 0x0009E247
		public unsafe static CacheDict<MethodBase, Il2CppReferenceArray<ParameterInfo>> s_paramInfoCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TypeExtensions.NativeFieldInfoPtr_s_paramInfoCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CacheDict<MethodBase, Il2CppReferenceArray<ParameterInfo>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TypeExtensions.NativeFieldInfoPtr_s_paramInfoCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001337 RID: 4919
		private static readonly IntPtr NativeFieldInfoPtr_s_paramInfoCache;

		// Token: 0x04001338 RID: 4920
		private static readonly IntPtr NativeMethodInfoPtr_GetAnyStaticMethodValidated_Public_Static_MethodInfo_Type_String_Il2CppReferenceArray_1_Type_0;

		// Token: 0x04001339 RID: 4921
		private static readonly IntPtr NativeMethodInfoPtr_MatchesArgumentTypes_Private_Static_Boolean_MethodInfo_Il2CppReferenceArray_1_Type_0;

		// Token: 0x0400133A RID: 4922
		private static readonly IntPtr NativeMethodInfoPtr_GetReturnType_Public_Static_Type_MethodBase_0;

		// Token: 0x0400133B RID: 4923
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeCode_Public_Static_TypeCode_Type_0;

		// Token: 0x0400133C RID: 4924
		private static readonly IntPtr NativeMethodInfoPtr_GetParametersCached_Internal_Static_Il2CppReferenceArray_1_ParameterInfo_MethodBase_0;
	}
}
