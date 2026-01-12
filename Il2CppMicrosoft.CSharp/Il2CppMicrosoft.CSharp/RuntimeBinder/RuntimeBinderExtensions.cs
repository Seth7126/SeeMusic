using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder
{
	// Token: 0x02000020 RID: 32
	public static class RuntimeBinderExtensions : Object
	{
		// Token: 0x06000161 RID: 353 RVA: 0x0000ADC4 File Offset: 0x00008FC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 962279, XrefRangeEnd = 962281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsNullableType(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinderExtensions.NativeMethodInfoPtr_IsNullableType_Public_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000162 RID: 354 RVA: 0x0000AE1C File Offset: 0x0000901C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 962317, RefRangeEnd = 962321, XrefRangeStart = 962281, XrefRangeEnd = 962317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsEquivalentTo(this MemberInfo mi1, MemberInfo mi2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mi1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mi2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinderExtensions.NativeMethodInfoPtr_IsEquivalentTo_Public_Static_Boolean_MemberInfo_MemberInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000163 RID: 355 RVA: 0x0000AE8C File Offset: 0x0000908C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 962330, RefRangeEnd = 962331, XrefRangeStart = 962321, XrefRangeEnd = 962330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool AreParametersEquivalent(this MethodBase method1, MethodBase method2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinderExtensions.NativeMethodInfoPtr_AreParametersEquivalent_Private_Static_Boolean_MethodBase_MethodBase_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000164 RID: 356 RVA: 0x0000AEFC File Offset: 0x000090FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 962331, XrefRangeEnd = 962338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsEquivalentTo(this ParameterInfo pi1, ParameterInfo pi2, MethodBase method1, MethodBase method2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pi1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pi2);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method1);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinderExtensions.NativeMethodInfoPtr_IsEquivalentTo_Private_Static_Boolean_ParameterInfo_ParameterInfo_MethodBase_MethodBase_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000165 RID: 357 RVA: 0x0000AF9C File Offset: 0x0000919C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 962345, RefRangeEnd = 962348, XrefRangeStart = 962338, XrefRangeEnd = 962345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsGenericallyEqual(this Type t1, Type t2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(t2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinderExtensions.NativeMethodInfoPtr_IsGenericallyEqual_Private_Static_Boolean_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000166 RID: 358 RVA: 0x0000B00C File Offset: 0x0000920C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 962403, RefRangeEnd = 962410, XrefRangeStart = 962348, XrefRangeEnd = 962403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsGenericallyEquivalentTo(this Type t1, Type t2, MemberInfo member1, MemberInfo member2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(t2);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member1);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinderExtensions.NativeMethodInfoPtr_IsGenericallyEquivalentTo_Private_Static_Boolean_Type_Type_MemberInfo_MemberInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000167 RID: 359 RVA: 0x0000B0AC File Offset: 0x000092AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 962414, RefRangeEnd = 962415, XrefRangeStart = 962410, XrefRangeEnd = 962414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsTypeParameterEquivalentToTypeInst(this Type typeParam, Type typeInst, MemberInfo member)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeParam);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeInst);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinderExtensions.NativeMethodInfoPtr_IsTypeParameterEquivalentToTypeInst_Private_Static_Boolean_Type_Type_MemberInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000168 RID: 360 RVA: 0x0000B134 File Offset: 0x00009334
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 962415, XrefRangeEnd = 962424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetIndexerName(this Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinderExtensions.NativeMethodInfoPtr_GetIndexerName_Public_Static_String_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000169 RID: 361 RVA: 0x0000B188 File Offset: 0x00009388
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 962442, RefRangeEnd = 962446, XrefRangeStart = 962424, XrefRangeEnd = 962442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetTypeIndexerName(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinderExtensions.NativeMethodInfoPtr_GetTypeIndexerName_Private_Static_String_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600016A RID: 362 RVA: 0x0000B1DC File Offset: 0x000093DC
		// Note: this type is marked as 'beforefieldinit'.
		static RuntimeBinderExtensions()
		{
			Il2CppClassPointerStore<RuntimeBinderExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder", "RuntimeBinderExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RuntimeBinderExtensions>.NativeClassPtr);
			RuntimeBinderExtensions.NativeFieldInfoPtr_s_MemberEquivalence = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeBinderExtensions>.NativeClassPtr, "s_MemberEquivalence");
			RuntimeBinderExtensions.NativeMethodInfoPtr_IsNullableType_Public_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinderExtensions>.NativeClassPtr, 100663516);
			RuntimeBinderExtensions.NativeMethodInfoPtr_IsEquivalentTo_Public_Static_Boolean_MemberInfo_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinderExtensions>.NativeClassPtr, 100663517);
			RuntimeBinderExtensions.NativeMethodInfoPtr_AreParametersEquivalent_Private_Static_Boolean_MethodBase_MethodBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinderExtensions>.NativeClassPtr, 100663518);
			RuntimeBinderExtensions.NativeMethodInfoPtr_IsEquivalentTo_Private_Static_Boolean_ParameterInfo_ParameterInfo_MethodBase_MethodBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinderExtensions>.NativeClassPtr, 100663519);
			RuntimeBinderExtensions.NativeMethodInfoPtr_IsGenericallyEqual_Private_Static_Boolean_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinderExtensions>.NativeClassPtr, 100663520);
			RuntimeBinderExtensions.NativeMethodInfoPtr_IsGenericallyEquivalentTo_Private_Static_Boolean_Type_Type_MemberInfo_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinderExtensions>.NativeClassPtr, 100663521);
			RuntimeBinderExtensions.NativeMethodInfoPtr_IsTypeParameterEquivalentToTypeInst_Private_Static_Boolean_Type_Type_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinderExtensions>.NativeClassPtr, 100663522);
			RuntimeBinderExtensions.NativeMethodInfoPtr_GetIndexerName_Public_Static_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinderExtensions>.NativeClassPtr, 100663523);
			RuntimeBinderExtensions.NativeMethodInfoPtr_GetTypeIndexerName_Private_Static_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinderExtensions>.NativeClassPtr, 100663524);
		}

		// Token: 0x0600016B RID: 363 RVA: 0x000020F4 File Offset: 0x000002F4
		public RuntimeBinderExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600016C RID: 364 RVA: 0x0000B2D4 File Offset: 0x000094D4
		// (set) Token: 0x0600016D RID: 365 RVA: 0x0000B2FF File Offset: 0x000094FF
		public unsafe static Func<MemberInfo, MemberInfo, bool> s_MemberEquivalence
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RuntimeBinderExtensions.NativeFieldInfoPtr_s_MemberEquivalence, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<MemberInfo, MemberInfo, bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RuntimeBinderExtensions.NativeFieldInfoPtr_s_MemberEquivalence, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000128 RID: 296
		private static readonly IntPtr NativeFieldInfoPtr_s_MemberEquivalence;

		// Token: 0x04000129 RID: 297
		private static readonly IntPtr NativeMethodInfoPtr_IsNullableType_Public_Static_Boolean_Type_0;

		// Token: 0x0400012A RID: 298
		private static readonly IntPtr NativeMethodInfoPtr_IsEquivalentTo_Public_Static_Boolean_MemberInfo_MemberInfo_0;

		// Token: 0x0400012B RID: 299
		private static readonly IntPtr NativeMethodInfoPtr_AreParametersEquivalent_Private_Static_Boolean_MethodBase_MethodBase_0;

		// Token: 0x0400012C RID: 300
		private static readonly IntPtr NativeMethodInfoPtr_IsEquivalentTo_Private_Static_Boolean_ParameterInfo_ParameterInfo_MethodBase_MethodBase_0;

		// Token: 0x0400012D RID: 301
		private static readonly IntPtr NativeMethodInfoPtr_IsGenericallyEqual_Private_Static_Boolean_Type_Type_0;

		// Token: 0x0400012E RID: 302
		private static readonly IntPtr NativeMethodInfoPtr_IsGenericallyEquivalentTo_Private_Static_Boolean_Type_Type_MemberInfo_MemberInfo_0;

		// Token: 0x0400012F RID: 303
		private static readonly IntPtr NativeMethodInfoPtr_IsTypeParameterEquivalentToTypeInst_Private_Static_Boolean_Type_Type_MemberInfo_0;

		// Token: 0x04000130 RID: 304
		private static readonly IntPtr NativeMethodInfoPtr_GetIndexerName_Public_Static_String_Type_0;

		// Token: 0x04000131 RID: 305
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeIndexerName_Private_Static_String_Type_0;

		// Token: 0x02000021 RID: 33
		[ObfuscatedName("Microsoft.CSharp.RuntimeBinder.RuntimeBinderExtensions/<>c__DisplayClass5_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedMemeMemeUnique : Object
		{
			// Token: 0x0600016E RID: 366 RVA: 0x0000B314 File Offset: 0x00009514
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedMemeMemeUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedMemeMemeUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedMemeMemeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600016F RID: 367 RVA: 0x0000B360 File Offset: 0x00009560
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 962199, XrefRangeEnd = 962203, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _IsGenericallyEquivalentTo_b__0(Type ta1, Type ta2)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ta1);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ta2);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedMemeMemeUnique.NativeMethodInfoPtr__IsGenericallyEquivalentTo_b__0_Internal_Boolean_Type_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000170 RID: 368 RVA: 0x0000B3E0 File Offset: 0x000095E0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedMemeMemeUnique()
			{
				Il2CppClassPointerStore<RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedMemeMemeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RuntimeBinderExtensions>.NativeClassPtr, "<>c__DisplayClass5_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedMemeMemeUnique>.NativeClassPtr);
				RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedMemeMemeUnique.NativeFieldInfoPtr_member1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedMemeMemeUnique>.NativeClassPtr, "member1");
				RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedMemeMemeUnique.NativeFieldInfoPtr_member2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedMemeMemeUnique>.NativeClassPtr, "member2");
				RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedMemeMemeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedMemeMemeUnique>.NativeClassPtr, 100663526);
				RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedMemeMemeUnique.NativeMethodInfoPtr__IsGenericallyEquivalentTo_b__0_Internal_Boolean_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedMemeMemeUnique>.NativeClassPtr, 100663527);
			}

			// Token: 0x06000171 RID: 369 RVA: 0x000020F4 File Offset: 0x000002F4
			public ObjectCompilerGeneratedNPrivateSealedMemeMemeUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000069 RID: 105
			// (get) Token: 0x06000172 RID: 370 RVA: 0x0000B45C File Offset: 0x0000965C
			// (set) Token: 0x06000173 RID: 371 RVA: 0x0000B490 File Offset: 0x00009690
			public unsafe MemberInfo member1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedMemeMemeUnique.NativeFieldInfoPtr_member1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MemberInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedMemeMemeUnique.NativeFieldInfoPtr_member1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700006A RID: 106
			// (get) Token: 0x06000174 RID: 372 RVA: 0x0000B4B8 File Offset: 0x000096B8
			// (set) Token: 0x06000175 RID: 373 RVA: 0x0000B4EC File Offset: 0x000096EC
			public unsafe MemberInfo member2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedMemeMemeUnique.NativeFieldInfoPtr_member2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MemberInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedMemeMemeUnique.NativeFieldInfoPtr_member2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000132 RID: 306
			private static readonly IntPtr NativeFieldInfoPtr_member1;

			// Token: 0x04000133 RID: 307
			private static readonly IntPtr NativeFieldInfoPtr_member2;

			// Token: 0x04000134 RID: 308
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000135 RID: 309
			private static readonly IntPtr NativeMethodInfoPtr__IsGenericallyEquivalentTo_b__0_Internal_Boolean_Type_Type_0;
		}

		// Token: 0x02000022 RID: 34
		[ObfuscatedName("Microsoft.CSharp.RuntimeBinder.RuntimeBinderExtensions/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2Bo3BoFuMeMeBoUnique : Object
		{
			// Token: 0x06000176 RID: 374 RVA: 0x0000B514 File Offset: 0x00009714
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2Bo3BoFuMeMeBoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2Bo3BoFuMeMeBoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2Bo3BoFuMeMeBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000177 RID: 375 RVA: 0x0000B560 File Offset: 0x00009760
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 124676, RefRangeEnd = 124686, XrefRangeStart = 124676, XrefRangeEnd = 124686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _IsGenericallyEquivalentTo_b__5_1(bool x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref x;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2Bo3BoFuMeMeBoUnique.NativeMethodInfoPtr__IsGenericallyEquivalentTo_b__5_1_Internal_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000178 RID: 376 RVA: 0x0000B5C4 File Offset: 0x000097C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 962203, XrefRangeEnd = 962274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool __cctor_b__11_0(MemberInfo m1, MemberInfo m2)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(m1);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(m2);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2Bo3BoFuMeMeBoUnique.NativeMethodInfoPtr___cctor_b__11_0_Internal_Boolean_MemberInfo_MemberInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000179 RID: 377 RVA: 0x0000B644 File Offset: 0x00009844
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 962274, XrefRangeEnd = 962278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool __cctor_b__11_1(MemberInfo m1param, MemberInfo m2param)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(m1param);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(m2param);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2Bo3BoFuMeMeBoUnique.NativeMethodInfoPtr___cctor_b__11_1_Internal_Boolean_MemberInfo_MemberInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600017A RID: 378 RVA: 0x0000B6C4 File Offset: 0x000098C4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2Bo3BoFuMeMeBoUnique()
			{
				Il2CppClassPointerStore<RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2Bo3BoFuMeMeBoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RuntimeBinderExtensions>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2Bo3BoFuMeMeBoUnique>.NativeClassPtr);
				RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2Bo3BoFuMeMeBoUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2Bo3BoFuMeMeBoUnique>.NativeClassPtr, "<>9");
				RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2Bo3BoFuMeMeBoUnique.NativeFieldInfoPtr___9__5_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2Bo3BoFuMeMeBoUnique>.NativeClassPtr, "<>9__5_1");
				RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2Bo3BoFuMeMeBoUnique.NativeFieldInfoPtr___9__11_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2Bo3BoFuMeMeBoUnique>.NativeClassPtr, "<>9__11_1");
				RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2Bo3BoFuMeMeBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2Bo3BoFuMeMeBoUnique>.NativeClassPtr, 100663529);
				RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2Bo3BoFuMeMeBoUnique.NativeMethodInfoPtr__IsGenericallyEquivalentTo_b__5_1_Internal_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2Bo3BoFuMeMeBoUnique>.NativeClassPtr, 100663530);
				RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2Bo3BoFuMeMeBoUnique.NativeMethodInfoPtr___cctor_b__11_0_Internal_Boolean_MemberInfo_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2Bo3BoFuMeMeBoUnique>.NativeClassPtr, 100663531);
				RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2Bo3BoFuMeMeBoUnique.NativeMethodInfoPtr___cctor_b__11_1_Internal_Boolean_MemberInfo_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2Bo3BoFuMeMeBoUnique>.NativeClassPtr, 100663532);
			}

			// Token: 0x0600017B RID: 379 RVA: 0x000020F4 File Offset: 0x000002F4
			public ObjectCompilerGeneratedNPrivateSealedObFu2Bo3BoFuMeMeBoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700006B RID: 107
			// (get) Token: 0x0600017C RID: 380 RVA: 0x0000B77C File Offset: 0x0000997C
			// (set) Token: 0x0600017D RID: 381 RVA: 0x0000B7A7 File Offset: 0x000099A7
			public unsafe static RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2Bo3BoFuMeMeBoUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2Bo3BoFuMeMeBoUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2Bo3BoFuMeMeBoUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2Bo3BoFuMeMeBoUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700006C RID: 108
			// (get) Token: 0x0600017E RID: 382 RVA: 0x0000B7BC File Offset: 0x000099BC
			// (set) Token: 0x0600017F RID: 383 RVA: 0x0000B7E7 File Offset: 0x000099E7
			public unsafe static Func<bool, bool> __9__5_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2Bo3BoFuMeMeBoUnique.NativeFieldInfoPtr___9__5_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<bool, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2Bo3BoFuMeMeBoUnique.NativeFieldInfoPtr___9__5_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700006D RID: 109
			// (get) Token: 0x06000180 RID: 384 RVA: 0x0000B7FC File Offset: 0x000099FC
			// (set) Token: 0x06000181 RID: 385 RVA: 0x0000B827 File Offset: 0x00009A27
			public unsafe static Func<MemberInfo, MemberInfo, bool> __9__11_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2Bo3BoFuMeMeBoUnique.NativeFieldInfoPtr___9__11_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<MemberInfo, MemberInfo, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedObFu2Bo3BoFuMeMeBoUnique.NativeFieldInfoPtr___9__11_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000136 RID: 310
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000137 RID: 311
			private static readonly IntPtr NativeFieldInfoPtr___9__5_1;

			// Token: 0x04000138 RID: 312
			private static readonly IntPtr NativeFieldInfoPtr___9__11_1;

			// Token: 0x04000139 RID: 313
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400013A RID: 314
			private static readonly IntPtr NativeMethodInfoPtr__IsGenericallyEquivalentTo_b__5_1_Internal_Boolean_Boolean_0;

			// Token: 0x0400013B RID: 315
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__11_0_Internal_Boolean_MemberInfo_MemberInfo_0;

			// Token: 0x0400013C RID: 316
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__11_1_Internal_Boolean_MemberInfo_MemberInfo_0;
		}

		// Token: 0x02000023 RID: 35
		[ObfuscatedName("Microsoft.CSharp.RuntimeBinder.RuntimeBinderExtensions/<>c__DisplayClass10_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStnaUnique : Object
		{
			// Token: 0x06000182 RID: 386 RVA: 0x0000B83C File Offset: 0x00009A3C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStnaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000183 RID: 387 RVA: 0x0000B888 File Offset: 0x00009A88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 962278, XrefRangeEnd = 962279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetTypeIndexerName_b__0(PropertyInfo p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeMethodInfoPtr__GetTypeIndexerName_b__0_Internal_Boolean_PropertyInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000184 RID: 388 RVA: 0x0000B8F0 File Offset: 0x00009AF0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStnaUnique()
			{
				Il2CppClassPointerStore<RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RuntimeBinderExtensions>.NativeClassPtr, "<>c__DisplayClass10_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr);
				RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr, "name");
				RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr, 100663533);
				RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeMethodInfoPtr__GetTypeIndexerName_b__0_Internal_Boolean_PropertyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr, 100663534);
			}

			// Token: 0x06000185 RID: 389 RVA: 0x000020F4 File Offset: 0x000002F4
			public ObjectCompilerGeneratedNPrivateSealedStnaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700006E RID: 110
			// (get) Token: 0x06000186 RID: 390 RVA: 0x0000B958 File Offset: 0x00009B58
			// (set) Token: 0x06000187 RID: 391 RVA: 0x0000B981 File Offset: 0x00009B81
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeBinderExtensions.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x0400013D RID: 317
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x0400013E RID: 318
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400013F RID: 319
			private static readonly IntPtr NativeMethodInfoPtr__GetTypeIndexerName_b__0_Internal_Boolean_PropertyInfo_0;
		}
	}
}
