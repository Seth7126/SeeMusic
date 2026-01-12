using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Numerics.Hashing
{
	// Token: 0x0200065A RID: 1626
	public static class HashHelpers : Object
	{
		// Token: 0x06004C38 RID: 19512 RVA: 0x0019E08C File Offset: 0x0019C28C
		[CallerCount(39)]
		[CachedScanResults(RefRangeStart = 1152910, RefRangeEnd = 1152949, XrefRangeStart = 1152910, XrefRangeEnd = 1152949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Combine(int h1, int h2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref h1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref h2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HashHelpers.NativeMethodInfoPtr_Combine_Public_Static_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C39 RID: 19513 RVA: 0x0019E0F4 File Offset: 0x0019C2F4
		// Note: this type is marked as 'beforefieldinit'.
		static HashHelpers()
		{
			Il2CppClassPointerStore<HashHelpers>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Numerics.Hashing", "HashHelpers");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HashHelpers>.NativeClassPtr);
			HashHelpers.NativeFieldInfoPtr_RandomSeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HashHelpers>.NativeClassPtr, "RandomSeed");
			HashHelpers.NativeMethodInfoPtr_Combine_Public_Static_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HashHelpers>.NativeClassPtr, 100673564);
		}

		// Token: 0x06004C3A RID: 19514 RVA: 0x0000215C File Offset: 0x0000035C
		public HashHelpers(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700124E RID: 4686
		// (get) Token: 0x06004C3B RID: 19515 RVA: 0x0019E14C File Offset: 0x0019C34C
		// (set) Token: 0x06004C3C RID: 19516 RVA: 0x0019E16A File Offset: 0x0019C36A
		public unsafe static int RandomSeed
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(HashHelpers.NativeFieldInfoPtr_RandomSeed, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HashHelpers.NativeFieldInfoPtr_RandomSeed, (void*)(&value));
			}
		}

		// Token: 0x04004075 RID: 16501
		private static readonly IntPtr NativeFieldInfoPtr_RandomSeed;

		// Token: 0x04004076 RID: 16502
		private static readonly IntPtr NativeMethodInfoPtr_Combine_Public_Static_Int32_Int32_Int32_0;
	}
}
