using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Il2CppSystem.Numerics
{
	// Token: 0x0200000C RID: 12
	public static class NumericsHelpers : Object
	{
		// Token: 0x060000BE RID: 190 RVA: 0x00006FC8 File Offset: 0x000051C8
		[CallerCount(0)]
		public unsafe static void GetDoubleParts(double dbl, out int sign, out int exp, out ulong man, out bool fFinite)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dbl;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &sign;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &exp;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &man;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &fFinite;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumericsHelpers.NativeMethodInfoPtr_GetDoubleParts_Public_Static_Void_Double_byref_Int32_byref_Int32_byref_UInt64_byref_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00007060 File Offset: 0x00005260
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1152905, RefRangeEnd = 1152907, XrefRangeStart = 1152899, XrefRangeEnd = 1152905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double GetDoubleFromParts(int sign, int exp, ulong man)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sign;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref exp;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref man;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumericsHelpers.NativeMethodInfoPtr_GetDoubleFromParts_Public_Static_Double_Int32_Int32_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x000070DC File Offset: 0x000052DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1152909, RefRangeEnd = 1152910, XrefRangeStart = 1152907, XrefRangeEnd = 1152909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DangerousMakeTwosComplement(Il2CppStructArray<uint> d)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(d);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumericsHelpers.NativeMethodInfoPtr_DangerousMakeTwosComplement_Public_Static_Void_Il2CppStructArray_1_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00007128 File Offset: 0x00005328
		[CallerCount(0)]
		public unsafe static ulong MakeUlong(uint uHi, uint uLo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref uHi;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref uLo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumericsHelpers.NativeMethodInfoPtr_MakeUlong_Public_Static_UInt64_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00007190 File Offset: 0x00005390
		[CallerCount(0)]
		public unsafe static uint Abs(int a)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumericsHelpers.NativeMethodInfoPtr_Abs_Public_Static_UInt32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x000071E4 File Offset: 0x000053E4
		[CallerCount(0)]
		public unsafe static uint CombineHash(uint u1, uint u2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref u1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref u2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumericsHelpers.NativeMethodInfoPtr_CombineHash_Public_Static_UInt32_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x0000724C File Offset: 0x0000544C
		[CallerCount(0)]
		public unsafe static int CombineHash(int n1, int n2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref n1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref n2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumericsHelpers.NativeMethodInfoPtr_CombineHash_Public_Static_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x000072B4 File Offset: 0x000054B4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1152535, RefRangeEnd = 1152538, XrefRangeStart = 1152535, XrefRangeEnd = 1152538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CbitHighZero(uint u)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref u;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumericsHelpers.NativeMethodInfoPtr_CbitHighZero_Public_Static_Int32_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00007308 File Offset: 0x00005508
		[CallerCount(0)]
		public unsafe static int CbitHighZero(ulong uu)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref uu;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumericsHelpers.NativeMethodInfoPtr_CbitHighZero_Public_Static_Int32_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x0000735C File Offset: 0x0000555C
		// Note: this type is marked as 'beforefieldinit'.
		static NumericsHelpers()
		{
			Il2CppClassPointerStore<NumericsHelpers>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Numerics.dll", "System.Numerics", "NumericsHelpers");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NumericsHelpers>.NativeClassPtr);
			NumericsHelpers.NativeMethodInfoPtr_GetDoubleParts_Public_Static_Void_Double_byref_Int32_byref_Int32_byref_UInt64_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumericsHelpers>.NativeClassPtr, 100663438);
			NumericsHelpers.NativeMethodInfoPtr_GetDoubleFromParts_Public_Static_Double_Int32_Int32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumericsHelpers>.NativeClassPtr, 100663439);
			NumericsHelpers.NativeMethodInfoPtr_DangerousMakeTwosComplement_Public_Static_Void_Il2CppStructArray_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumericsHelpers>.NativeClassPtr, 100663440);
			NumericsHelpers.NativeMethodInfoPtr_MakeUlong_Public_Static_UInt64_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumericsHelpers>.NativeClassPtr, 100663441);
			NumericsHelpers.NativeMethodInfoPtr_Abs_Public_Static_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumericsHelpers>.NativeClassPtr, 100663442);
			NumericsHelpers.NativeMethodInfoPtr_CombineHash_Public_Static_UInt32_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumericsHelpers>.NativeClassPtr, 100663443);
			NumericsHelpers.NativeMethodInfoPtr_CombineHash_Public_Static_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumericsHelpers>.NativeClassPtr, 100663444);
			NumericsHelpers.NativeMethodInfoPtr_CbitHighZero_Public_Static_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumericsHelpers>.NativeClassPtr, 100663445);
			NumericsHelpers.NativeMethodInfoPtr_CbitHighZero_Public_Static_Int32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumericsHelpers>.NativeClassPtr, 100663446);
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x000020F4 File Offset: 0x000002F4
		public NumericsHelpers(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040000B5 RID: 181
		private static readonly IntPtr NativeMethodInfoPtr_GetDoubleParts_Public_Static_Void_Double_byref_Int32_byref_Int32_byref_UInt64_byref_Boolean_0;

		// Token: 0x040000B6 RID: 182
		private static readonly IntPtr NativeMethodInfoPtr_GetDoubleFromParts_Public_Static_Double_Int32_Int32_UInt64_0;

		// Token: 0x040000B7 RID: 183
		private static readonly IntPtr NativeMethodInfoPtr_DangerousMakeTwosComplement_Public_Static_Void_Il2CppStructArray_1_UInt32_0;

		// Token: 0x040000B8 RID: 184
		private static readonly IntPtr NativeMethodInfoPtr_MakeUlong_Public_Static_UInt64_UInt32_UInt32_0;

		// Token: 0x040000B9 RID: 185
		private static readonly IntPtr NativeMethodInfoPtr_Abs_Public_Static_UInt32_Int32_0;

		// Token: 0x040000BA RID: 186
		private static readonly IntPtr NativeMethodInfoPtr_CombineHash_Public_Static_UInt32_UInt32_UInt32_0;

		// Token: 0x040000BB RID: 187
		private static readonly IntPtr NativeMethodInfoPtr_CombineHash_Public_Static_Int32_Int32_Int32_0;

		// Token: 0x040000BC RID: 188
		private static readonly IntPtr NativeMethodInfoPtr_CbitHighZero_Public_Static_Int32_UInt32_0;

		// Token: 0x040000BD RID: 189
		private static readonly IntPtr NativeMethodInfoPtr_CbitHighZero_Public_Static_Int32_UInt64_0;
	}
}
