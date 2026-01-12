using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x020004EB RID: 1259
	[Serializable]
	[StructLayout(2)]
	public struct Hash128
	{
		// Token: 0x060017D1 RID: 6097 RVA: 0x00043CF8 File Offset: 0x00041EF8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 772668, RefRangeEnd = 772672, XrefRangeStart = 772668, XrefRangeEnd = 772668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Hash128(uint u32_0, uint u32_1, uint u32_2, uint u32_3)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref u32_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref u32_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref u32_2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref u32_3;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hash128.NativeMethodInfoPtr__ctor_Public_Void_UInt32_UInt32_UInt32_UInt32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017D2 RID: 6098 RVA: 0x00043D78 File Offset: 0x00041F78
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 212470, RefRangeEnd = 212473, XrefRangeStart = 212470, XrefRangeEnd = 212473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Hash128(ulong u64_0, ulong u64_1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref u64_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref u64_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hash128.NativeMethodInfoPtr__ctor_Public_Void_UInt64_UInt64_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017D3 RID: 6099 RVA: 0x00043DD0 File Offset: 0x00041FD0
		[CallerCount(0)]
		public unsafe int CompareTo(Hash128 rhs)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rhs;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hash128.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Hash128_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060017D4 RID: 6100 RVA: 0x00043E24 File Offset: 0x00042024
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 772672, XrefRangeEnd = 772674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hash128.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060017D5 RID: 6101 RVA: 0x00043E60 File Offset: 0x00042060
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 772674, XrefRangeEnd = 772676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Hash128ToStringImpl(Hash128 hash)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hash;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hash128.NativeMethodInfoPtr_Hash128ToStringImpl_Private_Static_String_Hash128_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060017D6 RID: 6102 RVA: 0x00043EB0 File Offset: 0x000420B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 772676, XrefRangeEnd = 772679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hash128.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060017D7 RID: 6103 RVA: 0x00043F08 File Offset: 0x00042108
		[CallerCount(0)]
		public unsafe bool Equals(Hash128 obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref obj;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hash128.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Hash128_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060017D8 RID: 6104 RVA: 0x00043F5C File Offset: 0x0004215C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 772679, XrefRangeEnd = 772681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hash128.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060017D9 RID: 6105 RVA: 0x00043FA0 File Offset: 0x000421A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 772681, XrefRangeEnd = 772684, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hash128.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060017DA RID: 6106 RVA: 0x00043FF8 File Offset: 0x000421F8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 772684, RefRangeEnd = 772686, XrefRangeStart = 772684, XrefRangeEnd = 772684, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(Hash128 hash1, Hash128 hash2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hash1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hash2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hash128.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Hash128_Hash128_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060017DB RID: 6107 RVA: 0x00044060 File Offset: 0x00042260
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 772686, RefRangeEnd = 772689, XrefRangeStart = 772686, XrefRangeEnd = 772686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator <(Hash128 x, Hash128 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hash128.NativeMethodInfoPtr_op_LessThan_Public_Static_Boolean_Hash128_Hash128_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060017DC RID: 6108 RVA: 0x000440C8 File Offset: 0x000422C8
		[CallerCount(0)]
		public unsafe static bool operator >(Hash128 x, Hash128 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hash128.NativeMethodInfoPtr_op_GreaterThan_Public_Static_Boolean_Hash128_Hash128_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060017DD RID: 6109 RVA: 0x00044130 File Offset: 0x00042330
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 772689, XrefRangeEnd = 772691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Hash128ToStringImpl_Injected(ref Hash128 hash)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &hash;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hash128.NativeMethodInfoPtr_Hash128ToStringImpl_Injected_Private_Static_String_byref_Hash128_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060017DE RID: 6110 RVA: 0x00044180 File Offset: 0x00042380
		// Note: this type is marked as 'beforefieldinit'.
		static Hash128()
		{
			Il2CppClassPointerStore<Hash128>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "Hash128");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Hash128>.NativeClassPtr);
			Hash128.NativeFieldInfoPtr_u64_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hash128>.NativeClassPtr, "u64_0");
			Hash128.NativeFieldInfoPtr_u64_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hash128>.NativeClassPtr, "u64_1");
			Hash128.NativeFieldInfoPtr_kConst = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hash128>.NativeClassPtr, "kConst");
			Hash128.NativeMethodInfoPtr__ctor_Public_Void_UInt32_UInt32_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hash128>.NativeClassPtr, 100664763);
			Hash128.NativeMethodInfoPtr__ctor_Public_Void_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hash128>.NativeClassPtr, 100664764);
			Hash128.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Hash128_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hash128>.NativeClassPtr, 100664765);
			Hash128.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hash128>.NativeClassPtr, 100664766);
			Hash128.NativeMethodInfoPtr_Hash128ToStringImpl_Private_Static_String_Hash128_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hash128>.NativeClassPtr, 100664767);
			Hash128.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hash128>.NativeClassPtr, 100664768);
			Hash128.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Hash128_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hash128>.NativeClassPtr, 100664769);
			Hash128.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hash128>.NativeClassPtr, 100664770);
			Hash128.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hash128>.NativeClassPtr, 100664771);
			Hash128.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Hash128_Hash128_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hash128>.NativeClassPtr, 100664772);
			Hash128.NativeMethodInfoPtr_op_LessThan_Public_Static_Boolean_Hash128_Hash128_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hash128>.NativeClassPtr, 100664773);
			Hash128.NativeMethodInfoPtr_op_GreaterThan_Public_Static_Boolean_Hash128_Hash128_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hash128>.NativeClassPtr, 100664774);
			Hash128.NativeMethodInfoPtr_Hash128ToStringImpl_Injected_Private_Static_String_byref_Hash128_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hash128>.NativeClassPtr, 100664775);
			Hash128.ComputeFromStringDelegateField = IL2CPP.ResolveICall<Hash128.ComputeFromStringDelegate>("UnityEngine.Hash128::ComputeFromString");
			Hash128.ComputeFromPtrDelegateField = IL2CPP.ResolveICall<Hash128.ComputeFromPtrDelegate>("UnityEngine.Hash128::ComputeFromPtr");
			Hash128.ComputeFromArrayDelegateField = IL2CPP.ResolveICall<Hash128.ComputeFromArrayDelegate>("UnityEngine.Hash128::ComputeFromArray");
			Hash128.Parse_InjectedDelegateField = IL2CPP.ResolveICall<Hash128.Parse_InjectedDelegate>("UnityEngine.Hash128::Parse_Injected");
		}

		// Token: 0x060017DF RID: 6111 RVA: 0x0004432C File Offset: 0x0004252C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Hash128>.NativeClassPtr, ref this));
		}

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x060017E0 RID: 6112 RVA: 0x00044340 File Offset: 0x00042540
		// (set) Token: 0x060017E1 RID: 6113 RVA: 0x0004435E File Offset: 0x0004255E
		public unsafe static ulong kConst
		{
			get
			{
				ulong num;
				IL2CPP.il2cpp_field_static_get_value(Hash128.NativeFieldInfoPtr_kConst, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Hash128.NativeFieldInfoPtr_kConst, (void*)(&value));
			}
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x060017E2 RID: 6114 RVA: 0x0004436E File Offset: 0x0004256E
		public bool isValid
		{
			get
			{
				return this.u64_0 != 0UL || this.u64_1 > 0UL;
			}
		}

		// Token: 0x060017E3 RID: 6115 RVA: 0x00044388 File Offset: 0x00042588
		public static Hash128 Parse(string hashString)
		{
			Hash128 hash;
			Hash128.Parse_Injected(hashString, out hash);
			return hash;
		}

		// Token: 0x060017E4 RID: 6116 RVA: 0x0004439E File Offset: 0x0004259E
		public static void ComputeFromString(string data, ref Hash128 hash)
		{
			Hash128.ComputeFromStringDelegateField(IL2CPP.ManagedStringToIl2Cpp(data), ref hash);
		}

		// Token: 0x060017E5 RID: 6117 RVA: 0x000443B7 File Offset: 0x000425B7
		public static void ComputeFromPtr(IntPtr data, int start, int count, int elemSize, ref Hash128 hash)
		{
			Hash128.ComputeFromPtrDelegateField(data, start, count, elemSize, ref hash);
		}

		// Token: 0x060017E6 RID: 6118 RVA: 0x000443D7 File Offset: 0x000425D7
		public static void ComputeFromArray(Array data, int start, int count, int elemSize, ref Hash128 hash)
		{
			Hash128.ComputeFromArrayDelegateField(IL2CPP.Il2CppObjectBaseToPtr(data), start, count, elemSize, ref hash);
		}

		// Token: 0x060017E7 RID: 6119 RVA: 0x000443FC File Offset: 0x000425FC
		public static Hash128 Compute(string data)
		{
			Hash128 hash = default(Hash128);
			Hash128.ComputeFromString(data, ref hash);
			return hash;
		}

		// Token: 0x060017E8 RID: 6120 RVA: 0x00044420 File Offset: 0x00042620
		public static Hash128 Compute(int val)
		{
			Hash128 hash = default(Hash128);
			hash.Append(val);
			return hash;
		}

		// Token: 0x060017E9 RID: 6121 RVA: 0x00044444 File Offset: 0x00042644
		public static Hash128 Compute(float val)
		{
			Hash128 hash = default(Hash128);
			hash.Append(val);
			return hash;
		}

		// Token: 0x060017EA RID: 6122 RVA: 0x00044468 File Offset: 0x00042668
		public unsafe static Hash128 Compute(void* data, ulong size)
		{
			Hash128 hash = default(Hash128);
			Hash128.ComputeFromPtr(new IntPtr(data), 0, (int)size, 1, ref hash);
			return hash;
		}

		// Token: 0x060017EB RID: 6123 RVA: 0x00044495 File Offset: 0x00042695
		public void Append(string data)
		{
			Hash128.ComputeFromString(data, ref this);
		}

		// Token: 0x060017EC RID: 6124 RVA: 0x000444A0 File Offset: 0x000426A0
		public void Append(int val)
		{
			this.ShortHash4((uint)val);
		}

		// Token: 0x060017ED RID: 6125 RVA: 0x000444AB File Offset: 0x000426AB
		public unsafe void Append(float val)
		{
			this.ShortHash4(*(uint*)(&val));
		}

		// Token: 0x060017EE RID: 6126 RVA: 0x000444B9 File Offset: 0x000426B9
		public unsafe void Append(void* data, ulong size)
		{
			Hash128.ComputeFromPtr(new IntPtr(data), 0, (int)size, 1, ref this);
		}

		// Token: 0x060017EF RID: 6127 RVA: 0x000444D0 File Offset: 0x000426D0
		public static bool operator !=(Hash128 hash1, Hash128 hash2)
		{
			return !(hash1 == hash2);
		}

		// Token: 0x060017F0 RID: 6128 RVA: 0x000444EC File Offset: 0x000426EC
		public void ShortHash4(uint data)
		{
			ulong num = this.u64_0;
			ulong num2 = this.u64_1;
			ulong num3 = 16045690984833335023UL;
			ulong num4 = 16045690984833335023UL;
			num4 += 288230376151711744UL;
			num3 += (ulong)data;
			Hash128.ShortEnd(ref num, ref num2, ref num3, ref num4);
			this.u64_0 = num;
			this.u64_1 = num2;
		}

		// Token: 0x060017F1 RID: 6129 RVA: 0x0004454C File Offset: 0x0004274C
		public static void ShortEnd(ref ulong h0, ref ulong h1, ref ulong h2, ref ulong h3)
		{
			h3 ^= h2;
			Hash128.Rot64(ref h2, 15);
			h3 += h2;
			h0 ^= h3;
			Hash128.Rot64(ref h3, 52);
			h0 += h3;
			h1 ^= h0;
			Hash128.Rot64(ref h0, 26);
			h1 += h0;
			h2 ^= h1;
			Hash128.Rot64(ref h1, 51);
			h2 += h1;
			h3 ^= h2;
			Hash128.Rot64(ref h2, 28);
			h3 += h2;
			h0 ^= h3;
			Hash128.Rot64(ref h3, 9);
			h0 += h3;
			h1 ^= h0;
			Hash128.Rot64(ref h0, 47);
			h1 += h0;
			h2 ^= h1;
			Hash128.Rot64(ref h1, 54);
			h2 += h1;
			h3 ^= h2;
			Hash128.Rot64(ref h2, 32);
			h3 += h2;
			h0 ^= h3;
			Hash128.Rot64(ref h3, 25);
			h0 += h3;
			h1 ^= h0;
			Hash128.Rot64(ref h0, 63);
			h1 += h0;
		}

		// Token: 0x060017F2 RID: 6130 RVA: 0x00044657 File Offset: 0x00042857
		public static void Rot64(ref ulong x, int k)
		{
			x = (x << k) | (x >> 64 - k);
		}

		// Token: 0x060017F3 RID: 6131 RVA: 0x0004466E File Offset: 0x0004286E
		public static void Parse_Injected(string hashString, out Hash128 ret)
		{
			Hash128.Parse_InjectedDelegateField(IL2CPP.ManagedStringToIl2Cpp(hashString), out ret);
		}

		// Token: 0x04000D42 RID: 3394
		private static readonly IntPtr NativeFieldInfoPtr_u64_0;

		// Token: 0x04000D43 RID: 3395
		private static readonly IntPtr NativeFieldInfoPtr_u64_1;

		// Token: 0x04000D44 RID: 3396
		private static readonly IntPtr NativeFieldInfoPtr_kConst;

		// Token: 0x04000D45 RID: 3397
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_UInt32_UInt32_UInt32_UInt32_0;

		// Token: 0x04000D46 RID: 3398
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_UInt64_UInt64_0;

		// Token: 0x04000D47 RID: 3399
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Hash128_0;

		// Token: 0x04000D48 RID: 3400
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000D49 RID: 3401
		private static readonly IntPtr NativeMethodInfoPtr_Hash128ToStringImpl_Private_Static_String_Hash128_0;

		// Token: 0x04000D4A RID: 3402
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000D4B RID: 3403
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Hash128_0;

		// Token: 0x04000D4C RID: 3404
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000D4D RID: 3405
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0;

		// Token: 0x04000D4E RID: 3406
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Hash128_Hash128_0;

		// Token: 0x04000D4F RID: 3407
		private static readonly IntPtr NativeMethodInfoPtr_op_LessThan_Public_Static_Boolean_Hash128_Hash128_0;

		// Token: 0x04000D50 RID: 3408
		private static readonly IntPtr NativeMethodInfoPtr_op_GreaterThan_Public_Static_Boolean_Hash128_Hash128_0;

		// Token: 0x04000D51 RID: 3409
		private static readonly IntPtr NativeMethodInfoPtr_Hash128ToStringImpl_Injected_Private_Static_String_byref_Hash128_0;

		// Token: 0x04000D52 RID: 3410
		[FieldOffset(0)]
		public ulong u64_0;

		// Token: 0x04000D53 RID: 3411
		[FieldOffset(8)]
		public ulong u64_1;

		// Token: 0x04000D54 RID: 3412
		private static readonly Hash128.ComputeFromStringDelegate ComputeFromStringDelegateField;

		// Token: 0x04000D55 RID: 3413
		private static readonly Hash128.ComputeFromPtrDelegate ComputeFromPtrDelegateField;

		// Token: 0x04000D56 RID: 3414
		private static readonly Hash128.ComputeFromArrayDelegate ComputeFromArrayDelegateField;

		// Token: 0x04000D57 RID: 3415
		private static readonly Hash128.Parse_InjectedDelegate Parse_InjectedDelegateField;

		// Token: 0x020004EC RID: 1260
		// (Invoke) Token: 0x060017F5 RID: 6133
		private delegate void ComputeFromStringDelegate(IntPtr data, IntPtr hash);

		// Token: 0x020004ED RID: 1261
		// (Invoke) Token: 0x060017F7 RID: 6135
		private delegate void ComputeFromPtrDelegate(IntPtr data, int start, int count, int elemSize, IntPtr hash);

		// Token: 0x020004EE RID: 1262
		// (Invoke) Token: 0x060017F9 RID: 6137
		private delegate void ComputeFromArrayDelegate(IntPtr data, int start, int count, int elemSize, IntPtr hash);

		// Token: 0x020004EF RID: 1263
		// (Invoke) Token: 0x060017FB RID: 6139
		private delegate void Parse_InjectedDelegate(IntPtr hashString, [Out] IntPtr ret);
	}
}
