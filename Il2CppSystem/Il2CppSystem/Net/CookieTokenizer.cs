using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Net
{
	// Token: 0x020001C8 RID: 456
	public class CookieTokenizer : Object
	{
		// Token: 0x06001A1D RID: 6685 RVA: 0x00085C38 File Offset: 0x00083E38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 594341, XrefRangeEnd = 594344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CookieTokenizer(string tokenStream)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CookieTokenizer>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(tokenStream);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieTokenizer.NativeMethodInfoPtr__ctor_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x06001A1E RID: 6686 RVA: 0x00085C9C File Offset: 0x00083E9C
		// (set) Token: 0x06001A1F RID: 6687 RVA: 0x00085CEC File Offset: 0x00083EEC
		public unsafe bool EndOfCookie
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieTokenizer.NativeMethodInfoPtr_get_EndOfCookie_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieTokenizer.NativeMethodInfoPtr_set_EndOfCookie_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x06001A20 RID: 6688 RVA: 0x00085D40 File Offset: 0x00083F40
		public unsafe bool Eof
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieTokenizer.NativeMethodInfoPtr_get_Eof_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x06001A21 RID: 6689 RVA: 0x00085D90 File Offset: 0x00083F90
		// (set) Token: 0x06001A22 RID: 6690 RVA: 0x00085DDC File Offset: 0x00083FDC
		public unsafe string Name
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieTokenizer.NativeMethodInfoPtr_get_Name_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieTokenizer.NativeMethodInfoPtr_set_Name_Internal_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x06001A23 RID: 6691 RVA: 0x00085E38 File Offset: 0x00084038
		// (set) Token: 0x06001A24 RID: 6692 RVA: 0x00085E88 File Offset: 0x00084088
		public unsafe bool Quoted
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieTokenizer.NativeMethodInfoPtr_get_Quoted_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieTokenizer.NativeMethodInfoPtr_set_Quoted_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x06001A25 RID: 6693 RVA: 0x00085EDC File Offset: 0x000840DC
		// (set) Token: 0x06001A26 RID: 6694 RVA: 0x00085F2C File Offset: 0x0008412C
		public unsafe CookieToken Token
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 124166, RefRangeEnd = 124167, XrefRangeStart = 124166, XrefRangeEnd = 124167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieTokenizer.NativeMethodInfoPtr_get_Token_Internal_get_CookieToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 498370, RefRangeEnd = 498371, XrefRangeStart = 498370, XrefRangeEnd = 498371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieTokenizer.NativeMethodInfoPtr_set_Token_Internal_set_Void_CookieToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x06001A27 RID: 6695 RVA: 0x00085F80 File Offset: 0x00084180
		// (set) Token: 0x06001A28 RID: 6696 RVA: 0x00085FCC File Offset: 0x000841CC
		public unsafe string Value
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieTokenizer.NativeMethodInfoPtr_get_Value_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieTokenizer.NativeMethodInfoPtr_set_Value_Internal_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001A29 RID: 6697 RVA: 0x00086028 File Offset: 0x00084228
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 594344, XrefRangeEnd = 594348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Extract()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieTokenizer.NativeMethodInfoPtr_Extract_Internal_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001A2A RID: 6698 RVA: 0x00086074 File Offset: 0x00084274
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 594362, RefRangeEnd = 594363, XrefRangeStart = 594348, XrefRangeEnd = 594362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CookieToken FindNext(bool ignoreComma, bool ignoreEquals)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ignoreComma;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreEquals;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieTokenizer.NativeMethodInfoPtr_FindNext_Internal_CookieToken_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001A2B RID: 6699 RVA: 0x000860EC File Offset: 0x000842EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 594374, RefRangeEnd = 594375, XrefRangeStart = 594363, XrefRangeEnd = 594374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CookieToken Next(bool first, bool parseResponseCookies)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref first;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref parseResponseCookies;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieTokenizer.NativeMethodInfoPtr_Next_Internal_CookieToken_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001A2C RID: 6700 RVA: 0x00086164 File Offset: 0x00084364
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 594375, XrefRangeEnd = 594380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieTokenizer.NativeMethodInfoPtr_Reset_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A2D RID: 6701 RVA: 0x000861A8 File Offset: 0x000843A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 594380, XrefRangeEnd = 594402, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CookieToken TokenFromName(bool parseResponseCookies)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref parseResponseCookies;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieTokenizer.NativeMethodInfoPtr_TokenFromName_Internal_CookieToken_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A2E RID: 6702 RVA: 0x0008620C File Offset: 0x0008440C
		// Note: this type is marked as 'beforefieldinit'.
		static CookieTokenizer()
		{
			Il2CppClassPointerStore<CookieTokenizer>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "CookieTokenizer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CookieTokenizer>.NativeClassPtr);
			CookieTokenizer.NativeFieldInfoPtr_m_eofCookie = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CookieTokenizer>.NativeClassPtr, "m_eofCookie");
			CookieTokenizer.NativeFieldInfoPtr_m_index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CookieTokenizer>.NativeClassPtr, "m_index");
			CookieTokenizer.NativeFieldInfoPtr_m_length = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CookieTokenizer>.NativeClassPtr, "m_length");
			CookieTokenizer.NativeFieldInfoPtr_m_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CookieTokenizer>.NativeClassPtr, "m_name");
			CookieTokenizer.NativeFieldInfoPtr_m_quoted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CookieTokenizer>.NativeClassPtr, "m_quoted");
			CookieTokenizer.NativeFieldInfoPtr_m_start = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CookieTokenizer>.NativeClassPtr, "m_start");
			CookieTokenizer.NativeFieldInfoPtr_m_token = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CookieTokenizer>.NativeClassPtr, "m_token");
			CookieTokenizer.NativeFieldInfoPtr_m_tokenLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CookieTokenizer>.NativeClassPtr, "m_tokenLength");
			CookieTokenizer.NativeFieldInfoPtr_m_tokenStream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CookieTokenizer>.NativeClassPtr, "m_tokenStream");
			CookieTokenizer.NativeFieldInfoPtr_m_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CookieTokenizer>.NativeClassPtr, "m_value");
			CookieTokenizer.NativeFieldInfoPtr_RecognizedAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CookieTokenizer>.NativeClassPtr, "RecognizedAttributes");
			CookieTokenizer.NativeFieldInfoPtr_RecognizedServerAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CookieTokenizer>.NativeClassPtr, "RecognizedServerAttributes");
			CookieTokenizer.NativeMethodInfoPtr__ctor_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieTokenizer>.NativeClassPtr, 100666644);
			CookieTokenizer.NativeMethodInfoPtr_get_EndOfCookie_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieTokenizer>.NativeClassPtr, 100666645);
			CookieTokenizer.NativeMethodInfoPtr_set_EndOfCookie_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieTokenizer>.NativeClassPtr, 100666646);
			CookieTokenizer.NativeMethodInfoPtr_get_Eof_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieTokenizer>.NativeClassPtr, 100666647);
			CookieTokenizer.NativeMethodInfoPtr_get_Name_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieTokenizer>.NativeClassPtr, 100666648);
			CookieTokenizer.NativeMethodInfoPtr_set_Name_Internal_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieTokenizer>.NativeClassPtr, 100666649);
			CookieTokenizer.NativeMethodInfoPtr_get_Quoted_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieTokenizer>.NativeClassPtr, 100666650);
			CookieTokenizer.NativeMethodInfoPtr_set_Quoted_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieTokenizer>.NativeClassPtr, 100666651);
			CookieTokenizer.NativeMethodInfoPtr_get_Token_Internal_get_CookieToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieTokenizer>.NativeClassPtr, 100666652);
			CookieTokenizer.NativeMethodInfoPtr_set_Token_Internal_set_Void_CookieToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieTokenizer>.NativeClassPtr, 100666653);
			CookieTokenizer.NativeMethodInfoPtr_get_Value_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieTokenizer>.NativeClassPtr, 100666654);
			CookieTokenizer.NativeMethodInfoPtr_set_Value_Internal_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieTokenizer>.NativeClassPtr, 100666655);
			CookieTokenizer.NativeMethodInfoPtr_Extract_Internal_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieTokenizer>.NativeClassPtr, 100666656);
			CookieTokenizer.NativeMethodInfoPtr_FindNext_Internal_CookieToken_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieTokenizer>.NativeClassPtr, 100666657);
			CookieTokenizer.NativeMethodInfoPtr_Next_Internal_CookieToken_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieTokenizer>.NativeClassPtr, 100666658);
			CookieTokenizer.NativeMethodInfoPtr_Reset_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieTokenizer>.NativeClassPtr, 100666659);
			CookieTokenizer.NativeMethodInfoPtr_TokenFromName_Internal_CookieToken_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieTokenizer>.NativeClassPtr, 100666660);
		}

		// Token: 0x06001A2F RID: 6703 RVA: 0x0000257C File Offset: 0x0000077C
		public CookieTokenizer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170007E2 RID: 2018
		// (get) Token: 0x06001A30 RID: 6704 RVA: 0x00086480 File Offset: 0x00084680
		// (set) Token: 0x06001A31 RID: 6705 RVA: 0x000864A8 File Offset: 0x000846A8
		public unsafe bool m_eofCookie
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieTokenizer.NativeFieldInfoPtr_m_eofCookie);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieTokenizer.NativeFieldInfoPtr_m_eofCookie)) = value;
			}
		}

		// Token: 0x170007E3 RID: 2019
		// (get) Token: 0x06001A32 RID: 6706 RVA: 0x000864CC File Offset: 0x000846CC
		// (set) Token: 0x06001A33 RID: 6707 RVA: 0x000864F4 File Offset: 0x000846F4
		public unsafe int m_index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieTokenizer.NativeFieldInfoPtr_m_index);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieTokenizer.NativeFieldInfoPtr_m_index)) = value;
			}
		}

		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x06001A34 RID: 6708 RVA: 0x00086518 File Offset: 0x00084718
		// (set) Token: 0x06001A35 RID: 6709 RVA: 0x00086540 File Offset: 0x00084740
		public unsafe int m_length
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieTokenizer.NativeFieldInfoPtr_m_length);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieTokenizer.NativeFieldInfoPtr_m_length)) = value;
			}
		}

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x06001A36 RID: 6710 RVA: 0x00086564 File Offset: 0x00084764
		// (set) Token: 0x06001A37 RID: 6711 RVA: 0x0008658D File Offset: 0x0008478D
		public unsafe string m_name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieTokenizer.NativeFieldInfoPtr_m_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieTokenizer.NativeFieldInfoPtr_m_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x06001A38 RID: 6712 RVA: 0x000865B4 File Offset: 0x000847B4
		// (set) Token: 0x06001A39 RID: 6713 RVA: 0x000865DC File Offset: 0x000847DC
		public unsafe bool m_quoted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieTokenizer.NativeFieldInfoPtr_m_quoted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieTokenizer.NativeFieldInfoPtr_m_quoted)) = value;
			}
		}

		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x06001A3A RID: 6714 RVA: 0x00086600 File Offset: 0x00084800
		// (set) Token: 0x06001A3B RID: 6715 RVA: 0x00086628 File Offset: 0x00084828
		public unsafe int m_start
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieTokenizer.NativeFieldInfoPtr_m_start);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieTokenizer.NativeFieldInfoPtr_m_start)) = value;
			}
		}

		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x06001A3C RID: 6716 RVA: 0x0008664C File Offset: 0x0008484C
		// (set) Token: 0x06001A3D RID: 6717 RVA: 0x00086674 File Offset: 0x00084874
		public unsafe CookieToken m_token
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieTokenizer.NativeFieldInfoPtr_m_token);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieTokenizer.NativeFieldInfoPtr_m_token)) = value;
			}
		}

		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x06001A3E RID: 6718 RVA: 0x00086698 File Offset: 0x00084898
		// (set) Token: 0x06001A3F RID: 6719 RVA: 0x000866C0 File Offset: 0x000848C0
		public unsafe int m_tokenLength
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieTokenizer.NativeFieldInfoPtr_m_tokenLength);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieTokenizer.NativeFieldInfoPtr_m_tokenLength)) = value;
			}
		}

		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x06001A40 RID: 6720 RVA: 0x000866E4 File Offset: 0x000848E4
		// (set) Token: 0x06001A41 RID: 6721 RVA: 0x0008670D File Offset: 0x0008490D
		public unsafe string m_tokenStream
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieTokenizer.NativeFieldInfoPtr_m_tokenStream);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieTokenizer.NativeFieldInfoPtr_m_tokenStream), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x06001A42 RID: 6722 RVA: 0x00086734 File Offset: 0x00084934
		// (set) Token: 0x06001A43 RID: 6723 RVA: 0x0008675D File Offset: 0x0008495D
		public unsafe string m_value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieTokenizer.NativeFieldInfoPtr_m_value);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieTokenizer.NativeFieldInfoPtr_m_value), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x06001A44 RID: 6724 RVA: 0x00086784 File Offset: 0x00084984
		// (set) Token: 0x06001A45 RID: 6725 RVA: 0x000867AF File Offset: 0x000849AF
		public unsafe static Il2CppReferenceArray<CookieTokenizer.RecognizedAttribute> RecognizedAttributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CookieTokenizer.NativeFieldInfoPtr_RecognizedAttributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CookieTokenizer.RecognizedAttribute>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CookieTokenizer.NativeFieldInfoPtr_RecognizedAttributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x06001A46 RID: 6726 RVA: 0x000867C4 File Offset: 0x000849C4
		// (set) Token: 0x06001A47 RID: 6727 RVA: 0x000867EF File Offset: 0x000849EF
		public unsafe static Il2CppReferenceArray<CookieTokenizer.RecognizedAttribute> RecognizedServerAttributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CookieTokenizer.NativeFieldInfoPtr_RecognizedServerAttributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CookieTokenizer.RecognizedAttribute>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CookieTokenizer.NativeFieldInfoPtr_RecognizedServerAttributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040015A0 RID: 5536
		private static readonly IntPtr NativeFieldInfoPtr_m_eofCookie;

		// Token: 0x040015A1 RID: 5537
		private static readonly IntPtr NativeFieldInfoPtr_m_index;

		// Token: 0x040015A2 RID: 5538
		private static readonly IntPtr NativeFieldInfoPtr_m_length;

		// Token: 0x040015A3 RID: 5539
		private static readonly IntPtr NativeFieldInfoPtr_m_name;

		// Token: 0x040015A4 RID: 5540
		private static readonly IntPtr NativeFieldInfoPtr_m_quoted;

		// Token: 0x040015A5 RID: 5541
		private static readonly IntPtr NativeFieldInfoPtr_m_start;

		// Token: 0x040015A6 RID: 5542
		private static readonly IntPtr NativeFieldInfoPtr_m_token;

		// Token: 0x040015A7 RID: 5543
		private static readonly IntPtr NativeFieldInfoPtr_m_tokenLength;

		// Token: 0x040015A8 RID: 5544
		private static readonly IntPtr NativeFieldInfoPtr_m_tokenStream;

		// Token: 0x040015A9 RID: 5545
		private static readonly IntPtr NativeFieldInfoPtr_m_value;

		// Token: 0x040015AA RID: 5546
		private static readonly IntPtr NativeFieldInfoPtr_RecognizedAttributes;

		// Token: 0x040015AB RID: 5547
		private static readonly IntPtr NativeFieldInfoPtr_RecognizedServerAttributes;

		// Token: 0x040015AC RID: 5548
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_0;

		// Token: 0x040015AD RID: 5549
		private static readonly IntPtr NativeMethodInfoPtr_get_EndOfCookie_Internal_get_Boolean_0;

		// Token: 0x040015AE RID: 5550
		private static readonly IntPtr NativeMethodInfoPtr_set_EndOfCookie_Internal_set_Void_Boolean_0;

		// Token: 0x040015AF RID: 5551
		private static readonly IntPtr NativeMethodInfoPtr_get_Eof_Internal_get_Boolean_0;

		// Token: 0x040015B0 RID: 5552
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Internal_get_String_0;

		// Token: 0x040015B1 RID: 5553
		private static readonly IntPtr NativeMethodInfoPtr_set_Name_Internal_set_Void_String_0;

		// Token: 0x040015B2 RID: 5554
		private static readonly IntPtr NativeMethodInfoPtr_get_Quoted_Internal_get_Boolean_0;

		// Token: 0x040015B3 RID: 5555
		private static readonly IntPtr NativeMethodInfoPtr_set_Quoted_Internal_set_Void_Boolean_0;

		// Token: 0x040015B4 RID: 5556
		private static readonly IntPtr NativeMethodInfoPtr_get_Token_Internal_get_CookieToken_0;

		// Token: 0x040015B5 RID: 5557
		private static readonly IntPtr NativeMethodInfoPtr_set_Token_Internal_set_Void_CookieToken_0;

		// Token: 0x040015B6 RID: 5558
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Internal_get_String_0;

		// Token: 0x040015B7 RID: 5559
		private static readonly IntPtr NativeMethodInfoPtr_set_Value_Internal_set_Void_String_0;

		// Token: 0x040015B8 RID: 5560
		private static readonly IntPtr NativeMethodInfoPtr_Extract_Internal_String_0;

		// Token: 0x040015B9 RID: 5561
		private static readonly IntPtr NativeMethodInfoPtr_FindNext_Internal_CookieToken_Boolean_Boolean_0;

		// Token: 0x040015BA RID: 5562
		private static readonly IntPtr NativeMethodInfoPtr_Next_Internal_CookieToken_Boolean_Boolean_0;

		// Token: 0x040015BB RID: 5563
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Internal_Void_0;

		// Token: 0x040015BC RID: 5564
		private static readonly IntPtr NativeMethodInfoPtr_TokenFromName_Internal_CookieToken_Boolean_0;

		// Token: 0x020001C9 RID: 457
		public sealed class RecognizedAttribute : ValueType
		{
			// Token: 0x06001A48 RID: 6728 RVA: 0x00086804 File Offset: 0x00084A04
			[CallerCount(24)]
			[CachedScanResults(RefRangeStart = 560081, RefRangeEnd = 560105, XrefRangeStart = 560081, XrefRangeEnd = 560105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RecognizedAttribute(string name, CookieToken token)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CookieTokenizer.RecognizedAttribute>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref token;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieTokenizer.RecognizedAttribute.NativeMethodInfoPtr__ctor_Internal_Void_String_CookieToken_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170007F6 RID: 2038
			// (get) Token: 0x06001A49 RID: 6729 RVA: 0x00086880 File Offset: 0x00084A80
			public unsafe CookieToken Token
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieTokenizer.RecognizedAttribute.NativeMethodInfoPtr_get_Token_Internal_get_CookieToken_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001A4A RID: 6730 RVA: 0x000868D8 File Offset: 0x00084AD8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 594340, XrefRangeEnd = 594341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool IsEqualTo(string value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieTokenizer.RecognizedAttribute.NativeMethodInfoPtr_IsEqualTo_Internal_Boolean_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001A4B RID: 6731 RVA: 0x00086944 File Offset: 0x00084B44
			// Note: this type is marked as 'beforefieldinit'.
			static RecognizedAttribute()
			{
				Il2CppClassPointerStore<CookieTokenizer.RecognizedAttribute>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CookieTokenizer>.NativeClassPtr, "RecognizedAttribute");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CookieTokenizer.RecognizedAttribute>.NativeClassPtr);
				CookieTokenizer.RecognizedAttribute.NativeFieldInfoPtr_m_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CookieTokenizer.RecognizedAttribute>.NativeClassPtr, "m_name");
				CookieTokenizer.RecognizedAttribute.NativeFieldInfoPtr_m_token = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CookieTokenizer.RecognizedAttribute>.NativeClassPtr, "m_token");
				CookieTokenizer.RecognizedAttribute.NativeMethodInfoPtr__ctor_Internal_Void_String_CookieToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieTokenizer.RecognizedAttribute>.NativeClassPtr, 100666662);
				CookieTokenizer.RecognizedAttribute.NativeMethodInfoPtr_get_Token_Internal_get_CookieToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieTokenizer.RecognizedAttribute>.NativeClassPtr, 100666663);
				CookieTokenizer.RecognizedAttribute.NativeMethodInfoPtr_IsEqualTo_Internal_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieTokenizer.RecognizedAttribute>.NativeClassPtr, 100666664);
			}

			// Token: 0x06001A4C RID: 6732 RVA: 0x000042F3 File Offset: 0x000024F3
			public RecognizedAttribute(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001A4D RID: 6733 RVA: 0x000869D3 File Offset: 0x00084BD3
			public RecognizedAttribute()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CookieTokenizer.RecognizedAttribute>.NativeClassPtr))
			{
			}

			// Token: 0x170007F4 RID: 2036
			// (get) Token: 0x06001A4E RID: 6734 RVA: 0x000869E8 File Offset: 0x00084BE8
			// (set) Token: 0x06001A4F RID: 6735 RVA: 0x00086A11 File Offset: 0x00084C11
			public unsafe string m_name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieTokenizer.RecognizedAttribute.NativeFieldInfoPtr_m_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieTokenizer.RecognizedAttribute.NativeFieldInfoPtr_m_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170007F5 RID: 2037
			// (get) Token: 0x06001A50 RID: 6736 RVA: 0x00086A38 File Offset: 0x00084C38
			// (set) Token: 0x06001A51 RID: 6737 RVA: 0x00086A60 File Offset: 0x00084C60
			public unsafe CookieToken m_token
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieTokenizer.RecognizedAttribute.NativeFieldInfoPtr_m_token);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieTokenizer.RecognizedAttribute.NativeFieldInfoPtr_m_token)) = value;
				}
			}

			// Token: 0x040015BD RID: 5565
			private static readonly IntPtr NativeFieldInfoPtr_m_name;

			// Token: 0x040015BE RID: 5566
			private static readonly IntPtr NativeFieldInfoPtr_m_token;

			// Token: 0x040015BF RID: 5567
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_CookieToken_0;

			// Token: 0x040015C0 RID: 5568
			private static readonly IntPtr NativeMethodInfoPtr_get_Token_Internal_get_CookieToken_0;

			// Token: 0x040015C1 RID: 5569
			private static readonly IntPtr NativeMethodInfoPtr_IsEqualTo_Internal_Boolean_String_0;
		}
	}
}
