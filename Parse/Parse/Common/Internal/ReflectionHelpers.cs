using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace Parse.Common.Internal
{
	// Token: 0x020000FA RID: 250
	public static class ReflectionHelpers : Object
	{
		// Token: 0x06000961 RID: 2401 RVA: 0x00031C54 File Offset: 0x0002FE54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1022045, XrefRangeEnd = 1022046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<PropertyInfo> GetProperties(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionHelpers.NativeMethodInfoPtr_GetProperties_Public_Static_IEnumerable_1_PropertyInfo_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<PropertyInfo>>(intPtr3) : null;
			}
		}

		// Token: 0x06000962 RID: 2402 RVA: 0x00031CB4 File Offset: 0x0002FEB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1022046, XrefRangeEnd = 1022047, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodInfo GetMethod(Type type, string name, Il2CppReferenceArray<Type> parameters)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionHelpers.NativeMethodInfoPtr_GetMethod_Public_Static_MethodInfo_Type_String_Il2CppReferenceArray_1_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr3) : null;
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x00031D44 File Offset: 0x0002FF44
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1022050, RefRangeEnd = 1022052, XrefRangeStart = 1022047, XrefRangeEnd = 1022050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsPrimitive(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionHelpers.NativeMethodInfoPtr_IsPrimitive_Public_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x00031D9C File Offset: 0x0002FF9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1022054, RefRangeEnd = 1022055, XrefRangeStart = 1022052, XrefRangeEnd = 1022054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<Type> GetInterfaces(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionHelpers.NativeMethodInfoPtr_GetInterfaces_Public_Static_IEnumerable_1_Type_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Type>>(intPtr3) : null;
			}
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x00031DFC File Offset: 0x0002FFFC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1022056, RefRangeEnd = 1022058, XrefRangeStart = 1022055, XrefRangeEnd = 1022056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsConstructedGenericType(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionHelpers.NativeMethodInfoPtr_IsConstructedGenericType_Public_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x00031E54 File Offset: 0x00030054
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1022058, XrefRangeEnd = 1022078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<ConstructorInfo> GetConstructors(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionHelpers.NativeMethodInfoPtr_GetConstructors_Public_Static_IEnumerable_1_ConstructorInfo_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<ConstructorInfo>>(intPtr3) : null;
			}
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x00031EB4 File Offset: 0x000300B4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1022079, RefRangeEnd = 1022084, XrefRangeStart = 1022078, XrefRangeEnd = 1022079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<Type> GetGenericTypeArguments(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionHelpers.NativeMethodInfoPtr_GetGenericTypeArguments_Public_Static_Il2CppReferenceArray_1_Type_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr3) : null;
			}
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x00031F14 File Offset: 0x00030114
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1022084, XrefRangeEnd = 1022085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PropertyInfo GetProperty(Type type, string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionHelpers.NativeMethodInfoPtr_GetProperty_Public_Static_PropertyInfo_Type_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyInfo>(intPtr3) : null;
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x00031F8C File Offset: 0x0003018C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1022174, RefRangeEnd = 1022176, XrefRangeStart = 1022085, XrefRangeEnd = 1022174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ConstructorInfo FindConstructor(this Type self, Il2CppReferenceArray<Type> parameterTypes = null)
		{
			if (parameterTypes == null)
			{
				parameterTypes = new Il2CppReferenceArray<Type>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(self);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameterTypes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionHelpers.NativeMethodInfoPtr_FindConstructor_Public_Static_ConstructorInfo_Type_Il2CppReferenceArray_1_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConstructorInfo>(intPtr3) : null;
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x00032018 File Offset: 0x00030218
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1022178, RefRangeEnd = 1022179, XrefRangeStart = 1022176, XrefRangeEnd = 1022178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsNullable(Type t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionHelpers.NativeMethodInfoPtr_IsNullable_Public_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600096B RID: 2411 RVA: 0x00032070 File Offset: 0x00030270
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 894616, RefRangeEnd = 894627, XrefRangeStart = 894616, XrefRangeEnd = 894627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<T> GetCustomAttributes<T>(this Assembly assembly) where T : Attribute
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(assembly);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionHelpers.MethodInfoStoreGeneric_GetCustomAttributes_Public_Static_IEnumerable_1_T_Assembly_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<T>>(intPtr3) : null;
			}
		}

		// Token: 0x0600096C RID: 2412 RVA: 0x000320CE File Offset: 0x000302CE
		public static ConstructorInfo FindConstructor(Type self, params Type[] parameterTypes)
		{
			return self.FindConstructor(new Il2CppReferenceArray<Type>(parameterTypes));
		}

		// Token: 0x0600096D RID: 2413 RVA: 0x000320E4 File Offset: 0x000302E4
		// Note: this type is marked as 'beforefieldinit'.
		static ReflectionHelpers()
		{
			Il2CppClassPointerStore<ReflectionHelpers>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Common.Internal", "ReflectionHelpers");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReflectionHelpers>.NativeClassPtr);
			ReflectionHelpers.NativeMethodInfoPtr_GetProperties_Public_Static_IEnumerable_1_PropertyInfo_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionHelpers>.NativeClassPtr, 100664431);
			ReflectionHelpers.NativeMethodInfoPtr_GetMethod_Public_Static_MethodInfo_Type_String_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionHelpers>.NativeClassPtr, 100664432);
			ReflectionHelpers.NativeMethodInfoPtr_IsPrimitive_Public_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionHelpers>.NativeClassPtr, 100664433);
			ReflectionHelpers.NativeMethodInfoPtr_GetInterfaces_Public_Static_IEnumerable_1_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionHelpers>.NativeClassPtr, 100664434);
			ReflectionHelpers.NativeMethodInfoPtr_IsConstructedGenericType_Public_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionHelpers>.NativeClassPtr, 100664435);
			ReflectionHelpers.NativeMethodInfoPtr_GetConstructors_Public_Static_IEnumerable_1_ConstructorInfo_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionHelpers>.NativeClassPtr, 100664436);
			ReflectionHelpers.NativeMethodInfoPtr_GetGenericTypeArguments_Public_Static_Il2CppReferenceArray_1_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionHelpers>.NativeClassPtr, 100664437);
			ReflectionHelpers.NativeMethodInfoPtr_GetProperty_Public_Static_PropertyInfo_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionHelpers>.NativeClassPtr, 100664438);
			ReflectionHelpers.NativeMethodInfoPtr_FindConstructor_Public_Static_ConstructorInfo_Type_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionHelpers>.NativeClassPtr, 100664439);
			ReflectionHelpers.NativeMethodInfoPtr_IsNullable_Public_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionHelpers>.NativeClassPtr, 100664440);
			ReflectionHelpers.NativeMethodInfoPtr_GetCustomAttributes_Public_Static_IEnumerable_1_T_Assembly_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionHelpers>.NativeClassPtr, 100664441);
		}

		// Token: 0x0600096E RID: 2414 RVA: 0x00002409 File Offset: 0x00000609
		public ReflectionHelpers(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000678 RID: 1656
		private static readonly IntPtr NativeMethodInfoPtr_GetProperties_Public_Static_IEnumerable_1_PropertyInfo_Type_0;

		// Token: 0x04000679 RID: 1657
		private static readonly IntPtr NativeMethodInfoPtr_GetMethod_Public_Static_MethodInfo_Type_String_Il2CppReferenceArray_1_Type_0;

		// Token: 0x0400067A RID: 1658
		private static readonly IntPtr NativeMethodInfoPtr_IsPrimitive_Public_Static_Boolean_Type_0;

		// Token: 0x0400067B RID: 1659
		private static readonly IntPtr NativeMethodInfoPtr_GetInterfaces_Public_Static_IEnumerable_1_Type_Type_0;

		// Token: 0x0400067C RID: 1660
		private static readonly IntPtr NativeMethodInfoPtr_IsConstructedGenericType_Public_Static_Boolean_Type_0;

		// Token: 0x0400067D RID: 1661
		private static readonly IntPtr NativeMethodInfoPtr_GetConstructors_Public_Static_IEnumerable_1_ConstructorInfo_Type_0;

		// Token: 0x0400067E RID: 1662
		private static readonly IntPtr NativeMethodInfoPtr_GetGenericTypeArguments_Public_Static_Il2CppReferenceArray_1_Type_Type_0;

		// Token: 0x0400067F RID: 1663
		private static readonly IntPtr NativeMethodInfoPtr_GetProperty_Public_Static_PropertyInfo_Type_String_0;

		// Token: 0x04000680 RID: 1664
		private static readonly IntPtr NativeMethodInfoPtr_FindConstructor_Public_Static_ConstructorInfo_Type_Il2CppReferenceArray_1_Type_0;

		// Token: 0x04000681 RID: 1665
		private static readonly IntPtr NativeMethodInfoPtr_IsNullable_Public_Static_Boolean_Type_0;

		// Token: 0x04000682 RID: 1666
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttributes_Public_Static_IEnumerable_1_T_Assembly_0;

		// Token: 0x020000FB RID: 251
		[ObfuscatedName("Parse.Common.Internal.ReflectionHelpers/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique : Object
		{
			// Token: 0x0600096F RID: 2415 RVA: 0x000321F0 File Offset: 0x000303F0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000970 RID: 2416 RVA: 0x0003223C File Offset: 0x0003043C
			[CallerCount(0)]
			public unsafe bool _GetConstructors_b__5_0(ConstructorInfo c)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(c);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique.NativeMethodInfoPtr__GetConstructors_b__5_0_Internal_Boolean_ConstructorInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000971 RID: 2417 RVA: 0x000322A4 File Offset: 0x000304A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1022007, XrefRangeEnd = 1022013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __f__AnonymousType0<ConstructorInfo, Il2CppReferenceArray<ParameterInfo>> _FindConstructor_b__8_0(ConstructorInfo constructor)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(constructor);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique.NativeMethodInfoPtr__FindConstructor_b__8_0_Internal___f__AnonymousType0_2_ConstructorInfo_Il2CppReferenceArray_1_ParameterInfo_ConstructorInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<__f__AnonymousType0<ConstructorInfo, Il2CppReferenceArray<ParameterInfo>>>(intPtr3) : null;
				}
			}

			// Token: 0x06000972 RID: 2418 RVA: 0x00032314 File Offset: 0x00030514
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1022013, XrefRangeEnd = 1022038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __f__AnonymousType1<__f__AnonymousType0<ConstructorInfo, Il2CppReferenceArray<ParameterInfo>>, IEnumerable<Type>> _FindConstructor_b__8_1(__f__AnonymousType0<ConstructorInfo, Il2CppReferenceArray<ParameterInfo>> <>h__TransparentIdentifier0)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(<>h__TransparentIdentifier0);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique.NativeMethodInfoPtr__FindConstructor_b__8_1_Internal___f__AnonymousType1_2___f__AnonymousType0_2_ConstructorInfo_Il2CppReferenceArray_1_ParameterInfo_IEnumerable_1_Type___f__AnonymousType0_2_ConstructorInfo_Il2CppReferenceArray_1_ParameterInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<__f__AnonymousType1<__f__AnonymousType0<ConstructorInfo, Il2CppReferenceArray<ParameterInfo>>, IEnumerable<Type>>>(intPtr3) : null;
				}
			}

			// Token: 0x06000973 RID: 2419 RVA: 0x00032384 File Offset: 0x00030584
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Type _FindConstructor_b__8_4(ParameterInfo p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique.NativeMethodInfoPtr__FindConstructor_b__8_4_Internal_Type_ParameterInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
				}
			}

			// Token: 0x06000974 RID: 2420 RVA: 0x000323F4 File Offset: 0x000305F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1022038, XrefRangeEnd = 1022040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ConstructorInfo _FindConstructor_b__8_3(__f__AnonymousType1<__f__AnonymousType0<ConstructorInfo, Il2CppReferenceArray<ParameterInfo>>, IEnumerable<Type>> <>h__TransparentIdentifier1)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(<>h__TransparentIdentifier1);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique.NativeMethodInfoPtr__FindConstructor_b__8_3_Internal_ConstructorInfo___f__AnonymousType1_2___f__AnonymousType0_2_ConstructorInfo_Il2CppReferenceArray_1_ParameterInfo_IEnumerable_1_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConstructorInfo>(intPtr3) : null;
				}
			}

			// Token: 0x06000975 RID: 2421 RVA: 0x00032464 File Offset: 0x00030664
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique()
			{
				Il2CppClassPointerStore<ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ReflectionHelpers>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique>.NativeClassPtr);
				ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique>.NativeClassPtr, "<>9");
				ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique.NativeFieldInfoPtr___9__5_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique>.NativeClassPtr, "<>9__5_0");
				ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique.NativeFieldInfoPtr___9__8_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique>.NativeClassPtr, "<>9__8_0");
				ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique.NativeFieldInfoPtr___9__8_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique>.NativeClassPtr, "<>9__8_4");
				ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique.NativeFieldInfoPtr___9__8_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique>.NativeClassPtr, "<>9__8_1");
				ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique.NativeFieldInfoPtr___9__8_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique>.NativeClassPtr, "<>9__8_3");
				ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique>.NativeClassPtr, 100664443);
				ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique.NativeMethodInfoPtr__GetConstructors_b__5_0_Internal_Boolean_ConstructorInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique>.NativeClassPtr, 100664444);
				ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique.NativeMethodInfoPtr__FindConstructor_b__8_0_Internal___f__AnonymousType0_2_ConstructorInfo_Il2CppReferenceArray_1_ParameterInfo_ConstructorInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique>.NativeClassPtr, 100664445);
				ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique.NativeMethodInfoPtr__FindConstructor_b__8_1_Internal___f__AnonymousType1_2___f__AnonymousType0_2_ConstructorInfo_Il2CppReferenceArray_1_ParameterInfo_IEnumerable_1_Type___f__AnonymousType0_2_ConstructorInfo_Il2CppReferenceArray_1_ParameterInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique>.NativeClassPtr, 100664446);
				ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique.NativeMethodInfoPtr__FindConstructor_b__8_4_Internal_Type_ParameterInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique>.NativeClassPtr, 100664447);
				ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique.NativeMethodInfoPtr__FindConstructor_b__8_3_Internal_ConstructorInfo___f__AnonymousType1_2___f__AnonymousType0_2_ConstructorInfo_Il2CppReferenceArray_1_ParameterInfo_IEnumerable_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique>.NativeClassPtr, 100664448);
			}

			// Token: 0x06000976 RID: 2422 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700028A RID: 650
			// (get) Token: 0x06000977 RID: 2423 RVA: 0x00032580 File Offset: 0x00030780
			// (set) Token: 0x06000978 RID: 2424 RVA: 0x000325AB File Offset: 0x000307AB
			public unsafe static ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700028B RID: 651
			// (get) Token: 0x06000979 RID: 2425 RVA: 0x000325C0 File Offset: 0x000307C0
			// (set) Token: 0x0600097A RID: 2426 RVA: 0x000325EB File Offset: 0x000307EB
			public unsafe static Func<ConstructorInfo, bool> __9__5_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique.NativeFieldInfoPtr___9__5_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ConstructorInfo, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique.NativeFieldInfoPtr___9__5_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700028C RID: 652
			// (get) Token: 0x0600097B RID: 2427 RVA: 0x00032600 File Offset: 0x00030800
			// (set) Token: 0x0600097C RID: 2428 RVA: 0x0003262B File Offset: 0x0003082B
			public unsafe static Func<ConstructorInfo, __f__AnonymousType0<ConstructorInfo, Il2CppReferenceArray<ParameterInfo>>> __9__8_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique.NativeFieldInfoPtr___9__8_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ConstructorInfo, __f__AnonymousType0<ConstructorInfo, Il2CppReferenceArray<ParameterInfo>>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique.NativeFieldInfoPtr___9__8_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700028D RID: 653
			// (get) Token: 0x0600097D RID: 2429 RVA: 0x00032640 File Offset: 0x00030840
			// (set) Token: 0x0600097E RID: 2430 RVA: 0x0003266B File Offset: 0x0003086B
			public unsafe static Func<ParameterInfo, Type> __9__8_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique.NativeFieldInfoPtr___9__8_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ParameterInfo, Type>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique.NativeFieldInfoPtr___9__8_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700028E RID: 654
			// (get) Token: 0x0600097F RID: 2431 RVA: 0x00032680 File Offset: 0x00030880
			// (set) Token: 0x06000980 RID: 2432 RVA: 0x000326AB File Offset: 0x000308AB
			public unsafe static Func<__f__AnonymousType0<ConstructorInfo, Il2CppReferenceArray<ParameterInfo>>, __f__AnonymousType1<__f__AnonymousType0<ConstructorInfo, Il2CppReferenceArray<ParameterInfo>>, IEnumerable<Type>>> __9__8_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique.NativeFieldInfoPtr___9__8_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<__f__AnonymousType0<ConstructorInfo, Il2CppReferenceArray<ParameterInfo>>, __f__AnonymousType1<__f__AnonymousType0<ConstructorInfo, Il2CppReferenceArray<ParameterInfo>>, IEnumerable<Type>>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique.NativeFieldInfoPtr___9__8_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700028F RID: 655
			// (get) Token: 0x06000981 RID: 2433 RVA: 0x000326C0 File Offset: 0x000308C0
			// (set) Token: 0x06000982 RID: 2434 RVA: 0x000326EB File Offset: 0x000308EB
			public unsafe static Func<__f__AnonymousType1<__f__AnonymousType0<ConstructorInfo, Il2CppReferenceArray<ParameterInfo>>, IEnumerable<Type>>, ConstructorInfo> __9__8_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique.NativeFieldInfoPtr___9__8_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<__f__AnonymousType1<__f__AnonymousType0<ConstructorInfo, Il2CppReferenceArray<ParameterInfo>>, IEnumerable<Type>>, ConstructorInfo>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2CoTyUnique.NativeFieldInfoPtr___9__8_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000683 RID: 1667
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000684 RID: 1668
			private static readonly IntPtr NativeFieldInfoPtr___9__5_0;

			// Token: 0x04000685 RID: 1669
			private static readonly IntPtr NativeFieldInfoPtr___9__8_0;

			// Token: 0x04000686 RID: 1670
			private static readonly IntPtr NativeFieldInfoPtr___9__8_4;

			// Token: 0x04000687 RID: 1671
			private static readonly IntPtr NativeFieldInfoPtr___9__8_1;

			// Token: 0x04000688 RID: 1672
			private static readonly IntPtr NativeFieldInfoPtr___9__8_3;

			// Token: 0x04000689 RID: 1673
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400068A RID: 1674
			private static readonly IntPtr NativeMethodInfoPtr__GetConstructors_b__5_0_Internal_Boolean_ConstructorInfo_0;

			// Token: 0x0400068B RID: 1675
			private static readonly IntPtr NativeMethodInfoPtr__FindConstructor_b__8_0_Internal___f__AnonymousType0_2_ConstructorInfo_Il2CppReferenceArray_1_ParameterInfo_ConstructorInfo_0;

			// Token: 0x0400068C RID: 1676
			private static readonly IntPtr NativeMethodInfoPtr__FindConstructor_b__8_1_Internal___f__AnonymousType1_2___f__AnonymousType0_2_ConstructorInfo_Il2CppReferenceArray_1_ParameterInfo_IEnumerable_1_Type___f__AnonymousType0_2_ConstructorInfo_Il2CppReferenceArray_1_ParameterInfo_0;

			// Token: 0x0400068D RID: 1677
			private static readonly IntPtr NativeMethodInfoPtr__FindConstructor_b__8_4_Internal_Type_ParameterInfo_0;

			// Token: 0x0400068E RID: 1678
			private static readonly IntPtr NativeMethodInfoPtr__FindConstructor_b__8_3_Internal_ConstructorInfo___f__AnonymousType1_2___f__AnonymousType0_2_ConstructorInfo_Il2CppReferenceArray_1_ParameterInfo_IEnumerable_1_Type_0;
		}

		// Token: 0x020000FC RID: 252
		[ObfuscatedName("Parse.Common.Internal.ReflectionHelpers/<>c__DisplayClass8_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedTypaUnique : Object
		{
			// Token: 0x06000983 RID: 2435 RVA: 0x00032700 File Offset: 0x00030900
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedTypaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedTypaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedTypaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000984 RID: 2436 RVA: 0x0003274C File Offset: 0x0003094C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1022040, XrefRangeEnd = 1022045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _FindConstructor_b__2(__f__AnonymousType1<__f__AnonymousType0<ConstructorInfo, Il2CppReferenceArray<ParameterInfo>>, IEnumerable<Type>> <>h__TransparentIdentifier1)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(<>h__TransparentIdentifier1);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedTypaUnique.NativeMethodInfoPtr__FindConstructor_b__2_Internal_Boolean___f__AnonymousType1_2___f__AnonymousType0_2_ConstructorInfo_Il2CppReferenceArray_1_ParameterInfo_IEnumerable_1_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000985 RID: 2437 RVA: 0x000327B4 File Offset: 0x000309B4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedTypaUnique()
			{
				Il2CppClassPointerStore<ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedTypaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ReflectionHelpers>.NativeClassPtr, "<>c__DisplayClass8_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedTypaUnique>.NativeClassPtr);
				ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedTypaUnique.NativeFieldInfoPtr_parameterTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedTypaUnique>.NativeClassPtr, "parameterTypes");
				ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedTypaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedTypaUnique>.NativeClassPtr, 100664449);
				ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedTypaUnique.NativeMethodInfoPtr__FindConstructor_b__2_Internal_Boolean___f__AnonymousType1_2___f__AnonymousType0_2_ConstructorInfo_Il2CppReferenceArray_1_ParameterInfo_IEnumerable_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedTypaUnique>.NativeClassPtr, 100664450);
			}

			// Token: 0x06000986 RID: 2438 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedTypaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000290 RID: 656
			// (get) Token: 0x06000987 RID: 2439 RVA: 0x0003281C File Offset: 0x00030A1C
			// (set) Token: 0x06000988 RID: 2440 RVA: 0x00032850 File Offset: 0x00030A50
			public unsafe Il2CppReferenceArray<Type> parameterTypes
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedTypaUnique.NativeFieldInfoPtr_parameterTypes);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionHelpers.ObjectCompilerGeneratedNPrivateSealedTypaUnique.NativeFieldInfoPtr_parameterTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400068F RID: 1679
			private static readonly IntPtr NativeFieldInfoPtr_parameterTypes;

			// Token: 0x04000690 RID: 1680
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000691 RID: 1681
			private static readonly IntPtr NativeMethodInfoPtr__FindConstructor_b__2_Internal_Boolean___f__AnonymousType1_2___f__AnonymousType0_2_ConstructorInfo_Il2CppReferenceArray_1_ParameterInfo_IEnumerable_1_Type_0;
		}

		// Token: 0x020000FD RID: 253
		private sealed class MethodInfoStoreGeneric_GetCustomAttributes_Public_Static_IEnumerable_1_T_Assembly_0<T>
		{
			// Token: 0x04000692 RID: 1682
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ReflectionHelpers.NativeMethodInfoPtr_GetCustomAttributes_Public_Static_IEnumerable_1_T_Assembly_0, Il2CppClassPointerStore<ReflectionHelpers>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
