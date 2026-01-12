using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace Parse.Core.Internal
{
	// Token: 0x0200011D RID: 285
	public class ParseObjectCoder : Object
	{
		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000A6E RID: 2670 RVA: 0x00036C98 File Offset: 0x00034E98
		public unsafe static ParseObjectCoder Instance
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1025286, XrefRangeEnd = 1025290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObjectCoder.NativeMethodInfoPtr_get_Instance_Public_Static_get_ParseObjectCoder_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseObjectCoder>(intPtr3) : null;
			}
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x00036CE0 File Offset: 0x00034EE0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseObjectCoder()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseObjectCoder>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObjectCoder.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A70 RID: 2672 RVA: 0x00036D2C File Offset: 0x00034F2C
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 1025422, RefRangeEnd = 1025436, XrefRangeStart = 1025290, XrefRangeEnd = 1025422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IObjectState Decode(IDictionary<string, Object> data, ParseDecoder decoder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(decoder);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObjectCoder.NativeMethodInfoPtr_Decode_Public_IObjectState_IDictionary_2_String_Object_ParseDecoder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IObjectState>(intPtr3) : null;
		}

		// Token: 0x06000A71 RID: 2673 RVA: 0x00036DB4 File Offset: 0x00034FB4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1025443, RefRangeEnd = 1025445, XrefRangeStart = 1025436, XrefRangeEnd = 1025443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T extractFromDictionary<T>(IDictionary<string, Object> data, string key, Func<Object, T> action)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(action);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObjectCoder.MethodInfoStoreGeneric_extractFromDictionary_Private_T_IDictionary_2_String_Object_String_Func_2_Object_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06000A72 RID: 2674 RVA: 0x00036E48 File Offset: 0x00035048
		// Note: this type is marked as 'beforefieldinit'.
		static ParseObjectCoder()
		{
			Il2CppClassPointerStore<ParseObjectCoder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "ParseObjectCoder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseObjectCoder>.NativeClassPtr);
			ParseObjectCoder.NativeFieldInfoPtr_field_Private_Static_ParseObjectCoder_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObjectCoder>.NativeClassPtr, "<Instance>k__BackingField");
			ParseObjectCoder.NativeMethodInfoPtr_get_Instance_Public_Static_get_ParseObjectCoder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObjectCoder>.NativeClassPtr, 100664545);
			ParseObjectCoder.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObjectCoder>.NativeClassPtr, 100664546);
			ParseObjectCoder.NativeMethodInfoPtr_Decode_Public_IObjectState_IDictionary_2_String_Object_ParseDecoder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObjectCoder>.NativeClassPtr, 100664547);
			ParseObjectCoder.NativeMethodInfoPtr_extractFromDictionary_Private_T_IDictionary_2_String_Object_String_Func_2_Object_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObjectCoder>.NativeClassPtr, 100664548);
		}

		// Token: 0x06000A73 RID: 2675 RVA: 0x00002409 File Offset: 0x00000609
		public ParseObjectCoder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06000A74 RID: 2676 RVA: 0x00036EDC File Offset: 0x000350DC
		// (set) Token: 0x06000A75 RID: 2677 RVA: 0x00036F07 File Offset: 0x00035107
		public unsafe static ParseObjectCoder field_Private_Static_ParseObjectCoder_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParseObjectCoder.NativeFieldInfoPtr_field_Private_Static_ParseObjectCoder_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseObjectCoder>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseObjectCoder.NativeFieldInfoPtr_field_Private_Static_ParseObjectCoder_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000717 RID: 1815
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_ParseObjectCoder_0;

		// Token: 0x04000718 RID: 1816
		private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Public_Static_get_ParseObjectCoder_0;

		// Token: 0x04000719 RID: 1817
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x0400071A RID: 1818
		private static readonly IntPtr NativeMethodInfoPtr_Decode_Public_IObjectState_IDictionary_2_String_Object_ParseDecoder_0;

		// Token: 0x0400071B RID: 1819
		private static readonly IntPtr NativeMethodInfoPtr_extractFromDictionary_Private_T_IDictionary_2_String_Object_String_Func_2_Object_T_0;

		// Token: 0x0200011E RID: 286
		[ObfuscatedName("Parse.Core.Internal.ParseObjectCoder/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique : Object
		{
			// Token: 0x06000A76 RID: 2678 RVA: 0x00036F1C File Offset: 0x0003511C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A77 RID: 2679 RVA: 0x00036F68 File Offset: 0x00035168
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1025259, XrefRangeEnd = 1025261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _Decode_b__5_0(Object obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique.NativeMethodInfoPtr__Decode_b__5_0_Internal_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06000A78 RID: 2680 RVA: 0x00036FCC File Offset: 0x000351CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1025261, XrefRangeEnd = 1025270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Nullable<DateTime> _Decode_b__5_1(Object obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique.NativeMethodInfoPtr__Decode_b__5_1_Internal_Nullable_1_DateTime_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new Nullable<DateTime>(intPtr);
				}
			}

			// Token: 0x06000A79 RID: 2681 RVA: 0x00037030 File Offset: 0x00035230
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1025270, XrefRangeEnd = 1025279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Nullable<DateTime> _Decode_b__5_2(Object obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique.NativeMethodInfoPtr__Decode_b__5_2_Internal_Nullable_1_DateTime_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new Nullable<DateTime>(intPtr);
				}
			}

			// Token: 0x06000A7A RID: 2682 RVA: 0x00037094 File Offset: 0x00035294
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1025279, XrefRangeEnd = 1025286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ParseACL _Decode_b__5_3(Object obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique.NativeMethodInfoPtr__Decode_b__5_3_Internal_ParseACL_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseACL>(intPtr3) : null;
				}
			}

			// Token: 0x06000A7B RID: 2683 RVA: 0x00037104 File Offset: 0x00035304
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique()
			{
				Il2CppClassPointerStore<ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseObjectCoder>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique>.NativeClassPtr);
				ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique>.NativeClassPtr, "<>9");
				ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique.NativeFieldInfoPtr___9__5_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique>.NativeClassPtr, "<>9__5_0");
				ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique.NativeFieldInfoPtr___9__5_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique>.NativeClassPtr, "<>9__5_1");
				ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique.NativeFieldInfoPtr___9__5_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique>.NativeClassPtr, "<>9__5_2");
				ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique.NativeFieldInfoPtr___9__5_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique>.NativeClassPtr, "<>9__5_3");
				ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique>.NativeClassPtr, 100664551);
				ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique.NativeMethodInfoPtr__Decode_b__5_0_Internal_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique>.NativeClassPtr, 100664552);
				ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique.NativeMethodInfoPtr__Decode_b__5_1_Internal_Nullable_1_DateTime_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique>.NativeClassPtr, 100664553);
				ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique.NativeMethodInfoPtr__Decode_b__5_2_Internal_Nullable_1_DateTime_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique>.NativeClassPtr, 100664554);
				ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique.NativeMethodInfoPtr__Decode_b__5_3_Internal_ParseACL_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique>.NativeClassPtr, 100664555);
			}

			// Token: 0x06000A7C RID: 2684 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002C3 RID: 707
			// (get) Token: 0x06000A7D RID: 2685 RVA: 0x000371F8 File Offset: 0x000353F8
			// (set) Token: 0x06000A7E RID: 2686 RVA: 0x00037223 File Offset: 0x00035423
			public unsafe static ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002C4 RID: 708
			// (get) Token: 0x06000A7F RID: 2687 RVA: 0x00037238 File Offset: 0x00035438
			// (set) Token: 0x06000A80 RID: 2688 RVA: 0x00037263 File Offset: 0x00035463
			public unsafe static Func<Object, string> __9__5_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique.NativeFieldInfoPtr___9__5_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Object, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique.NativeFieldInfoPtr___9__5_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002C5 RID: 709
			// (get) Token: 0x06000A81 RID: 2689 RVA: 0x00037278 File Offset: 0x00035478
			// (set) Token: 0x06000A82 RID: 2690 RVA: 0x000372A3 File Offset: 0x000354A3
			public unsafe static Func<Object, Nullable<DateTime>> __9__5_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique.NativeFieldInfoPtr___9__5_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Object, Nullable<DateTime>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique.NativeFieldInfoPtr___9__5_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002C6 RID: 710
			// (get) Token: 0x06000A83 RID: 2691 RVA: 0x000372B8 File Offset: 0x000354B8
			// (set) Token: 0x06000A84 RID: 2692 RVA: 0x000372E3 File Offset: 0x000354E3
			public unsafe static Func<Object, Nullable<DateTime>> __9__5_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique.NativeFieldInfoPtr___9__5_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Object, Nullable<DateTime>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique.NativeFieldInfoPtr___9__5_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002C7 RID: 711
			// (get) Token: 0x06000A85 RID: 2693 RVA: 0x000372F8 File Offset: 0x000354F8
			// (set) Token: 0x06000A86 RID: 2694 RVA: 0x00037323 File Offset: 0x00035523
			public unsafe static Func<Object, ParseACL> __9__5_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique.NativeFieldInfoPtr___9__5_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Object, ParseACL>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObjectCoder.ObjectCompilerGeneratedNPrivateSealedObFu2StObNuFu21DaUnique.NativeFieldInfoPtr___9__5_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400071C RID: 1820
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400071D RID: 1821
			private static readonly IntPtr NativeFieldInfoPtr___9__5_0;

			// Token: 0x0400071E RID: 1822
			private static readonly IntPtr NativeFieldInfoPtr___9__5_1;

			// Token: 0x0400071F RID: 1823
			private static readonly IntPtr NativeFieldInfoPtr___9__5_2;

			// Token: 0x04000720 RID: 1824
			private static readonly IntPtr NativeFieldInfoPtr___9__5_3;

			// Token: 0x04000721 RID: 1825
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000722 RID: 1826
			private static readonly IntPtr NativeMethodInfoPtr__Decode_b__5_0_Internal_String_Object_0;

			// Token: 0x04000723 RID: 1827
			private static readonly IntPtr NativeMethodInfoPtr__Decode_b__5_1_Internal_Nullable_1_DateTime_Object_0;

			// Token: 0x04000724 RID: 1828
			private static readonly IntPtr NativeMethodInfoPtr__Decode_b__5_2_Internal_Nullable_1_DateTime_Object_0;

			// Token: 0x04000725 RID: 1829
			private static readonly IntPtr NativeMethodInfoPtr__Decode_b__5_3_Internal_ParseACL_Object_0;
		}

		// Token: 0x0200011F RID: 287
		private sealed class MethodInfoStoreGeneric_extractFromDictionary_Private_T_IDictionary_2_String_Object_String_Func_2_Object_T_0<T>
		{
			// Token: 0x04000726 RID: 1830
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseObjectCoder.NativeMethodInfoPtr_extractFromDictionary_Private_T_IDictionary_2_String_Object_String_Func_2_Object_T_0, Il2CppClassPointerStore<ParseObjectCoder>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
