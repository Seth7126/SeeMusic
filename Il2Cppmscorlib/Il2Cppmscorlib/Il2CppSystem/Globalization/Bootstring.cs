using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Globalization
{
	// Token: 0x0200069B RID: 1691
	public class Bootstring : Object
	{
		// Token: 0x0600526F RID: 21103 RVA: 0x001BD814 File Offset: 0x001BBA14
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1355681, RefRangeEnd = 1355682, XrefRangeStart = 1355680, XrefRangeEnd = 1355681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Bootstring(char delimiter, int baseNum, int tmin, int tmax, int skew, int damp, int initialBias, int initialN)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Bootstring>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref delimiter;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref baseNum;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tmin;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tmax;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref skew;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref damp;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref initialBias;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref initialN;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Bootstring.NativeMethodInfoPtr__ctor_Public_Void_Char_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005270 RID: 21104 RVA: 0x001BD8F8 File Offset: 0x001BBAF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1355721, RefRangeEnd = 1355722, XrefRangeStart = 1355682, XrefRangeEnd = 1355721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Encode(string s, int offset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Bootstring.NativeMethodInfoPtr_Encode_Public_String_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06005271 RID: 21105 RVA: 0x001BD970 File Offset: 0x001BBB70
		[CallerCount(0)]
		public unsafe char EncodeDigit(int d)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Bootstring.NativeMethodInfoPtr_EncodeDigit_Private_Char_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005272 RID: 21106 RVA: 0x001BD9D4 File Offset: 0x001BBBD4
		[CallerCount(0)]
		public unsafe int DecodeDigit(char c)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Bootstring.NativeMethodInfoPtr_DecodeDigit_Private_Int32_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005273 RID: 21107 RVA: 0x001BDA38 File Offset: 0x001BBC38
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1355723, RefRangeEnd = 1355725, XrefRangeStart = 1355722, XrefRangeEnd = 1355723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Adapt(int delta, int numPoints, bool firstTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref delta;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numPoints;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref firstTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Bootstring.NativeMethodInfoPtr_Adapt_Private_Int32_Int32_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005274 RID: 21108 RVA: 0x001BDAC0 File Offset: 0x001BBCC0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1355742, RefRangeEnd = 1355743, XrefRangeStart = 1355725, XrefRangeEnd = 1355742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Decode(string s, int offset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Bootstring.NativeMethodInfoPtr_Decode_Public_String_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06005275 RID: 21109 RVA: 0x001BDB38 File Offset: 0x001BBD38
		// Note: this type is marked as 'beforefieldinit'.
		static Bootstring()
		{
			Il2CppClassPointerStore<Bootstring>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Globalization", "Bootstring");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Bootstring>.NativeClassPtr);
			Bootstring.NativeFieldInfoPtr_delimiter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Bootstring>.NativeClassPtr, "delimiter");
			Bootstring.NativeFieldInfoPtr_base_num = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Bootstring>.NativeClassPtr, "base_num");
			Bootstring.NativeFieldInfoPtr_tmin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Bootstring>.NativeClassPtr, "tmin");
			Bootstring.NativeFieldInfoPtr_tmax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Bootstring>.NativeClassPtr, "tmax");
			Bootstring.NativeFieldInfoPtr_skew = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Bootstring>.NativeClassPtr, "skew");
			Bootstring.NativeFieldInfoPtr_damp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Bootstring>.NativeClassPtr, "damp");
			Bootstring.NativeFieldInfoPtr_initial_bias = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Bootstring>.NativeClassPtr, "initial_bias");
			Bootstring.NativeFieldInfoPtr_initial_n = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Bootstring>.NativeClassPtr, "initial_n");
			Bootstring.NativeMethodInfoPtr__ctor_Public_Void_Char_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Bootstring>.NativeClassPtr, 100674273);
			Bootstring.NativeMethodInfoPtr_Encode_Public_String_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Bootstring>.NativeClassPtr, 100674274);
			Bootstring.NativeMethodInfoPtr_EncodeDigit_Private_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Bootstring>.NativeClassPtr, 100674275);
			Bootstring.NativeMethodInfoPtr_DecodeDigit_Private_Int32_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Bootstring>.NativeClassPtr, 100674276);
			Bootstring.NativeMethodInfoPtr_Adapt_Private_Int32_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Bootstring>.NativeClassPtr, 100674277);
			Bootstring.NativeMethodInfoPtr_Decode_Public_String_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Bootstring>.NativeClassPtr, 100674278);
		}

		// Token: 0x06005276 RID: 21110 RVA: 0x0000215C File Offset: 0x0000035C
		public Bootstring(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700149A RID: 5274
		// (get) Token: 0x06005277 RID: 21111 RVA: 0x001BDC80 File Offset: 0x001BBE80
		// (set) Token: 0x06005278 RID: 21112 RVA: 0x001BDCA8 File Offset: 0x001BBEA8
		public unsafe char delimiter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Bootstring.NativeFieldInfoPtr_delimiter);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Bootstring.NativeFieldInfoPtr_delimiter)) = value;
			}
		}

		// Token: 0x1700149B RID: 5275
		// (get) Token: 0x06005279 RID: 21113 RVA: 0x001BDCCC File Offset: 0x001BBECC
		// (set) Token: 0x0600527A RID: 21114 RVA: 0x001BDCF4 File Offset: 0x001BBEF4
		public unsafe int base_num
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Bootstring.NativeFieldInfoPtr_base_num);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Bootstring.NativeFieldInfoPtr_base_num)) = value;
			}
		}

		// Token: 0x1700149C RID: 5276
		// (get) Token: 0x0600527B RID: 21115 RVA: 0x001BDD18 File Offset: 0x001BBF18
		// (set) Token: 0x0600527C RID: 21116 RVA: 0x001BDD40 File Offset: 0x001BBF40
		public unsafe int tmin
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Bootstring.NativeFieldInfoPtr_tmin);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Bootstring.NativeFieldInfoPtr_tmin)) = value;
			}
		}

		// Token: 0x1700149D RID: 5277
		// (get) Token: 0x0600527D RID: 21117 RVA: 0x001BDD64 File Offset: 0x001BBF64
		// (set) Token: 0x0600527E RID: 21118 RVA: 0x001BDD8C File Offset: 0x001BBF8C
		public unsafe int tmax
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Bootstring.NativeFieldInfoPtr_tmax);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Bootstring.NativeFieldInfoPtr_tmax)) = value;
			}
		}

		// Token: 0x1700149E RID: 5278
		// (get) Token: 0x0600527F RID: 21119 RVA: 0x001BDDB0 File Offset: 0x001BBFB0
		// (set) Token: 0x06005280 RID: 21120 RVA: 0x001BDDD8 File Offset: 0x001BBFD8
		public unsafe int skew
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Bootstring.NativeFieldInfoPtr_skew);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Bootstring.NativeFieldInfoPtr_skew)) = value;
			}
		}

		// Token: 0x1700149F RID: 5279
		// (get) Token: 0x06005281 RID: 21121 RVA: 0x001BDDFC File Offset: 0x001BBFFC
		// (set) Token: 0x06005282 RID: 21122 RVA: 0x001BDE24 File Offset: 0x001BC024
		public unsafe int damp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Bootstring.NativeFieldInfoPtr_damp);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Bootstring.NativeFieldInfoPtr_damp)) = value;
			}
		}

		// Token: 0x170014A0 RID: 5280
		// (get) Token: 0x06005283 RID: 21123 RVA: 0x001BDE48 File Offset: 0x001BC048
		// (set) Token: 0x06005284 RID: 21124 RVA: 0x001BDE70 File Offset: 0x001BC070
		public unsafe int initial_bias
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Bootstring.NativeFieldInfoPtr_initial_bias);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Bootstring.NativeFieldInfoPtr_initial_bias)) = value;
			}
		}

		// Token: 0x170014A1 RID: 5281
		// (get) Token: 0x06005285 RID: 21125 RVA: 0x001BDE94 File Offset: 0x001BC094
		// (set) Token: 0x06005286 RID: 21126 RVA: 0x001BDEBC File Offset: 0x001BC0BC
		public unsafe int initial_n
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Bootstring.NativeFieldInfoPtr_initial_n);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Bootstring.NativeFieldInfoPtr_initial_n)) = value;
			}
		}

		// Token: 0x040045CC RID: 17868
		private static readonly IntPtr NativeFieldInfoPtr_delimiter;

		// Token: 0x040045CD RID: 17869
		private static readonly IntPtr NativeFieldInfoPtr_base_num;

		// Token: 0x040045CE RID: 17870
		private static readonly IntPtr NativeFieldInfoPtr_tmin;

		// Token: 0x040045CF RID: 17871
		private static readonly IntPtr NativeFieldInfoPtr_tmax;

		// Token: 0x040045D0 RID: 17872
		private static readonly IntPtr NativeFieldInfoPtr_skew;

		// Token: 0x040045D1 RID: 17873
		private static readonly IntPtr NativeFieldInfoPtr_damp;

		// Token: 0x040045D2 RID: 17874
		private static readonly IntPtr NativeFieldInfoPtr_initial_bias;

		// Token: 0x040045D3 RID: 17875
		private static readonly IntPtr NativeFieldInfoPtr_initial_n;

		// Token: 0x040045D4 RID: 17876
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Char_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0;

		// Token: 0x040045D5 RID: 17877
		private static readonly IntPtr NativeMethodInfoPtr_Encode_Public_String_String_Int32_0;

		// Token: 0x040045D6 RID: 17878
		private static readonly IntPtr NativeMethodInfoPtr_EncodeDigit_Private_Char_Int32_0;

		// Token: 0x040045D7 RID: 17879
		private static readonly IntPtr NativeMethodInfoPtr_DecodeDigit_Private_Int32_Char_0;

		// Token: 0x040045D8 RID: 17880
		private static readonly IntPtr NativeMethodInfoPtr_Adapt_Private_Int32_Int32_Int32_Boolean_0;

		// Token: 0x040045D9 RID: 17881
		private static readonly IntPtr NativeMethodInfoPtr_Decode_Public_String_String_Int32_0;
	}
}
