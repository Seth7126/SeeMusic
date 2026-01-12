using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x02000114 RID: 276
	public static class Marvin : Object
	{
		// Token: 0x06000E47 RID: 3655 RVA: 0x00055934 File Offset: 0x00053B34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1233652, XrefRangeEnd = 1233660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ComputeHash32(ReadOnlySpan<byte> data, ulong seed)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(data));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref seed;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marvin.NativeMethodInfoPtr_ComputeHash32_Public_Static_Int32_ReadOnlySpan_1_Byte_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E48 RID: 3656 RVA: 0x000559A4 File Offset: 0x00053BA4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1233700, RefRangeEnd = 1233703, XrefRangeStart = 1233660, XrefRangeEnd = 1233700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ComputeHash32(ref byte data, int count, ulong seed)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &data;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref seed;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marvin.NativeMethodInfoPtr_ComputeHash32_Public_Static_Int32_byref_Byte_Int32_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E49 RID: 3657 RVA: 0x00055A20 File Offset: 0x00053C20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1233703, XrefRangeEnd = 1233706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Block(ref uint rp0, ref uint rp1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &rp0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &rp1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marvin.NativeMethodInfoPtr_Block_Private_Static_Void_byref_UInt32_byref_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E4A RID: 3658 RVA: 0x00055A7C File Offset: 0x00053C7C
		[CallerCount(0)]
		public unsafe static uint _rotl(uint value, int shift)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shift;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marvin.NativeMethodInfoPtr__rotl_Private_Static_UInt32_UInt32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000E4B RID: 3659 RVA: 0x00055AE4 File Offset: 0x00053CE4
		public unsafe static ulong DefaultSeed
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1233706, XrefRangeEnd = 1233710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marvin.NativeMethodInfoPtr_get_DefaultSeed_Public_Static_get_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E4C RID: 3660 RVA: 0x00055B28 File Offset: 0x00053D28
		[CallerCount(0)]
		public unsafe static ulong GenerateSeed()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marvin.NativeMethodInfoPtr_GenerateSeed_Private_Static_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E4D RID: 3661 RVA: 0x00055B6C File Offset: 0x00053D6C
		// Note: this type is marked as 'beforefieldinit'.
		static Marvin()
		{
			Il2CppClassPointerStore<Marvin>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "Marvin");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Marvin>.NativeClassPtr);
			Marvin.NativeFieldInfoPtr_field_Private_Static_UInt64_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Marvin>.NativeClassPtr, "<DefaultSeed>k__BackingField");
			Marvin.NativeMethodInfoPtr_ComputeHash32_Public_Static_Int32_ReadOnlySpan_1_Byte_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marvin>.NativeClassPtr, 100665464);
			Marvin.NativeMethodInfoPtr_ComputeHash32_Public_Static_Int32_byref_Byte_Int32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marvin>.NativeClassPtr, 100665465);
			Marvin.NativeMethodInfoPtr_Block_Private_Static_Void_byref_UInt32_byref_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marvin>.NativeClassPtr, 100665466);
			Marvin.NativeMethodInfoPtr__rotl_Private_Static_UInt32_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marvin>.NativeClassPtr, 100665467);
			Marvin.NativeMethodInfoPtr_get_DefaultSeed_Public_Static_get_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marvin>.NativeClassPtr, 100665468);
			Marvin.NativeMethodInfoPtr_GenerateSeed_Private_Static_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marvin>.NativeClassPtr, 100665469);
		}

		// Token: 0x06000E4E RID: 3662 RVA: 0x0000215C File Offset: 0x0000035C
		public Marvin(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000E4F RID: 3663 RVA: 0x00055C28 File Offset: 0x00053E28
		// (set) Token: 0x06000E50 RID: 3664 RVA: 0x00055C46 File Offset: 0x00053E46
		public unsafe static ulong field_Private_Static_UInt64_0
		{
			get
			{
				ulong num;
				IL2CPP.il2cpp_field_static_get_value(Marvin.NativeFieldInfoPtr_field_Private_Static_UInt64_0, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Marvin.NativeFieldInfoPtr_field_Private_Static_UInt64_0, (void*)(&value));
			}
		}

		// Token: 0x04000D4A RID: 3402
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_UInt64_0;

		// Token: 0x04000D4B RID: 3403
		private static readonly IntPtr NativeMethodInfoPtr_ComputeHash32_Public_Static_Int32_ReadOnlySpan_1_Byte_UInt64_0;

		// Token: 0x04000D4C RID: 3404
		private static readonly IntPtr NativeMethodInfoPtr_ComputeHash32_Public_Static_Int32_byref_Byte_Int32_UInt64_0;

		// Token: 0x04000D4D RID: 3405
		private static readonly IntPtr NativeMethodInfoPtr_Block_Private_Static_Void_byref_UInt32_byref_UInt32_0;

		// Token: 0x04000D4E RID: 3406
		private static readonly IntPtr NativeMethodInfoPtr__rotl_Private_Static_UInt32_UInt32_Int32_0;

		// Token: 0x04000D4F RID: 3407
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultSeed_Public_Static_get_UInt64_0;

		// Token: 0x04000D50 RID: 3408
		private static readonly IntPtr NativeMethodInfoPtr_GenerateSeed_Private_Static_UInt64_0;
	}
}
