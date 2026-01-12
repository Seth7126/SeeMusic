using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Net
{
	// Token: 0x020001CA RID: 458
	public class CookieParser : Object
	{
		// Token: 0x06001A52 RID: 6738 RVA: 0x00086A84 File Offset: 0x00084C84
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 594410, RefRangeEnd = 594411, XrefRangeStart = 594402, XrefRangeEnd = 594410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CookieParser(string cookieString)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CookieParser>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(cookieString);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieParser.NativeMethodInfoPtr__ctor_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001A53 RID: 6739 RVA: 0x00086AE8 File Offset: 0x00084CE8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 594446, RefRangeEnd = 594447, XrefRangeStart = 594411, XrefRangeEnd = 594446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Cookie Get()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieParser.NativeMethodInfoPtr_Get_Internal_Cookie_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Cookie>(intPtr3) : null;
		}

		// Token: 0x06001A54 RID: 6740 RVA: 0x00086B40 File Offset: 0x00084D40
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 594451, RefRangeEnd = 594455, XrefRangeStart = 594447, XrefRangeEnd = 594451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CheckQuoted(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieParser.NativeMethodInfoPtr_CheckQuoted_Internal_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001A55 RID: 6741 RVA: 0x00086B94 File Offset: 0x00084D94
		// Note: this type is marked as 'beforefieldinit'.
		static CookieParser()
		{
			Il2CppClassPointerStore<CookieParser>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "CookieParser");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CookieParser>.NativeClassPtr);
			CookieParser.NativeFieldInfoPtr_m_tokenizer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CookieParser>.NativeClassPtr, "m_tokenizer");
			CookieParser.NativeMethodInfoPtr__ctor_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieParser>.NativeClassPtr, 100666665);
			CookieParser.NativeMethodInfoPtr_Get_Internal_Cookie_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieParser>.NativeClassPtr, 100666666);
			CookieParser.NativeMethodInfoPtr_CheckQuoted_Internal_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieParser>.NativeClassPtr, 100666667);
		}

		// Token: 0x06001A56 RID: 6742 RVA: 0x0000257C File Offset: 0x0000077C
		public CookieParser(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x06001A57 RID: 6743 RVA: 0x00086C14 File Offset: 0x00084E14
		// (set) Token: 0x06001A58 RID: 6744 RVA: 0x00086C48 File Offset: 0x00084E48
		public unsafe CookieTokenizer m_tokenizer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieParser.NativeFieldInfoPtr_m_tokenizer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CookieTokenizer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieParser.NativeFieldInfoPtr_m_tokenizer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040015C2 RID: 5570
		private static readonly IntPtr NativeFieldInfoPtr_m_tokenizer;

		// Token: 0x040015C3 RID: 5571
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_0;

		// Token: 0x040015C4 RID: 5572
		private static readonly IntPtr NativeMethodInfoPtr_Get_Internal_Cookie_0;

		// Token: 0x040015C5 RID: 5573
		private static readonly IntPtr NativeMethodInfoPtr_CheckQuoted_Internal_Static_String_String_0;
	}
}
