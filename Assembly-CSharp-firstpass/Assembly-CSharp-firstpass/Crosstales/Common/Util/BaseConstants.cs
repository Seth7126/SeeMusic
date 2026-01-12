using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Text.RegularExpressions;

namespace Crosstales.Common.Util
{
	// Token: 0x02000087 RID: 135
	public class BaseConstants : Object
	{
		// Token: 0x17000313 RID: 787
		// (get) Token: 0x060008A6 RID: 2214 RVA: 0x00029564 File Offset: 0x00027764
		public unsafe static Regex REGEX_LINEENDINGS
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1036670, RefRangeEnd = 1036671, XrefRangeStart = 1036655, XrefRangeEnd = 1036670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseConstants.NativeMethodInfoPtr_get_REGEX_LINEENDINGS_Public_Static_get_Regex_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Regex>(intPtr3) : null;
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x060008A7 RID: 2215 RVA: 0x000295AC File Offset: 0x000277AC
		public unsafe static Regex REGEX_EMAIL
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036671, XrefRangeEnd = 1036686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseConstants.NativeMethodInfoPtr_get_REGEX_EMAIL_Public_Static_get_Regex_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Regex>(intPtr3) : null;
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x060008A8 RID: 2216 RVA: 0x000295F4 File Offset: 0x000277F4
		public unsafe static Regex REGEX_CREDITCARD
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036686, XrefRangeEnd = 1036701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseConstants.NativeMethodInfoPtr_get_REGEX_CREDITCARD_Public_Static_get_Regex_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Regex>(intPtr3) : null;
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x060008A9 RID: 2217 RVA: 0x0002963C File Offset: 0x0002783C
		public unsafe static Regex REGEX_URL_WEB
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036701, XrefRangeEnd = 1036716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseConstants.NativeMethodInfoPtr_get_REGEX_URL_WEB_Public_Static_get_Regex_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Regex>(intPtr3) : null;
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x060008AA RID: 2218 RVA: 0x00029684 File Offset: 0x00027884
		public unsafe static Regex REGEX_IP_ADDRESS
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036716, XrefRangeEnd = 1036731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseConstants.NativeMethodInfoPtr_get_REGEX_IP_ADDRESS_Public_Static_get_Regex_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Regex>(intPtr3) : null;
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x060008AB RID: 2219 RVA: 0x000296CC File Offset: 0x000278CC
		public unsafe static Regex REGEX_INVALID_CHARS
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036731, XrefRangeEnd = 1036746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseConstants.NativeMethodInfoPtr_get_REGEX_INVALID_CHARS_Public_Static_get_Regex_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Regex>(intPtr3) : null;
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x060008AC RID: 2220 RVA: 0x00029714 File Offset: 0x00027914
		public unsafe static Regex REGEX_ALPHANUMERIC
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036746, XrefRangeEnd = 1036761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseConstants.NativeMethodInfoPtr_get_REGEX_ALPHANUMERIC_Public_Static_get_Regex_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Regex>(intPtr3) : null;
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x060008AD RID: 2221 RVA: 0x0002975C File Offset: 0x0002795C
		public unsafe static Regex REGEX_CLEAN_SPACES
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1036776, RefRangeEnd = 1036777, XrefRangeStart = 1036761, XrefRangeEnd = 1036776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseConstants.NativeMethodInfoPtr_get_REGEX_CLEAN_SPACES_Public_Static_get_Regex_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Regex>(intPtr3) : null;
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x060008AE RID: 2222 RVA: 0x000297A4 File Offset: 0x000279A4
		public unsafe static Regex REGEX_CLEAN_TAGS
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1036792, RefRangeEnd = 1036793, XrefRangeStart = 1036777, XrefRangeEnd = 1036792, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseConstants.NativeMethodInfoPtr_get_REGEX_CLEAN_TAGS_Public_Static_get_Regex_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Regex>(intPtr3) : null;
			}
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x060008AF RID: 2223 RVA: 0x000297EC File Offset: 0x000279EC
		public unsafe static Regex REGEX_DRIVE_LETTERS
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036793, XrefRangeEnd = 1036808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseConstants.NativeMethodInfoPtr_get_REGEX_DRIVE_LETTERS_Public_Static_get_Regex_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Regex>(intPtr3) : null;
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x060008B0 RID: 2224 RVA: 0x00029834 File Offset: 0x00027A34
		public unsafe static Regex REGEX_FILE
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036808, XrefRangeEnd = 1036823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseConstants.NativeMethodInfoPtr_get_REGEX_FILE_Public_Static_get_Regex_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Regex>(intPtr3) : null;
			}
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x060008B1 RID: 2225 RVA: 0x0002987C File Offset: 0x00027A7C
		public unsafe static string PREFIX_FILE
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036823, XrefRangeEnd = 1036836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseConstants.NativeMethodInfoPtr_get_PREFIX_FILE_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x060008B2 RID: 2226 RVA: 0x000298B8 File Offset: 0x00027AB8
		public unsafe static string APPLICATION_PATH
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036836, XrefRangeEnd = 1036844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseConstants.NativeMethodInfoPtr_get_APPLICATION_PATH_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060008B3 RID: 2227 RVA: 0x000298F4 File Offset: 0x00027AF4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BaseConstants()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseConstants.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x00029940 File Offset: 0x00027B40
		// Note: this type is marked as 'beforefieldinit'.
		static BaseConstants()
		{
			Il2CppClassPointerStore<BaseConstants>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Crosstales.Common.Util", "BaseConstants");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr);
			BaseConstants.NativeFieldInfoPtr_COMMON_VERSION = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "COMMON_VERSION");
			BaseConstants.NativeFieldInfoPtr_COMMON_BUILD = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "COMMON_BUILD");
			BaseConstants.NativeFieldInfoPtr_COMMON_CHANGED = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "COMMON_CHANGED");
			BaseConstants.NativeFieldInfoPtr_ASSET_AUTHOR = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "ASSET_AUTHOR");
			BaseConstants.NativeFieldInfoPtr_ASSET_AUTHOR_URL = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "ASSET_AUTHOR_URL");
			BaseConstants.NativeFieldInfoPtr_ASSET_CT_URL = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "ASSET_CT_URL");
			BaseConstants.NativeFieldInfoPtr_ASSET_SOCIAL_DISCORD = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "ASSET_SOCIAL_DISCORD");
			BaseConstants.NativeFieldInfoPtr_ASSET_SOCIAL_FACEBOOK = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "ASSET_SOCIAL_FACEBOOK");
			BaseConstants.NativeFieldInfoPtr_ASSET_SOCIAL_TWITTER = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "ASSET_SOCIAL_TWITTER");
			BaseConstants.NativeFieldInfoPtr_ASSET_SOCIAL_YOUTUBE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "ASSET_SOCIAL_YOUTUBE");
			BaseConstants.NativeFieldInfoPtr_ASSET_SOCIAL_LINKEDIN = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "ASSET_SOCIAL_LINKEDIN");
			BaseConstants.NativeFieldInfoPtr_ASSET_3P_PLAYMAKER = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "ASSET_3P_PLAYMAKER");
			BaseConstants.NativeFieldInfoPtr_ASSET_3P_VOLUMETRIC_AUDIO = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "ASSET_3P_VOLUMETRIC_AUDIO");
			BaseConstants.NativeFieldInfoPtr_ASSET_3P_ROCKTOMATE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "ASSET_3P_ROCKTOMATE");
			BaseConstants.NativeFieldInfoPtr_ASSET_3P_RTFB = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "ASSET_3P_RTFB");
			BaseConstants.NativeFieldInfoPtr_ASSET_BWF = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "ASSET_BWF");
			BaseConstants.NativeFieldInfoPtr_ASSET_DJ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "ASSET_DJ");
			BaseConstants.NativeFieldInfoPtr_ASSET_FB = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "ASSET_FB");
			BaseConstants.NativeFieldInfoPtr_ASSET_OC = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "ASSET_OC");
			BaseConstants.NativeFieldInfoPtr_ASSET_RADIO = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "ASSET_RADIO");
			BaseConstants.NativeFieldInfoPtr_ASSET_RTV = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "ASSET_RTV");
			BaseConstants.NativeFieldInfoPtr_ASSET_TB = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "ASSET_TB");
			BaseConstants.NativeFieldInfoPtr_ASSET_TPB = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "ASSET_TPB");
			BaseConstants.NativeFieldInfoPtr_ASSET_TPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "ASSET_TPS");
			BaseConstants.NativeFieldInfoPtr_ASSET_TR = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "ASSET_TR");
			BaseConstants.NativeFieldInfoPtr_FACTOR_KB = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "FACTOR_KB");
			BaseConstants.NativeFieldInfoPtr_FACTOR_MB = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "FACTOR_MB");
			BaseConstants.NativeFieldInfoPtr_FACTOR_GB = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "FACTOR_GB");
			BaseConstants.NativeFieldInfoPtr_FLOAT_32768 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "FLOAT_32768");
			BaseConstants.NativeFieldInfoPtr_FLOAT_TOLERANCE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "FLOAT_TOLERANCE");
			BaseConstants.NativeFieldInfoPtr_FORMAT_TWO_DECIMAL_PLACES = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "FORMAT_TWO_DECIMAL_PLACES");
			BaseConstants.NativeFieldInfoPtr_FORMAT_NO_DECIMAL_PLACES = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "FORMAT_NO_DECIMAL_PLACES");
			BaseConstants.NativeFieldInfoPtr_FORMAT_PERCENT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "FORMAT_PERCENT");
			BaseConstants.NativeFieldInfoPtr_DEFAULT_DEBUG = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "DEFAULT_DEBUG");
			BaseConstants.NativeFieldInfoPtr_PATH_DELIMITER_WINDOWS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "PATH_DELIMITER_WINDOWS");
			BaseConstants.NativeFieldInfoPtr_PATH_DELIMITER_UNIX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "PATH_DELIMITER_UNIX");
			BaseConstants.NativeFieldInfoPtr__regexLineEndings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "_regexLineEndings");
			BaseConstants.NativeFieldInfoPtr__regexEmail = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "_regexEmail");
			BaseConstants.NativeFieldInfoPtr__regexCreditCard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "_regexCreditCard");
			BaseConstants.NativeFieldInfoPtr__regexUrlWeb = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "_regexUrlWeb");
			BaseConstants.NativeFieldInfoPtr__regexIPAddress = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "_regexIPAddress");
			BaseConstants.NativeFieldInfoPtr__regexInvalidChars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "_regexInvalidChars");
			BaseConstants.NativeFieldInfoPtr__regexAlpha = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "_regexAlpha");
			BaseConstants.NativeFieldInfoPtr__regexCleanSpace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "_regexCleanSpace");
			BaseConstants.NativeFieldInfoPtr__regexCleanTags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "_regexCleanTags");
			BaseConstants.NativeFieldInfoPtr__regexDriveLetters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "_regexDriveLetters");
			BaseConstants.NativeFieldInfoPtr__regexFile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "_regexFile");
			BaseConstants.NativeFieldInfoPtr_ALPHABET_LATIN_UPPERCASE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "ALPHABET_LATIN_UPPERCASE");
			BaseConstants.NativeFieldInfoPtr_ALPHABET_LATIN_LOWERCASE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "ALPHABET_LATIN_LOWERCASE");
			BaseConstants.NativeFieldInfoPtr_ALPHABET_EXT_UPPERCASE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "ALPHABET_EXT_UPPERCASE");
			BaseConstants.NativeFieldInfoPtr_ALPHABET_EXT_LOWERCASE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "ALPHABET_EXT_LOWERCASE");
			BaseConstants.NativeFieldInfoPtr_ALPHABET_LATIN = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "ALPHABET_LATIN");
			BaseConstants.NativeFieldInfoPtr_field_Public_Static_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "NUMBERS");
			BaseConstants.NativeFieldInfoPtr_field_Public_Static_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "SIGNS");
			BaseConstants.NativeFieldInfoPtr_DEV_DEBUG = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "DEV_DEBUG");
			BaseConstants.NativeFieldInfoPtr_TEXT_TOSTRING_START = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "TEXT_TOSTRING_START");
			BaseConstants.NativeFieldInfoPtr_TEXT_TOSTRING_END = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "TEXT_TOSTRING_END");
			BaseConstants.NativeFieldInfoPtr_TEXT_TOSTRING_DELIMITER = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "TEXT_TOSTRING_DELIMITER");
			BaseConstants.NativeFieldInfoPtr_TEXT_TOSTRING_DELIMITER_END = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "TEXT_TOSTRING_DELIMITER_END");
			BaseConstants.NativeFieldInfoPtr_PREFIX_HTTP = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "PREFIX_HTTP");
			BaseConstants.NativeFieldInfoPtr_PREFIX_HTTPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "PREFIX_HTTPS");
			BaseConstants.NativeFieldInfoPtr_PROCESS_KILL_TIME = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "PROCESS_KILL_TIME");
			BaseConstants.NativeFieldInfoPtr_CMD_WINDOWS_PATH = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "CMD_WINDOWS_PATH");
			BaseConstants.NativeFieldInfoPtr_SHOW_BWF_BANNER = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "SHOW_BWF_BANNER");
			BaseConstants.NativeFieldInfoPtr_SHOW_DJ_BANNER = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "SHOW_DJ_BANNER");
			BaseConstants.NativeFieldInfoPtr_SHOW_FB_BANNER = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "SHOW_FB_BANNER");
			BaseConstants.NativeFieldInfoPtr_SHOW_OC_BANNER = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "SHOW_OC_BANNER");
			BaseConstants.NativeFieldInfoPtr_SHOW_RADIO_BANNER = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "SHOW_RADIO_BANNER");
			BaseConstants.NativeFieldInfoPtr_SHOW_RTV_BANNER = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "SHOW_RTV_BANNER");
			BaseConstants.NativeFieldInfoPtr_SHOW_TB_BANNER = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "SHOW_TB_BANNER");
			BaseConstants.NativeFieldInfoPtr_SHOW_TPB_BANNER = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "SHOW_TPB_BANNER");
			BaseConstants.NativeFieldInfoPtr_SHOW_TPS_BANNER = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "SHOW_TPS_BANNER");
			BaseConstants.NativeFieldInfoPtr_SHOW_TR_BANNER = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, "SHOW_TR_BANNER");
			BaseConstants.NativeMethodInfoPtr_get_REGEX_LINEENDINGS_Public_Static_get_Regex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, 100664198);
			BaseConstants.NativeMethodInfoPtr_get_REGEX_EMAIL_Public_Static_get_Regex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, 100664199);
			BaseConstants.NativeMethodInfoPtr_get_REGEX_CREDITCARD_Public_Static_get_Regex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, 100664200);
			BaseConstants.NativeMethodInfoPtr_get_REGEX_URL_WEB_Public_Static_get_Regex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, 100664201);
			BaseConstants.NativeMethodInfoPtr_get_REGEX_IP_ADDRESS_Public_Static_get_Regex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, 100664202);
			BaseConstants.NativeMethodInfoPtr_get_REGEX_INVALID_CHARS_Public_Static_get_Regex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, 100664203);
			BaseConstants.NativeMethodInfoPtr_get_REGEX_ALPHANUMERIC_Public_Static_get_Regex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, 100664204);
			BaseConstants.NativeMethodInfoPtr_get_REGEX_CLEAN_SPACES_Public_Static_get_Regex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, 100664205);
			BaseConstants.NativeMethodInfoPtr_get_REGEX_CLEAN_TAGS_Public_Static_get_Regex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, 100664206);
			BaseConstants.NativeMethodInfoPtr_get_REGEX_DRIVE_LETTERS_Public_Static_get_Regex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, 100664207);
			BaseConstants.NativeMethodInfoPtr_get_REGEX_FILE_Public_Static_get_Regex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, 100664208);
			BaseConstants.NativeMethodInfoPtr_get_PREFIX_FILE_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, 100664209);
			BaseConstants.NativeMethodInfoPtr_get_APPLICATION_PATH_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, 100664210);
			BaseConstants.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseConstants>.NativeClassPtr, 100664211);
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x000027A0 File Offset: 0x000009A0
		public BaseConstants(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x060008B6 RID: 2230 RVA: 0x0002A03C File Offset: 0x0002823C
		// (set) Token: 0x060008B7 RID: 2231 RVA: 0x0002A05C File Offset: 0x0002825C
		public unsafe static string COMMON_VERSION
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_COMMON_VERSION, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_COMMON_VERSION, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x060008B8 RID: 2232 RVA: 0x0002A074 File Offset: 0x00028274
		// (set) Token: 0x060008B9 RID: 2233 RVA: 0x0002A092 File Offset: 0x00028292
		public unsafe static int COMMON_BUILD
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_COMMON_BUILD, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_COMMON_BUILD, (void*)(&value));
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x060008BA RID: 2234 RVA: 0x0002A0A4 File Offset: 0x000282A4
		// (set) Token: 0x060008BB RID: 2235 RVA: 0x0002A0C2 File Offset: 0x000282C2
		public unsafe static DateTime COMMON_CHANGED
		{
			get
			{
				DateTime dateTime;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_COMMON_CHANGED, (void*)(&dateTime));
				return dateTime;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_COMMON_CHANGED, (void*)(&value));
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x060008BC RID: 2236 RVA: 0x0002A0D4 File Offset: 0x000282D4
		// (set) Token: 0x060008BD RID: 2237 RVA: 0x0002A0F4 File Offset: 0x000282F4
		public unsafe static string ASSET_AUTHOR
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_ASSET_AUTHOR, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_ASSET_AUTHOR, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x060008BE RID: 2238 RVA: 0x0002A10C File Offset: 0x0002830C
		// (set) Token: 0x060008BF RID: 2239 RVA: 0x0002A12C File Offset: 0x0002832C
		public unsafe static string ASSET_AUTHOR_URL
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_ASSET_AUTHOR_URL, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_ASSET_AUTHOR_URL, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x060008C0 RID: 2240 RVA: 0x0002A144 File Offset: 0x00028344
		// (set) Token: 0x060008C1 RID: 2241 RVA: 0x0002A164 File Offset: 0x00028364
		public unsafe static string ASSET_CT_URL
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_ASSET_CT_URL, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_ASSET_CT_URL, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x060008C2 RID: 2242 RVA: 0x0002A17C File Offset: 0x0002837C
		// (set) Token: 0x060008C3 RID: 2243 RVA: 0x0002A19C File Offset: 0x0002839C
		public unsafe static string ASSET_SOCIAL_DISCORD
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_ASSET_SOCIAL_DISCORD, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_ASSET_SOCIAL_DISCORD, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x060008C4 RID: 2244 RVA: 0x0002A1B4 File Offset: 0x000283B4
		// (set) Token: 0x060008C5 RID: 2245 RVA: 0x0002A1D4 File Offset: 0x000283D4
		public unsafe static string ASSET_SOCIAL_FACEBOOK
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_ASSET_SOCIAL_FACEBOOK, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_ASSET_SOCIAL_FACEBOOK, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x060008C6 RID: 2246 RVA: 0x0002A1EC File Offset: 0x000283EC
		// (set) Token: 0x060008C7 RID: 2247 RVA: 0x0002A20C File Offset: 0x0002840C
		public unsafe static string ASSET_SOCIAL_TWITTER
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_ASSET_SOCIAL_TWITTER, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_ASSET_SOCIAL_TWITTER, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x060008C8 RID: 2248 RVA: 0x0002A224 File Offset: 0x00028424
		// (set) Token: 0x060008C9 RID: 2249 RVA: 0x0002A244 File Offset: 0x00028444
		public unsafe static string ASSET_SOCIAL_YOUTUBE
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_ASSET_SOCIAL_YOUTUBE, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_ASSET_SOCIAL_YOUTUBE, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x060008CA RID: 2250 RVA: 0x0002A25C File Offset: 0x0002845C
		// (set) Token: 0x060008CB RID: 2251 RVA: 0x0002A27C File Offset: 0x0002847C
		public unsafe static string ASSET_SOCIAL_LINKEDIN
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_ASSET_SOCIAL_LINKEDIN, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_ASSET_SOCIAL_LINKEDIN, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x060008CC RID: 2252 RVA: 0x0002A294 File Offset: 0x00028494
		// (set) Token: 0x060008CD RID: 2253 RVA: 0x0002A2B4 File Offset: 0x000284B4
		public unsafe static string ASSET_3P_PLAYMAKER
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_ASSET_3P_PLAYMAKER, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_ASSET_3P_PLAYMAKER, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x060008CE RID: 2254 RVA: 0x0002A2CC File Offset: 0x000284CC
		// (set) Token: 0x060008CF RID: 2255 RVA: 0x0002A2EC File Offset: 0x000284EC
		public unsafe static string ASSET_3P_VOLUMETRIC_AUDIO
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_ASSET_3P_VOLUMETRIC_AUDIO, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_ASSET_3P_VOLUMETRIC_AUDIO, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x060008D0 RID: 2256 RVA: 0x0002A304 File Offset: 0x00028504
		// (set) Token: 0x060008D1 RID: 2257 RVA: 0x0002A324 File Offset: 0x00028524
		public unsafe static string ASSET_3P_ROCKTOMATE
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_ASSET_3P_ROCKTOMATE, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_ASSET_3P_ROCKTOMATE, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x060008D2 RID: 2258 RVA: 0x0002A33C File Offset: 0x0002853C
		// (set) Token: 0x060008D3 RID: 2259 RVA: 0x0002A35C File Offset: 0x0002855C
		public unsafe static string ASSET_3P_RTFB
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_ASSET_3P_RTFB, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_ASSET_3P_RTFB, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x060008D4 RID: 2260 RVA: 0x0002A374 File Offset: 0x00028574
		// (set) Token: 0x060008D5 RID: 2261 RVA: 0x0002A394 File Offset: 0x00028594
		public unsafe static string ASSET_BWF
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_ASSET_BWF, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_ASSET_BWF, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x060008D6 RID: 2262 RVA: 0x0002A3AC File Offset: 0x000285AC
		// (set) Token: 0x060008D7 RID: 2263 RVA: 0x0002A3CC File Offset: 0x000285CC
		public unsafe static string ASSET_DJ
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_ASSET_DJ, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_ASSET_DJ, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x060008D8 RID: 2264 RVA: 0x0002A3E4 File Offset: 0x000285E4
		// (set) Token: 0x060008D9 RID: 2265 RVA: 0x0002A404 File Offset: 0x00028604
		public unsafe static string ASSET_FB
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_ASSET_FB, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_ASSET_FB, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x060008DA RID: 2266 RVA: 0x0002A41C File Offset: 0x0002861C
		// (set) Token: 0x060008DB RID: 2267 RVA: 0x0002A43C File Offset: 0x0002863C
		public unsafe static string ASSET_OC
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_ASSET_OC, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_ASSET_OC, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x060008DC RID: 2268 RVA: 0x0002A454 File Offset: 0x00028654
		// (set) Token: 0x060008DD RID: 2269 RVA: 0x0002A474 File Offset: 0x00028674
		public unsafe static string ASSET_RADIO
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_ASSET_RADIO, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_ASSET_RADIO, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x060008DE RID: 2270 RVA: 0x0002A48C File Offset: 0x0002868C
		// (set) Token: 0x060008DF RID: 2271 RVA: 0x0002A4AC File Offset: 0x000286AC
		public unsafe static string ASSET_RTV
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_ASSET_RTV, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_ASSET_RTV, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x060008E0 RID: 2272 RVA: 0x0002A4C4 File Offset: 0x000286C4
		// (set) Token: 0x060008E1 RID: 2273 RVA: 0x0002A4E4 File Offset: 0x000286E4
		public unsafe static string ASSET_TB
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_ASSET_TB, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_ASSET_TB, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x060008E2 RID: 2274 RVA: 0x0002A4FC File Offset: 0x000286FC
		// (set) Token: 0x060008E3 RID: 2275 RVA: 0x0002A51C File Offset: 0x0002871C
		public unsafe static string ASSET_TPB
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_ASSET_TPB, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_ASSET_TPB, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x060008E4 RID: 2276 RVA: 0x0002A534 File Offset: 0x00028734
		// (set) Token: 0x060008E5 RID: 2277 RVA: 0x0002A554 File Offset: 0x00028754
		public unsafe static string ASSET_TPS
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_ASSET_TPS, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_ASSET_TPS, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x060008E6 RID: 2278 RVA: 0x0002A56C File Offset: 0x0002876C
		// (set) Token: 0x060008E7 RID: 2279 RVA: 0x0002A58C File Offset: 0x0002878C
		public unsafe static string ASSET_TR
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_ASSET_TR, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_ASSET_TR, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x060008E8 RID: 2280 RVA: 0x0002A5A4 File Offset: 0x000287A4
		// (set) Token: 0x060008E9 RID: 2281 RVA: 0x0002A5C2 File Offset: 0x000287C2
		public unsafe static int FACTOR_KB
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_FACTOR_KB, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_FACTOR_KB, (void*)(&value));
			}
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x060008EA RID: 2282 RVA: 0x0002A5D4 File Offset: 0x000287D4
		// (set) Token: 0x060008EB RID: 2283 RVA: 0x0002A5F2 File Offset: 0x000287F2
		public unsafe static int FACTOR_MB
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_FACTOR_MB, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_FACTOR_MB, (void*)(&value));
			}
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x060008EC RID: 2284 RVA: 0x0002A604 File Offset: 0x00028804
		// (set) Token: 0x060008ED RID: 2285 RVA: 0x0002A622 File Offset: 0x00028822
		public unsafe static int FACTOR_GB
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_FACTOR_GB, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_FACTOR_GB, (void*)(&value));
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x060008EE RID: 2286 RVA: 0x0002A634 File Offset: 0x00028834
		// (set) Token: 0x060008EF RID: 2287 RVA: 0x0002A652 File Offset: 0x00028852
		public unsafe static float FLOAT_32768
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_FLOAT_32768, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_FLOAT_32768, (void*)(&value));
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x060008F0 RID: 2288 RVA: 0x0002A664 File Offset: 0x00028864
		// (set) Token: 0x060008F1 RID: 2289 RVA: 0x0002A682 File Offset: 0x00028882
		public unsafe static float FLOAT_TOLERANCE
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_FLOAT_TOLERANCE, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_FLOAT_TOLERANCE, (void*)(&value));
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x060008F2 RID: 2290 RVA: 0x0002A694 File Offset: 0x00028894
		// (set) Token: 0x060008F3 RID: 2291 RVA: 0x0002A6B4 File Offset: 0x000288B4
		public unsafe static string FORMAT_TWO_DECIMAL_PLACES
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_FORMAT_TWO_DECIMAL_PLACES, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_FORMAT_TWO_DECIMAL_PLACES, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x060008F4 RID: 2292 RVA: 0x0002A6CC File Offset: 0x000288CC
		// (set) Token: 0x060008F5 RID: 2293 RVA: 0x0002A6EC File Offset: 0x000288EC
		public unsafe static string FORMAT_NO_DECIMAL_PLACES
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_FORMAT_NO_DECIMAL_PLACES, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_FORMAT_NO_DECIMAL_PLACES, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x060008F6 RID: 2294 RVA: 0x0002A704 File Offset: 0x00028904
		// (set) Token: 0x060008F7 RID: 2295 RVA: 0x0002A724 File Offset: 0x00028924
		public unsafe static string FORMAT_PERCENT
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_FORMAT_PERCENT, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_FORMAT_PERCENT, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x060008F8 RID: 2296 RVA: 0x0002A73C File Offset: 0x0002893C
		// (set) Token: 0x060008F9 RID: 2297 RVA: 0x0002A75A File Offset: 0x0002895A
		public unsafe static bool DEFAULT_DEBUG
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_DEFAULT_DEBUG, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_DEFAULT_DEBUG, (void*)(&value));
			}
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x060008FA RID: 2298 RVA: 0x0002A76C File Offset: 0x0002896C
		// (set) Token: 0x060008FB RID: 2299 RVA: 0x0002A78C File Offset: 0x0002898C
		public unsafe static string PATH_DELIMITER_WINDOWS
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_PATH_DELIMITER_WINDOWS, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_PATH_DELIMITER_WINDOWS, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x060008FC RID: 2300 RVA: 0x0002A7A4 File Offset: 0x000289A4
		// (set) Token: 0x060008FD RID: 2301 RVA: 0x0002A7C4 File Offset: 0x000289C4
		public unsafe static string PATH_DELIMITER_UNIX
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_PATH_DELIMITER_UNIX, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_PATH_DELIMITER_UNIX, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x060008FE RID: 2302 RVA: 0x0002A7DC File Offset: 0x000289DC
		// (set) Token: 0x060008FF RID: 2303 RVA: 0x0002A807 File Offset: 0x00028A07
		public unsafe static Regex _regexLineEndings
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr__regexLineEndings, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Regex>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr__regexLineEndings, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000900 RID: 2304 RVA: 0x0002A81C File Offset: 0x00028A1C
		// (set) Token: 0x06000901 RID: 2305 RVA: 0x0002A847 File Offset: 0x00028A47
		public unsafe static Regex _regexEmail
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr__regexEmail, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Regex>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr__regexEmail, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000902 RID: 2306 RVA: 0x0002A85C File Offset: 0x00028A5C
		// (set) Token: 0x06000903 RID: 2307 RVA: 0x0002A887 File Offset: 0x00028A87
		public unsafe static Regex _regexCreditCard
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr__regexCreditCard, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Regex>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr__regexCreditCard, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000904 RID: 2308 RVA: 0x0002A89C File Offset: 0x00028A9C
		// (set) Token: 0x06000905 RID: 2309 RVA: 0x0002A8C7 File Offset: 0x00028AC7
		public unsafe static Regex _regexUrlWeb
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr__regexUrlWeb, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Regex>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr__regexUrlWeb, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06000906 RID: 2310 RVA: 0x0002A8DC File Offset: 0x00028ADC
		// (set) Token: 0x06000907 RID: 2311 RVA: 0x0002A907 File Offset: 0x00028B07
		public unsafe static Regex _regexIPAddress
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr__regexIPAddress, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Regex>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr__regexIPAddress, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000908 RID: 2312 RVA: 0x0002A91C File Offset: 0x00028B1C
		// (set) Token: 0x06000909 RID: 2313 RVA: 0x0002A947 File Offset: 0x00028B47
		public unsafe static Regex _regexInvalidChars
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr__regexInvalidChars, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Regex>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr__regexInvalidChars, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x0600090A RID: 2314 RVA: 0x0002A95C File Offset: 0x00028B5C
		// (set) Token: 0x0600090B RID: 2315 RVA: 0x0002A987 File Offset: 0x00028B87
		public unsafe static Regex _regexAlpha
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr__regexAlpha, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Regex>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr__regexAlpha, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x0600090C RID: 2316 RVA: 0x0002A99C File Offset: 0x00028B9C
		// (set) Token: 0x0600090D RID: 2317 RVA: 0x0002A9C7 File Offset: 0x00028BC7
		public unsafe static Regex _regexCleanSpace
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr__regexCleanSpace, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Regex>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr__regexCleanSpace, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x0600090E RID: 2318 RVA: 0x0002A9DC File Offset: 0x00028BDC
		// (set) Token: 0x0600090F RID: 2319 RVA: 0x0002AA07 File Offset: 0x00028C07
		public unsafe static Regex _regexCleanTags
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr__regexCleanTags, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Regex>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr__regexCleanTags, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000910 RID: 2320 RVA: 0x0002AA1C File Offset: 0x00028C1C
		// (set) Token: 0x06000911 RID: 2321 RVA: 0x0002AA47 File Offset: 0x00028C47
		public unsafe static Regex _regexDriveLetters
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr__regexDriveLetters, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Regex>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr__regexDriveLetters, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000912 RID: 2322 RVA: 0x0002AA5C File Offset: 0x00028C5C
		// (set) Token: 0x06000913 RID: 2323 RVA: 0x0002AA87 File Offset: 0x00028C87
		public unsafe static Regex _regexFile
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr__regexFile, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Regex>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr__regexFile, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06000914 RID: 2324 RVA: 0x0002AA9C File Offset: 0x00028C9C
		// (set) Token: 0x06000915 RID: 2325 RVA: 0x0002AABC File Offset: 0x00028CBC
		public unsafe static string ALPHABET_LATIN_UPPERCASE
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_ALPHABET_LATIN_UPPERCASE, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_ALPHABET_LATIN_UPPERCASE, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x06000916 RID: 2326 RVA: 0x0002AAD4 File Offset: 0x00028CD4
		// (set) Token: 0x06000917 RID: 2327 RVA: 0x0002AAF4 File Offset: 0x00028CF4
		public unsafe static string ALPHABET_LATIN_LOWERCASE
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_ALPHABET_LATIN_LOWERCASE, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_ALPHABET_LATIN_LOWERCASE, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000918 RID: 2328 RVA: 0x0002AB0C File Offset: 0x00028D0C
		// (set) Token: 0x06000919 RID: 2329 RVA: 0x0002AB2C File Offset: 0x00028D2C
		public unsafe static string ALPHABET_EXT_UPPERCASE
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_ALPHABET_EXT_UPPERCASE, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_ALPHABET_EXT_UPPERCASE, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x0600091A RID: 2330 RVA: 0x0002AB44 File Offset: 0x00028D44
		// (set) Token: 0x0600091B RID: 2331 RVA: 0x0002AB64 File Offset: 0x00028D64
		public unsafe static string ALPHABET_EXT_LOWERCASE
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_ALPHABET_EXT_LOWERCASE, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_ALPHABET_EXT_LOWERCASE, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x0600091C RID: 2332 RVA: 0x0002AB7C File Offset: 0x00028D7C
		// (set) Token: 0x0600091D RID: 2333 RVA: 0x0002AB9C File Offset: 0x00028D9C
		public unsafe static string ALPHABET_LATIN
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_ALPHABET_LATIN, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_ALPHABET_LATIN, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x0600091E RID: 2334 RVA: 0x0002ABB4 File Offset: 0x00028DB4
		// (set) Token: 0x0600091F RID: 2335 RVA: 0x0002ABD4 File Offset: 0x00028DD4
		public unsafe static string field_Public_Static_String_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_field_Public_Static_String_0, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_field_Public_Static_String_0, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000920 RID: 2336 RVA: 0x0002ABEC File Offset: 0x00028DEC
		// (set) Token: 0x06000921 RID: 2337 RVA: 0x0002AC0C File Offset: 0x00028E0C
		public unsafe static string field_Public_Static_String_1
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_field_Public_Static_String_1, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_field_Public_Static_String_1, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000922 RID: 2338 RVA: 0x0002AC24 File Offset: 0x00028E24
		// (set) Token: 0x06000923 RID: 2339 RVA: 0x0002AC42 File Offset: 0x00028E42
		public unsafe static bool DEV_DEBUG
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_DEV_DEBUG, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_DEV_DEBUG, (void*)(&value));
			}
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000924 RID: 2340 RVA: 0x0002AC54 File Offset: 0x00028E54
		// (set) Token: 0x06000925 RID: 2341 RVA: 0x0002AC74 File Offset: 0x00028E74
		public unsafe static string TEXT_TOSTRING_START
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_TEXT_TOSTRING_START, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_TEXT_TOSTRING_START, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000926 RID: 2342 RVA: 0x0002AC8C File Offset: 0x00028E8C
		// (set) Token: 0x06000927 RID: 2343 RVA: 0x0002ACAC File Offset: 0x00028EAC
		public unsafe static string TEXT_TOSTRING_END
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_TEXT_TOSTRING_END, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_TEXT_TOSTRING_END, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000928 RID: 2344 RVA: 0x0002ACC4 File Offset: 0x00028EC4
		// (set) Token: 0x06000929 RID: 2345 RVA: 0x0002ACE4 File Offset: 0x00028EE4
		public unsafe static string TEXT_TOSTRING_DELIMITER
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_TEXT_TOSTRING_DELIMITER, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_TEXT_TOSTRING_DELIMITER, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x0600092A RID: 2346 RVA: 0x0002ACFC File Offset: 0x00028EFC
		// (set) Token: 0x0600092B RID: 2347 RVA: 0x0002AD1C File Offset: 0x00028F1C
		public unsafe static string TEXT_TOSTRING_DELIMITER_END
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_TEXT_TOSTRING_DELIMITER_END, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_TEXT_TOSTRING_DELIMITER_END, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x0600092C RID: 2348 RVA: 0x0002AD34 File Offset: 0x00028F34
		// (set) Token: 0x0600092D RID: 2349 RVA: 0x0002AD54 File Offset: 0x00028F54
		public unsafe static string PREFIX_HTTP
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_PREFIX_HTTP, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_PREFIX_HTTP, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x0600092E RID: 2350 RVA: 0x0002AD6C File Offset: 0x00028F6C
		// (set) Token: 0x0600092F RID: 2351 RVA: 0x0002AD8C File Offset: 0x00028F8C
		public unsafe static string PREFIX_HTTPS
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_PREFIX_HTTPS, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_PREFIX_HTTPS, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000930 RID: 2352 RVA: 0x0002ADA4 File Offset: 0x00028FA4
		// (set) Token: 0x06000931 RID: 2353 RVA: 0x0002ADC2 File Offset: 0x00028FC2
		public unsafe static int PROCESS_KILL_TIME
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_PROCESS_KILL_TIME, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_PROCESS_KILL_TIME, (void*)(&value));
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000932 RID: 2354 RVA: 0x0002ADD4 File Offset: 0x00028FD4
		// (set) Token: 0x06000933 RID: 2355 RVA: 0x0002ADF4 File Offset: 0x00028FF4
		public unsafe static string CMD_WINDOWS_PATH
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_CMD_WINDOWS_PATH, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_CMD_WINDOWS_PATH, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000934 RID: 2356 RVA: 0x0002AE0C File Offset: 0x0002900C
		// (set) Token: 0x06000935 RID: 2357 RVA: 0x0002AE2A File Offset: 0x0002902A
		public unsafe static bool SHOW_BWF_BANNER
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_SHOW_BWF_BANNER, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_SHOW_BWF_BANNER, (void*)(&value));
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000936 RID: 2358 RVA: 0x0002AE3C File Offset: 0x0002903C
		// (set) Token: 0x06000937 RID: 2359 RVA: 0x0002AE5A File Offset: 0x0002905A
		public unsafe static bool SHOW_DJ_BANNER
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_SHOW_DJ_BANNER, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_SHOW_DJ_BANNER, (void*)(&value));
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000938 RID: 2360 RVA: 0x0002AE6C File Offset: 0x0002906C
		// (set) Token: 0x06000939 RID: 2361 RVA: 0x0002AE8A File Offset: 0x0002908A
		public unsafe static bool SHOW_FB_BANNER
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_SHOW_FB_BANNER, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_SHOW_FB_BANNER, (void*)(&value));
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x0600093A RID: 2362 RVA: 0x0002AE9C File Offset: 0x0002909C
		// (set) Token: 0x0600093B RID: 2363 RVA: 0x0002AEBA File Offset: 0x000290BA
		public unsafe static bool SHOW_OC_BANNER
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_SHOW_OC_BANNER, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_SHOW_OC_BANNER, (void*)(&value));
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x0600093C RID: 2364 RVA: 0x0002AECC File Offset: 0x000290CC
		// (set) Token: 0x0600093D RID: 2365 RVA: 0x0002AEEA File Offset: 0x000290EA
		public unsafe static bool SHOW_RADIO_BANNER
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_SHOW_RADIO_BANNER, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_SHOW_RADIO_BANNER, (void*)(&value));
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x0600093E RID: 2366 RVA: 0x0002AEFC File Offset: 0x000290FC
		// (set) Token: 0x0600093F RID: 2367 RVA: 0x0002AF1A File Offset: 0x0002911A
		public unsafe static bool SHOW_RTV_BANNER
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_SHOW_RTV_BANNER, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_SHOW_RTV_BANNER, (void*)(&value));
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000940 RID: 2368 RVA: 0x0002AF2C File Offset: 0x0002912C
		// (set) Token: 0x06000941 RID: 2369 RVA: 0x0002AF4A File Offset: 0x0002914A
		public unsafe static bool SHOW_TB_BANNER
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_SHOW_TB_BANNER, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_SHOW_TB_BANNER, (void*)(&value));
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000942 RID: 2370 RVA: 0x0002AF5C File Offset: 0x0002915C
		// (set) Token: 0x06000943 RID: 2371 RVA: 0x0002AF7A File Offset: 0x0002917A
		public unsafe static bool SHOW_TPB_BANNER
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_SHOW_TPB_BANNER, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_SHOW_TPB_BANNER, (void*)(&value));
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000944 RID: 2372 RVA: 0x0002AF8C File Offset: 0x0002918C
		// (set) Token: 0x06000945 RID: 2373 RVA: 0x0002AFAA File Offset: 0x000291AA
		public unsafe static bool SHOW_TPS_BANNER
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_SHOW_TPS_BANNER, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_SHOW_TPS_BANNER, (void*)(&value));
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000946 RID: 2374 RVA: 0x0002AFBC File Offset: 0x000291BC
		// (set) Token: 0x06000947 RID: 2375 RVA: 0x0002AFDA File Offset: 0x000291DA
		public unsafe static bool SHOW_TR_BANNER
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(BaseConstants.NativeFieldInfoPtr_SHOW_TR_BANNER, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseConstants.NativeFieldInfoPtr_SHOW_TR_BANNER, (void*)(&value));
			}
		}

		// Token: 0x0400061C RID: 1564
		private static readonly IntPtr NativeFieldInfoPtr_COMMON_VERSION;

		// Token: 0x0400061D RID: 1565
		private static readonly IntPtr NativeFieldInfoPtr_COMMON_BUILD;

		// Token: 0x0400061E RID: 1566
		private static readonly IntPtr NativeFieldInfoPtr_COMMON_CHANGED;

		// Token: 0x0400061F RID: 1567
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_AUTHOR;

		// Token: 0x04000620 RID: 1568
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_AUTHOR_URL;

		// Token: 0x04000621 RID: 1569
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_CT_URL;

		// Token: 0x04000622 RID: 1570
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_SOCIAL_DISCORD;

		// Token: 0x04000623 RID: 1571
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_SOCIAL_FACEBOOK;

		// Token: 0x04000624 RID: 1572
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_SOCIAL_TWITTER;

		// Token: 0x04000625 RID: 1573
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_SOCIAL_YOUTUBE;

		// Token: 0x04000626 RID: 1574
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_SOCIAL_LINKEDIN;

		// Token: 0x04000627 RID: 1575
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_3P_PLAYMAKER;

		// Token: 0x04000628 RID: 1576
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_3P_VOLUMETRIC_AUDIO;

		// Token: 0x04000629 RID: 1577
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_3P_ROCKTOMATE;

		// Token: 0x0400062A RID: 1578
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_3P_RTFB;

		// Token: 0x0400062B RID: 1579
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_BWF;

		// Token: 0x0400062C RID: 1580
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_DJ;

		// Token: 0x0400062D RID: 1581
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_FB;

		// Token: 0x0400062E RID: 1582
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_OC;

		// Token: 0x0400062F RID: 1583
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_RADIO;

		// Token: 0x04000630 RID: 1584
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_RTV;

		// Token: 0x04000631 RID: 1585
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_TB;

		// Token: 0x04000632 RID: 1586
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_TPB;

		// Token: 0x04000633 RID: 1587
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_TPS;

		// Token: 0x04000634 RID: 1588
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_TR;

		// Token: 0x04000635 RID: 1589
		private static readonly IntPtr NativeFieldInfoPtr_FACTOR_KB;

		// Token: 0x04000636 RID: 1590
		private static readonly IntPtr NativeFieldInfoPtr_FACTOR_MB;

		// Token: 0x04000637 RID: 1591
		private static readonly IntPtr NativeFieldInfoPtr_FACTOR_GB;

		// Token: 0x04000638 RID: 1592
		private static readonly IntPtr NativeFieldInfoPtr_FLOAT_32768;

		// Token: 0x04000639 RID: 1593
		private static readonly IntPtr NativeFieldInfoPtr_FLOAT_TOLERANCE;

		// Token: 0x0400063A RID: 1594
		private static readonly IntPtr NativeFieldInfoPtr_FORMAT_TWO_DECIMAL_PLACES;

		// Token: 0x0400063B RID: 1595
		private static readonly IntPtr NativeFieldInfoPtr_FORMAT_NO_DECIMAL_PLACES;

		// Token: 0x0400063C RID: 1596
		private static readonly IntPtr NativeFieldInfoPtr_FORMAT_PERCENT;

		// Token: 0x0400063D RID: 1597
		private static readonly IntPtr NativeFieldInfoPtr_DEFAULT_DEBUG;

		// Token: 0x0400063E RID: 1598
		private static readonly IntPtr NativeFieldInfoPtr_PATH_DELIMITER_WINDOWS;

		// Token: 0x0400063F RID: 1599
		private static readonly IntPtr NativeFieldInfoPtr_PATH_DELIMITER_UNIX;

		// Token: 0x04000640 RID: 1600
		private static readonly IntPtr NativeFieldInfoPtr__regexLineEndings;

		// Token: 0x04000641 RID: 1601
		private static readonly IntPtr NativeFieldInfoPtr__regexEmail;

		// Token: 0x04000642 RID: 1602
		private static readonly IntPtr NativeFieldInfoPtr__regexCreditCard;

		// Token: 0x04000643 RID: 1603
		private static readonly IntPtr NativeFieldInfoPtr__regexUrlWeb;

		// Token: 0x04000644 RID: 1604
		private static readonly IntPtr NativeFieldInfoPtr__regexIPAddress;

		// Token: 0x04000645 RID: 1605
		private static readonly IntPtr NativeFieldInfoPtr__regexInvalidChars;

		// Token: 0x04000646 RID: 1606
		private static readonly IntPtr NativeFieldInfoPtr__regexAlpha;

		// Token: 0x04000647 RID: 1607
		private static readonly IntPtr NativeFieldInfoPtr__regexCleanSpace;

		// Token: 0x04000648 RID: 1608
		private static readonly IntPtr NativeFieldInfoPtr__regexCleanTags;

		// Token: 0x04000649 RID: 1609
		private static readonly IntPtr NativeFieldInfoPtr__regexDriveLetters;

		// Token: 0x0400064A RID: 1610
		private static readonly IntPtr NativeFieldInfoPtr__regexFile;

		// Token: 0x0400064B RID: 1611
		private static readonly IntPtr NativeFieldInfoPtr_ALPHABET_LATIN_UPPERCASE;

		// Token: 0x0400064C RID: 1612
		private static readonly IntPtr NativeFieldInfoPtr_ALPHABET_LATIN_LOWERCASE;

		// Token: 0x0400064D RID: 1613
		private static readonly IntPtr NativeFieldInfoPtr_ALPHABET_EXT_UPPERCASE;

		// Token: 0x0400064E RID: 1614
		private static readonly IntPtr NativeFieldInfoPtr_ALPHABET_EXT_LOWERCASE;

		// Token: 0x0400064F RID: 1615
		private static readonly IntPtr NativeFieldInfoPtr_ALPHABET_LATIN;

		// Token: 0x04000650 RID: 1616
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Static_String_0;

		// Token: 0x04000651 RID: 1617
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Static_String_1;

		// Token: 0x04000652 RID: 1618
		private static readonly IntPtr NativeFieldInfoPtr_DEV_DEBUG;

		// Token: 0x04000653 RID: 1619
		private static readonly IntPtr NativeFieldInfoPtr_TEXT_TOSTRING_START;

		// Token: 0x04000654 RID: 1620
		private static readonly IntPtr NativeFieldInfoPtr_TEXT_TOSTRING_END;

		// Token: 0x04000655 RID: 1621
		private static readonly IntPtr NativeFieldInfoPtr_TEXT_TOSTRING_DELIMITER;

		// Token: 0x04000656 RID: 1622
		private static readonly IntPtr NativeFieldInfoPtr_TEXT_TOSTRING_DELIMITER_END;

		// Token: 0x04000657 RID: 1623
		private static readonly IntPtr NativeFieldInfoPtr_PREFIX_HTTP;

		// Token: 0x04000658 RID: 1624
		private static readonly IntPtr NativeFieldInfoPtr_PREFIX_HTTPS;

		// Token: 0x04000659 RID: 1625
		private static readonly IntPtr NativeFieldInfoPtr_PROCESS_KILL_TIME;

		// Token: 0x0400065A RID: 1626
		private static readonly IntPtr NativeFieldInfoPtr_CMD_WINDOWS_PATH;

		// Token: 0x0400065B RID: 1627
		private static readonly IntPtr NativeFieldInfoPtr_SHOW_BWF_BANNER;

		// Token: 0x0400065C RID: 1628
		private static readonly IntPtr NativeFieldInfoPtr_SHOW_DJ_BANNER;

		// Token: 0x0400065D RID: 1629
		private static readonly IntPtr NativeFieldInfoPtr_SHOW_FB_BANNER;

		// Token: 0x0400065E RID: 1630
		private static readonly IntPtr NativeFieldInfoPtr_SHOW_OC_BANNER;

		// Token: 0x0400065F RID: 1631
		private static readonly IntPtr NativeFieldInfoPtr_SHOW_RADIO_BANNER;

		// Token: 0x04000660 RID: 1632
		private static readonly IntPtr NativeFieldInfoPtr_SHOW_RTV_BANNER;

		// Token: 0x04000661 RID: 1633
		private static readonly IntPtr NativeFieldInfoPtr_SHOW_TB_BANNER;

		// Token: 0x04000662 RID: 1634
		private static readonly IntPtr NativeFieldInfoPtr_SHOW_TPB_BANNER;

		// Token: 0x04000663 RID: 1635
		private static readonly IntPtr NativeFieldInfoPtr_SHOW_TPS_BANNER;

		// Token: 0x04000664 RID: 1636
		private static readonly IntPtr NativeFieldInfoPtr_SHOW_TR_BANNER;

		// Token: 0x04000665 RID: 1637
		private static readonly IntPtr NativeMethodInfoPtr_get_REGEX_LINEENDINGS_Public_Static_get_Regex_0;

		// Token: 0x04000666 RID: 1638
		private static readonly IntPtr NativeMethodInfoPtr_get_REGEX_EMAIL_Public_Static_get_Regex_0;

		// Token: 0x04000667 RID: 1639
		private static readonly IntPtr NativeMethodInfoPtr_get_REGEX_CREDITCARD_Public_Static_get_Regex_0;

		// Token: 0x04000668 RID: 1640
		private static readonly IntPtr NativeMethodInfoPtr_get_REGEX_URL_WEB_Public_Static_get_Regex_0;

		// Token: 0x04000669 RID: 1641
		private static readonly IntPtr NativeMethodInfoPtr_get_REGEX_IP_ADDRESS_Public_Static_get_Regex_0;

		// Token: 0x0400066A RID: 1642
		private static readonly IntPtr NativeMethodInfoPtr_get_REGEX_INVALID_CHARS_Public_Static_get_Regex_0;

		// Token: 0x0400066B RID: 1643
		private static readonly IntPtr NativeMethodInfoPtr_get_REGEX_ALPHANUMERIC_Public_Static_get_Regex_0;

		// Token: 0x0400066C RID: 1644
		private static readonly IntPtr NativeMethodInfoPtr_get_REGEX_CLEAN_SPACES_Public_Static_get_Regex_0;

		// Token: 0x0400066D RID: 1645
		private static readonly IntPtr NativeMethodInfoPtr_get_REGEX_CLEAN_TAGS_Public_Static_get_Regex_0;

		// Token: 0x0400066E RID: 1646
		private static readonly IntPtr NativeMethodInfoPtr_get_REGEX_DRIVE_LETTERS_Public_Static_get_Regex_0;

		// Token: 0x0400066F RID: 1647
		private static readonly IntPtr NativeMethodInfoPtr_get_REGEX_FILE_Public_Static_get_Regex_0;

		// Token: 0x04000670 RID: 1648
		private static readonly IntPtr NativeMethodInfoPtr_get_PREFIX_FILE_Public_Static_get_String_0;

		// Token: 0x04000671 RID: 1649
		private static readonly IntPtr NativeMethodInfoPtr_get_APPLICATION_PATH_Public_Static_get_String_0;

		// Token: 0x04000672 RID: 1650
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
