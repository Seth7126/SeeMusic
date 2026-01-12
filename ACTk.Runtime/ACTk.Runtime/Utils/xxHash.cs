using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace CodeStage.AntiCheat.Utils
{
	// Token: 0x02000007 RID: 7
	public class xxHash : Object
	{
		// Token: 0x06000035 RID: 53 RVA: 0x0000301C File Offset: 0x0000121C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1092361, RefRangeEnd = 1092364, XrefRangeStart = 1092360, XrefRangeEnd = 1092361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint CalculateHash(Il2CppStructArray<byte> buf, int len, uint seed)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buf);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref len;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref seed;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(xxHash.NativeMethodInfoPtr_CalculateHash_Public_Static_UInt32_Il2CppStructArray_1_Byte_Int32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000036 RID: 54 RVA: 0x0000309C File Offset: 0x0000129C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe xxHash()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<xxHash>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(xxHash.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000037 RID: 55 RVA: 0x000030E8 File Offset: 0x000012E8
		// Note: this type is marked as 'beforefieldinit'.
		static xxHash()
		{
			Il2CppClassPointerStore<xxHash>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Runtime.dll", "CodeStage.AntiCheat.Utils", "xxHash");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<xxHash>.NativeClassPtr);
			xxHash.NativeFieldInfoPtr_PRIME32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<xxHash>.NativeClassPtr, "PRIME32_1");
			xxHash.NativeFieldInfoPtr_PRIME32_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<xxHash>.NativeClassPtr, "PRIME32_2");
			xxHash.NativeFieldInfoPtr_PRIME32_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<xxHash>.NativeClassPtr, "PRIME32_3");
			xxHash.NativeFieldInfoPtr_PRIME32_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<xxHash>.NativeClassPtr, "PRIME32_4");
			xxHash.NativeFieldInfoPtr_PRIME32_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<xxHash>.NativeClassPtr, "PRIME32_5");
			xxHash.NativeMethodInfoPtr_CalculateHash_Public_Static_UInt32_Il2CppStructArray_1_Byte_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<xxHash>.NativeClassPtr, 100663333);
			xxHash.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<xxHash>.NativeClassPtr, 100663334);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x0000222C File Offset: 0x0000042C
		public xxHash(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000039 RID: 57 RVA: 0x000031A4 File Offset: 0x000013A4
		// (set) Token: 0x0600003A RID: 58 RVA: 0x000031C2 File Offset: 0x000013C2
		public unsafe static uint PRIME32_1
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(xxHash.NativeFieldInfoPtr_PRIME32_1, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(xxHash.NativeFieldInfoPtr_PRIME32_1, (void*)(&value));
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600003B RID: 59 RVA: 0x000031D4 File Offset: 0x000013D4
		// (set) Token: 0x0600003C RID: 60 RVA: 0x000031F2 File Offset: 0x000013F2
		public unsafe static uint PRIME32_2
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(xxHash.NativeFieldInfoPtr_PRIME32_2, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(xxHash.NativeFieldInfoPtr_PRIME32_2, (void*)(&value));
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600003D RID: 61 RVA: 0x00003204 File Offset: 0x00001404
		// (set) Token: 0x0600003E RID: 62 RVA: 0x00003222 File Offset: 0x00001422
		public unsafe static uint PRIME32_3
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(xxHash.NativeFieldInfoPtr_PRIME32_3, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(xxHash.NativeFieldInfoPtr_PRIME32_3, (void*)(&value));
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600003F RID: 63 RVA: 0x00003234 File Offset: 0x00001434
		// (set) Token: 0x06000040 RID: 64 RVA: 0x00003252 File Offset: 0x00001452
		public unsafe static uint PRIME32_4
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(xxHash.NativeFieldInfoPtr_PRIME32_4, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(xxHash.NativeFieldInfoPtr_PRIME32_4, (void*)(&value));
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000041 RID: 65 RVA: 0x00003264 File Offset: 0x00001464
		// (set) Token: 0x06000042 RID: 66 RVA: 0x00003282 File Offset: 0x00001482
		public unsafe static uint PRIME32_5
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(xxHash.NativeFieldInfoPtr_PRIME32_5, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(xxHash.NativeFieldInfoPtr_PRIME32_5, (void*)(&value));
			}
		}

		// Token: 0x04000027 RID: 39
		private static readonly IntPtr NativeFieldInfoPtr_PRIME32_1;

		// Token: 0x04000028 RID: 40
		private static readonly IntPtr NativeFieldInfoPtr_PRIME32_2;

		// Token: 0x04000029 RID: 41
		private static readonly IntPtr NativeFieldInfoPtr_PRIME32_3;

		// Token: 0x0400002A RID: 42
		private static readonly IntPtr NativeFieldInfoPtr_PRIME32_4;

		// Token: 0x0400002B RID: 43
		private static readonly IntPtr NativeFieldInfoPtr_PRIME32_5;

		// Token: 0x0400002C RID: 44
		private static readonly IntPtr NativeMethodInfoPtr_CalculateHash_Public_Static_UInt32_Il2CppStructArray_1_Byte_Int32_UInt32_0;

		// Token: 0x0400002D RID: 45
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
