using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Parse.Push.Internal
{
	// Token: 0x020000C6 RID: 198
	public class ParseInstallationCoder : Object
	{
		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x0600070D RID: 1805 RVA: 0x0002636C File Offset: 0x0002456C
		public unsafe static ParseInstallationCoder Instance
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019455, XrefRangeEnd = 1019459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseInstallationCoder.NativeMethodInfoPtr_get_Instance_Public_Static_get_ParseInstallationCoder_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseInstallationCoder>(intPtr3) : null;
			}
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x000263B4 File Offset: 0x000245B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019459, XrefRangeEnd = 1019542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IDictionary<string, Object> Encode(ParseInstallation installation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(installation);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseInstallationCoder.NativeMethodInfoPtr_Encode_Public_Virtual_Final_New_IDictionary_2_String_Object_ParseInstallation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr3) : null;
			}
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x00026424 File Offset: 0x00024624
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019542, XrefRangeEnd = 1019563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual ParseInstallation Decode(IDictionary<string, Object> data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseInstallationCoder.NativeMethodInfoPtr_Decode_Public_Virtual_Final_New_ParseInstallation_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseInstallation>(intPtr3) : null;
			}
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x00026494 File Offset: 0x00024694
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseInstallationCoder()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseInstallationCoder>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseInstallationCoder.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x000264E0 File Offset: 0x000246E0
		// Note: this type is marked as 'beforefieldinit'.
		static ParseInstallationCoder()
		{
			Il2CppClassPointerStore<ParseInstallationCoder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Push.Internal", "ParseInstallationCoder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseInstallationCoder>.NativeClassPtr);
			ParseInstallationCoder.NativeFieldInfoPtr_instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseInstallationCoder>.NativeClassPtr, "instance");
			ParseInstallationCoder.NativeMethodInfoPtr_get_Instance_Public_Static_get_ParseInstallationCoder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallationCoder>.NativeClassPtr, 100664162);
			ParseInstallationCoder.NativeMethodInfoPtr_Encode_Public_Virtual_Final_New_IDictionary_2_String_Object_ParseInstallation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallationCoder>.NativeClassPtr, 100664163);
			ParseInstallationCoder.NativeMethodInfoPtr_Decode_Public_Virtual_Final_New_ParseInstallation_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallationCoder>.NativeClassPtr, 100664164);
			ParseInstallationCoder.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallationCoder>.NativeClassPtr, 100664165);
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x00002409 File Offset: 0x00000609
		public ParseInstallationCoder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000713 RID: 1811 RVA: 0x00026574 File Offset: 0x00024774
		// (set) Token: 0x06000714 RID: 1812 RVA: 0x0002659F File Offset: 0x0002479F
		public unsafe static ParseInstallationCoder instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParseInstallationCoder.NativeFieldInfoPtr_instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseInstallationCoder>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseInstallationCoder.NativeFieldInfoPtr_instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040004F9 RID: 1273
		private static readonly IntPtr NativeFieldInfoPtr_instance;

		// Token: 0x040004FA RID: 1274
		private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Public_Static_get_ParseInstallationCoder_0;

		// Token: 0x040004FB RID: 1275
		private static readonly IntPtr NativeMethodInfoPtr_Encode_Public_Virtual_Final_New_IDictionary_2_String_Object_ParseInstallation_0;

		// Token: 0x040004FC RID: 1276
		private static readonly IntPtr NativeMethodInfoPtr_Decode_Public_Virtual_Final_New_ParseInstallation_IDictionary_2_String_Object_0;

		// Token: 0x040004FD RID: 1277
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020000C7 RID: 199
		[ObfuscatedName("Parse.Push.Internal.ParseInstallationCoder/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique : Object
		{
			// Token: 0x06000715 RID: 1813 RVA: 0x000265B4 File Offset: 0x000247B4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseInstallationCoder.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseInstallationCoder.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000716 RID: 1814 RVA: 0x00026600 File Offset: 0x00024800
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019453, XrefRangeEnd = 1019454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _Encode_b__4_0(KeyValuePair<string, Object> x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(x));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseInstallationCoder.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeMethodInfoPtr__Encode_b__4_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06000717 RID: 1815 RVA: 0x00026668 File Offset: 0x00024868
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019454, XrefRangeEnd = 1019455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _Encode_b__4_1(KeyValuePair<string, Object> x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(x));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseInstallationCoder.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeMethodInfoPtr__Encode_b__4_1_Internal_Object_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000718 RID: 1816 RVA: 0x000266DC File Offset: 0x000248DC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique()
			{
				Il2CppClassPointerStore<ParseInstallationCoder.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseInstallationCoder>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseInstallationCoder.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique>.NativeClassPtr);
				ParseInstallationCoder.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseInstallationCoder.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique>.NativeClassPtr, "<>9");
				ParseInstallationCoder.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeFieldInfoPtr___9__4_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseInstallationCoder.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique>.NativeClassPtr, "<>9__4_0");
				ParseInstallationCoder.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeFieldInfoPtr___9__4_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseInstallationCoder.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique>.NativeClassPtr, "<>9__4_1");
				ParseInstallationCoder.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallationCoder.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique>.NativeClassPtr, 100664168);
				ParseInstallationCoder.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeMethodInfoPtr__Encode_b__4_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallationCoder.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique>.NativeClassPtr, 100664169);
				ParseInstallationCoder.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeMethodInfoPtr__Encode_b__4_1_Internal_Object_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseInstallationCoder.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique>.NativeClassPtr, 100664170);
			}

			// Token: 0x06000719 RID: 1817 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001D9 RID: 473
			// (get) Token: 0x0600071A RID: 1818 RVA: 0x00026780 File Offset: 0x00024980
			// (set) Token: 0x0600071B RID: 1819 RVA: 0x000267AB File Offset: 0x000249AB
			public unsafe static ParseInstallationCoder.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseInstallationCoder.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseInstallationCoder.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseInstallationCoder.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001DA RID: 474
			// (get) Token: 0x0600071C RID: 1820 RVA: 0x000267C0 File Offset: 0x000249C0
			// (set) Token: 0x0600071D RID: 1821 RVA: 0x000267EB File Offset: 0x000249EB
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__4_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseInstallationCoder.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeFieldInfoPtr___9__4_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseInstallationCoder.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeFieldInfoPtr___9__4_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001DB RID: 475
			// (get) Token: 0x0600071E RID: 1822 RVA: 0x00026800 File Offset: 0x00024A00
			// (set) Token: 0x0600071F RID: 1823 RVA: 0x0002682B File Offset: 0x00024A2B
			public unsafe static Func<KeyValuePair<string, Object>, Object> __9__4_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseInstallationCoder.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeFieldInfoPtr___9__4_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseInstallationCoder.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2ObStFuKeUnique.NativeFieldInfoPtr___9__4_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040004FE RID: 1278
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040004FF RID: 1279
			private static readonly IntPtr NativeFieldInfoPtr___9__4_0;

			// Token: 0x04000500 RID: 1280
			private static readonly IntPtr NativeFieldInfoPtr___9__4_1;

			// Token: 0x04000501 RID: 1281
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000502 RID: 1282
			private static readonly IntPtr NativeMethodInfoPtr__Encode_b__4_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04000503 RID: 1283
			private static readonly IntPtr NativeMethodInfoPtr__Encode_b__4_1_Internal_Object_KeyValuePair_2_String_Object_0;
		}
	}
}
