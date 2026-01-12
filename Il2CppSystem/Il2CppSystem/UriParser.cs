using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem
{
	// Token: 0x020000C8 RID: 200
	public class UriParser : Object
	{
		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000866 RID: 2150 RVA: 0x0002CF38 File Offset: 0x0002B138
		public unsafe string SchemeName
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UriParser.NativeMethodInfoPtr_get_SchemeName_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000867 RID: 2151 RVA: 0x0002CF84 File Offset: 0x0002B184
		public unsafe int DefaultPort
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UriParser.NativeMethodInfoPtr_get_DefaultPort_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x0002CFD4 File Offset: 0x0002B1D4
		[CallerCount(941)]
		[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual UriParser OnNewUri()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UriParser.NativeMethodInfoPtr_OnNewUri_Protected_Virtual_New_UriParser_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UriParser>(intPtr3) : null;
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x0002D038 File Offset: 0x0002B238
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 569879, XrefRangeEnd = 569882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void InitializeAndValidate(Uri uri, out UriFormatException parsingError)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(uri);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UriParser.NativeMethodInfoPtr_InitializeAndValidate_Protected_Virtual_New_Void_Uri_byref_UriFormatException_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			parsingError = ((intPtr4 == 0) ? null : new UriFormatException(intPtr4));
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x0002D0CC File Offset: 0x0002B2CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 569882, XrefRangeEnd = 569891, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string Resolve(Uri baseUri, Uri relativeUri, out UriFormatException parsingError)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(baseUri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(relativeUri);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UriParser.NativeMethodInfoPtr_Resolve_Protected_Virtual_New_String_Uri_Uri_byref_UriFormatException_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			parsingError = ((intPtr4 == 0) ? null : new UriFormatException(intPtr4));
			return IL2CPP.Il2CppStringToManaged(intPtr2);
		}

		// Token: 0x0600086B RID: 2155 RVA: 0x0002D180 File Offset: 0x0002B380
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 569891, XrefRangeEnd = 569893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsBaseOf(Uri baseUri, Uri relativeUri)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(baseUri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(relativeUri);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UriParser.NativeMethodInfoPtr_IsBaseOf_Protected_Virtual_New_Boolean_Uri_Uri_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x0002D20C File Offset: 0x0002B40C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 569893, XrefRangeEnd = 569939, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetComponents(Uri uri, UriComponents components, UriFormat format)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(uri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref components;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UriParser.NativeMethodInfoPtr_GetComponents_Protected_Virtual_New_String_Uri_UriComponents_UriFormat_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600086D RID: 2157 RVA: 0x0002D2A0 File Offset: 0x0002B4A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 569939, XrefRangeEnd = 569941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsWellFormedOriginalString(Uri uri)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(uri);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UriParser.NativeMethodInfoPtr_IsWellFormedOriginalString_Protected_Virtual_New_Boolean_Uri_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x0600086E RID: 2158 RVA: 0x0002D314 File Offset: 0x0002B514
		public unsafe static bool ShouldUseLegacyV2Quirks
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 569945, RefRangeEnd = 569952, XrefRangeStart = 569941, XrefRangeEnd = 569945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UriParser.NativeMethodInfoPtr_get_ShouldUseLegacyV2Quirks_Internal_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x0600086F RID: 2159 RVA: 0x0002D358 File Offset: 0x0002B558
		public unsafe UriSyntaxFlags Flags
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UriParser.NativeMethodInfoPtr_get_Flags_Internal_get_UriSyntaxFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000870 RID: 2160 RVA: 0x0002D3A8 File Offset: 0x0002B5A8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 569955, RefRangeEnd = 569957, XrefRangeStart = 569952, XrefRangeEnd = 569955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool NotAny(UriSyntaxFlags flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UriParser.NativeMethodInfoPtr_NotAny_Internal_Boolean_UriSyntaxFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000871 RID: 2161 RVA: 0x0002D40C File Offset: 0x0002B60C
		[CallerCount(34)]
		[CachedScanResults(RefRangeStart = 569960, RefRangeEnd = 569994, XrefRangeStart = 569957, XrefRangeEnd = 569960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool InFact(UriSyntaxFlags flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UriParser.NativeMethodInfoPtr_InFact_Internal_Boolean_UriSyntaxFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000872 RID: 2162 RVA: 0x0002D470 File Offset: 0x0002B670
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 569997, RefRangeEnd = 569998, XrefRangeStart = 569994, XrefRangeEnd = 569997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsAllSet(UriSyntaxFlags flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UriParser.NativeMethodInfoPtr_IsAllSet_Internal_Boolean_UriSyntaxFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000873 RID: 2163 RVA: 0x0002D4D4 File Offset: 0x0002B6D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 569998, XrefRangeEnd = 570001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsFullMatch(UriSyntaxFlags flags, UriSyntaxFlags expected)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref expected;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UriParser.NativeMethodInfoPtr_IsFullMatch_Private_Boolean_UriSyntaxFlags_UriSyntaxFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000874 RID: 2164 RVA: 0x0002D54C File Offset: 0x0002B74C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 570005, RefRangeEnd = 570006, XrefRangeStart = 570001, XrefRangeEnd = 570005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UriParser(UriSyntaxFlags flags)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UriParser>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UriParser.NativeMethodInfoPtr__ctor_Internal_Void_UriSyntaxFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000875 RID: 2165 RVA: 0x0002D5AC File Offset: 0x0002B7AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 570052, RefRangeEnd = 570053, XrefRangeStart = 570006, XrefRangeEnd = 570052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UriParser FindOrFetchAsUnknownV1Syntax(string lwrCaseScheme)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(lwrCaseScheme);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UriParser.NativeMethodInfoPtr_FindOrFetchAsUnknownV1Syntax_Internal_Static_UriParser_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UriParser>(intPtr3) : null;
			}
		}

		// Token: 0x06000876 RID: 2166 RVA: 0x0002D60C File Offset: 0x0002B80C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 570053, XrefRangeEnd = 570065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UriParser GetSyntax(string lwrCaseScheme)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(lwrCaseScheme);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UriParser.NativeMethodInfoPtr_GetSyntax_Internal_Static_UriParser_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UriParser>(intPtr3) : null;
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000877 RID: 2167 RVA: 0x0002D66C File Offset: 0x0002B86C
		public unsafe bool IsSimple
		{
			[CallerCount(15)]
			[CachedScanResults(RefRangeStart = 570065, RefRangeEnd = 570080, XrefRangeStart = 570065, XrefRangeEnd = 570065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UriParser.NativeMethodInfoPtr_get_IsSimple_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x0002D6BC File Offset: 0x0002B8BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 570080, XrefRangeEnd = 570081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UriParser InternalOnNewUri()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UriParser.NativeMethodInfoPtr_InternalOnNewUri_Internal_UriParser_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UriParser>(intPtr3) : null;
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x0002D714 File Offset: 0x0002B914
		[CallerCount(0)]
		public unsafe void InternalValidate(Uri thisUri, out UriFormatException parsingError)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(thisUri);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(UriParser.NativeMethodInfoPtr_InternalValidate_Internal_Void_Uri_byref_UriFormatException_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			parsingError = ((intPtr4 == 0) ? null : new UriFormatException(intPtr4));
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x0002D79C File Offset: 0x0002B99C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 570081, RefRangeEnd = 570085, XrefRangeStart = 570081, XrefRangeEnd = 570081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string InternalResolve(Uri thisBaseUri, Uri uriLink, out UriFormatException parsingError)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(thisBaseUri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(uriLink);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(UriParser.NativeMethodInfoPtr_InternalResolve_Internal_String_Uri_Uri_byref_UriFormatException_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			parsingError = ((intPtr4 == 0) ? null : new UriFormatException(intPtr4));
			return IL2CPP.Il2CppStringToManaged(intPtr2);
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x0002D848 File Offset: 0x0002BA48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 570085, RefRangeEnd = 570086, XrefRangeStart = 570085, XrefRangeEnd = 570085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool InternalIsBaseOf(Uri thisBaseUri, Uri uriLink)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(thisBaseUri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(uriLink);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UriParser.NativeMethodInfoPtr_InternalIsBaseOf_Internal_Boolean_Uri_Uri_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x0002D8C8 File Offset: 0x0002BAC8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 570086, RefRangeEnd = 570089, XrefRangeStart = 570086, XrefRangeEnd = 570086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string InternalGetComponents(Uri thisUri, UriComponents uriComponents, UriFormat uriFormat)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(thisUri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref uriComponents;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref uriFormat;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UriParser.NativeMethodInfoPtr_InternalGetComponents_Internal_String_Uri_UriComponents_UriFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x0002D950 File Offset: 0x0002BB50
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 570089, RefRangeEnd = 570091, XrefRangeStart = 570089, XrefRangeEnd = 570089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool InternalIsWellFormedOriginalString(Uri thisUri)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(thisUri);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UriParser.NativeMethodInfoPtr_InternalIsWellFormedOriginalString_Internal_Boolean_Uri_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x0002D9B8 File Offset: 0x0002BBB8
		// Note: this type is marked as 'beforefieldinit'.
		static UriParser()
		{
			Il2CppClassPointerStore<UriParser>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System", "UriParser");
			UriParser.NativeFieldInfoPtr_SchemeOnlyFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "SchemeOnlyFlags");
			UriParser.NativeFieldInfoPtr_m_Table = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "m_Table");
			UriParser.NativeFieldInfoPtr_m_TempTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "m_TempTable");
			UriParser.NativeFieldInfoPtr_m_Flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "m_Flags");
			UriParser.NativeFieldInfoPtr_m_UpdatableFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "m_UpdatableFlags");
			UriParser.NativeFieldInfoPtr_m_UpdatableFlagsUsed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "m_UpdatableFlagsUsed");
			UriParser.NativeFieldInfoPtr_c_UpdatableFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "c_UpdatableFlags");
			UriParser.NativeFieldInfoPtr_m_Port = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "m_Port");
			UriParser.NativeFieldInfoPtr_m_Scheme = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "m_Scheme");
			UriParser.NativeFieldInfoPtr_NoDefaultPort = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "NoDefaultPort");
			UriParser.NativeFieldInfoPtr_c_InitialTableSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "c_InitialTableSize");
			UriParser.NativeFieldInfoPtr_HttpUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "HttpUri");
			UriParser.NativeFieldInfoPtr_HttpsUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "HttpsUri");
			UriParser.NativeFieldInfoPtr_WsUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "WsUri");
			UriParser.NativeFieldInfoPtr_WssUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "WssUri");
			UriParser.NativeFieldInfoPtr_FtpUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "FtpUri");
			UriParser.NativeFieldInfoPtr_FileUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "FileUri");
			UriParser.NativeFieldInfoPtr_GopherUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "GopherUri");
			UriParser.NativeFieldInfoPtr_NntpUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "NntpUri");
			UriParser.NativeFieldInfoPtr_NewsUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "NewsUri");
			UriParser.NativeFieldInfoPtr_MailToUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "MailToUri");
			UriParser.NativeFieldInfoPtr_UuidUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "UuidUri");
			UriParser.NativeFieldInfoPtr_TelnetUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "TelnetUri");
			UriParser.NativeFieldInfoPtr_LdapUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "LdapUri");
			UriParser.NativeFieldInfoPtr_NetTcpUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "NetTcpUri");
			UriParser.NativeFieldInfoPtr_NetPipeUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "NetPipeUri");
			UriParser.NativeFieldInfoPtr_VsMacrosUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "VsMacrosUri");
			UriParser.NativeFieldInfoPtr_s_QuirksVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "s_QuirksVersion");
			UriParser.NativeFieldInfoPtr_c_MaxCapacity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "c_MaxCapacity");
			UriParser.NativeFieldInfoPtr_UnknownV1SyntaxFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "UnknownV1SyntaxFlags");
			UriParser.NativeFieldInfoPtr_HttpSyntaxFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "HttpSyntaxFlags");
			UriParser.NativeFieldInfoPtr_FtpSyntaxFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "FtpSyntaxFlags");
			UriParser.NativeFieldInfoPtr_FileSyntaxFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "FileSyntaxFlags");
			UriParser.NativeFieldInfoPtr_VsmacrosSyntaxFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "VsmacrosSyntaxFlags");
			UriParser.NativeFieldInfoPtr_GopherSyntaxFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "GopherSyntaxFlags");
			UriParser.NativeFieldInfoPtr_NewsSyntaxFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "NewsSyntaxFlags");
			UriParser.NativeFieldInfoPtr_NntpSyntaxFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "NntpSyntaxFlags");
			UriParser.NativeFieldInfoPtr_TelnetSyntaxFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "TelnetSyntaxFlags");
			UriParser.NativeFieldInfoPtr_LdapSyntaxFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "LdapSyntaxFlags");
			UriParser.NativeFieldInfoPtr_MailtoSyntaxFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "MailtoSyntaxFlags");
			UriParser.NativeFieldInfoPtr_NetPipeSyntaxFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "NetPipeSyntaxFlags");
			UriParser.NativeFieldInfoPtr_NetTcpSyntaxFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "NetTcpSyntaxFlags");
			UriParser.NativeMethodInfoPtr_get_SchemeName_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriParser>.NativeClassPtr, 100664348);
			UriParser.NativeMethodInfoPtr_get_DefaultPort_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriParser>.NativeClassPtr, 100664349);
			UriParser.NativeMethodInfoPtr_OnNewUri_Protected_Virtual_New_UriParser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriParser>.NativeClassPtr, 100664350);
			UriParser.NativeMethodInfoPtr_InitializeAndValidate_Protected_Virtual_New_Void_Uri_byref_UriFormatException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriParser>.NativeClassPtr, 100664351);
			UriParser.NativeMethodInfoPtr_Resolve_Protected_Virtual_New_String_Uri_Uri_byref_UriFormatException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriParser>.NativeClassPtr, 100664352);
			UriParser.NativeMethodInfoPtr_IsBaseOf_Protected_Virtual_New_Boolean_Uri_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriParser>.NativeClassPtr, 100664353);
			UriParser.NativeMethodInfoPtr_GetComponents_Protected_Virtual_New_String_Uri_UriComponents_UriFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriParser>.NativeClassPtr, 100664354);
			UriParser.NativeMethodInfoPtr_IsWellFormedOriginalString_Protected_Virtual_New_Boolean_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriParser>.NativeClassPtr, 100664355);
			UriParser.NativeMethodInfoPtr_get_ShouldUseLegacyV2Quirks_Internal_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriParser>.NativeClassPtr, 100664356);
			UriParser.NativeMethodInfoPtr_get_Flags_Internal_get_UriSyntaxFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriParser>.NativeClassPtr, 100664358);
			UriParser.NativeMethodInfoPtr_NotAny_Internal_Boolean_UriSyntaxFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriParser>.NativeClassPtr, 100664359);
			UriParser.NativeMethodInfoPtr_InFact_Internal_Boolean_UriSyntaxFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriParser>.NativeClassPtr, 100664360);
			UriParser.NativeMethodInfoPtr_IsAllSet_Internal_Boolean_UriSyntaxFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriParser>.NativeClassPtr, 100664361);
			UriParser.NativeMethodInfoPtr_IsFullMatch_Private_Boolean_UriSyntaxFlags_UriSyntaxFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriParser>.NativeClassPtr, 100664362);
			UriParser.NativeMethodInfoPtr__ctor_Internal_Void_UriSyntaxFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriParser>.NativeClassPtr, 100664363);
			UriParser.NativeMethodInfoPtr_FindOrFetchAsUnknownV1Syntax_Internal_Static_UriParser_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriParser>.NativeClassPtr, 100664364);
			UriParser.NativeMethodInfoPtr_GetSyntax_Internal_Static_UriParser_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriParser>.NativeClassPtr, 100664365);
			UriParser.NativeMethodInfoPtr_get_IsSimple_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriParser>.NativeClassPtr, 100664366);
			UriParser.NativeMethodInfoPtr_InternalOnNewUri_Internal_UriParser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriParser>.NativeClassPtr, 100664367);
			UriParser.NativeMethodInfoPtr_InternalValidate_Internal_Void_Uri_byref_UriFormatException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriParser>.NativeClassPtr, 100664368);
			UriParser.NativeMethodInfoPtr_InternalResolve_Internal_String_Uri_Uri_byref_UriFormatException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriParser>.NativeClassPtr, 100664369);
			UriParser.NativeMethodInfoPtr_InternalIsBaseOf_Internal_Boolean_Uri_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriParser>.NativeClassPtr, 100664370);
			UriParser.NativeMethodInfoPtr_InternalGetComponents_Internal_String_Uri_UriComponents_UriFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriParser>.NativeClassPtr, 100664371);
			UriParser.NativeMethodInfoPtr_InternalIsWellFormedOriginalString_Internal_Boolean_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriParser>.NativeClassPtr, 100664372);
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x0000257C File Offset: 0x0000077C
		public UriParser(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000880 RID: 2176 RVA: 0x0002DF08 File Offset: 0x0002C108
		// (set) Token: 0x06000881 RID: 2177 RVA: 0x0002DF26 File Offset: 0x0002C126
		public unsafe static UriSyntaxFlags SchemeOnlyFlags
		{
			get
			{
				UriSyntaxFlags uriSyntaxFlags;
				IL2CPP.il2cpp_field_static_get_value(UriParser.NativeFieldInfoPtr_SchemeOnlyFlags, (void*)(&uriSyntaxFlags));
				return uriSyntaxFlags;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UriParser.NativeFieldInfoPtr_SchemeOnlyFlags, (void*)(&value));
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000882 RID: 2178 RVA: 0x0002DF38 File Offset: 0x0002C138
		// (set) Token: 0x06000883 RID: 2179 RVA: 0x0002DF63 File Offset: 0x0002C163
		public unsafe static Dictionary<string, UriParser> m_Table
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UriParser.NativeFieldInfoPtr_m_Table, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, UriParser>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UriParser.NativeFieldInfoPtr_m_Table, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000884 RID: 2180 RVA: 0x0002DF78 File Offset: 0x0002C178
		// (set) Token: 0x06000885 RID: 2181 RVA: 0x0002DFA3 File Offset: 0x0002C1A3
		public unsafe static Dictionary<string, UriParser> m_TempTable
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UriParser.NativeFieldInfoPtr_m_TempTable, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, UriParser>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UriParser.NativeFieldInfoPtr_m_TempTable, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000886 RID: 2182 RVA: 0x0002DFB8 File Offset: 0x0002C1B8
		// (set) Token: 0x06000887 RID: 2183 RVA: 0x0002DFE0 File Offset: 0x0002C1E0
		public unsafe UriSyntaxFlags m_Flags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UriParser.NativeFieldInfoPtr_m_Flags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UriParser.NativeFieldInfoPtr_m_Flags)) = value;
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000888 RID: 2184 RVA: 0x0002E004 File Offset: 0x0002C204
		// (set) Token: 0x06000889 RID: 2185 RVA: 0x0002E02C File Offset: 0x0002C22C
		public unsafe UriSyntaxFlags m_UpdatableFlags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UriParser.NativeFieldInfoPtr_m_UpdatableFlags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UriParser.NativeFieldInfoPtr_m_UpdatableFlags)) = value;
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x0600088A RID: 2186 RVA: 0x0002E050 File Offset: 0x0002C250
		// (set) Token: 0x0600088B RID: 2187 RVA: 0x0002E078 File Offset: 0x0002C278
		public unsafe bool m_UpdatableFlagsUsed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UriParser.NativeFieldInfoPtr_m_UpdatableFlagsUsed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UriParser.NativeFieldInfoPtr_m_UpdatableFlagsUsed)) = value;
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x0600088C RID: 2188 RVA: 0x0002E09C File Offset: 0x0002C29C
		// (set) Token: 0x0600088D RID: 2189 RVA: 0x0002E0BA File Offset: 0x0002C2BA
		public unsafe static UriSyntaxFlags c_UpdatableFlags
		{
			get
			{
				UriSyntaxFlags uriSyntaxFlags;
				IL2CPP.il2cpp_field_static_get_value(UriParser.NativeFieldInfoPtr_c_UpdatableFlags, (void*)(&uriSyntaxFlags));
				return uriSyntaxFlags;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UriParser.NativeFieldInfoPtr_c_UpdatableFlags, (void*)(&value));
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x0600088E RID: 2190 RVA: 0x0002E0CC File Offset: 0x0002C2CC
		// (set) Token: 0x0600088F RID: 2191 RVA: 0x0002E0F4 File Offset: 0x0002C2F4
		public unsafe int m_Port
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UriParser.NativeFieldInfoPtr_m_Port);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UriParser.NativeFieldInfoPtr_m_Port)) = value;
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000890 RID: 2192 RVA: 0x0002E118 File Offset: 0x0002C318
		// (set) Token: 0x06000891 RID: 2193 RVA: 0x0002E141 File Offset: 0x0002C341
		public unsafe string m_Scheme
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UriParser.NativeFieldInfoPtr_m_Scheme);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UriParser.NativeFieldInfoPtr_m_Scheme), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000892 RID: 2194 RVA: 0x0002E168 File Offset: 0x0002C368
		// (set) Token: 0x06000893 RID: 2195 RVA: 0x0002E186 File Offset: 0x0002C386
		public unsafe static int NoDefaultPort
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(UriParser.NativeFieldInfoPtr_NoDefaultPort, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UriParser.NativeFieldInfoPtr_NoDefaultPort, (void*)(&value));
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000894 RID: 2196 RVA: 0x0002E198 File Offset: 0x0002C398
		// (set) Token: 0x06000895 RID: 2197 RVA: 0x0002E1B6 File Offset: 0x0002C3B6
		public unsafe static int c_InitialTableSize
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(UriParser.NativeFieldInfoPtr_c_InitialTableSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UriParser.NativeFieldInfoPtr_c_InitialTableSize, (void*)(&value));
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000896 RID: 2198 RVA: 0x0002E1C8 File Offset: 0x0002C3C8
		// (set) Token: 0x06000897 RID: 2199 RVA: 0x0002E1F3 File Offset: 0x0002C3F3
		public unsafe static UriParser HttpUri
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UriParser.NativeFieldInfoPtr_HttpUri, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UriParser>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UriParser.NativeFieldInfoPtr_HttpUri, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000898 RID: 2200 RVA: 0x0002E208 File Offset: 0x0002C408
		// (set) Token: 0x06000899 RID: 2201 RVA: 0x0002E233 File Offset: 0x0002C433
		public unsafe static UriParser HttpsUri
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UriParser.NativeFieldInfoPtr_HttpsUri, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UriParser>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UriParser.NativeFieldInfoPtr_HttpsUri, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x0600089A RID: 2202 RVA: 0x0002E248 File Offset: 0x0002C448
		// (set) Token: 0x0600089B RID: 2203 RVA: 0x0002E273 File Offset: 0x0002C473
		public unsafe static UriParser WsUri
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UriParser.NativeFieldInfoPtr_WsUri, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UriParser>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UriParser.NativeFieldInfoPtr_WsUri, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x0600089C RID: 2204 RVA: 0x0002E288 File Offset: 0x0002C488
		// (set) Token: 0x0600089D RID: 2205 RVA: 0x0002E2B3 File Offset: 0x0002C4B3
		public unsafe static UriParser WssUri
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UriParser.NativeFieldInfoPtr_WssUri, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UriParser>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UriParser.NativeFieldInfoPtr_WssUri, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x0600089E RID: 2206 RVA: 0x0002E2C8 File Offset: 0x0002C4C8
		// (set) Token: 0x0600089F RID: 2207 RVA: 0x0002E2F3 File Offset: 0x0002C4F3
		public unsafe static UriParser FtpUri
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UriParser.NativeFieldInfoPtr_FtpUri, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UriParser>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UriParser.NativeFieldInfoPtr_FtpUri, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x060008A0 RID: 2208 RVA: 0x0002E308 File Offset: 0x0002C508
		// (set) Token: 0x060008A1 RID: 2209 RVA: 0x0002E333 File Offset: 0x0002C533
		public unsafe static UriParser FileUri
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UriParser.NativeFieldInfoPtr_FileUri, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UriParser>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UriParser.NativeFieldInfoPtr_FileUri, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x060008A2 RID: 2210 RVA: 0x0002E348 File Offset: 0x0002C548
		// (set) Token: 0x060008A3 RID: 2211 RVA: 0x0002E373 File Offset: 0x0002C573
		public unsafe static UriParser GopherUri
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UriParser.NativeFieldInfoPtr_GopherUri, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UriParser>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UriParser.NativeFieldInfoPtr_GopherUri, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x060008A4 RID: 2212 RVA: 0x0002E388 File Offset: 0x0002C588
		// (set) Token: 0x060008A5 RID: 2213 RVA: 0x0002E3B3 File Offset: 0x0002C5B3
		public unsafe static UriParser NntpUri
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UriParser.NativeFieldInfoPtr_NntpUri, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UriParser>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UriParser.NativeFieldInfoPtr_NntpUri, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x060008A6 RID: 2214 RVA: 0x0002E3C8 File Offset: 0x0002C5C8
		// (set) Token: 0x060008A7 RID: 2215 RVA: 0x0002E3F3 File Offset: 0x0002C5F3
		public unsafe static UriParser NewsUri
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UriParser.NativeFieldInfoPtr_NewsUri, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UriParser>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UriParser.NativeFieldInfoPtr_NewsUri, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x060008A8 RID: 2216 RVA: 0x0002E408 File Offset: 0x0002C608
		// (set) Token: 0x060008A9 RID: 2217 RVA: 0x0002E433 File Offset: 0x0002C633
		public unsafe static UriParser MailToUri
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UriParser.NativeFieldInfoPtr_MailToUri, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UriParser>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UriParser.NativeFieldInfoPtr_MailToUri, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x060008AA RID: 2218 RVA: 0x0002E448 File Offset: 0x0002C648
		// (set) Token: 0x060008AB RID: 2219 RVA: 0x0002E473 File Offset: 0x0002C673
		public unsafe static UriParser UuidUri
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UriParser.NativeFieldInfoPtr_UuidUri, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UriParser>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UriParser.NativeFieldInfoPtr_UuidUri, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x060008AC RID: 2220 RVA: 0x0002E488 File Offset: 0x0002C688
		// (set) Token: 0x060008AD RID: 2221 RVA: 0x0002E4B3 File Offset: 0x0002C6B3
		public unsafe static UriParser TelnetUri
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UriParser.NativeFieldInfoPtr_TelnetUri, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UriParser>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UriParser.NativeFieldInfoPtr_TelnetUri, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x060008AE RID: 2222 RVA: 0x0002E4C8 File Offset: 0x0002C6C8
		// (set) Token: 0x060008AF RID: 2223 RVA: 0x0002E4F3 File Offset: 0x0002C6F3
		public unsafe static UriParser LdapUri
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UriParser.NativeFieldInfoPtr_LdapUri, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UriParser>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UriParser.NativeFieldInfoPtr_LdapUri, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x060008B0 RID: 2224 RVA: 0x0002E508 File Offset: 0x0002C708
		// (set) Token: 0x060008B1 RID: 2225 RVA: 0x0002E533 File Offset: 0x0002C733
		public unsafe static UriParser NetTcpUri
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UriParser.NativeFieldInfoPtr_NetTcpUri, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UriParser>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UriParser.NativeFieldInfoPtr_NetTcpUri, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x060008B2 RID: 2226 RVA: 0x0002E548 File Offset: 0x0002C748
		// (set) Token: 0x060008B3 RID: 2227 RVA: 0x0002E573 File Offset: 0x0002C773
		public unsafe static UriParser NetPipeUri
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UriParser.NativeFieldInfoPtr_NetPipeUri, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UriParser>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UriParser.NativeFieldInfoPtr_NetPipeUri, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x060008B4 RID: 2228 RVA: 0x0002E588 File Offset: 0x0002C788
		// (set) Token: 0x060008B5 RID: 2229 RVA: 0x0002E5B3 File Offset: 0x0002C7B3
		public unsafe static UriParser VsMacrosUri
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UriParser.NativeFieldInfoPtr_VsMacrosUri, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UriParser>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UriParser.NativeFieldInfoPtr_VsMacrosUri, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x060008B6 RID: 2230 RVA: 0x0002E5C8 File Offset: 0x0002C7C8
		// (set) Token: 0x060008B7 RID: 2231 RVA: 0x0002E5E6 File Offset: 0x0002C7E6
		public unsafe static UriParser.UriQuirksVersion s_QuirksVersion
		{
			get
			{
				UriParser.UriQuirksVersion uriQuirksVersion;
				IL2CPP.il2cpp_field_static_get_value(UriParser.NativeFieldInfoPtr_s_QuirksVersion, (void*)(&uriQuirksVersion));
				return uriQuirksVersion;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UriParser.NativeFieldInfoPtr_s_QuirksVersion, (void*)(&value));
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x060008B8 RID: 2232 RVA: 0x0002E5F8 File Offset: 0x0002C7F8
		// (set) Token: 0x060008B9 RID: 2233 RVA: 0x0002E616 File Offset: 0x0002C816
		public unsafe static int c_MaxCapacity
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(UriParser.NativeFieldInfoPtr_c_MaxCapacity, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UriParser.NativeFieldInfoPtr_c_MaxCapacity, (void*)(&value));
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x060008BA RID: 2234 RVA: 0x0002E628 File Offset: 0x0002C828
		// (set) Token: 0x060008BB RID: 2235 RVA: 0x0002E646 File Offset: 0x0002C846
		public unsafe static UriSyntaxFlags UnknownV1SyntaxFlags
		{
			get
			{
				UriSyntaxFlags uriSyntaxFlags;
				IL2CPP.il2cpp_field_static_get_value(UriParser.NativeFieldInfoPtr_UnknownV1SyntaxFlags, (void*)(&uriSyntaxFlags));
				return uriSyntaxFlags;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UriParser.NativeFieldInfoPtr_UnknownV1SyntaxFlags, (void*)(&value));
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x060008BC RID: 2236 RVA: 0x0002E658 File Offset: 0x0002C858
		// (set) Token: 0x060008BD RID: 2237 RVA: 0x0002E676 File Offset: 0x0002C876
		public unsafe static UriSyntaxFlags HttpSyntaxFlags
		{
			get
			{
				UriSyntaxFlags uriSyntaxFlags;
				IL2CPP.il2cpp_field_static_get_value(UriParser.NativeFieldInfoPtr_HttpSyntaxFlags, (void*)(&uriSyntaxFlags));
				return uriSyntaxFlags;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UriParser.NativeFieldInfoPtr_HttpSyntaxFlags, (void*)(&value));
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x060008BE RID: 2238 RVA: 0x0002E688 File Offset: 0x0002C888
		// (set) Token: 0x060008BF RID: 2239 RVA: 0x0002E6A6 File Offset: 0x0002C8A6
		public unsafe static UriSyntaxFlags FtpSyntaxFlags
		{
			get
			{
				UriSyntaxFlags uriSyntaxFlags;
				IL2CPP.il2cpp_field_static_get_value(UriParser.NativeFieldInfoPtr_FtpSyntaxFlags, (void*)(&uriSyntaxFlags));
				return uriSyntaxFlags;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UriParser.NativeFieldInfoPtr_FtpSyntaxFlags, (void*)(&value));
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x060008C0 RID: 2240 RVA: 0x0002E6B8 File Offset: 0x0002C8B8
		// (set) Token: 0x060008C1 RID: 2241 RVA: 0x0002E6D6 File Offset: 0x0002C8D6
		public unsafe static UriSyntaxFlags FileSyntaxFlags
		{
			get
			{
				UriSyntaxFlags uriSyntaxFlags;
				IL2CPP.il2cpp_field_static_get_value(UriParser.NativeFieldInfoPtr_FileSyntaxFlags, (void*)(&uriSyntaxFlags));
				return uriSyntaxFlags;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UriParser.NativeFieldInfoPtr_FileSyntaxFlags, (void*)(&value));
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x060008C2 RID: 2242 RVA: 0x0002E6E8 File Offset: 0x0002C8E8
		// (set) Token: 0x060008C3 RID: 2243 RVA: 0x0002E706 File Offset: 0x0002C906
		public unsafe static UriSyntaxFlags VsmacrosSyntaxFlags
		{
			get
			{
				UriSyntaxFlags uriSyntaxFlags;
				IL2CPP.il2cpp_field_static_get_value(UriParser.NativeFieldInfoPtr_VsmacrosSyntaxFlags, (void*)(&uriSyntaxFlags));
				return uriSyntaxFlags;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UriParser.NativeFieldInfoPtr_VsmacrosSyntaxFlags, (void*)(&value));
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x060008C4 RID: 2244 RVA: 0x0002E718 File Offset: 0x0002C918
		// (set) Token: 0x060008C5 RID: 2245 RVA: 0x0002E736 File Offset: 0x0002C936
		public unsafe static UriSyntaxFlags GopherSyntaxFlags
		{
			get
			{
				UriSyntaxFlags uriSyntaxFlags;
				IL2CPP.il2cpp_field_static_get_value(UriParser.NativeFieldInfoPtr_GopherSyntaxFlags, (void*)(&uriSyntaxFlags));
				return uriSyntaxFlags;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UriParser.NativeFieldInfoPtr_GopherSyntaxFlags, (void*)(&value));
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x060008C6 RID: 2246 RVA: 0x0002E748 File Offset: 0x0002C948
		// (set) Token: 0x060008C7 RID: 2247 RVA: 0x0002E766 File Offset: 0x0002C966
		public unsafe static UriSyntaxFlags NewsSyntaxFlags
		{
			get
			{
				UriSyntaxFlags uriSyntaxFlags;
				IL2CPP.il2cpp_field_static_get_value(UriParser.NativeFieldInfoPtr_NewsSyntaxFlags, (void*)(&uriSyntaxFlags));
				return uriSyntaxFlags;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UriParser.NativeFieldInfoPtr_NewsSyntaxFlags, (void*)(&value));
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x060008C8 RID: 2248 RVA: 0x0002E778 File Offset: 0x0002C978
		// (set) Token: 0x060008C9 RID: 2249 RVA: 0x0002E796 File Offset: 0x0002C996
		public unsafe static UriSyntaxFlags NntpSyntaxFlags
		{
			get
			{
				UriSyntaxFlags uriSyntaxFlags;
				IL2CPP.il2cpp_field_static_get_value(UriParser.NativeFieldInfoPtr_NntpSyntaxFlags, (void*)(&uriSyntaxFlags));
				return uriSyntaxFlags;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UriParser.NativeFieldInfoPtr_NntpSyntaxFlags, (void*)(&value));
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x060008CA RID: 2250 RVA: 0x0002E7A8 File Offset: 0x0002C9A8
		// (set) Token: 0x060008CB RID: 2251 RVA: 0x0002E7C6 File Offset: 0x0002C9C6
		public unsafe static UriSyntaxFlags TelnetSyntaxFlags
		{
			get
			{
				UriSyntaxFlags uriSyntaxFlags;
				IL2CPP.il2cpp_field_static_get_value(UriParser.NativeFieldInfoPtr_TelnetSyntaxFlags, (void*)(&uriSyntaxFlags));
				return uriSyntaxFlags;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UriParser.NativeFieldInfoPtr_TelnetSyntaxFlags, (void*)(&value));
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x060008CC RID: 2252 RVA: 0x0002E7D8 File Offset: 0x0002C9D8
		// (set) Token: 0x060008CD RID: 2253 RVA: 0x0002E7F6 File Offset: 0x0002C9F6
		public unsafe static UriSyntaxFlags LdapSyntaxFlags
		{
			get
			{
				UriSyntaxFlags uriSyntaxFlags;
				IL2CPP.il2cpp_field_static_get_value(UriParser.NativeFieldInfoPtr_LdapSyntaxFlags, (void*)(&uriSyntaxFlags));
				return uriSyntaxFlags;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UriParser.NativeFieldInfoPtr_LdapSyntaxFlags, (void*)(&value));
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x060008CE RID: 2254 RVA: 0x0002E808 File Offset: 0x0002CA08
		// (set) Token: 0x060008CF RID: 2255 RVA: 0x0002E826 File Offset: 0x0002CA26
		public unsafe static UriSyntaxFlags MailtoSyntaxFlags
		{
			get
			{
				UriSyntaxFlags uriSyntaxFlags;
				IL2CPP.il2cpp_field_static_get_value(UriParser.NativeFieldInfoPtr_MailtoSyntaxFlags, (void*)(&uriSyntaxFlags));
				return uriSyntaxFlags;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UriParser.NativeFieldInfoPtr_MailtoSyntaxFlags, (void*)(&value));
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x060008D0 RID: 2256 RVA: 0x0002E838 File Offset: 0x0002CA38
		// (set) Token: 0x060008D1 RID: 2257 RVA: 0x0002E856 File Offset: 0x0002CA56
		public unsafe static UriSyntaxFlags NetPipeSyntaxFlags
		{
			get
			{
				UriSyntaxFlags uriSyntaxFlags;
				IL2CPP.il2cpp_field_static_get_value(UriParser.NativeFieldInfoPtr_NetPipeSyntaxFlags, (void*)(&uriSyntaxFlags));
				return uriSyntaxFlags;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UriParser.NativeFieldInfoPtr_NetPipeSyntaxFlags, (void*)(&value));
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x060008D2 RID: 2258 RVA: 0x0002E868 File Offset: 0x0002CA68
		// (set) Token: 0x060008D3 RID: 2259 RVA: 0x0002E886 File Offset: 0x0002CA86
		public unsafe static UriSyntaxFlags NetTcpSyntaxFlags
		{
			get
			{
				UriSyntaxFlags uriSyntaxFlags;
				IL2CPP.il2cpp_field_static_get_value(UriParser.NativeFieldInfoPtr_NetTcpSyntaxFlags, (void*)(&uriSyntaxFlags));
				return uriSyntaxFlags;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UriParser.NativeFieldInfoPtr_NetTcpSyntaxFlags, (void*)(&value));
			}
		}

		// Token: 0x040006DC RID: 1756
		private static readonly IntPtr NativeFieldInfoPtr_SchemeOnlyFlags;

		// Token: 0x040006DD RID: 1757
		private static readonly IntPtr NativeFieldInfoPtr_m_Table;

		// Token: 0x040006DE RID: 1758
		private static readonly IntPtr NativeFieldInfoPtr_m_TempTable;

		// Token: 0x040006DF RID: 1759
		private static readonly IntPtr NativeFieldInfoPtr_m_Flags;

		// Token: 0x040006E0 RID: 1760
		private static readonly IntPtr NativeFieldInfoPtr_m_UpdatableFlags;

		// Token: 0x040006E1 RID: 1761
		private static readonly IntPtr NativeFieldInfoPtr_m_UpdatableFlagsUsed;

		// Token: 0x040006E2 RID: 1762
		private static readonly IntPtr NativeFieldInfoPtr_c_UpdatableFlags;

		// Token: 0x040006E3 RID: 1763
		private static readonly IntPtr NativeFieldInfoPtr_m_Port;

		// Token: 0x040006E4 RID: 1764
		private static readonly IntPtr NativeFieldInfoPtr_m_Scheme;

		// Token: 0x040006E5 RID: 1765
		private static readonly IntPtr NativeFieldInfoPtr_NoDefaultPort;

		// Token: 0x040006E6 RID: 1766
		private static readonly IntPtr NativeFieldInfoPtr_c_InitialTableSize;

		// Token: 0x040006E7 RID: 1767
		private static readonly IntPtr NativeFieldInfoPtr_HttpUri;

		// Token: 0x040006E8 RID: 1768
		private static readonly IntPtr NativeFieldInfoPtr_HttpsUri;

		// Token: 0x040006E9 RID: 1769
		private static readonly IntPtr NativeFieldInfoPtr_WsUri;

		// Token: 0x040006EA RID: 1770
		private static readonly IntPtr NativeFieldInfoPtr_WssUri;

		// Token: 0x040006EB RID: 1771
		private static readonly IntPtr NativeFieldInfoPtr_FtpUri;

		// Token: 0x040006EC RID: 1772
		private static readonly IntPtr NativeFieldInfoPtr_FileUri;

		// Token: 0x040006ED RID: 1773
		private static readonly IntPtr NativeFieldInfoPtr_GopherUri;

		// Token: 0x040006EE RID: 1774
		private static readonly IntPtr NativeFieldInfoPtr_NntpUri;

		// Token: 0x040006EF RID: 1775
		private static readonly IntPtr NativeFieldInfoPtr_NewsUri;

		// Token: 0x040006F0 RID: 1776
		private static readonly IntPtr NativeFieldInfoPtr_MailToUri;

		// Token: 0x040006F1 RID: 1777
		private static readonly IntPtr NativeFieldInfoPtr_UuidUri;

		// Token: 0x040006F2 RID: 1778
		private static readonly IntPtr NativeFieldInfoPtr_TelnetUri;

		// Token: 0x040006F3 RID: 1779
		private static readonly IntPtr NativeFieldInfoPtr_LdapUri;

		// Token: 0x040006F4 RID: 1780
		private static readonly IntPtr NativeFieldInfoPtr_NetTcpUri;

		// Token: 0x040006F5 RID: 1781
		private static readonly IntPtr NativeFieldInfoPtr_NetPipeUri;

		// Token: 0x040006F6 RID: 1782
		private static readonly IntPtr NativeFieldInfoPtr_VsMacrosUri;

		// Token: 0x040006F7 RID: 1783
		private static readonly IntPtr NativeFieldInfoPtr_s_QuirksVersion;

		// Token: 0x040006F8 RID: 1784
		private static readonly IntPtr NativeFieldInfoPtr_c_MaxCapacity;

		// Token: 0x040006F9 RID: 1785
		private static readonly IntPtr NativeFieldInfoPtr_UnknownV1SyntaxFlags;

		// Token: 0x040006FA RID: 1786
		private static readonly IntPtr NativeFieldInfoPtr_HttpSyntaxFlags;

		// Token: 0x040006FB RID: 1787
		private static readonly IntPtr NativeFieldInfoPtr_FtpSyntaxFlags;

		// Token: 0x040006FC RID: 1788
		private static readonly IntPtr NativeFieldInfoPtr_FileSyntaxFlags;

		// Token: 0x040006FD RID: 1789
		private static readonly IntPtr NativeFieldInfoPtr_VsmacrosSyntaxFlags;

		// Token: 0x040006FE RID: 1790
		private static readonly IntPtr NativeFieldInfoPtr_GopherSyntaxFlags;

		// Token: 0x040006FF RID: 1791
		private static readonly IntPtr NativeFieldInfoPtr_NewsSyntaxFlags;

		// Token: 0x04000700 RID: 1792
		private static readonly IntPtr NativeFieldInfoPtr_NntpSyntaxFlags;

		// Token: 0x04000701 RID: 1793
		private static readonly IntPtr NativeFieldInfoPtr_TelnetSyntaxFlags;

		// Token: 0x04000702 RID: 1794
		private static readonly IntPtr NativeFieldInfoPtr_LdapSyntaxFlags;

		// Token: 0x04000703 RID: 1795
		private static readonly IntPtr NativeFieldInfoPtr_MailtoSyntaxFlags;

		// Token: 0x04000704 RID: 1796
		private static readonly IntPtr NativeFieldInfoPtr_NetPipeSyntaxFlags;

		// Token: 0x04000705 RID: 1797
		private static readonly IntPtr NativeFieldInfoPtr_NetTcpSyntaxFlags;

		// Token: 0x04000706 RID: 1798
		private static readonly IntPtr NativeMethodInfoPtr_get_SchemeName_Internal_get_String_0;

		// Token: 0x04000707 RID: 1799
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultPort_Internal_get_Int32_0;

		// Token: 0x04000708 RID: 1800
		private static readonly IntPtr NativeMethodInfoPtr_OnNewUri_Protected_Virtual_New_UriParser_0;

		// Token: 0x04000709 RID: 1801
		private static readonly IntPtr NativeMethodInfoPtr_InitializeAndValidate_Protected_Virtual_New_Void_Uri_byref_UriFormatException_0;

		// Token: 0x0400070A RID: 1802
		private static readonly IntPtr NativeMethodInfoPtr_Resolve_Protected_Virtual_New_String_Uri_Uri_byref_UriFormatException_0;

		// Token: 0x0400070B RID: 1803
		private static readonly IntPtr NativeMethodInfoPtr_IsBaseOf_Protected_Virtual_New_Boolean_Uri_Uri_0;

		// Token: 0x0400070C RID: 1804
		private static readonly IntPtr NativeMethodInfoPtr_GetComponents_Protected_Virtual_New_String_Uri_UriComponents_UriFormat_0;

		// Token: 0x0400070D RID: 1805
		private static readonly IntPtr NativeMethodInfoPtr_IsWellFormedOriginalString_Protected_Virtual_New_Boolean_Uri_0;

		// Token: 0x0400070E RID: 1806
		private static readonly IntPtr NativeMethodInfoPtr_get_ShouldUseLegacyV2Quirks_Internal_Static_get_Boolean_0;

		// Token: 0x0400070F RID: 1807
		private static readonly IntPtr NativeMethodInfoPtr_get_Flags_Internal_get_UriSyntaxFlags_0;

		// Token: 0x04000710 RID: 1808
		private static readonly IntPtr NativeMethodInfoPtr_NotAny_Internal_Boolean_UriSyntaxFlags_0;

		// Token: 0x04000711 RID: 1809
		private static readonly IntPtr NativeMethodInfoPtr_InFact_Internal_Boolean_UriSyntaxFlags_0;

		// Token: 0x04000712 RID: 1810
		private static readonly IntPtr NativeMethodInfoPtr_IsAllSet_Internal_Boolean_UriSyntaxFlags_0;

		// Token: 0x04000713 RID: 1811
		private static readonly IntPtr NativeMethodInfoPtr_IsFullMatch_Private_Boolean_UriSyntaxFlags_UriSyntaxFlags_0;

		// Token: 0x04000714 RID: 1812
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_UriSyntaxFlags_0;

		// Token: 0x04000715 RID: 1813
		private static readonly IntPtr NativeMethodInfoPtr_FindOrFetchAsUnknownV1Syntax_Internal_Static_UriParser_String_0;

		// Token: 0x04000716 RID: 1814
		private static readonly IntPtr NativeMethodInfoPtr_GetSyntax_Internal_Static_UriParser_String_0;

		// Token: 0x04000717 RID: 1815
		private static readonly IntPtr NativeMethodInfoPtr_get_IsSimple_Internal_get_Boolean_0;

		// Token: 0x04000718 RID: 1816
		private static readonly IntPtr NativeMethodInfoPtr_InternalOnNewUri_Internal_UriParser_0;

		// Token: 0x04000719 RID: 1817
		private static readonly IntPtr NativeMethodInfoPtr_InternalValidate_Internal_Void_Uri_byref_UriFormatException_0;

		// Token: 0x0400071A RID: 1818
		private static readonly IntPtr NativeMethodInfoPtr_InternalResolve_Internal_String_Uri_Uri_byref_UriFormatException_0;

		// Token: 0x0400071B RID: 1819
		private static readonly IntPtr NativeMethodInfoPtr_InternalIsBaseOf_Internal_Boolean_Uri_Uri_0;

		// Token: 0x0400071C RID: 1820
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetComponents_Internal_String_Uri_UriComponents_UriFormat_0;

		// Token: 0x0400071D RID: 1821
		private static readonly IntPtr NativeMethodInfoPtr_InternalIsWellFormedOriginalString_Internal_Boolean_Uri_0;

		// Token: 0x020000C9 RID: 201
		public enum UriQuirksVersion
		{
			// Token: 0x0400071F RID: 1823
			V2 = 2,
			// Token: 0x04000720 RID: 1824
			V3
		}

		// Token: 0x020000CA RID: 202
		public class BuiltInUriParser : UriParser
		{
			// Token: 0x060008D4 RID: 2260 RVA: 0x0002E898 File Offset: 0x0002CA98
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 569878, RefRangeEnd = 569879, XrefRangeStart = 569873, XrefRangeEnd = 569878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe BuiltInUriParser(string lwrCaseScheme, int defaultPort, UriSyntaxFlags syntaxFlags)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UriParser.BuiltInUriParser>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(lwrCaseScheme);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultPort;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref syntaxFlags;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UriParser.BuiltInUriParser.NativeMethodInfoPtr__ctor_Internal_Void_String_Int32_UriSyntaxFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008D5 RID: 2261 RVA: 0x0002E920 File Offset: 0x0002CB20
			// Note: this type is marked as 'beforefieldinit'.
			static BuiltInUriParser()
			{
				Il2CppClassPointerStore<UriParser.BuiltInUriParser>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UriParser>.NativeClassPtr, "BuiltInUriParser");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UriParser.BuiltInUriParser>.NativeClassPtr);
				UriParser.BuiltInUriParser.NativeMethodInfoPtr__ctor_Internal_Void_String_Int32_UriSyntaxFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriParser.BuiltInUriParser>.NativeClassPtr, 100664373);
			}

			// Token: 0x060008D6 RID: 2262 RVA: 0x0002E954 File Offset: 0x0002CB54
			public BuiltInUriParser(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000721 RID: 1825
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_Int32_UriSyntaxFlags_0;
		}
	}
}
