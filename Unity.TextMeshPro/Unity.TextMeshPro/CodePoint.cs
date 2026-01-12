using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace TMPro
{
	// Token: 0x0200007A RID: 122
	public static class CodePoint : Object
	{
		// Token: 0x06000951 RID: 2385 RVA: 0x0002C03C File Offset: 0x0002A23C
		// Note: this type is marked as 'beforefieldinit'.
		static CodePoint()
		{
			Il2CppClassPointerStore<CodePoint>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "CodePoint");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CodePoint>.NativeClassPtr);
			CodePoint.NativeFieldInfoPtr_field_Public_Static_UInt32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodePoint>.NativeClassPtr, "SPACE");
			CodePoint.NativeFieldInfoPtr_DOUBLE_QUOTE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodePoint>.NativeClassPtr, "DOUBLE_QUOTE");
			CodePoint.NativeFieldInfoPtr_NUMBER_SIGN = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodePoint>.NativeClassPtr, "NUMBER_SIGN");
			CodePoint.NativeFieldInfoPtr_field_Public_Static_UInt32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodePoint>.NativeClassPtr, "PERCENTAGE");
			CodePoint.NativeFieldInfoPtr_field_Public_Static_UInt32_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodePoint>.NativeClassPtr, "PLUS");
			CodePoint.NativeFieldInfoPtr_field_Public_Static_UInt32_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodePoint>.NativeClassPtr, "MINUS");
			CodePoint.NativeFieldInfoPtr_field_Public_Static_UInt32_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodePoint>.NativeClassPtr, "PERIOD");
			CodePoint.NativeFieldInfoPtr_HYPHEN_MINUS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodePoint>.NativeClassPtr, "HYPHEN_MINUS");
			CodePoint.NativeFieldInfoPtr_SOFT_HYPHEN = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodePoint>.NativeClassPtr, "SOFT_HYPHEN");
			CodePoint.NativeFieldInfoPtr_field_Public_Static_UInt32_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodePoint>.NativeClassPtr, "HYPHEN");
			CodePoint.NativeFieldInfoPtr_NON_BREAKING_HYPHEN = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodePoint>.NativeClassPtr, "NON_BREAKING_HYPHEN");
			CodePoint.NativeFieldInfoPtr_ZERO_WIDTH_SPACE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodePoint>.NativeClassPtr, "ZERO_WIDTH_SPACE");
			CodePoint.NativeFieldInfoPtr_RIGHT_SINGLE_QUOTATION = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodePoint>.NativeClassPtr, "RIGHT_SINGLE_QUOTATION");
			CodePoint.NativeFieldInfoPtr_field_Public_Static_UInt32_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodePoint>.NativeClassPtr, "APOSTROPHE");
			CodePoint.NativeFieldInfoPtr_WORD_JOINER = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodePoint>.NativeClassPtr, "WORD_JOINER");
			CodePoint.NativeFieldInfoPtr_HIGH_SURROGATE_START = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodePoint>.NativeClassPtr, "HIGH_SURROGATE_START");
			CodePoint.NativeFieldInfoPtr_HIGH_SURROGATE_END = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodePoint>.NativeClassPtr, "HIGH_SURROGATE_END");
			CodePoint.NativeFieldInfoPtr_LOW_SURROGATE_START = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodePoint>.NativeClassPtr, "LOW_SURROGATE_START");
			CodePoint.NativeFieldInfoPtr_LOW_SURROGATE_END = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodePoint>.NativeClassPtr, "LOW_SURROGATE_END");
			CodePoint.NativeFieldInfoPtr_UNICODE_PLANE01_START = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodePoint>.NativeClassPtr, "UNICODE_PLANE01_START");
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x00002240 File Offset: 0x00000440
		public CodePoint(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06000953 RID: 2387 RVA: 0x0002C1FC File Offset: 0x0002A3FC
		// (set) Token: 0x06000954 RID: 2388 RVA: 0x0002C21A File Offset: 0x0002A41A
		public unsafe static uint field_Public_Static_UInt32_0
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(CodePoint.NativeFieldInfoPtr_field_Public_Static_UInt32_0, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CodePoint.NativeFieldInfoPtr_field_Public_Static_UInt32_0, (void*)(&value));
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000955 RID: 2389 RVA: 0x0002C22C File Offset: 0x0002A42C
		// (set) Token: 0x06000956 RID: 2390 RVA: 0x0002C24A File Offset: 0x0002A44A
		public unsafe static uint DOUBLE_QUOTE
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(CodePoint.NativeFieldInfoPtr_DOUBLE_QUOTE, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CodePoint.NativeFieldInfoPtr_DOUBLE_QUOTE, (void*)(&value));
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000957 RID: 2391 RVA: 0x0002C25C File Offset: 0x0002A45C
		// (set) Token: 0x06000958 RID: 2392 RVA: 0x0002C27A File Offset: 0x0002A47A
		public unsafe static uint NUMBER_SIGN
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(CodePoint.NativeFieldInfoPtr_NUMBER_SIGN, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CodePoint.NativeFieldInfoPtr_NUMBER_SIGN, (void*)(&value));
			}
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000959 RID: 2393 RVA: 0x0002C28C File Offset: 0x0002A48C
		// (set) Token: 0x0600095A RID: 2394 RVA: 0x0002C2AA File Offset: 0x0002A4AA
		public unsafe static uint field_Public_Static_UInt32_1
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(CodePoint.NativeFieldInfoPtr_field_Public_Static_UInt32_1, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CodePoint.NativeFieldInfoPtr_field_Public_Static_UInt32_1, (void*)(&value));
			}
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x0600095B RID: 2395 RVA: 0x0002C2BC File Offset: 0x0002A4BC
		// (set) Token: 0x0600095C RID: 2396 RVA: 0x0002C2DA File Offset: 0x0002A4DA
		public unsafe static uint field_Public_Static_UInt32_2
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(CodePoint.NativeFieldInfoPtr_field_Public_Static_UInt32_2, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CodePoint.NativeFieldInfoPtr_field_Public_Static_UInt32_2, (void*)(&value));
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x0600095D RID: 2397 RVA: 0x0002C2EC File Offset: 0x0002A4EC
		// (set) Token: 0x0600095E RID: 2398 RVA: 0x0002C30A File Offset: 0x0002A50A
		public unsafe static uint field_Public_Static_UInt32_3
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(CodePoint.NativeFieldInfoPtr_field_Public_Static_UInt32_3, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CodePoint.NativeFieldInfoPtr_field_Public_Static_UInt32_3, (void*)(&value));
			}
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x0600095F RID: 2399 RVA: 0x0002C31C File Offset: 0x0002A51C
		// (set) Token: 0x06000960 RID: 2400 RVA: 0x0002C33A File Offset: 0x0002A53A
		public unsafe static uint field_Public_Static_UInt32_4
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(CodePoint.NativeFieldInfoPtr_field_Public_Static_UInt32_4, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CodePoint.NativeFieldInfoPtr_field_Public_Static_UInt32_4, (void*)(&value));
			}
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06000961 RID: 2401 RVA: 0x0002C34C File Offset: 0x0002A54C
		// (set) Token: 0x06000962 RID: 2402 RVA: 0x0002C36A File Offset: 0x0002A56A
		public unsafe static uint HYPHEN_MINUS
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(CodePoint.NativeFieldInfoPtr_HYPHEN_MINUS, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CodePoint.NativeFieldInfoPtr_HYPHEN_MINUS, (void*)(&value));
			}
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06000963 RID: 2403 RVA: 0x0002C37C File Offset: 0x0002A57C
		// (set) Token: 0x06000964 RID: 2404 RVA: 0x0002C39A File Offset: 0x0002A59A
		public unsafe static uint SOFT_HYPHEN
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(CodePoint.NativeFieldInfoPtr_SOFT_HYPHEN, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CodePoint.NativeFieldInfoPtr_SOFT_HYPHEN, (void*)(&value));
			}
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06000965 RID: 2405 RVA: 0x0002C3AC File Offset: 0x0002A5AC
		// (set) Token: 0x06000966 RID: 2406 RVA: 0x0002C3CA File Offset: 0x0002A5CA
		public unsafe static uint field_Public_Static_UInt32_5
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(CodePoint.NativeFieldInfoPtr_field_Public_Static_UInt32_5, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CodePoint.NativeFieldInfoPtr_field_Public_Static_UInt32_5, (void*)(&value));
			}
		}

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06000967 RID: 2407 RVA: 0x0002C3DC File Offset: 0x0002A5DC
		// (set) Token: 0x06000968 RID: 2408 RVA: 0x0002C3FA File Offset: 0x0002A5FA
		public unsafe static uint NON_BREAKING_HYPHEN
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(CodePoint.NativeFieldInfoPtr_NON_BREAKING_HYPHEN, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CodePoint.NativeFieldInfoPtr_NON_BREAKING_HYPHEN, (void*)(&value));
			}
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000969 RID: 2409 RVA: 0x0002C40C File Offset: 0x0002A60C
		// (set) Token: 0x0600096A RID: 2410 RVA: 0x0002C42A File Offset: 0x0002A62A
		public unsafe static uint ZERO_WIDTH_SPACE
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(CodePoint.NativeFieldInfoPtr_ZERO_WIDTH_SPACE, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CodePoint.NativeFieldInfoPtr_ZERO_WIDTH_SPACE, (void*)(&value));
			}
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x0600096B RID: 2411 RVA: 0x0002C43C File Offset: 0x0002A63C
		// (set) Token: 0x0600096C RID: 2412 RVA: 0x0002C45A File Offset: 0x0002A65A
		public unsafe static uint RIGHT_SINGLE_QUOTATION
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(CodePoint.NativeFieldInfoPtr_RIGHT_SINGLE_QUOTATION, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CodePoint.NativeFieldInfoPtr_RIGHT_SINGLE_QUOTATION, (void*)(&value));
			}
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x0600096D RID: 2413 RVA: 0x0002C46C File Offset: 0x0002A66C
		// (set) Token: 0x0600096E RID: 2414 RVA: 0x0002C48A File Offset: 0x0002A68A
		public unsafe static uint field_Public_Static_UInt32_6
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(CodePoint.NativeFieldInfoPtr_field_Public_Static_UInt32_6, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CodePoint.NativeFieldInfoPtr_field_Public_Static_UInt32_6, (void*)(&value));
			}
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x0600096F RID: 2415 RVA: 0x0002C49C File Offset: 0x0002A69C
		// (set) Token: 0x06000970 RID: 2416 RVA: 0x0002C4BA File Offset: 0x0002A6BA
		public unsafe static uint WORD_JOINER
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(CodePoint.NativeFieldInfoPtr_WORD_JOINER, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CodePoint.NativeFieldInfoPtr_WORD_JOINER, (void*)(&value));
			}
		}

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06000971 RID: 2417 RVA: 0x0002C4CC File Offset: 0x0002A6CC
		// (set) Token: 0x06000972 RID: 2418 RVA: 0x0002C4EA File Offset: 0x0002A6EA
		public unsafe static uint HIGH_SURROGATE_START
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(CodePoint.NativeFieldInfoPtr_HIGH_SURROGATE_START, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CodePoint.NativeFieldInfoPtr_HIGH_SURROGATE_START, (void*)(&value));
			}
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06000973 RID: 2419 RVA: 0x0002C4FC File Offset: 0x0002A6FC
		// (set) Token: 0x06000974 RID: 2420 RVA: 0x0002C51A File Offset: 0x0002A71A
		public unsafe static uint HIGH_SURROGATE_END
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(CodePoint.NativeFieldInfoPtr_HIGH_SURROGATE_END, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CodePoint.NativeFieldInfoPtr_HIGH_SURROGATE_END, (void*)(&value));
			}
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06000975 RID: 2421 RVA: 0x0002C52C File Offset: 0x0002A72C
		// (set) Token: 0x06000976 RID: 2422 RVA: 0x0002C54A File Offset: 0x0002A74A
		public unsafe static uint LOW_SURROGATE_START
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(CodePoint.NativeFieldInfoPtr_LOW_SURROGATE_START, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CodePoint.NativeFieldInfoPtr_LOW_SURROGATE_START, (void*)(&value));
			}
		}

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06000977 RID: 2423 RVA: 0x0002C55C File Offset: 0x0002A75C
		// (set) Token: 0x06000978 RID: 2424 RVA: 0x0002C57A File Offset: 0x0002A77A
		public unsafe static uint LOW_SURROGATE_END
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(CodePoint.NativeFieldInfoPtr_LOW_SURROGATE_END, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CodePoint.NativeFieldInfoPtr_LOW_SURROGATE_END, (void*)(&value));
			}
		}

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06000979 RID: 2425 RVA: 0x0002C58C File Offset: 0x0002A78C
		// (set) Token: 0x0600097A RID: 2426 RVA: 0x0002C5AA File Offset: 0x0002A7AA
		public unsafe static uint UNICODE_PLANE01_START
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(CodePoint.NativeFieldInfoPtr_UNICODE_PLANE01_START, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CodePoint.NativeFieldInfoPtr_UNICODE_PLANE01_START, (void*)(&value));
			}
		}

		// Token: 0x04000786 RID: 1926
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Static_UInt32_0;

		// Token: 0x04000787 RID: 1927
		private static readonly IntPtr NativeFieldInfoPtr_DOUBLE_QUOTE;

		// Token: 0x04000788 RID: 1928
		private static readonly IntPtr NativeFieldInfoPtr_NUMBER_SIGN;

		// Token: 0x04000789 RID: 1929
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Static_UInt32_1;

		// Token: 0x0400078A RID: 1930
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Static_UInt32_2;

		// Token: 0x0400078B RID: 1931
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Static_UInt32_3;

		// Token: 0x0400078C RID: 1932
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Static_UInt32_4;

		// Token: 0x0400078D RID: 1933
		private static readonly IntPtr NativeFieldInfoPtr_HYPHEN_MINUS;

		// Token: 0x0400078E RID: 1934
		private static readonly IntPtr NativeFieldInfoPtr_SOFT_HYPHEN;

		// Token: 0x0400078F RID: 1935
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Static_UInt32_5;

		// Token: 0x04000790 RID: 1936
		private static readonly IntPtr NativeFieldInfoPtr_NON_BREAKING_HYPHEN;

		// Token: 0x04000791 RID: 1937
		private static readonly IntPtr NativeFieldInfoPtr_ZERO_WIDTH_SPACE;

		// Token: 0x04000792 RID: 1938
		private static readonly IntPtr NativeFieldInfoPtr_RIGHT_SINGLE_QUOTATION;

		// Token: 0x04000793 RID: 1939
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Static_UInt32_6;

		// Token: 0x04000794 RID: 1940
		private static readonly IntPtr NativeFieldInfoPtr_WORD_JOINER;

		// Token: 0x04000795 RID: 1941
		private static readonly IntPtr NativeFieldInfoPtr_HIGH_SURROGATE_START;

		// Token: 0x04000796 RID: 1942
		private static readonly IntPtr NativeFieldInfoPtr_HIGH_SURROGATE_END;

		// Token: 0x04000797 RID: 1943
		private static readonly IntPtr NativeFieldInfoPtr_LOW_SURROGATE_START;

		// Token: 0x04000798 RID: 1944
		private static readonly IntPtr NativeFieldInfoPtr_LOW_SURROGATE_END;

		// Token: 0x04000799 RID: 1945
		private static readonly IntPtr NativeFieldInfoPtr_UNICODE_PLANE01_START;
	}
}
