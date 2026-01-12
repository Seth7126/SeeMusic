using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Net
{
	// Token: 0x020001EB RID: 491
	public class DigestHeaderParser : Object
	{
		// Token: 0x06001BDC RID: 7132 RVA: 0x0008E480 File Offset: 0x0008C680
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 596196, XrefRangeEnd = 596208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DigestHeaderParser(string header)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DigestHeaderParser>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(header);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DigestHeaderParser.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700086F RID: 2159
		// (get) Token: 0x06001BDD RID: 7133 RVA: 0x0008E4E4 File Offset: 0x0008C6E4
		public unsafe string Realm
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DigestHeaderParser.NativeMethodInfoPtr_get_Realm_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000870 RID: 2160
		// (get) Token: 0x06001BDE RID: 7134 RVA: 0x0008E530 File Offset: 0x0008C730
		public unsafe string Opaque
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DigestHeaderParser.NativeMethodInfoPtr_get_Opaque_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000871 RID: 2161
		// (get) Token: 0x06001BDF RID: 7135 RVA: 0x0008E57C File Offset: 0x0008C77C
		public unsafe string Nonce
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DigestHeaderParser.NativeMethodInfoPtr_get_Nonce_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000872 RID: 2162
		// (get) Token: 0x06001BE0 RID: 7136 RVA: 0x0008E5C8 File Offset: 0x0008C7C8
		public unsafe string Algorithm
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DigestHeaderParser.NativeMethodInfoPtr_get_Algorithm_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000873 RID: 2163
		// (get) Token: 0x06001BE1 RID: 7137 RVA: 0x0008E614 File Offset: 0x0008C814
		public unsafe string prop_String_0
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DigestHeaderParser.NativeMethodInfoPtr_get_QOP_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001BE2 RID: 7138 RVA: 0x0008E660 File Offset: 0x0008C860
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 596224, RefRangeEnd = 596225, XrefRangeStart = 596208, XrefRangeEnd = 596224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Parse()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DigestHeaderParser.NativeMethodInfoPtr_Parse_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001BE3 RID: 7139 RVA: 0x0008E6B0 File Offset: 0x0008C8B0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 596226, RefRangeEnd = 596229, XrefRangeStart = 596225, XrefRangeEnd = 596226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SkipWhitespace()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DigestHeaderParser.NativeMethodInfoPtr_SkipWhitespace_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001BE4 RID: 7140 RVA: 0x0008E6F4 File Offset: 0x0008C8F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 596229, XrefRangeEnd = 596235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetKey()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DigestHeaderParser.NativeMethodInfoPtr_GetKey_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001BE5 RID: 7141 RVA: 0x0008E740 File Offset: 0x0008C940
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 596252, RefRangeEnd = 596253, XrefRangeStart = 596235, XrefRangeEnd = 596252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetKeywordAndValue(out string key, out string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = 0;
				ptr2 = &intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(DigestHeaderParser.NativeMethodInfoPtr_GetKeywordAndValue_Private_Boolean_byref_String_byref_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			key = IL2CPP.Il2CppStringToManaged(intPtr);
			value = IL2CPP.Il2CppStringToManaged(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x06001BE6 RID: 7142 RVA: 0x0008E7E0 File Offset: 0x0008C9E0
		// Note: this type is marked as 'beforefieldinit'.
		static DigestHeaderParser()
		{
			Il2CppClassPointerStore<DigestHeaderParser>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "DigestHeaderParser");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DigestHeaderParser>.NativeClassPtr);
			DigestHeaderParser.NativeFieldInfoPtr_header = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DigestHeaderParser>.NativeClassPtr, "header");
			DigestHeaderParser.NativeFieldInfoPtr_length = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DigestHeaderParser>.NativeClassPtr, "length");
			DigestHeaderParser.NativeFieldInfoPtr_pos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DigestHeaderParser>.NativeClassPtr, "pos");
			DigestHeaderParser.NativeFieldInfoPtr_keywords = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DigestHeaderParser>.NativeClassPtr, "keywords");
			DigestHeaderParser.NativeFieldInfoPtr_values = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DigestHeaderParser>.NativeClassPtr, "values");
			DigestHeaderParser.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DigestHeaderParser>.NativeClassPtr, 100666838);
			DigestHeaderParser.NativeMethodInfoPtr_get_Realm_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DigestHeaderParser>.NativeClassPtr, 100666839);
			DigestHeaderParser.NativeMethodInfoPtr_get_Opaque_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DigestHeaderParser>.NativeClassPtr, 100666840);
			DigestHeaderParser.NativeMethodInfoPtr_get_Nonce_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DigestHeaderParser>.NativeClassPtr, 100666841);
			DigestHeaderParser.NativeMethodInfoPtr_get_Algorithm_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DigestHeaderParser>.NativeClassPtr, 100666842);
			DigestHeaderParser.NativeMethodInfoPtr_get_QOP_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DigestHeaderParser>.NativeClassPtr, 100666843);
			DigestHeaderParser.NativeMethodInfoPtr_Parse_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DigestHeaderParser>.NativeClassPtr, 100666844);
			DigestHeaderParser.NativeMethodInfoPtr_SkipWhitespace_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DigestHeaderParser>.NativeClassPtr, 100666845);
			DigestHeaderParser.NativeMethodInfoPtr_GetKey_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DigestHeaderParser>.NativeClassPtr, 100666846);
			DigestHeaderParser.NativeMethodInfoPtr_GetKeywordAndValue_Private_Boolean_byref_String_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DigestHeaderParser>.NativeClassPtr, 100666847);
		}

		// Token: 0x06001BE7 RID: 7143 RVA: 0x0000257C File Offset: 0x0000077C
		public DigestHeaderParser(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700086A RID: 2154
		// (get) Token: 0x06001BE8 RID: 7144 RVA: 0x0008E93C File Offset: 0x0008CB3C
		// (set) Token: 0x06001BE9 RID: 7145 RVA: 0x0008E965 File Offset: 0x0008CB65
		public unsafe string header
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DigestHeaderParser.NativeFieldInfoPtr_header);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DigestHeaderParser.NativeFieldInfoPtr_header), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700086B RID: 2155
		// (get) Token: 0x06001BEA RID: 7146 RVA: 0x0008E98C File Offset: 0x0008CB8C
		// (set) Token: 0x06001BEB RID: 7147 RVA: 0x0008E9B4 File Offset: 0x0008CBB4
		public unsafe int length
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DigestHeaderParser.NativeFieldInfoPtr_length);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DigestHeaderParser.NativeFieldInfoPtr_length)) = value;
			}
		}

		// Token: 0x1700086C RID: 2156
		// (get) Token: 0x06001BEC RID: 7148 RVA: 0x0008E9D8 File Offset: 0x0008CBD8
		// (set) Token: 0x06001BED RID: 7149 RVA: 0x0008EA00 File Offset: 0x0008CC00
		public unsafe int pos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DigestHeaderParser.NativeFieldInfoPtr_pos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DigestHeaderParser.NativeFieldInfoPtr_pos)) = value;
			}
		}

		// Token: 0x1700086D RID: 2157
		// (get) Token: 0x06001BEE RID: 7150 RVA: 0x0008EA24 File Offset: 0x0008CC24
		// (set) Token: 0x06001BEF RID: 7151 RVA: 0x0008EA4F File Offset: 0x0008CC4F
		public unsafe static Il2CppStringArray keywords
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DigestHeaderParser.NativeFieldInfoPtr_keywords, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DigestHeaderParser.NativeFieldInfoPtr_keywords, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700086E RID: 2158
		// (get) Token: 0x06001BF0 RID: 7152 RVA: 0x0008EA64 File Offset: 0x0008CC64
		// (set) Token: 0x06001BF1 RID: 7153 RVA: 0x0008EA98 File Offset: 0x0008CC98
		public unsafe Il2CppStringArray values
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DigestHeaderParser.NativeFieldInfoPtr_values);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DigestHeaderParser.NativeFieldInfoPtr_values), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040016C6 RID: 5830
		private static readonly IntPtr NativeFieldInfoPtr_header;

		// Token: 0x040016C7 RID: 5831
		private static readonly IntPtr NativeFieldInfoPtr_length;

		// Token: 0x040016C8 RID: 5832
		private static readonly IntPtr NativeFieldInfoPtr_pos;

		// Token: 0x040016C9 RID: 5833
		private static readonly IntPtr NativeFieldInfoPtr_keywords;

		// Token: 0x040016CA RID: 5834
		private static readonly IntPtr NativeFieldInfoPtr_values;

		// Token: 0x040016CB RID: 5835
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x040016CC RID: 5836
		private static readonly IntPtr NativeMethodInfoPtr_get_Realm_Public_get_String_0;

		// Token: 0x040016CD RID: 5837
		private static readonly IntPtr NativeMethodInfoPtr_get_Opaque_Public_get_String_0;

		// Token: 0x040016CE RID: 5838
		private static readonly IntPtr NativeMethodInfoPtr_get_Nonce_Public_get_String_0;

		// Token: 0x040016CF RID: 5839
		private static readonly IntPtr NativeMethodInfoPtr_get_Algorithm_Public_get_String_0;

		// Token: 0x040016D0 RID: 5840
		private static readonly IntPtr NativeMethodInfoPtr_get_QOP_Public_get_String_0;

		// Token: 0x040016D1 RID: 5841
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Public_Boolean_0;

		// Token: 0x040016D2 RID: 5842
		private static readonly IntPtr NativeMethodInfoPtr_SkipWhitespace_Private_Void_0;

		// Token: 0x040016D3 RID: 5843
		private static readonly IntPtr NativeMethodInfoPtr_GetKey_Private_String_0;

		// Token: 0x040016D4 RID: 5844
		private static readonly IntPtr NativeMethodInfoPtr_GetKeywordAndValue_Private_Boolean_byref_String_byref_String_0;
	}
}
