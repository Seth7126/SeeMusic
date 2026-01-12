using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Parse.Core.Internal
{
	// Token: 0x02000140 RID: 320
	public class ParseIncrementOperation : Object
	{
		// Token: 0x06000BDE RID: 3038 RVA: 0x0003DF74 File Offset: 0x0003C174
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseIncrementOperation(Object amount)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseIncrementOperation>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(amount);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.NativeMethodInfoPtr__ctor_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x0003DFD8 File Offset: 0x0003C1D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027584, XrefRangeEnd = 1027601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object Encode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.NativeMethodInfoPtr_Encode_Public_Virtual_Final_New_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000BE0 RID: 3040 RVA: 0x0003E030 File Offset: 0x0003C230
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1027624, RefRangeEnd = 1027625, XrefRangeStart = 1027601, XrefRangeEnd = 1027624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object Add(Object obj1, Object obj2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.NativeMethodInfoPtr_Add_Private_Static_Object_Object_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000BE1 RID: 3041 RVA: 0x0003E0A8 File Offset: 0x0003C2A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027625, XrefRangeEnd = 1027633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IParseFieldOperation MergeWithPrevious(IParseFieldOperation previous)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(previous);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.NativeMethodInfoPtr_MergeWithPrevious_Public_Virtual_Final_New_IParseFieldOperation_IParseFieldOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseFieldOperation>(intPtr3) : null;
			}
		}

		// Token: 0x06000BE2 RID: 3042 RVA: 0x0003E118 File Offset: 0x0003C318
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027633, XrefRangeEnd = 1027643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object Apply(Object oldValue, string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(oldValue);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.NativeMethodInfoPtr_Apply_Public_Virtual_Final_New_Object_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06000BE3 RID: 3043 RVA: 0x0003E1A0 File Offset: 0x0003C3A0
		public unsafe Object Amount
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.NativeMethodInfoPtr_get_Amount_Public_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000BE4 RID: 3044 RVA: 0x0003E1F8 File Offset: 0x0003C3F8
		// Note: this type is marked as 'beforefieldinit'.
		static ParseIncrementOperation()
		{
			Il2CppClassPointerStore<ParseIncrementOperation>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "ParseIncrementOperation");
			ParseIncrementOperation.NativeFieldInfoPtr_adders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseIncrementOperation>.NativeClassPtr, "adders");
			ParseIncrementOperation.NativeFieldInfoPtr_amount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseIncrementOperation>.NativeClassPtr, "amount");
			ParseIncrementOperation.NativeMethodInfoPtr__ctor_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation>.NativeClassPtr, 100664724);
			ParseIncrementOperation.NativeMethodInfoPtr_Encode_Public_Virtual_Final_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation>.NativeClassPtr, 100664725);
			ParseIncrementOperation.NativeMethodInfoPtr_Add_Private_Static_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation>.NativeClassPtr, 100664726);
			ParseIncrementOperation.NativeMethodInfoPtr_MergeWithPrevious_Public_Virtual_Final_New_IParseFieldOperation_IParseFieldOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation>.NativeClassPtr, 100664727);
			ParseIncrementOperation.NativeMethodInfoPtr_Apply_Public_Virtual_Final_New_Object_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation>.NativeClassPtr, 100664728);
			ParseIncrementOperation.NativeMethodInfoPtr_get_Amount_Public_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation>.NativeClassPtr, 100664729);
		}

		// Token: 0x06000BE5 RID: 3045 RVA: 0x00002409 File Offset: 0x00000609
		public ParseIncrementOperation(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06000BE6 RID: 3046 RVA: 0x0003E2C0 File Offset: 0x0003C4C0
		// (set) Token: 0x06000BE7 RID: 3047 RVA: 0x0003E2EB File Offset: 0x0003C4EB
		public unsafe static IDictionary<Tuple<Type, Type>, Func<Object, Object, Object>> adders
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParseIncrementOperation.NativeFieldInfoPtr_adders, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary<Tuple<Type, Type>, Func<Object, Object, Object>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseIncrementOperation.NativeFieldInfoPtr_adders, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06000BE8 RID: 3048 RVA: 0x0003E300 File Offset: 0x0003C500
		// (set) Token: 0x06000BE9 RID: 3049 RVA: 0x0003E334 File Offset: 0x0003C534
		public unsafe Object amount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseIncrementOperation.NativeFieldInfoPtr_amount);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseIncrementOperation.NativeFieldInfoPtr_amount), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000802 RID: 2050
		private static readonly IntPtr NativeFieldInfoPtr_adders;

		// Token: 0x04000803 RID: 2051
		private static readonly IntPtr NativeFieldInfoPtr_amount;

		// Token: 0x04000804 RID: 2052
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_0;

		// Token: 0x04000805 RID: 2053
		private static readonly IntPtr NativeMethodInfoPtr_Encode_Public_Virtual_Final_New_Object_0;

		// Token: 0x04000806 RID: 2054
		private static readonly IntPtr NativeMethodInfoPtr_Add_Private_Static_Object_Object_Object_0;

		// Token: 0x04000807 RID: 2055
		private static readonly IntPtr NativeMethodInfoPtr_MergeWithPrevious_Public_Virtual_Final_New_IParseFieldOperation_IParseFieldOperation_0;

		// Token: 0x04000808 RID: 2056
		private static readonly IntPtr NativeMethodInfoPtr_Apply_Public_Virtual_Final_New_Object_Object_String_0;

		// Token: 0x04000809 RID: 2057
		private static readonly IntPtr NativeMethodInfoPtr_get_Amount_Public_get_Object_0;

		// Token: 0x02000141 RID: 321
		[ObfuscatedName("Parse.Core.Internal.ParseIncrementOperation/<>c__DisplayClass1_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedFu3ObfuObObUnique : Object
		{
			// Token: 0x06000BEA RID: 3050 RVA: 0x0003E35C File Offset: 0x0003C55C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedFu3ObfuObObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedFu3ObfuObObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedFu3ObfuObObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000BEB RID: 3051 RVA: 0x0003E3A8 File Offset: 0x0003C5A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027041, XrefRangeEnd = 1027042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__63(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedFu3ObfuObObUnique.NativeMethodInfoPtr___cctor_b__63_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000BEC RID: 3052 RVA: 0x0003E430 File Offset: 0x0003C630
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedFu3ObfuObObUnique()
			{
				Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedFu3ObfuObObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseIncrementOperation>.NativeClassPtr, "<>c__DisplayClass1_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedFu3ObfuObObUnique>.NativeClassPtr);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedFu3ObfuObObUnique.NativeFieldInfoPtr_func = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedFu3ObfuObObUnique>.NativeClassPtr, "func");
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedFu3ObfuObObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedFu3ObfuObObUnique>.NativeClassPtr, 100664730);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedFu3ObfuObObUnique.NativeMethodInfoPtr___cctor_b__63_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedFu3ObfuObObUnique>.NativeClassPtr, 100664731);
			}

			// Token: 0x06000BED RID: 3053 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedFu3ObfuObObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700032C RID: 812
			// (get) Token: 0x06000BEE RID: 3054 RVA: 0x0003E498 File Offset: 0x0003C698
			// (set) Token: 0x06000BEF RID: 3055 RVA: 0x0003E4CC File Offset: 0x0003C6CC
			public unsafe Func<Object, Object, Object> func
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedFu3ObfuObObUnique.NativeFieldInfoPtr_func);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Object, Object, Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedFu3ObfuObObUnique.NativeFieldInfoPtr_func), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400080A RID: 2058
			private static readonly IntPtr NativeFieldInfoPtr_func;

			// Token: 0x0400080B RID: 2059
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400080C RID: 2060
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__63_Internal_Object_Object_Object_0;
		}

		// Token: 0x02000142 RID: 322
		[ObfuscatedName("Parse.Core.Internal.ParseIncrementOperation/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObUnique : Object
		{
			// Token: 0x06000BF0 RID: 3056 RVA: 0x0003E4F4 File Offset: 0x0003C6F4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000BF1 RID: 3057 RVA: 0x0003E540 File Offset: 0x0003C740
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027042, XrefRangeEnd = 1027050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_0(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_0_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000BF2 RID: 3058 RVA: 0x0003E5C8 File Offset: 0x0003C7C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027050, XrefRangeEnd = 1027059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_1(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_1_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000BF3 RID: 3059 RVA: 0x0003E650 File Offset: 0x0003C850
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027059, XrefRangeEnd = 1027067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_2(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_2_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000BF4 RID: 3060 RVA: 0x0003E6D8 File Offset: 0x0003C8D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027067, XrefRangeEnd = 1027075, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_3(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_3_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000BF5 RID: 3061 RVA: 0x0003E760 File Offset: 0x0003C960
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027075, XrefRangeEnd = 1027083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_4(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_4_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000BF6 RID: 3062 RVA: 0x0003E7E8 File Offset: 0x0003C9E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027083, XrefRangeEnd = 1027091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_5(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_5_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000BF7 RID: 3063 RVA: 0x0003E870 File Offset: 0x0003CA70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027091, XrefRangeEnd = 1027103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_6(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_6_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000BF8 RID: 3064 RVA: 0x0003E8F8 File Offset: 0x0003CAF8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027103, XrefRangeEnd = 1027111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_7(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_7_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000BF9 RID: 3065 RVA: 0x0003E980 File Offset: 0x0003CB80
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027111, XrefRangeEnd = 1027120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_8(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_8_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000BFA RID: 3066 RVA: 0x0003EA08 File Offset: 0x0003CC08
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027120, XrefRangeEnd = 1027129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_9(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_9_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000BFB RID: 3067 RVA: 0x0003EA90 File Offset: 0x0003CC90
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027129, XrefRangeEnd = 1027137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_10(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_10_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000BFC RID: 3068 RVA: 0x0003EB18 File Offset: 0x0003CD18
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027137, XrefRangeEnd = 1027145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_11(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_11_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000BFD RID: 3069 RVA: 0x0003EBA0 File Offset: 0x0003CDA0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027145, XrefRangeEnd = 1027153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_12(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_12_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000BFE RID: 3070 RVA: 0x0003EC28 File Offset: 0x0003CE28
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027153, XrefRangeEnd = 1027161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_13(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_13_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000BFF RID: 3071 RVA: 0x0003ECB0 File Offset: 0x0003CEB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027161, XrefRangeEnd = 1027169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_14(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_14_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C00 RID: 3072 RVA: 0x0003ED38 File Offset: 0x0003CF38
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027169, XrefRangeEnd = 1027177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_15(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_15_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C01 RID: 3073 RVA: 0x0003EDC0 File Offset: 0x0003CFC0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027177, XrefRangeEnd = 1027189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_16(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_16_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C02 RID: 3074 RVA: 0x0003EE48 File Offset: 0x0003D048
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027189, XrefRangeEnd = 1027197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_17(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_17_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C03 RID: 3075 RVA: 0x0003EED0 File Offset: 0x0003D0D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027197, XrefRangeEnd = 1027205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_18(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_18_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C04 RID: 3076 RVA: 0x0003EF58 File Offset: 0x0003D158
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027205, XrefRangeEnd = 1027213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_19(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_19_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C05 RID: 3077 RVA: 0x0003EFE0 File Offset: 0x0003D1E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027213, XrefRangeEnd = 1027221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_20(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_20_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C06 RID: 3078 RVA: 0x0003F068 File Offset: 0x0003D268
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027221, XrefRangeEnd = 1027229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_21(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_21_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C07 RID: 3079 RVA: 0x0003F0F0 File Offset: 0x0003D2F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027229, XrefRangeEnd = 1027241, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_22(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_22_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C08 RID: 3080 RVA: 0x0003F178 File Offset: 0x0003D378
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027241, XrefRangeEnd = 1027249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_23(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_23_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C09 RID: 3081 RVA: 0x0003F200 File Offset: 0x0003D400
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027249, XrefRangeEnd = 1027257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_24(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_24_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C0A RID: 3082 RVA: 0x0003F288 File Offset: 0x0003D488
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027257, XrefRangeEnd = 1027265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_25(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_25_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C0B RID: 3083 RVA: 0x0003F310 File Offset: 0x0003D510
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027265, XrefRangeEnd = 1027273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_26(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_26_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C0C RID: 3084 RVA: 0x0003F398 File Offset: 0x0003D598
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027273, XrefRangeEnd = 1027281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_27(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_27_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C0D RID: 3085 RVA: 0x0003F420 File Offset: 0x0003D620
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027281, XrefRangeEnd = 1027289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_28(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_28_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C0E RID: 3086 RVA: 0x0003F4A8 File Offset: 0x0003D6A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027289, XrefRangeEnd = 1027297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_29(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_29_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C0F RID: 3087 RVA: 0x0003F530 File Offset: 0x0003D730
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027297, XrefRangeEnd = 1027309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_30(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_30_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C10 RID: 3088 RVA: 0x0003F5B8 File Offset: 0x0003D7B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027309, XrefRangeEnd = 1027316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_31(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_31_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C11 RID: 3089 RVA: 0x0003F640 File Offset: 0x0003D840
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027316, XrefRangeEnd = 1027324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_32(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_32_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C12 RID: 3090 RVA: 0x0003F6C8 File Offset: 0x0003D8C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027324, XrefRangeEnd = 1027332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_33(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_33_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C13 RID: 3091 RVA: 0x0003F750 File Offset: 0x0003D950
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027332, XrefRangeEnd = 1027340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_34(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_34_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C14 RID: 3092 RVA: 0x0003F7D8 File Offset: 0x0003D9D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027340, XrefRangeEnd = 1027352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_35(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_35_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C15 RID: 3093 RVA: 0x0003F860 File Offset: 0x0003DA60
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027352, XrefRangeEnd = 1027359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_36(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_36_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C16 RID: 3094 RVA: 0x0003F8E8 File Offset: 0x0003DAE8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027359, XrefRangeEnd = 1027367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_37(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_37_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C17 RID: 3095 RVA: 0x0003F970 File Offset: 0x0003DB70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027367, XrefRangeEnd = 1027375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_38(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_38_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C18 RID: 3096 RVA: 0x0003F9F8 File Offset: 0x0003DBF8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027375, XrefRangeEnd = 1027383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_39(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_39_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C19 RID: 3097 RVA: 0x0003FA80 File Offset: 0x0003DC80
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027383, XrefRangeEnd = 1027391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_40(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_40_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C1A RID: 3098 RVA: 0x0003FB08 File Offset: 0x0003DD08
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027391, XrefRangeEnd = 1027403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_41(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_41_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C1B RID: 3099 RVA: 0x0003FB90 File Offset: 0x0003DD90
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027403, XrefRangeEnd = 1027410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_42(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_42_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C1C RID: 3100 RVA: 0x0003FC18 File Offset: 0x0003DE18
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027410, XrefRangeEnd = 1027418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_43(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_43_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C1D RID: 3101 RVA: 0x0003FCA0 File Offset: 0x0003DEA0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027418, XrefRangeEnd = 1027426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_44(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_44_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C1E RID: 3102 RVA: 0x0003FD28 File Offset: 0x0003DF28
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027426, XrefRangeEnd = 1027438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_45(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_45_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C1F RID: 3103 RVA: 0x0003FDB0 File Offset: 0x0003DFB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027438, XrefRangeEnd = 1027446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_46(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_46_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C20 RID: 3104 RVA: 0x0003FE38 File Offset: 0x0003E038
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027446, XrefRangeEnd = 1027455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_47(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_47_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C21 RID: 3105 RVA: 0x0003FEC0 File Offset: 0x0003E0C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027455, XrefRangeEnd = 1027463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_48(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_48_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C22 RID: 3106 RVA: 0x0003FF48 File Offset: 0x0003E148
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027463, XrefRangeEnd = 1027471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_49(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_49_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C23 RID: 3107 RVA: 0x0003FFD0 File Offset: 0x0003E1D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027471, XrefRangeEnd = 1027479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_50(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_50_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C24 RID: 3108 RVA: 0x00040058 File Offset: 0x0003E258
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027479, XrefRangeEnd = 1027487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_51(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_51_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C25 RID: 3109 RVA: 0x000400E0 File Offset: 0x0003E2E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027487, XrefRangeEnd = 1027495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_52(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_52_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C26 RID: 3110 RVA: 0x00040168 File Offset: 0x0003E368
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027495, XrefRangeEnd = 1027503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_53(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_53_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C27 RID: 3111 RVA: 0x000401F0 File Offset: 0x0003E3F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027503, XrefRangeEnd = 1027515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_54(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_54_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C28 RID: 3112 RVA: 0x00040278 File Offset: 0x0003E478
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027515, XrefRangeEnd = 1027522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_55(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_55_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C29 RID: 3113 RVA: 0x00040300 File Offset: 0x0003E500
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027522, XrefRangeEnd = 1027530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_56(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_56_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C2A RID: 3114 RVA: 0x00040388 File Offset: 0x0003E588
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027530, XrefRangeEnd = 1027537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_57(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_57_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C2B RID: 3115 RVA: 0x00040410 File Offset: 0x0003E610
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027537, XrefRangeEnd = 1027546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_58(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_58_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C2C RID: 3116 RVA: 0x00040498 File Offset: 0x0003E698
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027546, XrefRangeEnd = 1027555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_59(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_59_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C2D RID: 3117 RVA: 0x00040520 File Offset: 0x0003E720
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027555, XrefRangeEnd = 1027567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_60(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_60_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C2E RID: 3118 RVA: 0x000405A8 File Offset: 0x0003E7A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027567, XrefRangeEnd = 1027574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_61(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_61_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C2F RID: 3119 RVA: 0x00040630 File Offset: 0x0003E830
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027574, XrefRangeEnd = 1027584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object __cctor_b__1_62(Object left, Object right)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_62_Internal_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000C30 RID: 3120 RVA: 0x000406B8 File Offset: 0x0003E8B8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObUnique()
			{
				Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseIncrementOperation>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, "<>9");
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664733);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_0_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664734);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_1_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664735);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_2_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664736);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_3_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664737);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_4_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664738);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_5_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664739);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_6_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664740);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_7_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664741);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_8_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664742);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_9_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664743);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_10_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664744);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_11_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664745);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_12_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664746);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_13_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664747);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_14_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664748);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_15_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664749);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_16_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664750);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_17_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664751);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_18_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664752);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_19_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664753);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_20_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664754);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_21_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664755);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_22_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664756);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_23_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664757);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_24_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664758);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_25_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664759);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_26_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664760);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_27_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664761);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_28_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664762);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_29_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664763);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_30_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664764);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_31_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664765);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_32_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664766);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_33_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664767);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_34_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664768);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_35_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664769);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_36_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664770);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_37_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664771);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_38_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664772);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_39_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664773);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_40_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664774);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_41_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664775);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_42_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664776);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_43_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664777);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_44_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664778);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_45_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664779);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_46_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664780);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_47_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664781);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_48_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664782);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_49_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664783);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_50_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664784);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_51_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664785);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_52_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664786);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_53_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664787);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_54_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664788);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_55_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664789);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_56_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664790);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_57_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664791);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_58_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664792);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_59_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664793);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_60_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664794);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_61_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664795);
				ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_62_Internal_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664796);
			}

			// Token: 0x06000C31 RID: 3121 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700032D RID: 813
			// (get) Token: 0x06000C32 RID: 3122 RVA: 0x00040BF8 File Offset: 0x0003EDF8
			// (set) Token: 0x06000C33 RID: 3123 RVA: 0x00040C23 File Offset: 0x0003EE23
			public unsafe static ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseIncrementOperation.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400080D RID: 2061
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400080E RID: 2062
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400080F RID: 2063
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_0_Internal_Object_Object_Object_0;

			// Token: 0x04000810 RID: 2064
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_1_Internal_Object_Object_Object_0;

			// Token: 0x04000811 RID: 2065
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_2_Internal_Object_Object_Object_0;

			// Token: 0x04000812 RID: 2066
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_3_Internal_Object_Object_Object_0;

			// Token: 0x04000813 RID: 2067
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_4_Internal_Object_Object_Object_0;

			// Token: 0x04000814 RID: 2068
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_5_Internal_Object_Object_Object_0;

			// Token: 0x04000815 RID: 2069
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_6_Internal_Object_Object_Object_0;

			// Token: 0x04000816 RID: 2070
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_7_Internal_Object_Object_Object_0;

			// Token: 0x04000817 RID: 2071
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_8_Internal_Object_Object_Object_0;

			// Token: 0x04000818 RID: 2072
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_9_Internal_Object_Object_Object_0;

			// Token: 0x04000819 RID: 2073
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_10_Internal_Object_Object_Object_0;

			// Token: 0x0400081A RID: 2074
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_11_Internal_Object_Object_Object_0;

			// Token: 0x0400081B RID: 2075
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_12_Internal_Object_Object_Object_0;

			// Token: 0x0400081C RID: 2076
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_13_Internal_Object_Object_Object_0;

			// Token: 0x0400081D RID: 2077
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_14_Internal_Object_Object_Object_0;

			// Token: 0x0400081E RID: 2078
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_15_Internal_Object_Object_Object_0;

			// Token: 0x0400081F RID: 2079
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_16_Internal_Object_Object_Object_0;

			// Token: 0x04000820 RID: 2080
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_17_Internal_Object_Object_Object_0;

			// Token: 0x04000821 RID: 2081
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_18_Internal_Object_Object_Object_0;

			// Token: 0x04000822 RID: 2082
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_19_Internal_Object_Object_Object_0;

			// Token: 0x04000823 RID: 2083
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_20_Internal_Object_Object_Object_0;

			// Token: 0x04000824 RID: 2084
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_21_Internal_Object_Object_Object_0;

			// Token: 0x04000825 RID: 2085
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_22_Internal_Object_Object_Object_0;

			// Token: 0x04000826 RID: 2086
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_23_Internal_Object_Object_Object_0;

			// Token: 0x04000827 RID: 2087
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_24_Internal_Object_Object_Object_0;

			// Token: 0x04000828 RID: 2088
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_25_Internal_Object_Object_Object_0;

			// Token: 0x04000829 RID: 2089
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_26_Internal_Object_Object_Object_0;

			// Token: 0x0400082A RID: 2090
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_27_Internal_Object_Object_Object_0;

			// Token: 0x0400082B RID: 2091
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_28_Internal_Object_Object_Object_0;

			// Token: 0x0400082C RID: 2092
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_29_Internal_Object_Object_Object_0;

			// Token: 0x0400082D RID: 2093
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_30_Internal_Object_Object_Object_0;

			// Token: 0x0400082E RID: 2094
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_31_Internal_Object_Object_Object_0;

			// Token: 0x0400082F RID: 2095
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_32_Internal_Object_Object_Object_0;

			// Token: 0x04000830 RID: 2096
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_33_Internal_Object_Object_Object_0;

			// Token: 0x04000831 RID: 2097
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_34_Internal_Object_Object_Object_0;

			// Token: 0x04000832 RID: 2098
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_35_Internal_Object_Object_Object_0;

			// Token: 0x04000833 RID: 2099
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_36_Internal_Object_Object_Object_0;

			// Token: 0x04000834 RID: 2100
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_37_Internal_Object_Object_Object_0;

			// Token: 0x04000835 RID: 2101
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_38_Internal_Object_Object_Object_0;

			// Token: 0x04000836 RID: 2102
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_39_Internal_Object_Object_Object_0;

			// Token: 0x04000837 RID: 2103
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_40_Internal_Object_Object_Object_0;

			// Token: 0x04000838 RID: 2104
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_41_Internal_Object_Object_Object_0;

			// Token: 0x04000839 RID: 2105
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_42_Internal_Object_Object_Object_0;

			// Token: 0x0400083A RID: 2106
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_43_Internal_Object_Object_Object_0;

			// Token: 0x0400083B RID: 2107
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_44_Internal_Object_Object_Object_0;

			// Token: 0x0400083C RID: 2108
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_45_Internal_Object_Object_Object_0;

			// Token: 0x0400083D RID: 2109
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_46_Internal_Object_Object_Object_0;

			// Token: 0x0400083E RID: 2110
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_47_Internal_Object_Object_Object_0;

			// Token: 0x0400083F RID: 2111
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_48_Internal_Object_Object_Object_0;

			// Token: 0x04000840 RID: 2112
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_49_Internal_Object_Object_Object_0;

			// Token: 0x04000841 RID: 2113
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_50_Internal_Object_Object_Object_0;

			// Token: 0x04000842 RID: 2114
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_51_Internal_Object_Object_Object_0;

			// Token: 0x04000843 RID: 2115
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_52_Internal_Object_Object_Object_0;

			// Token: 0x04000844 RID: 2116
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_53_Internal_Object_Object_Object_0;

			// Token: 0x04000845 RID: 2117
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_54_Internal_Object_Object_Object_0;

			// Token: 0x04000846 RID: 2118
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_55_Internal_Object_Object_Object_0;

			// Token: 0x04000847 RID: 2119
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_56_Internal_Object_Object_Object_0;

			// Token: 0x04000848 RID: 2120
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_57_Internal_Object_Object_Object_0;

			// Token: 0x04000849 RID: 2121
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_58_Internal_Object_Object_Object_0;

			// Token: 0x0400084A RID: 2122
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_59_Internal_Object_Object_Object_0;

			// Token: 0x0400084B RID: 2123
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_60_Internal_Object_Object_Object_0;

			// Token: 0x0400084C RID: 2124
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_61_Internal_Object_Object_Object_0;

			// Token: 0x0400084D RID: 2125
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_62_Internal_Object_Object_Object_0;
		}
	}
}
