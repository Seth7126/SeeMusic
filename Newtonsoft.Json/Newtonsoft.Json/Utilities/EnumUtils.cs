using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.Serialization;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000076 RID: 118
	public static class EnumUtils : Object
	{
		// Token: 0x06000601 RID: 1537 RVA: 0x00021E70 File Offset: 0x00020070
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 884962, XrefRangeEnd = 885024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static EnumInfo InitializeValuesAndNames(StructMultiKey<Type, NamingStrategy> key)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(key));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtils.NativeMethodInfoPtr_InitializeValuesAndNames_Private_Static_EnumInfo_StructMultiKey_2_Type_NamingStrategy_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EnumInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x00021ED4 File Offset: 0x000200D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 885049, RefRangeEnd = 885050, XrefRangeStart = 885024, XrefRangeEnd = 885049, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryToString(Type enumType, Object value, NamingStrategy namingStrategy, out string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(enumType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(namingStrategy);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(EnumUtils.NativeMethodInfoPtr_TryToString_Public_Static_Boolean_Type_Object_NamingStrategy_byref_String_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			name = IL2CPP.Il2CppStringToManaged(intPtr);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x00021F84 File Offset: 0x00020184
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 885050, XrefRangeEnd = 885058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string InternalFlagsFormat(EnumInfo entry, ulong result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(entry);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtils.NativeMethodInfoPtr_InternalFlagsFormat_Private_Static_String_EnumInfo_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x00021FEC File Offset: 0x000201EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 885068, RefRangeEnd = 885069, XrefRangeStart = 885058, XrefRangeEnd = 885068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static EnumInfo GetEnumValuesAndNames(Type enumType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(enumType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtils.NativeMethodInfoPtr_GetEnumValuesAndNames_Public_Static_EnumInfo_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EnumInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x0002204C File Offset: 0x0002024C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 885092, RefRangeEnd = 885094, XrefRangeStart = 885069, XrefRangeEnd = 885092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong ToUInt64(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtils.NativeMethodInfoPtr_ToUInt64_Private_Static_UInt64_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x000220A4 File Offset: 0x000202A4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 885167, RefRangeEnd = 885170, XrefRangeStart = 885094, XrefRangeEnd = 885167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object ParseEnum(Type enumType, NamingStrategy namingStrategy, string value, bool disallowNumber)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(enumType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(namingStrategy);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref disallowNumber;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtils.NativeMethodInfoPtr_ParseEnum_Public_Static_Object_Type_NamingStrategy_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x00022148 File Offset: 0x00020348
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 885178, RefRangeEnd = 885180, XrefRangeStart = 885170, XrefRangeEnd = 885178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Nullable<int> MatchName(string value, Il2CppStringArray enumNames, Il2CppStringArray resolvedNames, int valueIndex, int valueSubstringLength, StringComparison comparison)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(enumNames);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(resolvedNames);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref valueIndex;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref valueSubstringLength;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref comparison;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtils.NativeMethodInfoPtr_MatchName_Private_Static_Nullable_1_Int32_String_Il2CppStringArray_Il2CppStringArray_Int32_Int32_StringComparison_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new Nullable<int>(intPtr);
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x00022204 File Offset: 0x00020404
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 885185, RefRangeEnd = 885188, XrefRangeStart = 885180, XrefRangeEnd = 885185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Nullable<int> FindIndexByName(Il2CppStringArray enumNames, string value, int valueIndex, int valueSubstringLength, StringComparison comparison)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(enumNames);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref valueIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref valueSubstringLength;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref comparison;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtils.NativeMethodInfoPtr_FindIndexByName_Private_Static_Nullable_1_Int32_Il2CppStringArray_String_Int32_Int32_StringComparison_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new Nullable<int>(intPtr);
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x000222A8 File Offset: 0x000204A8
		// Note: this type is marked as 'beforefieldinit'.
		static EnumUtils()
		{
			Il2CppClassPointerStore<EnumUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Utilities", "EnumUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnumUtils>.NativeClassPtr);
			EnumUtils.NativeFieldInfoPtr_ValuesAndNamesPerEnum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumUtils>.NativeClassPtr, "ValuesAndNamesPerEnum");
			EnumUtils.NativeFieldInfoPtr__camelCaseNamingStrategy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumUtils>.NativeClassPtr, "_camelCaseNamingStrategy");
			EnumUtils.NativeMethodInfoPtr_InitializeValuesAndNames_Private_Static_EnumInfo_StructMultiKey_2_Type_NamingStrategy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtils>.NativeClassPtr, 100664054);
			EnumUtils.NativeMethodInfoPtr_TryToString_Public_Static_Boolean_Type_Object_NamingStrategy_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtils>.NativeClassPtr, 100664055);
			EnumUtils.NativeMethodInfoPtr_InternalFlagsFormat_Private_Static_String_EnumInfo_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtils>.NativeClassPtr, 100664056);
			EnumUtils.NativeMethodInfoPtr_GetEnumValuesAndNames_Public_Static_EnumInfo_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtils>.NativeClassPtr, 100664057);
			EnumUtils.NativeMethodInfoPtr_ToUInt64_Private_Static_UInt64_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtils>.NativeClassPtr, 100664058);
			EnumUtils.NativeMethodInfoPtr_ParseEnum_Public_Static_Object_Type_NamingStrategy_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtils>.NativeClassPtr, 100664059);
			EnumUtils.NativeMethodInfoPtr_MatchName_Private_Static_Nullable_1_Int32_String_Il2CppStringArray_Il2CppStringArray_Int32_Int32_StringComparison_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtils>.NativeClassPtr, 100664060);
			EnumUtils.NativeMethodInfoPtr_FindIndexByName_Private_Static_Nullable_1_Int32_Il2CppStringArray_String_Int32_Int32_StringComparison_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtils>.NativeClassPtr, 100664061);
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x00002B3B File Offset: 0x00000D3B
		public EnumUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x0600060B RID: 1547 RVA: 0x000223A0 File Offset: 0x000205A0
		// (set) Token: 0x0600060C RID: 1548 RVA: 0x000223CB File Offset: 0x000205CB
		public unsafe static ThreadSafeStore<StructMultiKey<Type, NamingStrategy>, EnumInfo> ValuesAndNamesPerEnum
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumUtils.NativeFieldInfoPtr_ValuesAndNamesPerEnum, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThreadSafeStore<StructMultiKey<Type, NamingStrategy>, EnumInfo>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumUtils.NativeFieldInfoPtr_ValuesAndNamesPerEnum, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x0600060D RID: 1549 RVA: 0x000223E0 File Offset: 0x000205E0
		// (set) Token: 0x0600060E RID: 1550 RVA: 0x0002240B File Offset: 0x0002060B
		public unsafe static CamelCaseNamingStrategy _camelCaseNamingStrategy
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnumUtils.NativeFieldInfoPtr__camelCaseNamingStrategy, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CamelCaseNamingStrategy>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnumUtils.NativeFieldInfoPtr__camelCaseNamingStrategy, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040004F2 RID: 1266
		private static readonly IntPtr NativeFieldInfoPtr_ValuesAndNamesPerEnum;

		// Token: 0x040004F3 RID: 1267
		private static readonly IntPtr NativeFieldInfoPtr__camelCaseNamingStrategy;

		// Token: 0x040004F4 RID: 1268
		private static readonly IntPtr NativeMethodInfoPtr_InitializeValuesAndNames_Private_Static_EnumInfo_StructMultiKey_2_Type_NamingStrategy_0;

		// Token: 0x040004F5 RID: 1269
		private static readonly IntPtr NativeMethodInfoPtr_TryToString_Public_Static_Boolean_Type_Object_NamingStrategy_byref_String_0;

		// Token: 0x040004F6 RID: 1270
		private static readonly IntPtr NativeMethodInfoPtr_InternalFlagsFormat_Private_Static_String_EnumInfo_UInt64_0;

		// Token: 0x040004F7 RID: 1271
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumValuesAndNames_Public_Static_EnumInfo_Type_0;

		// Token: 0x040004F8 RID: 1272
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt64_Private_Static_UInt64_Object_0;

		// Token: 0x040004F9 RID: 1273
		private static readonly IntPtr NativeMethodInfoPtr_ParseEnum_Public_Static_Object_Type_NamingStrategy_String_Boolean_0;

		// Token: 0x040004FA RID: 1274
		private static readonly IntPtr NativeMethodInfoPtr_MatchName_Private_Static_Nullable_1_Int32_String_Il2CppStringArray_Il2CppStringArray_Int32_Int32_StringComparison_0;

		// Token: 0x040004FB RID: 1275
		private static readonly IntPtr NativeMethodInfoPtr_FindIndexByName_Private_Static_Nullable_1_Int32_Il2CppStringArray_String_Int32_Int32_StringComparison_0;

		// Token: 0x02000077 RID: 119
		[ObfuscatedName("Newtonsoft.Json.Utilities.EnumUtils/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2EnStUnique : Object
		{
			// Token: 0x0600060F RID: 1551 RVA: 0x00022420 File Offset: 0x00020620
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2EnStUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnumUtils.ObjectCompilerGeneratedNPrivateSealedObFu2EnStUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtils.ObjectCompilerGeneratedNPrivateSealedObFu2EnStUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000610 RID: 1552 RVA: 0x0002246C File Offset: 0x0002066C
			[CallerCount(0)]
			public unsafe string _InitializeValuesAndNames_b__3_0(EnumMemberAttribute a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtils.ObjectCompilerGeneratedNPrivateSealedObFu2EnStUnique.NativeMethodInfoPtr__InitializeValuesAndNames_b__3_0_Internal_String_EnumMemberAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06000611 RID: 1553 RVA: 0x000224D0 File Offset: 0x000206D0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2EnStUnique()
			{
				Il2CppClassPointerStore<EnumUtils.ObjectCompilerGeneratedNPrivateSealedObFu2EnStUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EnumUtils>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnumUtils.ObjectCompilerGeneratedNPrivateSealedObFu2EnStUnique>.NativeClassPtr);
				EnumUtils.ObjectCompilerGeneratedNPrivateSealedObFu2EnStUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumUtils.ObjectCompilerGeneratedNPrivateSealedObFu2EnStUnique>.NativeClassPtr, "<>9");
				EnumUtils.ObjectCompilerGeneratedNPrivateSealedObFu2EnStUnique.NativeFieldInfoPtr___9__3_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumUtils.ObjectCompilerGeneratedNPrivateSealedObFu2EnStUnique>.NativeClassPtr, "<>9__3_0");
				EnumUtils.ObjectCompilerGeneratedNPrivateSealedObFu2EnStUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtils.ObjectCompilerGeneratedNPrivateSealedObFu2EnStUnique>.NativeClassPtr, 100664064);
				EnumUtils.ObjectCompilerGeneratedNPrivateSealedObFu2EnStUnique.NativeMethodInfoPtr__InitializeValuesAndNames_b__3_0_Internal_String_EnumMemberAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtils.ObjectCompilerGeneratedNPrivateSealedObFu2EnStUnique>.NativeClassPtr, 100664065);
			}

			// Token: 0x06000612 RID: 1554 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedObFu2EnStUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001B5 RID: 437
			// (get) Token: 0x06000613 RID: 1555 RVA: 0x0002254C File Offset: 0x0002074C
			// (set) Token: 0x06000614 RID: 1556 RVA: 0x00022577 File Offset: 0x00020777
			public unsafe static EnumUtils.ObjectCompilerGeneratedNPrivateSealedObFu2EnStUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(EnumUtils.ObjectCompilerGeneratedNPrivateSealedObFu2EnStUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<EnumUtils.ObjectCompilerGeneratedNPrivateSealedObFu2EnStUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(EnumUtils.ObjectCompilerGeneratedNPrivateSealedObFu2EnStUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001B6 RID: 438
			// (get) Token: 0x06000615 RID: 1557 RVA: 0x0002258C File Offset: 0x0002078C
			// (set) Token: 0x06000616 RID: 1558 RVA: 0x000225B7 File Offset: 0x000207B7
			public unsafe static Func<EnumMemberAttribute, string> __9__3_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(EnumUtils.ObjectCompilerGeneratedNPrivateSealedObFu2EnStUnique.NativeFieldInfoPtr___9__3_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<EnumMemberAttribute, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(EnumUtils.ObjectCompilerGeneratedNPrivateSealedObFu2EnStUnique.NativeFieldInfoPtr___9__3_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040004FC RID: 1276
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040004FD RID: 1277
			private static readonly IntPtr NativeFieldInfoPtr___9__3_0;

			// Token: 0x040004FE RID: 1278
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040004FF RID: 1279
			private static readonly IntPtr NativeMethodInfoPtr__InitializeValuesAndNames_b__3_0_Internal_String_EnumMemberAttribute_0;
		}
	}
}
