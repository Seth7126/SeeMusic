using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x020004F2 RID: 1266
	public static class SpookyHash : Object
	{
		// Token: 0x06001806 RID: 6150 RVA: 0x0004487C File Offset: 0x00042A7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 772704, XrefRangeEnd = 772711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool AttemptDetectAllowUnalignedRead()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpookyHash.NativeMethodInfoPtr_AttemptDetectAllowUnalignedRead_Private_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001807 RID: 6151 RVA: 0x000448C0 File Offset: 0x00042AC0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 772744, RefRangeEnd = 772747, XrefRangeStart = 772711, XrefRangeEnd = 772744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Hash(void* message, ulong length, ulong* hash1, ulong* hash2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(message);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(hash1);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(hash2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpookyHash.NativeMethodInfoPtr_Hash_Public_Static_Void_ptr_Void_UInt64_ptr_UInt64_ptr_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001808 RID: 6152 RVA: 0x00044950 File Offset: 0x00042B50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 772747, XrefRangeEnd = 772753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void End(ulong* data, ref ulong h0, ref ulong h1, ref ulong h2, ref ulong h3, ref ulong h4, ref ulong h5, ref ulong h6, ref ulong h7, ref ulong h8, ref ulong h9, ref ulong h10, ref ulong h11)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)13) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &h0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &h1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &h2;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &h3;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &h4;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &h5;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &h6;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &h7;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &h8;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &h9;
			ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &h10;
			ptr[checked(unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &h11;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpookyHash.NativeMethodInfoPtr_End_Private_Static_Void_ptr_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001809 RID: 6153 RVA: 0x00044A90 File Offset: 0x00042C90
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 772756, RefRangeEnd = 772762, XrefRangeStart = 772753, XrefRangeEnd = 772756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EndPartial(ref ulong h0, ref ulong h1, ref ulong h2, ref ulong h3, ref ulong h4, ref ulong h5, ref ulong h6, ref ulong h7, ref ulong h8, ref ulong h9, ref ulong h10, ref ulong h11)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &h0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &h1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &h2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &h3;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &h4;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &h5;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &h6;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &h7;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &h8;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &h9;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &h10;
			ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &h11;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpookyHash.NativeMethodInfoPtr_EndPartial_Private_Static_Void_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600180A RID: 6154 RVA: 0x00044BB8 File Offset: 0x00042DB8
		[CallerCount(0)]
		public unsafe static void Rot64(ref ulong x, int k)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpookyHash.NativeMethodInfoPtr_Rot64_Private_Static_Void_byref_UInt64_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600180B RID: 6155 RVA: 0x00044C14 File Offset: 0x00042E14
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 772783, RefRangeEnd = 772784, XrefRangeStart = 772762, XrefRangeEnd = 772783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Short(void* message, ulong length, ulong* hash1, ulong* hash2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(message);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(hash1);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(hash2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpookyHash.NativeMethodInfoPtr_Short_Private_Static_Void_ptr_Void_UInt64_ptr_UInt64_ptr_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600180C RID: 6156 RVA: 0x00044CA4 File Offset: 0x00042EA4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 772787, RefRangeEnd = 772789, XrefRangeStart = 772784, XrefRangeEnd = 772787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ShortMix(ref ulong h0, ref ulong h1, ref ulong h2, ref ulong h3)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &h0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &h1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &h2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &h3;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpookyHash.NativeMethodInfoPtr_ShortMix_Private_Static_Void_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600180D RID: 6157 RVA: 0x00044D28 File Offset: 0x00042F28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 772792, RefRangeEnd = 772793, XrefRangeStart = 772789, XrefRangeEnd = 772792, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ShortEnd(ref ulong h0, ref ulong h1, ref ulong h2, ref ulong h3)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &h0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &h1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &h2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &h3;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpookyHash.NativeMethodInfoPtr_ShortEnd_Private_Static_Void_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600180E RID: 6158 RVA: 0x00044DAC File Offset: 0x00042FAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 772793, XrefRangeEnd = 772796, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Mix(ulong* data, ref ulong s0, ref ulong s1, ref ulong s2, ref ulong s3, ref ulong s4, ref ulong s5, ref ulong s6, ref ulong s7, ref ulong s8, ref ulong s9, ref ulong s10, ref ulong s11)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)13) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &s0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &s1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &s2;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &s3;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &s4;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &s5;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &s6;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &s7;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &s8;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &s9;
			ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &s10;
			ptr[checked(unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &s11;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpookyHash.NativeMethodInfoPtr_Mix_Private_Static_Void_ptr_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600180F RID: 6159 RVA: 0x00044EEC File Offset: 0x000430EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 772796, RefRangeEnd = 772797, XrefRangeStart = 772796, XrefRangeEnd = 772796, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void memset(void* dst, int value, ulong numberOfBytes)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dst);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numberOfBytes;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpookyHash.NativeMethodInfoPtr_memset_Private_Static_Void_ptr_Void_Int32_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001810 RID: 6160 RVA: 0x00044F5C File Offset: 0x0004315C
		// Note: this type is marked as 'beforefieldinit'.
		static SpookyHash()
		{
			Il2CppClassPointerStore<SpookyHash>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "SpookyHash");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SpookyHash>.NativeClassPtr);
			SpookyHash.NativeFieldInfoPtr_AllowUnalignedRead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpookyHash>.NativeClassPtr, "AllowUnalignedRead");
			SpookyHash.NativeMethodInfoPtr_AttemptDetectAllowUnalignedRead_Private_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpookyHash>.NativeClassPtr, 100664779);
			SpookyHash.NativeMethodInfoPtr_Hash_Public_Static_Void_ptr_Void_UInt64_ptr_UInt64_ptr_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpookyHash>.NativeClassPtr, 100664780);
			SpookyHash.NativeMethodInfoPtr_End_Private_Static_Void_ptr_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpookyHash>.NativeClassPtr, 100664781);
			SpookyHash.NativeMethodInfoPtr_EndPartial_Private_Static_Void_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpookyHash>.NativeClassPtr, 100664782);
			SpookyHash.NativeMethodInfoPtr_Rot64_Private_Static_Void_byref_UInt64_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpookyHash>.NativeClassPtr, 100664783);
			SpookyHash.NativeMethodInfoPtr_Short_Private_Static_Void_ptr_Void_UInt64_ptr_UInt64_ptr_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpookyHash>.NativeClassPtr, 100664784);
			SpookyHash.NativeMethodInfoPtr_ShortMix_Private_Static_Void_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpookyHash>.NativeClassPtr, 100664785);
			SpookyHash.NativeMethodInfoPtr_ShortEnd_Private_Static_Void_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpookyHash>.NativeClassPtr, 100664786);
			SpookyHash.NativeMethodInfoPtr_Mix_Private_Static_Void_ptr_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpookyHash>.NativeClassPtr, 100664787);
			SpookyHash.NativeMethodInfoPtr_memset_Private_Static_Void_ptr_Void_Int32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpookyHash>.NativeClassPtr, 100664788);
		}

		// Token: 0x06001811 RID: 6161 RVA: 0x000039F2 File Offset: 0x00001BF2
		public SpookyHash(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06001812 RID: 6162 RVA: 0x00045068 File Offset: 0x00043268
		// (set) Token: 0x06001813 RID: 6163 RVA: 0x00045086 File Offset: 0x00043286
		public unsafe static bool AllowUnalignedRead
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(SpookyHash.NativeFieldInfoPtr_AllowUnalignedRead, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SpookyHash.NativeFieldInfoPtr_AllowUnalignedRead, (void*)(&value));
			}
		}

		// Token: 0x04000D5B RID: 3419
		private static readonly IntPtr NativeFieldInfoPtr_AllowUnalignedRead;

		// Token: 0x04000D5C RID: 3420
		private static readonly IntPtr NativeMethodInfoPtr_AttemptDetectAllowUnalignedRead_Private_Static_Boolean_0;

		// Token: 0x04000D5D RID: 3421
		private static readonly IntPtr NativeMethodInfoPtr_Hash_Public_Static_Void_ptr_Void_UInt64_ptr_UInt64_ptr_UInt64_0;

		// Token: 0x04000D5E RID: 3422
		private static readonly IntPtr NativeMethodInfoPtr_End_Private_Static_Void_ptr_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_0;

		// Token: 0x04000D5F RID: 3423
		private static readonly IntPtr NativeMethodInfoPtr_EndPartial_Private_Static_Void_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_0;

		// Token: 0x04000D60 RID: 3424
		private static readonly IntPtr NativeMethodInfoPtr_Rot64_Private_Static_Void_byref_UInt64_Int32_0;

		// Token: 0x04000D61 RID: 3425
		private static readonly IntPtr NativeMethodInfoPtr_Short_Private_Static_Void_ptr_Void_UInt64_ptr_UInt64_ptr_UInt64_0;

		// Token: 0x04000D62 RID: 3426
		private static readonly IntPtr NativeMethodInfoPtr_ShortMix_Private_Static_Void_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_0;

		// Token: 0x04000D63 RID: 3427
		private static readonly IntPtr NativeMethodInfoPtr_ShortEnd_Private_Static_Void_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_0;

		// Token: 0x04000D64 RID: 3428
		private static readonly IntPtr NativeMethodInfoPtr_Mix_Private_Static_Void_ptr_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_byref_UInt64_0;

		// Token: 0x04000D65 RID: 3429
		private static readonly IntPtr NativeMethodInfoPtr_memset_Private_Static_Void_ptr_Void_Int32_UInt64_0;

		// Token: 0x020004F3 RID: 1267
		[StructLayout(2)]
		public struct U
		{
			// Token: 0x06001814 RID: 6164 RVA: 0x00045098 File Offset: 0x00043298
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 492490, RefRangeEnd = 492497, XrefRangeStart = 492490, XrefRangeEnd = 492497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe U(ushort* p8)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(p8);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpookyHash.U.NativeMethodInfoPtr__ctor_Public_Void_ptr_UInt16_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001815 RID: 6165 RVA: 0x000450E4 File Offset: 0x000432E4
			// Note: this type is marked as 'beforefieldinit'.
			static U()
			{
				Il2CppClassPointerStore<SpookyHash.U>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SpookyHash>.NativeClassPtr, "U");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SpookyHash.U>.NativeClassPtr);
				SpookyHash.U.NativeFieldInfoPtr_p8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpookyHash.U>.NativeClassPtr, "p8");
				SpookyHash.U.NativeFieldInfoPtr_p32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpookyHash.U>.NativeClassPtr, "p32");
				SpookyHash.U.NativeFieldInfoPtr_p64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpookyHash.U>.NativeClassPtr, "p64");
				SpookyHash.U.NativeFieldInfoPtr_i = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpookyHash.U>.NativeClassPtr, "i");
				SpookyHash.U.NativeMethodInfoPtr__ctor_Public_Void_ptr_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpookyHash.U>.NativeClassPtr, 100664790);
			}

			// Token: 0x06001816 RID: 6166 RVA: 0x00045173 File Offset: 0x00043373
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<SpookyHash.U>.NativeClassPtr, ref this));
			}

			// Token: 0x04000D66 RID: 3430
			private static readonly IntPtr NativeFieldInfoPtr_p8;

			// Token: 0x04000D67 RID: 3431
			private static readonly IntPtr NativeFieldInfoPtr_p32;

			// Token: 0x04000D68 RID: 3432
			private static readonly IntPtr NativeFieldInfoPtr_p64;

			// Token: 0x04000D69 RID: 3433
			private static readonly IntPtr NativeFieldInfoPtr_i;

			// Token: 0x04000D6A RID: 3434
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ptr_UInt16_0;

			// Token: 0x04000D6B RID: 3435
			[FieldOffset(0)]
			public IntPtr p8;

			// Token: 0x04000D6C RID: 3436
			[FieldOffset(0)]
			public IntPtr p32;

			// Token: 0x04000D6D RID: 3437
			[FieldOffset(0)]
			public IntPtr p64;

			// Token: 0x04000D6E RID: 3438
			[FieldOffset(0)]
			public ulong i;
		}
	}
}
