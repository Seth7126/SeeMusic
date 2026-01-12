using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Util
{
	// Token: 0x02000388 RID: 904
	public sealed class TokenizerStream : Object
	{
		// Token: 0x06002BCE RID: 11214 RVA: 0x000FAA2C File Offset: 0x000F8C2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311087, XrefRangeEnd = 1311109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TokenizerStream()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TokenizerStream>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TokenizerStream.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002BCF RID: 11215 RVA: 0x000FAA78 File Offset: 0x000F8C78
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1311119, RefRangeEnd = 1311121, XrefRangeStart = 1311109, XrefRangeEnd = 1311119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddToken(short token)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref token;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TokenizerStream.NativeMethodInfoPtr_AddToken_Internal_Void_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002BD0 RID: 11216 RVA: 0x000FAACC File Offset: 0x000F8CCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1311137, RefRangeEnd = 1311138, XrefRangeStart = 1311121, XrefRangeEnd = 1311137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddString(string str)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TokenizerStream.NativeMethodInfoPtr_AddString_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002BD1 RID: 11217 RVA: 0x000FAB28 File Offset: 0x000F8D28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311138, XrefRangeEnd = 1311141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TokenizerStream.NativeMethodInfoPtr_Reset_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002BD2 RID: 11218 RVA: 0x000FAB6C File Offset: 0x000F8D6C
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 1311143, RefRangeEnd = 1311160, XrefRangeStart = 1311141, XrefRangeEnd = 1311143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe short GetNextFullToken()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TokenizerStream.NativeMethodInfoPtr_GetNextFullToken_Internal_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002BD3 RID: 11219 RVA: 0x000FABBC File Offset: 0x000F8DBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311160, XrefRangeEnd = 1311161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe short GetNextToken()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TokenizerStream.NativeMethodInfoPtr_GetNextToken_Internal_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002BD4 RID: 11220 RVA: 0x000FAC0C File Offset: 0x000F8E0C
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 1311162, RefRangeEnd = 1311180, XrefRangeStart = 1311161, XrefRangeEnd = 1311162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetNextString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TokenizerStream.NativeMethodInfoPtr_GetNextString_Internal_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002BD5 RID: 11221 RVA: 0x000FAC58 File Offset: 0x000F8E58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311180, XrefRangeEnd = 1311181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowAwayNextString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TokenizerStream.NativeMethodInfoPtr_ThrowAwayNextString_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002BD6 RID: 11222 RVA: 0x000FAC9C File Offset: 0x000F8E9C
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1311181, RefRangeEnd = 1311190, XrefRangeStart = 1311181, XrefRangeEnd = 1311181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TagLastToken(short tag)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref tag;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TokenizerStream.NativeMethodInfoPtr_TagLastToken_Internal_Void_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002BD7 RID: 11223 RVA: 0x000FACF0 File Offset: 0x000F8EF0
		[CallerCount(0)]
		public unsafe int GetTokenCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TokenizerStream.NativeMethodInfoPtr_GetTokenCount_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002BD8 RID: 11224 RVA: 0x000FAD40 File Offset: 0x000F8F40
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1311196, RefRangeEnd = 1311198, XrefRangeStart = 1311190, XrefRangeEnd = 1311196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GoToPosition(int position)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TokenizerStream.NativeMethodInfoPtr_GoToPosition_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002BD9 RID: 11225 RVA: 0x000FAD94 File Offset: 0x000F8F94
		// Note: this type is marked as 'beforefieldinit'.
		static TokenizerStream()
		{
			Il2CppClassPointerStore<TokenizerStream>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Util", "TokenizerStream");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TokenizerStream>.NativeClassPtr);
			TokenizerStream.NativeFieldInfoPtr_m_countTokens = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TokenizerStream>.NativeClassPtr, "m_countTokens");
			TokenizerStream.NativeFieldInfoPtr_m_headTokens = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TokenizerStream>.NativeClassPtr, "m_headTokens");
			TokenizerStream.NativeFieldInfoPtr_m_lastTokens = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TokenizerStream>.NativeClassPtr, "m_lastTokens");
			TokenizerStream.NativeFieldInfoPtr_m_currentTokens = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TokenizerStream>.NativeClassPtr, "m_currentTokens");
			TokenizerStream.NativeFieldInfoPtr_m_indexTokens = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TokenizerStream>.NativeClassPtr, "m_indexTokens");
			TokenizerStream.NativeFieldInfoPtr_m_headStrings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TokenizerStream>.NativeClassPtr, "m_headStrings");
			TokenizerStream.NativeFieldInfoPtr_m_currentStrings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TokenizerStream>.NativeClassPtr, "m_currentStrings");
			TokenizerStream.NativeFieldInfoPtr_m_indexStrings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TokenizerStream>.NativeClassPtr, "m_indexStrings");
			TokenizerStream.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TokenizerStream>.NativeClassPtr, 100669605);
			TokenizerStream.NativeMethodInfoPtr_AddToken_Internal_Void_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TokenizerStream>.NativeClassPtr, 100669606);
			TokenizerStream.NativeMethodInfoPtr_AddString_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TokenizerStream>.NativeClassPtr, 100669607);
			TokenizerStream.NativeMethodInfoPtr_Reset_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TokenizerStream>.NativeClassPtr, 100669608);
			TokenizerStream.NativeMethodInfoPtr_GetNextFullToken_Internal_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TokenizerStream>.NativeClassPtr, 100669609);
			TokenizerStream.NativeMethodInfoPtr_GetNextToken_Internal_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TokenizerStream>.NativeClassPtr, 100669610);
			TokenizerStream.NativeMethodInfoPtr_GetNextString_Internal_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TokenizerStream>.NativeClassPtr, 100669611);
			TokenizerStream.NativeMethodInfoPtr_ThrowAwayNextString_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TokenizerStream>.NativeClassPtr, 100669612);
			TokenizerStream.NativeMethodInfoPtr_TagLastToken_Internal_Void_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TokenizerStream>.NativeClassPtr, 100669613);
			TokenizerStream.NativeMethodInfoPtr_GetTokenCount_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TokenizerStream>.NativeClassPtr, 100669614);
			TokenizerStream.NativeMethodInfoPtr_GoToPosition_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TokenizerStream>.NativeClassPtr, 100669615);
		}

		// Token: 0x06002BDA RID: 11226 RVA: 0x0000215C File Offset: 0x0000035C
		public TokenizerStream(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x06002BDB RID: 11227 RVA: 0x000FAF40 File Offset: 0x000F9140
		// (set) Token: 0x06002BDC RID: 11228 RVA: 0x000FAF68 File Offset: 0x000F9168
		public unsafe int m_countTokens
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TokenizerStream.NativeFieldInfoPtr_m_countTokens);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TokenizerStream.NativeFieldInfoPtr_m_countTokens)) = value;
			}
		}

		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x06002BDD RID: 11229 RVA: 0x000FAF8C File Offset: 0x000F918C
		// (set) Token: 0x06002BDE RID: 11230 RVA: 0x000FAFC0 File Offset: 0x000F91C0
		public unsafe TokenizerShortBlock m_headTokens
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TokenizerStream.NativeFieldInfoPtr_m_headTokens);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TokenizerShortBlock>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TokenizerStream.NativeFieldInfoPtr_m_headTokens), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000903 RID: 2307
		// (get) Token: 0x06002BDF RID: 11231 RVA: 0x000FAFE8 File Offset: 0x000F91E8
		// (set) Token: 0x06002BE0 RID: 11232 RVA: 0x000FB01C File Offset: 0x000F921C
		public unsafe TokenizerShortBlock m_lastTokens
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TokenizerStream.NativeFieldInfoPtr_m_lastTokens);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TokenizerShortBlock>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TokenizerStream.NativeFieldInfoPtr_m_lastTokens), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000904 RID: 2308
		// (get) Token: 0x06002BE1 RID: 11233 RVA: 0x000FB044 File Offset: 0x000F9244
		// (set) Token: 0x06002BE2 RID: 11234 RVA: 0x000FB078 File Offset: 0x000F9278
		public unsafe TokenizerShortBlock m_currentTokens
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TokenizerStream.NativeFieldInfoPtr_m_currentTokens);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TokenizerShortBlock>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TokenizerStream.NativeFieldInfoPtr_m_currentTokens), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000905 RID: 2309
		// (get) Token: 0x06002BE3 RID: 11235 RVA: 0x000FB0A0 File Offset: 0x000F92A0
		// (set) Token: 0x06002BE4 RID: 11236 RVA: 0x000FB0C8 File Offset: 0x000F92C8
		public unsafe int m_indexTokens
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TokenizerStream.NativeFieldInfoPtr_m_indexTokens);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TokenizerStream.NativeFieldInfoPtr_m_indexTokens)) = value;
			}
		}

		// Token: 0x17000906 RID: 2310
		// (get) Token: 0x06002BE5 RID: 11237 RVA: 0x000FB0EC File Offset: 0x000F92EC
		// (set) Token: 0x06002BE6 RID: 11238 RVA: 0x000FB120 File Offset: 0x000F9320
		public unsafe TokenizerStringBlock m_headStrings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TokenizerStream.NativeFieldInfoPtr_m_headStrings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TokenizerStringBlock>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TokenizerStream.NativeFieldInfoPtr_m_headStrings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000907 RID: 2311
		// (get) Token: 0x06002BE7 RID: 11239 RVA: 0x000FB148 File Offset: 0x000F9348
		// (set) Token: 0x06002BE8 RID: 11240 RVA: 0x000FB17C File Offset: 0x000F937C
		public unsafe TokenizerStringBlock m_currentStrings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TokenizerStream.NativeFieldInfoPtr_m_currentStrings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TokenizerStringBlock>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TokenizerStream.NativeFieldInfoPtr_m_currentStrings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000908 RID: 2312
		// (get) Token: 0x06002BE9 RID: 11241 RVA: 0x000FB1A4 File Offset: 0x000F93A4
		// (set) Token: 0x06002BEA RID: 11242 RVA: 0x000FB1CC File Offset: 0x000F93CC
		public unsafe int m_indexStrings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TokenizerStream.NativeFieldInfoPtr_m_indexStrings);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TokenizerStream.NativeFieldInfoPtr_m_indexStrings)) = value;
			}
		}

		// Token: 0x04002701 RID: 9985
		private static readonly IntPtr NativeFieldInfoPtr_m_countTokens;

		// Token: 0x04002702 RID: 9986
		private static readonly IntPtr NativeFieldInfoPtr_m_headTokens;

		// Token: 0x04002703 RID: 9987
		private static readonly IntPtr NativeFieldInfoPtr_m_lastTokens;

		// Token: 0x04002704 RID: 9988
		private static readonly IntPtr NativeFieldInfoPtr_m_currentTokens;

		// Token: 0x04002705 RID: 9989
		private static readonly IntPtr NativeFieldInfoPtr_m_indexTokens;

		// Token: 0x04002706 RID: 9990
		private static readonly IntPtr NativeFieldInfoPtr_m_headStrings;

		// Token: 0x04002707 RID: 9991
		private static readonly IntPtr NativeFieldInfoPtr_m_currentStrings;

		// Token: 0x04002708 RID: 9992
		private static readonly IntPtr NativeFieldInfoPtr_m_indexStrings;

		// Token: 0x04002709 RID: 9993
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x0400270A RID: 9994
		private static readonly IntPtr NativeMethodInfoPtr_AddToken_Internal_Void_Int16_0;

		// Token: 0x0400270B RID: 9995
		private static readonly IntPtr NativeMethodInfoPtr_AddString_Internal_Void_String_0;

		// Token: 0x0400270C RID: 9996
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Internal_Void_0;

		// Token: 0x0400270D RID: 9997
		private static readonly IntPtr NativeMethodInfoPtr_GetNextFullToken_Internal_Int16_0;

		// Token: 0x0400270E RID: 9998
		private static readonly IntPtr NativeMethodInfoPtr_GetNextToken_Internal_Int16_0;

		// Token: 0x0400270F RID: 9999
		private static readonly IntPtr NativeMethodInfoPtr_GetNextString_Internal_String_0;

		// Token: 0x04002710 RID: 10000
		private static readonly IntPtr NativeMethodInfoPtr_ThrowAwayNextString_Internal_Void_0;

		// Token: 0x04002711 RID: 10001
		private static readonly IntPtr NativeMethodInfoPtr_TagLastToken_Internal_Void_Int16_0;

		// Token: 0x04002712 RID: 10002
		private static readonly IntPtr NativeMethodInfoPtr_GetTokenCount_Internal_Int32_0;

		// Token: 0x04002713 RID: 10003
		private static readonly IntPtr NativeMethodInfoPtr_GoToPosition_Internal_Void_Int32_0;
	}
}
