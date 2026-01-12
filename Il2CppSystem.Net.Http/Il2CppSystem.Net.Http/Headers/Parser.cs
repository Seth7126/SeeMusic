using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Net.Http.Headers
{
	// Token: 0x02000048 RID: 72
	public static class Parser : Object
	{
		// Token: 0x06000397 RID: 919 RVA: 0x00013F4D File Offset: 0x0001214D
		// Note: this type is marked as 'beforefieldinit'.
		static Parser()
		{
			Il2CppClassPointerStore<Parser>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Net.Http.dll", "System.Net.Http.Headers", "Parser");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Parser>.NativeClassPtr);
		}

		// Token: 0x06000398 RID: 920 RVA: 0x00002823 File Offset: 0x00000A23
		public Parser(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x02000049 RID: 73
		public static class Token : Object
		{
			// Token: 0x06000399 RID: 921 RVA: 0x00013F74 File Offset: 0x00012174
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 1131030, RefRangeEnd = 1131039, XrefRangeStart = 1131025, XrefRangeEnd = 1131030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void Check(string s)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Parser.Token.NativeMethodInfoPtr_Check_Public_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600039A RID: 922 RVA: 0x00013FC0 File Offset: 0x000121C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1131039, XrefRangeEnd = 1131043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool TryCheck(string s)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Parser.Token.NativeMethodInfoPtr_TryCheck_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600039B RID: 923 RVA: 0x00014018 File Offset: 0x00012218
			// Note: this type is marked as 'beforefieldinit'.
			static Token()
			{
				Il2CppClassPointerStore<Parser.Token>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Parser>.NativeClassPtr, "Token");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Parser.Token>.NativeClassPtr);
				Parser.Token.NativeMethodInfoPtr_Check_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Parser.Token>.NativeClassPtr, 100663710);
				Parser.Token.NativeMethodInfoPtr_TryCheck_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Parser.Token>.NativeClassPtr, 100663711);
			}

			// Token: 0x0600039C RID: 924 RVA: 0x00002823 File Offset: 0x00000A23
			public Token(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400027E RID: 638
			private static readonly IntPtr NativeMethodInfoPtr_Check_Public_Static_Void_String_0;

			// Token: 0x0400027F RID: 639
			private static readonly IntPtr NativeMethodInfoPtr_TryCheck_Public_Static_Boolean_String_0;
		}

		// Token: 0x0200004A RID: 74
		public static class DateTime : Object
		{
			// Token: 0x0600039D RID: 925 RVA: 0x0001406C File Offset: 0x0001226C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1131055, XrefRangeEnd = 1131074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool TryParse(string input, out DateTimeOffset result)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Parser.DateTime.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_DateTimeOffset_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600039E RID: 926 RVA: 0x000140D8 File Offset: 0x000122D8
			// Note: this type is marked as 'beforefieldinit'.
			static DateTime()
			{
				Il2CppClassPointerStore<Parser.DateTime>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Parser>.NativeClassPtr, "DateTime");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Parser.DateTime>.NativeClassPtr);
				Parser.DateTime.NativeFieldInfoPtr_ToString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Parser.DateTime>.NativeClassPtr, "ToString");
				Parser.DateTime.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_DateTimeOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Parser.DateTime>.NativeClassPtr, 100663712);
			}

			// Token: 0x0600039F RID: 927 RVA: 0x00002823 File Offset: 0x00000A23
			public DateTime(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000115 RID: 277
			// (get) Token: 0x060003A0 RID: 928 RVA: 0x0001412C File Offset: 0x0001232C
			// (set) Token: 0x060003A1 RID: 929 RVA: 0x00014157 File Offset: 0x00012357
			public new unsafe static Func<Object, string> ToString
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Parser.DateTime.NativeFieldInfoPtr_ToString, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Object, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Parser.DateTime.NativeFieldInfoPtr_ToString, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000280 RID: 640
			private static readonly IntPtr NativeFieldInfoPtr_ToString;

			// Token: 0x04000281 RID: 641
			private static readonly IntPtr NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_DateTimeOffset_0;

			// Token: 0x0200004B RID: 75
			[ObfuscatedName("System.Net.Http.Headers.Parser/DateTime/<>c")]
			[Serializable]
			public sealed class ObjectCompilerGeneratedNPrivateSealedObUnique : Object
			{
				// Token: 0x060003A2 RID: 930 RVA: 0x0001416C File Offset: 0x0001236C
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedObUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Parser.DateTime.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Parser.DateTime.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060003A3 RID: 931 RVA: 0x000141B8 File Offset: 0x000123B8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1131043, XrefRangeEnd = 1131055, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe string __cctor_b__2_0(Object l)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(l);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Parser.DateTime.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__2_0_Internal_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return IL2CPP.Il2CppStringToManaged(intPtr);
					}
				}

				// Token: 0x060003A4 RID: 932 RVA: 0x0001421C File Offset: 0x0001241C
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedObUnique()
				{
					Il2CppClassPointerStore<Parser.DateTime.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Parser.DateTime>.NativeClassPtr, "<>c");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Parser.DateTime.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr);
					Parser.DateTime.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Parser.DateTime.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, "<>9");
					Parser.DateTime.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Parser.DateTime.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100663715);
					Parser.DateTime.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__2_0_Internal_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Parser.DateTime.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100663716);
				}

				// Token: 0x060003A5 RID: 933 RVA: 0x00002823 File Offset: 0x00000A23
				public ObjectCompilerGeneratedNPrivateSealedObUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000116 RID: 278
				// (get) Token: 0x060003A6 RID: 934 RVA: 0x00014284 File Offset: 0x00012484
				// (set) Token: 0x060003A7 RID: 935 RVA: 0x000142AF File Offset: 0x000124AF
				public unsafe static Parser.DateTime.ObjectCompilerGeneratedNPrivateSealedObUnique __9
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(Parser.DateTime.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Parser.DateTime.ObjectCompilerGeneratedNPrivateSealedObUnique>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(Parser.DateTime.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000282 RID: 642
				private static readonly IntPtr NativeFieldInfoPtr___9;

				// Token: 0x04000283 RID: 643
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x04000284 RID: 644
				private static readonly IntPtr NativeMethodInfoPtr___cctor_b__2_0_Internal_String_Object_0;
			}
		}

		// Token: 0x0200004C RID: 76
		public static class EmailAddress : Object
		{
			// Token: 0x060003A8 RID: 936 RVA: 0x000142C4 File Offset: 0x000124C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1131074, XrefRangeEnd = 1131081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool TryParse(string input, out string result)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
				}
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Parser.EmailAddress.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_String_0, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				result = IL2CPP.Il2CppStringToManaged(intPtr);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}

			// Token: 0x060003A9 RID: 937 RVA: 0x00014343 File Offset: 0x00012543
			// Note: this type is marked as 'beforefieldinit'.
			static EmailAddress()
			{
				Il2CppClassPointerStore<Parser.EmailAddress>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Parser>.NativeClassPtr, "EmailAddress");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Parser.EmailAddress>.NativeClassPtr);
				Parser.EmailAddress.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Parser.EmailAddress>.NativeClassPtr, 100663717);
			}

			// Token: 0x060003AA RID: 938 RVA: 0x00002823 File Offset: 0x00000A23
			public EmailAddress(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000285 RID: 645
			private static readonly IntPtr NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_String_0;
		}

		// Token: 0x0200004D RID: 77
		public static class Host : Object
		{
			// Token: 0x060003AB RID: 939 RVA: 0x00014378 File Offset: 0x00012578
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1131081, XrefRangeEnd = 1131091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool TryParse(string input, out string result)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
				}
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Parser.Host.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_String_0, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				result = IL2CPP.Il2CppStringToManaged(intPtr);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}

			// Token: 0x060003AC RID: 940 RVA: 0x000143F7 File Offset: 0x000125F7
			// Note: this type is marked as 'beforefieldinit'.
			static Host()
			{
				Il2CppClassPointerStore<Parser.Host>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Parser>.NativeClassPtr, "Host");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Parser.Host>.NativeClassPtr);
				Parser.Host.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Parser.Host>.NativeClassPtr, 100663718);
			}

			// Token: 0x060003AD RID: 941 RVA: 0x00002823 File Offset: 0x00000A23
			public Host(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000286 RID: 646
			private static readonly IntPtr NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_String_0;
		}

		// Token: 0x0200004E RID: 78
		public static class Int : Object
		{
			// Token: 0x060003AE RID: 942 RVA: 0x0001442C File Offset: 0x0001262C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1131091, XrefRangeEnd = 1131096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool TryParse(string input, out int result)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Parser.Int.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060003AF RID: 943 RVA: 0x00014498 File Offset: 0x00012698
			// Note: this type is marked as 'beforefieldinit'.
			static Int()
			{
				Il2CppClassPointerStore<Parser.Int>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Parser>.NativeClassPtr, "Int");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Parser.Int>.NativeClassPtr);
				Parser.Int.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Parser.Int>.NativeClassPtr, 100663719);
			}

			// Token: 0x060003B0 RID: 944 RVA: 0x00002823 File Offset: 0x00000A23
			public Int(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000287 RID: 647
			private static readonly IntPtr NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_Int32_0;
		}

		// Token: 0x0200004F RID: 79
		public static class Long : Object
		{
			// Token: 0x060003B1 RID: 945 RVA: 0x000144CC File Offset: 0x000126CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1131096, XrefRangeEnd = 1131101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool TryParse(string input, out long result)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Parser.Long.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060003B2 RID: 946 RVA: 0x00014538 File Offset: 0x00012738
			// Note: this type is marked as 'beforefieldinit'.
			static Long()
			{
				Il2CppClassPointerStore<Parser.Long>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Parser>.NativeClassPtr, "Long");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Parser.Long>.NativeClassPtr);
				Parser.Long.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Parser.Long>.NativeClassPtr, 100663720);
			}

			// Token: 0x060003B3 RID: 947 RVA: 0x00002823 File Offset: 0x00000A23
			public Long(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000288 RID: 648
			private static readonly IntPtr NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_Int64_0;
		}

		// Token: 0x02000050 RID: 80
		public static class MD5 : Object
		{
			// Token: 0x060003B4 RID: 948 RVA: 0x0001456C File Offset: 0x0001276C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1131110, XrefRangeEnd = 1131117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool TryParse(string input, out Il2CppStructArray<byte> result)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
				}
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Parser.MD5.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				result = ((intPtr4 == 0) ? null : new Il2CppStructArray(intPtr4));
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}

			// Token: 0x060003B5 RID: 949 RVA: 0x000145F4 File Offset: 0x000127F4
			// Note: this type is marked as 'beforefieldinit'.
			static MD5()
			{
				Il2CppClassPointerStore<Parser.MD5>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Parser>.NativeClassPtr, "MD5");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Parser.MD5>.NativeClassPtr);
				Parser.MD5.NativeFieldInfoPtr_ToString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Parser.MD5>.NativeClassPtr, "ToString");
				Parser.MD5.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Parser.MD5>.NativeClassPtr, 100663721);
			}

			// Token: 0x060003B6 RID: 950 RVA: 0x00002823 File Offset: 0x00000A23
			public MD5(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000117 RID: 279
			// (get) Token: 0x060003B7 RID: 951 RVA: 0x00014648 File Offset: 0x00012848
			// (set) Token: 0x060003B8 RID: 952 RVA: 0x00014673 File Offset: 0x00012873
			public new unsafe static Func<Object, string> ToString
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Parser.MD5.NativeFieldInfoPtr_ToString, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Object, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Parser.MD5.NativeFieldInfoPtr_ToString, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000289 RID: 649
			private static readonly IntPtr NativeFieldInfoPtr_ToString;

			// Token: 0x0400028A RID: 650
			private static readonly IntPtr NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_Il2CppStructArray_1_Byte_0;

			// Token: 0x02000051 RID: 81
			[ObfuscatedName("System.Net.Http.Headers.Parser/MD5/<>c")]
			[Serializable]
			public sealed class ObjectCompilerGeneratedNPrivateSealedObUnique : Object
			{
				// Token: 0x060003B9 RID: 953 RVA: 0x00014688 File Offset: 0x00012888
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedObUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Parser.MD5.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Parser.MD5.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060003BA RID: 954 RVA: 0x000146D4 File Offset: 0x000128D4
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1131101, XrefRangeEnd = 1131110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe string __cctor_b__2_0(Object l)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(l);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Parser.MD5.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__2_0_Internal_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return IL2CPP.Il2CppStringToManaged(intPtr);
					}
				}

				// Token: 0x060003BB RID: 955 RVA: 0x00014738 File Offset: 0x00012938
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedObUnique()
				{
					Il2CppClassPointerStore<Parser.MD5.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Parser.MD5>.NativeClassPtr, "<>c");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Parser.MD5.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr);
					Parser.MD5.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Parser.MD5.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, "<>9");
					Parser.MD5.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Parser.MD5.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100663724);
					Parser.MD5.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__2_0_Internal_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Parser.MD5.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100663725);
				}

				// Token: 0x060003BC RID: 956 RVA: 0x00002823 File Offset: 0x00000A23
				public ObjectCompilerGeneratedNPrivateSealedObUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000118 RID: 280
				// (get) Token: 0x060003BD RID: 957 RVA: 0x000147A0 File Offset: 0x000129A0
				// (set) Token: 0x060003BE RID: 958 RVA: 0x000147CB File Offset: 0x000129CB
				public unsafe static Parser.MD5.ObjectCompilerGeneratedNPrivateSealedObUnique __9
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(Parser.MD5.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Parser.MD5.ObjectCompilerGeneratedNPrivateSealedObUnique>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(Parser.MD5.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x0400028B RID: 651
				private static readonly IntPtr NativeFieldInfoPtr___9;

				// Token: 0x0400028C RID: 652
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x0400028D RID: 653
				private static readonly IntPtr NativeMethodInfoPtr___cctor_b__2_0_Internal_String_Object_0;
			}
		}

		// Token: 0x02000052 RID: 82
		public static class TimeSpanSeconds : Object
		{
			// Token: 0x060003BF RID: 959 RVA: 0x000147E0 File Offset: 0x000129E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1131117, XrefRangeEnd = 1131126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool TryParse(string input, out TimeSpan result)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Parser.TimeSpanSeconds.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060003C0 RID: 960 RVA: 0x0001484C File Offset: 0x00012A4C
			// Note: this type is marked as 'beforefieldinit'.
			static TimeSpanSeconds()
			{
				Il2CppClassPointerStore<Parser.TimeSpanSeconds>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Parser>.NativeClassPtr, "TimeSpanSeconds");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Parser.TimeSpanSeconds>.NativeClassPtr);
				Parser.TimeSpanSeconds.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Parser.TimeSpanSeconds>.NativeClassPtr, 100663726);
			}

			// Token: 0x060003C1 RID: 961 RVA: 0x00002823 File Offset: 0x00000A23
			public TimeSpanSeconds(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400028E RID: 654
			private static readonly IntPtr NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_TimeSpan_0;
		}

		// Token: 0x02000053 RID: 83
		public static class Uri : Object
		{
			// Token: 0x060003C2 RID: 962 RVA: 0x00014880 File Offset: 0x00012A80
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1131126, XrefRangeEnd = 1131130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool TryParse(string input, out Il2CppSystem.Uri result)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
				}
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Parser.Uri.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_Uri_0, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				result = ((intPtr4 == 0) ? null : new Il2CppSystem.Uri(intPtr4));
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}

			// Token: 0x060003C3 RID: 963 RVA: 0x00014907 File Offset: 0x00012B07
			// Note: this type is marked as 'beforefieldinit'.
			static Uri()
			{
				Il2CppClassPointerStore<Parser.Uri>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Parser>.NativeClassPtr, "Uri");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Parser.Uri>.NativeClassPtr);
				Parser.Uri.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Parser.Uri>.NativeClassPtr, 100663727);
			}

			// Token: 0x060003C4 RID: 964 RVA: 0x00002823 File Offset: 0x00000A23
			public Uri(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400028F RID: 655
			private static readonly IntPtr NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_Uri_0;
		}
	}
}
