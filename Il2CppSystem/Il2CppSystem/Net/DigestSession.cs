using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Security.Cryptography;

namespace Il2CppSystem.Net
{
	// Token: 0x020001EC RID: 492
	public class DigestSession : Object
	{
		// Token: 0x06001BF2 RID: 7154 RVA: 0x0008EAC0 File Offset: 0x0008CCC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 596253, XrefRangeEnd = 596258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DigestSession()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DigestSession>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DigestSession.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700087A RID: 2170
		// (get) Token: 0x06001BF3 RID: 7155 RVA: 0x0008EB0C File Offset: 0x0008CD0C
		public unsafe string Algorithm
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DigestSession.NativeMethodInfoPtr_get_Algorithm_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x06001BF4 RID: 7156 RVA: 0x0008EB58 File Offset: 0x0008CD58
		public unsafe string Realm
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DigestSession.NativeMethodInfoPtr_get_Realm_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700087C RID: 2172
		// (get) Token: 0x06001BF5 RID: 7157 RVA: 0x0008EBA4 File Offset: 0x0008CDA4
		public unsafe string Nonce
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DigestSession.NativeMethodInfoPtr_get_Nonce_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700087D RID: 2173
		// (get) Token: 0x06001BF6 RID: 7158 RVA: 0x0008EBF0 File Offset: 0x0008CDF0
		public unsafe string Opaque
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DigestSession.NativeMethodInfoPtr_get_Opaque_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x06001BF7 RID: 7159 RVA: 0x0008EC3C File Offset: 0x0008CE3C
		public unsafe string prop_String_0
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DigestSession.NativeMethodInfoPtr_get_QOP_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x06001BF8 RID: 7160 RVA: 0x0008EC88 File Offset: 0x0008CE88
		public unsafe string CNonce
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 596271, RefRangeEnd = 596276, XrefRangeStart = 596258, XrefRangeEnd = 596271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DigestSession.NativeMethodInfoPtr_get_CNonce_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001BF9 RID: 7161 RVA: 0x0008ECD4 File Offset: 0x0008CED4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 596298, RefRangeEnd = 596300, XrefRangeStart = 596276, XrefRangeEnd = 596298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Parse(string challenge)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(challenge);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DigestSession.NativeMethodInfoPtr_Parse_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001BFA RID: 7162 RVA: 0x0008ED3C File Offset: 0x0008CF3C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 596311, RefRangeEnd = 596318, XrefRangeStart = 596300, XrefRangeEnd = 596311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string HashToHexString(string toBeHashed)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(toBeHashed);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DigestSession.NativeMethodInfoPtr_HashToHexString_Private_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001BFB RID: 7163 RVA: 0x0008EDA0 File Offset: 0x0008CFA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 596318, XrefRangeEnd = 596332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string HA1(string username, string password)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(username);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(password);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DigestSession.NativeMethodInfoPtr_HA1_Private_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001BFC RID: 7164 RVA: 0x0008EE1C File Offset: 0x0008D01C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 596332, XrefRangeEnd = 596342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string HA2(HttpWebRequest webRequest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(webRequest);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DigestSession.NativeMethodInfoPtr_HA2_Private_String_HttpWebRequest_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001BFD RID: 7165 RVA: 0x0008EE80 File Offset: 0x0008D080
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 596382, RefRangeEnd = 596383, XrefRangeStart = 596342, XrefRangeEnd = 596382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Response(string username, string password, HttpWebRequest webRequest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(username);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(password);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(webRequest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DigestSession.NativeMethodInfoPtr_Response_Private_String_String_String_HttpWebRequest_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001BFE RID: 7166 RVA: 0x0008EF14 File Offset: 0x0008D114
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 596450, RefRangeEnd = 596451, XrefRangeStart = 596383, XrefRangeEnd = 596450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Authorization Authenticate(WebRequest webRequest, ICredentials credentials)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(webRequest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(credentials);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DigestSession.NativeMethodInfoPtr_Authenticate_Public_Authorization_WebRequest_ICredentials_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Authorization>(intPtr3) : null;
		}

		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x06001BFF RID: 7167 RVA: 0x0008EF9C File Offset: 0x0008D19C
		public unsafe DateTime LastUse
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DigestSession.NativeMethodInfoPtr_get_LastUse_Public_get_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C00 RID: 7168 RVA: 0x0008EFEC File Offset: 0x0008D1EC
		// Note: this type is marked as 'beforefieldinit'.
		static DigestSession()
		{
			Il2CppClassPointerStore<DigestSession>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "DigestSession");
			DigestSession.NativeFieldInfoPtr_rng = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DigestSession>.NativeClassPtr, "rng");
			DigestSession.NativeFieldInfoPtr_lastUse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DigestSession>.NativeClassPtr, "lastUse");
			DigestSession.NativeFieldInfoPtr__nc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DigestSession>.NativeClassPtr, "_nc");
			DigestSession.NativeFieldInfoPtr_hash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DigestSession>.NativeClassPtr, "hash");
			DigestSession.NativeFieldInfoPtr_parser = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DigestSession>.NativeClassPtr, "parser");
			DigestSession.NativeFieldInfoPtr__cnonce = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DigestSession>.NativeClassPtr, "_cnonce");
			DigestSession.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DigestSession>.NativeClassPtr, 100666850);
			DigestSession.NativeMethodInfoPtr_get_Algorithm_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DigestSession>.NativeClassPtr, 100666851);
			DigestSession.NativeMethodInfoPtr_get_Realm_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DigestSession>.NativeClassPtr, 100666852);
			DigestSession.NativeMethodInfoPtr_get_Nonce_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DigestSession>.NativeClassPtr, 100666853);
			DigestSession.NativeMethodInfoPtr_get_Opaque_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DigestSession>.NativeClassPtr, 100666854);
			DigestSession.NativeMethodInfoPtr_get_QOP_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DigestSession>.NativeClassPtr, 100666855);
			DigestSession.NativeMethodInfoPtr_get_CNonce_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DigestSession>.NativeClassPtr, 100666856);
			DigestSession.NativeMethodInfoPtr_Parse_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DigestSession>.NativeClassPtr, 100666857);
			DigestSession.NativeMethodInfoPtr_HashToHexString_Private_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DigestSession>.NativeClassPtr, 100666858);
			DigestSession.NativeMethodInfoPtr_HA1_Private_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DigestSession>.NativeClassPtr, 100666859);
			DigestSession.NativeMethodInfoPtr_HA2_Private_String_HttpWebRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DigestSession>.NativeClassPtr, 100666860);
			DigestSession.NativeMethodInfoPtr_Response_Private_String_String_String_HttpWebRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DigestSession>.NativeClassPtr, 100666861);
			DigestSession.NativeMethodInfoPtr_Authenticate_Public_Authorization_WebRequest_ICredentials_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DigestSession>.NativeClassPtr, 100666862);
			DigestSession.NativeMethodInfoPtr_get_LastUse_Public_get_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DigestSession>.NativeClassPtr, 100666863);
		}

		// Token: 0x06001C01 RID: 7169 RVA: 0x0000257C File Offset: 0x0000077C
		public DigestSession(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000874 RID: 2164
		// (get) Token: 0x06001C02 RID: 7170 RVA: 0x0008F1A4 File Offset: 0x0008D3A4
		// (set) Token: 0x06001C03 RID: 7171 RVA: 0x0008F1CF File Offset: 0x0008D3CF
		public unsafe static RandomNumberGenerator rng
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DigestSession.NativeFieldInfoPtr_rng, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RandomNumberGenerator>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DigestSession.NativeFieldInfoPtr_rng, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000875 RID: 2165
		// (get) Token: 0x06001C04 RID: 7172 RVA: 0x0008F1E4 File Offset: 0x0008D3E4
		// (set) Token: 0x06001C05 RID: 7173 RVA: 0x0008F20C File Offset: 0x0008D40C
		public unsafe DateTime lastUse
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DigestSession.NativeFieldInfoPtr_lastUse);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DigestSession.NativeFieldInfoPtr_lastUse)) = value;
			}
		}

		// Token: 0x17000876 RID: 2166
		// (get) Token: 0x06001C06 RID: 7174 RVA: 0x0008F230 File Offset: 0x0008D430
		// (set) Token: 0x06001C07 RID: 7175 RVA: 0x0008F258 File Offset: 0x0008D458
		public unsafe int _nc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DigestSession.NativeFieldInfoPtr__nc);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DigestSession.NativeFieldInfoPtr__nc)) = value;
			}
		}

		// Token: 0x17000877 RID: 2167
		// (get) Token: 0x06001C08 RID: 7176 RVA: 0x0008F27C File Offset: 0x0008D47C
		// (set) Token: 0x06001C09 RID: 7177 RVA: 0x0008F2B0 File Offset: 0x0008D4B0
		public unsafe HashAlgorithm hash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DigestSession.NativeFieldInfoPtr_hash);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashAlgorithm>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DigestSession.NativeFieldInfoPtr_hash), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000878 RID: 2168
		// (get) Token: 0x06001C0A RID: 7178 RVA: 0x0008F2D8 File Offset: 0x0008D4D8
		// (set) Token: 0x06001C0B RID: 7179 RVA: 0x0008F30C File Offset: 0x0008D50C
		public unsafe DigestHeaderParser parser
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DigestSession.NativeFieldInfoPtr_parser);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DigestHeaderParser>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DigestSession.NativeFieldInfoPtr_parser), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x06001C0C RID: 7180 RVA: 0x0008F334 File Offset: 0x0008D534
		// (set) Token: 0x06001C0D RID: 7181 RVA: 0x0008F35D File Offset: 0x0008D55D
		public unsafe string _cnonce
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DigestSession.NativeFieldInfoPtr__cnonce);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DigestSession.NativeFieldInfoPtr__cnonce), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040016D5 RID: 5845
		private static readonly IntPtr NativeFieldInfoPtr_rng;

		// Token: 0x040016D6 RID: 5846
		private static readonly IntPtr NativeFieldInfoPtr_lastUse;

		// Token: 0x040016D7 RID: 5847
		private static readonly IntPtr NativeFieldInfoPtr__nc;

		// Token: 0x040016D8 RID: 5848
		private static readonly IntPtr NativeFieldInfoPtr_hash;

		// Token: 0x040016D9 RID: 5849
		private static readonly IntPtr NativeFieldInfoPtr_parser;

		// Token: 0x040016DA RID: 5850
		private static readonly IntPtr NativeFieldInfoPtr__cnonce;

		// Token: 0x040016DB RID: 5851
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040016DC RID: 5852
		private static readonly IntPtr NativeMethodInfoPtr_get_Algorithm_Public_get_String_0;

		// Token: 0x040016DD RID: 5853
		private static readonly IntPtr NativeMethodInfoPtr_get_Realm_Public_get_String_0;

		// Token: 0x040016DE RID: 5854
		private static readonly IntPtr NativeMethodInfoPtr_get_Nonce_Public_get_String_0;

		// Token: 0x040016DF RID: 5855
		private static readonly IntPtr NativeMethodInfoPtr_get_Opaque_Public_get_String_0;

		// Token: 0x040016E0 RID: 5856
		private static readonly IntPtr NativeMethodInfoPtr_get_QOP_Public_get_String_0;

		// Token: 0x040016E1 RID: 5857
		private static readonly IntPtr NativeMethodInfoPtr_get_CNonce_Public_get_String_0;

		// Token: 0x040016E2 RID: 5858
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Public_Boolean_String_0;

		// Token: 0x040016E3 RID: 5859
		private static readonly IntPtr NativeMethodInfoPtr_HashToHexString_Private_String_String_0;

		// Token: 0x040016E4 RID: 5860
		private static readonly IntPtr NativeMethodInfoPtr_HA1_Private_String_String_String_0;

		// Token: 0x040016E5 RID: 5861
		private static readonly IntPtr NativeMethodInfoPtr_HA2_Private_String_HttpWebRequest_0;

		// Token: 0x040016E6 RID: 5862
		private static readonly IntPtr NativeMethodInfoPtr_Response_Private_String_String_String_HttpWebRequest_0;

		// Token: 0x040016E7 RID: 5863
		private static readonly IntPtr NativeMethodInfoPtr_Authenticate_Public_Authorization_WebRequest_ICredentials_0;

		// Token: 0x040016E8 RID: 5864
		private static readonly IntPtr NativeMethodInfoPtr_get_LastUse_Public_get_DateTime_0;
	}
}
