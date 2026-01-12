using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200006F RID: 111
	public class UDPReflectionUtils : Object
	{
		// Token: 0x06000430 RID: 1072 RVA: 0x00014924 File Offset: 0x00012B24
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1065677, RefRangeEnd = 1065685, XrefRangeStart = 1065616, XrefRangeEnd = 1065677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetTypeByName(string typeName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(typeName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UDPReflectionUtils.NativeMethodInfoPtr_GetTypeByName_Internal_Static_Type_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x00014984 File Offset: 0x00012B84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065685, XrefRangeEnd = 1065688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<Assembly> GetAllAssemblies()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UDPReflectionUtils.NativeMethodInfoPtr_GetAllAssemblies_Private_Static_IEnumerable_1_Assembly_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Assembly>>(intPtr3) : null;
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x000149CC File Offset: 0x00012BCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1065701, RefRangeEnd = 1065702, XrefRangeStart = 1065688, XrefRangeEnd = 1065701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<Type> GetTypes(Assembly assembly)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(assembly);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UDPReflectionUtils.NativeMethodInfoPtr_GetTypes_Private_Static_IEnumerable_1_Type_Assembly_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Type>>(intPtr3) : null;
			}
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x00014A2C File Offset: 0x00012C2C
		// Note: this type is marked as 'beforefieldinit'.
		static UDPReflectionUtils()
		{
			Il2CppClassPointerStore<UDPReflectionUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "UDPReflectionUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UDPReflectionUtils>.NativeClassPtr);
			UDPReflectionUtils.NativeFieldInfoPtr_s_assemblyTypeCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UDPReflectionUtils>.NativeClassPtr, "s_assemblyTypeCache");
			UDPReflectionUtils.NativeFieldInfoPtr_s_typeCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UDPReflectionUtils>.NativeClassPtr, "s_typeCache");
			UDPReflectionUtils.NativeFieldInfoPtr_k_whiteListedAssemblies = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UDPReflectionUtils>.NativeClassPtr, "k_whiteListedAssemblies");
			UDPReflectionUtils.NativeMethodInfoPtr_GetTypeByName_Internal_Static_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UDPReflectionUtils>.NativeClassPtr, 100663675);
			UDPReflectionUtils.NativeMethodInfoPtr_GetAllAssemblies_Private_Static_IEnumerable_1_Assembly_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UDPReflectionUtils>.NativeClassPtr, 100663676);
			UDPReflectionUtils.NativeMethodInfoPtr_GetTypes_Private_Static_IEnumerable_1_Type_Assembly_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UDPReflectionUtils>.NativeClassPtr, 100663677);
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x00002510 File Offset: 0x00000710
		public UDPReflectionUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000435 RID: 1077 RVA: 0x00014AD4 File Offset: 0x00012CD4
		// (set) Token: 0x06000436 RID: 1078 RVA: 0x00014AFF File Offset: 0x00012CFF
		public unsafe static Dictionary<Assembly, Il2CppReferenceArray<Type>> s_assemblyTypeCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UDPReflectionUtils.NativeFieldInfoPtr_s_assemblyTypeCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Assembly, Il2CppReferenceArray<Type>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UDPReflectionUtils.NativeFieldInfoPtr_s_assemblyTypeCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x00014B14 File Offset: 0x00012D14
		// (set) Token: 0x06000438 RID: 1080 RVA: 0x00014B3F File Offset: 0x00012D3F
		public unsafe static Dictionary<string, Type> s_typeCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UDPReflectionUtils.NativeFieldInfoPtr_s_typeCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Type>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UDPReflectionUtils.NativeFieldInfoPtr_s_typeCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000439 RID: 1081 RVA: 0x00014B54 File Offset: 0x00012D54
		// (set) Token: 0x0600043A RID: 1082 RVA: 0x00014B7F File Offset: 0x00012D7F
		public unsafe static Il2CppStringArray k_whiteListedAssemblies
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UDPReflectionUtils.NativeFieldInfoPtr_k_whiteListedAssemblies, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UDPReflectionUtils.NativeFieldInfoPtr_k_whiteListedAssemblies, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000271 RID: 625
		private static readonly IntPtr NativeFieldInfoPtr_s_assemblyTypeCache;

		// Token: 0x04000272 RID: 626
		private static readonly IntPtr NativeFieldInfoPtr_s_typeCache;

		// Token: 0x04000273 RID: 627
		private static readonly IntPtr NativeFieldInfoPtr_k_whiteListedAssemblies;

		// Token: 0x04000274 RID: 628
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeByName_Internal_Static_Type_String_0;

		// Token: 0x04000275 RID: 629
		private static readonly IntPtr NativeMethodInfoPtr_GetAllAssemblies_Private_Static_IEnumerable_1_Assembly_0;

		// Token: 0x04000276 RID: 630
		private static readonly IntPtr NativeMethodInfoPtr_GetTypes_Private_Static_IEnumerable_1_Type_Assembly_0;

		// Token: 0x02000070 RID: 112
		[ObfuscatedName("UnityEngine.Purchasing.UDPReflectionUtils/<>c__DisplayClass6_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedAsasUnique : Object
		{
			// Token: 0x0600043B RID: 1083 RVA: 0x00014B94 File Offset: 0x00012D94
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedAsasUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UDPReflectionUtils.ObjectCompilerGeneratedNPrivateSealedAsasUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UDPReflectionUtils.ObjectCompilerGeneratedNPrivateSealedAsasUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600043C RID: 1084 RVA: 0x00014BE0 File Offset: 0x00012DE0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065614, XrefRangeEnd = 1065616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetTypeByName_b__0(string x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(x);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UDPReflectionUtils.ObjectCompilerGeneratedNPrivateSealedAsasUnique.NativeMethodInfoPtr__GetTypeByName_b__0_Internal_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600043D RID: 1085 RVA: 0x00014C48 File Offset: 0x00012E48
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedAsasUnique()
			{
				Il2CppClassPointerStore<UDPReflectionUtils.ObjectCompilerGeneratedNPrivateSealedAsasUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UDPReflectionUtils>.NativeClassPtr, "<>c__DisplayClass6_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UDPReflectionUtils.ObjectCompilerGeneratedNPrivateSealedAsasUnique>.NativeClassPtr);
				UDPReflectionUtils.ObjectCompilerGeneratedNPrivateSealedAsasUnique.NativeFieldInfoPtr_assembly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UDPReflectionUtils.ObjectCompilerGeneratedNPrivateSealedAsasUnique>.NativeClassPtr, "assembly");
				UDPReflectionUtils.ObjectCompilerGeneratedNPrivateSealedAsasUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UDPReflectionUtils.ObjectCompilerGeneratedNPrivateSealedAsasUnique>.NativeClassPtr, 100663679);
				UDPReflectionUtils.ObjectCompilerGeneratedNPrivateSealedAsasUnique.NativeMethodInfoPtr__GetTypeByName_b__0_Internal_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UDPReflectionUtils.ObjectCompilerGeneratedNPrivateSealedAsasUnique>.NativeClassPtr, 100663680);
			}

			// Token: 0x0600043E RID: 1086 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedAsasUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000FE RID: 254
			// (get) Token: 0x0600043F RID: 1087 RVA: 0x00014CB0 File Offset: 0x00012EB0
			// (set) Token: 0x06000440 RID: 1088 RVA: 0x00014CE4 File Offset: 0x00012EE4
			public unsafe Assembly assembly
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UDPReflectionUtils.ObjectCompilerGeneratedNPrivateSealedAsasUnique.NativeFieldInfoPtr_assembly);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Assembly>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UDPReflectionUtils.ObjectCompilerGeneratedNPrivateSealedAsasUnique.NativeFieldInfoPtr_assembly), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000277 RID: 631
			private static readonly IntPtr NativeFieldInfoPtr_assembly;

			// Token: 0x04000278 RID: 632
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000279 RID: 633
			private static readonly IntPtr NativeMethodInfoPtr__GetTypeByName_b__0_Internal_Boolean_String_0;
		}
	}
}
